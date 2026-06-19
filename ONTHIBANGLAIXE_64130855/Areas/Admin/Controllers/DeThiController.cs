using ONTHIBANGLAIXE_64130855.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ONTHIBANGLAIXE_64130855.Areas.Admin.Controllers
{
    public class DeThiController : Controller
    {
        private ONTHI_BANGLAI_64130855Entities5 db = new ONTHI_BANGLAI_64130855Entities5();
        // GET: Admin/DeThi
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult TaoDeThi()
        {
            var list = db.Database
                .SqlQuery<CAU_HOI>("EXEC GET_DE_THI_25_CAU_A")
                .ToList();

            return Json(new
            {
                success = true,
                data = list
            }, JsonRequestBehavior.AllowGet);
        }

    }
}