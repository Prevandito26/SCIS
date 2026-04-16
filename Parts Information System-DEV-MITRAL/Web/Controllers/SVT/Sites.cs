using App.Data.Domain;
using App.Data.DTO.SVT;
using App.Web.Models.SVT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace App.Web.Controllers.SVT
{
    public partial class SVTController
    {

        #region View
        public ActionResult Sites()
        {
            ViewBag.Title = "Sites";
            return View();
        }
        #endregion

        #region Datatables
        public JsonResult SitesDatatable(DatatableRequestModel req)
        {
            RespondModel<BranchDTO> respond = new RespondModel<BranchDTO>();
            var Sites = Service.SVT.BranchService.GetList("site", req.search.value);
            respond.draw = req.draw;
            respond.recordsTotal = Sites.Count;
            respond.recordsFiltered = Sites.Count;
            respond.data = Service.SVT.BranchService.GetListFilter("site",req.start, req.length, req.search.value);
            return Json(respond, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public JsonResult GetSites()
        {
            RespondModel<BranchDTO> respond = new RespondModel<BranchDTO>();
            var sites = Service.SVT.BranchService.GetList("site");
            return Json(sites, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetSitesExport(string name)
        {
            var sites = Service.SVT.SiteService.GetSitesByName(name);
            return Json(sites, JsonRequestBehavior.AllowGet);
        }

        #region Create
        [HttpGet]
        public ActionResult SitesCreate()
        {
            ViewBag.crudMode = "I";
            List<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Text = "-- SELECT CATEGORY --", Value = "", Selected = true });
            items.Add(new SelectListItem { Text = "A", Value = "A" });
            items.Add(new SelectListItem { Text = "B", Value = "B" });
            items.Add(new SelectListItem { Text = "C", Value = "C" });
            ViewBag.Category = items;
            ViewBag.Name = new List<SelectListItem>();
            var model = new App.Data.Domain.Branch();

            return PartialView("SitesModal", model);
        }
        #endregion

        #region Create 
        [HttpPost]
        public ActionResult SitesCreate(Branch site)
        {
            if (ModelState.IsValid)
            {
                var model = new Branch
                {
                    BusinessArea = site.BusinessArea,
                    Name = site.Name,
                    Category = site.Category,
                    Type = "site"
                };
                var isSuccess = Service.SVT.BranchService.AddBranch(model);
                
                if(!isSuccess) return Json(new App.Framework.Mvc.JsonObject { Status = 1, Msg = "Add data failed!\nmake sure the site you try to add is not existing in the list." }, JsonRequestBehavior.AllowGet);

                return JsonCRUDMessage("I");
            }
            List<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Text = "-- SELECT CATEGORY --", Value = "", Selected = true });
            items.Add(new SelectListItem { Text = "A", Value = "A" });
            items.Add(new SelectListItem { Text = "B", Value = "B" });
            items.Add(new SelectListItem { Text = "C", Value = "C" });
            ViewBag.crudMode = "I";
            ViewBag.Category = items;
            return PartialView("SitesModal", site);
        }
        #endregion

        #region Edit
        [HttpGet]
        public ActionResult SitesEdit(string Id)
        {
            var site = Service.SVT.BranchService.GetOneById(Id);
            List<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Text = "-- SELECT CATEGORY --", Value = "", Selected = site.Category == null });
            items.Add(new SelectListItem { Text = "A", Value = "A", Selected = site.Category == "A" });
            items.Add(new SelectListItem { Text = "B", Value = "B", Selected = site.Category == "B" });
            items.Add(new SelectListItem { Text = "C", Value = "C", Selected = site.Category == "C" });

            var model = new Branch()
            {
                BusinessArea = site.BusinessArea,
                Name = site.Name,
                Category = site.Category
            };
            ViewBag.crudMode = "U";
            ViewBag.Category = items;
            return PartialView("SitesModal", model);
        }
        #endregion

        #region Post Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SitesEdit(Branch item)
        {
            var model = Service.SVT.BranchService.SaveBranch(item);
            if (model)
            {
                return JsonCRUDMessage("U");
            }
            return Json(new { success = false });
        }
        #endregion

        #region Post Delete
        [HttpPost]
        public JsonResult SitesDelete(string Id)
        {
            var model = Service.SVT.BranchService.RemoveBranch(Id);
            if (model)
            {
                return JsonCRUDMessage("D");
            }
            return Json(new { success = false });
        }
        #endregion

    }
}