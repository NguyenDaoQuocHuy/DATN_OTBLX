"""
FLASK REST API - Tong hop tat ca thuat toan ML
Endpoint cho ASP.NET goi sang

Cach chay: python app.py
Mac dinh chay tai: http://localhost:5000
"""

from flask import Flask, jsonify
from flask_cors import CORS
import pyodbc
import pandas as pd
import numpy as np
import joblib
import os
import warnings

# Tat warning pandas
warnings.filterwarnings('ignore')

app = Flask(__name__)
CORS(app)  # Cho phep ASP.NET goi sang

# ============================================================
# CAU HINH
# ============================================================
SERVER = 'DHUY\\SQLEXPRESS'
DATABASE = 'ONTHI_BANGLAI_64130855'
MODELS_DIR = 'models'


def get_connection():
    conn_str = (
        f'DRIVER={{ODBC Driver 17 for SQL Server}};'
        f'SERVER={SERVER};'
        f'DATABASE={DATABASE};'
        f'Trusted_Connection=yes;'
    )
    return pyodbc.connect(conn_str)


def lay_ho_ten_user(ma_user):
    """Lay ho ten user tu DB"""
    conn = get_connection()
    cursor = conn.cursor()
    cursor.execute("SELECT HoTen FROM NGUOI_DUNG WHERE MaNguoiDung = ?", ma_user)
    row = cursor.fetchone()
    conn.close()
    return row[0] if row else f"User #{ma_user}"


# ============================================================
# 1. PHAN TICH SAI CAU
# ============================================================
def phan_tich_sai_cau(ma_user):
    """Tra ve dict thong tin phan tich"""
    conn = get_connection()
    
    # Tong quan
    df_tq = pd.read_sql("""
        SELECT 
            COUNT(*) AS TongBaiThi,
            SUM(CASE WHEN KetQua = 1 THEN 1 ELSE 0 END) AS SoBaiDau,
            SUM(CASE WHEN KetQua = 0 THEN 1 ELSE 0 END) AS SoBaiRot,
            CAST(AVG(CAST(Diem AS FLOAT)) AS DECIMAL(5,2)) AS DiemTrungBinh,
            CAST(AVG(CAST(ThoiLuongLamBai AS FLOAT)) AS INT) AS ThoiLuongTB
        FROM BAI_THI WHERE MaNguoiDung = ?
    """, conn, params=[ma_user])
    
    tong_bai = int(df_tq.iloc[0]['TongBaiThi']) if df_tq.iloc[0]['TongBaiThi'] else 0
    if tong_bai == 0:
        conn.close()
        return None
    
    so_dau = int(df_tq.iloc[0]['SoBaiDau'])
    diem_tb = float(df_tq.iloc[0]['DiemTrungBinh']) if df_tq.iloc[0]['DiemTrungBinh'] else 0
    thoi_luong_tb = int(df_tq.iloc[0]['ThoiLuongTB']) if df_tq.iloc[0]['ThoiLuongTB'] else 0
    
    # Chu de yeu
    df_cd = pd.read_sql("""
        SELECT 
            cd.MaChuDe, cd.TenChuDe,
            COUNT(*) AS TongCau,
            SUM(CASE WHEN ct.DungHaySai = 1 THEN 1 ELSE 0 END) AS SoCauDung,
            CAST(SUM(CASE WHEN ct.DungHaySai = 0 THEN 1.0 ELSE 0 END) * 100 / COUNT(*) AS DECIMAL(5,2)) AS TyLeSai
        FROM CHI_TIET_BAI_THI ct
        INNER JOIN BAI_THI bt ON ct.MaBaiThi = bt.MaBaiThi
        INNER JOIN CAU_HOI ch ON ct.MaCauHoi = ch.MaCauHoi
        INNER JOIN CHU_DE cd ON ch.MaChuDe = cd.MaChuDe
        WHERE bt.MaNguoiDung = ? AND ct.DungHaySai IS NOT NULL
        GROUP BY cd.MaChuDe, cd.TenChuDe
        HAVING COUNT(*) >= 3
        ORDER BY TyLeSai DESC
    """, conn, params=[ma_user])
    
    chu_de_yeu = []
    for _, row in df_cd.iterrows():
        chu_de_yeu.append({
            'ma_chu_de': int(row['MaChuDe']),
            'ten_chu_de': str(row['TenChuDe']),
            'tong_cau': int(row['TongCau']),
            'so_cau_dung': int(row['SoCauDung']),
            'ty_le_sai': float(row['TyLeSai'])
        })
    
    conn.close()
    
    return {
        'tong_bai_thi': tong_bai,
        'so_bai_dau': so_dau,
        'so_bai_rot': int(df_tq.iloc[0]['SoBaiRot']),
        'ty_le_dau': round(so_dau * 100.0 / tong_bai, 1),
        'diem_trung_binh': diem_tb,
        'thoi_luong_tb': thoi_luong_tb,
        'chu_de_yeu': chu_de_yeu
    }


