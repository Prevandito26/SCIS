using App.Data.Domain.MM;
using App.Service.MM;
using App.Service.EMP;
using System.Configuration;
using System.Web.Security;
using System.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using App.Data.DTO.EMP;
using System.Web.Http;
using App.Data.BodyRequest;
using ActionNameAttribute = System.Web.Http.ActionNameAttribute;
using System.Web.ModelBinding;
using NPOI.OpenXmlFormats.Spreadsheet;
using App.Data.DTO.MM;
using App.Data.DTO.MM.MMRequestDTO;
using App.Data.DTO.MM.EnumDTO;

namespace App.Web.Controllers.EMM
{
    public partial class EMMController : App.Framework.Mvc.BaseController
    {
        MaterialTypeService _MaterialTypeService = new MaterialTypeService();
        EMPService _EmployeeService= new EMPService();
        SAPService _SAPService = new SAPService();
        MMService _MMService = new MMService();
        ClassConfig _config = new ClassConfig();
        public ActionResult Index()
        {
            return View();
        }


        [ActionName("SAPSubmitDraftReq")]
        public ActionResult SAPSubmitDraftReq([FromBody] SAPModifyRequestDTO Entity)
        {
            try
            {
                var Data = _MMService.SAPModifySaveDraftReq(Entity, Session["Email"].ToString());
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
                var Data = _MMService.ViewSAPModify2(Session["Email"].ToString());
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
        [ActionName("SAPModifyRemoveDraft")]
        public ActionResult SAPModifyRemoveDraft([FromBody] SAPModifyRemoveDTO Entity)
        {
            try
            {
                var Data = _MMService.SAPModifyRemoveDraft(Entity.MATNR,Entity.BWKEY);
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
        [ActionName("GetMaterialTypeTrading")]
        public ActionResult GetMaterialTypeTrading()
        {
            try
            {
                var Data = _MaterialTypeService.GetMaterialTypeTrading();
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

        [ActionName("GetMaterialTypeNonTrading")]
        public ActionResult GetMaterialTypeNonTrading()
        {
            try
            {
                var Data = _MaterialTypeService.GetMaterialTypeNonTrading();
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data = Data

                    };
                    return  Json(Return, JsonRequestBehavior.AllowGet);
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
        [System.Web.Http.ActionName("GetMMItemCategoryGroup")]
        public ActionResult GetMMItemCategoryGroup()
        {
            try
            {
                var Data = _MaterialTypeService.GetItemCategoryGroup();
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
        [ActionName("SearchSKA1")]
        public ActionResult SearchSKA1([QueryString]string Query)
        {
            try
            {
                var Data = _MMService.SearchSKA1(Query);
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

        [ActionName("GetSKA1")]
        public ActionResult GetSKA1()
        {
            try
            {
                var Data = _MMService.GetSKA1();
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
        [ActionName("GetMMDetailForEdit")]
        public ActionResult GetMMDetailForEdit([QueryString]string RequestNumber)
        {
            try
            {

                var Data = _MMService.GetMMDetailForEdit(RequestNumber);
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

        [ActionName("GetModifiedData")]
        public ActionResult GetModifiedData([QueryString] string RequestNumber)
        {
            try
            {

                var Data = _MMService.GetDataModified(RequestNumber);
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

        [ActionName("UpdateMMReqSubmitTradingApproval")]
        public ActionResult UpdateMMReqSubmitTradingApproval(RequestMMTrading Entity)
        {
            try
            {
                var Data = _MMService.UpdateMMRequestSubmitTradingApproval(Entity, Session["Email"].ToString());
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

       

        [ActionName("UpdateMMReqSubmitNonTrading")]
        public ActionResult UpdateMMReqSubmitNonTrading(RequestMMNonTrading Entity)
        {
            try
            {
                var Data = _MMService.UpdateMMRequestSubmitNonTrading(Entity);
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



        [ActionName("UpdateMMReqSubmitTrading")]
        public ActionResult UpdateMMReqSubmitTrading(RequestMMTrading Entity)
        {
            try
            {
                var Data = _MMService.UpdateMMRequestSubmitTrading(Entity);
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

        [ActionName("ValidasiEditDelete")]
        public ActionResult ValidasiEditDelete([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _MMService.ValidasiEdit(RequestNumber, Session["Email"].ToString());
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


        [ActionName("GetMMWorkflowConfig")]
        public ActionResult GetMMWorkflowConfig()
        {
            try
            {
                var Data = _MMService.GetMMWorkflowConfigService(Session["Email"].ToString().Trim());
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

        [ActionName("CheckAuth")]
        public ActionResult CheckAuth()
        {
            try
            {
                var Data = _MMService.CheckAuth(Session["Email"].ToString().Trim());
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

        [ActionName("UpdateMMWFRole")]
        public ActionResult UpdateMMWFRole([QueryString] string EmployeeID, [QueryString]string WorkflowRole, [QueryString] string Requestor)
        {
            try
            {
                var Data = _MMService.UpdateMMWFRole(Convert.ToInt32(EmployeeID),WorkflowRole,Requestor);
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error() +" " +Data.Message,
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
        [ActionName("CheckSAPConnection")]
        public ActionResult CheckSAPConnection()
        {
            try
            {

                //var Data = _MMService.CheckSAPConnection();
                var Data = _MMService.CheckURL();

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

                [ActionName("UpdateMMReqSubmitNonTradingApproval")]
        public ActionResult UpdateMMReqSubmitNonTradingApproval(RequestMMNonTrading Entity)
        {
            try
            {
                var Data = _MMService.UpdateMMRequestSubmitNonTradingApproval(Entity, Session["Email"].ToString(),Entity.EmailSourcing);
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

        [ActionName("UpdateMMReqDraftTrading")]
        public ActionResult UpdateMMReqDraftTrading([FromBody] RequestMMTrading Entity)
        {
            try
            {
                var Data = _MMService.UpdateMMRequestDraftTrading(Entity);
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

        [ActionName("UpdateMMReqDraftNonTrading")]
        public ActionResult UpdateMMReqDraftNonTrading(RequestMMNonTrading Entity)
        {
            try
            {
                var Data = _MMService.UpdateMMRequestDraftNonTrading(Entity);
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

        [ActionName("GetT024")]
        public ActionResult GetT024()
        {
            try
            {
                var Data = _SAPService.GetT024();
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

        [ActionName("SearchT024")]
        public ActionResult SearchT024([QueryString] string Query)
        {
            try
            {
                var Data = _SAPService.SearchT024(Query);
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

        [ActionName("GetMARA")]
        public ActionResult GetMara()
        {
            try
            {
                var Data = _SAPService.GeTMARA();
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

        [ActionName("SearchMARA")]
        public ActionResult SearchMara([QueryString]string Query)
        {
            try
            {
                var Data = _SAPService.SearchMARA(Query);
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


        [ActionName("GetWorkflowLog")]
        public ActionResult GetWorkflowLog([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _MMService.GetWorkflowLog(RequestNumber);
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

        [ActionName("GetWorkflowLogSAP")]
        public ActionResult GetWorkflowLogSAP([QueryString] string RequestNumber, [QueryString] string Plant)
        {
            try
            {
                var Data = _MMService.GetWorkflowLogSAP(RequestNumber,Plant);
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

        [ActionName("GetT023NonTrading")]
        public ActionResult GetT023NonTrading()
        {
            try
            {
                var Data = _SAPService.GeTT023NonTrading();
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

        [ActionName("GetMatGroupNonTrading")]
        public ActionResult GetMatGroupNonTrading([QueryString] string ValuationClass)
        {
            try
            {
                var Data = _SAPService.GetMatGroupNonTrading(ValuationClass);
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

        [ActionName("GetGLFromValuation")]
        public ActionResult GetGLFromValuation([QueryString] string BKLAS)
        {
            try
            {
                var Data = _MMService.GetGLFromValuation(BKLAS);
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

        [ActionName("GetHierarkiMM")]
        public ActionResult GetHierarkiMM()
        {
            try
            {
                var Data = _MMService.GetHierarkiMM(Session["Email"].ToString().Trim());
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error()+" "+Data.Message,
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
        [ActionName("GetT023Trading")]
        public ActionResult GetT023Trading()
        {
            try
            {
                var Data = _SAPService.GeTT023Trading();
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

    

        [ActionName("CheckSAP")]
        public ActionResult CheckSAP([QueryString]string Query)
        {
            try
            {
                var Data = _MMService.CheckAvailabilitySAP(Query);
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
                var X = "";
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message + "" + ex.InnerException
                }; //s
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("MMUpload")]
        public ActionResult MMUpload([FromBody] UploadModel Entity )
        {
            try
            {
                var Uploads = _MMService.Upload(Entity);
                if(Uploads.Code==(int)EnumConfig.BadRequest || Uploads.Code==(int)EnumConfig.ErrorServer)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = Uploads.Message,
                        Data=Uploads
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = Uploads.Message,
                        Data=Uploads
                    
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch(Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

            [ActionName("CreateMMNonTrading")]
        public ActionResult CreateMMNonTrading([FromBody] RequestMMNonTrading Entity)
        {
            try
            {
                var Data = _MMService.CreateMMNonTrading(Entity);
                if (Data.Code== (int)EnumConfig.BadRequest || Data.Code== (int)EnumConfig.ErrorServer)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error()+" " + Data.Message,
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
        [ActionName("CreateMMTrading")]
        public ActionResult CreateMMTrading([FromBody] RequestMMTrading Entity)
        {
            try
            {
                var Data = _MMService.CreateMMTradingNewVer(Entity);
                if (Data.Code == (int)EnumConfig.BadRequest || Data.Code == (int)EnumConfig.ErrorServer)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error() + " " + Data.Message,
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
        //Get Email From Cookies
        public string GetEmail()
        {

         string _url = (System.Web.HttpContext.Current.Request.Url == null ? "" : System.Web.HttpContext.Current.Request.Url.Authority).ToLower().Replace(":", "");
            string defCookieName = "trakindo__pis_" + _url + "_" + DateTime.Today.ToString("yyyyMM");


            if (Session["Email"].ToString() == null)
            {
                FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(System.Web.HttpContext.Current.Request.Cookies[defCookieName].Value);
                string userInfo = ticket.UserData;

                // get custom principal value from cookies
                string[] ui = userInfo.Split(new char[] { ';' });
                var email = ui[5];
               return email.Trim();
            }
            else
            {
                return Session["Email"].ToString().Trim();
            }
        }

        [ActionName("GetMMRequestrading")]
        public ActionResult GetMMRequestrading()
        {
            string Email = "";
            try
            {


                var Data = _MMService.GetMMRequestNonTradingSP(Session["Email"].ToString(), _config.TipeMM().Where(es => es.Id == 2).FirstOrDefault().Tipe);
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

        [ActionName("GetMMRequestNonTrading")]
        public ActionResult GetMMRequestNonTrading()
        {
            string Email = "";
            try
            {


                var Data = _MMService.GetMMRequestNonTradingSP(Session["Email"].ToString(), _config.TipeMM().Where(es => es.Id == 1).FirstOrDefault().Tipe);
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

        [ActionName("GetMMDeletionNonRequest")]
        public ActionResult GetMMDeletionNonRequest()
        {
            try
            {
                var Data = _MMService.GetDeletionNonRequest(Session["Email"].ToString());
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

        [ActionName("SkipApprovalToBuyerSCCP")]
        public ActionResult SkipApprovalToBuyerSCCP(string RequestNumber,string Reason)
        {
            string Email = "";
            try
            {


                var Data = _MMService.SkipApprovalToBuyerSCCP(RequestNumber, Session["Email"].ToString(), Reason);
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
        [ActionName("GetMMRequestDeletionNonTrading")]
        public ActionResult GetMMRequestDeletionNonTrading()
        {
            try
            {
                var Data = _MMService.GetMMRequestDeletionNonTradingSP(Session["Email"].ToString(), _config.TipeMM().Where(es => es.Id == 0).FirstOrDefault().Tipe);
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

        [ActionName("ValidationDeletion")]
        public ActionResult ValidationDeletion([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _MMService.ValidationDeletion(RequestNumber,Session["Email"].ToString());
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

        [ActionName("CheckAvailabilityMMNew")]
        public ActionResult CheckAvailabilityMMNew([QueryString]string Descriptions)
        {
            try
            {
                var Data = _SAPService.GetNewAvailabilityMM(Descriptions);

                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = "There is a Failure While Read The Inputed Value, Please Use Another Data",
                        Data = Data

                    };                   
                    //return Json(Return, JsonRequestBehavior.AllowGet);
                    var dataJson = Json(Return, JsonRequestBehavior.AllowGet);
                    dataJson.MaxJsonLength = Int32.MaxValue;
                    return dataJson;
                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data = Data
                    };
                    //return Json(Return, JsonRequestBehavior.AllowGet);
                    var dataJson = Json(Return, JsonRequestBehavior.AllowGet);
                    dataJson.MaxJsonLength = Int32.MaxValue;
                    return dataJson;

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponses()
                {
                    Error = _config.IsTrue(),
                    Message = "Server failure has occurred, Please Contact Administrator " +ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }


        [ActionName("GetMMReport")]
        public ActionResult GetMMReport([FromBody] MMReportFilterDTO Entity)
        {
            //string JenisSM = "Non Trading";

            try
            {
                var DataEntity = new MMReportFilterDTO()
                {
                    StartDate = Entity.StartDate,

                    EndDate = Entity.EndDate,
                    PlantCode = Entity.PlantCode,
                    MaterialCategory = Entity.MaterialCategory,
                    MMStatus = Entity.MMStatus,
                    StatusWorkflow = Entity.StatusWorkflow,
                    Purchasing = Entity.Purchasing,
                    MaterialGroup = Entity.MaterialGroup,
                    UOM = Entity.UOM,
                    Valuation = Entity.Valuation,
                    GL = Entity.GL,
                    MaterialDescription = Entity.MaterialDescription
                };

                var Data = _MMService.GetMMRequest(Session["Email"].ToString(), Entity);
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

        [ActionName("GetNewMMReport")]
        public ActionResult GetNewMMReport([FromBody] ReportRequestDTO Entity)
        {
            try
            {
                var Data = _MMService.GetNewMMReport(Entity, Session["Email"].ToString());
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

        [ActionName("GetMMRequestsForReport")]
        public ActionResult GetMMRequestsForReport([FromBody] ReportRequestDTO Entity)
        {
            try
            {
                var Data = _MMService.GetMMRequestForReport(Entity, Session["Email"].ToString());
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

        [ActionName("GetNewExcelMMReport")]
        public ActionResult GetNewExcelMMReport([FromBody] ReportRequestDTO Entity)
        {
            try
            {


                var Data = _MMService.GetNewExcelMMReport(Entity, Session["Email"].ToString());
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

        [ActionName("GetCountDashboardReport")]
        public ActionResult GetCountDashboardReport()
        {
            try
            {


                var Data = _MMService.CountForDashboard(Session["Email"].ToString());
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

        [ActionName("GetGuidancePath")]
        public ActionResult GetGuidancePath()
        {
            try
            {


                var Data = _MMService.GetPathGuidance();
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error()
                        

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

        [ActionName("SearchingMMReports")]
        public ActionResult SearchingMMReports([FromBody] ReportRequestDTO Entity)
        {
            try
            {


                var Data = _MMService.GetNewMMReport(Entity, Session["Email"].ToString());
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

        [ActionName("GetMMReportConvertToExcel")]
        public ActionResult GetMMReportConvertToExcel([FromBody] ReportRequestDTO Entity)
        {
            try
            {
                var DataEntity = new ReportRequestDTO()
                {
                    StartDate = Entity.StartDate,

                    EndDate = Entity.EndDate,
                    PlantCode = Entity.PlantCode,
                    MaterialCategory = Entity.MaterialCategory,
                    MMStatus = Entity.MMStatus,
                    StatusWorkflow = Entity.StatusWorkflow,
                    Purchasing = Entity.Purchasing,
                    MaterialGroup = Entity.MaterialGroup,
                    UOM = Entity.UOM,
                    Valuation = Entity.Valuation,
                    GL = Entity.GL,
                    MaterialDescription = Entity.MaterialDescription
                };

                var Data = _MMService.GetMMReportConvertToExcel(DataEntity, Session["Email"].ToString());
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

        [ActionName("SLACreate")]
        public ActionResult SLACreate([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _MMService.SLALogicCreateNew(RequestNumber);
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
                var Data = _MMService.SLAView(RequestNumber);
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



        [ActionName("SLASAPDeletionView")]
        public ActionResult SLASAPDeletionView([FromBody] RequestSAPSLA Entity)
        {
            try
            {
                var Data = _MMService.GETSAPSLALog(Entity);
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

        [ActionName("GetMMRequestTrading")]
        public ActionResult GetMMRequestTrading()
        {
            try
            {
                var Data = _MMService.GetMMRequestTradingSP(Session["Email"].ToString(),"Trading");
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

        [ActionName("GetMMRequestForApproverTrading")]
        public ActionResult GetMMRequestForApproverTrading()
        {
            try
            {
                var Data = _MMService.GetMMRequestForApproverTrading(Session["Email"].ToString());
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

        [ActionName("ModifyValidation")]
        public ActionResult ModifyValidation([QueryString] string RequestNumber)
        {
            try
            {
                var GetData = _MMService.Modifyvalidation(RequestNumber, Session["Email"].ToString());
                if (GetData.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error(),
                        Data =GetData
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
                else
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsFalse(),
                        Message = _config.OK(),
                        Data =GetData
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


        [ActionName("MMModifys")]
        public ActionResult MMModifys(RequestMMNonTrading Entity)
        {
            try
            {
                var GetData = _MMService.Modify(Entity, Session["Email"].ToString());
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


        [ActionName("GetDetailSAPReq")]
        public ActionResult GetDetailSAPReq([FromBody] DetailNonRrequestDTO Entity)
        {
            try
            {
                var GetData = _MMService.GetReqSAP(Entity.MATNR,Entity.BWKEY);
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


        [ActionName("SAPSubmtiModify")]
        public ActionResult SAPSubmtiModify([FromBody] SAPModifyRequestDTO Entity)
        {
            try
            {//s
                var GetData = _MMService.SAPSubmtiModify(Entity, Session["Email"].ToString());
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

        [ActionName("SAPModifyValidation")]
        public ActionResult SAPModifyValidation([FromBody] SAPModifyRequestDTO Entity)
        {
            try
            {//s
                var GetData = _MMService.CheckValidationSAPModify(Entity);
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

        [ActionName("SAPModifyReject")]
        public ActionResult SAPModifyReject([FromBody] RejectRequestNonRequestDTO Entity)
        {
            try
            {//s
                var GetData = _MMService.RejectNonRequest(Entity, Session["Email"].ToString());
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

        [ActionName("GetDetailSAPReqForExtend")]
        public ActionResult GetDetailSAPReqForExtend([FromBody] DetailNonRrequestDTO Entity)
        {
            try
            {
                var GetData = _MMService.GetReqSAPForExtend(Entity.MATNR, Entity.BWKEY);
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

        [ActionName("GetMMRequestForApproverNonTrading")]
        public ActionResult GetMMRequestForApproverNonTrading()
        {
            try
            {
                var Data = _MMService.GetMMRequestForApproverNonTrading(Session["Email"].ToString(), _config.TipeMM().Where(es => es.Id == 0).FirstOrDefault().Tipe);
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


        [ActionName("Disposisi")]
        public ActionResult Disposisi([FromBody] DisposisiRequestDTO Entity)
        {
            try
            {
                var Data = _MMService.Disposisi(Entity.EmailDispo, Session["Email"].ToString(), Entity.RequestNumber, Entity.Reason);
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

        [ActionName("GetMMDetail")]
        public ActionResult GetMMDetail([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _MMService.GetMMDetail(RequestNumber, Session["Email"].ToString());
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


        [ActionName("ModifySubmit")]
        public ActionResult ModifySubmit([FromBody] RequestMMNonTrading Entity)
        {
            try
            {
                var Data = _MMService.Modify(Entity, Session["Email"].ToString());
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

        [ActionName("ModifyTrading")]
        public ActionResult ModifyTrading([FromBody] RequestMMNonTrading Entity)
        {
            try
            {
                var Data = _MMService.ModifyTrading(Entity, Session["Email"].ToString());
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

        [ActionName("ModifyNewDraft")]
        public ActionResult ModifyNewDraft([FromBody] RequestMMNonTrading Entity)
        {
            try
            {
                var Data = _MMService.ModifyNewDraft(Entity, Session["Email"].ToString());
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

        [ActionName("GetMMWorkflowLog")]
        public ActionResult GetMMWorkflowLog([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _MMService.ViewWorkflowLog(RequestNumber);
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

        [ActionName("Reject")]
        public ActionResult Reject([FromBody] RejectRequestDTO Entity)
        {
            try
            {
                var Data = _MMService.Reject(Entity.RequestNumber, Session["Email"].ToString(), Entity.Reason);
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
                var Data = _MMService.RejectNonRequest(Entity, Session["Email"].ToString());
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

        [ActionName("SubmitExtendNonRequest")]
        public ActionResult SubmitExtendNonRequest([FromBody] ReqNewExtend Entity)
        {
            try
            {
                var Data = _MMService.SubmitExtendNonRequest(Entity, Session["Email"].ToString());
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


        [ActionName("ViewSAPExtend")]
        public ActionResult ViewSAPExtend()
        {
            try
            {
                var Data = _MMService.ViewExtendNonRequest();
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
        [ActionName("ApproveNonRequest")]
        public ActionResult ApproveNonRequest([FromBody] RejectRequestNonRequestDTO Entity)
        {
            try
            {
                var Data = _MMService.ApproveNonRequest(Entity, Session["Email"].ToString());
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
                var Data = _MMService.DeletionSubmit2(Entity.RequestNumber, Session["Email"].ToString(), Entity.Reason, Entity.Status);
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
                var Data = _MMService.DeletionNonRequest(Entity, Session["Email"].ToString());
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


        [ActionName("UnDeletion")]
        public ActionResult UnDeletion([FromBody] DeletionRequestDTO Entity)
        {
            try
            {
                var Data = _MMService.UnDeletionSubmit(Entity.RequestNumber, Session["Email"].ToString(), Entity.Reason, Entity.Status);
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
        [ActionName("Approve")]
        public ActionResult Approve([QueryString] string RequestNumber, [QueryString] string Reason)
        {
            try
            {
                var Data = _MMService.Approve(RequestNumber, Session["Email"].ToString(),Reason);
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
        [ActionName("CreateDraftMMNonTrading")]
        public ActionResult CreateDraftMMNonTrading([FromBody] RequestMMNonTrading Entity)
        {
            try
            {
                var Data = _MMService.CreateDraftMMNonTrading(Entity);
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error()+""+Data.Message,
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
                    Message ="Error Service Occured :"+ ex.Message+""+ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetItemCategory")]
        public ActionResult GetItemCategory()
        {
            try
            {
                var Data = _MMService.GetItemCategory();
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error() + "" + Data.Message,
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
                    Message = "Error Service Occured :" + ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }


        [ActionName("GetExManuf")]
        public ActionResult GetExManuf()
        {
            try
            {
                var Data = _MMService.GetManufPartNumber();
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error() + "" + Data.Message,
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
                    Message = "Error Service Occured :" + ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetProdHirarki")]
        public ActionResult GetProdHirarki()
        {
            try
            {
                var Data = _MMService.GetProdHirarki();
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error() + "" + Data.Message,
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
                    Message = "Error Service Occured :" + ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetProfitCentre")]
        public ActionResult GetProfitCentre()
        {
            try
            {
                var Data = _MMService.GetProfitCentre();
                if (Data.Error == _config.IsTrue())
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = _config.Error() + "" + Data.Message,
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
                    Message = "Error Service Occured :" + ex.Message + "" + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("CreateDraftMMTradingNewVer")]
        public ActionResult CreateDraftMMTradingNewVer([FromBody] RequestMMTrading Entity)
        {
            try
            {
                var Data = _MMService.CreateDraftMMTradingNewVer(Entity);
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

        [ActionName("GetAcct")]
        public ActionResult GetAcct()
        {
            try
            {
                var Data = _SAPService.GetAcctAssmtGrpMat();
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

        [ActionName("GetCEPC")]
        public ActionResult GetCEPC()
        {
            try
            {
                var Data = _SAPService.GetCEPC();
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

        [ActionName("GetESKN")]
        public ActionResult GetESKN()
        {
            try
            {
                var Data = _SAPService.GetESKN();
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

        [ActionName("SoftDeleteMMRequest")]
        public ActionResult SoftDeleteMMRequest([QueryString] string RequestNumber)
        {
            try
            {
                var Data = _MMService.SoftDeleteMMRequest(RequestNumber, Session["Email"].ToString());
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

        [ActionName("GetRequestNumber")]
        public ActionResult GetRequestNumber()
        {
            try
            {
                var Data = _MMService.GetID();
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
        [ActionName("GetMaterialList")]
        public ActionResult GetMaterialList([QueryString] string ExistingCode)
        {
            try
            {
                var Data = _MMService.GetMaterialList(ExistingCode);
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

        [ActionName("UpdateMaterialGroup")]
        public ActionResult UpdateMaterialGroup([FromBody] MMGroupChangeReq Entity)
        {
            try
            {
                var Data = _MMService.UpdateMaterialGroup(Entity.RequestNumber, Entity.MaterialGroup, Entity.Reason, Session["Email"].ToString());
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

        [ActionName("GetT025T")]
        public ActionResult GetT025T()
        {
            try
            {
                //var Data = _MMService.GetT025T();
                var Data = _SAPService.GetSPValuation();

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

        [ActionName("GetSKAT")]
        public ActionResult GetSKAT()
        {
            try
            {
                var Data = _MMService.GetSKAT();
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
            [ActionName("GetT006")]
        public ActionResult GetT006()
        {
            try
            {
                var Data = _SAPService.GetT006();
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

        [ActionName("GetLFA1")]
        public ActionResult GetLFA1()
        {
            try
            {
                var Data = _SAPService.GetLFA1();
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

        [ActionName("GetT137")]
        public ActionResult GetT137()
        {
            try
            {
                var Data = _MMService.LoadT137();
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
        [ActionName("GetT001W")]
        public ActionResult GetT001W()
        {
            try
            {
                var Data = _SAPService.GetT001W();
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

        [ActionName("SearchT001W")]
        public ActionResult SearchT001W([QueryString] string Query)
        {
            try
            {
                var Data = _SAPService.SearchT001W(Query);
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
        [ActionName("GetMaterialCategory")]
        public ActionResult GetMaterialCategory()
        {
            try
            {
                var Data = _MaterialTypeService.GetMaterialCategory();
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


        [ActionName("GetMaterialGroup")]
        public ActionResult GetMaterialGroup()
        {
            try
            {
                var Data = _MMService.GetMaterialGroup();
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

        //[ActionName("GetEmployeeLogon")]
        //public ActionResult GetEmployeeLogon()
        //{
        //    try
        //    {
        //        var Data = _EmployeeService.GetEmployeeLogon(Session["Email"].ToString());
        //        //var DataEmployee = new EmployeeMasterDTO()
        //        //{
        //        //    Email = Session["Email"].ToString(),
        //        //    //Employee_Id = Convert.ToInt32(Session["EmployeeID"].ToString()),
        //        //    //Employee_Name = Session["EmployeeName"].ToString(),
        //        //    //Department_Id = Session["DepartmentID"].ToString(),
        //        //    //Department_Name = Session["DepartmentName"].ToString(),
        //        //    //Location_Id = Session["LocationID"].ToString(),
        //        //    //Location_Name = Session["LocationName"].ToString(),
        //        //    //Branch_Id = Session["BranchID"].ToString(),
        //        //    //Business_Area = Session["BusinessArea"].ToString(),
        //        //    //Business_Area_Desc = Session["BusinessAreaDesc"].ToString(),
        //        //    //SAP_User_ID = Session["SAPUserID"].ToString()

        //        //};


        //        //var Return = new GeneralResponses()
        //        //{
        //        //    Error = false,
        //        //    Message = "OK",
        //        //    Data = new GeneralContent()
        //        //    {
        //        //        Error=false,
        //        //        Message="OK",
        //        //        Employee=DataEmployee
        //        //    }
        //        //};
        //        //return Json(Return, JsonRequestBehavior.AllowGet);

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

        //             }
        //        }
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


        [ActionName("GetEmployeeLogon")]
        public ActionResult GetEmployeeLogon()
        {
            try
            {
                var Data = _MMService.NewGetEmployeeLogon(Session["Email"].ToString());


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

        [ActionName("CheckPermissionCreateMM")]
        public ActionResult CheckPermissionCreateMM()
        {
            try
            {
                var Data = _MMService.CheckPermissionMMRequest(Session["Email"].ToString());


                if (Data.Code == (int)EnumConfig.ErrorServer)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = "Users are not fully registered in the system, Please Contact Administrator",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                if (Data.Code == (int)EnumConfig.Forbidden)
                {
                    var Return = new GeneralResponses()
                    {
                        Error = _config.IsTrue(),
                        Message = "Your Role Is Not Configured As Requestor",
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
                    Message = "Server failure has occurred, Please Contact Administrator " +ex.Message+" " +ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetMMDashboard")]
        public ActionResult GetMMDashboard()
        {
            try
            {
                if (String.IsNullOrEmpty(Session["Email"].ToString()))
                {
                    var Return = new GeneralResponses()
                    {
                        Error = true,
                        Message = "Your session has ended, please log off and then log in and try again.",

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }

                var Data = _MMService.GetMMDashboardInfo(Session["Email"].ToString());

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

        [ActionName("GetMMReqTrend")]
        public ActionResult GetMMReqTrend([FromBody] MMReportFilterDTO Entity)
        {
            try
            {
                var DataEntity = new MMReportFilterDTO()
                {
                    StartDate = Entity.StartDate,

                    EndDate = Entity.EndDate,
                    PlantCode = Entity.PlantCode,
                    MaterialCategory = Entity.MaterialCategory,
                    MMStatus = Entity.MMStatus,
                    StatusWorkflow = Entity.StatusWorkflow,
                    Purchasing = Entity.Purchasing,
                    MaterialGroup = Entity.MaterialGroup,
                    UOM = Entity.UOM,
                    Valuation = Entity.Valuation,
                    GL = Entity.GL,
                    MaterialDescription = Entity.MaterialDescription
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

                var Data = _MMService.GetMMTrend(Session["Email"].ToString(), Entity);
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
    }
}