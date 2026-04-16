using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.Domain;
using App.Data;
using System.Data.Entity;
using System.Transactions;
using App.Data.Caching;
using System.Data.SqlClient;
using System.Configuration;
using App.Framework.Mvc.UI.Sorting;
using FastMember;


namespace App.Service.Imex
{
    public class MappingComparisonBLL
    {
        private const string cacheName = "App.imex.MappingComparison";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();
        public List<MasterManufacture> GetListManufacture()
        {
            List<MasterManufacture> result = new List<MasterManufacture>();
            DataTable dt = DbTransaction.DbToDataTable("mp.spGetListManufacture", true);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                MasterManufacture Manufacture = new MasterManufacture();
                Manufacture.ManufacturingCode = dt.Rows[i]["ManufacturingCode"].ToString();
                result.Add(Manufacture);
            }
            return result;
        }
        public List<StatusDropdownlist> GetListIsMappingSCIS()
        {
            List<StatusDropdownlist> result = new List<StatusDropdownlist>();
            DataTable dt = DbTransaction.DbToDataTable("mp.spGetListIsMappingSCIS", true);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                StatusDropdownlist StatusDropdownlist = new StatusDropdownlist();
                StatusDropdownlist.ID = Convert.ToInt32(dt.Rows[i]["ID"].ToString());
                StatusDropdownlist.Value = dt.Rows[i]["Value"].ToString();
                result.Add(StatusDropdownlist);
            }
            return result;
        }
        public List<StatusDropdownlist> GetListIsActiveSAP()
        {
            List<StatusDropdownlist> result = new List<StatusDropdownlist>();
            DataTable dt = DbTransaction.DbToDataTable("mp.spGetListIsActiveSAP", true);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                StatusDropdownlist StatusDropdownlist = new StatusDropdownlist();
                StatusDropdownlist.ID = Convert.ToInt32(dt.Rows[i]["ID"].ToString());
                StatusDropdownlist.Value = dt.Rows[i]["Value"].ToString();
                result.Add(StatusDropdownlist);
            }
            return result;
        }
        
        public int GeMappingComparisonCount(object filter)
        {
            int result = DbTransaction.DbToInt("mp.spGetMappingComparisonCount", filter, true);

            return result;
        }


        public static List<MappingComparison> GetMappingComparisonPerPage(string DescriptionBahasa, string ManufacturingCode, string PartsNumber, string SCIS_HSCode, string SAP_HSCode, string SCIS_OM, string SAP_OM, bool DisplayUnmatch, string IsMappingSCIS, string IsActiveSAP, int startnum, int endnum)
        {
            //var name = Param.searchName != null ? Param.searchName.Trim().ToLower() : "";
            using (var db = new Data.RepositoryFactory(new Data.EfDbContext()))
            {
                db.DbContext.Database.CommandTimeout = 3000;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@DescriptionBahasa", DescriptionBahasa));
                parameterList.Add(new SqlParameter("@ManufacturingCode", ManufacturingCode));
                parameterList.Add(new SqlParameter("@PartsNumber", PartsNumber));
                parameterList.Add(new SqlParameter("@SCIS_HSCode", SCIS_HSCode));
                parameterList.Add(new SqlParameter("@SAP_HSCode", SAP_HSCode));
                parameterList.Add(new SqlParameter("@SCIS_OM", SCIS_OM));
                parameterList.Add(new SqlParameter("@SAP_OM", SAP_OM));
                parameterList.Add(new SqlParameter("@DisplayUnmatch", DisplayUnmatch));
                parameterList.Add(new SqlParameter("@IsMappingSCIS", IsMappingSCIS));
                parameterList.Add(new SqlParameter("@IsActiveSAP", IsActiveSAP));
                parameterList.Add(new SqlParameter("@startnum", startnum));
                parameterList.Add(new SqlParameter("@endnum", endnum));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<MappingComparison>("[mp].[spGetMappingComparison] @DescriptionBahasa, @ManufacturingCode, @PartsNumber, @SCIS_HSCode, @SAP_HSCode, @SCIS_OM, @SAP_OM, @DisplayUnmatch, @IsMappingSCIS, @IsActiveSAP, @startnum, @endnum", parameters).ToList();
                //var data = db.DbContext.Database.SqlQuery<MappingComparison>("[mp].[spGetMappingComparison] @DescriptionBahasa, @ManufacturingCode, @PartsNumber, @SCIS_HSCode, @SAP_HSCode, @SCIS_OM, @SAP_OM, @startnum, @endnum", parameters).ToList();
                return data.ToList();
            }
        }


        public static List<Int32> GetCountMappingComparisonPerPage(string DescriptionBahasa, string ManufacturingCode, string PartsNumber, string SCIS_HSCode, string SAP_HSCode, string SCIS_OM, string SAP_OM, bool DisplayUnmatch, string IsMappingSCIS, string IsActiveSAP, int startnum, int endnum)
        {
            //var name = Param.searchName != null ? Param.searchName.Trim().ToLower() : "";
            using (var db = new Data.RepositoryFactory(new Data.EfDbContext()))
            {
                db.DbContext.Database.CommandTimeout = 3000;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@DescriptionBahasa", DescriptionBahasa));
                parameterList.Add(new SqlParameter("@ManufacturingCode", ManufacturingCode));
                parameterList.Add(new SqlParameter("@PartsNumber", PartsNumber));
                parameterList.Add(new SqlParameter("@SCIS_HSCode", SCIS_HSCode));
                parameterList.Add(new SqlParameter("@SAP_HSCode", SAP_HSCode));
                parameterList.Add(new SqlParameter("@SCIS_OM", SCIS_OM));
                parameterList.Add(new SqlParameter("@SAP_OM", SAP_OM));
                parameterList.Add(new SqlParameter("@DisplayUnmatch", DisplayUnmatch));
                parameterList.Add(new SqlParameter("@IsMappingSCIS", IsMappingSCIS));
                parameterList.Add(new SqlParameter("@IsActiveSAP", IsActiveSAP));
                parameterList.Add(new SqlParameter("@startnum", startnum));
                parameterList.Add(new SqlParameter("@endnum", endnum));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<int>("[mp].[spGetMappingComparisonCount] @DescriptionBahasa, @ManufacturingCode, @PartsNumber, @SCIS_HSCode, @SAP_HSCode, @SCIS_OM, @SAP_OM, @DisplayUnmatch, @IsMappingSCIS, @IsActiveSAP, @startnum, @endnum", parameters).ToList();
                //var data = db.DbContext.Database.SqlQuery<MappingComparison>("[mp].[spGetMappingComparison] @DescriptionBahasa, @ManufacturingCode, @PartsNumber, @SCIS_HSCode, @SAP_HSCode, @SCIS_OM, @SAP_OM, @startnum, @endnum", parameters).ToList();
                return data.ToList();
            }
        }
        public partial class StatusDropdownlist
        {
            public int ID { get; set; }
            public string Value { get; set; }

        }
    }
}
