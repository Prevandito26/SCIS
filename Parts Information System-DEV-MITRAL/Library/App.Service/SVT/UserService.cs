using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.SVT
{
    public class UserService
    {
        private const string cacheName = "App.SVT.UserService";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static List<Data.DTO.SVT.UserBranchDTO> GetList(string Search, string Branch)
        {
            using (var db = new Data.SVTContext())
            {
                var qryUserBranchs = @"SELECT Id, LanId, U.Name, Email, STRING_AGG(R.Name, ', ') AS Branchs
                                        FROM [dbo].[Users] as U 
                                        JOIN [dbo].[UserRegional] as UR ON UR.UserId = U.Id
                                        JOIN [dbo].[Regional] as R ON R.BusinessArea = UR.BusinessArea
                                        WHERE U.Name LIKE @search OR LanId LIKE @search GROUP BY U.Id, U.LanId, U.Name, U.Email";
                return db.Database.SqlQuery<Data.DTO.SVT.UserBranchDTO>(qryUserBranchs, new SqlParameter("search", "%" + Search + "%"), new SqlParameter("branch", "%" + Branch + "%")).ToList();
            }
        }

        public static List<Data.DTO.SVT.UserBranchDTO> GetByLanId(string LanId)
        {
            using (var db = new Data.SVTContext())
            {
                var qryUserBranchs = @"SELECT Id, LanId, U.Name, Email, R.Name AS Branchs, R.BusinessArea AS BranchCode
                                        FROM [dbo].[Users] as U 
                                        JOIN [dbo].[UserRegional] as UR ON UR.UserId = U.Id
                                        JOIN [dbo].[Regional] as R ON R.BusinessArea = UR.BusinessArea
                                        WHERE LanId = @LanId";
                return db.Database.SqlQuery<Data.DTO.SVT.UserBranchDTO>(qryUserBranchs, new SqlParameter("LanId", "%" + LanId + "%")).ToList();
            }
        }

        public static List<Data.DTO.SVT.UserBranchDTO> GetListFilter(int Skip, int Take, string Search, string Branch)
        {
            using (var db = new Data.SVTContext())
            {
                var qryUserBranchs = @"SELECT Id, LanId, U.Name, Email, STRING_AGG(R.Name, ', ') AS Branchs
                                        FROM [dbo].[Users] as U 
                                        JOIN [dbo].[UserRegional] as UR ON UR.UserId = U.Id
                                        JOIN [dbo].[Regional] as R ON R.BusinessArea = UR.BusinessArea
                                        WHERE U.Name LIKE @search OR LanId LIKE @search GROUP BY U.Id, U.LanId, U.Name, U.Email ORDER BY Id OFFSET @param1 ROWS FETCH FIRST @param2 ROWS ONLY";
                return db.Database.SqlQuery<Data.DTO.SVT.UserBranchDTO>(qryUserBranchs, new SqlParameter("search", "%" + Search + "%"), new SqlParameter("branch", "%" + Branch + "%"), new SqlParameter("param1", Skip), new SqlParameter("param2", Take)).ToList();
            }
        }

        public static Data.Domain.User GetOneById(long UserId)
        {
            using (var db = new Data.SVTContext())
            {
                return db.User.Include("UserBranchs").Where(w => w.Id == UserId).FirstOrDefault();
            }
        }

        public static Data.Domain.User GetOneByLanId(string LanId)
        {
            using (var db = new Data.SVTContext())
            {
                var result = db.User.Include("UserBranchs").Where(w => w.LanId == LanId).FirstOrDefault();
                return result;
            }
        }

        public static Boolean AddUser(Data.Domain.User User)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var IsUserExist = db.User.Where(w => w.LanId == User.LanId).Count() > 0;
                    if (IsUserExist) return false;

                    User.UpdatedBy = "System";
                    User.CreatedBy = "System";
                    User.UpdatedDate = DateTime.Now;
                    User.CreatedDate = DateTime.Now;

                    db.User.Add(User);
                    db.UserBranchs.AddRange(User.UserBranchs);
                    db.SaveChanges();
                    return true;
                }
                catch (Exception ex) {
                    return false;
                }
            }
        }

        public static Boolean SaveUser(Data.Domain.User User)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.User.Include("UserBranchs").Where(x => x.Id == User.Id).SingleOrDefault();
                if (model != null)
                {
                    User.UpdatedBy = "System";
                    User.CreatedBy = model.CreatedBy;
                    User.UpdatedDate = DateTime.Now;
                    User.CreatedDate = model.CreatedDate;
                    db.Entry(model).CurrentValues.SetValues(User);
                    db.UserBranchs.RemoveRange(model.UserBranchs.Where(x => !User.UserBranchs.Any(y => x.BusinessArea == y.BusinessArea && x.UserId == y.UserId)));
                    db.UserBranchs.AddRange(User.UserBranchs.Where(x => !db.UserBranchs.Any(y => x.BusinessArea == y.BusinessArea && x.UserId == y.UserId)));
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public static Boolean RemoveUser(long Id)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.User.Where(x => x.Id == Id).SingleOrDefault();
                if (model != null)
                {
                    db.User.Remove(model);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }
    }
}
