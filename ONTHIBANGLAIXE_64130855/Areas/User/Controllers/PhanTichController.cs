using Newtonsoft.Json;
using ONTHIBANGLAIXE_64130855.Models;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Areas.User.Controllers
{
    public class PhanTichController : Controller
    {
        private const string ML_API_URL = "http://localhost:5000";

        // GET: User/PhanTich
        public async Task<ActionResult> Index()
        {
            // Kiem tra dang nhap
            if (Session["user_id"] == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            int maUser = Convert.ToInt32(Session["user_id"]);

            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromSeconds(15);
                    var response = await httpClient.GetAsync($"{ML_API_URL}/api/tong-hop/{maUser}");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var data = JsonConvert.DeserializeObject<PhanTichTongHopDto>(json);

                        if (data != null && string.IsNullOrEmpty(data.ho_ten) && Session["ho_ten"] != null)
                        {
                            data.ho_ten = Session["ho_ten"].ToString();
                        }

                        return View(data);
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        ViewBag.ChuaCoBaiThi = true;
                        return View();
                    }
                    else
                    {
                        ViewBag.LoiKetNoi = "API loi: " + response.StatusCode;
                        return View();
                    }
                }
            }
            catch (HttpRequestException)
            {
                ViewBag.LoiKetNoi = "Khong ket noi duoc den ML Service. " +
                                    "Vui long khoi dong Flask server (python app.py) tai " + ML_API_URL;
                return View();
            }
            catch (TaskCanceledException)
            {
                ViewBag.LoiKetNoi = "ML Service phan hoi qua cham. Vui long thu lai.";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.LoiKetNoi = "Loi he thong: " + ex.Message;
                return View();
            }
        }

        // GET: User/PhanTich/DoiHang?hang=A1
        public async Task<ActionResult> DoiHang(string hang)
        {
            if (Session["user_id"] == null)
            {
                return Json(new { success = false, error = "Chua dang nhap" },
                    JsonRequestBehavior.AllowGet);
            }

            if (string.IsNullOrEmpty(hang) || (hang != "A1" && hang != "A" && hang != "B"))
            {
                return Json(new { success = false, error = "Hang khong hop le" },
                    JsonRequestBehavior.AllowGet);
            }

            int maUser = Convert.ToInt32(Session["user_id"]);

            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromSeconds(10);

                    var task1 = httpClient.GetAsync($"{ML_API_URL}/api/du-doan-dau-rot/{maUser}/{hang}");
                    var task2 = httpClient.GetAsync($"{ML_API_URL}/api/du-doan-diem/{maUser}/{hang}");
                    await Task.WhenAll(task1, task2);

                    var res1 = await task1;
                    var res2 = await task2;

                    DuDoanDauRotDto dauRot = null;
                    DuDoanDiemDto diem = null;

                    if (res1.IsSuccessStatusCode)
                    {
                        var json1 = await res1.Content.ReadAsStringAsync();
                        dauRot = JsonConvert.DeserializeObject<DuDoanDauRotDto>(json1);
                    }

                    if (res2.IsSuccessStatusCode)
                    {
                        var json2 = await res2.Content.ReadAsStringAsync();
                        diem = JsonConvert.DeserializeObject<DuDoanDiemDto>(json2);
                    }

                    return Json(new
                    {
                        success = true,
                        hang = hang,
                        dau_rot = dauRot,
                        diem = diem
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}