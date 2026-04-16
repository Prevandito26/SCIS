using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using AutoMapper;

namespace PIS.WebAPI
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            UnityConfig.RegisterComponents();
            AutoMapper.Mapper.Initialize(cfg =>
            {
                cfg.AddProfile<App.Data.MapperProfile.ContextMappingProfiles>(); // MappingProfile dari class library
            });
            // AutoMapper.Mapper.Configuration.AssertConfigurationIsValid();             
        }

		protected void Application_BeginRequest(object sender, EventArgs e)
		{
			var req = HttpContext.Current.Request;
			var res = HttpContext.Current.Response;

			var origin = req.Headers["Origin"];
			if (string.IsNullOrEmpty(origin)) return;

			if (origin.EndsWith(".trakindo.co.id", StringComparison.OrdinalIgnoreCase))
			{
				res.AddHeader("Access-Control-Allow-Origin", origin);
				res.AddHeader("Access-Control-Allow-Credentials", "true");
				res.AddHeader("Vary", "Origin");

				if (req.HttpMethod == "OPTIONS")
				{
					res.AddHeader("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS, PATCH");
					res.AddHeader("Access-Control-Allow-Headers", "Content-Type, Authorization, X-Requested-With");
					res.StatusCode = 204;
					HttpContext.Current.ApplicationInstance.CompleteRequest();
				}
			}
		}
	}
}
