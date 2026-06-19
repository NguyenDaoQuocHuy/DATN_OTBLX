using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ONTHIBANGLAIXE_64130855
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "ONTHIBANGLAIXE_64130855.Controllers" }
                //  chỉ định namespace để tránh conflict
                //   với ThiThuController trong Area User.
                //   Route mặc định chỉ tìm controller trong namespace root.
            );
        }
    }
}