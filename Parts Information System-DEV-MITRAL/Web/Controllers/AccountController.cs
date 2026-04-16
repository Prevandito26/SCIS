using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using App.Web.Helper;
using App.Web.Models;
using App.Data.Caching;
using System.Text;
using System.Security.Cryptography;
using System.IO;
using App.Service.POST;
using App.Data.Domain;
using System.Web.SessionState;
using App.Service.EMP;
using Microsoft.AspNetCore.Mvc;
using System.Configuration;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using RestSharp;
using System.Net;
using System.Web.Helpers;
using System.Web.UI.WebControls;
using DotNet.Highcharts.Helpers;
using App.Framework;
using NPOI.SS.Formula.Functions;

using System.Configuration;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using RestSharp;
using System.Net;
using System.Web.Helpers;
using System.Web.UI.WebControls;
using DotNet.Highcharts.Helpers;

namespace App.Web.Controllers
{
    public class UserData
    {
        [JsonProperty("userPrincipalName")]
        public string UserPrincipalName { get; set; }
        [JsonProperty("mail")]
        public string Mail { get; set; }
    }

    [SessionState(SessionStateBehavior.Default)]
    public class AccountController : Controller
    {
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        [AllowAnonymous]
        [Route("sign-in")]
        public ActionResult SignIn(string returnUrl)
        {
            ViewBag.Message = "A fresh CAPTCHA image is being displayed!";
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.isMobileDevice = this.isMobileDevice();
            return View();
        }

