using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.SVT
{

    public class OutboxService
    {
        private const string cacheName = "App.SVT.OutboxService";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static List<Data.Domain.Outbox> GetList()
        {
            using (var db = new Data.SVTContext())
            {
                return db.Outbox.ToList();
            }
        }

        public static List<Data.Domain.Outbox> GetListFilter(int Skip, int Take)
        {
            using (var db = new Data.SVTContext())
            {
                return db.Outbox.OrderBy(outbox => outbox.Id).Skip(Skip).Take(Take).ToList();
            }
        }

        public static Data.Domain.Outbox GetOneById(long OutboxId)
        {
            using (var db = new Data.SVTContext())
            {
                return db.Outbox.Where(w => w.Id == OutboxId).FirstOrDefault();
            }
        }
    }
}
