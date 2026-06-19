using ONTHIBANGLAIXE_64130855.Models;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Areas.Admin.Controllers
{
    public class LuaChonController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();

        // ============================================================
        //  GET: Lấy danh sách lựa chọn theo câu hỏi
        // ============================================================
        // GET: /Admin/LuaChon/GetByCauHoi?maCauHoi=1
        public ActionResult GetByCauHoi(int maCauHoi)
        {
            var param = new SqlParameter("@MaCauHoi", maCauHoi);
            var list = db.Database.SqlQuery<LUA_CHON>(
                "EXEC GET_LuaChon @MaCauHoi",
                param
            ).ToList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetById(int maLuaChon)
        {
            var item = db.LUA_CHON
                .Where(x => x.MaLuaChon == maLuaChon)
                .Select(x => new
                {
                    x.MaLuaChon,
                    x.NoiDung,
                    x.LaDapAnDung
                })
                .FirstOrDefault();

            if (item == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Không tìm thấy"
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                success = true,
                data = item
            }, JsonRequestBehavior.AllowGet);
        }

        // POST: /Admin/LuaChon/Add
        [HttpPost]
        public ActionResult Add(int MaCauHoi, string NoiDung, bool LaDapAnDung, string MoTa = null)
        {
            // 1. Validate MaCauHoi
            if (MaCauHoi <= 0)
            {
                return Json(new { success = false, message = "Mã câu hỏi không hợp lệ." });
            }

            // 2. Validate NoiDung không được rỗng
            if (string.IsNullOrWhiteSpace(NoiDung))
            {
                return Json(new { success = false, message = "Nội dung không được để trống." });
            }

            // 3. Cắt khoảng trắng thừa đầu/cuối
            NoiDung = NoiDung.Trim();

            // 4. Giới hạn độ dài (theo schema NVARCHAR(500))
            if (NoiDung.Length > 500)
            {
                return Json(new { success = false, message = "Nội dung không được vượt quá 500 ký tự." });
            }

            // 5. Gọi SP ADD_LuaChon (đã có sẵn trong DbContext)
            //    SP trả về SCOPE_IDENTITY() = ID của row vừa thêm
            var result = db.ADD_LuaChon(MaCauHoi, NoiDung, LaDapAnDung, MoTa).FirstOrDefault();

            // 6. Lấy ID vừa tạo để frontend cập nhật UI
            int newId = result.HasValue ? (int)result.Value : 0;

            return Json(new
            {
                success = true,
                message = "Thêm lựa chọn thành công.",
                newId = newId
            });
        }

        [HttpPost]
        public ActionResult Edit(int MaLuaChon, string NoiDung, bool LaDapAnDung)
        {
            // Validate
            if (MaLuaChon <= 0)
            {
                return Json(new { success = false, message = "Mã không hợp lệ" });
            }

            if (string.IsNullOrWhiteSpace(NoiDung))
            {
                return Json(new { success = false, message = "Nội dung không được để trống" });
            }

            NoiDung = NoiDung.Trim();

            // Gọi SP
            var result = db.EDIT_LuaChon(MaLuaChon, NoiDung, LaDapAnDung, null).FirstOrDefault();

            return Json(new
            {
                success = true,
                message = "Cập nhật thành công",
                updatedId = result ?? 0
            });
        }

        [HttpPost]
        public ActionResult Delete(int MaLuaChon)
        {
            // 1. Validate input
            if (MaLuaChon <= 0)
            {
                return Json(new { success = false, message = "Mã lựa chọn không hợp lệ." });
            }

            // 2. Gọi SP DELETE_LuaChon (đã có sẵn trong DbContext)
            //    SP đã update TrangThai = 0 (soft delete)
            db.DELETE_LuaChon(MaLuaChon);

            return Json(new
            {
                success = true,
                message = "Xoá lựa chọn thành công.",
                deletedId = MaLuaChon
            });
        }
    }
}