using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.Helper
{
    public class EmailConfigPR
    {
        public string SMTPAddress { get; } = "mail.tmt.co.id";
        public bool SMTPSSL { get; } = false;
        public bool SMTPAuthAnonymous { get; } = false;
        public int SMTPPort { get; } = 25;
        public int SMTPTimeOut { get; } = 1000000;
        public string SMTPUserName { get; } = "noreply@trakindo.co.id";
        public string SMTPPassword { get; } = "trakindo#1909";
    }
    public class CentralizedApprovalHelper
    {
        private readonly EmailConfigPR _emailConfig = new EmailConfigPR();

        public bool EmailError(string EmailRequestor, string PayloadLogError, string App, string Action)
        {
            try
            {
                MailMessage mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailConfig.SMTPUserName),
                    IsBodyHtml = true,
                    Subject = "[ERROR] TAP - " + App
                };
                mailMessage.Body = $@"
                <!DOCTYPE html>
                <html lang='en'>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <title>Email Notification</title>
                </head>
                <body style='font-family: Arial, sans-serif; background-color: #f7f7f7; padding: 30px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 5px; box-shadow: 0px 0px 10px rgba(0,0,0,0.1);'>
                        <header>
                            <img src='https://trakindo.co.id/cfind/convert/webp/thumb/images/dev/cover_w200_h53_logo.png.webp' alt='Company Logo' style='max-width: 180px; display: block;'>
                            <h2 style='text-align: center; margin-top: 3rem; margin-bottom: 3rem;'>TAP Error Notification</h2>
                        </header>
                        <main>
                            <p>Dear ICT Team,</p>
                            <p>This request has error while trigger {Action}</p>                            
                            <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>
                            <tbody>
                                <tr>
                                   <th style='width: 50px; padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Error Details:</th>
                                        <td style='padding: 8px; border-top: 1px solid #ddd;'>  
                                            <div style='max-height: 400px; overflow-y: auto; word-wrap: break-word; word-break: break-word; white-space: pre-wrap; font-family: Consolas, monospace; font-size: 12px; background: #f5f5f5; padding: 10px; border-radius: 4px;'>{PayloadLogError}</div>
                                        </td>
                                </tr>
                            </tbody>
                            </table>
                        </main>
                        <footer style='margin-top: 1.5rem;'>                           
                            <p>Thank You</p>
                            <p><strong>TAP</strong></p>
                        </footer>
                    </div>
                </body>
                </html>
                ";
                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                if (environment == "Production")
                {
                    mailMessage.To.Add("tap.support@trakindo.co.id");
                    if (!string.IsNullOrWhiteSpace(EmailRequestor)) mailMessage.CC.Add(EmailRequestor);
                }
                else if (environment == "Development" || environment == "QA")
                {

                    mailMessage.To.Add("ict.dev10@trakindo.co.id");
                    mailMessage.To.Add("ict.bpm08@trakindo.co.id");   
                                     
                }
                else
                {
                    mailMessage.To.Add("ict.dev10@trakindo.co.id");
                    mailMessage.To.Add("ict.bpm08@trakindo.co.id");   
                }

                using (var client = new SmtpClient(_emailConfig.SMTPAddress))
                {
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(_emailConfig.SMTPUserName, _emailConfig.SMTPPassword);
                    client.Port = _emailConfig.SMTPPort;
                    client.EnableSsl = _emailConfig.SMTPSSL;
                    client.Send(mailMessage);
                }

                return true;
            }
            catch { 
            return false;
            }
            
        }

        public string GenerateCurlFromHttpClient(string url, string bearerToken, MultipartFormDataContent formContent)
        {
             
                var curl = new StringBuilder();
                curl.AppendLine($"curl -X POST \"{url}\" \\");
                curl.AppendLine($"  -H \"Authorization: Bearer {bearerToken}\" \\");
                curl.AppendLine($"  -H \"Content-Type: multipart/form-data\" \\");

                foreach (var content in formContent)
                {
                    var fieldName = content.Headers.ContentDisposition?.Name?.Trim('"');
                    if (!string.IsNullOrEmpty(fieldName))
                    {
                        var valueTask = content.ReadAsStringAsync();
                        valueTask.Wait();
                        var value = valueTask.Result;
                        
                        value = value.Replace("\\", "\\\\")
                                   .Replace("\"", "\\\"")
                                   .Replace("$", "\\$")
                                   .Replace("`", "\\`")
                                   .Replace("\r", "")
                                   .Replace("\n", "\\n");
                        
                        curl.AppendLine($"  -F \"{fieldName}={value}\" \\");
                    }
                }

                var result = curl.ToString().TrimEnd();
                if (result.EndsWith("\\"))
                {
                    result = result.Substring(0, result.Length - 2);
                }
                return result;
             
        }

        public async Task<bool> IsCentralized(string documentNumber)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var centralizedUrl = ConfigurationManager.AppSettings["Centralized_Endpoint"];
                    var bearerToken = "DEV.MODE"; //for dev;
                    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);

                    var documentUrl = $"{centralizedUrl}/api/MyDocument";
                    var documentFormData = new MultipartFormDataContent();
                    documentFormData.Add(new StringContent(documentNumber), "documentNumber");
                    var documentResponse = await httpClient.PostAsync(documentUrl, documentFormData);
                    if (!documentResponse.IsSuccessStatusCode)
                        return false;

                    var documentJsonResponse = await documentResponse.Content.ReadAsStringAsync();
                    dynamic documentApiResponse = JsonConvert.DeserializeObject(documentJsonResponse);

                    if (documentApiResponse?.Data == null || documentApiResponse.Data.Count == 0)
                        return false;

                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
