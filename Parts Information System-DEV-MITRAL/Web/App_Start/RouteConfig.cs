using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace App.Web
{
	public class RouteConfig
	{

		public static void RegisterRoutes(RouteCollection routes)
		{
			routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
			routes.MapMvcAttributeRoutes();
           
            routes.MapRoute(
                    name: "GetBusinessAreaSelectOption",
                    url: "EPR/GetBusinessAreaSelectOption",
                    defaults: new { controller = "EPR", action = "GetBusinessAreaSelectOption" }
            );
       
            routes.MapRoute(
                    name: "GetProfitCenterSelectOption",
                    url: "EPR/GetProfitCenterSelectOption",
                    defaults: new { controller = "EPR", action = "GetProfitCenterSelectOption" }
            );

            routes.MapRoute(
					name: "Default",
					url: "{controller}/{action}/{id}",
					defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
			);
		}
	}
}
