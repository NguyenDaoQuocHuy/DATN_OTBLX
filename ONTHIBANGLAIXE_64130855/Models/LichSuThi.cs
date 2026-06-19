using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ONTHIBANGLAIXE_64130855.Models
{
    public class LichSuDto
    {
        public int MaBaiThi { get; set; }
        public int MaNguoiDung { get; set; }
        public int? MaHang { get; set; }
        public string TenHang { get; set; }
        public DateTime? ThoiDiemBatDau { get; set; }
        public DateTime? ThoiDiemKetThuc { get; set; }
        public int? TongSoCau { get; set; }
        public int? SoCauDung { get; set; }
        public double? Diem { get; set; }
        public bool? KetQua { get; set; }
        public bool? SaiCauDiemLiet { get; set; }
        public int? ThoiLuongLamBai { get; set; }
    }


    public class ChiTietBaiThiDto
    {
        public int MaChiTiet { get; set; }
        public int MaBaiThi { get; set; }
        public int MaCauHoi { get; set; }
        public int? MaLuaChonDaChon { get; set; }
        public bool? DungHaySai { get; set; }
        public int? ThoiGianLam { get; set; }
        public string NoiDungCauHoi { get; set; }
        public string HinhAnh { get; set; }
        public bool? LaCauDiemLiet { get; set; }
        public string GiaiThich { get; set; }
        public int? MaChuDe { get; set; }
        public string TenChuDe { get; set; }
    }
}