using ONTHIBANGLAIXE_64130855.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Areas.User.Controllers
{
    /// <summary>
    /// Controller cho phần Thi thử HẠNG B bên USER (đã đăng nhập)
    /// URL: /User/ThiThu_B/...
    /// 
    /// Hạng B (Luật 2024):
    /// - 600 câu hỏi tổng
    /// - Thi 30 câu / 22 phút
    /// - Đạt ≥ 27/30 và không sai câu điểm liệt
    /// </summary>
    public class ThiThu_BController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();

        // #                     TRANG CHÍNH                              #

        public ActionResult Index()
        {
            return View();
        }


        // #                    ÔN TẬP 600 CÂU                           #

        public ActionResult OnTap(string hang)
        {
            if (string.IsNullOrEmpty(hang)) hang = "B";
            ViewBag.Hang = hang;
            return View();
        }

        public ActionResult LayDanhSachCauHoi()
        {
            var list = db.Database.SqlQuery<CAU_HOI>("EXEC GET_600_CAU_B").ToList();

            var result = list.Select(x => new
            {
                MaCauHoi = x.MaCauHoi,
                NoiDung = x.NoiDung,
                HinhAnh = x.HinhAnh,
                MaChuDe = x.MaChuDe,
                LaCauDiemLiet = x.LaCauDiemLiet
            }).ToList();

            return Json(new
            {
                success = true,
                total = result.Count,
                data = result
            }, JsonRequestBehavior.AllowGet);
        }


        // #                     CÂU ĐIỂM LIỆT                          #

        public ActionResult DiemLiet(string hang)
        {
            if (string.IsNullOrEmpty(hang)) hang = "B";
            ViewBag.Hang = hang;
            return View();
        }

        public ActionResult LayCauDiemLiet(string hang)
        {
            if (string.IsNullOrEmpty(hang)) hang = "B";

            var list = db.Database.SqlQuery<CAU_HOI>("EXEC LayCauDiemLiet_B").ToList();

            var result = list.Select(x => new
            {
                MaCauHoi = x.MaCauHoi,
                NoiDung = x.NoiDung,
                HinhAnh = x.HinhAnh,
                MaChuDe = x.MaChuDe,
                LaCauDiemLiet = x.LaCauDiemLiet
            }).ToList();

            return Json(new
            {
                success = true,
                total = result.Count,
                hang = hang,
                data = result
            }, JsonRequestBehavior.AllowGet);
        }



        // ============================================================
        //  GET: /User/ThiThu_B/BatDau?hang=B
        //  ✏️ Lưu thời điểm bắt đầu vào Session
        // ============================================================
        public ActionResult BatDau(string hang)
        {
            if (string.IsNullOrEmpty(hang)) hang = "B";
            ViewBag.Hang = hang;

            if (Session["user_id"] != null)
            {
                Session["ThoiDiemBatDau_" + hang] = DateTime.Now;
            }

            return View();
        }

        public ActionResult KetQua()
        {
            return View();
        }

        public ActionResult LayDeThi()
        {
            var list = db.Database.SqlQuery<CAU_HOI>("EXEC GET_DE_THI_30_CAU_B").ToList();

            var result = list.Select(x => new
            {
                MaCauHoi = x.MaCauHoi,
                NoiDung = x.NoiDung,
                HinhAnh = x.HinhAnh,
                MaChuDe = x.MaChuDe
            }).ToList();

            return Json(new
            {
                success = true,
                total = result.Count,
                data = result
            }, JsonRequestBehavior.AllowGet);
        }

        //  POST: /User/ThiThu_B/ChamDiem
        //  ✏️ Chấm điểm + LƯU LỊCH SỬ vào DB (30 câu)
        [HttpPost]
        public ActionResult ChamDiem(string hang, List<BaiLamDto_B> baiLam, List<int> danhSachCau)
        {
            if (string.IsNullOrEmpty(hang)) hang = "B";
            if (baiLam == null) baiLam = new List<BaiLamDto_B>();
            if (danhSachCau == null) danhSachCau = new List<int>();

            int soCauDung = 0;
            int soCauSai = 0;
            bool saiCauDiemLiet = false;
            var chiTietBai = new List<object>();
            var dictTraLoi = new Dictionary<int, Tuple<int, bool>>();

            foreach (var item in baiLam)
            {
                var cauHoi = db.CAU_HOI.FirstOrDefault(c => c.MaCauHoi == item.MaCauHoi);
                if (cauHoi == null) continue;

                var paramId = new SqlParameter("@MaCauHoi", item.MaCauHoi);
                var luaChon = db.Database.SqlQuery<LUA_CHON>(
                    "EXEC GET_LuaChon @MaCauHoi", paramId
                ).ToList();

                var dapAnDung = luaChon.FirstOrDefault(l => l.LaDapAnDung == true);
                bool dung = (dapAnDung != null && item.MaLuaChonDaChon == dapAnDung.MaLuaChon);

                if (dung)
                {
                    soCauDung++;
                }
                else
                {
                    soCauSai++;
                    if (cauHoi.LaCauDiemLiet == true) saiCauDiemLiet = true;
                }

                chiTietBai.Add(new
                {
                    MaCauHoi = cauHoi.MaCauHoi,
                    NoiDung = cauHoi.NoiDung,
                    HinhAnh = cauHoi.HinhAnh,
                    LaCauDiemLiet = cauHoi.LaCauDiemLiet ?? false,
                    MaLuaChonDaChon = item.MaLuaChonDaChon,
                    MaLuaChonDung = dapAnDung != null ? dapAnDung.MaLuaChon : 0,
                    Dung = dung,
                    GiaiThich = cauHoi.GiaiThich,
                    LuaChon = luaChon.Select(o => new
                    {
                        MaLuaChon = o.MaLuaChon,
                        NoiDung = o.NoiDung,
                        LaDapAnDung = o.LaDapAnDung ?? false
                    }).ToList()
                });

                dictTraLoi[item.MaCauHoi] = Tuple.Create(item.MaLuaChonDaChon, dung);
            }

            int soCauChuaLam = 30 - baiLam.Count;
            int diemDat = 27;  // Hạng B: đạt 27/30
            bool dau = (soCauDung >= diemDat) && !saiCauDiemLiet;

            string lyDoRot = "";
            if (!dau)
            {
                if (saiCauDiemLiet) lyDoRot = "Sai câu điểm liệt";
                else lyDoRot = "Không đủ " + diemDat + "/30 câu đúng";
            }

            //  LƯU LỊCH SỬ THI vào DB (nếu user đã đăng nhập)
            int? maBaiThiMoi = null;
            if (Session["user_id"] != null)
            {
                int maNguoiDung = Convert.ToInt32(Session["user_id"]);

                DateTime thoiDiemBatDau;
                if (Session["ThoiDiemBatDau_" + hang] != null)
                    thoiDiemBatDau = (DateTime)Session["ThoiDiemBatDau_" + hang];
                else
                    thoiDiemBatDau = DateTime.Now.AddMinutes(-22);  // Hạng B = 22 phút

                DateTime thoiDiemKetThuc = DateTime.Now;
                int maHang = 3;  // B = 3
                int thoiLuong = (int)(thoiDiemKetThuc - thoiDiemBatDau).TotalSeconds;

                // 1. INSERT BAI_THI bằng EF
                var baiThi = new BAI_THI
                {
                    MaNguoiDung = maNguoiDung,
                    MaHang = maHang,
                    TenHang = hang,
                    ThoiDiemBatDau = thoiDiemBatDau,
                    ThoiDiemKetThuc = thoiDiemKetThuc,
                    TongSoCau = 30,
                    SoCauDung = soCauDung,
                    Diem = (double)soCauDung,
                    KetQua = dau,
                    SaiCauDiemLiet = saiCauDiemLiet,
                    ThoiLuongLamBai = thoiLuong
                };

                db.BAI_THI.Add(baiThi);
                db.SaveChanges();
                maBaiThiMoi = baiThi.MaBaiThi;

                // 2. INSERT 30 dòng CHI_TIET_BAI_THI - DÙNG ADO.NET TRỰC TIẾP
                string connStr = db.Database.Connection.ConnectionString;

                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    foreach (var maCauHoi in danhSachCau)
                    {
                        int? maLC = null;
                        bool? dungSai = null;

                        if (dictTraLoi.ContainsKey(maCauHoi))
                        {
                            var tl = dictTraLoi[maCauHoi];
                            maLC = tl.Item1;
                            dungSai = tl.Item2;
                        }

                        using (var cmd = new SqlCommand(
                            @"INSERT INTO CHI_TIET_BAI_THI 
                              (MaBaiThi, MaCauHoi, MaLuaChon, DungHaySai, ThoiGianLam)
                              VALUES (@p1, @p2, @p3, @p4, @p5)", conn))
                        {
                            cmd.Parameters.AddWithValue("@p1", maBaiThiMoi.Value);
                            cmd.Parameters.AddWithValue("@p2", maCauHoi);
                            cmd.Parameters.AddWithValue("@p3", (object)maLC ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@p4", (object)dungSai ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@p5", 0);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                Session.Remove("ThoiDiemBatDau_" + hang);
            }

            return Json(new
            {
                success = true,
                dau = dau,
                soCauDung = soCauDung,
                soCauSai = soCauSai,
                soCauChuaLam = soCauChuaLam,
                saiCauDiemLiet = saiCauDiemLiet,
                diemDat = diemDat,
                hang = hang,
                lyDoRot = lyDoRot,
                maBaiThi = maBaiThiMoi,
                chiTiet = chiTietBai
            });
        }


        // #                    API DÙNG CHUNG                            #

        public ActionResult LayChiTietCauHoi(int maCauHoi, string cheDo = "")
        {
            if (maCauHoi <= 0)
            {
                return Json(new { success = false, message = "Mã câu hỏi không hợp lệ" },
                            JsonRequestBehavior.AllowGet);
            }

            var cauHoi = db.CAU_HOI.FirstOrDefault(x => x.MaCauHoi == maCauHoi);
            if (cauHoi == null)
            {
                return Json(new { success = false, message = "Không tìm thấy câu hỏi" },
                            JsonRequestBehavior.AllowGet);
            }

            var paramId = new SqlParameter("@MaCauHoi", maCauHoi);
            var luaChon = db.Database.SqlQuery<LUA_CHON>(
                "EXEC GET_LuaChon @MaCauHoi", paramId
            ).ToList();

            bool laThiThu = (cheDo == "thithu");

            return Json(new
            {
                success = true,
                cauHoi = new
                {
                    MaCauHoi = cauHoi.MaCauHoi,
                    NoiDung = cauHoi.NoiDung,
                    HinhAnh = cauHoi.HinhAnh,
                    LaCauDiemLiet = laThiThu ? false : (cauHoi.LaCauDiemLiet ?? false),
                    GiaiThich = laThiThu ? null : cauHoi.GiaiThich
                },
                luaChon = luaChon.Select(o => new
                {
                    MaLuaChon = o.MaLuaChon,
                    NoiDung = o.NoiDung,
                    LaDapAnDung = laThiThu ? false : (o.LaDapAnDung ?? false)
                }).ToList()
            }, JsonRequestBehavior.AllowGet);
        }


        // #                       DISPOSE                               #

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }


    // #            DTO nhận dữ liệu bài làm từ JS                  #

    public class BaiLamDto_B
    {
        public int MaCauHoi { get; set; }
        public int MaLuaChonDaChon { get; set; }
    }
}
