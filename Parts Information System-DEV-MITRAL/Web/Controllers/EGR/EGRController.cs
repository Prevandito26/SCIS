using App.Data.BodyRequest;
using App.Data.Domain.GR;
using App.Data.Domain.PR;
using App.Data.DTO.GR;
using App.Service.GR;
using App.Service.PR;
using App.Web.Helper;
using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Channels;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using ActionNameAttribute = System.Web.Http.ActionNameAttribute;

namespace App.Web.Controllers.EGR
{
    public partial class EGRController : App.Framework.Mvc.BaseController
    {
        // GET: EGR
        private readonly GRService _serviceDataGR = new GRService();
        public ActionResult Index()
        {
            return View();
        }

        [ActionName("GetListPOHeader")]
        public ActionResult GetListPOHeader(string email, int draw, int start, int length, string grFilter) // zenitlaena 260223
        {
            try
            {
                // Parse other parameters sent by DataTables
                // Initialize a list to store column values
                int numColumns = 7;

                // Initialize an array to store the column values
                string[] columns = new string[numColumns];

                // Loop through each column index
                for (int i = 0; i < numColumns; i++)
                {
                    // Construct the parameter name for the current column
                    string columnName = $"columns[{i}][data]";

                    // Retrieve the value of the parameter from the query string
                    string columnValue = Request.Form[columnName];

                    // Store the value in the columns array
                    columns[i] = columnValue;
                }

                var searchValue = Request.Form["search[value]"]; // Get search value

                var Data = _serviceDataGR.GetPOHeader(email, start, length, columns, searchValue, draw, grFilter); // zenitlaena 260223
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //var Return = new GeneralResponsesGR()
                    //{
                    //    Error = false,
                    //    Message = "OK",
                    //    Data = Data
                    //};
                    var Return = new
                    {
                        draw = draw,
                        recordsTotal = Data.TotalRecords,
                        recordsFiltered = Data.TotalFilteredRecords,
                        data = Data.ListDataPOHeader
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetListPOItem")]
        public ActionResult GetListPOItem(string IdPO, string IdRequest, string PONumber)
        {
            try
            {
                // zenitlaena 2619011110
                var email = UserInfo.Email;
                var Data = _serviceDataGR.GetPOItem(IdPO, IdRequest, PONumber, email);
                // end
                // var Data = _serviceDataGR.GetPOItem(IdPO, IdRequest, PONumber);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("GetListPOItemById")]
        public ActionResult GetListPOItemById(string IdItems)
        {
            try
            {
                var Data = _serviceDataGR.GetPOItemByItem(IdItems);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("CreateGR")]
        public ActionResult CreateGR([FromBody] CompleteRequestGR requestData)
        {
            try
            {

                var Data = _serviceDataGR.CreateGR(requestData.ObjectData);

                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPIGR()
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
                    var Return = new GeneralResponsesHelperAPIGR()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPIGR()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetGRTr")]
        public ActionResult GetGRTr(string IdItem)
        {
            try
            {
                var Data = _serviceDataGR.GetGrTr(IdItem);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        [ActionName("CancelGR")]
        public ActionResult CancelGR(string Id, string IdItem)
        {
            try
            {
                var Data = _serviceDataGR.CancelGR(Id, IdItem);

                if (Data.Code == 200)
                {
                    var Return = new GeneralResponsesHelperAPIGR()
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
                    var Return = new GeneralResponsesHelperAPIGR()
                    {
                        Code = Data.Code,
                        Reason = Data.Reason,
                        DataAPI = Data.DataAPI,
                        Payload = Data.Payload
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralResponsesHelperAPIGR()
                {
                    Code = 500,
                    Reason = ex.Message + " " + ex.InnerException
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        //[ActionName("GetCardReport")]
        //public ActionResult GetCardReport(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        HttpContext.Server.ScriptTimeout = 3600;
        //        if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
        //            bsAreas = HttpUtility.UrlDecode(bsAreas);
        //        if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
        //            plantIds = HttpUtility.UrlDecode(plantIds);

        //        var Data = _serviceDataGR.GetCardReport(month, year, email, bsAreas, plantIds);
        //        if (Data.Error == true)
        //        {
        //            var Return = new GeneralResponsesGR()
        //            {
        //                Error = true,
        //                Message = "Error",
        //                Data = Data

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            var Return = new GeneralResponsesGR()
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
        //        var Return = new GeneralResponsesGR()
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        };
        //        return Json(Return, JsonRequestBehavior.AllowGet);
        //    }
        //}

        // Tambahan Desfara
        //[ActionName("GetDetailEmployePR2")]
        //public ActionResult GetDetailEmployePR2([FromUri] string email)
        //{
        //    try
        //    {
        //        var employeeName = _serviceDataGR.GetDetailEmployePR2(email);

        //        return Json(new
        //        {
        //            Error = false,
        //            Message = "OK",
        //            Employee_Name = employeeName
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        // START zenitlaena
        [ActionName("GetDetailEmployePR2")]
        public ActionResult GetDetailEmployePR2(string email)
        {
            try
            {
                var result = _serviceDataGR.GetDetailEmployePR2(email);

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new GeneralContentGR
                {
                    Error = true,
                    Message = ex.Message,
                    ListEGRUser = null
                }, JsonRequestBehavior.AllowGet);
            }
        }
        // END

        // Tambahan Desfara End

        [ActionName("GetUserDetailForViewReport")]
        public ActionResult GetUserDetailForViewReport()
        {
            try
            {
                HttpContext.Server.ScriptTimeout = 3600;
                var Data = _serviceDataGR.GetUserDetailForViewReport(Session["Email"].ToString());
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        //[ActionName("GetCardPerformanceReport")]
        //public ActionResult GetCardPerformanceReport(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        HttpContext.Server.ScriptTimeout = 3600;
        //        if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
        //            bsAreas = HttpUtility.UrlDecode(bsAreas);
        //        if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
        //            plantIds = HttpUtility.UrlDecode(plantIds);

        //        var Data = _serviceDataGR.GetCardPerformanceReport(month, year, email, bsAreas, plantIds);
        //        if (Data.Error == true)
        //        {
        //            var Return = new GeneralResponsesGR()
        //            {
        //                Error = true,
        //                Message = "Error",
        //                Data = Data

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            var Return = new GeneralResponsesGR()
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
        //        var Return = new GeneralResponsesGR()
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        };
        //        return Json(Return, JsonRequestBehavior.AllowGet);
        //    }
        //}
        //[ActionName("GetPieNonSHEReport")]
        //public ActionResult GetPieNonSHEReport(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        HttpContext.Server.ScriptTimeout = 3600;
        //        if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
        //            bsAreas = HttpUtility.UrlDecode(bsAreas);
        //        if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
        //            plantIds = HttpUtility.UrlDecode(plantIds);

        //        var Data = _serviceDataGR.GetPieNonSHE(month, year, email, bsAreas, plantIds);
        //        if (Data.Error == true)
        //        {
        //            var Return = new GeneralResponsesGR()
        //            {
        //                Error = true,
        //                Message = "Error",
        //                Data = Data

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            var Return = new GeneralResponsesGR()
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
        //        var Return = new GeneralResponsesGR()
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        };
        //        return Json(Return, JsonRequestBehavior.AllowGet);
        //    }
        //}

        //[ActionName("GetPieSHEReport")]
        //public ActionResult GetPieSHEReport(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        HttpContext.Server.ScriptTimeout = 3600;
        //        if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
        //            bsAreas = HttpUtility.UrlDecode(bsAreas);
        //        if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
        //            plantIds = HttpUtility.UrlDecode(plantIds);

        //        var Data = _serviceDataGR.GetPieSHE(month, year, email, bsAreas, plantIds);
        //        if (Data.Error == true)
        //        {
        //            var Return = new GeneralResponsesGR()
        //            {
        //                Error = true,
        //                Message = "Error",
        //                Data = Data

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            var Return = new GeneralResponsesGR()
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
        //        var Return = new GeneralResponsesGR()
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        };
        //        return Json(Return, JsonRequestBehavior.AllowGet);
        //    }
        //}

        //[ActionName("GetPieAllSHEReport")]
        //public ActionResult GetPieAllSHEReport(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        HttpContext.Server.ScriptTimeout = 3600;
        //        if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
        //            bsAreas = HttpUtility.UrlDecode(bsAreas);
        //        if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
        //            plantIds = HttpUtility.UrlDecode(plantIds);

        //        var Data = _serviceDataGR.GetPieAllSHE(month, year, email, bsAreas, plantIds);
        //        if (Data.Error == true)
        //        {
        //            var Return = new GeneralResponsesGR()
        //            {
        //                Error = true,
        //                Message = "Error",
        //                Data = Data

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            var Return = new GeneralResponsesGR()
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
        //        var Return = new GeneralResponsesGR()
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        };
        //        return Json(Return, JsonRequestBehavior.AllowGet);
        //    }
        //}

        //[ActionName("GetTrendPerformance")]
        //public ActionResult GetTrendPerformance(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        HttpContext.Server.ScriptTimeout = 3600;
        //        if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
        //            bsAreas = HttpUtility.UrlDecode(bsAreas);
        //        if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
        //            plantIds = HttpUtility.UrlDecode(plantIds);

        //        var Data = _serviceDataGR.GetTrendPerformance(month, year, email, bsAreas, plantIds);
        //        if (Data.Error == true)
        //        {
        //            var Return = new GeneralResponsesGR()
        //            {
        //                Error = true,
        //                Message = "Error",
        //                Data = Data

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            var Return = new GeneralResponsesGR()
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
        //        var Return = new GeneralResponsesGR()
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        };
        //        return Json(Return, JsonRequestBehavior.AllowGet);
        //    }
        //}

        //[ActionName("GetSpeedoReport")]
        //public ActionResult GetSpeedoReport(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        HttpContext.Server.ScriptTimeout = 3600;
        //        if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
        //            bsAreas = HttpUtility.UrlDecode(bsAreas);
        //        if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
        //            plantIds = HttpUtility.UrlDecode(plantIds);

        //        var Data = _serviceDataGR.GetSpeedoReport(month, year, email, bsAreas, plantIds);
        //        if (Data.Error == true)
        //        {
        //            var Return = new GeneralResponsesGR()
        //            {
        //                Error = true,
        //                Message = "Error",
        //                Data = Data

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            var Return = new GeneralResponsesGR()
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
        //        var Return = new GeneralResponsesGR()
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        };
        //        return Json(Return, JsonRequestBehavior.AllowGet);
        //    }
        //}

        //[ActionName("GetTrendLeadTime")]
        //public ActionResult GetTrendLeadTime(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        HttpContext.Server.ScriptTimeout = 3600;
        //        if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
        //            bsAreas = HttpUtility.UrlDecode(bsAreas);
        //        if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
        //            plantIds = HttpUtility.UrlDecode(plantIds);

        //        var Data = _serviceDataGR.GetTrendLeadTime(month, year, email, bsAreas, plantIds);
        //        if (Data.Error == true)
        //        {
        //            var Return = new GeneralResponsesGR()
        //            {
        //                Error = true,
        //                Message = "Error",
        //                Data = Data

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            var Return = new GeneralResponsesGR()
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
        //        var Return = new GeneralResponsesGR()
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        };
        //        return Json(Return, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [ActionName("GetPOST")]
        public ActionResult GetPOST(string PO_Number)
        {
            try
            {
                var Data = _serviceDataGR.GetPOST(PO_Number);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetVendorId")]
        public ActionResult GetVendorId(string search = null)
        {
            try
            {
                var Data = _serviceDataGR.GetVendorId(search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        // START zenitlaena
        [ActionName("GetEGRUserList")]
        public ActionResult GetEGRUserList(string search = null)
        {
            try
            {
                var Data = _serviceDataGR.GetEGRUserList(search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        // END

        [ActionName("GetDashboardDetailInfo")]
        public ActionResult GetDashboardDetailInfo(
            string dtstart = null,
            string dtend = null,
            string email = null,
            string bsAreas = null,
            string plantIds = null,
            string vendorIds = null
            )
        {
            try
            {
                HttpContext.Server.ScriptTimeout = 3600;
                if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
                    bsAreas = HttpUtility.UrlDecode(bsAreas);
                if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
                    plantIds = HttpUtility.UrlDecode(plantIds);
                if (vendorIds != null && vendorIds != "null" && vendorIds != string.Empty)
                    vendorIds = HttpUtility.UrlDecode(vendorIds);

                var Data = _serviceDataGR.GetDashboardDetailInfo(dtstart, dtend, email, bsAreas, plantIds, vendorIds);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        //[ActionName("GetAvgVPRInfo")]
        //public ActionResult GetAvgVPRInfo(
        //    string dtstart = null,
        //    string dtend = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null,
        //    string vendorIds = null,
        //    string param = null
        //    )
        //{
        //    try
        //    {
        //        HttpContext.Server.ScriptTimeout = 3600;
        //        if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
        //            bsAreas = HttpUtility.UrlDecode(bsAreas);
        //        if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
        //            plantIds = HttpUtility.UrlDecode(plantIds);
        //        if (vendorIds != null && vendorIds != "null" && vendorIds != string.Empty)
        //            vendorIds = HttpUtility.UrlDecode(vendorIds);

        //        var Data = _serviceDataGR.GetAvgVPRInfo(dtstart, dtend, email, bsAreas, plantIds, vendorIds, (string.IsNullOrEmpty(param) ? "" : param));
        //        if (Data.Error == true)
        //        {
        //            var Return = new GeneralResponsesGR()
        //            {
        //                Error = true,
        //                Message = "Error",
        //                Data = Data

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            var Return = new GeneralResponsesGR()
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
        //        var Return = new GeneralResponsesGR()
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        };
        //        return Json(Return, JsonRequestBehavior.AllowGet);
        //    }
        //}

        // START zenitlaena 260213
        [ActionName("GetAvgVPRInfo")]
        public ActionResult GetAvgVPRInfo(
         string dtstart = null,
         string dtend = null,
         string createdBy = null,
         string bsAreas = null,
         string regions = null,
         string plantIds = null,
         string vendorIds = null,
         string param = null
         )
        {
            try
            {
                HttpContext.Server.ScriptTimeout = 3600;
                if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
                    bsAreas = HttpUtility.UrlDecode(bsAreas);
                if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
                    plantIds = HttpUtility.UrlDecode(plantIds);
                if (vendorIds != null && vendorIds != "null" && vendorIds != string.Empty)
                    vendorIds = HttpUtility.UrlDecode(vendorIds);
                if (createdBy != null && createdBy != "null" && createdBy != string.Empty)
                    createdBy = HttpUtility.UrlDecode(createdBy);
                if (regions != null && regions != "null" && regions != string.Empty)
                    regions = HttpUtility.UrlDecode(regions);

                var usermail = Session["Email"]?.ToString();
                if (string.IsNullOrEmpty(usermail))
                {
                    var ReturnError = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Your session has ended, please log off and then log in and try again."
                    };
                    return Json(ReturnError, JsonRequestBehavior.AllowGet);
                }

                var userRole = ((App.Web.Helper.CustomPrincipal)User).UserRole;
                //var userName = ((App.Web.Helper.CustomPrincipal)User).UserName;

                // E_GR_Admin atau POSTVIEWER bisa pilih semua filter
                bool isEGRAdmin = userRole.Contains("E_GR_Admin");

                string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
                bool isAdminByEmail = false;

                if (!string.IsNullOrEmpty(GRAdmins))
                {
                    List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(s => s.Trim())
                                    .ToList();
                    isAdminByEmail = AdminList.Contains(usermail);
                }

                bool isAdmin = isEGRAdmin || isAdminByEmail;
                bool isPostViewer = userRole.Contains("POSTVIEWER") && !isAdmin;

                var Data = _serviceDataGR.GetAvgVPRInfo(dtstart, dtend, usermail, createdBy, bsAreas, regions, plantIds, vendorIds, (string.IsNullOrEmpty(param) ? "" : param), isAdmin, isPostViewer);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        // END

        //[ActionName("GetGRProcessCycleTimeInfo")]
        //public ActionResult GetGRProcessCycleTimeInfo(
        //    string dtstart = null,
        //    string dtend = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null,
        //    string vendorIds = null,
        //    string param = null
        //    )
        //{
        //    try
        //    {
        //        HttpContext.Server.ScriptTimeout = 3600;
        //        if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
        //            bsAreas = HttpUtility.UrlDecode(bsAreas);
        //        if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
        //            plantIds = HttpUtility.UrlDecode(plantIds);
        //        if (vendorIds != null && vendorIds != "null" && vendorIds != string.Empty)
        //            vendorIds = HttpUtility.UrlDecode(vendorIds);

        //        var Data = _serviceDataGR.GetGRProcessCycleTimeInfo(dtstart, dtend, email, bsAreas, plantIds, vendorIds, (string.IsNullOrEmpty(param) ? "" : param));
        //        if (Data.Error == true)
        //        {
        //            var Return = new GeneralResponsesGR()
        //            {
        //                Error = true,
        //                Message = "Error",
        //                Data = Data

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            var Return = new GeneralResponsesGR()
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
        //        var Return = new GeneralResponsesGR()
        //        {
        //            Error = true,
        //            Message = ex.Message
        //        };
        //        return Json(Return, JsonRequestBehavior.AllowGet);
        //    }
        //}

        // START zenitlaena 260213
        [ActionName("GetGRProcessCycleTimeInfo")]
        public ActionResult GetGRProcessCycleTimeInfo(
           string dtstart = null,
           string dtend = null,
           string createdBy = null,
           string bsAreas = null,
           string regions = null,
           string plantIds = null,
           string vendorIds = null,
           string param = null
           )
        {
            try
            {
                HttpContext.Server.ScriptTimeout = 3600;
                if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
                    bsAreas = HttpUtility.UrlDecode(bsAreas);
                if (regions != null && regions != "null" && regions != string.Empty)
                    regions = HttpUtility.UrlDecode(regions);
                if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
                    plantIds = HttpUtility.UrlDecode(plantIds);
                if (vendorIds != null && vendorIds != "null" && vendorIds != string.Empty)
                    vendorIds = HttpUtility.UrlDecode(vendorIds);
                if (createdBy != null && createdBy != "null" && createdBy != string.Empty)
                    createdBy = HttpUtility.UrlDecode(createdBy);

                var usermail = Session["Email"]?.ToString();
                if (string.IsNullOrEmpty(usermail))
                {
                    var ReturnError = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Your session has ended, please log off and then log in and try again."
                    };
                    return Json(ReturnError, JsonRequestBehavior.AllowGet);
                }

                var userRole = ((App.Web.Helper.CustomPrincipal)User).UserRole;
                //var userName = ((App.Web.Helper.CustomPrincipal)User).UserName;

                // E_GR_Admin atau POSTVIEWER bisa pilih semua filter
                bool isEGRAdmin = userRole.Contains("E_GR_Admin");

                string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
                bool isAdminByEmail = false;

                if (!string.IsNullOrEmpty(GRAdmins))
                {
                    List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(s => s.Trim())
                                    .ToList();
                    isAdminByEmail = AdminList.Contains(usermail);
                }

                bool isAdmin = isEGRAdmin || isAdminByEmail;
                bool isPostViewer = userRole.Contains("POSTVIEWER") && !isAdmin;

                var Data = _serviceDataGR.GetGRProcessCycleTimeInfo(dtstart, dtend, usermail, createdBy, bsAreas, regions, plantIds, vendorIds, (string.IsNullOrEmpty(param) ? "" : param), isAdmin, isPostViewer);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        // END

        //[System.Web.Mvc.HttpPost] // Tambahan Desfara
        //[ActionName("GetDashboardDetailTable")]
        //public ActionResult GetDashboardDetailTable(
        //  string dtstart = null,
        //  string dtend = null,
        //  string email = null,
        //  string bsAreas = null,
        //  string plantIds = null,
        //  string vendorIds = null,
        //  string param = null,
        //  bool export = false,
        //  int draw = 0, int start = 0, int length = 10
        //  )
        //{
        //    try
        //    {
        //        HttpContext.Server.ScriptTimeout = 3600; //set timeout to 5 minutes

        //        // Parse other parameters sent by DataTables
        //        // Initialize a list to store column values
        //        List<string> columnsList = new List<string>();

        //        // Determine the number of columns dynamically by checking the query string keys
        //        // int numColumns = Request.QueryString.AllKeys.Count(key => key.StartsWith("columns[") && key.EndsWith("][data]"));
        //        int numColumns = Request.Form.AllKeys.Count(key => key.StartsWith("columns[") && key.EndsWith("][data]")); // Tambahan Desfara

        //        // Loop through each column index dynamically
        //        for (int i = 0; i < numColumns; i++)
        //        {
        //            // Construct the parameter name for the current column
        //            string columnName = $"columns[{i}][data]";

        //            // Retrieve the value of the parameter from the query string
        //            // string columnValue = Request.QueryString[columnName];
        //            string columnValue = Request.Form[$"columns[{i}][data]"]; // Tambahan Desfara

        //            // Store the value in the columns array
        //            if (!string.IsNullOrEmpty(columnValue))
        //            {
        //                columnsList.Add(columnValue);
        //            }
        //        }

        //        string[] columns = columnsList.ToArray();

        //        // var searchValue = Request.QueryString["search[value]"] ?? ""; // Get search value
        //        var searchValue = Request.Form["search[value]"] ?? ""; // Get search value // Tambahan Desfara

        //        if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
        //            bsAreas = HttpUtility.UrlDecode(bsAreas);
        //        if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
        //            plantIds = HttpUtility.UrlDecode(plantIds);
        //        if (vendorIds != null && vendorIds != "null" && vendorIds != string.Empty)
        //            vendorIds = HttpUtility.UrlDecode(vendorIds);

        //        var usermail = Session["Email"].ToString();
        //        if (string.IsNullOrEmpty(usermail))
        //        {
        //            var Return = new GeneralResponsesGR()
        //            {
        //                Error = true,
        //                Message = "Your session has ended, please log off and then log in and try again.",

        //            };
        //            return Json(Return, JsonRequestBehavior.AllowGet);
        //        }

        //        var Data = _serviceDataGR.GetGRReportDtlDataTable(dtstart, dtend, Session["Email"].ToString(), bsAreas, plantIds, vendorIds, (string.IsNullOrEmpty(param) ? "" : param), export, start, length, columns, searchValue, draw);

        //        if (Data.Error == true)
        //        {
        //            return Json(new
        //            {
        //                draw = draw,
        //                recordsTotal = 0,
        //                recordsFiltered = 0,
        //                data = new List<object>(),
        //                error = Data.Message
        //            },
        //                JsonRequestBehavior.AllowGet);
        //        }
        //        else
        //        {
        //            return Json(new
        //            {
        //                draw = draw,
        //                recordsTotal = Data.TotalRecords,
        //                recordsFiltered = Data.TotalFilteredRecords,
        //                data = Data.DashboarDetailTable ?? new List<DashboarDetailTableDTO>() // Pastikan tidak null
        //            }, JsonRequestBehavior.AllowGet);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new
        //        {
        //            draw = draw,
        //            recordsTotal = 0,
        //            recordsFiltered = 0,
        //            data = new List<object>(),
        //            error = ex.Message
        //        },
        //            JsonRequestBehavior.AllowGet);
        //    }
        //}

        [System.Web.Mvc.HttpPost] // Tambahan Desfara
        [ActionName("GetDashboardDetailTable")]
        public ActionResult GetDashboardDetailTable(
          string dtstart = null,
          string dtend = null,
          string createdBy = null,
          string bsAreas = null,
          string regions = null,
          string plantIds = null,
          string vendorIds = null,
          string param = null,
          bool export = false,
          string searchValue = "", // start zenitlaena 260219
          int draw = 0, int start = 0, int length = 10
        )
        {
            try
            {
                HttpContext.Server.ScriptTimeout = 3600; //set timeout to 5 minutes

                // Parse other parameters sent by DataTables
                // Initialize a list to store column values
                List<string> columnsList = new List<string>();

                // Determine the number of columns dynamically by checking the query string keys
                // int numColumns = Request.QueryString.AllKeys.Count(key => key.StartsWith("columns[") && key.EndsWith("][data]"));
                int numColumns = Request.Form.AllKeys.Count(key => key.StartsWith("columns[") && key.EndsWith("][data]")); // Tambahan Desfara

                // Loop through each column index dynamically
                for (int i = 0; i < numColumns; i++)
                {
                    // Construct the parameter name for the current column
                    string columnName = $"columns[{i}][data]";

                    // Retrieve the value of the parameter from the query string
                    // string columnValue = Request.QueryString[columnName];
                    string columnValue = Request.Form[$"columns[{i}][data]"]; // Tambahan Desfara

                    // Store the value in the columns array
                    if (!string.IsNullOrEmpty(columnValue))
                    {
                        columnsList.Add(columnValue);
                    }
                }

                string[] columns = columnsList.ToArray();

                // var searchValue = Request.QueryString["search[value]"] ?? ""; // Get search value
                //var searchValue = Request.Form["search[value]"] ?? ""; // Get search value // Tambahan Desfara

                // start zenitlaena 260219
                if (!string.IsNullOrEmpty(searchValue))
                    searchValue = HttpUtility.UrlDecode(searchValue);

                if (!export)
                    searchValue = Request.Form["search[value]"] ?? "";
                // end

                if (bsAreas != null && bsAreas != "null" && bsAreas != string.Empty)
                    bsAreas = HttpUtility.UrlDecode(bsAreas);
                if (regions != null && regions != "null" && regions != string.Empty)
                    regions = HttpUtility.UrlDecode(regions);
                if (plantIds != null && plantIds != "null" && plantIds != string.Empty)
                    plantIds = HttpUtility.UrlDecode(plantIds);
                if (vendorIds != null && vendorIds != "null" && vendorIds != string.Empty)
                    vendorIds = HttpUtility.UrlDecode(vendorIds);
                if (createdBy != null && createdBy != "null" && createdBy != string.Empty)
                    createdBy = HttpUtility.UrlDecode(createdBy);

                var usermail = Session["Email"].ToString();
                if (string.IsNullOrEmpty(usermail))
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Your session has ended, please log off and then log in and try again.",

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                
                var userRole = ((App.Web.Helper.CustomPrincipal)User).UserRole;
                //var userName = ((App.Web.Helper.CustomPrincipal)User).UserName;

                // E_GR_Admin atau POSTVIEWER bisa pilih semua filter
                bool isEGRAdmin = userRole.Contains("E_GR_Admin");

                string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
                bool isAdminByEmail = false;

                if (!string.IsNullOrEmpty(GRAdmins))
                {
                    List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(s => s.Trim())
                                    .ToList();
                    isAdminByEmail = AdminList.Contains(usermail);
                }

                bool isAdmin = isEGRAdmin || isAdminByEmail;
                bool isPostViewer = userRole.Contains("POSTVIEWER") && !isAdmin;

                var Data = _serviceDataGR.GetGRReportDtlDataTable(dtstart, dtend, usermail, createdBy, bsAreas, regions, plantIds, vendorIds, (string.IsNullOrEmpty(param) ? "" : param), export, start, length, columns, searchValue, draw, isAdmin, isPostViewer); // start zenitlaena 260219

                if (Data.Error == true)
                {
                    return Json(new
                    {
                        draw = draw,
                        recordsTotal = 0,
                        recordsFiltered = 0,
                        data = new List<object>(),
                        error = Data.Message
                    },
                        JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        draw = draw,
                        recordsTotal = Data.TotalRecords,
                        recordsFiltered = Data.TotalFilteredRecords,
                        data = Data.DashboarDetailTable ?? new List<DashboarDetailTableDTO>() // Pastikan tidak null
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    draw = draw,
                    recordsTotal = 0,
                    recordsFiltered = 0,
                    data = new List<object>(),
                    error = ex.Message
                },
                    JsonRequestBehavior.AllowGet);
            }
        }


        // TODO: Implement Filter Business Area, Plant, Created By

        [ActionName("GetBusinessAreaFilter")]
        public ActionResult GetBusinessAreaFilter(string search = null)
        {
            try
            {
                var user = (App.Web.Helper.CustomPrincipal)User;

                string roles = user.UserRole;
                string userId = user.UserName;

                string activeRole = "";

                if (roles.Contains("E_GR_Admin"))
                {
                    activeRole = "E_GR_Admin";
                }
                else if (roles.Contains("POSTVIEWER"))
                {
                    activeRole = "POSTVIEWER";
                }
                else if (roles.Contains("E_GR"))
                {
                    activeRole = "E_GR";
                }

                var Data = _serviceDataGR.GetBussinessAreaFilterService(activeRole, userId, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetPlantFilter")]
        public ActionResult GetPlantFilter(string search = null)
        {
            try
            {
                var user = (App.Web.Helper.CustomPrincipal)User;

                string roles = user.UserRole;
                string userId = user.UserName;

                string activeRole = "";

                if (roles.Contains("E_GR_Admin"))
                {
                    activeRole = "E_GR_Admin";
                }
                else if (roles.Contains("POSTVIEWER"))
                {
                    activeRole = "POSTVIEWER";
                }
                else if (roles.Contains("E_GR"))
                {
                    activeRole = "E_GR";
                }

                System.Diagnostics.Debug.WriteLine($"=== GetPlantFilter ===");
                System.Diagnostics.Debug.WriteLine($"activeRole: '{activeRole}'");
                System.Diagnostics.Debug.WriteLine($"userId: '{userId}'");
                System.Diagnostics.Debug.WriteLine($"search: '{search}'");

                var Data = _serviceDataGR.GetPlantFilterService(activeRole, userId, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        // START zenitlaena 2602051225

        [ActionName("GetPlantFilterDetail")]
        public ActionResult GetPlantFilterDetail(string[] businessAreaIds)
        {
            try
            {
                var Data = _serviceDataGR.GetPlantFilterDetailService(businessAreaIds);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }
        // END zenitlaena 2602051225

        [ActionName("GetCreatedByFilter")]
        public ActionResult GetCreatedByFilter(string plantId, string search = null)
        {
            try
            {
                var Data = _serviceDataGR.GetCreatedByService(plantId, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        // Controller for dashboard
        [ActionName("GetReportDashboard")]
        public ActionResult GetReportDashboard(string start_date, string end_date, List<string> email = null, List<string> bsAreas = null, List<string> plantIds = null, List<string> vendors = null, List<string> regions = null)
        {
            try
            {
                HttpContext.Server.ScriptTimeout = 3600;
                if (bsAreas != null)
                    bsAreas = bsAreas.Select(s => HttpUtility.UrlDecode(s)).ToList();
                if (plantIds != null)
                    plantIds = plantIds.Select(s => HttpUtility.UrlDecode(s)).ToList();
                if (vendors != null)
                    vendors = vendors.Select(s => HttpUtility.UrlDecode(s)).ToList();
                if (regions != null)
                    regions = regions.Select(s => HttpUtility.UrlDecode(s)).ToList();

                // start zenitlaena 260307
                var emailSession = Session["Email"].ToString();

                var userRole = ((App.Web.Helper.CustomPrincipal)User).UserRole;
              
                bool isEGRAdmin = userRole.Contains("E_GR_Admin");
                // end zenitlaena 260307

                string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
                bool isAdminByEmail = false;  // zenitlaena 260307

                if (!string.IsNullOrEmpty(GRAdmins))
                {
                    List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(s => s.Trim())
                                    .ToList();
                    isAdminByEmail = AdminList.Contains(emailSession);
                }

                // start zenitlaena 260307
                bool isAdmin = isEGRAdmin || isAdminByEmail;
                bool isPostViewer = userRole.Contains("POSTVIEWER") && !isAdmin;
                // end zenitlaena 260307

                var Data = _serviceDataGR.GetDashboardReport(start_date, end_date, emailSession, email, bsAreas, plantIds, vendors, regions, isAdmin, isPostViewer); // update param zenitlaena 260307
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data

                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }

        [ActionName("GetVendorV2")]
        public ActionResult GetVendorV2(string start_date, string end_date, string search = null)
        {
            try
            {
                var Data = _serviceDataGR.GetVendorV2(start_date, end_date, search);
                if (Data.Error == true)
                {
                    var Return = new GeneralResponsesGR()
                    {
                        Error = true,
                        Message = "Error",
                        Data = Data
                    };
                    return Json(Return, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var Return = new GeneralResponsesGR()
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
                var Return = new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                };
                return Json(Return, JsonRequestBehavior.AllowGet);
            }
        }



        // Tambahan Desfara
        [ActionName("GetRegion")]
        public ActionResult GetRegion(string search = null)
        {
            try
            {
                var user = (App.Web.Helper.CustomPrincipal)User;

                string roles = user.UserRole;
                string userId = user.UserName;

                string activeRole = "";

                if (roles.Contains("E_GR_Admin"))
                {
                    activeRole = "E_GR_Admin";
                }
                else if (roles.Contains("POSTVIEWER"))
                {
                    activeRole = "POSTVIEWER";
                }
                else if (roles.Contains("E_GR"))
                {
                    activeRole = "E_GR";
                }

                var Data = _serviceDataGR.GetRegion(activeRole, userId, search);

                var Return = new GeneralResponsesGR()
                {
                    Error = Data.Error,
                    Message = Data.Error ? "Error" : "OK",
                    Data = Data
                };

                return Json(Return, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new GeneralResponsesGR()
                {
                    Error = true,
                    Message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        // Tambahan Desfara End



    }
}