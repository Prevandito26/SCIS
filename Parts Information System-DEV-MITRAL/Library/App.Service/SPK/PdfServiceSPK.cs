using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.Configuration;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
using App.Data.Domain.SPK;

namespace App.Service.SPK
{
    public static class PdfServiceSPK
    {
        private static string GetConnString()
        {
            var c1 = WebConfigurationManager.ConnectionStrings["SPKConnection"]?.ConnectionString;
            var c2 = WebConfigurationManager.ConnectionStrings["spkConnection"]?.ConnectionString;
            return !string.IsNullOrWhiteSpace(c1) ? c1 : c2;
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

        private static HtmlTemplate LoadHtmlTemplate(string name)
        {
            try
            {
                using (var cn = new SqlConnection(GetConnString()))
                using (var cmd = new SqlCommand(@"
SELECT TOP(1) Config_Value
FROM [dbo].[mt_config] WITH (NOLOCK)
WHERE Config_Type='PDF_HTML' AND Config_Name=@n AND ISNULL(IsActive,1)=1
ORDER BY ISNULL(Updated_Date,Created_Date) DESC, ISNULL(ETL_Date,'1900-01-01') DESC;", cn))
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

        private static string ReplaceTokens(string text, object hdr, TrRequestDetail detail)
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
                    var full = GetFullNameByUserId(uid);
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

        private static string RenderHtml(HtmlTemplate tpl, TrRequest hdr, IEnumerable<TrRequestDetail> details)
        {
            var html = tpl?.Html ?? "";
            var css = tpl?.Css ?? "";
            html = html.Replace("{{CSS}}", css);
            var loopPattern = new Regex("\\{\\{#DETAILS\\}\\}([\\s\\S]*?)\\{\\{\\/DETAILS\\}\\}", RegexOptions.IgnoreCase);
            html = loopPattern.Replace(html, m =>
            {
                var chunk = m.Groups[1].Value;
                var list = (details ?? Enumerable.Empty<TrRequestDetail>()).ToList();
                if (list.Count == 0) return "";
                var sb = new System.Text.StringBuilder();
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

        private static byte[] GenerateFromHtmlTemplate(TrRequest hdr, IEnumerable<TrRequestDetail> details, HtmlTemplate tpl)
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
                    return GenerateFormPdfBytes_Default(hdr, details);
                }
                var getInstance = xmlWorkerType.GetMethod("GetInstance", BindingFlags.Public | BindingFlags.Static);
                var helper = getInstance.Invoke(null, null);
                using (var srHtml = new StringReader(html))
                using (var srCss = new StringReader(tpl?.Css ?? ""))
                {
                    var parse = xmlWorkerType.GetMethod("ParseXHtml", new[] { typeof(PdfWriter), typeof(Document), typeof(TextReader), typeof(TextReader) });
                    parse.Invoke(helper, new object[] { writer, doc, srHtml, srCss });
                }
                doc.Close();
                var bytes = ms.ToArray();
                writer.Close();
                return bytes;
            }
        }

        public static byte[] GenerateFormPdfBytes(TrRequest hdr, IEnumerable<TrRequestDetail> details)
        {
            var tpl = LoadHtmlTemplate("SPK_COMPLETION_FORM");
            if (tpl != null) return GenerateFromHtmlTemplate(hdr ?? new TrRequest(), details, tpl);
            return GenerateFormPdfBytes_Default(hdr, details);
        }

        public static string GenerateFormPdfToFolder(TrRequest hdr, IEnumerable<TrRequestDetail> details, string baseUploadRoot, out byte[] pdfBytes, out string fileName)
        {
            if (hdr == null) hdr = new TrRequest();
            pdfBytes = GenerateFormPdfBytes(hdr, details);
            var spk = (hdr.SPK_Number ?? "SPK").Replace("/", "_").Replace("\\", "_").Trim();
            if (string.IsNullOrEmpty(spk)) spk = "SPK";
            fileName = $"CompletionOfUnit_{spk}_{DateTime.Now:yyyyMMddHHmm}.pdf";
            if (string.IsNullOrWhiteSpace(baseUploadRoot)) throw new ArgumentException("baseUploadRoot tidak boleh kosong.", nameof(baseUploadRoot));
            var requestIdPart = (hdr.ID > 0 ? hdr.ID.ToString() : "Unknown");
            var targetFolder = Path.Combine(baseUploadRoot, "CompletionForms", requestIdPart);
            if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder);
            var fullPath = Path.Combine(targetFolder, fileName);
            File.WriteAllBytes(fullPath, pdfBytes ?? new byte[0]);
            return fullPath;
        }

        private static byte[] GenerateFormPdfBytes_Default(TrRequest hdr, IEnumerable<TrRequestDetail> details)
        {
            if (hdr == null) hdr = new TrRequest();
            var list = (details ?? Enumerable.Empty<TrRequestDetail>()).ToList();
            var statusSafe = (hdr.Status ?? "").Trim().ToLowerInvariant();
            bool isApproval1 = statusSafe.StartsWith("approval 1");
            bool isApproval2 = statusSafe.StartsWith("approval 2");
            bool isApproval3 = statusSafe.StartsWith("completed");
            bool isCompleted = statusSafe == "completed";
            bool showFull = isApproval1 || isApproval2 || isApproval3 || isCompleted;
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
                var picName = GetFullNameByUserId(hdr.PIC);
                if (string.IsNullOrWhiteSpace(picName)) picName = hdr.PIC;
                AddInfoCell(info, "PIC", picName, fontCell);
                AddInfoCell(info, "Project Period", (hdr.Start_Date.HasValue ? hdr.Start_Date.Value.ToString("dd-MMM-yyyy") : "") + " s/d " + (hdr.End_Date.HasValue ? hdr.End_Date.Value.ToString("dd-MMM-yyyy") : ""), fontCell);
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
                        AddTxt(table, (d.Qty > 0 ? d.Qty.ToString() : "1"), fontCell);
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
    }
}