        [AllowAnonymous]
        [Route("sign-inMsal")]
        public async Task<ActionResult> SignInMsal(string returnUrl)
        {
            try
            {
                ViewBag.ReturnUrl = returnUrl;

                if (System.Web.HttpContext.Current.Session["tu-auth-user"] == null)
                {
                    // tampilkan Form Login
                    ViewBag.ReturnUrl = returnUrl;
                    return View("SignIn");
                }
                string userEmail = System.Web.HttpContext.Current.Session["tu-auth-user"].ToString();
                Session["Email"] = userEmail;
                var item = await Service.Master.UserAcces.GetUserIdByEmail(userEmail);
                var Return = new UserDataLogin();
                if (item == null || string.IsNullOrEmpty(item.UserID))
                {
                    Return = new UserDataLogin()
                    {
                        IsLogin = 1,
                        Email = null
                    };
                }

                if (item.Status.HasValue && item.Status.Value == 0)
                {
                    Return = new UserDataLogin()
                    {
                        IsLogin = 2,
                        Email = null
                    };
                }
                else if (item.Status.HasValue && item.Status.Value == 4)
                {
                    Return = new UserDataLogin()
                    {
                        IsLogin = 3,
                        Email = null
                    };
                }
                else
                {
                    string isAdmin = ("" + item.RoleAccess).ToLower().Contains("administrator") ? "true" : "false";

                    Authentication.WriteCookie(System.Web.HttpContext.Current, item.UserID, item.UserID,
                        item.RoleAccess, item.RoleAccessMode, isAdmin, item.Email, item.FullName, item.UserType.ToLower());

                    Return = new UserDataLogin()
                    {
                        IsLogin = 0,
                        Email = item.Email
                    };
                }
            }
            catch
            {
                return View("NoAccess");
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [Route("sign-in")]
        public async Task<ActionResult> SignIn(UserSignInViewModel model, string returnUrl)
        {
            ViewBag.isMobileDevice = this.isMobileDevice();

            var result = await CheckCaptchaAuthentication(model.Captcha);
            if (result > 0)
            {
                ModelState.AddModelError("", "Authentication failed!.");
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }
            else
            {
                try
                {
                    model.Password = Encrypt(model.Password);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error Authentication");
                }

                var results = await UserCheckAuthenticationVer2(model);
                if (results != null && !string.IsNullOrEmpty(results.Email))
                {
                    Session["Email"] = results.Email.ToLower();
                }

                switch (results.IsLogin)
                {
                    case 0:
                        if (returnUrl != null && returnUrl.Contains("http"))
                        {
                            return Redirect(returnUrl);
                        }
                        return RedirectToLocal(returnUrl);
                    case 1:
                        ModelState.AddModelError("", "Sorry, You do not have an authorize to access.");
                        return View(model);
                    case 2:
                        ModelState.AddModelError("", "Current Account has been locked, please call admin.");
                        return View(model);
                    case 3:
                        ModelState.AddModelError("", "Please login again after " + Domain.SiteConfiguration.LoginDelayTime + " minutes.");
                        return View(model);
                    default:
                        ModelState.AddModelError("", "Invalid login attempt.");
                        return View(model);
                }

            }
        }

        [System.Web.Mvc.HttpPost]
        [AllowAnonymous]
        [Route("sign-inVendor")]
        public async Task<ActionResult> SignInVendor(string user, string token)
        {

            var item = await Service.Master.UserAcces.GetPassword(user, "");
            var itemUserInternal = await Service.POST.IntegrasiEproc.GetUserIdPis(user);

            if (itemUserInternal != "")
            {
                item = await Service.Master.UserAcces.GetPassword(itemUserInternal, "");
                if (item == null)
                {

                    //throw new Exception("Maaf User tidak ditemukan : Username yang di passing adalah : " + (user ?? "Kosong") + " dan token yang diterima adalah : " + (token ?? "Kosong"));
                    return RedirectToAction("SignIn", "Account");
                }
            }

            UserSignInViewModel modelLog = new UserSignInViewModel();
            modelLog.UserID = user;
            try
            {
                modelLog.Password = Encrypt(item.Password);
                if (item != null)
                {
                    var isValidEproc = await IntegrasiEproc.CheckValidationEproc(token);
                    if (isValidEproc)
                    {
                        string isAdmin = ("" + item.RoleAccess).ToLower().Contains("administrator") ? "true" : "false";
                        Authentication.WriteCookie(System.Web.HttpContext.Current, item.UserID, item.UserID, item.RoleAccess, item.RoleAccessMode, isAdmin, item.Email, item.FullName, item.UserType.ToLower());
                        //var GetEmail = await Service.Master.UserAcces.GetEmail(user);
                        Session["Email"] = item.Email;
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        //throw new Exception("Token tidak Valid : Username yang di passing adalah : " + (user ?? "Kosong") + " dan token yang diterima adalah : " + (token ?? "Kosong"));
                        return RedirectToAction("SignIn", "Account");
                    }
                }
                return RedirectToAction("SignIn", "Account");
            }
            catch (Exception ex)
            {
                //throw new Exception("Username yang di passing adalah : " + (user ?? "Kosong") + " dan token yang diterima adalah : " + (token ?? "Kosong"));
                return RedirectToAction("SignIn", "Account");
            }
        }

        [AllowAnonymous]
        [Route("sign-out")]
        public ActionResult SignOut()
        {
            System.Web.HttpContext.Current.Session["tu-auth-user"] = null;
            _cacheManager.Clear();
            Web.Helper.Authentication.DeleteCookies();
            FormsAuthentication.SignOut();
            Session.Abandon();

            //if(this.isMobileDevice())
            //	return View("login.mobile");
            //else
            //	return View("login");
            //var logoutRedirect = System.Configuration.ConfigurationManager.AppSettings["logoutRedirect"];
            //return Redirect(logoutRedirect);
            return View("Logout");

            //return RedirectToAction("SignIn", "Account");
        }

        [Route("change-password")]
        public ActionResult ChangePassword()
        {
            return View();
        }

        [Route("change-password")]
        [HttpPost]
        public async Task<ActionResult> ChangePassword(AccountPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var oldPassword = model.OldPassword;
            var newPassword = model.NewPassword;
            if (oldPassword == newPassword)
            {
                ModelState.AddModelError("", "New Password must be different then current Password ...");
                return View(model);
            }
            if (User.Identity.GetUserId() == newPassword)
            {
                ModelState.AddModelError("", "New Password must be different then User name ...");
                return View(model);
            }


            if (App.Domain.SiteConfiguration.EncryptPassword)
            {
                oldPassword = CalculatedMD5Hash(model.OldPassword);
                newPassword = CalculatedMD5Hash(model.NewPassword);
            }

            var result = await Service.Master.UserAcces.ChangePassword(User.Identity.GetUserId(), oldPassword, newPassword);
            if (result > 0)
            {
                //	var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
                //	if(user != null)
                //	{
                //		await SignInAsync(user, isPersistent: false);
                //	}
                return RedirectToAction("ChangePasswordSuccess");
            }

            if (result < 0)
                ModelState.AddModelError("", "Invalid User-Id or Current Password ...");
            else
                ModelState.AddModelError("", "Change password error ...");
            return View(model);
        }

        [AllowAnonymous]
        public CaptchaImageResult ShowCaptchaImage()
        {
            return new CaptchaImageResult();
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        [Route("access-denied")]
        public ActionResult AccessDenied()
        {
            string c = "You do not have an authorize ..!";
            return View("Error", (object)c);
        }

        [AllowAnonymous]
        [Route("change-password-success")]
        public ActionResult ChangePasswordSuccess()
        {
            string c = "Change Password Success ..!";
            return View("Error", (object)c);
        }

        [AllowAnonymous]
        public JsonResult forgotPassword_Old(string email, string captcha)
        {
            var captchaString = "" + HttpContext.Session["captchastring"].ToString();

            if ((captcha + "").ToLower() != captchaString.ToLower())
            {
                ModelState.AddModelError("", "Authentication failed!.");
                HttpContext.Session.Remove("captchastring");
                return Json(new App.Framework.Mvc.JsonObject { Status = 1, Msg = "Authentication failed!. ..!" });
            }

            var item = Service.Master.UserAcces.GetPassword(email);
            if (item == null)
            {
                ModelState.AddModelError("", "Ooops something wrong, -Id or Current Password");
                return Json(new App.Framework.Mvc.JsonObject { Status = 1, Msg = "Ooops something wrong, please call admin ..!" });
            }
            else
            {
                var emailTo = email;
                var emailCC = "";
                var strUrlAddress = Request.Url.Scheme + "://" + Request.Url.Authority.ToString() + "/";

                string emailBody = "Dear Sir,<br><br>" +
                    "For your information : <br/><br/> " +
                    "Your password : " + item.Password + " <br/> <br/>" +
                    "<br/><br/><br/>Please click here " + strUrlAddress + " login the application.<br/><br/>Has been submitted at <b>" + DateTime.Now.ToString("dd-MMM-yyyy HH:mm") + "</b> by: pis";


                try
                {
                    Framework.Email.SendAsync("Forgot Password", emailTo, emailCC, emailBody);
                }
                catch { }

                return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Update password success" });
            }

            //return View("sign-in");
        }

        [AllowAnonymous]
        public JsonResult forgotPassword(string userid, string Oldpassword, string newpassword, string confirmnewpassword, string captcha)
        {
            //var captchaString = "" + HttpContext.Session["captchastring"].ToString();

            //if ((captcha + "").ToLower() != captchaString.ToLower())
            //{
            //    ModelState.AddModelError("", "Authentication failed!.");
            //    HttpContext.Session.Remove("captchastring");
            //    return Json(new App.Framework.Mvc.JsonObject { Status = 1, Msg = "Authentication failed!. ..!" });
            //}

            var item = Service.Master.UserAcces.GetPasswordNew(userid, Oldpassword);
            if (item == null)
            {
                ModelState.AddModelError("", "Old Pasword not match");
                return Json(new App.Framework.Mvc.JsonObject { Status = 1, Msg = "Old Pasword not match" });
            }


            if (newpassword != confirmnewpassword)
            {
                ModelState.AddModelError("", "New Password not match");
                return Json(new App.Framework.Mvc.JsonObject { Status = 1, Msg = "New Password not match" });
            }
            item.Password = newpassword;
            Service.Master.UserAcces.Update(item, "U");
            //else
            //{

            return Json(new App.Framework.Mvc.JsonObject { Status = 0, Msg = "Update password success" });
            //}

            //return View("sign-in");
        }


        [AllowAnonymous]
        [Route("index-portal/{id}")]
        public ActionResult IndexPortal(string id)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("index", "home");
            }
            else
            {
                string urlReferrer = "", urlPortal = "";
                try
                {
                    urlPortal = ("" + System.Configuration.ConfigurationManager.AppSettings["UrlPortal"]).ToLower();
                    Uri myReferrer = Request.UrlReferrer;
                    urlReferrer = "UrlReferrer: " + myReferrer.ToString();
                }
                catch { }

                if (string.IsNullOrEmpty(urlReferrer) || !urlReferrer.ToLower().Contains(urlPortal))
                {
                    return Redirect("~/access-denied");
                    //return View("../home/index");
                }

                this.Session["redirectportal"] = id;
                return IndexRedirect(id);
            }
        }

        [AllowAnonymous]
        public ActionResult IndexRedirect(string id)
        {
            if (string.IsNullOrEmpty(Session["redirectportal"] + ""))
            {
                Session.Remove("redirectportal");
                return Redirect("~/access-denied");
            }
            Session.Remove("redirectportal");

            bool err = false;
            var item = new Data.Domain.UserAccess();
            try
            {
                item = Service.Master.UserAcces.GetUserRoles(id);
            }
            catch { err = true; }

            if (item == null || string.IsNullOrEmpty(item.UserID) || err)
            {
                return Redirect("~/access-denied");
                //return View("../home/index");
            }

            if (item.Status.HasValue && item.Status.Value == 0)
            {
                return Redirect("~/access-denied");
                //return View("../home/index");
            }

            string isAdmin = ("" + item.RoleAccess).ToLower().Contains("administrator") ? "true" : "false";

            Authentication.WriteCookie(System.Web.HttpContext.Current, item.UserID, item.UserID,
                item.RoleAccess, item.RoleAccessMode, isAdmin, item.Email, item.FullName, item.UserType.ToLower());
            return RedirectToAction("index", "home");
        }

        public static string Encrypt(string clearText)
        {
            byte[] saltBytes = new byte[] { 2, 3, 5, 7, 11, 13, 17, 19 };
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(saltBytes, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 }, 1000);
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }

