"""
Content-based Filtering: Goi y cau hoi can on lai
Logic 3 muc uu tien:
  1. Cao nhat: Cau diem liet user da tung sai
  2. Vua:      Cau user hay sai (>50% sai)
  3. Thap:     Cau chu de yeu user CHUA lam (de mo rong kien thuc)
"""

import pyodbc
import pandas as pd

SERVER = 'DHUY\\SQLEXPRESS'
DATABASE = 'ONTHI_BANGLAI_64130855'


def get_connection():
    conn_str = (
        f'DRIVER={{ODBC Driver 17 for SQL Server}};'
        f'SERVER={SERVER};'
        f'DATABASE={DATABASE};'
        f'Trusted_Connection=yes;'
    )
    return pyodbc.connect(conn_str)


# ============================================================
# 1. CAU DIEM LIET USER DA TUNG SAI (uu tien cao nhat)
# ============================================================
def lay_cau_liet_da_sai(ma_user, limit=20):
    """Cau diem liet user da tung sai it nhat 1 lan"""
    conn = get_connection()
    
    query = """
        SELECT 
            ct.MaCauHoi,
            ch.NoiDung AS NoiDungCauHoi,
            ch.HinhAnh,
            cd.MaChuDe,
            cd.TenChuDe,
            COUNT(*) AS SoLanLam,
            SUM(CASE WHEN ct.DungHaySai = 0 THEN 1 ELSE 0 END) AS SoLanSai,
            CAST(SUM(CASE WHEN ct.DungHaySai = 0 THEN 1.0 ELSE 0 END) * 100 
                / NULLIF(COUNT(*), 0) AS DECIMAL(5,2)) AS TyLeSai,
            100 AS DiemUuTien
        FROM CHI_TIET_BAI_THI ct
        INNER JOIN BAI_THI bt ON ct.MaBaiThi = bt.MaBaiThi
        INNER JOIN CAU_HOI ch ON ct.MaCauHoi = ch.MaCauHoi
        LEFT JOIN CHU_DE cd ON ch.MaChuDe = cd.MaChuDe
        WHERE bt.MaNguoiDung = ?
            AND ch.LaCauDiemLiet = 1
            AND ct.DungHaySai = 0
        GROUP BY ct.MaCauHoi, ch.NoiDung, ch.HinhAnh, cd.MaChuDe, cd.TenChuDe
        ORDER BY SoLanSai DESC, TyLeSai DESC
    """
    
    df = pd.read_sql(query, conn, params=[ma_user])
    conn.close()
    
    df['LoaiGoiY'] = 'CAU_LIET'
    return df.head(limit)


# ============================================================
# 2. CAU USER HAY SAI (uu tien vua)
# ============================================================
def lay_cau_hay_sai(ma_user, limit=20):
    """Cau user lam nhieu lan nhung ty le sai cao (>= 50%)"""
    conn = get_connection()
    
    query = """
        SELECT 
            ct.MaCauHoi,
            ch.NoiDung AS NoiDungCauHoi,
            ch.HinhAnh,
            ch.LaCauDiemLiet,
            cd.MaChuDe,
            cd.TenChuDe,
            COUNT(*) AS SoLanLam,
            SUM(CASE WHEN ct.DungHaySai = 0 THEN 1 ELSE 0 END) AS SoLanSai,
            CAST(SUM(CASE WHEN ct.DungHaySai = 0 THEN 1.0 ELSE 0 END) * 100 
                / NULLIF(COUNT(*), 0) AS DECIMAL(5,2)) AS TyLeSai,
            70 AS DiemUuTien
        FROM CHI_TIET_BAI_THI ct
        INNER JOIN BAI_THI bt ON ct.MaBaiThi = bt.MaBaiThi
        INNER JOIN CAU_HOI ch ON ct.MaCauHoi = ch.MaCauHoi
        LEFT JOIN CHU_DE cd ON ch.MaChuDe = cd.MaChuDe
        WHERE bt.MaNguoiDung = ?
            AND ct.DungHaySai IS NOT NULL
            AND (ch.LaCauDiemLiet = 0 OR ch.LaCauDiemLiet IS NULL)
        GROUP BY ct.MaCauHoi, ch.NoiDung, ch.HinhAnh, ch.LaCauDiemLiet, cd.MaChuDe, cd.TenChuDe
        HAVING SUM(CASE WHEN ct.DungHaySai = 0 THEN 1 ELSE 0 END) > 0
        ORDER BY TyLeSai DESC, SoLanSai DESC
    """
    
    df = pd.read_sql(query, conn, params=[ma_user])
    conn.close()
    
    df['LoaiGoiY'] = 'HAY_SAI'
    return df.head(limit)


