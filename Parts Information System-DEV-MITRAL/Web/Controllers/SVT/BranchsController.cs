using App.Data.Domain;
using App.Data.DTO.SVT;
using App.Web.Models.SVT;
using DocumentFormat.OpenXml.Wordprocessing;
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
        public ActionResult Branchs()
        {
            ViewBag.Title = "Branches";
            return View();
        }
        #endregion

        #region Datatables
        [HttpPost]
        public JsonResult BranchsDatatable(DatatableRequestModel req)
        {
            RespondModel<BranchDTO> respond = new RespondModel<BranchDTO>();
            var branchs = Service.SVT.BranchService.GetList("branch", req.search.value);
            respond.draw = req.draw;
            respond.recordsTotal = branchs.Count;
            respond.recordsFiltered = branchs.Count;
            respond.data = Service.SVT.BranchService.GetListFilter("branch", req.start, req.length, req.search.value);
            return Json(respond, JsonRequestBehavior.AllowGet);
        }
        #endregion

        [HttpGet]
        public JsonResult GetBranches()
        {
            RespondModel<BranchDTO> respond = new RespondModel<BranchDTO>();
            var branchs = Service.SVT.BranchService.GetBranchesByName("branch");
            return Json(branchs, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetBranchesByName(string name)
        {
            var employees = Service.SVT.BranchService.GetBranchesByName(name);
            var options = from value in employees
                          select new
                          {
                              text = value.Name,
                              id = value.BusinessArea,
                              name = value.Name,
                              selected = false,
                          };
            return Json(options, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetBranchesExport(string name)
        {
            var branches = Service.SVT.BranchService.GetBranchesByName(name);
            return Json(branches, JsonRequestBehavior.AllowGet);
        }

        #region List Branch & Site
        public JsonResult GetListBranchsAndSites(string Name)
        {
            List<BranchDTO> Regionals = Service.SVT.BranchService.GetListBranchAndSite(Name);
            var options = from value in Regionals
                          select new
                          {
                              text = value.Name,
                              BusinessArea = value.BusinessArea.ToString(),
                              name = value.Name,
                              type = value.Type,
                              selected = false,
                          };
            return Json(options, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Create
        [HttpGet]
        public ActionResult BranchCreate()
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

            return PartialView("BranchsModal", model);
        }
        #endregion

        #region Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BranchCreate(Branch branch)
        {
            if (ModelState.IsValid)
            {
                var model = new Branch
                {
                    BusinessArea = branch.BusinessArea,
                    Name = branch.Name,
                    Category = branch.Category,
                    Type = "branch"
                };
                var isSuccess = Service.SVT.BranchService.AddBranch(model);

                if (!isSuccess) return Json(new App.Framework.Mvc.JsonObject { Status = 1, Msg = "Add data failed!\nmake sure the branch you try to add is not existing in the list." }, JsonRequestBehavior.AllowGet);
                return JsonCRUDMessage("I");
            }

            List<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Text = "-- SELECT CATEGORY --", Value = "", Selected = true });
            items.Add(new SelectListItem { Text = "A", Value = "A" });
            items.Add(new SelectListItem { Text = "B", Value = "B" });
            items.Add(new SelectListItem { Text = "C", Value = "C" });
            ViewBag.crudMode = "I";
            ViewBag.Category = items;
            ViewBag.Name = new List<SelectListItem>();
            return PartialView("BranchsModal", branch);
        }
        #endregion

        #region Edit
        [HttpGet]
        public ActionResult BranchsEdit(string Id)
        {

            var branch = Service.SVT.BranchService.GetOneById(Id);
            List<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Text = "-- SELECT CATEGORY --", Value = "", Selected = branch.Category == null });
            items.Add(new SelectListItem { Text = "A", Value = "A", Selected = branch.Category == "A" });
            items.Add(new SelectListItem { Text = "B", Value = "B", Selected = branch.Category == "B" });
            items.Add(new SelectListItem { Text = "C", Value = "C", Selected = branch.Category == "C" });

            var model = new App.Data.Domain.Branch()
            {
                BusinessArea = branch.BusinessArea,
                Name = branch.Name,
                Category = branch.Category
            };
            ViewBag.crudMode = "U";
            ViewBag.Category = items;
            return PartialView("BranchsModal", model);
        }
        #endregion

        #region Post Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BranchsEdit(Branch item)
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
        public JsonResult BranchsDelete(string Id)
        {
            if (ModelState.IsValid)
            {
                var model = Service.SVT.BranchService.RemoveBranch(Id);
                if (model)
                {
                    return JsonCRUDMessage("D");
                }
            }
            return Json(new { success = false });
        }
        #endregion

    }
}