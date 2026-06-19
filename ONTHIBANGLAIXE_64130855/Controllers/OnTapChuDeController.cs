using ONTHIBANGLAIXE_64130855.Models;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Controllers
{
    /// <summary>
    /// Controller cho phần "Ôn tập theo chủ đề" của KHÁCH (chưa đăng nhập)
    /// URL: /OnTapChuDe/...
    /// 
    /// Cho phép user chọn 1 chương cụ thể để ôn tập (filter theo MaChuDe + Hạng)
    /// Hỗ trợ cả hạng A (xe máy) và hạng B (ô tô) qua tab
    /// </summary>
    /// GUEST
    public class OnTapChuDeController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();


        // ============================================================
        //  GET: /OnTapChuDe?hang=A
        //  Trang chính: hiển thị 6 thẻ chương theo hạng
        //  - Mặc định hạng A
        //  - JS sẽ load số câu thực tế qua AJAX
        // ============================================================
        public ActionResult Index(string hang = "A")
        {
            if (hang != "A" && hang != "B") hang = "A";
            ViewBag.Hang = hang;
            return View();
        }


        // ============================================================
        //  API: GET /OnTapChuDe/LayDemCauTheoChuDe?hang=A
        //  Trả về số câu của từng chương theo hạng
        //  Format: [{ MaChuDe: 1, SoCau: 89 }, ...]
        // ============================================================
        public ActionResult LayDemCauTheoChuDe(string hang)
        {
            if (string.IsNullOrEmpty(hang)) hang = "A";

            var paramHang = new SqlParameter("@Hang", hang);
            var list = db.Database.SqlQuery<DemCauChuDeDto>(
                "EXEC GET_DEM_CAU_THEO_CHU_DE @Hang", paramHang
            ).ToList();

            return Json(new
            {
                success = true,
                hang = hang,
                data = list
            }, JsonRequestBehavior.AllowGet);
        }



        // ============================================================
        //  GET: /OnTapChuDe/LamBai?maChuDe=1&hang=A
        //  Trang ôn tập tất cả câu hỏi thuộc 1 chương
        // ============================================================
        public ActionResult LamBai(int maChuDe, string hang)
        {
            if (maChuDe <= 0 || string.IsNullOrEmpty(hang))
                return RedirectToAction("Index");

            if (hang != "A" && hang != "B") hang = "A";

            ViewBag.MaChuDe = maChuDe;
            ViewBag.Hang = hang;
            ViewBag.TenChuDe = LayTenChuDe(maChuDe);

            return View();
        }

        // ============================================================
        //  API: GET /OnTapChuDe/LayCauHoiTheoChuDe?maChuDe=1&hang=A
        //  Trả về danh sách câu hỏi của 1 chương theo hạng
        // ============================================================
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



        //  API: GET /OnTapChuDe/LayChiTietCauHoi?maCauHoi=12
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


        /// <summary>
        /// Lấy tên hiển thị của chủ đề theo MaChuDe (khớp với bảng CHU_DE)
        /// </summary>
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

    public class DemCauChuDeDto
    {
        public int MaChuDe { get; set; }
        public int SoCau { get; set; }
    }
}