# ============================================================
# 3. CAU CHU DE YEU USER CHUA LAM (uu tien thap)
# ============================================================
def lay_cau_chude_yeu_chua_lam(ma_user, limit=20):
    """Cau thuoc chu de user yeu nhung chua lam bao gio"""
    conn = get_connection()
    
    chude_query = """
        SELECT TOP 3
            cd.MaChuDe,
            cd.TenChuDe,
            CAST(SUM(CASE WHEN ct.DungHaySai = 0 THEN 1.0 ELSE 0 END) * 100 
                / NULLIF(COUNT(*), 0) AS DECIMAL(5,2)) AS TyLeSai
        FROM CHI_TIET_BAI_THI ct
        INNER JOIN BAI_THI bt ON ct.MaBaiThi = bt.MaBaiThi
        INNER JOIN CAU_HOI ch ON ct.MaCauHoi = ch.MaCauHoi
        INNER JOIN CHU_DE cd ON ch.MaChuDe = cd.MaChuDe
        WHERE bt.MaNguoiDung = ?
            AND ct.DungHaySai IS NOT NULL
        GROUP BY cd.MaChuDe, cd.TenChuDe
        HAVING COUNT(*) >= 3
        ORDER BY TyLeSai DESC
    """
    
    df_chude = pd.read_sql(chude_query, conn, params=[ma_user])
    
    if len(df_chude) == 0:
        conn.close()
        return pd.DataFrame()
    
    ma_chude_yeu = df_chude['MaChuDe'].tolist()
    placeholders = ','.join(['?'] * len(ma_chude_yeu))
    
    cau_query = f"""
        SELECT 
            ch.MaCauHoi,
            ch.NoiDung AS NoiDungCauHoi,
            ch.HinhAnh,
            ch.LaCauDiemLiet,
            cd.MaChuDe,
            cd.TenChuDe,
            0 AS SoLanLam,
            0 AS SoLanSai,
            0.0 AS TyLeSai,
            40 AS DiemUuTien
        FROM CAU_HOI ch
        INNER JOIN CHU_DE cd ON ch.MaChuDe = cd.MaChuDe
        WHERE ch.MaChuDe IN ({placeholders})
            AND ch.MaCauHoi NOT IN (
                SELECT DISTINCT ct.MaCauHoi
                FROM CHI_TIET_BAI_THI ct
                INNER JOIN BAI_THI bt ON ct.MaBaiThi = bt.MaBaiThi
                WHERE bt.MaNguoiDung = ?
            )
    """
    
    params = ma_chude_yeu + [ma_user]
    df_cau = pd.read_sql(cau_query, conn, params=params)
    conn.close()
    
    df_cau['LoaiGoiY'] = 'CHUDE_YEU'
    return df_cau.sample(n=min(limit, len(df_cau))) if len(df_cau) > 0 else df_cau


