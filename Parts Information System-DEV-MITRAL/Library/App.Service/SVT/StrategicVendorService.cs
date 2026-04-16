using App.Data.Caching;
using App.Data.Domain;
using App.Data.Domain.EMCS;
using App.Data.DTO.SVT;
using DocumentFormat.OpenXml.Bibliography;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static App.Service.SVT.StrategicVendorService;

namespace App.Service.SVT
{
    public class StrategicVendorService
    {
        private const string cacheName = "App.SVT.StrategicVendorService";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static List<Data.Domain.Assessments> GetList(bool isVPR, List<string> Branches, string Name = "", bool isShowAll = false, string status = "", Boolean IsSuperior = false)
        {
            using ( var db = new Data.SVTContext())
            {
                var query = db.Assessments.Include("Branch").Where(w => w.IsActive == 1).AsQueryable();


                if (!isShowAll) query = query.Where(w => w.IsActive == 1 && ((Branches.Contains(w.BusinessArea))));
                //else query = query.Where(w => (w.Name.Contains(Name) && w.IsActive == 1 && Branches.Contains(w.BusinessArea)));

                if (!string.IsNullOrEmpty(status))
                {
                    var newStatuses = new List<string> { "new" };
                    var onprogressStatuses = new List<string> { "draft", "submitted", "approved", "revise" };

                    if (IsSuperior)
                    {
                        newStatuses = new List<string> { "new", "draft" };
                        onprogressStatuses = new List<string> { "submitted", "approved" };
                    }

                    if (status == "new") query = query.Where(w => newStatuses.Contains(w.Status));
                    else if (status == "onprogress") query = query.Where(w => onprogressStatuses.Contains(w.Status));
                    else if (status == "completed") query = query.Where(w => w.Status == "completed");
                }

                if (isVPR)
                {
                    query = query.Where(w => w.Type == "vpr");
                }
                else
                {
                    query = query.Where(w => w.Type == "strategic" || w.Type == "potential");
                }

                return query.ToList();
            }
        }


        public static List<Data.Domain.AssessmentVendors> GetListVendor(int Id, int level = 0, int limit = 100)
        {
            using (var db = new Data.SVTContext())
            {
                var query = @"SELECT * FROM StrategicVendorTools.dbo.vw_StrategicVendorList WHERE AssessmentId = @id ORDER BY IsActive DESC, TransactionAmount DESC";
                if(level == 1) query = @"SELECT * FROM StrategicVendorTools.dbo.vw_StrategicVendorList WHERE AssessmentId = @id AND TotalScore >= 10 ORDER BY IsActive DESC, TransactionAmount DESC";
                if(level == 2) query = @"SELECT TOP "+ limit +" * FROM StrategicVendorTools.dbo.vw_StrategicVendorList WHERE AssessmentId = @id AND TotalScore >= 10 ORDER BY IsActive DESC, TransactionAmount DESC";
                return db.Database.SqlQuery<Data.Domain.AssessmentVendors>(query, new SqlParameter("Id", Id)).ToList();
            }
        }

        public static List<Data.Domain.AssessmentVendors> GetListVendorOriginal(int Id)
        {
            using (var db = new Data.SVTContext())
            {
                var query = @"SELECT * FROM StrategicVendorTools.dbo.vw_StrategicVendorList WHERE AssessmentId = @Id AND VendorIdBefore IS NULL ORDER BY TransactionAmount DESC";
                return db.Database.SqlQuery<Data.Domain.AssessmentVendors>(query, new SqlParameter("Id", Id)).ToList();
            }
        }

        public static List<Data.Domain.AssessmentVendors> GetListVendorByBusinessArea(string BusinessArea, string Type, int Year)
        {
            using (var db = new Data.SVTContext())
            {
                var query = @"SELECT V.Name, AV.* 
                            FROM StrategicVendorTools.dbo.AssessmentVendors AS AV 
                            JOIN StrategicVendorTools.dbo.Vendors AS V ON V.VendorId = AV.VendorId 
                            JOIN StrategicVendorTools.dbo.Assessments AS A ON A.Id = AV.AssessmentId
                            WHERE A.BusinessArea = @BusinessArea AND A.Type = @Type AND YEAR(A.StartPeriodDate) = @Year AND AV.IsActive = 1
                            ORDER BY AV.TransactionAmount DESC";

                return db.Database.SqlQuery<Data.Domain.AssessmentVendors>(
                    query, 
                    new SqlParameter("BusinessArea", BusinessArea),
                    new SqlParameter("Type", Type),
                    new SqlParameter("Year", Year)
                    ).ToList();
            }
        }

