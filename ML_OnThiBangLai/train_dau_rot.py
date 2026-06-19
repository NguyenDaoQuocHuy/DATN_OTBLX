"""
Train 3 model Random Forest du doan dau/rot
- Model A1
- Model A
- Model B

Moi model duoc luu ra file .pkl de Flask API load len su dung
"""

import pyodbc
import pandas as pd
import numpy as np
import joblib
import os

from sklearn.ensemble import RandomForestClassifier
from sklearn.model_selection import train_test_split, cross_val_score
from sklearn.metrics import accuracy_score, classification_report, confusion_matrix

SERVER = 'DHUY\\SQLEXPRESS'
DATABASE = 'ONTHI_BANGLAI_64130855'

# Folder luu model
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


# LAY DU LIEU & TAO FEATURES (DAC TRUNG)
def lay_du_lieu_train(ten_hang):
    """
    Lay du lieu bai thi cua hang nay
    Tao features cho moi bai thi dua tren LICH SU TRUOC do cua user
    """
    conn = get_connection()
    
    # Lay tat ca bai thi cua hang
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
    
    # TAO FEATURES (dac trung)
    # Moi bai thi se co features dua tren TAT CA bai thi TRUOC do
    # cua user do
    features_list = []
    labels = []
    
    for idx, row in df.iterrows():
        ma_nd = row['MaNguoiDung']
        thoi_diem = row['ThoiDiemBatDau']
        
        # Lay tat ca bai thi truoc bai nay cua user nay
        truoc_do = df[
            (df['MaNguoiDung'] == ma_nd) & 
            (df['ThoiDiemBatDau'] < thoi_diem)
        ]
        
        # Bo qua bai dau tien (chua co lich su)
        if len(truoc_do) == 0:
            continue
        
        # Tao 8 features tu lich su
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
        labels.append(int(row['KetQua']))  # 1 = dau, 0 = rot
    
    if len(features_list) < 5:
        print(f"  ⚠️ Hang {ten_hang} co qua it sample sau xu ly ({len(features_list)}) - bo qua")
        return None, None
    
    X = pd.DataFrame(features_list)
    y = np.array(labels)
    
    return X, y


# ============================================================
# TRAIN MODEL
# ============================================================
def train_model_hang(ten_hang):
    """Train Random Forest cho 1 hang"""
    print(f"\n{'=' * 60}")
    print(f"TRAIN MODEL CHO HANG: {ten_hang}")
    print('=' * 60)
    
    # 1. Lay du lieu
    X, y = lay_du_lieu_train(ten_hang)
    if X is None:
        return None
    
    print(f"  Du lieu: {len(X)} sample, {X.shape[1]} features")
    print(f"  Phan phoi: {sum(y)} dau, {len(y) - sum(y)} rot")
    
    # 2. Chia train/test (80/20)
    if len(X) < 20:
        # Du lieu it: dung toan bo train
        X_train, y_train = X, y
        X_test, y_test = X, y
        print("  ⚠️ Du lieu it, dung toan bo de train")
    else:
        X_train, X_test, y_train, y_test = train_test_split(
            X, y, test_size=0.2, random_state=42, stratify=y if len(set(y)) > 1 else None
        )
        print(f"  Train: {len(X_train)} sample, Test: {len(X_test)} sample")
    
    # 3. Train Random Forest
    model = RandomForestClassifier(
        n_estimators=100,       # 100 cay
        max_depth=10,
        min_samples_split=2,
        random_state=42
    )
    model.fit(X_train, y_train)
    
    # 4. Danh gia model
    y_pred = model.predict(X_test)
    acc = accuracy_score(y_test, y_pred)
    
    print(f"\n  📊 KET QUA:")
    print(f"     Accuracy: {acc*100:.2f}%")
    
    # Cross-validation neu du lieu du
    if len(X) >= 10 and len(set(y)) > 1:
        try:
            cv_scores = cross_val_score(model, X, y, cv=min(5, len(X)))
            print(f"     CV Score: {cv_scores.mean()*100:.2f}% (+/- {cv_scores.std()*100:.2f}%)")
        except:
            pass
    
    # Feature importance
    print(f"\n  🔍 DAC TRUNG QUAN TRONG:")
    feat_imp = pd.DataFrame({
        'feature': X.columns,
        'importance': model.feature_importances_
    }).sort_values('importance', ascending=False)
    for i, row in feat_imp.iterrows():
        bar = "█" * int(row['importance'] * 30)
        print(f"     {row['feature']:<20} {row['importance']*100:>5.1f}% {bar}")
    
    # 5. Luu model
    path = os.path.join(MODELS_DIR, f'rf_dau_rot_{ten_hang}.pkl')
    joblib.dump(model, path)
    print(f"\n  ✅ Da luu: {path}")
    
    return model


# TEST DU DOAN
def test_du_doan():
    """Test du doan cho 1 user mau"""
    print(f"\n{'=' * 60}")
    print("TEST DU DOAN")
    print('=' * 60)
    
    conn = get_connection()
    
    # Lay 1 user co nhieu bai nhat
    user_query = """
        SELECT TOP 1 MaNguoiDung, COUNT(*) AS SoBai 
        FROM BAI_THI 
        GROUP BY MaNguoiDung 
        ORDER BY SoBai DESC
    """
    user_row = pd.read_sql(user_query, conn).iloc[0]
    ma_user = user_row['MaNguoiDung']
    print(f"\n  Test cho User #{ma_user} ({user_row['SoBai']} bai)")
    
    # Voi moi hang, tinh features tu lich su cua user
    for hang in ['A1', 'A', 'B']:
        model_path = os.path.join(MODELS_DIR, f'rf_dau_rot_{hang}.pkl')
        if not os.path.exists(model_path):
            continue
        
        # Lay lich su user voi hang nay
        df = pd.read_sql("""
            SELECT * FROM BAI_THI 
            WHERE MaNguoiDung = ? AND TenHang = ?
            ORDER BY ThoiDiemBatDau
        """, conn, params=[int(ma_user), hang])
        
        if len(df) == 0:
            print(f"\n  Hang {hang}: User chua thi → khong du doan duoc")
            continue
        
        # Tinh features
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
        
        # Load model va du doan
        model = joblib.load(model_path)
        X_new = pd.DataFrame([feat])
        pred = model.predict(X_new)[0]
        proba = model.predict_proba(X_new)[0]
        
        ket_qua = "DAU" if pred == 1 else "ROT"
        confidence = proba[pred] * 100
        
        print(f"\n  Hang {hang}: {ket_qua} ({confidence:.1f}% tin cay)")
        print(f"     Lich su: {len(df)} bai, dau {int(df['KetQua'].sum())}/{len(df)}")
    
    conn.close()


# MAIN
def main():
    print("=" * 60)
    print("TRAIN RANDOM FOREST - DU DOAN DAU/ROT")
    print("=" * 60)
    
    # Train cho 3 hang
    for hang in ['A1', 'A', 'B']:
        train_model_hang(hang)
    
    # Test
    test_du_doan()
    
    print(f"\n{'=' * 60}")
    print("HOAN TAT!")
    print('=' * 60)
    print(f"\nCac model da luu trong folder: {MODELS_DIR}/")


if __name__ == '__main__':
    main()