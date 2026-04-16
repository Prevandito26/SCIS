using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.SVT
{

    public class TransactionService
    {
        private const string cacheName = "App.SVT.TransactionService";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static List<Data.Domain.TransactionDetail> GetList(int? Skip, int? Take, List<string> VendorId, DateTime? StartDate, DateTime? EndDate, List<string> BusinessArea)
        {
            using (var db = new Data.SVTContext())
            {
                var query = db.TransactionDetail
                    .Include("Branch")
                    .Include("Vendor")
                    .OrderByDescending(trx => trx.Date)
                    .AsQueryable();

                if (VendorId.Count > 0)
                {
                    query = query.Where(trx => VendorId.Contains(trx.VendorId));
                }

                if (BusinessArea.Count > 0)
                {
                    query = query.Where(trx => BusinessArea.Contains(trx.BusinessArea));
                }

                if (StartDate.HasValue)
                {
                    query = query.Where(trx => trx.Date >= StartDate);
                }

                if (EndDate.HasValue)
                {
                    query = query.Where(trx => trx.Date <= EndDate);
                }

                if (Skip != null)
                {
                    query = query.Skip(Skip ?? 0);
                }

                if (Take != null)
                {
                    query = query.Take(Take ?? 0);
                }

                return query.ToList();
            }
        }


        public static int GetListCount(List<string> VendorId, DateTime? StartDate, DateTime? EndDate, List<string> BusinessArea)
        {
            using (var db = new Data.SVTContext())
            {
                var query = db.TransactionDetail
                    .Include("Branch")
                    .Include("Vendor")
                    .AsQueryable(); 

                if (VendorId.Count > 0)
                {
                    query = query.Where(trx => VendorId.Contains(trx.VendorId));
                }

                if (BusinessArea.Count > 0)
                {
                    query = query.Where(trx => BusinessArea.Contains(trx.BusinessArea));
                }

                if (StartDate.HasValue)
                {
                    query = query.Where(trx => trx.Date >= StartDate);
                }

                if (EndDate.HasValue)
                {
                    query = query.Where(trx => trx.Date <= EndDate);
                }

                return query.Count();
            }
        }


        public static List<Data.Domain.Vendors> GetVendorsByName(string Name)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    return db.Vendors
                        .Where(w => w.Name.Contains(Name))
                        .OrderBy(v => v.VendorId)
                        .ToList();
                }
                catch (Exception ex)
                {
                    return new List<Data.Domain.Vendors>();
                }
            }
        }

        public static List<Data.Domain.Vendors> GetVendors()
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    return db.Vendors
                        .OrderBy(v => v.Name)
                        .ToList();
                }
                catch (Exception ex)
                {
                    return new List<Data.Domain.Vendors>();
                }
            }
        }
    }
}
