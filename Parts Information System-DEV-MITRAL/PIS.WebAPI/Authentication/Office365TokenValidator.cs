using System;
using System.Configuration;
using System.IO;
using System.Net;
using Newtonsoft.Json.Linq;

namespace PIS.WebAPI.Authentication
{
    public class Office365TokenValidator
    {
        public static bool ValidateToken(string token, out string email)
        {
            email = null;
            bool result_isDev = false;
            bool isDev = bool.TryParse(ConfigurationManager.AppSettings["IsDev"], out result_isDev) && result_isDev;

            try
            {
                if (!isDev)
                {
                    var request = (HttpWebRequest)WebRequest.Create("https://graph.microsoft.com/v1.0/me");
                    request.Headers.Add("Authorization", "Bearer " + token);
                    request.Method = "GET";
                    request.ContentType = "application/json";

                    using (var response = (HttpWebResponse)request.GetResponse())
                    {
                        using (var reader = new StreamReader(response.GetResponseStream()))
                        {
                            var result = reader.ReadToEnd();
                            var json = JObject.Parse(result);
                            email = json["mail"]?.ToString() ?? json["userPrincipalName"]?.ToString();
                            return !string.IsNullOrEmpty(email);
                        }
                    }
                }
                else
                {
                    email = "ICT.DEV";
                    return true;
                }
                
            }
            catch
            {
                return false;
            }
        }
    }
}