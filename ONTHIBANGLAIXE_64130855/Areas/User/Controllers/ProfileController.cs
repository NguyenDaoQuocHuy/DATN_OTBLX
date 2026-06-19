using ONTHIBANGLAIXE_64130855.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Areas.User.Controllers
{
    public class ProfileController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();

        // GET: User/Profile
        public ActionResult Index()
        {
            // Kiểm tra đăng nhập
            if (Session["user_id"] == null)
            {
                TempData["Error"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            int maNguoiDung = Convert.ToInt32(Session["user_id"]);

            // Lấy thông tin user
            var user = db.NGUOI_DUNG.FirstOrDefault(u => u.MaNguoiDung == maNguoiDung);
            if (user == null)
            {
                Session.Clear();
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Lấy thống kê theo hạng
            var allBaiThi = db.BAI_THI.Where(b => b.MaNguoiDung == maNguoiDung).ToList();

            // Tổng quan
            ViewBag.TongBaiThi = allBaiThi.Count;
            ViewBag.TongDau = allBaiThi.Count(b => b.KetQua == true);
            ViewBag.TongRot = allBaiThi.Count(b => b.KetQua == false);
            ViewBag.DiemTBTong = allBaiThi.Any() ? Math.Round(allBaiThi.Average(b => b.Diem ?? 0), 2) : 0;
            ViewBag.TiLeDauTong = allBaiThi.Any() ? Math.Round((double)ViewBag.TongDau / ViewBag.TongBaiThi * 100, 0) : 0;

            // Thống kê theo hạng A1 (MaHang = 1)
            var baiA1 = allBaiThi.Where(b => b.MaHang == 1).ToList();
            ViewBag.A1_Tong = baiA1.Count;
            ViewBag.A1_Dau = baiA1.Count(b => b.KetQua == true);
            ViewBag.A1_Rot = baiA1.Count(b => b.KetQua == false);
            ViewBag.A1_DiemTB = baiA1.Any() ? Math.Round(baiA1.Average(b => b.Diem ?? 0), 2) : 0;
            ViewBag.A1_TiLe = baiA1.Any() ? Math.Round((double)ViewBag.A1_Dau / ViewBag.A1_Tong * 100, 0) : 0;

            // Thống kê theo hạng A (MaHang = 2)
            var baiA = allBaiThi.Where(b => b.MaHang == 2).ToList();
            ViewBag.A_Tong = baiA.Count;
            ViewBag.A_Dau = baiA.Count(b => b.KetQua == true);
            ViewBag.A_Rot = baiA.Count(b => b.KetQua == false);
            ViewBag.A_DiemTB = baiA.Any() ? Math.Round(baiA.Average(b => b.Diem ?? 0), 2) : 0;
            ViewBag.A_TiLe = baiA.Any() ? Math.Round((double)ViewBag.A_Dau / ViewBag.A_Tong * 100, 0) : 0;

            // Thống kê theo hạng B (MaHang = 3)
            var baiB = allBaiThi.Where(b => b.MaHang == 3).ToList();
            ViewBag.B_Tong = baiB.Count;
            ViewBag.B_Dau = baiB.Count(b => b.KetQua == true);
            ViewBag.B_Rot = baiB.Count(b => b.KetQua == false);
            ViewBag.B_DiemTB = baiB.Any() ? Math.Round(baiB.Average(b => b.Diem ?? 0), 2) : 0;
            ViewBag.B_TiLe = baiB.Any() ? Math.Round((double)ViewBag.B_Dau / ViewBag.B_Tong * 100, 0) : 0;

            return View(user);
        }

        // POST: User/Profile/Update - Cập nhật thông tin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(string HoTen, string SoDienThoai)
        {
            if (Session["user_id"] == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            int maNguoiDung = Convert.ToInt32(Session["user_id"]);

            // Validate
            if (string.IsNullOrWhiteSpace(HoTen))
            {
                TempData["Error"] = "Họ và tên không được để trống!";
                return RedirectToAction("Index");
            }

            if (HoTen.Length > 150)
            {
                TempData["Error"] = "Họ tên quá dài (tối đa 150 ký tự)!";
                return RedirectToAction("Index");
            }

            // SDT validate (nếu có nhập)
            if (!string.IsNullOrWhiteSpace(SoDienThoai))
            {
                if (SoDienThoai.Length < 9 || SoDienThoai.Length > 11)
                {
                    TempData["Error"] = "Số điện thoại không hợp lệ!";
                    return RedirectToAction("Index");
                }
            }

            try
            {
                var user = db.NGUOI_DUNG.FirstOrDefault(u => u.MaNguoiDung == maNguoiDung);
                if (user == null)
                {
                    TempData["Error"] = "Không tìm thấy tài khoản!";
                    return RedirectToAction("Index");
                }

                user.HoTen = HoTen.Trim();
                user.SoDienThoai = SoDienThoai?.Trim();
                db.SaveChanges();

                // Cập nhật Session
                Session["ho_ten"] = user.HoTen;

                TempData["Success"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi hệ thống: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: User/Profile/ChangePassword - Đổi mật khẩu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string OldPassword, string NewPassword, string ConfirmPassword)
        {
            if (Session["user_id"] == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            int maNguoiDung = Convert.ToInt32(Session["user_id"]);

            // Validate
            if (string.IsNullOrWhiteSpace(OldPassword) ||
                string.IsNullOrWhiteSpace(NewPassword) ||
                string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                TempData["PwdError"] = "Vui lòng điền đầy đủ thông tin!";
                return RedirectToAction("Index");
            }

            if (NewPassword.Length < 6)
            {
                TempData["PwdError"] = "Mật khẩu mới phải có ít nhất 6 ký tự!";
                return RedirectToAction("Index");
            }

            if (NewPassword != ConfirmPassword)
            {
                TempData["PwdError"] = "Mật khẩu xác nhận không khớp!";
                return RedirectToAction("Index");
            }

            if (OldPassword == NewPassword)
            {
                TempData["PwdError"] = "Mật khẩu mới phải khác mật khẩu cũ!";
                return RedirectToAction("Index");
            }

            try
            {
                var user = db.NGUOI_DUNG.FirstOrDefault(u => u.MaNguoiDung == maNguoiDung);
                if (user == null)
                {
                    TempData["PwdError"] = "Không tìm thấy tài khoản!";
                    return RedirectToAction("Index");
                }

                // Kiểm tra mật khẩu cũ (so sánh trực tiếp vì chưa hash)
                if (user.MatKhau != OldPassword)
                {
                    TempData["PwdError"] = "Mật khẩu cũ không đúng!";
                    return RedirectToAction("Index");
                }

                // Cập nhật mật khẩu
                user.MatKhau = NewPassword;
                db.SaveChanges();

                TempData["Success"] = "Đổi mật khẩu thành công! Vui lòng đăng nhập lại.";
                Session.Clear();
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            catch (Exception ex)
            {
                TempData["PwdError"] = "Lỗi hệ thống: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}