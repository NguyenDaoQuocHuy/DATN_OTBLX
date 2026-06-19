using ONTHIBANGLAIXE_64130855.Models;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Controllers
{
    /// <summary>
    /// Controller cho phần Thi thử HẠNG B của KHÁCH (chưa đăng nhập)
    /// Đặt ở root /Controllers/ - URL: /ThiThu_B/...
    /// 
    /// Hạng B (theo Luật TT ATGT 2024 - hiệu lực 01/01/2025):
    /// - Gộp B1, B2 cũ thành 1 hạng B duy nhất
    /// - 600 câu hỏi tổng
    /// - Thi 30 câu / 22 phút
    /// - Đạt ≥ 27/30 và không sai câu điểm liệt
    /// </summary>
    /// GUEST
    public class ThiThu_BController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();


        // ============================================================
        //  GET: /ThiThu_B
        //  Trang chính (nếu cần - hiện tại Index đã gộp ở ThiThuController)
        // ============================================================
        public ActionResult Index()
        {
            return View();
        }



        // ============================================================
        //  GET: /ThiThu_B/OnTap?hang=B
        //  Trang ôn 600 câu ô tô hạng B
        // ============================================================
        public ActionResult OnTap(string hang)
        {
            if (string.IsNullOrEmpty(hang)) hang = "B";
            ViewBag.Hang = hang;
            return View();
        }

        // ============================================================
        //  API: GET /ThiThu_B/LayDanhSachCauHoi
        //  Trả về 600 câu hỏi ô tô hạng B
        // ============================================================
        public ActionResult LayDanhSachCauHoi()
        {
            var list = db.Database.SqlQuery<CAU_HOI>("EXEC GET_600_CAU_B").ToList();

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
        //  GET: /ThiThu_B/DiemLiet?hang=B
        //  Trang ôn câu điểm liệt hạng B
        // ============================================================
        public ActionResult DiemLiet(string hang)
        {
            if (string.IsNullOrEmpty(hang)) hang = "B";
            ViewBag.Hang = hang;
            return View();
        }

        // ============================================================
        //  API: GET /ThiThu_B/LayCauDiemLiet
        //  Trả về danh sách câu điểm liệt hạng B
        // ============================================================
        public ActionResult LayCauDiemLiet(string hang)
        {
            if (string.IsNullOrEmpty(hang)) hang = "B";

            var list = db.Database.SqlQuery<CAU_HOI>("EXEC LayCauDiemLiet_B").ToList();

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
        //  GET: /ThiThu_B/BatDau?hang=B
        //  Trang thi thử 30 câu
        // ============================================================
        public ActionResult BatDau(string hang)
        {
            if (string.IsNullOrEmpty(hang)) hang = "B";
            ViewBag.Hang = hang;
            return View();
        }

        // ============================================================
        //  GET: /ThiThu_B/KetQua
        //  Trang kết quả sau khi nộp bài
        //  (đọc data từ sessionStorage ở frontend)
        // ============================================================
        public ActionResult KetQua()
        {
            return View();
        }

        // ============================================================
        //  API: GET /ThiThu_B/LayDeThi
        //  Random 30 câu theo cấu trúc đề thi hạng B
        //  KHÔNG trả LaCauDiemLiet để user không nhận biết
        // ============================================================
        public ActionResult LayDeThi()
        {
            var list = db.Database.SqlQuery<CAU_HOI>("EXEC GET_DE_THI_30_CAU_B").ToList();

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
        //  POST: /ThiThu_B/ChamDiem
        //  Nhận bài làm của user, chấm điểm, trả kết quả
        //  - Đậu nếu ≥ 27/30 câu đúng VÀ không sai điểm liệt
        // ============================================================
        [HttpPost]
        public ActionResult ChamDiem(string hang, List<BaiLamDto_B> baiLam)
        {
            if (string.IsNullOrEmpty(hang)) hang = "B";
            if (baiLam == null) baiLam = new List<BaiLamDto_B>();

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

            int soCauChuaLam = 30 - baiLam.Count;
            int diemDat = 27;  // ✏️ Hạng B: đạt 27/30
            bool dau = (soCauDung >= diemDat) && !saiCauDiemLiet;

            string lyDoRot = "";
            if (!dau)
            {
                if (saiCauDiemLiet) lyDoRot = "Sai câu điểm liệt";
                else lyDoRot = "Không đủ " + diemDat + "/30 câu đúng";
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
        //  API: GET /ThiThu_B/LayChiTietCauHoi?maCauHoi=12&cheDo=thithu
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



    public class BaiLamDto_B
    {
        public int MaCauHoi { get; set; }
        public int MaLuaChonDaChon { get; set; }
    }
}