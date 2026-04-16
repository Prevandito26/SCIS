using IdentityModel.Client;
using Newtonsoft.Json;
using NPOI;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WindowService.Library.Model.POST;
using WindowServiceEUnifikasi.APIService;
using WindowServiceEUnifikasi.Model;
using WindowServiceEUnifikasi.Services;

namespace WindowServiceEUnifikasi
{
    class Program
    {
        static List<UnifikasiOrganization> ApiDaftarEUnifikasiOrganizationResult;
        static List<UnifikasiDetail> ApiUnifikasiDetailResult;
        static List<UploadFileModel> UploadFileModels;
        static List<UnifikasiBUPOT> UnifikasiBUPOTItems;
        static List<string> IDUnifikasi;
        static List<string> UploadedFileID;
        static string AuthorizeToken;
        static string connString = ConfigurationManager.AppSettings["connectionString"];
        static string PageSize;
        static string sptYear;
        static string sptMonth;
        static int RetryAttempt = 0;
        static bool IsGetSuccess = true;
        static bool IsSessionExpired = false;

        static void Main(string[] args)
        {
            PageSize = ConfigurationManager.AppSettings["PageSize"];

            Init().GetAwaiter().GetResult();
        }
        static async Task Init()
        {
            IDUnifikasi = new List<string>();

            UploadedFileID = new List<string>();
            await GetAuthorizeToken();
            await GetDaftarSpt();
        }

        static async Task GetAuthorizeToken()
        {
            ApiDaftarEUnifikasiOrganizationResult = new List<UnifikasiOrganization>();
            UploadFileModels = new List<UploadFileModel>();
            UnifikasiBUPOTItems = new List<UnifikasiBUPOT>();
            ApiUnifikasiDetailResult = new List<UnifikasiDetail>();
            // Posting.  
            using (var client = new HttpClient())
            {
                // Setting Base address.  
                client.BaseAddress = new Uri(ConfigurationManager.AppSettings["BASE_URL"]);
                var request = new HttpRequestMessage(HttpMethod.Post, APIConfig.EndpointLogin);

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "YWJiZWI4OWEtMmMwMC00YzE3LWIyNzYtMDA4ODAwZWQyYmU3OjQzZDQyYWMxLTk3NWEtNGE4OC1iM2Q0LTE3NWYwMWQ5YTYzMw==");

                var formData = new List<KeyValuePair<string, string>>();
                formData.Add(new KeyValuePair<string, string>("grant_type", "password"));
                formData.Add(new KeyValuePair<string, string>("username", ConfigurationManager.AppSettings["username"]));
                formData.Add(new KeyValuePair<string, string>("password", ConfigurationManager.AppSettings["password"]));

                request.Content = new FormUrlEncodedContent(formData);
                var response = await client.SendAsync(request);

                Console.WriteLine("Getting Token Access...");
                // Verification  
                if (response.IsSuccessStatusCode)
                {
                    var resData = await ProtocolResponse.FromHttpResponseAsync<RequestResponse<LoginResult>>(response).ConfigureAwait(false);

                    SqlConnection MyConn = new SqlConnection(connString);
                    try
                    {
                        MyConn.Open();
                        var insertQuery = "INSERT INTO dbo.BupotLogin(access_token,token_type,refresh_token,expires_in,scope,apps) " +
                            "VALUES(" +
                        ConvertToParam(resData.Model.access_token) + "," +
                        ConvertToParam(resData.Model.token_type) + "," +
                        ConvertToParam(resData.Model.refresh_token) + "," +
                        ConvertToParam(resData.Model.expires_in) + "," +
                        ConvertToParam(resData.Model.scope) + "," +
                        ConvertToParam(resData.Model.apps) +
                        ")";

                        SqlCommand cmd = new SqlCommand(insertQuery, MyConn);
                        cmd.CommandTimeout = 2000;
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("Access Granted");
                        CreateLog("Login", "", "Success");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Access to DB failed");
                        CreateLog("Login", ex.Message, "Failed");
                        await LogoutApi();
                    }
                    MyConn.Close();
                    AuthorizeToken = resData.Model.access_token;
                    RetryAttempt = 5; //First login success
                    IsSessionExpired = false;
                }
                else
                {
                    var resData = await ProtocolResponse.FromHttpResponseAsync<RequestResponse<ErrorResultModel>>(response).ConfigureAwait(false);

                    if (RetryAttempt < 5)
                    {
                        Console.WriteLine("Access Failed");
                        Console.WriteLine("Retry to connect in 5 minutes...");
                        await Task.Delay(Convert.ToInt32(300000));
                        RetryAttempt++;
                        await GetAuthorizeToken();
                    }
                    else
                    {
                        await ErrorLog("Login", response);
                    }
                }
            }
        }

