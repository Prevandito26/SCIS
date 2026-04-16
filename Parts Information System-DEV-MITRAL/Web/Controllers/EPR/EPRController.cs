using App.Data;
using App.Data.BodyRequest;
using App.Data.Domain;
using App.Data.Domain.ESM;
using App.Data.Domain.PR;
using App.Data.DTO.PR;
using App.Service.EMP;
using App.Service.PR;
using App.Web.Models.PR;
using App.Web.Models.SVT;
using App.Service.InvoiceWarehouse;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using NPOI.HSSF.Record;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.ModelBinding;
using System.Web.Mvc;
using System.Windows.Media.Media3D;
using ActionNameAttribute = System.Web.Http.ActionNameAttribute;

namespace App.Web.Controllers.EPR
{
    public partial class EPRController : App.Framework.Mvc.BaseController
    {
        private readonly PurchaseRequestTypeService _PRTypeService = new PurchaseRequestTypeService();
        private readonly AccountAssignmentService _AccountAssignmentService = new AccountAssignmentService();
        private readonly PlantIDService _PlantIDService = new PlantIDService();
        private readonly SourceOfSupplyService _SourceOfSupplyService = new SourceOfSupplyService();
        private readonly PurchasingGroupService _PurchasingGroupService = new PurchasingGroupService();
        private readonly PurchasingOrganizationService _PurchasingOrganizationService = new PurchasingOrganizationService();
        private readonly MaterialGroupService _MaterialGroupService = new MaterialGroupService();
        private readonly OrderIOService _OrderIOService = new OrderIOService();
        private readonly ValuationClassService _ValuationClassService = new ValuationClassService();
        private readonly ItemCategoryService _ItemCategoryService = new ItemCategoryService();
        private readonly GLAccountService _GLAccountService = new GLAccountService();
        private readonly UOMService _UOMService = new UOMService();
        private readonly CostCenterService _CostCenterService = new CostCenterService();
        // FAIZ FERNANDA
        private readonly BusinessAreaService _BusinessAreaService = new BusinessAreaService();
        // FAIZ FERNANDA
        private readonly ProfitCenterService _ProfitCenterService = new ProfitCenterService();
        private readonly RTNService _RTNService = new RTNService();
        private readonly WBSService _WBSService = new WBSService();
        private readonly ServiceNumberService _ServiceNumberService = new ServiceNumberService();
        private readonly MaterialNumberService _MaterialNumberService = new MaterialNumberService();
        private readonly PRService _PRService = new PRService();
        private readonly GetDataPR _serviceDataPR = new GetDataPR();
        private readonly APService _APService = new APService();
        private readonly ValuationClassGLAccountService _VCGLService = new ValuationClassGLAccountService();
        private readonly ReportPrService _ReportPrService = new ReportPrService();
        private readonly PIRService _PIRService = new PIRService();
        private readonly SCTenderCodeService _SCTenderCodeService = new SCTenderCodeService();
        private readonly EfDbContext _efDbContext = new EfDbContext(); //update 05 02 2026
        public ActionResult Index()
        {
            return View();
        }

