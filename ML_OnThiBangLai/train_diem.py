"""
Train 3 model Linear Regression du doan DIEM SO
- Model A1 (du doan diem /25)
- Model A  (du doan diem /25)
- Model B  (du doan diem /30)

Khac voi Random Forest (du doan dau/rot):
  Linear Regression du doan SO CU THE (vd: 22.5/25)
"""

import pyodbc
import pandas as pd
import numpy as np
import joblib
import os

from sklearn.linear_model import LinearRegression
from sklearn.model_selection import train_test_split, cross_val_score
from sklearn.metrics import mean_absolute_error, r2_score

SERVER = 'DHUY\\SQLEXPRESS'
DATABASE = 'ONTHI_BANGLAI_64130855'

MODELS_DIR = 'models'
os.makedirs(MODELS_DIR, exist_ok=True)


def get_connection():
    conn_str = (
        f'DRIVER={{ODBC Driver 17 for SQL Server}};'
        f'SERVER={SERVER};'
        f'DATABASE={DATABASE};'
        f'Trusted_Connection=yes;'
    )
    return pyodbc.connect(conn_str)


# ============================================================
# LAY DU LIEU & TAO FEATURES
# ============================================================
def lay_du_lieu_train(ten_hang):
    """Lay du lieu va tao features tu lich su"""
    conn = get_connection()
    
    query = """
        SELECT 
            MaBaiThi, MaNguoiDung, TenHang, 
            TongSoCau, SoCauDung, Diem, 
            KetQua, SaiCauDiemLiet, ThoiLuongLamBai,
            ThoiDiemBatDau
        FROM BAI_THI
        WHERE TenHang = ?
        ORDER BY MaNguoiDung, ThoiDiemBatDau
    """
    df = pd.read_sql(query, conn, params=[ten_hang])
    conn.close()
    
    if len(df) < 10:
        print(f"  ⚠️ Hang {ten_hang} co qua it data ({len(df)} bai) - bo qua")
        return None, None
    
    features_list = []
    labels = []
    
    for idx, row in df.iterrows():
        ma_nd = row['MaNguoiDung']
        thoi_diem = row['ThoiDiemBatDau']
        
        truoc_do = df[
            (df['MaNguoiDung'] == ma_nd) & 
            (df['ThoiDiemBatDau'] < thoi_diem)
        ]
        
        if len(truoc_do) == 0:
            continue
        
        feat = {
            'so_bai_truoc': len(truoc_do),
            'ty_le_dau_truoc': truoc_do['KetQua'].mean(),
            'diem_tb_truoc': truoc_do['Diem'].mean(),
            'diem_max_truoc': truoc_do['Diem'].max(),
            'diem_min_truoc': truoc_do['Diem'].min(),
            'thoi_luong_tb': truoc_do['ThoiLuongLamBai'].mean(),
            'sai_liet_truoc': truoc_do['SaiCauDiemLiet'].sum(),
            'ty_le_dung_truoc': truoc_do['SoCauDung'].sum() / truoc_do['TongSoCau'].sum() if truoc_do['TongSoCau'].sum() > 0 else 0
        }
        
        features_list.append(feat)
        labels.append(float(row['Diem']))  # ✏️ Diem la SO, khong phai label 0/1
    
    if len(features_list) < 5:
        print(f"  ⚠️ Hang {ten_hang} co qua it sample ({len(features_list)})")
        return None, None
    
    X = pd.DataFrame(features_list)
    y = np.array(labels)
    
    return X, y