        public static string Decrypt(string cipherText)
        {
            byte[] saltBytes = new byte[] { 2, 3, 5, 7, 11, 13, 17, 19 };
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(saltBytes, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 }, 1000);
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }

        #region Authentication
        //private async Task<int> UserCheckAuthentication(UserSignInViewModel model)
        //{
        //    return await UserCheckAuthentication(model, false);
        //}

        public class UserDataLogin
        {
            public int IsLogin { get; set; }
            public string Email { get; set; }
        }

        private async Task<UserDataLogin> UserCheckAuthenticationVer2(UserSignInViewModel model)
        {
            return await UserCheckAuthenticationVer2(model, false);
        }

        private async Task<UserDataLogin> UserCheckAuthenticationVer2(UserSignInViewModel model, bool isPortal)
        {
            try
            {
                model.Password = Decrypt(model.Password);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Authentication");
            }

            string userName = model.UserID, hashPassword = model.Password;

            if (App.Domain.SiteConfiguration.EncryptPassword)
            {
                hashPassword = CalculatedMD5Hash(model.Password);
            }

            string pwd = "";
            bool err = false;
            //lempar user data login
            var item = new Data.Domain.UserAccess();

            try
            {
                item = await Service.Master.UserAcces.GetPassword(userName, hashPassword);

                using (SHA256 sha256Hash = SHA256.Create())
                {
                    // ComputeHash - returns byte array
                    byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(item.Password));

                    //  Convert byte array to a string
                    StringBuilder builder = new StringBuilder();
                    for (int i = 0; i < bytes.Length; i++)
                    {
                        builder.Append(bytes[i].ToString("x2"));
                    }
                    pwd = builder.ToString();
                }
            }
            catch { err = true; }

