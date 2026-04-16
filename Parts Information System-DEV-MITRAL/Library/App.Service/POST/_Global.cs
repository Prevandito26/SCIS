using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using App.Domain;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.IO;
using System.Web;
using System.Net;
using System.Text;
using System.Configuration;
using App.Data.Domain.POST;
using System.Reflection.Emit;
using System.Threading.Tasks;


namespace App.Service.POST
{
    public static class Global
    {
        public const string CacheName = "App.POST.PO";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();
        public readonly static string dateformatParam = "dd/MM/yyyy";
        public readonly static string dmlinsert = "I";
        public readonly static string dmlupdate = "U";
        public readonly static string dmldelete = "D";

        public static string GetParameterByName(string name)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Name", name));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_Parameter_GET] @Name", parameters).FirstOrDefault();

                if (data.ToUpper().Contains("SERVER.MAPPATH"))
                    data = HttpContext.Current.Server.MapPath(data.Replace("SERVER.MAPPATH", "~"));

                return data;
            }
        }


        public static List<Select2Result> GetSelectBranch(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                //parameterList.Add(new SqlParameter("@Search", search ?? "")); param.wbsElement == null ? "" : param.wbsElement.Replace(",", "','")));
                parameterList.Add(new SqlParameter("@Search", search == null ? "" : search.Replace(",", "','")));
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterPlantPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectMasterBussinessArea(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterBussinessAreaPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectMasterInvoiceNoByVendor(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterInvoiceNoByVendorPOST_SELECT]@userLogin,@Search", parameters).ToList();
                return data;
            }
        }

        public static async Task<List<Select2Result>> GetSelectMasterInvoiceNoByVendorAsync(string userLogin, string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@userLogin", userLogin ?? ""));
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = await db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterInvoiceNoByVendorPOST_SELECT_New]@userLogin,@Search", parameters).ToListAsync();
                return data;
            }
        }
        public static List<Select2Result> GetSelectPONumber(string userLogin, string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@userLogin", userLogin ?? ""));
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_GETPONumberPOST_SELECT]@userLogin,@Search", parameters).ToList();
                return data;
            }
        }
        public static async Task<List<Select2Result>> GetSelectPONumberAsync(string userLogin, string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@userLogin", userLogin ?? ""));
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = await db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_GETPONumberPOST_SELECT_New]@userLogin,@Search", parameters).ToListAsync();
                return data;
            }
        }
        public static List<Select2Result> GetSelectClearingNumberByVendor(string userLogin, string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@userLogin", userLogin ?? ""));
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterClearingNumberByVendorPOST_SELECT]@userLogin,@Search", parameters).ToList();
                return data;
            }
        }

        public static async Task<List<Select2Result>> GetSelectClearingNumberByVendorAsync(string userLogin, string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@userLogin", userLogin ?? ""));
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = await db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterClearingNumberByVendorPOST_SELECT_New]@userLogin,@Search", parameters).ToListAsync();
                return data;
            }
        }
        public static List<Select2Result> GetSelectMasterWbsElement(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterWbsElementPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectMasterInvoiceStatus(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterWbsElementPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result2> GetSelectMasterPoLineItem(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result2>(@"exec [dbo].[SP_MasterPoLineItemPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectMasterTrackingNo(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterTrackingNoPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }
        public static List<Select2Result> GetSelectPOCreator(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_POCreator_SELECT]@Search", parameters).ToList();
                return data;
            }
        }
        public static List<Select2Result> GetSelectMasterVendor(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterVendorPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectMasterPurchasingDoc(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterPurchasingDocPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectMasterPurchasingDocCategory(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterPurchasingDocCategoryPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectMasterPoNumber(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterPoNumberPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectMasterArea(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterAreaPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectMasterPrNumber(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_MasterPrNumberPOST_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectPO(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                if (search == null)
                {
                    search = "";
                }
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_POReport_SELECT]@Search", parameters).ToList();
                return data;
            }
        }
        public static List<Select2Result> GetSelectInvoice(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                if (search == null)
                {
                    search = "";
                }
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_INVNUMBER_SELECT]@Search", parameters).ToList();
                return data;
            }
        }
        public static List<Select2Result3> GetSelectFileNameInvoice(Int64 id)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@id", id));
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result3>(@"exec [dbo].[SP_FileNameInvoice_SELECT]@id", parameters).ToList();
                return data;
            }
        }
        public static List<Select2Result> GetSelectDeliveryStatus(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_DeliveryStatus_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result2> GetSelectStatusPO(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result2>(@"exec [dbo].[SP_StatusPO_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectSupplier(string search, string user)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_Supplier_SELECT]@Search, @user", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectDeliveryPointCkb(string search) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[sp_SelectDeliveryPointCkb]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectMasterPlantCkb(string search) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[sp_SelectMasterPlantCkb]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectDestinationCkb(string search) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[sp_SelectDestinationCkb]@Search", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectServiceTypeCkb(string search, string menuId) {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                if(menuId == null) {
                    parameterList.Add(new SqlParameter("@menuId", DBNull.Value));
                }
                else {
                    parameterList.Add(new SqlParameter("@menuId", menuId));
                }
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[sp_SelectServiceTypeCkb]@Search,@menuId", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetSelectUserPic(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_UserPIC_SELECT]@Search", parameters).ToList();
                return data;
            }
        }

        public static string GetRoleName(string userId)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@UserId", userId));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_GetRoleName_GET] @UserId", parameters).FirstOrDefault();
                if (data != null) return data;
                return "";

            }
        }
        public static string GetGroupByUserId(string userId)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@UserId", userId));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_GroupByUserId_GET] @UserId", parameters).FirstOrDefault();
                if (data != null) return data;
                return "";

            }
        }
        public static string GetExistUserId(string userId)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@UserId", userId));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_EmployeeUserId_GET] @UserId", parameters).FirstOrDefault();

                return data;
            }
        }
        public static string GetEmailUserId(string userId)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@UserId", userId));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_EmployeeEmail_GET] @UserId", parameters).FirstOrDefault();

                return data;
            }
        }


        [PermissionSetAttribute(SecurityAction.Demand, Name = "FullTrust")]
        public static string CreateShareFolderRequest(string rootFolder, DateTime uploadDate, Int64 requestId)
        {
            var path = rootFolder;
            var subfolder = rootFolder;

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            path += Path.DirectorySeparatorChar + requestId.ToString();
            
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            return path ;
        }

        [PermissionSetAttribute(SecurityAction.Demand, Name = "FullTrust")]
        public static string CreateShareSubFolderRequest(string rootFolder, DateTime uploadDate, Int64 requestId, string codeAttachment)
        {
            var path = rootFolder;            

            

            path += Path.DirectorySeparatorChar + requestId.ToString() + Path.DirectorySeparatorChar + codeAttachment;

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            return path + Path.DirectorySeparatorChar;
        }

        [PermissionSetAttribute(SecurityAction.Demand, Name = "FullTrust")]
        public static string SaveFileToShareFolderRequest(string path, string filename, HttpPostedFileBase theFile)
        {
            theFile.SaveAs(path + filename);
            return "";
        }

        public static bool checkalreadyfile(string path, string filename, HttpPostedFileBase theFile)
        {
            var blnfindfile = false;
            //FileStream fs = File.OpenRead(Path.Combine(path, filename));
            blnfindfile = File.Exists(Path.Combine(path, filename));
            //if (blnfindfile != null)
            //{
            //    blnfindfile = true;
            //}
            return blnfindfile;
        }
        public static bool checkalreadyfilename(string fileName,Int64 requestid)
        {
            var blnexistdata = false;
            using (var db = new Data.POSTContext())
            {

                var data = (from p in db.TrRequestAttachment where p.FileName == fileName && p.RequestID == requestid select p).FirstOrDefault();
                if (data != null)
                {
                    blnexistdata = true;
                }
                return blnexistdata;
            }
        }


        public static string UploadFiletoShareFolderKOFAX(HttpPostedFileBase theFile,string pathKOFAX,string FileNameKOFAX,string fileName, Int64 AttachmentId)
        {
            string ShareFolderKOFAX = "";            
            string UserNameFolderKOFAX = ConfigurationManager.AppSettings["UserNameFolderKOFAX"];
            string PasswordFolderKOFAX =  ConfigurationManager.AppSettings["PasswordFolderKOFAX"];
            string ApplicationDevelopment = ConfigurationManager.AppSettings["ApplicationDevelopment"];
            if (ApplicationDevelopment == "True")
            {
                ShareFolderKOFAX =  @"\\tuhov036.tu.tmt.co.id\POST\";
            }
            else
            {
                ShareFolderKOFAX = @"\\tuhov036.tu.tmt.co.id\POST\Production\";
            }
            string message = "";
            bool status = true;
            string CreateBy = "Application";
            try
            {
                App.Service.Helper.NetworkShare.DisconnectFromShare(ShareFolderKOFAX, true); //Disconnect in case we are currently connected with our credentials;

                App.Service.Helper.NetworkShare.ConnectToShare(ShareFolderKOFAX, UserNameFolderKOFAX, PasswordFolderKOFAX); //Connect with the new credentials

                if (!Directory.Exists(ShareFolderKOFAX))
                    Directory.CreateDirectory(ShareFolderKOFAX + theFile);

                File.Copy(pathKOFAX, ShareFolderKOFAX + FileNameKOFAX);

                App.Service.Helper.NetworkShare.DisconnectFromShare(ShareFolderKOFAX, false); //Disconnect from the server.
                status = true;
            }
            catch (Exception e)
            {
                message = e.Message;
                status = false;
            }

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@AttachmentId", AttachmentId));
                parameterList.Add(new SqlParameter("@CreateBy", CreateBy));
                parameterList.Add(new SqlParameter("@Message", message));
                parameterList.Add(new SqlParameter("@Status", status));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_SaveKOFAXLog]  @AttachmentId,@CreateBy,@Message,@Status", parameters).FirstOrDefault();
            }

            return "";
        }


        [PermissionSetAttribute(SecurityAction.Demand, Name = "FullTrust")]
        public static string CreateShareFolderBupot(string rootFolder, DateTime uploadDate, string code)
        {
            try
            {
                var path = rootFolder;

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                    //path += "\\" + Headcode + "\\" + requestId.ToString() + "\\" + code;

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                return path + "\\";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        public static string SaveErrorUploadKOFAX(Int64 AttachmentId, string ErrorMessage)
        {

            using (var db = new Data.POSTContext())
            {
                var failedkofax = new KOFAXUploadLog();
                var data = (from p in db.KOFAXUploadLog where p.AttachmentId == AttachmentId select p).FirstOrDefault();
                if (data != null)
                {
                    data.ErrorMessage = ErrorMessage;
                    db.SaveChanges();
                }
                else
                {
                    failedkofax.AttachmentId = AttachmentId;
                    failedkofax.ErrorMessage = ErrorMessage;
                    failedkofax.CreatedDate = DateTime.Now;
                    db.KOFAXUploadLog.Add(failedkofax);
                    db.SaveChanges();
                }
            }
            return "";
        }

    }
}
