using App.Data;
using App.Data.Domain;
using App.Data.Domain.EMCS;
using App.Data.Domain.POST;
using App.Data.Domain.PR;
using App.Data.DTO.PR;
using App.Framework;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace App.Service.PR
{
    public class ReportPrService :PRContext
    {
        public GeneralContentPR GetReportPr(string from = null, string to = null, string prStatus = null, string sapStatus = null, string createdBy = null, string deptBranch = null, string purchasingGroup = null, string businessArea = null, string plant = null, string materialGroup = null, string valuationClass = null)
        {
			try
			{
				var query = ReportPr.AsQueryable();
				if (!string.IsNullOrEmpty(from) || !string.IsNullOrEmpty(to) || !string.IsNullOrEmpty(prStatus) || !string.IsNullOrEmpty(sapStatus) || !string.IsNullOrEmpty(createdBy) || !string.IsNullOrEmpty(deptBranch) || !string.IsNullOrEmpty(purchasingGroup) || !string.IsNullOrEmpty(businessArea) || !string.IsNullOrEmpty(plant) || !string.IsNullOrEmpty(materialGroup) || !string.IsNullOrEmpty(valuationClass))
				{
					if (!string.IsNullOrEmpty(from) && !string.IsNullOrEmpty(to))
					{
                        DateTime fromDate = DateTime.ParseExact(from, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                        DateTime toDate = DateTime.ParseExact(to, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                        query = query.Where(es => es.RequestDate >= fromDate && es.RequestDate <= toDate);
                    } else
                    {
                        query = query.Where(es => es.RequestDate.HasValue && es.RequestDate.Value.Year == DateTime.Now.Year);
                    }

					if (!string.IsNullOrEmpty(prStatus) || !string.IsNullOrEmpty(sapStatus))
					{
						query = query.Where(es => es.PrStatus.Equals(prStatus) || es.SAPStatus.Equals(sapStatus));
					}

					if (!string.IsNullOrEmpty(createdBy))
					{
						if (createdBy != "\"\"" && createdBy != "null")
						{
							createdBy = createdBy.Replace("\\\"", "\"");
							JavaScriptSerializer serializer = new JavaScriptSerializer();
							string[] arrayCreatedBy = serializer.Deserialize<string[]>(createdBy);
                            query = query.Where(es => arrayCreatedBy.Contains(es.EUSNEmployee) || arrayCreatedBy.Contains(es.SNEmployee1) || arrayCreatedBy.Contains(es.SNEmployee2) || arrayCreatedBy.Contains(es.SNEmployee3) || arrayCreatedBy.Contains(es.SNEmployee4) || arrayCreatedBy.Contains(es.SNEmployee5) || arrayCreatedBy.Contains(es.SNEmployee6) || arrayCreatedBy.Contains(es.SNEmployee7));
                        }
					}

                    if (!string.IsNullOrEmpty(deptBranch))
                    {
                        if (deptBranch != "\"\"" && deptBranch != "null")
                        {
                            deptBranch = deptBranch.Replace("\\\"", "\"");
                            JavaScriptSerializer serializer = new JavaScriptSerializer();
                            string[] arrayDeptBranch = serializer.Deserialize<string[]>(deptBranch);
                            query = query.Where(es => arrayDeptBranch.Contains(es.EUDepartementBranch));
                        }
                    }

                    if (!string.IsNullOrEmpty(purchasingGroup))
					{
						if (purchasingGroup != "\"\"" && purchasingGroup != "null")
						{
							purchasingGroup = purchasingGroup.Replace("\\\"", "\"");
							JavaScriptSerializer serializer = new JavaScriptSerializer();
							string[] arrayPurchasingGroup = serializer.Deserialize<string[]>(purchasingGroup);
							query = query.Where(es => arrayPurchasingGroup.Contains(es.PurchasingGroup));
						}
					}

                    if (!string.IsNullOrEmpty(businessArea))
                    {
                        if (businessArea != "\"\"" && businessArea != "null")
                        {
                            businessArea = businessArea.Replace("\\\"", "\"");
                            JavaScriptSerializer serializer = new JavaScriptSerializer();
                            string[] arrayBusinessArea = serializer.Deserialize<string[]>(businessArea);
                            query = query.Where(es => arrayBusinessArea.Contains(es.EUBusinessArea));
                        }
                    }

                    if (!string.IsNullOrEmpty(plant))
                    {
                        if (plant != "\"\"" && plant != "null")
                        {
                            plant = plant.Replace("\\\"", "\"");
                            JavaScriptSerializer serializer = new JavaScriptSerializer();
                            string[] arrayPlant = serializer.Deserialize<string[]>(plant);
                            query = query.Where(es => arrayPlant.Contains(es.PlantID) || arrayPlant.Contains(es.PlantDescription));
                        }
                    }

                    if (!string.IsNullOrEmpty(materialGroup))
                    {
                        if (materialGroup != "\"\"" && materialGroup != "null")
                        {
                            materialGroup = materialGroup.Replace("\\\"", "\"");
                            JavaScriptSerializer serializer = new JavaScriptSerializer();
                            string[] arrayMaterialGroup = serializer.Deserialize<string[]>(materialGroup);
                            query = query.Where(es => arrayMaterialGroup.Contains(es.MaterialGroup) || arrayMaterialGroup.Contains(es.MaterialGroupDescription));
                        }
                    }

                    if (!string.IsNullOrEmpty(valuationClass))
                    {
                        if (valuationClass != "\"\"" && valuationClass != "null")
                        {
                            valuationClass = valuationClass.Replace("\\\"", "\"");
                            JavaScriptSerializer serializer = new JavaScriptSerializer();
                            string[] arrayValuationClass = serializer.Deserialize<string[]>(valuationClass);
                            query = query.Where(es => arrayValuationClass.Contains(es.ValuationClass) || arrayValuationClass.Contains(es.ValuationClassDescription) );
                        }
                    }
                }
				var orderedQuery = query.OrderBy(es => es.PRNumber);
				var paginatedData = orderedQuery
					.Select(es => new ReportPrDTO
					{	
						Id = es.Id,
						PrStatus = es.PrStatus,
						SAPStatus = es.SAPStatus,
						EUSNEmployee = es.EUSNEmployee,
						EURequestName = es.EURequestName,
						EUBusinessArea = es.EUBusinessArea,
						EUDepartementBranch = es.EUDepartementBranch,
                        PlantID = es.PlantDescription,
						PurchasingGroup = es.PurchasingGroup,
						PurchasingGroupDescription = es.PurchasingGroupDescription,
						PurchasingOrganization = es.PurchasingOrganization,
						PurchasingOrganizationDescription = es.PurchasingOrganizationDescription,
						PRNumber = es.PRNumber,
						PrNumberSAP = es.PrNumberSAP,
						PrType = es.PrType,
                        PrTypeDescription = es.PrTypeDescription,
                        RequestDate = es.RequestDate,
						SNEmployee = es.SNEmployee,
						RequestName = es.RequestName,
						LastApprovalDate = es.LastApprovalDate,
						MaterialGroup = es.MaterialGroup,
						MaterialGroupDescription = es.MaterialGroupDescription,
						MM_SM_Number = es.MM_SM_Number,
						DescriptionItem = es.DescriptionItem,
						Quantity = es.Quantity,
						UOM = es.UOM,
						Currency = es.Currency,
						UnitPrice = es.UnitPrice,
						TotalPrice = es.TotalPrice,
						Nakisa = es.Nakisa,
						AccountAssignment = es.AccountAssignment,
						AccountAssignmentDescription = es.AccountAssignmentDescription,
						ItemCategory = es.ItemCategory,
						ValuationClass = es.ValuationClass,
						ValuationClassDescription = es.ValuationClassDescription,
						GLAccount = es.GLAccount,
						GLAccountDescription = es.GLAccountDescription,
						RTN = es.RTN,
						DeliveryAddress = es.DeliveryAddress,
						SourceOfSupply = es.SourceOfSupply,
                        SourceOfSupplyDescription = es.SourceOfSupplyDescription,
						SNEmployee1 = es.SNEmployee1,
                        Name1 = es.Name1,
						Date1 = es.Date1,
						LeadTime1 = es.LeadTime1,
						SNEmployee2 = es.SNEmployee2,
						Name2 = es.Name2,
						Date2 = es.Date2,
						LeadTime2 = es.LeadTime2,
						SNEmployee3 = es.SNEmployee3,
						Name3 = es.Name3,
						Date3 = es.Date3,
						LeadTime3 = es.LeadTime3,
						SNEmployee4 = es.SNEmployee4,
						Name4 = es.Name4,
						Date4 = es.Date4,
						LeadTime4 = es.LeadTime4,
						SNEmployee5 = es.SNEmployee5,
						Name5 = es.Name5,
						Date5 = es.Date5,
						LeadTime5 = es.LeadTime5,
						SNEmployee6 = es.SNEmployee6,
						Name6 = es.Name6,
						Date6 = es.Date6,
						LeadTime6 = es.LeadTime6,
						SNEmployee7 = es.SNEmployee7,
						Name7 = es.Name7,
						Date7 = es.Date7,
						LeadTime7 = es.LeadTime7,
						SNEmployee8 = es.SNEmployee8,
						Name8 = es.Name8,
						Date8 = es.Date8,
						LeadTime8 = es.LeadTime8,
					})
					.ToList();
                string raw = query.ToString();
                Console.WriteLine(raw);
                var Return = new GeneralContentPR()
                {
                    Error = false,
					Message = "OK",
					ListReportPr = paginatedData
				};

				return Return;

			}
			catch (Exception ex)
			{
				var message = ex.Message;
				if (ex.InnerException != null) { 
					message = ex.InnerException.Message; 
				} else { 
					message = ex.Message; 
				}
				var Return = new GeneralContentPR()
				{
					Error = true,
					Message = message,
					ListReportPr = null
				};
				return Return;
			}
        }

        public GeneralContentPR GetReportPrNew(
            string from = null,
            string to = null,
            string prStatus = null,
            string sapStatus = null,
            string email = null,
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
                if (email == null)
                {
                    var ReturnS = new GeneralContentPR()
                    {
                        Error = true,
                        Message = "Your session has expired. Please log in again to continue.",
                        ListCardReport = null
                    };
                    return ReturnS;
                }

                string createdBy = null;
                string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
                bool IsAdmin = false;
                string UserPlant = string.Empty;

                List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim()).ToList();
                List<string> PrApprovalInList = new List<string>();

                if (AdminList.Count > 0)
                {
                    IsAdmin = AdminList.Contains(email);
                }

                var emp = PREmployeeMaster.Where(p => p.Email == email).FirstOrDefault();
                if (emp != null)
                {
                    createdBy = emp.SAP_User_ID;

                    var prApprvIn = PRApprovalLogs
                        .Where(p => p.Employee_Vendor.Trim() == emp.Employee_Vendor.Trim())
                        .GroupBy(p => p.PRNumber)
                        .Select(group => group.Key)
                        .ToList();

                    PrApprovalInList.AddRange(prApprvIn);

                    var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_Id).FirstOrDefault();
                    if (EmpPlant != null)
                    {
                        UserPlant = EmpPlant.PlantId;
                    }
                }

                var query = ReportPr.AsQueryable();

                if (!IsAdmin)
                {
                    if (!string.IsNullOrEmpty(createdBy) && !string.IsNullOrEmpty(UserPlant)) // Requestor - Branch Management - Approver
                    {
                        query = query
                            .Where(rp =>
                                rp.SNEmployee == createdBy
                                || rp.SNEmployee1 == createdBy
                                || rp.SNEmployee2 == createdBy
                                || rp.SNEmployee3 == createdBy
                                || rp.SNEmployee4 == createdBy
                                || rp.SNEmployee5 == createdBy
                                || rp.SNEmployee6 == createdBy
                                || rp.SNEmployee7 == createdBy
                                || rp.SNEmployee8 == createdBy
                                || rp.EUSNEmployee == createdBy
                                || rp.PlantID == UserPlant
                                || PrApprovalInList.Contains(rp.PRNumber)
                            );
                    }
                    else // requestor Only
                    {
                        query = query
                            .Where(rp =>
                                rp.SNEmployee == createdBy
                                || rp.SNEmployee1 == createdBy
                                || rp.SNEmployee2 == createdBy
                                || rp.SNEmployee3 == createdBy
                                || rp.SNEmployee4 == createdBy
                                || rp.SNEmployee5 == createdBy
                                || rp.SNEmployee6 == createdBy
                                || rp.SNEmployee7 == createdBy
                                || rp.SNEmployee8 == createdBy
                                || rp.EUSNEmployee == createdBy
                            );
                    }
                }
                
                if (
                    !string.IsNullOrEmpty(from) 
                    || !string.IsNullOrEmpty(to) 
                    || !string.IsNullOrEmpty(prStatus) 
                    || !string.IsNullOrEmpty(sapStatus) 
                    || !string.IsNullOrEmpty(createdBy) 
                    || !string.IsNullOrEmpty(deptBranch) 
                    || !string.IsNullOrEmpty(purchasingGroup) 
                    || !string.IsNullOrEmpty(businessArea) 
                    || !string.IsNullOrEmpty(plant) 
                    || !string.IsNullOrEmpty(materialGroup) 
                    || !string.IsNullOrEmpty(valuationClass)
                    )
                    {
                    if (!string.IsNullOrEmpty(from) && !string.IsNullOrEmpty(to))
                    {
                        DateTime fromDate = DateTime.ParseExact(from, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                        DateTime toDate = DateTime.ParseExact(to, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                        query = query.Where(es => es.RequestDate >= fromDate && es.RequestDate <= toDate);
                    }

                    if (!string.IsNullOrEmpty(prStatus) || !string.IsNullOrEmpty(sapStatus))
                    {
                        query = query.Where(es => es.PrStatus.Equals(prStatus) || es.SAPStatus.Equals(sapStatus));
                    }

                    if (!string.IsNullOrEmpty(purchasingGroup))
                    {
                        if (purchasingGroup != "\"\"" && purchasingGroup != "null")
                        {
                            purchasingGroup = purchasingGroup.Replace("\\\"", "\"");
                            JavaScriptSerializer serializer = new JavaScriptSerializer();
                            string[] arrayPurchasingGroup = serializer.Deserialize<string[]>(purchasingGroup);
                            query = query.Where(es => arrayPurchasingGroup.Contains(es.PurchasingGroup));
                        }
                    }

                    if (!string.IsNullOrEmpty(businessArea))
                    {
                        if (businessArea != "\"\"" && businessArea != "null")
                        {
                            businessArea = businessArea.Replace("\\\"", "\"");
                            JavaScriptSerializer serializer = new JavaScriptSerializer();
                            string[] arrayBusinessArea = serializer.Deserialize<string[]>(businessArea);
                            query = query.Where(es => arrayBusinessArea.Contains(es.EUBusinessArea));
                        }
                    }

                    if (!string.IsNullOrEmpty(plant))
                    {
                        if (plant != "\"\"" && plant != "null")
                        {
                            plant = plant.Replace("\\\"", "\"");
                            JavaScriptSerializer serializer = new JavaScriptSerializer();
                            string[] arrayPlant = serializer.Deserialize<string[]>(plant);
                            query = query.Where(es => arrayPlant.Contains(es.PlantID) || arrayPlant.Contains(es.PlantDescription));
                        }
                    }

                    if (!string.IsNullOrEmpty(materialGroup))
                    {
                        if (materialGroup != "\"\"" && materialGroup != "null")
                        {
                            materialGroup = materialGroup.Replace("\\\"", "\"");
                            JavaScriptSerializer serializer = new JavaScriptSerializer();
                            string[] arrayMaterialGroup = serializer.Deserialize<string[]>(materialGroup);
                            query = query.Where(es => arrayMaterialGroup.Contains(es.MaterialGroup) || arrayMaterialGroup.Contains(es.MaterialGroupDescription));
                        }
                    }

                    if (!string.IsNullOrEmpty(valuationClass))
                    {
                        if (valuationClass != "\"\"" && valuationClass != "null")
                        {
                            valuationClass = valuationClass.Replace("\\\"", "\"");
                            JavaScriptSerializer serializer = new JavaScriptSerializer();
                            string[] arrayValuationClass = serializer.Deserialize<string[]>(valuationClass);
                            query = query.Where(es => arrayValuationClass.Contains(es.ValuationClass) || arrayValuationClass.Contains(es.ValuationClassDescription));
                        }
                    }
                }
                var orderedQuery = query.OrderBy(es => es.PRNumber);
                var paginatedData = orderedQuery
                    .Select(es => new ReportPrDTO
                    {
                        Id = es.Id,
                        PrStatus = es.PrStatus,
                        SAPStatus = es.SAPStatus,
                        EUSNEmployee = es.EUSNEmployee,
                        EURequestName = es.EURequestName,
                        EUBusinessArea = es.EUBusinessArea,
                        EUDepartementBranch = es.EUDepartementBranch,
                        PlantID = es.PlantDescription,
                        PurchasingGroup = es.PurchasingGroup,
                        PurchasingGroupDescription = es.PurchasingGroupDescription,
                        PurchasingOrganization = es.PurchasingOrganization,
                        PurchasingOrganizationDescription = es.PurchasingOrganizationDescription,
                        PRNumber = es.PRNumber,
                        PrNumberSAP = es.PrNumberSAP,
                        PrType = es.PrType,
                        PrTypeDescription = es.PrTypeDescription,
                        RequestDate = es.RequestDate,
                        SNEmployee = es.SNEmployee,
                        RequestName = es.RequestName,
                        LastApprovalDate = es.LastApprovalDate,
                        MaterialGroup = es.MaterialGroup,
                        MaterialGroupDescription = es.MaterialGroupDescription,
                        MM_SM_Number = es.MM_SM_Number,
                        DescriptionItem = es.DescriptionItem,
                        Quantity = es.Quantity,
                        UOM = es.UOM,
                        Currency = es.Currency,
                        UnitPrice = es.UnitPrice,
                        TotalPrice = es.TotalPrice,
                        Nakisa = es.Nakisa,
                        AccountAssignment = es.AccountAssignment,
                        AccountAssignmentDescription = es.AccountAssignmentDescription,
                        ItemCategory = es.ItemCategory,
                        ValuationClass = es.ValuationClass,
                        ValuationClassDescription = es.ValuationClassDescription,
                        GLAccount = es.GLAccount,
                        GLAccountDescription = es.GLAccountDescription,
                        RTN = es.RTN,
                        DeliveryAddress = es.DeliveryAddress,
                        SourceOfSupply = es.SourceOfSupply,
                        SourceOfSupplyDescription = es.SourceOfSupplyDescription,
                        SNEmployee1 = es.SNEmployee1,
                        Name1 = es.Name1,
                        Date1 = es.Date1,
                        LeadTime1 = es.LeadTime1,
                        SNEmployee2 = es.SNEmployee2,
                        Name2 = es.Name2,
                        Date2 = es.Date2,
                        LeadTime2 = es.LeadTime2,
                        SNEmployee3 = es.SNEmployee3,
                        Name3 = es.Name3,
                        Date3 = es.Date3,
                        LeadTime3 = es.LeadTime3,
                        SNEmployee4 = es.SNEmployee4,
                        Name4 = es.Name4,
                        Date4 = es.Date4,
                        LeadTime4 = es.LeadTime4,
                        SNEmployee5 = es.SNEmployee5,
                        Name5 = es.Name5,
                        Date5 = es.Date5,
                        LeadTime5 = es.LeadTime5,
                        SNEmployee6 = es.SNEmployee6,
                        Name6 = es.Name6,
                        Date6 = es.Date6,
                        LeadTime6 = es.LeadTime6,
                        SNEmployee7 = es.SNEmployee7,
                        Name7 = es.Name7,
                        Date7 = es.Date7,
                        LeadTime7 = es.LeadTime7,
                        SNEmployee8 = es.SNEmployee8,
                        Name8 = es.Name8,
                        Date8 = es.Date8,
                        LeadTime8 = es.LeadTime8,
                    })
                    .ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListReportPr = paginatedData
                };

                return Return;

            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                else
                {
                    message = ex.Message;
                }
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = message,
                    ListReportPr = null
                };
                return Return;
            }
        }
        public GeneralContentPR GetDeptBranch()
        {
            try
            {
                var query = ReportPr.AsQueryable();
                var orderedQuery = query.OrderBy(es => es.PRNumber);
                var paginatedData = orderedQuery
                    .Select(es => new SelectOptionPrDTO
                    {
						id = es.EUDepartementBranch,
                        text = es.EUDepartementBranch,
                    })
                    .ToList();

                // Get distinct values based on EUDepartementBranch
                var distinctData = paginatedData
                    .GroupBy(x => x.id)
                    .Select(group => group.First())
					.Where(x => x.id != null)
                    .ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSelectOption = distinctData
                };

                return Return;

            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                else
                {
                    message = ex.Message;
                }
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = message,
                    ListSelectOption = null
                };
                return Return;
            }
        }
		public GeneralContentPR GetCardReport(string createdBy = null, string deptBranch = null)
		{
			try
			{
                // var reportPrCounts = (from rp in ReportPr
                //                       where rp.SNEmployee.Contains(createdBy)
				// 						|| rp.SNEmployee1.Contains(createdBy) || rp.SNEmployee2.Contains(createdBy)
				// 						|| rp.SNEmployee3.Contains(createdBy) || rp.SNEmployee4.Contains(createdBy)
				// 						|| rp.SNEmployee5.Contains(createdBy) || rp.SNEmployee6.Contains(createdBy)
				// 						|| rp.SNEmployee7.Contains(createdBy) || rp.SNEmployee8.Contains(createdBy)
                //                       group rp by rp.PrStatus == null && rp.SAPStatus.Contains("Approved") ? "Approved (SAPStatus)" :
                //                                    rp.PrStatus == null && rp.SAPStatus.Contains("Rejected By SAP") ? "Rejected By SAP" :
                //                                    rp.PrStatus into g
                //                       select new
                //                       {
                //                           Status = g.Key,
                //                           Count = g.Count()
                //                       });

                var baseQuery = ReportPrHeader.AsQueryable();
                if (!string.IsNullOrEmpty(createdBy))
                {
                    baseQuery = baseQuery.Where(rp => rp.SNEmployee == createdBy
                                                || rp.SNEmployee1 == createdBy
                                                || rp.SNEmployee2 == createdBy
                                                || rp.SNEmployee3 == createdBy
                                                || rp.SNEmployee4 == createdBy
                                                || rp.SNEmployee5 == createdBy
                                                || rp.SNEmployee6 == createdBy
                                                || rp.SNEmployee7 == createdBy
                                                || rp.SNEmployee8 == createdBy
                                                || rp.EUSNEmployee == createdBy);
                }

                if (!string.IsNullOrEmpty(deptBranch))
                {
                    baseQuery = baseQuery.Where(rp => rp.EUDepartementBranch == deptBranch);
                }

                var reportPrCounts = baseQuery
                    .GroupBy(rp => rp.PrStatus == null && rp.SAPStatus.Contains("Approved") ? "Approved (SAPStatus)" :
                                rp.PrStatus == null && rp.SAPStatus.Contains("Rejected By SAP") ? "Rejected By SAP" :
                                rp.PrStatus)
                    .Select(g => new
                    {
                        Status = g.Key,
                        Count = g.Count()
                    }).ToList();

                var results = reportPrCounts.Select(es => new ReportCardPrDTO
				{
					Status = es.Status,
					Count = es.Count
				}).ToList();

				var Return = new GeneralContentPR()
				{
					Error = false,
					Message = "OK",
					ListCardReport = results
				};

				return Return;
			}
			catch (Exception ex)
			{
				var message = ex.Message;
				if (ex.InnerException != null)
				{
					message = ex.InnerException.Message;
				}
				else
				{
					message = ex.Message;
				}
				var Return = new GeneralContentPR()
				{
					Error = true,
					Message = message,
					ListCardReport = null
				};
				return Return;
			}
		}

        public GeneralContentPR GetCardReportNew(string email)
        {
            try
            {
                if(email == null)
                {
                    var ReturnS = new GeneralContentPR()
                    {
                        Error = true,
                        Message = "Your session has expired. Please log in again to continue.",
                        ListCardReport = null
                    };
                    return ReturnS;
                }

                string createdBy = null;
                string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
                bool IsAdmin = false;
                string UserPlant = string.Empty;

                List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim()).ToList();
                List<string> PrApprovalInList = new List<string>();

                if (AdminList.Count > 0)
                {
                    IsAdmin = AdminList.Contains(email);
                }

                var emp = PREmployeeMaster.Where(p => p.Email == email).FirstOrDefault();
                if (emp != null)
                {
                    createdBy = emp.SAP_User_ID;

                    var prApprvIn = PRApprovalLogs
                        .Where(p => p.Employee_Vendor.Trim() == emp.Employee_Vendor.Trim())
                        .GroupBy(p => p.PRNumber)
                        .Select(group => group.Key)
                        .ToList();

                    PrApprovalInList.AddRange(prApprvIn);

                    var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_Id).FirstOrDefault();
                    if (EmpPlant != null)
                    {
                        UserPlant = EmpPlant.PlantId;
                    }
                }

                var baseQuery = ReportPrHeader.AsQueryable();
                if (!IsAdmin) //Admin
                {
                    if (!string.IsNullOrEmpty(createdBy) && !string.IsNullOrEmpty(UserPlant)) // Requestor - Branch Management - Approver
                    {
                        baseQuery = baseQuery
                            .Where(rp =>
                                rp.SNEmployee == createdBy
                                || rp.SNEmployee1 == createdBy
                                || rp.SNEmployee2 == createdBy
                                || rp.SNEmployee3 == createdBy
                                || rp.SNEmployee4 == createdBy
                                || rp.SNEmployee5 == createdBy
                                || rp.SNEmployee6 == createdBy
                                || rp.SNEmployee7 == createdBy
                                || rp.SNEmployee8 == createdBy
                                || rp.EUSNEmployee == createdBy
                                || rp.PlantID == UserPlant
                                || PrApprovalInList.Contains(rp.PRNumber)
                            );
                    }
                    else // requestor Only
                    {
                        baseQuery = baseQuery
                            .Where(rp =>
                                rp.SNEmployee == createdBy
                                || rp.SNEmployee1 == createdBy
                                || rp.SNEmployee2 == createdBy
                                || rp.SNEmployee3 == createdBy
                                || rp.SNEmployee4 == createdBy
                                || rp.SNEmployee5 == createdBy
                                || rp.SNEmployee6 == createdBy
                                || rp.SNEmployee7 == createdBy
                                || rp.SNEmployee8 == createdBy
                                || rp.EUSNEmployee == createdBy
                        );
                    }
                }

                int currentYear = DateTime.Now.Year;

                var reportPrCounts = baseQuery.Where(v => v.RequestDate.HasValue && v.RequestDate.Value.Year == currentYear)
                    .GroupBy(rp => rp.PrStatus == null && rp.SAPStatus.Contains("Approved") ? "Approved (SAPStatus)" :
                                rp.PrStatus == null && rp.SAPStatus.Contains("Rejected By SAP") ? "Rejected By SAP" :
                                rp.PrStatus)
                    .Select(g => new
                    {
                        Status = g.Key,
                        Count = g.Count()
                    }).ToList();

                var results = reportPrCounts.Select(es => new ReportCardPrDTO
                {
                    Status = es.Status,
                    Count = es.Count
                }).ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListCardReport = results
                };

                return Return;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                else
                {
                    message = ex.Message;
                }
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = message,
                    ListCardReport = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetSpeedoReport(string createdBy = null)
        {
            try
            {
				var context = ReportPrHeader.AsQueryable();
				var query = context.Where(rp => rp.SNEmployee.Contains(createdBy)
							|| rp.SNEmployee1.Contains(createdBy) || rp.SNEmployee2.Contains(createdBy)
							|| rp.SNEmployee3.Contains(createdBy) || rp.SNEmployee4.Contains(createdBy)
							|| rp.SNEmployee5.Contains(createdBy) || rp.SNEmployee6.Contains(createdBy)
							|| rp.SNEmployee7.Contains(createdBy) || rp.SNEmployee8.Contains(createdBy)
						).Select(r => new
						{
							LeadTime1 = r.LeadTime1 ?? 0,
							LeadTime2 = r.LeadTime2 ?? 0,
							LeadTime3 = r.LeadTime3 ?? 0,
							LeadTime4 = r.LeadTime4 ?? 0,
							LeadTime5 = r.LeadTime5 ?? 0,
							LeadTime6 = r.LeadTime6 ?? 0,
							LeadTime7 = r.LeadTime7 ?? 0,
							LeadTime8 = r.LeadTime8 ?? 0
						});
                var averageLeadTime1 = query.Average(es => es.LeadTime1);
                var averageLeadTime2 = query.Average(es => es.LeadTime2);
                var averageLeadTime3 = query.Average(es => es.LeadTime3);
                var averageLeadTime4 = query.Average(es => es.LeadTime4);
                var averageLeadTime5 = query.Average(es => es.LeadTime5);
                var averageLeadTime6 = query.Average(es => es.LeadTime6);
                var averageLeadTime7 = query.Average(es => es.LeadTime7);
                var averageLeadTime8 = query.Average(es => es.LeadTime8);

				var query2 = context.Where(es => es.SNEmployee.Contains(createdBy))
					.Select(r => new
					{
						LeadTime = (r.LeadTime1 ?? 0) + (r.LeadTime2 ?? 0) + (r.LeadTime3 ?? 0) + (r.LeadTime4 ?? 0) + (r.LeadTime5 ?? 0) + (r.LeadTime6 ?? 0) + (r.LeadTime7 ?? 0) + (r.LeadTime8 ?? 0),
                    });

				var averagePrProcess = query2.Average(es => es.LeadTime);

                var results = new ReportSpeedoPrDTO
                {

                    LeadTime1 = averageLeadTime1,
                    LeadTime2 = averageLeadTime2,
                    LeadTime3 = averageLeadTime3,
                    LeadTime4 = averageLeadTime4,
                    LeadTime5 = averageLeadTime5,
                    LeadTime6 = averageLeadTime6,
                    LeadTime7 = averageLeadTime7,
                    LeadTime8 = averageLeadTime8,
                    PRProcess = averagePrProcess

                };
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSpeedoReport = results
                };

                return Return;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                else
                {
                    message = ex.Message;
                }
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = message,
                    ListSpeedoReport = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetSpeedoReportNew(string email)
        {
            try
            {
                if(email == null)
                {
                    var ReturnS = new GeneralContentPR()
                    {
                        Error = true,
                        Message = "Your session has expired. Please log in again to continue.",
                        ListCardReport = null
                    };
                    return ReturnS;
                }

                string createdBy = null;
                string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
                bool IsAdmin = false;
                string UserPlant = string.Empty;

                List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim()).ToList();
                List<string> PrApprovalInList = new List<string>();

                if (AdminList.Count > 0)
                {
                    IsAdmin = AdminList.Contains(email);
                }

                var emp = PREmployeeMaster.Where(p => p.Email == email).FirstOrDefault();
                if (emp != null)
                {
                    createdBy = emp.SAP_User_ID;

                    var prApprvIn = PRApprovalLogs
                        .Where(p => p.Employee_Vendor.Trim() == emp.Employee_Vendor.Trim())
                        .GroupBy(p => p.PRNumber)
                        .Select(group => group.Key)
                        .ToList();

                    PrApprovalInList.AddRange(prApprvIn);

                    var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_Id).FirstOrDefault();
                    if (EmpPlant != null)
                    {
                        UserPlant = EmpPlant.PlantId;
                    }
                }

                var context = ReportPrHeader.AsQueryable();

                if (!IsAdmin) // Admin Only
                {
                    if (!string.IsNullOrEmpty(createdBy) && !string.IsNullOrEmpty(UserPlant)) // Branch Manager - Requestor - Approver
                    {
                        context = context
                            .Where(rp =>
                                rp.SNEmployee == createdBy
                                || rp.SNEmployee1 == createdBy
                                || rp.SNEmployee2 == createdBy
                                || rp.SNEmployee3 == createdBy
                                || rp.SNEmployee4 == createdBy
                                || rp.SNEmployee5 == createdBy
                                || rp.SNEmployee6 == createdBy
                                || rp.SNEmployee7 == createdBy
                                || rp.SNEmployee8 == createdBy
                                || rp.PlantID == UserPlant
                                || PrApprovalInList.Contains(rp.PRNumber)
                                );
                    }
                    else // Requestor Only
                    {
                        context = context
                            .Where(rp =>
                                rp.SNEmployee == createdBy
                                || rp.SNEmployee1 == createdBy
                                || rp.SNEmployee2 == createdBy
                                || rp.SNEmployee3 == createdBy
                                || rp.SNEmployee4 == createdBy
                                || rp.SNEmployee5 == createdBy
                                || rp.SNEmployee6 == createdBy
                                || rp.SNEmployee7 == createdBy
                                || rp.SNEmployee8 == createdBy
                                );
                    }
                }

                var query = context.Where(v => v.RequestDate.HasValue && v.RequestDate.Value.Year == DateTime.Now.Year)
                        .Select(r => new
                        {
                            LeadTime1 = r.LeadTime1 ?? 0,
                            LeadTime2 = r.LeadTime2 ?? 0,
                            LeadTime3 = r.LeadTime3 ?? 0,
                            LeadTime4 = r.LeadTime4 ?? 0,
                            LeadTime5 = r.LeadTime5 ?? 0,
                            LeadTime6 = r.LeadTime6 ?? 0,
                            LeadTime7 = r.LeadTime7 ?? 0,
                            LeadTime8 = r.LeadTime8 ?? 0
                        });

                int duration2HK = 1440;

                var SLA2HKPercentageLT1 = GetLeadTimeSLA2HKPercentage(
                    query.Where(p => p.LeadTime1 > 0 && p.LeadTime1 <= duration2HK).Count(),
                    query.Where(p => p.LeadTime1 > 0).Count()
                    );
                var SLA2HKPercentageLT2 = GetLeadTimeSLA2HKPercentage(
                    query.Where(p => p.LeadTime2 > 0 && p.LeadTime2 <= duration2HK).Count(),
                    query.Where(p => p.LeadTime2 > 0).Count()
                    );
                var SLA2HKPercentageLT3 = GetLeadTimeSLA2HKPercentage(
                    query.Where(p => p.LeadTime3 > 0 && p.LeadTime3 <= duration2HK).Count(),
                    query.Where(p => p.LeadTime3 > 0).Count()
                    );
                var SLA2HKPercentageLT4 = GetLeadTimeSLA2HKPercentage(
                    query.Where(p => p.LeadTime4 > 0 && p.LeadTime4 <= duration2HK).Count(),
                    query.Where(p => p.LeadTime4 > 0).Count()
                    );
                var SLA2HKPercentageLT5 = GetLeadTimeSLA2HKPercentage(
                    query.Where(p => p.LeadTime5 > 0 && p.LeadTime5 <= duration2HK).Count(),
                    query.Where(p => p.LeadTime5 > 0).Count()
                    );
                var SLA2HKPercentageLT6 = GetLeadTimeSLA2HKPercentage(
                    query.Where(p => p.LeadTime6 > 0 && p.LeadTime6 <= duration2HK).Count(),
                    query.Where(p => p.LeadTime6 > 0).Count()
                    );
                var SLA2HKPercentageLT7 = GetLeadTimeSLA2HKPercentage(
                    query.Where(p => p.LeadTime7 > 0 && p.LeadTime7 <= duration2HK).Count(),
                    query.Where(p => p.LeadTime7 > 0).Count()
                    );
                var SLA2HKPercentageLT8 = GetLeadTimeSLA2HKPercentage(
                    query.Where(p => p.LeadTime8 > 0 && p.LeadTime8 <= duration2HK).Count(),
                    query.Where(p => p.LeadTime8 > 0).Count()
                    );

                var averageLeadTime1 = query.Average(es => es.LeadTime1);
                var averageLeadTime2 = query.Average(es => es.LeadTime2);
                var averageLeadTime3 = query.Average(es => es.LeadTime3);
                var averageLeadTime4 = query.Average(es => es.LeadTime4);
                var averageLeadTime5 = query.Average(es => es.LeadTime5);
                var averageLeadTime6 = query.Average(es => es.LeadTime6);
                var averageLeadTime7 = query.Average(es => es.LeadTime7);
                var averageLeadTime8 = query.Average(es => es.LeadTime8);

                var query2 = context
                    .Select(r => new
                    {
                        LeadTime = (r.LeadTime1 ?? 0) + (r.LeadTime2 ?? 0) + (r.LeadTime3 ?? 0) + (r.LeadTime4 ?? 0) + (r.LeadTime5 ?? 0) + (r.LeadTime6 ?? 0) + (r.LeadTime7 ?? 0) + (r.LeadTime8 ?? 0),
                    });

                var cek = query2.ToArray();

                var SLA2HKPercentagePRProcess = GetLeadTimeSLA2HKPercentage(
                   query2.Where(p => p.LeadTime > 0 && p.LeadTime <= duration2HK).Count(),
                   query2.Where(p => p.LeadTime > 0).Count()
                   );

                var averagePrProcess = query2.Average(es => es.LeadTime);

                var results = new ReportSpeedoPrDTO
                {

                    LeadTime1 = averageLeadTime1,
                    LeadTime2 = averageLeadTime2,
                    LeadTime3 = averageLeadTime3,
                    LeadTime4 = averageLeadTime4,
                    LeadTime5 = averageLeadTime5,
                    LeadTime6 = averageLeadTime6,
                    LeadTime7 = averageLeadTime7,
                    LeadTime8 = averageLeadTime8,
                    PRProcess = averagePrProcess,

                    SLA2HKPercentageLT1 = SLA2HKPercentageLT1,
                    SLA2HKPercentageLT2 = SLA2HKPercentageLT2,
                    SLA2HKPercentageLT3 = SLA2HKPercentageLT3,
                    SLA2HKPercentageLT4 = SLA2HKPercentageLT4,
                    SLA2HKPercentageLT5 = SLA2HKPercentageLT5,
                    SLA2HKPercentageLT6 = SLA2HKPercentageLT6,
                    SLA2HKPercentageLT7 = SLA2HKPercentageLT7,
                    SLA2HKPercentageLT8 = SLA2HKPercentageLT8,
                    SLA2HKPercentagePRProcess = SLA2HKPercentagePRProcess,

                };
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSpeedoReport = results
                };

                return Return;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                else
                {
                    message = ex.Message;
                }
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = message,
                    ListSpeedoReport = null
                };
                return Return;
            }
        }
        public int GetTrendPRValue(int monthNumber, int year, string prStatus = null, string sapStatus = null, string createdBy = null, string deptBranch = null, string purchasingGroup = null, string businessArea = null, string plant = null, string materialGroup = null, string valuationClass = null)
        {
            var query = ReportPr.AsQueryable();
            var filter = query.Where(header =>
                                header.RequestDate.Value.Year == year &&
                                header.RequestDate.Value.Month == monthNumber
                            );
            if (!string.IsNullOrEmpty(prStatus) || !string.IsNullOrEmpty(sapStatus) || !string.IsNullOrEmpty(createdBy) || !string.IsNullOrEmpty(deptBranch) || !string.IsNullOrEmpty(purchasingGroup) || !string.IsNullOrEmpty(businessArea) || !string.IsNullOrEmpty(plant) || !string.IsNullOrEmpty(materialGroup) || !string.IsNullOrEmpty(valuationClass))
            {

                if (!string.IsNullOrEmpty(prStatus) || !string.IsNullOrEmpty(sapStatus))
                {
                    filter = filter.Where(es => es.PrStatus.Equals(prStatus) || es.SAPStatus.Equals(sapStatus));
                }

                if (!string.IsNullOrEmpty(createdBy))
                {
                    if (createdBy != "\"\"" && createdBy != "null")
                    {
                        // Replace the escaped quotes to avoid issues with deserialization
                        createdBy = createdBy.Replace("\\\"", "\"");

                        // Deserialize the JSON string to an array
                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayCreatedBy = serializer.Deserialize<string[]>(createdBy);
                        filter = filter.Where(rp => arrayCreatedBy.Contains(rp.SNEmployee)
                            || arrayCreatedBy.Contains(rp.SNEmployee1) || arrayCreatedBy.Contains(rp.SNEmployee2)
                            || arrayCreatedBy.Contains(rp.SNEmployee3) || arrayCreatedBy.Contains(rp.SNEmployee4)
                            || arrayCreatedBy.Contains(rp.SNEmployee5) || arrayCreatedBy.Contains(rp.SNEmployee6)
                            || arrayCreatedBy.Contains(rp.SNEmployee7) || arrayCreatedBy.Contains(rp.SNEmployee8)
                        );
                    }
                }

                if (!string.IsNullOrEmpty(deptBranch))
                {
                    if (deptBranch != "\"\"" && deptBranch != "null")
                    {
                        // Replace the escaped quotes to avoid issues with deserialization
                        deptBranch = deptBranch.Replace("\\\"", "\"");

                        // Deserialize the JSON string to an array
                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayDeptBranch = serializer.Deserialize<string[]>(deptBranch);
                        filter = filter.Where(es => arrayDeptBranch.Contains(es.EUDepartementBranch));
                    }
                }

                if (!string.IsNullOrEmpty(purchasingGroup))
                {
                    if (purchasingGroup != "\"\"" && purchasingGroup != "null")
                    {
                        // Replace the escaped quotes to avoid issues with deserialization
                        purchasingGroup = purchasingGroup.Replace("\\\"", "\"");

                        // Deserialize the JSON string to an array
                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayPurchasingGroup = serializer.Deserialize<string[]>(purchasingGroup);

                        filter = filter.Where(es => arrayPurchasingGroup.Contains(es.PurchasingGroup));
                    }
                }

                if (!string.IsNullOrEmpty(businessArea))
                {
                    if (businessArea != "\"\"" && businessArea != "null")
                    {
                        // Replace the escaped quotes to avoid issues with deserialization
                        businessArea = businessArea.Replace("\\\"", "\"");

                        // Deserialize the JSON string to an array
                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayBusinessArea = serializer.Deserialize<string[]>(businessArea);

                        query = query.Where(es => arrayBusinessArea.Contains(es.EUBusinessArea));
                    }
                }

                if (!string.IsNullOrEmpty(plant))
                {
                    if (plant != "\"\"" && plant != "null")
                    {
                        // Replace the escaped quotes to avoid issues with deserialization
                        plant = plant.Replace("\\\"", "\"");

                        // Deserialize the JSON string to an array
                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayPlant = serializer.Deserialize<string[]>(plant);

                        query = query.Where(es => arrayPlant.Contains(es.PlantID) || arrayPlant.Contains(es.PlantDescription));
                    }
                }

                if (!string.IsNullOrEmpty(materialGroup))
                {
                    if (materialGroup != "\"\"" && materialGroup != "null")
                    {
                        // Replace the escaped quotes to avoid issues with deserialization
                        materialGroup = materialGroup.Replace("\\\"", "\"");

                        // Deserialize the JSON string to an array
                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayMaterialGroup = serializer.Deserialize<string[]>(materialGroup);

                        query = query.Where(es => arrayMaterialGroup.Contains(es.MaterialGroup) || arrayMaterialGroup.Contains(es.MaterialGroupDescription));
                    }
                }

                if (!string.IsNullOrEmpty(valuationClass))
                {
                    if (valuationClass != "\"\"" && valuationClass != "null")
                    {
                        // Replace the escaped quotes to avoid issues with deserialization
                        valuationClass = valuationClass.Replace("\\\"", "\"");

                        // Deserialize the JSON string to an array
                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayValuationClass = serializer.Deserialize<string[]>(valuationClass);

                        query = query.Where(es => arrayValuationClass.Contains(es.ValuationClass) || arrayValuationClass.Contains(es.ValuationClassDescription));
                    }
                }
            }
            var res = filter.Select(es => es.PRNumber)
                    .Distinct()
                    .Count();
            string raw = filter.ToString();
            Console.WriteLine(raw);
            return res;
        }

        public int GetTrendPRValueNew(
            int monthNumber,
            int year,
            string prStatus = null,
            string sapStatus = null,
            string email = null, 
            string deptBranch = null, 
            string purchasingGroup = null, 
            string businessArea = null, 
            string plant = null, 
            string materialGroup = null, 
            string valuationClass = null
            )
        {
            if (email == null)
            {
                throw new Exception("Your session has expired. Please log in again to continue.");
            }

            string createdBy = null;
            string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
            bool IsAdmin = false;
            string UserPlant = string.Empty;

            List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim()).ToList();
            List<string> PrApprovalInList = new List<string>();

            if (AdminList.Count > 0)
            {
                IsAdmin = AdminList.Contains(email);
            }

            var emp = PREmployeeMaster.Where(p => p.Email == email).FirstOrDefault();
            if (emp != null)
            {
                createdBy = emp.SAP_User_ID;

                var prApprvIn = PRApprovalLogs
                    .Where(p => p.Employee_Vendor.Trim() == emp.Employee_Vendor.Trim())
                    .GroupBy(p => p.PRNumber)
                    .Select(group => group.Key)
                    .ToList();

                PrApprovalInList.AddRange(prApprvIn);

                var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_Id).FirstOrDefault();
                if (EmpPlant != null)
                {
                    UserPlant = EmpPlant.PlantId;
                }
            }

            var query = ReportPr.AsQueryable();

            if (!IsAdmin)
            {
                if (!string.IsNullOrEmpty(createdBy) && !string.IsNullOrEmpty(UserPlant)) // Requestor - Branch Management - Approver
                {
                    query = query
                        .Where(rp =>
                            rp.SNEmployee == createdBy
                            || rp.SNEmployee1 == createdBy
                            || rp.SNEmployee2 == createdBy
                            || rp.SNEmployee3 == createdBy
                            || rp.SNEmployee4 == createdBy
                            || rp.SNEmployee5 == createdBy
                            || rp.SNEmployee6 == createdBy
                            || rp.SNEmployee7 == createdBy
                            || rp.SNEmployee8 == createdBy
                            || rp.EUSNEmployee == createdBy
                            || rp.PlantID == UserPlant
                            || PrApprovalInList.Contains(rp.PRNumber)
                        );
                }
                else // requestor Only
                {
                    query = query
                        .Where(rp =>
                            rp.SNEmployee == createdBy
                            || rp.SNEmployee1 == createdBy
                            || rp.SNEmployee2 == createdBy
                            || rp.SNEmployee3 == createdBy
                            || rp.SNEmployee4 == createdBy
                            || rp.SNEmployee5 == createdBy
                            || rp.SNEmployee6 == createdBy
                            || rp.SNEmployee7 == createdBy
                            || rp.SNEmployee8 == createdBy
                            || rp.EUSNEmployee == createdBy
                        );
                }
            }

            //var filter = query.Where(header =>
            //                    header.RequestDate.Value.Year == year &&
            //                    header.RequestDate.Value.Month == monthNumber
            //                );
            var filter = query;

            if (!string.IsNullOrEmpty(prStatus) 
                || !string.IsNullOrEmpty(sapStatus) 
                || !string.IsNullOrEmpty(createdBy) 
                || !string.IsNullOrEmpty(deptBranch) 
                || !string.IsNullOrEmpty(purchasingGroup) 
                || !string.IsNullOrEmpty(businessArea) 
                || !string.IsNullOrEmpty(plant) 
                || !string.IsNullOrEmpty(materialGroup) 
                || !string.IsNullOrEmpty(valuationClass)
                )
            {

                if (!string.IsNullOrEmpty(prStatus) || !string.IsNullOrEmpty(sapStatus))
                {
                    filter = filter.Where(es => es.PrStatus.Equals(prStatus) || es.SAPStatus.Equals(sapStatus));
                }

                if (!string.IsNullOrEmpty(deptBranch))
                {
                    if (deptBranch != "\"\"" && deptBranch != "null")
                    {
                        deptBranch = deptBranch.Replace("\\\"", "\"");

                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayDeptBranch = serializer.Deserialize<string[]>(deptBranch);
                        filter = filter.Where(es => arrayDeptBranch.Contains(es.EUDepartementBranch));
                    }
                }

                if (!string.IsNullOrEmpty(purchasingGroup))
                {
                    if (purchasingGroup != "\"\"" && purchasingGroup != "null")
                    {
                        purchasingGroup = purchasingGroup.Replace("\\\"", "\"");

                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayPurchasingGroup = serializer.Deserialize<string[]>(purchasingGroup);

                        filter = filter.Where(es => arrayPurchasingGroup.Contains(es.PurchasingGroup));
                    }
                }

                if (!string.IsNullOrEmpty(businessArea))
                {
                    if (businessArea != "\"\"" && businessArea != "null")
                    {
                        businessArea = businessArea.Replace("\\\"", "\"");

                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayBusinessArea = serializer.Deserialize<string[]>(businessArea);

                        query = query.Where(es => arrayBusinessArea.Contains(es.EUBusinessArea));
                    }
                }

                if (!string.IsNullOrEmpty(plant))
                {
                    if (plant != "\"\"" && plant != "null")
                    {
                        plant = plant.Replace("\\\"", "\"");

                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayPlant = serializer.Deserialize<string[]>(plant);

                        query = query.Where(es => arrayPlant.Contains(es.PlantID) || arrayPlant.Contains(es.PlantDescription));
                    }
                }

                if (!string.IsNullOrEmpty(materialGroup))
                {
                    if (materialGroup != "\"\"" && materialGroup != "null")
                    {
                        materialGroup = materialGroup.Replace("\\\"", "\"");

                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayMaterialGroup = serializer.Deserialize<string[]>(materialGroup);

                        query = query.Where(es => arrayMaterialGroup.Contains(es.MaterialGroup) || arrayMaterialGroup.Contains(es.MaterialGroupDescription));
                    }
                }

                if (!string.IsNullOrEmpty(valuationClass))
                {
                    if (valuationClass != "\"\"" && valuationClass != "null")
                    {
                        valuationClass = valuationClass.Replace("\\\"", "\"");

                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        string[] arrayValuationClass = serializer.Deserialize<string[]>(valuationClass);

                        query = query.Where(es => arrayValuationClass.Contains(es.ValuationClass) || arrayValuationClass.Contains(es.ValuationClassDescription));
                    }
                }
            }

            var listPR = filter.Select(item => new { RequestDate = item.RequestDate }).ToList();

            var res = listPR
                .Where( header => 
                    header.RequestDate.Value.Year == year
                    && header.RequestDate.Value.Month == monthNumber
                )
                .ToList()
                .Count();

            string raw = filter.ToString();

            return res;
        }

        public List<ReportTrendPrDTO> GetTrendPRValueNew2(
             int monthNumber,
             int year,
             string prStatus = null,
             string sapStatus = null,
             string email = null,
             string deptBranch = null,
             string purchasingGroup = null,
             string businessArea = null,
             string plant = null,
             string materialGroup = null,
             string valuationClass = null
             )
        {
            if (email == null)
            {
                throw new Exception("Your session has expired. Please log in again to continue.");
            }

            string createdBy = null;
            string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
            bool IsAdmin = false;
            string UserPlant = string.Empty;

            List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim()).ToList();
            List<string> PrApprovalInList = new List<string>();

            if (AdminList.Count > 0)
            {
                IsAdmin = AdminList.Contains(email);
            }

            var emp = PREmployeeMaster.Where(p => p.Email == email).FirstOrDefault();
            if (emp != null)
            {
                createdBy = emp.SAP_User_ID;

                var prApprvIn = PRApprovalLogs
                    .Where(p => p.Employee_Vendor.Trim() == emp.Employee_Vendor.Trim())
                    .GroupBy(p => p.PRNumber)
                    .Select(group => group.Key)
                    .ToList();

                PrApprovalInList.AddRange(prApprvIn);

                var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_Id).FirstOrDefault();
                if (EmpPlant != null)
                {
                    UserPlant = EmpPlant.PlantId;
                }
            }

            var query = ReportPrHeader.AsQueryable();

            if (!IsAdmin)
            {
                if (!string.IsNullOrEmpty(createdBy) && !string.IsNullOrEmpty(UserPlant)) // Requestor - Branch Management - Approver
                {
                    query = query
                        .Where(rp =>
                            rp.SNEmployee == createdBy
                            || rp.SNEmployee1 == createdBy
                            || rp.SNEmployee2 == createdBy
                            || rp.SNEmployee3 == createdBy
                            || rp.SNEmployee4 == createdBy
                            || rp.SNEmployee5 == createdBy
                            || rp.SNEmployee6 == createdBy
                            || rp.SNEmployee7 == createdBy
                            || rp.SNEmployee8 == createdBy
                            || rp.EUSNEmployee == createdBy
                            || rp.PlantID == UserPlant
                            || PrApprovalInList.Contains(rp.PRNumber)
                        );
                }
                else // requestor Only
                {
                    query = query
                        .Where(rp =>
                            rp.SNEmployee == createdBy
                            || rp.SNEmployee1 == createdBy
                            || rp.SNEmployee2 == createdBy
                            || rp.SNEmployee3 == createdBy
                            || rp.SNEmployee4 == createdBy
                            || rp.SNEmployee5 == createdBy
                            || rp.SNEmployee6 == createdBy
                            || rp.SNEmployee7 == createdBy
                            || rp.SNEmployee8 == createdBy
                            || rp.EUSNEmployee == createdBy
                        );
                }
            }

            var filter = query;

            if (!string.IsNullOrEmpty(prStatus)
                || !string.IsNullOrEmpty(sapStatus)
                || !string.IsNullOrEmpty(createdBy)
                || !string.IsNullOrEmpty(deptBranch)
                || !string.IsNullOrEmpty(purchasingGroup)
                || !string.IsNullOrEmpty(businessArea)
                || !string.IsNullOrEmpty(plant)
                || !string.IsNullOrEmpty(materialGroup)
                || !string.IsNullOrEmpty(valuationClass)
                )
            {

                if (!string.IsNullOrEmpty(prStatus) || !string.IsNullOrEmpty(sapStatus))
                {
                    filter = filter.Where(es => es.PrStatus.Equals(prStatus) || es.SAPStatus.Equals(sapStatus));
                }

            }

            var listDatePR = filter.Select(item => new { RequestDate = item.RequestDate }).ToList();
            string raw = filter.ToString();

            List<ReportTrendPrDTO>  ListData = new List<ReportTrendPrDTO>();
            monthNumber = 1;
            while (monthNumber >= 1 && monthNumber <= 12) 
            {
                int res = listDatePR
               .Where(header =>
                   header.RequestDate.Value.Year == year
                   && header.RequestDate.Value.Month == monthNumber
               )
               .ToList()
               .Count();

                ListData.Add(new ReportTrendPrDTO { 
                        month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(monthNumber), 
                        value = res 
                    });
                monthNumber++;
            }

            return ListData;
        }


        public GeneralContentPR GetTrendPRThisYear(string prStatus = null, string sapStatus = null, string createdBy = null, string deptBranch = null, string purchasingGroup = null, string businessArea = null, string plant = null, string materialGroup = null, string valuationClass = null)
        {
            try
            {
                var currentDate = DateTime.Now;
                var previousYear = currentDate.Year - 1;
                var thisYear = currentDate.Year;

				var results = Enumerable.Range(1, 12)
					.Select(monthNumber => new ReportTrendPrDTO
					{
						month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(monthNumber),
						value = GetTrendPRValue(monthNumber, thisYear, prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass)
                    }).ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListTrendPR = results
                };

                return Return;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                else
                {
                    message = ex.Message;
                }
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = message,
                    ListSpeedoReport = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetTrendPRThisYearNew(
            string prStatus = null, 
            string sapStatus = null, 
            string email = null, 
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
                if (email == null)
                {
                    var ReturnS = new GeneralContentPR()
                    {
                        Error = true,
                        Message = "Your session has expired. Please log in again to continue.",
                        ListCardReport = null
                    };
                    return ReturnS;
                }

                var currentDate = DateTime.Now;
                var previousYear = currentDate.Year - 1;
                var thisYear = currentDate.Year;

                //var results = Enumerable.Range(1, 12)
                //    .Select(monthNumber => new ReportTrendPrDTO
                //    {
                //        month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(monthNumber),
                //        value = GetTrendPRValueNew(monthNumber, thisYear, prStatus, sapStatus, email, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass)
                //    }).ToList();

                var results = GetTrendPRValueNew2(1, thisYear, prStatus, sapStatus, email, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListTrendPR = results
                };

                return Return;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                else
                {
                    message = ex.Message;
                }
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = message,
                    ListSpeedoReport = null
                };
                return Return;
            }
        }
        public GeneralContentPR GetTrendPRLastYear(string prStatus = null, string sapStatus = null, string createdBy = null, string deptBranch = null, string purchasingGroup = null, string businessArea = null, string plant = null, string materialGroup = null, string valuationClass = null)
        {
            try
            {
                var currentDate = DateTime.Now;
                var previousYear = currentDate.Year - 1;
                var thisYear = currentDate.Year;

                var results = Enumerable.Range(1, 12)
                    .Select(monthNumber => new ReportTrendPrDTO
                    {
                        month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(monthNumber),
                        value = GetTrendPRValue(monthNumber, previousYear, prStatus, sapStatus, createdBy, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass)

                    }).ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListTrendPR = results
                };

                return Return;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                else
                {
                    message = ex.Message;
                }
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = message,
                    ListSpeedoReport = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetTrendPRLastYearNew(
            string prStatus = null, 
            string sapStatus = null, 
            string email = null, 
            string deptBranch = null, 
            string purchasingGroup = null, 
            string businessArea = null, 
            string plant = null, 
            string materialGroup = null, 
            string valuationClass = null)
        {
            try
            {
                if (email == null)
                {
                    var ReturnS = new GeneralContentPR()
                    {
                        Error = true,
                        Message = "Your session has expired. Please log in again to continue.",
                        ListCardReport = null
                    };
                    return ReturnS;
                }

                var currentDate = DateTime.Now;
                var previousYear = currentDate.Year - 1;
                var thisYear = currentDate.Year;

                //var results = Enumerable.Range(1, 12)
                //    .Select(monthNumber => new ReportTrendPrDTO
                //    {
                //        month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(monthNumber),
                //        value = GetTrendPRValueNew(monthNumber, previousYear, prStatus, sapStatus, email, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass)

                //    }).ToList();

                var results = GetTrendPRValueNew2(1, previousYear, prStatus, sapStatus, email, deptBranch, purchasingGroup, businessArea, plant, materialGroup, valuationClass);

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListTrendPR = results
                };

                return Return;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                else
                {
                    message = ex.Message;
                }
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = message,
                    ListSpeedoReport = null
                };
                return Return;
            }
        }


        public GeneralContentPR GetBusinessArea(string search= null)
        {
            try
            {
                //var query = ReportPrHeader.AsQueryable();
                //var orderedQuery = query.OrderBy(es => es.PRNumber);
                //var paginatedData = orderedQuery
                //    .Select(es => new SelectOptionPrDTO
                //    {
                //        id = es.EUBusinessArea,
                //        text = es.EUBusinessArea,
                //    })
                //    .ToList();

                //// Get distinct values based on EUBusinessArea
                //var distinctData = paginatedData
                //    .GroupBy(x => x.id)
                //    .Select(group => group.First())
                //    .Where(x => x.id != null);
                //if (!string.IsNullOrEmpty(search))
                //{
                //    distinctData = distinctData.Where(x => x.text.ToLower().Contains(search.ToLower()));
                //}
                //var Data = distinctData
                //    .ToList();
                //string raw = query.ToString();
                //Console.WriteLine(raw);

                var query = ReportPrHeader.AsQueryable();

                var paginatedData = query
                    .Select(es => new SelectOptionPrDTO
                    {
                        id = es.EUBusinessArea,
                        text = es.EUBusinessArea,
                    })
                    .ToList();

                   foreach (var item in paginatedData)
                    {
                        if (item.id != null)
                        {
                            var normalized = System.Text.RegularExpressions.Regex.Replace(item.id.Trim(), @"\s*-\s*", " - ");
                            item.id = normalized;
                            item.text = normalized;
                        }
                    }

                var distinctData = paginatedData
                    .Where(x => x.id != null)
                    .GroupBy(x => x.id, StringComparer.OrdinalIgnoreCase)
                    .Select(g => g.First());

                if (!string.IsNullOrEmpty(search))
                {
                    distinctData = distinctData.Where(x => x.text.ToLower().Contains(search.ToLower()));
                }

                var Data = distinctData
                    .OrderBy(x => x.text)
                    .ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSelectOption = Data
                };

                return Return;

            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                else
                {
                    message = ex.Message;
                }
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = message,
                    ListSelectOption = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetValuation(string search = null)
        {
            try
            {
                var query = PRMaterialNumber.AsQueryable();

                var orderedQuery = query.OrderBy(es => es.BKLAS);
                var paginatedData = orderedQuery
                    .Select(es => new SelectOptionPrDTO
                    {
                        id = es.BKLAS,
                        text = es.BKLAS + " - " + es.BKBEZ,
                    })
                    .ToList();

                // Get distinct values based on EUBusinessArea
                var distinctData = paginatedData
                    .GroupBy(x => x.id)
                    .Select(group => group.First())
                    .Where(x => x.id != null);
                if (!string.IsNullOrEmpty(search))
                {
                    distinctData = distinctData.Where(x => x.text.ToLower().Contains(search.ToLower()));
                }
                var Data = distinctData.ToList();

                string raw = query.ToString();
                Console.WriteLine(raw);
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSelectOption = Data
                };

                return Return;

            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null)
                {
                    message = ex.InnerException.Message;
                }
                else
                {
                    message = ex.Message;
                }
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = message,
                    ListSelectOption = null 
                };
                return Return;
            }
        }

        public double GetLeadTimeSLA2HKPercentage(int countSLA2HK, int divider)
        {
            if(divider != 0)
            {
                return countSLA2HK * 100/divider;
            }
            else
            {
                return 0.00;
            }
        }
    }
}
