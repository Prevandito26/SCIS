using App.Data;
using App.Data.Domain.SPK;
using App.Domain;
using App.Service.SPK;
using App.Web.App_Start;
using App.Web.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace App.Web.Controllers.SPK
{
    [RoutePrefix("SPK")]
    public class TrRequestTradingHistoryController : App.Framework.Mvc.BaseController
    {
        private class TrRequestRowVM
        {
            public int ID { get; set; }
            public string SPK_Number { get; set; }
            public string Project_Name { get; set; }
            public string Customer_Name { get; set; }
            public string Trading { get; set; }
            public string SN_Merge { get; set; }
            public string Start_Date { get; set; }
            public string End_Date { get; set; }
            public string Type_Product { get; set; }
            public string Attachment { get; set; }
            public string Status { get; set; }
            public string PIC { get; set; }
            public string Updated_Date { get; set; }
            public string Division { get; set; }
        }

        public class TrRequestDetailBulkRow
        {
            public string Vendor { get; set; }
            public string Category { get; set; }
            public string Type_Unit { get; set; }
            public int? Qty { get; set; }
            public string Serial_Number { get; set; }
            public string Model { get; set; }
            public string UOM { get; set; }
            public string Request_Type { get; set; }
        }
        public class TrRequestDetailBulkReq
        {
            public int requestId { get; set; }
            public List<TrRequestDetailBulkRow> rows { get; set; }
        }
        public class TrRequestSaveAllDto
        {
            public TrRequest header { get; set; }
            public List<TrRequestDetail> details { get; set; }
            public string tempKey { get; set; }
            public string status { get; set; }
        }

        private static string Fmt(DateTime? dt, string fmt = "dd-MMM-yyyy") => dt.HasValue ? dt.Value.ToString(fmt) : "";
        private TrRequest InitializeEntity(int id) => TrRequestService.GetId(id);

        private static string MapUploadRoot(Controller ctrl)
        {
            var configured = WebConfigurationManager.AppSettings["UploadRootSPK"];
            if (!string.IsNullOrWhiteSpace(configured))
            {
                try { if (!Directory.Exists(configured)) Directory.CreateDirectory(configured); return configured; }
                catch { }
            }
            var root = ctrl.Server.MapPath("~/Upload/SPK");
            if (!Directory.Exists(root)) Directory.CreateDirectory(root);
            return root;
        }

        private static string SpkSafe(string spkNumber)
        {
            var spk = (spkNumber ?? "").Trim();
            if (string.IsNullOrWhiteSpace(spk)) spk = "SPK-UNKNOWN";
            return spk.Replace("/", "_").Replace("\\", "_");
        }
        private static string GetSpkFolder(Controller ctrl, string spkNumber)
        {
            var root = MapUploadRoot(ctrl);
            var dir = Path.Combine(root, SpkSafe(spkNumber));
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return dir;
        }
        private static string GetSpkFolderById(Controller ctrl, int id)
        {
            var hdr = TrRequestService.GetId(id);
            var spk = hdr?.SPK_Number ?? "SPK-UNKNOWN";
            return GetSpkFolder(ctrl, spk);
        }

        private static string GetLegacyReqFolder(Controller ctrl, int id)
        {
            var root = MapUploadRoot(ctrl);
            return Path.Combine(root, "REQ-" + id);
        }

        private static string SafeFileName(string fileName)
        {
            var name = Path.GetFileName(fileName ?? "");
            if (string.IsNullOrWhiteSpace(name)) return null;
            var invalid = Path.GetInvalidFileNameChars().Concat(new[] { ';' }).ToArray();
            foreach (var ch in invalid) name = name.Replace(ch, '_');
            return name.Trim();
        }
        private static bool IsPdf(string fileName, string contentType)
        {
            var extOk = string.Equals(Path.GetExtension(fileName ?? ""), ".pdf", StringComparison.OrdinalIgnoreCase);
            var ctOk = string.Equals(contentType ?? "", "application/pdf", StringComparison.OrdinalIgnoreCase);
            return extOk || ctOk;
        }

        private static IEnumerable<string> ParseNames(string semicolon)
        {
            return (semicolon ?? "")
                .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrEmpty(x));
        }
        private static string JoinNames(IEnumerable<string> names)
            => string.Join(";", (names ?? Enumerable.Empty<string>())
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => n.Trim()));

        private static string UniqueIfExists(string folder, string fileName)
        {
            var safe = SafeFileName(fileName);
            if (string.IsNullOrEmpty(safe)) return null;
            var dest = Path.Combine(folder, safe);
            if (!System.IO.File.Exists(dest)) return safe;
            var nameNoExt = Path.GetFileNameWithoutExtension(safe);
            var ext = Path.GetExtension(safe);
            var stamped = $"{nameNoExt}_{DateTime.Now:yyyyMMddHHmmssfff}{ext}";
            return stamped;
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestTradingHistory")]
        [Route("TrRequestTradingHistory")]
        public ActionResult TrRequestTradingHistory()
        {
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            PaginatorBoot.Remove("SessionTrRequest");
            return View("~/Views/SPK/TrRequestTradingHistory.cshtml");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestTradingHistory")]
        [HttpPost]
        [Route("TrRequestTradingHistoryPage")]
        public ActionResult TrRequestTradingHistoryPage_Post(
            int? limit,
            int? offset,
            string sort,
            string order,
            string search,
            string keyword
        )
        {
            PaginatorBoot.Remove("SessionTrRequest");
            return TrRequestTradingHistoryPageXt(limit, offset, sort, order, search, keyword);
        }

        private bool CurrentUserIsSuperAdmin()
        {
            var username = (User?.Identity?.Name ?? "").Trim();
            var cs = WebConfigurationManager.ConnectionStrings["spkConnection"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs)) return false;
            if (string.IsNullOrWhiteSpace(username)) return false;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP (1) Employee_Role
FROM [dbo].[mt_user]
WHERE scis_id = @scisId;", cn))
                {
                    cmd.Parameters.Add("@scisId", SqlDbType.NVarChar, 200).Value = username;
                    cn.Open();
                    var roleObj = cmd.ExecuteScalar();
                    var role = roleObj == null ? "" : Convert.ToString(roleObj).Trim();
                    return role.Equals("Super Admin", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch
            {
                return false;
            }
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestTradingHistory")]
        [HttpGet]
        [Route("TrRequestTradingHistoryPageXt")]
        public ActionResult TrRequestTradingHistoryPageXt(
         int? limit,
         int? offset,
         string sort,
         string order,
         string search,
         string keyword
        )
        {
            var isSuperAdmin = CurrentUserIsSuperAdmin();
            var currentUser = (User?.Identity?.Name ?? "").Trim();
            var take = Math.Max(1, limit ?? 10);
            var skip = Math.Max(0, offset ?? 0);
            var q = (search ?? keyword ?? string.Empty).Trim();
            var sortField = string.IsNullOrWhiteSpace(sort) ? "ID" : sort.Trim();
            var sortDesc = string.IsNullOrWhiteSpace(order)
                ? true
                : order.Equals("desc", StringComparison.OrdinalIgnoreCase);
            Func<DateTime?, string> toIso = dt => dt.HasValue
                ? dt.Value.ToString("o", System.Globalization.CultureInfo.InvariantCulture)
                : null;
            var baseList = TrRequestService.GetList(new MasterSearchForm()) ?? Enumerable.Empty<TrRequest>();
            var query = baseList.AsQueryable();
            if (!isSuperAdmin)
            {
                query = query.Where(x => (x.Created_By ?? "").Trim()
                    .Equals(currentUser, StringComparison.OrdinalIgnoreCase));
            }
            var allowedStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Rejected",
                "Completed",
                "SPK Completed",
                "Complete Without SPK"
            };
            query = query.Where(x => allowedStatuses.Contains((x.Status ?? "").Trim()));
            if (!string.IsNullOrEmpty(q))
            {
                var qLower = q.ToLowerInvariant();
                query = query.Where(x =>
                    (x.SPK_Number ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Project_Name ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Customer_Name ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Type_Product ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Status ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.PIC ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Trading ?? string.Empty).ToLower().Contains(qLower) ||
                    (x.Division ?? string.Empty).ToLower().Contains(qLower));
            }
            var total = query.Count();
            IOrderedQueryable<TrRequest> ordered;
            switch (sortField)
            {
                case "SPK_Number":
                    ordered = sortDesc ? query.OrderByDescending(x => x.SPK_Number)
                                       : query.OrderBy(x => x.SPK_Number);
                    break;
                case "Project_Name":
                    ordered = sortDesc ? query.OrderByDescending(x => x.Project_Name)
                                       : query.OrderBy(x => x.Project_Name);
                    break;
                case "Customer_Name":
                    ordered = sortDesc ? query.OrderByDescending(x => x.Customer_Name)
                                       : query.OrderBy(x => x.Customer_Name);
                    break;
                case "Type_Product":
                    ordered = sortDesc ? query.OrderByDescending(x => x.Type_Product)
                                       : query.OrderBy(x => x.Type_Product);
                    break;
                case "SN_Merge":
                    ordered = sortDesc ? query.OrderByDescending(x => x.SN_Merge)
                                       : query.OrderBy(x => x.SN_Merge);
                    break;
                case "Status":
                    ordered = sortDesc ? query.OrderByDescending(x => x.Status)
                                       : query.OrderBy(x => x.Status);
                    break;
                case "PIC":
                    ordered = sortDesc ? query.OrderByDescending(x => x.PIC)
                                       : query.OrderBy(x => x.PIC);
                    break;
                case "Start_Date":
                    ordered = sortDesc ? query.OrderByDescending(x => x.Start_Date)
                                       : query.OrderBy(x => x.Start_Date);
                    break;
                case "End_Date":
                    ordered = sortDesc ? query.OrderByDescending(x => x.End_Date)
                                       : query.OrderBy(x => x.End_Date);
                    break;
                case "Division":
                    ordered = sortDesc ? query.OrderByDescending(x => x.Division)
                                       : query.OrderBy(x => x.Division);
                    break;
                case "ID":
                default:
                    ordered = sortDesc ? query.OrderByDescending(x => x.ID)
                                       : query.OrderBy(x => x.ID);
                    break;
            }
            var page = ordered.Skip(skip).Take(take).ToList();
            var rows = page.Select(x => new TrRequestRowVM
            {
                ID = x.ID,
                SPK_Number = x.SPK_Number,
                Project_Name = x.Project_Name,
                Customer_Name = x.Customer_Name,
                Trading = x.Trading,
                SN_Merge = x.SN_Merge,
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

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestTradingHistory")]
        [HttpGet, Route("TrRequestTradingHistoryCreate")]
        public ActionResult TrRequestTradingHistoryCreate()
        {
            ViewBag.crudMode = "I";
            return PartialView("~/Views/SPK/TrRequestTradingHistory.iud.cshtml", new TrRequest());
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestTradingHistory")]
        [HttpGet, Route("TrRequestTradingHistoryEdit/{id:int}")]
        public ActionResult TrRequestTradingHistoryEdit(int id)
        {
            ViewBag.crudMode = "U";
            var data = InitializeEntity(id);
            if (data == null) return HttpNotFound();
            return PartialView("~/Views/SPK/TrRequestTradingHistory.iud.cshtml", data);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestTradingHistory")]
        [HttpGet, Route("TrRequestTradingHistoryDelete/{id:int}")]
        public ActionResult TrRequestTradingHistoryDelete(int id)
        {
            ViewBag.crudMode = "D";
            var data = InitializeEntity(id);
            if (data == null) return HttpNotFound();
            return PartialView("~/Views/SPK/TrRequestTradingHistory.iud.cshtml", data);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsCreated, UrlMenu = "SPK/TrRequestTradingHistory")]
        [HttpPost, ValidateInput(false), ValidateAntiForgeryToken, Route("TrRequestTradingHistoryCreate")]
        public ActionResult TrRequestTradingHistoryCreate(TrRequest items)
        {
            ViewBag.crudMode = "I";
            if (!ModelState.IsValid) return Json(new { Status = 1, Msg = "Invalid data." });
            TrRequestService.Update(items, "I");
            return JsonCRUDMessage("I");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrRequestTradingHistory")]
        [HttpPost, ValidateInput(false), ValidateAntiForgeryToken, Route("TrRequestTradingHistoryEdit")]
        public ActionResult TrRequestTradingHistoryEdit(TrRequest items)
        {
            ViewBag.crudMode = "U";
            if (!ModelState.IsValid) return Json(new { Status = 1, Msg = "Invalid data." });
            TrRequestService.Update(items, "U");
            return JsonCRUDMessage("U");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsDeleted, UrlMenu = "SPK/TrRequestTradingHistory")]
        [HttpPost, ValidateAntiForgeryToken, Route("TrRequestTradingHistoryDelete")]
        public ActionResult TrRequestTradingHistoryDelete(TrRequest items)
        {
            ViewBag.crudMode = "D";
            if (!ModelState.IsValid) return PartialView("~/Views/SPK/TrRequestTradingHistory.iud.cshtml", items);
            TrRequestService.Update(items, "D");
            return JsonCRUDMessage("D");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsDeleted, UrlMenu = "SPK/TrRequestTradingHistory")]
        [HttpPost, Route("TrRequestTradingHistoryDeleteById")]
        public ActionResult TrRequestTradingHistoryDeleteById(int id)
        {
            var item = TrRequestService.GetId(id);
            TrRequestService.Update(item, "D");
            return JsonCRUDMessage("D");
        }
    }
}
