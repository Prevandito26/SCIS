using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.SVT
{
    public class DocumentService
    {
        private const string cacheName = "App.SVT.UserService";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static List<Data.DTO.SVT.DocumentDTO> GetList()
        {
            using (var db = new Data.SVTContext())
            {
                var q = @"SELECT * FROM [StrategicVendorTools].[dbo].[Documents]";
                return db.Database.SqlQuery<Data.DTO.SVT.DocumentDTO>(q).ToList();
            }
        }
    }
}
