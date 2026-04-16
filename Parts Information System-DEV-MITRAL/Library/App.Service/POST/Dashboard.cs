using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using App.Domain;
using System.Data.SqlClient;
using App.Data.Domain.POST;
using System.Globalization;
using System.IO;
using Spire.Xls;
using DocumentFormat.OpenXml.Spreadsheet;
using Workbook = DocumentFormat.OpenXml.Spreadsheet.Workbook;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;

namespace App.Service.POST
{
    public static class Dashboard
    {
        public const string CacheName = "App.POST.PO";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();

        public static DashLimit GetDataVisitVendor(int yearfrom, int monthfrom, int yearto, int monthto, string area, string businessarea, string purchasingdoctype, string filtertype)
        {
            //area = area.Replace("'", "");
            //businessarea = businessarea.Replace("'", "");
            var userLogin = SiteConfiguration.UserName;
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));

                if (area.Replace("'", "") != "null")
                {
                    parameterList.Add(new SqlParameter("@area", area.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@area", ""));
                }

                if (businessarea == "")
                {
                    parameterList.Add(new SqlParameter("@businessarea", businessarea));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                }
                if (purchasingdoctype == "")
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", purchasingdoctype));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", Multiple(purchasingdoctype)));
                }
                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashLimit>(@"exec [dbo].[SP_HitrateVendorCountDashboard]
                     @yearfrom, @monthfrom, @yearto, @monthto,@area,@businessarea,@purchasingdoctype, @filtertype", parameters).FirstOrDefault();
                return data;
            }
        }

        public static DashLimit GetDataVisitVendorPO(int yearfrom, int monthfrom, int yearto, int monthto, string area, string businessarea, string purchasingdoctype, string filtertype)
        {
            //area = area.Replace("'", "");
            //businessarea = businessarea.Replace("'", "");
            var userLogin = SiteConfiguration.UserName;
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));

                if (area.Replace("'", "") != "null")
                {
                    parameterList.Add(new SqlParameter("@area", area.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@area", ""));
                }

                if (businessarea == "")
                {
                    parameterList.Add(new SqlParameter("@businessarea", businessarea));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                }
                if (purchasingdoctype == "")
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", purchasingdoctype));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", Multiple(purchasingdoctype)));
                }
                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashLimit>(@"exec [dbo].[SP_HitrateVendorCountDashboardPO]
                     @yearfrom, @monthfrom, @yearto, @monthto,@area,@businessarea, @purchasingdoctype,@filtertype", parameters).FirstOrDefault();
                return data;
            }
        }
        public static DashLimit GetDataVisitEmployee(int yearfrom, int monthfrom, int yearto, int monthto, string area, string businessarea, string filtertype)
        {
            area = area.Replace("'", "");
            businessarea = businessarea.Replace("'", "");
            var userLogin = SiteConfiguration.UserName;
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));

                if (area.Replace("'", "") != "null")
                {
                    parameterList.Add(new SqlParameter("@area", area.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@area", ""));
                }
                if (businessarea == "")
                {
                    parameterList.Add(new SqlParameter("@businessarea", businessarea));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                }

                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashLimit>(@"exec [dbo].[SP_HitrateCountEmployeeDashboard]
                     @yearfrom, @monthfrom, @yearto, @monthto,@area,@businessarea, @filtertype", parameters).FirstOrDefault();
                return data;
            }
        }
        #region List

        public static List<DashTopDelayVendor> GetDashboardTopDelayVendor(int year, int month)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@year", year));
                parameterList.Add(new SqlParameter("@month", month));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashTopDelayVendor>(@"exec [dbo].[SP_DashTopFiveDelayVendor]
                    @year	 
                    ,@month", parameters).ToList();
                return data;
            }
        }

        public static List<DashTopDelayPO> GetDashboardTopDelayPO(int year, int month)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@year", year));
                parameterList.Add(new SqlParameter("@month", month));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashTopDelayPO>(@"exec [dbo].[SP_DashTopFiveDelayPO]
                    @year	 
                    ,@month", parameters).ToList();
                return data;
            }
        }


        public static List<DashActiveVendor> GetDashboardActiveVendor(int year, int month)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@year", year));
                parameterList.Add(new SqlParameter("@month", month));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashActiveVendor>(@"exec [dbo].[SP_DashTopNotActiveVendor]
                    @year	 
                    ,@month", parameters).ToList();
                return data;
            }
        }

        public static List<DashActiveVendor> GetDashboardActiveVendorPeriod(int yearfrom, int monthfrom, int yearto, int monthto)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashActiveVendor>(@"exec [dbo].[SP_DashTopNotActiveVendorPeriod]
                    @yearfrom, @monthfrom, @yearto, @monthto", parameters).ToList();
                return data;
            }
        }

        public static List<DashActiveVendor> GetDashboardActiveEmployee(int yearfrom, int monthfrom, int yearto, int monthto, string filtertype)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));
                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashActiveVendor>(@"exec [dbo].[SP_DashboardEmployeeActive]
                    @yearfrom, @monthfrom, @yearto, @monthto, @filtertype", parameters).ToList();
                return data;
            }
        }
        public static List<Select2Result> GetAreaDashboard()
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;

                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_GetAreaDashboard]
                   ").ToList();

                return data;
            }
        }
        public static List<Select2Result> GetBusinessAreaDashboardByArea(string area)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@area", area == null ? "" : area));

                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_GetBusinessAreaDashboardByArea] @area", parameters).ToList();

                return data;
            }
        }
        public static List<Select2Result> GetPurchasingdoctypeVendorDashboard()
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;

                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_GetPurchasingdoctypeVendorDashboard]").ToList();

                return data;
            }
        }
        //public static List<Select2Result> GetPurchasingdoctypeVendorDashboard()
        //{
        //    using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
        //    {
        //        db.DbContext.Database.CommandTimeout = 600;
       
        //        var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_GetPurchasingdoctypeVendorDashboard]").ToList();

        //        return data;
        //    }
        //}
        public static List<Select2Result> GetBusinessAreaDashboard()
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;

                var data = db.DbContext.Database.SqlQuery<Select2Result>(@"exec [dbo].[SP_GetBusinessAreaDashboard]
                   ").ToList();

                return data;
            }
        }
        public static List<DashHitrate> GetDashboardVendorHitrate(int yearfrom, int monthfrom, int yearto, int monthto, string filtertype)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));
                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashHitrate>(@"exec [dbo].[SP_DashboardVendorHitrate]
                    @yearfrom, @monthfrom, @yearto, @monthto, @filtertype", parameters).ToList();

                return data;
            }
        }

        public static List<DashHitrate> GetDashboardVendorHitrateV2(int yearfrom, int monthfrom, int yearto, int monthto, string area, string businessarea, string purchasingdoctype, string filtertype)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                area = area.Replace("'", "");
                businessarea = businessarea.Replace("'", "");
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));
                if (area.Replace("'", "") != "null")
                {
                    parameterList.Add(new SqlParameter("@area", area.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@area", ""));
                }
                if (businessarea == "")
                {
                    parameterList.Add(new SqlParameter("@businessarea", businessarea));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                }
                if (purchasingdoctype == "")
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", purchasingdoctype));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", Multiple(purchasingdoctype)));
                }
                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashHitrate>(@"exec [dbo].[SP_DashboardVendorHitrateV2]
                    @yearfrom, @monthfrom, @yearto, @monthto,@area,@businessarea,@purchasingdoctype, @filtertype", parameters).ToList();

                return data;
            }
        }

        public static List<DashHitrate> GetDashboardVendorHitrateV2ByPO(int yearfrom, int monthfrom, int yearto, int monthto, string area, string businessarea,string purchasingdoctype, string filtertype)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                area = area.Replace("'", "");
                businessarea = businessarea.Replace("'", "");
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));
                if (area.Replace("'", "") != "null")
                {
                    parameterList.Add(new SqlParameter("@area", area.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@area", ""));
                }
                if (businessarea == "")
                {
                    parameterList.Add(new SqlParameter("@businessarea", businessarea));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                }
                if (purchasingdoctype == "")
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", purchasingdoctype));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", Multiple(purchasingdoctype)));
                }
                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashHitrate>(@"exec [dbo].[SP_DashboardVendorHitrateV2ByPO]
                    @yearfrom, @monthfrom, @yearto, @monthto,@area,@businessarea,@purchasingdoctype, @filtertype", parameters).ToList();

                return data;
            }
        }
        public static List<DashHitrate> GetDashboardEmployeeHitrateV2(int yearfrom, int monthfrom, int yearto, int monthto, string area, string businessarea, string filtertype)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                area = area.Replace("'", "");
                businessarea = businessarea.Replace("'", "");

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));

                if (area.Replace("'", "") != "null")
                {
                    parameterList.Add(new SqlParameter("@area", area.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@area", ""));
                }
                if (businessarea == "")
                {
                    parameterList.Add(new SqlParameter("@businessarea", businessarea));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                }

                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashHitrate>(@"exec [dbo].[SP_DashboardEmployeeHitrateV2]
                    @yearfrom, @monthfrom, @yearto, @monthto,@area,@businessarea, @filtertype", parameters).ToList();

                return data;
            }
        }
        public static string Multiple(string Input)
        {
            string[] strdata = strdata = Input.Split(',');
            string data = "";
            foreach (string sdata in strdata)
            {
                data += "'" + sdata + "',";
            }

            data = data.Substring(0, data.Length - 1);
            return data;
        }
        public static List<DashHitrate> GetDashboardVendorHitrateTbl(int yearfrom, int monthfrom, int yearto, int monthto, string area, string businessarea, string purchasingdoctype, string filtertype)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                //area = area.Replace("'", "");
                //businessarea = businessarea.Replace("'", "");
                //area = area.Replace("'", "");
                //businessarea = businessarea.Replace("'", "");
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));
                if (area != null)
                {
                    parameterList.Add(new SqlParameter("@area", area.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@area", ""));
                }
                if (businessarea == "")
                {
                    parameterList.Add(new SqlParameter("@businessarea", businessarea.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                }
                if (purchasingdoctype == "")
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", purchasingdoctype.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", Multiple(purchasingdoctype)));
                }
                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashHitrate>(@"exec [dbo].[SP_DashboardVendorHitrateTbl]
                    @yearfrom, @monthfrom, @yearto, @monthto,@area,@businessarea,@purchasingdoctype, @filtertype", parameters).ToList();

                return data;
            }
        }

        public static List<DashHitrate> GetDashboardVendorHitrateTblByPO(int yearfrom, int monthfrom, int yearto, int monthto, string area, string businessarea, string purchasingdoctype, string filtertype)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                //area = area.Replace("'", "");
                //businessarea = businessarea.Replace("'", "");
                //area = area.Replace("'", "");
                //businessarea = businessarea.Replace("'", "");
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));
                if (area != null)
                {
                    parameterList.Add(new SqlParameter("@area", area.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@area", ""));
                }
                if (businessarea == "")
                {
                    parameterList.Add(new SqlParameter("@businessarea", businessarea.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                }
                if (purchasingdoctype == "")
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", purchasingdoctype.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@purchasingdoctype", Multiple(purchasingdoctype)));
                }
                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashHitrate>(@"exec [dbo].[SP_DashboardVendorHitrateTblByPO]
                    @yearfrom, @monthfrom, @yearto, @monthto,@area,@businessarea,@purchasingdoctype, @filtertype", parameters).ToList();

                return data;
            }
        }

        public static List<DashHitrate> GetDashboardEmployeeHitrate(int yearfrom, int monthfrom, int yearto, int monthto, string filtertype)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));
                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashHitrate>(@"exec [dbo].[SP_DashboardEmployeeHitrate]
                    @yearfrom, @monthfrom, @yearto, @monthto, @filtertype", parameters).ToList();

                return data;
            }
        }

        public static List<DashHitrate> GetDashboardEmployeeHitrateTbl(int yearfrom, int monthfrom, int yearto, int monthto, string area, string businessarea, string filtertype)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                //area = area.Replace("'", "");
                //businessarea = businessarea.Replace("'", "");
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@yearfrom", yearfrom));
                parameterList.Add(new SqlParameter("@monthfrom", monthfrom));
                parameterList.Add(new SqlParameter("@yearto", yearto));
                parameterList.Add(new SqlParameter("@monthto", monthto));
                if (area.Replace("'", "") != "null")
                {
                    parameterList.Add(new SqlParameter("@area", area.Replace("'", "")));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@area", ""));
                }
                if (businessarea == "")
                {
                    parameterList.Add(new SqlParameter("@businessarea", businessarea));
                }
                else
                {
                    parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                }
                parameterList.Add(new SqlParameter("@filtertype", filtertype));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<DashHitrate>(@"exec [dbo].[SP_DashboardEmployeeHitrateTbl]
                    @yearfrom, @monthfrom, @yearto, @monthto,@area,@businessarea, @filtertype", parameters).ToList();

                return data;
            }
        }

        #endregion
        public static List<DashHitrate> GetDashboardVendorHitrateTblExport()
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
               

                var data = db.DbContext.Database.SqlQuery<DashHitrate>("SELECT * FROM TempDashboardVendorHitrateExport").ToList();

                return data;
            }
        }
        public static MemoryStream DownloaddataExcel(List<DashHitrate> data)
        {
            XSSFWorkbook workbook = new XSSFWorkbook();
           
            ISheet sheet = workbook.CreateSheet("Hit Rate");

            //Create a header row

            var headerRow = sheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("No");
            headerRow.CreateCell(1).SetCellValue("Vendor Name");
            headerRow.CreateCell(1).SetCellValue("Hit Count");
            headerRow.CreateCell(2).SetCellValue("Hit Count PO");
            headerRow.CreateCell(3).SetCellValue("Total PO");
            headerRow.CreateCell(4).SetCellValue("Total Amount PO");
            headerRow.CreateCell(5).SetCellValue("Contribution (%)");
            
            int rowNumber = 1;
            foreach (var item in data)
            {
                var rowQuestion = sheet.CreateRow(rowNumber);
                rowQuestion.CreateCell(0).SetCellValue(item.no);
                rowQuestion.CreateCell(1).SetCellValue(item.name);
                rowQuestion.CreateCell(2).SetCellValue(item.total);
                rowQuestion.CreateCell(3).SetCellValue(item.totalPO);
                rowQuestion.CreateCell(4).SetCellValue(item.totalAmount);
                rowQuestion.CreateCell(5).SetCellValue(item.Contribution.ToString());

                rowNumber = rowNumber + 1;
            }
            //Write the Workbook to a memory stream
            MemoryStream output = new MemoryStream();
            workbook.Write(output);
            return output;

        }
    }
}