        static async Task GetDaftarSpt()
        {
            using (var client = new HttpClient())
            {
                // Setting Authorization.  
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthorizeToken);

                // Setting Base address.  
                client.BaseAddress = new Uri(APIConfig.BASE_URL);
                // Initialization.  
                HttpResponseMessage response = new HttpResponseMessage();

                response = await client.GetAsync($"{APIConfig.EndpointDaftarSpt}?size={PageSize}").ConfigureAwait(false);
                Console.WriteLine("Fetching the data from API...");

                // Verification  
                if (response.IsSuccessStatusCode)
                {
                    CreateLog("Api Daftar SPT E-Unifikasi", "", "Success");
                    try
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<List<UnifikasiOrganization>>(content);
                        result = result.Where(o => o.month == 12).ToList();
                        //result = result.Where(o => o.npwp == "020258737091000").ToList();
                        //result = result.Where(o => o.id == "943be054-f813-4c84-b92f-1f8f79dc8587").ToList();
                        Console.WriteLine("Find Data " + result.Count + " Organizations");

                        ApiDaftarEUnifikasiOrganizationResult = result.Select(o => new UnifikasiOrganization
                        {
                            id = o.id,
                            month = o.month,
                            year = o.year,
                            status = o.status,
                            npwp = o.npwp,
                            name = o.name,
                            address = o.address,
                            postalcode = o.postalcode,
                            phone = o.phone,
                            email = o.email,

                        }).ToList();
                        CRUDOrganization();

                        SqlConnection MyConn1 = new SqlConnection(connString);
                        int monthlyspt = 0;

                        MyConn1.Open();
                        List<UnifikasiOrganization> newData1 = new List<UnifikasiOrganization>();
                        var sqlQuery4 = " select top 1 month from UnifikasiOrganizations order by month desc ";
                        using (SqlCommand commandOrganization = new SqlCommand(sqlQuery4, MyConn1))
                        {
                            using (SqlDataReader reader = commandOrganization.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    monthlyspt = (int)reader["month"];
                                }
                            }
                        }
                        MyConn1.Close();

                        SqlConnection MyConn = new SqlConnection(connString);
                        MyConn.Open();
                        List<UnifikasiOrganization> newData = new List<UnifikasiOrganization>();
                        int HoursGetDataJakarta = Int32.Parse(ConfigurationManager.AppSettings["HoursGetDataJakarta"]);
                        int HoursGetDataBalikPapan = Int32.Parse(ConfigurationManager.AppSettings["HoursGetDataBalikPapan"]);
                        int HoursGetDataBranchOther = Int32.Parse(ConfigurationManager.AppSettings["HoursGetDataBranchOther"]);
                        string NPWPJakarta = ConfigurationManager.AppSettings["NPWPJakarta"];
                        string NPWPBalikPapan = ConfigurationManager.AppSettings["NPWPBalikPapan"];

                        int thishours = 0;
                        string npwp = "";
                        thishours = DateTime.Now.Hour;
                        var sqlQuery5 = "";
                        if (thishours == HoursGetDataJakarta)
                        {
                            //Jakarta
                            sqlQuery5 = "select top 1 * from UnifikasiOrganizations WHERE month = " + monthlyspt + " AND  npwp = '" + NPWPJakarta + "' ";

                        }
                        else if (thishours == HoursGetDataBalikPapan)
                        {
                            //Balikpapan
                            sqlQuery5 = "select top 1 * from UnifikasiOrganizations WHERE month = " + monthlyspt + " AND  npwp = '" + NPWPBalikPapan + "' ";

                        }
                        else if (thishours == HoursGetDataBranchOther)
                        {
                            sqlQuery5 = "select * from UnifikasiOrganizations WHERE month = " + monthlyspt + " AND npwp not in ('020258737091000','020258737725003')";
                        }

                        //sqlQuery5 = "select * from UnifikasiOrganizations WHERE month = 12  AND npwp in ('020258737091000') ";

                        using (SqlCommand commandOrganization = new SqlCommand(sqlQuery5, MyConn))
                        {
                            using (SqlDataReader reader = commandOrganization.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    UnifikasiOrganization newDataOrganization = new UnifikasiOrganization();
                                    newDataOrganization.id = (string)reader["id"];
                                    newDataOrganization.npwp = (string)reader["npwp"];
                                    newDataOrganization.name = (string)reader["Name"];
                                    newData.Add(newDataOrganization);
                                }
                            }
                        }
                        MyConn.Close();