            if (item == null || string.IsNullOrEmpty(item.UserID) || err)
            {
                var Return = new UserDataLogin()
                {
                    IsLogin = 1,
                    Email = null

                };
                return Return;
            }

            if (item.Status.HasValue && item.Status.Value == 0)
            {
                var Return = new UserDataLogin()
                {
                    IsLogin = 2,
                    Email = null

                };
                return Return;
            }
            else if (item.Status.HasValue && item.Status.Value == 4)
            {
                var Return = new UserDataLogin()
                {
                    IsLogin = 3,
                    Email = null

                };
                return Return;
            }

            if (hashPassword != pwd && isPortal == false)
            {
                var wrong = await Service.Master.UserAcces.SetPasswordWrong(userName);
                var Return = new UserDataLogin()
                {
                    IsLogin = 4,
                    Email = null

                };
                return Return;
            }
            else
            {
                string isAdmin = ("" + item.RoleAccess).ToLower().Contains("administrator") ? "true" : "false";

                Authentication.WriteCookie(System.Web.HttpContext.Current, item.UserID, item.UserID,
                    item.RoleAccess, item.RoleAccessMode, isAdmin, item.Email, item.FullName, item.UserType.ToLower());

                // string _url = Url.IsLocalUrl(returnUrl) ? returnUrl : "~/"; //default.aspx";

                if (item.Status.HasValue && item.Status.Value != 1)
                {
                    var clr = await Service.Master.UserAcces.SetPasswordWrongClear(userName);
                }

                //  return (0, item);//RedirectToLocal(_url);
                var Return = new UserDataLogin()
                {
                    IsLogin = 0,
                    Email = item.Email

                };
                return Return;

            }
        }


        //private async Task<int> UserCheckAuthentication(UserSignInViewModel model, bool isPortal)
        //{
        //    try
        //    {
        //        model.Password = Decrypt(model.Password);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error Authentication");
        //    }

        //    string userName = model.UserID, hashPassword = model.Password;

        //    //if (App.Domain.SiteConfiguration.EncryptPassword)
        //    //{
        //    //    hashPassword = CalculatedMD5Hash(model.Password);
        //    //}

        //    string pwd = "";
        //    bool err = false;
        //    //lempar user data login
        //    var item = new Data.Domain.UserAccess();

        //    try
        //    {
        //        item = await Service.Master.UserAcces.GetPassword(userName, hashPassword);

        //        using (SHA256 sha256Hash = SHA256.Create())
        //        {
        //            // ComputeHash - returns byte array  
        //            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(item.Password));

        //            // Convert byte array to a string   
        //            StringBuilder builder = new StringBuilder();
        //            for (int i = 0; i < bytes.Length; i++)
        //            {
        //                builder.Append(bytes[i].ToString("x2"));
        //            }
        //            pwd = builder.ToString();
        //        }
        //    }
        //    catch { err = true; }

        //    if (item == null || string.IsNullOrEmpty(item.UserID) || err)
        //    {
        //        return 1;
        //    }

        //    if (item.Status.HasValue && item.Status.Value == 0)
        //    {
        //        return 2;
        //    }
        //    else if (item.Status.HasValue && item.Status.Value == 4)
        //    {
        //        return 3;
        //    }

        //    if (hashPassword != pwd && isPortal == false)
        //    {
        //        var wrong = await Service.Master.UserAcces.SetPasswordWrong(userName);
        //        return 4;
        //    }
        //    else
        //    {
        //        string isAdmin = ("" + item.RoleAccess).ToLower().Contains("administrator") ? "true" : "false";

        //        Authentication.WriteCookie(System.Web.HttpContext.Current, item.UserID, item.UserID,
        //            item.RoleAccess, item.RoleAccessMode, isAdmin, item.Email, item.FullName, item.UserType.ToLower());

        //        //string _url = Url.IsLocalUrl(returnUrl) ? returnUrl : "~/"; //default.aspx";

        //        if (item.Status.HasValue && item.Status.Value != 1)
        //        {
        //            var clr = await Service.Master.UserAcces.SetPasswordWrongClear(userName);
        //        }

        //        return 0;//RedirectToLocal(_url);
        //    }
        //}

        private static string CalculatedMD5Hash(string strPassword)
        {
            System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] inputbytes = System.Text.Encoding.UTF8.GetBytes(strPassword);
            byte[] hash = md5.ComputeHash(inputbytes);

            string strHash = Convert.ToBase64String(hash);
            return strHash.ToString();
        }

        private async Task<int> CheckCaptchaAuthentication(string text)
        {
            return await CheckCaptchaAuthentication(text, false);
        }

        private async Task<int> CheckCaptchaAuthentication(string text, bool isPortal)
        {
            try
            {
                var captchaString = "" + HttpContext.Session["captchastring"].ToString();
                if ((text + "").ToLower() != captchaString.ToLower())
                {
                    HttpContext.Session.Remove("captchastring");
                    return 1;
                }
                else
                {
                    HttpContext.Session.Remove("captchastring");
                    return 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error Authentication");
            }
        }

        #endregion

        public ActionResult LoginWithMicrosoft()
        {
            string microsoftClientId = ConfigurationManager.AppSettings["MicrosoftClientId"];
            string authUrl = ConfigurationManager.AppSettings["AuthUrl"];

            string microsoftOAuthUrl = $"{authUrl}?" +
                $"client_id={microsoftClientId}" +
                "&response_type=code" +
                $"&redirect_uri={Url.Action("LoginMicrosoft", "Account", null, Request.Url.Scheme)}" +
                "&response_mode=query" +
                "&scope=User.Read";
            return Redirect(microsoftOAuthUrl);
        }

        //    public async Task<ActionResult> LoginMicrosoft(string code)
        //    {
        //        var client = new RestClient(ConfigurationManager.AppSettings["RestClient"]);
        //        var request = new RestRequest();
        //        request.Method = Method.Post;
        //        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
        //        request.AddParameter("grant_type", "authorization_code");
        //        request.AddParameter("code", code);
        //        string redirectUri = Url.Action("LoginMicrosoft", "Account", null, Request.Url.Scheme);
        //        request.AddParameter("redirect_uri", string.Format("{0}", redirectUri));
        //        request.AddParameter("client_id", ConfigurationManager.AppSettings["MicrosoftClientId"]);
        //        request.AddParameter("client_secret", ConfigurationManager.AppSettings["MicrosoftSecretId"]);


        //        RestResponse response = client.Execute(request);
        //        var content = response.Content;
        //        var res = (JObject)JsonConvert.DeserializeObject(content);
        //        var client2 = new RestClient("https://graph.microsoft.com/v1.0/me");
        //        client2.AddDefaultHeader("Authorization", "Bearer " + res["access_token"]);

        //        request = new RestRequest();
        //        request.Method = Method.Get;
        //        var response2 = client2.Execute(request);
        //        var content2 = response2.Content;
        //        var tmp = JsonConvert.DeserializeObject<UserData>(content2);
        //        var ValidData = tmp.Mail;
        //        if (ValidData != null)
        //        {
        //            var checkUser = Service.Master.UserAcces.GetUserbyEmail(ValidData);
        //            Session["msalUser"] = checkUser.UserID;
        //            if (checkUser == null)
        //            {
        //                TempData["ErrorMessage"] = "You are not yet registered in the Application.";
        //                return RedirectToAction("SignIn", "Account");
        //            }
        //            else
        //            {
        //                return RedirectToAction("Index", "Home");
        //            }
        //        }
        //        else
        //        {
        //            TempData["ErrorMessage"] = "User not found or password incorrect.";
        //            return RedirectToAction("SignIn", "Account");
        //        }
        //        return RedirectToAction("SignIn", "Account");
        //    }
    }
}