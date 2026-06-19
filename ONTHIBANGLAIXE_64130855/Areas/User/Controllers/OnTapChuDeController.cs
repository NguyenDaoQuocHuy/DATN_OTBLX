using ONTHIBANGLAIXE_64130855.Models;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Areas.User.Controllers
{
    /// <summary>
    /// Controller cho phần "Ôn tập theo chủ đề" của USER (đã đăng nhập)
    /// URL: /User/OnTapChuDe/...
    /// </summary>
    /// USER
    public class OnTapChuDeController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();

        //  GET: /User/OnTapChuDe?hang=A
        public ActionResult Index(string hang = "A")
        {
            if (hang != "A" && hang != "B") hang = "A";
            ViewBag.Hang = hang;
            return View();
        }


        //  API: GET /User/OnTapChuDe/LayDemCauTheoChuDe?hang=A
        public ActionResult LayDemCauTheoChuDe(string hang)
        {
            if (string.IsNullOrEmpty(hang)) hang = "A";

            var paramHang = new SqlParameter("@Hang", hang);
            var list = db.Database.SqlQuery<DemCauChuDeDto_User>(
                "EXEC GET_DEM_CAU_THEO_CHU_DE @Hang", paramHang
            ).ToList();

            return Json(new
            {
                success = true,
                hang = hang,
                data = list
            }, JsonRequestBehavior.AllowGet);
        }


        //  GET: /User/OnTapChuDe/LamBai?maChuDe=1&hang=A
        public ActionResult LamBai(int maChuDe, string hang)
        {
            if (maChuDe <= 0 || string.IsNullOrEmpty(hang))
                return RedirectToAction("Index", "ThiThu");

            if (hang != "A" && hang != "B") hang = "A";

            ViewBag.MaChuDe = maChuDe;
            ViewBag.Hang = hang;
            ViewBag.TenChuDe = LayTenChuDe(maChuDe);

            return View();
        }

        //  API: GET /User/OnTapChuDe/LayCauHoiTheoChuDe?maChuDe=1&hang=A
        public ActionResult LayCauHoiTheoChuDe(int maChuDe, string hang)
        {
            if (maChuDe <= 0 || string.IsNullOrEmpty(hang))
            {
                return Json(new { success = false, message = "Thiếu tham số" },
                            JsonRequestBehavior.AllowGet);
            }

            var paramChuDe = new SqlParameter("@MaChuDe", maChuDe);
            var paramHang = new SqlParameter("@Hang", hang);

            var list = db.Database.SqlQuery<CAU_HOI>(
                "EXEC GET_CAU_HOI_THEO_CHU_DE @MaChuDe, @Hang",
                paramChuDe, paramHang
            ).ToList();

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
                maChuDe = maChuDe,
                hang = hang,
                data = result
            }, JsonRequestBehavior.AllowGet);
        }


        //  API: GET /User/OnTapChuDe/LayChiTietCauHoi?maCauHoi=12
        public ActionResult LayChiTietCauHoi(int maCauHoi)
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

            return Json(new
            {
                success = true,
                cauHoi = new
                {
                    MaCauHoi = cauHoi.MaCauHoi,
                    NoiDung = cauHoi.NoiDung,
                    HinhAnh = cauHoi.HinhAnh,
                    LaCauDiemLiet = cauHoi.LaCauDiemLiet ?? false,
                    GiaiThich = cauHoi.GiaiThich
                },
                luaChon = luaChon.Select(o => new
                {
                    MaLuaChon = o.MaLuaChon,
                    NoiDung = o.NoiDung,
                    LaDapAnDung = o.LaDapAnDung ?? false
                }).ToList()
            }, JsonRequestBehavior.AllowGet);
        }



        private string LayTenChuDe(int maChuDe)
        {
            switch (maChuDe)
            {
                case 1: return "Biển báo giao thông";
                case 2: return "Văn hóa giao thông";
                case 3: return "Kỹ thuật lái xe";
                case 4: return "Cấu tạo và sửa chữa";
                case 5: return "Báo hiệu đường bộ";
                case 6: return "Sa hình & Tình huống";
                default: return "Chương " + maChuDe;
            }
        }



        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }


    public class DemCauChuDeDto_User
    {
        public int MaChuDe { get; set; }
        public int SoCau { get; set; }
    }
}