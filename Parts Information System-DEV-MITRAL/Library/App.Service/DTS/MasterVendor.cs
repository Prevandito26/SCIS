using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using App.Data;
using App.Data.Caching;
using App.Domain;
using DomainMasterVendor = App.Data.Domain.MasterVendor;

namespace App.Service.DTS
{
    public class MasterVendor
    {
        public const string cacheName = "App.DTS.MasterVendor";

        public static readonly ICacheManager _cacheManager = new MemoryCacheManager();

        /// <summary>
        ///     Get List from Shipment inbound data
        /// </summary>
        /// <returns></returns>
        public static List<Select2Result3> GetListFilter()
        {
            var key = string.Format(cacheName);

            using (var db = new RepositoryFactory(new DTSContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;


                var data = db.DbContext.Database.SqlQuery<Select2Result3>
                    (@"exec [dbo].[SP_GetVendor]").ToList();
                return data;
            }
        }

        public static List<DomainMasterVendor> GetAllVendor(string search)
        {
            var key = string.Format(cacheName);

            using (var db = new DTSContext())
            {
                return db.MasterVendors.Where(v => v.VendorName.Contains(search)).ToList();
            }
        }

        public static int UpdateVendorName(long HeaderID, long RefItem, long dataselected)
        {
            using (var db = new DTSContext())
            {
                var data = (from p in db.DeliveryRequisitionUnit
                    where p.HeaderID == HeaderID && p.RefItemId == RefItem
                    select p).FirstOrDefault();
                data.VendorId = dataselected;
                db.SaveChanges();
            }

            return 1;
        }

        public static List<Select2Result3> GetSelectVendorByHeaderId(long HeaderID, long RefItem)
        {
            using (var db = new RepositoryFactory(new DTSContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                var parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@HeaderID", HeaderID));
                parameterList.Add(new SqlParameter("@RefItem", RefItem));
                var parameters = parameterList.ToArray();

                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database
                    .SqlQuery<Select2Result3>(@"exec [dbo].[SP_DataVendorByHeaderID_SELECT]@HeaderID,@RefItem",
                        parameters).ToList();
                return data;
            }
        }
    }
}