                        if (newData.Count > 0)
                        {
                            foreach (var res in newData.ToList())
                            {
                                IDUnifikasi = new List<string>();
                                await GetUnifikasiData(res.npwp, res.name);
                                await CRUD();
                                await GetReportPisah();
                                UpdateStatusDownload(res.id);
                                var pathUnifikasi = "SERVER.MAPPATH\\Upload\\POST\\Unifikasi\\";

                                string[] files = Directory.GetFiles(pathUnifikasi);
                                foreach (string file in files)
                                {
                                    File.Delete(file);
                                    Console.WriteLine($"{file} is deleted from Folder " + pathUnifikasi + "");
                                }

                                await LogoutApi();
                                await GetAuthorizeToken();
                            }
                        }


                    }
                    catch (Exception ex)
                    {

                        CreateLog("Api Daftar SPT E-Unifikasi", ex.Message, "Failed");
                    }
                }
            }
        }
        static void UpdateStatusDownload(string id)
        {
            SqlConnection MyConn = new SqlConnection(connString);
            SqlConnection MyConn2 = new SqlConnection(connString);
            var UpdateQuery = "";
            try
            {
                MyConn.Open();
                MyConn2.Open();
                // Organization Unifikasi
                Console.WriteLine("Update Data IsDownloadJob UnifikasiOrganizations");


                var sqlQuery5 = "SELECT * FROM dbo.UnifikasiOrganizations WHERE id ='" + id + "'";
                using (SqlCommand commandOrganization = new SqlCommand(sqlQuery5, MyConn))
                {
                    using (SqlDataReader reader = commandOrganization.ExecuteReader())
                    {
                        if (reader.Read())
                        {

                            UpdateQuery = " UPDATE UnifikasiOrganizations SET IsDownloadJob = 1 WHERE id ='" + id + "' ";
                            SqlCommand cmdOrganization = new SqlCommand(UpdateQuery, MyConn2);
                            cmdOrganization.CommandTimeout = 2000;
                            cmdOrganization.ExecuteNonQuery();

                        }

                    }
                }

            }
            catch (Exception ex)
            {

            }
            MyConn.Close();
            MyConn2.Close();
        }

        static List<UnifikasiDetailNew> ValidateResult(List<UnifikasiDetailNew> result)
        {
            SqlConnection MyConn = new SqlConnection(connString);
            SqlConnection MyConn2 = new SqlConnection(connString);
            List<UnifikasiDetailNew> newResult = new List<UnifikasiDetailNew>();
            try
            {
                MyConn.Open();
                MyConn2.Open();
                // Organization Unifikasi
                Console.WriteLine("Insert Data UnifikasiOrganizations");

                foreach (var itemUnifikasiDetail in result)
                {
                    var sqlQuery5 = "SELECT * FROM dbo.UnifikasiDetail WHERE id ='" + itemUnifikasiDetail.id + "'";
                    using (SqlCommand commandOrganization = new SqlCommand(sqlQuery5, MyConn))
                    {
                        using (SqlDataReader reader = commandOrganization.ExecuteReader())
                        {
                            if (reader.Read() == false)
                            {
                                newResult.Add(itemUnifikasiDetail);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            MyConn.Close();
            MyConn2.Close();
            return newResult;
        }
        static void CRUDOrganization()
        {
            SqlConnection MyConn = new SqlConnection(connString);
            SqlConnection MyConn2 = new SqlConnection(connString);
            var InsertQuery = "";           
            try
            {
                MyConn.Open();
                MyConn2.Open();
                // Organization Unifikasi
                Console.WriteLine("Insert Data UnifikasiOrganizations");

                foreach (var itemOrganzation in ApiDaftarEUnifikasiOrganizationResult)
                {
                    var sqlQuery5 = "SELECT * FROM dbo.UnifikasiOrganizations WHERE id ='" + itemOrganzation.id + "'";
                    using (SqlCommand commandOrganization = new SqlCommand(sqlQuery5, MyConn))
                    {
                        using (SqlDataReader reader = commandOrganization.ExecuteReader())
                        {
                            if (reader.Read() == false)
                            {
                                if (itemOrganzation.status == "FINISH")
                                {
                                    InsertQuery = "INSERT INTO dbo.UnifikasiOrganizations(id,month,year,status,npwp,name,address,postalcode,phone,email,IsDownloadJob) " +
                                     "VALUES(" +
                                     ConvertToParam(itemOrganzation.id) + "," +
                                     ConvertToParam(itemOrganzation.month) + "," +
                                     ConvertToParam(itemOrganzation.year) + "," +
                                     ConvertToParam(itemOrganzation.status) + "," +
                                     ConvertToParam(itemOrganzation.npwp) + "," +
                                     ConvertToParam(itemOrganzation.name) + "," +
                                     ConvertToParam(itemOrganzation.address) + "," +
                                     ConvertToParam(itemOrganzation.postalcode) + "," +
                                     ConvertToParam(itemOrganzation.phone) + "," +
                                     ConvertToParam(itemOrganzation.email) + ",0" +
                                     ")";
                                    SqlCommand cmdOrganization = new SqlCommand(InsertQuery, MyConn2);
                                    cmdOrganization.CommandTimeout = 2000;
                                    cmdOrganization.ExecuteNonQuery();
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            MyConn.Close();
            MyConn2.Close();
        }
        static void GetDataExcelUnifikasi(string path,string typeBUPOT)
        {
            try
            {               
                HSSFWorkbook hssfwb;
                XSSFWorkbook xssfwb;
                ISheet sheet;
                string fileExt = Path.GetExtension(path).ToLower();
                Console.WriteLine("Get Data Excel");
                using (FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    if (POIXMLDocument.HasOOXMLHeader(new BufferedStream(file)))
                    {
                        xssfwb = new XSSFWorkbook(file);
                        sheet = xssfwb.GetSheetAt(0);
                    }
                    else
                    {
                        hssfwb = new HSSFWorkbook(file);
                        sheet = hssfwb.GetSheetAt(0);
                    }
                }                         

                int i = 1;
                while (sheet.GetRow(i) != null)
                {
                    if (sheet.GetRow(i).GetCell(0) != null)
                    {
                        try
                        {
                            var UnifikasiBUPOTItem = new UnifikasiBUPOT();
                            UnifikasiBUPOTItem.NPWP = sheet.GetRow(i).GetCell(1).ToString().Replace("'","");                       
                            UnifikasiBUPOTItem.MasaPajak = sheet.GetRow(i).GetCell(2).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.TahunPajak = sheet.GetRow(i).GetCell(3).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.Pembetulan = sheet.GetRow(i).GetCell(4).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.TanggalPemotongan = sheet.GetRow(i).GetCell(5).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.NPWPNIK = sheet.GetRow(i).GetCell(7).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.NPWPPenerimaPenghasilan = sheet.GetRow(i).GetCell(7).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.NamaPenerimaPenghasilan = sheet.GetRow(i).GetCell(10).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.AlamatPenerimaPenghasilan = sheet.GetRow(i).GetCell(13).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.NoBUPOT = sheet.GetRow(i).GetCell(20).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.StatusBUPOT = sheet.GetRow(i).GetCell(21).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.Message = sheet.GetRow(i).GetCell(22).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.JenisPenghasilan = sheet.GetRow(i).GetCell(23).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.KOP = sheet.GetRow(i).GetCell(24).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.PenghasilanBruto = sheet.GetRow(i).GetCell(25).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.PerkiraanPenghNeto = sheet.GetRow(i).GetCell(26).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.Fasilitas = sheet.GetRow(i).GetCell(28).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.NPWPPenandatangan = sheet.GetRow(i).GetCell(32).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.NIKPenandatangan = sheet.GetRow(i).GetCell(33).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.Referensi = sheet.GetRow(i).GetCell(34).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.Persetujuan = sheet.GetRow(i).GetCell(35).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.Jenisdokumen1 = sheet.GetRow(i).GetCell(36).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.Nomordokumen1 = sheet.GetRow(i).GetCell(37).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.Tgldokumen1 = sheet.GetRow(i).GetCell(38).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.Jenisdokumen2 = sheet.GetRow(i).GetCell(39).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.Nomordokumen2 = sheet.GetRow(i).GetCell(40).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.Tgldokumen2 = sheet.GetRow(i).GetCell(41).ToString().Replace("'", "");
                            UnifikasiBUPOTItem.typeBUPOT = typeBUPOT;
                           UnifikasiBUPOTItems.Add(UnifikasiBUPOTItem);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        i++;
                    }
                    else
                    {
                        break;
                    }
                }              
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException.InnerException.Message);
                Console.WriteLine(ex.Message);
            }
            File.Delete(path);
        }

        static async Task GetReportPisah()
        {
            var totalUploadOf = Int32.Parse(ConfigurationManager.AppSettings["TotalUploadOf"]);
            using (var client = new HttpClient())
            {
                var now = DateTime.Now;
                client.BaseAddress = new Uri(APIConfig.BASE_URL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthorizeToken);
                client.Timeout = TimeSpan.FromMinutes(120);
                Console.WriteLine("Getting files Unifikasi");
                for (int i = 0; i < IDUnifikasi.Count; i++)
                {
                    Console.WriteLine($"Getting files Unifikasi [{i + 1} of {IDUnifikasi.Count}]");
                    await GetReportFromApi(client, APIConfig.EndpointSptDn, IDUnifikasi[i]);                   
                    await UploadToPortal(UploadFileModels);                 
                }                
            }
        }
   
        static async Task UploadToPortal(List<UploadFileModel> models)
        {
            var now = DateTime.Now;
            var isSuccess = true;
       
            int i = 0;
            foreach (var model in models)
            {
                i++;
                Console.WriteLine($"Copy File [{i}] to Server - {model.FileName}");
                try
                {
                    using (var client = new HttpClient())
                    {
                        using (var content = new MultipartFormDataContent())
                        {
                            content.Add(new StreamContent(new MemoryStream(model.FileData)), model.FileName);
                      

                            var url = $"http://netapps.trakindo.co.id:8042/AutoSendFileToSharepointService.svc/sharepoint/uploadfile/0007/{model.FileName}/eBupotDocument/Unifikasi/0/dit.system.wssp";
                            var response = await client.PostAsync(url, content).ConfigureAwait(false);

                            if (response.IsSuccessStatusCode)
                            {
                                Console.WriteLine($"Copy File {model.FileName} Success");
                                var resData = await ProtocolResponse.FromHttpResponseAsync<RequestResponse<string>>(response).ConfigureAwait(false);

                                string path = $"http://netapps.trakindo.co.id:8042/AutoSendFileToSharepointService.svc/sharepoint/downloadfile/{model.FileName}/0007/eBupotDocument/Unifikasi/0/dit.system.wssp";
                                //Mapping Attachment to POST
                                MappingAttachment(model.ID, model.FileName, path, now);
                                UploadedFileID.Add(model.ID);
                            }
                            else
                            {
                                isSuccess = false;
                                CreateLog("Upload Files", $"Unexpected Error: {model.ID} - {model.FileName}", "Failed");
                                UpdateStatusAttachemnt(model.FileName);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    isSuccess = false;
                    CreateLog("Upload Files", model.FileName + ": " + ex.Message, "Failed");
                    UpdateStatusAttachemnt(model.FileName);
                }
            }
            if (isSuccess)
                CreateLog("Upload Files", models.Count + " file(s) uploaded", "Success");
        }
        
        static void UpdateStatusAttachemnt(string FileName)
        {
            SqlConnection MyConn = new SqlConnection(connString);
            MyConn.Open();
            using (SqlCommand sqlCommand = new SqlCommand($"SELECT COUNT(Code) FROM dbo.TrAttachment WHERE FileName={ConvertToParam(FileName)}", MyConn))
            {
                int isExist = (int)sqlCommand.ExecuteScalar();
                var query = "";
                if (isExist > 0)
                {                    
                    query = "UPDATE dbo.TrAttachment SET " +
                            "IsActive = 0 " +
                            " WHERE FileName=" + ConvertToParam(FileName);

                    SqlCommand cmd = new SqlCommand(query, MyConn);
                    cmd.CommandTimeout = 2000;
                    cmd.ExecuteNonQuery();
                }
            }
        }
        static void MappingAttachmentExcel(string id, string filename, string fullpath, DateTime datenow)
        {
            SqlConnection MyConn = new SqlConnection(connString);
            MyConn.Open();
            using (SqlCommand sqlCommand = new SqlCommand($"SELECT COUNT(Code) FROM dbo.TrAttachmentExcel WHERE Code={ConvertToParam(id)}", MyConn))
            {
                int isExist = (int)sqlCommand.ExecuteScalar();
                var query = "";
                if (isExist > 0)
                {
                    query = "UPDATE dbo.TrAttachmentExcel SET " +
                        "FileName=" + ConvertToParam(filename) +
                        ",FileNameOri=" + ConvertToParam(filename) +
                        ",Path=" + ConvertToParam(fullpath) +
                        ",IsActive=" + ConvertToParam(true) +
                        ",UploadedDate=" + ConvertToParam(datenow) +
                        ",UploadedBy=" + ConvertToParam("JOB") +
                        " WHERE Code=" + ConvertToParam(id);
                }
                else
                {
                    query = "INSERT INTO dbo.TrAttachmentExcel(Code,FileName,FileNameOri,CodeAttachment,Path,IsActive,UploadedDate,UploadedBy) " +
                    "VALUES(" +
                        ConvertToParam(id) + "," +
                        ConvertToParam(filename) + "," +
                        ConvertToParam(filename) + "," +
                        ConvertToParam("Unifikasi") + "," +
                        ConvertToParam(fullpath) + "," +
                        ConvertToParam(true) + "," +
                        ConvertToParam(datenow) + "," +
                        ConvertToParam("JOB") +
                    ")";
                }
                SqlCommand cmd = new SqlCommand(query, MyConn);
                cmd.CommandTimeout = 2000;
                cmd.ExecuteNonQuery();
            }
        }
        static void MappingAttachment(string id, string filename, string fullpath, DateTime datenow)
        {
            SqlConnection MyConn = new SqlConnection(connString);
            MyConn.Open();
            using (SqlCommand sqlCommand = new SqlCommand($"SELECT COUNT(Code) FROM dbo.TrAttachment WHERE Code={ConvertToParam(id)}", MyConn))
            {
                int isExist = (int)sqlCommand.ExecuteScalar();
                var query = "";
                if (isExist > 0)
                {
                    query = "UPDATE dbo.TrAttachment SET " +
                        "FileName=" + ConvertToParam(filename) +
                        ",FileNameOri=" + ConvertToParam(filename) +
                        ",Path=" + ConvertToParam(fullpath) +
                        ",IsActive=" + ConvertToParam(true) +
                        ",UploadedDate=" + ConvertToParam(datenow) +
                        ",UploadedBy=" + ConvertToParam("JOB") +
                        " WHERE Code=" + ConvertToParam(id);
                }
                else
                {
                    query = "INSERT INTO dbo.TrAttachment(Code,FileName,FileNameOri,CodeAttachment,Path,IsActive,UploadedDate,UploadedBy) " +
                    "VALUES(" +
                        ConvertToParam(id) + "," +
                        ConvertToParam(filename) + "," +
                        ConvertToParam(filename) + "," +
                        ConvertToParam("Unifikasi") + "," +
                        ConvertToParam(fullpath) + "," +
                        ConvertToParam(true) + "," +
                        ConvertToParam(datenow) + "," +
                        ConvertToParam("JOB") +
                    ")";
                }
                SqlCommand cmd = new SqlCommand(query, MyConn);
                cmd.CommandTimeout = 2000;
                cmd.ExecuteNonQuery();
            }
        }
        //public class WebClientWithTimeout : WebClient
        //{
        //    protected override WebRequest GetWebRequest(Uri address)
        //    {
        //        WebRequest wr = base.GetWebRequest(address);
        //        wr.Timeout = 5000; // timeout in milliseconds (ms)
        //        return wr;
        //    }
        //}
        static async Task GetReportFromApi(HttpClient client, string endpoint, string id)
        {
            UploadFileModels = new List<UploadFileModel>();
            var clients = new HttpClient();
            RequestResponse<string> newres = new RequestResponse<string>();
            var requestReport = await client.GetAsync($"{endpoint}/request/report/{id}").ConfigureAwait(false);
            var response = await client.GetAsync($"{endpoint}/report/{id}").ConfigureAwait(false);
            // Verification  
            if (response.IsSuccessStatusCode)
            {
               
                var Jsonstring = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<UnifikasiReport>(Jsonstring);
                using (WebClient myWebClient = new WebClient())
                {
                
                    string filename = "";
                    try
                    {
                      
                     
                        filename = result.data.fileName;
                        
                        Console.WriteLine("Download FileName : " + filename + " from url " + result.data.url);
                        WebRequest.DefaultWebProxy = null;
                      

                        byte[] fileData = new byte[102400];
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(result.data.url);
                        HttpWebResponse res = (HttpWebResponse)request.GetResponse();
                        var FileDataBUPOT = res.GetResponseStream();
                       
                        var pathUnifikasi = "SERVER.MAPPATH\\Upload\\POST\\Unifikasi\\";
                        if (!Directory.Exists(pathUnifikasi))
                            Directory.CreateDirectory(pathUnifikasi);
                        using (var fs = File.Create(pathUnifikasi + filename))
                        {
                            FileDataBUPOT.CopyTo(fs);                            
                        }

                        fileData = File.ReadAllBytes(pathUnifikasi + filename);
                        FileDataBUPOT.Close();

                        UploadFileModel fileModel = new UploadFileModel()
                        {
                            FileData = fileData,
                            FileName = filename,
                            ID = id
                        };
                        UploadFileModels.Add(fileModel);
                    }
                    catch (Exception ex)
                    {
                        IsGetSuccess = false;
                        Console.WriteLine("Failed Download FileName : " + filename );
                        Console.WriteLine("Re-download FileName : " + filename);
                      
                    }
                }
            }
            else
            {
                IsGetSuccess = false;
          
                await ErrorLog("Get Bupot Unifikasi", response);
                //if (IsSessionExpired)
                //    await LogoutApi();
                //    await GetAuthorizeToken();
                //    await GetDaftarSpt();
                //await GetReportFromApi(client, endpoint, id);
            }    
        }
        static async Task CRUD()
        {
            SqlConnection MyConn = new SqlConnection(connString);
            SqlConnection MyConn2 = new SqlConnection(connString);
            
            var InsertQuery = "";
            var UpdateQuery = "";
            try
            {
                MyConn.Open();
                MyConn2.Open();
                // Organization Unifikasi
                Console.WriteLine("Insert Data UnifikasiOrganizations");

                foreach (var itemOrganzation in ApiDaftarEUnifikasiOrganizationResult)
                {
                    var sqlQuery5 = "SELECT * FROM dbo.UnifikasiOrganizations WHERE id ='"+ itemOrganzation.id +"'";
                    using (SqlCommand commandOrganization = new SqlCommand(sqlQuery5, MyConn))
                    {
                        using (SqlDataReader reader = commandOrganization.ExecuteReader())
                        {
                            if (reader.Read() == false)
                            {
                                if (itemOrganzation.status == "FINISH")
                                {                                 
                                    InsertQuery = "INSERT INTO dbo.UnifikasiOrganizations(id,month,year,status,npwp,name,address,postalcode,phone,email) " +
                                     "VALUES(" +
                                     ConvertToParam(itemOrganzation.id) + "," +
                                     ConvertToParam(itemOrganzation.month) + "," +
                                     ConvertToParam(itemOrganzation.year) + "," +
                                     ConvertToParam(itemOrganzation.status) + "," +
                                     ConvertToParam(itemOrganzation.npwp) + "," +
                                     ConvertToParam(itemOrganzation.name) + "," +
                                     ConvertToParam(itemOrganzation.address) + "," +
                                     ConvertToParam(itemOrganzation.postalcode) + "," +
                                     ConvertToParam(itemOrganzation.phone) + "," +
                                     ConvertToParam(itemOrganzation.email) +
                                     ")";
                                    SqlCommand cmdOrganization = new SqlCommand(InsertQuery, MyConn2);
                                    cmdOrganization.CommandTimeout = 2000;
                                    cmdOrganization.ExecuteNonQuery();
                                }
                            }

                        }
                    }
                }


                Console.WriteLine("Insert Data Unifikasi Detail Data");
                // Pemotongan dalam Negeri
                foreach (var itemDn in ApiUnifikasiDetailResult)
                {
                    var sqlQuery1 = "SELECT * FROM dbo.UnifikasiDetail WHERE id ='" + itemDn.id + "'";
                    using (SqlCommand commandDnDetail = new SqlCommand(sqlQuery1, MyConn))
                    {
                        using (SqlDataReader reader = commandDnDetail.ExecuteReader())
                        {
                            if (reader.Read() ==false)
                            {
                              InsertQuery = "INSERT INTO dbo.UnifikasiDetail(id,no,revNo,sptNpwp,sptYear,sptMonth,sptRev,reference,[identity],name,address,subDistrict," +
                                    "district,city,province,postalCode,signerNpwp,signerName,status,message,createdBy,createdDate,Type) " +
                                     "VALUES(" +
                                     ConvertToParam(itemDn.id) + "," +
                                     ConvertToParam(itemDn.no) + "," +
                                     ConvertToParam(itemDn.revNo) + "," +
                                     ConvertToParam(itemDn.sptNpwp) + "," +
                                     ConvertToParam(itemDn.sptYear) + "," +
                                     ConvertToParam(itemDn.sptMonth) + "," +
                                     ConvertToParam(itemDn.sptRev) + "," +
                                     ConvertToParam(itemDn.reference) + "," +
                                     ConvertToParam(itemDn.identity) + "," +
                                     ConvertToParam(itemDn.name) + "," +
                                     ConvertToParam(itemDn.address) + "," +
                                     ConvertToParam(itemDn.subDistrict) + "," +
                                     ConvertToParam(itemDn.district) + "," +
                                     ConvertToParam(itemDn.city) + "," +
                                     ConvertToParam(itemDn.province) + "," +
                                     ConvertToParam(itemDn.postalCode) + "," +
                                     ConvertToParam(itemDn.signerNpwp) + "," +
                                     ConvertToParam(itemDn.signerName) + "," +
                                     ConvertToParam(itemDn.status) + "," +
                                     ConvertToParam(itemDn.message) + "," +
                                     ConvertToParam(itemDn.createdBy) + "," +
                                     ConvertToParam(itemDn.createdDate) + ",'Dalam Negeri')";

                                SqlCommand cmdDetail = new SqlCommand(InsertQuery, MyConn2);
                                cmdDetail.CommandTimeout = 2000;
                                cmdDetail.ExecuteNonQuery();
                                IDUnifikasi.Add(itemDn.id);
                            }
                            else
                            {
                                UpdateQuery = "UPDATE dbo.UnifikasiDetail SET status =" + ConvertToParam(itemDn.status) + " WHERE id = " +
                                     ConvertToParam(itemDn.id) + "";
                                SqlCommand cmdDetail = new SqlCommand(UpdateQuery, MyConn2);
                                cmdDetail.CommandTimeout = 2000;
                                cmdDetail.ExecuteNonQuery();
                            }
                        }
                    }
                }

                Console.WriteLine("Insert Data Unifikasi BUPOT Data");
              
                foreach (var itemUnifikasiBUPOT in UnifikasiBUPOTItems)
                {
                    var sqlQuery1 = "SELECT * FROM dbo.UnifikasiBUPOT WHERE Nomordokumen1 ='" + itemUnifikasiBUPOT.Nomordokumen1 + "' AND Referensi ='"+ itemUnifikasiBUPOT.Referensi + "' AND Pembetulan = '" + itemUnifikasiBUPOT.Pembetulan + "' AND StatusBUPOT = 'FINISH' ";
                    using (SqlCommand commandDnDetail = new SqlCommand(sqlQuery1, MyConn))
                    {
                        using (SqlDataReader reader = commandDnDetail.ExecuteReader())
                        {
                            if (reader.Read() == false)
                            {
                               InsertQuery = "INSERT INTO dbo.UnifikasiBUPOT(NPWPProfil,MasaPajak,TahunPajak,Pembetulan,TanggalPemotongan,NPWPNIK,NPWPPenerimaPenghasilan,NamaPenerimaPenghasilan,AlamatPenerimaPenghasilan,NoBUPOT,StatusBUPOT," +
                                    "Message,JenisPenghasilan,KOP,PenghasilanBruto,PerkiraanPenghNeto,Fasilitas,NPWPPenandatangan,NIKPenandatangan,Referensi,Persetujuan,Jenisdokumen1," +
                                    "Nomordokumen1,Tgldokumen1,Jenisdokumen2,Nomordokumen2,Tgldokumen2,TypeBUPOT) " +
                                     "VALUES(" +
                                     ConvertToParam(itemUnifikasiBUPOT.NPWP) + "," +                                    
                                     ConvertToParam(itemUnifikasiBUPOT.MasaPajak) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.TahunPajak) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.Pembetulan) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.TanggalPemotongan) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.NPWPNIK) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.NPWPPenerimaPenghasilan) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.NamaPenerimaPenghasilan) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.AlamatPenerimaPenghasilan) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.NoBUPOT) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.StatusBUPOT) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.Message) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.JenisPenghasilan) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.KOP) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.PenghasilanBruto) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.PerkiraanPenghNeto) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.Fasilitas) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.NPWPPenandatangan) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.NIKPenandatangan) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.Referensi) + "," +                                     
                                     ConvertToParam(itemUnifikasiBUPOT.Persetujuan) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.Jenisdokumen1) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.Nomordokumen1) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.Tgldokumen1) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.Jenisdokumen2) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.Nomordokumen2) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.Tgldokumen2) + "," +
                                     ConvertToParam(itemUnifikasiBUPOT.typeBUPOT) + ")";
                                SqlCommand cmdDetail = new SqlCommand(InsertQuery, MyConn2);
                                cmdDetail.CommandTimeout = 2000;
                                cmdDetail.ExecuteNonQuery();                             
                            }
                        }
                    }
                }


                MyConn.Close();
                MyConn2.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Insert failed");
                CreateLog("Database Connection", ex.Message, "Failed");          
                MyConn.Close();
                MyConn2.Close();
            }          
        }

        static dynamic ConvertObject(object obj)
        {
            var objType = obj.GetType().Name;
            switch (objType)
            {
                case "String":
                    return (string)obj;
                case "Int32":
                    return (int)obj;
                case "Int64":
                    return (long)obj;
                case "DateTime":
                    return (DateTime)obj;
                case "Boolean":
                    return (bool)obj;
                default:
                    return null;
            }
        }


        static async Task GetUnifikasiData(string npwp, string organizationname)
        {
            #region filter
            ApiUnifikasiDetailResult = new List<UnifikasiDetail>();
            IDUnifikasi = new List<string>();
            var revBUPOT = Int32.Parse(ConfigurationManager.AppSettings["revBUPOT"]);
            //var monthminus = Int32.Parse(ConfigurationManager.AppSettings["monthminus"]);
            //Int64 sptMonth = DateTime.Now.Month - monthminus;
            //Int64 sptYear = DateTime.Now.Year;


            var terakhirUpdateDariBulan = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateDariBulan"]);
            var terakhirUpdateDariTahun = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateDariTahun"]);
            var terakhirUpdateDariTanggal = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateDariTanggal"]);
            var dariMasa = new DateTime(terakhirUpdateDariTahun, terakhirUpdateDariBulan, terakhirUpdateDariTanggal);
            var terakhirUpdateKeBulan = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateKeBulan"]);
            var terakhirUpdateKeTahun = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateKeTahun"]);
            var terakhirUpdateKeTanggal = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateKeTanggal"]);
            var keMasa = new DateTime(terakhirUpdateKeTahun, terakhirUpdateKeBulan, terakhirUpdateKeTanggal);


            var tes1 = DateTime.Now;
            var tes2 = tes1.Date;

            var isRange = ConfigurationManager.AppSettings["IsRange"];
            Int64 sptYear = 0;
            Int64 sptMonth = 0;

            //if (isRange == "true")
            //{
            //    sptYear = keMasa.Year;
            //    sptMonth = keMasa.Month;
            //}
            //else
            //{
            sptYear = DateTime.Now.Year;
            sptMonth = DateTime.Now.Month;
            //}
                
            var getFrom = -Int32.Parse(ConfigurationManager.AppSettings["xHariTerakhir"]);
            var terakhirUpdate = DateTime.Today.AddDays(getFrom);

            #endregion

            List<UploadFileModel> UploadExcelFileModels = new List<UploadFileModel>();
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Clear();
                // Setting Authorization.  
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthorizeToken);

                // Setting Base address.  
                client.BaseAddress = new Uri(APIConfig.BASE_URL);
                // Initialization.  
                HttpResponseMessage response = new HttpResponseMessage();
                HttpResponseMessage responseLn = new HttpResponseMessage();
                HttpResponseMessage responsexls = new HttpResponseMessage();
                HttpResponseMessage responsexlsLn = new HttpResponseMessage();
                Console.WriteLine("Get Data Organization Name " + organizationname);
                var PAtha = AppDomain.CurrentDomain.BaseDirectory;
                for (Int64 monthspt =1; monthspt <=4; monthspt++)
                {
                    for (int rev = 0; rev <= revBUPOT; rev++)
                    {
                        #region Getdata
                        // Pemotonngan Dalam Negeri
                        //await GetBUPOTDN(client,rev, npwp, sptMonth);get
                        response = await client.GetAsync($"{APIConfig.EndpointSptDn}/spt?size={PageSize}&sptNpwp={npwp}&sptYear=2024&sptMonth={monthspt}&sptRev={rev}").ConfigureAwait(false);
                        Console.WriteLine("Get Data SPT Dalam Negeri " + organizationname + " Bulan " + monthspt + " RevNo " + rev);
                        // Verification  
                        if (response.IsSuccessStatusCode)
                        {

                            var content = await response.Content.ReadAsStringAsync();
                            var result = JsonConvert.DeserializeObject<List<UnifikasiDetailNew>>(content);
                            result = result.Where(o => o.name.Contains("SERASI LOGISTICS INDONESIA")).ToList();
                            //result = result.Where(o => o.no.Contains("2000003488")).ToList();
                            //result = ValidateResult(result);

                            foreach (var res in result)
                            {
                                Console.WriteLine("Get Data Detail SPT Dalam Negeri " + organizationname + " Bulan "+ monthspt + " RevNo " + rev + "; VendorName " + res.name + " noBUPOT " + res.no + "");
                                if (res.status == "FINISH" || res.status == "COMPLETED")
                                {
                                    UnifikasiDetail detail = new UnifikasiDetail();
                                    detail.id = res.id;
                                    detail.no = res.no;
                                    detail.revNo = res.revNo;
                                    detail.sptNpwp = res.sptNpwp;
                                    detail.sptYear = res.sptYear;
                                    detail.sptMonth = res.sptMonth;
                                    detail.sptRev = res.sptRev;
                                    detail.reference = res.reference;
                                    detail.identity = res.identity;
                                    detail.name = res.name;
                                    detail.address = res.address;
                                    detail.subDistrict = res.subDistrict;
                                    detail.district = res.district;
                                    detail.city = res.city;
                                    detail.province = res.province;
                                    detail.postalCode = res.postalCode;
                                    detail.signerNpwp = res.signerNpwp;
                                    detail.signerName = res.signerName;
                                    detail.status = res.status;
                                    detail.message = res.message;
                                    detail.createdBy = res.createdBy;
                                    detail.createdDate = res.createdDate;
                                    IDUnifikasi.Add(res.id);
                                    ApiUnifikasiDetailResult.Add(detail);
                                }

                            }

                            decimal pagingCount = Convert.ToDecimal(result.Count / 200.00);
                            var counter = Math.Ceiling(pagingCount);

                            for (int i = 0; i < counter; i++)
                            {
                                var json = JsonConvert.SerializeObject(result.Skip(i * 200).Take(200).ToList());
                                HttpContent stringcontent = new StringContent(json, Encoding.UTF8, "application/json");
                                responsexls = await client.PostAsync($"{APIConfig.EndpointSptDnxls}", stringcontent).ConfigureAwait(false);
                                // Get Data Excel Pemotongan Dalam Negeri
                                var Jsonstring = await responsexls.Content.ReadAsStringAsync();
                                var resultexcel = JsonConvert.DeserializeObject<DataReportExcel>(Jsonstring);
                                if (resultexcel.url != null)
                                {
                                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(resultexcel.url);
                                    HttpWebResponse res = (HttpWebResponse)request.GetResponse();

                                    string filename = "";
                                    using (Stream rstream = res.GetResponseStream())
                                    {
                                        filename = res.Headers["Content-Disposition"] != null ?
                                        res.Headers["Content-Disposition"].Replace("attachment; filename=", "").Replace("\"", "") :
                                        res.Headers["Location"] != null ? Path.GetFileName(res.Headers["Location"]) :
                                        Path.GetFileName(resultexcel.url).Contains('?') || Path.GetFileName(resultexcel.url).Contains('=') ?
                                        Path.GetFileName(res.ResponseUri.ToString().Substring(0, res.ResponseUri.ToString().IndexOf("?"))) : "";
                                    }

                                    string pathFileDn = APIConfig.pathexcel + filename;
                                    using (WebClient myWebClient = new WebClient())
                                    {
                                        myWebClient.DownloadFile(resultexcel.url, pathFileDn);
                                    }
                                    GetDataExcelUnifikasi(pathFileDn, "Dalam Negeri");
                                }
                            }

                        }
                        else
                        {
                            IsGetSuccess = false;


                            if (IsSessionExpired)
                                await GetAuthorizeToken();
                        }
                        #endregion

                        #region getdata
                        // Pemotonngan Luar Negeri
                        responseLn = await client.GetAsync($"{APIConfig.EndpointSptLn}/spt?size={PageSize}&sptNpwp={npwp}&sptYear={sptYear}&sptMonth={monthspt}&sptRev={rev}").ConfigureAwait(false);
                        Console.WriteLine("Get Data SPT Luar Negeri " + organizationname + " Bulan " + monthspt + " RevNo " + rev);
                        if (responseLn.IsSuccessStatusCode)
                        {
                            var contentLn = await responseLn.Content.ReadAsStringAsync();
                            var resultLn = JsonConvert.DeserializeObject<List<UnifikasiDetailLn>>(contentLn);
                      /*/*      resultLn = resultLn.Where(o => o.name.Contains("IFORCE CONSULTING INDONESIA")).ToList()*/
                            //resultLn = ValidateResult(resultLn);
                            foreach (var res in resultLn)
                            {
                                Console.WriteLine("Get Data Detail SPT Luar Negeri " + organizationname + " Bulan " + monthspt + " RevNo " + rev + "; VendorName " + res.name + " noBUPOT " + res.no + "");
                                UnifikasiDetail detail = new UnifikasiDetail();
                                detail.id = res.id;
                                detail.no = res.no;
                                detail.revNo = res.revNo;
                                detail.sptNpwp = res.sptNpwp;
                                detail.sptYear = res.sptYear;
                                detail.sptMonth = res.sptMonth;
                                detail.sptRev = res.sptRev;
                                detail.reference = res.reference;
                                detail.identity = res.identity;
                                detail.name = res.name;
                                detail.address = res.address;
                                detail.subDistrict = "";
                                detail.district = "";
                                detail.city = "";
                                detail.province = "";
                                detail.postalCode = "";
                                detail.signerNpwp = res.signerNpwp;
                                detail.signerName = res.signerName;
                                detail.status = res.status;
                                detail.message = res.message;
                                detail.createdBy = res.createdBy;
                                detail.createdDate = res.createdDate;
                                IDUnifikasi.Add(res.id);
                                ApiUnifikasiDetailResult.Add(detail);
                            }

                            decimal pagingCountLn = Convert.ToDecimal(resultLn.Count / 200.00);
                            var counterLn = Math.Ceiling(pagingCountLn);
                            for (int i = 0; i < counterLn; i++)
                            {
                                // Get Data Excel Pemotongan Luar Negeri
                                var jsonLn = JsonConvert.SerializeObject(resultLn);
                                HttpContent stringcontentLn = new StringContent(jsonLn, Encoding.UTF8, "application/json");
                                responsexlsLn = await client.PostAsync($"{APIConfig.EndpointSptLnxls}", stringcontentLn).ConfigureAwait(false);

                                var JsonstringLn = await responsexlsLn.Content.ReadAsStringAsync();
                                var resultexcelLn = JsonConvert.DeserializeObject<DataReportExcel>(JsonstringLn);
                                if (resultexcelLn.url != null)
                                {
                                    HttpWebRequest requesLn = (HttpWebRequest)WebRequest.Create(resultexcelLn.url);
                                    HttpWebResponse resln = (HttpWebResponse)requesLn.GetResponse();
                                    string filenameln = "";
                                    using (Stream rstream = resln.GetResponseStream())
                                    {
                                        filenameln = resln.Headers["Content-Disposition"] != null ?
                                        resln.Headers["Content-Disposition"].Replace("attachment; filename=", "").Replace("\"", "") :
                                        resln.Headers["Location"] != null ? Path.GetFileName(resln.Headers["Location"]) :
                                        Path.GetFileName(resultexcelLn.url).Contains('?') || Path.GetFileName(resultexcelLn.url).Contains('=') ?
                                        Path.GetFileName(resln.ResponseUri.ToString().Substring(0, resln.ResponseUri.ToString().IndexOf("?"))) : "";
                                    }

                                    string pathFileln = APIConfig.pathexcel + filenameln;
                                    using (WebClient myWebClient = new WebClient())
                                    {
                                        myWebClient.DownloadFile(resultexcelLn.url, pathFileln);
                                    }
                                    GetDataExcelUnifikasi(pathFileln, "Luar Negeri");
                                }
                            }

                        }
                        else
                        {
                            IsGetSuccess = false;

                            if (IsSessionExpired)
                                await GetAuthorizeToken();
                        }
                        #endregion


                    }
                }
               
            }
        }
       
        static async Task<string> LogoutApi()
        {
            Console.WriteLine("Loging out...");
            using (var client = new HttpClient())
            {
                // Setting Base address.  
                client.BaseAddress = new Uri(ConfigurationManager.AppSettings["BASE_URL"]);
                var request = new HttpRequestMessage(HttpMethod.Delete, APIConfig.EndpointLogout);

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthorizeToken);

                var response = await client.DeleteAsync(APIConfig.EndpointLogout);

                if (response.IsSuccessStatusCode)
                {
                    CreateLog("Logout", "", "Success");
                    return "Success";
                }
            }

            return "Failed";
        }

        static void CreateLog(string activity, string description, string status)
        {
            var date = DateTime.Now.ToString("MM/dd/yyyy"); 

            SqlConnection MyConn = new SqlConnection(connString);
            MyConn.Open();
            using (SqlCommand sqlCommand = new SqlCommand())
            {
                string query = "INSERT INTO dbo.LogBupotApi (Activity,Description,Status,Date) " +
                "VALUES(" +
                    ConvertToParam(activity) + "," +
                    ConvertToParam(description) + "," +
                    ConvertToParam(status) + "," +
                    ConvertToParam(date) +
                ")";
                SqlCommand cmd = new SqlCommand(query, MyConn);
                cmd.CommandTimeout = 2000;
                cmd.ExecuteNonQuery();
            }
        }

        static async Task ErrorLog(string activity, HttpResponseMessage response, string id = "")
        {
            var errorMessage = "";
            var error = await ProtocolResponse.FromHttpResponseAsync<RequestResponse<ErrorResultModel>>(response).ConfigureAwait(false);
            var err = error.Model;
            if (err != null)
            {
                errorMessage = err.error_description ?? err.detail;
                if (err.error_description != null && err.error_description.Contains("login kembali"))
                    IsSessionExpired = true;
            }
            else
            {
                var html = await response.Content.ReadAsStringAsync();
                Match title = Regex.Match(html, "<title>(.*)</title>", RegexOptions.Singleline);
                Match body = Regex.Match(html, "<body>(.*)</body>", RegexOptions.Singleline);
                var title2 = title.Groups[1].Value;
                var body2 = body.Groups[1].Value;
                if (!string.IsNullOrEmpty(body2))
                    errorMessage = body2;
                else if (!string.IsNullOrEmpty(title2))
                    errorMessage = title2;
            }

            CreateLog(activity, errorMessage, "Failed");
           
        }

        static string ConvertToParam(object obj)
        {
            if (obj != null)
            {
                var objType = obj.GetType().Name;
                if (objType == "String")
                    return "'" + ((string)obj).Replace("'", "''") + "'";
                if (objType == "DateTime")
                    return "'" + (DateTime)obj + "'";
                if (objType == "Boolean")
                {
                    if ((bool)obj)
                        return "1";

                    return "0";
                }
                if (objType == "List`1")
                {
                    var data = "'";
                    foreach (var item in (IList)obj)
                    {
                        if (data == "'")
                            data += item.ToString();
                        else
                            data += "," + item.ToString();
                    }
                    data += "'";
                    return data;
                }
            }

            var obj1 = Convert.ToString(obj);
            if (string.IsNullOrEmpty(obj1))
                return "null";

            return obj1;
        }


    }
}
