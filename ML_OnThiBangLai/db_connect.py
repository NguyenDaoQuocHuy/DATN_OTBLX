import pyodbc

# ============================================================
# Cấu hình kết nối SQL Server
# ============================================================
SERVER   = 'DHUY\\SQLEXPRESS'         # ⚠️ Sửa đúng tên server của bạn
DATABASE = 'ONTHI_BANGLAI_64130855'   # Tên database
# Nếu dùng SQL Authentication, điền:
# USERNAME = 'sa'
# PASSWORD = 'your_password'


def get_connection():
    """Tạo kết nối tới SQL Server (Windows Authentication)"""
    conn_str = (
        f'DRIVER={{ODBC Driver 17 for SQL Server}};'
        f'SERVER={SERVER};'
        f'DATABASE={DATABASE};'
        f'Trusted_Connection=yes;'  # Windows Auth
    )
    return pyodbc.connect(conn_str)


def test_connection():
    """Test kết nối và đếm số bài thi"""
    try:
        conn = get_connection()
        cursor = conn.cursor()
        
        # Đếm số dòng trong các bảng
        cursor.execute("SELECT COUNT(*) FROM BAI_THI")
        so_bai_thi = cursor.fetchone()[0]
        
        cursor.execute("SELECT COUNT(*) FROM CAU_HOI")
        so_cau_hoi = cursor.fetchone()[0]
        
        cursor.execute("SELECT COUNT(*) FROM NGUOI_DUNG")
        so_user = cursor.fetchone()[0]
        
        cursor.execute("SELECT COUNT(*) FROM CHI_TIET_BAI_THI")
        so_chi_tiet = cursor.fetchone()[0]
        
        print("=" * 50)
        print("✅ KẾT NỐI THÀNH CÔNG!")
        print("=" * 50)
        print(f"Server:   {SERVER}")
        print(f"Database: {DATABASE}")
        print("-" * 50)
        print(f"Số NGUOI_DUNG:        {so_user}")
        print(f"Số CAU_HOI:           {so_cau_hoi}")
        print(f"Số BAI_THI:           {so_bai_thi}")
        print(f"Số CHI_TIET_BAI_THI:  {so_chi_tiet}")
        print("=" * 50)
        
        cursor.close()
        conn.close()
        return True
        
    except Exception as ex:
        print("=" * 50)
        print("❌ KẾT NỐI THẤT BẠI!")
        print("=" * 50)
        print(f"Lỗi: {ex}")
        return False


if __name__ == '__main__':
    test_connection()