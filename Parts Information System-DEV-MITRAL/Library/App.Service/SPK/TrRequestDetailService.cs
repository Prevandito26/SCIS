using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using App.Data;
using App.Data.Domain.SPK;

namespace App.Service.SPK
{
    public static class TrRequestDetailService
    {
        // ===== Helpers =====
        private static string Clean(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            s = s.Trim();
            return new string(s.Where(ch => !char.IsControl(ch)).ToArray());
        }

        private static int CleanQty(int? q)
        {
            var v = (q ?? 1);
            return v < 1 ? 1 : v;
        }

        /// <summary>
        /// Set string property by name via reflection (safe if property doesn't exist).
        /// </summary>
        private static void TrySetStringProp(object target, string propName, string value)
        {
            if (target == null || string.IsNullOrWhiteSpace(propName)) return;
            var pi = target.GetType().GetProperty(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (pi == null) return;
            if (pi.PropertyType != typeof(string)) return;
            pi.SetValue(target, value ?? string.Empty);
        }

        /// <summary>
        /// Get string property by name via reflection (safe if property doesn't exist).
        /// </summary>
        private static string TryGetStringProp(object source, string propName)
        {
            if (source == null || string.IsNullOrWhiteSpace(propName)) return null;
            var pi = source.GetType().GetProperty(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (pi == null || pi.PropertyType != typeof(string)) return null;
            return pi.GetValue(source) as string;
        }

        // ===== Queries =====
        public static IList<TrRequestDetail> GetByRequest(int requestId)
        {
            using (var db = new SpkDbContext())
            {
                return db.TrRequestDetails
                         .AsNoTracking()
                         .Where(x => x.ID_SPK == requestId)
                         .OrderBy(x => x.ID)
                         .ToList();
            }
        }

        public static TrRequestDetail GetId(int id)
        {
            using (var db = new SpkDbContext())
            {
                return db.TrRequestDetails
                         .AsNoTracking()
                         .FirstOrDefault(x => x.ID == id);
            }
        }

        // ===== CUD =====
        public static int Update(TrRequestDetail item, string crud)
        {
            using (var db = new SpkDbContext())
            {
                TrRequestDetail ent = null;
                var user = (System.Web.HttpContext.Current?.User?.Identity?.Name) ?? "system";
                var now = DateTime.Now;

                if (crud != "I")
                {
                    ent = db.TrRequestDetails.FirstOrDefault(x => x.ID == item.ID);
                    if (ent == null) throw new InvalidOperationException("Detail not found.");
                }

                switch (crud)
                {
                    case "I":
                        // Clean + set defaults
                        item.Vendor = Clean(item.Vendor);
                        item.Category = Clean(item.Category);
                        item.Type_Unit = Clean(item.Type_Unit);
                        item.Model = Clean(item.Model);
                        item.UOM = Clean(item.UOM);
                        item.Serial_Number = Clean(item.Serial_Number); // optional
                        item.Qty = CleanQty(item.Qty);
                        item.Email_Vendor = Clean(item.Email_Vendor);
                        item.Number_PR = Clean(item.Number_PR);
                        item.Attachment = Clean(item.Attachment);
                        item.Notes = Clean(item.Notes);

                        // If you added Request_Type in detail, fill it via reflection (safe if not present)
                        var reqTypeI = Clean(TryGetStringProp(item, "Request_Type"));
                        TrySetStringProp(item, "Request_Type", reqTypeI);

                        item.Created_Date = now; item.Created_By = user;
                        item.Updated_Date = now; item.Updated_By = user;

                        db.TrRequestDetails.Add(item);
                        break;

                    case "U":
                        ent.Vendor = Clean(item.Vendor ?? ent.Vendor);
                        ent.Category = Clean(item.Category ?? ent.Category);
                        ent.Type_Unit = Clean(item.Type_Unit ?? ent.Type_Unit);
                        ent.Model = Clean(item.Model ?? ent.Model);
                        ent.UOM = Clean(item.UOM ?? ent.UOM);
                        ent.Serial_Number = Clean(item.Serial_Number ?? ent.Serial_Number); // optional
                        ent.Qty = CleanQty(item.Qty ?? ent.Qty);
                        ent.Email_Vendor = Clean(item.Email_Vendor ?? ent.Email_Vendor);
                        ent.Number_PR = Clean(item.Number_PR ?? ent.Number_PR);
                        ent.Attachment = Clean(item.Attachment ?? ent.Attachment);
                        ent.Notes = Clean(item.Notes ?? ent.Notes);

                        // Mirror Request_Type if property exists
                        var reqTypeU = TryGetStringProp(item, "Request_Type");
                        if (reqTypeU == null) reqTypeU = TryGetStringProp(ent, "Request_Type");
                        TrySetStringProp(ent, "Request_Type", Clean(reqTypeU));

                        ent.Updated_Date = now; ent.Updated_By = user;
                        db.Entry(ent).State = EntityState.Modified;
                        break;

                    case "D":
                        db.TrRequestDetails.Remove(ent);
                        break;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(crud), "Use I/U/D");
                }

                return db.SaveChanges();
            }
        }

        public static int BulkInsert(int requestId, IEnumerable<TrRequestDetail> items)
        {
            using (var db = new SpkDbContext())
            {
                var user = (System.Web.HttpContext.Current?.User?.Identity?.Name) ?? "system";
                var now = DateTime.Now;

                foreach (var i in (items ?? Enumerable.Empty<TrRequestDetail>()))
                {
                    // Minimal validation (selaras FE & SaveAll controller):
                    // Wajib: Category & Type_Unit, Qty >= 1
                    var cat = Clean(i.Category);
                    var typ = Clean(i.Type_Unit);
                    var qty = CleanQty(i.Qty);

                    if (string.IsNullOrWhiteSpace(cat) || string.IsNullOrWhiteSpace(typ))
                        continue;

                    var ent = new TrRequestDetail
                    {
                        ID_SPK = requestId,
                        Vendor = Clean(i.Vendor),
                        Category = cat,
                        Type_Unit = typ,
                        Model = Clean(i.Model),
                        UOM = Clean(i.UOM),
                        Serial_Number = Clean(i.Serial_Number), // optional
                        Qty = qty,
                        Email_Vendor = Clean(i.Email_Vendor),
                        Number_PR = Clean(i.Number_PR),
                        Attachment = Clean(i.Attachment),
                        Notes = Clean(i.Notes),
                        Created_By = user,
                        Created_Date = now,
                        Updated_By = user,
                        Updated_Date = now
                    };

                    // Isi Request_Type di detail (jika kolomnya ada)
                    var reqType = Clean(TryGetStringProp(i, "Request_Type"));
                    TrySetStringProp(ent, "Request_Type", reqType);

                    db.TrRequestDetails.Add(ent);
                }

                return db.SaveChanges();
            }
        }

        // Aliases
        public static IList<TrRequestDetail> ListByRequestId(int requestId) => GetByRequest(requestId);
        public static int Add(TrRequestDetail item) => Update(item, "I");
        public static int DeleteById(int id) => Update(new TrRequestDetail { ID = id }, "D");
    }
}
