using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.Http;
using System.Web.Hosting;
using System.Net.Http.Headers;


namespace PIS.WebAPI.Controllers
{
    [RoutePrefix("api/Centralize")]
    public class SpkController : ApiController
    {
        private const string ConnName = "SPKConnection";
        private const string UserConnName = "spkConnection";

        private static string GetConnString()
        {
            var primary = WebConfigurationManager.ConnectionStrings[UserConnName];
            if (primary != null && !string.IsNullOrWhiteSpace(primary.ConnectionString))
                return primary.ConnectionString;
            var fallback = WebConfigurationManager.ConnectionStrings[ConnName];
            if (fallback == null || string.IsNullOrWhiteSpace(fallback.ConnectionString))
                throw new InvalidOperationException("Connection string tidak ditemukan: spkConnection / SPKConnection.");
            return fallback.ConnectionString;
        }

        private static string GetPisConnString()
        {
            return WebConfigurationManager.ConnectionStrings["pisConnection"]?.ConnectionString;
        }

        private class HtmlTemplate
        {
            public string Html { get; set; }
            public string Css { get; set; }
        }

        public class NewApprovalLogEntry
        {
            public string Role_Name { get; set; }
            public string PIC_User { get; set; }
            public string PIC_Name { get; set; }
            public string PIC_Email { get; set; }
            public string Position { get; set; }
            public string Approval_Status { get; set; }
            public string Comment { get; set; }
            public DateTime? Entry_Date { get; set; }
        }

        public class NewApprovalPayload
        {
            public string ApprovalUrl { get; set; }
            public string docNo { get; set; }
            public NewApprovalLogEntry log { get; set; }
            public string transactionStatus { get; set; }
        }

        private string GetClientIp()
        {
            try
            {
                if (Request == null) return null;

                object ctxObj;
                if (Request.Properties.TryGetValue("MS_HttpContext", out ctxObj))
                {
                    var ctx = ctxObj as System.Web.HttpContextWrapper;
                    if (ctx != null && ctx.Request != null)
                        return ctx.Request.UserHostAddress;
                }

                if (System.Web.HttpContext.Current != null &&
                    System.Web.HttpContext.Current.Request != null)
                {
                    return System.Web.HttpContext.Current.Request.UserHostAddress;
                }

                IEnumerable<string> values;
                if (Request.Headers.TryGetValues("X-Forwarded-For", out values))
                {
                    var first = values.FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(first))
                        return first.Split(',')[0].Trim();
                }
            }
            catch
            {
            }

            return null;
        }


        private static string MapCallbackLogRootForApi()
        {
            var apiRoot = HostingEnvironment.MapPath("~/") ?? AppDomain.CurrentDomain.BaseDirectory;
            var candidates = new List<string>();
            if (!string.IsNullOrEmpty(apiRoot))
            {
                var dir = new DirectoryInfo(apiRoot);
                for (int i = 0; i < 6 && dir != null; i++)
                {
                    candidates.Add(Path.Combine(dir.FullName, "Web", "Log"));
                    dir = dir.Parent;
                }
            }

            var rels = new[]
            {
        Path.Combine(apiRoot ?? "", @"..\Web\Log"),
        Path.Combine(apiRoot ?? "", @"..\..\Web\Log"),
        Path.Combine(apiRoot ?? "", @"..\..\..\Web\Log")
    };

            foreach (var r in rels)
            {
                try { candidates.Add(Path.GetFullPath(r)); } catch { }
            }

            foreach (var c in candidates)
            {
                try
                {
                    if (Directory.Exists(c)) return c;
                }
                catch { }
            }

            var local = HostingEnvironment.MapPath("~/Log") ?? Path.Combine(apiRoot ?? "", "Log");
            try
            {
                if (!Directory.Exists(local)) Directory.CreateDirectory(local);
            }
            catch { }
            return local;
        }

