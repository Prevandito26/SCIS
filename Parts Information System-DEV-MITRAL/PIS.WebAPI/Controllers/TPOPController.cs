using App.Data;
using App.Data.Domain;
using App.Data.Domain.IW;
using App.Data.Domain.IW.Request;
using App.Data.Domain.PR;
using App.Data.DTO.IW;
using App.Data.DTO.PR;
using App.Service.GR;
using App.Service.InvoiceWarehouse;
using App.Service.PR;
using PIS.WebAPI.Authentication;
using PIS.WebAPI.Lib;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;


namespace PIS.WebAPI.Controllers
{
    [RoutePrefix("api/tpop")]
    [Office365Authorize]
    public class TPOPController : ApiController
    {
         
        private readonly IDocumentHelper _tpopService;
        public TPOPController(IDocumentHelper tpopService)
        {
            _tpopService = tpopService;
        }

        [HttpGet]
        [Route("ping")]
        public string Ping()
        {
            return "OK";
        }

        #region Centralized Integration
        [HttpPost]
        [Route("CentralizedEndpoint")]  //SyncCentralizedToEPR       
        public IHttpActionResult Centralized([FromBody] TPOPCentralizedEndpoint request)
        {
            try
            {
                var prHeader = new PRHeaderDB
                {
                    PrNumber = null,
                    HeaderNote = null,
                    PrType = null,
                    PrNumberSAP = null,
                    CustomerDataActivity = null,
                    PlantID = null,
                    IFRS16ContractNumber = null,
                    PRDescription = null,
                    PRPurpose = null,
                    DeliveryAddress = null,
                    TotalLine = null,
                    RequestDate = null,
                    SNEmployee = null,
                    RequestName = null,
                    Email = null,
                    DepartementBranch = null,
                    BusinessArea = null,
                    NoteForInternal = null,
                    NoteForVendor = null,
                    UploadedFilename = null,
                    //ApprovalStatus = "Waiting For Approval",
                    ApprovalStatus = request.transactionStatus,
                    EUSNEmployee = null,
                    EURequestName = null,
                    EUEmail = null,
                    EUDepartementBranch = null,
                    EUBusinessArea = null,
                    GLAccount = null,
                    isReviseAmount = 0,
                    isModify = 0
                };
                var document = _tpopService.GetDocumentByDocNumber(request.docNo);
                //var document = _tpopService.GetDocumentById(242);                                
                if (document == null) return Json(new { Code = 404, Reason = "Document not found" });

                var logEntry = request.log;
                if (logEntry == null) return Json(new { Code = 400, Reason = "No log entry found" });

                // role detection
                string roleName = logEntry.Role_Name?.ToLower() ?? "";
                bool isYardLeader = roleName == "yard leader";
                bool isWarehouseManager = roleName == "warehouse manager";
                bool isDivHead = roleName.Contains("div head");

               
                int fileStatus = 5; // default  
                string rejectReason = null;

                if (logEntry.Approval_Status == "Rejected")
                {
                    fileStatus = -1; // rejected
                    rejectReason = logEntry.Comment;
                }
                                
                var filesList = new List<FilesRequest>();

                if (isYardLeader)
                {
                    // Yard Leader: hanya BAST files                        
                    var bastFiles = document.Files?.Where(f =>
                        f.TypeDescription?.ToUpper() == "BAST").ToList();

                    foreach (var bastFile in bastFiles ?? new List<FilesDTO>())
                    {
                        filesList.Add(new FilesRequest
                        {
                            Type = 0,
                            FilesId = bastFile.FilesId,
                            FilesName = null,
                            FilesStatus = fileStatus,
                            RevisedReason = null, 
                            RejectReason = rejectReason,
                            AssigntoYardLeaderIds = null
                        });
                    }
                }
                else
                {
                    // Other roles: semua files dengan status yang sama (document level decision)
                    foreach (var file in document.Files ?? new List<FilesDTO>())
                    {
                        filesList.Add(new FilesRequest
                        {
                            Type = 0,
                            FilesId = file.FilesId,
                            FilesName = null,
                            FilesStatus = fileStatus,
                            RevisedReason = null,  
                            RejectReason = rejectReason,
                            AssigntoYardLeaderIds = null
                        });
                    }
                }
                var getUseridYardLeader = _tpopService.GetUserByEmail(logEntry.PIC_Email);
                var updateRequest = new UpdateFileStatusAllRequest
                {
                    DocumentID = document.DocumentID,
                    Description = logEntry.Comment,
                    /*
                     {
                        "ApprovalUrl": "Test",
                        "docNo": "DOC/2025/07/0011",
                        "log": {
                            "Role_Name": "Warehouse Manager",
                            "PIC_User": "XUPJ21SJI",
                            "PIC_Name": "Sapto Aji",
                            "PIC_Email": "ict.development@trakindo.co.id",
                            "Position": "Manager PP Warehouse",
                            "Approval_Status": "Approved",
                            "Approver": "XUPJ21SJI",
                            "Comment": "OK",
                            "Entry_Date": "2025-07-30T22:50:06.500"
                        },
                        "transactionStatus": "Waiting Approval"
                    }
                    */
                    // NB: ADA inconsistent data pada user id yg dipakai user TPOP dan centralized, XUPJ != user id
                    // User info - direct assignment based on role


                    // just for dev                    
                    UserId = isYardLeader ? getUseridYardLeader.UserID:
                             isWarehouseManager ? "saji" :
                             isDivHead ? "aprawira" : "saji",

                    UserName = isYardLeader ? "epurnomo" :
                               isWarehouseManager ? "SAPTO AJI" :
                               isDivHead ? "aprawira" : "SAPTO AJI",

                    UserRole = isYardLeader ? "IW_Yard_Leader" :
                               isWarehouseManager ? "IW_Warehouse_Manager" :
                               isDivHead ? "IW_Division_Head" :
                               "Administrator,E_PR_Approval,IW_Warehouse_Manager,E_GR",

                    EmployeePosition = logEntry.Position,

                    
                    Files = filesList,                                                                                                                                                
                    PricingDetail = new List<PricingDetailsRequest>
                    {
                        new PricingDetailsRequest
                        {
                            Description = null,
                            Qty = 0,
                            Rate = 0,
                            Amount = 0,
                            IONumber = null,
                            GLAccount = null,
                            CostCenter = null,
                            PricingDetailId = 0
                        }
                    }
                };
                string token = "";
                bool result = _tpopService.UpdateFileStatus(updateRequest);

                string sql = "INSERT INTO LogUser " +
                 "(Saspxauth) VALUES (" +
                 "'" + request.ToString() + "'" +
                 ")";

                var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["PRConnection"].ConnectionString);
                conn.Open();

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();

                conn.Close();

                return Json(new
                {
                    Code = result ? 200 : 500,
                    Reason = result ? "Success" : "Failed",
                    Status = logEntry.Approval_Status,
                    FilesProcessed = filesList.Count
                });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Reason = ex.Message });
            }
        }
        
        [HttpGet]
        [Route("CentralizedFile")]  //CentralizedFile       
        public IHttpActionResult CentralizedFile(int id)
        {
            try
            {
                var fileName = _tpopService.GetFileName(id);

                if (fileName == null) return Content(HttpStatusCode.NotFound, "File not found.");

                var FileLoc = ConfigurationManager.AppSettings["TPOPUploadFolderPath"];

                var filePath = Path.Combine(ConfigurationManager.AppSettings["TPOPUploadFolderPath"], fileName);

                if (!System.IO.File.Exists(filePath)) return Content(HttpStatusCode.NotFound, "File not found.");

                byte[] fileBytes;
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    fileBytes = new byte[fs.Length];
                    fs.Read(fileBytes, 0, (int)fs.Length);
                }

                var result = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(fileBytes)
                };

                result.Content.Headers.ContentType = new MediaTypeHeaderValue(Common.GetCustomContentType(filePath));
                result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = Path.GetFileName(filePath)
                };
                result.Content.Headers.ContentLength = new FileInfo(filePath).Length;


                return ResponseMessage(result);
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        #endregion
    }
}


