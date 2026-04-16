using App.Data.Caching;
using App.Data.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.SVT
{
    public class SiteService
    {
        private const string cacheName = "App.SVT.SiteService";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static List<Data.Domain.Site> GetList()
        {
            using (var db = new Data.SVTContext())
            {
                return db.Site.ToList();
            }
        }

        public static List<Data.Domain.Site> GetListFilter(int Skip, int Take)
        {
            using (var db = new Data.SVTContext())
            {
                return db.Site.OrderBy(site => site.BusinessArea).Skip(Skip).Take(Take).ToList();
            }
        }

        public static Data.Domain.Site GetOneById(string SiteId)
        {
            using (var db = new Data.SVTContext())
            {
                return db.Site.Where(w => w.BusinessArea == SiteId).FirstOrDefault();
            }
        }

        public static List<Data.Domain.Branch> GetSitesByName(string name)
        {
            using (var db = new Data.SVTMstEmpContext())
            {
                var query = @"SELECT * FROM [StrategicVendorTools].[dbo].[Regional] WHERE Name LIKE '%" + name + "%' AND Type = 'site'";
                return db.Database.SqlQuery<Data.Domain.Branch>(query).ToList();
            }
        }

        public static Boolean AddSite(Data.Domain.Branch Site)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.Site.Where(x => x.BusinessArea == Site.BusinessArea).SingleOrDefault();
                if (model == null)
                {
                    Site.Type = "Site";
                    Site.UpdatedBy = "System";
                    Site.CreatedBy = "System";
                    Site.UpdatedDate = DateTime.Now;
                    Site.CreatedDate = DateTime.Now;

                    db.Branch.Add(Site);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public static Boolean SaveSite(Data.Domain.Branch Site)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.Branch.Where(x => x.BusinessArea == Site.BusinessArea).SingleOrDefault();
                if (model != null)
                {
                    Site.Type = model.Type;
                    Site.UpdatedBy = "System";
                    Site.CreatedBy = model.CreatedBy;
                    Site.UpdatedDate = DateTime.Now;
                    Site.CreatedDate = model.CreatedDate;

                    db.Entry(model).CurrentValues.SetValues(Site);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public static Boolean RemoveSite(string Id)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.Site.Where(x => x.BusinessArea == Id).SingleOrDefault();
                if (model != null)
                {
                    db.Site.Remove(model);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }
    }
}
