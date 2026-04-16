using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using App.Web.App_Start;
using saveToExcel = App.Service.Master.saveFileExcel;
using ReadExcel = App.Service.Imex.ReadDataPartsMapingFromExcel;
using System.Web;
using FastMember;
using App.Data;

namespace App.Web.Controllers.Imex
{
    public class ListCATInvoiceController : Controller
    {
        // GET: ListCATInvoice
        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead)]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SearchByInvoice(HttpPostedFileBase upload)
        {
            var _Item = new Data.Domain.PartsMapping();
            var _list = new List<Data.Domain.ListInvoiceModel>();

            string msg = "", filePathName = "", fileName = "";
            var _file = new Data.Domain.DocumentUpload();
            var _logImport = new Data.Domain.LogImport();

            var ret = saveToExcel.InsertHistoryUpload(upload, ref _file, ref _logImport, "List CAT Invoice", ref filePathName, ref msg);
            if (ret == false) return Json(new { Status = 1, Msg = msg });

            try
            {
                fileName = System.IO.Path.GetFileName(filePathName);
                _list = ReadExcel.GetInvoiceData(filePathName, fileName);
            }
            catch (Exception ex)
            {
                _file.Status = 2;
                Service.Master.DocumentUpload.crud(_file, "U");

                return Json(new { Status = 1, Msg = ex.Message });
            }

            var _msgrec = "";
            if (_list.Count > 0)
            {

                string strRollback = "; rollback";

                if (_list.Count() > 0)
                {
                    try
                    {
                        //Code Disini
                        DataTable table = new DataTable();
                        using (var reader = ObjectReader.Create(_list))
                        {
                            table.Load(reader);
                        }

                        Data.Domain.ListInvoiceModelParam filter = new Data.Domain.ListInvoiceModelParam
                        {
                            dt = table
                        };

                        DataSet ds = DbTransaction.DbToDataSet("[common].[SP_GetSPMDataByInvoice]", filter);
                        DataTable result = ds.Tables[0];

                        Guid guid = Guid.NewGuid();

                        Helper.Service.DownloadPartsMaping data = new Helper.Service.DownloadPartsMaping();

                        Session[guid.ToString()] = data.DownloadInvoiceToExcel(result);
                        
                        _file.Status = 1;
                        Service.Master.DocumentUpload.crud(_file, "U");

                        return Json(guid.ToString(), JsonRequestBehavior.AllowGet);
                    }
                    catch (Exception ex)
                    {
                        _file.Status = 2;
                        Service.Master.DocumentUpload.crud(_file, "U");

                        return Json(new { Status = 1, Msg = ex.Message });
                    }

                    strRollback = "";
                    return Json(new { Status = 0, Msg = msg + _msgrec });
                }

                return Json(new { Status = 1, Msg = "Uploaded " + _msgrec + strRollback });
            }
            else
            {
                msg = "Upload succesful, but no record to be process ..!";
                return Json(new { Status = 1, Msg = msg });
            }
        }

        public FileResult DownloadToExcel(string guid)
        {
            return Session[guid] as FileResult;
        }
    }
}