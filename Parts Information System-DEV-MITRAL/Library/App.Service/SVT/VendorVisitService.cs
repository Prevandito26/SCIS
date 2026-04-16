using App.Data.Caching;
using App.Data.Domain;
using App.Data.Domain.EMCS;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.SVT
{
    public class VendorVisitService
    {
        private const string cacheName = "App.SVT.VendorVisitService";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static List<Data.DTO.SVT.VendorVisitDTO> GetVendorsByName(string Name)
        {
            using (var db = new Data.SVTContext())
            {
                var qryVendors = @"SELECT Id as VendorId, Name as VendorName FROM [dbo].[Vendors] WHERE Name LIKE @Name ";
                return db.Database.SqlQuery<Data.DTO.SVT.VendorVisitDTO>(qryVendors, new SqlParameter("Name", "%" + Name + "%")).ToList();
            }
        }

        public static List<Data.DTO.SVT.VendorVisitDTO> GetList(string BusinessArea, string VendorId)
        {
            using (var db = new Data.SVTContext())
            {
                var qryUserBranchs = @"SELECT V.VendorId, BusinessArea, VisitScore, Remarks, VisitDate, Result, Name as VendorName FROM [dbo].[VendorVisits] as VV JOIN [dbo].[Vendors] as V ON V.VendorId = VV.VendorId WHERE VV.BusinessArea = @BusinessArea AND VV.VendorId = @VendorId ORDER BY VisitDate DESC";
                return db.Database.SqlQuery<Data.DTO.SVT.VendorVisitDTO>(qryUserBranchs, new SqlParameter("BusinessArea", BusinessArea), new SqlParameter("VendorId", VendorId)).ToList();
            }
        }

        public static List<Data.DTO.SVT.VendorVisitDTO> GetListFilter(int Skip, int Take)
        {
            using (var db = new Data.SVTContext())
            {
                var qryUserBranchs = @"SELECT Id, VendorId, VendorName, VisitedDate, Score, Result FROM [dbo].[vw_VendorVisits] ORDER BY Id OFFSET @skip ROWS FETCH FIRST @take ROWS ONLY";
                return db.Database.SqlQuery<Data.DTO.SVT.VendorVisitDTO>(qryUserBranchs, new SqlParameter("skip", Skip), new SqlParameter("take", Take)).ToList();
            }
        }

        public static Boolean SaveVendorVisit(Data.Domain.VendorVisit VendorVisit)
        {
            using (var db = new Data.SVTContext())
            {
                VendorVisit.UpdatedBy = "System";
                VendorVisit.CreatedBy = "System";
                VendorVisit.UpdatedDate = DateTime.Now;
                VendorVisit.CreatedDate = DateTime.Now;

                db.VendorVisit.Add(VendorVisit);
                db.SaveChanges();
                return true;
            }
        }

        public static Data.DTO.SVT.VendorVisitDTO GetOneById(long VendorVisitId)
        {
            using (var db = new Data.SVTContext())
            {
                var qryUserBranchs = @"SELECT * FROM [dbo].[vw_VendorVisits] WHERE  Id = @VendorVisitId";
                return db.Database.SqlQuery<Data.DTO.SVT.VendorVisitDTO>(qryUserBranchs, new SqlParameter("VendorVisitId", VendorVisitId)).FirstOrDefault();
            }
        }

        public static Boolean Remove(long Id)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.VendorVisit.Where(x => x.Id == Id).SingleOrDefault();
                if (model != null)
                {
                    db.VendorVisit.Remove(model);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }

    }
}
