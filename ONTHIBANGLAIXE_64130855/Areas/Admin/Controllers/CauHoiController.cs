using ONTHIBANGLAIXE_64130855.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Areas.Admin.Controllers
{
    public class CauHoiController : Controller
    {
        // GET: Admin/CauHoi
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();

        public ActionResult Index(int? maCauHoi, int? maChuDe, string maHang, int? doKho, bool? laCauDiemLiet)
        {
            var param = new[]
            {
        new SqlParameter("@MaCauHoi",      (object)maCauHoi                          ?? DBNull.Value),
        new SqlParameter("@MaChuDe",       (object)maChuDe                           ?? DBNull.Value),
        new SqlParameter("@MaHang",        string.IsNullOrEmpty(maHang) ? DBNull.Value : (object)maHang),
        new SqlParameter("@DoKho",         (object)doKho                             ?? DBNull.Value),
        new SqlParameter("@LaCauDiemLiet", (object)laCauDiemLiet                     ?? DBNull.Value)
    };

            var list = db.Database.SqlQuery<CAU_HOI>(
                "EXEC GET_CauHoi @MaCauHoi, @MaChuDe, @MaHang, @DoKho, @LaCauDiemLiet",
                param
            ).ToList();

            return View(list);
        }
        // GET
        public ActionResult ADD()
        {
            ViewBag.ChuDe = new SelectList(db.CHU_DE.ToList(), "MaChuDe", "TenChuDe");
            return View(new CAU_HOI());
        }
        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ADD(CAU_HOI model)
        {
            //  validate model 
            if (!ModelState.IsValid)
            {
                ViewBag.ChuDe = new SelectList(db.CHU_DE.ToList(), "MaChuDe", "TenChuDe");
                return View(model);
            }

            try
            {
                //  lấy checkbox MaHang
                var maHangValues = Request.Form.GetValues("MaHang");

                string maHang = maHangValues != null && maHangValues.Length > 0
                    ? string.Join(",", maHangValues)
                    : null;

                //  validate thêm 
                if (string.IsNullOrWhiteSpace(model.NoiDung))
                {
                    ModelState.AddModelError("", "Nội dung không được để trống");
                }

                if (model.MaChuDe == 0)
                {
                    ModelState.AddModelError("", "Vui lòng chọn chủ đề");
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.ChuDe = new SelectList(db.CHU_DE.ToList(), "MaChuDe", "TenChuDe");
                    return View(model);
                }

                //  execute SP
                db.Database.ExecuteSqlCommand(
                    "EXEC ADD_CauHoi @NoiDung, @HinhAnh, @MaChuDe, @DoKho, @LaCauDiemLiet, @MaHang, @GiaiThich",

                    new SqlParameter("@NoiDung", model.NoiDung),

                    new SqlParameter("@HinhAnh", (object)model.HinhAnh ?? DBNull.Value),

                    new SqlParameter("@MaChuDe", model.MaChuDe),

                    new SqlParameter("@DoKho", (object)model.DoKho ?? DBNull.Value),

                    new SqlParameter("@LaCauDiemLiet", (object)model.LaCauDiemLiet ?? DBNull.Value),

                    new SqlParameter("@MaHang",
                        string.IsNullOrEmpty(maHang)
                            ? (object)DBNull.Value
                            : maHang.Replace(" ", "")),

                    new SqlParameter("@GiaiThich", (object)model.GiaiThich ?? DBNull.Value)
                );

                TempData["Success"] = "Thêm câu hỏi thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            ViewBag.ChuDe = new SelectList(db.CHU_DE.ToList(), "MaChuDe", "TenChuDe");
            return View(model);
        }



        [HttpGet]
        public ActionResult Edit(int id)
        {
            var cauHoi = db.CAU_HOI.Find(id);
            if (cauHoi == null) return HttpNotFound();
            return View(cauHoi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CAU_HOI model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Database.ExecuteSqlCommand(
                        "EXEC EDIT_CauHoi @MaCauHoi, @NoiDung, @HinhAnh, @MaChuDe, @DoKho, @LaCauDiemLiet, @MaHang, @GiaiThich",
                        new SqlParameter("@MaCauHoi", model.MaCauHoi),
                        new SqlParameter("@NoiDung", (object)model.NoiDung ?? DBNull.Value),
                        new SqlParameter("@HinhAnh", (object)model.HinhAnh ?? DBNull.Value),
                        new SqlParameter("@MaChuDe", (object)model.MaChuDe ?? DBNull.Value),
                        new SqlParameter("@DoKho", (object)model.DoKho ?? DBNull.Value),
                        new SqlParameter("@LaCauDiemLiet", (object)model.LaCauDiemLiet ?? DBNull.Value),
                        new SqlParameter("@MaHang", (object)model.MaHang ?? DBNull.Value),
                        new SqlParameter("@GiaiThich", (object)model.GiaiThich ?? DBNull.Value)
                    );
                    TempData["Success"] = "Cập nhật câu hỏi thành công!";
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
            var cauHoi = db.CAU_HOI.Find(id);

            if (cauHoi == null)
            {
                return HttpNotFound();
            }

            return View(cauHoi);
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