# ============================================================
# 2. DU DOAN DAU/ROT - RANDOM FOREST
# ============================================================
def du_doan_dau_rot(ma_user, hang):
    """hang: 'A1' | 'A' | 'B'"""
    model_path = os.path.join(MODELS_DIR, f'rf_dau_rot_{hang}.pkl')
    if not os.path.exists(model_path):
        return None
    
    conn = get_connection()
    df = pd.read_sql("""
        SELECT * FROM BAI_THI 
        WHERE MaNguoiDung = ? AND TenHang = ?
        ORDER BY ThoiDiemBatDau
    """, conn, params=[ma_user, hang])
    conn.close()
    
    if len(df) == 0:
        return None
    
    # Tinh features
    feat = pd.DataFrame([{
        'so_bai_truoc': len(df),
        'ty_le_dau_truoc': df['KetQua'].mean(),
        'diem_tb_truoc': df['Diem'].mean(),
        'diem_max_truoc': df['Diem'].max(),
        'diem_min_truoc': df['Diem'].min(),
        'thoi_luong_tb': df['ThoiLuongLamBai'].mean(),
        'sai_liet_truoc': df['SaiCauDiemLiet'].sum(),
        'ty_le_dung_truoc': df['SoCauDung'].sum() / df['TongSoCau'].sum()
    }])
    
    model = joblib.load(model_path)
    pred = int(model.predict(feat)[0])
    proba = model.predict_proba(feat)[0]
    
    return {
        'hang': hang,
        'ket_qua': 'DAU' if pred == 1 else 'ROT',
        'do_tin_cay': round(float(proba[pred]) * 100, 1),
        'so_bai_lich_su': len(df)
    }


# ============================================================
# 3. DU DOAN DIEM - LINEAR REGRESSION
# ============================================================
def du_doan_diem(ma_user, hang):
    """hang: 'A1' | 'A' | 'B'"""
    model_path = os.path.join(MODELS_DIR, f'lr_diem_{hang}.pkl')
    if not os.path.exists(model_path):
        return None
    
    tong_cau = 30 if hang == 'B' else 25
    
    conn = get_connection()
    df = pd.read_sql("""
        SELECT * FROM BAI_THI 
        WHERE MaNguoiDung = ? AND TenHang = ?
        ORDER BY ThoiDiemBatDau
    """, conn, params=[ma_user, hang])
    conn.close()
    
    if len(df) == 0:
        return None
    
    feat = pd.DataFrame([{
        'so_bai_truoc': len(df),
        'ty_le_dau_truoc': df['KetQua'].mean(),
        'diem_tb_truoc': df['Diem'].mean(),
        'diem_max_truoc': df['Diem'].max(),
        'diem_min_truoc': df['Diem'].min(),
        'thoi_luong_tb': df['ThoiLuongLamBai'].mean(),
        'sai_liet_truoc': df['SaiCauDiemLiet'].sum(),
        'ty_le_dung_truoc': df['SoCauDung'].sum() / df['TongSoCau'].sum()
    }])
    
    model = joblib.load(model_path)
    diem = float(model.predict(feat)[0])
    diem = max(0, min(tong_cau, diem))
    
    return {
        'hang': hang,
        'diem_du_doan': round(diem, 1),
        'tong_cau': tong_cau
    }


# ============================================================
# 4. PHAN NHOM - K-MEANS
# ============================================================
def phan_nhom_user(ma_user):
    model_path = os.path.join(MODELS_DIR, 'kmeans_phan_nhom.pkl')
    if not os.path.exists(model_path):
        return None
    
    conn = get_connection()
    df = pd.read_sql("""
        SELECT 
            COUNT(*) AS so_bai_thi,
            AVG(CAST(KetQua AS FLOAT)) AS ty_le_dau,
            AVG(CAST(SoCauDung AS FLOAT) / CAST(TongSoCau AS FLOAT)) AS ty_le_dung,
            AVG(CAST(Diem AS FLOAT)) AS diem_tb,
            SUM(CASE WHEN SaiCauDiemLiet = 1 THEN 1 ELSE 0 END) AS so_lan_sai_liet
        FROM BAI_THI WHERE MaNguoiDung = ?
    """, conn, params=[ma_user])
    conn.close()
    
    if df.iloc[0]['so_bai_thi'] is None or df.iloc[0]['so_bai_thi'] < 3:
        return None
    
    artifact = joblib.load(model_path)
    kmeans = artifact['kmeans']
    scaler = artifact['scaler']
    mapping = artifact['mapping']
    features = artifact['features']
    
    X = df[features].copy()
    X_scaled = scaler.transform(X)
    cluster = int(kmeans.predict(X_scaled)[0])
    
    return {
        'nhom': mapping[cluster],
        'cluster_id': cluster
    }


