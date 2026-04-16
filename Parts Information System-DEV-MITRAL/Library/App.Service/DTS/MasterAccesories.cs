using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using App.Data.Domain;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using App.Domain;

namespace App.Service.DTS
{
    public class MasterAccesories
    {
        /// <returns></returns>
        public static List<Select2Result3> GetList()
        {
         
            using (var db = new Data.RepositoryFactory(new Data.DTSContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;


                var data = db.DbContext.Database.SqlQuery<Select2Result3>
                    (@"exec [dbo].[SP_AccesoriesName]").ToList();
                return data;
            }
        }
        public static List<Data.Domain.MasterAccesories> GetAccesoriesUnitList(Int64 HeaderId)
        {

            using (var db = new Data.RepositoryFactory(new Data.DTSContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@HeaderId", HeaderId));

                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Data.Domain.MasterAccesories>
                    (@"exec [dbo].[SP_AccesoriesUnit] @HeaderId", parameters).ToList();
                return data;
            }
        }
        public static int AccesoriesDelete(int Id)
        {
            using (var db = new Data.DTSContext())
            {
                var data = (from p in db.AccessoriesUnit where p.ID == Id select p).FirstOrDefault();
                data.IsActive = false;
                db.SaveChanges();
            }
            return 1;
        }
        public static string SaveAccesories(AccessoriesData Acc)
        {
            var userLogin = SiteConfiguration.UserName;
            using (var db = new Data.RepositoryFactory(new Data.DTSContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@HeaderId", Acc.HeaderId));
                parameterList.Add(new SqlParameter("@SerialNumber", Acc.SerialNumber));
                parameterList.Add(new SqlParameter("@AccessoriesName", Acc.AccessoriesName));
                parameterList.Add(new SqlParameter("@createby", userLogin));
                parameterList.Add(new SqlParameter("@Qty", Acc.Qty));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_SAVEAccessories] @HeaderId,@SerialNumber,@AccessoriesName,@createby,@Qty", parameters).FirstOrDefault();

                return data;
            }
        }

    }
}
