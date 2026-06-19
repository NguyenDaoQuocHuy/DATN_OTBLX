"""
Phan tich sai cau cua user
- Top 10 cau user hay sai
- Chu de user yeu
- Cau diem liet hay sai
- Ty le dung theo chu de
- Cau kho nhat (tat ca user)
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
# 1. TOP CAU USER HAY SAI NHAT
# ============================================================
def top_cau_hay_sai(ma_nguoi_dung, top_n=10):
    """Tra ve top N cau user nay hay sai nhat"""
    conn = get_connection()
    
    query = """
        SELECT 
            ct.MaCauHoi,
            ch.NoiDung AS NoiDungCauHoi,
            ch.LaCauDiemLiet,
            cd.TenChuDe,
            COUNT(*) AS SoLanLam,
            SUM(CASE WHEN ct.DungHaySai = 1 THEN 1 ELSE 0 END) AS SoLanDung,
            SUM(CASE WHEN ct.DungHaySai = 0 THEN 1 ELSE 0 END) AS SoLanSai,
            CAST(SUM(CASE WHEN ct.DungHaySai = 0 THEN 1.0 ELSE 0 END) * 100 / COUNT(*) AS DECIMAL(5,2)) AS TyLeSai
        FROM CHI_TIET_BAI_THI ct
        INNER JOIN BAI_THI bt ON ct.MaBaiThi = bt.MaBaiThi
        INNER JOIN CAU_HOI ch ON ct.MaCauHoi = ch.MaCauHoi
        LEFT JOIN CHU_DE cd ON ch.MaChuDe = cd.MaChuDe
        WHERE bt.MaNguoiDung = ? 
            AND ct.DungHaySai IS NOT NULL
        GROUP BY ct.MaCauHoi, ch.NoiDung, ch.LaCauDiemLiet, cd.TenChuDe
        HAVING SUM(CASE WHEN ct.DungHaySai = 0 THEN 1 ELSE 0 END) > 0
        ORDER BY TyLeSai DESC, SoLanSai DESC
    """
    
    df = pd.read_sql(query, conn, params=[ma_nguoi_dung])
    conn.close()
    
    return df.head(top_n)


# ============================================================
# 2. CHU DE USER YEU
# ============================================================
def chu_de_yeu(ma_nguoi_dung):
    """Tra ve ty le sai theo tung chu de"""
    conn = get_connection()
    
    query = """
        SELECT 
            cd.MaChuDe,
            cd.TenChuDe,
            COUNT(*) AS TongCau,
            SUM(CASE WHEN ct.DungHaySai = 1 THEN 1 ELSE 0 END) AS SoCauDung,
            SUM(CASE WHEN ct.DungHaySai = 0 THEN 1 ELSE 0 END) AS SoCauSai,
            CAST(SUM(CASE WHEN ct.DungHaySai = 0 THEN 1.0 ELSE 0 END) * 100 / COUNT(*) AS DECIMAL(5,2)) AS TyLeSai
        FROM CHI_TIET_BAI_THI ct
        INNER JOIN BAI_THI bt ON ct.MaBaiThi = bt.MaBaiThi
        INNER JOIN CAU_HOI ch ON ct.MaCauHoi = ch.MaCauHoi
        INNER JOIN CHU_DE cd ON ch.MaChuDe = cd.MaChuDe
        WHERE bt.MaNguoiDung = ? 
            AND ct.DungHaySai IS NOT NULL
        GROUP BY cd.MaChuDe, cd.TenChuDe
        ORDER BY TyLeSai DESC
    """
    
    df = pd.read_sql(query, conn, params=[ma_nguoi_dung])
    conn.close()
    
    return df


# ============================================================
# 3. CAU DIEM LIET HAY SAI
# ============================================================
def cau_diem_liet_hay_sai(ma_nguoi_dung):
    """Cau diem liet user da tung sai"""
    conn = get_connection()
    
    query = """
        SELECT 
            ct.MaCauHoi,
            ch.NoiDung,
            cd.TenChuDe,
            COUNT(*) AS SoLanLam,
            SUM(CASE WHEN ct.DungHaySai = 0 THEN 1 ELSE 0 END) AS SoLanSai
        FROM CHI_TIET_BAI_THI ct
        INNER JOIN BAI_THI bt ON ct.MaBaiThi = bt.MaBaiThi
        INNER JOIN CAU_HOI ch ON ct.MaCauHoi = ch.MaCauHoi
        LEFT JOIN CHU_DE cd ON ch.MaChuDe = cd.MaChuDe
        WHERE bt.MaNguoiDung = ? 
            AND ch.LaCauDiemLiet = 1
            AND ct.DungHaySai = 0
        GROUP BY ct.MaCauHoi, ch.NoiDung, cd.TenChuDe
        ORDER BY SoLanSai DESC
    """
    
    df = pd.read_sql(query, conn, params=[ma_nguoi_dung])
    conn.close()
    
    return df


# ============================================================
# 4. CAU KHO NHAT TOAN HE THONG (so sanh tham khao)
# ============================================================
def cau_kho_nhat_he_thong(top_n=10):
    """Cau ma TAT CA user hay sai nhat"""
    conn = get_connection()
    
    query = """
        SELECT TOP (?)
            ct.MaCauHoi,
            ch.NoiDung,
            cd.TenChuDe,
            COUNT(*) AS TongLanLam,
            SUM(CASE WHEN ct.DungHaySai = 0 THEN 1 ELSE 0 END) AS SoLanSai,
            CAST(SUM(CASE WHEN ct.DungHaySai = 0 THEN 1.0 ELSE 0 END) * 100 / COUNT(*) AS DECIMAL(5,2)) AS TyLeSai
        FROM CHI_TIET_BAI_THI ct
        INNER JOIN CAU_HOI ch ON ct.MaCauHoi = ch.MaCauHoi
        LEFT JOIN CHU_DE cd ON ch.MaChuDe = cd.MaChuDe
        WHERE ct.DungHaySai IS NOT NULL
        GROUP BY ct.MaCauHoi, ch.NoiDung, cd.TenChuDe
        HAVING COUNT(*) >= 5
        ORDER BY TyLeSai DESC
    """
    
    df = pd.read_sql(query, conn, params=[top_n])
    conn.close()
    
    return df


# ============================================================
# 5. THONG KE TONG QUAN CUA USER
# ============================================================
def thong_ke_tong_quan(ma_nguoi_dung):
    """Tong quan: tong bai thi, ty le dau, diem TB, thoi gian TB"""
    conn = get_connection()
    
    query = """
        SELECT 
            COUNT(*) AS TongBaiThi,
            SUM(CASE WHEN KetQua = 1 THEN 1 ELSE 0 END) AS SoBaiDau,
            SUM(CASE WHEN KetQua = 0 THEN 1 ELSE 0 END) AS SoBaiRot,
            CAST(AVG(CAST(Diem AS FLOAT)) AS DECIMAL(5,2)) AS DiemTrungBinh,
            CAST(AVG(CAST(ThoiLuongLamBai AS FLOAT)) AS INT) AS ThoiLuongTB
        FROM BAI_THI
        WHERE MaNguoiDung = ?
    """
    
    df = pd.read_sql(query, conn, params=[ma_nguoi_dung])
    conn.close()
    
    return df.iloc[0].to_dict()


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
    print(f"PHAN TICH SAI CAU CHO USER #{MA_USER}")
    print("=" * 70)
    
    # 1. Tong quan
    print("\n📊 TONG QUAN:")
    print("-" * 70)
    tq = thong_ke_tong_quan(MA_USER)
    if tq['TongBaiThi'] and tq['TongBaiThi'] > 0:
        print(f"  Tong bai thi:      {tq['TongBaiThi']}")
        print(f"  Dau:               {tq['SoBaiDau']} bai")
        print(f"  Rot:               {tq['SoBaiRot']} bai")
        print(f"  Diem trung binh:   {tq['DiemTrungBinh']}")
        print(f"  Thoi luong TB:     {tq['ThoiLuongTB']} giay")
    else:
        print(f"  User #{MA_USER} chua co bai thi nao!")
        return
    
    # 2. Top cau hay sai
    print("\n❌ TOP 10 CAU HAY SAI NHAT:")
    print("-" * 70)
    df_sai = top_cau_hay_sai(MA_USER, top_n=10)
    if len(df_sai) > 0:
        for i, row in df_sai.iterrows():
            liet = "🔴 LIET" if row['LaCauDiemLiet'] else ""
            cau = row['NoiDungCauHoi'][:60] + "..." if len(str(row['NoiDungCauHoi'])) > 60 else row['NoiDungCauHoi']
            print(f"  #{row['MaCauHoi']:>4} | Sai {row['SoLanSai']}/{row['SoLanLam']} lan ({row['TyLeSai']}%) {liet}")
            print(f"         {cau}")
    else:
        print("  Chua sai cau nao!")
    
    # 3. Chu de yeu
    print("\n📚 CHU DE YEU (ty le sai cao):")
    print("-" * 70)
    df_cd = chu_de_yeu(MA_USER)
    if len(df_cd) > 0:
        for i, row in df_cd.iterrows():
            bar = "█" * int(row['TyLeSai'] / 5)
            print(f"  CD{row['MaChuDe']}. {row['TenChuDe'][:30]:<30} {row['TyLeSai']:>5}% {bar}")
            print(f"       Dung: {row['SoCauDung']}/{row['TongCau']}")
    
    # 4. Cau diem liet hay sai
    print("\n🚨 CAU DIEM LIET DA TUNG SAI:")
    print("-" * 70)
    df_liet = cau_diem_liet_hay_sai(MA_USER)
    if len(df_liet) > 0:
        for i, row in df_liet.head(5).iterrows():
            cau = row['NoiDung'][:60] + "..." if len(str(row['NoiDung'])) > 60 else row['NoiDung']
            print(f"  #{row['MaCauHoi']:>4} | Sai {row['SoLanSai']} lan")
            print(f"         {cau}")
    else:
        print("  Chua sai cau diem liet nao - QUA TOT!")
    
    # 5. Cau kho nhat he thong (tham khao)
    print("\n🌟 CAU KHO NHAT (TAT CA USER) - de tham khao:")
    print("-" * 70)
    df_kho = cau_kho_nhat_he_thong(top_n=5)
    for i, row in df_kho.iterrows():
        cau = row['NoiDung'][:60] + "..." if len(str(row['NoiDung'])) > 60 else row['NoiDung']
        print(f"  #{row['MaCauHoi']:>4} | Ty le sai: {row['TyLeSai']}% ({row['SoLanSai']}/{row['TongLanLam']})")
        print(f"         {cau}")
    
    print("\n" + "=" * 70)
    print("HOAN TAT PHAN TICH!")
    print("=" * 70)


if __name__ == '__main__':
    main()