# ============================================================
# 5. GOI Y CAU HOI - CONTENT-BASED
# ============================================================
def goi_y_cau_hoi(ma_user, top_n=10):
    """Tra ve danh sach cau hoi de on tap"""
    conn = get_connection()
    
    # Cau liet tung sai (uu tien cao nhat - 100)
    df1 = pd.read_sql("""
        SELECT 
            ct.MaCauHoi, ch.NoiDung AS NoiDungCauHoi,
            cd.TenChuDe, 1 AS LaCauDiemLiet,
            SUM(CASE WHEN ct.DungHaySai = 0 THEN 1 ELSE 0 END) AS SoLanSai,
            100 AS DiemUuTien
        FROM CHI_TIET_BAI_THI ct
        INNER JOIN BAI_THI bt ON ct.MaBaiThi = bt.MaBaiThi
        INNER JOIN CAU_HOI ch ON ct.MaCauHoi = ch.MaCauHoi
        LEFT JOIN CHU_DE cd ON ch.MaChuDe = cd.MaChuDe
        WHERE bt.MaNguoiDung = ? AND ch.LaCauDiemLiet = 1 AND ct.DungHaySai = 0
        GROUP BY ct.MaCauHoi, ch.NoiDung, cd.TenChuDe
        ORDER BY SoLanSai DESC
    """, conn, params=[ma_user])
    
    # Cau hay sai (uu tien 70)
    df2 = pd.read_sql("""
        SELECT 
            ct.MaCauHoi, ch.NoiDung AS NoiDungCauHoi,
            cd.TenChuDe, ISNULL(ch.LaCauDiemLiet, 0) AS LaCauDiemLiet,
            SUM(CASE WHEN ct.DungHaySai = 0 THEN 1 ELSE 0 END) AS SoLanSai,
            70 AS DiemUuTien
        FROM CHI_TIET_BAI_THI ct
        INNER JOIN BAI_THI bt ON ct.MaBaiThi = bt.MaBaiThi
        INNER JOIN CAU_HOI ch ON ct.MaCauHoi = ch.MaCauHoi
        LEFT JOIN CHU_DE cd ON ch.MaChuDe = cd.MaChuDe
        WHERE bt.MaNguoiDung = ? AND ct.DungHaySai IS NOT NULL
            AND (ch.LaCauDiemLiet = 0 OR ch.LaCauDiemLiet IS NULL)
        GROUP BY ct.MaCauHoi, ch.NoiDung, cd.TenChuDe, ch.LaCauDiemLiet
        HAVING SUM(CASE WHEN ct.DungHaySai = 0 THEN 1 ELSE 0 END) > 0
        ORDER BY SoLanSai DESC
    """, conn, params=[ma_user])
    
    conn.close()
    
    df_all = pd.concat([df1, df2], ignore_index=True)
    df_all = df_all.sort_values('DiemUuTien', ascending=False)
    df_all = df_all.drop_duplicates(subset=['MaCauHoi'], keep='first')
    df_all = df_all.sort_values(['DiemUuTien', 'SoLanSai'], ascending=[False, False])
    df_all = df_all.head(top_n)
    
    result = []
    for _, row in df_all.iterrows():
        noi_dung = str(row['NoiDungCauHoi']) if row['NoiDungCauHoi'] else ''
        result.append({
            'ma_cau_hoi': int(row['MaCauHoi']),
            'noi_dung': noi_dung[:200],
            'ten_chu_de': str(row['TenChuDe']) if row['TenChuDe'] else '',
            'la_cau_liet': bool(row['LaCauDiemLiet']),
            'so_lan_sai': int(row['SoLanSai']),
            'uu_tien': int(row['DiemUuTien'])
        })
    
    return result


# HAM HO TRO: XAC DINH HANG USER HAY THI NHAT
def hang_thi_nhieu_nhat(ma_user):
    conn = get_connection()
    df = pd.read_sql("""
        SELECT TOP 1 TenHang, COUNT(*) AS SoBai
        FROM BAI_THI WHERE MaNguoiDung = ?
        GROUP BY TenHang
        ORDER BY SoBai DESC
    """, conn, params=[ma_user])
    conn.close()
    
    return df.iloc[0]['TenHang'] if len(df) > 0 else 'A1'


