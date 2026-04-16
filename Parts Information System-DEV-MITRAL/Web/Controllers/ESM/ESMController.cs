using App.Data.Domain.ESM;
using App.Data.Domain.MM;
using App.Service.MM;
using App.Service.ESM;
using App.Service.EMP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using App.Data.DTO.EMP;
using System.Web.Http;
using App.Data.BodyRequest;
using System.Web.ModelBinding;
using ActionNameAttribute = System.Web.Http.ActionNameAttribute;
using App.Service.PR;
using GeneralResponses = App.Data.Domain.MM.GeneralResponses;
using App.Data;
using App.Data.DTO.SM;
using App.Data.DTO.MM.EnumDTO;
using App.Data.DTO.MM.MMRequestDTO;
using App.Data.DTO.MM;

namespace App.Web.Controllers.ESM
{
    public partial class ESMController : App.Framework.Mvc.BaseController
    {
        Service.ESM.SMMaterialTypeService _MaterialTypeService = new Service.ESM.SMMaterialTypeService();
        EMPService _EmployeeService = new EMPService();
        Service.MM.SAPService _SAPService = new Service.MM.SAPService();
        SMService _SMService = new SMService();
        SMMasterService _masterService  = new SMMasterService();
        ClassConfig _config = new ClassConfig();

        public ActionResult Index()
        {
            return View();
        }

