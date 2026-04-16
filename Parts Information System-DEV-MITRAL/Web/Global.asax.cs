using App.Web.Helper;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Xml.Linq;
using Hangfire;
using Hangfire.SqlServer;
using App.Data.MapperProfile;
using App.Web.Models.Mapper;

namespace App.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        public ErrorHelper _errorHelper = new ErrorHelper();

        //private IEnumerable<IDisposable> GetHangfireServers()
        //{
        //    GlobalConfiguration.Configuration
        //        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        //        .UseSimpleAssemblyNameTypeSerializer()
        //        .UseRecommendedSerializerSettings()
        //        .UseSqlServerStorage(connectionString);

        //    yield return new BackgroundJobServer();
        //}
        protected void Application_Error(object sender, EventArgs e)
        {
            var ex = Server?.GetLastError();
            if (ex == null) return;
            _errorHelper?.Error(ex.ToString());
            if (ex is ThreadAbortException) return;
        }
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            //HangfireAspNet.Use(GetHangfireServers);

            //THIS IS ENTITY FRAMEWORK'S STUFF, 
            //TO DISABLE EXCEPTION WHEN A DOMAIN CLASS AND ITS ASSOCIATED TABLE IS FOUND DIFFERENT
            try
            {
                Database.SetInitializer<App.Data.EfDbContext>(null);
            }
            catch (Exception ex)
            {
                var exx = ex.Message;
            }

            //create cache			
            //#if (DEBUG)
            //#else
            //			var partList = Service.Master.PartsLists.GetList();
            //			var partMaping = Service.Imex.PartsMapping.GetList();
            //#endif
            AutoMapper.Mapper.Initialize(x =>
            {
                x.AddProfile<ViewModelMappingProfiles>();
                x.AddProfile<ContextMappingProfiles>();
            });

        }
        private static Regex POSTStringRegex = new Regex(@"/pageviewer", RegexOptions.IgnoreCase);
        private static Regex ExcludedStringRegex = new Regex(@"/bundles/|/Content/|/reports/|/picker/|/sign-in|/sign-inMsal|/authentication365/validate|/sign-out|/sign-inVendor|account/|/initsession|/clearsession/hardclearsession", RegexOptions.IgnoreCase);
        private static Regex ExcludedFileExtensions = new Regex(@"\.(htm|html|axd|cab|css|cur|js|ico|gif|jpg|jpeg|png|rpt|xml)$", RegexOptions.IgnoreCase);

        protected void Application_AuthenticateRequest(Object sender, EventArgs e)
        {
            var urlObj = Request?.Url;
            var reqUrl = urlObj?.AbsoluteUri?.ToLowerInvariant() ?? string.Empty;

            int iPostQn = reqUrl.IndexOf("?", StringComparison.Ordinal);
            if (iPostQn != -1)
            {
                reqUrl = reqUrl.Substring(0, iPostQn);
            }

            if (ExcludedStringRegex.IsMatch(reqUrl))
            {
                return;
            }

            reqUrl = reqUrl.ToLowerInvariant();

            int qIndex = reqUrl.IndexOf('?');
            if (qIndex >= 0)
                reqUrl = reqUrl.Substring(0, qIndex);

            if (POSTStringRegex.IsMatch(reqUrl))
            {
                return;
            }

            int iPostDot = reqUrl.LastIndexOf(".");
            if (iPostDot != -1)
            {
                reqUrl = reqUrl.Substring(iPostDot);
            }

            if (ExcludedFileExtensions.IsMatch(reqUrl))
            {
                return;
            }

            var context = System.Web.HttpContext.Current;
            if (context == null) return;
            Web.Helper.Authentication.GetCookie(context);

            string employeeId = "";
            try { employeeId = User?.Identity?.GetEmployeeName() ?? ""; }
            catch { employeeId = ""; }

            if (string.IsNullOrEmpty(employeeId))
            {
                var loginUrl = FormsAuthentication.LoginUrl ?? "/";
                var path = urlObj?.AbsolutePath?.ToLowerInvariant() ?? "/";
                path = path.Contains("/index-portal") ? "/" : path;

                var appPath = Request?.ApplicationPath ?? "/";
                bool isAuthenticated = false;
                try { isAuthenticated = User?.Identity?.IsAuthenticated ?? false; } catch { }

                if (path == "/" && appPath == path && !isAuthenticated)
                    return;
                else
                    Response?.Redirect(loginUrl);
            }
        }

        #region Sharepoint


        #endregion
        protected void Session_Start(object src, EventArgs e)
        {
            var loginUrl = FormsAuthentication.LoginUrl ?? "/";

            var session = Context?.Session;
            if (session != null)
            {
                if (session.IsNewSession)
                {
                    var sCookieHeader = Request?.Headers?["Cookie"];
                    if (!string.IsNullOrEmpty(sCookieHeader) && sCookieHeader.IndexOf("ASP.NET_SessionId", StringComparison.Ordinal) >= 0)
                    {
                        FormsAuthentication.SignOut();
                        Response?.Redirect(loginUrl);
                    }
                }
            }
        }

        protected void Session_End(object sender, EventArgs e)
        {
            try { Session?.Clear(); } catch { }
        }

        protected void Application_PreSendRequestHeaders()
        {
            var headers = Response?.Headers;
            if (headers == null) return;
            headers.Remove("Server");
            headers.Remove("X-Powered-By");
            headers.Remove("X-AspNet-Version");
            headers.Remove("X-AspNetMvc-Version");
        }
    }
}
