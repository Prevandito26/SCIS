using IdentityModel.Client;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WindowServiceEbupot.ApiService;
using WindowServiceEbupot.Model;
using WindowsServiceEbupot.Model;
using WindowsServiceEbupot.Services;

namespace WindowServiceEbupot
{
    class Program
    {
        static List<BupotSpt23> ApiDaftarSptResult;
        static List<BupotSpt23Detail> ApiBupotDetailResult;
        static List<BupotSpt23Ref> ApiBupotRefResult;
        static List<BupotOrganizationDetail> ApiOrganizationResult;
        static List<UploadFileModel> UploadFileModels;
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
        static List<string> ID23;
        static List<string> ID26;

        static void Main(string[] args)
        {
            PageSize = ConfigurationManager.AppSettings["PageSize"];
            //sptYear = ConfigurationManager.AppSettings["sptYear"];
            //sptMonth = ConfigurationManager.AppSettings["sptMonth"];      
            Init().GetAwaiter().GetResult();
        }
        static async Task Init()
        {

            ID23 = new List<string>();
            ID26 = new List<string>();
            UploadedFileID = new List<string>();
            await GetAuthorizeToken();
            await GetDaftarSpt();
        }

        static async Task GetAuthorizeToken()
        {
            ApiDaftarSptResult = new List<BupotSpt23>();
            ApiBupotDetailResult = new List<BupotSpt23Detail>();
            ApiBupotRefResult = new List<BupotSpt23Ref>();
            ApiOrganizationResult = new List<BupotOrganizationDetail>();
            UploadFileModels = new List<UploadFileModel>();
            // Posting.  
            using (var client = new HttpClient())
            {
                // Setting Base address.  
                client.BaseAddress = new Uri(ConfigurationManager.AppSettings["BASE_URL"]);
                var request = new HttpRequestMessage(HttpMethod.Post, ApiConfig.EndpointLogin);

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
                client.BaseAddress = new Uri(ApiConfig.BASE_URL);
                // Initialization.  
                HttpResponseMessage response = new HttpResponseMessage();
                #region filter
                var filter = "";
                //var dariMasa = ConfigurationManager.AppSettings["DariMasa"];
                //var keMasa = ConfigurationManager.AppSettings["KeMasa"];
                //var dariTahun = ConfigurationManager.AppSettings["DariTahun"];
                //var keTahun = ConfigurationManager.AppSettings["KeTahun"];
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
                var getFrom = -Int32.Parse(ConfigurationManager.AppSettings["xHariTerakhir"]);
                var terakhirUpdate = DateTime.Today.AddDays(getFrom);
                #endregion

                response = await client.GetAsync($"{ApiConfig.EndpointDaftarSpt}?size={PageSize}").ConfigureAwait(false);

                Console.WriteLine("Fetching the data from API...");
                // Verification  
                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        Console.WriteLine("Api Daftar SPT E-BUPOT");
                        var content = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<List<DaftarSptModel>>(content);
                        if (isRange == "true")
                        {
                            CreateLog("Fetch Data From Date", dariMasa.ToString("dd-MM-yyyy") + " - " + keMasa.ToString("dd-MM-yyyy"), "Success");
                            result = result.Where(o => (Convert.ToDateTime(o.createdDate) >= dariMasa.Date && Convert.ToDateTime(o.createdDate) <= keMasa.Date)).ToList();
                        }
                        else
                        {
                            CreateLog("Fetch Data From Date", terakhirUpdate.ToString("dd-MM-yyyy") + " - " + DateTime.Today.ToString("dd-MM-yyyy"), "Success");
                            result = result.Where(o => (Convert.ToDateTime(o.createdDate) >= terakhirUpdate.Date)).ToList();
                        }
                        //result = result.Where(o => o.organization.id == "9207ff0a-8065-4140-b02e-775964e7de0c" || o.organization.id == "fc8966fb-7e20-4bed-ae71-da0a56fbc9af" || o.organization.id == "65356d73-8ea7-4a0c-b9bd-6ff36443b8ed").ToList();
                        //result = result.Where(o => o.organization.id == "31bc6ff2-35bb-4f52-991b-a8bda38eba94").ToList();
                        Console.WriteLine("GET API BUPOT23");
                        ApiDaftarSptResult = result.Select(o => new BupotSpt23
                        {
                            BupotSpt23ID = o.id,
                            masa = o.masa,
                            tahun = o.tahun,
                            pembetulan = o.pembetulan,
                            sebelumnya = o.sebelumnya,
                            organizationID = o.organization.id,
                            status = o.status,
                            message = o.message,
                            createdBy = o.createdBy,
                            createdDate = o.createdDate,
                            lastModifiedBy = o.lastModifiedBy,
                            lastModifiedDate = o.lastModifiedDate,
                            currentState = o.currentState,
                            flowStateAccess = o.flowStateAccess,
                            flowState = o.flowState,
                        }).ToList();
                        Console.WriteLine("GET API OrganizationDetail");
                        foreach (var res in result.ToList())
                        {
                            BupotOrganizationDetail org = new BupotOrganizationDetail();
                            org.organizationID = res.organization.id;
                            org.npwp = res.organization.npwp;
                            org.nama = res.organization.nama;
                            org.alamat = res.organization.alamat;
                            org.kota = res.organization.kota;
                            org.kodePos = res.organization.kodePos;
                            org.noTelp = res.organization.noTelp;
                            org.email = res.organization.email;
                            org.active = res.organization.active;
                            org.certExists = res.organization.certExists;
                            org.password = res.organization.password;
                            ApiOrganizationResult.Add(org);
                        }
                        foreach (var res in result.ToList())
                        {
                            await GetBupotDetail(res.id);
                            await CRUD();
                            await GetReportPisah();
                            await LogoutApi();                           
                        }
                    }
                    catch (Exception)
                    {

                        await ErrorLog("Api Daftar SPT", response);
                    }

                }
            }
        }
        static async Task GetBupotDetail(string sptID)
        {
            // HTTP GET.  
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthorizeToken);

                // Setting Base address.  
                client.BaseAddress = new Uri(ApiConfig.BASE_URL);

                // Initialization.  
                HttpResponseMessage response = new HttpResponseMessage();

                //Bupot 23
                response = await client.GetAsync($"{ApiConfig.EndpointBupotDetail}/{sptID}/espt23?size={PageSize}").ConfigureAwait(false);
                // Verification  
                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<List<BupotDetailModel>>(content);
                        var terakhirUpdateDariBulan = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateDariBulan"]);
                        var terakhirUpdateDariTahun = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateDariTahun"]);
                        var terakhirUpdateDariTanggal = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateDariTanggal"]);
                        var dariMasa = new DateTime(terakhirUpdateDariTahun, terakhirUpdateDariBulan, terakhirUpdateDariTanggal);
                        var terakhirUpdateKeBulan = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateKeBulan"]);
                        var terakhirUpdateKeTahun = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateKeTahun"]);
                        var terakhirUpdateKeTanggal = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateKeTanggal"]);
                        var keMasa = new DateTime(terakhirUpdateKeTahun, terakhirUpdateKeBulan, terakhirUpdateKeTanggal);

                        var isRange = ConfigurationManager.AppSettings["IsRange"];
                        var getFrom = -Int32.Parse(ConfigurationManager.AppSettings["xHariTerakhir"]);
                        var terakhirUpdate = DateTime.Today.AddDays(getFrom);
                        if (isRange == "true")
                        {
                            result = result.Where(o => (o.createdDate.Value.Date >= dariMasa.Date && o.createdDate.Value.Date <= keMasa.Date)).ToList();
                        }
                        else
                        {
                            result = result.Where(o => (!o.lastModifiedDate.HasValue && o.createdDate.Value.Date >= terakhirUpdate.Date) || (o.lastModifiedDate.HasValue && o.lastModifiedDate.Value.Date >= terakhirUpdate.Date)).ToList();
                        }
                        //result = result.Where(o => o.nama.Contains("HILL RESIDENCES")).ToList();
                        //result = result.Where(o => o.no == "3300007314").ToList();
                        Console.WriteLine("GET API BupotSpt23Detail AND BupotSpt23Ref");
                        foreach (var res in result)
                        {
                            BupotSpt23Detail detail = new BupotSpt23Detail();
                            detail.BupotSpt23DetailID = res.id;
                            detail.seq = res.seq;
                            detail.row = res.row;
                            detail.rev = res.rev;
                            detail.no = res.no;
                            detail.referensi = res.referensi;
                            detail.tgl = res.tgl;
                            detail.npwpPenandatangan = res.npwpPenandatangan;
                            detail.namaPenandatangan = res.namaPenandatangan;
                            detail.signAs = res.signAs;
                            detail.status = res.status;
                            detail.fasilitas = res.fasilitas;
                            detail.noSkb = res.noSkb;
                            detail.tglSkb = res.tglSkb;
                            detail.noDtp = res.noDtp;
                            detail.ntpn = res.ntpn;
                            detail.BupotSpt23ID = res.spt.id;
                            detail.kode = res.kode;
                            detail.tarif = res.tarif;
                            detail.bruto = res.bruto;
                            detail.pph = res.pph;
                            detail.npwp = res.npwp;
                            detail.nik = res.nik;
                            detail.identity = res.identity;
                            detail.nama = res.nama;
                            detail.alamat = res.alamat;
                            detail.kelurahan = res.kelurahan;
                            detail.kecamatan = res.kecamatan;
                            detail.kabupaten = res.kabupaten;
                            detail.provinsi = res.provinsi;
                            detail.kodePos = res.kodePos;
                            detail.email = res.email;
                            detail.noTelp = res.noTelp;
                            detail.message = res.message;
                            detail.refLogFileId = res.refLogFileId;
                            detail.refXmlId = res.refXmlId;
                            detail.refIdBefore = res.refIdBefore;
                            detail.idBupotDjp = res.idBupotDjp;
                            detail.report = res.report;
                            detail.userId = res.userId;
                            detail.type = "Bupot 23";
                            detail.createdBy = res.createdBy;
                            detail.createdDate = res.createdDate;
                            detail.lastModifiedBy = res.lastModifiedBy;
                            detail.lastModifiedDate = res.lastModifiedDate;
                            ID23.Add(res.id);
                            ApiBupotDetailResult.Add(detail);

                            foreach (var item in res.refs)
                            {
                                BupotSpt23Ref bupotRef = new BupotSpt23Ref();
                                bupotRef.refsID = item.id;
                                bupotRef.BupotSpt23DetailID = res.id;
                                bupotRef.jenis = item.jenis;
                                bupotRef.noDok = item.noDok.Replace("'","");
                                bupotRef.tgl = item.tgl;
                                bupotRef.bp23 = item.bp23;
                                bupotRef.bp26 = item.bp26;
                                bupotRef.createdBy = item.createdBy;
                                bupotRef.createdDate = item.createdDate;
                                bupotRef.lastModifiedBy = item.lastModifiedBy;
                                bupotRef.lastModifiedDate = item.lastModifiedDate;
                                ApiBupotRefResult.Add(bupotRef);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        CreateLog("Api Bupot 23", ex.Message, "Failed");

                    }
                }
                else
                {

                }

                //Bupot 26
                response = await client.GetAsync($"{ApiConfig.EndpointBupotDetail26}/{sptID}/espt23?size={PageSize}").ConfigureAwait(false);

                // Verification  
                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<List<BupotDetailModel>>(content);
                        var terakhirUpdateDariBulan = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateDariBulan"]);
                        var terakhirUpdateDariTahun = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateDariTahun"]);
                        var terakhirUpdateDariTanggal = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateDariTanggal"]);
                        var dariMasa = new DateTime(terakhirUpdateDariTahun, terakhirUpdateDariBulan, terakhirUpdateDariTanggal);
                        var terakhirUpdateKeBulan = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateKeBulan"]);
                        var terakhirUpdateKeTahun = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateKeTahun"]);
                        var terakhirUpdateKeTanggal = Int32.Parse(ConfigurationManager.AppSettings["TerakhirUpdateKeTanggal"]);
                        var keMasa = new DateTime(terakhirUpdateKeTahun, terakhirUpdateKeBulan, terakhirUpdateKeTanggal);

                        var isRange = ConfigurationManager.AppSettings["IsRange"];
                        var getFrom = -Int32.Parse(ConfigurationManager.AppSettings["xHariTerakhir"]);
                        var terakhirUpdate = DateTime.Today.AddDays(getFrom);
                        if (isRange == "true")
                        {
                            result = result.Where(o => (!o.lastModifiedDate.HasValue && o.createdDate.Value.Date >= dariMasa.Date && o.createdDate.Value.Date <= keMasa.Date) || (o.lastModifiedDate.HasValue && o.lastModifiedDate.Value.Date >= dariMasa.Date && o.lastModifiedDate.Value.Date <= keMasa.Date)).ToList();
                        }
                        else
                        {
                            result = result.Where(o => (!o.lastModifiedDate.HasValue && o.createdDate.Value.Date >= terakhirUpdate.Date) || (o.lastModifiedDate.HasValue && o.lastModifiedDate.Value.Date >= terakhirUpdate.Date)).ToList();
                        }


                        foreach (var res in result)
                        {
                            BupotSpt23Detail detail = new BupotSpt23Detail();
                            detail.BupotSpt23DetailID = res.id;
                            detail.seq = res.seq;
                            detail.row = res.row;
                            detail.rev = res.rev;
                            detail.no = res.no;
                            detail.referensi = res.referensi;
                            detail.tgl = res.tgl;
                            detail.npwpPenandatangan = res.npwpPenandatangan;
                            detail.namaPenandatangan = res.namaPenandatangan;
                            detail.signAs = res.signAs;
                            detail.status = res.status;
                            detail.fasilitas = res.fasilitas;
                            detail.noSkb = res.noSkb;
                            detail.tglSkb = res.tglSkb;
                            detail.tarifSkd = res.tarifSkd;
                            detail.noSkd = res.noSkd;
                            detail.noDtp = res.noDtp;
                            detail.ntpn = res.ntpn;
                            detail.tin = res.tin;
                            detail.BupotSpt23ID = res.spt.id;
                            detail.kode = res.kode;
                            detail.netto = res.netto;
                            detail.tarif = res.tarif;
                            detail.bruto = res.bruto;
                            detail.pph = res.pph;
                            detail.npwp = res.npwp;
                            detail.nik = res.nik;
                            detail.identity = res.identity;
                            detail.nama = res.nama;
                            detail.alamat = res.alamat;
                            detail.kelurahan = res.kelurahan;
                            detail.kecamatan = res.kecamatan;
                            detail.kabupaten = res.kabupaten;
                            detail.provinsi = res.provinsi;
                            detail.kodePos = res.kodePos;
                            detail.email = res.email;
                            detail.noTelp = res.noTelp;
                            detail.dob = res.dob;
                            detail.negara = res.negara;
                            detail.noPassport = res.noPassport;
                            detail.noKitas = res.noKitas;
                            detail.message = res.message;
                            detail.refLogFileId = res.refLogFileId;
                            detail.refXmlId = res.refXmlId;
                            detail.refIdBefore = res.refIdBefore;
                            detail.idBupotDjp = res.idBupotDjp;
                            detail.report = res.report;
                            detail.userId = res.userId;
                            detail.type = "Bupot 26";
                            detail.createdBy = res.createdBy;
                            detail.createdDate = res.createdDate;
                            detail.lastModifiedBy = res.lastModifiedBy;
                            detail.lastModifiedDate = res.lastModifiedDate;
                            ID26.Add(res.id);
                            ApiBupotDetailResult.Add(detail);

                            foreach (var item in res.refs)
                            {
                                BupotSpt23Ref bupotRef = new BupotSpt23Ref();
                                bupotRef.refsID = item.id;
                                bupotRef.BupotSpt23DetailID = res.id;
                                bupotRef.jenis = item.jenis;
                                bupotRef.noDok = item.noDok.Replace("'","");
                                bupotRef.tgl = item.tgl;
                                bupotRef.bp23 = item.bp23;
                                bupotRef.bp26 = item.bp26;
                                bupotRef.createdBy = item.createdBy;
                                bupotRef.createdDate = item.createdDate;
                                bupotRef.lastModifiedBy = item.lastModifiedBy;
                                bupotRef.lastModifiedDate = item.lastModifiedDate;
                                ApiBupotRefResult.Add(bupotRef);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        IsGetSuccess = false;
                        CreateLog("Api Bupot 26", ex.Message, "Failed");
                        await LogoutApi();
                    }
                }
                else
                {
                }
            }
        }
        static async Task GetReportPisah()
        {
            var totalUploadOf = Int32.Parse(ConfigurationManager.AppSettings["TotalUploadOf"]);
            using (var client = new HttpClient())
            {
                var now = DateTime.Now;
                client.BaseAddress = new Uri(ApiConfig.BASE_URL);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthorizeToken);
                client.Timeout = TimeSpan.FromMinutes(120);
                Console.WriteLine("Getting files BUPOT");
                for (int i = 0; i < ID23.Count; i++)
                {
                    Console.WriteLine($"Getting files BUPOT 23 [{i + 1} of {ID23.Count}]");

                    await GetReportFromApi(client, ApiConfig.EndpointBupotDetail, ID23[i]);
                    await UploadToPortal(UploadFileModels);
                }

                for (int i = 0; i < ID26.Count; i++)
                {
                    Console.WriteLine($"Getting files BUPOT 26 [{i + 1} of {ID26.Count}]");
                    await GetReportFromApi(client, ApiConfig.EndpointBupotDetail26, ID26[i]);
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

                            var url = $"http://netapps.trakindo.co.id:8042/AutoSendFileToSharepointService.svc/sharepoint/uploadfile/0007/{model.FileName}/eBupotDocument/TestFolder/0/dit.system.wssp";
                            var response = await client.PostAsync(url, content).ConfigureAwait(false);

                            if (response.IsSuccessStatusCode)
                            {
                                Console.WriteLine($"Copy File {model.FileName} Success");
                                var resData = await ProtocolResponse.FromHttpResponseAsync<RequestResponse<string>>(response).ConfigureAwait(false);

                                string path = $"http://netapps.trakindo.co.id:8042/AutoSendFileToSharepointService.svc/sharepoint/downloadfile/{model.FileName}/0007/eBupotDocument/TestFolder/0/dit.system.wssp";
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
                        ConvertToParam("Ebupot") + "," +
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
            var response = await client.GetAsync($"{endpoint}/{id}/report").ConfigureAwait(false);
            // Verification  
            if (response.IsSuccessStatusCode)
            {
                var resData = await ProtocolResponse.FromHttpResponseAsync<RequestResponse<string>>(response).ConfigureAwait(false);

                if (string.IsNullOrEmpty(resData.Model))
                {
                    IsGetSuccess = false;
                    //FilesNotExist.Add(id);
                    if (endpoint.Contains("23"))
                        CreateLog("Get Bupot 23 Document", id + ": File not found", "Failed");
                    else
                        CreateLog("Get Bupot 26 Document", id + ": File not found", "Failed");
                }
                else
                {
                    using (WebClient myWebClient = new WebClient())
                    {
                        try
                        {
                            string filename = "";
                            byte[] fileData = myWebClient.DownloadData(resData.Model);
                            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(resData.Model);
                            HttpWebResponse res = (HttpWebResponse)request.GetResponse();
                            using (Stream rstream = res.GetResponseStream())
                            {
                                filename = res.Headers["Content-Disposition"] != null ?
                                    res.Headers["Content-Disposition"].Replace("attachment; filename=", "").Replace("\"", "") :
                                    res.Headers["Location"] != null ? Path.GetFileName(res.Headers["Location"]) :
                                    Path.GetFileName(resData.Model).Contains('?') || Path.GetFileName(resData.Model).Contains('=') ?
                                    Path.GetFileName(res.ResponseUri.ToString().Substring(0, res.ResponseUri.ToString().IndexOf("?"))) : "";
                            }
                            res.Close();
                            UploadFileModel fileModel = new UploadFileModel()
                            {
                                FileData = fileData,
                                FileName = filename,
                                ID = id
                            };
                            UploadFileModels.Add(fileModel);
                            //await UploadToPortal(fileData, filename, id, now);
                        }
                        catch (Exception ex)
                        {
                            //IsGetSuccess = false;
                            //if (endpoint.Contains("23"))
                            //{
                            //    CreateLog("Get Bupot 23 Document", id + ": " + ex.Message, "Failed");
                            //    CreateLog("Get Bupot 23 Document", ex.ToString(), "Failed");
                            //}
                            //else
                            //{
                            //    CreateLog("Get Bupot 26 Document", id + ": " + ex.Message, "Failed");
                            //    CreateLog("Get Bupot 26 Document", ex.ToString(), "Failed");
                            //}
                        }
                    }
                }
            }
            else
            {
                //IsGetSuccess = false;
                //if (endpoint.Contains("23"))
                //    await ErrorLog("Get Bupot 23 Document", response);
                //else
                //    await ErrorLog("Get Bupot 26 Document", response);

                //if (IsSessionExpired)
                //    await GetAuthorizeToken();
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
                // BupotOrganizationDetail
                Console.WriteLine("Insert Data BupotOrganizationDetail");
                foreach (var itemOrganzation in ApiOrganizationResult)
                {
                    var sqlQuery5 = "SELECT * FROM dbo.BupotOrganizationDetail WHERE organizationID ='" + itemOrganzation.organizationID + "'";

                    using (SqlCommand commandOrganization = new SqlCommand(sqlQuery5, MyConn))
                    {
                        using (SqlDataReader reader = commandOrganization.ExecuteReader())
                        {
                            if (reader.Read() == false)
                            {
                                Console.WriteLine("Insert Data BupotOrganizationDetail " + itemOrganzation.nama);
                                InsertQuery = "INSERT INTO dbo.BupotOrganizationDetail(organizationID,npwp,nama,alamat,kota,kodePos,noTelp,email,active,certExists,password) " +
                                 "VALUES(" +
                                 ConvertToParam(itemOrganzation.organizationID) + "," +
                                 ConvertToParam(itemOrganzation.npwp) + "," +
                                 ConvertToParam(itemOrganzation.nama) + "," +
                                 ConvertToParam(itemOrganzation.alamat) + "," +
                                 ConvertToParam(itemOrganzation.kota) + "," +
                                 ConvertToParam(itemOrganzation.kodePos) + "," +
                                 ConvertToParam(itemOrganzation.noTelp) + "," +
                                 ConvertToParam(itemOrganzation.email) + "," +
                                 ConvertToParam(itemOrganzation.active) + "," +
                                 ConvertToParam(itemOrganzation.certExists) + "," +
                                 ConvertToParam(itemOrganzation.password) +
                                 ")";
                                SqlCommand cmdOrganization = new SqlCommand(InsertQuery, MyConn2);
                                cmdOrganization.CommandTimeout = 2000;
                                cmdOrganization.ExecuteNonQuery();
                            }
                        }
                    }
                }
                // BupotSpt23
                Console.WriteLine("Insert Data BupotSpt23");
                foreach (var itemDaftar in ApiDaftarSptResult)
                {
                    var sqlQuery1 = "SELECT * FROM dbo.BupotSpt23 WHERE BupotSpt23ID ='" + itemDaftar.BupotSpt23ID + "'";
                    using (SqlCommand commandDnDetail = new SqlCommand(sqlQuery1, MyConn))
                    {
                        using (SqlDataReader reader = commandDnDetail.ExecuteReader())
                        {
                            if (reader.Read() == false)
                            {
                                Console.WriteLine("Insert Data BupotSpt23, OrganizationID " + itemDaftar.organizationID + " masa " + itemDaftar.masa + " tahun " + itemDaftar.tahun);

                                InsertQuery = "INSERT INTO dbo.BupotSpt23(BupotSpt23ID,masa,tahun,pembetulan,sebelumnya,organizationID,status,message,createdBy" +
                                            ",createdDate,lastModifiedBy,lastModifiedDate,currentState,flowStateAccess,flowState) " +
                                     "VALUES(" +
                                     ConvertToParam(itemDaftar.BupotSpt23ID) + "," +
                                     ConvertToParam(itemDaftar.masa) + "," +
                                     ConvertToParam(itemDaftar.tahun) + "," +
                                     ConvertToParam(itemDaftar.pembetulan) + "," +
                                     ConvertToParam(itemDaftar.sebelumnya) + "," +
                                     ConvertToParam(itemDaftar.organizationID) + "," +
                                     ConvertToParam(itemDaftar.status) + "," +
                                     ConvertToParam(itemDaftar.message) + "," +
                                     ConvertToParam(itemDaftar.createdBy) + "," +
                                     ConvertToParam(itemDaftar.createdDate) + "," +
                                     ConvertToParam(itemDaftar.lastModifiedBy) + "," +
                                     ConvertToParam(itemDaftar.lastModifiedDate) + "," +
                                     ConvertToParam(itemDaftar.currentState) + "," +
                                     ConvertToParam(itemDaftar.flowStateAccess) + "," +
                                     ConvertToParam(itemDaftar.flowState) +
                                     ")";

                                SqlCommand cmdDetail = new SqlCommand(InsertQuery, MyConn2);
                                cmdDetail.CommandTimeout = 2000;
                                cmdDetail.ExecuteNonQuery();

                            }
                            else
                            {
                                Console.WriteLine("UPDATE Data BupotSpt23, OrganizationID " + itemDaftar.organizationID + " masa " + itemDaftar.masa + " tahun " + itemDaftar.tahun);

                                UpdateQuery = "UPDATE dbo.BupotSpt23 SET " +
                                   "masa=" + ConvertToParam(itemDaftar.masa) +
                                   ",tahun=" + ConvertToParam(itemDaftar.tahun) +
                                   ",pembetulan=" + ConvertToParam(itemDaftar.pembetulan) +
                                   ",sebelumnya=" + ConvertToParam(itemDaftar.sebelumnya) +
                                   ",organizationID=" + ConvertToParam(itemDaftar.organizationID) +
                                   ",status=" + ConvertToParam(itemDaftar.status) +
                                   ",message=" + ConvertToParam(itemDaftar.message) +
                                   ",createdBy=" + ConvertToParam(itemDaftar.createdBy) +
                                   ",createdDate=" + ConvertToParam(itemDaftar.createdDate) +
                                   ",lastModifiedBy=" + ConvertToParam(itemDaftar.lastModifiedBy) +
                                   ",lastModifiedDate=" + ConvertToParam(itemDaftar.lastModifiedDate) +
                                   ",currentState=" + ConvertToParam(itemDaftar.currentState) +
                                   ",flowStateAccess=" + ConvertToParam(itemDaftar.flowStateAccess) +
                                   ",flowState=" + ConvertToParam(itemDaftar.flowState) +
                                   " WHERE BupotSpt23ID=" + ConvertToParam(itemDaftar.BupotSpt23ID);

                                SqlCommand cmd = new SqlCommand(UpdateQuery, MyConn2);
                                cmd.CommandTimeout = 2000;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
                // BupotSpt23Detail
                Console.WriteLine("Insert Data BupotSpt23Detail");
                foreach (var itemBupotSpt23Detail in ApiBupotDetailResult)
                {
                    var sqlQuery1 = "SELECT * FROM dbo.BupotSpt23Detail WHERE BupotSpt23DetailID ='" + itemBupotSpt23Detail.BupotSpt23DetailID + "' ";
                    using (SqlCommand commandDnDetail = new SqlCommand(sqlQuery1, MyConn))
                    {
                        using (SqlDataReader reader = commandDnDetail.ExecuteReader())
                        {
                            if (reader.Read() == false)
                            {
                                Console.WriteLine("Insert Data BupotSpt23Detail, BupotSpt23DetailID " + itemBupotSpt23Detail.BupotSpt23DetailID + " noBUPOT " + itemBupotSpt23Detail.no);

                                InsertQuery = "INSERT INTO dbo.BupotSpt23Detail(BupotSpt23DetailID,seq,row,rev,no,referensi,tgl,npwpPenandatangan,namaPenandatangan," +
                                    "signAs,status,fasilitas,noSkb,tglSkb,tarifSkd,noSkd,noDtp,ntpn,tin,BupotSpt23ID,kode,netto,tarif,bruto,pph,npwp,nik,[identity]," +
                                    "nama,alamat,kelurahan,kecamatan,kabupaten,provinsi,kodePos,email,noTelp,dob,negara,noPassport,noKitas,message,refLogFileId,refXmlId," +
                                    "refIdBefore,idBupotDjp,report,userId,type,createdBy,createdDate,lastModifiedBy,lastModifiedDate) " +
                                     "VALUES(" +
                                     ConvertToParam(itemBupotSpt23Detail.BupotSpt23DetailID) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.seq) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.row) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.rev) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.no) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.referensi) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.tgl) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.npwpPenandatangan) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.namaPenandatangan) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.signAs) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.status) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.fasilitas) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.noSkb) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.tglSkb) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.tarifSkd) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.noSkd) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.noDtp) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.ntpn) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.tin) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.BupotSpt23ID) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.kode) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.netto) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.tarif) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.bruto) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.pph) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.npwp) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.nik) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.identity) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.nama) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.alamat) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.kelurahan) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.kecamatan) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.kabupaten) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.provinsi) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.kodePos) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.email) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.noTelp) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.dob) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.negara) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.noPassport) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.noKitas) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.message) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.refLogFileId) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.refXmlId) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.refIdBefore) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.idBupotDjp) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.report) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.userId) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.type) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.createdBy) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.createdDate) + "," +
                                      ConvertToParam(itemBupotSpt23Detail.lastModifiedBy) + "," +
                                     ConvertToParam(itemBupotSpt23Detail.lastModifiedDate) + ")";
                                SqlCommand cmdDetail = new SqlCommand(InsertQuery, MyConn2);
                                cmdDetail.CommandTimeout = 2000;
                                cmdDetail.ExecuteNonQuery();
                            }
                            else
                            {
                                Console.WriteLine("UPDATE Data BupotSpt23Detail, BupotSpt23DetailID " + itemBupotSpt23Detail.BupotSpt23DetailID + " noBUPOT " + itemBupotSpt23Detail.no);

                                var updateQuery = "UPDATE dbo.BupotSpt23Detail SET " +
                                "seq=" + ConvertToParam(itemBupotSpt23Detail.seq) +
                                ",row=" + ConvertToParam(itemBupotSpt23Detail.row) +
                                ",rev=" + ConvertToParam(itemBupotSpt23Detail.rev) +
                                ",no=" + ConvertToParam(itemBupotSpt23Detail.no) +
                                ",referensi=" + ConvertToParam(itemBupotSpt23Detail.referensi) +
                                ",tgl=" + ConvertToParam(itemBupotSpt23Detail.tgl) +
                                ",npwpPenandatangan=" + ConvertToParam(itemBupotSpt23Detail.npwpPenandatangan) +
                                ",namaPenandatangan=" + ConvertToParam(itemBupotSpt23Detail.namaPenandatangan) +
                                ",signAs=" + ConvertToParam(itemBupotSpt23Detail.signAs) +
                                ",status=" + ConvertToParam(itemBupotSpt23Detail.status) +
                                ",fasilitas=" + ConvertToParam(itemBupotSpt23Detail.fasilitas) +
                                ",noSkb=" + ConvertToParam(itemBupotSpt23Detail.noSkb) +
                                ",tglSkb=" + ConvertToParam(itemBupotSpt23Detail.tglSkb) +
                                ",tarifSkd=" + ConvertToParam(itemBupotSpt23Detail.tarifSkd) +
                                ",noSkd=" + ConvertToParam(itemBupotSpt23Detail.noSkd) +
                                ",noDtp=" + ConvertToParam(itemBupotSpt23Detail.noDtp) +
                                ",ntpn=" + ConvertToParam(itemBupotSpt23Detail.ntpn) +
                                ",tin=" + ConvertToParam(itemBupotSpt23Detail.tin) +
                                ",BupotSpt23ID=" + ConvertToParam(itemBupotSpt23Detail.BupotSpt23ID) +
                                ",kode=" + ConvertToParam(itemBupotSpt23Detail.kode) +
                                ",netto=" + ConvertToParam(itemBupotSpt23Detail.netto) +
                                ",tarif=" + ConvertToParam(itemBupotSpt23Detail.tarif) +
                                ",bruto=" + ConvertToParam(itemBupotSpt23Detail.bruto) +
                                ",pph=" + ConvertToParam(itemBupotSpt23Detail.pph) +
                                ",npwp=" + ConvertToParam(itemBupotSpt23Detail.npwp) +
                                ",nik=" + ConvertToParam(itemBupotSpt23Detail.nik) +
                                ",[identity]=" + ConvertToParam(itemBupotSpt23Detail.identity) +
                                ",nama=" + ConvertToParam(itemBupotSpt23Detail.nama) +
                                ",alamat=" + ConvertToParam(itemBupotSpt23Detail.alamat) +
                                ",kelurahan=" + ConvertToParam(itemBupotSpt23Detail.kelurahan) +
                                ",kecamatan=" + ConvertToParam(itemBupotSpt23Detail.kecamatan) +
                                ",kabupaten=" + ConvertToParam(itemBupotSpt23Detail.kabupaten) +
                                ",provinsi=" + ConvertToParam(itemBupotSpt23Detail.provinsi) +
                                ",kodePos=" + ConvertToParam(itemBupotSpt23Detail.kodePos) +
                                ",email=" + ConvertToParam(itemBupotSpt23Detail.email) +
                                ",noTelp=" + ConvertToParam(itemBupotSpt23Detail.noTelp) +
                                ",dob=" + ConvertToParam(itemBupotSpt23Detail.dob) +
                                ",negara=" + ConvertToParam(itemBupotSpt23Detail.negara) +
                                ",noPassport=" + ConvertToParam(itemBupotSpt23Detail.noPassport) +
                                ",noKitas=" + ConvertToParam(itemBupotSpt23Detail.noKitas) +
                                ",message=" + ConvertToParam(itemBupotSpt23Detail.message) +
                                ",refLogFileId=" + ConvertToParam(itemBupotSpt23Detail.refLogFileId) +
                                ",refXmlId=" + ConvertToParam(itemBupotSpt23Detail.refXmlId) +
                                ",refIdBefore=" + ConvertToParam(itemBupotSpt23Detail.refIdBefore) +
                                ",idBupotDjp=" + ConvertToParam(itemBupotSpt23Detail.idBupotDjp) +
                                ",report=" + ConvertToParam(itemBupotSpt23Detail.report) +
                                ",userId=" + ConvertToParam(itemBupotSpt23Detail.userId) +
                                ",createdBy=" + ConvertToParam(itemBupotSpt23Detail.createdBy) +
                                ",createdDate=" + ConvertToParam(itemBupotSpt23Detail.createdDate) +
                                ",lastModifiedBy=" + ConvertToParam(itemBupotSpt23Detail.lastModifiedBy) +
                                ",lastModifiedDate=" + ConvertToParam(itemBupotSpt23Detail.lastModifiedDate) +
                                " WHERE BupotSpt23DetailID=" + ConvertToParam(itemBupotSpt23Detail.BupotSpt23DetailID);

                                SqlCommand cmd = new SqlCommand(updateQuery, MyConn2);
                                cmd.CommandTimeout = 2000;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
                // BupotSpt23Ref
                Console.WriteLine("Insert Data BupotSpt23Ref");
                foreach (var itemBUPOTRef in ApiBupotRefResult)
                {
                    var sqlQuery1 = "SELECT * FROM dbo.BupotSpt23Ref WHERE refsID ='" + itemBUPOTRef.refsID + "' ";
                    using (SqlCommand commandDnDetail = new SqlCommand(sqlQuery1, MyConn))
                    {
                        using (SqlDataReader reader = commandDnDetail.ExecuteReader())
                        {
                            if (reader.Read() == false)
                            {
                                Console.WriteLine("INSERT Data BupotSpt23Ref, BupotSpt23DetailID " + itemBUPOTRef.BupotSpt23DetailID + " InvoiceNo " + itemBUPOTRef.noDok);

                                InsertQuery = "INSERT INTO dbo.BupotSpt23Ref(refsID,BupotSpt23DetailID,jenis,noDok,tgl,bp23,bp26,createdBy,createdDate,lastModifiedBy,lastModifiedDate) " +
                                       "VALUES(" +
                                       ConvertToParam(itemBUPOTRef.refsID) + "," +
                                       ConvertToParam(itemBUPOTRef.BupotSpt23DetailID) + "," +
                                       ConvertToParam(itemBUPOTRef.jenis) + "," +
                                       ConvertToParam(itemBUPOTRef.noDok) + "," +
                                       ConvertToParam(itemBUPOTRef.tgl) + "," +
                                       ConvertToParam(itemBUPOTRef.bp23) + "," +
                                       ConvertToParam(itemBUPOTRef.bp26) + "," +
                                       ConvertToParam(itemBUPOTRef.createdBy) + "," +
                                       ConvertToParam(itemBUPOTRef.createdDate) + "," +
                                       ConvertToParam(itemBUPOTRef.lastModifiedBy) + "," +
                                       ConvertToParam(itemBUPOTRef.lastModifiedDate) +
                                       ")";

                                SqlCommand cmdDetail = new SqlCommand(InsertQuery, MyConn2);
                                cmdDetail.CommandTimeout = 2000;
                                cmdDetail.ExecuteNonQuery();
                                //IDUnifikasi.Add(itemDn.id);
                            }
                            else
                            {
                                Console.WriteLine("UPDATE Data BupotSpt23Ref, BupotSpt23DetailID " + itemBUPOTRef.BupotSpt23DetailID + " InvoiceNo " + itemBUPOTRef.noDok);

                                UpdateQuery = "UPDATE dbo.BupotSpt23Ref SET " +
                                "BupotSpt23DetailID=" + ConvertToParam(itemBUPOTRef.BupotSpt23DetailID) +
                                ",jenis=" + ConvertToParam(itemBUPOTRef.jenis) +
                                ",noDok=" + ConvertToParam(itemBUPOTRef.noDok) +
                                ",tgl=" + ConvertToParam(itemBUPOTRef.tgl) +
                                ",bp23=" + ConvertToParam(itemBUPOTRef.bp23) +
                                ",bp26=" + ConvertToParam(itemBUPOTRef.bp26) +
                                ",createdBy=" + ConvertToParam(itemBUPOTRef.createdBy) +
                                ",createdDate=" + ConvertToParam(itemBUPOTRef.createdDate) +
                                ",lastModifiedBy=" + ConvertToParam(itemBUPOTRef.lastModifiedBy) +
                                ",lastModifiedDate=" + ConvertToParam(itemBUPOTRef.lastModifiedDate) +
                                " WHERE refsID=" + ConvertToParam(itemBUPOTRef.refsID);

                                SqlCommand cmd = new SqlCommand(UpdateQuery, MyConn2);
                                cmd.CommandTimeout = 2000;
                                cmd.ExecuteNonQuery();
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

        static async Task<string> LogoutApi()
        {
            Console.WriteLine("Loging out...");
            using (var client = new HttpClient())
            {
                // Setting Base address.  
                client.BaseAddress = new Uri(ConfigurationManager.AppSettings["BASE_URL"]);
                var request = new HttpRequestMessage(HttpMethod.Delete, ApiConfig.EndpointLogout);

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthorizeToken);

                var response = await client.DeleteAsync(ApiConfig.EndpointLogout);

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
            var date = DateTime.Now;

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
