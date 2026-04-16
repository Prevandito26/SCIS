using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using App.Data.Domain.SPK;

namespace App.Service.SPK
{
    public class EmailServiceSPK
    {
        private readonly string _connStr =
            (WebConfigurationManager.ConnectionStrings["SPKConnection"] != null
                ? WebConfigurationManager.ConnectionStrings["SPKConnection"].ConnectionString
                : null)
            ?? (WebConfigurationManager.ConnectionStrings["spkConnection"] != null
                ? WebConfigurationManager.ConnectionStrings["spkConnection"].ConnectionString
                : null);

        public string SMTPAddress { get; private set; }
        public bool SMTPSSL { get; private set; }
        public bool SMTPAuthAnonymous { get; private set; }
        public int SMTPPort { get; private set; }
        public int SMTPTimeOut { get; private set; }
        public string SMTPUserName { get; private set; }
        public string SMTPPassword { get; private set; }

        private string FromEmail { get { return SMTPUserName; } }
        private string FromDisplay { get { return "Work Order Request System"; } }

        private static Dictionary<string, string> _statusMapCache;
        private static DateTime _statusMapCacheAt;

        public EmailServiceSPK()
        {
            SMTPAddress = "mail.tmt.co.id";
            SMTPSSL = false;
            SMTPAuthAnonymous = false;
            SMTPPort = 25;
            SMTPTimeOut = 1000000;
            SMTPUserName = "noreply@trakindo.co.id";
            SMTPPassword = "trakindo#1909";
        }

        private static string NormalizeStatus(string s)
        {
            s = (s ?? "").Trim().ToLowerInvariant();
            s = Regex.Replace(s, @"\s+", " ");
            return s;
        }

        private Dictionary<string, string> LoadStatusMap()
        {
            if (_statusMapCache != null && (DateTime.UtcNow - _statusMapCacheAt).TotalMinutes < 10) return _statusMapCache;
            var json = GetConfigValue("SPK", "Status_Label_Map");
            if (string.IsNullOrWhiteSpace(json)) { _statusMapCache = null; return null; }
            try
            {
                var ser = new JavaScriptSerializer();
                var raw = ser.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();
                var norm = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var kv in raw) norm[NormalizeStatus(kv.Key)] = kv.Value ?? "";
                _statusMapCache = norm;
                _statusMapCacheAt = DateTime.UtcNow;
                return _statusMapCache;
            }
            catch { _statusMapCache = null; return null; }
        }

        private string MapStatusLabel(string raw)
        {
            var dict = LoadStatusMap();
            var key = NormalizeStatus(raw);
            string v;
            if (dict != null && dict.TryGetValue(key, out v) && !string.IsNullOrWhiteSpace(v)) return v;
            return raw ?? "";
        }