        private void LogCallback(NewApprovalPayload np, bool success, string message, string rawBody)
        {
            try
            {
                var logDir = MapCallbackLogRootForApi();
                if (string.IsNullOrWhiteSpace(logDir)) return;
                if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);

                var fileName = "SPK-centralize-callback-" + DateTime.Now.ToString("yyyyMMdd") + ".json";
                var fullPath = Path.Combine(logDir, fileName);

                var logObject = new
                {
                    TimeUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
                    RemoteAddress = GetClientIp(),
                    Url = Request != null ? Request.RequestUri.ToString() : null,
                    HttpMethod = Request?.Method?.Method,
                    Success = success,
                    Message = message,
                    Payload = np,
                    RawBody = rawBody
                };

                var json = JsonConvert.SerializeObject(logObject);
                System.IO.File.AppendAllText(fullPath, json + Environment.NewLine, Encoding.UTF8);
            }
            catch
            {
            }
        }



        private static string GetScisIdByXupj(string xupj)
        {
            if (string.IsNullOrWhiteSpace(xupj)) return null;
            using (var cn = new SqlConnection(GetConnString()))
            using (var cmd = new SqlCommand(@"
SELECT TOP(1) NULLIF(LTRIM(RTRIM(scis_id)),'')
FROM [dbo].[mt_user] WITH (NOLOCK)
WHERE Employee_xupj = @x
ORDER BY ISNULL(Updated_Date,Created_Date) DESC;", cn))
            {
                cmd.Parameters.Add("@x", SqlDbType.NVarChar, 200).Value = xupj;
                cn.Open();
                var o = cmd.ExecuteScalar();
                var s = o == null || o == DBNull.Value ? null : Convert.ToString(o);
                return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
            }
        }

        private static HtmlTemplate LoadHtmlTemplate(string name)
        {
            try
            {
                using (var cn = new SqlConnection(GetConnString()))
                using (var cmd = new SqlCommand(@"
SELECT TOP(1) Config_Value
FROM [dbo].[mt_config] WITH (NOLOCK)
WHERE Config_Type='PDF_HTML' AND Config_Name=@n AND ISNULL(IsActive,1)=1
ORDER BY ISNULL(Updated_Date,Created_Date) DESC;", cn))
                {
                    cmd.Parameters.Add("@n", SqlDbType.NVarChar, 150).Value = name;
                    cn.Open();
                    var o = cmd.ExecuteScalar();
                    var json = o == null || o == DBNull.Value ? null : Convert.ToString(o);
                    if (string.IsNullOrWhiteSpace(json)) return null;
                    return JsonConvert.DeserializeObject<HtmlTemplate>(json);
                }
            }
            catch
            {
                return null;
            }
        }

        private static string GetFullNameByUserId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return null;
            var cs = GetPisConnString();
            if (string.IsNullOrWhiteSpace(cs)) return null;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP(1) [FullName]
FROM [PartsInformationSystem].[dbo].[UserAccess] WITH (NOLOCK)
WHERE [UserID] = @u
ORDER BY ISNULL([ModifiedDate],[EntryDate]) DESC;", cn))
                {
                    cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = userId;
                    cn.Open();
                    var o = cmd.ExecuteScalar();
                    var name = o == null || o == DBNull.Value ? null : Convert.ToString(o);
                    return string.IsNullOrWhiteSpace(name) ? null : name;
                }
            }
            catch
            {
                return null;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("ListApprovalSourcingLead")]
        public IHttpActionResult GetRequestsApproval2()
        {
            const string filterStatus = "Approval 2";
            var byId = new Dictionary<long, TrRequestDto>();

            using (var conn = new SqlConnection(GetConnString()))
            using (var cmd = new SqlCommand(@"
SELECT
    r.[ID],
    r.[SPK_Number],
    r.[Project_Name],
    r.[Start_Date],
    r.[End_Date],
    r.[Type_Product],
    r.[Created_Date],
    r.[Created_By],
    r.[Updated_Date],
    r.[Updated_By],
    r.[Attachment],
    r.[Status],
    r.[PIC],
    r.[Trading],
    r.[Customer_Name],
    r.[Remarks],
    d.[ID]                    AS DetailID,
    d.[ID_SPK],
    d.[Vendor],
    d.[Category],
    d.[Serial_Number],
    d.[Email_Vendor],
    d.[Number_PR],
    d.[Type_Unit],
    d.[Qty],
    d.[Attachment]            AS DetailAttachment,
    d.[Notes],
    d.[Created_Date]          AS DetailCreated_Date,
    d.[Created_By]            AS DetailCreated_By,
    d.[Updated_Date]          AS DetailUpdated_Date,
    d.[Updated_By]            AS DetailUpdated_By,
    d.[Model],
    d.[UOM],
    d.[Request_Type]
FROM [dbo].[tr_request] r WITH (NOLOCK)
LEFT JOIN [dbo].[tr_request_detail] d WITH (NOLOCK)
       ON r.[ID] = d.[ID_SPK]
WHERE r.[Status] = @status
ORDER BY r.[ID], d.[ID];", conn))
            {
                cmd.Parameters.Add("@status", SqlDbType.NVarChar, 50).Value = filterStatus;

                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var id = Get<long>(rd, "ID");

                        TrRequestDto req;
                        if (!byId.TryGetValue(id, out req))
                        {
                            var tradingVal = GetString(rd, "Trading");
                            var originalStatus = GetString(rd, "Status");
                            req = new TrRequestDto
                            {
                                ID = id,
                                SPK_Number = GetString(rd, "SPK_Number"),
                                Project_Name = GetString(rd, "Project_Name"),
                                Start_Date = GetNullable<DateTime>(rd, "Start_Date"),
                                End_Date = GetNullable<DateTime>(rd, "End_Date"),
                                Type_Product = GetString(rd, "Type_Product"),
                                Created_Date = GetNullable<DateTime>(rd, "Created_Date"),
                                Created_By = GetString(rd, "Created_By"),
                                Updated_Date = GetNullable<DateTime>(rd, "Updated_Date"),
                                Updated_By = GetString(rd, "Updated_By"),
                                Attachment = GetString(rd, "Attachment"),
                                Status = DisplayStatusFromTrading(tradingVal, originalStatus),
                                PIC = GetString(rd, "PIC"),
                                Trading = tradingVal,
                                Customer_Name = GetString(rd, "Customer_Name"),
                                Remarks = GetString(rd, "Remarks"),
                                Details = new List<TrRequestDetailDto>()
                            };
                            byId.Add(id, req);
                        }

                        var detailIdObj = rd["DetailID"];
                        if (detailIdObj != DBNull.Value)
                        {
                            var detail = new TrRequestDetailDto
                            {
                                ID = ConvertTo<long>(detailIdObj),
                                ID_SPK = Get<long>(rd, "ID_SPK"),
                                Vendor = GetString(rd, "Vendor"),
                                Category = GetString(rd, "Category"),
                                Serial_Number = GetString(rd, "Serial_Number"),
                                Email_Vendor = GetString(rd, "Email_Vendor"),
                                Number_PR = GetString(rd, "Number_PR"),
                                Type_Unit = GetString(rd, "Type_Unit"),
                                Qty = GetNullable<decimal>(rd, "Qty"),
                                Attachment = GetString(rd, "DetailAttachment"),
                                Notes = GetString(rd, "Notes"),
                                Created_Date = GetNullable<DateTime>(rd, "DetailCreated_Date"),
                                Created_By = GetString(rd, "DetailCreated_By"),
                                Updated_Date = GetNullable<DateTime>(rd, "DetailUpdated_Date"),
                                Updated_By = GetString(rd, "DetailUpdated_By"),
                                Model = GetString(rd, "Model"),
                                UOM = GetString(rd, "UOM"),
                                Request_Type = GetString(rd, "Request_Type")
                            };
                            byId[id].Details.Add(detail);
                        }
                    }
                }
            }

            var data = byId.Values.ToList();
            return JsonIso(new { success = true, count = data.Count, data }, HttpStatusCode.OK);
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("ListApprovalSourcingLead/Action")]
        public async Task<IHttpActionResult> ProcessAction([FromBody] NewApprovalPayload np)
        {
            string approverFullNameHint = null;
            string approverPositionHint = null;

            string rawBody = null;
            if (Request != null && Request.Content != null)
                rawBody = await Request.Content.ReadAsStringAsync();

            if (np == null || string.IsNullOrWhiteSpace(np.docNo) || np.log == null)
            {
                if (!string.IsNullOrWhiteSpace(rawBody))
                {
                    try { np = JsonConvert.DeserializeObject<NewApprovalPayload>(rawBody); } catch { }
                }
            }

            if (np == null || string.IsNullOrWhiteSpace(np.docNo) || np.log == null || string.IsNullOrWhiteSpace(np.log.PIC_User) || string.IsNullOrWhiteSpace(np.log.Approval_Status))
            {
                var msg = "docNo, PIC_User, Approval_Status wajib diisi.";
                LogCallback(np, false, msg, rawBody);
                return JsonIso(new { success = false, message = msg }, HttpStatusCode.BadRequest);
            }

            var entry = np.log;
            var actionKind = NormalizeAction(entry.Approval_Status);
            if (actionKind == null)
            {
                var msg = "Approval_Status tidak dikenali. Gunakan 'approve', 'reject', atau 'revise'. Yang anda kirim adalah "+ entry.Approval_Status;
                LogCallback(np, false, msg, rawBody);
                return JsonIso(new { success = false, message = msg }, HttpStatusCode.BadRequest);
            }

            var spkNumber = np.docNo.Trim();
            var usernamePIC = (entry.PIC_User ?? "").Trim();

            var username = GetScisIdByXupj(usernamePIC);

            var remarks = entry.Comment != null ? entry.Comment.Trim() : null;
            approverFullNameHint = string.IsNullOrWhiteSpace(entry.PIC_Name) ? null : entry.PIC_Name;
            approverPositionHint = string.IsNullOrWhiteSpace(entry.Position) ? null : entry.Position;

            long idSpk = 0;
            string currentStatus = null;
            string tradingVal = null;
            string projectName = null;

            using (var conn = new SqlConnection(GetConnString()))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmdSel = new SqlCommand(@"
SELECT TOP 1 [ID], [Status], [Trading], [Project_Name]
FROM [dbo].[tr_request] WITH (UPDLOCK, ROWLOCK)
WHERE [SPK_Number] = @spk;", conn, tran))
                        {
                            cmdSel.Parameters.Add("@spk", SqlDbType.NVarChar, 100).Value = spkNumber;
                            using (var rd = cmdSel.ExecuteReader())
                            {
                                if (!rd.Read())
                                {
                                    var msg = "SPK_Number tidak ditemukan.";
                                    LogCallback(np, false, msg, rawBody);
                                    return JsonIso(new { success = false, message = msg }, HttpStatusCode.NotFound);
                                }

                                idSpk = ConvertTo<long>(rd["ID"]);
                                currentStatus = rd["Status"] == DBNull.Value ? null : rd["Status"].ToString();
                                tradingVal = rd["Trading"] == DBNull.Value ? null : rd["Trading"].ToString();
                                projectName = rd["Project_Name"] == DBNull.Value ? null : rd["Project_Name"].ToString();
                            }
                        }

                        if (!string.Equals(actionKind, "revise", StringComparison.OrdinalIgnoreCase))
                        {
                            if (!string.Equals(currentStatus, "Approval 2", StringComparison.OrdinalIgnoreCase))
                            {
                                var msg = "Status saat ini '" + (currentStatus ?? "-") + "' bukan 'Approval 2'.";
                                LogCallback(np, false, msg, rawBody);
                                return JsonIso(new { success = false, message = msg }, HttpStatusCode.Conflict);
                            }
                        }

                        string newStatus = actionKind == "approve" ? "Completed" : actionKind == "reject" ? "Rejected" : "Approval 1";

                        using (var cmdUpd = new SqlCommand(@"
UPDATE [dbo].[tr_request]
   SET [Status] = @newStatus,
       [Updated_Date] = SYSUTCDATETIME(),
       [Updated_By] = @user,
       By_Lead = @user,
       Remarks_Lead = @rem
 WHERE [ID] = @id AND [Status] = @oldStatus;", conn, tran))
                        {
                            cmdUpd.Parameters.Add("@newStatus", SqlDbType.NVarChar, 50).Value = newStatus;
                            cmdUpd.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = username;
                            cmdUpd.Parameters.Add("@id", SqlDbType.BigInt).Value = idSpk;
                            cmdUpd.Parameters.Add("@oldStatus", SqlDbType.NVarChar, 50).Value = actionKind == "revise" ? (currentStatus ?? "") : "Approval 2";
                            cmdUpd.Parameters.Add("@rem", SqlDbType.NVarChar, -1).Value = (object)remarks ?? DBNull.Value;
                            var rows = cmdUpd.ExecuteNonQuery();
                            if (rows != 1)
                            {
                                var msg = "Gagal update status.";
                                LogCallback(np, false, msg, rawBody);
                                return JsonIso(new { success = false, message = msg }, HttpStatusCode.Conflict);
                            }
                        }

                        using (var cmdIns = new SqlCommand(@"
INSERT INTO [dbo].[tr_approver]
    ([ID_SPK],[Username],[Full_Name],[Position],[Branch],[Approver_Level],[Status],[Remarks],
     [Created_Date],[Created_By],[Updated_Date],[Updated_By])
VALUES
    (@id,@u,NULL,NULL,NULL,@lvl,@astatus,@rem,SYSUTCDATETIME(),@u,NULL,NULL);", conn, tran))
                        {
                            cmdIns.Parameters.Add("@id", SqlDbType.BigInt).Value = idSpk;
                            cmdIns.Parameters.Add("@u", SqlDbType.NVarChar, 100).Value = username;
                            cmdIns.Parameters.Add("@lvl", SqlDbType.Int).Value = 3;
                            cmdIns.Parameters.Add("@astatus", SqlDbType.NVarChar, 50).Value = actionKind;
                            cmdIns.Parameters.Add("@rem", SqlDbType.NVarChar, -1).Value = (object)remarks ?? DBNull.Value;
                            cmdIns.ExecuteNonQuery();
                        }

                        var approverFullName = !string.IsNullOrWhiteSpace(approverFullNameHint) ? approverFullNameHint : (GetFullNameByUserId(username) ?? username);
                        var approverPosition = approverPositionHint;

                        using (var cmdInsHist = new SqlCommand(@"
INSERT INTO [dbo].[tr_approval_history]
    ([SPK_Number],[Project_Name],[Approver_Full_Name],[Approver_Position],[Approval_Status],[Approval_Date],[Remaks],[Created_Date],[Created_By],[Updated_Date],[Updated_By])
VALUES
    (@spk,@proj,@afull,@apos,@astatus,SYSUTCDATETIME(),@rem,SYSUTCDATETIME(),@u,NULL,NULL);", conn, tran))
                        {
                            cmdInsHist.Parameters.Add("@spk", SqlDbType.NVarChar, 100).Value = spkNumber;
                            cmdInsHist.Parameters.Add("@proj", SqlDbType.NVarChar, 500).Value = (object)projectName ?? DBNull.Value;
                            cmdInsHist.Parameters.Add("@afull", SqlDbType.NVarChar, 200).Value = (object)approverFullName ?? DBNull.Value;
                            cmdInsHist.Parameters.Add("@apos", SqlDbType.NVarChar, 200).Value = (object)approverPosition ?? DBNull.Value;
                            cmdInsHist.Parameters.Add("@astatus", SqlDbType.NVarChar, 50).Value = actionKind;
                            cmdInsHist.Parameters.Add("@rem", SqlDbType.NVarChar, -1).Value = (object)remarks ?? DBNull.Value;
                            cmdInsHist.Parameters.Add("@u", SqlDbType.NVarChar, 100).Value = username;
                            cmdInsHist.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch (Exception ex)
                    {
                        try { tran.Rollback(); } catch { }
                        var msgErr = "Terjadi kesalahan saat memproses.";
                        LogCallback(np, false, msgErr, rawBody);
                        return JsonIso(new { success = false, message = msgErr, detail = ex.Message }, HttpStatusCode.InternalServerError);
                    }
                }
            }

            TrRequestDto hdr;
            List<TrRequestDetailDto> allDetails;
            using (var conn = new SqlConnection(GetConnString()))
            using (var cmd = new SqlCommand(@"
SELECT TOP 1 r.*
FROM [dbo].[tr_request] r WITH (NOLOCK)
WHERE r.[ID] = @id;
SELECT d.*
FROM [dbo].[tr_request_detail] d WITH (NOLOCK)
WHERE d.[ID_SPK] = @id
ORDER BY d.[ID];", conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.BigInt).Value = idSpk;
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read())
                    {
                        var msgWarn = "Diproses, tapi gagal membaca data untuk email.";
                        LogCallback(np, true, msgWarn, rawBody);
                        return JsonIso(new { success = true, warning = msgWarn }, HttpStatusCode.OK);
                    }

                    hdr = new TrRequestDto
                    {
                        ID = ConvertTo<long>(rd["ID"]),
                        SPK_Number = Convert.ToString(rd["SPK_Number"]),
                        Project_Name = Convert.ToString(rd["Project_Name"]),
                        Start_Date = rd["Start_Date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["Start_Date"]),
                        End_Date = rd["End_Date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["End_Date"]),
                        Type_Product = Convert.ToString(rd["Type_Product"]),
                        Created_Date = rd["Created_Date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["Created_Date"]),
                        Created_By = Convert.ToString(rd["Created_By"]),
                        Updated_Date = rd["Updated_Date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["Updated_Date"]),
                        Updated_By = Convert.ToString(rd["Updated_By"]),
                        Attachment = Convert.ToString(rd["Attachment"]),
                        Status = Convert.ToString(rd["Status"]),
                        PIC = Convert.ToString(rd["PIC"]),
                        Trading = Convert.ToString(rd["Trading"]),
                        Customer_Name = Convert.ToString(rd["Customer_Name"]),
                        Remarks = Convert.ToString(rd["Remarks"]),
                        Division = Convert.ToString(rd["Division"]),
                        Details = new List<TrRequestDetailDto>()
                    };

                    allDetails = new List<TrRequestDetailDto>();
                    if (rd.NextResult())
                    {
                        while (rd.Read())
                        {
                            allDetails.Add(new TrRequestDetailDto
                            {
                                ID = ConvertTo<long>(rd["ID"]),
                                ID_SPK = ConvertTo<long>(rd["ID_SPK"]),
                                Vendor = Convert.ToString(rd["Vendor"]),
                                Category = Convert.ToString(rd["Category"]),
                                Serial_Number = Convert.ToString(rd["Serial_Number"]),
                                Email_Vendor = Convert.ToString(rd["Email_Vendor"]),
                                Number_PR = Convert.ToString(rd["Number_PR"]),
                                Type_Unit = Convert.ToString(rd["Type_Unit"]),
                                Qty = rd["Qty"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(rd["Qty"]),
                                Attachment = Convert.ToString(rd["Attachment"]),
                                Notes = Convert.ToString(rd["Notes"]),
                                Created_Date = rd["Created_Date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["Created_Date"]),
                                Created_By = Convert.ToString(rd["Created_By"]),
                                Updated_Date = rd["Updated_Date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["Updated_Date"]),
                                Updated_By = Convert.ToString(rd["Updated_By"]),
                                Model = Convert.ToString(rd["Model"]),
                                UOM = Convert.ToString(rd["UOM"]),
                                Request_Type = Convert.ToString(rd["Request_Type"])
                            });
                        }
                    }
                }
            }

            var emailResult = SendEmailsAfterAction(hdr, allDetails, remarks, actionKind);

            string msgFinal = actionKind == "approve"
                ? "Approved & email diproses."
                : actionKind == "reject"
                    ? "Rejected & email diproses."
                    : "Revised, status dikembalikan ke Approval 1.";

            LogCallback(np, true, msgFinal, rawBody);

            return JsonIso(new
            {
                success = true,
                message = msgFinal,
                emailResult
            }, HttpStatusCode.OK);
        }


        private string NormalizeAction(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return null;
            var s = status.Trim().ToLowerInvariant();
            if (s == "approve" || s == "approved" || s == "completed" || s == "approval3") return "approve";
            if (s == "reject" || s == "rejected" || s == "tolak") return "reject";
            if (s == "revise" || s == "revised" || s == "revisi") return "revise";
            return null;
        }

        private object SendEmailsAfterAction(TrRequestDto hdr, List<TrRequestDetailDto> allDetails, string remarks, string actionKind)
        {
            if (actionKind == "revise") return new { action = "revise" };

            var picName = GetEmployeeNameByScisId(hdr != null ? hdr.PIC : null);
            var baseMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "SPK_Number",    hdr != null && hdr.SPK_Number != null ? hdr.SPK_Number : "" },
        { "Project_Name",  hdr != null && hdr.Project_Name != null ? hdr.Project_Name : "" },
        { "Status",        hdr != null && hdr.Status != null ? hdr.Status : "" },
        { "ApprovalLevel", "3" },
        { "Trading",       hdr != null && hdr.Trading != null ? hdr.Trading : "" },
        { "Customer_Name", hdr != null && hdr.Customer_Name != null ? hdr.Customer_Name : "" },
        { "PIC",           !string.IsNullOrWhiteSpace(picName) ? picName : (hdr != null && hdr.PIC != null ? hdr.PIC : "") },
        { "Remarks",       remarks ?? (hdr != null ? (hdr.Remarks ?? "") : "") },
        { "Now",           DateTime.Now.ToString("dd-MMM-yyyy HH:mm") }
    };

            if (actionKind == "approve")
            {
                var internalRecipients = LoadInternalRecipients();
                bool internalOk = false;
                string internalError = null;

                if (internalRecipients.Any())
                {
                    string subjTmplInt, bodyTmplInt;

                    if (TryLoadTemplate("approve-internal", out subjTmplInt, out bodyTmplInt))
                    {
                        var subjectInt = Render(subjTmplInt ?? "", baseMap);
                        var bodyInt = Render(bodyTmplInt ?? "", baseMap);

                        try
                        {
                            var pdfInternal = GenerateFormPdfBytes(hdr, allDetails, true);
                            var fileName = $"SPK_{SafeFileName(hdr != null ? hdr.SPK_Number : null)}_Internal_{DateTime.Now:yyyyMMddHHmm}.pdf";

                            internalOk = SendMail(
                                internalRecipients,
                                subjectInt,
                                bodyInt,
                                fileName,
                                pdfInternal,
                                out internalError
                            );
                        }
                        catch (Exception ex)
                        {
                            internalOk = false;
                            internalError = ex.Message;
                        }
                    }
                    else
                    {
                        internalError = "Template 'approve-internal' tidak ditemukan.";
                    }
                }

                var byVendor = allDetails
                    .Where(d => !string.IsNullOrWhiteSpace(d.Vendor))
                    .GroupBy(d => (d.Vendor ?? "").Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToList();

                int vendorGroupSent = 0, vendorGroupFailed = 0;
                var vendorResults = new List<object>();

                string subjTmplV = null, bodyTmplV = null;
                bool hasVendorTemplate = TryLoadTemplate("approve-vendor", out subjTmplV, out bodyTmplV);

                foreach (var g in byVendor)
                {
                    var vendorName = g.Key;
                    var vendorRows = g.ToList();
                    var vendorEmails = vendorRows
                        .SelectMany(d => SplitEmails(d.Email_Vendor))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    if (!hasVendorTemplate)
                    {
                        vendorGroupFailed++;
                        vendorResults.Add(new { vendor = vendorName, ok = false, error = "Template 'approve-vendor' tidak ditemukan." });
                        continue;
                    }

                    if (!vendorEmails.Any())
                    {
                        vendorGroupFailed++;
                        vendorResults.Add(new { vendor = vendorName, ok = false, error = "Tidak ada email vendor." });
                        continue;
                    }

                    var vm = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var kv in baseMap) vm[kv.Key] = kv.Value;
                    vm["VendorName"] = vendorName;
                    vm["VendorEmail"] = string.Join("; ", vendorEmails);

                    var subj = Render(subjTmplV ?? "", vm);
                    var body = Render(bodyTmplV ?? "", vm);

                    try
                    {
                        var attachmentsVendor = new List<Tuple<string, byte[]>>();
                        var pdfVendor = GenerateFormPdfBytes(hdr, vendorRows, false);
                        var genName = $"SPK_{SafeFileName(hdr != null ? hdr.SPK_Number : null)}_{SafeFileName(vendorName)}_{DateTime.Now:yyyyMMddHHmm}.pdf";
                        attachmentsVendor.Add(Tuple.Create(genName, pdfVendor));

                        string err;
                        var ok = SendMail(
                            vendorEmails,
                            subj,
                            body,
                            attachmentsVendor,
                            out err
                        );

                        if (ok)
                        {
                            vendorGroupSent++;
                            vendorResults.Add(new { vendor = vendorName, ok = true, emails = vendorEmails, attachCount = attachmentsVendor.Count });
                        }
                        else
                        {
                            vendorGroupFailed++;
                            vendorResults.Add(new { vendor = vendorName, ok = false, emails = vendorEmails, error = err });
                        }
                    }
                    catch (Exception ex)
                    {
                        vendorGroupFailed++;
                        vendorResults.Add(new { vendor = vendorName, ok = false, emails = vendorEmails, error = ex.Message });
                    }
                }

                string picEmail = null, picError = null;
                bool picOk = false;
                try
                {
                    picEmail = GetPicEmailByScisId(hdr != null ? hdr.PIC : null);
                    if (!string.IsNullOrWhiteSpace(picEmail))
                    {
                        string subjPic, bodyPicTmpl;
                        if (TryLoadTemplate("approve-pic", out subjPic, out bodyPicTmpl))
                        {
                            var subjectPic = Render(subjPic ?? "", baseMap);
                            var bodyPicRendered = Render(bodyPicTmpl ?? "", baseMap);
                            string err;
                            picOk = SendMail(new[] { picEmail }, subjectPic, bodyPicRendered, null, null, out err);
                            if (!picOk) picError = err;
                        }
                        else
                        {
                            picError = "Template 'approve-pic' tidak ditemukan.";
                        }
                    }
                    else
                    {
                        picError = "Email PIC tidak ditemukan.";
                    }
                }
                catch (Exception ex)
                {
                    picOk = false;
                    picError = ex.Message;
                }

                var ppscRecipients = LoadPpscAllorRecipients(hdr != null ? hdr.Division : null);
                bool ppscOk = false;
                string ppscError = null;
                int ppscAttachmentCount = 0;

                if (ppscRecipients.Any())
                {
                    try
                    {
                        string subjPpsc, bodyPpscTmpl;
                        if (TryLoadTemplate("approve-ppsc-allor", out subjPpsc, out bodyPpscTmpl))
                        {
                            var subjectPpsc = Render(subjPpsc ?? "", baseMap);
                            var bodyPpscRendered = Render(bodyPpscTmpl ?? "", baseMap);
                            var attachments = FindUploadedAttachmentsForRows(hdr, allDetails);
                            ppscAttachmentCount = attachments.Count;
                            ppscOk = SendMail(ppscRecipients, subjectPpsc, bodyPpscRendered, attachments, out ppscError);
                        }
                        else
                        {
                            ppscError = "Template 'approve-ppsc-allor' tidak ditemukan.";
                            ppscOk = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        ppscOk = false;
                        ppscError = ex.Message;
                    }
                }
                else
                {
                    ppscOk = false;
                    ppscError = "Tidak ada penerima PPSC Allor.";
                }

                return new
                {
                    action = "approve",
                    internalRecipients = internalRecipients,
                    internalOk = internalOk,
                    internalError = internalError,
                    vendorGroupSent = vendorGroupSent,
                    vendorGroupFailed = vendorGroupFailed,
                    vendorResults = vendorResults,
                    picEmail = picEmail,
                    picOk = picOk,
                    picError = picError,
                    ppscRecipients = ppscRecipients,
                    ppscOk = ppscOk,
                    ppscError = ppscError,
                    ppscAttachmentCount = ppscAttachmentCount
                };
            }

            if (actionKind == "reject")
            {
                string requestorEmail = null;
                bool requestorOk = false;
                string requestorError = null;

                try
                {
                    requestorEmail = GetPicEmailByScisId(hdr != null ? hdr.PIC : null);
                    if (!string.IsNullOrWhiteSpace(requestorEmail))
                    {
                        string subjTmpl, bodyTmpl;
                        if (TryLoadTemplate("reject", out subjTmpl, out bodyTmpl))
                        {
                            var subject = Render(subjTmpl ?? "", baseMap);
                            var body = Render(bodyTmpl ?? "", baseMap);
                            var pdfRejected = GenerateFormPdfBytes(hdr, allDetails, true);
                            var fileName = $"SPK_{SafeFileName(hdr != null ? hdr.SPK_Number : null)}_Rejected_Requestor_{DateTime.Now:yyyyMMddHHmm}.pdf";

                            string err;
                            requestorOk = SendMail(new[] { requestorEmail }, subject, body, fileName, pdfRejected, out err);
                            if (!requestorOk) requestorError = err;
                        }
                        else
                        {
                            requestorError = "Template 'reject' tidak ditemukan.";
                        }
                    }
                    else
                    {
                        requestorError = "Email requestor tidak ditemukan.";
                    }
                }
                catch (Exception ex)
                {
                    requestorOk = false;
                    requestorError = ex.Message;
                }

                return new
                {
                    action = "reject",
                    requestorEmail = requestorEmail,
                    requestorOk = requestorOk,
                    requestorError = requestorError
                };
            }

            return new { action = actionKind };
        }


        private const string SMTPAddress = "mail.tmt.co.id";
        private const bool SMTPSSL = false;
        private const bool SMTPAuthAnonymous = false;
        private const int SMTPPort = 25;
        private const int SMTPTimeOut = 1000000;
        private const string SMTPUserName = "noreply@trakindo.co.id";
        private const string SMTPPassword = "trakindo#1909";
        private const string FromEmail = SMTPUserName;
        private const string FromDisplay = "Work Order Request System";

        private bool SendMail(IEnumerable<string> to, string subject, string htmlBody, string attachmentName, byte[] attachmentBytes, out string error)
        {
            error = null;
            try
            {
                var toList = (to ?? Enumerable.Empty<string>())
                    .SelectMany(x => (x ?? "").Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries))
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (!toList.Any()) { error = "No recipients."; return false; }

                var fromAddr = new MailAddress(FromEmail, FromDisplay, Encoding.UTF8);

                using (var msg = new MailMessage())
                {
                    msg.From = fromAddr;
                    msg.Sender = fromAddr;
                    foreach (var t in toList) msg.To.Add(new MailAddress(t));
                    msg.Subject = subject ?? "";
                    msg.Body = htmlBody ?? "";
                    msg.IsBodyHtml = true;
                    msg.BodyEncoding = Encoding.UTF8;
                    msg.SubjectEncoding = Encoding.UTF8;

                    if (attachmentBytes != null && attachmentBytes.Length > 0 && !string.IsNullOrWhiteSpace(attachmentName))
                    {
                        var ms = new MemoryStream(attachmentBytes);
                        var att = new Attachment(ms, SafeFileName(attachmentName), "application/pdf");
                        msg.Attachments.Add(att);
                    }

                    using (var smtp = new SmtpClient(SMTPAddress, SMTPPort))
                    {
                        smtp.EnableSsl = SMTPSSL;
                        smtp.Timeout = SMTPTimeOut;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(SMTPUserName, SMTPPassword);
                        smtp.Send(msg);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private bool SendMail(IEnumerable<string> to, string subject, string htmlBody, IEnumerable<Tuple<string, byte[]>> attachments, out string error)
        {
            error = null;
            try
            {
                var toList = (to ?? Enumerable.Empty<string>())
                    .SelectMany(x => (x ?? "").Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries))
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (!toList.Any()) { error = "No recipients."; return false; }

                var fromAddr = new MailAddress(FromEmail, FromDisplay, Encoding.UTF8);

                using (var msg = new MailMessage())
                {
                    msg.From = fromAddr;
                    msg.Sender = fromAddr;
                    foreach (var t in toList) msg.To.Add(new MailAddress(t));
                    msg.Subject = subject ?? "";
                    msg.Body = htmlBody ?? "";
                    msg.IsBodyHtml = true;
                    msg.BodyEncoding = Encoding.UTF8;
                    msg.SubjectEncoding = Encoding.UTF8;

                    if (attachments != null)
                    {
                        foreach (var a in attachments)
                        {
                            if (a == null) continue;
                            var name = SafeFileName(a.Item1 ?? "file");
                            var bytes = a.Item2;
                            if (bytes == null || bytes.Length == 0) continue;

                            var ms = new MemoryStream(bytes);
                            var contentType = System.Web.MimeMapping.GetMimeMapping(name);
                            var att = new Attachment(ms, name, contentType);
                            msg.Attachments.Add(att);
                        }
                    }

                    using (var smtp = new SmtpClient(SMTPAddress, SMTPPort))
                    {
                        smtp.EnableSsl = SMTPSSL;
                        smtp.Timeout = SMTPTimeOut;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(SMTPUserName, SMTPPassword);
                        smtp.Send(msg);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private List<string> LoadInternalRecipients()
        {
            var list = new List<string>();
            using (var conn = new SqlConnection(GetConnString()))
            using (var cmd = new SqlCommand(@"
            SELECT Url_Value
            FROM [dbo].[mt_url] WITH (NOLOCK)
            WHERE Url_Type = 'SPK'
              AND Url_Name = 'Email_Internal_Approval_To'
              AND ISNULL(Url_Status,1) = 1;", conn))
            {
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var raw = Convert.ToString(rd["Url_Value"]);
                        if (!string.IsNullOrWhiteSpace(raw))
                        {
                            var parts = raw.Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                           .Select(s => s.Trim())
                                           .Where(s => !string.IsNullOrWhiteSpace(s));
                            list.AddRange(parts);
                        }
                    }
                }
            }
            return list.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static string ReplaceTokens(string text, TrRequestDto hdr, TrRequestDetailDto detail)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return Regex.Replace(text, "\\{\\{([^}]+)\\}\\}", m =>
            {
                var token = m.Groups[1].Value;
                var parts = token.Split(new[] { ':' }, 2);
                var name = parts[0];
                var fmt = parts.Length > 1 ? parts[1] : null;
                object val = null;
                if (string.Equals(name, "Now", StringComparison.OrdinalIgnoreCase)) val = DateTime.Now;
                else
                {
                    if (detail != null)
                    {
                        var p = detail.GetType().GetProperty(name);
                        if (p != null) val = p.GetValue(detail, null);
                    }
                    if (val == null && hdr != null)
                    {
                        var p = hdr.GetType().GetProperty(name);
                        if (p != null) val = p.GetValue(hdr, null);
                    }
                }
                if (string.Equals(name, "PIC", StringComparison.OrdinalIgnoreCase))
                {
                    var uid = Convert.ToString(val);
                    var full = GetEmployeeNameByScisId(uid);
                    if (!string.IsNullOrWhiteSpace(full)) val = full;
                }
                if (val == null) return "";
                var formattable = val as IFormattable;
                if (!string.IsNullOrEmpty(fmt) && formattable != null) return formattable.ToString(fmt, null);
                if (string.Equals(name, "Qty", StringComparison.OrdinalIgnoreCase))
                {
                    decimal dv;
                    if (decimal.TryParse(Convert.ToString(val), out dv)) return dv <= 0 ? "1" : Convert.ToString(val);
                }
                return Convert.ToString(val);
            });
        }

        private static string RenderHtml(HtmlTemplate tpl, TrRequestDto hdr, IEnumerable<TrRequestDetailDto> details)
        {
            var html = tpl != null ? tpl.Html ?? "" : "";
            var css = tpl != null ? tpl.Css ?? "" : "";
            html = html.Replace("{{CSS}}", css);
            var loopPattern = new Regex("\\{\\{#DETAILS\\}\\}([\\s\\S]*?)\\{\\{\\/DETAILS\\}\\}", RegexOptions.IgnoreCase);
            html = loopPattern.Replace(html, m =>
            {
                var chunk = m.Groups[1].Value;
                var list = (details ?? Enumerable.Empty<TrRequestDetailDto>()).ToList();
                if (list.Count == 0) return "";
                var sb = new StringBuilder();
                foreach (var d in list)
                {
                    var row = ReplaceTokens(chunk, hdr, d);
                    sb.Append(row);
                }
                return sb.ToString();
            });
            html = ReplaceTokens(html, hdr, null);
            return html;
        }

        private static byte[] GenerateFromHtmlTemplate(TrRequestDto hdr, IEnumerable<TrRequestDetailDto> details, HtmlTemplate tpl)
        {
            using (var ms = new MemoryStream())
            {
                var doc = new Document(PageSize.A4.Rotate(), 36f, 36f, 36f, 36f);
                var writer = PdfWriter.GetInstance(doc, ms);
                writer.CloseStream = false;
                doc.Open();
                var html = RenderHtml(tpl, hdr, details);
                var xmlWorkerType = Type.GetType("iTextSharp.tool.xml.XMLWorkerHelper, itextsharp.xmlworker", false);
                if (xmlWorkerType == null)
                {
                    doc.Close();
                    writer.Close();
                    return GenerateFormPdfBytes_Default(hdr, details, true);
                }
                var getInstance = xmlWorkerType.GetMethod("GetInstance", BindingFlags.Public | BindingFlags.Static);
                var helper = getInstance.Invoke(null, null);
                using (var srHtml = new StringReader(html))
                using (var srCss = new StringReader(tpl != null ? tpl.Css ?? "" : ""))
                {
                    var parse = xmlWorkerType.GetMethod(
                        "ParseXHtml",
                        new Type[] { typeof(PdfWriter), typeof(Document), typeof(TextReader), typeof(TextReader) }
                    );
                    parse.Invoke(helper, new object[] { writer, doc, srHtml, srCss });
                }
                doc.Close();
                var bytes = ms.ToArray();
                writer.Close();
                return bytes;
            }
        }

        private byte[] GenerateFormPdfBytes(TrRequestDto hdr, IEnumerable<TrRequestDetailDto> details, bool showFull)
        {
            var tpl = LoadHtmlTemplate("SPK_COMPLETION_FORM");
            if (tpl != null) return GenerateFromHtmlTemplate(hdr ?? new TrRequestDto(), details, tpl);
            return GenerateFormPdfBytes_Default(hdr, details, showFull);
        }

        private static byte[] GenerateFormPdfBytes_Default(TrRequestDto hdr, IEnumerable<TrRequestDetailDto> details, bool showFull)
        {
            if (hdr == null) hdr = new TrRequestDto();
            var list = (details ?? Enumerable.Empty<TrRequestDetailDto>()).ToList();
            var colsBasic = new[] { "Vendor", "Category", "Detail Category", "Request Type", "Model", "Qty", "UOM", "SN" };
            var colsFull = new[] { "Vendor", "Category", "Detail Category", "Request Type", "Model", "Qty", "UOM", "SN", "Email Vendor", "Number PR", "Attachment", "Notes" };
            var useCols = showFull ? colsFull : colsBasic;

            using (var ms = new MemoryStream())
            {
                var doc = new Document(PageSize.A4.Rotate(), 36f, 36f, 36f, 36f);
                var writer = PdfWriter.GetInstance(doc, ms);
                writer.CloseStream = false;
                doc.Open();

                var fontHeader = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14f);
                var fontSub = FontFactory.GetFont(FontFactory.HELVETICA, 10f);
                var fontTableHeader = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9f);
                var fontCell = FontFactory.GetFont(FontFactory.HELVETICA, 9f);

                var title = new Paragraph("SPK - Completion of Unit Form", fontHeader) { Alignment = Element.ALIGN_LEFT };
                doc.Add(title);
                doc.Add(new Paragraph("Generated: " + DateTime.Now.ToString("dd-MMM-yyyy HH:mm"), fontSub));
                doc.Add(new Paragraph(" ", fontSub));

                var info = new PdfPTable(4) { WidthPercentage = 100f };
                info.SetWidths(new float[] { 18f, 32f, 18f, 32f });
                AddInfoCell(info, "SPK Number", hdr.SPK_Number, fontCell);
                AddInfoCell(info, "Project Name", hdr.Project_Name, fontCell);
                AddInfoCell(info, "Status", hdr.Status, fontCell);
                AddInfoCell(info, "Trading", hdr.Trading, fontCell);
                AddInfoCell(info, "Customer", hdr.Customer_Name, fontCell);
                var picName = GetEmployeeNameByScisId(hdr.PIC);
                if (string.IsNullOrWhiteSpace(picName)) picName = hdr.PIC;
                AddInfoCell(info, "PIC", picName, fontCell);
                AddInfoCell(
                    info,
                    "Project Period",
                    (hdr.Start_Date.HasValue ? hdr.Start_Date.Value.ToString("dd-MMM-yyyy") : "") +
                    " s/d " +
                    (hdr.End_Date.HasValue ? hdr.End_Date.Value.ToString("dd-MMM-yyyy") : ""),
                    fontCell
                );
                doc.Add(info);

                doc.Add(new Paragraph(" ", fontSub));

                var table = new PdfPTable(useCols.Length) { WidthPercentage = 100f };
                var widths = new List<float>();
                foreach (var c in useCols)
                {
                    switch (c)
                    {
                        case "Vendor": widths.Add(22f); break;
                        case "Category": widths.Add(18f); break;
                        case "Detail Category": widths.Add(24f); break;
                        case "Request Type": widths.Add(18f); break;
                        case "Model": widths.Add(20f); break;
                        case "Qty": widths.Add(10f); break;
                        case "UOM": widths.Add(10f); break;
                        case "SN": widths.Add(28f); break;
                        case "Email Vendor": widths.Add(30f); break;
                        case "Number PR": widths.Add(18f); break;
                        case "Attachment": widths.Add(30f); break;
                        case "Notes": widths.Add(28f); break;
                        default: widths.Add(18f); break;
                    }
                }
                table.SetWidths(widths.ToArray());

                foreach (var c in useCols)
                {
                    var cell = new PdfPCell(new Phrase(c, fontTableHeader))
                    {
                        BackgroundColor = new BaseColor(230, 230, 230),
                        HorizontalAlignment = Element.ALIGN_LEFT,
                        Padding = 5f
                    };
                    table.AddCell(cell);
                }

                if (list.Count == 0)
                {
                    var empty = new PdfPCell(new Phrase("No data", fontCell))
                    {
                        Colspan = useCols.Length,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 10f
                    };
                    table.AddCell(empty);
                }
                else
                {
                    foreach (var d in list)
                    {
                        AddTxt(table, d.Vendor, fontCell);
                        AddTxt(table, d.Category, fontCell);
                        AddTxt(table, d.Type_Unit, fontCell);
                        AddTxt(table, d.Request_Type, fontCell);
                        AddTxt(table, d.Model, fontCell);
                        AddTxt(table, (d.Qty.HasValue && d.Qty.Value > 0 ? d.Qty.Value.ToString(CultureInfo.InvariantCulture) : "1"), fontCell);
                        AddTxt(table, d.UOM, fontCell);
                        AddTxt(table, d.Serial_Number, fontCell);
                        if (showFull)
                        {
                            AddTxt(table, d.Email_Vendor, fontCell);
                            AddTxt(table, d.Number_PR, fontCell);
                            AddTxt(table, d.Attachment, fontCell);
                            AddTxt(table, d.Notes, fontCell);
                        }
                    }
                }

                doc.Add(table);
                doc.Close();
                var bytes = ms.ToArray();
                writer.Close();
                return bytes;
            }
        }

        private static void AddInfoCell(PdfPTable t, string label, string value, Font f)
        {
            var fBold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, f.Size);
            t.AddCell(new PdfPCell(new Phrase(label, fBold)) { BackgroundColor = new BaseColor(245, 245, 245), Padding = 5f });
            t.AddCell(new PdfPCell(new Phrase(value ?? "", f)) { Padding = 5f });
        }

        private static void AddTxt(PdfPTable t, string txt, Font f)
        {
            t.AddCell(new PdfPCell(new Phrase(txt ?? "", f)) { Padding = 5f, VerticalAlignment = Element.ALIGN_MIDDLE });
        }

        private bool TryLoadTemplate(string code, out string subject, out string bodyHtml)
        {
            subject = null; bodyHtml = null;
            if (string.IsNullOrWhiteSpace(code)) return false;

            using (var cn = new SqlConnection(GetConnString()))
            using (var cmd = new SqlCommand(@"
SELECT TOP(1) [Subject], [Body]
FROM [dbo].[mt_email_template] WITH (NOLOCK)
WHERE [Name] = @code AND [Type] = 'EMAIL'
ORDER BY ISNULL([Updated_Date],[Created_Date]) DESC;", cn))
            {
                cmd.Parameters.Add("@code", SqlDbType.NVarChar, 50).Value = code;
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        subject = Convert.ToString(rd["Subject"]);
                        bodyHtml = Convert.ToString(rd["Body"]);
                        return !string.IsNullOrWhiteSpace(subject) && !string.IsNullOrWhiteSpace(bodyHtml);
                    }
                }
            }
            return false;
        }

        private static string Render(string template, IDictionary<string, string> data)
        {
            if (string.IsNullOrEmpty(template)) return template;
            if (data == null || data.Count == 0) return template;
            var sb = new StringBuilder(template);
            foreach (var kv in data)
            {
                var key = kv.Key ?? "";
                var val = kv.Value ?? "";
                sb.Replace("{{" + key + "}}", val);
            }
            return sb.ToString();
        }

        private IHttpActionResult JsonIso(object obj, HttpStatusCode statusCode)
        {
            var settings = new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.IsoDateFormat,
                DateTimeZoneHandling = DateTimeZoneHandling.Utc,
                NullValueHandling = NullValueHandling.Include,
                Culture = CultureInfo.InvariantCulture
            };
            var jsonText = JsonConvert.SerializeObject(obj, settings);
            var resp = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(jsonText, Encoding.UTF8, "application/json")
            };
            return ResponseMessage(resp);
        }

        public class TrRequestDetailDto
        {
            public long ID { get; set; }
            public long ID_SPK { get; set; }
            public string Vendor { get; set; }
            public string Category { get; set; }
            public string Serial_Number { get; set; }
            public string Email_Vendor { get; set; }
            public string Number_PR { get; set; }
            public string Type_Unit { get; set; }
            public decimal? Qty { get; set; }
            public string Attachment { get; set; }
            public string Notes { get; set; }
            public DateTime? Created_Date { get; set; }
            public string Created_By { get; set; }
            public DateTime? Updated_Date { get; set; }
            public string Updated_By { get; set; }
            public string Model { get; set; }
            public string UOM { get; set; }
            public string Request_Type { get; set; }
        }

        public class TrRequestDto
        {
            public long ID { get; set; }
            public string SPK_Number { get; set; }
            public string Project_Name { get; set; }
            public DateTime? Start_Date { get; set; }
            public DateTime? End_Date { get; set; }
            public string Type_Product { get; set; }
            public DateTime? Created_Date { get; set; }
            public string Created_By { get; set; }
            public DateTime? Updated_Date { get; set; }
            public string Updated_By { get; set; }
            public string Attachment { get; set; }
            public string Status { get; set; }
            public string PIC { get; set; }
            public string Trading { get; set; }
            public string Customer_Name { get; set; }
            public string Remarks { get; set; }
            public string Division { get; set; }
            public List<TrRequestDetailDto> Details { get; set; }
        }

        private static string DisplayStatusFromTrading(string trading, string fallback)
        {
            var t = (trading ?? "").Trim();
            if (t.Equals("Yes", StringComparison.OrdinalIgnoreCase) ||
                t.Equals("Y", StringComparison.OrdinalIgnoreCase) ||
                t.Equals("1", StringComparison.OrdinalIgnoreCase))
                return "Waiting Approval Sourcing Lead Trading";
            if (t.Equals("No", StringComparison.OrdinalIgnoreCase) ||
                t.Equals("N", StringComparison.OrdinalIgnoreCase) ||
                t.Equals("0", StringComparison.OrdinalIgnoreCase))
                return "Waiting Approval Sourcing Lead Non Trading";
            return fallback;
        }

        private static T ConvertTo<T>(object v)
        {
            if (v == null || v == DBNull.Value) return default(T);
            var targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            if (targetType.IsEnum)
            {
                if (v is string) return (T)Enum.Parse(targetType, (string)v, true);
                var underlying = Enum.GetUnderlyingType(targetType);
                var num = Convert.ChangeType(v, underlying, CultureInfo.InvariantCulture);
                return (T)Enum.ToObject(targetType, num);
            }
            if (targetType == typeof(Guid))
            {
                if (v is Guid) return (T)v;
                if (v is string) return (T)(object)Guid.Parse((string)v);
            }
            if (v.GetType() == targetType) return (T)v;
            return (T)Convert.ChangeType(v, targetType, CultureInfo.InvariantCulture);
        }

        private static T Get<T>(IDataRecord r, string name) { return ConvertTo<T>(r[name]); }

        private static T? GetNullable<T>(IDataRecord r, string name) where T : struct
        {
            var v = r[name];
            if (v == DBNull.Value) return null;
            return ConvertTo<T>(v);
        }

        private static string GetString(IDataRecord r, string name)
        {
            var v = r[name];
            return v == DBNull.Value ? null : v.ToString();
        }

        private static string SafeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "file";
            var invalid = Path.GetInvalidFileNameChars();
            var sb = new StringBuilder();
            foreach (var ch in name)
                sb.Append(Array.IndexOf(invalid, ch) >= 0 ? '_' : ch);
            var cleaned = sb.ToString().Trim();
            if (string.IsNullOrWhiteSpace(cleaned)) cleaned = "file";
            return cleaned;
        }

        private static IEnumerable<string> SplitEmails(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                yield break;
            var parts = raw.Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts)
            {
                var e = (p ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(e) && e.Contains("@"))
                    yield return e;
            }
        }

        private static string MapUploadRootForApi()
        {
            var apiRoot = HostingEnvironment.MapPath("~/") ?? AppDomain.CurrentDomain.BaseDirectory;

            var candidates = new List<string>();
            try
            {
                if (!string.IsNullOrEmpty(apiRoot))
                {
                    var dir = new DirectoryInfo(apiRoot);
                    for (int i = 0; i < 6 && dir != null; i++)
                    {
                        candidates.Add(Path.Combine(dir.FullName, "Web", "Upload", "SPK"));
                        dir = dir.Parent;
                    }
                }
            }
            catch { }

            var rels = new[]
            {
        Path.Combine(apiRoot ?? "", @"..\Web\Upload\SPK"),
        Path.Combine(apiRoot ?? "", @"..\..\Web\Upload\SPK"),
        Path.Combine(apiRoot ?? "", @"..\..\..\Web\Upload\SPK"),
    };
            foreach (var r in rels)
            {
                try { candidates.Add(Path.GetFullPath(r)); } catch { }
            }

            foreach (var c in candidates)
            {
                try { if (Directory.Exists(c)) return c; } catch { }
            }

            var local = HostingEnvironment.MapPath("~/Upload/SPK") ?? Path.Combine(apiRoot ?? "", "Upload", "SPK");
            try { if (!Directory.Exists(local)) Directory.CreateDirectory(local); } catch { }
            return local;
        }

        private static bool IsUnderRoot(string root, string fullPath)
        {
            try
            {
                var full = Path.GetFullPath(fullPath);
                var fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                return full.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static IEnumerable<string> SearchFiles(string baseDir, string fileName)
        {
            try
            {
                return Directory.EnumerateFiles(baseDir, fileName, SearchOption.AllDirectories);
            }
            catch
            {
                return Enumerable.Empty<string>();
            }
        }

        [HttpGet]
[AllowAnonymous]
[Route("Attachment/Download/{id:long}")]
public IHttpActionResult ApproverAttachmentDownload(long id, string name)
{
    if (id <= 0 || string.IsNullOrWhiteSpace(name))
        return ResponseMessage(new HttpResponseMessage(HttpStatusCode.BadRequest) { ReasonPhrase = "Bad request" });

    var safeName = Path.GetFileName(name);
    if (string.IsNullOrWhiteSpace(safeName))
        return ResponseMessage(new HttpResponseMessage(HttpStatusCode.BadRequest) { ReasonPhrase = "Bad request" });

    var root = MapUploadRootForApi();
    if (string.IsNullOrWhiteSpace(root))
        return ResponseMessage(new HttpResponseMessage(HttpStatusCode.InternalServerError) { ReasonPhrase = "Upload root not available" });

    var dir = Path.Combine(root, id.ToString());
    var filePath = Path.Combine(dir, safeName);

    if (!File.Exists(filePath))
    {
        var matches = Directory.Exists(root)
            ? SearchFiles(root, safeName).ToList()
            : new List<string>();
        if (matches.Count > 0)
        {
            var candidate = matches[0];
            if (IsUnderRoot(root, candidate))
                filePath = candidate;
        }
    }

    if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        return ResponseMessage(new HttpResponseMessage(HttpStatusCode.NotFound) { ReasonPhrase = "File not found" });

    var mime = "application/octet-stream";
    try { mime = System.Web.MimeMapping.GetMimeMapping(safeName); } catch { }

    var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
    var resp = new HttpResponseMessage(HttpStatusCode.OK)
    {
        Content = new StreamContent(stream)
    };
    resp.Content.Headers.ContentType = new MediaTypeHeaderValue(mime);
    resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
    {
        FileName = safeName
    };
    return ResponseMessage(resp);
}


        [HttpGet]
        [AllowAnonymous]
        [Route("CoU/Attachment/Download/{requestId:long}")]
        public IHttpActionResult CoUAttachmentDownload(long requestId, string name = null, string path = null)
        {
            if (requestId <= 0 && string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(path))
                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.BadRequest) { ReasonPhrase = "Bad request" });

            var rawInput = !string.IsNullOrWhiteSpace(path) ? path : name;
            if (string.IsNullOrWhiteSpace(rawInput))
                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.BadRequest) { ReasonPhrase = "Bad request" });

            var tokens = rawInput.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            var firstToken = tokens.Length > 0 ? tokens[tokens.Length - 1].Trim() : "";
            if (string.IsNullOrWhiteSpace(firstToken))
                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.BadRequest) { ReasonPhrase = "Bad request" });

            var root = MapUploadRootForApi();
            if (string.IsNullOrWhiteSpace(root))
                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.InternalServerError) { ReasonPhrase = "Upload root not available" });

            string spkSafe = null;
            using (var cn = new SqlConnection(GetConnString()))
            using (var cmd = new SqlCommand("SELECT TOP 1 SPK_Number FROM [dbo].[tr_request] WITH (NOLOCK) WHERE ID = @id;", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.BigInt).Value = requestId;
                cn.Open();
                var o = cmd.ExecuteScalar();
                var spk = o == null || o == DBNull.Value ? null : Convert.ToString(o);
                if (!string.IsNullOrWhiteSpace(spk))
                    spkSafe = spk.Replace("/", "_");
            }

            string filePath = null;

            if (firstToken.StartsWith("~/", StringComparison.OrdinalIgnoreCase) || firstToken.StartsWith("/", StringComparison.OrdinalIgnoreCase))
            {
                var relForMap = firstToken.StartsWith("~/", StringComparison.OrdinalIgnoreCase)
                    ? firstToken
                    : ("~" + (firstToken.StartsWith("/") ? firstToken : ("/" + firstToken)));
                var mapped = HostingEnvironment.MapPath(relForMap);
                if (!string.IsNullOrWhiteSpace(mapped) && File.Exists(mapped) && IsUnderRoot(root, mapped))
                {
                    if (!string.IsNullOrWhiteSpace(spkSafe))
                    {
                        var expectSpkDir = Path.Combine(root, spkSafe);
                        if (mapped.StartsWith(Path.GetFullPath(expectSpkDir), StringComparison.OrdinalIgnoreCase))
                            filePath = mapped;
                    }
                    if (filePath == null)
                        filePath = mapped;
                }
            }

            var safeName = Path.GetFileName(firstToken);

            if (string.IsNullOrWhiteSpace(filePath) && !string.IsNullOrWhiteSpace(safeName))
            {
                var byId = Path.Combine(root, requestId.ToString(), safeName);
                if (File.Exists(byId) && IsUnderRoot(root, byId))
                    filePath = byId;

                if (filePath == null && !string.IsNullOrWhiteSpace(spkSafe))
                {
                    var bySpk = Path.Combine(root, spkSafe, safeName);
                    if (File.Exists(bySpk) && IsUnderRoot(root, bySpk))
                        filePath = bySpk;
                }
            }

            if (filePath == null && Directory.Exists(root) && !string.IsNullOrWhiteSpace(safeName))
            {
                var candidates = new List<string>();
                var idDir = Path.Combine(root, requestId.ToString());
                if (Directory.Exists(idDir))
                    candidates.AddRange(SearchFiles(idDir, safeName));
                if (!string.IsNullOrWhiteSpace(spkSafe))
                {
                    var spkDir = Path.Combine(root, spkSafe);
                    if (Directory.Exists(spkDir))
                        candidates.AddRange(SearchFiles(spkDir, safeName));
                }
                if (candidates.Count == 0)
                    candidates.AddRange(SearchFiles(root, safeName));
                foreach (var p in candidates)
                {
                    if (IsUnderRoot(root, p))
                    {
                        filePath = p;
                        break;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.NotFound) { ReasonPhrase = "File not found" });

            var mime = "application/octet-stream";
            try { mime = System.Web.MimeMapping.GetMimeMapping(safeName); } catch { }

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var resp = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(stream)
            };
            resp.Content.Headers.ContentType = new MediaTypeHeaderValue(mime);
            resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = safeName
            };
            return ResponseMessage(resp);
        }



        private static readonly HashSet<string> AllowedAttachExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".xlsx", ".xls", ".jpg", ".jpeg", ".png" };

        private static string GetSpkUploadDir(string spkNumber)
        {
            var root = MapUploadRootForApi();
            var spkSafe = (spkNumber ?? "").Replace("/", "_");
            return Path.Combine(root, spkSafe);
        }

        private static List<Tuple<string, byte[]>> FindUploadedAttachmentsForRows(TrRequestDto hdr, IEnumerable<TrRequestDetailDto> rows)
        {
            var result = new List<Tuple<string, byte[]>>();
            if (hdr == null || string.IsNullOrWhiteSpace(hdr.SPK_Number) || rows == null) return result;
            var dir = GetSpkUploadDir(hdr.SPK_Number);
            if (!Directory.Exists(dir)) return result;

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var nameRaw in rows.Select(r => (r.Attachment ?? "").Trim()).Where(s => !string.IsNullOrEmpty(s)))
            {
                var safe = Path.GetFileName(nameRaw);
                var full = Path.Combine(dir, safe);
                var ext = Path.GetExtension(full);
                if (!AllowedAttachExts.Contains(ext)) continue;
                if (!File.Exists(full)) continue;
                var fileName = Path.GetFileName(full);
                if (!seen.Add(fileName)) continue;
                result.Add(Tuple.Create(fileName, File.ReadAllBytes(full)));
            }
            return result;
        }

        private static string GetEmployeeNameByScisId(string scisId)
        {
            if (string.IsNullOrWhiteSpace(scisId)) return null;
            using (var cn = new SqlConnection(GetConnString()))
            using (var cmd = new SqlCommand(@"
SELECT TOP(1) NULLIF(LTRIM(RTRIM(Employee_Name)),'')
FROM [dbo].[mt_user] WITH (NOLOCK)
WHERE scis_id = @u OR Employee_Id = @u OR Employee_xupj = @u
ORDER BY ISNULL([Updated_Date],[Created_Date]) DESC;", cn))
            {
                cmd.Parameters.Add("@u", SqlDbType.NVarChar, 200).Value = scisId.Trim();
                cn.Open();
                var o = cmd.ExecuteScalar();
                var name = o == null || o == DBNull.Value ? null : Convert.ToString(o);
                return string.IsNullOrWhiteSpace(name) ? null : name.Trim();
            }
        }


        private static string GetPicEmailByScisId(string scisId)
        {
            if (string.IsNullOrWhiteSpace(scisId)) return null;
            using (var cn = new SqlConnection(GetConnString()))
            using (var cmd = new SqlCommand(@"
SELECT TOP(1) Email
FROM [dbo].[mt_user] WITH (NOLOCK)
WHERE scis_id = @u
ORDER BY ISNULL([Updated_Date],[Created_Date]) DESC;", cn))
            {
                cmd.Parameters.Add("@u", SqlDbType.NVarChar, 100).Value = scisId;
                cn.Open();
                var o = cmd.ExecuteScalar();
                var email = o == null || o == DBNull.Value ? null : Convert.ToString(o);
                return string.IsNullOrWhiteSpace(email) ? null : email.Trim();
            }
        }

        private List<string> LoadPpscAllorRecipients(string division)
        {
            var list = new List<string>();
            using (var cn = new SqlConnection(GetConnString()))
            {
                cn.Open();

                if (!string.IsNullOrWhiteSpace(division))
                {
                    using (var cmd = new SqlCommand(@"
SELECT Email
FROM [dbo].[mt_user] WITH (NOLOCK)
WHERE [Employee_Role] = 'PPSC Allor'
  AND NULLIF(LTRIM(RTRIM([SPK_Division])),'') = @div
  AND Email IS NOT NULL AND LTRIM(RTRIM(Email)) <> '';", cn))
                    {
                        cmd.Parameters.Add("@div", SqlDbType.NVarChar, 200).Value = division.Trim();
                        using (var rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                var raw = Convert.ToString(rd["Email"]);
                                if (!string.IsNullOrWhiteSpace(raw))
                                {
                                    var parts = raw.Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                                   .Select(s => s.Trim())
                                                   .Where(s => !string.IsNullOrWhiteSpace(s));
                                    list.AddRange(parts);
                                }
                            }
                        }
                    }
                }

                if (list.Count == 0)
                {
                    using (var cmd = new SqlCommand(@"
SELECT Email
FROM [dbo].[mt_user] WITH (NOLOCK)
WHERE [Employee_Role] = 'PPSC Allor'
  AND Email IS NOT NULL AND LTRIM(RTRIM(Email)) <> '';", cn))
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            var raw = Convert.ToString(rd["Email"]);
                            if (!string.IsNullOrWhiteSpace(raw))
                            {
                                var parts = raw.Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                               .Select(s => s.Trim())
                                               .Where(s => !string.IsNullOrWhiteSpace(s));
                                list.AddRange(parts);
                            }
                        }
                    }
                }
            }
            return list.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("Env/PathInfo")]
        public IHttpActionResult GetPathInfo()
        {
            try
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var appRoot = HostingEnvironment.MapPath("~/") ?? baseDir;
                var currentDir = Directory.GetCurrentDirectory();
                var asmLocation = Assembly.GetExecutingAssembly().Location;
                var binDir = Path.GetDirectoryName(asmLocation);
                var processPath = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName;
                var uploadRoot = MapUploadRootForApi();
                var root = Path.GetPathRoot(appRoot) ?? Path.GetPathRoot(baseDir);
                var parents = new List<string>();
                var di = new DirectoryInfo(appRoot);
                while (di != null)
                {
                    parents.Add(di.FullName);
                    di = di.Parent;
                }
                var drives = DriveInfo.GetDrives().Where(d => d.IsReady).Select(d => d.RootDirectory.FullName).ToList();

                return JsonIso(new
                {
                    success = true,
                    data = new
                    {
                        appRoot,
                        baseDir,
                        currentDir,
                        binDir,
                        asmLocation,
                        processPath,
                        uploadRoot,
                        root,
                        parents,
                        drives
                    }
                }, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return JsonIso(new { success = false, message = ex.Message }, HttpStatusCode.InternalServerError);
            }
        }
    }
}
