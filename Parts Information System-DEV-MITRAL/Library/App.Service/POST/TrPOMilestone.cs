using App.Data.Caching;
using App.Data.Domain.POST;
using App.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;


namespace App.Service.POST
{
    public static class TrPOMilestone
    {
        public const string CacheName = "App.POST.TrPOMilestone";

        public static readonly ICacheManager CacheManager = new MemoryCacheManager();


        public static async Task<bool> Crud(Data.Domain.POST.TrPoMilestone newData, string dml)
        {
            using (var db = new Data.POSTContext())
            using (var dbx = new Data.RepositoryFactory(new Data.POSTContext()))
            {
                try
                {
                    if (dml == "C")
                    {

                        var newMilestone = new Data.Domain.POST.TrPoMilestone
                        {
                            MilestoneId = newData.MilestoneId,
                            IdRequest = newData.IdRequest,
                            PO_Number = newData.PO_Number,
                            Currency = newData.Currency,
                            Amount = newData.Amount,
                            Percentage = newData.Percentage,
                            DueDate = newData.DueDate,
                            MilestoneStatus = 1,
                            CreatedBy = SiteConfiguration.UserName,
                            CreatedOn = DateTime.Now
                        };
                        db.TrPoMilestone.Add(newMilestone);


                        await db.SaveChangesAsync();
                    }


                    return true;
                }
                catch (AggregateException ae)
                {
                    foreach (var innerException in ae.InnerExceptions)
                    {
                        Console.WriteLine($"An error occurred: {innerException.Message}");
                    }
                    return false;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    return false;
                }
            }
        }

