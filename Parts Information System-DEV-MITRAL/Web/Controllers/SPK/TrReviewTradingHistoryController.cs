using App.Data.Domain.SPK;
using App.Domain;
using App.Service.SPK;
using App.Web.App_Start;
using App.Web.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Diagnostics;

namespace App.Web.Controllers.SPK
{
    [RoutePrefix("SPK")]
    public partial class TrReviewTradingHistoryController : App.Framework.Mvc.BaseController
    {
        private const string ConnName = "SPKConnection";
        private const string UserConnName = "spkConnection";
        private readonly EmailServiceSPK _emailSPK = new EmailServiceSPK();

        private static string Fmt(DateTime? dt, string fmt)
        {
            string useFmt = string.IsNullOrEmpty(fmt) ? "dd-MMM-yyyy" : fmt;
            return dt.HasValue ? dt.Value.ToString(useFmt, CultureInfo.InvariantCulture) : "";
        }

        private static string Fmt(DateTime? dt)
        {
            return Fmt(dt, "dd-MMM-yyyy");
        }

        private TrRequest InitializeEntity(int id)
        {
            return TrRequestService.GetId(id);
        }

        private static bool IsUnderRoot(string root, string fullPath)
        {
            try
            {
                var full = Path.GetFullPath(fullPath);
                var fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                return full.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        private static IEnumerable<string> SearchFiles(string baseDir, string fileName)
        {
            try { return Directory.EnumerateFiles(baseDir, fileName, SearchOption.AllDirectories); }
            catch { return new List<string>(); }
        }

        private static string SafeFileName(string fileName)
        {
            var name = Path.GetFileName(fileName);
            if (string.IsNullOrEmpty(name)) name = "file";
            var baseName = Path.GetFileNameWithoutExtension(name);
            var ext = Path.GetExtension(name);
            if (string.IsNullOrEmpty(ext)) ext = "";
            var invalid = Path.GetInvalidFileNameChars();
            var sb = new System.Text.StringBuilder();
            foreach (var ch in baseName)
                sb.Append(Array.IndexOf(invalid, ch) >= 0 ? '_' : ch);
            var cleaned = sb.ToString().Trim();
            if (string.IsNullOrWhiteSpace(cleaned)) cleaned = "file";
            return cleaned + ext;
        }

        private static string UniqueIfExists(string folder, string fileName)
        {
            var baseName = Path.GetFileNameWithoutExtension(fileName);
            var ext = Path.GetExtension(fileName);
            if (ext == null) ext = "";
            var candidate = Path.Combine(folder, baseName + ext);
            if (!System.IO.File.Exists(candidate)) return baseName + ext;
            int i = 1;
            while (true)
            {
                var next = Path.Combine(folder, baseName + " (" + i + ")" + ext);
                if (!System.IO.File.Exists(next)) return baseName + " (" + i + ")" + ext;
                i++;
                if (i > 10000) return null;
            }
        }

        private static string MapUploadRoot(Controller ctrl)
        {
            var configured = WebConfigurationManager.AppSettings["UploadRootSPK"];
            if (!string.IsNullOrEmpty(configured))
            {
                try
                {
                    if (!Directory.Exists(configured)) Directory.CreateDirectory(configured);
                    return configured;
                }
                catch { }
            }
            var root = ctrl.Server.MapPath("~/Upload/SPK");
            if (!Directory.Exists(root)) Directory.CreateDirectory(root);
            return root;
        }

        private static List<string> MoveTempFilesToFinal(Controller controller, string tempKey, string spkNumber, IEnumerable<string> fileNames)
        {
            var moved = new List<string>();
            if (string.IsNullOrWhiteSpace(tempKey) || string.IsNullOrWhiteSpace(spkNumber))
                return moved;
            var root = MapUploadRoot(controller);
            var spkSafe = spkNumber.Replace("/", "_");
            var finalDir = Path.Combine(root, spkSafe);
            Directory.CreateDirectory(finalDir);
            var tempDir = Path.Combine(root, "tmp", tempKey);
            if (!Directory.Exists(tempDir)) return moved;
            foreach (var name in (fileNames ?? new List<string>()))
            {
                var src = Path.Combine(tempDir, name);
                if (!System.IO.File.Exists(src)) continue;
                var destName = UniqueIfExists(finalDir, name);
                if (string.IsNullOrWhiteSpace(destName)) continue;
                var dest = Path.Combine(finalDir, destName);
                System.IO.File.Move(src, dest);
                moved.Add(destName);
            }
            try
            {
                if (Directory.Exists(tempDir) && !Directory.EnumerateFileSystemEntries(tempDir).Any())
                    Directory.Delete(tempDir, true);
            }
            catch { }
            return moved;
        }

        private static List<DetailRowDtoCompat> MaterializeTempAttachmentsOnDto(Controller controller, string tempKey, string spkNumber, List<DetailRowDtoCompat> incoming)
        {
            if (incoming == null || incoming.Count == 0) return incoming;
            var root = MapUploadRoot(controller);
            var tempDir = Path.Combine(root, "tmp", tempKey == null ? "" : tempKey);
            foreach (var d in incoming)
            {
                var raw = d.Attachment_Detail == null ? string.Empty : d.Attachment_Detail;
                var origNames = (raw == null ? "" : raw)
                    .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => (s == null ? "" : s).Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
                if (origNames.Count == 0)
                    continue;
                var fromTemp = new List<string>();
                var alreadyFinal = new List<string>();
                foreach (var name in origNames)
                {
                    var inTemp = !string.IsNullOrWhiteSpace(tempKey)
                                 && Directory.Exists(tempDir)
                                 && System.IO.File.Exists(Path.Combine(tempDir, name));
                    if (inTemp) fromTemp.Add(name);
                    else alreadyFinal.Add(name);
                }
                var moved = (fromTemp.Count > 0)
                    ? MoveTempFilesToFinal(controller, tempKey, spkNumber, fromTemp)
                    : new List<string>();
                if (moved.Count == 0)
                {
                    d.Attachment_Detail = string.Join(";", origNames);
                    continue;
                }
                var finalNames = alreadyFinal
                    .Concat(moved)
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
                d.Attachment_Detail = string.Join(";", finalNames);
            }
            return incoming;
        }

        private bool CurrentUserExistsInMtUser()
        {
            var username = (User?.Identity?.Name ?? "").Trim();
            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs)) return false;
            if (string.IsNullOrWhiteSpace(username)) return false;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP (1) 1
FROM [dbo].[mt_user]
WHERE scis_id = @scisId;", cn))
                {
                    cmd.Parameters.Add("@scisId", SqlDbType.NVarChar, 200).Value = username;
                    cn.Open();
                    var o = cmd.ExecuteScalar();
                    return o != null && o != DBNull.Value;
                }
            }
            catch
            {
                return false;
            }
        }

