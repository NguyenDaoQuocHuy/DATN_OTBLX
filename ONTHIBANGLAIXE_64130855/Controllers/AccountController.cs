using ONTHIBANGLAIXE_64130855.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Controllers
{
    public class AccountController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();

        // GET: Login
        public ActionResult Login()
        {
            if (Session["user_id"] != null)
            {
                int vaiTro = Convert.ToInt32(Session["vai_tro"]);
                if (vaiTro == 1)
                    return RedirectToAction("Index", "About", new { area = "Admin" });
                return RedirectToAction("Index", "TrangChu");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = db.NGUOI_DUNG.FirstOrDefault(x => x.Email == model.email);
            if (user == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
                return View(model);
            }

            if (user.MatKhau != model.mat_khau)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
                return View(model);
            }

            if (user.TrangThai == false)
            {
                ModelState.AddModelError("", "Tài khoản đã bị khóa.");
                return View(model);
            }

            Session["user_id"] = user.MaNguoiDung;
            Session["email"] = user.Email;
            Session["ho_ten"] = user.HoTen;
            Session["vai_tro"] = user.VaiTro;

            if (user.VaiTro == 1)
                return RedirectToAction("Index", "About", new { area = "Admin" });
            return RedirectToAction("Index", "TrangChu");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "TrangChu");
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model, string ConfirmPassword)
        {
            if (ModelState.IsValid)
            {
                var exists = db.NGUOI_DUNG.FirstOrDefault(u => u.Email == model.Email);
                if (exists != null)
                {
                    ModelState.AddModelError("", "Email này đã được đăng ký!");
                    return View(model);
                }

                if (model.Password != ConfirmPassword)
                {
                    ModelState.AddModelError("", "Mật khẩu xác nhận không khớp!");
                    return View(model);
                }

                var newUser = new NGUOI_DUNG
                {
                    HoTen = model.Name,
                    Email = model.Email,
                    MatKhau = model.Password,
                    Salt = null,
                    SoDienThoai = model.Phone,
                    NgayDangKy = DateTime.Now,
                    TrangThai = true,
                    VaiTro = 0
                };

                db.NGUOI_DUNG.Add(newUser);
                db.SaveChanges();
                ViewBag.Message = "Đăng ký tài khoản thành công.";
            }
            return View(model);
        }

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(ForgotPasswordModel model)
        {
            if (ModelState.IsValid)
            {
                var kh = db.NGUOI_DUNG.FirstOrDefault(d => d.Email == model.Email);
                if (kh != null)
                {
                    var taiKhoan = db.NGUOI_DUNG.FirstOrDefault(t => t.Email == kh.Email);
                    if (taiKhoan != null)
                    {
                        string newPassword = Guid.NewGuid().ToString().Substring(0, 8);
                        taiKhoan.MatKhau = newPassword;
                        db.SaveChanges();

                        try
                        {
                            var smtpClient = new SmtpClient("smtp.gmail.com")
                            {
                                Port = 587,
                                Credentials = new NetworkCredential("huy.ndq.64ttql@ntu.edu.vn", "iavs pqkr rzhx flrp"),
                                EnableSsl = true,
                            };

                            MailMessage mail = new MailMessage
                            {
                                From = new MailAddress("huy.ndq.64ttql@ntu.edu.vn", "ONTHIBANGLAIXE_64130855"),
                                Subject = "Khôi phục mật khẩu",
                                Body = $"Xin chào {kh.HoTen},\n\nMật khẩu mới của bạn là: {newPassword}\nHãy đăng nhập lại và đổi mật khẩu.",
                                IsBodyHtml = false,
                            };
                            mail.To.Add(model.Email);
                            smtpClient.Send(mail);
                            ViewBag.Message = "Mật khẩu mới đã được gửi tới email của bạn.";
                        }
                        catch (Exception ex)
                        {
                            ViewBag.Error = "Gửi email thất bại: " + ex.Message;
                        }
                        return View();
                    }
                    else
                    {
                        ModelState.AddModelError("", "Không tìm thấy tài khoản tương ứng.");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Không tìm thấy độc giả với email này.");
                }
            }
            return View(model);
        }
    }
}