# ============================================================
# GOP TAT CA + RANKING
# ============================================================
def goi_y_cau_hoi(ma_user, top_n=10):
    """
    Goi y top_n cau cho user, da xep theo do uu tien
    Returns: DataFrame cac cau goi y
    """
    df1 = lay_cau_liet_da_sai(ma_user, limit=15)
    df2 = lay_cau_hay_sai(ma_user, limit=15)
    df3 = lay_cau_chude_yeu_chua_lam(ma_user, limit=10)
    
    cols_chung = ['MaCauHoi', 'NoiDungCauHoi', 'HinhAnh', 'MaChuDe', 'TenChuDe',
                  'SoLanLam', 'SoLanSai', 'TyLeSai', 'DiemUuTien', 'LoaiGoiY']
    
    if 'LaCauDiemLiet' not in df1.columns:
        df1['LaCauDiemLiet'] = 1
    if 'LaCauDiemLiet' not in df3.columns:
        df3['LaCauDiemLiet'] = 0
    
    cols_full = cols_chung + ['LaCauDiemLiet']
    
    df_all = pd.concat([
        df1[cols_full] if len(df1) > 0 else pd.DataFrame(columns=cols_full),
        df2[cols_full] if len(df2) > 0 else pd.DataFrame(columns=cols_full),
        df3[cols_full] if len(df3) > 0 else pd.DataFrame(columns=cols_full),
    ], ignore_index=True)
    
    if len(df_all) == 0:
        return df_all
    
    df_all = df_all.sort_values('DiemUuTien', ascending=False)
    df_all = df_all.drop_duplicates(subset=['MaCauHoi'], keep='first')
    
    df_all = df_all.sort_values(
        by=['DiemUuTien', 'TyLeSai', 'SoLanSai'],
        ascending=[False, False, False]
    )
    
    return df_all.head(top_n)


# ============================================================
# MAIN - Test
# ============================================================
def main():
    # Tu dong lay user co nhieu bai thi nhat de test
    conn = get_connection()
    df_user = pd.read_sql("""
        SELECT TOP 1 MaNguoiDung, COUNT(*) AS SoBai 
        FROM BAI_THI 
        GROUP BY MaNguoiDung 
        ORDER BY SoBai DESC
    """, conn)
    conn.close()
    
    if len(df_user) == 0:
        print("Khong co user nao co bai thi!")
        return
    
    MA_USER = int(df_user.iloc[0]['MaNguoiDung'])
    
    print("=" * 70)
    print(f"GOI Y CAU HOI ON TAP CHO USER #{MA_USER}")
    print("Thuat toan: Content-based Filtering")
    print("=" * 70)
    
    df = goi_y_cau_hoi(MA_USER, top_n=10)
    
    if len(df) == 0:
        print("\n  User chua co du lieu de goi y!")
        return
    
    print(f"\n📋 GOI Y {len(df)} CAU NEN ON LAI:")
    print('-' * 70)
    
    loai_map = {
        'CAU_LIET': '🔴 Cau liet tung sai',
        'HAY_SAI': '🟡 Hay sai',
        'CHUDE_YEU': '🟢 Chu de yeu (chua lam)'
    }
    
    for i, row in df.iterrows():
        loai = loai_map.get(row['LoaiGoiY'], row['LoaiGoiY'])
        cau = str(row['NoiDungCauHoi'])
        cau = cau[:65] + "..." if len(cau) > 65 else cau
        
        print(f"\n  #{row['MaCauHoi']:>4} | {loai} | Uu tien: {row['DiemUuTien']}")
        print(f"         {cau}")
        if row['LoaiGoiY'] != 'CHUDE_YEU':
            print(f"         Sai {row['SoLanSai']}/{row['SoLanLam']} lan ({row['TyLeSai']}%)")
        if row['TenChuDe']:
            print(f"         Chu de: {row['TenChuDe']}")
    
    print("\n" + "=" * 70)
    print("THONG KE LOAI GOI Y:")
    print('-' * 70)
    thong_ke = df['LoaiGoiY'].value_counts()
    for loai, count in thong_ke.items():
        print(f"  {loai_map.get(loai, loai):<35} {count} cau")
    
    print("\n" + "=" * 70)
    print("HOAN TAT!")
    print("=" * 70)


if __name__ == '__main__':
    main()