        public static Data.Domain.AssessmentVendors GetVendor(long Id)
        {
            using (var db = new Data.SVTContext())
            {
                var query = @"SELECT V.Name, AV.* FROM StrategicVendorTools.dbo.AssessmentVendors AS AV JOIN StrategicVendorTools.dbo.Vendors AS V ON V.VendorId = AV.VendorId WHERE AV.Id = @Id";
                return db.Database.SqlQuery<Data.Domain.AssessmentVendors>(query, new SqlParameter("Id", Id)).SingleOrDefault();
            }
        }

        public static List<Top10VendorDTO> GetTop10Vendor()
        {
            using (var db = new Data.SVTContext())
            {
                //var query = "SELECT DISTINCT TOP 10 AV.Id, AV.VendorId, V.Name, AV.RCABU, AV.VPRScore FROM StrategicVendorTools.dbo.AssessmentVendors as AV JOIN StrategicVendorTools.dbo.Vendors as V ON V.VendorId = AV.VendorId JOIN StrategicVendorTools.dbo.Assessments as A ON A.Id = AV.AssessmentId WHERE A.Type = 'vpr' ORDER BY RCABU DESC";
                var query = "SELECT TOP 10 MAX(AV.Id) AS Id, AV.VendorId, MAX(V.Name) AS Name, MAX(AV.RCABU) AS RCABU, MAX(AV.VPRScore) AS VPRScore FROM StrategicVendorTools.dbo.AssessmentVendors AS AV JOIN StrategicVendorTools.dbo.Vendors AS V ON V.VendorId = AV.VendorId JOIN StrategicVendorTools.dbo.Assessments AS A ON A.Id = AV.AssessmentId WHERE A.Type = 'vpr' AND A.IsActive = 1 GROUP BY AV.VendorId ORDER BY MAX(AV.RCABU) DESC";
                return db.Database.SqlQuery<Top10VendorDTO>(query).ToList();
            }
        }

        public static List<AssessmentVendors> GetVendorsByAssessmentId(long AssessmentsId)
        {
            using (var db = new Data.SVTContext())
            {
                return db.AssessmentVendors.Where(w => w.AssessmentId == AssessmentsId).ToList();
            }
        }

        public static List<CalculatedFinance> CalculateFinanceData(int Id, int Year, string BusinessArea)
        {
            using (var db = new Data.SVTContext())
            {
                //var query = @"
                //    SELECT UsageData.VendorId, Usage, TotalTrx FROM (
                //        SELECT
                //          t.VendorId,
                //          COUNT(DISTINCT td.BusinessArea) AS Usage,
                //          YEAR(td.Date) AS Year
                //        FROM
                //          StrategicVendorTools.dbo.Transactions as T
                //        JOIN
                //          StrategicVendorTools.dbo.TransactionDetail as TD ON T.VendorId = TD.VendorId
	               //     WHERE YEAR(TD.Date) = @Year AND T.BusinessArea = @BusinessArea
                //        GROUP BY
                //          T.VendorId,
                //          YEAR(TD.Date)
                //    ) as UsageData
                //    JOIN (
                //        SELECT VendorId, SUM(TotalTrx) AS TotalTrx, Year
                //            FROM StrategicVendorTools.dbo.Transactions
	               //     WHERE Year = @Year AND BusinessArea = @BusinessArea
                //        GROUP BY VendorId, Year
                //    ) as FinanceData ON FinanceData.VendorId = UsageData.VendorId
                //    JOIN (
                //        SELECT * FROM StrategicVendorTools.dbo.AssessmentVendors WHERE AssessmentId = @Id
                //    ) as AV ON AV.VendorId = UsageData.VendorId
                //";

                //return db.Database.SqlQuery<CalculatedFinance>(query, 
                //    new SqlParameter("ID", Id),
                //    new SqlParameter("Year", Year),
                //    new SqlParameter("BusinessArea", BusinessArea)).ToList();
                return db.Database.SqlQuery<CalculatedFinance>("EXEC sp_calculatesvl @ID, @Year, @BusinessArea",
                    new SqlParameter("ID", Id),
                    new SqlParameter("Year", Year),
                    new SqlParameter("BusinessArea", BusinessArea)
                    )
                    .ToList();

            }
        }

