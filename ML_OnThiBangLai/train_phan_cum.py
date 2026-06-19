"""
Train K-Means phan nhom user
Tu dong chia user thanh 4 nhom dua tren lich su thi:
  - Nhom 1: GIOI    (Diem cao, dau nhieu)
  - Nhom 2: KHA     
  - Nhom 3: TRUNG BINH
  - Nhom 4: YEU     (Dau it, diem thap)
"""

import pyodbc
import pandas as pd
import numpy as np
import joblib
import os

from sklearn.cluster import KMeans
from sklearn.preprocessing import StandardScaler

SERVER = 'DHUY\\SQLEXPRESS'
DATABASE = 'ONTHI_BANGLAI_64130855'

MODELS_DIR = 'models'
os.makedirs(MODELS_DIR, exist_ok=True)

SO_NHOM = 4  # Chia 4 nhom: Gioi/Kha/TB/Yeu


def get_connection():
    conn_str = (
        f'DRIVER={{ODBC Driver 17 for SQL Server}};'
        f'SERVER={SERVER};'
        f'DATABASE={DATABASE};'
        f'Trusted_Connection=yes;'
    )
    return pyodbc.connect(conn_str)


# ============================================================
# LAY DAC TRUNG CUA TUNG USER
# ============================================================
def lay_dac_trung_user():
    """
    Voi moi user, tinh cac dac trung tu lich su thi
    Tra ve DataFrame voi cot MaNguoiDung va cac dac trung
    """
    conn = get_connection()
    
    # Lay tong hop bai thi theo user
    query = """
        SELECT 
            MaNguoiDung,
            COUNT(*) AS so_bai_thi,
            AVG(CAST(KetQua AS FLOAT)) AS ty_le_dau,
            AVG(CAST(SoCauDung AS FLOAT) / CAST(TongSoCau AS FLOAT)) AS ty_le_dung,
            AVG(CAST(Diem AS FLOAT)) AS diem_tb,
            MAX(CAST(Diem AS FLOAT)) AS diem_max,
            MIN(CAST(Diem AS FLOAT)) AS diem_min,
            AVG(CAST(ThoiLuongLamBai AS FLOAT)) AS thoi_luong_tb,
            SUM(CASE WHEN SaiCauDiemLiet = 1 THEN 1 ELSE 0 END) AS so_lan_sai_liet
        FROM BAI_THI
        GROUP BY MaNguoiDung
        HAVING COUNT(*) >= 3
    """
    
    df = pd.read_sql(query, conn)
    conn.close()
    
    print(f"  Lay duoc {len(df)} user (co >= 3 bai thi)")
    
    return df


