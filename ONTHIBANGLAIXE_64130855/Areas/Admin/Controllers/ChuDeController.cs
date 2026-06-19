using ONTHIBANGLAIXE_64130855.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Areas.Admin.Controllers
{
    public class ChuDeController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();
        // GET: Admin/ChuDe
        public ActionResult Index(int? maChuDe)
        {
            var param = new SqlParameter("@MaChuDe",
                (object)maChuDe ?? DBNull.Value);

            var list = db.Database.SqlQuery<CHU_DE>(
                "EXEC GET_CHUDE @MaChuDe",
                param
            ).ToList();

            return View(list);
        }

        // thêm chủ đề 
        public ActionResult ADD()
        {
            ViewBag.MaHang = new SelectList(db.HANG_BANG.ToList(), "MaHang", "TenHang");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ADD(CHU_DE model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Database.ExecuteSqlCommand(
                        "EXEC ADD_CHU_DE @TenChuDe, @MoTa, @MaHang",

                        new SqlParameter("@TenChuDe", model.TenChuDe),
                        new SqlParameter("@MoTa", (object)model.MoTa ?? DBNull.Value),
                        new SqlParameter("@MaHang", (object)model.MaHang ?? DBNull.Value)
                    );

                    TempData["Success"] = "Thêm chủ đề thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return View(model);
        }

        public ActionResult Edit(int id)
        {
            var chude = db.CHU_DE.Find(id);

            if (chude == null)
            {
                return HttpNotFound();
            }

            return View(chude);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CHU_DE model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Database.ExecuteSqlCommand(
                        "EXEC EDIT_CHUDE @MaChuDe, @TenChuDe, @MoTa, @MaHang",

                        new SqlParameter("@MaChuDe", model.MaChuDe),
                        new SqlParameter("@TenChuDe", model.TenChuDe),
                        new SqlParameter("@MoTa", (object)model.MoTa ?? DBNull.Value),
                        new SqlParameter("@MaHang", (object)model.MaHang ?? DBNull.Value)
                    );

                    TempData["Success"] = "Cập nhật chủ đề thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return View(model);
        }


        public ActionResult Delete(int id)
        {
            var chude = db.CHU_DE.Find(id);

            if (chude == null)
            {
                return HttpNotFound();
            }

            return View(chude);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int MaChuDe)
        {
            db.Database.ExecuteSqlCommand(
                "EXEC DELETE_CHUDE @MaChuDe",
                new SqlParameter("@MaChuDe", MaChuDe)
            );

            //  thông báo
            TempData["Success"] = "Xoá chủ đề thành công!";

            return RedirectToAction("Index");
        }
    }
}