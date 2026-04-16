using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Permissions;
using System.Threading.Tasks;
using System.Web.Mvc;
using App.Data.Domain.POST;
using App.Domain;
using App.Service.POST;
using App.Web.App_Start;
using ICSharpCode.SharpZipLib.Zip;

namespace App.Web.Controllers.POST
{
    public partial class PostController
    {

        public ActionResult Unifikasi()
        {
            ApplicationTitle();
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            ViewBag.Menu = 6;

            PaginatorBoot.Remove("SessionTRN");
            return View();
        }

        public JsonResult GetTahunPajak()
        {
            try
            {
                string vendorid = GetUserLogin();
                var data = Service.POST.Unifikasi.GetTahunPajakList(vendorid);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetMasaPajak()
        {
            try
            {
                string vendorid = GetUserLogin();
                var data = Service.POST.Unifikasi.GetMasaPajakList(vendorid);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetBUPOTNo(string key)
        {
            try
            {
                string vendorid = GetUserLogin();
                var data = Service.POST.Unifikasi.GetBUPOTNoList(vendorid,key);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetRevNo()
        {
            try
            {
                string vendorid = GetUserLogin();
                var data = Service.POST.Unifikasi.GetRevNoList(vendorid);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetInvoiceNo(string key)
        {
            try
            {
                string vendorid = GetUserLogin();
                var data = Service.POST.Unifikasi.GetInvoiceNoList(vendorid,key);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetVendorNameUnifikasi(string key)
       {
            try
            {
                string vendorid = GetUserLogin();
                var data = Service.POST.Unifikasi.GetVendor(vendorid, key);
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetCabang(string key)
        {
            try
            {
                string vendorid = GetUserLogin();
                var data = Service.POST.Unifikasi.GetCabang(vendorid, key);
                return Json(new { status = "SUCCESS", result = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetUnifikasi(PaginationParamUnifikasi param)
        {
            try
            {
                var data = Service.POST.Unifikasi.GetPagingDataUnifikasi(param);
                var dataJson  = Json(new { status = "SUCCESS", data.total, data.rows }, JsonRequestBehavior.AllowGet);
                dataJson.MaxJsonLength = Int32.MaxValue;
                return dataJson;
            }
            catch (Exception ex)
            {
                return Json(new { status = "FAILED", result = ex.InnerException.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        public FileResult DownloadFileUnifikasi(string fileName, string path)
        {
            using (WebClient wc = new WebClient())
            {
                try
                {
                    var fileBytes = wc.DownloadData(path);
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public ActionResult ThrowDownloadUnifikasiId(List<string> id)
        {
            Guid guid = Guid.NewGuid();

            Session[guid.ToString()] = id;

            return Json(guid.ToString(), JsonRequestBehavior.AllowGet);
        }


        [PermissionSetAttribute(SecurityAction.Demand, Name = "FullTrust")]
        public FileResult DownloadMultiFileUnifikasi(string guid)
        {
            var ids = Session[guid] as List<string>;
            var fileName = string.Format("{0}_Unifikasi.zip", DateTime.Today.Date.ToString("dd-MM-yyyy") + "_" + RandomString(25));
            var path = Global.GetParameterByName("PATH_ATTACHMENT_Unifikasi");
            var tempOutPutPath = path + fileName;
           
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            using (ZipOutputStream s = new ZipOutputStream(System.IO.File.Create(tempOutPutPath)))
            {
                s.SetLevel(9); // 0-9, 9 being the highest compression  

                byte[] buffer = new byte[4096];
                var data = Service.POST.Unifikasi.GetMultiFileUnifikasi(ids);

                for (int i = 0; i < data.Count; i++)
                {
                    var pathFile = data[i].Path;
                    var fileNameOri = data[i].FileNameOri;

                    ZipEntry entry = new ZipEntry(fileNameOri);                   
                    entry.IsUnicodeText = true;
                    s.PutNextEntry(entry);
                    WebClient wc = new WebClient();
                    using (Stream stream = wc.OpenRead(pathFile))
                    {
                        int sourceBytes;
                        do
                        {
                            sourceBytes = stream.Read(buffer, 0, buffer.Length);
                            s.Write(buffer, 0, sourceBytes);
                        } while (sourceBytes > 0);
                    }
                }
                s.Finish();
                s.Flush();
                s.Close();

            }

            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);
            if (System.IO.File.Exists(tempOutPutPath))
                System.IO.File.Delete(tempOutPutPath);

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found"));

            return File(finalResult, "application/zip", fileName);

        }

    }
}