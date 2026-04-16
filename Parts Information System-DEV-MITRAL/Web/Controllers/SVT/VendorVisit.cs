using App.Data.Domain;
using App.Data.Domain.EMCS;
using App.Data.DTO.SVT;
using App.Web.Models.SVT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Results;
using System.Web.Mvc;

namespace App.Web.Controllers.SVT
{
    public partial class SVTController
    {

        #region View
        public ActionResult VendorVisit()
        {
            ViewBag.Title = "Vendor Visit";
            return View();
        }
        #endregion

        #region Datatables
        [HttpPost]
        public JsonResult VendorVisitDatatable(DatatableRequestModel req)
        {
            RespondModel<VendorVisitDTO> respond = new RespondModel<VendorVisitDTO>();
            //var branchs = Service.SVT.VendorVisitService.GetList();
            var dummy = new List<VendorVisitDTO>();
            dummy.Add(new VendorVisitDTO
            {
                Remarks = "",
                Result = "",
                VisitScore = null,
                VendorId = "0002012356",
                VendorName = "AVIAKO SEPINGGAN",
                VisitDate = null,
                BusinessArea = "0G31",
                BranchName = "Balikpapan",
            });
            dummy.Add(new VendorVisitDTO
            {
                Remarks = "",
                Result = "",
                VisitScore = 2,
                VendorId = "0002014958",
                VendorName = "PERKASA SEJAHTERAN",
                VisitDate = new DateTime(2025, 4, 1),
                BusinessArea = "0G31",
                BranchName = "Balikpapan",
            });
            dummy.Add(new VendorVisitDTO
            {
                Remarks = "",
                Result = "",
                VisitScore = 3,
                VendorId = "0002013522",
                VendorName = "Parewa Aero Catering",
                VisitDate = new DateTime(2025, 4, 1),
                BusinessArea = "0G31",
                BranchName = "Balikpapan",
            });
            dummy.Add(new VendorVisitDTO
            {
                Remarks = "",
                Result = "",
                VisitScore = 1,
                VendorId = "0002014485",
                VendorName = "Karindo",
                VisitDate = new DateTime(2025, 4, 1),
                BusinessArea = "0G31",
                BranchName = "Balikpapan",
            });
            dummy.Add(new VendorVisitDTO
            {
                Remarks = "remark",
                Result = "A",
                VisitScore = 2,
                VendorId = "0002012440",
                VendorName = "TJOKRO BERSAUDARA BALIKPAPANINDO",
                VisitDate = new DateTime(2025, 4, 5),
                BusinessArea = "0G31",
                BranchName = "Balikpapan",
            });

            var branchs = dummy;
            respond.draw = req.draw;
            respond.recordsTotal = branchs.Count;
            respond.recordsFiltered = branchs.Count;
            //respond.data = Service.SVT.VendorVisitService.GetListFilter(req.start, req.length);
            respond.data = dummy;
            return Json(respond, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region
        public JsonResult VendorVisitGetVendorsByName(string Name)
        {
            var vendors = Service.SVT.VendorVisitService.GetVendorsByName(Name);
            var options = from value in vendors
                          select new
                          {
                              text = value.VendorName,
                              id = value.VendorId,
                              selected = false,
                          };
            return Json(options, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Create
        [HttpGet]
        public ActionResult VendorVisitCreate()
        {
            ViewBag.crudMode = "I";
            ViewBag.VendorName = new List<SelectListItem>();
            var model = new VendorVisitModel();
            model.VisitDate = DateTime.Now;
            return PartialView("VendorVisitModal", model);
        }
        #endregion

        

        #region Edit
        [HttpGet]
        public ActionResult VendorVisitDetail(string BusinessArea, string VendorId)
        {
            //var VendorVisit = Service.SVT.VendorVisitService.GetOneById(Id);
            //ViewBag.crudMode = "U";
            //ViewBag.VendorName = new List<SelectListItem>();

            var model = Service.SVT.VendorVisitService.GetList(BusinessArea, VendorId);

            if(model.Count <= 0)
            {
                model = new List<VendorVisitDTO>()
                {
                    new VendorVisitDTO{}
                };
            }

            return PartialView("VendorVisitModal", model);
        }

        [HttpPost]
        public ActionResult VendorVisitDetail(string BusinessArea, string VendorId, List<VendorVisitModel> data)
        {
            var result = Service.SVT.VendorVisitService.SaveVendorVisit(new Data.Domain.VendorVisit
            {
                VendorId = VendorId,
                BusinessArea = BusinessArea,
                VisitDate = data[0].VisitDate,
                VisitScore = data[0].VisitScore,
                Remarks = data[0].Remarks,
                Result = data[0].Result
            });

            return RedirectToRoute("/SVT/VendorVisit");
        }
        #endregion

    }
}