"""
Tao du lieu gia - TY LE DAU CAO ~85-90%
"""

import pyodbc
import random
from datetime import datetime, timedelta

SERVER = 'DHUY\\SQLEXPRESS'
DATABASE = 'ONTHI_BANGLAI_64130855'

SO_BAI_THI_TONG = 200
SO_NGAY_QUA_KHU = 180


def get_connection():
    conn_str = (
        f'DRIVER={{ODBC Driver 17 for SQL Server}};'
        f'SERVER={SERVER};'
        f'DATABASE={DATABASE};'
        f'Trusted_Connection=yes;'
    )
    return pyodbc.connect(conn_str)


def lay_du_lieu_co_san():
    conn = get_connection()
    cursor = conn.cursor()
    
    cursor.execute("SELECT MaNguoiDung FROM NGUOI_DUNG WHERE VaiTro = 0 OR VaiTro IS NULL")
    users = [row[0] for row in cursor.fetchall()]
    
    cursor.execute("SELECT MaCauHoi, LaCauDiemLiet FROM CAU_HOI WHERE MaHang LIKE '%A1%'")
    cauhoi_A1 = cursor.fetchall()
    
    cursor.execute("SELECT MaCauHoi, LaCauDiemLiet FROM CAU_HOI WHERE MaHang LIKE '%A2%' OR MaHang LIKE '%A,%' OR MaHang = 'A'")
    cauhoi_A = cursor.fetchall()
    
    cursor.execute("SELECT MaCauHoi, LaCauDiemLiet FROM CAU_HOI WHERE MaHang LIKE '%B1%' OR MaHang LIKE '%B,%' OR MaHang = 'B'")
    cauhoi_B = cursor.fetchall()
    
    cursor.execute("SELECT MaCauHoi, MIN(MaLuaChon) FROM LUA_CHON GROUP BY MaCauHoi")
    map_cauhoi_luachon = {row[0]: row[1] for row in cursor.fetchall()}
    
    cursor.close()
    conn.close()
    
    print(f"OK Lay du lieu: {len(users)} user, "
          f"{len(cauhoi_A1)} cau A1, {len(cauhoi_A)} cau A, {len(cauhoi_B)} cau B")
    
    return users, cauhoi_A1, cauhoi_A, cauhoi_B, map_cauhoi_luachon


def sinh_bai_thi(user_id, hang, trinh_do, thoi_diem, danh_sach_cauhoi_co_the):
    if hang == 'A1':
        tong_cau = 25
        ma_hang = 1
        diem_dat = 21
        thoi_luong_max = 19 * 60
    elif hang == 'A':
        tong_cau = 25
        ma_hang = 2
        diem_dat = 23
        thoi_luong_max = 19 * 60
    else:
        tong_cau = 30
        ma_hang = 3
        diem_dat = 27
        thoi_luong_max = 22 * 60
    
    cau_duoc_chon = random.sample(danh_sach_cauhoi_co_the, min(tong_cau, len(danh_sach_cauhoi_co_the)))
    
    chi_tiet = []
    so_cau_dung = 0
    sai_cau_diem_liet = False
    
    for ma_cauhoi, la_cau_liet in cau_duoc_chon:
        xs_dung = trinh_do + random.uniform(-0.03, 0.03)
        xs_dung = max(0, min(1, xs_dung))
        
        # KHONG bo trong nua
        dung = random.random() < xs_dung
        if dung:
            so_cau_dung += 1
        else:
            # CHI 15% nguy co sai cau diem liet
            if la_cau_liet and random.random() < 0.15:
                sai_cau_diem_liet = True
        chi_tiet.append({'MaCauHoi': ma_cauhoi, 'DungHaySai': dung})
    
    diem = float(so_cau_dung)
    ket_qua = (so_cau_dung >= diem_dat) and not sai_cau_diem_liet
    
    thoi_luong = int(thoi_luong_max * (0.5 + (1 - trinh_do) * 0.4 + random.uniform(-0.1, 0.1)))
    thoi_luong = max(180, min(thoi_luong_max, thoi_luong))
    
    thoi_diem_ket_thuc = thoi_diem + timedelta(seconds=thoi_luong)
    
    return {
        'MaNguoiDung': user_id,
        'MaHang': ma_hang,
        'TenHang': hang,
        'ThoiDiemBatDau': thoi_diem,
        'ThoiDiemKetThuc': thoi_diem_ket_thuc,
        'TongSoCau': tong_cau,
        'SoCauDung': so_cau_dung,
        'Diem': diem,
        'KetQua': ket_qua,
        'SaiCauDiemLiet': sai_cau_diem_liet,
        'ThoiLuongLamBai': thoi_luong,
        'ChiTiet': chi_tiet
    }