        public static List<VendorNonActiveDTO> GetVendorNonActive(int? Skip, int? Take)
        {
            using (var db = new Data.SVTContext())
            {
                var query = "SELECT v.VendorId, 1000 as CompanyCode, v.Name, t.[Month], t.[Year] \r\nFROM StrategicVendorTools.dbo.vendors v \r\nLEFT JOIN StrategicVendorTools.dbo.transactions t \r\n    ON v.VendorId = t.VendorId AND t.Year >= t.Year - 2 \r\nWHERE t.VendorId IS NULL\r\nORDER BY v.VendorId\r\nOFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;\r\n";
                if (Skip == null || Take == null) query = "SELECT v.VendorId, 1000 as CompanyCode, v.Name, t.[Month], t.[Year] FROM StrategicVendorTools.dbo.vendors v LEFT JOIN StrategicVendorTools.dbo.transactions t ON v.VendorId = t.VendorId AND t.Year >= t.Year - 2 WHERE t.VendorId IS NULL;";
                return db.Database.SqlQuery<VendorNonActiveDTO>(query,
                    new SqlParameter("Skip", Skip ?? 0),
                    new SqlParameter("Take", Take ?? 0)).ToList();
            }
        }

        public static int GetVendorNonActiveCount()
        {
            using(var db = new Data.SVTContext())
            {
                var countQuery = "SELECT COUNT(*) FROM StrategicVendorTools.dbo.vendors v LEFT JOIN StrategicVendorTools.dbo.transactions t ON v.VendorId = t.VendorId AND t.Year >= t.Year - 2 WHERE t.VendorId IS NULL";
                int totalCount = db.Database.SqlQuery<int>(countQuery).First();

                return totalCount;
            }
        }

        public class OrderColumn
        {
            public string column { get; set; }
            public string dir { get; set; }
        }

        

        public static List<Data.Domain.Assessments> GetListFilter(int Skip, int Take, bool isVPR, List<string> Branches, string search, Boolean isShowAll = false, string status = "", Boolean IsSuperior = false, dynamic orders = null)
        {
            using (var db = new Data.SVTContext())
            {
                var query = db.Assessments.Include("Branch").Where(w => w.IsActive == 1).AsQueryable();


                if(!isShowAll) query = query.Where(w => w.IsActive == 1 && ((Branches.Contains(w.BusinessArea))));

                if (!string.IsNullOrEmpty(status))
                {
                    var newStatuses = new List<string> { "new" };
                    var onprogressStatuses = new List<string> { "draft", "submitted", "approved", "revise" };

                    if (IsSuperior)
                    {
                        newStatuses = new List<string> { "new", "draft" };
                        onprogressStatuses = new List<string> { "submitted", "approved" };
                    }

                    if (status == "new") query = query.Where(w => newStatuses.Contains(w.Status));
                    else if (status == "onprogress") query = query.Where(w => onprogressStatuses.Contains(w.Status));
                    else if (status == "completed") query = query.Where(w => w.Status == "completed");
                }


                if (isVPR)
                {
                    query = query.Where(w => w.Type == "vpr");
                }
                else
                {
                    query = query.Where(w => w.Type == "strategic" || w.Type == "potential");
                }

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(w => w.Name.Contains(search));
                }

                if (orders != null)
                {
                    //List<OrderColumn> orderList = new List<OrderColumn>();
                    foreach (var item in orders)
                    {
                        //orderList.Add(new OrderColumn
                        //{
                        //    column = item.column,
                        //    dir = item.dir,
                        //});
                        if(item.column == "Status")
                        {
                            if (item.dir == "asc") query = query.OrderBy(w => w.Status);
                            else query = query.OrderByDescending(w => w.Status);

                            return query
                            .Skip(Skip)
                            .Take(Take)
                            .ToList();
                        }
                        if (item.column == "Name")
                        {
                            if (item.dir == "asc") query = query.OrderBy(w => w.Name);
                            else query = query.OrderByDescending(w => w.Name);

                            return query
                            .Skip(Skip)
                            .Take(Take)
                            .ToList();
                        }
                        if (item.column == "StartPeriodDate")
                        {
                            if (item.dir == "asc") query = query.OrderBy(w => w.StartPeriodDate);
                            else query = query.OrderByDescending(w => w.StartPeriodDate);

                            return query
                            .Skip(Skip)
                            .Take(Take)
                            .ToList();
                        }
                        if (item.column == "EndPeriodDate")
                        {
                            if (item.dir == "asc") query = query.OrderBy(w => w.EndPeriodDate);
                            else query = query.OrderByDescending(w => w.EndPeriodDate);

                            return query
                            .Skip(Skip)
                            .Take(Take)
                            .ToList();
                        }
                    }
                    
                }

                return query
                    .OrderBy(w => w.Id)
                    .Skip(Skip)
                    .Take(Take)
                    .ToList();
            }

        }

