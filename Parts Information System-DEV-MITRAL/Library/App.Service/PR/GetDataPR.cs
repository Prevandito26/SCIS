using App.Data.Domain.PR;
using App.Data.Domain;
using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data;
using System.Data.SqlClient;
using NPOI.Util;
using Newtonsoft.Json;
using System.Net.Http;
using System.Configuration;
using App.Data.DTO.IW;

namespace App.Service.PR
{
    public class GetDataPR : PRContext
    {
        public GeneralContentPR GetListDataPR(string Email)
        {
            try
            {
                var Data = PRHeaders.Where(x => x.IsDeleted != true && x.Email.ToLower() == Email.ToLower()).OrderByDescending(pr => pr.Id).ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListDataPR = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListDataPR = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetListDataByPrNumber(string PrNumber)
        {
            try
            {
                var Data = PRHeaders.Where(x => x.IsDeleted != true && x.PrNumber== PrNumber).OrderByDescending(pr => pr.Id).ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListDataPR = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListDataPR = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetListDataItemById(long Id)
        {
            try
            {
                var Data = PRItems.Where(x =>  x.PRHeaderId == Id).OrderByDescending(pr => pr.Id).ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListDataItemPR = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListDataPR = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetListDataApprovalPR(string Email)
        {
            try
            {
                string sqlQuery = @"
                    SELECT [PRHeader].*, [PRApprovalLog].Email AS Email_Approval 
                    FROM [dbo].[PRHeader]
                    JOIN [dbo].[PRApprovalLog] ON [PRApprovalLog].PRNumber = [PRHeader].PrNumber 
                    WHERE [PRHeader].IsDeleted IS NULL 
                    AND [PRApprovalLog].Email = @pEmail
                    AND [PRApprovalLog].StatusApproval IN ('Waiting For Approval', 'Waiting For Deletion')";

                var Data = PRHeaders.SqlQuery(sqlQuery, new SqlParameter("@pEmail", Email)).ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListDataPR = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListDataPR = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetPRHeader(string prNumber)
        {
            try
            {
                string sqlQuery = @"
                        SELECT [PRHeader].* 
                        FROM [dbo].[PRHeader]
                        WHERE [PRHeader].IsDeleted IS NULL 
                        AND [PRHeader].PrNumber = @prNumber";

                var Data = PRHeaders.SqlQuery(sqlQuery, new SqlParameter("@prNumber", prNumber)).ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    GetPRHeaderData = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}",
                    ListDataPR = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetPRItem(string prNumber)
        {
            try
            {
                string sqlQuery = @"
                        SELECT
                            [PRItem].* 
                        FROM
                            [dbo].[PRHeader]
                            JOIN [dbo].[PRItem] ON [PRItem].PRHeaderId = [PRHeader].Id 
                        WHERE
                            [PRHeader].IsDeleted IS NULL 
                            AND [PRHeader].PrNumber = @prNumber";

                var Data = this.Database.SqlQuery<PRItemDB>(sqlQuery, new SqlParameter("@prNumber", prNumber)).ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    GetPRItemsData = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}",
                    ListDataPR = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetPRItemWithItemDist(string prNumber)
        {
            try
            {
                string sqlQuery = @"
                        SELECT
                            [PRItem].*,
                            (
                                SELECT *
                                FROM
                                    PRItemDist
                                WHERE
                                    PRItemDist.PRItemId = PRItem.Id
                                FOR JSON PATH
                            ) AS PRItemDistData,                           	
							( SELECT ISNULL(
								STUFF(
										(
											SELECT '; ' + ISNULL(CostCenterDist,'') FROM PRItemDist
											WHERE PRItemId = [PRItem].Id GROUP BY CostCenterDist FOR XML PATH('') 
										), 1, 1, ''
									)
							, '') ) as CostCenterDist,
							( SELECT ISNULL(
								STUFF(
										(
											SELECT '; ' + ISNULL(GLAccountDist,'') FROM PRItemDist
											WHERE PRItemId = [PRItem].Id GROUP BY GLAccountDist FOR XML PATH('') 
										), 1, 1, ''
									)
							, '') ) as GLAccountDist
                        FROM
                            [dbo].[PRHeader]
                            JOIN [dbo].[PRItem] ON [PRItem].PRHeaderId = [PRHeader].Id                             
                        WHERE
                            [PRHeader].IsDeleted IS NULL 
                            AND [PRHeader].PrNumber = @prNumber";

                var Data = this.Database.SqlQuery<PRItemDTO>(sqlQuery, new SqlParameter("@prNumber", prNumber)).ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    GetPRItemData = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}",
                    ListDataPR = null
                };
                return Return;
            }
        }
        public GeneralContentPR GetPRItems(string PrNumber)
        {
            try
            {
                var prHeaderId = PRHeaders
                    .Where(x => x.IsDeleted != true && x.PrNumber == PrNumber)
                    .Select(x => x.Id)
                    .FirstOrDefault();

                var Data = PRItems
                    .Where(x => x.PRHeaderId == prHeaderId)
                    .ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    GetPRItemsData = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListDataPR = null
                };
                return Return;
            }
        }

        public async Task<GeneralContentPR> GetPRWorkflow(string prNumber)
        {
            try
            {
                var apiData = await GetApprovalMatrixFromCentralized(prNumber);
                if(apiData != null && apiData.Any())
                {
                    var returnFromAPI = new GeneralContentPR()
                    {
                        Error = false,
                        Message = "Data from API Centralized Workflow",
                        GetPRWorkflowLogListData = apiData
                    };
                    return returnFromAPI;
                }
                return new GeneralContentPR()
                {
                    Error = false,
                    Message = "No workflow data found",
                    GetPRWorkflowLogListData = null
                };
            }
            catch (Exception ex)
            {
                var returnError = new GeneralContentPR()
                {
                    Error = true,
                    Message = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace",
                    GetPRWorkflowLogListData = null
                };
                return returnError;
            }

        }

        public async Task<GeneralContentPR> GetPRApprovalLogList(string prNumber)
        {
            try
            {
                //Data Centralized
                var apiData = await GetApprovalLogFromCentralized(prNumber);               
                if (apiData != null && apiData.Any())
                {
                    var returnFromAPI = new GeneralContentPR()
                    {
                        Error = false,
                        Message = "Data from API Centralized Approval",
                        GetPRApprovalLogListData = apiData
                    };
                    return returnFromAPI;
                }

                //Data EPR
                string sqlQuery = @"
                SELECT [PRApprovalLog].* 
                FROM [dbo].[PRApprovalLog]
                WHERE [PRApprovalLog].PRNumber = @prNumber";

                var dataFromDB = PRApprovalLogs.SqlQuery(sqlQuery, new SqlParameter("@prNumber", prNumber)).ToList();

                var returnFromDB = new GeneralContentPR()
                {
                    Error = false,
                    Message = dataFromDB.Any() ? "Data from Database" : "No data found",
                    GetPRApprovalLogListData = dataFromDB
                };
                return returnFromDB;
            }
            catch (Exception ex)
            {
                var returnError = new GeneralContentPR()
                {
                    Error = true,
                    Message = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}",
                    GetPRApprovalLogListData = null
                };
                return returnError;
            }
        }
        
        public GeneralContentPR GetDetailEmployePR(string Email)
        {
            try
            {
                var Data = PREmployeeMaster.Where(x => x.Email.ToLower() == Email.ToLower()).ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    Employee = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message
                    
                };
                return Return;
            }
        }

        public GeneralContentPR GetAllEmployePR(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                var query = PREmployeeMaster.AsQueryable();
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.Employee_Name.Contains(searchQuery) || es.Email.Contains(searchQuery));
                }
                var orderedQuery = query.OrderBy(es => es.Employee_Id);
                var paginatedData = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    Employee = paginatedData
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message

                };
                return Return;
            }
        }

        public GeneralContentPR GetAllEmployeeSelectOptionPR(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                var query = PREmployeeMaster.AsQueryable();
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.Employee_Name.Contains(searchQuery) || es.Email.Contains(searchQuery));
                }
                var orderedQuery = query.OrderBy(es => es.Employee_Id);
                var paginatedData = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    Employee = paginatedData
                };

                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message

                };
                return Return;
            }
        }

        public GeneralContentPR GetPRItemDist(long prItemId)
        {
            try
            {
                var query = PRItemsDist.AsQueryable();
                query = query.Where(x => x.PRItemId == prItemId);

                var Data = query.ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListDataItemDistPR = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}",
                    ListDataItemDistPR = null
                };
                return Return;
            }
        }

        public async Task<List<FilesStatusHistoryDTO>> GetApprovalMatrixFromCentralized(string documentNumber)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var centralizedUrl = ConfigurationManager.AppSettings["Centralized_Endpoint"];
                    var bearerToken = "DEV.MODE"; //for dev;
                    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);

                    var taskDetailUrl = $"{centralizedUrl}/api/MyWorkflow";
                    var taskDetailFormData = new MultipartFormDataContent();
                    taskDetailFormData.Add(new StringContent(documentNumber), "documentNumber");
                    var taskDetailResponse = await httpClient.PostAsync(taskDetailUrl, taskDetailFormData);
                    if (!taskDetailResponse.IsSuccessStatusCode)
                        return new List<FilesStatusHistoryDTO>();

                    var taskDetailJsonResponse = await taskDetailResponse.Content.ReadAsStringAsync();
                    dynamic taskDetailApiResponse = JsonConvert.DeserializeObject(taskDetailJsonResponse);
                    if (taskDetailApiResponse?.Data == null)
                        return new List<FilesStatusHistoryDTO>();

                    var dataList = ((IEnumerable<dynamic>)taskDetailApiResponse.Data).ToList();


                    var approvalDates = new Dictionary<string, DateTime?>();

                    try
                    {
                        var logUrl = $"{centralizedUrl}/api/MyLog";
                        var logFormData = new MultipartFormDataContent();
                        logFormData.Add(new StringContent(documentNumber), "documentNumber");
                        var logResponse = await httpClient.PostAsync(logUrl, logFormData);

                        if (logResponse.IsSuccessStatusCode)
                        {
                            var logJsonResponse = await logResponse.Content.ReadAsStringAsync();
                            dynamic logApiResponse = JsonConvert.DeserializeObject(logJsonResponse);

                            if (logApiResponse?.Data != null)
                            {
                                var logDataList = ((IEnumerable<dynamic>)logApiResponse.Data).ToList();


                                foreach (var logItem in logDataList)
                                {
                                    try
                                    {
                                        string approverUser = logItem.Approver_User?.ToString() ?? "";
                                        string sequence = logItem.Sequence?.ToString() ?? "";
                                        string key = $"{approverUser}_{sequence}";

                                        DateTime? approvalDate = null;
                                        if (logItem.Created_Date != null)
                                        {
                                            string dateString = logItem.Created_Date.ToString();
                                            DateTime logParsedDate;
                                            if (DateTime.TryParse(dateString, out logParsedDate))
                                            {
                                                approvalDate = logParsedDate;
                                            }
                                        }

                                        approvalDates[key] = approvalDate;
                                    }
                                    catch
                                    {

                                        continue;
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {

                    }

                    // Process main data
                    var sequenceGroups = dataList.GroupBy(x => Convert.ToInt32(x.Sequence)).ToList();
                    var duplicateSequences = sequenceGroups.Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();

                    return dataList.Select(x =>
                    {
                        try
                        {
                            string approverUser = x.Approver_User?.ToString() ?? "";
                            string sequence = x.Sequence?.ToString() ?? "";
                            string key = $"{approverUser}_{sequence}";

                            // CreatedDate logic
                            DateTime? createdDate = null;
                            string approvalStatus = x.Approval_Status?.ToString() ?? "";


                            if (!approvalStatus.Contains("Waiting") && !approvalStatus.Contains("Queue"))
                            {

                                if (approvalDates.ContainsKey(key) && approvalDates[key].HasValue)
                                {
                                    createdDate = approvalDates[key];
                                }
                                else if (x.Created_Date != null)
                                {
                                    string fallbackDateString = x.Created_Date.ToString();
                                    DateTime fallbackDate;
                                    if (DateTime.TryParse(fallbackDateString, out fallbackDate))
                                    {
                                        createdDate = fallbackDate;
                                    }
                                }
                            }


                            DateTime? updatedDate = null;
                            if (x.Created_Date != null)
                            {
                                string updatedDateString = x.Created_Date.ToString();
                                DateTime parsedUpdatedDate;
                                if (DateTime.TryParse(updatedDateString, out parsedUpdatedDate))
                                {
                                    updatedDate = parsedUpdatedDate;
                                }
                            }

                            return new FilesStatusHistoryDTO
                            {
                                FilesStatusHistoryId = Convert.ToInt32(x.Transaction_Id),
                                EmployeeId = approverUser,
                                DocumentId = null,
                                PositionName = duplicateSequences.Contains(Convert.ToInt32(x.Sequence))
                                ? x.Role_Name?.ToString() ?? ""
                                : x.Position_Approver?.ToString() ?? "",
                                FullName = x.Approver_Name?.ToString() ?? "",
                                Status = x.Approval_Status?.ToString() ?? "",
                                StatusDescription = x.Approval_Status?.ToString() ?? "",
                                Description = x.Role_Name?.ToString() ?? "",
                                CreatedDate = createdDate,
                                CreatedBy = approverUser,
                                UpdatedDate = updatedDate,
                                UpdatedBy = approverUser,
                                IsActive = true
                            };
                        }
                        catch
                        {

                            return new FilesStatusHistoryDTO
                            {
                                FilesStatusHistoryId = 0,
                                EmployeeId = "",
                                DocumentId = null,
                                PositionName = "",
                                FullName = "",
                                Status = "",
                                StatusDescription = "",
                                Description = "",
                                CreatedDate = null,
                                CreatedBy = "",
                                UpdatedDate = null,
                                UpdatedBy = "",
                                IsActive = true
                            };
                        }
                    }).Where(x => x.FilesStatusHistoryId > 0).ToList();
                }
            }
            catch (Exception ex)
            {
                return new List<FilesStatusHistoryDTO>();
            }
        }

        private async Task<List<PRApprovalLog>> GetApprovalLogFromCentralized(string documentNumber)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var centralizedUrl = ConfigurationManager.AppSettings["Centralized_Endpoint"];
                    var url = $"{centralizedUrl}/api/MyApprovalLog";

                    var formData = new MultipartFormDataContent();
                    formData.Add(new StringContent(documentNumber), "documentNumber");
                    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "DEV.MODE");
                    var response = await httpClient.PostAsync(url, formData);

                    if (!response.IsSuccessStatusCode)
                        return new List<PRApprovalLog>();

                    try
                    {
                        var jsonResponse = await response.Content.ReadAsStringAsync();
                        dynamic apiResponse = JsonConvert.DeserializeObject(jsonResponse);

                        if (apiResponse?.Data == null)
                            return new List<PRApprovalLog>();

                        return ((IEnumerable<dynamic>)apiResponse.Data).Select(x => new PRApprovalLog
                        {
                            Id = (long)((int)x.TransactionID * 1000 + (int)x.Sequence),
                            PRNumber = (string)x.DocumentNumber ?? "",
                            Email = (string)(x.ApproverEmail ?? x.Email) ?? "",
                            Employee_Vendor = (string)(x.ApproverUser ?? x.EmployeeLogin) ?? "",
                            Employee_Name = (string)(x.ApproverName ?? x.EmployeeName) ?? "",
                            StatusApproval = (string)x.ApprovalStatus ?? "",
                            StepApproval = (int)x.Sequence,
                            RejectedNote = (string)x.ApprovalStatus == "Rejected" ? (string)x.Comment : null,
                            ApprovalDate = (DateTime?)x.ApprovalDate,
                            RejectedDate = (string)x.ApprovalStatus == "Rejected"
                                          ? (DateTime?)x.ApprovalDate : null
                        }).ToList();
                    }
                    catch
                    {
                        return new List<PRApprovalLog>();
                    }
                }
            }
            catch
            {
                return new List<PRApprovalLog>();
            }
        }


        public GeneralContentPR GetUserXupjByMultipleEmailsForCentralized(List<string> emails)
        {
            try
            {
                if (emails == null || !emails.Any())
                {
                    return new GeneralContentPR()
                    {
                        Error = true,
                        Message = "Email list cannot be null or empty",
                        Employee = null
                    };
                }

                var emailList = emails.Where(e => !string.IsNullOrWhiteSpace(e))
                                      .Select(e => e.Trim())
                                      .ToList();

                if (!emailList.Any())
                {
                    return new GeneralContentPR()
                    {
                        Error = true,
                        Message = "No valid emails provided",
                        Employee = null
                    };
                }                
                var parameters = new List<SqlParameter>();
                var placeholders = new List<string>();

                for (int i = 0; i < emailList.Count; i++)
                {
                    string paramName = $"@email{i}";
                    placeholders.Add(paramName);
                    parameters.Add(new SqlParameter(paramName, emailList[i]));
                }

                string sqlQuery = $@"
                SELECT *
                FROM dbo.EmployeeMaster 
                WHERE Email IN ({string.Join(",", placeholders)})";
                var Data = PREmployeeMaster.SqlQuery(sqlQuery, parameters.ToArray()).ToList();

                return new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    Employee = Data
                };
            }
            catch (Exception ex)
            {
                return new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    Employee = null
                };
            }
        }
    }
}
