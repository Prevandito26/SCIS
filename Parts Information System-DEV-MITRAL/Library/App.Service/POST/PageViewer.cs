using App.Data.Caching;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using App.Data.Domain.POST;
using System.Web;
using System;

namespace App.Service.POST
{
    public static class PageViewer
    {
            
        public const string CacheName = "App.POST.PO";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();

        public static PageViewerSearch GetPOByPRNoPageViewer(string search, string typename, string offset, int fetch)
        {           
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@search", search ?? ""));             
                parameterList.Add(new SqlParameter("@typename", typename ?? ""));
                parameterList.Add(new SqlParameter("@offset", offset ?? ""));
                parameterList.Add(new SqlParameter("@fetch", fetch ));
                
                SqlParameter[] parameters = parameterList.ToArray();

               var data = db.DbContext.Database.SqlQuery<PageViewerResult>(@"exec [dbo].[SP_OnePageHeader]
	                @search, @typename,@offset,@fetch
                ", parameters).ToList();


                List<SqlParameter> parameterCountList = new List<SqlParameter>();
                parameterCountList.Add(new SqlParameter("@search", search ?? ""));
                parameterCountList.Add(new SqlParameter("@typename", typename ?? ""));
               
                SqlParameter[] parametersCount = parameterCountList.ToArray();

                var datatotal = db.DbContext.Database.SqlQuery<PageViewerResultCount>(@"exec [dbo].[SP_OnePageHeaderTotal]
	                @search, @typename
                 ", parametersCount).FirstOrDefault();

                PageViewerSearch DataSearch = new PageViewerSearch();
                DataSearch.total = datatotal;
                DataSearch.rows = data;

                return DataSearch;
            }
        }

        public static PageViewerResultCount GetPOByPRNoPageViewerTotal(string search, string typename)
        {
            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@search", search ?? ""));
                parameterList.Add(new SqlParameter("@typename", typename ?? ""));
              
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<PageViewerResultCount>(@"exec [dbo].[SP_OnePageHeaderTotal]
	                @search, @typename
                 ", parameters).FirstOrDefault();


                return data;
            }
        }
        public static List<PageViewerDetail> GetPOByPRNoPageViewerDetail(string search,string typename)
        {

            using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@search", search ?? ""));
                parameterList.Add(new SqlParameter("@typename", typename ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<PageViewerDetail>(@"exec [dbo].[SP_OnePageDetail]
	                @search, @typename
                ", parameters).ToList();

                return data;
            }
        }
    }
}
