using ONTHIBANGLAIXE_64130855.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Areas.Admin.Controllers
{
    public class NguoiDungController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();
        // GET: Admin/NguoiDung
        public ActionResult Index(int? vaiTro)
        {
            var param = new SqlParameter("@VaiTro",
                (object)vaiTro ?? DBNull.Value);

            var list = db.Database.SqlQuery<NGUOI_DUNG>(
                "EXEC GET_NGUOIDUNG @VaiTro",
                param
            ).ToList();

            return View(list);
        }
        // thêm người dùng
        public ActionResult ADD ()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ADD(NGUOI_DUNG model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Database.ExecuteSqlCommand(
                        "EXEC ADD_NguoiDung @HoTen, @Email, @SoDienThoai, @VaiTro",

                        new SqlParameter("@HoTen", model.HoTen),
                        new SqlParameter("@Email", model.Email),
                        new SqlParameter("@SoDienThoai", model.SoDienThoai),
                        new SqlParameter("@VaiTro", model.VaiTro)
                    );

                    TempData["Success"] = "Thêm người dùng thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return View(model);
        }

        // chỉnh sửa người dùng
        public ActionResult Edit(int id)
        {
            var user = db.NGUOI_DUNG.Find(id);

            if (user == null)
            {
                return HttpNotFound();
            }

            return View(user);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(NGUOI_DUNG model, string MatKhauMoi)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Nếu admin để trống ô mật khẩu → truyền DBNull (SP sẽ giữ nguyên)
                    object matKhauParam = string.IsNullOrWhiteSpace(MatKhauMoi)
                        ? (object)DBNull.Value
                        : MatKhauMoi.Trim();

                    db.Database.ExecuteSqlCommand(
                        "EXEC EDIT_NguoiDung @MaNguoiDung, @HoTen, @Email, @SoDienThoai, @VaiTro, @MatKhau",
                        new SqlParameter("@MaNguoiDung", model.MaNguoiDung),
                        new SqlParameter("@HoTen", (object)model.HoTen ?? DBNull.Value),
                        new SqlParameter("@Email", (object)model.Email ?? DBNull.Value),
                        new SqlParameter("@SoDienThoai", (object)model.SoDienThoai ?? DBNull.Value),
                        new SqlParameter("@VaiTro", (object)model.VaiTro ?? DBNull.Value),
                        new SqlParameter("@MatKhau", matKhauParam)
                    );

                    TempData["Success"] = string.IsNullOrWhiteSpace(MatKhauMoi)
                        ? "Cập nhật thông tin thành công!"
                        : "Cập nhật thông tin và mật khẩu thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return View(model);
        }

        // xoá người dùng
        public ActionResult Delete(int id)
        {
            var user = db.NGUOI_DUNG.Find(id);

            if (user == null)
            {
                return HttpNotFound();
            }

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                db.Database.ExecuteSqlCommand(
                    "EXEC DELETE_NguoiDung @MaNguoiDung",
                    new SqlParameter("@MaNguoiDung", id)
                );

                TempData["Success"] = "Xoá thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}