# ============================================================
# TRAIN MODEL
# ============================================================
def train_model_hang(ten_hang, tong_so_cau):
    """Train Linear Regression cho 1 hang"""
    print(f"\n{'=' * 60}")
    print(f"TRAIN MODEL CHO HANG: {ten_hang} (/{tong_so_cau})")
    print('=' * 60)
    
    X, y = lay_du_lieu_train(ten_hang)
    if X is None:
        return None
    
    print(f"  Du lieu: {len(X)} sample, {X.shape[1]} features")
    print(f"  Diem TB thuc te: {y.mean():.2f}/{tong_so_cau}")
    print(f"  Diem cao nhat: {y.max()}, thap nhat: {y.min()}")
    
    # Chia train/test
    if len(X) < 20:
        X_train, y_train = X, y
        X_test, y_test = X, y
        print("  ⚠️ Du lieu it, dung toan bo de train")
    else:
        X_train, X_test, y_train, y_test = train_test_split(
            X, y, test_size=0.2, random_state=42
        )
        print(f"  Train: {len(X_train)} sample, Test: {len(X_test)} sample")
    
    # Train Linear Regression
    model = LinearRegression()
    model.fit(X_train, y_train)
    
    # Danh gia
    y_pred = model.predict(X_test)
    mae = mean_absolute_error(y_test, y_pred)   # Sai so trung binh (diem)
    r2 = r2_score(y_test, y_pred)               # R² (do "fit") - tu 0 den 1, cang cao cang tot
    
    print(f"\n  📊 KET QUA:")
    print(f"     MAE (Sai so TB):  {mae:.2f} diem")
    print(f"     R² Score:         {r2:.3f}  (1.0 = hoan hao, 0 = kem)")
    
    # Cross-validation
    if len(X) >= 10:
        try:
            cv_scores = cross_val_score(model, X, y, cv=min(5, len(X)), scoring='r2')
            print(f"     CV R² Score:      {cv_scores.mean():.3f} (+/- {cv_scores.std():.3f})")
        except:
            pass
    
    # Feature importance (coefficient)
    print(f"\n  🔍 HE SO ANH HUONG:")
    coefs = pd.DataFrame({
        'feature': X.columns,
        'coefficient': model.coef_
    }).sort_values('coefficient', key=abs, ascending=False)
    for i, row in coefs.iterrows():
        bar = "█" * int(abs(row['coefficient']) * 3)
        sign = "+" if row['coefficient'] >= 0 else "-"
        print(f"     {row['feature']:<20} {sign}{abs(row['coefficient']):.3f}  {bar}")
    print(f"     Intercept: {model.intercept_:.2f}")
    
    # Luu model
    path = os.path.join(MODELS_DIR, f'lr_diem_{ten_hang}.pkl')
    joblib.dump(model, path)
    print(f"\n  ✅ Da luu: {path}")
    
    return model


# ============================================================
# TEST DU DOAN
# ============================================================
def test_du_doan():
    """Test du doan diem cho 1 user mau"""
    print(f"\n{'=' * 60}")
    print("TEST DU DOAN DIEM SO")
    print('=' * 60)
    
    conn = get_connection()
    
    user_query = """
        SELECT TOP 1 MaNguoiDung, COUNT(*) AS SoBai 
        FROM BAI_THI 
        GROUP BY MaNguoiDung 
        ORDER BY SoBai DESC
    """
    user_row = pd.read_sql(user_query, conn).iloc[0]
    ma_user = int(user_row['MaNguoiDung'])
    print(f"\n  Test cho User #{ma_user} ({user_row['SoBai']} bai)")
    
    for hang, tong_cau in [('A1', 25), ('A', 25), ('B', 30)]:
        model_path = os.path.join(MODELS_DIR, f'lr_diem_{hang}.pkl')
        if not os.path.exists(model_path):
            continue
        
        df = pd.read_sql("""
            SELECT * FROM BAI_THI 
            WHERE MaNguoiDung = ? AND TenHang = ?
            ORDER BY ThoiDiemBatDau
        """, conn, params=[ma_user, hang])
        
        if len(df) == 0:
            print(f"\n  Hang {hang}: User chua thi → khong du doan duoc")
            continue
        
        feat = {
            'so_bai_truoc': len(df),
            'ty_le_dau_truoc': df['KetQua'].mean(),
            'diem_tb_truoc': df['Diem'].mean(),
            'diem_max_truoc': df['Diem'].max(),
            'diem_min_truoc': df['Diem'].min(),
            'thoi_luong_tb': df['ThoiLuongLamBai'].mean(),
            'sai_liet_truoc': df['SaiCauDiemLiet'].sum(),
            'ty_le_dung_truoc': df['SoCauDung'].sum() / df['TongSoCau'].sum()
        }
        
        model = joblib.load(model_path)
        X_new = pd.DataFrame([feat])
        diem_du_doan = model.predict(X_new)[0]
        
        # Clip vao khoang hop le (0 - tong_cau)
        diem_du_doan = max(0, min(tong_cau, diem_du_doan))
        
        print(f"\n  Hang {hang}: Du doan {diem_du_doan:.1f}/{tong_cau}")
        print(f"     Diem TB lich su: {df['Diem'].mean():.1f}/{tong_cau}")
        print(f"     ({len(df)} bai, dau {int(df['KetQua'].sum())}/{len(df)})")
    
    conn.close()


# ============================================================
# MAIN
# ============================================================
def main():
    print("=" * 60)
    print("TRAIN LINEAR REGRESSION - DU DOAN DIEM SO")
    print("=" * 60)
    
    # Train 3 hang
    train_model_hang('A1', 25)
    train_model_hang('A', 25)
    train_model_hang('B', 30)
    
    # Test
    test_du_doan()
    
    print(f"\n{'=' * 60}")
    print("HOAN TAT!")
    print('=' * 60)
    print(f"\nCac model da luu trong folder: {MODELS_DIR}/")
    print("  - lr_diem_A1.pkl")
    print("  - lr_diem_A.pkl")
    print("  - lr_diem_B.pkl")


if __name__ == '__main__':
    main()