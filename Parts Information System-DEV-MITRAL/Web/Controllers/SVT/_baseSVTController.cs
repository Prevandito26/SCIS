using App.Data.Domain;
using App.Framework.Mvc;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace App.Web.Controllers.SVT
{
    public partial class SVTController : App.Framework.Mvc.BaseController
    {
        public static string UserID = "";
        public static string UserRole = "";
        private static List<string> UserBranchCode = new List<string>();

        public SVTController()
        {
            InitializeUserInfo();
        }

        private void InitializeUserInfo()
        {
            try
            {
                UserID = UserInfo.UserId;
                UserRole = UserInfo.UserRole;
            }
            catch (Exception ex)
            {
                throw new Exception("Error initializing user information", ex);
            }
        }

        public static List<string> GetUserBranchCode()
        {
            try
            {
                UserBranchCode.Clear();
                if (UserBranchCode.Count > 0) return UserBranchCode;

                if (UserRole.Contains("SVTAdmin") || UserRole.Contains("SVTVisitor") || UserRole == "Administrator")
                {
                    var Branches = Service.SVT.BranchService.GetListBranchAndSite();

                    foreach (var branch in Branches)
                    {
                        UserBranchCode.Add(branch.BusinessArea);
                    }
                }
                else
                {
                    var user = Service.SVT.UserService.GetOneByLanId(UserID);
                    foreach (var branch in user.UserBranchs)
                    {
                        UserBranchCode.Add(branch.BusinessArea);
                    }
                }

                return UserBranchCode;
            }
            catch (Exception ex) { 
                return UserBranchCode;
            }

        }

        [HttpGet]
        public ActionResult NoAccess()
        {
            ViewBag.Title = "";
            return View();
        }

        [HttpGet]
        public JsonResult GetDatetime()
        {
            try
            {
                DateTime datetime = DateTime.Now;
                return Json(new { Status = 0, result = datetime.ToString("o")}, JsonRequestBehavior.AllowGet);
            } catch(Exception e)
            {
                return Json(new { Status = 1, Msg = "Error: "+ e.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult CheckUser()
        {
            try
            {
                return Json(new { Status = 0, result = new { roles = UserRole, name = UserInfo.EmployeeName, userId = UserID, email = UserInfo.Email, branches = GetUserBranchCode() } }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { Status = 1, Msg = "Error: " + e.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public Boolean HasAccess(string[] allowed)
        {
            if (!allowed.Any(allow => UserRole.Split(',').Any(role => role == allow))) return false;
            return true;
        }

    }


}