        public static object GetAssessmentDetailsById(long Id)
        {
            using (var db = new Data.SVTContext())
            {
                var qVendor = @"SELECT AV.*, V.Name AS Name 
                        FROM StrategicVendorTools.dbo.AssessmentVendors AS AV
                        JOIN StrategicVendorTools.dbo.Vendors AS V ON V.VendorId = AV.VendorId
                        WHERE AV.AssessmentId = @Id 
                        ORDER BY AV.TransactionAmount DESC";

                var qAssessment = @"SELECT * FROM StrategicVendorTools.dbo.Assessments WHERE Id = @Id";

                var assessment = db.Database.SqlQuery<Data.Domain.Assessments>(
                    qAssessment, new SqlParameter("Id", Id)).FirstOrDefault();

                if (assessment == null)
                {
                    return null;
                }

                var vendors = db.Database.SqlQuery<Data.Domain.AssessmentVendors>(
                    qVendor, new SqlParameter("Id", Id)).ToList();

                var result = new
                {
                    Assessment = assessment,
                    Vendors = vendors
                };

                return result;
            }
        }


        public static Assessments GetOneById(long AssessmentsId)
        {
            using (var db = new Data.SVTContext())
            {
               
                return db.Assessments
                    .Include("Branch")
                    .Where(w => w.Id == AssessmentsId)
                    .FirstOrDefault();
            }
        }

        public static Assessments GetOneByName(string Name, bool isVPR = false)
        {
            using (var db = new Data.SVTContext())
            {
                return db.Assessments
                    .Include("Branch")
                    .Where(w => w.Name == Name)
                    .Where(w => isVPR ? w.Type == "vpr" : w.Type != "vpr")
                    .FirstOrDefault();
            }
        }

        public static List<Data.Domain.RiskCategories> GetRiskCategories() {
            using (var db = new Data.SVTContext())
            {
                var query = @"SELECT * FROM [StrategicVendorTools].[dbo].[RiskCategory] ORDER BY Description ASC";
                return db.Database.SqlQuery<Data.Domain.RiskCategories>(query).ToList();
            }
        }

        public static List<Data.Domain.RiskAssessmentDefinition> GetRiskAssessmentDefinition(string risk = null)
        {
            using (var db = new Data.SVTContext())
            {
                var query = @"SELECT * FROM [StrategicVendorTools].[dbo].[RiskAssessmentDefinition]";
                if (!String.IsNullOrEmpty(risk)) query += " WHERE risk = '"+ risk +"'";

                return db.Database.SqlQuery<Data.Domain.RiskAssessmentDefinition>(query).ToList();
            }
        }

        public static Boolean AddStrategicVendor(Data.Domain.Assessments Assessments)
        {
            using (var db = new Data.SVTContext())
            {
                //var model = db.Assessments.Where(x => x.Id == Assessments.Id).SingleOrDefault();
                //if (model == null)
                //{
                //    Assessments.CreatedDate = DateTime.Now;
                //    Assessments.CreatedBy = "System";
                //    Assessments.UpdatedDate = DateTime.Now;
                //    Assessments.UpdatedBy = "System";
                //    Assessments.InitiatedBy = "System";

                //    db.Assessments.Add(Assessments);
                //    db.SaveChanges();
                //    return true;
                //}
                return false;
            }
        }

        public static Boolean RefreshAssessmentVendors(int AssessmentId, List<AssessmentVendors> newVendors)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var query = @"DELETE FROM [StrategicVendorTools].[dbo].[AssessmentVendors] WHERE AssessmentId = " + AssessmentId + "";
                    db.Database.ExecuteSqlCommand(query);

