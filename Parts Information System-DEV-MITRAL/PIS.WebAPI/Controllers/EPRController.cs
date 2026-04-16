using App.Data;
using App.Data.BodyRequest;
using App.Data.Domain.PR;
using App.Data.DTO.PR;
using App.Service.GR;
using App.Service.PR;
using PIS.WebAPI.Authentication;
using System;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web;
using System.IO;
using System.Net.Http.Headers;
using PIS.WebAPI.Lib;
using System.Configuration;

namespace PIS.WebAPI.Controllers
{
	[RoutePrefix("api")]
	[Office365Authorize]
	public class PRController : ApiController
	{
		private readonly PRService _prService;
		private readonly GetDataPR _serviceDataPR;

		public PRController()
		{
			_prService = new PRService();
			_serviceDataPR = new GetDataPR();
		}
		
		#region GET Methods
		[HttpGet]
		[Route("GetListDataPR")]
		public IHttpActionResult GetDataPR([FromUri] string email)
		{
			try
			{
				var data = _serviceDataPR.GetListDataPR(email);
				return Json(new GeneralResponsesPR
				{
					Error = data.Error,
					Message = data.Error ? "Error" : "OK",
					Data = data
				});
			}
			catch (Exception ex)
			{
				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = ex.Message
				});
			}
		}

		[HttpGet]
		[Route("GetDetailEmployePR")]
		public IHttpActionResult GetDetailEmployePR([FromUri] string email)
		{
			try
			{
				var data = _serviceDataPR.GetDetailEmployePR(email);
				return Json(new GeneralResponsesPR
				{
					Error = data.Error,
					Message = data.Error ? "Error" : "OK",
					Data = data
				});
			}
			catch (Exception ex)
			{
				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = ex.Message
				});
			}
		}

		[HttpGet]
		[Route("GetPRHeader/{prNumber}")]
		public IHttpActionResult GetPRHeader(string prNumber)
		{
			try
			{
				var data = _serviceDataPR.GetPRHeader(prNumber);
				return Json(new GeneralResponsesPR
				{
					Error = data.Error,
					Message = data.Error ? "Error" : "OK",
					Data = data
				});
			}
			catch (Exception ex)
			{
				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = ex.Message
				});
			}
		}

		[HttpGet]
		[Route("GetPRItem/{prNumber}")]
		public IHttpActionResult GetPRItem(string prNumber)
		{
			try
			{
				var data = _serviceDataPR.GetPRItemWithItemDist(prNumber);
				return Json(new GeneralResponsesPR
				{
					Error = data.Error,
					Message = data.Error ? "Error" : "OK",
					Data = data
				});
			}
			catch (Exception ex)
			{
				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = ex.Message
				});
			}
		}

		[HttpGet]
		[Route("GetPRApprovalLogList/{prNumber}")]
		public async Task<IHttpActionResult> GetPRApprovalLogList(string prNumber)
		{
			try
			{
                var token = Request.Properties["AccessToken"]?.ToString();
                // Validasi input
                if (string.IsNullOrWhiteSpace(prNumber))
				{
					return Json(new GeneralResponsesPR
					{
						Error = true,
						Message = "PR Number is required",
						Data = null
					});
				}

				var result = await _serviceDataPR.GetPRApprovalLogList(prNumber);

				return Json(new GeneralResponsesPR
				{
					Error = result.Error,
					Message = result.Message,
					Data = result
				});
			}
			catch (Exception ex)
			{
				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = $"An error occurred: {ex.Message}",
					Data = null
				});
			}
		}

		[HttpGet]
		[Route("GetDataApprovalPR/{email}")]
		public IHttpActionResult GetDataApprovalPR(string email)
		{
			try
			{
				var data = _serviceDataPR.GetListDataApprovalPR(email);
				return Json(new GeneralResponsesPR
				{
					Error = data.Error,
					Message = data.Error ? "Error" : "OK",
					Data = data
				});
			}
			catch (Exception ex)
			{
				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = ex.Message
				});
			}
		}

		[HttpGet]
		[Route("GetDataByPrNumber/{prNumber}")]
		public IHttpActionResult GetDataByPrNumber(string prNumber)
		{
			try
			{
				var data = _serviceDataPR.GetListDataByPrNumber(prNumber);
				return Json(new GeneralResponsesPR
				{
					Error = data.Error,
					Message = data.Error ? "Error" : "OK",
					Data = data
				});
			}
			catch (Exception ex)
			{
				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = ex.Message
				});
			}
		}
		[HttpGet]
		[Route("GetListDataItemById/{id}")]
		public IHttpActionResult GetListDataItemById(string id)
		{
			try
			{
				var data = _serviceDataPR.GetListDataItemById(long.Parse(id));
				return Json(new GeneralResponsesPR
				{
					Error = data.Error,
					Message = data.Error ? "Error" : "OK",
					Data = data
				});
			}
			catch (Exception ex)
			{

				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = ex.Message
				});
			}
		}
		[HttpGet]
		[Route("GetAllEmployePR")]
		public IHttpActionResult GetAllEmployePR([FromUri] int pageNumber = 0, [FromUri] int pageSize = 0, [FromUri] string search = "")
		{
			try
			{
				var data = _serviceDataPR.GetAllEmployePR(pageNumber, pageSize, search);
				return Json(new GeneralResponsesPR
				{
					Error = data.Error,
					Message = data.Error ? "Error" : "OK",
					Data = data
				});
			}
			catch (Exception ex)
			{
				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = ex.Message
				});
			}
		}

		[HttpGet]
		[Route("GetAllEmployeeSelectOptionPR")]
		public IHttpActionResult GetAllEmployeeSelectOptionPR([FromUri] int pageNumber = 0, [FromUri] int pageSize = 0,
			[FromUri] string search = "")
		{
			try
			{
				var data = _serviceDataPR.GetAllEmployeeSelectOptionPR(pageNumber, pageSize, search);
				return Json(new GeneralResponsesPR
				{
					Error = data.Error,
					Message = data.Error ? "Error" : "OK",
					Data = data
				});
			}
			catch (Exception ex)
			{
				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = ex.Message
				});
			}
		}

		[HttpGet]
		[Route("GetPRItemDist/{prItemId}")]
		public IHttpActionResult GetPRItemDist(long prItemId)
		{
			try
			{
				var data = _serviceDataPR.GetPRItemDist(prItemId);
				return Json(new GeneralResponsesPR
				{
					Error = data.Error,
					Message = data.Error ? "Error" : "OK",
					Data = data
				});
			}
			catch (Exception ex)
			{
				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = ex.Message
				});
			}
		}

		#endregion
		#region Centralized Integration
		[HttpPost]
		[Route("CentralizedEndpoint")]  //SyncCentralizedToEPR       
		public IHttpActionResult CentralizedSendSAP([FromBody] PRCentralizedEndpoint request)
		{
			try
			{
				var res = _prService.CentralizedEndpoint(request);
				if (res.Code == 200)
				{
					return Json(new GeneralResponsesHelperAPI
					{
						Code = res.Code,
						Reason = res.Reason,
						DataAPI = res.DataAPI
					});
				}
				else
				{
					throw new Exception(res.Reason);
				}

			}
			catch (Exception ex)
			{
				return Json(new GeneralResponsesPR
				{
					Error = true,
					Message = ex.Message
				});
			}
		}

		[HttpGet]
		[Route("CentralizedFile")]  //CentralizedFile       
		public IHttpActionResult CentralizedFile(int id)
		{
			try
			{
				var fileName = _prService.CentralizedGetFileName(id);

				if (fileName == null) return Content(HttpStatusCode.NotFound, "File not found.");

				var filePath = Path.Combine(ConfigurationManager.AppSettings["EprUploadFolderPath"], fileName);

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
				result.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");

				return ResponseMessage(result);
			}
			catch (Exception ex)
			{
				return Content(HttpStatusCode.InternalServerError, ex.Message);
			}
		}
		#endregion
	}
	public class ApprovePRRequest
	{
		public string prNumber { get; set; }
		public string email { get; set; }
	}
	public class RejectPRRequest
	{
		public string prNumber { get; set; }
		public string rejectNote { get; set; }
		public string email { get; set; }
	}
}