# ENDPOINTS
@app.route('/')
def home():
    return jsonify({
        'status': 'OK',
        'service': 'ML On Thi Bang Lai',
        'endpoints': [
            'GET /api/phan-tich-sai-cau/<ma_user>',
            'GET /api/du-doan-dau-rot/<ma_user>/<hang>',
            'GET /api/du-doan-diem/<ma_user>/<hang>',
            'GET /api/phan-nhom/<ma_user>',
            'GET /api/goi-y-cau/<ma_user>',
            'GET /api/tong-hop/<ma_user>'
        ]
    })


@app.route('/api/phan-tich-sai-cau/<int:ma_user>')
def api_phan_tich(ma_user):
    data = phan_tich_sai_cau(ma_user)
    if data is None:
        return jsonify({'error': 'User chua co bai thi'}), 404
    return jsonify(data)


@app.route('/api/du-doan-dau-rot/<int:ma_user>/<string:hang>')
def api_du_doan_dau_rot(ma_user, hang):
    if hang not in ['A1', 'A', 'B']:
        return jsonify({'error': 'Hang khong hop le. Chon: A1, A, B'}), 400
    data = du_doan_dau_rot(ma_user, hang)
    if data is None:
        return jsonify({'error': f'User chua thi hang {hang}'}), 404
    return jsonify(data)


@app.route('/api/du-doan-diem/<int:ma_user>/<string:hang>')
def api_du_doan_diem(ma_user, hang):
    if hang not in ['A1', 'A', 'B']:
        return jsonify({'error': 'Hang khong hop le. Chon: A1, A, B'}), 400
    data = du_doan_diem(ma_user, hang)
    if data is None:
        return jsonify({'error': f'User chua thi hang {hang}'}), 404
    return jsonify(data)


@app.route('/api/phan-nhom/<int:ma_user>')
def api_phan_nhom(ma_user):
    data = phan_nhom_user(ma_user)
    if data is None:
        return jsonify({'error': 'User can it nhat 3 bai thi'}), 404
    return jsonify(data)


@app.route('/api/goi-y-cau/<int:ma_user>')
def api_goi_y_cau(ma_user):
    data = goi_y_cau_hoi(ma_user, top_n=10)
    return jsonify(data)


# ============================================================
# ENDPOINT TONG HOP - GOM TAT CA (cho banner Mau 4)
# ============================================================
@app.route('/api/tong-hop/<int:ma_user>')
def api_tong_hop(ma_user):
    """Goi 1 lan duoc TAT CA du lieu cho view"""
    
    # 1. Ho ten
    ho_ten = lay_ho_ten_user(ma_user)
    
    # 2. Hang user thi nhieu nhat (de default)
    hang_default = hang_thi_nhieu_nhat(ma_user)
    
    # 3. Phan tich sai cau (tong quan + chu de yeu)
    phan_tich = phan_tich_sai_cau(ma_user)
    if phan_tich is None:
        return jsonify({
            'error': 'User chua co bai thi',
            'ma_user': ma_user,
            'ho_ten': ho_ten
        }), 404
    
    # 4. Du doan dau/rot
    dau_rot = du_doan_dau_rot(ma_user, hang_default)
    
    # 5. Du doan diem
    diem = du_doan_diem(ma_user, hang_default)
    
    # 6. Phan nhom
    nhom = phan_nhom_user(ma_user)
    
    # 7. Goi y cau
    goi_y = goi_y_cau_hoi(ma_user, top_n=10)
    
    return jsonify({
        'ma_user': ma_user,
        'ho_ten': ho_ten,
        'hang_default': hang_default,
        'phan_tich': phan_tich,
        'du_doan_dau_rot': dau_rot,
        'du_doan_diem': diem,
        'phan_nhom': nhom,
        'goi_y_cau': goi_y
    })


# ============================================================
# MAIN
# ============================================================
if __name__ == '__main__':
    print("=" * 60)
    print("ML SERVICE - ON THI BANG LAI XE")
    print("=" * 60)
    print("Endpoints:")
    print("  GET /                                   - Health check")
    print("  GET /api/phan-tich-sai-cau/<ma_user>    - Phan tich sai cau")
    print("  GET /api/du-doan-dau-rot/<ma_user>/<hang> - Du doan dau/rot")
    print("  GET /api/du-doan-diem/<ma_user>/<hang>   - Du doan diem")
    print("  GET /api/phan-nhom/<ma_user>            - Phan nhom user")
    print("  GET /api/goi-y-cau/<ma_user>            - Goi y cau hoi")
    print("  GET /api/tong-hop/<ma_user>             - TONG HOP TAT CA")
    print("=" * 60)
    print("URL: http://localhost:5000")
    print("=" * 60)
    app.run(host='0.0.0.0', port=5000, debug=True)