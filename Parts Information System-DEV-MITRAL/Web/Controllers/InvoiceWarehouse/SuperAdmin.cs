using App.Data.DTO.IW;
using App.Web.Models.InvoiceWarehouse;
using AutoMapper;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;

namespace App.Web.Controllers.InvoiceWarehouse
{
    public partial class InvoiceWarehouseController
    {
        public ActionResult ApprovalPermission()
        {
            return View("SuperAdmin/ApprovalPermission");
        }

        public ActionResult AuthorizationLimit()
        {
            var authLimits = _documentHelper.GetMasterAuthLimitList();
            var viewModel = new InvoiceRequestViewModel()
            {
                AuthLimits = authLimits,
                CurrencyRate = _documentHelper.GetCurrencyRate()
            };

            return View("SuperAdmin/AuthorizationLimit", viewModel);
        }

        public ActionResult EmailAutomation()
        {
            return View("SuperAdmin/EmailAutomation");
        }

        public ActionResult GetAuthLimit()
        {
            List<AuthorizationLimitSettingsViewModel> dataModel = new List<AuthorizationLimitSettingsViewModel>();
            var dbResult = _documentHelper.GetAuthLimitList();
            if (dbResult != null)
            {
                var mapper = Mapper.Map<List<AuthorizationLimitSettingsViewModel>>(dbResult);
                dataModel = mapper;
            }

            var list = JsonConvert.SerializeObject(dataModel,
            Formatting.None,
            new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });

            return Content(list, "application/json");
        }

        [HttpPost]
        public ActionResult UpdateAuthLimit(AuthLimitRequest param)
        {
            param.UserId = User.Identity.GetUserId();

            var datas = _documentHelper.UpdateAuthLimit(param);
            return Json(new { status = "Success" });
        }

        [HttpPost]
        public ActionResult GetListEmailAutomation()
        {
            var datas = _emailAutomationHelper.GetList();
            return Json(new { status = true, data = datas });
        }

        [HttpPost]
        public ActionResult GetListEmailAutomationById(int id)
        {
            var datas = _emailAutomationHelper.GetById(id);
            return Json(new { status = true, data = datas });
        }

        [HttpPost]
        public ActionResult UpdateEmailTemplate(EmailAutomationDTO param)
        {
            param.Body = HttpUtility.UrlDecode(param?.Body);
            param.UpdatedBy = User.Identity.GetUserId();
            var data = _emailAutomationHelper.Update(param);
            return Json(new { status = data });
        }
    }
}