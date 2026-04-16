using App.Data.BodyRequest;
using App.Web.App_Start;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Mvc;

namespace App.Web.Controllers.POST
{
    public partial class PostController
    {
        #region view

        public ActionResult ListMilestone()
        {
            ApplicationTitle();
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            PaginatorBoot.Remove("SessionTRN");
            return View();
        }

        #endregion
        #region CRUD
        public async Task<JsonResult>MilestoneCreate(Data.Domain.POST.TrPoMilestone[] items)
        {
            try
            {
                ViewBag.crudMode = CrudModeInsert;
                foreach (var item in items)
                {
                    var crud = Service.POST.TrPOMilestone.Crud(item, "C");
                }

                var email = App.Service.POST.EmailBop.SendEmailCreationMilestone(items);

                return Json(new { status = "SUCCESS", data = items }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException?.Message ?? ex.Message },
                    JsonRequestBehavior.DenyGet);
            }
        }
        
        public JsonResult GetByNoPo(string poNumber)
        {
            try
            {
                var data = Service.POST.TrPOMilestone.GetByNoPo(poNumber);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetByMilestoneStatus()
        {
            try
            {
                var data = Service.POST.TrPOMilestone.GetByMilestoneStatus();
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region check
        //[HttpPost]
        public async Task<JsonResult> GetByMilestoneCheck(string poNumber)
        {
            try
            {
                var datax = await Task.Run(() => Service.POST.TrPOMilestone.GetByMilestoneCheck(poNumber)); // Execute the method asynchronously
                return Json(new { status = "SUCCESS", result = datax }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException?.Message ?? ex.Message }, JsonRequestBehavior.DenyGet);
            }
        }
        
        public async Task<JsonResult> GetListActualPlan(string poNumber)
        {
            try
            {
                var datax = await Task.Run(() => Service.POST.TrPOMilestone.GetListActualPlanService(poNumber)); // Execute the method asynchronously
                return Json(new { status = "SUCCESS", result = datax }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException?.Message ?? ex.Message }, JsonRequestBehavior.DenyGet);
            }
        }

        public async Task<JsonResult> GetMilestoneText(string poNumber)
        {
            try
            {
                var datax = await Task.Run(() => Service.POST.TrPOMilestone.GetMilestoneTextService(poNumber)); 
                return Json(new { status = "SUCCESS", result = datax }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException?.Message ?? ex.Message }, JsonRequestBehavior.DenyGet);
            }
        }
        

        public async Task<JsonResult> UpdateMilestoneBast([FromBody] List<Data.DTO.POST.UpdateRequestMilestone> requests)
        {
            try
            {

                var poNox = requests.FirstOrDefault().PONumber;

                var isBop = await Service.POST.TrPOMilestone.CheckHasMilestoneAsync(poNox);

                if (isBop > 0 && requests.Any(x => x.MilestoneId == 0)) {
                    throw new Exception("PO ini adalah PO BOP. Mohon untuk isi Milestone untuk setiap dokumen!");
                }

                var results = await Service.POST.TrPOMilestone.UpdateMilestoneBastService(requests);


                if(isBop > 0) {
                    var emailProgress = App.Service.POST.EmailBop.SendEmailMilestoneProgress(requests.FirstOrDefault().Id, requests.FirstOrDefault().MilestoneId);
                }
                return Json(new { status = "SUCCESS", results = results, code = 0}, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException?.Message ?? ex.Message, code = 1}, JsonRequestBehavior.DenyGet);
            }
        }



        #endregion

        #region DROPDOWN
        //[HttpPost]
        public async Task<JsonResult> MilestoneDropdown(string poNumber)
        {
            try
            {
                var datax = await Task.Run(() => Service.POST.TrPOMilestone.MilestoneDropdown(poNumber));
                return Json(new { status = "SUCCESS", result = datax }, JsonRequestBehavior.DenyGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException?.Message ?? ex.Message }, JsonRequestBehavior.DenyGet);
            }
        }
        #endregion

        


    }
}