        public static async Task<int> InsertTrPrMilestone(string poNumber, int milestoneId, string user)
        {
            try
            {
                using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;


                    var sql = "exec [dbo].[SP_MilestoneInsertTrGRMilestone] @poNumber, @milestoneId, @user";

                    List<SqlParameter> parameterList = new List<SqlParameter>
                    {
                        new SqlParameter("@poNumber", poNumber),
                        new SqlParameter("@milestoneId", milestoneId),
                        new SqlParameter("@user", user)
                    };

                    SqlParameter[] parameters = parameterList.ToArray();


                    var total = await db.DbContext.Database.ExecuteSqlCommandAsync(sql, parameters);
                    return total;
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public static async Task<string> GetPONumWithReqId(long reqId) {
            using (var db = new Data.POSTContext()) {
                var tb = await db.TrPO
                    .Where(a => a.IdRequest == reqId)
                    .FirstOrDefaultAsync();
                return tb?.PO_Number;
            }
        }

        public static List<TrPO> GetByNoPo(string poNumber)
        {
            using (var db = new Data.POSTContext())
            {
                var tb = db.TrPO.Where(a => a.PO_Number == poNumber);
                return tb.ToList();
            }
        }


        public static List<MtMilestone> GetByMilestoneStatus()
        {
            using (var db = new Data.POSTContext())
            {
                var tb = db.MtMilestone;
                return tb.ToList();
            }
        }

        public static async Task<int> GetByMilestoneCheck(string poNumber = "")
        {
            try
            {
                using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;


                    var sql = "exec [dbo].[SP_MilestoneCheck] @poNumber";

                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@poNumber", poNumber));
                    SqlParameter[] parameters = parameterList.ToArray();


                    var total = await db.DbContext.Database.SqlQuery<int>(sql, parameters).FirstAsync();
                    return total;
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

        public static async Task<int> CheckHasMilestoneAsync(string poNumber = "")
        {
            try
            {
                using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;


                    var sql = "exec [dbo].[SP_MilestoneCheck] @poNumber";

                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@poNumber", poNumber));
                    SqlParameter[] parameters = parameterList.ToArray();


                    var total = await db.DbContext.Database.SqlQuery<int>(sql, parameters).FirstOrDefaultAsync();
                    return total;
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"An error occurred: {ex.Message}");
                return 0;
            }
        }

        public static async Task<List<Data.DTO.POST.ResponseActualPlan>> GetListActualPlanService(string poNumber = "")
        {
            try
            {
                using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;


                    var sql = "exec [dbo].[SP_MilestoneActualPlan] @poNumber";

                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@poNumber", poNumber));
                    SqlParameter[] parameters = parameterList.ToArray();

                    var result = await db.DbContext.Database.SqlQuery<Data.DTO.POST.ResponseActualPlan>(@sql, parameters).ToListAsync();
                    return result;

                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }


        public static async Task<Data.DTO.POST.MilestoneText> GetMilestoneTextService(string poNumber = "")
        {
            try
            {
                using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;


                    var sql = "exec [dbo].[SP_MilestoneText] @poNumber";

                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@poNumber", poNumber));
                    SqlParameter[] parameters = parameterList.ToArray();

                    var result = await db.DbContext.Database.SqlQuery<Data.DTO.POST.MilestoneText>(@sql, parameters).FirstOrDefaultAsync();
                    return result;

                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }


        public static async Task<List<Data.DTO.POST.MilestoneInfo>> MilestoneDropdown(string poNumber = "")
        {
            try
            {
                using (var db = new Data.RepositoryFactory(new Data.POSTContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;


                    var sql = "SELECT \n" +
                        "    CAST(m.Id AS BIGINT) AS Id, \n" +
                        "    CAST(m.MilestoneId AS INT) AS MilestoneId, \n" +
                        "    CAST(m.MilestoneStatus AS INT) AS MilestoneStatus, \n" +
                        "    mt.Code, \n" +
                        "    mt.Name \n" +
                        "from \n" +
                        "    dbo.TrPOMilestone m \n" +
                        "    join dbo.MtMilestone mt on m.MilestoneId = mt.Id \n" +
                        "where \n" +
                        "    m.PO_Number = @poNumber \n" +
                        "order by \n" +
                        "    mt.Sort";

                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@poNumber", poNumber));
                    SqlParameter[] parameters = parameterList.ToArray();


                    var result = await db.DbContext.Database.SqlQuery<Data.DTO.POST.MilestoneInfo>(sql, parameters).ToListAsync();
                    return result;
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }





        public static async Task<List<long>> UpdateMilestoneBastService(List<Data.DTO.POST.UpdateRequestMilestone> requests)
        {
            List<long> results = new List<long>();

            foreach (var request in requests)
            {
                //if (request.MilestoneId <= 0)
                //{
                //    throw new ArgumentException("MilestoneId must be a positive non-zero integer.");
                //}

                var result = await UpdateMilestoneBastServiceExecute(request.Id, request.MilestoneId);
                results.Add(result);
            }

            return results;
        }

        public static async Task<long> UpdateMilestoneBastServiceExecute(int Id, int MilestoneId)
        {
            try
            {
                //if (MilestoneId <= 0)
                //{
                //    throw new ArgumentException("MilestoneId must be a positive non-zero integer.");
                //}

                using (var db = new Data.POSTContext())
                {
                    var data = db.TrRequestAttachment.FirstOrDefault(a => a.ID == Id);
                    if (data == null)
                    {
                        throw new InvalidOperationException($"No matching TrRequestAttachment found for the given ID {Id}.");
                    }

                    var pomilestone = await db.TrPoMilestone.FirstOrDefaultAsync(m => m.IdRequest == data.RequestID && m.Id == MilestoneId);
                    if (pomilestone == null)
                    {
                        Console.WriteLine($"No matching TrPoMilestone found for the given request ID {data.RequestID} and milestone ID {MilestoneId}.");
                    }
                    else
                    {
                        data.MilestoneId = (int)pomilestone.Id;
                        await db.SaveChangesAsync();

                        pomilestone.MilestoneStatus = 2;
                        pomilestone.UpdatedBy = SiteConfiguration.UserName ?? "";
                        pomilestone.UpdatedOn = DateTime.Now;
                        await db.SaveChangesAsync();

                        Console.WriteLine($"Attempting to insert TrRequestAttachment with ID: {Id} poNumber: {pomilestone.PO_Number} to MilestoneId: {pomilestone.Id}");
                        var insertTrGr = await InsertTrPrMilestone(pomilestone.PO_Number, (int)pomilestone.Id, SiteConfiguration.UserName);

                        Console.WriteLine($"Insert tr pr result: {insertTrGr}");


                        var email = App.Service.POST.EmailBop.SendEmailDifferentialAmount(pomilestone.PO_Number, MilestoneId);

                        Console.WriteLine($"insert email: {email}");
                    }
                }

                return Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception occurred in UpdateMilestoneBastServiceExecute: {ex.Message}");
                throw;
            }
        }






    }
}