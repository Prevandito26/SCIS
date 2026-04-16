using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using App.Framework.Mvc;
using App.Web.Helper;
using App.Web.Models;
using App.Web.App_Start;
using App.Data.Caching;
using saveToExcel = App.Service.Master.saveFileExcel;
using ReadExcel = App.Service.Imex.ReadDataPartsMapingFromExcel;
using App.Domain;
using System.Web;
using App.Service.FreightCost;
using App.Service.Imex;
using App.Data.Domain;
using App.Data.Domain.ChangeLog;


namespace App.Web.Controllers.Imex
{
    public partial class MappingComparisonController
    {
        MappingComparisonBLL MappingComparisonBLL = new MappingComparisonBLL();
        private MappingComparisonInit InitilizeData()
        {
            var model = new MappingComparisonInit();
            model.OrderMethodsList = Service.Master.OrderMethods.GetList().OrderBy(o => o.OMCode).ToMultiSelectList(r => r.OMCode, r => r.OMCode);
            model.ManufacturingCodeList = MappingComparisonBLL.GetListManufacture().ToMultiSelectList(r => r.ManufacturingCode, r => r.ManufacturingCode);
            model.IsMappingSCISList = MappingComparisonBLL.GetListIsMappingSCIS().ToMultiSelectList(r => r.ID.ToString(), r => r.Value);
            model.IsActiveSAPList = MappingComparisonBLL.GetListIsActiveSAP().ToMultiSelectList(r => r.ID.ToString(), r => r.Value);
            return model;
        }
        // GET: MappingComparison
        public ActionResult Page()
        {
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            ViewBag.Message = TempData["Message"] + "";

            var model = InitilizeData();
            this.PaginatorBoot.Remove("SessionTRN");
            return View("Page", model);
        }
        //public ActionResult MappingComparisonPage(string DescriptionBahasa, string ManufacturingCode, string PartsNumber, string SCIS_HSCode, string SAP_HSCode, string SCIS_OM, string SAP_OM, string DisplayUnmatch, string startnum, string endnum)
        public ActionResult MappingComparisonPage()
        {
            this.PaginatorBoot.Remove("SessionTRN");
            return MappingComparisonPageXt();
            //return MappingComparisonPageXt(DescriptionBahasa, ManufacturingCode, PartsNumber, SCIS_HSCode, SAP_HSCode, SCIS_OM, SAP_OM, DisplayUnmatch, startnum, endnum);
        }
        public ActionResult MappingComparisonPageXt()
        {
            this.PaginatorBoot.Remove("SessionTRN");

            int counttotal = 0;
            Func<MappingComparisonInit, List<MappingComparison>> func = delegate (MappingComparisonInit crit)
            {
                var param = Request["params"];
                #region Paging
                int startNum = 0, EndNum = 0;
                int limit = Request["limit"] != null ? Convert.ToInt32(Request["limit"]) : 0;
                int offset = Request["offset"] != null ? Convert.ToInt32(Request["offset"]) : 0;
                bool isPaging = Request["IsPaging"] != null ? Convert.ToBoolean(Request["IsPaging"]) : false;
                string orderBy = Request["sortName"] ?? "";

                if (limit > 0 && offset > 0)
                {
                    startNum = (offset * limit) - (limit - 1);
                    EndNum = (offset * limit);
                }
                #endregion

                this.Session["StartNum"] = startNum;
                this.Session["EndNum"] = EndNum;

                const string cacheName = "App.imex.MappingComparison";
                ICacheManager _cacheManager = new MemoryCacheManager();

                string key = string.Format(cacheName);


                if (!string.IsNullOrEmpty(param))
                {
                    if (!isPaging) _cacheManager.Remove(cacheName);

                    var filter = _cacheManager.Get(key, () =>
                    {
                        JavaScriptSerializer ser = new JavaScriptSerializer();
                        crit = ser.Deserialize<MappingComparisonInit>(param);
                        crit.offset = startNum;
                        crit.limit = EndNum;
                        return crit;
                    });

                    crit = filter;
                }

                string partlistid = crit.selPartsList_Ids != null ? string.Join(",", crit.selPartsList_Ids.ToArray()) : "";
                string hscodeidSAP = crit.selHSCodeListSAP_Ids != null ? string.Join(",", crit.selHSCodeListSAP_Ids.ToArray()) : "";
                string hscodeidSCIS = crit.selHSCodeListSCIS_Ids != null ? string.Join(",", crit.selHSCodeListSCIS_Ids.ToArray()) : "";
                string omlistidSAP = crit.selOrderMethodsSAP != null ? string.Join(",", crit.selOrderMethodsSAP.ToArray()) : "";
                string omlistidSCIS = crit.selOrderMethodsSCIS != null ? string.Join(",", crit.selOrderMethodsSCIS.ToArray()) : "";
                string manufacturingCode = crit.selManufacturingCode != null ? string.Join(",", crit.selManufacturingCode.ToArray()) : "";
                string isMappingSCIS = crit.selIsMappingSCIS != null ? string.Join(",", crit.selIsMappingSCIS.ToArray()) : "";
                string isActiveSAP = crit.selIsActiveSAP != null ? string.Join(",", crit.selIsActiveSAP.ToArray()) : "";

                var tbl = Service.Imex.MappingComparisonBLL.GetMappingComparisonPerPage(crit.Description_Bahasa, manufacturingCode, partlistid, hscodeidSCIS, hscodeidSAP, omlistidSCIS, omlistidSAP, crit.DisplayUnmatch, isMappingSCIS, isActiveSAP, startNum, EndNum);

                counttotal = Service.Imex.MappingComparisonBLL.GetCountMappingComparisonPerPage(crit.Description_Bahasa, manufacturingCode, partlistid, hscodeidSCIS, hscodeidSAP, omlistidSCIS, omlistidSAP, crit.DisplayUnmatch, isMappingSCIS, isActiveSAP, startNum, EndNum).FirstOrDefault();
                return tbl;
            };

            var paging = PaginatorBoot.Manage<MappingComparisonInit, Data.Domain.MappingComparison>("SessionTRN", func).Pagination.ToJsonResult();

            //return Json(paging, JsonRequestBehavior.AllowGet);
            return Json(new
            {
                paging = paging,
                totalcount = counttotal
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DownloadComparisonToExcel()
        {
            #region Get Parameter
            var param = Request["params"];
            ICacheManager _cacheManager = new MemoryCacheManager();
            const string cacheName = "App.imex.MappingComparison";
            string key = string.Format(cacheName);
            var objPartMapping = _cacheManager.Get(key, () =>
            {
                JavaScriptSerializer ser = new JavaScriptSerializer();
                var crit = ser.Deserialize<MappingComparisonInit>(param);
                return crit;
            });

            string partlistid = objPartMapping.selPartsList_Ids != null ? string.Join(",", objPartMapping.selPartsList_Ids.ToArray()) : "";
            string hscodeidSAP = objPartMapping.selHSCodeListSAP_Ids != null ? string.Join(",", objPartMapping.selHSCodeListSAP_Ids.ToArray()) : "";
            string hscodeidSCIS = objPartMapping.selHSCodeListSCIS_Ids != null ? string.Join(",", objPartMapping.selHSCodeListSCIS_Ids.ToArray()) : "";
            string omlistidSAP = objPartMapping.selOrderMethodsSAP != null ? string.Join(",", objPartMapping.selOrderMethodsSAP.ToArray()) : "";
            string omlistidSCIS = objPartMapping.selOrderMethodsSCIS != null ? string.Join(",", objPartMapping.selOrderMethodsSCIS.ToArray()) : "";
            string manufacturingCode = objPartMapping.selManufacturingCode != null ? string.Join(",", objPartMapping.selManufacturingCode.ToArray()) : "";
            string isMappingSCIS = objPartMapping.selIsMappingSCIS != null ? string.Join(",", objPartMapping.selIsMappingSCIS.ToArray()) : "";
            string isActiveSAP = objPartMapping.selIsActiveSAP != null ? string.Join(",", objPartMapping.selIsActiveSAP.ToArray()) : "";
            int counttotal = Service.Imex.MappingComparisonBLL.GetCountMappingComparisonPerPage(objPartMapping.Description_Bahasa, manufacturingCode, partlistid, hscodeidSCIS, hscodeidSAP, omlistidSCIS, omlistidSAP, objPartMapping.DisplayUnmatch, isMappingSCIS, isActiveSAP, 0, 0).FirstOrDefault();
            #endregion

            string result = "";
            Guid guid = Guid.NewGuid();
            Helper.Service.DownloadMappingComparison data = new Helper.Service.DownloadMappingComparison();

            if(counttotal > 500000)
            {
                result = "W|Total data : " + counttotal.ToString() + " is more than 500.000. It cant be downloaded to excel.";
            }
            else
            {
                Session[guid.ToString()] = data.DownloadToExcel(objPartMapping.Description_Bahasa, manufacturingCode, partlistid, hscodeidSCIS, hscodeidSAP, omlistidSCIS, omlistidSAP, objPartMapping.DisplayUnmatch, isMappingSCIS, isActiveSAP, 0, counttotal);
                result = guid.ToString();
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }

    }
}