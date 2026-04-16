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
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace App.Web.Controllers.SPK
{
    [RoutePrefix("SPK")]
    public partial class TrRequestController : App.Framework.Mvc.BaseController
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
        private JsonResult OkGet(object data) => Json(data, JsonRequestBehavior.AllowGet);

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

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestManagement")]
        [Route("TrRequestManagement")]
        public ActionResult TrRequestManagement()
        {
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            PaginatorBoot.Remove("SessionTrRequest");
            return View("~/Views/SPK/TrRequestManagement.cshtml");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestManagement")]
        [HttpPost]
        [Route("TrRequestManagementPage")]
        public ActionResult TrRequestManagementPage_Post(
            int? limit,
            int? offset,
            string sort,
            string order,
            string search,
            string keyword
        )
        {
            PaginatorBoot.Remove("SessionTrRequest");
            return TrRequestManagementPageXt(limit, offset, sort, order, search, keyword);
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

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestManagement")]
        [HttpGet]
        [Route("TrRequestManagementPageXt")]
        public ActionResult TrRequestManagementPageXt(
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

            var excludedStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Rejected",
        "Completed",
        "SPK Completed",
        "Complete Without SPK"
    };
            query = query.Where(x => !excludedStatuses.Contains((x.Status ?? "").Trim()));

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

            return OkGet(new { total = total, rows = rows });
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestManagement")]
        [HttpGet, Route("TrRequestManagementCreate")]
        public ActionResult TrRequestManagementCreate()
        {
            ViewBag.crudMode = "I";
            return PartialView("~/Views/SPK/TrRequestManagement.iud.cshtml", new TrRequest());
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestManagement")]
        [HttpGet, Route("TrRequestManagementEdit/{id:int}")]
        public ActionResult TrRequestManagementEdit(int id)
        {
            ViewBag.crudMode = "U";
            var data = InitializeEntity(id);
            if (data == null) return HttpNotFound();
            return PartialView("~/Views/SPK/TrRequestManagement.iud.cshtml", data);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestManagement")]
        [HttpGet, Route("TrRequestManagementDelete/{id:int}")]
        public ActionResult TrRequestManagementDelete(int id)
        {
            ViewBag.crudMode = "D";
            var data = InitializeEntity(id);
            if (data == null) return HttpNotFound();
            return PartialView("~/Views/SPK/TrRequestManagement.iud.cshtml", data);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsCreated, UrlMenu = "SPK/TrRequestManagement")]
        [HttpPost, ValidateInput(false), ValidateAntiForgeryToken, Route("TrRequestManagementCreate")]
        public ActionResult TrRequestManagementCreate(TrRequest items)
        {
            ViewBag.crudMode = "I";
            if (!ModelState.IsValid) return Json(new { Status = 1, Msg = "Invalid data." });
            TrRequestService.Update(items, "I");
            return JsonCRUDMessage("I");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrRequestManagement")]
        [HttpPost, ValidateInput(false), ValidateAntiForgeryToken, Route("TrRequestManagementEdit")]
        public ActionResult TrRequestManagementEdit(TrRequest items)
        {
            ViewBag.crudMode = "U";
            if (!ModelState.IsValid) return Json(new { Status = 1, Msg = "Invalid data." });
            TrRequestService.Update(items, "U");
            return JsonCRUDMessage("U");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsDeleted, UrlMenu = "SPK/TrRequestManagement")]
        [HttpPost, ValidateAntiForgeryToken, Route("TrRequestManagementDelete")]
        public ActionResult TrRequestManagementDelete(TrRequest items)
        {
            ViewBag.crudMode = "D";
            if (!ModelState.IsValid) return PartialView("~/Views/SPK/TrRequestManagement.iud.cshtml", items);
            TrRequestService.Update(items, "D");
            return JsonCRUDMessage("D");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsDeleted, UrlMenu = "SPK/TrRequestManagement")]
        [HttpPost, Route("TrRequestManagementDeleteById")]
        public ActionResult TrRequestManagementDeleteById(int id)
        {
            var item = TrRequestService.GetId(id);
            TrRequestService.Update(item, "D");
            return JsonCRUDMessage("D");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrRequestManagement")]
        [HttpPost, Route("TrRequestUploadAttachmentTempMulti")]
        public ActionResult TrRequestUploadAttachmentTempMulti(string tempKey)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tempKey)) tempKey = "no-key";
                if (Request.Files.Count == 0) return Json(new { ok = false, msg = "No files." });

                var root = MapUploadRoot(this);
                var tempFolder = Path.Combine(root, "tmp", tempKey);
                Directory.CreateDirectory(tempFolder);

                var names = new List<string>();
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    var f = Request.Files[i];
                    if (f == null || f.ContentLength == 0) continue;

                    var safeName = SafeFileName(f.FileName);
                    if (string.IsNullOrWhiteSpace(safeName)) continue;
                    if (!IsPdf(safeName, f.ContentType)) continue;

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

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrRequestManagement")]
        [HttpPost, Route("TrRequestAttachmentTempDelete")]
        public ActionResult TrRequestAttachmentTempDelete(string tempKey, string name)
        {
            if (string.IsNullOrWhiteSpace(tempKey) || string.IsNullOrWhiteSpace(name))
                return Json(new { ok = false, msg = "Invalid params." });

            try
            {
                var root = MapUploadRoot(this);
                var tempFolder = Path.Combine(root, "tmp", tempKey);
                var full = Path.Combine(tempFolder, SafeFileName(name));
                if (System.IO.File.Exists(full)) System.IO.File.Delete(full);
                return Json(new { ok = true });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, msg = ex.Message });
            }
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestManagement")]
        [HttpGet, Route("TrRequestAttachmentDownload/{id:int}")]
        public ActionResult TrRequestAttachmentDownload(int id, string name)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(name)) return HttpNotFound();
            name = SafeFileName(name);

            var hdr = TrRequestService.GetId(id);
            if (hdr == null) return HttpNotFound();

            var dirSpk = GetSpkFolder(this, hdr.SPK_Number);
            var full = Path.Combine(dirSpk, name);
            if (!System.IO.File.Exists(full))
            {
                var dirLegacy = GetLegacyReqFolder(this, id);
                full = Path.Combine(dirLegacy, name);
                if (!System.IO.File.Exists(full))
                {
                    var root = MapUploadRoot(this);
                    full = Path.Combine(root, name);
                    if (!System.IO.File.Exists(full)) return HttpNotFound();
                }
            }

            Response.AppendHeader("Content-Disposition", $"attachment; filename=\"{name}\"");
            return File(full, "application/pdf");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/TrRequestManagement")]
        [HttpPost, Route("TrRequestAttachmentDelete")]
        public ActionResult TrRequestAttachmentDelete(int id, string name)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(name))
                return Json(new { ok = false, msg = "Invalid params." });

            name = SafeFileName(name);

            var hdr = TrRequestService.GetId(id);
            if (hdr == null) return Json(new { ok = false, msg = "Header not found." });

            var list = ParseNames(hdr.Attachment).Select(SafeFileName).ToList();
            var newList = list.Where(n => !string.Equals(n, name, StringComparison.OrdinalIgnoreCase)).ToList();
            hdr.Attachment = JoinNames(newList);
            TrRequestService.Update(hdr, "U");

            try
            {
                var spkFolder = GetSpkFolder(this, hdr.SPK_Number);
                var p1 = Path.Combine(spkFolder, name);
                if (System.IO.File.Exists(p1)) System.IO.File.Delete(p1);
                else
                {
                    var legacy = GetLegacyReqFolder(this, id);
                    var p2 = Path.Combine(legacy, name);
                    if (System.IO.File.Exists(p2)) System.IO.File.Delete(p2);
                    else
                    {
                        var root = MapUploadRoot(this);
                        var p3 = Path.Combine(root, name);
                        if (System.IO.File.Exists(p3)) System.IO.File.Delete(p3);
                    }
                }
            }
            catch { }

            return Json(new { ok = true });
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/TrRequestManagement")]
        [HttpGet, Route("TrRequestDetailList/{requestId:int}")]
        public ActionResult TrRequestDetailList(int requestId)
        {
            var list = TrRequestDetailService.GetByRequest(requestId) ?? new List<TrRequestDetail>();
            var arr = list.Select(x => new
            {
                x.ID,
                x.Vendor,
                x.Category,
                x.Type_Unit,
                x.Model,
                x.UOM,
                Qty = x.Qty ?? 1,
                Serial_Number = x.Serial_Number ?? "",
                x.Notes,
                x.Request_Type
            }).ToList();

            return OkGet(arr);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsCreated, UrlMenu = "SPK/TrRequestManagement")]
        [HttpPost, Route("TrRequestDetailAdd")]
        public ActionResult TrRequestDetailAdd(TrRequestDetail items)
        {
            if (items == null || items.ID_SPK <= 0)
                return Json(new { Status = 1, Msg = "Invalid payload." });

            items.Vendor = (items.Vendor ?? "").Trim();
            items.Category = (items.Category ?? "").Trim();
            items.Type_Unit = (items.Type_Unit ?? "").Trim();
            items.Serial_Number = (items.Serial_Number ?? "").Trim();
            items.Request_Type = (items.Request_Type ?? "").Trim();
            if (items.Qty <= 0) items.Qty = 1;

            TrRequestDetailService.Add(items);
            return Json(new { Status = 0, Msg = "Detail added." });
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsDeleted, UrlMenu = "SPK/TrRequestManagement")]
        [HttpPost, Route("TrRequestDetailDeleteById")]
        public ActionResult TrRequestDetailDeleteById(int id)
        {
            TrRequestDetailService.DeleteById(id);
            return Json(new { Status = 0, Msg = "Detail deleted." });
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsCreated, UrlMenu = "SPK/TrRequestManagement")]
        [HttpPost, Route("TrRequestDetailBulkInsert")]
        public ActionResult TrRequestDetailBulkInsert(TrRequestDetailBulkReq req)
        {
            if (req == null || req.requestId <= 0)
                return Json(new { Status = 1, Msg = "Invalid requestId." });

            if (req.rows == null || req.rows.Count == 0)
                return Json(new { Status = 1, Msg = "No rows." });

            var list = req.rows
                .Where(r => !(string.IsNullOrWhiteSpace(r.Vendor) &&
                              string.IsNullOrWhiteSpace(r.Category) &&
                              string.IsNullOrWhiteSpace(r.Type_Unit) &&
                              string.IsNullOrWhiteSpace(r.Serial_Number)))
                .Select(r => new TrRequestDetail
                {
                    ID_SPK = req.requestId,
                    Vendor = (r.Vendor ?? "").Trim(),
                    Category = (r.Category ?? "").Trim(),
                    UOM = (r.UOM ?? "").Trim(),
                    Model = (r.Model ?? "").Trim(),
                    Type_Unit = (r.Type_Unit ?? "").Trim(),
                    Qty = (r.Qty.HasValue && r.Qty.Value > 0) ? r.Qty.Value : 1,
                    Serial_Number = (r.Serial_Number ?? "").Trim(),
                    Request_Type = (r.Request_Type ?? "").Trim()
                })
                .ToList();

            if (list.Count == 0)
                return Json(new { Status = 1, Msg = "No valid rows." });

            var affected = TrRequestDetailService.BulkInsert(req.requestId, list);
            return Json(new { Status = 0, Msg = $"Imported {affected} row(s)." });
        }

        private static string NormalizeAttachments(string semicolon)
        {
            return JoinNames(ParseNames(semicolon).Select(SafeFileName).Where(n => !string.IsNullOrWhiteSpace(n)));
        }

        [HttpPost, ValidateInput(false), Route("TrRequestSaveAll")]
        public ActionResult TrRequestSaveAll(TrRequestSaveAllDto dto)
        {
            if (dto == null || dto.header == null)
                return Json(new { ok = false, msg = "Invalid payload." });

            dto.header.Attachment = NormalizeAttachments(dto.header.Attachment);
            var uiStatus = string.Equals(dto.status, "Submit", StringComparison.OrdinalIgnoreCase) ? "Submitted" : "Draft";

            TrRequest result;
            try
            {
                result = TrRequestService.SaveAll(
                    dto.header,
                    dto.details ?? new List<TrRequestDetail>(),
                    dto.tempKey,
                    uiStatus,
                    MapUploadRoot(this)
                );
            }
            catch (DbEntityValidationException ex)
            {
                var errs = string.Join("; ", ex.EntityValidationErrors.SelectMany(v => v.ValidationErrors).Select(v => v.PropertyName + "=" + v.ErrorMessage));
                System.Diagnostics.Trace.TraceError("SaveAll entity validation: {0} | {1}", errs, ex);
                var detail = HttpContext.IsDebuggingEnabled ? errs : null;
                return Json(new { ok = false, msg = "Terjadi kesalahan saat menyimpan data.", detail });
            }
            catch (DbUpdateException ex)
            {
                System.Diagnostics.Trace.TraceError("SaveAll db update: {0}", ex);
                var detail = HttpContext.IsDebuggingEnabled ? (ex.GetBaseException()?.Message ?? ex.Message) : null;
                return Json(new { ok = false, msg = "Terjadi kesalahan saat menyimpan data.", detail });
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError("SaveAll sql: {0}", ex);
                var detail = HttpContext.IsDebuggingEnabled ? ("SQL " + ex.Number + ": " + ex.Message) : null;
                return Json(new { ok = false, msg = "Terjadi kesalahan saat menyimpan data.", detail });
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Trace.TraceError("SaveAll unauthorized: {0}", ex);
                return Json(new { ok = false, msg = "Tidak punya akses menulis data. Hubungi administrator." });
            }
            catch (IOException ex)
            {
                System.Diagnostics.Trace.TraceError("SaveAll IO error: {0}", ex);
                return Json(new { ok = false, msg = "Gagal menyimpan karena masalah file system." });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("SaveAll error: {0}", ex);
                var detail = HttpContext.IsDebuggingEnabled ? (ex.GetBaseException()?.Message ?? ex.Message) : null;
                return Json(new { ok = false, msg = "Terjadi kesalahan saat menyimpan data.", detail });
            }

            var warnings = new List<string>();
            var renameMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                var root = MapUploadRoot(this);
                var tmp = Path.Combine(root, "tmp", (dto.tempKey ?? "no-key"));
                var finalFolder = GetSpkFolder(this, result.SPK_Number);

                if (Directory.Exists(tmp))
                {
                    var wantedNames = new HashSet<string>(ParseNames(result.Attachment).Select(SafeFileName), StringComparer.OrdinalIgnoreCase);

                    foreach (var file in Directory.GetFiles(tmp))
                    {
                        try
                        {
                            var name = SafeFileName(Path.GetFileName(file));
                            if (string.IsNullOrEmpty(name)) continue;
                            if (!wantedNames.Contains(name)) continue;

                            var destName = UniqueIfExists(finalFolder, name);
                            if (string.IsNullOrWhiteSpace(destName))
                            {
                                warnings.Add($"Nama file bentrok: {name}");
                                continue;
                            }

                            var dest = Path.Combine(finalFolder, destName);
                            if (!System.IO.File.Exists(dest))
                            {
                                System.IO.File.Move(file, dest);
                                renameMap[name] = destName;
                            }
                        }
                        catch (UnauthorizedAccessException ex1)
                        {
                            System.Diagnostics.Trace.TraceWarning("Move file unauthorized ({0}): {1}", file, ex1.Message);
                            warnings.Add($"Tidak dapat memindahkan file (akses ditolak): {Path.GetFileName(file)}");
                        }
                        catch (IOException ex1)
                        {
                            System.Diagnostics.Trace.TraceWarning("Move file IO error ({0}): {1}", file, ex1.Message);
                            warnings.Add($"Gagal memindahkan file: {Path.GetFileName(file)}");
                        }
                        catch (Exception ex1)
                        {
                            System.Diagnostics.Trace.TraceWarning("Move file error ({0}): {1}", file, ex1.Message);
                            warnings.Add($"Error saat memindahkan file: {Path.GetFileName(file)}");
                        }
                    }

                    try
                    {
                        if (!Directory.EnumerateFileSystemEntries(tmp).Any())
                            Directory.Delete(tmp, true);
                    }
                    catch (Exception ex2)
                    {
                        System.Diagnostics.Trace.TraceWarning("Cleanup tmp error: {0}", ex2.Message);
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Trace.TraceWarning("Temp->final unauthorized: {0}", ex.Message);
                warnings.Add("Tidak dapat memindahkan lampiran karena akses ditolak.");
            }
            catch (IOException ex)
            {
                System.Diagnostics.Trace.TraceWarning("Temp->final IO error: {0}", ex.Message);
                warnings.Add("Sebagian lampiran gagal dipindahkan.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("Temp->final generic error: {0}", ex.Message);
                warnings.Add("Terjadi kesalahan saat memindahkan lampiran.");
            }

            if (renameMap.Count > 0)
            {
                var names = ParseNames(result.Attachment).Select(SafeFileName).ToList();
                var mapped = new List<string>();
                foreach (var n in names)
                {
                    string nn;
                    if (renameMap.TryGetValue(n, out nn))
                        mapped.Add(nn);
                    else
                        mapped.Add(n);
                }
                result.Attachment = JoinNames(mapped);
                TrRequestService.Update(result, "U");
            }

            try
            {
                var cs = WebConfigurationManager.ConnectionStrings["spkConnection"]?.ConnectionString;
                if (!string.IsNullOrWhiteSpace(cs))
                {
                    var dupCsv = GetDuplicateSnCsv(cs, result.ID);
                    var merged = MergeRemarksWithDuplicate(result.Remarks, dupCsv);
                    if (!string.Equals(merged ?? "", result.Remarks ?? "", StringComparison.Ordinal))
                    {
                        using (var cn = new SqlConnection(cs))
                        using (var cmd = new SqlCommand("UPDATE [dbo].[tr_request] SET Remarks=@r, Updated_By=@u, Updated_Date=GETDATE() WHERE ID=@id", cn))
                        {
                            cmd.Parameters.Add("@r", SqlDbType.NVarChar).Value = (object)(merged ?? "") ?? DBNull.Value;
                            cmd.Parameters.Add("@u", SqlDbType.NVarChar, 200).Value = (User?.Identity?.Name ?? "system");
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = result.ID;
                            cn.Open();
                            cmd.ExecuteNonQuery();
                        }
                        result.Remarks = merged;
                    }
                }
            }
            catch { }

            return Json(new
            {
                ok = true,
                id = result.ID,
                spkNumber = result.SPK_Number,
                status = result.Status,
                warn = (warnings.Count > 0 ? string.Join(" ", warnings.Distinct()) : null)
            });
        }

        [HttpGet, Route("MtCategoryTypes")]
        public ActionResult MtCategoryTypes()
        {
            using (var db = new SpkDbContext())
            {
                var types = db.MtCategorys.AsNoTracking()
                    .Select(x => (x.Type ?? "").Trim())
                    .Where(s => s != "")
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList();

                return OkGet(new { types });
            }
        }

        [HttpGet, Route("MtCategoryCategories")]
        public ActionResult MtCategoryCategories(string type)
        {
            if (string.IsNullOrWhiteSpace(type))
                return OkGet(new { categories = new string[0] });

            using (var db = new SpkDbContext())
            {
                var categories = db.MtCategorys.AsNoTracking()
                    .Where(x => (x.Type ?? "") == type)
                    .Select(x => (x.Category ?? "").Trim())
                    .Where(s => s != "")
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList();

                return OkGet(new { categories });
            }
        }

        [HttpGet, Route("MtCategoryNames")]
        public ActionResult MtCategoryNames(string type, string category)
        {
            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(category))
                return OkGet(new { names = new string[0] });

            using (var db = new SpkDbContext())
            {
                var names = db.MtCategorys.AsNoTracking()
                    .Where(x => (x.Type ?? "") == type && (x.Category ?? "") == category)
                    .Select(x => (x.Name ?? "").Trim())
                    .Where(s => s != "")
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList();

                return OkGet(new { names });
            }
        }

        [HttpGet, Route("MtCategoryUom")]
        public ActionResult MtCategoryUom(string type, string category, string name)
        {
            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(name))
                return OkGet(new { uom = "", uoms = new string[0] });

            using (var db = new SpkDbContext())
            {
                var uom = db.MtCategorys.AsNoTracking()
                    .Where(x => (x.Type ?? "") == type && (x.Category ?? "") == category && (x.Name ?? "") == name)
                    .Select(x => x.UOM)
                    .FirstOrDefault() ?? "";

                var arr = string.IsNullOrWhiteSpace(uom) ? new string[0] : new[] { uom };
                return OkGet(new { uom, uoms = arr });
            }
        }

        [HttpGet, Route("MtModelLookup")]
        public ActionResult MtModelLookup(string q = "", int page = 1, int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 20;
            q = (q ?? string.Empty).Trim();

            using (var db = new SpkDbContext())
            {
                IQueryable<MtModel> modelQ = db.MtModels.AsNoTracking();

                if (!string.IsNullOrEmpty(q))
                    modelQ = modelQ.Where(m => m.Name.Contains(q));

                var nameQ = modelQ
                    .Where(m => m.Name != null && m.Name != "")
                    .Select(m => m.Name)
                    .Distinct();

                var total = nameQ.Count();
                var pageNames = nameQ.OrderBy(n => n)
                                     .Skip((page - 1) * pageSize)
                                     .Take(pageSize)
                                     .ToList();

                var results = pageNames.Select(n => new { id = n, text = n }).ToList();
                var more = (page * pageSize) < total;

                return OkGet(new { results, pagination = new { more } });
            }
        }

        [HttpGet, Route("MtCategoryLookup")]
        public ActionResult MtCategoryLookup(string category = null)
        {
            using (var db = new SpkDbContext())
            {
                var all = db.MtCategorys.AsNoTracking().ToList();

                var categories = all.Select(x => (x.Category ?? "").Trim())
                                    .Where(s => !string.IsNullOrEmpty(s))
                                    .Distinct(StringComparer.OrdinalIgnoreCase)
                                    .OrderBy(s => s)
                                    .ToList();

                IEnumerable<string> unitTypesQ = all.Select(x => (x.Name ?? "").Trim())
                                                    .Where(s => !string.IsNullOrEmpty(s));

                if (!string.IsNullOrWhiteSpace(category))
                {
                    unitTypesQ = all.Where(x => (x.Category ?? "").Trim()
                                        .Equals(category.Trim(), StringComparison.OrdinalIgnoreCase))
                                    .Select(x => (x.Name ?? "").Trim())
                                    .Where(s => !string.IsNullOrEmpty(s));
                }

                var unitTypes = unitTypesQ.Distinct(StringComparer.OrdinalIgnoreCase)
                                          .OrderBy(s => s)
                                          .ToList();

                return OkGet(new { categories, unitTypes });
            }
        }

        [HttpGet, Route("MtVendorLookup")]
        public ActionResult MtVendorLookup(string q = "", int page = 1, int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 20;
            q = (q ?? string.Empty).Trim();

            using (var db = new SpkDbContext())
            {
                IQueryable<MtVendor> vendorQ = db.MtVendors.AsNoTracking();

                if (!string.IsNullOrEmpty(q))
                {
                    int qId; bool qIsInt = int.TryParse(q, out qId);
                    vendorQ = vendorQ.Where(v =>
                           v.Vendor_Name.Contains(q)
                        || v.Email.Contains(q)
                        || v.Business_Field_Name.Contains(q)
                        || (qIsInt && v.Vendor_ID == qId));
                }

                var nameQ = vendorQ
                    .Where(v => v.Vendor_Name != null && v.Vendor_Name != "")
                    .Select(v => v.Vendor_Name)
                    .Distinct();

                var total = nameQ.Count();
                var pageNames = nameQ.OrderBy(n => n).Skip((page - 1) * pageSize).Take(pageSize).ToList();
                var results = pageNames.Select(n => new { id = n, text = n }).ToList();
                var more = (page * pageSize) < total;

                return OkGet(new { results, pagination = new { more } });
            }
        }

        [HttpGet, Route("MtCustomerLookup")]
        public ActionResult MtCustomerLookup(string q = "", int page = 1, int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 20;
            q = (q ?? string.Empty).Trim();

            var cs = WebConfigurationManager.ConnectionStrings["spkConnection"]?.ConnectionString;
            var results = new List<object>();
            var total = 0;
            var skip = (page - 1) * pageSize;
            var take = pageSize;

            if (string.IsNullOrWhiteSpace(cs))
                return Json(new { results, pagination = new { more = false } }, JsonRequestBehavior.AllowGet);

            using (var cn = new SqlConnection(cs))
            {
                cn.Open();

                using (var cmd = new SqlCommand(@"
SELECT COUNT(*)
FROM (
  SELECT Customer_No, Customer_Name
  FROM [dbo].[mt_customer]
  WHERE (@q = '' OR Customer_No LIKE '%' + @q + '%' OR Customer_Name LIKE '%' + @q + '%')
    AND ISNULL(Customer_Name,'') <> ''
  GROUP BY Customer_No, Customer_Name
) t;", cn))
                {
                    cmd.Parameters.Add("@q", SqlDbType.NVarChar, 200).Value = q;
                    var obj = cmd.ExecuteScalar();
                    total = obj == null ? 0 : Convert.ToInt32(obj);
                }

                using (var cmd = new SqlCommand(@"
WITH src AS (
  SELECT Customer_No, Customer_Name
  FROM [dbo].[mt_customer]
  WHERE (@q = '' OR Customer_No LIKE '%' + @q + '%' OR Customer_Name LIKE '%' + @q + '%')
    AND ISNULL(Customer_Name,'') <> ''
  GROUP BY Customer_No, Customer_Name
)
SELECT Customer_No, Customer_Name
FROM src
ORDER BY Customer_Name
OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;", cn))
                {
                    cmd.Parameters.Add("@q", SqlDbType.NVarChar, 200).Value = q;
                    cmd.Parameters.Add("@skip", SqlDbType.Int).Value = skip;
                    cmd.Parameters.Add("@take", SqlDbType.Int).Value = take;

                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            var no = Convert.ToString(rd["Customer_No"] ?? "").Trim();
                            var name = Convert.ToString(rd["Customer_Name"] ?? "").Trim();
                            results.Add(new { id = name, text = (no + " — " + name).Trim(), no, name });
                        }
                    }
                }
            }

            var more = (page * pageSize) < total;
            return Json(new { results, pagination = new { more } }, JsonRequestBehavior.AllowGet);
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
JOIN gLOBAL_counts g ON g.token = c.token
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
            var lines = baseText.Replace("\r\n", "\n").Split('\n').Where(l => !l.TrimStart().StartsWith("SN Duplicate :", StringComparison.OrdinalIgnoreCase)).ToList();
            var clean = string.Join("\n", lines).TrimEnd();
            if (string.IsNullOrEmpty(dupCsv)) return clean.Replace("\n", nl);
            var appended = string.IsNullOrEmpty(clean) ? ("SN Duplicate : " + dupCsv) : (clean + "\n\nSN Duplicate : " + dupCsv);
            return appended.Replace("\n", nl);
        }
    }
}
