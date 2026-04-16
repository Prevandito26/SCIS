using App.Data.Domain.SPK;
using App.Domain;
using App.Service.SPK;
using App.Web.App_Start;
using App.Web.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Configuration;

namespace App.Web.Controllers.SPK
{
    [RoutePrefix("SPK")]
    public partial class TrApproverController : App.Framework.Mvc.BaseController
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

        private static string NormalizeAttachments(string semicolon)
        {
            var parts = (semicolon ?? string.Empty)
                .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => SafeFileName(Path.GetFileName(s ?? string.Empty)))
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase);
            return string.Join(";", parts);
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
                var raw = d.Attachment_Detail ?? string.Empty;
                var origNames = (raw ?? "")
                    .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => SafeFileName(Path.GetFileName(s)))
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
                if (origNames.Count == 0) continue;
                var fromTemp = new List<string>();
                var alreadyFinal = new List<string>();
                foreach (var name in origNames)
                {
                    var inTemp = !string.IsNullOrWhiteSpace(tempKey)
                                 && Directory.Exists(tempDir)
                                 && System.IO.File.Exists(Path.Combine(tempDir, name));
                    if (inTemp) fromTemp.Add(name); else alreadyFinal.Add(name);
                }
                var moved = (fromTemp.Count > 0)
                    ? MoveTempFilesToFinal(controller, tempKey, spkNumber, fromTemp)
                    : new List<string>();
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
            var scisId = (User?.Identity?.Name ?? "").Trim();
            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs) || string.IsNullOrWhiteSpace(scisId)) return false;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
            SELECT TOP (1) 1
            FROM [dbo].[mt_user]
            WHERE scis_id = @scis_id;", cn))
                {
                    cmd.Parameters.Add("@scis_id", SqlDbType.NVarChar, 200).Value = scisId;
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
            var scisId = (User?.Identity?.Name ?? "").Trim();
            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs) || string.IsNullOrWhiteSpace(scisId)) return null;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
            SELECT TOP (1) Employee_Role
            FROM [dbo].[mt_user]
            WHERE scis_id = @scis_id
            ORDER BY Updated_Date DESC, Created_Date DESC;", cn))
                {
                    cmd.Parameters.Add("@scis_id", SqlDbType.NVarChar, 200).Value = scisId;
                    cn.Open();
                    var o = cmd.ExecuteScalar();
                    return (o == null || o == DBNull.Value) ? null : Convert.ToString(o);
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

        [HttpGet, Route("TrApproverMyRole")]
        public ActionResult TrApproverMyRole()
        {
            if (!CurrentUserExistsInMtUser())
                return Json(new { ok = false, msg = "Not allowed" }, JsonRequestBehavior.AllowGet);
            var info = GetRoleInfo();
            return Json(new { ok = true, role = info.Role, isSuperAdmin = info.IsSuperAdmin, tradingView = info.TradingView }, JsonRequestBehavior.AllowGet);
        }

        private class TrApprovalRowVM
        {
            public int ID { get; set; }
            public string SPK_Number { get; set; }
            public string Project_Name { get; set; }
            public string Trading { get; set; }
            public string SN_Merge { get; set; }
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
            public string Request_Type { get; set; }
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

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrApproverManagement")]
        [Route("TrApproverManagement")]
        public ActionResult TrApproverManagement()
        {
            if (!CurrentUserExistsInMtUser())
                return new HttpStatusCodeResult(403, "Forbidden");
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = false;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            PaginatorBoot.Remove("SessionTrApprover");
            return View("~/Views/SPK/TrApproverManagement.cshtml");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrApproverManagement")]
        [HttpGet]
        [Route("TrApproverManagementPage")]
        public ActionResult TrApproverManagementPage(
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
            return TrApproverManagementPageXt(limit, offset, sort, order, search, keyword);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrApproverManagement")]
        [HttpGet]
        [Route("TrApproverManagementPageXt")]
        public ActionResult TrApproverManagementPageXt(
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
                (x.Status.Equals("Submitted", StringComparison.OrdinalIgnoreCase) ||
                 x.Status.StartsWith("Approval ", StringComparison.OrdinalIgnoreCase)));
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
                    query = query.Where(x => x.Status.Equals("Submitted", StringComparison.OrdinalIgnoreCase));
                }
                else if (rl.Contains("sccp sourcing trading"))
                {
                    query = query.Where(x => x.Status.Equals("Approval 1", StringComparison.OrdinalIgnoreCase));
                    var spkTypeOfProduct = GetCurrentUserSpkTypeOfProduct();
                    if (!string.IsNullOrWhiteSpace(spkTypeOfProduct))
                    {
                        query = query.Where(x => (x.Type_Product ?? "").Equals(spkTypeOfProduct, StringComparison.OrdinalIgnoreCase));
                    }
                }
                else if (rl.Contains("sourcing lead trading"))
                {
                    query = query.Where(x => x.Status.Equals("Approval 2", StringComparison.OrdinalIgnoreCase));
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
                    (x.SN_Merge ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Customer_Name ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Type_Product ?? string.Empty).ToLower().Contains(qLower) ||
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
                case "SN_Merge": ordered = sortDesc ? query.OrderByDescending(x => x.SN_Merge) : query.OrderBy(x => x.SN_Merge); break;
                case "Customer_Name": ordered = sortDesc ? query.OrderByDescending(x => x.Customer_Name) : query.OrderBy(x => x.Customer_Name); break;
                case "Type_Product": ordered = sortDesc ? query.OrderByDescending(x => x.Type_Product) : query.OrderBy(x => x.Type_Product); break;
                case "Status": ordered = sortDesc ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status); break;
                case "PIC": ordered = sortDesc ? query.OrderByDescending(x => x.PIC) : query.OrderBy(x => x.PIC); break;
                case "Start_Date": ordered = sortDesc ? query.OrderByDescending(x => x.Start_Date) : query.OrderBy(x => x.Start_Date); break;
                case "End_Date": ordered = sortDesc ? query.OrderByDescending(x => x.End_Date) : query.OrderBy(x => x.End_Date); break;
                case "Division": ordered = sortDesc ? query.OrderByDescending(x => x.Division) : query.OrderBy(x => x.Division); break;
                case "ID":
                default: ordered = sortDesc ? query.OrderByDescending(x => x.ID) : query.OrderBy(x => x.ID); break;
            }
            var page = ordered.Skip(skip).Take(take).ToList();
            var rows = page.Select(x => new TrApprovalRowVM
            {
                ID = x.ID,
                SPK_Number = x.SPK_Number,
                Project_Name = x.Project_Name,
                SN_Merge = x.SN_Merge,
                Trading = x.Trading,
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

        private string GetCurrentUserSpkDivision()
        {
            var scisId = (User?.Identity?.Name ?? "").Trim();
            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs) || string.IsNullOrWhiteSpace(scisId)) return null;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
            SELECT TOP (1) NULLIF(LTRIM(RTRIM(SPK_Division)), '')
            FROM [dbo].[mt_user]
            WHERE scis_id = @scis_id
            ORDER BY Updated_Date DESC, Created_Date DESC;", cn))
                {
                    cmd.Parameters.Add("@scis_id", SqlDbType.NVarChar, 200).Value = scisId;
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

        private string GetCurrentUserSpkTypeOfProduct()
        {
            var scisId = (User?.Identity?.Name ?? "").Trim();
            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs) || string.IsNullOrWhiteSpace(scisId)) return null;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
            SELECT TOP (1) NULLIF(LTRIM(RTRIM(SPK_Type_of_Product)), '')
            FROM [dbo].[mt_user]
            WHERE scis_id = @scis_id
            ORDER BY Updated_Date DESC, Created_Date DESC;", cn))
                {
                    cmd.Parameters.Add("@scis_id", SqlDbType.NVarChar, 200).Value = scisId;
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




        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrApproverManagement")]
        [HttpGet]
        [Route("TrApproverDetailList/{requestId:int}")]
        public ActionResult TrApproverDetailList(int requestId)
        {
            var list = TrRequestDetailService.GetByRequest(requestId) ?? new List<TrRequestDetail>();
            var arr = list.Select(x => new
            {
                x.ID,
                x.Vendor,
                x.Category,
                x.Type_Unit,
                Qty = x.Qty,
                Serial_Number = x.Serial_Number ?? "",
                Request_Type = x.Request_Type ?? "",
                Model = x.Model ?? "",
                UOM = x.UOM ?? "",
                Email_Vendor = x.Email_Vendor ?? "",
                Number_PR = x.Number_PR ?? "",
                Attachment = NormalizeAttachments(x.Attachment) ?? "",
                Notes = x.Notes ?? ""
            }).ToList();
            return Json(arr, JsonRequestBehavior.AllowGet);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrApproverManagement")]
        [HttpGet]
        [Route("Approver/Attachment/Download/{id:int}")]
        public ActionResult ApproverAttachmentDownload(int id, string name)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(name))
                return new HttpStatusCodeResult(400, "Bad request");
            var safeName = Path.GetFileName(name);
            var root = MapUploadRoot(this);
            var dir = Path.Combine(root, id.ToString());
            var filePath = Path.Combine(dir, safeName);
            if (!System.IO.File.Exists(filePath))
            {
                var matches = Directory.Exists(root)
                    ? Directory.EnumerateFiles(root, safeName, SearchOption.AllDirectories).ToList()
                    : new List<string>();
                if (matches.Count > 0) filePath = matches[0];
            }
            if (!System.IO.File.Exists(filePath)) return HttpNotFound("File not found");
            var contentType = "application/octet-stream";
            if (safeName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)) contentType = "application/pdf";
            return File(filePath, contentType, safeName);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost]
        [Route("Approver/CoU/Attachment/Upload/{requestId:int}")]
        public ActionResult ApproverCoUAttachmentUpload(int requestId)
        {
            if (requestId <= 0) return new HttpStatusCodeResult(400, "Bad request");
            var hdr = TrRequestService.GetId(requestId);
            if (hdr == null) return HttpNotFound("Request not found");
            var spk = hdr.SPK_Number;
            if (string.IsNullOrWhiteSpace(spk))
                return new HttpStatusCodeResult(409, "Work Order Request number not available");
            var root = MapUploadRoot(this);
            var spkSafe = spk.Replace("/", "_");
            var destDir = Path.Combine(root, spkSafe);
            if (!Directory.Exists(destDir)) Directory.CreateDirectory(destDir);
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { ".pdf", ".xlsx", ".xls", ".jpg", ".jpeg", ".png" };
            var maxBytes = 20 * 1024 * 1024;
            var savedNames = new List<string>();
            foreach (string key in Request.Files)
            {
                var f = Request.Files[key];
                if (f == null || f.ContentLength <= 0) continue;
                if (f.ContentLength > maxBytes)
                    return new HttpStatusCodeResult(413, "File too large");
                var ext = Path.GetExtension(f.FileName);
                if (ext == null) ext = "";
                if (!allowed.Contains(ext))
                    return new HttpStatusCodeResult(415, "Unsupported file type");
                var baseName = Path.GetFileNameWithoutExtension(f.FileName);
                var safeBase = string.Join("_", (baseName ?? "file").Split(Path.GetInvalidFileNameChars())).Trim();
                if (string.IsNullOrWhiteSpace(safeBase)) safeBase = "file";
                var finalName = safeBase + ext;
                var finalPath = Path.Combine(destDir, finalName);
                int dupe = 1;
                while (System.IO.File.Exists(finalPath))
                {
                    finalName = safeBase + " (" + dupe + ")" + ext;
                    dupe++;
                    finalPath = Path.Combine(destDir, finalName);
                }
                f.SaveAs(finalPath);
                savedNames.Add(finalName);
            }
            return Json(new { ok = true, files = savedNames });
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost]
        [Route("Approver/CoU/Attachment/UploadTemp/{requestId:int}")]
        public ActionResult ApproverCoUAttachmentUploadTemp(int requestId, string tempKey)
        {
            try
            {
                if (requestId <= 0) return new HttpStatusCodeResult(400, "Bad request");
                if (string.IsNullOrWhiteSpace(tempKey)) tempKey = "no-key";
                if (Request.Files.Count == 0) return Json(new { ok = false, msg = "No files." });
                var root = MapUploadRoot(this);
                var tempFolder = Path.Combine(root, "tmp", tempKey);
                Directory.CreateDirectory(tempFolder);
                var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                { ".pdf", ".xlsx", ".xls", ".jpg", ".jpeg", ".png" };
                var maxBytes = 20 * 1024 * 1024;
                var names = new List<string>();
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    var f = Request.Files[i];
                    if (f == null || f.ContentLength == 0) continue;
                    if (f.ContentLength > maxBytes)
                        return Json(new { ok = false, msg = "File too large (max 20MB)." });
                    var safeName = SafeFileName(f.FileName);
                    if (string.IsNullOrWhiteSpace(safeName)) continue;
                    var ext = Path.GetExtension(safeName);
                    if (ext == null) ext = "";
                    if (!allowed.Contains(ext))
                        return Json(new { ok = false, msg = "Unsupported file type." });
                    var finalName = UniqueIfExists(tempFolder, safeName);
                    if (string.IsNullOrEmpty(finalName)) continue;
                    var dest = Path.Combine(tempFolder, finalName);
                    f.SaveAs(dest);
                    names.Add(finalName);
                }
                if (names.Count == 0) return Json(new { ok = false, msg = "No valid files." });
                return Json(new { ok = true, names = names });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, msg = ex.Message });
            }
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrApproverManagement")]
        [HttpGet]
        [Route("Approver/CoU/Attachment/Download/{requestId:int}")]
        [Route("Approver/CoU/Attachment/Download/{requestId:int}/{*path}")]
        public ActionResult ApproverCoUAttachmentDownload(int requestId, string name, string path)
        {
            if (requestId <= 0 && string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(path))
                return new HttpStatusCodeResult(400, "Bad request");
            var rawInput = !string.IsNullOrWhiteSpace(path) ? path : name;
            if (string.IsNullOrWhiteSpace(rawInput))
                return new HttpStatusCodeResult(400, "Bad request");
            var tokens = rawInput.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            var firstToken = tokens.Length > 0 ? tokens[tokens.Length - 1].Trim() : "";
            var server = System.Web.HttpContext.Current != null ? System.Web.HttpContext.Current.Server : null;
            if (server == null) return new HttpStatusCodeResult(500, "Server not available");
            var root = MapUploadRoot(this);
            if (string.IsNullOrWhiteSpace(root)) root = server.MapPath("~/Upload/SPK");
            var hdr = TrRequestService.GetId(requestId);
            var spkSafe = (hdr != null && !string.IsNullOrWhiteSpace(hdr.SPK_Number))
                ? hdr.SPK_Number.Replace("/", "_")
                : null;
            string filePath = null;
            if (firstToken.StartsWith("~/", StringComparison.OrdinalIgnoreCase) ||
                firstToken.StartsWith("/", StringComparison.OrdinalIgnoreCase))
            {
                var relForMap = firstToken.StartsWith("~/", StringComparison.OrdinalIgnoreCase)
                    ? firstToken
                    : ("~" + (firstToken.StartsWith("/") ? firstToken : ("/" + firstToken)));
                var mapped = server.MapPath(relForMap);
                if (System.IO.File.Exists(mapped) && IsUnderRoot(root, mapped))
                {
                    if (!string.IsNullOrWhiteSpace(spkSafe))
                    {
                        var expectSpkDir = Path.Combine(root, spkSafe);
                        if (mapped.StartsWith(Path.GetFullPath(expectSpkDir), StringComparison.OrdinalIgnoreCase))
                            filePath = mapped;
                    }
                    if (filePath == null) filePath = mapped;
                }
            }
            var safeName = Path.GetFileName(firstToken);
            if (string.IsNullOrWhiteSpace(filePath) && !string.IsNullOrWhiteSpace(safeName))
            {
                var byId = Path.Combine(root, requestId.ToString(), safeName);
                if (System.IO.File.Exists(byId) && IsUnderRoot(root, byId))
                    filePath = byId;
                if (filePath == null && !string.IsNullOrWhiteSpace(spkSafe))
                {
                    var bySpk = Path.Combine(root, spkSafe, safeName);
                    if (System.IO.File.Exists(bySpk) && IsUnderRoot(root, bySpk))
                        filePath = bySpk;
                }
            }
            if (filePath == null && Directory.Exists(root) && !string.IsNullOrWhiteSpace(safeName))
            {
                var candidates = new List<string>();
                var idDir = Path.Combine(root, requestId.ToString());
                if (Directory.Exists(idDir)) candidates.AddRange(SearchFiles(idDir, safeName));
                if (!string.IsNullOrWhiteSpace(spkSafe))
                {
                    var spkDir = Path.Combine(root, spkSafe);
                    if (Directory.Exists(spkDir)) candidates.AddRange(SearchFiles(spkDir, safeName));
                }
                if (candidates.Count == 0)
                    candidates.AddRange(SearchFiles(root, safeName));
                foreach (var p in candidates)
                {
                    if (IsUnderRoot(root, p)) { filePath = p; break; }
                }
            }
            if (string.IsNullOrWhiteSpace(filePath) || !System.IO.File.Exists(filePath))
                return HttpNotFound("File not found");
            string contentType = "application/octet-stream";
            try
            {
                contentType = System.Web.MimeMapping.GetMimeMapping(safeName);
            }
            catch
            {
                var ext = (Path.GetExtension(safeName) ?? "").ToLowerInvariant();
                switch (ext)
                {
                    case ".pdf": contentType = "application/pdf"; break;
                    case ".png": contentType = "image/png"; break;
                    case ".jpg":
                    case ".jpeg": contentType = "image/jpeg"; break;
                    case ".xlsx": contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"; break;
                    case ".xls": contentType = "application/vnd.ms-excel"; break;
                    case ".docx": contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"; break;
                    case ".doc": contentType = "application/msword"; break;
                }
            }
            return File(filePath, contentType, safeName);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrApproverManagement")]
        [HttpGet]
        [Route("TrApproverManagementEdit/{id:int}")]
        public ActionResult TrApproverManagementEdit(int id)
        {
            ViewBag.crudMode = "R";
            var data = InitializeEntity(id);
            if (data == null) return HttpNotFound();
            return PartialView("~/Views/SPK/TrApproverManagement.iud.cshtml", data);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost]
        [ValidateInput(false)]
        [Route("TrApproverSaveCompletion")]
        public ActionResult TrApproverSaveCompletion(ApproverDetailsDto dto)
        {
            if (dto == null || dto.requestId <= 0)
                return Json(new { ok = false, msg = "Invalid payload." });
            var hdr = TrRequestService.GetId(dto.requestId);
            if (hdr == null) return HttpNotFound();
            if (!string.IsNullOrWhiteSpace(dto.tempKey) && dto.details != null && !string.IsNullOrWhiteSpace(hdr.SPK_Number))
                dto.details = MaterializeTempAttachmentsOnDto(this, dto.tempKey, hdr.SPK_Number, dto.details);
            var headerSnapshot = new TrRequest
            {
                ID = hdr.ID,
                SPK_Number = hdr.SPK_Number,
                Project_Name = hdr.Project_Name,
                SN_Merge = hdr.SN_Merge,
                Trading = hdr.Trading,
                Start_Date = hdr.Start_Date,
                End_Date = hdr.End_Date,
                Remarks = hdr.Remarks,
                Customer_Name = hdr.Customer_Name,
                Type_Product = hdr.Type_Product,
                Attachment = NormalizeAttachments(hdr.Attachment),
                Status = hdr.Status,
                PIC = hdr.PIC,
                Division = hdr.Division
            };
            var oldMap = (TrRequestDetailService.GetByRequest(hdr.ID) ?? new List<TrRequestDetail>())
                .Select(d => (d.Vendor ?? "").Trim())
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .GroupBy(v => v, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
            var details = NormalizeIncomingDetails(dto.details, hdr.ID);
            var newMap = (details ?? new List<TrRequestDetail>())
                .Select(d => (d.Vendor ?? "").Trim())
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .GroupBy(v => v, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
            bool vendorChanged = false;
            if (oldMap.Count != newMap.Count) vendorChanged = true;
            if (!vendorChanged)
            {
                foreach (var kv in oldMap)
                {
                    int c;
                    if (!newMap.TryGetValue(kv.Key, out c) || c != kv.Value) { vendorChanged = true; break; }
                }
            }
            var result = TrRequestService.SaveAll(
                headerSnapshot,
                details,
                null,
                headerSnapshot.Status,
                MapUploadRoot(this)
            );
            if (vendorChanged)
            {
                try
                {
                    var beforeList = string.Join(", ", oldMap.Keys.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).Select(k => k + " (" + oldMap[k] + ")"));
                    var afterList = string.Join(", ", newMap.Keys.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).Select(k => k + " (" + newMap[k] + ")"));
                    var emailSvc = new App.Service.SPK.EmailServiceSPK();
                    emailSvc.SendSPK("vendor change", hdr.ID, hdr, 0, "Vendor list updated", null, null, beforeList, afterList);
                }
                catch { }
            }
            UpdateSnDuplicateRemarks(result.ID, details);
            return Json(new { ok = true, id = result.ID, status = result.Status, msg = "Completion of Unit saved." });
        }

        private static Dictionary<string, int> BuildVendorMap(IEnumerable<TrRequestDetail> details)
        {
            return (details ?? Enumerable.Empty<TrRequestDetail>())
                .Select(d => (d == null ? "" : (d.Vendor ?? "").Trim()))
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .GroupBy(v => v, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
        }

        private static bool VendorMapChanged(Dictionary<string, int> a, Dictionary<string, int> b)
        {
            if (a == null) a = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            if (b == null) b = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            if (a.Count != b.Count) return true;
            foreach (var kv in a)
            {
                int c;
                if (!b.TryGetValue(kv.Key, out c) || c != kv.Value) return true;
            }
            return false;
        }

        private static string BuildVendorChangeRemarks(Dictionary<string, int> oldMap, Dictionary<string, int> newMap)
        {
            var added = newMap.Keys.Except(oldMap.Keys, StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                .Select(k => k + " (" + newMap[k] + ")").ToList();
            var removed = oldMap.Keys.Except(newMap.Keys, StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                .Select(k => k + " (" + oldMap[k] + ")").ToList();
            var changed = newMap.Keys.Intersect(oldMap.Keys, StringComparer.OrdinalIgnoreCase)
                .Where(k => newMap[k] != oldMap[k])
                .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                .Select(k => k + " " + oldMap[k] + "→" + newMap[k]).ToList();
            var parts = new List<string>();
            if (added.Count > 0) parts.Add("Added: " + string.Join(", ", added));
            if (removed.Count > 0) parts.Add("Removed: " + string.Join(", ", removed));
            if (changed.Count > 0) parts.Add("Changed: " + string.Join(", ", changed));
            var s = string.Join("; ", parts);
            return string.IsNullOrWhiteSpace(s) ? "Vendor changed" : s;
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost]
        [ValidateInput(false)]
        [Route("TrApproverSubmit")]
        public ActionResult TrApproverSubmit(ApproverDetailsDto dto)
        {
            if (dto == null || dto.requestId <= 0)
                return Json(new { ok = false, msg = "Invalid payload." });
            var hdr = TrRequestService.GetId(dto.requestId);
            if (hdr == null) return HttpNotFound("Request not found");
            if (dto.details != null)
            {
                if (!string.IsNullOrWhiteSpace(dto.tempKey) && !string.IsNullOrWhiteSpace(hdr.SPK_Number))
                {
                    dto.details = MaterializeTempAttachmentsOnDto(this, dto.tempKey, hdr.SPK_Number, dto.details);
                }
                var details = NormalizeIncomingDetails(dto.details, hdr.ID);
                hdr.Attachment = NormalizeAttachments(hdr.Attachment);
                TrRequestService.SaveAll(
                    hdr,
                    details,
                    null,
                    hdr.Status,
                    MapUploadRoot(this)
                );
                UpdateSnDuplicateRemarks(hdr.ID, details);
            }
            var mappedAction = "save";
            if (!string.IsNullOrWhiteSpace(dto.nextStatus))
            {
                var ns = dto.nextStatus.Trim().ToLowerInvariant();
                if (ns == "verified" || ns.StartsWith("approval")) mappedAction = "verify";
                else if (ns == "rejected") mappedAction = "reject";
                else if (ns == "revised") mappedAction = "revise";
            }
            var dto2 = new ApproverActionDto
            {
                requestId = dto.requestId,
                action = mappedAction,
                remarks = dto.remarks,
                details = null,
                tempKey = dto.tempKey
            };
            return TrApproverDoAction(dto2);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost]
        [ValidateInput(false)]
        [Route("TrApproverDoAction")]
        public ActionResult TrApproverDoAction(ApproverActionDto dto)
        {
            if (dto == null || dto.requestId <= 0)
                return Json(new { ok = false, msg = "Invalid payload." });
            var hdr = TrRequestService.GetId(dto.requestId);
            if (hdr == null) return HttpNotFound();
            var action = (dto.action ?? "").Trim().ToLowerInvariant();
            bool isSaveOnly = action == "save";
            bool isVerify = action == "verify";
            bool isReject = action == "reject";
            bool isRevise = action == "revise";
            var currentDetails = TrRequestDetailService.GetByRequest(hdr.ID) ?? new List<TrRequestDetail>();
            var oldMap = (currentDetails ?? new List<TrRequestDetail>())
                .Select(d => (d.Vendor ?? "").Trim())
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .GroupBy(v => v, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
            if (dto.details != null && dto.details.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(dto.tempKey) && !string.IsNullOrWhiteSpace(hdr.SPK_Number))
                    dto.details = MaterializeTempAttachmentsOnDto(this, dto.tempKey, hdr.SPK_Number, dto.details);
                currentDetails = NormalizeIncomingDetails(dto.details, hdr.ID);
            }

            if (dto.details == null || dto.details.Count == 0)
            {
                var needFix = currentDetails.Any(d => ((d.Attachment ?? "").IndexOf('/') >= 0) || ((d.Attachment ?? "").IndexOf('\\') >= 0));
                if (needFix)
                {
                    currentDetails = currentDetails.Select(d =>
                    {
                        d.Attachment = NormalizeAttachments(d.Attachment);
                        return d;
                    }).ToList();
                    TrRequestService.SaveAll(hdr, currentDetails, null, hdr.Status, MapUploadRoot(this));
                    UpdateSnDuplicateRemarks(hdr.ID, currentDetails);
                }
            }
            else
            {
                currentDetails = currentDetails.Select(d =>
                {
                    d.Attachment = NormalizeAttachments(d.Attachment);
                    return d;
                }).ToList();
            }

            if (isVerify)
            {
                var errors = ValidateForCurrentStatus(hdr.Status, currentDetails, "verify");
                if (errors.Count > 0)
                    return Json(new { ok = false, msg = "Validasi gagal.", errors });
            }
            if (dto.details != null && dto.details.Count > 0)
            {
                hdr.Attachment = NormalizeAttachments(hdr.Attachment);
                TrRequestService.SaveAll(hdr, currentDetails, null, hdr.Status, MapUploadRoot(this));
                UpdateSnDuplicateRemarks(hdr.ID, currentDetails);
            }
            var newMap = (currentDetails ?? new List<TrRequestDetail>())
                .Select(d => (d.Vendor ?? "").Trim())
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .GroupBy(v => v, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
            bool vendorChanged = false;
            if (dto.details != null && dto.details.Count > 0)
            {
                if (oldMap.Count != newMap.Count) vendorChanged = true;
                if (!vendorChanged)
                {
                    foreach (var kv in oldMap)
                    {
                        int c;
                        if (!newMap.TryGetValue(kv.Key, out c) || c != kv.Value) { vendorChanged = true; break; }
                    }
                }
            }
            if (vendorChanged)
            {
                try
                {
                    var beforeList = string.Join(", ", oldMap.Keys.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).Select(k => k + " (" + oldMap[k] + ")"));
                    var afterList = string.Join(", ", newMap.Keys.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).Select(k => k + " (" + newMap[k] + ")"));
                    var emailSvcVendor = new App.Service.SPK.EmailServiceSPK();
                    emailSvcVendor.SendSPK("vendor change", hdr.ID, hdr, 0, "Vendor list updated", null, null, beforeList, afterList);
                }
                catch { }
            }
            string nextStatus = hdr.Status ?? "Submitted";
            int levelForInsert = 0;
            if (isVerify)
            {
                var s = NormalizeStatus(hdr.Status);
                if (s == "submitted")
                {
                    nextStatus = "Approval 1";
                    levelForInsert = 1;
                }
                else if (s.StartsWith("approval 1"))
                {
                    nextStatus = "Approval 2";
                    levelForInsert = 2;
                }
                else if (s.StartsWith("approval 2"))
                {
                    nextStatus = "Completed";
                    levelForInsert = 3;
                }
                else if (s == "completed")
                {
                    return Json(new { ok = false, msg = "Request sudah Completed. Tidak dapat di-verify lagi." });
                }
                else if (s == "rejected" || s == "revised")
                {
                    return Json(new { ok = false, msg = "Tidak bisa Verify pada status: " + (hdr.Status ?? "-") });
                }
                else
                {
                    nextStatus = "Approval 1";
                    levelForInsert = 1;
                }
            }
            else if (isReject)
            {
                nextStatus = "Rejected";
            }
            else if (isRevise)
            {
                nextStatus = "Revised";
            }
            else
            {
                return Json(new { ok = true, id = hdr.ID, status = hdr.Status, msg = "Saved." });
            }

            var actorUser = (User?.Identity?.Name ?? "system");
            var sNow = NormalizeStatus(hdr.Status);
            if (sNow == "submitted")
            {
                hdr.By_Allor = actorUser;
                hdr.Remarks_Allor = dto.remarks ?? "";
            }
            else if (sNow.StartsWith("approval 1"))
            {
                hdr.By_Sourcing = actorUser;
                hdr.Remarks_Sourcing = dto.remarks ?? "";
            }
            else if (sNow.StartsWith("approval 2"))
            {
                hdr.By_Lead = actorUser;
                hdr.Remarks_Lead = dto.remarks ?? "";
            }

            try
            {
                using (var cn = new SqlConnection(WebConfigurationManager.ConnectionStrings[ConnName].ConnectionString))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        string username = actorUser;
                        string fullName = (Session?["FullName"] as string) ?? username;
                        string position = (Session?["Position"] as string) ?? "";
                        string branch = (Session?["Branch"] as string) ?? "";
                        hdr.Status = nextStatus;
                        hdr.Updated_Date = DateTime.Now;
                        hdr.Updated_By = username;
                        TrRequestService.Update(hdr, "U");
                        using (var cmd = new SqlCommand(@"
INSERT INTO [dbo].[tr_approver]
(ID_SPK, Username, Full_Name, Position, Branch, Approver_Level, Created_Date, Created_By, Updated_Date, Updated_By)
VALUES
(@ID_SPK, @Username, @Full_Name, @Position, @Branch, @Approver_Level, @Created_Date, @Created_By, @Updated_Date, @Updated_By);", cn, tx))
                        {
                            cmd.Parameters.Add("@ID_SPK", SqlDbType.Int).Value = hdr.ID;
                            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 200).Value = (object)username ?? DBNull.Value;
                            cmd.Parameters.Add("@Full_Name", SqlDbType.NVarChar, 200).Value = (object)fullName ?? DBNull.Value;
                            cmd.Parameters.Add("@Position", SqlDbType.NVarChar, 200).Value = (object)position ?? DBNull.Value;
                            cmd.Parameters.Add("@Branch", SqlDbType.NVarChar, 200).Value = (object)branch ?? DBNull.Value;
                            cmd.Parameters.Add("@Approver_Level", SqlDbType.Int).Value = isVerify ? levelForInsert : 0;
                            cmd.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.Add("@Created_By", SqlDbType.NVarChar, 200).Value = username;
                            cmd.Parameters.Add("@Updated_Date", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.Add("@Updated_By", SqlDbType.NVarChar, 200).Value = username;
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand(@"
INSERT INTO [dbo].[tr_approval_history]
(SPK_Number, Project_Name, Approver_Full_Name, Approver_Position, Approval_Status, Approval_Date, Remaks, Created_Date, Created_By, Updated_Date, Updated_By)
VALUES
(@SPK_Number, @Project_Name, @Approver_Full_Name, @Approver_Position, @Approval_Status, @Approval_Date, @Remaks, @Created_Date, @Created_By, @Updated_Date, @Updated_By);", cn, tx))
                        {
                            cmd.Parameters.Add("@SPK_Number", SqlDbType.NVarChar, 100).Value = (object)hdr.SPK_Number ?? DBNull.Value;
                            cmd.Parameters.Add("@Project_Name", SqlDbType.NVarChar, 300).Value = (object)hdr.Project_Name ?? DBNull.Value;
                            cmd.Parameters.Add("@Approver_Full_Name", SqlDbType.NVarChar, 200).Value = (object)fullName ?? DBNull.Value;
                            cmd.Parameters.Add("@Approver_Position", SqlDbType.NVarChar, 200).Value = (object)position ?? DBNull.Value;
                            cmd.Parameters.Add("@Approval_Status", SqlDbType.NVarChar, 100).Value = (object)nextStatus ?? DBNull.Value;
                            cmd.Parameters.Add("@Approval_Date", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.Add("@Remaks", SqlDbType.NVarChar, -1).Value = (object)(dto.remarks ?? "") ?? DBNull.Value;
                            cmd.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.Add("@Created_By", SqlDbType.NVarChar, 200).Value = username;
                            cmd.Parameters.Add("@Updated_Date", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.Add("@Updated_By", SqlDbType.NVarChar, 200).Value = username;
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, msg = "DB error: " + ex.Message });
            }
            try
            {
                var emailSvc = new App.Service.SPK.EmailServiceSPK();
                var detailsLatest = TrRequestDetailService.GetByRequest(hdr.ID) ?? new List<TrRequestDetail>();
                byte[] pdfBytes = null;
                string pdfName = null;
                try
                {
                    pdfBytes = App.Service.SPK.PdfServiceSPK.GenerateFormPdfBytes(hdr, detailsLatest);
                    var spk = (hdr.SPK_Number ?? "Work Order Request").Replace("/", "_").Replace("\\", "_").Trim();
                    if (string.IsNullOrEmpty(spk)) spk = "Work Order Request";
                    pdfName = $"CompletionOfUnit_{spk}_{DateTime.Now:yyyyMMddHHmm}.pdf";
                }
                catch
                {
                    pdfBytes = null;
                    pdfName = null;
                }
                if (isVerify)
                {
                    emailSvc.SendSPK("approve", hdr.ID, hdr, levelForInsert, dto.remarks, pdfName, pdfBytes);
                }
                else if (isReject)
                {
                    emailSvc.SendSPK("reject", hdr.ID, hdr, 0, dto.remarks, pdfName, pdfBytes);
                }
                else if (isRevise)
                {
                    emailSvc.SendSPK("revise", hdr.ID, hdr, 0, dto.remarks, pdfName, pdfBytes);
                }
            }
            catch
            {
            }
            if (isVerify && string.Equals(hdr.Status, "Approval 2", StringComparison.OrdinalIgnoreCase))
            {
                try { PostApproval2ToMCA(hdr); } catch { }
            }
            return Json(new
            {
                ok = true,
                id = hdr.ID,
                status = hdr.Status,
                msg = (isVerify ? "Approval berhasil." : (isReject ? "Rejected." : "Revised."))
            });
        }

        private string GetPrTeamUserIdsByDivision(string division)
        {
            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs) || string.IsNullOrWhiteSpace(division)) return "";

            try
            {
                var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
SELECT NULLIF(LTRIM(RTRIM(scis_id)), '')
FROM [dbo].[mt_user]
WHERE Employee_Role = @role
  AND NULLIF(LTRIM(RTRIM(SPK_Division)), '') = @div;", cn))
                {
                    cmd.Parameters.Add("@role", SqlDbType.NVarChar, 200).Value = "PPSC Allor";
                    cmd.Parameters.Add("@div", SqlDbType.NVarChar, 50).Value = division.Trim();
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            var id = rd.IsDBNull(0) ? null : (rd.GetString(0) ?? "").Trim();
                            if (!string.IsNullOrWhiteSpace(id)) set.Add(id);
                        }
                    }
                }
                return string.Join(",", set.OrderBy(x => x, StringComparer.OrdinalIgnoreCase));
            }
            catch
            {
                return "";
            }
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost]
        [ValidateInput(false)]
        [Route("TrApproverSendToPR")]
        public ActionResult TrApproverSendToPR(ApproverActionDto dto)
        {
            if (dto == null || dto.requestId <= 0)
                return Json(new { ok = false, msg = "Invalid payload." });

            if (!CurrentUserExistsInMtUser())
                return new HttpStatusCodeResult(403, "Forbidden");

            var ri = GetRoleInfo();
            var role = (ri != null ? ri.Role : "") ?? "";
            if (role.IndexOf("ppsc allor", StringComparison.OrdinalIgnoreCase) < 0 && (ri == null || !ri.IsSuperAdmin))
                return new HttpStatusCodeResult(403, "Forbidden");

            var hdr = TrRequestService.GetId(dto.requestId);
            if (hdr == null) return HttpNotFound("Request not found");

            var sNow = NormalizeStatus(hdr.Status);
            if (sNow != "submitted")
                return Json(new { ok = false, msg = "Hanya bisa Send to PR Team saat status Submitted." });

            var actorUser = (User?.Identity?.Name ?? "system");
            hdr.Status = "Complete Without SPK";
            hdr.Updated_Date = DateTime.Now;
            hdr.Updated_By = actorUser;
            hdr.By_Allor = actorUser;
            hdr.Remarks_Allor = dto.remarks ?? "";

            try
            {
                using (var cn = new SqlConnection(WebConfigurationManager.ConnectionStrings[ConnName].ConnectionString))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        string username = actorUser;
                        string fullName = (Session?["FullName"] as string) ?? username;
                        string position = (Session?["Position"] as string) ?? "";
                        string branch = (Session?["Branch"] as string) ?? "";

                        TrRequestService.Update(hdr, "U");

                        using (var cmd = new SqlCommand(@"
INSERT INTO [dbo].[tr_approver]
(ID_SPK, Username, Full_Name, Position, Branch, Approver_Level, Created_Date, Created_By, Updated_Date, Updated_By)
VALUES
(@ID_SPK, @Username, @Full_Name, @Position, @Branch, @Approver_Level, @Created_Date, @Created_By, @Updated_Date, @Updated_By);", cn, tx))
                        {
                            cmd.Parameters.Add("@ID_SPK", SqlDbType.Int).Value = hdr.ID;
                            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 200).Value = (object)username ?? DBNull.Value;
                            cmd.Parameters.Add("@Full_Name", SqlDbType.NVarChar, 200).Value = (object)fullName ?? DBNull.Value;
                            cmd.Parameters.Add("@Position", SqlDbType.NVarChar, 200).Value = (object)position ?? DBNull.Value;
                            cmd.Parameters.Add("@Branch", SqlDbType.NVarChar, 200).Value = (object)branch ?? DBNull.Value;
                            cmd.Parameters.Add("@Approver_Level", SqlDbType.Int).Value = 0;
                            cmd.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.Add("@Created_By", SqlDbType.NVarChar, 200).Value = username;
                            cmd.Parameters.Add("@Updated_Date", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.Add("@Updated_By", SqlDbType.NVarChar, 200).Value = username;
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new SqlCommand(@"
INSERT INTO [dbo].[tr_approval_history]
(SPK_Number, Project_Name, Approver_Full_Name, Approver_Position, Approval_Status, Approval_Date, Remaks, Created_Date, Created_By, Updated_Date, Updated_By)
VALUES
(@SPK_Number, @Project_Name, @Approver_Full_Name, @Approver_Position, @Approval_Status, @Approval_Date, @Remaks, @Created_Date, @Created_By, @Updated_Date, @Updated_By);", cn, tx))
                        {
                            cmd.Parameters.Add("@SPK_Number", SqlDbType.NVarChar, 100).Value = (object)hdr.SPK_Number ?? DBNull.Value;
                            cmd.Parameters.Add("@Project_Name", SqlDbType.NVarChar, 300).Value = (object)hdr.Project_Name ?? DBNull.Value;
                            cmd.Parameters.Add("@Approver_Full_Name", SqlDbType.NVarChar, 200).Value = (object)fullName ?? DBNull.Value;
                            cmd.Parameters.Add("@Approver_Position", SqlDbType.NVarChar, 200).Value = (object)position ?? DBNull.Value;
                            cmd.Parameters.Add("@Approval_Status", SqlDbType.NVarChar, 100).Value = "Complete Without SPK";
                            cmd.Parameters.Add("@Approval_Date", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.Add("@Remaks", SqlDbType.NVarChar, -1).Value = (object)(dto.remarks ?? "") ?? DBNull.Value;
                            cmd.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.Add("@Created_By", SqlDbType.NVarChar, 200).Value = username;
                            cmd.Parameters.Add("@Updated_Date", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.Parameters.Add("@Updated_By", SqlDbType.NVarChar, 200).Value = username;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, msg = "DB error: " + ex.Message });
            }

            try
            {
                var emailSvc = new App.Service.SPK.EmailServiceSPK();

                var requesterTo = emailSvc.ResolveEmailsForUserIds(hdr.PIC);
                var prUserIds = GetPrTeamUserIdsByDivision(hdr.Division);
                var prTo = emailSvc.ResolveEmailsForUserIds(prUserIds);

                emailSvc.SendTemplateTo("complete_without_spk_requester", hdr.ID, hdr, 0, dto.remarks, requesterTo);
                emailSvc.SendTemplateTo("complete_without_spk_prteam", hdr.ID, hdr, 0, dto.remarks, prTo);
            }
            catch
            {
            }

            return Json(new { ok = true, id = hdr.ID, status = hdr.Status, msg = "Sent to PR Team." });
        }


        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrApproverManagement")]
        [HttpGet]
        [Route("Approver/CoU/Attachment/DownloadTemp/{requestId:int}")]
        public ActionResult ApproverCoUAttachmentDownloadTemp(int requestId, string tempKey, string name)
        {
            if (requestId <= 0 || string.IsNullOrWhiteSpace(tempKey) || string.IsNullOrWhiteSpace(name))
                return new HttpStatusCodeResult(400, "Bad request");
            var safeName = Path.GetFileName(name);
            var root = MapUploadRoot(this);
            var tempDir = Path.Combine(root, "tmp", tempKey);
            var filePath = Path.Combine(tempDir, safeName);
            if (!System.IO.File.Exists(filePath)) return HttpNotFound("File not found");
            string contentType = "application/octet-stream";
            try { contentType = System.Web.MimeMapping.GetMimeMapping(safeName); } catch { }
            return File(filePath, contentType, safeName);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost]
        [Route("TrApproverApproveById")]
        public ActionResult TrApproverApproveById(int id, string remarks)
        {
            var dto = new ApproverActionDto
            {
                requestId = id,
                action = "verify",
                remarks = remarks
            };
            return TrApproverDoAction(dto);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost]
        [Route("TrApproverRejectById")]
        public ActionResult TrApproverRejectById(int id, string remarks)
        {
            var dto = new ApproverActionDto
            {
                requestId = id,
                action = "reject",
                remarks = remarks
            };
            return TrApproverDoAction(dto);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrApproverManagement")]
        [HttpGet]
        [Route("TrApproverManagementDelete/{id:int}")]
        public ActionResult TrApproverManagementDelete(int id)
        {
            ViewBag.crudMode = "D";
            var data = InitializeEntity(id);
            if (data == null) return HttpNotFound();
            return PartialView("~/Views/SPK/TrRequestManagement.iud.cshtml", data);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsDeleted, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost, ValidateAntiForgeryToken]
        [Route("TrApproverManagementDelete")]
        public ActionResult TrApproverManagementDelete(TrRequest items)
        {
            ViewBag.crudMode = "D";
            if (!ModelState.IsValid) return PartialView("~/Views/SPK/TrRequestManagement.iud.cshtml", items);
            TrRequestService.Update(items, "D");
            return JsonCRUDMessage("D");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsDeleted, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost]
        [Route("TrApproverManagementDeleteById")]
        public ActionResult TrApproverManagementDeleteById(int id)
        {
            var item = TrRequestService.GetId(id);
            TrRequestService.Update(item, "D");
            return JsonCRUDMessage("D");
        }

        private static List<TrRequestDetail> NormalizeIncomingDetails(List<DetailRowDtoCompat> detailsIncoming, int idSpk)
        {
            var list = detailsIncoming ?? new List<DetailRowDtoCompat>();
            var filtered = list.Where(r =>
                !(string.IsNullOrWhiteSpace(r.Category) &&
                  string.IsNullOrWhiteSpace(r.Type_Unit) &&
                  string.IsNullOrWhiteSpace(r.Serial_Number) &&
                  string.IsNullOrWhiteSpace(r.Request_Type) &&
                  string.IsNullOrWhiteSpace(r.Vendor) &&
                  string.IsNullOrWhiteSpace(r.Email_Vendor) &&
                  string.IsNullOrWhiteSpace(r.Number_PR) &&
                  string.IsNullOrWhiteSpace(r.UOM) &&
                  string.IsNullOrWhiteSpace(r.Model) &&
                  string.IsNullOrWhiteSpace(r.Attachment_Detail) &&
                  string.IsNullOrWhiteSpace(r.Notes)));
            var details = new List<TrRequestDetail>();
            foreach (var r in filtered)
            {
                var det = new TrRequestDetail();
                det.ID_SPK = idSpk;
                det.Vendor = (r.Vendor ?? "").Trim();
                det.Category = (r.Category ?? "").Trim();
                det.UOM = (r.UOM ?? "").Trim();
                det.Model = (r.Model ?? "").Trim();
                det.Type_Unit = (r.Type_Unit ?? "").Trim();
                det.Qty = (r.Qty.HasValue && r.Qty.Value > 0) ? r.Qty.Value : 1;
                det.Serial_Number = (r.Serial_Number ?? "").Trim();
                det.Request_Type = (r.Request_Type ?? "").Trim();
                det.Email_Vendor = (r.Email_Vendor ?? "").Trim();
                det.Number_PR = (r.Number_PR ?? "").Trim();
                det.Attachment = NormalizeAttachments(r.Attachment_Detail);
                det.Notes = (r.Notes ?? "").Trim();
                details.Add(det);
            }
            return details;
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost]
        [Route("Approver/CoU/Attachment/DeleteTemp/{requestId:int}")]
        public ActionResult ApproverCoUAttachmentDeleteTemp(int requestId, string tempKey, string name)
        {
            if (requestId <= 0 || string.IsNullOrWhiteSpace(tempKey) || string.IsNullOrWhiteSpace(name))
                return new HttpStatusCodeResult(400, "Bad request");
            try
            {
                var safeName = Path.GetFileName(name);
                var root = MapUploadRoot(this);
                var tempDir = Path.Combine(root, "tmp", tempKey);
                var filePath = Path.Combine(tempDir, safeName);
                if (!System.IO.File.Exists(filePath))
                    return Json(new { ok = false, msg = "File not found." });
                if (!IsUnderRoot(root, filePath))
                    return new HttpStatusCodeResult(403, "Forbidden");
                System.IO.File.Delete(filePath);
                try
                {
                    if (Directory.Exists(tempDir) && !Directory.EnumerateFileSystemEntries(tempDir).Any())
                        Directory.Delete(tempDir, true);
                }
                catch { }
                return Json(new { ok = true, deleted = safeName });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, msg = ex.Message });
            }
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrApproverManagement")]
        [HttpPost]
        [Route("Approver/CoU/Attachment/Delete/{requestId:int}")]
        public ActionResult ApproverCoUAttachmentDelete(int requestId, string name)
        {
            if (requestId <= 0 || string.IsNullOrWhiteSpace(name))
                return new HttpStatusCodeResult(400, "Bad request");
            try
            {
                var safeName = Path.GetFileName(name);
                var root = MapUploadRoot(this);
                var hdr = TrRequestService.GetId(requestId);
                if (hdr == null) return HttpNotFound("Request not found");
                var spkSafe = string.IsNullOrWhiteSpace(hdr.SPK_Number) ? null : hdr.SPK_Number.Replace("/", "_");
                var candidates = new List<string>();
                if (!string.IsNullOrWhiteSpace(spkSafe))
                {
                    var spkDir = Path.Combine(root, spkSafe);
                    if (Directory.Exists(spkDir))
                        candidates.AddRange(SearchFiles(spkDir, safeName));
                }
                var idDir = Path.Combine(root, requestId.ToString());
                if (Directory.Exists(idDir))
                    candidates.AddRange(SearchFiles(idDir, safeName));
                if (candidates.Count == 0 && Directory.Exists(root))
                    candidates.AddRange(SearchFiles(root, safeName));
                var target = candidates.FirstOrDefault(p => System.IO.File.Exists(p) && IsUnderRoot(root, p));
                if (string.IsNullOrWhiteSpace(target))
                    return Json(new { ok = false, msg = "File not found." });
                System.IO.File.Delete(target);
                return Json(new { ok = true, deleted = safeName });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, msg = ex.Message });
            }
        }

        private static string ToAsciiSemicolons(string s)
        {
            return (s ?? string.Empty).Replace('；', ';').Replace('︔', ';').Replace('﹔', ';');
        }

        private static IEnumerable<string> SplitList(string raw)
        {
            return ToAsciiSemicolons(raw)
                .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => (x ?? "").Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x));
        }

        private static bool IsAlnum(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            foreach (var ch in s) if (!char.IsLetterOrDigit(ch)) return false;
            return true;
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var idx = email.IndexOf('@');
                if (idx <= 0 || idx >= email.Length - 3) return false;
                var dot = email.LastIndexOf('.');
                return dot > idx + 1 && dot < email.Length - 1;
            }
            catch { return false; }
        }

        private static string NormalizeStatus(string s)
        {
            s = (s ?? "").Trim().ToLowerInvariant();
            s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+", " ");
            return s;
        }

        private List<string> ValidateForCurrentStatus(string statusNow, IEnumerable<App.Data.Domain.SPK.TrRequestDetail> details, string action)
        {
            var errs = new List<string>();
            var s = NormalizeStatus(statusNow);
            var isSubmitted = (s == "submitted");
            var isApproval1 = s.StartsWith("approval 1");
            var requireAttachment = isApproval1 && string.Equals(action ?? "", "verify", StringComparison.OrdinalIgnoreCase);
            var i = 0;
            foreach (var r in details ?? Enumerable.Empty<App.Data.Domain.SPK.TrRequestDetail>())
            {
                i++;
                if (string.IsNullOrWhiteSpace(r.Category) ||
                    string.IsNullOrWhiteSpace(r.Type_Unit) ||
                    (r.Qty <= 0) ||
                    string.IsNullOrWhiteSpace(r.Serial_Number))
                {
                    errs.Add($"Baris {i}: Category, Detail Category (Type_Unit), Qty, dan SN wajib.");
                    continue;
                }
                var sns = SplitList(r.Serial_Number);
                if (!sns.Any() || !sns.All(IsAlnum))
                {
                    errs.Add($"Baris {i}: Format SN harus alfanumerik; multi SN dipisah ';' tanpa spasi/simbol lain.");
                }
                if (isApproval1)
                {
                    if (!string.IsNullOrWhiteSpace(r.Vendor) && string.IsNullOrWhiteSpace(r.Email_Vendor))
                    {
                        errs.Add($"Baris {i}: Email Vendor wajib diisi karena Vendor terisi.");
                    }
                    if (!string.IsNullOrWhiteSpace(r.Email_Vendor))
                    {
                        var emails = SplitList(r.Email_Vendor);
                        if (!emails.All(IsValidEmail))
                            errs.Add($"Baris {i}: Format Email Vendor tidak valid. Gunakan ';' sebagai pemisah.");
                    }
                    if (requireAttachment)
                    {
                        var atts = SplitList(r.Attachment);
                        if (!atts.Any())
                            errs.Add($"Baris {i}: Attachment wajib untuk Approve/Verify di Approval 1.");
                    }
                }
            }
            return errs;
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrApproverManagement")]
        [HttpGet]
        [Route("TrApproverValidateReady/{id:int}")]
        public ActionResult TrApproverValidateReady(int id, string action = "verify")
        {
            if (id <= 0) return new HttpStatusCodeResult(400, "Bad request");
            var hdr = TrRequestService.GetId(id);
            if (hdr == null) return HttpNotFound("Request not found");
            var details = TrRequestDetailService.GetByRequest(id) ?? new List<TrRequestDetail>();
            var errors = ValidateForCurrentStatus(hdr.Status, details, action);
            return Json(new
            {
                ok = errors.Count == 0,
                status = hdr.Status,
                action = (action ?? "verify"),
                errors = errors
            }, JsonRequestBehavior.AllowGet);
        }

        private void LogMcaPost(int? requestId, string spkNumber, string payloadJson, string status, string errorMessage)
        {
            var cs = WebConfigurationManager.ConnectionStrings[ConnName].ConnectionString;
            using (var cn = new SqlConnection(cs))
            using (var cmd = new SqlCommand(@"
INSERT INTO [dbo].[spk_mca_post_log]
(RequestId, SPK_Number, Payload_Json, Status, Error_Message, Created_Date, Created_By)
VALUES (@rid, @spk, @payload, @status, @err, GETDATE(), @by);", cn))
            {
                cmd.Parameters.Add("@rid", SqlDbType.Int).Value = (object)requestId ?? DBNull.Value;
                cmd.Parameters.Add("@spk", SqlDbType.NVarChar, 100).Value = (object)spkNumber ?? DBNull.Value;
                cmd.Parameters.Add("@payload", SqlDbType.NVarChar, -1).Value = (object)payloadJson ?? DBNull.Value;
                cmd.Parameters.Add("@status", SqlDbType.NVarChar, 50).Value = (object)status ?? DBNull.Value;
                cmd.Parameters.Add("@err", SqlDbType.NVarChar, -1).Value = (object)errorMessage ?? DBNull.Value;
                cmd.Parameters.Add("@by", SqlDbType.NVarChar, 200).Value = (User?.Identity?.Name ?? "system");
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            try
            {
                var http = System.Web.HttpContext.Current;
                var appRoot = http != null
                    ? http.Server.MapPath("~/")
                    : AppDomain.CurrentDomain.BaseDirectory;

                var logDir = Path.Combine(appRoot, "Log");
                if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);

                var mcaBase = WebConfigurationManager.AppSettings["McaApiBaseUrl"];
                var endpoint = mcaBase.TrimEnd('/') + "/api/MyRequest";

                var ser = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

                object errorValue = errorMessage;
                if (!string.IsNullOrWhiteSpace(errorMessage))
                {
                    var trimmed = errorMessage.TrimStart();
                    if (trimmed.StartsWith("{") || trimmed.StartsWith("["))
                    {
                        try
                        {
                            errorValue = ser.DeserializeObject(errorMessage);
                        }
                        catch
                        {
                            errorValue = errorMessage;
                        }
                    }
                }

                object payloadValue = payloadJson;
                if (!string.IsNullOrWhiteSpace(payloadJson))
                {
                    var trimmed = payloadJson.TrimStart();
                    if (trimmed.StartsWith("{") || trimmed.StartsWith("["))
                    {
                        try
                        {
                            payloadValue = ser.DeserializeObject(payloadJson);
                        }
                        catch
                        {
                            payloadValue = payloadJson;
                        }
                    }
                }

                var logObj = new
                {
                    RequestId = requestId,
                    SPK_Number = spkNumber,
                    Endpoint = endpoint,
                    Status = status,
                    Error_Message = errorValue,
                    Created_Date = DateTime.Now.ToString("o", CultureInfo.InvariantCulture),
                    Created_By = (User?.Identity?.Name ?? "system"),
                    Payload_Json = payloadValue
                };

                var json = ser.Serialize(logObj);

                var fileName = "SPK-Centralize-" + DateTime.Now.ToString("yyyyMMdd") + ".json";
                var fullPath = Path.Combine(logDir, fileName);

                System.IO.File.AppendAllText(fullPath, json + Environment.NewLine, Encoding.UTF8);
            }
            catch
            {
            }
        }



        private string GetNextApproverXupjCsv()
        {
            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs)) return null;
            try
            {
                var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
            SELECT NULLIF(LTRIM(RTRIM(Employee_xupj)), '')
            FROM [dbo].[mt_user]
            WHERE Employee_Role = @role;", cn))
                {
                    cmd.Parameters.Add("@role", SqlDbType.NVarChar, 200).Value = "Sourcing Lead Trading";
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            var x = rd.IsDBNull(0) ? null : (rd.GetString(0) ?? "").Trim();
                            if (!string.IsNullOrWhiteSpace(x)) set.Add(x);
                        }
                    }
                }
                if (set.Count == 0) return "";
                var list = set.OrderBy(s => s, StringComparer.OrdinalIgnoreCase).ToList();
                return string.Join(",", list);
            }
            catch
            {
                return null;
            }
        }

        private string BuildMcaFieldData(TrRequest hdr, IEnumerable<TrRequestDetail> details)
        {
            var ser = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            var baseUrlFile = GetUrlApiScisFromDb();
            if (string.IsNullOrWhiteSpace(baseUrlFile))
                baseUrlFile = WebConfigurationManager.AppSettings["UrlApiScis"];

            Func<string, string> enc = s => HttpUtility.UrlEncode(s ?? "");
            var requestorXupj = LookupXupjFromPic(hdr.PIC) ?? (hdr.PIC ?? "");
            var byAllorXupj = LookupXupjFromPic(hdr.By_Allor) ?? (hdr.By_Allor ?? "");
            var bySourcingXupj = LookupXupjFromPic(hdr.By_Sourcing) ?? (hdr.By_Sourcing ?? "");
            var byLeadXupj = LookupXupjFromPic(hdr.By_Lead) ?? (hdr.By_Lead ?? "");
            var nextApproverCsv = GetNextApproverXupjCsv() ?? "";

            var detail = new List<object>();
            foreach (var d in details ?? Enumerable.Empty<TrRequestDetail>())
            {
                var firstFileName = SplitList(d.Attachment).Select(a => Path.GetFileName(a) ?? "").FirstOrDefault() ?? "";
                var fileUrl = string.IsNullOrWhiteSpace(firstFileName)
                    ? ""
                    : (baseUrlFile + "/api/Centralize/CoU/Attachment/Download/" + hdr.ID + "?name=" + enc(firstFileName));

                detail.Add(new Dictionary<string, object> {
            { "id_spk", hdr.ID.ToString() },
            { "vendor_name", d.Vendor ?? "" },
            { "request_type", d.Request_Type ?? "" },
            { "category", d.Category ?? "" },
            { "detail_category", d.Type_Unit ?? "" },
            { "model", d.Model ?? ""  },
            { "qty", (d.Qty ?? 1).ToString() },
            { "uom", d.UOM ?? "" },
            { "serial_number", d.Serial_Number ?? "" },
            { "email_vendor", d.Email_Vendor ?? "" },
            { "number_pr", string.IsNullOrWhiteSpace(d.Number_PR) ? null : d.Number_PR },
            { "support_doc_name", firstFileName },
            { "url", fileUrl },
            { "notes", d.Notes ?? "" }
        });
            }

            var mand = new List<object>();
            foreach (var a in SplitList(hdr.Attachment))
            {
                var fn = Path.GetFileName(a) ?? "";
                mand.Add(new Dictionary<string, object> {
            { "spk_number", hdr.SPK_Number ?? "" },
            { "file_name", fn },
            { "url", baseUrlFile + "/api/Centralize/Attachment/Download/" + hdr.ID + "?name=" + enc(fn) }
        });
            }

            var root = new Dictionary<string, object> {
        { "request_id", hdr.ID.ToString() },
        { "spk_number", hdr.SPK_Number ?? "" },
        { "requestor_name_user", requestorXupj },
        { "remarks_requestor", hdr.Remarks },
        { "project_name", hdr.Project_Name ?? "" },
        { "customer_name", hdr.Customer_Name ?? "" },
        { "type_product", hdr.Type_Product ?? "" },
        { "division", hdr.Division ?? "" },
        { "start_date", hdr.Start_Date.HasValue ? hdr.Start_Date.Value.ToString("o", CultureInfo.InvariantCulture) : null },
        { "end_date", hdr.End_Date.HasValue ? hdr.End_Date.Value.ToString("o", CultureInfo.InvariantCulture) : null },
        { "by_allor", byAllorXupj },
        { "remarks_allor", hdr.Remarks_Allor ?? "" },
        { "by_sourcing", bySourcingXupj },
        { "remarks_sourcing", hdr.Remarks_Sourcing ?? "" },
        { "by_lead", byLeadXupj },
        { "remarks_lead", hdr.Remarks_Lead ?? "" },
        { "detail_item", detail },  
        { "mandatory_doc", mand },
        { "__PARAM__", new Dictionary<string, object> {
            { "spk_number", hdr.SPK_Number ?? "" },
            { "type_request", string.Equals(hdr.Trading, "Yes", StringComparison.OrdinalIgnoreCase) ? "Trading" : "Non Trading" },
            { "next_approver", nextApproverCsv }
        } }
    };

            return ser.Serialize(root);
        }

        private string GetUrlApiScisFromDb()
        {
            var cs = WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs)) return null;

            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP (1) Url_Value
FROM [SPK].[dbo].[mt_url]
WHERE Url_Name = @name
  AND ISNULL(Url_Status, 1) = 1
ORDER BY ETL_Date DESC, Id DESC;", cn))
                {
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = "UrlApiScis";
                    cn.Open();
                    var o = cmd.ExecuteScalar();
                    var url = (o == null || o == DBNull.Value) ? null : Convert.ToString(o).Trim();
                    if (string.IsNullOrWhiteSpace(url)) return null;

                    Uri uri;
                    if (!Uri.TryCreate(url, UriKind.Absolute, out uri)) return null;
                    if (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                        return null;

                    return uri.ToString();
                }
            }
            catch
            {
                return null;
            }
        }



        private void PostApproval2ToMCA(TrRequest hdr)
        {
            var details = TrRequestDetailService.GetByRequest(hdr.ID) ?? new List<TrRequestDetail>();
            var fieldData = BuildMcaFieldData(hdr, details);
            var ser = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            var requestorXupj = LookupXupjFromPic(hdr.PIC) ?? (hdr.PIC ?? "");
            var actionValue = string.IsNullOrWhiteSpace(hdr.By_Lead) ? "submit" : "revise";

            var payloadObj = new Dictionary<string, object>
    {
        { "AppId", "21" },
        { "DocumentNumber", hdr.SPK_Number ?? "" },
        { "Requestor", requestorXupj },
        { "FieldData", ser.DeserializeObject(fieldData) },
        { "Action", actionValue },
        { "Comment", "" },
        { "DeviceSource", "Web" }
    };

            var payloadJson = ser.Serialize(payloadObj);

            var sb = new StringBuilder();
            sb.Append("AppId=").Append(Uri.EscapeDataString("21"));
            sb.Append("&DocumentNumber=").Append(Uri.EscapeDataString(hdr.SPK_Number ?? ""));
            sb.Append("&Requestor=").Append(Uri.EscapeDataString(requestorXupj));
            sb.Append("&FieldData=").Append(Uri.EscapeDataString(fieldData));
            sb.Append("&Action=").Append(Uri.EscapeDataString(actionValue));
            sb.Append("&Comment=").Append(Uri.EscapeDataString(string.Empty));
            sb.Append("&DeviceSource=").Append(Uri.EscapeDataString("Web"));

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            string statusStr = null;
            string errorStr = null;
            var mcaBase = WebConfigurationManager.AppSettings["McaApiBaseUrl"];
            var endpoint = mcaBase.TrimEnd('/') + "/api/MyRequest";

            try
            {
                var req = (HttpWebRequest)WebRequest.Create(endpoint);
                req.Method = "POST";

                //var token = System.Web.HttpContext.Current.Session["tu-auth-token"] as string;
                var token = "";
                if (string.IsNullOrWhiteSpace(token))
                {
                    req.Headers["Authorization"] = "Bearer DEV.MODE";
                }
                else
                {
                    req.Headers["Authorization"] = token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                        ? token
                        : "Bearer " + token;
                }

                req.ContentType = "application/x-www-form-urlencoded";
                req.ContentLength = bytes.Length;

                using (var s = req.GetRequestStream())
                    s.Write(bytes, 0, bytes.Length);

                using (var resp = (HttpWebResponse)req.GetResponse())
                {
                    statusStr = "Sent(" + ((int)resp.StatusCode).ToString() + ")";
                }
            }
            catch (WebException wex)
            {
                var http = wex.Response as HttpWebResponse;
                statusStr = http != null ? "Fail(" + ((int)http.StatusCode).ToString() + ")" : "Fail";

                try
                {
                    using (var rs = wex.Response != null ? wex.Response.GetResponseStream() : null)
                    using (var reader = rs != null ? new StreamReader(rs, Encoding.UTF8) : null)
                    {
                        var body = reader != null ? reader.ReadToEnd() : null;
                        errorStr = string.IsNullOrWhiteSpace(body) ? wex.Message : body;
                    }
                }
                catch
                {
                    errorStr = wex.Message;
                }
            }
            catch (Exception ex)
            {
                statusStr = "Fail";
                errorStr = ex.Message;
            }
            finally
            {
                if (string.IsNullOrWhiteSpace(statusStr) || statusStr.StartsWith("Fail", StringComparison.OrdinalIgnoreCase))
                {
                    try { NotifyMcaFailure(payloadJson, statusStr ?? "Fail", errorStr); } catch { }
                }

                LogMcaPost(hdr.ID, hdr.SPK_Number, payloadJson, statusStr ?? "Fail", errorStr);
            }
        }



        private void NotifyMcaFailure(string payloadJson, string status, string errorMessage)
        {
            var recipients = WebConfigurationManager.AppSettings["McaFailureRecipients"];
            if (string.IsNullOrWhiteSpace(recipients)) return;
            var tos = recipients.Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var smtpAddress = "mail.tmt.co.id";
            var smtpSSL = false;
            var smtpAuthAnonymous = false;
            var smtpPort = 25;
            var smtpTimeout = 1000000;
            var smtpUserName = "noreply@trakindo.co.id";
            var smtpPassword = "trakindo#1909";
            var fromEmail = smtpUserName;
            var fromDisplay = "Work Order Request System";
            using (var msg = new MailMessage())
            {
                msg.From = new MailAddress(fromEmail, fromDisplay, Encoding.UTF8);
                foreach (var t in tos) msg.To.Add(new MailAddress(t));
                msg.Subject = "MCA Post Failure";
                msg.IsBodyHtml = true;
                msg.BodyEncoding = Encoding.UTF8;
                msg.SubjectEncoding = Encoding.UTF8;
                var sb = new StringBuilder();
                sb.Append("<div>Post to MCA failed.</div>");
                sb.Append("<div>Status: ").Append(HttpUtility.HtmlEncode(status ?? "")).Append("</div>");
                sb.Append("<div>Error: ").Append(HttpUtility.HtmlEncode(errorMessage ?? "")).Append("</div>");
                sb.Append("<div>Payload:</div><pre>").Append(HttpUtility.HtmlEncode(payloadJson ?? "")).Append("</pre>");
                msg.Body = sb.ToString();
                using (var smtp = new SmtpClient(smtpAddress, smtpPort))
                {
                    smtp.EnableSsl = smtpSSL;
                    smtp.Timeout = smtpTimeout;
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.UseDefaultCredentials = false;
                    if (smtpAuthAnonymous)
                        smtp.Credentials = CredentialCache.DefaultNetworkCredentials;
                    else
                        smtp.Credentials = new NetworkCredential(smtpUserName, smtpPassword);
                    smtp.Send(msg);
                }
            }
        }

        private string LookupXupjFromPic(string pic)
        {
            var employeeId = (pic ?? "").Trim();
            if (string.IsNullOrWhiteSpace(employeeId)) return null;
            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs)) return null;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
            SELECT TOP (1) NULLIF(LTRIM(RTRIM(Employee_xupj)), '')
            FROM [dbo].[mt_user]
            WHERE scis_id = @id;", cn))
                {
                    cmd.Parameters.Add("@id", SqlDbType.NVarChar, 200).Value = employeeId;
                    cn.Open();
                    var o = cmd.ExecuteScalar();
                    var xupj = (o == null || o == DBNull.Value) ? null : Convert.ToString(o).Trim();
                    return string.IsNullOrWhiteSpace(xupj) ? null : xupj;
                }
            }
            catch
            {
                return null;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("Env/PathInfo")]
        public ActionResult EnvPathInfo()
        {
            try
            {
                var appRoot = Server.MapPath("~/") ?? AppDomain.CurrentDomain.BaseDirectory;
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var currentDir = Directory.GetCurrentDirectory();
                var asmLocation = Assembly.GetExecutingAssembly().Location;
                var binDir = Path.GetDirectoryName(asmLocation);
                var processPath = Process.GetCurrentProcess().MainModule.FileName;
                var uploadRoot = MapUploadRoot(this);
                var root = Path.GetPathRoot(appRoot) ?? Path.GetPathRoot(baseDir);
                var parents = new List<string>();
                var di = new DirectoryInfo(appRoot);
                while (di != null)
                {
                    parents.Add(di.FullName);
                    di = di.Parent;
                }
                var drives = DriveInfo.GetDrives().Where(d => d.IsReady).Select(d => d.RootDirectory.FullName).ToList();

                return Json(new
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
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        private static List<string> SplitSnTokens(string sn)
        {
            return ToAsciiSemicolons(sn)
                .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => (x ?? "").Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.ToUpperInvariant())
                .ToList();
        }

        private static List<string> ComputeDuplicateSn(IEnumerable<TrRequestDetail> details)
        {
            var count = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var d in details ?? Enumerable.Empty<TrRequestDetail>())
            {
                var tokens = SplitSnTokens(d?.Serial_Number ?? "");
                foreach (var t in tokens)
                {
                    int c;
                    if (!count.TryGetValue(t, out c)) c = 0;
                    count[t] = c + 1;
                }
            }
            return count.Where(kv => kv.Value > 1).Select(kv => kv.Key).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static string UpsertSnDuplicateRemark(string current, List<string> dups)
        {
            var remarks = current ?? "";
            var has = Regex.IsMatch(remarks, @"^SN\s+Duplicate\s*:", RegexOptions.IgnoreCase | RegexOptions.Multiline);
            if (dups == null || dups.Count == 0)
            {
                if (!has) return remarks;
                var removed = Regex.Replace(remarks, @"(?:\r?\n)?^SN\s+Duplicate\s*:[^\r\n]*", "", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                return removed.TrimEnd();
            }
            var line = "SN Duplicate : " + string.Join(",", dups);
            if (has)
            {
                return Regex.Replace(remarks, @"^SN\s+Duplicate\s*:[^\r\n]*", line, RegexOptions.IgnoreCase | RegexOptions.Multiline);
            }
            return string.IsNullOrWhiteSpace(remarks) ? line : (remarks.TrimEnd() + Environment.NewLine + Environment.NewLine + line);
        }

        private void UpdateSnDuplicateRemarks(int requestId, IEnumerable<TrRequestDetail> detailsOpt = null)
        {
            var hdr = TrRequestService.GetId(requestId);
            if (hdr == null) return;

            var cs = WebConfigurationManager.ConnectionStrings[UserConnName]?.ConnectionString
                     ?? WebConfigurationManager.ConnectionStrings[ConnName]?.ConnectionString;

            if (!string.IsNullOrWhiteSpace(cs))
            {
                var dupCsv = GetDuplicateSnCsv(cs, requestId);
                var merged = MergeRemarksWithDuplicate(hdr.Remarks, dupCsv);
                if (!string.Equals(merged ?? "", hdr.Remarks ?? "", StringComparison.Ordinal))
                {
                    hdr.Remarks = merged;
                    TrRequestService.Update(hdr, "U");
                }
                return;
            }

            var details = detailsOpt != null ? detailsOpt.ToList() : (TrRequestDetailService.GetByRequest(requestId) ?? new List<TrRequestDetail>());
            var dups = ComputeDuplicateSn(details);
            var mergedFallback = UpsertSnDuplicateRemark(hdr.Remarks, dups);
            if (!string.Equals(mergedFallback ?? "", hdr.Remarks ?? "", StringComparison.Ordinal))
            {
                hdr.Remarks = mergedFallback;
                TrRequestService.Update(hdr, "U");
            }
        }

        private static string GetDuplicateSnCsv(string cs, int requestId)
        {
            var list = new List<string>();
            using (var cn = new SqlConnection(cs))
            using (var cmd = new SqlCommand(@"
WITH tokens AS (
    SELECT d.ID_SPK,
           UPPER(LTRIM(RTRIM(s.value))) AS token
    FROM [dbo].[tr_request_detail] d
    CROSS APPLY STRING_SPLIT(
        REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(ISNULL(d.Serial_Number,''), CHAR(13), ';'), CHAR(10), ';'), CHAR(9), ';'), N'；',';'), N'︔',';'),
        ';'
    ) s
),
current_req AS (
    SELECT DISTINCT token
    FROM tokens
    WHERE ID_SPK = @id AND LEN(token) > 0
),
global_counts AS (
    SELECT token, COUNT(*) AS cnt
    FROM tokens
    WHERE LEN(token) > 0
    GROUP BY token
)
SELECT c.token
FROM current_req c
JOIN global_counts g ON g.token = c.token
WHERE g.cnt >= 2
ORDER BY c.token;", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = requestId;
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var t = Convert.ToString(rd[0] ?? "").Trim();
                        if (!string.IsNullOrEmpty(t)) list.Add(t);
                    }
                }
            }
            return string.Join(",", list);
        }

        private static string MergeRemarksWithDuplicate(string remarks, string dupCsv)
        {
            var baseText = remarks ?? "";
            var nl = baseText.Contains("\r\n") ? "\r\n" : "\n";
            var lines = baseText.Replace("\r\n", "\n")
                .Split('\n')
                .Where(l => !l.TrimStart().StartsWith("SN Duplicate :", StringComparison.OrdinalIgnoreCase))
                .ToList();
            var clean = string.Join("\n", lines).TrimEnd();
            if (string.IsNullOrEmpty(dupCsv)) return clean.Replace("\n", nl);
            var appended = string.IsNullOrEmpty(clean) ? ("SN Duplicate : " + dupCsv) : (clean + "\n\nSN Duplicate : " + dupCsv);
            return appended.Replace("\n", nl);
        }
    }
}
