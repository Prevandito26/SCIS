using App.Data;
using System.Data.SqlClient;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using App.Data.BodyRequest;
using App.Service.PR;
using App.Data.Domain.PR;

namespace ServiceAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PRServiceController : ControllerBase
    {
        private readonly ILogger<PRServiceController> _logger;
        private readonly IConfiguration _configuration;
        private readonly PRService _PRService = new PRService();
        private readonly GetDataPR _serviceDataPR = new GetDataPR();

        public PRServiceController(
            ILogger<PRServiceController> logger,
            IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        #region GET Methods

        [HttpGet("/api/GetListDataPR", Name = "GetListDataPR")]
        public ActionResult GetDataPR([FromHeader(Name = "Email")] string email)
        {
            try
            {
                var Data = _serviceDataPR.GetListDataPR(email);
                if (Data.Error)
                {
                    return new JsonResult(new GeneralResponsesPR
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesPR
                {
                    Error = false,
                    Message = "OK",
                    Data = Data
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesPR
                {
                    Error = true,
                    Message = ex.Message
                }, new JsonSerializerOptions());
            }
        }

        [HttpGet("/api/GetDetailEmployePR", Name = "GetDetailEmployePR")]
        public ActionResult GetDetailEmployePR([FromHeader(Name = "Email")] string email)
        {
            try
            {
                var Data = _serviceDataPR.GetDetailEmployePR(email);
                if (Data.Error)
                {
                    return new JsonResult(new GeneralResponsesPR
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesPR
                {
                    Error = false,
                    Message = "OK",
                    Data = Data
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesPR
                {
                    Error = true,
                    Message = ex.Message
                }, new JsonSerializerOptions());
            }
        }

        [HttpGet("/api/GetPRHeader/{prNumber}", Name = "GetPRHeader")]
        public ActionResult GetPRHeader(string prNumber)
        {
            try
            {
                var Data = _serviceDataPR.GetPRHeader(prNumber);
                if (Data.Error)
                {
                    return new JsonResult(new GeneralResponsesPR
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesPR
                {
                    Error = false,
                    Message = "OK",
                    Data = Data
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesPR
                {
                    Error = true,
                    Message = ex.Message
                }, new JsonSerializerOptions());
            }
        }

        [HttpGet("/api/GetPRItem/{prNumber}", Name = "GetPRItem")]
        public ActionResult GetPRItem(string prNumber)
        {
            try
            {
                var Data = _serviceDataPR.GetPRItemWithItemDist(prNumber);
                if (Data.Error)
                {
                    return new JsonResult(new GeneralResponsesPR
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesPR
                {
                    Error = false,
                    Message = "OK",
                    Data = Data
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesPR
                {
                    Error = true,
                    Message = ex.Message
                }, new JsonSerializerOptions());
            }
        }

        [HttpGet("/api/GetPRApprovalLogList/{prNumber}", Name = "GetPRApprovalLogList")]
        public ActionResult GetPRApprovalLogList(string prNumber)
        {
            try
            {
                var Data = _serviceDataPR.GetPRApprovalLogList(prNumber);
                if (Data.Error)
                {
                    return new JsonResult(new GeneralResponsesPR
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesPR
                {
                    Error = false,
                    Message = "OK",
                    Data = Data
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesPR
                {
                    Error = true,
                    Message = ex.Message
                }, new JsonSerializerOptions());
            }
        }

        [HttpGet("/api/GetDataApprovalPR", Name = "GetDataApprovalPR")]
        public ActionResult GetDataApprovalPR([FromHeader(Name = "Email")] string email)
        {
            try
            {
                var Data = _serviceDataPR.GetListDataApprovalPR(email);
                if (Data.Error)
                {
                    return new JsonResult(new GeneralResponsesPR
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesPR
                {
                    Error = false,
                    Message = "OK",
                    Data = Data
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesPR
                {
                    Error = true,
                    Message = ex.Message
                }, new JsonSerializerOptions());
            }
        }

        [HttpGet("/api/GetDataByPrNumber/{prNumber}", Name = "GetDataByPrNumber")]
        public ActionResult GetDataByPrNumber(string prNumber)
        {
            try
            {
                var Data = _serviceDataPR.GetListDataByPrNumber(prNumber);
                if (Data.Error)
                {
                    return new JsonResult(new GeneralResponsesPR
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesPR
                {
                    Error = false,
                    Message = "OK",
                    Data = Data
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesPR
                {
                    Error = true,
                    Message = ex.Message
                }, new JsonSerializerOptions());
            }
        }

        [HttpGet("/api/GetListDataItemById/{id}", Name = "GetListDataItemById")]
        public ActionResult GetListDataItemById(string id)
        {
            try
            {
                var Data = _serviceDataPR.GetListDataItemById(long.Parse(id));
                if (Data.Error)
                {
                    return new JsonResult(new GeneralResponsesPR
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesPR
                {
                    Error = false,
                    Message = "OK",
                    Data = Data
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesPR
                {
                    Error = true,
                    Message = ex.Message
                }, new JsonSerializerOptions());
            }
        }

        [HttpGet("/api/GetAllEmployePR", Name = "GetAllEmployePR")]
        public ActionResult GetAllEmployePR([FromQuery] int pageNumber = 0, [FromQuery] int pageSize = 0, [FromQuery] string search = "")
        {
            try
            {
                var Data = _serviceDataPR.GetAllEmployePR(pageNumber, pageSize, search);
                if (Data.Error)
                {
                    return new JsonResult(new GeneralResponsesPR
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesPR
                {
                    Error = false,
                    Message = "OK",
                    Data = Data
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesPR
                {
                    Error = true,
                    Message = ex.Message
                }, new JsonSerializerOptions());
            }
        }

        [HttpGet("/api/GetAllEmployeeSelectOptionPR", Name = "GetAllEmployeeSelectOptionPR")]
        public ActionResult GetAllEmployeeSelectOptionPR([FromQuery] int pageNumber = 0, [FromQuery] int pageSize = 0, [FromQuery] string search = "")
        {
            try
            {
                var Data = _serviceDataPR.GetAllEmployeeSelectOptionPR(pageNumber, pageSize, search);
                if (Data.Error)
                {
                    return new JsonResult(new GeneralResponsesPR
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesPR
                {
                    Error = false,
                    Message = "OK",
                    Data = Data
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesPR
                {
                    Error = true,
                    Message = ex.Message
                }, new JsonSerializerOptions());
            }
        }

        [HttpGet("/api/GetPRItemDist/{prItemId}", Name = "GetPRItemDist")]
        public ActionResult GetPRItemDist(long prItemId)
        {
            try
            {
                var Data = _serviceDataPR.GetPRItemDist(prItemId);
                if (Data.Error)
                {
                    return new JsonResult(new GeneralResponsesPR
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesPR
                {
                    Error = false,
                    Message = "OK",
                    Data = Data
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesPR
                {
                    Error = true,
                    Message = ex.Message
                }, new JsonSerializerOptions());
            }
        }

        [HttpGet("/api/GetResendPRtoSAP", Name = "GetResendPRtoSAP")]
        public ActionResult GetResendPRtoSAP([FromQuery] string prNumber)
        {
            try
            {
                var Data = _PRService.GetResendPRtoSAP(prNumber);
                if (Data.Code == 200)
                {
                    return new JsonResult(new GeneralResponsesHelperAPI
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = Data.Code,
                    Reason = Data.Reason,
                    DataAPI = Data.DataAPI
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                }, new JsonSerializerOptions());
            }
        }

        #endregion

        #region POST Methods

        [HttpPost("/api/CreatePR", Name = "CreatePR")]
        public ActionResult CreatePR([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.CreatePR(requestData.ObjectData);
                if (Data.Code == 200)
                {
                    return new JsonResult(new GeneralResponsesHelperAPI
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = Data.Code,
                    Reason = Data.Reason,
                    DataAPI = Data.DataAPI
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                }, new JsonSerializerOptions());
            }
        }

        [HttpPost("/api/SaveAsDraftPR", Name = "SaveAsDraftPR")]
        public ActionResult SaveAsDraftPR([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.SaveAsDraftPR(requestData.ObjectData);
                if (Data.Code == 200)
                {
                    return new JsonResult(new GeneralResponsesHelperAPI
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = Data.Code,
                    Reason = Data.Reason,
                    DataAPI = Data.DataAPI
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                }, new JsonSerializerOptions());
            }
        }

        [HttpPost("/api/ApprovePR", Name = "ApprovePR")]
        public ActionResult ApprovePR([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.ApprovePR(requestData.ObjectData, HttpContext.Session.GetString("Email"));
                if (Data.Code == 200)
                {
                    return new JsonResult(new GeneralResponsesHelperAPI
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = Data.Code,
                    Reason = Data.Reason,
                    DataAPI = Data.DataAPI
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                }, new JsonSerializerOptions());
            }
        }

        [HttpPost("/api/RejectPR", Name = "RejectPR")]
        public ActionResult RejectPR([FromBody] CompleteRequest requestData, [FromHeader(Name = "Email")] string email)
        {
            try
            {
                var Data = _PRService.RejectPR(requestData.ObjectData, email);
                if (Data.Code == 200)
                {
                    return new JsonResult(new GeneralResponsesHelperAPI
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = Data.Code,
                    Reason = Data.Reason,
                    DataAPI = Data.DataAPI
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                }, new JsonSerializerOptions());
            }
        }

        [HttpPost("/api/ReminderApprovalPR", Name = "ReminderApprovalPR")]
        public ActionResult ReminderApprovalPR([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.ReminderApprovalPR(requestData.ObjectData);
                if (Data.Code == 200)
                {
                    return new JsonResult(new GeneralResponsesHelperAPI
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = Data.Code,
                    Reason = Data.Reason,
                    DataAPI = Data.DataAPI
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                }, new JsonSerializerOptions());
            }
        }

        [HttpPost("/api/ResendPRtoSAP", Name = "ResendPRtoSAP")]
        public ActionResult ResendPRtoSAP([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.ResendPRtoSAP(requestData.ObjectData);
                if (Data.Code == 200)
                {
                    return new JsonResult(new GeneralResponsesHelperAPI
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = Data.Code,
                    Reason = Data.Reason,
                    DataAPI = Data.DataAPI
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                }, new JsonSerializerOptions());
            }
        }

        #endregion

        #region PUT Methods

        [HttpPut("/api/UpdatePR", Name = "UpdatePR")]
        public ActionResult UpdatePR([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.UpdatePR(requestData.ObjectData);
                if (Data.Code == 200)
                {
                    return new JsonResult(new GeneralResponsesHelperAPI
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = Data.Code,
                    Reason = Data.Reason,
                    DataAPI = Data.DataAPI
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                }, new JsonSerializerOptions());
            }
        }

        [HttpPut("/api/UpdatePRSAP", Name = "UpdatePRSAP")]
        public ActionResult UpdatePRSAP([FromBody] CompleteRequest requestData)
        {
            try
            {
                var Data = _PRService.UpdatePRSAP(requestData.ObjectData);
                if (Data.Code == 200)
                {
                    return new JsonResult(new GeneralResponsesHelperAPI
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = Data.Code,
                    Reason = Data.Reason,
                    DataAPI = Data.DataAPI
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                }, new JsonSerializerOptions());
            }
        }

        #endregion

        #region DELETE Methods

        [HttpDelete("/api/DeletePR", Name = "DeletePR")]
        public ActionResult DeletePR([FromBody] CompleteRequest requestData, [FromHeader(Name = "Email")] string email)
        {
            try
            {
                var Data = _PRService.DeletePR(requestData.ObjectData, email);
                if (Data.Code == 200)
                {
                    return new JsonResult(new GeneralResponsesHelperAPI
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    }, new JsonSerializerOptions());
                }

                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = Data.Code,
                    Reason = Data.Reason,
                    DataAPI = Data.DataAPI
                }, new JsonSerializerOptions());
            }
            catch (Exception ex)
            {
                return new JsonResult(new GeneralResponsesHelperAPI
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                }, new JsonSerializerOptions());
            }
        }

        #endregion
    }
}