        [ActionName("GetDetailEmployePR")]
        public ActionResult GetDetailEmployePR()
        {
            try
            {
                var Data = _serviceDataPR.GetDetailEmployePR(Session["Email"].ToString());

                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                     }
                }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetPRType")]
        public ActionResult GetPRType()
        {
            try
            {
                var Data = _PRTypeService.GetPurchaseRequestType();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetAccountAssignment")]
        public ActionResult GetAccountAssignment()
        {
            try
            {
                var Data = _AccountAssignmentService.GetAccountAssignment();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetPlantID")]
        public ActionResult GetPlantID(string search = null)
        {
            try
            {
                var Data = _PlantIDService.GetPlantID(search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetSourceOfSupply")]
        public ActionResult GetSourceOfSupply(int pageNumber, int pageSize, string search)
        {
            try
            {
                var Data = _SourceOfSupplyService.GetSourceOfSupply(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetPurchasingGroup")]
        public ActionResult GetPurchasingGroup()
        {
            try
            {
                var Data = _PurchasingGroupService.GetPurchasingGroup();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetPurchasingOrganization")]
        public ActionResult GetPurchasingOrganization()
        {
            try
            {
                var Data = _PurchasingOrganizationService.GetPurchasingOrganization();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetMaterialGroup")]
        public ActionResult GetMaterialGroup(string search="")
        {
            try
            {
                var Data = _MaterialGroupService.GetMaterialGroup(search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetOrderIO")] //Addel 20260209 Order IO
        public ActionResult GetOrderIO(int pageNumber = 0, int pageSize = 0, string searchQuery = "", string materialGroup = null)
        {
            try
    {
                var data = _OrderIOService.GetOrderIO(pageNumber, pageSize, searchQuery, materialGroup);

                var response = new GeneralResponsesPR()
                {
                    Error = data.Error,
                    Message = data.Error ? "Error" : "OK",
                    Data = data
                };

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                        var response = new GeneralResponsesPR()
                        {
                            Error = true,
                            Message = ex.Message,
                            Data = null
                        };
                        return Json(response, JsonRequestBehavior.AllowGet);
                    }
                }

        [ActionName("GetValuationClass")]
        public ActionResult GetValuationClass()
        {
            try
            {
                var Data = _ValuationClassService.GetValuationClass();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetItemCategory")]
        public ActionResult GetItemCategory()
        {
            try
            {
                var Data = _ItemCategoryService.GetItemCategory();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetGLAccount")]
        public ActionResult GetGLAccount(int pageNumber, int pageSize, string search)
        {
            try
            {
                
                
                var Data = _GLAccountService.GetGLAccount(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetGLAccountByValuation")]
        public ActionResult GetGLAccountByValuation(int pageNumber, int pageSize, string search, string valuation = null, string materialGroup = null)
        {
            try
            {
                var Data = _GLAccountService.GetGLAccountByValuation(pageNumber, pageSize, search, valuation, materialGroup);
                var response = new GeneralResponsesPR()
                {
                    Error = Data.Error,
                    Message = Data.Error ? "Error" : "OK",
                    Data = Data
                };

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetPRHeader")]
        public ActionResult GetPRHeader(string prNumber)
        {
            try
            {
                var Data = _serviceDataPR.GetPRHeader(prNumber);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetPRItem")]
        public ActionResult GetPRItem(string prNumber)
        {
            try
            {
                var Data = _serviceDataPR.GetPRItemWithItemDist(prNumber);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetPRWorkflowLogList")]
        public async Task<ActionResult> GetPRWorkflowLogList(string prNumber)
        {
            try
            {
                var Data = await _serviceDataPR.GetPRWorkflow(prNumber);
                if(Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                } else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetPRApprovalLogList")]
        public async Task<ActionResult> GetPRApprovalLogList(string prNumber)
        {
            try
            {
                var Data = await _serviceDataPR.GetPRApprovalLogList(prNumber);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetUOM")]
        public ActionResult GetUOM()
        {
            try
            {
                var Data = _UOMService.GetUOM();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetCostCenter")]
        public ActionResult GetCostCenter(int pageNumber, int pageSize, string search)
        {
            try
            {
                var Data = _CostCenterService.GetCostCenter(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetRTN")]
        public ActionResult GetRTN()
        {
            try
            {
                var Data = _RTNService.GetRTN();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetWBS")]
        public ActionResult GetWBS()
        {
            try
            {
                var Data = _WBSService.GetWBS();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetServiceNumber")]
        public ActionResult GetServiceNumber(int pageNumber, int pageSize, string search)
        {
            try
            {
                var Data = _ServiceNumberService.GetServiceNumber(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetMaterialNumber")]
        public ActionResult GetMaterialNumber(int pageNumber, int pageSize, string search, string plant)
        {
            try
            {
                var Data = _MaterialNumberService.GetMaterialNumber(pageNumber, pageSize, search, plant);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [System.Web.Http.HttpPost]
        [ActionName("UploadFile")]
        public ActionResult UploadFile(HttpPostedFileBase file)
        {
            if (file != null && file.ContentLength > 0)
            {
                var fileName = Request.Form["filename"];
                var folderPath = System.Web.HttpContext.Current.Server.MapPath("~/Upload/PR");
                var filePath = Path.Combine(folderPath, fileName);

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                file.SaveAs(filePath);

                var baseUrl = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                var fileUrl = baseUrl + "/Upload/PR/" + fileName;

                return Json(new { Message = "File uploaded successfully!", url = fileUrl });
            }

            return Json(new { Message = "File upload failed!" });
        }

        [System.Web.Http.HttpPost]
        [ActionName("DeleteFile")]
        public ActionResult DeleteFile()
        {
            try
            {
                var fileName = Request.Form["filename"];
                if (string.IsNullOrEmpty(fileName))
                {
                    return Json(new { status = "error", message = "Filename not provided." });
                }
                var filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Upload/PR"), fileName);
                // var filePath = Path.Combine(Server.MapPath("~/Upload/PR"), fileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    return Json(new { status = "success", message = "File deleted successfully!" });
                }
                else
                {
                    return Json(new { status = "error", message = "File not found." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = "error", message = ex.Message });
            }
        }


        [ActionName("CreatePR")]
        public async Task<ActionResult> CreatePR([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = await _PRService.CreatePR(requestData.ObjectData);

                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("UpdatePR")]
        public ActionResult UpdatePR([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.UpdatePR(requestData.ObjectData);

                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        //UPDATE 25 01 2026: update PR data only
        [ActionName("UpdatePRDB")]
        public ActionResult UpdatePRDB([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.UpdatePRDB(requestData.ObjectData);

                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("UpdatePRSAP")]
        public ActionResult UpdatePRSAP([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.UpdatePRSAP(requestData.ObjectData);
                
                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("RejectPR")]
        public ActionResult RejectPR([FromBody] CompleteRequest requestData)
        {
            return new HttpNotFoundResult();

			try
            {
                var Data = _PRService.RejectPR(requestData.ObjectData, Session["Email"].ToString());
                
                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("RejectDeletePR")]
        public ActionResult RejectDeletePR([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.RejectDeletePR(requestData.ObjectData, Session["Email"].ToString());
                
                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("ResendPRtoSAP")]
        public ActionResult ResendPRtoSAP([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.ResendPRtoSAP(requestData.ObjectData);
                
                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetResendPRtoSAP")]
        public ActionResult GetResendPRtoSAP([QueryString] string PrNumber)
        {
            try
            {
                var Data = _PRService.GetResendPRtoSAP(PrNumber);
                
                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("ApprovePR")]
        public ActionResult ApprovePR([FromBody] CompleteRequest requestData)
        {
            return new HttpNotFoundResult();

            try
            {
                var Data = _PRService.ApprovePR(requestData.ObjectData, Session["Email"].ToString());
                
                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("DeletePR")]
        public ActionResult DeletePR([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.DeletePR(requestData.ObjectData, Session["Email"].ToString());
                
                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("ReminderApprovalPR")]
        public async Task<ActionResult> ReminderApprovalPR([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = await _PRService.ReminderApprovalPR(requestData.ObjectData);
                
                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SaveAsDraftPR")]
        public async Task<ActionResult> SaveAsDraftPR([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = await _PRService.SaveAsDraftPR(requestData.ObjectData);
                
                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPI()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetDataPR")]
        public ActionResult GetDataPR()
        {
            try
            {
                var Data = _serviceDataPR.GetListDataPR(Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetDataApprovalPR")]
        public ActionResult GetDataApprovalPR()
        {
            try
            {
                var Data = _serviceDataPR.GetListDataApprovalPR(Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SoftDeletePRRequest")]
        public async Task<ActionResult> SoftDeletePRRequest([QueryString] string PrNumber)
        {
            try
            {
                var Data = await _PRService.SoftDeletePRRequest(PrNumber, Session["Email"].ToString());
                 
                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesHelperAPI()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetDataByPrNumber")]
        public ActionResult GetDataByPrNumber([QueryString] string PrNumber)
        {
            try
            {
                var Data = _serviceDataPR.GetListDataByPrNumber(PrNumber);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetDataItemById")]
        public ActionResult GetDataItemById([QueryString] string Id)
        {
            try
            {
                var Data = _serviceDataPR.GetListDataItemById(long.Parse(Id));
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetDataEditByPrNumber")]
        public ActionResult GetDataEditByPrNumber([QueryString] string PrNumber)
        {
            try
            {
                var Data = _serviceDataPR.GetListDataByPrNumber(PrNumber);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetAllEmployeePR")]
        public ActionResult GetAllEmployeePR(int pageNumber = 0, int pageSize = 0, string search = "")
        {
            try
            {
                var Data = _serviceDataPR.GetAllEmployePR(pageNumber, pageSize, search);

                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        //update 05 02 2026
        [ActionName("ValidateEndUserAccess")]
        public ActionResult ValidateEndUserAccess(string fullName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fullName))
                {
                    return Json(new { Error = true, Message = "Full name is required." }, JsonRequestBehavior.AllowGet);
                }
                var normalizedName = fullName.Trim().ToLower();
                var exists = _efDbContext.UserAccesses.Any(user => user.FullName.ToLower() == normalizedName);
                return Json(new { Error = false, Message = "OK", Exists = exists }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Error = true, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        } //end

        [ActionName("GetAddressPoint")]
        public ActionResult GetAddressPoint(int pageNumber, int pageSize, string search)
        {
            try
            {
                var Data = _APService.GetAddressPoint(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetReportPr")]
        public ActionResult GetReportPr(
            string from = null, 
            string to = null, 
            string prStatus = null, 
            string sapStatus = null, 
            string createdBy = null, 
            string deptBranch = null, 
            string purchasingGroup = null, 
            string businessArea = null, 
            string plant = null, 
            string materialGroup = null, 
            string valuationClass = null
            )
        {
            try
            {
                //var Data = _ReportPrService.GetReportPr(from, to, prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);
                var Data = _ReportPrService.GetReportPrNew(from, to, prStatus, sapStatus, Session["Email"].ToString(), deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                } else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
            } catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("ExportPR")]
        public ActionResult ExportPR()
        {
            try
            {
                string from = Request.QueryString["from"];
                string to = Request.QueryString["to"];
                string prStatus = Request.QueryString["prStatus"];
                string sapStatus = Request.QueryString["sapStatus"]; // Corrected key
                string createdBy = HttpUtility.UrlDecode(Request.QueryString["createdBy"]); // Corrected key
                string deptBranch = HttpUtility.UrlDecode(Request.QueryString["deptBranch"]); // Corrected key
                string purchasingGroup = HttpUtility.UrlDecode(Request.QueryString["purchasingGroup"]); // Corrected key
                string businessArea = HttpUtility.UrlDecode(Request.QueryString["businessArea"]); // Corrected key
                string plant = HttpUtility.UrlDecode(Request.QueryString["plant"]); // Corrected key
                string materialGroup = HttpUtility.UrlDecode(Request.QueryString["materialGroup"]); // Corrected key
                string valuationClass = HttpUtility.UrlDecode(Request.QueryString["valuationClass"]); // Corrected key

                //var Data = _ReportPrService.GetReportPr(from, to, prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);
                var Data = _ReportPrService.GetReportPrNew(from, to, prStatus, sapStatus, Session["Email"].ToString(), deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);
                Workbook wb = new Workbook();
                
                wb.Worksheets.Clear();

                Worksheet sheet = wb.Worksheets.Add("Purchase Request");

                sheet.Range["A1:A2"].Merge();
                sheet.Range["A1"].Text = "No.";
                sheet.Range["A1"].Style.Font.IsBold = true;
                sheet.Range["A1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["A1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["B1:B2"].Merge();
                sheet.Range["B1"].Text = "E-PR STATUS";
                sheet.Range["B1"].Style.Font.IsBold = true;
                sheet.Range["B1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["B1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["C1:C2"].Merge();
                sheet.Range["C1"].Text = "SAP STATUS";
                sheet.Range["C1"].Style.Font.IsBold = true;
                sheet.Range["C1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["C1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["D1:D2"].Merge();
                sheet.Range["D1"].Text = "CREATED BY";
                sheet.Range["D1"].Style.Font.IsBold = true;
                sheet.Range["D1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["D1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["E1:E2"].Merge();
                sheet.Range["E1"].Text = "AREA";
                sheet.Range["E1"].Style.Font.IsBold = true;
                sheet.Range["E1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["E1"].Style.VerticalAlignment = VerticalAlignType.Center;
                
                sheet.Range["F1:F2"].Merge();
                sheet.Range["F1"].Text = "PLANT";
                sheet.Range["F1"].Style.Font.IsBold = true;
                sheet.Range["F1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["F1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["G1:G2"].Merge();
                sheet.Range["G1"].Text = "DEPT/BRANCH";
                sheet.Range["G1"].Style.Font.IsBold = true;
                sheet.Range["G1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["G1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["H1:H2"].Merge();
                sheet.Range["H1"].Text = "PURCHASING GROUP";
                sheet.Range["H1"].Style.Font.IsBold = true;
                sheet.Range["H1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["H1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["I1:I2"].Merge();
                sheet.Range["I1"].Text = "ACCOUNT GROUP";
                sheet.Range["I1"].Style.Font.IsBold = true;
                sheet.Range["I1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["I1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["J1:J2"].Merge();
                sheet.Range["J1"].Text = "E-PR REQUEST #";
                sheet.Range["J1"].Style.Font.IsBold = true;
                sheet.Range["J1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["J1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["K1:K2"].Merge();
                sheet.Range["K1"].Text = "SAP PR#";
                sheet.Range["K1"].Style.Font.IsBold = true;
                sheet.Range["K1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["K1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["L1:L2"].Merge();
                sheet.Range["L1"].Text = "PR TYPE";
                sheet.Range["L1"].Style.Font.IsBold = true;
                sheet.Range["L1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["L1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["M1:M2"].Merge();
                sheet.Range["M1"].Text = "REQUEST DATE";
                sheet.Range["M1"].Style.Font.IsBold = true;
                sheet.Range["M1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["M1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["N1:N2"].Merge();
                sheet.Range["N1"].Text = "E-PR CREATED ON";
                sheet.Range["N1"].Style.Font.IsBold = true;
                sheet.Range["N1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["N1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["O1:O2"].Merge();
                sheet.Range["O1"].Text = "E-PR FINAL APPROVAL DATE";
                sheet.Range["O1"].Style.Font.IsBold = true;
                sheet.Range["O1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["O1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["P1:P2"].Merge();
                sheet.Range["P1"].Text = "PR ITEM NO";
                sheet.Range["P1"].Style.Font.IsBold = true;
                sheet.Range["P1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["P1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["Q1:Q2"].Merge();
                sheet.Range["Q1"].Text = "MATERIAL GROUP";
                sheet.Range["Q1"].Style.Font.IsBold = true;
                sheet.Range["Q1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["Q1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["R1:R2"].Merge();
                sheet.Range["R1"].Text = "Material / Service No.";
                sheet.Range["R1"].Style.Font.IsBold = true;
                sheet.Range["R1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["R1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["S1:S2"].Merge();
                sheet.Range["S1"].Text = "Material / Service Desc";
                sheet.Range["S1"].Style.Font.IsBold = true;
                sheet.Range["S1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["S1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["T1:T2"].Merge();
                sheet.Range["T1"].Text = "QTY";
                sheet.Range["T1"].Style.Font.IsBold = true;
                sheet.Range["T1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["T1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["U1:U2"].Merge();
                sheet.Range["U1"].Text = "UoM";
                sheet.Range["U1"].Style.Font.IsBold = true;
                sheet.Range["U1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["U1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["V1:V2"].Merge();
                sheet.Range["V1"].Text = "CURRENCY";
                sheet.Range["V1"].Style.Font.IsBold = true;
                sheet.Range["V1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["V1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["W1:W2"].Merge();
                sheet.Range["W1"].Text = "UNIT PRICE";
                sheet.Range["W1"].Style.Font.IsBold = true;
                sheet.Range["W1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["W1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["X1:X2"].Merge();
                sheet.Range["X1"].Text = "TOTAL PRICE";
                sheet.Range["X1"].Style.Font.IsBold = true;
                sheet.Range["X1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["X1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["Y1:Y2"].Merge();
                sheet.Range["Y1"].Text = "NAKISA#";
                sheet.Range["Y1"].Style.Font.IsBold = true;
                sheet.Range["Y1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["Y1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["Z1:Z2"].Merge();
                sheet.Range["Z1"].Text = "ACCOUNT ASSIGNMENT";
                sheet.Range["Z1"].Style.Font.IsBold = true;
                sheet.Range["Z1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["Z1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AA1:AA2"].Merge();
                sheet.Range["AA1"].Text = "ITEM CATEGORY";
                sheet.Range["AA1"].Style.Font.IsBold = true;
                sheet.Range["AA1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AA1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AB1:AB2"].Merge();
                sheet.Range["AB1"].Text = "VALUATION CLASS";
                sheet.Range["AB1"].Style.Font.IsBold = true;
                sheet.Range["AB1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AB1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AC1:AC2"].Merge();
                sheet.Range["AC1"].Text = "GL NUMBER";
                sheet.Range["AC1"].Style.Font.IsBold = true;
                sheet.Range["AC1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AC1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AD1:AD2"].Merge();
                sheet.Range["AD1"].Text = "RTN";
                sheet.Range["AD1"].Style.Font.IsBold = true;
                sheet.Range["AD1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AD1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AE1:AE1"].Merge();
                sheet.Range["AE1"].Text = "DELIVERY ADDRESS";
                sheet.Range["AE1"].Style.Font.IsBold = true;
                sheet.Range["AE1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AE1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AF1:AF1"].Merge();
                sheet.Range["AF1"].Text = "SOURCE OF SUPPLY";
                sheet.Range["AF1"].Style.Font.IsBold = true;
                sheet.Range["AF1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AF1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AG1:AI1"].Merge();
                sheet.Range["AG1"].Text = "DIRECT SUPPERIOR";
                sheet.Range["AG1"].Style.Font.IsBold = true;
                sheet.Range["AG1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AG1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AG2"].Text = "NAME";
                sheet.Range["AG2"].Style.Font.IsBold = true;
                sheet.Range["AG2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AG2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AH2"].Text = "DATE";
                sheet.Range["AH2"].Style.Font.IsBold = true;
                sheet.Range["AH2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AH2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AI2"].Text = "LEAD TIME";
                sheet.Range["AI2"].Style.Font.IsBold = true;
                sheet.Range["AI2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AI2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AJ1:AL1"].Merge();
                sheet.Range["AJ1"].Text = "Approver 1";
                sheet.Range["AJ1"].Style.Font.IsBold = true;
                sheet.Range["AJ1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AJ1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AJ2"].Text = "NAME";
                sheet.Range["AJ2"].Style.Font.IsBold = true;
                sheet.Range["AJ2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AJ2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AK2"].Text = "DATE";
                sheet.Range["AK2"].Style.Font.IsBold = true;
                sheet.Range["AK2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AK2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AL2"].Text = "LEAD TIME";
                sheet.Range["AL2"].Style.Font.IsBold = true;
                sheet.Range["AL2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AL2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AM1:AO1"].Merge();
                sheet.Range["AM1"].Text = "Approver 2";
                sheet.Range["AM1"].Style.Font.IsBold = true;
                sheet.Range["AM1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AM1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AM2"].Text = "NAME";
                sheet.Range["AM2"].Style.Font.IsBold = true;
                sheet.Range["AM2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AM2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AN2"].Text = "DATE";
                sheet.Range["AN2"].Style.Font.IsBold = true;
                sheet.Range["AN2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AN2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AO2"].Text = "LEAD TIME";
                sheet.Range["AO2"].Style.Font.IsBold = true;
                sheet.Range["AO2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AO2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AP1:AR1"].Merge();
                sheet.Range["AP1"].Text = "Approver 3";
                sheet.Range["AP1"].Style.Font.IsBold = true;
                sheet.Range["AP1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AP1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AP2"].Text = "NAME";
                sheet.Range["AP2"].Style.Font.IsBold = true;
                sheet.Range["AP2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AP2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AQ2"].Text = "DATE";
                sheet.Range["AQ2"].Style.Font.IsBold = true;
                sheet.Range["AQ2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AQ2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AR2"].Text = "LEAD TIME";
                sheet.Range["AR2"].Style.Font.IsBold = true;
                sheet.Range["AR2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AR2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AS1:AU1"].Merge();
                sheet.Range["AS1"].Text = "Approver 4";
                sheet.Range["AS1"].Style.Font.IsBold = true;
                sheet.Range["AS1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AS1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AS2"].Text = "NAME";
                sheet.Range["AS2"].Style.Font.IsBold = true;
                sheet.Range["AS2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AS2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AT2"].Text = "DATE";
                sheet.Range["AT2"].Style.Font.IsBold = true;
                sheet.Range["AT2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AT2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AU2"].Text = "LEAD TIME";
                sheet.Range["AU2"].Style.Font.IsBold = true;
                sheet.Range["AU2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AU2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AV1:AX1"].Merge();
                sheet.Range["AV1"].Text = "Approver 5";
                sheet.Range["AV1"].Style.Font.IsBold = true;
                sheet.Range["AV1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AV1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AV2"].Text = "NAME";
                sheet.Range["AV2"].Style.Font.IsBold = true;
                sheet.Range["AV2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AV2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AW2"].Text = "DATE";
                sheet.Range["AW2"].Style.Font.IsBold = true;
                sheet.Range["AW2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AW2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AX2"].Text = "LEAD TIME";
                sheet.Range["AX2"].Style.Font.IsBold = true;
                sheet.Range["AX2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AX2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AY1:BA1"].Merge();
                sheet.Range["AY1"].Text = "Approver 6";
                sheet.Range["AY1"].Style.Font.IsBold = true;
                sheet.Range["AY1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AY1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AY2"].Text = "NAME";
                sheet.Range["AY2"].Style.Font.IsBold = true;
                sheet.Range["AY2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AY2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["AZ2"].Text = "DATE";
                sheet.Range["AZ2"].Style.Font.IsBold = true;
                sheet.Range["AZ2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["AZ2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["BA2"].Text = "LEAD TIME";
                sheet.Range["BA2"].Style.Font.IsBold = true;
                sheet.Range["BA2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["BA2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["BB1:BD1"].Merge();
                sheet.Range["BB1"].Text = "Approver 7";
                sheet.Range["BB1"].Style.Font.IsBold = true;
                sheet.Range["BB1"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["BB1"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["BB2"].Text = "NAME";
                sheet.Range["BB2"].Style.Font.IsBold = true;
                sheet.Range["BB2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["BB2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["BC2"].Text = "DATE";
                sheet.Range["BC2"].Style.Font.IsBold = true;
                sheet.Range["BC2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["BC2"].Style.VerticalAlignment = VerticalAlignType.Center;

                sheet.Range["BD2"].Text = "LEAD TIME";
                sheet.Range["BD2"].Style.Font.IsBold = true;
                sheet.Range["BD2"].Style.HorizontalAlignment = HorizontalAlignType.Center;
                sheet.Range["BD2"].Style.VerticalAlignment = VerticalAlignType.Center;

                // Example of populating the Excel sheet with data
                int rowIndex = 3;
                var i = 1;
                foreach (var item in Data.ListReportPr)
                {
                    sheet.Range[rowIndex, 1].Text = i++.ToString() ?? "";
                    sheet.Range[rowIndex, 2].Text = item.PrStatus ?? "";
                    sheet.Range[rowIndex, 3].Text = item.SAPStatus ?? "";
                    sheet.Range[rowIndex, 4].Text = item.EURequestName ?? "";
                    sheet.Range[rowIndex, 5].Text = item.EUBusinessArea ?? "";
                    sheet.Range[rowIndex, 6].Text = item.PlantID ?? "";
                    sheet.Range[rowIndex, 7].Text = item.EUDepartementBranch ?? "";
                    sheet.Range[rowIndex, 8].Text = item.PurchasingGroupDescription ?? "";
                    sheet.Range[rowIndex, 9].Text = item.PurchasingOrganizationDescription ?? "";
                    sheet.Range[rowIndex, 10].Text = item.PRNumber ?? "";
                    sheet.Range[rowIndex, 11].Text = item.PrNumberSAP ?? "";
                    sheet.Range[rowIndex, 12].Text = (!string.IsNullOrEmpty(item.PrType) ? (item.PrType + " - " + item.PrTypeDescription) : "");
                    sheet.Range[rowIndex, 13].Text = item.RequestDate.ToString() ?? "";
                    sheet.Range[rowIndex, 14].Text = item.RequestName ?? "";
                    sheet.Range[rowIndex, 15].Text = item.LastApprovalDate.ToString() ?? "";
                    sheet.Range[rowIndex, 16].Text = item.Id.ToString() ?? "";
                    sheet.Range[rowIndex, 17].Text = item.MaterialGroupDescription ?? "";
                    sheet.Range[rowIndex, 18].Text = item.MM_SM_Number ?? "";
                    sheet.Range[rowIndex, 19].Text = item.DescriptionItem ?? "";
                    int quantity;
                    if (!int.TryParse(item.Quantity, out quantity))
                    {
                        quantity = 0;
                    }
                    

                    // Set the value to the cell as text
                    sheet.Range[rowIndex, 20].Text = quantity.ToString("#,##0");

                    // Set the number format for the cell
                    sheet.Range[rowIndex, 20].NumberFormat = "#,##0";
                    sheet.Range[rowIndex, 21].Text = item.UOM ?? "";
                    sheet.Range[rowIndex, 22].Text = item.Currency ?? "";
                    double unitPrice;
                    if (!double.TryParse(item.UnitPrice, out unitPrice))
                    {
                        Console.WriteLine($"Parsing failed for '{item.UnitPrice}'");
                        unitPrice = 0.0;
                    }


                    // Set the value to the cell as text
                    sheet.Range[rowIndex, 23].Text = unitPrice.ToString("#,##0.00");

                    // Set the number format for the cell
                    sheet.Range[rowIndex, 23].NumberFormat = "#,##0.00";
                    double totalPrice; // Default value if TotalPrice is null or invalid
                    if (!double.TryParse(item.TotalPrice, out totalPrice))
                    {
                        totalPrice = 0.0; // Use the parsed value if conversion is successful
                    }

                    // Set the value to the cell as text
                    sheet.Range[rowIndex, 24].Text = totalPrice.ToString("#,##0.00");

                    // Set the number format for the cell
                    sheet.Range[rowIndex, 24].NumberFormat = "#,##0.00";
                    sheet.Range[rowIndex, 25].Text = item.Nakisa ?? "";
                    sheet.Range[rowIndex, 26].Text = item.AccountAssignmentDescription ?? "";
                    sheet.Range[rowIndex, 27].Text = item.ItemCategory ?? "";
                    sheet.Range[rowIndex, 28].Text = item.ValuationClassDescription ?? "";
                    sheet.Range[rowIndex, 29].Text = item.GLAccountDescription ?? "";
                    sheet.Range[rowIndex, 30].Text = item.RTN ?? "";
                    sheet.Range[rowIndex, 31].Text = item.DeliveryAddress ?? "";
                    sheet.Range[rowIndex, 32].Text = item.SourceOfSupplyDescription ?? "";
                    sheet.Range[rowIndex, 33].Text = item.Name1 ?? "";
                    sheet.Range[rowIndex, 34].Text = item.Date1.ToString() ?? "";
                    sheet.Range[rowIndex, 35].Text = MinutesToDays(item.LeadTime1 ?? 0, 1) ?? "";
                    sheet.Range[rowIndex, 36].Text = item.Name2 ?? "";
                    sheet.Range[rowIndex, 37].Text = item.Date2.ToString() ?? "";
                    sheet.Range[rowIndex, 38].Text = MinutesToDays(item.LeadTime2 ?? 0, 1) ?? "";
                    sheet.Range[rowIndex, 39].Text = item.Name3 ?? "";
                    sheet.Range[rowIndex, 40].Text = item.Date3.ToString() ?? "";
                    sheet.Range[rowIndex, 41].Text = MinutesToDays(item.LeadTime3 ?? 0, 1) ?? "";
                    sheet.Range[rowIndex, 42].Text = item.Name4 ?? "";
                    sheet.Range[rowIndex, 43].Text = item.Date4.ToString() ?? "";
                    sheet.Range[rowIndex, 44].Text = MinutesToDays(item.LeadTime4 ?? 0, 1) ?? "";
                    sheet.Range[rowIndex, 45].Text = item.Name5 ?? "";
                    sheet.Range[rowIndex, 46].Text = item.Date5.ToString() ?? "";
                    sheet.Range[rowIndex, 47].Text = MinutesToDays(item.LeadTime5 ?? 0, 1) ?? "";
                    sheet.Range[rowIndex, 48].Text = item.Name6 ?? "";
                    sheet.Range[rowIndex, 49].Text = item.Date6.ToString() ?? "";
                    sheet.Range[rowIndex, 50].Text = MinutesToDays(item.LeadTime6 ?? 0, 1) ?? "";
                    sheet.Range[rowIndex, 51].Text = item.Name7 ?? "";
                    sheet.Range[rowIndex, 52].Text = item.Date7.ToString() ?? "";
                    sheet.Range[rowIndex, 53].Text = MinutesToDays(item.LeadTime7 ?? 0, 1) ?? "";
                    sheet.Range[rowIndex, 54].Text = item.Name8 ?? "";
                    sheet.Range[rowIndex, 55].Text = item.Date8.ToString() ?? "";
                    sheet.Range[rowIndex, 56].Text = MinutesToDays(item.LeadTime8 ?? 0, 1) ?? "";
                    rowIndex++;
                }

                // Auto-fit columns
                sheet.AllocatedRange.AutoFitColumns();

                MemoryStream stream = new MemoryStream();
                wb.SaveToStream(stream, FileFormat.Version2013);

                stream.Position = 0;
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EPR-Report.xlsx");
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }

        }

        [ActionName("GetDeptBranch")]
        public ActionResult GetDeptBranch()
        {
            try
            {
                var Data = _ReportPrService.GetDeptBranch();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetAllEmployeeSelectOptionPR")]
        public ActionResult GetAllEmployeeSelectOptionPR(int pageNumber = 0, int pageSize = 0, string search = "")
        {
            try
            {
                var Data = _serviceDataPR.GetAllEmployeeSelectOptionPR(pageNumber, pageSize, search);

                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetPurchasingGroupSelectOption")]
        public ActionResult GetPurchasingGroupSelectOption(int pageNumber = 0, int pageSize = 0, string search = "")
        {
            try
            {
                var Data = _PurchasingGroupService.GetPurchasingGroupSelectOption(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        // Addel 20260127
        [ActionName("GetGLAccountSelectOption")]
        public ActionResult GetGLAccountSelectOption(int pageNumber = 0, int pageSize = 0, string search = "")
        {
            try
            {
                var Data = _GLAccountService.GetGLAccountSelectOptionPR(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetCostCenterSelectOption")]
        public ActionResult GetCostCenterSelectOption(int pageNumber = 0, int pageSize = 0, string search = "")
        {
            try
            {
                var Data = _CostCenterService.GetCostCenterSelectOption(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        // FAIZ FERNANDA
        [System.Web.Mvc.HttpGet]
        // FAIZ FERNANDA
        [System.Web.Mvc.Route("EPR/GetBusinessAreaSelectOption")]
        public ActionResult GetBusinessAreaSelectOption(int pageNumber = 0, int pageSize = 0, string search = "")
        {
            try
            {
                var Data = _BusinessAreaService.GetBusinessAreaSelectOption(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        // FAIZ FERNANDA
        [System.Web.Mvc.HttpGet]
        // FAIZ FERNANDA
        [System.Web.Mvc.Route("EPR/GetProfitCenterSelectOption")]
        public ActionResult GetProfitCenterSelectOption(int pageNumber = 0, int pageSize = 0, string search = "")
        {
            try
            {
                var Data = _ProfitCenterService.GetProfitCenterSelectOption(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        // Fixed Vendor 20260226
        [ActionName("GetSourceOfSupplySelectOption")]
        public ActionResult GetSourceOfSupplySelectOption(string plant, string materialNumber, string purchasingOrganization, string serviceNumber)
        {
            try
            {
                var Data = _SourceOfSupplyService.GetSourceOfSupplySelectOption(plant, materialNumber, purchasingOrganization, serviceNumber);

                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetAddressPointSelectOption")]
        public ActionResult GetAddressPointSelectOption(int pageNumber = 0, int pageSize = 0, string search = "")
        {
            try
            {
                var Data = _APService.GetAddressPointSelectOption(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetMaterialNumberSelectOption")]
        public ActionResult GetMaterialNumberSelectOption(int pageNumber = 0, int pageSize = 0, string search = "", string plant = "")
        {
            try
            {
                var Data = _MaterialNumberService.GetMaterialNumberSelectOption(pageNumber, pageSize, search, plant);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult GetServiceNumberSelectOption(int pageNumber = 0, int pageSize = 0, string search = "")
        {
            try
            {
                var Data = _ServiceNumberService.GetServiceNumber(pageNumber, pageSize, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetCardReport")]
        public ActionResult GetCardReport(string createdBy = null, string deptBranch = null)
        {
            try
            {
                //var Data = _ReportPrService.GetCardReport(createdBy, deptBranch);
                var Data = _ReportPrService.GetCardReportNew(Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetSpeedoReport")]
        public ActionResult GetSpeedoReport(string createdBy = null)
        {
            try
            {
                //var Data = _ReportPrService.GetSpeedoReport(createdBy);
                var Data = _ReportPrService.GetSpeedoReportNew(Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetTrendPrThisYear")]
        public ActionResult GetTrendPRThisYear(string prStatus = null, string sapStatus = null, string createdBy = null, string deptBranch = null, string purchasingGroup = null, string businessArea = null, string plant = null, string materialGroup = null, string valuationClass = null)
        {
            try
            {
                //var Data = _ReportPrService.GetTrendPRThisYear(prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);
                var Data = _ReportPrService.GetTrendPRThisYearNew(prStatus, sapStatus, Session["Email"].ToString(), deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetTrendPrLastYear")]
        public ActionResult GetTrendPRLastYear(string prStatus = null, string sapStatus = null, string createdBy = null, string deptBranch = null, string purchasingGroup = null, string businessArea = null, string plant = null, string materialGroup = null, string valuationClass = null)
        {
            try
            {
                //var Data = _ReportPrService.GetTrendPRLastYear(prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);
                var Data = _ReportPrService.GetTrendPRLastYearNew(prStatus, sapStatus, Session["Email"].ToString(), deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        private string MinutesToDays(int min, int ep)
        {
            int totalMinutes = min * ep;
            int cd = 24 * 60;
            int ch = 60;
            int day = totalMinutes / cd;
            int hour = (totalMinutes - day * cd) / ch;
            int minute = totalMinutes - day * cd - hour * ch;

            Func<int, string> pad = n => { return n < 10 ? "0" + n : n.ToString(); };

            if (minute == 60)
            {
                hour++;
                minute = 0;
            }

            if (hour == 24)
            {
                day++;
                hour = 0;
            }

            return $"{(day > 0 ? day + (day > 1 ? " days" : " day") : "")} {(hour > 0 ? pad(hour) + (hour > 1 ? " hours" : " hour") : "")} {pad(minute) + (minute > 1 ? " minutes" : " minute")}";
        }

        private DataSet ReadExcelToDataSet(string filePath)
        {
            Workbook workbook = new Workbook();
            workbook.LoadFromFile(filePath);
            DataSet dataSet = new DataSet();

            foreach (Worksheet sheet in workbook.Worksheets)
            {
                CellRange range = sheet.Range["A2:ZZ" + sheet.LastRow.ToString()];
                DataTable dataTable = sheet.ExportDataTable(range, true);
                dataTable.TableName = sheet.Name;
                dataSet.Tables.Add(dataTable);
            }

            return dataSet;
        }

        public ActionResult ExcelImport(HttpPostedFileBase fileUpload, string employeeName, string employeeEmail, string RequestNumber)
        {
            if (fileUpload != null && fileUpload.ContentLength > 0)
            {
                var uploadFolder = Server.MapPath("~/Upload/PR");
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                var fileName = Path.GetFileName(fileUpload.FileName);
                var path = Path.Combine(uploadFolder, fileName);

                try
                {
                    fileUpload.SaveAs(path);

                    DataSet dataSet = ReadExcelToDataSet(path);
                    DataTable prHeaderTable = dataSet.Tables["PRHeader"];
                    DataTable prItemsTable = dataSet.Tables["PRItems"];
                    DataTable pRCostCenterAndGLAccountTable = dataSet.Tables["PRCostCenterAndGLAccount"];

                    DataRow prHeaderRow = prHeaderTable.Rows[0];
                    string plantId = prHeaderRow["PlantID*"]?.ToString()?.Trim();

                    if (string.IsNullOrWhiteSpace(plantId))
                    {
                        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                        return Json(new { success = false, message = "PlantID is required in PRHeader sheet" });
                    }

                    var errors = new List<ValidationError>();
                    int excelRowNumber = 3; // Excel row 3 (row 1 = description, row 2 = column names)

                    using (var context = new PRContext())
                    {
                        foreach (DataRow row in prItemsTable.Rows)
                        {
                            string materialNumber = row["MaterialNumber*"]?.ToString()?.Trim();
                            string serviceNumber = row["ServiceNumber*"]?.ToString()?.Trim();

                            if (string.IsNullOrWhiteSpace(materialNumber) && string.IsNullOrWhiteSpace(serviceNumber))
                            {
                                errors.Add(new ValidationError
                                {
                                    Sheet = "PRItems",
                                    Row = excelRowNumber,
                                    Column = "MaterialNumber/ServiceNumber",
                                    Value = "",
                                    ErrorMessage = $"Row {excelRowNumber}: Either MaterialNumber or ServiceNumber must be filled"
                                });
                            }

                            else if (!string.IsNullOrWhiteSpace(materialNumber))
                            {

                                bool exists = context.PRMaterialNumber.Any(m =>
                                    m.BWKEY == plantId &&
                                    m.MATNR == materialNumber
                                );

                                if (!exists)
                                {
                                    errors.Add(new ValidationError
                                    {
                                        Sheet = "PRItems",
                                        Row = excelRowNumber,
                                        Column = "MaterialNumber",
                                        Value = materialNumber,
                                        ErrorMessage = $"Row {excelRowNumber}: Material Number is not valid"
                                    });
                                }
                            }

                            else if (!string.IsNullOrWhiteSpace(serviceNumber))
                            {

                                bool exists = context.PRServiceNumber.Any(s =>
                                    s.ASNUM == serviceNumber
                                );

                                if (!exists)
                                {
                                    errors.Add(new ValidationError
                                    {
                                        Sheet = "PRItems",
                                        Row = excelRowNumber,
                                        Column = "ServiceNumber",
                                        Value = serviceNumber,
                                        ErrorMessage = $"Row {excelRowNumber}: Service Number is not valid"
                                    });
                                }
                            }

                            excelRowNumber++;
                        }
                    }

                   
                    if (errors.Any())
                    {
                        var csvBytes = GenerateErrorCSV(errors);
                        var csvFileName = $"PR_Validation_Errors_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

                        
                        return File(csvBytes, "text/csv", csvFileName);
                    }
                    

                    var importResult = _PRService.ImportExcelToDatabase(
                        prHeaderRow,
                        prItemsTable,
                        pRCostCenterAndGLAccountTable,
                        employeeName,
                        employeeEmail,
                        RequestNumber
                    );

                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

                    if (importResult.Code == 200)
                    {
                        return Json(new { success = true, message = importResult.Reason });
                    }
                    else
                    {
                        return Json(new { success = false, message = importResult.Reason });
                    }
                }
                catch (Exception ex)
                {
                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                    return Json(new { success = false, message = $"Error processing Excel file: {ex.Message}" });
                }
            }
            else
            {
                return Json(new { success = false, message = "No file was uploaded." });
            }
        }

        
        [ActionName("DownloadValidationErrorCSV")]
        public ActionResult DownloadValidationErrorCSV()
        {
            try
            {
                var csvBase64 = TempData["ValidationErrorCSV"] as string;
                var fileName = TempData["ValidationErrorFileName"] as string ?? "PR_Validation_Errors.csv";

                if (string.IsNullOrEmpty(csvBase64))
                {
                    return new HttpStatusCodeResult(404, "No validation error file available");
                }

                var csvBytes = Convert.FromBase64String(csvBase64);

                return File(csvBytes, "text/csv", fileName);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, $"Error downloading file: {ex.Message}");
            }
        }

        private byte[] GenerateErrorCSV(List<ValidationError> errors)
        {
            var csvContent = new StringBuilder();

            csvContent.AppendLine("Sheet,Row,Column,Value,Error Message");

            foreach (var error in errors)
            {
                string value = EscapeCSVValue(error.Value ?? "");
                string errorMessage = EscapeCSVValue(error.ErrorMessage ?? "");
                csvContent.AppendLine($"{error.Sheet},{error.Row},{error.Column},{value},{errorMessage}");
            }

            var encoding = new UTF8Encoding(true);
            return encoding.GetBytes(csvContent.ToString());
        }

        private string EscapeCSVValue(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;

            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }

            return value;
        }

        private class ValidationError
        {
            public string Sheet { get; set; }
            public int Row { get; set; }
            public string Column { get; set; }
            public string Value { get; set; }
            public string ErrorMessage { get; set; }
        }

        [ActionName("GetBusinessArea")]
        public ActionResult GetBusinessArea(string search = "")
        {
            try
            {
                var Data = _ReportPrService.GetBusinessArea(search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetValuation")]
        public ActionResult GetValuation(string search = "")
        {
            try
            {
                var Data = _ReportPrService.GetValuation(search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetPRItemDist")]
        public ActionResult GetPRItemDist(long prItemId)
        {
            try
            {
                var Data = _serviceDataPR.GetPRItemDist(prItemId);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        //PIR 20260225
        [ActionName("GetPIRSelectOption")]
        public ActionResult GetPIRSelectOption(string materialNumber = "", string materialGroup = "", string purchasingOrganization = "", string sourceOfSupply = "")
        {
            try
            {
                var Data = _PIRService.GetPIRSelectOption(materialNumber, materialGroup, purchasingOrganization, sourceOfSupply);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        //Tambah Tender Code
        [ActionName("GetSCTenderCodeSelectOption")]
        public ActionResult GetSCTenderCodeSelectOption(string plant = "", string serviceNumber = "", string purchasingOrganization = "", string sourceOfSupply = "")
        {
            try
            {
                var Data = _SCTenderCodeService.GetSCTenderCodeSelectOption(plant, serviceNumber, purchasingOrganization, sourceOfSupply);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesPR()
                    {
                        Error = false,
                        Message = "OK",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesPR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }




    }
}
