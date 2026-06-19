using ONTHIBANGLAIXE_64130855.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Areas.User.Controllers
{
    public class ThiThuController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult OnTap(string hang)
        {
            if (string.IsNullOrEmpty(hang)) return RedirectToAction("Index");
            ViewBag.Hang = hang;
            return View();
        }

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
            return Json(new { success = true, total = result.Count, data = result },
                        JsonRequestBehavior.AllowGet);
        }

        public ActionResult DiemLiet(string hang)
        {
            if (string.IsNullOrEmpty(hang)) return RedirectToAction("Index");
            ViewBag.Hang = hang;
            return View();
        }

        public ActionResult LayCauDiemLiet(string hang)
        {
            if (string.IsNullOrEmpty(hang))
                return Json(new { success = false, message = "Thiếu hạng" }, JsonRequestBehavior.AllowGet);

            var list = db.Database.SqlQuery<CAU_HOI>("EXEC LayCauDiemLiet_A").ToList();
            var result = list.Select(x => new
            {
                MaCauHoi = x.MaCauHoi,
                NoiDung = x.NoiDung,
                HinhAnh = x.HinhAnh,
                MaChuDe = x.MaChuDe,
                LaCauDiemLiet = x.LaCauDiemLiet
            }).ToList();
            return Json(new { success = true, total = result.Count, hang = hang, data = result },
                        JsonRequestBehavior.AllowGet);
        }

        public ActionResult BatDau(string hang)
        {
            if (string.IsNullOrEmpty(hang)) return RedirectToAction("Index");
            ViewBag.Hang = hang;

            if (Session["user_id"] != null)
            {
                Session["ThoiDiemBatDau_" + hang] = DateTime.Now;
            }
            return View();
        }

        public ActionResult KetQua()
        {
            return View();
        }

        public ActionResult LayDeThi()
        {
            var list = db.Database.SqlQuery<CAU_HOI>("EXEC GET_DE_THI_25_CAU_A").ToList();
            var result = list.Select(x => new
            {
                MaCauHoi = x.MaCauHoi,
                NoiDung = x.NoiDung,
                HinhAnh = x.HinhAnh,
                MaChuDe = x.MaChuDe
            }).ToList();
            return Json(new { success = true, total = result.Count, data = result },
                        JsonRequestBehavior.AllowGet);
        }

        //  POST: /User/ThiThu/ChamDiem
        //  ✏️ Lưu đủ 25 câu vào CHI_TIET_BAI_THI (cả câu chưa trả lời)
        [HttpPost]
        public ActionResult ChamDiem(string hang, List<BaiLamDto> baiLam, List<int> danhSachCau)
        {
            if (string.IsNullOrEmpty(hang))
                return Json(new { success = false, message = "Thiếu hạng" });

            if (baiLam == null) baiLam = new List<BaiLamDto>();
            if (danhSachCau == null) danhSachCau = new List<int>();

            int soCauDung = 0;
            int soCauSai = 0;
            bool saiCauDiemLiet = false;
            var chiTietBai = new List<object>();

            // ✏️ Dictionary: MaCauHoi → (MaLuaChon, DungHaySai)  để lookup nhanh
            var dictTraLoi = new Dictionary<int, Tuple<int, bool>>();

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

                dictTraLoi[item.MaCauHoi] = Tuple.Create(item.MaLuaChonDaChon, dung);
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

            //  LƯU LỊCH SỬ - DÙNG EF DbSet
            int? maBaiThiMoi = null;
            if (Session["user_id"] != null)
            {
                try
                {
                    int maNguoiDung = Convert.ToInt32(Session["user_id"]);

                    DateTime thoiDiemBatDau;
                    if (Session["ThoiDiemBatDau_" + hang] != null)
                        thoiDiemBatDau = (DateTime)Session["ThoiDiemBatDau_" + hang];
                    else
                        thoiDiemBatDau = DateTime.Now.AddMinutes(-19);

                    DateTime thoiDiemKetThuc = DateTime.Now;
                    int maHang = (hang == "A") ? 2 : 1;
                    int thoiLuong = (int)(thoiDiemKetThuc - thoiDiemBatDau).TotalSeconds;

                    // 1. INSERT BAI_THI
                    var baiThi = new BAI_THI
                    {
                        MaNguoiDung = maNguoiDung,
                        MaHang = maHang,
                        TenHang = hang,
                        ThoiDiemBatDau = thoiDiemBatDau,
                        ThoiDiemKetThuc = thoiDiemKetThuc,
                        TongSoCau = 25,
                        SoCauDung = soCauDung,
                        Diem = (double)soCauDung,
                        KetQua = dau,
                        SaiCauDiemLiet = saiCauDiemLiet,
                        ThoiLuongLamBai = thoiLuong
                    };

                    db.BAI_THI.Add(baiThi);
                    db.SaveChanges();
                    maBaiThiMoi = baiThi.MaBaiThi;

                    // ✏️ 2. INSERT đủ 25 câu vào CHI_TIET_BAI_THI
                    //   Câu có trả lời: lưu MaLuaChon, DungHaySai
                    //   Câu chưa làm: MaLuaChon = NULL, DungHaySai = NULL
                    foreach (var maCauHoi in danhSachCau)
                    {
                        var chiTiet = new CHI_TIET_BAI_THI
                        {
                            MaBaiThi = maBaiThiMoi.Value,
                            MaCauHoi = maCauHoi,
                            MaLuaChon = null,
                            DungHaySai = null,
                            ThoiGianLam = 0
                        };

                        // Nếu câu này user có trả lời → set giá trị
                        if (dictTraLoi.ContainsKey(maCauHoi))
                        {
                            var tl = dictTraLoi[maCauHoi];
                            chiTiet.MaLuaChon = tl.Item1;
                            chiTiet.DungHaySai = tl.Item2;
                        }

                        db.CHI_TIET_BAI_THI.Add(chiTiet);
                    }
                    db.SaveChanges();

                    Session.Remove("ThoiDiemBatDau_" + hang);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Lỗi lưu lịch sử: " + ex.Message);
                }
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
                maBaiThi = maBaiThiMoi,
                chiTiet = chiTietBai
            });
        }

        public ActionResult LayChiTietCauHoi(int maCauHoi, string cheDo = "")
        {
            if (maCauHoi <= 0)
                return Json(new { success = false, message = "Mã câu hỏi không hợp lệ" },
                            JsonRequestBehavior.AllowGet);

            var cauHoi = db.CAU_HOI.FirstOrDefault(x => x.MaCauHoi == maCauHoi);
            if (cauHoi == null)
                return Json(new { success = false, message = "Không tìm thấy câu hỏi" },
                            JsonRequestBehavior.AllowGet);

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
