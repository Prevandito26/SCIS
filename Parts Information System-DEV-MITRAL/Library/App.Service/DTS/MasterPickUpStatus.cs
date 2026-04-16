using App.Data.Caching;
using App.Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.DTS
{
    public class MasterPickUpStatus
    {
        public const string cacheName = "App.DTS.MasterPickUpStatus";

        public readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static List<Select2Result3> GetListFilter()
        {
            string key = string.Format(cacheName);

            using (var db = new Data.RepositoryFactory(new Data.DTSContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;

                var data = db.DbContext.Database.SqlQuery<Select2Result3>
                    (@"exec [dbo].[SP_GetMasterPickupStatus]").ToList();
                return data;
            }
        }
        public static int UpdatePickupStatus(Int64 HeaderID, Int64 dataselected)
        {
            using (var db = new Data.DTSContext())
            {
                var data = (from p in db.DeliveryRequisition where p.ID == HeaderID select p).FirstOrDefault();
                data.PickUpStatusId = dataselected;
                db.SaveChanges();
            }
            return 1;
        }
    }
}