        private string GetCurrentUserRole()
        {
            var username = (User?.Identity?.Name ?? "").Trim();
            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs)) return null;
            if (string.IsNullOrWhiteSpace(username)) return null;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP (1) Employee_Role
FROM [dbo].[mt_user]
WHERE scis_id = @scisId
ORDER BY Updated_Date DESC, Created_Date DESC;", cn))
                {
                    cmd.Parameters.Add("@scisId", SqlDbType.NVarChar, 200).Value = username;
                    cn.Open();
                    var o = cmd.ExecuteScalar();
                    return (o == null || o == DBNull.Value) ? null : Convert.ToString(o).Trim();
                }
            }
            catch
            {
                return null;
            }
        }

        private string GetCurrentUserSpkTypeOfProduct()
        {
            var username = (User?.Identity?.Name ?? "").Trim();
            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs) || string.IsNullOrWhiteSpace(username)) return null;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP (1) NULLIF(LTRIM(RTRIM(SPK_Type_of_Product)), '')
FROM [dbo].[mt_user]
WHERE scis_id = @scisId
ORDER BY Updated_Date DESC, Created_Date DESC;", cn))
                {
                    cmd.Parameters.Add("@scisId", SqlDbType.NVarChar, 200).Value = username;
                    cn.Open();
                    var o = cmd.ExecuteScalar();
                    var type = (o == null || o == DBNull.Value) ? null : Convert.ToString(o);
                    if (string.IsNullOrWhiteSpace(type)) return null;
                    return type.Trim();
                }
            }
            catch
            {
                return null;
            }
        }


        private string GetCurrentUserSpkDivision()
        {
            var username = (User?.Identity?.Name ?? "").Trim();
            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs) || string.IsNullOrWhiteSpace(username)) return null;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP (1) NULLIF(LTRIM(RTRIM(SPK_Division)), '')
