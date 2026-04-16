using System;
using System.Linq;
using System.Web.Mvc;
using System.Collections.Specialized;

using System.Net;
using System.Net.Http.Headers;
using System.IO;

using Newtonsoft.Json;
using System.Web;

namespace App.Web.Controllers
{
    [AllowAnonymous]
    public class Authentication365Controller : Controller
    {
        // GET: Authentication365
		[AllowAnonymous]
        public ActionResult Index()
        {
            return Json("Ok", JsonRequestBehavior.AllowGet);
        }
		
		[HttpGet]
        public string CurrentUser()
        {
            string result = string.Empty;

            try
            {
                result = System.Web.HttpContext.Current.Session["tu-auth-user"].ToString();
            }
            catch (Exception ex)
            {
                //result = "Error: " + ex.Message;
            }

            return result;
        }
		
		public string ValidateWeb()
        {
            string result = "error|";

            bool isAll_Ok = false;
            string userPrincipalName = string.Empty;

            string accessToken = Header(Request.Headers, "Authorization");

            try
            {
                var httpReq = (HttpWebRequest)WebRequest.Create(@"https://graph.microsoft.com/v1.0/me");
                httpReq.ContentType = @"application/json";
                httpReq.Method = "GET";
                httpReq.Accept = @"text/html, application/json";
                httpReq.Headers.Add("Authorization", accessToken);

                string resultJSON = string.Empty;
                string messageJson = string.Empty;

                //Send Request
                /*using (var streamWriter = new StreamWriter(httpReq.GetRequestStream()))
                {
                    streamWriter.Write(messageJson);
                }*/

                using (HttpWebResponse response = httpReq.GetResponse() as HttpWebResponse)
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        resultJSON = reader.ReadToEnd();

                        try
                        {
                            dynamic results = JsonConvert.DeserializeObject<dynamic>(resultJSON);
                            userPrincipalName = results.mail;

                            if (string.IsNullOrEmpty(userPrincipalName))
                            {
                                userPrincipalName = results.userPrincipalName;
                            }

                            isAll_Ok = true;
                        }
                        catch { }
                    }
                }

                //result = resultJSON;
            }
            catch (Exception ex)
            {
                result = "Error: " + ex.Message + " ini Error [" + accessToken + "]";
            }

            if (isAll_Ok)
            {
                result = "success|" + userPrincipalName;

                try
                {
                    System.Web.HttpContext.Current.Session["tu-auth-user"] = userPrincipalName;
                    string email = System.Web.HttpContext.Current.Session["tu-auth-user"].ToString();
                    //var userInfos = Service.Master.UserAcces.GetIdbyEmail(email);
                    //System.Web.HttpContext.Current.Session["UserID"] = userInfos.UserID;
                    //System.Web.HttpContext.Current.Session["UserType"] = userInfos.UserType;

                    HttpCookie userInfo = new HttpCookie("userInfo");
                    userInfo["Email"] = userPrincipalName;
                    userInfo.Expires.Add(new TimeSpan(0, 1, 0));
                    Response.Cookies.Add(userInfo);
                }
                catch (Exception ex)
                {
                    //result = "Error set Session: " + ex.Message;
                }
            }

            return result;
        }

        [AllowAnonymous]
        public string Validate()
        {
            string result = "error|";

            bool isAll_Ok = false;
            string userPrincipalName = string.Empty;

            string accessToken = Header(Request.Headers, "Authorization");

            try
            {
                var httpReq = (HttpWebRequest)WebRequest.Create(@"https://graph.microsoft.com/v1.0/me");
                httpReq.ContentType = @"application/json";
                httpReq.Method = "GET";
                httpReq.Accept = @"text/html, application/json";
                httpReq.Headers.Add("Authorization", accessToken);

                string resultJSON = string.Empty;
                string messageJson = string.Empty;

                //Send Request
                /*using (var streamWriter = new StreamWriter(httpReq.GetRequestStream()))
                {
                    streamWriter.Write(messageJson);
                }*/

                using (HttpWebResponse response = httpReq.GetResponse() as HttpWebResponse)
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        resultJSON = reader.ReadToEnd();

                        try
                        {
                            dynamic results = JsonConvert.DeserializeObject<dynamic>(resultJSON);
                            userPrincipalName = results.mail;

                            if (string.IsNullOrEmpty(userPrincipalName))
                            {
                                userPrincipalName = results.userPrincipalName;
                            }

                            isAll_Ok = true;
                        }
                        catch { }
                    }
                }

                //result = resultJSON;
            }
            catch (Exception ex)
            {
                result = "Error: " + ex.Message + " ini Error [" + accessToken + "]";
            }

            if (isAll_Ok)
            {
                result = "success|" + userPrincipalName;

                try
                {
                    System.Web.HttpContext.Current.Session["tu-auth-user"] = userPrincipalName;
                    System.Web.HttpContext.Current.Session["tu-auth-token"] = NormalizeBearer(accessToken);
                }
                catch (Exception ex)
                {
                    //result = "Error set Session: " + ex.Message;
                }
            }

            return result;
        }

        [HttpGet]
        public string Logout()
        {
            string result = string.Empty;

            try
            {
                System.Web.HttpContext.Current.Session["tu-auth-user"] = null;
                System.Web.HttpContext.Current.Session["tu-auth-token"] = null;
            }
            catch {}

            result = "ok";

            return result;
        }

        [HttpGet]
        public string Version()
        {
            string result = "2023-08-29 || 15:55";

            return result;
        }

        private static string Header(NameValueCollection p_headers)
        {
            string result = "";

            try
            {
                foreach (string key in p_headers.AllKeys)
                {
                    result += $"[{key} = {p_headers[key]}]";
                }
            }
            catch { }

            return result;
        }

        private static string Header(NameValueCollection p_headers, string p_key)
        {
            string result = "";

            try
            {
                result = p_headers[p_key];
            }
            catch {}

            return result;
        }

        private static string Header(HttpRequestHeaders p_headers, string p_key)
        {
            string result = "";

            try
            {
                if (p_headers.Contains(p_key))
                {
                    result = p_headers.GetValues(p_key).First();
                }
            }
            catch { }

            return result;
        }

        private static string NormalizeBearer(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            return value.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? value : $"Bearer {value}";
        }
    }
}