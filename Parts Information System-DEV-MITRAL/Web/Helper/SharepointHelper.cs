using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Xml;
using System.Xml.Linq;
//using TUPortalHelper.Models;

namespace App.Web.Helper
{
    public static class SharepointHelper
    {
        public static XDocument GetXDoc(string requestUrl, string acceptHeader, List<Cookie> cookies)
        {
            var xdoc = new XDocument();

            // prepare HttpWebRequest to execute REST API call
            var httpReq = (HttpWebRequest)WebRequest.Create(requestUrl);

            // add access token string as Authorization header
            httpReq.Accept = acceptHeader;

            string domainCookie = string.Empty;
            if (string.IsNullOrEmpty(WebConfigurationManager.AppSettings["DomainForCookie"]))
            {
                domainCookie = httpReq.RequestUri.Host;
            }
            else
            {
                domainCookie = WebConfigurationManager.AppSettings["DomainForCookie"];
            }

            httpReq.CookieContainer = new CookieContainer();
            foreach (var cookie in cookies)
            {
                cookie.Domain = domainCookie;
                httpReq.CookieContainer.Add(cookie);
            }

            // execute REST API call and inspect response
            HttpWebResponse responseForUser = (HttpWebResponse)httpReq.GetResponse();
            StreamReader readerUser = new StreamReader(responseForUser.GetResponseStream());
            xdoc = XDocument.Load(readerUser);
            readerUser.Close();
            readerUser.Dispose();

            return xdoc;
        }

        public static string GetAccountAndId(string hostWeb, string acceptHeader, List<Cookie> cookies)
        {
            string requestUrl = hostWeb + "/_api/Web/CurrentUser?$select=Id,LoginName,Title,Email";

            string accountId = string.Empty;

            XDocument docUser = GetXDoc(requestUrl, acceptHeader, cookies);

            //Read properties
            XNamespace ns = "http://www.w3.org/2005/Atom";
            XNamespace d = "http://schemas.microsoft.com/ado/2007/08/dataservices";
            XNamespace m = "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata";

            var userLogName = docUser.Descendants(m + "properties").FirstOrDefault().Element(d + "LoginName").Value;
            var userId = docUser.Descendants(m + "properties").FirstOrDefault().Element(d + "Id").Value;

            accountId = userLogName.Split('|').Last() + "|" + userId;

            return accountId;
        }

        public static string GetUserId(string hostWeb, string acceptHeader, HttpCookie cookie)
        {
            var fedAuthCookie = new Cookie()
            {
                Expires = cookie.Expires,
                Name = cookie.Name,
                Path = cookie.Path,
                Secure = cookie.Secure,
                Value = String.IsNullOrEmpty(cookie.Value) ? "" : cookie.Value.Replace(' ', '+')
            };
            var cookies = new List<Cookie>();
            cookies.Add(fedAuthCookie);

            string requestUrl = hostWeb + "/_api/Web/CurrentUser?$select=Id,LoginName,Title,Email";

            string accountId = string.Empty;

            XDocument docUser = GetXDoc(requestUrl, acceptHeader, cookies);

            //Read properties
            XNamespace ns = "http://www.w3.org/2005/Atom";
            XNamespace d = "http://schemas.microsoft.com/ado/2007/08/dataservices";
            XNamespace m = "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata";

            var userLogName = docUser.Descendants(m + "properties").FirstOrDefault().Element(d + "LoginName").Value;
            var userId = docUser.Descendants(m + "properties").FirstOrDefault().Element(d + "Id").Value;

            accountId = userLogName.Split('|').Last() + "|" + userId;

            return accountId.Split('|')[0].ToString();
        }

        public static List<string> GetUserGroups(string hostWeb, string acceptHeader, List<Cookie> cookies, string userId)
        {
            List<string> userGroups = new List<string>();

            string requestUrl = hostWeb + "/_api/Web/GetUserById(" + userId + ")/Groups";

            XDocument docGroup = GetXDoc(requestUrl, acceptHeader, cookies);

            //Read properties
            XNamespace ns = "http://www.w3.org/2005/Atom";
            XNamespace d = "http://schemas.microsoft.com/ado/2007/08/dataservices";
            XNamespace m = "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata";

            foreach (XElement content in docGroup.Root.Descendants(ns + "entry").Descendants(ns + "content"))
            {
                userGroups.Add(content.Element(m + "properties").Element(d + "LoginName").Value);
            }

            return userGroups;
        }

