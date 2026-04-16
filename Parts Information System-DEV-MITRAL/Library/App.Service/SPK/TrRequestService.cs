using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using App.Data;
using App.Data.Domain.SPK;
using App.Domain;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace App.Service.SPK
{
    public static class TrRequestService
    {
        public static IList<TrRequest> GetList(MasterSearchForm crit)
        {
            crit = crit ?? new MasterSearchForm();
            using (var db = new SpkDbContext())
            {
                IQueryable<TrRequest> q = db.TrRequests;
                if (!string.IsNullOrWhiteSpace(crit.searchName))
                {
                    var s = crit.searchName.Trim();
                    q = q.Where(x =>
                        (x.SPK_Number ?? "").Contains(s) ||
                        (x.Project_Name ?? "").Contains(s) ||
                        (x.Trading ?? "").Contains(s) ||
                        (x.Customer_Name ?? "").Contains(s) ||
                        (x.Type_Product ?? "").Contains(s) ||
                        (x.Created_By ?? "").Contains(s) ||
                        (x.Attachment ?? "").Contains(s) ||
                        (x.Status ?? "").Contains(s) ||
                        (x.PIC ?? "").Contains(s) ||
                        (x.Division ?? "").Contains(s));
                }
                return q.AsNoTracking().ToList();
            }
        }

        public static TrRequest GetId(int id)
        {
            using (var db = new SpkDbContext())
            {
                var res = db.TrRequests.AsNoTracking().FirstOrDefault(x => x.ID == id);
                if (res == null) return null;
                HydrateByFullNamesAdo(res);
                return res;
            }
        }

        private static string SpkConn
        {
            get { return ConfigurationManager.ConnectionStrings["spkConnection"].ConnectionString; }
        }

        private static void HydrateByFullNamesAdo(TrRequest r)
        {
            var raw = new List<string>();
            if (!string.IsNullOrWhiteSpace(r.By_Allor)) raw.Add(r.By_Allor.Trim());
            if (!string.IsNullOrWhiteSpace(r.By_Sourcing)) raw.Add(r.By_Sourcing.Trim());
            if (!string.IsNullOrWhiteSpace(r.By_Lead)) raw.Add(r.By_Lead.Trim());
            if (raw.Count == 0) return;

            var ids = new List<string>();
            var set = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            foreach (var v in raw) if (set.Add(v)) ids.Add(v);

            var parameters = new List<SqlParameter>();
            for (int i = 0; i < ids.Count; i++) parameters.Add(new SqlParameter("@p" + i, SqlDbType.VarChar, 128) { Value = ids[i] });
            var inClause = string.Join(",", parameters.ConvertAll(p => p.ParameterName));
            var sql = @"
SELECT scis_id, Employee_Name
FROM [dbo].[mt_user] WITH (NOLOCK)
WHERE scis_id IN (" + inClause + @")
";

            var map = new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase);
            using (var cn = new SqlConnection(SpkConn))
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(parameters.ToArray());
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var key = rd["scis_id"] as string;
                        var val = rd["Employee_Name"] as string;
                        if (!string.IsNullOrWhiteSpace(key) && !string.IsNullOrWhiteSpace(val)) map[key] = val;
                    }
                }
            }

            string n1; if (!string.IsNullOrWhiteSpace(r.By_Allor) && map.TryGetValue(r.By_Allor.Trim(), out n1)) r.By_Allor = n1;
            string n2; if (!string.IsNullOrWhiteSpace(r.By_Sourcing) && map.TryGetValue(r.By_Sourcing.Trim(), out n2)) r.By_Sourcing = n2;
            string n3; if (!string.IsNullOrWhiteSpace(r.By_Lead) && map.TryGetValue(r.By_Lead.Trim(), out n3)) r.By_Lead = n3;
        }

        public static int Update(TrRequest item, string crud)
        {
            using (var db = new SpkDbContext())
            {
                TrRequest ent = null;
                var user = (HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null) ? HttpContext.Current.User.Identity.Name : "system";
                var now = DateTime.Now;

                if (crud != "I")
                {
                    ent = db.TrRequests.FirstOrDefault(x => x.ID == item.ID);
                    if (ent == null) throw new InvalidOperationException("Data not found.");
                }

                switch (crud)
                {
                    case "I":
                        if (string.IsNullOrWhiteSpace(item.SPK_Number))
                            item.SPK_Number = GenerateSpkNumberLocked(db, item.Type_Product, item.Division);
                        item.Created_Date = now; item.Created_By = user;
                        item.Updated_Date = now; item.Updated_By = user;
                        db.TrRequests.Add(item);
                        break;

                    case "U":
                        ent.SPK_Number = item.SPK_Number;
                        ent.Project_Name = item.Project_Name;
                        ent.Trading = "Yes";
                        ent.Customer_Name = item.Customer_Name;
                        ent.Start_Date = item.Start_Date;
                        ent.End_Date = item.End_Date;
                        ent.Type_Product = item.Type_Product;
                        ent.Attachment = item.Attachment;
                        ent.Remarks = item.Remarks;
                        ent.Status = item.Status;
                        ent.SN_Merge = item.SN_Merge;
                        ent.By_Allor = item.By_Allor;
                        ent.Remarks_Allor = item.Remarks_Allor;
                        ent.By_Sourcing = item.By_Sourcing;
                        ent.Remarks_Sourcing = item.Remarks_Sourcing;
                        ent.By_Lead = item.By_Lead;
                        ent.Remarks_Lead = item.Remarks_Lead;
                        ent.Division = item.Division;
                        if (!string.IsNullOrWhiteSpace(ent.Status) && (ent.Status.Equals("Submitted", StringComparison.OrdinalIgnoreCase) || ent.Status.Equals("Submit", StringComparison.OrdinalIgnoreCase)))
                            ClearApprovalColumns(ent);
                        ent.Updated_By = user;
                        ent.Updated_Date = now;
                        db.Entry(ent).State = EntityState.Modified;
                        break;

                    case "D":
                        db.TrRequests.Remove(ent);
                        break;

                    default:
                        throw new ArgumentOutOfRangeException("crud", "Use I/U/D");
                }
                return db.SaveChanges();
            }
        }

        public static TrRequest QuickCreate(TrRequest header)
        {
            if (header == null) throw new ArgumentNullException("header");
            using (var db = new SpkDbContext())
            {
                var user = (HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null) ? HttpContext.Current.User.Identity.Name : "system";
                var now = DateTime.Now;

                var ent = new TrRequest
                {
                    Project_Name = header.Project_Name,
                    Trading = "Yes",
                    Start_Date = header.Start_Date,
                    End_Date = header.End_Date,
                    Type_Product = header.Type_Product,
                    Customer_Name = header.Customer_Name,
                    Status = string.IsNullOrWhiteSpace(header.Status) ? "Draft" : header.Status,
                    PIC = user,
                    Created_By = user,
                    Created_Date = now,
                    Updated_By = user,
                    Updated_Date = now,
                    SPK_Number = string.IsNullOrWhiteSpace(header.SPK_Number) ? GenerateSpkNumberLocked(db, header.Type_Product, header.Division) : header.SPK_Number,
                    Division = header.Division
                };

                db.TrRequests.Add(ent);
                db.SaveChanges();
                return ent;
            }
        }

        public static string EnsureSpkNumber(int requestId, string typeProductOverride = null)
        {
            using (var db = new SpkDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                var ent = db.TrRequests.FirstOrDefault(x => x.ID == requestId);
                if (ent == null) throw new InvalidOperationException("Request not found.");

                if (string.IsNullOrWhiteSpace(ent.SPK_Number))
                {
                    var typeForSpk = string.IsNullOrWhiteSpace(typeProductOverride) ? ent.Type_Product : typeProductOverride;
                    ent.SPK_Number = GenerateSpkNumberLocked(db, typeForSpk, ent.Division);
                    ent.Updated_By = (HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null) ? HttpContext.Current.User.Identity.Name : "system";
                    ent.Updated_Date = DateTime.Now;
                    db.SaveChanges();
                }
                tx.Commit();
                return ent.SPK_Number;
            }
        }

        public static bool DiscardIfEmpty(int requestId)
        {
            using (var db = new SpkDbContext())
            {
                var ent = db.TrRequests.FirstOrDefault(x => x.ID == requestId);
                if (ent == null) return false;

                bool hasDetail = db.TrRequestDetails.Any(d => d.ID_SPK == requestId);
                if (!hasDetail && string.Equals(ent.Status, "Draft", StringComparison.OrdinalIgnoreCase))
                {
                    db.TrRequests.Remove(ent);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        private static string NamesOnly(string semicolon)
        {
            if (string.IsNullOrWhiteSpace(semicolon)) return string.Empty;
            var parts = semicolon.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(Path.GetFileName)
                .Where(s => !string.IsNullOrWhiteSpace(s));
            return string.Join(";", parts);
        }

        private static void ClearApprovalColumns(TrRequest ent)
        {
            ent.By_Allor = null;
            ent.Remarks_Allor = null;
            ent.By_Sourcing = null;
            ent.Remarks_Sourcing = null;
            ent.By_Lead = null;
            ent.Remarks_Lead = null;
        }

        public static TrRequest SaveAll(TrRequest headerFromClient, IEnumerable<TrRequestDetail> detailsFromClient, string tempKey, string status, string uploadSpkPhysicalRoot)
        {
            if (headerFromClient == null) throw new ArgumentNullException("headerFromClient");
            if (detailsFromClient == null) detailsFromClient = Enumerable.Empty<TrRequestDetail>();

            using (var db = new SpkDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                var user = (HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null) ? HttpContext.Current.User.Identity.Name : "system";
                var now = DateTime.Now;

                var incomingStatus = (status ?? headerFromClient.Status ?? string.Empty).Trim();
                var wantsSubmit = incomingStatus.Equals("Submitted", StringComparison.OrdinalIgnoreCase) || incomingStatus.Equals("Submit", StringComparison.OrdinalIgnoreCase);

                TrRequest ent;

                if (headerFromClient.ID > 0)
                {
                    ent = db.TrRequests.FirstOrDefault(x => x.ID == headerFromClient.ID);
                    if (ent == null) throw new InvalidOperationException("Request not found.");

                    ent.Project_Name = headerFromClient.Project_Name;
                    ent.Trading = "Yes";
                    ent.Start_Date = headerFromClient.Start_Date;
                    ent.End_Date = headerFromClient.End_Date;
                    ent.Remarks = headerFromClient.Remarks;
                    ent.Customer_Name = headerFromClient.Customer_Name;
                    ent.Type_Product = headerFromClient.Type_Product;
                    ent.Division = headerFromClient.Division;
                    ent.Updated_By = user;
                    ent.Updated_Date = now;

                    if (wantsSubmit && !ent.Status.Equals("Submitted", StringComparison.OrdinalIgnoreCase))
                    {
                        ent.Status = "Submitted";
                        if (string.IsNullOrWhiteSpace(ent.SPK_Number))
                            ent.SPK_Number = GenerateSpkNumberLocked(db, ent.Type_Product, ent.Division);
                        ClearApprovalColumns(ent);
                    }
                    if (string.IsNullOrWhiteSpace(ent.SPK_Number))
                        ent.SPK_Number = GenerateSpkNumberLocked(db, ent.Type_Product, ent.Division);

                    db.Entry(ent).State = EntityState.Modified;
                }
                else
                {
                    ent = new TrRequest
                    {
                        Project_Name = headerFromClient.Project_Name,
                        Trading = "Yes",
                        Start_Date = headerFromClient.Start_Date,
                        End_Date = headerFromClient.End_Date,
                        Type_Product = headerFromClient.Type_Product,
                        Customer_Name = headerFromClient.Customer_Name,
                        Remarks = headerFromClient.Remarks,
                        Status = wantsSubmit ? "Submitted" : "Draft",
                        PIC = user,
                        Created_By = user,
                        Created_Date = now,
                        Updated_By = user,
                        Updated_Date = now,
                        SPK_Number = GenerateSpkNumberLocked(db, headerFromClient.Type_Product, headerFromClient.Division),
                        Division = headerFromClient.Division
                    };
                    if (wantsSubmit) ClearApprovalColumns(ent);
                    db.TrRequests.Add(ent);
                }

                db.SaveChanges();

                var finalized = !string.Equals(ent.Status, "Draft", StringComparison.OrdinalIgnoreCase);

                if (!string.IsNullOrWhiteSpace(headerFromClient.Attachment))
                {
                    var raw = headerFromClient.Attachment.Trim();

                    if (finalized)
                    {
                        var parts = raw.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToArray();
                        var moved = new List<string>();
                        foreach (var p in parts)
                        {
                            var rel = MoveAttachmentIfAny(uploadSpkPhysicalRoot, p, ent.SPK_Number ?? GenerateSpkNumberLocked(db, ent.Type_Product, ent.Division));
                            if (!string.IsNullOrWhiteSpace(rel)) moved.Add(rel);
                        }
                        var namesOnly = NamesOnly(string.Join(";", moved));
                        if (!string.IsNullOrWhiteSpace(namesOnly))
                        {
                            ent.Attachment = namesOnly;
                            ent.Updated_By = user;
                            ent.Updated_Date = now;
                            db.SaveChanges();
                        }
                    }
                    else
                    {
                        ent.Attachment = NamesOnly(raw);
                        ent.Updated_By = user;
                        ent.Updated_Date = now;
                        db.SaveChanges();
                    }
                }

                var reqId = ent.ID;

                var olds = db.TrRequestDetails.Where(d => d.ID_SPK == reqId).ToList();
                if (olds.Count > 0)
                {
                    db.TrRequestDetails.RemoveRange(olds);
                    db.SaveChanges();
                }

                var snTokens = new List<string>();

                foreach (var r in detailsFromClient)
                {
                    if (string.IsNullOrWhiteSpace(r.Category) || string.IsNullOrWhiteSpace(r.Type_Unit) || (r.Qty ?? 0) <= 0)
                        continue;

                    string attachmentDetailFinal = null;
                    var rawDetailAttach = (r.Attachment ?? "").Trim();
                    if (!string.IsNullOrWhiteSpace(rawDetailAttach))
                    {
                        if (finalized)
                        {
                            var parts = rawDetailAttach.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim());
                            var moved = new List<string>();
                            foreach (var p in parts)
                            {
                                var rel = MoveAttachmentIfAny(uploadSpkPhysicalRoot, p, ent.SPK_Number ?? GenerateSpkNumberLocked(db, ent.Type_Product, ent.Division));
                                if (!string.IsNullOrWhiteSpace(rel)) moved.Add(rel);
                            }
                            attachmentDetailFinal = NamesOnly(string.Join(";", moved));
                        }
                        else
                        {
                            attachmentDetailFinal = NamesOnly(rawDetailAttach);
                        }
                    }

                    var snRaw = (r.Serial_Number ?? "").Trim();
                    snTokens.AddRange(ExtractSnTokens(snRaw));

                    var det = new TrRequestDetail
                    {
                        ID_SPK = reqId,
                        Vendor = (r.Vendor ?? "").Trim(),
                        Category = (r.Category ?? "").Trim(),
                        Request_Type = (r.Request_Type ?? "").Trim(),
                        Type_Unit = (r.Type_Unit ?? "").Trim(),
                        Qty = (r.Qty.HasValue && r.Qty.Value > 0) ? r.Qty.Value : 1,
                        Serial_Number = snRaw,
                        Email_Vendor = (r.Email_Vendor ?? "").Trim(),
                        Number_PR = (r.Number_PR ?? "").Trim(),
                        Attachment = (attachmentDetailFinal ?? "").Trim(),
                        Notes = (r.Notes ?? "").Trim(),
                        UOM = (r.UOM ?? "").Trim(),
                        Model = (r.Model ?? "").Trim(),
                        Created_By = user,
                        Created_Date = now,
                        Updated_By = user,
                        Updated_Date = now
                    };

                    db.TrRequestDetails.Add(det);
                }

                db.SaveChanges();

                var snMerge = string.Join(";", snTokens);
                if ((ent.SN_Merge ?? string.Empty) != snMerge)
                {
                    ent.SN_Merge = snMerge;
                    ent.Updated_By = user;
                    ent.Updated_Date = now;
                    db.SaveChanges();
                }

                var dupList = snTokens
                    .GroupBy(s => s, StringComparer.OrdinalIgnoreCase)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var existingRemarks = ent.Remarks ?? "";
                var lines = existingRemarks.Replace("\r\n", "\n").Split('\n')
                    .Where(l => !l.TrimStart().StartsWith("SN Duplicate", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                var baseText = string.Join(Environment.NewLine, lines).TrimEnd();
                string newRemarks;
                if (dupList.Count > 0)
                {
                    var note = "SN Duplicate : " + string.Join(",", dupList);
                    newRemarks = string.IsNullOrWhiteSpace(baseText) ? note : baseText + Environment.NewLine + Environment.NewLine + note;
                }
                else
                {
                    newRemarks = baseText;
                }
                if (!string.Equals(existingRemarks ?? "", newRemarks ?? "", StringComparison.Ordinal))
                {
                    ent.Remarks = newRemarks;
                    ent.Updated_By = user;
                    ent.Updated_Date = now;
                    db.SaveChanges();
                }

                tx.Commit();
                return ent;
            }
        }

        private static string GenerateSpkLetter(string typeProduct)
        {
            var tp = (typeProduct ?? "").Trim();
            if (tp.Length == 1)
            {
                var c = char.ToUpperInvariant(tp[0]);
                if (c == 'M') return "M";
                if (c == 'E') return "E";
                if (c == 'X') return "X";
            }
            if (string.Equals(typeProduct, "Machine", StringComparison.OrdinalIgnoreCase)) return "M";
            if (string.Equals(typeProduct, "Engine", StringComparison.OrdinalIgnoreCase)) return "E";
            return "X";
        }

        private static string RomanMonth(int month)
        {
            switch (month)
            {
                case 1: return "I";
                case 2: return "II";
                case 3: return "III";
                case 4: return "IV";
                case 5: return "V";
                case 6: return "VI";
                case 7: return "VII";
                case 8: return "VIII";
                case 9: return "IX";
                case 10: return "X";
                case 11: return "XI";
                case 12: return "XII";
                default: return "";
            }
        }

        private static string CleanDivision(string division)
        {
            var d = (division ?? "").Trim();
            if (string.IsNullOrWhiteSpace(d)) return "NA";
            d = d.Replace("/", "-").Replace("\\", "-");
            d = d.Trim();
            return string.IsNullOrWhiteSpace(d) ? "NA" : d.ToUpperInvariant();
        }

        private static string GenerateSpkNumberLocked(SpkDbContext db, string typeProduct, string division)
        {
            var now = DateTime.Now;
            var year = now.Year;
            var romanMonth = RomanMonth(now.Month);
            var letter = GenerateSpkLetter(typeProduct);
            var div = CleanDivision(division);
            var prefix = "R/" + romanMonth + "/" + year + "/" + letter + "/" + div + "/";

            var candidates = db.TrRequests
                .Where(r => r.SPK_Number != null && r.SPK_Number.StartsWith(prefix))
                .Select(r => r.SPK_Number)
                .ToList();

            var lastSeq = 0;
            foreach (var spk in candidates)
            {
                var parts = spk.Split('/');
                int n;
                if (parts.Length >= 6 && int.TryParse(parts[5], out n))
                    if (n > lastSeq) lastSeq = n;
            }

            var next = lastSeq + 1;
            return prefix + next.ToString("D4");
        }

        private static string MoveAttachmentIfAny(string uploadSpkPhysicalRoot, string tempPathOrName, string spkNumber)
        {
            if (string.IsNullOrWhiteSpace(tempPathOrName)) return null;

            var server = HttpContext.Current != null ? HttpContext.Current.Server : null;
            if (server == null) return tempPathOrName;

            if (string.IsNullOrWhiteSpace(uploadSpkPhysicalRoot))
                uploadSpkPhysicalRoot = server.MapPath("~/Upload/SPK");

            try
            {
                var input = tempPathOrName.Trim();
                var fileName = Path.GetFileName(input);

                string srcFull = null;

                bool isAppRel = input.StartsWith("~/", StringComparison.OrdinalIgnoreCase);
                bool looksLikeRelOrAbs = input.StartsWith("/", StringComparison.OrdinalIgnoreCase) || input.Contains("/");

                if (isAppRel || looksLikeRelOrAbs)
                {
                    var relForMap = isAppRel ? input : ("~" + (input.StartsWith("/") ? input : ("/" + input)));
                    var mapped = server.MapPath(relForMap);
                    if (File.Exists(mapped)) srcFull = mapped;
                }

                if (srcFull == null && !string.IsNullOrWhiteSpace(fileName))
                {
                    if (Directory.Exists(uploadSpkPhysicalRoot))
                    {
                        var hit = Directory.EnumerateFiles(uploadSpkPhysicalRoot, fileName, SearchOption.AllDirectories).FirstOrDefault();
                        if (!string.IsNullOrEmpty(hit)) srcFull = hit;
                    }
                }

                if (srcFull == null || !File.Exists(srcFull)) return tempPathOrName;

                var safeFolder = (spkNumber ?? "SPK").Replace("/", "_");

                if (!Directory.Exists(uploadSpkPhysicalRoot)) Directory.CreateDirectory(uploadSpkPhysicalRoot);
                var finalFolder = Path.Combine(uploadSpkPhysicalRoot, safeFolder);
                if (!Directory.Exists(finalFolder)) Directory.CreateDirectory(finalFolder);

                var finalFull = Path.Combine(finalFolder, fileName);

                File.Copy(srcFull, finalFull, true);

                try
                {
                    var sep = Path.DirectorySeparatorChar;
                    var tmpPatternSep = sep + "tmp" + sep;
                    if (srcFull.IndexOf("/tmp/", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        srcFull.IndexOf(tmpPatternSep, StringComparison.OrdinalIgnoreCase) >= 0)
                        File.Delete(srcFull);
                }
                catch { }

                var rel = ("/Upload/SPK/" + safeFolder + "/" + fileName).Replace("\\", "/");
                return rel;
            }
            catch
            {
                return tempPathOrName;
            }
        }

        private static IEnumerable<string> ExtractSnTokens(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) yield break;
            var s = raw.Replace('；', ';').Replace('︔', ';').Replace('﹔', ';');
            foreach (var part in s.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var t = (part ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(t))
                    yield return t;
            }
        }
    }
}