        private bool TryLoadTemplate(string code, out string subject, out string body)
        {
            subject = null;
            body = null;
            if (string.IsNullOrWhiteSpace(_connStr) || string.IsNullOrWhiteSpace(code))
                return false;
            try
            {
                using (var cn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand(@"
            SELECT TOP(1) Subject, Body
            FROM [dbo].[mt_email_template]
            WHERE Name = @code AND Type = 'EMAIL'
            ORDER BY ISNULL(Updated_Date, Created_Date) DESC, ISNULL(ETL_Date,'1900-01-01') DESC;", cn))
                {
                    var p = cmd.Parameters.Add("@code", SqlDbType.NVarChar, 50);
                    p.Value = (object)code ?? DBNull.Value;
                    cn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            subject = Convert.ToString(rd["Subject"]);
                            body = Convert.ToString(rd["Body"]);
                            return !string.IsNullOrEmpty(subject) && !string.IsNullOrEmpty(body);
                        }
                    }
                }
            }
            catch
            {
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

        private void LogEmail(int? requestId, string spkNumber, string type, string to, string cc, string bcc,
                              string subj, string html, string status, string error)
        {
            if (string.IsNullOrWhiteSpace(_connStr)) return;
            try
            {
                using (var cn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand(@"
                    INSERT INTO [dbo].[spk_email_log]
                    (RequestId,SPK_Number,Type,ToEmail,CcEmail,BccEmail,Subject,BodyHtml,Status,Error,Created_Date)
                    VALUES (@rid,@spk,@type,@to,@cc,@bcc,@subj,@body,@st,@err,GETDATE());", cn))
                {
                    cmd.Parameters.AddWithValue("@rid", (object)requestId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@spk", (object)spkNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@type", (object)type ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@to", (object)to ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@cc", (object)cc ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@bcc", (object)bcc ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@subj", (object)subj ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@body", (object)html ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@st", (object)status ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@err", (object)error ?? DBNull.Value);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
            }
        }

        public bool SendSPK(string templateCode, int? requestId, TrRequest hdr, int approvalLevel, string remarks)
        {
            return SendSPK(templateCode, requestId, hdr, approvalLevel, remarks, null, null, null, null);
        }

        public bool SendSPK(string templateCode, int? requestId, TrRequest hdr, int approvalLevel, string remarks, string attachmentFileName, byte[] attachmentBytes)
        {
            return SendSPK(templateCode, requestId, hdr, approvalLevel, remarks, attachmentFileName, attachmentBytes, null, null);
        }

        public bool SendSPK(string templateCode, int? requestId, TrRequest hdr, int approvalLevel, string remarks, string attachmentFileName, byte[] attachmentBytes, string vendorsBefore, string vendorsAfter)
        {
            string subjTmpl, bodyTmpl;
            if (!TryLoadTemplate(templateCode, out subjTmpl, out bodyTmpl))
            {
                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, null, null, null, null, null, "Fail", "Template not found");
                return false;
            }

            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            map["SPK_Number"] = hdr != null && hdr.SPK_Number != null ? hdr.SPK_Number : "";
            map["Project_Name"] = hdr != null && hdr.Project_Name != null ? hdr.Project_Name : "";
            map["Status"] = MapStatusLabel(hdr != null ? hdr.Status : null);
            map["ApprovalLevel"] = approvalLevel <= 0 ? "" : approvalLevel.ToString();
            map["Trading"] = hdr != null && hdr.Trading != null ? hdr.Trading : "";
            map["Customer_Name"] = hdr != null && hdr.Customer_Name != null ? hdr.Customer_Name : "";
            map["PIC"] = hdr != null && hdr.PIC != null ? hdr.PIC : "";
            map["Remarks"] = remarks ?? "";
            map["Now"] = DateTime.Now.ToString("dd-MMM-yyyy HH:mm");
            map["Vendors_Before"] = vendorsBefore ?? "";
            map["Vendors_After"] = vendorsAfter ?? "";
            map["PIC_Name"] = LookupNamesForUserIds(hdr != null ? hdr.PIC : null) ?? "";


            var subject = Render(subjTmpl, map) ?? "";
            var html = Render(bodyTmpl, map) ?? "";

            var fromEmailRaw = FromEmail;
            //var internalToRaw = string.Equals(templateCode, "revise", StringComparison.OrdinalIgnoreCase)
            //    ? null
            //    : GetConfigValue("SPK", "Email_Internal_Approval_To");
            string internalToRaw = null;
            var overrideToRaw = GetConfigValue("SPK", "Email_Override_To");
            var enableSendRaw = GetConfigValue("SPK", "Email_Enable_Send");


            bool enableSend = !string.IsNullOrWhiteSpace(enableSendRaw) &&
                              (string.Equals(enableSendRaw.Trim(), "1", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(enableSendRaw.Trim(), "true", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(enableSendRaw.Trim(), "yes", StringComparison.OrdinalIgnoreCase));

            var picTo = enableSend ? LookupEmailsForUserIds(hdr != null ? hdr.PIC : null) : null;
            var mergedTo = JoinEmails(new[] { internalToRaw, picTo });
            string toEmail = JoinEmails(string.IsNullOrWhiteSpace(overrideToRaw) ? new[] { mergedTo } : new[] { overrideToRaw });

            string fromEmail = (fromEmailRaw ?? "").Trim();
            string fromDisplay = (FromDisplay ?? "").Trim();

            if (string.IsNullOrWhiteSpace(fromEmail))
            {
                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, toEmail, null, null, subject, html, "Fail", "FromEmail is null/empty");
                return false;
            }

            if (string.IsNullOrWhiteSpace(toEmail))
            {
                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, toEmail, null, null, subject, html, "Fail", "ToEmail is null/empty");
                return false;
            }

            try
            {
                var fromAddr = new MailAddress(fromEmail, fromDisplay, Encoding.UTF8);
                using (var msg = new MailMessage())
                {
                    msg.From = fromAddr;
                    msg.Sender = fromAddr;
                    foreach (var addr in SplitEmails(toEmail)) msg.To.Add(new MailAddress(addr));
                    msg.Subject = subject;
                    msg.Body = html;
                    msg.IsBodyHtml = true;
                    msg.BodyEncoding = Encoding.UTF8;
                    msg.SubjectEncoding = Encoding.UTF8;

                    if (attachmentBytes != null && attachmentBytes.Length > 0 && !string.IsNullOrWhiteSpace(attachmentFileName))
                    {
                        var ms = new MemoryStream(attachmentBytes);
                        var att = new Attachment(ms, SafeFileName(attachmentFileName), GetMimeTypeFromName(attachmentFileName));
                        msg.Attachments.Add(att);
                    }

                    using (var smtp = new SmtpClient(SMTPAddress, SMTPPort))
                    {
                        smtp.EnableSsl = SMTPSSL;
                        smtp.Timeout = SMTPTimeOut;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.UseDefaultCredentials = false;
                        if (SMTPAuthAnonymous)
                            smtp.Credentials = CredentialCache.DefaultNetworkCredentials;
                        else
                            smtp.Credentials = new NetworkCredential(SMTPUserName, SMTPPassword);
                        smtp.Send(msg);
                    }
                }

                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, toEmail, null, null, subject, html, "Sent", null);
                return true;
            }
            catch (FormatException fex)
            {
                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, toEmail, null, null, subject, html, "Fail", "Invalid email format: " + fex.Message);
                return false;
            }
            catch (Exception ex)
            {
                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, toEmail, null, null, subject, html, "Fail", ex.Message);
                return false;
            }
        }

        private static string GetMimeTypeFromName(string fileName)
        {
            var ext = (Path.GetExtension(fileName) ?? "").ToLowerInvariant();
            switch (ext)
            {
                case ".pdf": return "application/pdf";
                case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".xls": return "application/vnd.ms-excel";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".doc": return "application/msword";
                case ".png": return "image/png";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                default: return "application/octet-stream";
            }
        }

        public string ResolveEmailsForUserIds(string userIdsRaw)
        {
            return LookupEmailsForUserIds(userIdsRaw);
        }

        private string LookupNamesForUserIds(string userIdsRaw)
        {
            var ids = SplitUserIds(userIdsRaw).ToArray();
            if (ids.Length == 0) return null;
            if (string.IsNullOrWhiteSpace(_connStr)) return null;

            try
            {
                using (var cn = new SqlConnection(_connStr))
                {
                    var sb = new StringBuilder();
                    var prms = new List<SqlParameter>();
                    for (int i = 0; i < ids.Length; i++)
                    {
                        if (i > 0) sb.Append(",");
                        sb.Append("@u" + i);
                        prms.Add(new SqlParameter("@u" + i, SqlDbType.NVarChar, 200) { Value = ids[i] });
                    }

                    var sql = @"
SELECT DISTINCT NULLIF(LTRIM(RTRIM([Employee_Name])), '') AS Employee_Name
FROM [SPK].[dbo].[mt_user]
WHERE [scis_id] IN (" + sb + @")
   OR [Employee_Id] IN (" + sb + @")
   OR [Employee_xupj] IN (" + sb + @");";

                    using (var cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddRange(prms.ToArray());
                        for (int i = 0; i < prms.Count; i++)
                        {
                            cmd.Parameters.Add(new SqlParameter("@u" + (i + prms.Count), SqlDbType.NVarChar, 200) { Value = ids[i] });
                        }
                        for (int i = 0; i < prms.Count; i++)
                        {
                            cmd.Parameters.Add(new SqlParameter("@u" + (i + (prms.Count * 2)), SqlDbType.NVarChar, 200) { Value = ids[i] });
                        }

                        cn.Open();
                        var names = new List<string>();
                        using (var rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                var n = rd["Employee_Name"] as string;
                                if (!string.IsNullOrWhiteSpace(n)) names.Add(n.Trim());
                            }
                        }
                        return names.Count == 0 ? null : string.Join("; ", names.Distinct(StringComparer.OrdinalIgnoreCase));
                    }
                }
            }
            catch
            {
                return null;
            }
        }


        public bool SendTemplateTo(string templateCode, int? requestId, TrRequest hdr, int approvalLevel, string remarks, string toEmails, string ccEmails = null, string bccEmails = null)
        {
            string subjTmpl, bodyTmpl;
            if (!TryLoadTemplate(templateCode, out subjTmpl, out bodyTmpl))
            {
                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, toEmails, ccEmails, bccEmails, null, null, "Fail", "Template not found");
                return false;
            }

            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            map["SPK_Number"] = hdr != null && hdr.SPK_Number != null ? hdr.SPK_Number : "";
            map["Project_Name"] = hdr != null && hdr.Project_Name != null ? hdr.Project_Name : "";
            map["Status"] = MapStatusLabel(hdr != null ? hdr.Status : null);
            map["ApprovalLevel"] = approvalLevel <= 0 ? "" : approvalLevel.ToString();
            map["Trading"] = hdr != null && hdr.Trading != null ? hdr.Trading : "";
            map["Customer_Name"] = hdr != null && hdr.Customer_Name != null ? hdr.Customer_Name : "";
            map["PIC"] = hdr != null && hdr.PIC != null ? hdr.PIC : "";
            map["Division"] = hdr != null && hdr.Division != null ? hdr.Division : "";
            map["Remarks"] = remarks ?? "";
            map["Now"] = DateTime.Now.ToString("dd-MMM-yyyy HH:mm");
            map["PIC_Name"] = LookupNamesForUserIds(hdr != null ? hdr.PIC : null) ?? "";
            map["To_Name"] = LookupNamesForUserIds(toEmails) ?? "";


            var subject = Render(subjTmpl, map) ?? "";
            var html = Render(bodyTmpl, map) ?? "";

            var overrideToRaw = GetConfigValue("SPK", "Email_Override_To");
            var enableSendRaw = GetConfigValue("SPK", "Email_Enable_Send");
            bool enableSend = !string.IsNullOrWhiteSpace(enableSendRaw) &&
                              (string.Equals(enableSendRaw.Trim(), "1", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(enableSendRaw.Trim(), "true", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(enableSendRaw.Trim(), "yes", StringComparison.OrdinalIgnoreCase));

            var finalTo = enableSend ? (toEmails ?? "") : "";

            if (enableSend && string.Equals(templateCode, "complete_without_spk_prteam", StringComparison.OrdinalIgnoreCase))
            {
                var mgrTo = LookupEmailsForPositionName("Manager Ordering & Allocation");
                finalTo = JoinEmails(new[] { finalTo, mgrTo });
            }

            if (!string.IsNullOrWhiteSpace(overrideToRaw)) finalTo = overrideToRaw;


            var fromEmail = (FromEmail ?? "").Trim();
            var fromDisplay = (FromDisplay ?? "").Trim();

            if (string.IsNullOrWhiteSpace(fromEmail))
            {
                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, finalTo, ccEmails, bccEmails, subject, html, "Fail", "FromEmail is null/empty");
                return false;
            }

            if (string.IsNullOrWhiteSpace(finalTo))
            {
                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, finalTo, ccEmails, bccEmails, subject, html, "Fail", "ToEmail is null/empty");
                return false;
            }

            try
            {
                var fromAddr = new MailAddress(fromEmail, fromDisplay, Encoding.UTF8);
                using (var msg = new MailMessage())
                {
                    msg.From = fromAddr;
                    msg.Sender = fromAddr;

                    foreach (var addr in SplitEmails(finalTo)) msg.To.Add(new MailAddress(addr));
                    foreach (var addr in SplitEmails(ccEmails)) msg.CC.Add(new MailAddress(addr));
                    foreach (var addr in SplitEmails(bccEmails)) msg.Bcc.Add(new MailAddress(addr));

                    msg.Subject = subject;
                    msg.Body = html;
                    msg.IsBodyHtml = true;
                    msg.BodyEncoding = Encoding.UTF8;
                    msg.SubjectEncoding = Encoding.UTF8;

                    using (var smtp = new SmtpClient(SMTPAddress, SMTPPort))
                    {
                        smtp.EnableSsl = SMTPSSL;
                        smtp.Timeout = SMTPTimeOut;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtp.UseDefaultCredentials = false;
                        if (SMTPAuthAnonymous)
                            smtp.Credentials = CredentialCache.DefaultNetworkCredentials;
                        else
                            smtp.Credentials = new NetworkCredential(SMTPUserName, SMTPPassword);
                        smtp.Send(msg);
                    }
                }

                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, finalTo, ccEmails, bccEmails, subject, html, "Sent", null);
                return true;
            }
            catch (FormatException fex)
            {
                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, finalTo, ccEmails, bccEmails, subject, html, "Fail", "Invalid email format: " + fex.Message);
                return false;
            }
            catch (Exception ex)
            {
                LogEmail(requestId, hdr != null ? hdr.SPK_Number : null, templateCode, finalTo, ccEmails, bccEmails, subject, html, "Fail", ex.Message);
                return false;
            }
        }

        private static string SafeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "file";
            var invalid = Path.GetInvalidFileNameChars();
            var sb = new StringBuilder();
            foreach (var ch in name)
            {
                sb.Append(Array.IndexOf(invalid, ch) >= 0 ? '_' : ch);
            }
            var cleaned = sb.ToString().Trim();
            if (string.IsNullOrWhiteSpace(cleaned)) cleaned = "file";
            return cleaned;
        }

        private string GetConfigValue(string urlType, string urlName)
        {
            if (string.IsNullOrWhiteSpace(_connStr)) return null;
            try
            {
                using (var cn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand(@"
                    SELECT TOP(1) Url_Value
                    FROM [dbo].[mt_url]
                    WHERE Url_Type = @t AND Url_Name = @n AND ISNULL(Url_Status,0)=1
                    ORDER BY ISNULL(ETL_Date,'1900-01-01') DESC;", cn))
                {
                    cmd.Parameters.Add("@t", SqlDbType.NVarChar, 100).Value = (object)urlType ?? DBNull.Value;
                    cmd.Parameters.Add("@n", SqlDbType.NVarChar, 200).Value = (object)urlName ?? DBNull.Value;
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

        private static IEnumerable<string> SplitEmails(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) yield break;
            var parts = raw.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts)
            {
                var s = (p ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(s)) yield return s;
            }
        }

        private static IEnumerable<string> SplitUserIds(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) yield break;
            var parts = raw.Split(new[] { ',', ';', '|', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts)
            {
                var s = (p ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(s)) yield return s;
            }
        }

        private static string JoinEmails(IEnumerable<string> sources)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var src in sources ?? Enumerable.Empty<string>())
            {
                foreach (var e in SplitEmails(src)) set.Add(e);
            }
            return string.Join(",", set);
        }

        private string LookupEmailsForPositionName(string positionName)
        {
            if (string.IsNullOrWhiteSpace(positionName)) return null;
            if (string.IsNullOrWhiteSpace(_connStr)) return null;

            try
            {
                using (var cn = new SqlConnection(_connStr))
                using (var cmd = new SqlCommand(@"
SELECT DISTINCT NULLIF(LTRIM(RTRIM([Email])), '') AS Email
FROM [SPK].[dbo].[mt_user]
WHERE NULLIF(LTRIM(RTRIM([Position_Name])), '') = @p
  AND NULLIF(LTRIM(RTRIM([Email])), '') IS NOT NULL;", cn))
                {
                    cmd.Parameters.Add("@p", SqlDbType.NVarChar, 200).Value = positionName.Trim();
                    cn.Open();

                    var emails = new List<string>();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            var e = rd["Email"] as string;
                            if (!string.IsNullOrWhiteSpace(e)) emails.Add(e.Trim());
                        }
                    }
                    return JoinEmails(new[] { string.Join(",", emails) });
                }
            }
            catch
            {
                return null;
            }
        }

        private string LookupEmailsForUserIds(string userIdsRaw)
        {
            var ids = SplitUserIds(userIdsRaw).ToArray();
            if (ids.Length == 0) return null;
            if (string.IsNullOrWhiteSpace(_connStr)) return null;

            try
            {
                using (var cn = new SqlConnection(_connStr))
                {
                    var sb = new StringBuilder();
                    var prms = new List<SqlParameter>();
                    for (int i = 0; i < ids.Length; i++)
                    {
                        if (i > 0) sb.Append(",");
                        sb.Append("@u" + i);
                        prms.Add(new SqlParameter("@u" + i, SqlDbType.NVarChar, 200) { Value = ids[i] });
                    }

                    var sql = @"
SELECT DISTINCT NULLIF(LTRIM(RTRIM([Email])), '') AS Email
FROM [SPK].[dbo].[mt_user]
WHERE [scis_id] IN (" + sb + @")
   OR [Employee_Id] IN (" + sb + @");";

                    using (var cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddRange(prms.ToArray());
                        for (int i = 0; i < prms.Count; i++)
                        {
                            cmd.Parameters.Add(new SqlParameter("@u" + (i + prms.Count), SqlDbType.NVarChar, 200) { Value = ids[i] });
                        }

                        cn.Open();
                        var emails = new List<string>();
                        using (var rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                var e = rd["Email"] as string;
                                if (!string.IsNullOrWhiteSpace(e)) emails.Add(e.Trim());
                            }
                        }
                        return JoinEmails(new[] { string.Join(",", emails) });
                    }
                }
            }
            catch
            {
                return null;
            }
        }

    }
}
