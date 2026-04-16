using App.Data.Caching;
using App.Data.Domain.POST;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.POST {
    public static class EmailBop {
        public const string CacheName = "App.POST.PO";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();

        public static string SendEmailCreationMilestone(Data.Domain.POST.TrPoMilestone[] items) {
            using (var dbx = new Data.POSTContext())
            using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                db.DbContext.Database.CommandTimeout = 600;
                var table = "\t<style>\r\ntable, th, td {\r\n  border: 1px solid black;\r\n  border-collapse: collapse;\r\n}\r\nth, td {\r\n  padding: 5px;\r\n}\r\n\r\n\r\n</style>\r\n\t\t\t" +
                "<table style=\"border-collapse: collapse;width: 60%;color:black;font-size:12px;font-family: Arial, Verdana, sans-serif;\">'"
                                + "<tr><th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">No</th>" +
                                "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">PO Number</th>" +
                                "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Milestone Payment</th>" +
                                "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Currency</th>" +
                                "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Amount</th>" +
                                "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Percentage</th>" +
                                "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Payment Plan</th>" +
                                "</tr>";

                var no = 1;
                var poNum = "";
                foreach (var item in items) {
                    var milestone = dbx.MtMilestone.FirstOrDefault(x => x.Id == item.MilestoneId).Name ?? "";

                    table += $"<tr>" +
                                $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{no}</td>" +
                                $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.PO_Number}</td>" +
                                $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{milestone}</td>" +
                                $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.Currency}</td>" +
                                $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.Amount.ToString("N0")}</td>" +
                                $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.Percentage}%</td>" +
                                $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.DueDate.ToString("dd MM yyyy")}</td>" +
                             $"</tr>";

                    poNum = item.PO_Number;
                    no++;
                }

                table += "</table>";

                try {

                    db.DbContext.Database.CommandTimeout = 600;
                    List<SqlParameter> parameterList = new List<SqlParameter>();

                    parameterList.Add(new SqlParameter("@To", "rina.astriana@trakindo.co.id"));
                    parameterList.Add(new SqlParameter("@Cc", DBNull.Value));
                    parameterList.Add(new SqlParameter("@PO_Number", poNum));
                    parameterList.Add(new SqlParameter("@Table", table));
                    parameterList.Add(new SqlParameter("@Type", "MILESTONE_CREATION"));
                    parameterList.Add(new SqlParameter("@Progress", DBNull.Value));

                    SqlParameter[] parameters = parameterList.ToArray();

                    var data = db.DbContext.Database.SqlQuery<BopMonthlyReport>(
                                    @"exec [dbo].[sp_sendEmailBop] 
                            @To,
                            @Cc,
                            @PO_Number,
                            @Table,
                            @Type,
                            @Progress",
                                    parameters
                                ).ToList();

                    return "Sukses";

                }
                catch (Exception ex) {
                    return "Error: " + ex.Message;
                }
            }
        }

        private class MilestoneActualPlan {
            public long Id { get; set; }
            public int MilestoneId { get; set; }
            public int IdRequest { get; set; }
            public decimal Amount { get; set; }
            public string Currency { get; set; }
            public decimal Percentage { get; set; }
            public string PoNumber { get; set; }
            public string Name { get; set; }
            public DateTime DueDate { get; set; }
            public DateTime? ActualDate { get; set; }
            public decimal? ActualAmount { get; set; }
        }

        public static string SendEmailDifferentialAmount(string poNum, int milestoneId) {
            try {
                using (var dbx = new Data.POSTContext())
                using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                    db.DbContext.Database.CommandTimeout = 600;
                    var table = "\t<style>\r\ntable, th, td {\r\n  border: 1px solid black;\r\n  border-collapse: collapse;\r\n}\r\nth, td {\r\n  padding: 5px;\r\n}\r\n\r\n\r\n</style>\r\n\t\t\t" +
                    "<table style=\"border-collapse: collapse;width: 60%;color:black;font-size:12px;font-family: Arial, Verdana, sans-serif;\">'"
                                    + "<tr><th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Po No</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Milestone Payment</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Due Date</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Actual Date</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Plan Amount</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Actual Amount</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Diff Amount</th>" +
                                    "</tr>";

                    List<SqlParameter> parameterListData = new List<SqlParameter>();

                    parameterListData.Add(new SqlParameter("@PoNumber", poNum));

                    SqlParameter[] parameters = parameterListData.ToArray();

                    var data = db.DbContext.Database.SqlQuery<MilestoneActualPlan>(
                                    @"exec [dbo].[SP_MilestoneActualPlan] 
                            @PoNumber
                            ",
                                    parameters
                                ).Where(x => x.Id == milestoneId).ToList();

                    foreach (var item in data) {
                        var milestone = dbx.MtMilestone.FirstOrDefault(x => x.Id == item.MilestoneId).Name ?? "";
                        var actualDate = item.ActualDate.HasValue ? item.ActualDate.Value.ToString("dd MM yyyy") : "";
                        var actualAmount = item.ActualAmount.HasValue ? item.ActualAmount.Value.ToString("N0") : "0";
                        var diffAmount = item.ActualAmount - item.Amount;
                        var diffAmountFormat = diffAmount.HasValue ? diffAmount.Value.ToString("N0") : "";

                        table += $"<tr>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.PoNumber}</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{milestone}</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.DueDate.ToString("dd MM yyyy")}</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{actualDate}</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.Amount}</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{actualAmount}</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{diffAmountFormat}</td>" +
                                 $"</tr>";

                    }

                    table += "</table>";

                    var obj = data.FirstOrDefault(x => x.Id == milestoneId);

                    if ((obj.Amount - obj.ActualAmount) != 0) {
                        List<SqlParameter> parameterList = new List<SqlParameter>();

                        parameterList.Add(new SqlParameter("@To", "rina.astriana@trakindo.co.id"));
                        parameterList.Add(new SqlParameter("@Cc", DBNull.Value));
                        parameterList.Add(new SqlParameter("@PO_Number", poNum));
                        parameterList.Add(new SqlParameter("@Table", table));
                        parameterList.Add(new SqlParameter("@Type", "DIFFERENTIAL_AMOUNT"));
                        parameterList.Add(new SqlParameter("@Progress", DBNull.Value));

                        SqlParameter[] parametersEmail = parameterList.ToArray();

                        var email = db.DbContext.Database.SqlQuery<BopMonthlyReport>(
                                        @"exec [dbo].[sp_sendEmailBop] 
                                @To,
                                @Cc,
                                @PO_Number,
                                @Table,
                                @Type,
                                @Progress",
                                        parametersEmail
                                    ).ToList();
                    }

                    return "Sukses";

                }
            }
            catch (Exception ex) {
                return "Error: " + ex.Message;
            }
        }

        public static string SendEmailMilestoneProgress(int id, int milestoneId) {
            try {
                using (var dbx = new Data.POSTContext())
                using (var db = new Data.RepositoryFactory(new Data.POSTContext())) {
                    db.DbContext.Database.CommandTimeout = 600;

                    var dataTrReq = dbx.TrRequestAttachment.Where(a => a.ID == id).FirstOrDefault();
                    var pomilestone = dbx.TrPoMilestone.FirstOrDefault(m => m.IdRequest == dataTrReq.RequestID && m.Id == milestoneId);

                    var table = "\t<style>\r\ntable, th, td {\r\n  border: 1px solid black;\r\n  border-collapse: collapse;\r\n}\r\nth, td {\r\n  padding: 5px;\r\n}\r\n\r\n\r\n</style>\r\n\t\t\t" +
                    "<table style=\"border-collapse: collapse;width: 60%;color:black;font-size:12px;font-family: Arial, Verdana, sans-serif;\">'"
                                    + "<tr><th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">No</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">PO Number</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Milestone Payment</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Currency</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Amount</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Percentage</th>" +
                                    "<th style=\"height: 20px;background-color:#f2f2f2;border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;text-align: left;\">Due Date Plan</th>" +
                                    "</tr>";

                    List<SqlParameter> parameterListData = new List<SqlParameter>();

                    parameterListData.Add(new SqlParameter("@PoNumber", pomilestone.PO_Number));

                    SqlParameter[] parameters = parameterListData.ToArray();

                    var data = db.DbContext.Database.SqlQuery<MilestoneActualPlan>(
                                    @"exec [dbo].[SP_MilestoneActualPlan] 
                                    @PoNumber
                                    ",
                                    parameters
                                ).Where(x => x.ActualDate != null && x.ActualAmount != null).ToList();

                    var no = 1;
                    decimal percentage = 0;
                    foreach (var item in data) {
                        var milestone = dbx.MtMilestone.FirstOrDefault(x => x.Id == item.MilestoneId).Name ?? "";
                        var actualDate = item.ActualDate.ToString() ?? "";

                        table += $"<tr>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{no}</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.PoNumber}</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{milestone}</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.Currency}</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.Amount.ToString("N0")}</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.Percentage}%</td>" +
                                    $"<td style=\"border: 0.5px solid #f2f2f2;white-space:nowrap;padding-left:5px;\">{item.DueDate.ToString("dd MM yyyy")}</td>" +
                                 $"</tr>";

                        no++;
                        percentage += item.Percentage;
                    }

                    table += "</table>";

                    List<SqlParameter> parameterList = new List<SqlParameter>();

                    if (percentage != 100) {
                        parameterList.Add(new SqlParameter("@To", "rina.astriana@trakindo.co.id"));
                    }
                    else {
                        parameterList.Add(new SqlParameter("@To", "rina.astriana@trakindo.co.id;denni.aristiawan@trakindo.co.id"));  
                    }
                    parameterList.Add(new SqlParameter("@Cc", DBNull.Value));
                    parameterList.Add(new SqlParameter("@PO_Number", pomilestone.PO_Number));
                    parameterList.Add(new SqlParameter("@Table", table));
                    if (percentage != 100) {
                        parameterList.Add(new SqlParameter("@Type", "MILESTONE_PROGRESS"));
                    }
                    else {
                        parameterList.Add(new SqlParameter("@Type", "MILESTONE_COMPLETE"));
                    }
                    parameterList.Add(new SqlParameter("@Progress", percentage));

                    SqlParameter[] parametersEmail = parameterList.ToArray();

                    var email = db.DbContext.Database.SqlQuery<BopMonthlyReport>(
                                    @"exec [dbo].[sp_sendEmailBop] 
                                    @To,
                                    @Cc,
                                    @PO_Number,
                                    @Table,
                                    @Type,
                                    @Progress",
                                    parametersEmail
                                ).ToList();

                    return "Sukses";

                }
            }
            catch (Exception ex) {
                return "Error: " + ex.Message;
            }
        }
    }
} 