FROM [dbo].[mt_user]
WHERE scis_id = @scisId
ORDER BY Updated_Date DESC, Created_Date DESC;", cn))
                {
                    cmd.Parameters.Add("@scisId", SqlDbType.NVarChar, 200).Value = username;
                    cn.Open();
                    var o = cmd.ExecuteScalar();
                    var div = (o == null || o == DBNull.Value) ? null : Convert.ToString(o);
                    if (string.IsNullOrWhiteSpace(div)) return null;
                    return div.Trim();
                }
            }
            catch
            {
                return null;
            }
        }


        private sealed class RoleInfo
        {
            public string Role { get; set; }
            public bool IsSuperAdmin { get; set; }
            public string TradingView { get; set; }
        }

        private RoleInfo GetRoleInfo()
        {
            var role = (GetCurrentUserRole() ?? "").Trim();
            var rl = role.ToLowerInvariant();
            bool isSA = rl == "super admin";
            string tradingView = "All";
            if (rl.Contains("trading") && !rl.Contains("non trading")) tradingView = "Yes";
            if (rl.Contains("non trading")) tradingView = "No";
            return new RoleInfo { Role = role, IsSuperAdmin = isSA, TradingView = tradingView };
        }

        private class TrApprovalRowVM
        {
            public int ID { get; set; }
            public string SPK_Number { get; set; }
            public string Project_Name { get; set; }
            public string Trading { get; set; }
            public string Request_Type { get; set; }
            public string Start_Date { get; set; }
            public string End_Date { get; set; }
            public string Type_Product { get; set; }
            public string Customer_Name { get; set; }
            public string Attachment { get; set; }
            public string Status { get; set; }
            public string PIC { get; set; }
            public string Updated_Date { get; set; }
            public string Division { get; set; }
        }

        public class DetailRowDtoCompat
        {
            public string Vendor { get; set; }
            public string Category { get; set; }
            public string Type_Unit { get; set; }
            public int? Qty { get; set; }
            public string Serial_Number { get; set; }
            public string UOM { get; set; }
            public string Model { get; set; }
            public string Email_Vendor { get; set; }
            public string Number_PR { get; set; }
            public string Attachment_Detail { get; set; }
            public string Notes { get; set; }
        }

        public class ApproverDetailsDto
        {
            public int requestId { get; set; }
            public List<DetailRowDtoCompat> details { get; set; }
            public string nextStatus { get; set; }
            public string remarks { get; set; }
            public string tempKey { get; set; }
        }

        public class ApproverActionDto
        {
            public int requestId { get; set; }
            public string action { get; set; }
            public string remarks { get; set; }
            public List<DetailRowDtoCompat> details { get; set; }
            public string tempKey { get; set; }
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrReviewTradingHistory")]
        [Route("TrReviewTradingHistory")]
        public ActionResult TrReviewTradingHistory()
        {
            if (!CurrentUserExistsInMtUser())
                return new HttpStatusCodeResult(403, "Forbidden");
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = false;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            PaginatorBoot.Remove("SessionTrApprover");
            return View("~/Views/SPK/TrReviewTradingHistory.cshtml");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrReviewTradingHistory")]
        [HttpGet]
        [Route("TrReviewTradingHistoryPage")]
        public ActionResult TrReviewTradingHistoryPage(
            int? limit,
            int? offset,
            string sort,
            string order,
            string search,
            string keyword
        )
        {
            if (!CurrentUserExistsInMtUser())
                return new HttpStatusCodeResult(403, "Forbidden");
            PaginatorBoot.Remove("SessionTrApprover");
            return TrReviewTradingHistoryPageXt(limit, offset, sort, order, search, keyword);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrReviewTradingHistory")]
        [HttpGet]
        [Route("TrReviewTradingHistoryPageXt")]
        public ActionResult TrReviewTradingHistoryPageXt(
     int? limit, int? offset, string sort, string order, string search, string keyword)
        {
            if (!CurrentUserExistsInMtUser())
                return Json(new { total = 0, rows = new TrApprovalRowVM[0] }, JsonRequestBehavior.AllowGet);
            var ri = GetRoleInfo();
            var isSA = ri?.IsSuperAdmin == true;
            var employeeRole = (ri?.Role ?? string.Empty).Trim();
            var take = Math.Max(1, limit ?? 10);
            var skip = Math.Max(0, offset ?? 0);
            var q = (search ?? keyword ?? string.Empty).Trim();
            var sortField = string.IsNullOrWhiteSpace(sort) ? "ID" : sort.Trim();
            var sortDesc = string.IsNullOrWhiteSpace(order) ? true : order.Equals("desc", StringComparison.OrdinalIgnoreCase);
            Func<DateTime?, string> toIso = dt => dt.HasValue ? dt.Value.ToString("o", CultureInfo.InvariantCulture) : null;
            var baseList = TrRequestService.GetList(new MasterSearchForm()) ?? Enumerable.Empty<TrRequest>();
            var query = baseList.AsQueryable();
            query = query.Where(x =>
                x.Status != null &&
                (x.Status.StartsWith("Approval 1", StringComparison.OrdinalIgnoreCase) ||
                 x.Status.StartsWith("Approval 2", StringComparison.OrdinalIgnoreCase) ||
                 x.Status.StartsWith("Complete Without SPK", StringComparison.OrdinalIgnoreCase) ||
                 x.Status.StartsWith("Completed", StringComparison.OrdinalIgnoreCase)));
            if (!isSA)
            {
                query = query.Where(x => (x.Trading ?? "").Equals("Yes", StringComparison.OrdinalIgnoreCase));
                if (employeeRole.IndexOf("Non Trading", StringComparison.OrdinalIgnoreCase) >= 0
                    || string.IsNullOrWhiteSpace(employeeRole))
                {
                    return Json(new { total = 0, rows = new TrApprovalRowVM[0] }, JsonRequestBehavior.AllowGet);
                }
                var rl = employeeRole.ToLowerInvariant();
                if (rl.Contains("ppsc allor"))
                {
                }
                else if (rl.Contains("sccp sourcing trading"))
                {
                    query = query.Where(x =>
                        x.Status.StartsWith("Approval 2", StringComparison.OrdinalIgnoreCase) ||
                        x.Status.StartsWith("Completed", StringComparison.OrdinalIgnoreCase));
                    var spkTypeOfProduct = GetCurrentUserSpkTypeOfProduct();
                    if (!string.IsNullOrWhiteSpace(spkTypeOfProduct))
                    {
                        query = query.Where(x => (x.Type_Product ?? "").Equals(spkTypeOfProduct, StringComparison.OrdinalIgnoreCase));
                    }
                }
                else if (rl.Contains("sourcing lead"))
                {
                    query = query.Where(x => x.Status.StartsWith("Completed", StringComparison.OrdinalIgnoreCase));
                }
                else
                {
                    return Json(new { total = 0, rows = new TrApprovalRowVM[0] }, JsonRequestBehavior.AllowGet);
                }

            }
            if (!string.IsNullOrEmpty(q))
            {
                var qLower = q.ToLowerInvariant();
                query = query.Where(x =>
                    (x.SPK_Number ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Project_Name ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Customer_Name ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Type_Product ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.SN_Merge ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Status ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.PIC ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Trading ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Division ?? string.Empty).ToLower().Contains(qLower)
                );
            }
            var total = query.Count();
            IOrderedQueryable<TrRequest> ordered;
            switch (sortField)
            {
                case "SPK_Number": ordered = sortDesc ? query.OrderByDescending(x => x.SPK_Number) : query.OrderBy(x => x.SPK_Number); break;
                case "Project_Name": ordered = sortDesc ? query.OrderByDescending(x => x.Project_Name) : query.OrderBy(x => x.Project_Name); break;
                case "Customer_Name": ordered = sortDesc ? query.OrderByDescending(x => x.Customer_Name) : query.OrderBy(x => x.Customer_Name); break;
                case "Type_Product": ordered = sortDesc ? query.OrderByDescending(x => x.Type_Product) : query.OrderBy(x => x.Type_Product); break;
                case "Request_Type": ordered = sortDesc ? query.OrderByDescending(x => x.SN_Merge) : query.OrderBy(x => x.SN_Merge); break;
                case "Status": ordered = sortDesc ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status); break;
                case "PIC": ordered = sortDesc ? query.OrderByDescending(x => x.PIC) : query.OrderBy(x => x.PIC); break;
                case "Start_Date": ordered = sortDesc ? query.OrderByDescending(x => x.Start_Date) : query.OrderBy(x => x.Start_Date); break;
                case "End_Date": ordered = sortDesc ? query.OrderByDescending(x => x.End_Date) : query.OrderBy(x => x.End_Date); break;
                case "Division": ordered = sortDesc ? query.OrderByDescending(x => x.Division) : query.OrderBy(x => x.Division); break;
                case "ID": default: ordered = sortDesc ? query.OrderByDescending(x => x.ID) : query.OrderBy(x => x.ID); break;
            }
            var page = ordered.Skip(skip).Take(take).ToList();
            var rows = page.Select(x => new TrApprovalRowVM
            {
                ID = x.ID,
                SPK_Number = x.SPK_Number,
                Project_Name = x.Project_Name,
                Trading = x.Trading,
                Request_Type = x.SN_Merge,
                Customer_Name = x.Customer_Name,
                Start_Date = toIso(x.Start_Date),
                End_Date = toIso(x.End_Date),
                Type_Product = x.Type_Product,
                Attachment = x.Attachment,
                Status = x.Status,
                PIC = x.PIC,
                Updated_Date = toIso(x.Updated_Date),
                Division = x.Division
            }).ToList();
            return Json(new { total = total, rows = rows }, JsonRequestBehavior.AllowGet);
        }
    }
}