        public static bool IsValid(System.Web.HttpCookie userCookie, System.Web.HttpCookie fedAuth, Uri Referer)
        {
            //get cookie sp
            //var userCookie = (HttpContext.Request.Cookies.Get("sp") != null) ? HttpContext.Request.Cookies.Get("sp") : null;
            if (userCookie == null)
            {
                return false;
            }
            var usernameCookie = userCookie.Value;
            usernameCookie = Decrypt(userCookie.Value);
            
            //get cookie fedAuth
            //var fedAuth = HttpContext.Request.Cookies.Get("FedAuth");
            var fedAuthCookie = new Cookie()
            {
                Expires = fedAuth.Expires,
                Name = fedAuth.Name,
                Path = fedAuth.Path,
                Secure = fedAuth.Secure,
                Value = String.IsNullOrEmpty(fedAuth.Value) ? "" : fedAuth.Value.Replace(' ', '+')
            };
            var cookies = new List<Cookie>();
            cookies.Add(fedAuthCookie);
            //string host = "http://portal.trakindo.co.id";
            string host = "http://" + System.Configuration.ConfigurationManager.AppSettings["Host"].ToString();
            string accountId = SharepointHelper.GetAccountAndId(host, @"application/atom+xml", cookies);
            var usernameFedAuth = accountId.Split('|')[0];

            //cek if exist
            var message = string.Empty;
            if (usernameCookie.Trim().ToLower() != usernameFedAuth.Trim().ToLower())
            {
                message = "Error : Different logged in user! (cookie=" + usernameCookie + ", sp=" + usernameFedAuth + ")";
                return false;
            }
            else
            {
                var userId = accountId.Split('|')[1];
                List<string> userGroups = GetUserGroups(host, @"application/atom+xml", cookies, userId);

                // TODO: prepare spuser properties
                //SharePointUser spUser = new SharePointUser(userLogin, "", "", userGroups.Distinct().ToList());

                message = "Success : user=" + usernameFedAuth + ", group=" + userGroups.Count;
                return true;
            }
        }

        public static bool IsReferer(Uri referer)
        {
            if(referer != null)
            {
                //for development purpose hostReferer hard coded to "portal.trakindo.co.id"
                string hostReferer = referer.Host;
                //string hostReferer = "portal.trakindo.co.id";
                string portalHost = ConfigurationManager.AppSettings["Host"].ToString();
                return hostReferer == portalHost ? true : false;
            }
            else
                return false;
        }

        static Tuple<byte[], byte[]> CreateKeyIV(int blockSize)
        {
            var password = Encoding.ASCII.GetBytes("trakindo");
            var salt = new byte[] { 0x78, 0x57, 0x8e, 0x5a, 0x5d, 0x63, 0xcb, 0x06 };

            var pdb = new PasswordDeriveBytes(password, salt, "SHA1", 1000);

            //var key = pdb.GetBytes(blockSize / 8);
            //var iv = pdb.GetBytes(blockSize / 8);

            var key = pdb.GetBytes(16);
            var iv = pdb.GetBytes(16);

            return Tuple.Create(key, iv);
        }

        public static string Decrypt(string value)
        {
            const int blockSize = 128;
            var keyIV = CreateKeyIV(blockSize);

            // Encrypt the string to an array of bytes. 

            var decrypted = Convert.FromBase64String(value);
            return DecryptStringFromBytes(decrypted, keyIV.Item1, keyIV.Item2, blockSize);
        }

