using App.Data.Caching;
using App.Data.Domain.POST;
using App.Data.Domain.POST.Ebupot;
using App.Domain;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;


namespace App.Service.POST
{
    public static class Unifikasi
    {
        public const string CacheName = "App.POST.Unifikasi";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();
        public readonly static XSSFWorkbook workbook = new XSSFWorkbook();

        public static BsTablePagingResult GetPagingDataUnifikasi(PaginationParamUnifikasi param)
        {
            string whereCondition = SetWhereCondition(param);
            string orderBy = SetOrderBy(param);

            BsTablePagingResult table = new BsTablePagingResult();
            table.rows = GetUnifikasiList(param, whereCondition, orderBy);
            table.total = GetUnifikasiListTotal(whereCondition);
           
            return table;
        }


        public static List<TrAttachment> GetMultiFileUnifikasi(List<string> id)
        {
            using (var db = new Data.POSTContext())
            {
                var data = (from c in db.UnifikasiDetail.Where(o => id.Contains(o.id))
                            from d in db.TrAttachment.Where(o => o.Code == c.id)
                            select d).ToList();
               
                return data;
            }
        }
        public static List<Select2Result> GetTahunPajakList(string vendorid)
        {

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorid", vendorid));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<Select2Result>
                    (@"exec [dbo].[SP_GetTahunPajak]@vendorid", parameters).ToList();
                return data;
            }
        }

        public static List<Select2Result> GetMasaPajakList(string vendorid)
        {

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorid", vendorid));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<Select2Result>
                    (@"exec [dbo].[SP_GetMasaPajak]@vendorid", parameters).ToList();
                return data;
            }
        }
        public static List<Select2Result> GetBUPOTNoList(string vendorid,string key)
        {

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorid", vendorid));
                parameterList.Add(new SqlParameter("@key", key));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<Select2Result>
                    (@"exec [dbo].[SP_GetBUPOTNo]@vendorid,@key", parameters).ToList();
                return data;
            }
        }
        public static List<Select2Result> GetRevNoList(string vendorid)
        {

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorid", vendorid));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<Select2Result>
                    (@"exec [dbo].[SP_GetRevNo]@vendorid", parameters).ToList();
                return data;
            }
        }
        public static List<Select2Result> GetVendor(string vendorid, string key)
        {

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorid", vendorid));
                parameterList.Add(new SqlParameter("@key", key));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<Select2Result>
                    (@"exec [dbo].[SP_GetVendorUnifikasi]@vendorid,@key", parameters).ToList();
                return data;
            }
        }
        public static List<Select2Result> GetCabang(string vendorid,string key)
        {

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorid", vendorid));
                parameterList.Add(new SqlParameter("@key", key));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<Select2Result>
                    (@"exec [dbo].[SP_GetCabang]@vendorid,@key", parameters).ToList();
                return data;
            }
        }
        public static List<Select2Result> GetInvoiceNoList(string vendorid,string key)
        {
           
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {           

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@vendorid", vendorid));
                parameterList.Add(new SqlParameter("@key", key));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<Select2Result>
                    (@"exec [dbo].[SP_GetInvoiceNo]@vendorid,@key", parameters).ToList();
                return data;
            }
        }
        public static List<UnifikasiNewList> GetUnifikasiList(PaginationParamUnifikasi param, string whereCondition, string orderBy)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", SiteConfiguration.UserName));
                parameterList.Add(new SqlParameter("@WhereCondition", whereCondition));
                parameterList.Add(new SqlParameter("@OrderBy", orderBy));
                parameterList.Add(new SqlParameter("@Offset", param.Offset.ToString()));
                parameterList.Add(new SqlParameter("@Fetch", param.Limit == 0 ? 1 : param.Limit));
                parameterList.Add(new SqlParameter("@IsTotal", "0"));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<UnifikasiNewList>(@"exec [dbo].[SP_GetUnifikasiList] @user,@WhereCondition,@OrderBy,@Offset,@Fetch,@IsTotal", parameters).ToList();
                return data;
            }
        }
        public static int GetUnifikasiListTotal(string whereCondition)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", SiteConfiguration.UserName));
                parameterList.Add(new SqlParameter("@WhereCondition", whereCondition));
                parameterList.Add(new SqlParameter("@OrderBy", ""));
                parameterList.Add(new SqlParameter("@Offset", "0"));
                parameterList.Add(new SqlParameter("@Fetch", ""));
                parameterList.Add(new SqlParameter("@IsTotal", "1"));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<int>(@"exec [dbo].[SP_GetUnifikasiList] @user,@WhereCondition,@OrderBy,@Offset,@Fetch,@IsTotal", parameters).FirstOrDefault();
                return data;
            }
        }
        private static string SetWhereCondition(PaginationParamUnifikasi filter)
        {
            string whereCondition = "";
            if (!string.IsNullOrEmpty(filter.Cabang))
            {
                whereCondition += " and O.name='" + filter.Cabang + "'";
            }
            if (!string.IsNullOrEmpty(filter.TahunPajak))
            {
                whereCondition += " and TahunPajak='" + filter.TahunPajak + "'";
            }
            if (!string.IsNullOrEmpty(filter.MasaPajak))
            {
                whereCondition += " and MasaPajak='" + filter.MasaPajak + "'";
            }
            if (!string.IsNullOrEmpty(filter.RevNo))
            {
                whereCondition += " and sptRev='" + filter.RevNo + "'";
            }
            else
            {
                if (!string.IsNullOrEmpty(filter.Vendor))
                {
                    whereCondition += " and M.Code='" + filter.Vendor + "'";
                }
            }
            if (!string.IsNullOrEmpty(filter.Nomordokumen1))
            {
                whereCondition += " and Nomordokumen1 like '%" + filter.Nomordokumen1 + "%'";
            }
            if (!string.IsNullOrEmpty(filter.NoBuktiPotong))
            {
                whereCondition += " and NoBUPOT like '%" + filter.NoBuktiPotong + "%'";
            }
          

            return whereCondition;
        }

        private static string SetOrderBy(PaginationParamUnifikasi param)
        {
            string orderBy = param.Sort;

            if (string.IsNullOrEmpty(orderBy))
                return "";

            if (param.Order == "asc")
                orderBy = orderBy + " asc";
            else
                orderBy = orderBy + " desc";

            return orderBy;
        }
    }
}