                    var query2 = "";
                    foreach (var item in newVendors)
                    {
                        query2 += $"INSERT INTO [StrategicVendorTools].[dbo].[AssessmentVendors] (VendorId, AssessmentId, TransactionAmount, TransactionCategory, IndustryCode, VPRScore, VPREvaluateDate, VPRFile, VPRResult, TotPerformScore, TotPerformResult, RCASafety, RCAScore, RCAOLI, RCAOLIDesc, RCAOLIScore, RCASL, RCASLScore, RCAIC, RCAICScore, RCABU, RCABUDesc, RCABUScore, TotalScore, RiskAssessment, CreatedBy, CreatedDate, UpdatedBy, UpdatedDate, ReplaceNote, VendorIdBefore, ReplaceDate, ReplaceBy, IsActive, PSVIdBefore) " +
                               "VALUES (" +
                               $"'{item.VendorId}', " +
                               $"{AssessmentId}, " +
                               $"{item.TransactionAmount}, " +
                               $"'{item.TransactionCategory}', " +
                               $"'{item.IndustryCode}', " +
                               $"{(item.VPRScore.HasValue ? $"'{item.VPRScore}'" : "NULL")}, " +
                               $"{(item.VPREvaluateDate.HasValue ? $"'{item.VPREvaluateDate.Value.ToString("yyyy-MM-dd")}'" : "NULL")}, " + // Handling possible null date
                               $"'{item.VPRFile}', " +
                               $"'{item.VPRResult}', " +
                               $"{(item.TotPerformScore.HasValue ? $"'{item.TotPerformScore}'" : "NULL")}, " +
                               $"'{item.TotPerformResult}', " +
                               $"'{item.RCASafety}', " +
                               $"{item.RCAScore ?? null}, " +
                               $"'{item.RCAOLI ?? null}', " +
                               $"'{item.RCAOLIDesc}', " +
                               $"{item.RCAOLIScore ?? null}, " +
                               $"'{item.RCASL}', " +
                               $"{item.RCASLScore ?? null}, " +
                               $"'{item.RCAIC ?? null}', " +
                               $"{item.RCAICScore ?? null}, " +
                               $"'{item.RCABU}', " +
                               $"'{item.RCABUDesc}', " +
                               $"{item.RCABUScore ?? null}, " +
                               $"{item.TotalScore ?? null}, " +
                               $"'{item.RiskAssessment}', " +
                               $"'{item.CreatedBy}', " +
                               $"'{item.CreatedDate?.ToString("yyyy-MM-dd")}', " +
                               $"'{item.UpdatedBy}', " +
                               $"{(item.UpdatedDate.HasValue ? $"'{item.UpdatedDate.Value.ToString("yyyy-MM-dd")}'" : "NULL")}, " + // Handling possible null date
                               $"'{item.ReplaceNote}', " +
                               $"'{item.VendorIdBefore}', " +
                               $"{(item.ReplaceDate.HasValue ? $"'{item.ReplaceDate.Value.ToString("yyyy-MM-dd")}'" : "NULL")}, " + // Handling possible null date
                               $"'{item.ReplaceBy}', " +
                               $"{item.IsActive}, " + 
                               $"'{item.PSVIdBefore}');";
                    }

                    db.Database.ExecuteSqlCommand(query2);

                    return true;
                }
                catch (Exception e)
                {
                    return false;
                }
            }
        }

        public static Boolean UpdateAssessmentVendors(List<AssessmentVendors> updatedVendors)
        {
            using (var db = new Data.SVTContext())
            {
                db.AssessmentVendors.AddRange(updatedVendors);
                db.SaveChanges();

                return true;
            }
        }

        public static Boolean DeleteVendor(long Id)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    string query = "UPDATE StrategicVendorTools.dbo.AssessmentVendors SET IsActive = 0 WHERE Id = @Id;";
                    db.Database.ExecuteSqlCommand(query, new SqlParameter("Id", Id));

                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        public static Boolean RestoreVendor(long Id)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    string query = "UPDATE StrategicVendorTools.dbo.AssessmentVendors SET IsActive = 1 WHERE Id = @Id;";
                    db.Database.ExecuteSqlCommand(query, new SqlParameter("Id", Id));

                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        public static Boolean ReverseTransfer(long Id, long IdBefore, long PSVIdBefore)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {

                    string query = "DELETE FROM StrategicVendorTools.dbo.AssessmentVendors WHERE Id = @Id; " +
                        "UPDATE StrategicVendorTools.dbo.AssessmentVendors SET IsActive = 1 WHERE Id = @IdBefore; " +
                        "UPDATE StrategicVendorTools.dbo.AssessmentVendors SET IsActive = 1 WHERE Id = @PSVIdBefore;";
                    db.Database.ExecuteSqlCommand(query, 
                        new SqlParameter("Id", Id), 
                        new SqlParameter("IdBefore", IdBefore),
                        new SqlParameter("PSVIdBefore", PSVIdBefore)
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        public static Boolean ExecuteQuery(string query)
        {
            try
            {
                using (var db = new Data.SVTContext())
                {
                    db.Database.ExecuteSqlCommand(query);
                }

                return true;
            }
            catch (Exception ex) {
                return false;
                throw new Exception(ex.Message);
            }
        }

        public static Boolean RemoveStrategicVendor(long AssessmentId)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    string query = "UPDATE [StrategicVendorTools].[dbo].[AssessmentVendors] SET IsActive = 0 WHERE AssessmentId = @AssessmentId; UPDATE [StrategicVendorTools].[dbo].[Assessments] SET IsActive = 0 WHERE Id = @AssessmentId;";
                    db.Database.ExecuteSqlCommand(query, new SqlParameter("AssessmentId", AssessmentId));

                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }
    }
}