        static string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv, int blockSize)
        {
            // Check arguments. 
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException("key");
            if (iv == null || iv.Length <= 0)
                throw new ArgumentNullException("iv");

            // Declare the string used to hold 
            // the decrypted text. 
            string plaintext = null;

            // Create an RijndaelManaged object 
            // with the specified key and IV. 
            using (var rijAlg = new RijndaelManaged())
            {
                rijAlg.BlockSize = blockSize;
                rijAlg.Mode = CipherMode.ECB;
                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.
                var decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for decryption. 
                using (var msDecrypt = new MemoryStream(cipherText))
                {
                    using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (var srDecrypt = new StreamReader(csDecrypt))
                        {
                            // Read the decrypted bytes from the decrypting stream 
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }

            }

            return plaintext;
        }

        

        
        public static void InsertItemList(string hostWeb, HttpCookie fedAuth, string listTitle, object item)
        {
            try
            {
                // prepare HttpWebRequest to execute REST API call
                var httpReq = (HttpWebRequest)WebRequest.Create(hostWeb + "/_api/Web/lists/GetByTitle('" + listTitle + "')/Items");

                var fedAuthCookie = GetFedAuthCookie(hostWeb, fedAuth);

                var cookies = new List<Cookie>();
                cookies.Add(fedAuthCookie);

                httpReq.CookieContainer = new CookieContainer();
                foreach (var cookie in cookies)
                {
                    httpReq.CookieContainer.Add(cookie);
                }

                string formDigest = GetFormDigest(hostWeb, fedAuth);

                //Execute a REST request to add an item to the list.
                //string itemPostBody = "{'__metadata':{'type':'" + "SP.Data.External_x0020_Library_x0020_TasksListItem" + "'}, 'Title':'Leave Request'" + "}}"; // + ", 'AssignedToId':'8'" + ", 'ProcessId':'6'" + ", 'LeaveUrl':'https://10.10.2.108?ProcessId=6'" + ", 'AccountName':'i:0#.f|ldapmember|administrator@dev.local'}}";
                var javaScriptSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                string jsonString = javaScriptSerializer.Serialize(item);
                string itemPostBody = jsonString;

                Byte[] itemPostData = System.Text.Encoding.ASCII.GetBytes(itemPostBody);

                httpReq.Method = "POST";
                httpReq.ContentLength = itemPostBody.Length;
                httpReq.ContentType = "application/json;odata=verbose";
                httpReq.Accept = "application/json;odata=verbose";
                //itemRequest.Headers.Add("Authorization", "Bearer " + accessToken);
                httpReq.Headers.Add("X-RequestDigest", formDigest);
                Stream itemRequestStream = httpReq.GetRequestStream();

                itemRequestStream.Write(itemPostData, 0, itemPostData.Length);
                itemRequestStream.Close();

                HttpWebResponse itemResponse = (HttpWebResponse)httpReq.GetResponse();
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }

        }

        

        public static void UpdateItemList(string hostWeb, HttpCookie fedAuth, string listTitle, object item, string itemId)
        {
            try
            {
                // prepare HttpWebRequest to execute REST API call
                var httpReq = (HttpWebRequest)WebRequest.Create(hostWeb + "/_api/Web/lists/GetByTitle('" + listTitle + "')/Items(" + itemId + ")");
                var fedAuthCookie = GetFedAuthCookie(hostWeb, fedAuth);
                var cookies = new List<Cookie>();
                cookies.Add(fedAuthCookie);

                httpReq.CookieContainer = new CookieContainer();
                foreach (var cookie in cookies)
                {
                    httpReq.CookieContainer.Add(cookie);
                }

                string formDigest = GetFormDigest(hostWeb, fedAuth);

                //Execute a REST request to add an item to the list.
                var javaScriptSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                string jsonString = javaScriptSerializer.Serialize(item);
                string itemPostBody = jsonString;

                Byte[] itemPostData = System.Text.Encoding.ASCII.GetBytes(itemPostBody);

                httpReq.Method = "POST";
                httpReq.ContentLength = itemPostBody.Length;
                httpReq.ContentType = "application/json;odata=verbose";
                httpReq.Accept = "application/json;odata=verbose";
                //itemRequest.Headers.Add("Authorization", "Bearer " + accessToken);
                httpReq.Headers.Add("X-HTTP-Method", "MERGE");
                httpReq.Headers.Add("IF-MATCH", "*");
                httpReq.Headers.Add("X-RequestDigest", formDigest);
                Stream itemRequestStream = httpReq.GetRequestStream();

                itemRequestStream.Write(itemPostData, 0, itemPostData.Length);
                itemRequestStream.Close();

                HttpWebResponse itemResponse = (HttpWebResponse)httpReq.GetResponse();
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
        }

        public static Cookie GetFedAuthCookie(string hostWeb, HttpCookie fedAuth)
        {
            //if (WebConfigurationManager.AppSettings["TestMode"] == "1")
            //{
            //    fedAuth = new HttpCookie("FedAuth");
            //    fedAuth.Value = WebConfigurationManager.AppSettings["FedAuthCookie"];
            //}

            string domainCookie = string.Empty;
            if (string.IsNullOrEmpty(WebConfigurationManager.AppSettings["DomainForCookie"]))
            {
                var httpReq = (HttpWebRequest)WebRequest.Create(hostWeb);
                domainCookie = httpReq.RequestUri.Host;
            }
            else
            {
                domainCookie = WebConfigurationManager.AppSettings["DomainForCookie"];
            }

            // Make Cookie from fedAuth
            var fedAuthCookie = new Cookie()
            {
                Domain = domainCookie,
                Expires = fedAuth.Expires,
                Name = fedAuth.Name,
                Path = fedAuth.Path,
                Secure = fedAuth.Secure,
                Value = String.IsNullOrEmpty(fedAuth.Value) ? "" : fedAuth.Value.Replace(' ', '+').Replace("%2B", "+"),
            };

            return fedAuthCookie;
        }

        public static string GetFormDigest(string hostWeb, HttpCookie fedAuth)
        {
            HttpWebRequest contextinfoRequest = (HttpWebRequest)HttpWebRequest.Create(hostWeb + "/_api/contextinfo");

            var fedAuthCookie = GetFedAuthCookie(hostWeb, fedAuth);

            var cookies = new List<Cookie>();
            cookies.Add(fedAuthCookie);

            // Get X-RequestDigest
            contextinfoRequest.Method = "POST";
            contextinfoRequest.ContentType = "text/xml;charset=utf-8";
            contextinfoRequest.ContentLength = 0;
            //contextinfoRequest.Headers.Add("Authorization", "Bearer " + accessToken);
            contextinfoRequest.CookieContainer = new CookieContainer();
            foreach (var cookie in cookies)
            {
                contextinfoRequest.CookieContainer.Add(cookie);
            }

            HttpWebResponse contextinfoResponse = (HttpWebResponse)contextinfoRequest.GetResponse();
            StreamReader contextinfoReader = new StreamReader(contextinfoResponse.GetResponseStream(), System.Text.Encoding.UTF8);
            var formDigestXML = new XmlDocument();

            var xdoc = XDocument.Load(contextinfoReader);
            //Read properties
            XNamespace ns = "http://www.w3.org/2005/Atom";
            XNamespace d = "http://schemas.microsoft.com/ado/2007/08/dataservices";
            XNamespace m = "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata";

            string formDigest = xdoc.Descendants(d + "GetContextWebInformation").FirstOrDefault().Element(d + "FormDigestValue").Value;

            return formDigest;
        }

        public static string GetAccountId(string hostWeb, HttpCookie fedAuth, string userName)
        {
            string requestUrl = hostWeb + "/_api/Web/SiteUsers(@v)?@v=%27" + userName + "%27";

            string accountId = string.Empty;

            var fedAuthCookie = GetFedAuthCookie(requestUrl, fedAuth);
            List<Cookie> cookies = new List<Cookie>();
            cookies.Add(fedAuthCookie);

            XDocument docUser = GetXDoc(requestUrl, @"application/atom+xml", cookies);

            //Read properties
            XNamespace ns = "http://www.w3.org/2005/Atom";
            XNamespace d = "http://schemas.microsoft.com/ado/2007/08/dataservices";
            XNamespace m = "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata";

            accountId = docUser.Descendants(m + "properties").FirstOrDefault().Element(d + "Id").Value;

            return accountId;
        }

    }
}