# ============================================================
# TRAIN K-MEANS
# ============================================================
def train_kmeans():
    print("=" * 60)
    print(f"TRAIN K-MEANS PHAN NHOM USER ({SO_NHOM} nhom)")
    print('=' * 60)
    
    # 1. Lay dac trung
    df = lay_dac_trung_user()
    if len(df) < SO_NHOM:
        print(f"❌ Khong du user de chia {SO_NHOM} nhom!")
        return None
    
    # 2. Chon cac cot dac trung de phan cum
    feature_cols = ['ty_le_dau', 'ty_le_dung', 'diem_tb', 'so_lan_sai_liet']
    X = df[feature_cols].copy()
    
    print(f"\n  Dac trung su dung: {feature_cols}")
    print(f"  Du lieu thong ke:")
    print(X.describe().round(2))
    
    # 3. Chuan hoa du lieu (vi K-Means nhay cam voi scale)
    scaler = StandardScaler()
    X_scaled = scaler.fit_transform(X)
    
    # 4. Train K-Means
    print(f"\n  Dang train K-Means...")
    kmeans = KMeans(
        n_clusters=SO_NHOM,
        random_state=42,
        n_init=10,
        max_iter=300
    )
    df['cluster'] = kmeans.fit_predict(X_scaled)
    
    # 5. PHAN TICH MOI NHOM - dat ten Gioi/Kha/TB/Yeu
    print(f"\n  📊 KET QUA PHAN CUM:")
    print('-' * 60)
    
    # Tinh diem trung binh moi cluster
    cluster_stats = df.groupby('cluster').agg({
        'ty_le_dau': 'mean',
        'diem_tb': 'mean',
        'so_lan_sai_liet': 'mean',
        'MaNguoiDung': 'count'
    }).round(3)
    cluster_stats.columns = ['ty_le_dau', 'diem_tb', 'so_lan_liet', 'so_user']
    
    # Sap xep cluster theo "ty_le_dau" giam dan -> dat ten
    cluster_sorted = cluster_stats.sort_values('ty_le_dau', ascending=False)
    
    ten_nhom = ['GIOI', 'KHA', 'TRUNG BINH', 'YEU']
    mapping = {}
    for i, (cluster_id, row) in enumerate(cluster_sorted.iterrows()):
        mapping[cluster_id] = ten_nhom[i]
    
    # Hien thi tung nhom
    for cluster_id in sorted(df['cluster'].unique()):
        ten = mapping[cluster_id]
        cluster_df = df[df['cluster'] == cluster_id]
        
        print(f"\n  🎯 NHOM {ten} (Cluster {cluster_id}):")
        print(f"     So user: {len(cluster_df)}")
        print(f"     Ty le dau TB: {cluster_df['ty_le_dau'].mean()*100:.1f}%")
        print(f"     Diem TB: {cluster_df['diem_tb'].mean():.2f}")
        print(f"     Sai cau liet TB: {cluster_df['so_lan_sai_liet'].mean():.2f} lan/user")
        print(f"     User trong nhom: {list(cluster_df['MaNguoiDung'].values)}")
    
    # 6. Luu model + scaler + mapping
    artifact = {
        'kmeans': kmeans,
        'scaler': scaler,
        'mapping': mapping,
        'features': feature_cols
    }
    path = os.path.join(MODELS_DIR, 'kmeans_phan_nhom.pkl')
    joblib.dump(artifact, path)
    print(f"\n  ✅ Da luu: {path}")
    
    return df, mapping


# ============================================================
# TEST PHAN NHOM USER
# ============================================================
def test_phan_nhom():
    print(f"\n{'=' * 60}")
    print("TEST PHAN NHOM USER")
    print('=' * 60)
    
    # Load model
    path = os.path.join(MODELS_DIR, 'kmeans_phan_nhom.pkl')
    artifact = joblib.load(path)
    kmeans = artifact['kmeans']
    scaler = artifact['scaler']
    mapping = artifact['mapping']
    features = artifact['features']
    
    # Test cho 3 user khac nhau
    df = lay_dac_trung_user()
    
    # Lay 3 user co so bai thi nhieu nhat
    df_top = df.sort_values('so_bai_thi', ascending=False).head(3)
    
    for _, row in df_top.iterrows():
        ma_user = int(row['MaNguoiDung'])
        
        # Tinh cluster
        X_new = pd.DataFrame([row[features].values], columns=features)
        X_scaled = scaler.transform(X_new)
        cluster = kmeans.predict(X_scaled)[0]
        ten_nhom = mapping[cluster]
        
        print(f"\n  User #{ma_user}:")
        print(f"     So bai thi:  {int(row['so_bai_thi'])}")
        print(f"     Ty le dau:   {row['ty_le_dau']*100:.1f}%")
        print(f"     Diem TB:     {row['diem_tb']:.2f}")
        print(f"     -> NHOM: {ten_nhom}")


# ============================================================
# MAIN
# ============================================================
def main():
    df, mapping = train_kmeans()
    test_phan_nhom()
    
    print(f"\n{'=' * 60}")
    print("HOAN TAT!")
    print('=' * 60)
    print(f"\nModel da luu: {MODELS_DIR}/kmeans_phan_nhom.pkl")


if __name__ == '__main__':
    main()