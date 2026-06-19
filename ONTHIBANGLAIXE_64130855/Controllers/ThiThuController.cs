using ONTHIBANGLAIXE_64130855.Models;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Controllers
{
    /// <summary>
    /// Controller cho phần Thi thử của KHÁCH (chưa đăng nhập)
    /// Đặt ở root /Controllers/ - URL: /ThiThu/...
    /// </summary>
    /// GUEST
    public class ThiThuController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();



        // ============================================================
        //  GET: /ThiThu
        //  Trang chính chọn hạng + chế độ
        // ============================================================
        public ActionResult Index()
        {
            return View();
        }



        // ============================================================
        //  GET: /ThiThu/OnTap?hang=A1
        //  Trang ôn 250 câu xe máy
        // ============================================================
        public ActionResult OnTap(string hang)
        {
            if (string.IsNullOrEmpty(hang)) return RedirectToAction("Index");
            ViewBag.Hang = hang;
            return View();
        }

        // ============================================================
        //  API: GET /ThiThu/LayDanhSachCauHoi
        //  Trả về 250 câu hỏi xe máy
        // ============================================================
        public ActionResult LayDanhSachCauHoi()
        {
            var list = db.Database.SqlQuery<CAU_HOI>("EXEC GET_250_CAU_A").ToList();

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




        // ============================================================
        //  GET: /ThiThu/DiemLiet?hang=A1
        //  Trang ôn câu điểm liệt
        // ============================================================
        public ActionResult DiemLiet(string hang)
        {
            if (string.IsNullOrEmpty(hang)) return RedirectToAction("Index");
            ViewBag.Hang = hang;
            return View();
        }

        // ============================================================
        //  API: GET /ThiThu/LayCauDiemLiet?hang=A1
        //  Trả về danh sách câu điểm liệt xe máy
        // ============================================================
        public ActionResult LayCauDiemLiet(string hang)
        {
            if (string.IsNullOrEmpty(hang))
            {
                return Json(new { success = false, message = "Thiếu hạng" },
                            JsonRequestBehavior.AllowGet);
            }

            var list = db.Database.SqlQuery<CAU_HOI>("EXEC LayCauDiemLiet_A").ToList();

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
        //  GET: /ThiThu/BatDau?hang=A1
        //  Trang thi thử 25 câu
        // ============================================================
        public ActionResult BatDau(string hang)
        {
            if (string.IsNullOrEmpty(hang)) return RedirectToAction("Index");
            ViewBag.Hang = hang;
            return View();
        }

        // ============================================================
        //  GET: /ThiThu/KetQua
        //  Trang kết quả sau khi nộp bài
        //  (đọc data từ sessionStorage ở frontend)
        // ============================================================
        public ActionResult KetQua()
        {
            return View();
        }

        // ============================================================
        //  API: GET /ThiThu/LayDeThi
        //  Random 25 câu theo cấu trúc đề thi A1/A
        //  KHÔNG trả LaCauDiemLiet để user không nhận biết
        // ============================================================
        public ActionResult LayDeThi()
        {
            var list = db.Database.SqlQuery<CAU_HOI>("EXEC GET_DE_THI_25_CAU_A").ToList();

            var result = list.Select(x => new
            {
                MaCauHoi = x.MaCauHoi,
                NoiDung = x.NoiDung,
                HinhAnh = x.HinhAnh,
                MaChuDe = x.MaChuDe
                // ✏️ KHÔNG trả LaCauDiemLiet
            }).ToList();

            return Json(new
            {
                success = true,
                total = result.Count,
                data = result
            }, JsonRequestBehavior.AllowGet);
        }

        // ============================================================
        //  POST: /ThiThu/ChamDiem
        //  Nhận bài làm của user, chấm điểm, trả kết quả
        //  - A1: đậu nếu ≥1 21/25 và không sai điểm liệt
        //  - A:  đậu nếu ≥1 23/25 và không sai điểm liệt
        // ============================================================
        [HttpPost]
        public ActionResult ChamDiem(string hang, List<BaiLamDto> baiLam)
        {
            if (string.IsNullOrEmpty(hang))
            {
                return Json(new { success = false, message = "Thiếu hạng" });
            }

            if (baiLam == null) baiLam = new List<BaiLamDto>();

            int soCauDung = 0;
            int soCauSai = 0;
            bool saiCauDiemLiet = false;
            var chiTietBai = new List<object>();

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
            }

            int soCauChuaLam = 25 - baiLam.Count;
            int diemDat = (hang == "A") ? 23 : 21;
            bool dau = (soCauDung >= diemDat) && !saiCauDiemLiet;

            string lyDoRot = "";
            if (!dau)
            {
                if (saiCauDiemLiet) lyDoRot = "Sai câu điểm liệt";
                else lyDoRot = "Không đủ " + diemDat + "/25 câu đúng";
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
                chiTiet = chiTietBai
            });
        }


        // ============================================================
        //  API: GET /ThiThu/LayChiTietCauHoi?maCauHoi=12&cheDo=thithu
        //  Dùng chung cho Ôn tập, Điểm liệt và Thi thử
        //  - cheDo="thithu": ẩn LaCauDiemLiet, GiaiThich, LaDapAnDung
        //  - cheDo khác (mặc định): trả đầy đủ
        // ============================================================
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




        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }

    public class BaiLamDto
    {
        public int MaCauHoi { get; set; }
        public int MaLuaChonDaChon { get; set; }
    }
}