        [ActionName("GetMaterialTypeTrading")]
        public ActionResult GetMaterialTypeTrading()
        {
            try
            {
                var Data = _MaterialTypeService.GetMaterialTypeTrading();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetMaterialTypeNonTrading")]
        public ActionResult GetMaterialTypeNonTrading()
        {
            try
            {
                var Data = _MaterialTypeService.GetMaterialTypeNonTrading();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [System.Web.Http.ActionName("GetMMItemCategoryGroup")]
        public ActionResult GetMMItemCategoryGroup()
        {
            try
            {
                var Data = _MaterialTypeService.GetItemCategoryGroup();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetMMPlant")]
        public ActionResult GetMMPlant()
        {
            try
            {
                var Data = _MaterialTypeService.GetMMPlant();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("SearchSKA1")]
        public ActionResult SearchSKA1([QueryString] string Query)
        {
            try
            {
                var Data = _SMService.SearchSKA1(Query);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetSKA1")]
        public ActionResult GetSKA1()
        {
            try
            {
                var Data = _SMService.GetSKA1();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetSMDetailForEdit")]
        public ActionResult GetSMDetailForEdit([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _SMService.GetSMDetailForEdit(RequestNumber);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        //[ActionName("CheckSAPConnection")]
        //public ActionResult CheckSAPConnection()
        //{
        //    try
        //    {
        //        var Data = _SMService.CheckSAPConnection();
        //        if (Data.Error == true)
        //        {
        //            var Return = new GeneralResponses()
        //            {
        //                Error = true,
        //                Message = "Error",
        //                Data = Data

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            var Return = new GeneralResponses()
        //            {
        //                Error = false,
        //                Message = "OK",
        //                Data = Data
        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralResponses()
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        };
        //        return Json(Return, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [ActionName("GetT024")]
        public ActionResult GetT024()
        {
            try
            {
                var Data = _SAPService.GetT024();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SearchT024")]
        public ActionResult SearchT024([QueryString] string Query)
        {
            try
            {
                var Data = _SAPService.SearchT024(Query);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetMARA")]
        public ActionResult GetMara()
        {
            try
            {
                var Data = _SAPService.GeTMARA();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SearchMARA")]
        public ActionResult SearchMara([QueryString] string Query)
        {
            try
            {
                var Data = _SAPService.SearchMARA(Query);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetServiceNumber")]
        public ActionResult GetServiceNumber()
        {
            try
            {
                var Data = _masterService.GetServiceGroup();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }


        [ActionName("GetT023NonTrading")]
        public ActionResult GetT023NonTrading()
        {
            try
            {
                var Data = _masterService.GetServiceGroup();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetT023Trading")]
        public ActionResult GetT023Trading()
        {
            try
            {
                var Data = _SAPService.GeTT023Trading();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("CheckAvailabilitySMNew")]
        public ActionResult CheckAvailabilitySMNew([QueryString] string Descriptions)
        {
            try
            {
                //var Data = _SAPService.GetAvailabilitySM(Descriptions);
                var Data = _SMService.GetAvailabilitySMNew(Descriptions);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("CheckSAP")]
        public ActionResult CheckSAP([QueryString] string Query)
        {
            try
            {
                var Data = _SMService.CheckAvailabilitySAP(Query);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var X = "";
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                }; //s
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SMUpload")]
        public ActionResult SMUpload([FromBody] UploadModel Entity)
        {
            try
            {
                var Uploads = _SMService.Upload(Entity);
                if (Uploads.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = Uploads.Message
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = false,
                        Message = Uploads.Message,
                        Data = Uploads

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

        [ActionName("CreateSMNonTrading")]
        public ActionResult CreateSMNonTrading([FromBody] RequestSM Entity)
        {
            try
            {
                var Data = _SMService.CreateSMNonTrading(Entity);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }


        [ActionName("GetSMRequestNonTrading")]
        public ActionResult GetSMRequestNonTrading()
        {
            try
            {
                var Data = _SMService.GetSMRequestNonTrading(Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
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
                var Return = new Data.Domain.ESM.GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetSMRequestNonCompleted")]
        public ActionResult GetSMRequestNonCompleted()
        {
            try
            {
                var Data = _SMService.GetSMRequestNonCompleted(Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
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
                var Return = new Data.Domain.ESM.GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetSMRequestCompleted")]
        public ActionResult GetSMRequestCompleted()
        {
            try
            {
                var Data = _SMService.GetSMRequestCompleted(Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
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
                var Return = new Data.Domain.ESM.GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetSMReport")]
        public ActionResult GetSMReport([FromBody] SMReportFilterDTO Entity)
        {
            //string JenisSM = "Non Trading";

            try
            {
                var DataEntity = new SMReportFilterDTO()
                {
                    StartDate = Entity.StartDate,

                    EndDate = Entity.EndDate,
                    PlantCode = Entity.PlantCode,
                    ServiceCategory = Entity.ServiceCategory,
                    SMStatus = Entity.SMStatus,
                    StatusWorkflow = Entity.StatusWorkflow,
                    Purchasing = Entity.Purchasing,
                    ServiceGroup = Entity.ServiceGroup,
                    UOM = Entity.UOM,
                    Valuation = Entity.Valuation,
                    GL = Entity.GL,
                    ServiceDescription = Entity.ServiceDescription
                };

                var Data = _SMService.GetSMRequest(Session["Email"].ToString(), Entity);
                if (Data.Error == true)
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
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
                var Return = new Data.Domain.ESM.GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetSMReqTrend")]
        public ActionResult GetSMReqTrend([FromBody] SMReportFilterDTO Entity)
        {
            //string JenisSM = "Non Trading";

            try
            {
                var DataEntity = new SMReportFilterDTO()
                {
                    StartDate = Entity.StartDate,

                    EndDate = Entity.EndDate,
                    PlantCode = Entity.PlantCode,
                    ServiceCategory = Entity.ServiceCategory,
                    SMStatus = Entity.SMStatus,
                    StatusWorkflow = Entity.StatusWorkflow,
                    Purchasing = Entity.Purchasing,
                    ServiceGroup = Entity.ServiceGroup,
                    UOM = Entity.UOM,
                    Valuation = Entity.Valuation,
                    GL = Entity.GL,
                    ServiceDescription = Entity.ServiceDescription
                };

                if (String.IsNullOrEmpty(Session["Email"].ToString()))
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Your session has ended, please log off and then log in and try again.",

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }

                var Data = _SMService.GetSMTrend(Session["Email"].ToString(), Entity);
                if (Data.Error == true)
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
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
                var Return = new Data.Domain.ESM.GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }


        [ActionName("GetSMDashboard")]
        public ActionResult GetSMDashboard()
        {
            try
            {
                if(String.IsNullOrEmpty(Session["Email"].ToString()))
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Your session has ended, please log off and then log in and try again.",

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }

                var Data = _SMService.GetSMDashboardInfo2(Session["Email"].ToString());

                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }    

        [ActionName("SoftDeleteSM")]
        public ActionResult SoftDeleteSM([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _SMService.SoftDeleteSM(RequestNumber, Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("Disposisi")]
        public ActionResult Disposisi([QueryString] string EmailDispo, [QueryString] string RequestNumber, [QueryString] string Reason)
        {
            try
            {
                var Data = _SMService.Disposisi(EmailDispo, Session["Email"].ToString(), RequestNumber, Reason);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetSMWorkflowLog")]
        public ActionResult GetSMWorkflowLog([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _SMService.ViewWorkflowLogSM(RequestNumber);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("Reject")]
        public ActionResult Reject([QueryString] string RequestNumber, [QueryString] string Reason)
        {
            try
            {
                var Data = _SMService.Reject(RequestNumber, Session["Email"].ToString(), Reason);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("Approve")]
        public ActionResult Approve([QueryString] string RequestNumber, [QueryString] string Reason)
        {
            try
            {
                var Data = _SMService.Approve(RequestNumber, Session["Email"].ToString(), Reason);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("CreateDraft")]
        public ActionResult CreateDraft([FromBody] RequestSM Entity)
        {
            try
            {
                var Data = _SMService.CreateDraft(Entity);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetSMRequestForApprover")]
        public ActionResult GetSMRequestForApprover()
        {
            try
            {
                var Data = _SMService.GetSMRequestForApprover(Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetAcct")]
        public ActionResult GetAcct()
        {
            try
            {
                var Data = _SAPService.GetAcctAssmtGrpMat();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetCEPC")]
        public ActionResult GetCEPC()
        {
            try
            {
                var Data = _SAPService.GetCEPC();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetESKN")]
        public ActionResult GetESKN()
        {
            try
            {
                var Data = _SAPService.GetESKN();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SoftDeleteMMRequest")]
        public ActionResult SoftDeleteMMRequest([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _SMService.SoftDeleteMMRequest(RequestNumber, Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetRequestNumber")]
        public ActionResult GetRequestNumber()
        {
            try
            {
                var Data = _SMService.GetRequestNumber();
                if (Data.Error == true)
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new Data.Domain.ESM.GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }


        [ActionName("GetVCT025T")]
        public ActionResult GetVCT025T()
        {
            try
            {
                var Data = _SMService.GetVCT025T();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetVCGL")]
        public ActionResult GetVCGL()
        {
            try
            {
                var Data = _masterService.GetVCGL();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("LoadGl")]
        public ActionResult LoadGl([QueryString] string valuationClass)
        {
            try
            {
                var Data = _SMService.GetSKAT(valuationClass);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetT006")]
        public ActionResult GetT006()
        {
            try
            {
                var Data = _SAPService.GetT006();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetLFA1")]
        public ActionResult GetLFA1()
        {
            try
            {
                var Data = _SAPService.GetLFA1();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetT137")]
        public ActionResult GetT137()
        {
            try
            {
                var Data = _SMService.LoadT137();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetT001W")]
        public ActionResult GetT001W()
        {
            try
            {
                var Data = _SAPService.GetT001W();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SearchT001W")]
        public ActionResult SearchT001W([QueryString] string Query)
        {
            try
            {
                var Data = _SAPService.SearchT001W(Query);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetMaterialCategory")]
        public ActionResult GetMaterialCategory()
        {
            try
            {
                var Data = _MaterialTypeService.GetMaterialCategory();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetEmployeeLogon")]
        public ActionResult GetEmployeeLogon()
        {
            try
            {
                var Data = _SMService.NewGetEmployeeLogon(Session["Email"].ToString());


                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetSMDetail")]
        public ActionResult GetSMDetail([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _SMService.GetSMDetail(RequestNumber, Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("UpdateSMReqSubmit")]
        public ActionResult UpdateSMReqSubmit(RequestSM Entity)
        {
            try
            {
                var Data = _SMService.UpdateSMRequestSubmit(Entity);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("UpdateSMReqSubmitNonTradingApproval")]
        public ActionResult UpdateSMReqSubmitNonTradingApproval(RequestSMNonTrading Entity)
        {
            try
            {
                var Data = _SMService.UpdateSMRequestSubmitNonTradingApproval(Entity, Session["Email"].ToString(), Entity.EmailSourcing);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = false,
                        Message = "The Request Has Been Approved Successfully",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetWorkflowLog")]
        public ActionResult GetWorkflowLog([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _SMService.GetWorkflowLog(RequestNumber);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("UpdateSMReqDraft")]
        public ActionResult UpdateSMReqDraft(RequestSM Entity)
        {
            try
            {
                var Data = _SMService.UpdateSMRequestDraft(Entity);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("DirectToBuyerSCCP")]
        public ActionResult DirectToBuyerSCCP(string RequestNumber, string Reason)
        {
            try
            {
                var Data = _SMService.DirectToBuyerSCCP(RequestNumber, Session["Email"].ToString(), Reason);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("UpdateSMReqDirectToBuyerSCCP")]
        public ActionResult UpdateSMReqDirectToBuyerSCCP(RequestSM Entity)
        {
            try
            {
                //var Data = _SMService.UpdateSMRequestDirectToBuyerSCCP(Entity, Session["Email"].ToString(), Reason);
                var Data = _SMService.PreModifySMRequest(Entity, Session["Email"].ToString());

                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("ValidationDeletion")]
        public ActionResult ValidationDeletion([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _SMService.ValidationDeletion(RequestNumber, Session["Email"].ToString());
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("Deletion")]
        public ActionResult Deletion([FromBody] DeletionRequestDTO Entity)
        {
            try
            {
                var Data = _SMService.DeletionSubmit(Entity.RequestNumber, Session["Email"].ToString(), Entity.Reason, Entity.Status);
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }


        [ActionName("DeletionNonRequest")]
        public ActionResult DeletionNonRequest([FromBody] RequestDeletionNonRequest Entity)
        {
            try
            {
                var Data = _SMService.DeletionNonRequest(Entity.SAPMMNumber, Entity.Reason, Session["Email"].ToString());
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetSMDeletionNonRequest")]
        public ActionResult GetSMDeletionNonRequest()
        {
            try
            {
                var Data = _SMService.GetDeletionNonRequest(Session["Email"].ToString());
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }


        [ActionName("GetDetailSAPReq")]
        public ActionResult GetDetailSAPReq([FromBody] String SMSAPReqNo)
        {
            try
            {
                var GetData = _SMService.GetReqSAP(SMSAPReqNo);
                if (GetData.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = GetData
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = GetData
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("ApproveNonRequest")]
        public ActionResult ApproveNonRequest([FromBody] RejectRequestNonRequestDTO Entity)
        {
            try
            {
                var Data = _SMService.ApproveNonRequest(Entity, Session["Email"].ToString());
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("RejectNonRequest")]
        public ActionResult RejectNonRequest([FromBody] RejectRequestNonRequestDTO Entity)
        {
            try
            {
                var Data = _SMService.RejectNonRequest(Entity, Session["Email"].ToString());
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SAPSubmitDraftReq")]
        public ActionResult SAPSubmitDraftReq([FromBody] SAPModifyRequestDTO Entity)
        {
            try
            {
                var Data = _SMService.SAPModifySaveDraftReq(Entity, Session["Email"].ToString());
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("ViewSAPModify")]
        public ActionResult ViewSAPModify()
        {
            try
            {
                var Data = _SMService.ViewSAPModify(Session["Email"].ToString());
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }


        [ActionName("SAPModifyValidation")]
        public ActionResult SAPModifyValidation([FromBody] SAPModifyRequestDTO Entity)
        {
            try
            {//s
                var GetData = _SMService.CheckValidationSAPModify(Entity);
                if (GetData.Error == _config.IsTrue())
                {
                    if (GetData.Code == 500)
                    {
                        var Return = new GeneralResponses()
                        {
                            Error = _config.IsTrue(),
                            Message = _config.Error(),
                            Data = GetData
                        };
                        return Json(Return, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        var Return = new GeneralResponses()
                        {
                            Error = _config.IsTrue(),
                            Message = _config.Error(),
                            Data = GetData
                        };
                        return Json(Return, JsonRequestBehavior.AllowGet);

                    }

                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = GetData
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }



        [ActionName("GetSMNonRequestDetailForEdit")]
        public ActionResult GetSMNonRequestDetailForEdit([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _SMService.GetSMNonRequestDetailForEdit(RequestNumber);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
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
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SAPSubmtiModify")]
        public ActionResult SAPSubmtiModify([FromBody] SAPModifyRequestDTO Entity)
        {
            try
            {
                var GetData = _SMService.SAPSubmtiModify(Entity, Session["Email"].ToString());
                if (GetData.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = GetData
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = GetData
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("UpdateServiceGroup")]
        public ActionResult UpdateServiceGroup(RequestSMNonTrading Entity)
        {
            try
            {
                var Data = _SMService.UpdateServiceGroup(Entity, Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = false,
                        Message = "The Request Has Been Approved Successfully",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("LoadServiceGroupLongDesc")]
        public ActionResult LoadServiceGroupLongDesc(RequestSMNonTrading Entity)
        {
            try
            {
                var Data = _masterService.LoadServiceGroupLongDesc();
                if (Data.Error == true)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = false,
                        Message = "The Request Has Been Approved Successfully",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SLACreate")]
        public ActionResult SLACreate([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _SMService.SLALogicCreateNew(RequestNumber);
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = "Server failure has occurred, Please Contact Administrator " + ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SLADeletionView")]
        public ActionResult SLADeletionView([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _SMService.SLAView(RequestNumber);
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = "Server failure has occurred, Please Contact Administrator " + ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SAPModifyRemoveDraft")]
        public ActionResult SAPModifyRemoveDraft([FromBody] SAPModifyRemoveDTO Entity)
        {
            try
            {
                var Data = _SMService.SAPModifyRemoveDraft(Entity.MATNR);
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("SLASAPDeletionView")]
        public ActionResult SLASAPDeletionView([FromBody] RequestSAPSLA Entity)
        {
            try
            {
                var Data = _SMService.GETSAPSLALog(Entity);
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = "Server failure has occurred, Please Contact Administrator " + ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

    }



}