def main():
    print("=" * 60)
    print("BAT DAU SINH DATA GIA - TY LE DAU CAO")
    print("=" * 60)
    
    users, cauhoi_A1, cauhoi_A, cauhoi_B, map_lc = lay_du_lieu_co_san()
    
    if not users:
        print("KHONG co user nao trong DB!")
        return
    
    # ✏️ TAT CA USER deu co trinh do CAO (de dau cao)
    # 70% gioi (95-99%), 25% kha (88-95%), 5% trung binh (80-88%)
    trinh_do_users = {}
    for u in users:
        r = random.random()
        if r < 0.7:
            trinh_do_users[u] = random.uniform(0.95, 0.99)  # GIOI 95-99%
        elif r < 0.95:
            trinh_do_users[u] = random.uniform(0.88, 0.95)  # KHA 88-95%
        else:
            trinh_do_users[u] = random.uniform(0.80, 0.88)  # TRUNG BINH 80-88%
    
    conn = get_connection()
    cursor = conn.cursor()
    
    so_bai_dau = 0
    so_bai_rot = 0
    
    for i in range(SO_BAI_THI_TONG):
        user_id = random.choice(users)
        trinh_do_base = trinh_do_users[user_id]
        
        r = random.random()
        if r < 0.4:
            hang = 'A1'
            danh_sach_cau = cauhoi_A1
        elif r < 0.7:
            hang = 'A'
            danh_sach_cau = cauhoi_A
        else:
            hang = 'B'
            danh_sach_cau = cauhoi_B
        
        if not danh_sach_cau:
            continue
        
        ngay_qua_khu = random.randint(0, SO_NGAY_QUA_KHU)
        thoi_diem = datetime.now() - timedelta(days=ngay_qua_khu, 
                                                hours=random.randint(0, 23),
                                                minutes=random.randint(0, 59))
        
        # ITU dao dong (chi 5%)
        tien_bo = (SO_NGAY_QUA_KHU - ngay_qua_khu) / SO_NGAY_QUA_KHU
        trinh_do = trinh_do_base * (0.95 + 0.05 * tien_bo)
        trinh_do = max(0.1, min(1.0, trinh_do))
        
        bai = sinh_bai_thi(user_id, hang, trinh_do, thoi_diem, danh_sach_cau)
        
        cursor.execute("""
            INSERT INTO BAI_THI 
            (MaNguoiDung, MaHang, TenHang, ThoiDiemBatDau, ThoiDiemKetThuc, 
             TongSoCau, SoCauDung, Diem, KetQua, SaiCauDiemLiet, ThoiLuongLamBai)
            OUTPUT INSERTED.MaBaiThi
            VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
        """, (
            bai['MaNguoiDung'], bai['MaHang'], bai['TenHang'],
            bai['ThoiDiemBatDau'], bai['ThoiDiemKetThuc'],
            bai['TongSoCau'], bai['SoCauDung'], bai['Diem'],
            bai['KetQua'], bai['SaiCauDiemLiet'], bai['ThoiLuongLamBai']
        ))
        ma_bai_thi = cursor.fetchone()[0]
        
        for ct in bai['ChiTiet']:
            ma_lc = map_lc.get(ct['MaCauHoi'])
            
            cursor.execute("""
                INSERT INTO CHI_TIET_BAI_THI 
                (MaBaiThi, MaCauHoi, MaLuaChon, DungHaySai, ThoiGianLam)
                VALUES (?, ?, ?, ?, ?)
            """, (
                ma_bai_thi,
                ct['MaCauHoi'],
                ma_lc,
                ct['DungHaySai'],
                random.randint(10, 60)
            ))
        
        if bai['KetQua']:
            so_bai_dau += 1
        else:
            so_bai_rot += 1
        
        if (i + 1) % 20 == 0:
            print(f"  Da sinh {i + 1}/{SO_BAI_THI_TONG} bai thi...")
    
    conn.commit()
    cursor.close()
    conn.close()
    
    print("=" * 60)
    print("HOAN TAT!")
    print("=" * 60)
    print(f"Tong bai thi: {SO_BAI_THI_TONG}")
    print(f"  - Dau:  {so_bai_dau} bai ({so_bai_dau*100/SO_BAI_THI_TONG:.1f}%)")
    print(f"  - Rot:  {so_bai_rot} bai ({so_bai_rot*100/SO_BAI_THI_TONG:.1f}%)")
    print("=" * 60)


if __name__ == '__main__':
    main()