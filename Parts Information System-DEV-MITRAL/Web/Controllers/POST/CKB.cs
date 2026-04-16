using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using App.Data.Domain.POST;
using App.Data.Domain.POST.CKB;
using App.Web.Models;
using DocumentFormat.OpenXml.ExtendedProperties;

namespace App.Web.Controllers.POST
{
    public partial class PostController
    {

        #region view
        public ActionResult InvoiceCKBApproval() {
            ViewBag.Menu = 19;
            return View();
        }

        public ActionResult InvoiceCKBToSAP() {
            ViewBag.Menu = 19;
            return View();
        }

        public ActionResult InvoiceCKBApprovalDetail(long id, string code) {
            //ViewBag.Menu = 3;
            var dto = Service.POST.CkbService.GetInvoiceCKBDetail(id);

            var model = new InvoiceCKBDetailViewModel {
                Model = dto,
            };

            return View(model);
        }

        public ActionResult InvoiceCKBApprovalEdit(long id) {
            //ViewBag.Menu = 3;
            var dto = Service.POST.CkbService.GetInvoiceCKBDetail(id);

            var model = new InvoiceCKBDetailViewModel {
                Model = dto,
            };

            return View(model);
        }

        public ActionResult ShipmentView() {
            ViewBag.Menu = 7;
            return View();
        }

        #endregion

        #region logic
        public JsonResult ProcessToSAP() {
            try {
                var data = Service.POST.CkbService.ProcessToSAP();
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetLogApproval(LogApprovalParam model) {
            try {
                var data = Service.POST.CkbService.GetLogApproval(model);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult InvoiceCKBDetailSave(long id, string costCenter, string glAccount) {
            try {
                var data = Service.POST.CkbService.SaveDetailInvoice(id, costCenter, glAccount);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult SubmitInvoiceCKBApproval(GetDataApprovalCKB[] model, string notes, string type) {
            try {
                var data = Service.POST.CkbService.InvoiceCKBApproval(model, notes, type);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDataInvoiceCKBApproval(InvoiceCKBApprovalParam model) {
            try {
                var data = Service.POST.CkbService.GetDataInvoiceCKBApproval(model);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDataInvoiceCKBToSAP(InvoiceToSAPParam model) {
            try {
                var data = Service.POST.CkbService.GetDataInvoiceCKBToSAP(model);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetCalculateReRoute(DropdownReRoute[] newDest, DropdownReRoute[] newSerTy) {
            try {
                var data = Service.POST.CkbService.GetCalculateReRoute(newDest, newSerTy);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GeneratedShipment(string poNum) {
            try {
                var data = Service.POST.CkbService.GeneratedShipment(poNum);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult SubmitReRoute(DropdownReRoute[] newDest, DropdownReRoute[] newSerTy) {
            try {
                var data = Service.POST.CkbService.SubmitReRoute(newDest, newSerTy);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDataHistoryCkbByPonum(string poNum, string flag) {
            try {
                var data = Service.POST.CkbService.GetDataHistoryShipmentByPoNum(poNum, flag);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDataTrackingShipmentCkb(ShipmentTrackingCkb model) {
            try {
                var data = Service.POST.CkbService.GetDataTrackingShipment(model);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDataCalculateShipmentRateCkb(ShipmentRateCkb model) {
            try {

                using (var dbx = new Data.POSTContext()) {
                    var adc = dbx.AddressCode.Where(x => x.AddressNumber == model.DeliveryPoint).FirstOrDefault();

                    model.DeliveryPoint = adc.AddCode.ToString();
                }  

                var data = Service.POST.CkbService.GetCalculateShipmentRate(model);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDataDeliverToCkb(DeliverToCkbParam model) {
            try {
                var data = Service.POST.CkbService.GetDataDeliverToCkb(model);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSummaryDeliverToCkb(SummaryDeliverToCkbParam[] model, string deliveryPoint, string serviceType, string deliveryPointId, string serviceTypeId, string poNum) {
            try {
                var data = Service.POST.CkbService.GetDataSumaryDeliverToCkb(model, deliveryPoint, serviceType, deliveryPointId, serviceTypeId);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult SubmitDeliverToCkb(SummaryDeliverToCkbParam[] model, string deliveryPointId, string serviceTypeId, string poNum) {
            try {
                var data = Service.POST.CkbService.SaveShipmentCkb(model, deliveryPointId, serviceTypeId, poNum);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region dropdown
        public JsonResult GetSelectDeliveryPoint(string search) {
            try {
                var data = Service.POST.Global.GetSelectDeliveryPointCkb(search);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSelectMasterPlant(string search) {
            try {
                var data = Service.POST.Global.GetSelectMasterPlantCkb(search);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSelectDestinationCkb(string search) {
            try {
                var data = Service.POST.Global.GetSelectDestinationCkb(search);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSelectServiceTypeCkb(string search, string menuId) {
            try {
                var data = Service.POST.Global.GetSelectServiceTypeCkb(search, menuId);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSelectAddItemsDeliverToCkb(string search, string poNum) {
            try {
                var data = Service.POST.CkbService.GetSelectAddItemsDeliverToCkb(search, poNum);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSelectOriginDeliverToCkb(string search) {
            try {
                var data = Service.POST.CkbService.GetSelectOriginDeliverToCkb(search);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSelectShipmentNumberCkb(string search) {
            try {
                var data = Service.POST.CkbService.GetSelectShipmentNumberCkb(search);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetSelectDANoCkb(string search, string user) {
            try {
                var data = Service.POST.CkbService.GetSelectDAnoCkb(search, user);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region excel
        public JsonResult DownloadExcelInvoiceCKBApproval(InvoiceCKBApprovalParam model) {
            Guid guid = Guid.NewGuid();
            Session[guid.ToString()] = DownloadToExcelInvoiceApproval(model);

            return Json(guid.ToString(), JsonRequestBehavior.AllowGet);
        }

        public FileResult DownloadResultInvoiceApproval(string guid) {
            return Session[guid] as FileResult;
        }

        private FileResult DownloadToExcelInvoiceApproval(InvoiceCKBApprovalParam model) {
            try {

                var output = Service.POST.CkbService.DownloadToExcelInvoiceApproval(model);
                return File(output.ToArray(),
                 "application/vnd.ms-excel",
                 "InvoiceApproval.xlsx");
            }
            catch (Exception ex) {
                //Write the Workbook to a memory stream
                MemoryStream output = new MemoryStream();

                //Return the result to the end user
                return File(output.ToArray(),   //The binary data of the XLS file
                 "application/vnd.ms-excel",//MIME type of Excel files
                 "InvoiceApproval.xlsx");    //Suggested file name in the "Save as" dialog which will be displayed to the end user
            }
        }
        #endregion
    }
}