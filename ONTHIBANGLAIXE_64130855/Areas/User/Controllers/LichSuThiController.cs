using ONTHIBANGLAIXE_64130855.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Areas.User.Controllers
{
    /// <summary>
    /// Controller xem lịch sử thi của USER (đã đăng nhập)
    /// URL: /User/LichSu/...
    /// 
    /// - Index: danh sách tất cả bài thi của user đang đăng nhập
    /// - ChiTiet: xem chi tiết 1 bài thi (30 câu kèm đáp án + giải thích)
    /// </summary>
    /// USER
    public class LichSuThiController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();

        //  GET: /User/LichSu
        //  Hiển thị danh sách tất cả bài thi của user đang đăng nhập
        public ActionResult Index()
        {
            // Kiểm tra đăng nhập
            if (Session["user_id"] == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            int maNguoiDung = Convert.ToInt32(Session["user_id"]);
            ViewBag.MaNguoiDung = maNguoiDung;
            ViewBag.HoTen = Session["ho_ten"];

            return View();
        }

        //  API: GET /User/LichSu/LayLichSu
        //  Trả về danh sách bài thi của user đang đăng nhập (JSON)
        public ActionResult LayLichSu()
        {
            if (Session["user_id"] == null)
            {
                return Json(new { success = false, message = "Chưa đăng nhập" },
                            JsonRequestBehavior.AllowGet);
            }

            int maNguoiDung = Convert.ToInt32(Session["user_id"]);
            var paramUser = new SqlParameter("@MaNguoiDung", maNguoiDung);

            var list = db.Database.SqlQuery<LichSuDto>(
                "EXEC GET_LICH_SU_USER @MaNguoiDung", paramUser
            ).ToList();

            // Tính thống kê tổng quan
            int tongBai = list.Count;
            int soBaiDau = list.Count(b => b.KetQua == true);
            double tyLeDau = (tongBai > 0) ? Math.Round((double)soBaiDau / tongBai * 100, 1) : 0;

            // Hạng thường thi (xuất hiện nhiều nhất)
            string hangThuongThi = list
                .GroupBy(b => b.TenHang)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? "--";

            return Json(new
            {
                success = true,
                tongBai = tongBai,
                soBaiDau = soBaiDau,
                tyLeDau = tyLeDau,
                hangThuongThi = hangThuongThi,
                data = list
            }, JsonRequestBehavior.AllowGet);
        }

        //  GET: /User/LichSu/ChiTiet/12
        //  Hiển thị chi tiết 1 bài thi (30 câu kèm đáp án user chọn)
        public ActionResult ChiTiet(int id)
        {
            if (Session["user_id"] == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            if (id <= 0) return RedirectToAction("Index");

            int maNguoiDung = Convert.ToInt32(Session["user_id"]);

            // Lấy thông tin bài thi
            var baiThi = db.BAI_THI.FirstOrDefault(b => b.MaBaiThi == id);
            if (baiThi == null) return RedirectToAction("Index");

            // ✏️ Bảo mật: chỉ chủ bài thi mới được xem
            if (baiThi.MaNguoiDung != maNguoiDung)
            {
                return new HttpStatusCodeResult(403, "Bạn không có quyền xem bài thi này");
            }

            // Tên hạng (đã có sẵn trong cột)
            ViewBag.MaBaiThi = baiThi.MaBaiThi;
            ViewBag.TenHang = baiThi.TenHang;
            ViewBag.ThoiDiemBatDau = baiThi.ThoiDiemBatDau;
            ViewBag.ThoiDiemKetThuc = baiThi.ThoiDiemKetThuc;
            ViewBag.TongSoCau = baiThi.TongSoCau;
            ViewBag.SoCauDung = baiThi.SoCauDung;
            ViewBag.KetQua = baiThi.KetQua;
            ViewBag.SaiCauDiemLiet = baiThi.SaiCauDiemLiet;
            ViewBag.ThoiLuong = baiThi.ThoiLuongLamBai ?? 0;

            return View();
        }

        public ActionResult LayChiTiet(int maBaiThi)
        {
            if (Session["user_id"] == null)
            {
                return Json(new { success = false, message = "Chưa đăng nhập" },
                            JsonRequestBehavior.AllowGet);
            }

            if (maBaiThi <= 0)
            {
                return Json(new { success = false, message = "Mã bài thi không hợp lệ" },
                            JsonRequestBehavior.AllowGet);
            }

            int maNguoiDung = Convert.ToInt32(Session["user_id"]);

            // Bảo mật: chỉ chủ bài thi mới được xem
            var baiThi = db.BAI_THI.FirstOrDefault(b => b.MaBaiThi == maBaiThi);
            if (baiThi == null || baiThi.MaNguoiDung != maNguoiDung)
            {
                return Json(new { success = false, message = "Không tìm thấy bài thi" },
                            JsonRequestBehavior.AllowGet);
            }

            // Lấy chi tiết qua SP
            var paramBaiThi = new SqlParameter("@MaBaiThi", maBaiThi);
            var dsCauHoi = db.Database.SqlQuery<ChiTietBaiThiDto>(
                "EXEC GET_CHI_TIET_BAI_THI @MaBaiThi", paramBaiThi
            ).ToList();

            // Với mỗi câu, lấy thêm danh sách lựa chọn
            var ketQua = new List<object>();
            foreach (var ct in dsCauHoi)
            {
                var paramCH = new SqlParameter("@MaCauHoi", ct.MaCauHoi);
                var luaChon = db.Database.SqlQuery<LUA_CHON>(
                    "EXEC GET_LuaChon @MaCauHoi", paramCH
                ).ToList();

                ketQua.Add(new
                {
                    MaChiTiet = ct.MaChiTiet,
                    MaCauHoi = ct.MaCauHoi,
                    NoiDungCauHoi = ct.NoiDungCauHoi,
                    HinhAnh = ct.HinhAnh,
                    LaCauDiemLiet = ct.LaCauDiemLiet ?? false,
                    GiaiThich = ct.GiaiThich,
                    MaChuDe = ct.MaChuDe,
                    TenChuDe = ct.TenChuDe,
                    MaLuaChonDaChon = ct.MaLuaChonDaChon,
                    DungHaySai = ct.DungHaySai,
                    LuaChon = luaChon.Select(o => new
                    {
                        MaLuaChon = o.MaLuaChon,
                        NoiDung = o.NoiDung,
                        LaDapAnDung = o.LaDapAnDung ?? false
                    }).ToList()
                });
            }

            return Json(new
            {
                success = true,
                total = ketQua.Count,
                data = ketQua
            }, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}