using App.Data.Domain;
using App.Data.Domain.EMCS;
using App.Data.Domain.POST;
using App.Data.DTO.SVT;
using App.Service.SVT;
using App.Web.Models.SVT;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Windows.Interop;

namespace App.Web.Controllers.SVT
{
    public partial class SVTController
    {
        #region View
        public ActionResult UserBranchs()
        {
            ViewBag.Title = "User Branchs";
            return View();
        }
        #endregion

        #region Datatables
        public JsonResult UserBranchsDatatable(DatatableRequestModel req)
        {
            RespondModel<Data.DTO.SVT.UserBranchDTO> respond = new RespondModel<Data.DTO.SVT.UserBranchDTO>();
            var userBranchs = Service.SVT.UserService.GetList(req.search.value == null ? "" : req.search.value, req.columns[5].search.value == null ? "" : req.columns[5].search.value);
            respond.draw = req.draw;
            respond.recordsTotal = userBranchs.Count;
            respond.recordsFiltered = userBranchs.Count;
            respond.data = Service.SVT.UserService.GetListFilter(req.start, req.length, req.search.value == null ? "" : req.search.value, req.columns[5].search.value == null ? "" : req.columns[5].search.value);
            return Json(respond, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Create
        public System.Web.Mvc.MultiSelectList GetBranchs(string[] selectedValues)
        {
            List<BranchDTO> Branchs = Service.SVT.BranchService.GetListBranchAndSite();
            IEnumerable<SelectListItem> items = from value in Branchs
                                                select new SelectListItem
                                                {
                                                    Text = value.Name,
                                                    Value = value.BusinessArea,
                                                    Group = new SelectListGroup { Name = value.Type },
                                                    Selected = false,
                                                };
            return new System.Web.Mvc.MultiSelectList(items, "Value", "Text", selectedValues);
        }

        [HttpGet]
        public ActionResult UserBranchsCreate()
        {
            var model = new App.Data.Domain.User();
            ViewBag.Title = "User Branchs";
            ViewBag.crudMode = "I";
            ViewBag.Branchs = GetBranchs(null);
            ViewBag.LanId = new List<SelectListItem>();
            ViewBag.Name = new List<SelectListItem>();
            return PartialView("UserBranchsModal", model);
        }
        #endregion


        //[HttpGet]
        public JsonResult UserBranchsGetEmployeeByLanId(string LanId)
        {
            var employees = Service.SVT.EmployeeService.GetOneByEmployeeXupj(LanId);
            var options = from value in employees
                          select new
                          {
                              text = value.Employee_xupj,
                              id = value.Employee_xupj,
                              name = value.Employee_Name,
                              email = value.Email,
                              selected = false,
                          };
            return Json(options, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UserBranchsGetEmployeeByName(string Name)
        {
            var employees = Service.SVT.EmployeeService.GetOneByName(Name);
            var options = from value in employees
                          select new
                          {
                              text = value.Employee_Name,
                              id = value.Employee_xupj,
                              name = value.Employee_Name,
                              email = value.Email,
                              selected = false,
                          };
            return Json(options, JsonRequestBehavior.AllowGet);
        }

        #region Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UserBranchsCreate(UserBranchSvtModel item)
        {
            if (ModelState.IsValid)
            {
                IEnumerable<Branch> branchs = from value in item.Branchs
                                              select new Branch
                                              {
                                                  BusinessArea = value,
                                              };
                var model = new App.Data.Domain.User
                {
                    LanId = item.LanId,
                    Name = item.Name,
                    Email = item.Email,
                    Branchs = branchs
                };

                var AddUser = Service.SVT.UserService.AddUser(model);
                if (!AddUser) return Json(new { Status = 1, Msg = "Add user failed!\nmake sure the user you try to add is not existing in the list." });

                return JsonCRUDMessage("I");
            }
            //return Json(new { success = false });
            

            ViewBag.Title = "User Branchs";
            ViewBag.crudMode = "I";
            ViewBag.Branchs = GetBranchs(null);
            return PartialView("UserBranchsModal", item);
        }
        #endregion

        #region Edit
        [HttpGet]
        public ActionResult UserBranchsEdit(long Id)
        {
            var model = Service.SVT.UserService.GetOneById(Id);

            int length = model.UserBranchs.Count;
            string[] selectedValues = new string[length];
            int i = 0;
            foreach (var value in model.UserBranchs)
            {
                selectedValues[i] = value.BusinessArea;
                i++;
            }

            ViewBag.Title = "User Branchs";
            ViewBag.crudMode = "U";
            ViewBag.Branchs = GetBranchs(selectedValues);
            ViewBag.LanId = model.LanId;
            ViewBag.Name = model.Name;
            return PartialView("UserBranchsModal", model);
        }
        #endregion

        #region Post Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult UserBranchsEdit(UserBranchSvtModel item)
        {
            //if (ModelState.IsValid)
            //{
            IEnumerable<Branch> branchs = from value in item.Branchs
                                          select new Branch
                                          {
                                              BusinessArea = value
                                          };
            var model = new App.Data.Domain.User
            {
                Id = item.Id,
                LanId = item.LanId,
                Name = item.Name,
                Email = item.Email,
                Branchs = branchs
            };

            Service.SVT.UserService.SaveUser(model);
            return JsonCRUDMessage("U");
            //}
            //return Json(new { success = false });
        }
        #endregion

        #region Post Delete
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public JsonResult UserBranchsDelete(long Id)
        {
            var model = Service.SVT.UserService.RemoveUser(Id);
            if (model)
            {
                return JsonCRUDMessage("D");
            }
            return Json(new { success = false });
        }
        #endregion
    }
}