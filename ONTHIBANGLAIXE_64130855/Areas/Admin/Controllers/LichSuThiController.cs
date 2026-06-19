using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using System.Configuration;

namespace ONTHIBANGLAIXE_64130855.Areas.Admin.Controllers
{
    public class LichSuThiController : Controller
    {
        // GET: Admin/LichSuThi
        public ActionResult Index(string hang, int? ketQua, string timKiem,
                                  DateTime? ngayTu, DateTime? ngayDen,
                                  int trangSo = 1)
        {
            // Kiem tra quyen admin
            if (Session["user_id"] == null || Convert.ToInt32(Session["vai_tro"]) != 1)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            const int KICH_THUOC = 10;

            var danhSach = new List<LichSuItem>();
            int tongDong = 0;
            var thongKe = new ThongKeDto();

            string connStr = ConfigurationManager.ConnectionStrings["ONTHI_BANGLAI_64130855Entities"].ConnectionString;

            // Neu connection string co dang EF metadata, lay phan provider connection string
            if (connStr.Contains("provider connection string"))
            {
                int start = connStr.IndexOf("provider connection string=\"") + "provider connection string=\"".Length;
                int end = connStr.LastIndexOf("\"");
                connStr = connStr.Substring(start, end - start).Replace("&quot;", "\"");
            }

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand("GET_LICH_SU_TAT_CA", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TenHang", string.IsNullOrEmpty(hang) ? (object)DBNull.Value : hang);
                cmd.Parameters.AddWithValue("@KetQua", ketQua.HasValue ? (object)ketQua.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@TimKiem", string.IsNullOrEmpty(timKiem) ? (object)DBNull.Value : timKiem);
                cmd.Parameters.AddWithValue("@NgayTu", ngayTu.HasValue ? (object)ngayTu.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@NgayDen", ngayDen.HasValue ? (object)ngayDen.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@TrangSo", trangSo);
                cmd.Parameters.AddWithValue("@KichThuoc", KICH_THUOC);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    // RESULTSET 1: TotalRows
                    if (reader.Read())
                    {
                        tongDong = Convert.ToInt32(reader["TotalRows"]);
                    }
                    reader.NextResult();

                    // RESULTSET 2: Danh sach bai thi
                    while (reader.Read())
                    {
                        danhSach.Add(new LichSuItem
                        {
                            MaBaiThi = Convert.ToInt32(reader["MaBaiThi"]),
                            MaNguoiDung = Convert.ToInt32(reader["MaNguoiDung"]),
                            HoTen = reader["HoTen"]?.ToString() ?? "",
                            Email = reader["Email"]?.ToString() ?? "",
                            TenHang = reader["TenHang"]?.ToString() ?? "",
                            TongSoCau = Convert.ToInt32(reader["TongSoCau"]),
                            SoCauDung = Convert.ToInt32(reader["SoCauDung"]),
                            Diem = Convert.ToDouble(reader["Diem"]),
                            KetQua = Convert.ToBoolean(reader["KetQua"]),
                            SaiCauDiemLiet = Convert.ToBoolean(reader["SaiCauDiemLiet"]),
                            ThoiLuongLamBai = Convert.ToInt32(reader["ThoiLuongLamBai"]),
                            ThoiDiemBatDau = Convert.ToDateTime(reader["ThoiDiemBatDau"])
                        });
                    }
                    reader.NextResult();

                    // RESULTSET 3: Thong ke
                    if (reader.Read())
                    {
                        thongKe.TongBaiThi = Convert.ToInt32(reader["TongBaiThi"]);
                        thongKe.SoDau = Convert.ToInt32(reader["SoDau"]);
                        thongKe.SoRot = Convert.ToInt32(reader["SoRot"]);
                        thongKe.SoUserThi = Convert.ToInt32(reader["SoUserThi"]);
                        thongKe.DiemTB = reader["DiemTB"] != DBNull.Value
                            ? Convert.ToDouble(reader["DiemTB"]) : 0;
                    }
                }
            }

            // Truyen ra View
            ViewBag.DanhSach = danhSach;
            ViewBag.ThongKe = thongKe;
            ViewBag.TongDong = tongDong;
            ViewBag.TrangSo = trangSo;
            ViewBag.KichThuoc = KICH_THUOC;
            ViewBag.TongTrang = (int)Math.Ceiling((double)tongDong / KICH_THUOC);

            // Giu lai cac filter
            ViewBag.Hang = hang;
            ViewBag.KetQua = ketQua;
            ViewBag.TimKiem = timKiem;
            ViewBag.NgayTu = ngayTu;
            ViewBag.NgayDen = ngayDen;

            return View();
        }
    }

    // ============== DTO ==============
    public class LichSuItem
    {
        public int MaBaiThi { get; set; }
        public int MaNguoiDung { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string TenHang { get; set; }
        public int TongSoCau { get; set; }
        public int SoCauDung { get; set; }
        public double Diem { get; set; }
        public bool KetQua { get; set; }
        public bool SaiCauDiemLiet { get; set; }
        public int ThoiLuongLamBai { get; set; }
        public DateTime ThoiDiemBatDau { get; set; }
    }

    public class ThongKeDto
    {
        public int TongBaiThi { get; set; }
        public int SoDau { get; set; }
        public int SoRot { get; set; }
        public int SoUserThi { get; set; }
        public double DiemTB { get; set; }
    }
}
