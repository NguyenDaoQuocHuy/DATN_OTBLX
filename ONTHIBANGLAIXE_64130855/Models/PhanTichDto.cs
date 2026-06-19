using System.Collections.Generic;

namespace ONTHIBANGLAIXE_64130855.Models
{
    // ROOT - JSON tu API /api/tong-hop/{ma_user}
    public class PhanTichTongHopDto
    {
        public int ma_user { get; set; }
        public string ho_ten { get; set; }
        public string hang_default { get; set; }
        public PhanTichDto phan_tich { get; set; }
        public DuDoanDauRotDto du_doan_dau_rot { get; set; }
        public DuDoanDiemDto du_doan_diem { get; set; }
        public PhanNhomDto phan_nhom { get; set; }
        public List<GoiYCauDto> goi_y_cau { get; set; }
    }

    // 1. PHAN TICH (tong quan + chu de yeu)
    public class PhanTichDto
    {
        public int tong_bai_thi { get; set; }
        public int so_bai_dau { get; set; }
        public int so_bai_rot { get; set; }
        public double ty_le_dau { get; set; }
        public double diem_trung_binh { get; set; }
        public int thoi_luong_tb { get; set; }
        public List<ChuDeYeuDto> chu_de_yeu { get; set; }
    }

    public class ChuDeYeuDto
    {
        public int ma_chu_de { get; set; }
        public string ten_chu_de { get; set; }
        public int tong_cau { get; set; }
        public int so_cau_dung { get; set; }
        public double ty_le_sai { get; set; }
    }

    // 2. DU DOAN DAU/ROT (Random Forest)
    public class DuDoanDauRotDto
    {
        public string hang { get; set; }
        public string ket_qua { get; set; }       // "DAU" hoac "ROT"
        public double do_tin_cay { get; set; }    // 0-100 (%)
        public int so_bai_lich_su { get; set; }
    }

    // 3. DU DOAN DIEM (Linear Regression)

    public class DuDoanDiemDto
    {
        public string hang { get; set; }
        public double diem_du_doan { get; set; }
        public int tong_cau { get; set; }
    }

    // 4. PHAN NHOM (K-Means)
    public class PhanNhomDto
    {
        public string nhom { get; set; }          // "GIOI" | "KHA" | "TRUNG BINH" | "YEU"
        public int cluster_id { get; set; }
    }

    // 5. GOI Y CAU (Content-based)
    public class GoiYCauDto
    {
        public int ma_cau_hoi { get; set; }
        public string noi_dung { get; set; }
        public string ten_chu_de { get; set; }
        public bool la_cau_liet { get; set; }
        public int so_lan_sai { get; set; }
        public int uu_tien { get; set; }
    }
}