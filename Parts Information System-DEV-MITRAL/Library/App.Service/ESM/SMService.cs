using App.Data;
using App.Data.Domain;
using App.Data.Domain.ESM;
using App.Data.BodyRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using App.Data.DTO.SM;
using System.IO;
using App.Data.DTO.MM;
using System.Data.Entity;
using App.Data.Domain.MM;
using SMWorkflowConfig = App.Data.SMConfig.SMWorkflowConfig;
using GeneralContent = App.Data.Domain.ESM.GeneralContent;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using Newtonsoft.Json;
using App.Data.DTO.MM.MMRequestDTO;

namespace App.Service.ESM
{
    public class SMService : SMContext
    {
        HelperAPISM APIHelper = new HelperAPISM();
        SMWorkflowConfig _WorkflowStatus = new SMWorkflowConfig();
        ServiceMail _EmailServices = new ServiceMail();

        string EmailReceiverDev = System.Configuration.ConfigurationManager.AppSettings["SMCounterEmailDev"];
        string SMAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        string SMModifyApprover = System.Configuration.ConfigurationManager.AppSettings["SMModifyApprover"];
        string SMDeletionApprover = System.Configuration.ConfigurationManager.AppSettings["SMDeletionApprover"];

        SMContext SMContext = new SMContext();
        public Data.Domain.ESM.GeneralContent GetSMRequest(string Email, SMReportFilterDTO Entity)
        { 
            try
            {
                bool IsAdmin = false;
                string UserPlant = "";

                List<string> AdminList = SMAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .ToList();

                if (AdminList.Count > 0)
                {
                    IsAdmin = AdminList.Contains(Email);
                }

                var emp = EmployeeMaster.Where(p => p.Email == Email).FirstOrDefault();
                if (emp != null)
                {
                    var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
                    if (EmpPlant != null)
                    {
                        UserPlant = EmpPlant.PlantId;
                    }
                }

                List<string> FReqList = new List<string>();
                StringBuilder sqlQuery = new StringBuilder();

                sqlQuery.Append(@"

                    select  a.RequestNumber from SMRequestHeader a 
                    left join  SMRequestDetail b
                    on a.RequestNumber = b.RequestNumber
                    where 1=1
                    and (
	                    @IsAdmin = 1 
	                    or (@Plant = null or left(PlantCode, 4) = @Plant)
	                    or a.RequestorEmail = @CreatedBy 
	                    or a.Approver like '%'+ @CreatedBy +'%' 
	                    or a.PICBuyerSCCP = @CreatedBy 
	                    or a.PICSourcing = @CreatedBy
	                    )
                    and (@StartDate is null or a.RequestDate > @StartDate)
                    and (@EndDate is null or a.RequestDate < @EndDate)
                    and (@Purchasing is null or PurchasingGroup = @Purchasing)
                    and (@ServiceDescription is null or ServiceDesc like '%'+ @ServiceDescription +'%')
                    and (@ServiceGroup is null or ServiceGroup = @ServiceGroup)
                    and (@UOM is null or UOM = @UOM)
                    and (@Valuation is null or ValuationClass = @Valuation)
                    and (@PlantCode is null or PlantCode = @PlantCode)
                    and (@ServiceCategory is null or ServiceCat = @ServiceCategory)
                    ");

                if(Entity.StatusWorkflow != null)
                {
                    if (Entity.StatusWorkflow == "09")//completed
                    {
                        sqlQuery.Append(" and a.RequestNumber in (select distinct RequestNumber from SMWorkflowLog where Step = 9)");
                    }
                    if (Entity.StatusWorkflow == "03")//rejected
                    {
                        sqlQuery.Append(" and StatusWorkflow in ('03','16','17','18')");
                        sqlQuery.Append(" and isnull(a.IsModified, 0) <> 1");

                    }
                    if (Entity.StatusWorkflow == "processed")
                    {
                        sqlQuery.Append(" and StatusWorkflow in ('02','04','05','06','07','08')");
                        sqlQuery.Append(" and isnull(a.IsModified, 0) <> 1");

                    }
                    else if (Entity.StatusWorkflow == "submitted")
                    {
                        sqlQuery.Append(" and StatusWorkflow != '01'");
                    }
                    else if (Entity.StatusWorkflow == "01")//Draft
                    {
                        sqlQuery.Append(" and StatusWorkflow = @StatusWorkflow");
                    }
                }
                    
                    

                using (SqlCommand cmd = new SqlCommand(sqlQuery.ToString(), (SqlConnection)this.Database.Connection))
                {
                    cmd.Parameters.AddWithValue("@CreatedBy", Email);
                    cmd.Parameters.AddWithValue("@StartDate", (Entity.StartDate == null ? (object)DBNull.Value : (object)Entity.StartDate));
                    cmd.Parameters.AddWithValue("@EndDate", (Entity.EndDate == null ? (object)DBNull.Value : (object)Entity.EndDate));
                    cmd.Parameters.AddWithValue("@Purchasing", (string.IsNullOrEmpty(Entity.Purchasing) ? (object)DBNull.Value : Entity.Purchasing));
                    cmd.Parameters.AddWithValue("@ServiceDescription", (string.IsNullOrEmpty(Entity.ServiceDescription) ? (object)DBNull.Value : Entity.ServiceDescription));
                    cmd.Parameters.AddWithValue("@ServiceGroup", (string.IsNullOrEmpty(Entity.ServiceGroup) ? (object)DBNull.Value : Entity.ServiceGroup));
                    cmd.Parameters.AddWithValue("@UOM", (string.IsNullOrEmpty(Entity.UOM) ? (object)DBNull.Value : Entity.UOM));
                    cmd.Parameters.AddWithValue("@PlantCode", (string.IsNullOrEmpty(Entity.PlantCode) ? (object)DBNull.Value : Entity.PlantCode));
                    cmd.Parameters.AddWithValue("@Valuation", (string.IsNullOrEmpty(Entity.Valuation) ? (object)DBNull.Value : Entity.Valuation));
                    cmd.Parameters.AddWithValue("@ServiceCategory", (string.IsNullOrEmpty(Entity.ServiceCategory) ? (object)DBNull.Value : Entity.ServiceCategory));
                    cmd.Parameters.AddWithValue("@IsAdmin", IsAdmin);
                    cmd.Parameters.AddWithValue("@Plant", UserPlant);

                    if (!string.IsNullOrEmpty(Entity.StatusWorkflow))
                    {
                        if ( Entity.StatusWorkflow == "01")
                        {
                            cmd.Parameters.AddWithValue("@StatusWorkflow", Entity.StatusWorkflow);
                        }
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    foreach (DataRow row in dataTable.Rows)
                    {
                        string requestNumber = row["RequestNumber"].ToString();
                        FReqList.Add(requestNumber);
                    }
                }

                var GetData = SMContext.SMRequestHeader.Select(es => new SMRequestHeaderDTO
                {
                    RequestDate = es.RequestDate,
                    RequestorEmail = es.RequestorEmail,
                    RequestNumber = es.RequestNumber,
                    RequestorName = es.RequestorName,
                    StatusWorkflow = es.StatusWorkflow,
                    Approver = es.Approver,
                    PICSourcing = es.PICSourcing,
                    SMNumber = es.SMNumber,
                    JenisSM = es.JenisSM,
                    IsDeleted = es.IsDeleted,
                    ModifyDated = es.ModifyDated,
                }).Where(es => FReqList.Contains(es.RequestNumber)).ToList();

                var ListView = new List<SMReportView>();
                var listViewDetail = new SMRequestDetail();
                foreach (var x in GetData)
                {
                    var DataReturn = new SMReportView();
                    DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy hh:mm:ss");
                    DataReturn.RequestNumber = x.RequestNumber;
                    DataReturn.RequestorName = x.RequestorName;
                    DataReturn.Approver = x.Approver;
                    DataReturn.WorkflowStatus = x.StatusWorkflow;
                    DataReturn.PICSourcing = x.PICSourcing;
                    DataReturn.ApprovalStatus = SMGetStatusWorkflow(x.StatusWorkflow);
                    DataReturn.SAPSMNumber = x.SMNumber;
                    DataReturn.IsDeleted = x.IsDeleted;
                    if (x.StatusWorkflow == "09")
                    {
                        TimeSpan? sla = x.ModifyDated - x.RequestDate;
                        DataReturn.SlaRequest = (sla == null) ? "-" : sla.Value.Days.ToString();
                        if (x.IsDeleted == false)
                        {
                            DataReturn.SAPStatus = "Active";
                        }
                        else
                        {
                            DataReturn.SAPStatus = "InActive";
                        }
                    }
                    else
                    {
                        DataReturn.SlaRequest = "-";
                        DataReturn.SAPStatus = null;
                    }
                    var GetDataDetail = SMContext.SMRequestDetail.Where(es => es.RequestNumber == x.RequestNumber).FirstOrDefault();

                    if (GetDataDetail != null)
                    {
                        listViewDetail = GetDataDetail;
                    }
                    else
                    {
                        listViewDetail = null;
                    }
                    DataReturn.SMReportDetailView = listViewDetail;

                    var ltCEG = this.Database.SqlQuery<WorkflowLogLeadTime>(@"
                        select 
                        ISNULL(datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)), 0) as LeadTime,
                        max(b.ModifiedDated) AS Date
                        from SMWorkflowLog b 
                        left join SMRequestHeader a on b.RequestNumber = a.RequestNumber
                        left join SMRequestDetail c on a.RequestNumber = c.RequestNumber
                        where 1=1 and a.RequestNumber in (
                            select distinct RequestNumber 
                            from SMWorkflowLog where Step in ('03','04')
                        ) and Step in (1,3,4) 
                        and a.RequestNumber = @p0", x.RequestNumber).FirstOrDefault();

                    var ltSL = this.Database.SqlQuery<WorkflowLogLeadTime>(@"
                        select 
                        ISNULL(datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)), 0) as LeadTime,
                        max(b.ModifiedDated) AS Date 
                        from SMWorkflowLog b 
                        left join SMRequestHeader a on b.RequestNumber = a.RequestNumber
                        left join SMRequestDetail c on a.RequestNumber = c.RequestNumber
                        where 1=1
                        and a.RequestNumber in (select distinct RequestNumber from SMWorkflowLog where Step in (6, 16)) -- pic has been chosen, rejected by sccp lead
                        and Step in (4,6,16) -- approved by CEG, pic has been chosen, rejected by sccp lead
                        and a.RequestNumber = @p0", x.RequestNumber).FirstOrDefault();

                    var ltS = this.Database.SqlQuery<WorkflowLogLeadTime>(@"
                        select 
                        ISNULL(datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)), 0) as LeadTime,
                        max(b.ModifiedDated) AS Date 
                        from SMWorkflowLog b 
                        left join SMRequestHeader a on b.RequestNumber = a.RequestNumber
                        left join SMRequestDetail c on a.RequestNumber = c.RequestNumber
                        where 1=1 
                        and a.RequestNumber in (select distinct RequestNumber from SMWorkflowLog where Step in (8,17)) -- Reviewed by Sourcing (Approved, Rejected)
                        and Step in (6,7,8,17) --pic has been chosen, waiting sc review, reviewed by sourcing (Approved, Rejected) 
                        and a.RequestNumber = @p0", x.RequestNumber).FirstOrDefault();

                    var ltB = this.Database.SqlQuery<WorkflowLogLeadTime>(@"
                        select 
                        ISNULL(datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)), 0) as LeadTime,
                        max(b.ModifiedDated) AS Date 
                        from SMWorkflowLog b 
                        left join SMRequestHeader a on b.RequestNumber = a.RequestNumber
                        left join SMRequestDetail c on a.RequestNumber = c.RequestNumber
                        where 1=1 
                        and a.RequestNumber in (select distinct RequestNumber from SMWorkflowLog where Step in (9,18)) -- Approved-rejected By Buyer SCCP
                        and Step in (8,9,18) --reviewed by sourcing, approved-rejected by buyer sccp
                        and a.RequestNumber = @p0", x.RequestNumber).FirstOrDefault();

                    var empCEG = this.Database.SqlQuery<string>(@"
                        SELECT Employee_Name FROM dbo.EmployeeMaster WHERE EMAIL = @p0
                    ", (!string.IsNullOrEmpty(x.Approver.Split(',')[0]) ? x.Approver.Split(',')[0].Trim() : "")).FirstOrDefault();

                    var empSL = this.Database.SqlQuery<string>(@"
                        SELECT Employee_Name FROM dbo.EmployeeMaster WHERE EMAIL = @p0
                    ", (!string.IsNullOrEmpty(x.Approver.Split(',')[1]) ? x.Approver.Split(',')[1].Trim() : "")).FirstOrDefault();

                    var empS = this.Database.SqlQuery<string>(@"
                        SELECT Employee_Name FROM dbo.EmployeeMaster WHERE EMAIL = @p0
                    ", (!string.IsNullOrEmpty(x.PICSourcing) ? x.PICSourcing : "")).FirstOrDefault();

                    var empB = this.Database.SqlQuery<string>(@"
                        SELECT Employee_Name FROM dbo.EmployeeMaster WHERE EMAIL = @p0
                    ", (!string.IsNullOrEmpty(x.Approver.Split(',')[2]) ? x.Approver.Split(',')[2].Trim() : "")).FirstOrDefault();

                    var Dept = this.Database.SqlQuery<string>(@"
                        SELECT CONCAT(Department_Id, '-', Department_Name) FROM dbo.EmployeeMaster WHERE EMAIL = @p0
                    ", (!string.IsNullOrEmpty(x.RequestorEmail) ? x.RequestorEmail : "")).FirstOrDefault();

                    DataReturn.Dept = Dept;
                    DataReturn.CEG = empCEG;
                    DataReturn.DateCEG = ltCEG.Date;
                    DataReturn.LeadTimeCEG = ltCEG.LeadTime;
                    DataReturn.SourcingLead = empSL;
                    DataReturn.DateSL = ltSL.Date;
                    DataReturn.LeadTimeSL = ltSL.LeadTime;
                    DataReturn.Sourcing = empS;
                    DataReturn.DateSourcing = ltS.Date;
                    DataReturn.LeadTimeSourcing = ltS.LeadTime;
                    DataReturn.Buyer = empB;
                    DataReturn.DateBuyer = ltB.Date;
                    DataReturn.LeadTimeBuyer = ltB.LeadTime;

                    ListView.Add(DataReturn);
                }
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListReportView = ListView

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public Data.Domain.ESM.GeneralContent GetSMRequest2(string Email, SMReportFilterDTO Entity)
        {
            try
            {
                bool IsAdmin = false;
                string UserPlant = "";

                List<string> AdminList = SMAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .ToList();

                if (AdminList.Count > 0)
                {
                    IsAdmin = AdminList.Contains(Email);
                }

                var emp = EmployeeMaster.Where(p => p.Email == Email).FirstOrDefault();
                if (emp != null)
                {
                    var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
                    if (EmpPlant != null)
                    {
                        UserPlant = EmpPlant.PlantId;
                    }
                }

                List<SMRequestHeaderDTO> GetData = new List<SMRequestHeaderDTO>();
                StringBuilder sqlQuery = new StringBuilder();

                sqlQuery.Append(@"

                    select 
                        a.RequestNumber,
                        a.RequestorEmail,
                        a.RequestDate,
                        a.RequestorName,
                        a.StatusWorkflow,
                        a.Approver,
                        a.PICSourcing,
                        a.SMNumber,
                        a.JenisSM,
                        a.IsDeleted,
                        a.ModifyDated 
                    from SMRequestHeader a 
                    left join  SMRequestDetail b
                    on a.RequestNumber = b.RequestNumber
                    where 1=1
                    and (
	                    @IsAdmin = 1 
	                    or (@Plant = null or left(PlantCode, 4) = @Plant)
	                    or a.RequestorEmail = @CreatedBy 
	                    or a.Approver like '%'+ @CreatedBy +'%' 
	                    or a.PICBuyerSCCP = @CreatedBy 
	                    or a.PICSourcing = @CreatedBy
	                    )
                    and (@StartDate is null or a.RequestDate > @StartDate)
                    and (@EndDate is null or a.RequestDate < @EndDate)
                    and (@Purchasing is null or PurchasingGroup = @Purchasing)
                    and (@ServiceDescription is null or ServiceDesc like '%'+ @ServiceDescription +'%')
                    and (@ServiceGroup is null or ServiceGroup = @ServiceGroup)
                    and (@UOM is null or UOM = @UOM)
                    and (@Valuation is null or ValuationClass = @Valuation)
                    and (@PlantCode is null or PlantCode = @PlantCode)
                    and (@ServiceCategory is null or ServiceCat = @ServiceCategory)
                    ");

                if (Entity.StatusWorkflow != null)
                {
                    if (Entity.StatusWorkflow == "09")//completed
                    {
                        sqlQuery.Append(" and a.RequestNumber in (select distinct RequestNumber from SMWorkflowLog where Step = 9)");
                    }
                    if (Entity.StatusWorkflow == "03")//rejected
                    {
                        sqlQuery.Append(" and StatusWorkflow in ('03','16','17','18')");
                        sqlQuery.Append(" and isnull(a.IsModified, 0) <> 1");

                    }
                    if (Entity.StatusWorkflow == "processed")
                    {
                        sqlQuery.Append(" and StatusWorkflow in ('02','04','05','06','07','08')");
                        sqlQuery.Append(" and isnull(a.IsModified, 0) <> 1");

                    }
                    else if (Entity.StatusWorkflow == "submitted")
                    {
                        sqlQuery.Append(" and StatusWorkflow != '01'");
                    }
                    else if (Entity.StatusWorkflow == "01")//Draft
                    {
                        sqlQuery.Append(" and StatusWorkflow = @StatusWorkflow");
                    }
                }

                using (SqlCommand cmd = new SqlCommand(sqlQuery.ToString(), (SqlConnection)this.Database.Connection))
                {
                    cmd.Parameters.AddWithValue("@CreatedBy", Email);
                    cmd.Parameters.AddWithValue("@StartDate", (Entity.StartDate == null ? (object)DBNull.Value : (object)Entity.StartDate));
                    cmd.Parameters.AddWithValue("@EndDate", (Entity.EndDate == null ? (object)DBNull.Value : (object)Entity.EndDate));
                    cmd.Parameters.AddWithValue("@Purchasing", (string.IsNullOrEmpty(Entity.Purchasing) ? (object)DBNull.Value : Entity.Purchasing));
                    cmd.Parameters.AddWithValue("@ServiceDescription", (string.IsNullOrEmpty(Entity.ServiceDescription) ? (object)DBNull.Value : Entity.ServiceDescription));
                    cmd.Parameters.AddWithValue("@ServiceGroup", (string.IsNullOrEmpty(Entity.ServiceGroup) ? (object)DBNull.Value : Entity.ServiceGroup));
                    cmd.Parameters.AddWithValue("@UOM", (string.IsNullOrEmpty(Entity.UOM) ? (object)DBNull.Value : Entity.UOM));
                    cmd.Parameters.AddWithValue("@PlantCode", (string.IsNullOrEmpty(Entity.PlantCode) ? (object)DBNull.Value : Entity.PlantCode));
                    cmd.Parameters.AddWithValue("@Valuation", (string.IsNullOrEmpty(Entity.Valuation) ? (object)DBNull.Value : Entity.Valuation));
                    cmd.Parameters.AddWithValue("@ServiceCategory", (string.IsNullOrEmpty(Entity.ServiceCategory) ? (object)DBNull.Value : Entity.ServiceCategory));
                    cmd.Parameters.AddWithValue("@IsAdmin", IsAdmin);
                    cmd.Parameters.AddWithValue("@Plant", UserPlant);

                    if (!string.IsNullOrEmpty(Entity.StatusWorkflow))
                    {
                        if (Entity.StatusWorkflow == "01")
                        {
                            cmd.Parameters.AddWithValue("@StatusWorkflow", Entity.StatusWorkflow);
                        }
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    foreach (DataRow row in dataTable.Rows)
                    {
                        var data = new SMRequestHeaderDTO();
                        data.RequestNumber = row["RequestNumber"].ToString();
                        data.RequestDate = DateTime.Parse(row["RequestDate"].ToString());
                        data.RequestorEmail = row["RequestorEmail"].ToString();
                        data.RequestorName = row["RequestorName"].ToString();
                        data.StatusWorkflow = row["StatusWorkflow"].ToString();
                        data.Approver = row["Approver"].ToString();
                        data.PICSourcing = row["PICSourcing"].ToString();
                        data.SMNumber = row["SMNumber"].ToString();
                        data.JenisSM = row["JenisSM"].ToString();
                        data.IsDeleted = Convert.ToBoolean(row["IsDeleted"]);
                        data.ModifyDated = DateTime.Parse(row["ModifyDated"].ToString());

                        GetData.Add(data);
                    }
                }

                var ListView = new List<SMReportView>();
                var listViewDetail = new SMRequestDetail();
                foreach (var x in GetData)
                {
                    var DataReturn = new SMReportView();
                    DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy hh:mm:ss");
                    DataReturn.RequestNumber = x.RequestNumber;
                    DataReturn.RequestorName = x.RequestorName;
                    DataReturn.Approver = x.Approver;
                    DataReturn.WorkflowStatus = x.StatusWorkflow;
                    DataReturn.PICSourcing = x.PICSourcing;
                    DataReturn.ApprovalStatus = SMGetStatusWorkflow(x.StatusWorkflow);
                    DataReturn.SAPSMNumber = x.SMNumber;
                    DataReturn.IsDeleted = x.IsDeleted;
                    if (x.StatusWorkflow == "09")
                    {
                        TimeSpan? sla = x.ModifyDated - x.RequestDate;
                        DataReturn.SlaRequest = (sla == null) ? "-" : sla.Value.Days.ToString();
                        if (x.IsDeleted == false)
                        {
                            DataReturn.SAPStatus = "Active";
                        }
                        else
                        {
                            DataReturn.SAPStatus = "InActive";
                        }
                    }
                    else
                    {
                        DataReturn.SlaRequest = "-";
                        DataReturn.SAPStatus = null;
                    }
                    var GetDataDetail = SMContext.SMRequestDetail.Where(es => es.RequestNumber == x.RequestNumber).FirstOrDefault();

                    if (GetDataDetail != null)
                    {
                        listViewDetail = GetDataDetail;
                    }
                    else
                    {
                        listViewDetail = null;
                    }
                    DataReturn.SMReportDetailView = listViewDetail;

                    ListView.Add(DataReturn);
                }
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListReportView = ListView

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public Data.Domain.ESM.GeneralContent GetSMRequestNonCompleted(string Email)
        {
            try
            {
                var GetData = SMContext.SMRequestHeader.Select(es => new SMRequestHeaderDTO
                {
                    RequestDate = es.RequestDate,
                    RequestorEmail = es.RequestorEmail,
                    RequestNumber = es.RequestNumber,
                    RequestorName = es.RequestorName,
                    StatusWorkflow = es.StatusWorkflow,
                    Approver = es.Approver,
                    PICSourcing = es.PICSourcing,
                    SMNumber = es.SMNumber,
                    JenisSM = es.JenisSM,
                    IsDeleted = es.IsDeleted,
                    ModifyDated = es.ModifyDated,
                }).Where(es => 
                    es.RequestorEmail == Email 
                    && !new[] { "09","10", "11", "14", "15", "28" }.Contains(es.StatusWorkflow)
                    )
                .OrderByDescending(es => es.RequestDate).ToList();

                var ListSM = new List<SMRequestHeaderViewDTO>();
                foreach (var x in GetData)
                {
                    var DataReturn = new SMRequestHeaderViewDTO();
                    DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy hh:mm:ss");
                    DataReturn.RequestNumber = x.RequestNumber;
                    DataReturn.RequestorName = x.RequestorName;
                    DataReturn.Approver = x.Approver;
                    DataReturn.WorkflowStatus = x.StatusWorkflow;
                    DataReturn.PICSourcing = x.PICSourcing;
                    DataReturn.ApprovalStatus = SMGetStatusWorkflow(x.StatusWorkflow);
                    DataReturn.SAPSMNumber = x.SMNumber;
                    DataReturn.IsDeleted = x.IsDeleted;

                    var ReqDtl = SMRequestDetail.Where(p => p.RequestNumber == x.RequestNumber).FirstOrDefault();
                    DataReturn.ServiceDescription = ReqDtl.ServiceDesc;
                    DataReturn.Purpose = ReqDtl.Purpose;

                    DataReturn.SlaRequest = "-";
                    DataReturn.SAPStatus = null;
                    
                    ListSM.Add(DataReturn);
                }
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListSMHeaderView = ListSM

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public Data.Domain.ESM.GeneralContent GetSMRequestCompleted(string Email)
        {
            try
            {
                var GetData = SMContext.SMRequestHeader.Select(es => new SMRequestHeaderDTO
                {
                    RequestDate = es.RequestDate,
                    RequestorEmail = es.RequestorEmail,
                    RequestNumber = es.RequestNumber,
                    RequestorName = es.RequestorName,
                    StatusWorkflow = es.StatusWorkflow,
                    Approver = es.Approver,
                    PICSourcing = es.PICSourcing,
                    SMNumber = es.SMNumber,
                    JenisSM = es.JenisSM,
                    IsDeleted = es.IsDeleted,
                    ModifyDated = es.ModifyDated,
                }).Where(es =>
                    es.RequestorEmail == Email
                    && new[] { "09", "10", "11", "14", "15", "28" }.Contains(es.StatusWorkflow)
                    )
                .OrderByDescending(es => es.RequestDate).ToList();

                var ListMM = new List<SMRequestHeaderViewDTO>();
                foreach (var x in GetData)
                {
                    var DataReturn = new SMRequestHeaderViewDTO();
                    DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy hh:mm:ss");
                    DataReturn.RequestNumber = x.RequestNumber;
                    DataReturn.RequestorName = x.RequestorName;
                    DataReturn.Approver = x.Approver;
                    DataReturn.WorkflowStatus = x.StatusWorkflow;
                    DataReturn.PICSourcing = x.PICSourcing;
                    DataReturn.ApprovalStatus = SMGetStatusWorkflow(x.StatusWorkflow);
                    DataReturn.SAPSMNumber = x.SMNumber;
                    DataReturn.IsDeleted = x.IsDeleted;

                    var ReqDtl = SMRequestDetail.Where(p => p.RequestNumber == x.RequestNumber).FirstOrDefault();
                    DataReturn.ServiceDescription = ReqDtl.ServiceDesc;
                    DataReturn.Purpose = ReqDtl.Purpose;

                    var lastWFL = SMWorkflowLogs.Where(p => p.RequestNumber == x.RequestNumber)
                            .OrderByDescending(p => p.WorkflowLogID).FirstOrDefault();

                    if (x.StatusWorkflow == "28")
                    {
                        //approver buyer only
                        DataReturn.Approver = SMModifyApprover;
                    }
                    if (x.StatusWorkflow == "11")
                    {
                        //approver buyer only
                        DataReturn.Approver = SMDeletionApprover;
                        DataReturn.ApprovalStatus = lastWFL.StatusWorkflow;
                    }
                    if (x.StatusWorkflow == "09")
                    {
                        TimeSpan? sla = x.ModifyDated - x.RequestDate;
                        DataReturn.SlaRequest = (sla == null) ? "-" : sla.Value.Days.ToString();
                        if (x.IsDeleted == false)
                        {
                            DataReturn.SAPStatus = "Active";
                        }
                        else
                        {
                            DataReturn.SAPStatus = "InActive";
                        }
                    }
                    if (x.StatusWorkflow == "15") //General Actived
                    {
                        DataReturn.ApprovalStatus = lastWFL.StatusWorkflow;

                    }
                    else
                    {
                        DataReturn.SlaRequest = "-";
                        DataReturn.SAPStatus = null;
                    }
                    ListMM.Add(DataReturn);
                }
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListSMHeaderView = ListMM

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public Data.Domain.ESM.GeneralContent GetSMRequestNonTrading(string Email)
        {
            try
            {
                var GetData = SMContext.SMRequestHeader.Select(es => new SMRequestHeaderDTO
                {
                    RequestDate = es.RequestDate,
                    RequestorEmail = es.RequestorEmail,
                    RequestNumber = es.RequestNumber,
                    RequestorName = es.RequestorName,
                    StatusWorkflow = es.StatusWorkflow,
                    Approver = es.Approver,
                    PICSourcing = es.PICSourcing,
                    SMNumber = es.SMNumber,
                    JenisSM = es.JenisSM,
                    IsDeleted = es.IsDeleted,
                    ModifyDated = es.ModifyDated,
                }).Where(es => es.RequestorEmail == Email && es.JenisSM == "Non Trading").OrderByDescending(es => es.RequestDate).ToList();

                var ListMM = new List<SMRequestHeaderViewDTO>();
                foreach (var x in GetData)
                {
                    var DataReturn = new SMRequestHeaderViewDTO();
                    DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy hh:mm:ss");
                    DataReturn.RequestNumber = x.RequestNumber;
                    DataReturn.RequestorName = x.RequestorName;
                    DataReturn.Approver = x.Approver;
                    DataReturn.WorkflowStatus = x.StatusWorkflow;
                    DataReturn.PICSourcing = x.PICSourcing;
                    DataReturn.ApprovalStatus = SMGetStatusWorkflow(x.StatusWorkflow);
                    DataReturn.SAPSMNumber = x.SMNumber;
                    DataReturn.IsDeleted = x.IsDeleted;

                    var ReqDtl = SMRequestDetail.Where(p => p.RequestNumber == x.RequestNumber).FirstOrDefault();
                    DataReturn.ServiceDescription = ReqDtl.ServiceDesc;
                    DataReturn.Purpose = ReqDtl.Purpose;

                    var lastWFL = SMWorkflowLogs.Where(p => p.RequestNumber == x.RequestNumber)
                            .OrderByDescending(p => p.WorkflowLogID).FirstOrDefault();

                    if (x.StatusWorkflow == "28")
                    {
                        //approver buyer only
                        DataReturn.Approver = SMModifyApprover;
                    }
                    if (x.StatusWorkflow == "11")
                    {
                        //approver buyer only
                        DataReturn.Approver = SMDeletionApprover;
                        DataReturn.ApprovalStatus = lastWFL.StatusWorkflow;
                    }
                    if (x.StatusWorkflow == "09")
                    {
                        TimeSpan? sla = x.ModifyDated - x.RequestDate;
                        DataReturn.SlaRequest = (sla == null) ? "-" : sla.Value.Days.ToString();
                        if (x.IsDeleted == false)
                        {
                            DataReturn.SAPStatus = "Active";
                        }
                        else
                        {
                            DataReturn.SAPStatus = "InActive";
                        }
                    }
                    if (x.StatusWorkflow == "15") //General Actived
                    {
                        //var lastStep = SMWorkflowLogs
                        //    .Where(p => p.RequestNumber == x.RequestNumber)
                        //    .OrderByDescending(p => p.WorkflowLogID)
                        //    .FirstOrDefault()?.Step;
                        //if(lastStep != null)
                        //{
                        //    switch (lastStep.ToString())
                        //    {
                        //        case "20":
                        //            DataReturn.ApprovalStatus = "Modify Approved";
                        //            break;
                        //        case "29":
                        //            DataReturn.ApprovalStatus = "Modified Rejected";
                        //            break;
                        //        case "11":
                        //            DataReturn.ApprovalStatus = lastWFL.StatusWorkflow;//"Deletion Approved";
                        //            break;
                        //        case "14":
                        //            DataReturn.ApprovalStatus = "Waiting For Deletion Review By Buyer SCCP";
                        //            break;
                        //        default:
                        //            DataReturn.ApprovalStatus = lastWFL.StatusWorkflow;
                        //            break;
                        //    }

                        //}
                        DataReturn.ApprovalStatus = lastWFL.StatusWorkflow;

                    }
                    else
                    {
                        DataReturn.SlaRequest = "-"; 
                        DataReturn.SAPStatus = null;
                    }
                    ListMM.Add(DataReturn);
                }
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListSMHeaderView = ListMM

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public Data.Domain.ESM.GeneralContent CreateSMNonTrading(RequestSM Entity)
        {
            try
            {
                if (Entity.Files == null || Entity.Files.ContentLength < 0)
                {
                    var Returnx = new Data.Domain.ESM.GeneralContent()
                    {
                        Error = true,
                        Message = "Attachment is Mandatory"


                    };
                    return Returnx;
                }

                var DataSMRequestHeader = new SMRequestHeader()
                {
                    RequestNumber = GetRequestNumber().RequestNumber,
                    RequestDate = DateTime.Now,
                    RequestorName = Entity.RequestorName,
                    RequestorEmail = Entity.RequestorEmail,
                    StatusWorkflow = "02",
                    IsDeleted = false,
                    ModifyDated = null,
                    ModifiedBy = null,
                    JenisSM = "Non Trading"
                };

                var DataSMRequestDetail = new SMRequestDetail()
                {
                    RequestNumber = DataSMRequestHeader.RequestNumber,
                    PlantCode = Entity.PlantCode,
                    ServiceCat = Entity.ServiceCategory,
                    PurchasingGroup = Entity.PurchasingGroup,
                    SMType = Entity.SMType,
                    UOM = Entity.UOM,
                    ServiceGroup = Entity.ServiceGroups,
                    GL = Entity.GL,
                    GLDesc = Entity.GLDesc,
                    IndustrySector = Entity.IndustrySector,
                    Purpose = Entity.Purpose,
                    ServiceDesc = Entity.ServiceDescription,
                    ValuationClass = Entity.ValuationClass,
                    AdditionalText = Entity.AdditionalText,
                };
                string filename = Path.GetFileName(Entity.Files.FileName);
                var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                string filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Upload/MM"), filename);
                Entity.Files.SaveAs(filePath);
                DataSMRequestDetail.FileNames = filename;
                //DataMMRequestDetail.FileUrl = x+"/Upload/MM/"+filename;
                DataSMRequestDetail.FileUrl = x + "/Upload/MM/" + filename;

                //var GetApprover = SMWorkflowConfig.Where(es => es.MaterialGroup == DataSMRequestDetail.ServiceGroup).FirstOrDefault();
                var GetApprover = GetApproverSM(DataSMRequestDetail.ServiceGroup, DataSMRequestDetail.ValuationClass);

                if (GetApprover != null)
                {
                    DataSMRequestHeader.Approver = GetApprover.CEG + "," + " " + GetApprover.SourcingLead.Trim() + "," + " " + GetApprover.BuyerSCCP.Trim();
                }
                else
                {
                    var ReturnZ = new Data.Domain.ESM.GeneralContent()
                    {
                        Error = true,
                        Message = "Approvers For This Request Does Not Exist."
                    };
                    return ReturnZ;
                }
               
                var DataMMWorkflowLogOne = new Data.Domain.ESM.SMWorkflowLog()
                {
                    RequestNumber = DataSMRequestHeader.RequestNumber,
                    StatusWorkflow = _WorkflowStatus.SMWorkflowStepOne(),
                    ModifiedBy = DataSMRequestHeader.RequestorEmail,
                    ModifiedDated = DateTime.Now,
                    WorkflowRole = Entity.WorkflowRole,
                    Step = 1

                };
                var DataMMWorkflowLogTwo = new Data.Domain.ESM.SMWorkflowLog()
                {
                    RequestNumber = DataSMRequestHeader.RequestNumber,
                    StatusWorkflow = _WorkflowStatus.SMWorkflowStepTwo(),
                    ModifiedBy = GetApprover.CEG,
                    ModifiedDated = DateTime.Now,
                    WorkflowRole = Entity.WorkflowRole,
                    Step = 2

                };

                // var CreateMMSAP = APIHelper.SAPConnectionMM();
                // DataMMRequestHeader.MMNumber = CreateMMSAP.DataAPI.ROW.MATNR;
                SMContext.SMRequestHeader.Add(DataSMRequestHeader);
                SMContext.SMRequestDetail.Add(DataSMRequestDetail);
                SMContext.SMWorkflowLogs.Add(DataMMWorkflowLogOne);
                SMContext.SMWorkflowLogs.Add(DataMMWorkflowLogTwo);

                SMContext.SaveChanges();
                SMRequestDetail DetailReqEmail = new SMRequestDetail();
                DetailReqEmail = new SMRequestDetail {
                    RequestNumber = DataSMRequestHeader.RequestNumber,
                    PlantCode = Entity.PlantCode,
                    MaterialCategory = Entity.ServiceCategory,
                    PurchasingGroup = Entity.PurchasingGroup,
                    SMType = Entity.SMType,
                    UOM = Entity.UOM,
                    ServiceGroup = Entity.ServiceGroups,
                    GL = Entity.GL,
                    GLDesc = Entity.GLDesc,
                    IndustrySector = Entity.IndustrySector,
                    Purpose = Entity.Purpose,
                    MaterialDescription = Entity.ServiceDescription,
                    ValuationClass = Entity.ValuationClass,
                    FileNames = DataSMRequestDetail.FileNames,
                    FileUrl = DataSMRequestDetail.FileUrl,
                };
                //GetApprover.CEG.Trim()
                var Email = _EmailServices.SendMail(Entity.RequestorEmail, "itnoval14@gmail.com",
                    "New SAP SM Request Need " + GetApprover.CEG + "Approval",
                    DetailReqEmail, "", 2, DataSMRequestHeader.RequestNumber, null, null);


                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    EmailNotification = Email.EmailNotification

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent DirectToBuyerSCCP(string RequestNumber, string User, string Reason)
        {
            try
            {
                var GetHeader = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                GetHeader.StatusWorkflow = "08";
                var WorkflowLog = new SMWorkflowLog()
                {
                    ModifiedBy = User,
                    ModifiedDated = DateTime.Now,
                    Reason = Reason,
                    StatusWorkflow = "Buyer SCCP Review",
                    RequestNumber = RequestNumber,
                    Step = 8
                };
                Entry(GetHeader).State = EntityState.Modified;
                SMWorkflowLogs.Add(WorkflowLog);

                SaveChanges();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "Request Have Been Proceed To Buyer SCCP"

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = "Service Error Occured : " + ex.Message + " " + ex.InnerException

                };
                return Return;

            }
        }
        public GeneralContent SoftDeleteSM(string RequestNumber, string Email)
        {
            try
            {

                var CheckRole = EmployeeMaster.Where(es => es.Email.Trim() == Email.Trim()).FirstOrDefault().IsRequestor;
                if (CheckRole == true)
                {
                    var CheckStatusWorkflow = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    CheckStatusWorkflow.IsDeleted = true;

                    SMContext.Entry(CheckStatusWorkflow).State = EntityState.Modified;
                    SMContext.SaveChanges();

                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;
                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Message = "The Request Cannot Blocked , You Dont Have Permission to Delete"
                        //sssas
                    };
                    return Return;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent GetSMRequestForApprover(string Email)
        {
            try
            {

                var GetWorkflowRole = NewGetEmployeeLogon(Email.Trim()).EmployeeDetail.WorkflowRole;
                var ListMM = new List<SMRequestHeaderViewDTO>();
                if (Email == SMAdmins)
                {
                    GetWorkflowRole = "CEG";
                }
                if (GetWorkflowRole == "CEG" || GetWorkflowRole == "BPO")
                {
                    var GetData = SMRequestHeader.AsQueryable().Select(es => new SMRequestHeaderDTO
                    {
                        RequestDate = es.RequestDate,
                        RequestorEmail = es.RequestorEmail,
                        RequestNumber = es.RequestNumber,
                        RequestorName = es.RequestorName,
                        StatusWorkflow = es.StatusWorkflow,
                        Approver = es.Approver,
                        SMNumber = es.SMNumber,
                        JenisSM = es.JenisSM,
                        IsDeleted = es.IsDeleted

                    }).Where(es => es.StatusWorkflow == "02" && es.IsDeleted == false && es.JenisSM == "Non Trading").OrderByDescending(es => es.RequestDate).ToList()
                     .Where(SS => SS.Approver.Split(',')[0].Trim() == Email.Trim()).ToList();



                    foreach (var x in GetData)
                    {
                        var DataReturn = new SMRequestHeaderViewDTO();
                        DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy hh:mm:ss");
                        DataReturn.RequestNumber = x.RequestNumber;
                        DataReturn.RequestorName = x.RequestorName;
                        DataReturn.ApprovalStatus = x.StatusWorkflow;
                        DataReturn.StatusWorkflowDesc = SMGetStatusWorkflow(x.StatusWorkflow);
                        DataReturn.SAPSMNumber = x.SMNumber;
                        ListMM.Add(DataReturn);
                    }

                }
                if (GetWorkflowRole == "SCCP")
                {
                    var GetData = SMRequestHeader.AsQueryable().Select(es => new SMRequestHeaderDTO
                    {
                        RequestDate = es.RequestDate,
                        RequestorEmail = es.RequestorEmail,
                        RequestNumber = es.RequestNumber,
                        RequestorName = es.RequestorName,
                        StatusWorkflow = es.StatusWorkflow,
                        Approver = es.Approver,
                        SMNumber = es.SMNumber,
                        JenisSM = es.JenisSM,
                        IsDeleted = es.IsDeleted

                    }).Where(es => es.StatusWorkflow == "05" && es.IsDeleted == false && es.JenisSM == "Non Trading").OrderByDescending(es => es.RequestDate).ToList()
                    .Where(SS => SS.Approver.Split(',')[1].Trim() == Email.Trim()).ToList();



                    foreach (var x in GetData)
                    {
                        var DataReturn = new SMRequestHeaderViewDTO();
                        DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy hh:mm:ss");
                        DataReturn.RequestNumber = x.RequestNumber;
                        DataReturn.RequestorName = x.RequestorName;
                        DataReturn.ApprovalStatus = x.StatusWorkflow;
                        DataReturn.StatusWorkflowDesc = SMGetStatusWorkflow(x.StatusWorkflow);
                        DataReturn.SAPSMNumber = x.SMNumber;
                        ListMM.Add(DataReturn);
                    }
                }

                if (GetWorkflowRole == "Buyer SCCP")
                {
                    List<SMRequestHeaderDTO> ListRequest = new List<SMRequestHeaderDTO>();

                    var GetData = SMRequestHeader.AsQueryable().Select(es => new SMRequestHeaderDTO
                    {
                        RequestDate = es.RequestDate,
                        RequestorEmail = es.RequestorEmail,
                        RequestNumber = es.RequestNumber,
                        RequestorName = es.RequestorName,
                        StatusWorkflow = es.StatusWorkflow,
                        Approver = es.Approver,
                        SMNumber = es.SMNumber,
                        JenisSM = es.JenisSM,
                        IsDeleted = es.IsDeleted,
                        DeletionApprover = es.DeletionApprover

                    }).Where(es => (
                            (es.StatusWorkflow == "08")
                            )
                        //&& es.IsDeleted == false 
                        && es.JenisSM == "Non Trading")
                    .OrderByDescending(es => es.RequestDate)
                    .ToList()
                        .Where(SS => (SS.Approver.Split(',')[2].Trim() == Email.Trim()))
                        .ToList();

                    if (Email == SMDeletionApprover || Email == SMModifyApprover)
                    {
                        var GetDataModDelBR = SMRequestHeader.AsQueryable().Select(es => new SMRequestHeaderDTO
                        {
                            RequestDate = es.RequestDate,
                            RequestorEmail = es.RequestorEmail,
                            RequestNumber = es.RequestNumber,
                            RequestorName = es.RequestorName,
                            StatusWorkflow = es.StatusWorkflow,
                            Approver = es.Approver,
                            SMNumber = es.SMNumber,
                            JenisSM = es.JenisSM,
                            IsDeleted = es.IsDeleted,
                            DeletionApprover = es.DeletionApprover

                        }).Where(es =>
                            (Email == SMDeletionApprover && es.StatusWorkflow == "10") //request for deletion (block) - pending for buyer sccp approval
                            || (Email == SMModifyApprover && es.StatusWorkflow == "28") //request for modify SM = 28 MM = 18
                            || (Email == SMDeletionApprover && es.StatusWorkflow == "14") //request for undeletion (unblock)
                            && es.JenisSM == "Non Trading")
                        .OrderByDescending(es => es.RequestDate)
                        .ToList();

                        ListRequest.AddRange(GetDataModDelBR);
                    }

                    var GetListDelNR = SMDeletionNonRequest
                        .Where(p => 
                            p.DeletionApprover.Trim().ToLower() == Email.Trim().ToLower())
                        .ToList();

                    ListRequest.AddRange(GetData);

                    if (GetListDelNR.Count > 0)
                    {
                        foreach (var es in GetListDelNR)
                        {
                            var nr = new SMRequestHeaderDTO
                            {
                                RequestDate = es.RequestedDated,
                                RequestorEmail = es.RequestedBy,
                                RequestNumber = "Non-Request",
                                RequestorName = GetEmployeeName(es.RequestedBy),
                                StatusWorkflow = es.WorkflowStatus,
                                Approver = es.DeletionApprover,
                                SMNumber = es.SAPReqNo,
                                //JenisSM = es.,
                                //IsDeleted = ,
                                DeletionApprover = es.DeletionApprover
                            };

                            ListRequest.Add(nr);
                        }
                    }

                    var GetListModNR = SMSAPModifyLog
                        .Where(p => 
                            p.ModifyApprover.Trim().ToLower() == Email.Trim().ToLower()
                            && p.WorkflowStatusCode == 2
                            )                        
                        .ToList();

                    if(GetListModNR.Count > 0)
                    {
                        foreach (var es in GetListModNR)
                        {
                            var nr = new SMRequestHeaderDTO
                            {
                                RequestDate = es.RequestedDated,
                                RequestorEmail = es.ModifyRequestor,
                                RequestNumber = "Non-Request",
                                RequestorName = GetEmployeeName(es.ModifyRequestor),
                                StatusWorkflow = "28", //es.WorkflowStatus,
                                Approver = es.ModifyApprover,
                                SMNumber = es.ASNUM,

                                ModifyApprover = es.ModifyApprover
                            };

                            ListRequest.Add(nr);
                        }
                    }

                    foreach (var x in ListRequest.OrderByDescending(p => p.RequestDate).ToList())
                    {
                        var DataReturn = new SMRequestHeaderViewDTO();
                        DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy hh:mm:ss");
                        DataReturn.RequestNumber = x.RequestNumber;
                        DataReturn.RequestorName = x.RequestorName;
                        DataReturn.ApprovalStatus = x.StatusWorkflow;
                        DataReturn.StatusWorkflowDesc = x.StatusWorkflow == "10" ? "Waiting For Deletion Non Trading Review By Buyer SCCP" : SMGetStatusWorkflow(x.StatusWorkflow);
                        DataReturn.SAPSMNumber = x.SMNumber;
                        ListMM.Add(DataReturn);
                    }
                    
                }
                if (GetWorkflowRole == "Sourcing")
                {
                    var GetData = SMRequestHeader.AsQueryable().Select(es => new SMRequestHeaderDTO
                    {
                        RequestDate = es.RequestDate,
                        RequestorEmail = es.RequestorEmail,
                        RequestNumber = es.RequestNumber,
                        RequestorName = es.RequestorName,
                        StatusWorkflow = es.StatusWorkflow,
                        Approver = es.Approver,
                        SMNumber = es.SMNumber,
                        JenisSM = es.JenisSM,
                        PICSourcing = es.PICSourcing,
                        IsDeleted = es.IsDeleted

                    }).Where(es => es.StatusWorkflow == "07" && es.PICSourcing.Trim() == Email.Trim() && es.IsDeleted == false && es.JenisSM == "Non Trading")
                    .OrderByDescending(es => es.RequestDate).ToList();


                    foreach (var x in GetData)
                    {
                        var DataReturn = new SMRequestHeaderViewDTO();
                        DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy hh:mm:ss");
                        DataReturn.RequestNumber = x.RequestNumber;
                        DataReturn.RequestorName = x.RequestorName;
                        DataReturn.ApprovalStatus = x.StatusWorkflow;
                        DataReturn.StatusWorkflowDesc = SMGetStatusWorkflow(x.StatusWorkflow);
                        DataReturn.SAPSMNumber = x.SMNumber;
                        ListMM.Add(DataReturn);
                    }
                }


                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListSMHeaderView = ListMM,

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent GetSMDetail(string RequestNumber, string Email)
        {
            try
            {
                var GetRole = NewGetEmployeeLogon(Email.Trim()).EmployeeDetail.WorkflowRole;
                var GetMaterial = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().ServiceGroup;
                List<NewWorkflowConfigDTO> GetListDisposisi = new List<NewWorkflowConfigDTO>();
                List<NewWorkflowConfigDTO> GetListEmailSourcing = new List<NewWorkflowConfigDTO>();
                List<SplitEmailDisposisi> ds = new List<SplitEmailDisposisi>();
                List<SplitEmailDisposisi> DisposisiSourcing = new List<SplitEmailDisposisi>();

                if (GetRole == "CEG")
                {
                    var listCEG = SMWorkflowConfig
                        .Where(p => p.CEG != Email)
                        .GroupBy(p => p.CEG)
                        .Select(g => g.FirstOrDefault())
                        .ToList();

                    GetListDisposisi = listCEG.Select(es => new NewWorkflowConfigDTO
                    {
                        DisposisiSourcingLead = es.CEG

                    }).ToList();

                }
                if (GetRole == "SCCP")
                {
                    GetListDisposisi = SMWorkflowConfig.Select(es => new NewWorkflowConfigDTO
                    {
                        DisposisiSourcingLead = es.DisposisiSourcingLead,
                        MaterialGroup = es.MaterialGroup
                    }).Where(es => es.MaterialGroup == GetMaterial).Distinct().ToList();

                    GetListEmailSourcing = SMWorkflowConfig.Select(es => new NewWorkflowConfigDTO
                    {
                        EmailSourcing = es.EmailSourcing,
                        MaterialGroup = es.MaterialGroup,
                        SourcingLead = es.SourcingLead,
                    }).Where(es => es.SourcingLead == Email.Trim()).Take(1).ToList();
                    foreach (var x in GetListEmailSourcing)
                    {
                        var s = x.EmailSourcing.Split(',');
                        foreach (var o in s)
                        {
                            var data = new SplitEmailDisposisi();
                            data.EmailSourcings = o;
                            ds.Add(data);
                        }

                    }

                }
                if (GetRole == "Buyer SCCP")
                {
                    GetListDisposisi = SMWorkflowConfig.Select(es => new NewWorkflowConfigDTO
                    {
                        DisposisiSourcingLead = es.DisposisiBuyerSCCP,
                        MaterialGroup = es.MaterialGroup
                    }).Where(es => es.MaterialGroup == GetMaterial).Distinct().ToList();


                }
                if (GetRole == "Sourcing")
                {
                    GetListDisposisi = SMWorkflowConfig.Select(es => new NewWorkflowConfigDTO
                    {
                        DisposisiSourcingLead = es.DisposisiEmailSourcing,
                        MaterialGroup = es.MaterialGroup
                    }).Where(es => es.MaterialGroup == GetMaterial).Distinct().ToList();

                    foreach (var x in GetListDisposisi)
                    {
                        var s = x.DisposisiSourcingLead.Split(',');
                        foreach (var o in s)
                        {
                            var data = new SplitEmailDisposisi();
                            data.EmailSourcings = o;
                            DisposisiSourcing.Add(data);
                        }

                    }
                }

                var GetHeader = SMRequestHeader.Select(es => new SMRequestHeaderDTO
                {
                    RequestNumber = es.RequestNumber,
                    RequestDate = es.RequestDate,
                    RequestorName = es.RequestorName,
                    Approver = es.Approver,
                    RequestorEmail = es.RequestorEmail

                }).Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                var ViewHeader = new SMRequestHeaderViewDTO()
                {
                    RequestNumber = GetHeader.RequestNumber,
                    RequestDate = GetHeader.RequestDate.ToString("dd MMMM yyyy"),
                    RequestorName = GetHeader.RequestorName,
                    Approver = GetHeader.Approver,
                    RequestorEmail = GetHeader.RequestorEmail

                };

                var GetData = SMRequestDetail.Select(es => new SMRequestDetailDTO
                {
                    RequestNumber = es.RequestNumber,
                    ItemCategoryGroup = es.ItemCategoryGroup,
                    PlantCode = es.PlantCode,
                    PurchasingGroup = es.PurchasingGroup,
                    SMType = es.SMType + " Non-Trading (Non Stock)",
                    AuthorizationGroup = es.AuthorizationGroup,
                    MaterialCategory = es.MaterialCategory,
                    DistrChanel = es.DistrChanel,
                    UOM = es.UOM,
                    TaxData = es.TaxData,
                    Extend = es.Extend,
                    SerialNumber = es.SerialNumber,
                    Manufacturer = es.Manufacturer,
                    LoadingGroup = es.LoadingGrp,
                    TransGrp = es.TransGrp,
                    Batch = es.Batch,
                    Availabilitys = es.Availabilitys,
                    ServiceGroup = es.ServiceGroup,
                    ServiceGroupDesc = "",
                    ServiceCat = es.ServiceCat,
                    ServiceDesc = es.ServiceDesc,
                    AdditionalText = es.AdditionalText,
                    SRPType = es.SRPType,
                    GL = es.GL,
                    GLDesc = es.GLDesc,
                    SalesOrg = es.SalesOrg,
                    ProfitCentre = es.ProfitCentre,
                    WarehouseNumber = es.WarehouseNumber,
                    Purpose = es.Purpose,
                    ExternalManufacturer = es.ExternalManufacturer,
                    MaterialDescription = es.MaterialDescription,
                    ValuationClass = es.ValuationClass,
                    AcctAssmtGrpMat = es.AcctAssmtGrpMat,
                    FileNames = es.FileNames,
                    FileUrl= es.FileUrl
                }).Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                var SrvGroupDesc = T023.Where(p => p.MATKL == GetData.ServiceGroup).FirstOrDefault();
                if (SrvGroupDesc != null)
                    GetData.ServiceGroupDesc = SrvGroupDesc.Description.ToString();

                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    SMDetail = GetData,
                    DataSMHeaderView = ViewHeader,
                    ListDisposisi = GetListDisposisi,
                    ListDisposisiSourcing = DisposisiSourcing,
                    ListSourcing = ds,
                    WorkflowRole = GetRole

                };
                return Return;

            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent UpdateSMRequestSubmitNonTradingApproval(RequestSMNonTrading Entity, string Email, string EmailSourcing)
        {
            try
            {
                HelperConstSAP _HelperPayload = new HelperConstSAP();
                var GetDetailSM = SMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetHeaderSM = SMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetRole = NewGetEmployeeLogon(Email.Trim()).EmployeeDetail.WorkflowRole;

                if(Entity.ServiceGroups != GetDetailSM.ServiceGroup)
                {
                    return UpdateServiceGroup(Entity, Email);
                }
                else
                {

                    if (GetRole == "CEG" || GetRole == "BPO")
                    {
                        var DataMMWorkflowLogFour = new SMWorkflowLog()
                        {
                            RequestNumber = Entity.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.SMWorkflowStepFour(),
                            WorkflowRole = GetRole,
                            ModifiedBy = Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Entity.Reason,
                            Step = 4
                        };

                        var GetApprover = SMWorkflowConfig.Where(es => es.MaterialGroup == Entity.ServiceGroups).FirstOrDefault();

                        var DataMMWorkflowLogFive = new SMWorkflowLog()
                        {
                            RequestNumber = Entity.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.SMWorkflowStepFive(),
                            WorkflowRole = GetRole,
                            ModifiedBy = GetApprover.SourcingLead,
                            ModifiedDated = DateTime.Now,
                            Step = 5
                        };
                        GetHeaderSM.StatusWorkflow = "05";
                        SMContext.SMWorkflowLogs.Add(DataMMWorkflowLogFour);
                        SMContext.SMWorkflowLogs.Add(DataMMWorkflowLogFive);
                        //s
                        GetDetailSM.RequestNumber = Entity.RequestNumber;
                        GetDetailSM.PlantCode = Entity.PlantCode;
                        GetDetailSM.PurchasingGroup = Entity.PurchasingGroup;
                        // GetDetailSM.MMType = Entity.MaterialType;
                        GetDetailSM.IndustrySector = Entity.IndustrySector;
                        GetDetailSM.ServiceCat = Entity.ServiceCategory;
                        GetDetailSM.UOM = Entity.UOM;
                        GetDetailSM.GL = Entity.GL;
                        GetDetailSM.GLDesc = Entity.GLDesc;
                        GetDetailSM.Purpose = Entity.Purpose;
                        GetDetailSM.ServiceGroup = GetDetailSM.ServiceGroup;
                        GetDetailSM.ServiceDesc = Entity.ServiceDescription;
                        GetDetailSM.MaterialDescription = Entity.ServiceDescription;
                        GetDetailSM.ValuationClass = Entity.ValuationClass;
                        GetDetailSM.AdditionalText = Entity.AdditionalText;
                        GetHeaderSM.RequestDate = DateTime.Now;

                        SMContext.Entry(GetDetailSM).State = EntityState.Modified;
                        SMContext.Entry(GetHeaderSM).State = EntityState.Modified;
                        SMContext.SaveChanges();

                        var GTDetailSM = new SMRequestDetail
                        {

                            RequestNumber = Entity.RequestNumber,
                            PlantCode = Entity.PlantCode,
                            PurchasingGroup = Entity.PurchasingGroup,
                            // GetDetailSM.MMType = Entity.MaterialType
                            IndustrySector = Entity.IndustrySector,
                            ServiceCat = Entity.ServiceCategory,
                            UOM = Entity.UOM,
                            GL = Entity.GL,
                            GLDesc = Entity.GLDesc,
                            Purpose = Entity.Purpose,
                            ServiceDesc = Entity.ServiceDescription,
                            ValuationClass = Entity.ValuationClass
                        };
                        var EmailServices = _EmailServices.SendMail(Email, GetHeaderSM.Approver.Split(',')[1].Trim().ToString(), "New SAP MM/SM Request Need " + GetHeaderSM.Approver.Split(',')[1].Trim().ToString(),
               GTDetailSM, "", 5, GetHeaderSM.RequestNumber, Entity.Reason, null);
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "Material Request Have Been Proceed To Next Step"

                        };
                        return Return;
                    }
                    if (GetRole == "SCCP")
                    {
                        var DataMMWorkflowLogSix = new SMWorkflowLog()
                        {
                            RequestNumber = Entity.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.SMWorkflowStepSix(),
                            WorkflowRole = GetRole,
                            ModifiedBy = Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Entity.Reason,
                            Step = 6
                        };

                        var DataMMWorkflowLogSeven = new SMWorkflowLog()
                        {
                            RequestNumber = Entity.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.SMWorkflowStepSeven(),
                            WorkflowRole = GetRole,
                            ModifiedBy = EmailSourcing,
                            ModifiedDated = DateTime.Now,
                            Step = 7
                        };
                        GetHeaderSM.StatusWorkflow = "07";
                        GetHeaderSM.PICSourcing = EmailSourcing.Trim();
                        GetDetailSM.RequestNumber = Entity.RequestNumber;
                        GetDetailSM.PlantCode = Entity.PlantCode;
                        GetDetailSM.PurchasingGroup = Entity.PurchasingGroup;
                        // GetDetailSM.MMType = Entity.MaterialType;
                        GetDetailSM.IndustrySector = Entity.IndustrySector;
                        GetDetailSM.ServiceCat = Entity.ServiceCategory;
                        GetDetailSM.UOM = Entity.UOM;
                        GetDetailSM.GL = Entity.GL;
                        GetDetailSM.GLDesc = Entity.GLDesc;
                        GetDetailSM.Purpose = Entity.Purpose;
                        GetDetailSM.ServiceGroup = GetDetailSM.ServiceGroup;
                        GetDetailSM.ServiceDesc = Entity.ServiceDescription;
                        GetDetailSM.MaterialDescription = Entity.ServiceDescription;
                        GetDetailSM.ValuationClass = Entity.ValuationClass;
                        GetDetailSM.AdditionalText = Entity.AdditionalText;
                        GetHeaderSM.RequestDate = DateTime.Now;

                        SMContext.SMWorkflowLogs.Add(DataMMWorkflowLogSix);
                        SMContext.SMWorkflowLogs.Add(DataMMWorkflowLogSeven);
                        SMContext.Entry(GetDetailSM).State = EntityState.Modified;
                        SMContext.Entry(GetHeaderSM).State = EntityState.Modified;
                        SMContext.SaveChanges();

                        var GTDetailSM = new SMRequestDetail
                        {

                            RequestNumber = Entity.RequestNumber,
                            PlantCode = Entity.PlantCode,
                            PurchasingGroup = Entity.PurchasingGroup,
                            // GetDetailSM.MMType = Entity.MaterialType
                            IndustrySector = Entity.IndustrySector,
                            ServiceCat = Entity.ServiceCategory,
                            UOM = Entity.UOM,
                            GL = Entity.GL,
                            GLDesc = Entity.GLDesc,
                            Purpose = Entity.Purpose,
                            ServiceDesc = Entity.ServiceDescription,
                            ValuationClass = Entity.ValuationClass
                        };
                        var EmailServices = _EmailServices.SendMail(Email, EmailSourcing.Trim(), "New SAP MM/SM Request Need " + EmailSourcing.Trim(),
                  GTDetailSM, "", 7, GetHeaderSM.RequestNumber, Entity.Reason, null);

                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "Material Request Have Been Proceed To Next Step"

                        };
                        return Return;
                    }
                    if (GetRole == "Sourcing")
                    {
                        var DataMMWorkflowLogSevenb = new SMWorkflowLog()
                        {
                            RequestNumber = Entity.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.SMWorkflowStepSevenb(),
                            WorkflowRole = GetRole,
                            ModifiedBy = Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Entity.Reason,
                            Step = 7
                        };

                        string nextApprover = GetHeaderSM.Approver.Split(',')[2].Trim();

                        var DataMMWorkflowLogEight = new SMWorkflowLog()
                        {
                            RequestNumber = Entity.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.SMWorkflowStepEight(),
                            WorkflowRole = NewGetEmployeeLogon(nextApprover).WorkflowRole,
                            ModifiedBy = nextApprover,
                            ModifiedDated = DateTime.Now,
                            Step = 8
                        };

                        GetHeaderSM.StatusWorkflow = "08";
                        GetDetailSM.RequestNumber = Entity.RequestNumber;
                        GetDetailSM.PlantCode = Entity.PlantCode;
                        GetDetailSM.PurchasingGroup = Entity.PurchasingGroup;
                        // GetDetailSM.MMType = Entity.MaterialType;
                        GetDetailSM.IndustrySector = Entity.IndustrySector;
                        GetDetailSM.MaterialCategory = Entity.ServiceCategory;
                        GetDetailSM.UOM = Entity.UOM;
                        GetDetailSM.GL = Entity.GL;
                        GetDetailSM.GLDesc = Entity.GLDesc;
                        GetDetailSM.Purpose = Entity.Purpose;
                        GetDetailSM.ServiceGroup = GetDetailSM.ServiceGroup;
                        GetDetailSM.ServiceDesc = Entity.ServiceDescription;
                        GetDetailSM.MaterialDescription = Entity.ServiceDescription;
                        GetDetailSM.ValuationClass = Entity.ValuationClass;
                        GetDetailSM.AdditionalText = Entity.AdditionalText;
                        GetHeaderSM.RequestDate = DateTime.Now;
                        SMContext.SMWorkflowLogs.Add(DataMMWorkflowLogSevenb);
                        SMContext.SMWorkflowLogs.Add(DataMMWorkflowLogEight);
                        SMContext.Entry(GetDetailSM).State = EntityState.Modified;
                        SMContext.Entry(GetHeaderSM).State = EntityState.Modified;
                        SMContext.SaveChanges();

                        var GTDetailSM = new SMRequestDetail
                        {


                            RequestNumber = Entity.RequestNumber,
                            PlantCode = Entity.PlantCode,
                            PurchasingGroup = Entity.PurchasingGroup,
                            // GetDetailSM.MMType = Entity.MaterialType
                            IndustrySector = Entity.IndustrySector,
                            ServiceCat = Entity.ServiceCategory,
                            UOM = Entity.UOM,
                            GL = Entity.GL,
                            GLDesc = Entity.GLDesc,
                            Purpose = Entity.Purpose,
                            ServiceDesc = Entity.ServiceDescription,
                            ValuationClass = Entity.ValuationClass
                        };

                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                        var EmailServices = _EmailServices.SendMail(
                            GetEmployeeName(Email),
                            environment == "Development" ? EmailReceiverDev : nextApprover, 
                            "New SAP SM Request Need " + GetEmployeeName(nextApprover),
                            GTDetailSM, 
                            "", 
                            8, 
                            GetHeaderSM.RequestNumber, 
                            Entity.Reason, 
                            null
                            );

                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "Material Request Have Been Proceed To Next Step"

                        };
                        return Return;
                    }
                    if (GetRole == "Buyer SCCP")
                    {
                        //BLOCK
                        if (GetHeaderSM.StatusWorkflow == "10")
                        {

                            var CreateSMSAP = APIHelper.DeletionSAPConnectionSM(GetDetailSM, "X");
                            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                            if (CreateSMSAP.Code == 200)
                            {
                                var SAPReturns = new DataAPI()
                                {
                                    SERVICE_NUMBER = CreateSMSAP.DataAPI.SERVICE_NUMBER,
                                    MESSAGE_TYPE = CreateSMSAP.DataAPI.MESSAGE_TYPE,
                                    MESSAGE_ID = CreateSMSAP.DataAPI.MESSAGE_ID,
                                    MESSAGE_TEXT = CreateSMSAP.DataAPI.MESSAGE_TEXT

                                };
                                if (CreateSMSAP.DataAPI.MESSAGE_TYPE == "E")
                                {
                                    var DataSAPLog = new SMSAPLog()
                                    {
                                        TipeRequest = 2,
                                        Env = environment,
                                        UrlSAP = CreateSMSAP.SAPUrl,
                                        Messages = CreateSMSAP.DataAPI.MESSAGE_TEXT,
                                        isError = true,
                                        Payload = JsonConvert.SerializeObject(CreateSMSAP),
                                        RequestNumber = Entity.RequestNumber,
                                        LogDated = DateTime.Now

                                    };
                                    SMSAPLog.Add(DataSAPLog);
                                    SaveChanges();

                                    var EmailSr = _EmailServices.SendMail(
                                        GetEmployeeName(Email),
                                        environment == "Development" ? EmailReceiverDev : GetHeaderSM.RequestorEmail.Trim(),
                                        "Deletion Cannot Be Done on SAP Because Request Is Invalid",
                                        GetDetailSM, 
                                        "", 
                                        9, 
                                        GetHeaderSM.RequestNumber, 
                                        null, 
                                        null
                                        );
                                    var Returny = new GeneralContent()
                                    {
                                        Error = true,
                                        Code = 500,
                                        Message = "Deletion SM Cannot Be Done On SAP Because of Some Failure : " 
                                            + CreateSMSAP.DataAPI.MESSAGE_TEXT + " " 
                                            + CreateSMSAP.SAPUrl

                                    };
                                    return Returny;
                                    
                                }
                                else
                                {
                                    GetHeaderSM.SMNumber = CreateSMSAP.DataAPI.SERVICE_NUMBER;
                                    var DataSAPLog = new SMSAPLog()
                                    {
                                        TipeRequest = 2,
                                        Env = environment,
                                        UrlSAP = CreateSMSAP.SAPUrl,
                                        isError = false,
                                        Messages = CreateSMSAP.Reason,
                                        Payload = JsonConvert.SerializeObject(CreateSMSAP.DataPayload),
                                        RequestNumber = Entity.RequestNumber,
                                        LogDated = DateTime.Now

                                    };
                                    GetHeaderSM.StatusWorkflow = "11";
                                    var DataSMWorkflowLogNine = new SMWorkflowLog()
                                    {
                                        RequestNumber = Entity.RequestNumber,
                                        StatusWorkflow = _WorkflowStatus.SMWorkflowStepEleven(),
                                        ModifiedBy = Email,
                                        Actor = Email,
                                        ModifiedDated = DateTime.Now,
                                        Step = 11,
                                        Reason = Entity.Reason
                                    };


                                    var GetLog = SMSLALogDated.Where(es => es.RequestNumber == Entity.RequestNumber && es.RequestType == 10 && es.LastApprovalDated == null).FirstOrDefault();
                                    GetLog.LastApprovalDated = DateTime.Now;
                                    GetLog.StatusApproval = "11";
                                    GetLog.RequestType = 11;
                                    GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);

                                    Entry(GetLog).State = EntityState.Modified;

                                    Entry(GetHeaderSM).State = EntityState.Modified;
                                    SMSAPLog.Add(DataSAPLog);
                                    SMWorkflowLogs.Add(DataSMWorkflowLogNine);
                                    Entry(GetHeaderSM).State = EntityState.Modified;
                                    SaveChanges();


                                    var EmailS = _EmailServices.SendMail(
                                        GetEmployeeName(Email),
                                        environment == "Development" ? EmailReceiverDev : GetHeaderSM.RequestorEmail.Trim(), 
                                        "Approval Deletion Has Been Successfully Made on SAP",
                                        GetDetailSM, "", 
                                        11, 
                                        GetHeaderSM.RequestNumber, 
                                        null,
                                        GetHeaderSM.SMNumber
                                        );

                                    var Return = new GeneralContent()
                                    {
                                        Error = false,
                                        Message = "Approval Deletion Has Been Successfully Made on SAP"

                                    };
                                    return Return;
                                    



                                }

                            }
                            else
                            {

                                var DataSAPLog = new SMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    UrlSAP = CreateSMSAP.SAPUrl,
                                    isError = true,
                                    Messages = "Gagal Terhubung Ke Service SAP " + CreateSMSAP.Code + CreateSMSAP.Reason + CreateSMSAP.SAPUrl,
                                    Payload = JsonConvert.SerializeObject(CreateSMSAP.DataPayload),
                                    RequestNumber = Entity.RequestNumber,
                                    LogDated = DateTime.Now

                                };
                                SMSAPLog.Add(DataSAPLog);
                                SaveChanges();
                                var Returnxs = new GeneralContent()
                                {
                                    Error = true,
                                    Code = CreateSMSAP.Code,
                                    Message = "Gagal Terhubung Ke Service SAP " + CreateSMSAP.Code + CreateSMSAP.Reason + CreateSMSAP.SAPUrl

                                };
                                return Returnxs;

                            }

                        }

                        //UNBLOCK
                        if (GetHeaderSM.StatusWorkflow == "14")
                        {
                            var CreateSMSAP = APIHelper.DeletionSAPConnectionSM(GetDetailSM, " ");
                            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                            if (CreateSMSAP.Code == 200)
                            {
                                var SAPReturns = new DataAPI()
                                {
                                    SERVICE_NUMBER = CreateSMSAP.DataAPI.SERVICE_NUMBER,
                                    MESSAGE_TYPE = CreateSMSAP.DataAPI.MESSAGE_TYPE,
                                    MESSAGE_ID = CreateSMSAP.DataAPI.MESSAGE_ID,
                                    MESSAGE_TEXT = CreateSMSAP.DataAPI.MESSAGE_TEXT

                                };
                                if (CreateSMSAP.DataAPI.MESSAGE_TYPE == "E")
                                {

                                    var DataSAPLog = new SMSAPLog()
                                    {
                                        TipeRequest = 2,
                                        Env = environment,
                                        UrlSAP = CreateSMSAP.SAPUrl,
                                        Messages = CreateSMSAP.DataAPI.MESSAGE_TEXT,
                                        isError = true,
                                        Payload = JsonConvert.SerializeObject(CreateSMSAP.DataPayload),
                                        RequestNumber = Entity.RequestNumber,
                                        LogDated = DateTime.Now

                                    };
                                    SMSAPLog.Add(DataSAPLog);
                                    SaveChanges();

                                    
                                    var EmailServices = _EmailServices.SendMail(
                                        GetEmployeeName(Email),
                                        environment == "Development" ? EmailReceiverDev : GetHeaderSM.RequestorEmail.Trim(), 
                                        "UnDeletion Request is Error",
                                        GetDetailSM, "", 9, 
                                        GetHeaderSM.RequestNumber, 
                                        null, 
                                        null
                                        );
                                    var Returnx = new GeneralContent()
                                    {
                                        Error = true,
                                        Code = 500,
                                        Message = "UnDeletion SM Cannot Be Done On SAP Because Of Some Failure : " + CreateSMSAP.DataAPI.MESSAGE_TEXT + " " + CreateSMSAP.SAPUrl

                                    };
                                    return Returnx;
                                    
                                }
                                else
                                {
                                    GetHeaderSM.SMNumber = CreateSMSAP.DataAPI.SERVICE_NUMBER;
                                    var DataSAPLog = new SMSAPLog()
                                    {
                                        TipeRequest = 2,
                                        Env = environment,
                                        UrlSAP = CreateSMSAP.SAPUrl,
                                        isError = false,
                                        Messages = CreateSMSAP.Reason,
                                        Payload = JsonConvert.SerializeObject(CreateSMSAP.DataPayload),
                                        RequestNumber = Entity.RequestNumber,
                                        LogDated = DateTime.Now

                                    };
                                    GetHeaderSM.StatusWorkflow = "15";
                                    var DataSMWorkflowLogNine = new SMWorkflowLog()
                                    {
                                        RequestNumber = Entity.RequestNumber,
                                        StatusWorkflow = _WorkflowStatus.SMWorkflowStepFifTeen(),
                                        ModifiedBy = Email,
                                        Actor = Email,
                                        ModifiedDated = DateTime.Now,
                                        Step = 15
                                    };

                                    var GetLog = SMSLALogDated.Where(es => 
                                            es.RequestNumber == Entity.RequestNumber 
                                            && es.RequestType == 14 
                                            && es.LastApprovalDated == null)
                                        .FirstOrDefault();

                                    GetLog.LastApprovalDated = DateTime.Now;
                                    GetLog.StatusApproval = "15";
                                    GetLog.RequestType = 15;
                                    GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);

                                    Entry(GetLog).State = EntityState.Modified;

                                    Entry(GetHeaderSM).State = EntityState.Modified;
                                    SMSAPLog.Add(DataSAPLog);
                                    SMWorkflowLogs.Add(DataSMWorkflowLogNine);
                                    Entry(GetHeaderSM).State = EntityState.Modified;
                                    SaveChanges();

                                    var EmailServices = _EmailServices.SendMail(
                                            GetEmployeeName(Email), 
                                            environment == "Development" ? EmailReceiverDev : GetHeaderSM.RequestorEmail.Trim(), 
                                            "Approval For UnDeletion Has Been Successfully Made on SAP",
                                            GetDetailSM, 
                                            "", 
                                            15, 
                                            GetHeaderSM.RequestNumber, 
                                            null,
                                            GetHeaderSM.SMNumber
                                            );
                                    var Return = new GeneralContent()
                                    {
                                        Error = false,
                                        Message = "Approval UnDeletion Has Been Successfully Made on SAP"

                                    };
                                    return Return;
                                    



                                }

                            }
                            else
                            {

                                var DataSAPLog = new SMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    UrlSAP = CreateSMSAP.SAPUrl,
                                    isError = true,
                                    Messages = "Gagal Terhubung Ke Service SAP " + CreateSMSAP.Code + CreateSMSAP.Reason + CreateSMSAP.SAPUrl,
                                    Payload = JsonConvert.SerializeObject(CreateSMSAP.DataPayload),
                                    RequestNumber = Entity.RequestNumber,
                                    LogDated = DateTime.Now

                                };
                                SMSAPLog.Add(DataSAPLog);
                                SaveChanges();
                                var Returnxs = new GeneralContent()
                                {
                                    Error = true,
                                    Code = CreateSMSAP.Code,
                                    Message = "Gagal Terhubung Ke Service SAP " + CreateSMSAP.Code + CreateSMSAP.Reason + CreateSMSAP.SAPUrl

                                };
                                return Returnxs;

                            }
                        }

                        //MODIFY
                        if (GetHeaderSM.StatusWorkflow == "28")
                        {
                            var getsmnumber = SMRequestHeader
                                .Where(es => es.RequestNumber == Entity.RequestNumber)
                                .FirstOrDefault().SMNumber;
                            var SMRestDetail = SMRequestDetail
                                .Where(es => es.RequestNumber == Entity.RequestNumber)
                                .FirstOrDefault();

                            var ModifySMRequest = new SMRequestDetail()
                            {
                                RequestNumber = getsmnumber,//sap service no
                                ServiceCat = Entity.ServiceCategory,
                                ServiceGroup = Entity.ServiceGroups,
                                ServiceDesc = Entity.ServiceDescription,
                                AuthorizationGroup = SMRestDetail.AuthorizationGroup,
                                UOM = Entity.UOM,
                                ValuationClass = Entity.ValuationClass
                            };

                            //String payloadToSend;
                            var ModSMSAP = APIHelper.ModifySAPConnectionSM(ModifySMRequest);
                            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                            if (ModSMSAP.Code == 200)
                            {
                                var SAPReturns = new DataAPI()
                                {
                                    SERVICE_NUMBER = ModSMSAP.DataAPI.SERVICE_NUMBER,
                                    MESSAGE_TYPE = ModSMSAP.DataAPI.MESSAGE_TYPE,
                                    MESSAGE_ID = ModSMSAP.DataAPI.MESSAGE_ID,
                                    MESSAGE_TEXT = ModSMSAP.DataAPI.MESSAGE_TEXT,
                                };

                                if (ModSMSAP.DataAPI.MESSAGE_TYPE == "E")
                                {
                                    var DataSAPLog = new SMSAPLog()
                                    {
                                        TipeRequest = 3,
                                        Env = environment,
                                        PayloadReturn = JsonConvert.SerializeObject(ModSMSAP.DataAPI),
                                        UrlSAP = ModSMSAP.SAPUrl,
                                        Messages = ModSMSAP.DataAPI.MESSAGE_TEXT,
                                        isError = true,
                                        Payload = JsonConvert.SerializeObject(ModSMSAP.DataPayload),
                                        RequestNumber = Entity.RequestNumber,
                                        LogDated = DateTime.Now

                                    };
                                    SMSAPLog.Add(DataSAPLog);
                                    SaveChanges();

                                    var EmailServices = _EmailServices.SendMail(
                                            GetEmployeeName(Email),
                                            environment == "Development" ? EmailReceiverDev : GetHeaderSM.RequestorEmail.Trim(), 
                                            "Modify SAP SM Request is Error",
                                            GetDetailSM,
                                            "",
                                            999,
                                            GetHeaderSM.RequestNumber, 
                                            "Deleted", 
                                            null);
                                        
                                    var Returnx = new GeneralContent()
                                    {
                                        Error = true,
                                        Code = 500,
                                        Message = "Modify SAP SM Cannot Be Done On SAP Because Some Failure : " 
                                            + ModSMSAP.DataAPI.MESSAGE_TEXT + " " + ModSMSAP.SAPUrl

                                    };
                                    return Returnx;
                                    
                                }
                                else
                                {
                                    var DataSAPLog = new SMSAPLog()
                                    {
                                        TipeRequest = 3,
                                        Env = environment,
                                        UrlSAP = ModSMSAP.SAPUrl,
                                        PayloadReturn = JsonConvert.SerializeObject(ModSMSAP.DataAPI),
                                        isError = false,
                                        Messages = ModSMSAP.Reason,
                                        Payload = JsonConvert.SerializeObject(ModSMSAP.DataPayload),
                                        RequestNumber = Entity.RequestNumber,
                                        LogDated = DateTime.Now

                                    };

                                    GetHeaderSM.StatusWorkflow = "15";
                                    var DataSMWorkflowLogNine = new SMWorkflowLog()
                                    {
                                        RequestNumber = Entity.RequestNumber,
                                        StatusWorkflow = _WorkflowStatus.SMWorkflowStepTwenty(),
                                        ModifiedBy = Email,
                                        Actor = Email,
                                        ModifiedDated = DateTime.Now,
                                        Step = 20
                                    };

                                    var GetLog = SMSLALogDated
                                        .Where(es => 
                                            es.RequestNumber == Entity.RequestNumber 
                                            && es.RequestType == 28 
                                            && es.LastApprovalDated == null)
                                        .FirstOrDefault();

                                    GetLog.LastApprovalDated = DateTime.Now;
                                    GetLog.StatusApproval = "20";
                                    GetLog.RequestType = 20;
                                    GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);

                                    var GetDetail = SMRequestDetail
                                        .Where(es => 
                                            es.RequestNumber == Entity.RequestNumber)
                                        .FirstOrDefault();

                                    GetDetail.PlantCode = Entity.PlantCode;
                                    GetDetail.MaterialDescription = Entity.ServiceDescription + "/" + Entity.AdditionalText;
                                    GetDetail.UOM = Entity.UOM;
                                    GetDetail.ServiceGroup = Entity.ServiceGroups;
                                    GetDetail.PurchasingGroup = Entity.PurchasingGroup;
                                    GetDetail.ValuationClass = Entity.ValuationClass;
                                    GetDetail.MaterialCategory = Entity.ServiceCategory;
                                    GetDetail.ValuationClass = Entity.ValuationClass;
                                    GetDetail.IndustrySector = Entity.IndustrySector;
                                    GetDetail.GL = Entity.GL;
                                    GetDetail.GLDesc = Entity.GLDesc;

                                    var GetModifyLog = SMLogModify
                                        .Where(es => 
                                            es.RequestNumber == Entity.RequestNumber 
                                            && es.IsDeleted == false)
                                        .FirstOrDefault();
                                    
                                    GetModifyLog.IsDeleted = true;
                                    Entry(GetLog).State = EntityState.Modified;
                                    Entry(GetDetail).State = EntityState.Modified;
                                    Entry(GetModifyLog).State = EntityState.Modified;
                                    Entry(GetHeaderSM).State = EntityState.Modified;
                                    SMSAPLog.Add(DataSAPLog);
                                    SMWorkflowLogs.Add(DataSMWorkflowLogNine);
                                    Entry(GetHeaderSM).State = EntityState.Modified;
                                    SaveChanges();

                                    if (environment == "Development")
                                    {
                                        var Returnq = new GeneralContent()
                                        {
                                            Error = false,
                                            Message = "Modify Request Has Been Successfully Made on SAP"

                                        };
                                        return Returnq;
                                    }
                                    else
                                    {
                                        var EmailServices = _EmailServices
                                            .SendMail(
                                                Email, 
                                                GetHeaderSM.RequestorEmail.Trim(),
                                                "Modify Request Has Been Successfully Made on SAP",
                                                GetDetailSM, 
                                                "", 
                                                20, 
                                                GetHeaderSM.RequestNumber, 
                                                null,
                                                GetHeaderSM.SMNumber
                                            );
                                        var Return = new GeneralContent()
                                        {
                                            Error = false,
                                            Message = "Modify Request Has Been Successfully Made on SAP"

                                        };
                                        return Return;
                                    }

                                }

                            }
                            else
                            {

                                var DataSAPLog = new SMSAPLog()
                                {
                                    TipeRequest = 3,
                                    Env = environment,
                                    UrlSAP = ModSMSAP.SAPUrl,
                                    PayloadReturn = JsonConvert.SerializeObject(ModSMSAP.DataAPI),
                                    isError = true,
                                    Messages = "Gagal Terhubung Ke Service SAP " + ModSMSAP.Code + ModSMSAP.Reason + ModSMSAP.SAPUrl,
                                    Payload = JsonConvert.SerializeObject(ModSMSAP.DataPayload),
                                    RequestNumber = Entity.RequestNumber,
                                    LogDated = DateTime.Now

                                };
                                
                                SMSAPLog.Add(DataSAPLog);
                                SaveChanges();
                                var Returnxs = new GeneralContent()

                                {
                                    Error = true,
                                    Code = ModSMSAP.Code,
                                    Message = "Gagal Terhubung Ke Service SAP " + ModSMSAP.Code + ModSMSAP.Reason + ModSMSAP.SAPUrl

                                };
                                return Returnxs;

                            }
                        }

                        //Review after approved by 
                        else
                        {
                            #region delapan
                            var DataMMWorkflowLogNine = new SMWorkflowLog()
                            {
                                RequestNumber = Entity.RequestNumber,
                                StatusWorkflow = _WorkflowStatus.SMWorkflowStepNine(),
                                WorkflowRole = GetRole,
                                ModifiedBy = Email,
                                ModifiedDated = DateTime.Now,
                                Reason = Entity.Reason,
                                Step = 9
                            };
                            GetHeaderSM.StatusWorkflow = "09";
                            string ValUOM = _HelperPayload.SM_UOM;
                            string ValSMCat = _HelperPayload.SM_Category;
                            if (!string.IsNullOrWhiteSpace(Entity.UOM))
                            {
                                string[] UOM = Entity.UOM.Split('-');
                                ValUOM = (string.IsNullOrWhiteSpace(UOM[0])) ? _HelperPayload.SM_UOM : UOM[0];
                            }
                            else
                            {
                                ValUOM = _HelperPayload.SM_UOM;
                            }
                            GetDetailSM.RequestNumber = Entity.RequestNumber;
                            GetDetailSM.PlantCode = Entity.PlantCode;
                            GetDetailSM.PurchasingGroup = "";
                            //GetDetailSM.PurchasingGroup = Entity.PurchasingGroup;
                            // GetDetailSM.MMType = Entity.MaterialType;
                            GetDetailSM.IndustrySector = Entity.IndustrySector;
                            GetDetailSM.MaterialCategory = Entity.ServiceCategory;
                            GetDetailSM.UOM = _HelperPayload.SM_UOM;
                            GetDetailSM.GL = Entity.GL;
                            GetDetailSM.GLDesc = Entity.GLDesc;
                            GetDetailSM.Purpose = Entity.Purpose;
                            GetDetailSM.ServiceGroup = GetDetailSM.ServiceGroup;
                            GetDetailSM.ServiceCat = _HelperPayload.SM_Category;
                            GetDetailSM.ServiceDesc = Entity.ServiceDescription;
                            GetDetailSM.MaterialDescription = Entity.ServiceDescription;
                            GetDetailSM.ValuationClass = Entity.ValuationClass;
                            GetDetailSM.AuthorizationGroup = _HelperPayload.SM_Author;
                            GetDetailSM.AdditionalText = Entity.AdditionalText;
                            GetHeaderSM.ModifyDated = DateTime.Now;

                            String payloadToSend;
                            var CreateMMSAP = APIHelper.SAPConnectionSM(GetDetailSM, out payloadToSend);

                            SMSAPLog logSAP = new SMSAPLog();
                            logSAP.TipeRequest = 1;
                            logSAP.Env = ConfigurationManager.AppSettings["Environment"];
                            logSAP.UrlSAP = ConfigurationManager.AppSettings["SMSAPUrl"];
                            logSAP.Messages = CreateMMSAP.Code == 200 ? CreateMMSAP.DataAPI.MESSAGE_TEXT : string.Empty;
                            logSAP.isError = CreateMMSAP.Code == 200 ? false : true;
                            logSAP.Payload = payloadToSend;
                            logSAP.RequestNumber = Entity.RequestNumber;
                            logSAP.LogDated = DateTime.Now;

                            SMSAPLog.Add(logSAP);
                            SaveChanges();

                            if (CreateMMSAP.Code == 200)
                            {
                                var SAPReturns = new DataAPI()
                                {
                                    SERVICE_NUMBER = CreateMMSAP.DataAPI.SERVICE_NUMBER,
                                    MESSAGE_TYPE = CreateMMSAP.DataAPI.MESSAGE_TYPE,
                                    MESSAGE_ID = CreateMMSAP.DataAPI.MESSAGE_ID,
                                    MESSAGE_TEXT = CreateMMSAP.DataAPI.MESSAGE_TEXT,
                                    //SSASA
                                };
                                if (CreateMMSAP.DataAPI.MESSAGE_TYPE == "E")
                                {
                                    var EmailServicesX = _EmailServices.SendMail(Email, GetHeaderSM.RequestorEmail, "Email Notification : Service Master Can Not Be Created on SAP "
                                    + CreateMMSAP.DataAPI,
                        null, "Gagal Create SAP SM " + CreateMMSAP.DataAPI, 99, GetHeaderSM.RequestNumber, null, null);
                                    var Returns = new GeneralContent()
                                    {
                                        Error = true,
                                        Code = CreateMMSAP.Code,
                                        Message = "Failed Create SAP SM " + CreateMMSAP.DataAPI.MESSAGE_TEXT,
                                        //SAPReturn = SAPReturns

                                    };
                                    return Returns;
                                }
                                else
                                {
                                    GetHeaderSM.SMNumber = CreateMMSAP.DataAPI.SERVICE_NUMBER;
                                }
                            }
                            if (CreateMMSAP.Code > 200)
                            {
                                var Returnxs = new GeneralContent()
                                {
                                    Error = true,
                                    Code = CreateMMSAP.Code,
                                    Message = "Cannot Connect to Service SAP " + CreateMMSAP.Reason

                                };
                                return Returnxs;
                            }


                            SMContext.SMWorkflowLogs.Add(DataMMWorkflowLogNine);
                            SMContext.Entry(GetDetailSM).State = EntityState.Modified;
                            SMContext.Entry(GetHeaderSM).State = EntityState.Modified;
                            SMContext.SaveChanges();
                            var GTDetailSM = new SMRequestDetail
                            {

                                RequestNumber = Entity.RequestNumber,
                                PlantCode = Entity.PlantCode,
                                PurchasingGroup = Entity.PurchasingGroup,
                                // GetDetailSM.MMType = Entity.MaterialType
                                IndustrySector = Entity.IndustrySector,
                                MaterialCategory = Entity.ServiceCategory,
                                UOM = Entity.UOM,
                                GL = Entity.GL,
                                GLDesc = Entity.GLDesc,
                                Purpose = Entity.Purpose,
                                MaterialDescription = Entity.ServiceDescription,
                                ValuationClass = Entity.ValuationClass
                            };

                            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                            var EmailServices = _EmailServices.SendMail(
                                GetEmployeeName(Email),
                                environment == "Development" ? EmailReceiverDev : GetHeaderSM.RequestorEmail.Trim(), 
                                "New SAP SM Request No " + GetHeaderSM.SMNumber + "Is Completed",
                                GTDetailSM, 
                                "", 
                                9, 
                                GetHeaderSM.RequestNumber, 
                                null, 
                                null
                                );

                            var Returnx = new GeneralContent()
                            {
                                Error = false,
                                Code = 200,
                                Message = "SM request Berhasil Dibuat Di SAP dengan SAP SM Number " + GetHeaderSM.SMNumber

                            };
                            return Returnx;

                            #endregion
                        }

                    }
                    else
                    {
                        var Returnx = new GeneralContent()
                        {
                            Error = true,
                            Code = 301,
                            Message = "Not Authorize"

                        };
                        return Returnx;

                    }

                }

            }
            catch (Exception ex)
            {

                var Return = new GeneralContent()
                {
                    Error = true,
                    Code = 500,
                    Message = $"{ex}"

                };
                return Return;
            }
        }
        public string SMGetStatusWorkflow(string Status)
        {
            if (Status == "01")
            {
                return "Draft";
            }
            if (Status == "02")
            {
                return _WorkflowStatus.SMWorkflowStepTwo();
            }
            if (Status == "03")
            {
                return _WorkflowStatus.SMWorkflowStepThree();
            }
            if (Status == "04")
            {
                return _WorkflowStatus.SMWorkflowStepFour();
            }
            if (Status == "05")
            {
                return _WorkflowStatus.SMWorkflowStepFive();

            }
            if (Status == "06")
            {
                return _WorkflowStatus.SMWorkflowStepSix();
            }
            if (Status == "07")
            {
                return _WorkflowStatus.SMWorkflowStepSeven();
            }
            if (Status == "08")
            {
                return _WorkflowStatus.SMWorkflowStepEight();
            }
            if (Status == "09")
            {
                return _WorkflowStatus.SMWorkflowStepNine();
            }
            if (Status == "10")
            {
                return _WorkflowStatus.SMWorkflowStepTen();
            }
            if (Status == "11")
            {
                return _WorkflowStatus.SMWorkflowStepEleven();
            }
            if (Status == "14")
            {
                return _WorkflowStatus.SMWorkflowStepFourTeen();
            }
            if (Status == "15")
            {
                return _WorkflowStatus.SMWorkflowStepFifTeen();
            }
            if (Status == "16")
            {
                return _WorkflowStatus.SMWorkflowRejectSCCP();
            }
            if (Status == "17")
            {
                return _WorkflowStatus.SMWorkflowStepSevenReject();
            }
            if (Status == "18" || Status == "03030303")
            {
                return _WorkflowStatus.SMWorkflowRejectBuyer();
            }

            if (Status == "28")
            {
                return _WorkflowStatus.SMWorkflowStepTwentyEight();
            }
            else
            {
                return "Not Valid";
            }

        }

        public GeneralContent GetWorkflowLog(string RequestNumber)
        {
            try
            {
                var Data = SMWorkflowLogs.AsQueryable();
                var QueryData = Data.Select(es => new MMWorkflowLogDTO
                {
                    WorkflowLogID = es.WorkflowLogID,
                    RequestNumber = es.RequestNumber,
                    Reason = es.Reason,
                    StatusWorkflow = es.StatusWorkflow,
                    ModifiedDated = es.ModifiedDated,
                    ModifiedBy = es.ModifiedBy
                }).OrderBy(es => es.WorkflowLogID).Where(es => es.RequestNumber == RequestNumber).ToList();

                var GetList = QueryData.AsQueryable();
                var List = new List<ViewWorkflowLogDTO>();
                foreach (var x in GetList)
                {
                    var Item = new ViewWorkflowLogDTO();
                    Item.Actor = x.ModifiedBy;
                    Item.ModifiedDated = x.ModifiedDated.ToString("dd MMMM yyyy hh:mm:ss");
                    Item.StatusWorkflow = x.StatusWorkflow;
                    Item.WorkflowLogID = x.WorkflowLogID;
                    Item.RequestNumber = x.RequestNumber;
                    Item.Reason = x.Reason;
                    List.Add(Item);
                }
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListViewWorkflowLog = List

                };
                return Return;

            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public Data.Domain.ESM.GeneralContent GetRequestNumber()
        {
            try
            {
                int RowID = 0;
                var GetMaxId = SMRequestHeader
                .Select(r => r.RequestNumber.Substring(6, 6)) // Ambil substring
                .AsEnumerable() // Mengubah query ke dalam memori
                .Select(s => Convert.ToInt32(s)) // Konversi ke integer
                .Max();
                if (GetMaxId > 0)
                {
                    RowID = GetMaxId + 1;
                }
                else
                {
                    RowID = 1;
                }
                var GetDate = DateTime.Now.Date.ToString("yy");
                var DataMMRequestHeader = new SMRequestHeader()
                {
                    RequestNumber = GetDate + "0000" + RowID,
                };

                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    RequestNumber = DataMMRequestHeader.RequestNumber


                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException,


                };
                return Return;
            }
        }
        public GeneralContent GetSMDetailForEdit(string RequestNumber)
        {
            try
            {
                var GetMMHeader = SMRequestHeader.Select(es => new SMRequestHeaderDTO
                {
                    Approver = es.Approver,
                    RequestNumber = es.RequestNumber,
                    RequestorName = es.RequestorName,
                    RequestDate = es.RequestDate,
                    RequestorEmail = es.RequestorEmail,
                    SMNumber = es.SMNumber,
                    StatusWorkflow = es.StatusWorkflow

                }).Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                var GetEmployee = NewGetEmployeeLogon(GetMMHeader.RequestorEmail.Trim());

                var GetViewHeader = new SMRequestHeaderViewDTO()
                {
                    Approver = GetMMHeader.Approver,
                    RequestNumber = GetMMHeader.RequestNumber,
                    RequestorName = GetMMHeader.RequestorName,
                    RequestDate = GetMMHeader.RequestDate.ToString("dd MMMM yyyy"),
                    RequestorEmail = GetMMHeader.RequestorEmail,
                    SAPSMNumber = GetMMHeader.SMNumber,
                    WorkflowStatus = GetMMHeader.StatusWorkflow

                };

                var GetData = SMRequestDetail.Select(es => new SMRequestDetailDTO
                {
                    RequestNumber = es.RequestNumber,
                    ItemCategoryGroup = es.ItemCategoryGroup,
                    PlantCode = es.PlantCode,
                    IndustrySector = es.IndustrySector,
                    StoredLocation = es.StoredLocation,
                    ProdHierarchy = es.ProdHierarchy,

                    PurchasingGroup = es.PurchasingGroup,
                    SMType = es.SMType,
                    AuthorizationGroup = es.AuthorizationGroup,
                    ServiceCat = es.ServiceCat,
                    DistrChanel = es.DistrChanel,
                    UOM = es.UOM,
                    TaxData = es.TaxData,
                    Extend = es.Extend,
                    SerialNumber = es.SerialNumber,
                    Manufacturer = es.Manufacturer,
                    LoadingGroup = es.LoadingGrp,
                    TransGrp = es.TransGrp,
                    Batch = es.Batch,
                    Availabilitys = es.Availabilitys,
                    ServiceGroup = es.ServiceGroup,
                    ServiceGroupDesc = "",
                    SRPType = es.SRPType,
                    GL = es.GL,
                    GLDesc = es.GLDesc,
                    ExternalManufacturer = es.ExternalManufacturer,
                    SalesOrg = es.SalesOrg,
                    ProfitCentre = es.ProfitCentre,
                    WarehouseNumber = es.WarehouseNumber,
                    Purpose = es.Purpose,
                    ServiceDesc = es.ServiceDesc,
                    ValuationClass = es.ValuationClass,
                    AcctAssmtGrpMat = es.AcctAssmtGrpMat,
                    FileNames = es.FileNames,
                    FileUrl = es.FileUrl,
                    AdditionalText = es.AdditionalText,


                }).Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                var SrvGroupDesc = T023.Where(p => p.MATKL == GetData.ServiceGroup).FirstOrDefault();
                if (SrvGroupDesc != null)
                    GetData.ServiceGroupDesc = SrvGroupDesc.Description;

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    SMDetail = GetData,
                    DataSMHeaderView = GetViewHeader,
                    EmployeeDetail = GetEmployee.EmployeeDetail


                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent UpdateSMRequestSubmit(RequestSM Entity)
        {
            try
            {
                var GetDetailSM = SMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetHeaderSM = SMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();


                if (GetDetailSM.FileUrl == null || GetDetailSM.FileUrl == "" || GetDetailSM.FileNames == null || GetDetailSM.FileUrl == "")
                {
                    var Returnxs = new GeneralContent()
                    {
                        Error = true,
                        Message = "You Must Upload The File To Proceed To The Next Step"

                    };
                    return Returnxs;
                }

                var GetApprover = GetApproverSM(GetDetailSM.ServiceGroup, GetDetailSM.ValuationClass);

                if (GetApprover != null)
                {
                    GetHeaderSM.Approver = GetApprover.CEG + "," + " " + GetApprover.SourcingLead.Trim() + "," + " " + GetApprover.BuyerSCCP.Trim();
                }
                else
                {
                    var ReturnZ = new Data.Domain.ESM.GeneralContent()
                    {
                        Error = true,
                        Message = "Approvers For This Request Does Not Exist."
                    };
                    return ReturnZ;

                }

                var DataSMWorkflowLog = new SMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    ModifiedBy = Entity.RequestorEmail,
                    ModifiedDated = DateTime.Now,
                    StatusWorkflow = _WorkflowStatus.SMWorkflowStepOne(),
                    WorkflowRole = Entity.WorkflowRole,
                    Step = 1

                };

                var DataSMWorkflowLogTwo = new SMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    StatusWorkflow = _WorkflowStatus.SMWorkflowStepTwo(),
                    ModifiedBy = GetApprover.CEG,
                    ModifiedDated = DateTime.Now,
                    WorkflowRole = Entity.WorkflowRole,
                    Step = 2

                };
                GetDetailSM.RequestNumber = Entity.RequestNumber;
                GetDetailSM.PlantCode = Entity.PlantCode;
                GetDetailSM.PurchasingGroup = Entity.PurchasingGroup;
                GetDetailSM.SMType = Entity.SMType;
                GetDetailSM.IndustrySector = Entity.IndustrySector;

                GetDetailSM.ServiceCat = Entity.ServiceCategory;
                GetDetailSM.UOM = Entity.UOM;
                GetDetailSM.ServiceGroup = Entity.ServiceGroups;

                GetDetailSM.GL = Entity.GL;
                GetDetailSM.GLDesc = Entity.GLDesc;

                GetDetailSM.Purpose = Entity.Purpose;

                GetDetailSM.ServiceDesc = Entity.ServiceDescription;
                GetDetailSM.AdditionalText = Entity.AdditionalText;
                GetDetailSM.ValuationClass = Entity.ValuationClass;

                GetHeaderSM.RequestorEmail = Entity.RequestorEmail;
                GetHeaderSM.RequestorName = Entity.RequestorName;
                GetDetailSM.IndustrySector = Entity.IndustrySector;
                GetHeaderSM.StatusWorkflow = "02";

                Entry(GetDetailSM).State = EntityState.Modified;
                Entry(GetHeaderSM).State = EntityState.Modified;
                SMWorkflowLogs.Add(DataSMWorkflowLog);
                SMWorkflowLogs.Add(DataSMWorkflowLogTwo);

                SaveChanges();
                SMRequestDetail DetailReqEmail = new SMRequestDetail();
                DetailReqEmail = new SMRequestDetail
                {
                    RequestNumber = GetHeaderSM.RequestNumber,
                    PlantCode = Entity.PlantCode,
                    MaterialCategory = Entity.ServiceCategory,
                    PurchasingGroup = Entity.PurchasingGroup,
                    SMType = Entity.SMType,
                    UOM = Entity.UOM,

                    ServiceGroup = Entity.ServiceGroups,
                    GL = Entity.GL,
                    GLDesc = Entity.GLDesc,
                    IndustrySector = Entity.IndustrySector,
                    Purpose = Entity.Purpose,
                    ServiceDesc = Entity.ServiceDescription,
                    ValuationClass = Entity.ValuationClass,
                    FileNames = GetDetailSM.FileNames,
                    FileUrl = GetDetailSM.FileUrl,
                };

                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                var Email = _EmailServices.SendMail(
                    GetEmployeeName(Entity.RequestorEmail),
                    environment == "Development" ? EmailReceiverDev : GetApprover.CEG,
                    "New SAP SM Request Need Approval",
                    DetailReqEmail, "", 2, GetDetailSM.RequestNumber, 
                    null, 
                    null
                    );

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    EmailNotification = Email.EmailNotification

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent SearchSKA1(string Query)
        {
            try
            {

                var GetData = SKA1.Select(es => new ViewSKA1DTO
                {
                    Id = es.Id,
                    KTOPL = es.KTOPL,
                    SAKNR = es.SAKNR,
                    XBILK = es.XBILK,
                    SAKAN = es.SAKAN,
                    // ERDAT = es.ERDAT,
                    KTOKS = es.KTOKS

                }).AsQueryable().OrderBy(es => es.Id).Where(es => es.KTOPL == "TUCA" && es.SAKNR.Contains(Query)
                || es.KTOPL == "TUCA" && es.XBILK.Contains(Query)
                || es.KTOPL == "TUCA" && es.SAKAN.Contains(Query)
                || es.KTOPL == "TUCA" && es.KTOKS.Contains(Query)
                ).ToList();

                //var ListSKA1DTO = new List<ViewSKA1DTO>();

                //foreach (var x in GetData.AsQueryable())
                //{
                //    var Datas = new ViewSKA1DTO();
                //    Datas.Id = x.Id;
                //    Datas.KTOPL = x.KTOPL;
                //    Datas.SAKNR = x.SAKNR;
                //    Datas.XBILK = x.XBILK;
                //    Datas.SAKAN = x.SAKAN;
                //    //Datas.ERDAT = x.ERDAT.ToString("dd MMMM yyyy");
                //    Datas.KTOKS = x.KTOKS;
                //    ListSKA1DTO.Add(Datas);
                //}

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ViewListSKA1 = GetData
                };
                return Return;

            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;

            }
        }
        public Data.Domain.ESM.GeneralContent GetSKA1()
        {
            try
            {
                var GetQuery = SKA1.AsQueryable();
                var GetData = GetQuery.Select(es => new ViewSKA1DTO
                {
                    Id = es.Id,
                    KTOPL = es.KTOPL,
                    SAKNR = es.SAKNR,
                    XBILK = es.XBILK,
                    SAKAN = es.SAKAN,
                    //ERDAT = es.ERDAT,
                    KTOKS = es.KTOKS

                }).OrderBy(es => es.Id).Where(es => es.KTOPL == "TUCA").ToList();

                // var ListSKA1DTO = new List<ViewSKA1DTO>();

                //foreach(var x in GetData)
                //{
                //    var Datas = new ViewSKA1DTO();
                //    Datas.Id = x.Id;
                //    Datas.KTOPL = x.KTOPL;
                //    Datas.SAKNR = x.SAKNR;
                //    Datas.XBILK = x.XBILK;
                //    Datas.SAKAN = x.SAKAN;
                //    Datas.ERDAT = x.ERDAT.ToString("dd MMMM yyyy");
                //    Datas.KTOKS = x.KTOKS;
                //    ListSKA1DTO.Add(Datas);
                //}

                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ViewListSKA1 = GetData
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new Data.Domain.ESM.GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;

            }
        }
        public GeneralContent LoadT137()
        {
            try
            {
                var Get137 = IndustrySector.Select(es => new T137DTO
                {
                    Id = es.Id,
                    MBRSH = es.MBRSH
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListIndustrySector = Get137

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        private List<VCGLDTO> GetVCGLsReplacement()
        {
            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
            StringBuilder sqlQuery = new StringBuilder();

            if (environment == "Production")
            {
                sqlQuery.Append("SELECT CAST(1 AS BIGINT) AS ID, BKLAS,ISNULL(SAKNR,'') AS SAKNR  FROM [PIS_EDW].[EDW_STG_SAP_ECC_DAILY].[dbo].[ZLDB_M_PRVALIDGL] WHERE BKLAS like '%Z4%' OR BKLAS = 'Z517'");
            }
            else if (environment == "Development" || environment == "QA")
            {
                sqlQuery.Append("SELECT CAST(1 AS BIGINT) AS ID, BKLAS,ISNULL(SAKNR,'') AS SAKNR FROM [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[ZLDB_M_PRVALIDGL] WHERE BKLAS like '%Z4%' OR BKLAS = 'Z517'");
            }
            else
            {
                sqlQuery.Append("SELECT CAST(1 AS BIGINT) AS ID ,BKLAS,ISNULL(SAKNR,'') AS SAKNR FROM [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[ZLDB_M_PRVALIDGL] WHERE BKLAS like '%Z4%' OR BKLAS = 'Z517'");
            }

            return this.Database.SqlQuery<VCGLDTO>(sqlQuery.ToString()).ToList();
        }

        public GeneralContent GetSKAT(string valuationClass)
        {
            List< SKATDTO > DataRes = new List< SKATDTO >();
            try
            {
                var GetVal = VCGL.Where(x => x.BKLAS.Equals(valuationClass)).Select(es => new VCGLDTO
                {
                    Id = es.Id,
                    BKLAS = es.BKLAS,
                    SAKNR = es.SAKNR
                }
                 ).Where(es => es.BKLAS.Contains("Z4") || es.BKLAS.Equals("Z517")).ToList();

                var GetData = SKAT.Select(es => new SKATDTO
                {
                    Id = es.Id,
                    SAKNR = es.SAKNR,
                    MCOD1 = es.MCOD1,
                    KTOPL = es.KTOPL
                }
                ).Where(es => es.KTOPL== "TUCA").ToList();

                foreach (var item in GetData)
                {
                    foreach (var item1 in GetVal)
                    {
                        if (item.SAKNR == item1.SAKNR)
                        {
                            DataRes.Add(new SKATDTO
                            {
                                Id = item.Id,
                                SAKNR = item.SAKNR,
                                MCOD1 = item.MCOD1,
                                KTOPL = item.KTOPL
                            });
                        }

                    }


                }
                DataRes = DataRes.GroupBy(p => p.SAKNR)
                                           .Select(g => g.First())
                                           .ToList();

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListSKAT = DataRes

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent GetVCGL()
        {
            List<VCGLDTO> DataRes = new List<VCGLDTO>();
            try
            {
                var GetData = VCGL.Select(es => new VCGLDTO
                {
                    Id = es.Id,
                    BKLAS = es.BKLAS,
                    SAKNR = es.SAKNR
                }
                ).Where(es => es.BKLAS.Contains("Z4") || es.BKLAS.Equals("Z517")).ToList();

                var GetDataList = T025T.Select(es => new VCGLDTO
                {
                    Id = es.Id,
                    BKLAS = es.BKLAS,
                    BKBEZ = es.BKBEZ
                }
                ).Where(es => es.BKLAS.Contains("Z4") || es.BKLAS.Equals("Z517")).ToList();

                foreach (var item in GetData)
                {
                    foreach (var item1 in GetDataList)
                    {
                        if (item.BKLAS == item1.BKLAS)
                        {
                            DataRes.Add(new VCGLDTO
                            {
                                Id = item1.Id,
                                BKLAS = item1.BKLAS,
                                //SAKNR = item.SAKNR,
                                BKBEZ = item1.BKBEZ
                            });
                        }

                    }


                }
                DataRes = DataRes.GroupBy(p => p.BKLAS)
                                           .Select(g => g.First())
                                           .ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    VCGLView = DataRes

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent GetVCT025T()
        {
            try
            {
                var GetData = T025T.Select(es => new T025TDTO
                {
                    Id = es.Id,
                    BKLAS = es.BKLAS,
                    BKBEZ = es.BKBEZ
                }
                ).Where(es=>es.BKLAS.Contains("Z4") || es.BKLAS.Equals("Z517")).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT025T = GetData

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent NewGetEmployeeLogon(string Email)
        {
            try
            {
                var Data = EmployeeMaster.Select(es => new NewEmployeeMasterDTO
                {
                    Email = es.Email,
                    Employee_ID = es.Employee_ID.ToString(),
                    Employee_Name = es.Employee_Name,
                    Department_Id = es.Department_Id,
                    Department_Name = es.Department_Name,
                    Business_Area = es.Business_Area,
                    Business_Area_Desc = es.Business_Area_Desc,
                    SAP_USER_ID = es.SAP_USER_ID,
                    Position_Name = es.Position_Name,
                    WorkflowRole = es.WorkflowRole

                }).Where(es => es.Email.Trim() == Email.Trim()).FirstOrDefault();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    EmployeeDetail = Data

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent Upload(UploadModel Entity)
        {
            try
            {
                var GetData = SMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();

                if (Entity.Files.ContentLength > 0 || Entity.Files == null)
                {
                    var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                    //GetData.FileUrl = x+"/Upload/MM/"+filename;
                    string filename = Path.GetFileName(Entity.Files.FileName);
                    // string filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Upload/MMSecond/"+Entity.RequestNumber), filename);
                    string filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Upload/MM"), filename);

                    //if (!Directory.Exists(filePath))
                    //{
                    //    Directory.CreateDirectory(filePath);
                    //}

                    Entity.Files.SaveAs(filePath);
                    GetData.FileNames = filename;
                    GetData.FileUrl = x + "/Upload/MM/" + filename;
                    Entry(GetData).State = EntityState.Modified;
                    SaveChanges();
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        Files = new FileContent()
                        {
                            FileName = filename,
                            Urls = filePath
                        }

                    };
                    return Return;
                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Message = "File Harus DiUpload"


                    };
                    return Return;
                }
            }

            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent Disposisi(string Disposisi, string Email, string RequestNumber, string Reason)
        {
            try
            {
                var CheckRole = NewGetEmployeeLogon(Email.Trim()).EmployeeDetail.WorkflowRole;
                if (CheckRole == "CEG")
                {
                    var InsertWFLog = new SMWorkflowLog()
                    {
                        Actor = Email,
                        Step = 2,
                        StatusWorkflow = "PIC For CEG Review Has Been Changed",
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber,
                        Reason = Reason
                    };
                    var InsertWFLog2 = new SMWorkflowLog()
                    {
                        Actor = Disposisi.Trim(),
                        Step = 2,
                        StatusWorkflow = _WorkflowStatus.SMWorkflowStepTwo(),
                        ModifiedBy = Disposisi,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber,

                    };
                    var GetHeader = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetHeaderDetail = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    GetHeader.StatusWorkflow = "02";

                    var ApproverSCCP = GetHeader.Approver.Split(',')[1].ToString();
                    var ApproverBuyerSCCP = GetHeader.Approver.Split(',')[2].ToString();

                    var NewApprover = Disposisi.Trim() + "," + " " + ApproverSCCP.Trim() + "," + " " + ApproverBuyerSCCP.Trim();
                    GetHeader.Approver = NewApprover;
                    SMWorkflowLogs.Add(InsertWFLog);
                    SMWorkflowLogs.Add(InsertWFLog2);

                    Entry(GetHeader).State = EntityState.Modified;
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                    var SendEmail = _EmailServices.SendMail(
                        GetEmployeeName(GetHeader.RequestorEmail),
                        environment == "Development" ? EmailReceiverDev : Disposisi.Trim(),
                        "New SM Request Need Mr./Mrs." + GetEmployeeName(Disposisi.Trim()) + "'s Approval",
                        GetHeaderDetail, 
                        "", 
                        2, 
                        RequestNumber, 
                        null, 
                        null
                        );

                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;
                    
                }
                if (CheckRole == "SCCP")
                {
                    var CheckIsDispo = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().IsDisposisiSCCP;
                    if (CheckIsDispo == true)
                    {
                        var Returnx = new GeneralContent()
                        {
                            Error = true,
                            Message = "Re-Assign to Sourcing Lead can only be done once."

                        };
                        return Returnx;
                    }
                    var GetHeader = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetHeaderDetail = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    GetHeader.IsDisposisiSCCP = true;
                    GetHeader.StatusWorkflow = "05";

                    var ApproverCEG = GetHeader.Approver.Split(',')[0].ToString();
                    var ApproverBuyerSCCP = GetHeader.Approver.Split(',')[2].ToString();

                    var NewApprover = ApproverCEG + "," + " " + Disposisi.Trim() + "," + " " + ApproverBuyerSCCP.Trim();
                    GetHeader.Approver = NewApprover;
                    GetHeader.IsDisposisiSCCP = true;

                    SMContext.Entry(GetHeader).State = EntityState.Modified;
                    SMContext.SaveChanges();
                    var GTDetailSM = new SMRequestDetail
                    {

                        RequestNumber = GetHeaderDetail.RequestNumber,
                        PlantCode = GetHeaderDetail.PlantCode,
                        PurchasingGroup = GetHeaderDetail.PurchasingGroup,
                        // GetDetailSM.MMType = Entity.MaterialType
                        IndustrySector = GetHeaderDetail.IndustrySector,
                        ServiceCat = GetHeaderDetail.ServiceCat,
                        UOM = GetHeaderDetail.UOM,
                        GL = GetHeaderDetail.GL,
                        GLDesc = GetHeaderDetail.GLDesc,
                        Purpose = GetHeaderDetail.Purpose,
                        ServiceDesc = GetHeaderDetail.ServiceDesc,
                        ValuationClass = GetHeaderDetail.ValuationClass
                    };

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                    var SendEmail = _EmailServices.SendMail(
                        GetEmployeeName(Email),
                        environment == "Development" ? EmailReceiverDev : Disposisi.Trim(),
                        "New SAP SM Request Need " + Disposisi.Trim() + "Approval",
                        GTDetailSM, 
                        "", 
                        2, 
                        RequestNumber, 
                        null, 
                        null
                        );

                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;
                }
                if (CheckRole == "Sourcing")
                {
                    var CheckIsDispo = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().IsDisposisiSourcing;
                    if (CheckIsDispo == true)
                    {
                        var Returnx = new GeneralContent()
                        {
                            Error = true,
                            Message = "Re-Assign can only be done once"

                        };
                        return Returnx;
                    }
                    var InsertWFLog = new SMWorkflowLog()
                    {
                        Actor = Email,
                        Step = 7,
                        StatusWorkflow = _WorkflowStatus.SMWorkflowStepSevenHalf(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber,
                        Reason = Reason
                    };
                    var InsertWFLog2 = new SMWorkflowLog()
                    {
                        Actor = Email,
                        Step = 7,
                        StatusWorkflow = _WorkflowStatus.SMWorkflowStepSeven(),
                        ModifiedBy = Disposisi,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber
                    };


                    var GetHeader = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    GetHeader.StatusWorkflow = "07";
                    var GetHeaderDetail = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();


                    GetHeader.PICSourcing = Disposisi;
                    GetHeader.IsDisposisiSourcing = true;
                    SMWorkflowLogs.Add(InsertWFLog);
                    SMWorkflowLogs.Add(InsertWFLog2);

                    SMContext.Entry(GetHeader).State = EntityState.Modified;
                    SMContext.SaveChanges();

                    var GTDetailSM = new SMRequestDetail
                    {

                        RequestNumber = GetHeaderDetail.RequestNumber,
                        PlantCode = GetHeaderDetail.PlantCode,
                        PurchasingGroup = GetHeaderDetail.PurchasingGroup,
                        //GetDetailSM.MMType = Entity.MaterialType
                        IndustrySector = GetHeaderDetail.IndustrySector,
                        ServiceCat = GetHeaderDetail.ServiceCat,
                        UOM = GetHeaderDetail.UOM,
                        GL = GetHeaderDetail.GL,
                        GLDesc = GetHeaderDetail.GLDesc,
                        Purpose = GetHeaderDetail.Purpose,
                        ServiceDesc = GetHeaderDetail.ServiceDesc,
                        ValuationClass = GetHeaderDetail.ValuationClass
                    };

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                    var SendEmail = _EmailServices.SendMail(
                        GetHeader.RequestorName,
                        environment == "Development" ? EmailReceiverDev : Disposisi.Trim(),
                        "New SAP SM Request Need " + GetEmployeeName(Disposisi.Trim()) + " Approval",
                        GTDetailSM, 
                        "", 
                        7, 
                        RequestNumber, 
                        null, 
                        null
                        );

                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;
                }
                if (CheckRole == "Buyer SCCP")
                {
                    var CheckIsDispo = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().IsDisposisiBuyerSCCP;
                    if (CheckIsDispo == true)
                    {
                        var Returnx = new GeneralContent()
                        {
                            Error = true,
                            Message = "Re-Assign can only be done once"

                        };
                        return Returnx;
                    }
                    var InsertWFLog = new SMWorkflowLog()
                    {
                        Actor = Email,
                        Step = 8,
                        StatusWorkflow = _WorkflowStatus.SMWorkflowStepEightHalf(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber,
                        Reason = Reason

                    };
                    var InsertWFLog2 = new SMWorkflowLog()
                    {
                        Actor = Email,
                        Step = 8,
                        StatusWorkflow = _WorkflowStatus.SMWorkflowStepEight(),
                        ModifiedBy = Disposisi,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber
                    };

                    SMWorkflowLogs.Add(InsertWFLog);
                    SMWorkflowLogs.Add(InsertWFLog2);

                    var GetHeader = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    var ApproverCEG = GetHeader.Approver.Split(',')[0].ToString();
                    var ApproverSCCP = GetHeader.Approver.Split(',')[1].ToString();

                    var NewApprover = ApproverCEG + "," + ApproverSCCP.Trim() + "," + Disposisi.Trim();
                    var GetHeaderDetail = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    GetHeader.Approver = NewApprover;
                    GetHeader.IsDisposisiBuyerSCCP = true;
                    GetHeader.StatusWorkflow = "08";
                    SMContext.Entry(GetHeader).State = EntityState.Modified;
                    SMContext.SaveChanges();
                    var GTDetailSM = new SMRequestDetail
                    {

                        RequestNumber = GetHeaderDetail.RequestNumber,
                        PlantCode = GetHeaderDetail.PlantCode,
                        PurchasingGroup = GetHeaderDetail.PurchasingGroup,
                        // GetDetailSM.MMType = Entity.MaterialType
                        IndustrySector = GetHeaderDetail.IndustrySector,
                        ServiceCat = GetHeaderDetail.ServiceCat,
                        UOM = GetHeaderDetail.UOM,
                        GL = GetHeaderDetail.GL,
                        GLDesc = GetHeaderDetail.GLDesc,
                        Purpose = GetHeaderDetail.Purpose,
                        ServiceDesc = GetHeaderDetail.ServiceDesc,
                        ValuationClass = GetHeaderDetail.ValuationClass
                    };
                    var SendEmail = _EmailServices.SendMail(Email, Disposisi.Trim(),
             "New SAP SM Request Need " + Disposisi.Trim() + "Approval",
             GTDetailSM, "", 88, RequestNumber, null, null);
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;
                }

                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Message = "Not Authorize"

                    };
                    return Return;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent CheckAvailabilitySAP(string Data)
        {
            try
            {
                var data = MAKT.AsQueryable().Where(es => es.MAKTX == Data).Count();
                if (data > 0)
                {
                    var Returnx = new GeneralContent()
                    {
                        Error = true,
                        CheckSAP = "Exist",
                        Message = "Request SM dengan Material Description = " + Data + " Sudah Ada"

                    };
                    return Returnx;
                }
                else
                {
                    var Returnxx = new GeneralContent()
                    {
                        Error = false,
                        CheckSAP = "Null",
                        Message = "OK"

                    };
                    return Returnxx;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent ViewWorkflowLogSM(string RequestNumber)
        {
            try
            {
                var ViewWorkflow = SMWorkflowLogs.Select(es => new SMWorkflowLogDTO
                {
                    WorkflowLogID = es.WorkflowLogID,
                    StatusWorkflow = es.StatusWorkflow,
                    RequestNumber = es.RequestNumber,
                    Reason = es.Reason,
                    ModifiedBy = es.ModifiedBy,
                    ModifiedDated = es.ModifiedDated,
                    Actor = es.Actor


                }).Where(es => es.RequestNumber == RequestNumber).ToList();
                var ListViewWFDTO = new List<ViewWorkflowLogDTO>();
                foreach (var x in ViewWorkflow)
                {
                    var Data = new ViewWorkflowLogDTO();
                    Data.WorkflowLogID = x.WorkflowLogID;
                    Data.StatusWorkflow = x.StatusWorkflow;
                    Data.RequestNumber = x.RequestNumber;
                    Data.Reason = x.Reason;
                    Data.ModifiedDated = x.ModifiedDated.ToString("dd MMMM yyyy hh:mm:ss");
                    Data.ModifiedBy = x.ModifiedBy;
                    Data.Actor = x.Actor;
                    ListViewWFDTO.Add(Data);
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListViewWorkflowLog = ListViewWFDTO


                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent Reject(string RequestNumber, string Email, string Reason)
        {
            try
            {
                var CekRole = NewGetEmployeeLogon(Email.Trim()).EmployeeDetail.WorkflowRole;
                if (CekRole == "CEG" || CekRole == "BPO")
                {
                    var DataMMWorkflowLogThree = new SMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        StatusWorkflow = _WorkflowStatus.SMWorkflowStepThree(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Reason,
                        Step = 3
                    };
                    var DataMMWorkflowLogHalf = new SMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        StatusWorkflow = _WorkflowStatus.SMWorkflowStepThreeHalf(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Reason,
                        Step = 0
                    };

                    SMWorkflowLogs.Add(DataMMWorkflowLogThree);
                    SMWorkflowLogs.Add(DataMMWorkflowLogHalf);

                    var GetStatusDetail = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetStatusDetailHeader = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    GetStatusDetail.StatusWorkflow = "03";
                    GetStatusDetail.ModifiedBy = Email;
                    GetStatusDetail.ModifyDated = DateTime.Now;
                    Entry(GetStatusDetail).State = EntityState.Modified;
                    SaveChanges();
                    var GTDetailSM = new SMRequestDetail
                    {

                        RequestNumber = GetStatusDetail.RequestNumber,
                        PlantCode = GetStatusDetailHeader.PlantCode,
                        PurchasingGroup = GetStatusDetailHeader.PurchasingGroup,
                        // GetDetailSM.MMType = Entity.MaterialType
                        IndustrySector = GetStatusDetailHeader.IndustrySector,
                        ServiceCat = GetStatusDetailHeader.ServiceCat,
                        UOM = GetStatusDetailHeader.UOM,
                        GL = GetStatusDetailHeader.GL,
                        GLDesc = GetStatusDetailHeader.GLDesc,
                        Purpose = GetStatusDetailHeader.Purpose,
                        ServiceDesc = GetStatusDetailHeader.ServiceDesc,
                        ValuationClass = GetStatusDetailHeader.ValuationClass
                    };
                    var EmailServices = _EmailServices.SendMail(Email, GetStatusDetail.RequestorEmail, "SAP SM Rejection Notification",
            GTDetailSM, null, 3, GetStatusDetail.RequestNumber, Reason, null);
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;

                }
                else 
                if(CekRole == "SCCP")
                {
                    var DataLogFlow = new SMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        StatusWorkflow = _WorkflowStatus.SMWorkflowRejectSCCP(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Reason,
                        Step = 16
                    };

                    SMWorkflowLogs.Add(DataLogFlow);

                    var GetStatusDetail = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetStatusDetailHeader = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    GetStatusDetail.StatusWorkflow = "16";
                    GetStatusDetail.ModifiedBy = Email;
                    GetStatusDetail.ModifyDated = DateTime.Now;
                    Entry(GetStatusDetail).State = EntityState.Modified;
                    SaveChanges();
                    var GTDetailSM = new SMRequestDetail
                    {

                        RequestNumber = GetStatusDetail.RequestNumber,
                        PlantCode = GetStatusDetailHeader.PlantCode,
                        PurchasingGroup = GetStatusDetailHeader.PurchasingGroup,
                        IndustrySector = GetStatusDetailHeader.IndustrySector,
                        ServiceCat = GetStatusDetailHeader.ServiceCat,
                        UOM = GetStatusDetailHeader.UOM,
                        GL = GetStatusDetailHeader.GL,
                        GLDesc = GetStatusDetailHeader.GLDesc,
                        Purpose = GetStatusDetailHeader.Purpose,
                        ServiceDesc = GetStatusDetailHeader.ServiceDesc,
                        ValuationClass = GetStatusDetailHeader.ValuationClass
                    };
                    var EmailServices = _EmailServices.SendMail(Email, GetStatusDetail.RequestorEmail, "SAP SM Rejection Notification",
                           GTDetailSM, null, 16, GetStatusDetail.RequestNumber, Reason, null);
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;
                }
                else 
                if (CekRole == "Sourcing")
                {
                    var DataLogFlow = new SMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        StatusWorkflow = _WorkflowStatus.SMWorkflowStepSevenReject(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Reason,
                        Step = 17
                    };

                    SMWorkflowLogs.Add(DataLogFlow);

                    var GetStatusDetail = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetStatusDetailHeader = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    GetStatusDetail.StatusWorkflow = "17";
                    GetStatusDetail.ModifiedBy = Email;
                    GetStatusDetail.ModifyDated = DateTime.Now;
                    Entry(GetStatusDetail).State = EntityState.Modified;
                    SaveChanges();
                    var GTDetailSM = new SMRequestDetail
                    {

                        RequestNumber = GetStatusDetail.RequestNumber,
                        PlantCode = GetStatusDetailHeader.PlantCode,
                        PurchasingGroup = GetStatusDetailHeader.PurchasingGroup,
                        IndustrySector = GetStatusDetailHeader.IndustrySector,
                        ServiceCat = GetStatusDetailHeader.ServiceCat,
                        UOM = GetStatusDetailHeader.UOM,
                        GL = GetStatusDetailHeader.GL,
                        GLDesc = GetStatusDetailHeader.GLDesc,
                        Purpose = GetStatusDetailHeader.Purpose,
                        ServiceDesc = GetStatusDetailHeader.ServiceDesc,
                        ValuationClass = GetStatusDetailHeader.ValuationClass
                    };
                    var EmailServices = _EmailServices.SendMail(Email, GetStatusDetail.RequestorEmail, "SAP SM Rejection Notification",
                           GTDetailSM, null, 17, GetStatusDetail.RequestNumber, Reason, null);
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;
                }
                else 
                if (CekRole == "Buyer SCCP")
                {
                    var getLastStatus = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().StatusWorkflow;

                    if (getLastStatus == null)
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Code = 404,
                            Message = "Workflow Status of This Request Could Not be Found."

                        };
                        return Return;
                    }
                    //deletion
                    if (getLastStatus == "10")
                    {
                        var DataSMWorkflowLogThree = new SMWorkflowLog()
                        {
                            RequestNumber = RequestNumber,
                            StatusWorkflow = _WorkflowStatus.SMWorkflowStepElevenb(),
                            ModifiedBy = Email,
                            Actor = Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Reason,
                            Step = 11
                        };

                        SMWorkflowLogs.Add(DataSMWorkflowLogThree);

                        var GetStatusDetail = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                        var GetStatusDetailHeader = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                        GetStatusDetail.StatusWorkflow = "15";
                        GetStatusDetail.ModifiedBy = Email;
                        GetStatusDetail.ModifyDated = DateTime.Now;

                        var GetLog = SMSLALogDated.Where(
                                es => es.RequestNumber == RequestNumber 
                                && es.RequestType == 10 
                                && es.LastApprovalDated == null)
                            .FirstOrDefault();

                        GetLog.LastApprovalDated = DateTime.Now;
                        GetLog.StatusApproval = "12";
                        GetLog.RequestType = 12;
                        GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);

                        Entry(GetLog).State = EntityState.Modified;

                        Entry(GetStatusDetail).State = EntityState.Modified;
                        SaveChanges();

                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                        var EmailServices = _EmailServices.SendMail(
                            Email,
                            environment == "Development" ? EmailReceiverDev : GetStatusDetail.RequestorEmail, 
                            "SAP SM Rejection Notification",
                            GetStatusDetailHeader, 
                            null, 
                            3, 
                            GetStatusDetail.RequestNumber, 
                            Reason, 
                            null);
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;
                        
                    }
                    //undeletion
                    if (getLastStatus == "14")
                    {
                        var DataSMWorkflowLogThree = new SMWorkflowLog()
                        {
                            RequestNumber = RequestNumber,
                            StatusWorkflow = _WorkflowStatus.SMWorkflowStepFiveTeenb(),
                            ModifiedBy = Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Reason,
                            Actor = Email,
                            Step = 15
                        };

                        SMWorkflowLogs.Add(DataSMWorkflowLogThree);

                        var GetStatusDetail = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                        var GetStatusDetailHeader = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                        GetStatusDetail.StatusWorkflow = "11";
                        GetStatusDetail.ModifiedBy = Email;
                        GetStatusDetail.ModifyDated = DateTime.Now;

                        var GetLog = SMSLALogDated.Where(es => 
                                es.RequestNumber == RequestNumber 
                                && es.RequestType == 14 
                                && es.LastApprovalDated == null)
                            .FirstOrDefault();

                        GetLog.LastApprovalDated = DateTime.Now;
                        GetLog.StatusApproval = "14";
                        GetLog.RequestType = 14;
                        GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);

                        Entry(GetLog).State = EntityState.Modified;

                        Entry(GetStatusDetail).State = EntityState.Modified;

                        SaveChanges();

                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                        var EmailServices = _EmailServices.SendMail(
                            Email,
                            environment == "Development" ? EmailReceiverDev : GetStatusDetail.RequestorEmail, 
                            "Undeletion SAP SM Rejection Notification",
                            GetStatusDetailHeader, 
                            null, 
                            3, 
                            GetStatusDetail.RequestNumber, 
                            Reason, 
                            null
                            );

                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;
                    }
                    //modify
                    if (getLastStatus == "28")
                    {
                        var DataSMWorkflowLogThree = new SMWorkflowLog()
                        {
                            RequestNumber = RequestNumber,
                            StatusWorkflow = _WorkflowStatus.SMWorkflowStepNineTeen(),
                            ModifiedBy = Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Reason,
                            Actor = Email,
                            Step = 29
                        };

                        var getModifyLog = SMLogModify.Where(es => es.RequestNumber == RequestNumber && es.IsDeleted == false).FirstOrDefault();
                        getModifyLog.IsDeleted = true;
                        SMWorkflowLogs.Add(DataSMWorkflowLogThree);

                        var GetStatusDetail = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                        var GetStatusDetailHeader = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                        GetStatusDetail.StatusWorkflow = "15"; //active
                        GetStatusDetail.ModifiedBy = Email;
                        GetStatusDetail.ModifyDated = DateTime.Now;


                        var GetLog = SMSLALogDated.Where(es => 
                                es.RequestNumber == RequestNumber 
                                && es.RequestType == 28 
                                && es.LastApprovalDated == null)
                            .FirstOrDefault();
                        GetLog.LastApprovalDated = DateTime.Now;
                        GetLog.StatusApproval = "29";
                        GetLog.RequestType = 29;
                        GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);

                        Entry(GetLog).State = EntityState.Modified;

                        Entry(GetStatusDetail).State = EntityState.Modified;
                        Entry(getModifyLog).State = EntityState.Modified;

                        SaveChanges();

                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                        var EmailServices = _EmailServices.SendMail(
                            Email,
                            environment == "Development" ? EmailReceiverDev : GetStatusDetail.RequestorEmail, 
                            "Modify SAP SM Rejection Notification",
                            GetStatusDetailHeader, 
                            null, 
                            29, 
                            GetStatusDetail.RequestNumber, 
                            Reason, 
                            null);
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;

                    }

                    //create new
                    else
                    {
                        if(getLastStatus != "08")
                        {
                            var ReturnS = new GeneralContent()
                            {
                                Error = true,
                                Message = "This request currently is not in status of pending for approval"

                            };
                            return ReturnS;
                        }
                        var DataSMWorkflowLogThree = new SMWorkflowLog()
                        {
                            RequestNumber = RequestNumber,
                            StatusWorkflow = _WorkflowStatus.SMWorkflowRejectBuyer(),
                            ModifiedBy = Email,
                            Actor = Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Reason,
                            Step = 18
                        };

                        var GetStatusDetail = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                        var GetStatusDetailHeader = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                        GetStatusDetail.StatusWorkflow = "18";//03030303
                        GetStatusDetail.ModifiedBy = Email;
                        GetStatusDetail.ModifyDated = DateTime.Now;
                        //DataSMWorkflowLogHalf.Actor = GetStatusDetail.RequestorEmail;
                        Entry(GetStatusDetail).State = EntityState.Modified;
                        SMWorkflowLogs.Add(DataSMWorkflowLogThree);
                        //SMWorkflowLogs.Add(DataSMWorkflowLogHalf);
                        SaveChanges();

                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                        var EmailServices = _EmailServices.SendMail(
                            Email,
                            environment == "Development" ? EmailReceiverDev : GetStatusDetail.RequestorEmail, 
                            "SAP SM Rejection Notification",
                            GetStatusDetailHeader, 
                            null, 
                            3, 
                            GetStatusDetail.RequestNumber, 
                            Reason, 
                            null
                            );

                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;

                        
                    }

                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Code = 401,
                        Message = "You Are Not Authorized To Perform Approval For This Request!"

                    };
                    return Return;
                    /*
                    var DataMMWorkflowLogThree = new SMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        StatusWorkflow = _WorkflowStatus.SMWorkflowRejectBuyer(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Reason,
                        Step = 18
                    };

                    SMWorkflowLogs.Add(DataMMWorkflowLogThree);

                    var GetStatusDetail = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetStatusDetailHeader = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    GetStatusDetail.StatusWorkflow = "18";
                    GetStatusDetail.ModifiedBy = Email;
                    GetStatusDetail.ModifyDated = DateTime.Now;
                    Entry(GetStatusDetail).State = EntityState.Modified;
                    SaveChanges();
                    var GTDetailSM = new SMRequestDetail
                    {

                        RequestNumber = GetStatusDetail.RequestNumber,
                        PlantCode = GetStatusDetailHeader.PlantCode,
                        PurchasingGroup = GetStatusDetailHeader.PurchasingGroup,
                        // GetDetailSM.MMType = Entity.MaterialType
                        IndustrySector = GetStatusDetailHeader.IndustrySector,
                        ServiceCat = GetStatusDetailHeader.ServiceCat,
                        UOM = GetStatusDetailHeader.UOM,
                        GL = GetStatusDetailHeader.GL,
                        GLDesc = GetStatusDetailHeader.GLDesc,
                        Purpose = GetStatusDetailHeader.Purpose,
                        ServiceDesc = GetStatusDetailHeader.ServiceDesc,
                        ValuationClass = GetStatusDetailHeader.ValuationClass
                    };
                    var EmailServices = _EmailServices.SendMail(Email, GetStatusDetail.RequestorEmail, "SAP MM/SM Rejection Notification",
                           GTDetailSM, null, 18, GetStatusDetail.RequestNumber, Reason, null);
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;

                    */
                }
                //email notif


            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;

            }
        }
        public GeneralContent Approve(string RequestNumber, string Email, string Reason)
        {
            SMSAPLog logSAP = new SMSAPLog();
            try
            {
                var DataMMWorkflowLogFour = new SMWorkflowLog()
                {
                    RequestNumber = RequestNumber,
                    StatusWorkflow = _WorkflowStatus.SMWorkflowStepFour(),
                    ModifiedBy = Email,
                    ModifiedDated = DateTime.Now,
                    Reason = Reason,
                    Step = 4
                };

                var DataMMWorkflowLogFive = new SMWorkflowLog()
                {
                    RequestNumber = RequestNumber,
                    StatusWorkflow = _WorkflowStatus.SMWorkflowStepFive(),
                    ModifiedBy = Email,
                    ModifiedDated = DateTime.Now,
                    Reason = Reason,
                    Step = 5
                };
                SMWorkflowLogs.Add(DataMMWorkflowLogFour);
                SMWorkflowLogs.Add(DataMMWorkflowLogFive);

                var GetStatusDetail = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                var GetMaterialGroup = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                GetStatusDetail.StatusWorkflow = "05";
                GetStatusDetail.ModifiedBy = Email;
                GetStatusDetail.ModifyDated = DateTime.Now;


                var SAPReturn = new SAPAPIReturn();

                var GetFinalApprover = SMWorkflowConfig.Where(es => es.MaterialGroup == GetMaterialGroup.ServiceGroup).FirstOrDefault();
                if (Email.Trim() == GetFinalApprover.SourcingLead.Trim() || Email.Trim() == GetFinalApprover.DisposisiSourcingLead.Trim())
                {
                    string payloadToSend;
                    var CreateMMSAP = APIHelper.SAPConnectionSM(GetMaterialGroup, out payloadToSend);

                    logSAP.TipeRequest = 1;
                    logSAP.Env = ConfigurationManager.AppSettings["Environment"];
                    logSAP.UrlSAP = ConfigurationManager.AppSettings["SMSAPUrl"];
                    logSAP.Messages = string.IsNullOrEmpty(CreateMMSAP.DataAPI.MESSAGE_TEXT) ? string.Empty : CreateMMSAP.DataAPI.MESSAGE_TEXT;
                    logSAP.isError = CreateMMSAP.Code == 200 ? false : true;
                    logSAP.Payload = payloadToSend;
                    logSAP.RequestNumber = RequestNumber;
                    logSAP.LogDated = DateTime.Now;

                    SMSAPLog.Add(logSAP);
                    SaveChanges();

                    var SAPReturns = new DataAPI()
                    {
                        SERVICE_NUMBER = CreateMMSAP.DataAPI.SERVICE_NUMBER,
                        MESSAGE_TYPE = CreateMMSAP.DataAPI.MESSAGE_TYPE,
                        MESSAGE_ID = CreateMMSAP.DataAPI.MESSAGE_ID,
                        MESSAGE_TEXT = CreateMMSAP.DataAPI.MESSAGE_TEXT,
                    };
                    if (string.IsNullOrEmpty(CreateMMSAP.DataAPI.SERVICE_NUMBER))
                    {
                        var Returnx = new GeneralContent()
                        {
                            Error = true,
                            Message = CreateMMSAP.DataAPI.SERVICE_NUMBER,
                            SAPReturn = SAPReturn

                        };
                        return Returnx;
                    }
                    else
                    {
                        GetStatusDetail.SMNumber = CreateMMSAP.DataAPI.SERVICE_NUMBER;
                    }
                }


                Entry(GetStatusDetail).State = EntityState.Modified;
                SaveChanges();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    SAPReturn = SAPReturn

                };
                return Return;

            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;

            }
        }
        public GeneralContent CreateDraft(RequestSM Entity)
        {
            try
            {
                string filename = "";
                string filepath = "";
                if (Entity.Files == null || Entity.Files.ContentLength < 0)
                {

                    var DataMMRequestHeader = new SMRequestHeader()
                    {
                        RequestNumber = GetRequestNumber().RequestNumber,
                        RequestDate = DateTime.Now.Date,
                        RequestorName = Entity.RequestorName,
                        RequestorEmail = Entity.RequestorEmail,
                        StatusWorkflow = "01",
                        IsDeleted = false,
                        ModifyDated = null,
                        ModifiedBy = null,
                        JenisSM = "Non Trading"
                    };

                    var DataMMRequestDetail = new SMRequestDetail()
                    {
                        RequestNumber = DataMMRequestHeader.RequestNumber,
                        ServiceCat = Entity.ServiceCategory,
                        PlantCode = Entity.PlantCode,
                        PurchasingGroup = Entity.PurchasingGroup,
                        SMType = Entity.SMType,
                        UOM = Entity.UOM,
                        ServiceGroup = Entity.ServiceGroups,
                        GL = Entity.GL,
                        GLDesc = Entity.GLDesc,
                        Purpose = Entity.Purpose,
                        ServiceDesc = Entity.ServiceDescription,
                        ValuationClass = Entity.ValuationClass,
                        IndustrySector = Entity.IndustrySector,
                        FileUrl = null,
                        FileNames = null,
                        AdditionalText = Entity.AdditionalText

                    };



                    if (Entity.ServiceGroups == null || Entity.ServiceGroups == "")
                    {
                        DataMMRequestHeader.Approver = null;
                    }
                    else
                    {
                        // Cek dgn Valuation Class
                        var GetApprover = SMWorkflowConfig
                            .Where(es => 
                                es.MaterialGroup == DataMMRequestDetail.ServiceGroup 
                                && es.ValuationClass ==  DataMMRequestDetail.ValuationClass
                            ).FirstOrDefault();

                        if (GetApprover != null)
                        {
                            DataMMRequestHeader.Approver = GetApprover.CEG + "," + GetApprover.SourcingLead + "," + GetApprover.BuyerSCCP;
                        }
                        else
                        {
                            // Tanpa pengecekkan Valuation Class
                            var GetApproverGeneral = SMWorkflowConfig
                            .Where(es =>
                                es.MaterialGroup == DataMMRequestDetail.ServiceGroup
                            ).FirstOrDefault();

                            DataMMRequestHeader.Approver = GetApproverGeneral.CEG + "," + GetApproverGeneral.SourcingLead + "," + GetApproverGeneral.BuyerSCCP;
                        }    

                    }

                    SMRequestHeader.Add(DataMMRequestHeader);
                    SMRequestDetail.Add(DataMMRequestDetail);

                    SaveChanges();
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;

                }

                else
                {

                    var DataMMRequestHeader = new SMRequestHeader()
                    {
                        RequestNumber = GetRequestNumber().RequestNumber,
                        RequestDate = DateTime.Now.Date,
                        RequestorName = Entity.RequestorName,
                        RequestorEmail = Entity.RequestorEmail,
                        StatusWorkflow = "01",
                        IsDeleted = false,
                        ModifyDated = null,
                        ModifiedBy = null,
                        JenisSM = "Non Trading"
                    };

                    var DataMMRequestDetail = new SMRequestDetail()
                    {
                        RequestNumber = DataMMRequestHeader.RequestNumber,
                        ServiceCat = Entity.ServiceCategory,
                        PlantCode = Entity.PlantCode,
                        PurchasingGroup = Entity.PurchasingGroup,
                        SMType = Entity.SMType,
                        UOM = Entity.UOM,
                        ServiceGroup = Entity.ServiceGroups,
                        GL = Entity.GL,
                        GLDesc = Entity.GLDesc,
                        Purpose = Entity.Purpose,
                        ServiceDesc = Entity.ServiceDescription,
                        ValuationClass = Entity.ValuationClass,
                        IndustrySector = Entity.IndustrySector,
                        AdditionalText = Entity.AdditionalText,

                    };



                    if (Entity.ServiceGroups == null || Entity.ServiceGroups == "")
                    {
                        DataMMRequestHeader.Approver = null;
                    }
                    else
                    {
                        var GetApprover = SMWorkflowConfig
                            .Where(es =>
                                es.MaterialGroup == DataMMRequestDetail.ServiceGroup
                                && es.ValuationClass == DataMMRequestDetail.ValuationClass
                            ).FirstOrDefault();

                        if (GetApprover != null)
                        {
                            DataMMRequestHeader.Approver = GetApprover.CEG + "," + GetApprover.SourcingLead + "," + GetApprover.BuyerSCCP;
                        }
                        else
                        {
                            // Tanpa pengecekkan Valuation Class
                            var GetApproverGeneral = SMWorkflowConfig
                            .Where(es =>
                                es.MaterialGroup == DataMMRequestDetail.ServiceGroup
                            ).FirstOrDefault();
                            if( GetApproverGeneral != null)
                            {
                                DataMMRequestHeader.Approver = GetApproverGeneral.CEG + "," + GetApproverGeneral.SourcingLead + "," + GetApproverGeneral.BuyerSCCP;
                            }
                            else
                            {
                                DataMMRequestHeader.Approver = null;
                            }
                        }

                    }


                    filename = Path.GetFileName(Entity.Files.FileName);
                    var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                    filepath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Upload/MM"), filename);
                    Entity.Files.SaveAs(filepath);
                    DataMMRequestDetail.FileNames = filename;
                    //DataMMRequestDetail.FileUrl = x+"/Upload/MM/"+filename;
                    DataMMRequestDetail.FileUrl = x + "/Upload/MM/" + filename;

                    SMRequestHeader.Add(DataMMRequestHeader);
                    SMRequestDetail.Add(DataMMRequestDetail);

                    SaveChanges();
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent UpdateSMRequestDraft(RequestSM Entity)
        {
            try
            {
                var GetDetailMM = SMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetHeaderMM = SMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                GetDetailMM.RequestNumber = Entity.RequestNumber;
                GetDetailMM.PlantCode = Entity.PlantCode;
                GetDetailMM.PurchasingGroup = Entity.PurchasingGroup;
                GetDetailMM.ServiceCat = Entity.ServiceCategory;
                GetDetailMM.UOM = Entity.UOM;
                GetDetailMM.ServiceGroup = Entity.ServiceGroups;
                GetDetailMM.GL = Entity.GL;
                GetDetailMM.GLDesc = Entity.GLDesc;
                GetDetailMM.Purpose = Entity.Purpose;
                GetDetailMM.ServiceDesc = Entity.ServiceDescription;
                GetDetailMM.AdditionalText = Entity.AdditionalText;
                GetDetailMM.ValuationClass = Entity.ValuationClass;
                GetDetailMM.IndustrySector = Entity.IndustrySector;
                GetDetailMM.SMType = Entity.SMType;
                GetHeaderMM.RequestorEmail = Entity.RequestorEmail;
                GetHeaderMM.RequestorName = Entity.RequestorName;
                GetHeaderMM.RequestDate = DateTime.Now;
                GetHeaderMM.StatusWorkflow = "01";

                if (Entity.ServiceGroups == null)
                {
                    GetHeaderMM.Approver = null;
                }
                else
                {
                    //var GetApprover = SMWorkflowConfig.Where(es => es.MaterialGroup == GetDetailMM.ServiceGroup).FirstOrDefault();
                    var GetApprover = GetApproverSM(GetDetailMM.ServiceGroup, GetDetailMM.ValuationClass);
                    if(GetApprover != null)
                    {
                        GetHeaderMM.Approver = GetApprover.CEG + "," + " " + GetApprover.SourcingLead.Trim() + "," + " " + GetApprover.BuyerSCCP.Trim();
                    }
                    else
                    {
                        var ReturnZ = new Data.Domain.ESM.GeneralContent()
                        {
                            Error = true,
                            Message = "Approvers For This Request Does Not Exist."
                        };
                        return ReturnZ;
                    }
                   

                }
                Entry(GetDetailMM).State = EntityState.Modified;
                Entry(GetHeaderMM).State = EntityState.Modified;

                SaveChanges();

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK"

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent UpdateSMRequestDirectToBuyerSCCP(RequestSM Entity, string User, string Reason)
        {
            try
            {
                var GetDetailSM = SMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetHeaderSM = SMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();

                if(GetHeaderSM.StatusWorkflow != "09")
                {
                    var rtn = new GeneralContent()
                    {
                        Error = true,
                        Message = "This Request Modifications Can Only Be Made For Requests With A 'Completed' Status"

                    };
                    return rtn;
                }

                GetDetailSM.RequestNumber = Entity.RequestNumber;
                GetDetailSM.PlantCode = Entity.PlantCode;
                GetDetailSM.PurchasingGroup = Entity.PurchasingGroup;
                GetDetailSM.ServiceCat = Entity.ServiceCategory;
                GetDetailSM.UOM = Entity.UOM;
                GetDetailSM.ServiceGroup = Entity.ServiceGroups;
                GetDetailSM.GL = Entity.GL;
                GetDetailSM.GLDesc = Entity.GLDesc;
                GetDetailSM.Purpose = Entity.Purpose;
                GetDetailSM.ServiceDesc = Entity.ServiceDescription;
                GetDetailSM.AdditionalText = Entity.AdditionalText;
                GetDetailSM.ValuationClass = Entity.ValuationClass;
                GetDetailSM.IndustrySector = Entity.IndustrySector;
                GetDetailSM.SMType = Entity.SMType;
                GetHeaderSM.RequestorEmail = Entity.RequestorEmail;
                GetHeaderSM.RequestorName = Entity.RequestorName;
                //GetHeaderSM.RequestDate = DateTime.Now;
                GetHeaderSM.StatusWorkflow = "08";

                var WorkflowLog = new SMWorkflowLog()
                {
                    ModifiedBy = User,
                    ModifiedDated = DateTime.Now,
                    Reason = Reason,
                    StatusWorkflow = "Waiting For Review of Modified Request By Buyer SCCP",
                    RequestNumber = Entity.RequestNumber,
                    Step = 8
                };

                Entry(GetDetailSM).State = EntityState.Modified;
                Entry(GetHeaderSM).State = EntityState.Modified;
                SMWorkflowLogs.Add(WorkflowLog);

                SaveChanges();

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "Modified Request Has Been Submitted To Buyer SCCP"

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent SoftDeleteMMRequest(string RequestNumber, string User)
        {
            try
            {
                var Data = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                Data.ModifiedBy = User;
                Data.ModifyDated = DateTime.Now;
                Data.IsDeleted = true;

                Entry(Data).State = EntityState.Modified;
                SaveChanges();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK"
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        
        public GeneralContent GetSMDashboardInfo(string userEmail)
        {
            try
            {
                if (String.IsNullOrEmpty(userEmail))
                {
                    var ReturnE = new GeneralContent()
                    {
                        Error = false,
                        Message = "User(email) is Null or Session is Expired!"

                    };
                    return ReturnE;
                }

                bool IsAdmin = false;
                string PlantCode = "";

                List<string> AdminList = SMAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .ToList();

                if(AdminList.Count > 0)
                {
                    IsAdmin = AdminList.Contains(userEmail);
                }

                var emp = EmployeeMaster.Where(p => p.Email == userEmail).FirstOrDefault();
                if(emp != null)
                {
                    var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
                    if (EmpPlant != null)
                    {
                        PlantCode = EmpPlant.PlantId;
                    }
                }
               

                SMDashboardReportDTO Data = new SMDashboardReportDTO();
                StringBuilder sqlQuery = new StringBuilder();

                sqlQuery.Append(@"
                                        declare @AvgLeadTime int;
                    declare @AvgLeadTimeCEG int;
                    declare @AvgLeadTimeSCLead int;
                    declare @AvgLeadTimeSCApprover int;
                    declare @AvgLeadTimeBuyer int;
                    declare @YTDTotal int;
                    declare @InProcess int;
                    declare @OfRejected int;
                    declare @OfCompleted int;

                     -- Avg Lead Time SM
                    select @AvgLeadTime = avg(LeadTime) from (
                        select 
                            a.RequestNumber, 
                            datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)) as LeadTime
                        from SMRequestHeader 
                        a left join SMWorkflowLog b
                        on a.RequestNumber = b.RequestNumber
	                    left join SMRequestDetail c
	                    on a.RequestNumber = c.RequestNumber
                        where 1=1 
                        and a.StatusWorkflow = '09'
				                    and (
				                    @IsAdmin = 1 
				                    or (@Plant = null or left(PlantCode, 4) = @Plant)
				                    or a.RequestorEmail = @UserEmail 
				                    or Approver like '%'+ @UserEmail +'%' 
				                    or PICBuyerSCCP = @UserEmail or PICSourcing = @UserEmail
				                    )
                        group by a.RequestNumber
                    ) as TblLeadTime

                    -- Avg LT CEG Approval
                    select @AvgLeadTimeCEG = Avg(LeadTime) from (
                        select 
                            b.RequestNumber,
                            datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)) as LeadTime
                            from SMWorkflowLog b left join SMRequestHeader a
					                    on b.RequestNumber = a.RequestNumber
				                    left join SMRequestDetail c
				                    on a.RequestNumber = c.RequestNumber
                        where 1=1
                        and Step in (2,4)
				                    and (
				                    @IsAdmin = 1 
				                    or (@Plant = null or left(PlantCode, 4) = @Plant)
				                    or a.RequestorEmail = @UserEmail 
				                    or Approver like '%'+ @UserEmail +'%' 
				                    or PICBuyerSCCP = @UserEmail 
				                    or PICSourcing = @UserEmail
				                    )
                        group by b.RequestNumber
                    )as TblLeadTime

                    -- Avg LT Sourcing Lead
                    select @AvgLeadTimeSCLead = Avg(LeadTime) from (
                        select 
                            b.RequestNumber,
                            datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)) as LeadTime
                            from SMWorkflowLog b left join SMRequestHeader a
					                    on b.RequestNumber = a.RequestNumber
				                    left join SMRequestDetail c
				                    on a.RequestNumber = c.RequestNumber
                        where 1=1
                        and Step in (5,6)
				                    and (
				                    @IsAdmin = 1 
				                    or (@Plant = null or left(PlantCode, 4) = @Plant)
				                    or a.RequestorEmail = @UserEmail 
				                    or Approver like '%'+ @UserEmail +'%' 
				                    or PICBuyerSCCP = @UserEmail 
				                    or PICSourcing = @UserEmail
				                    )
                        group by b.RequestNumber
                    )as TblLeadTime

                    -- Avg LT Sourcing Approval
                    select @AvgLeadTimeSCApprover = Avg(LeadTime) from (
                        select 
                            b.RequestNumber,
                            datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)) as LeadTime
                            from SMWorkflowLog b left join SMRequestHeader a
					                    on b.RequestNumber = a.RequestNumber
				                    left join SMRequestDetail c
				                    on a.RequestNumber = c.RequestNumber
                        where 1=1
                        and Step in (7,8)
				                    and (
				                    @IsAdmin = 1 
				                    or a.RequestorEmail = @UserEmail 
				                    or (@Plant = null or left(PlantCode, 4) = @Plant)
				                    or Approver like '%'+ @UserEmail +'%' 
				                    or PICBuyerSCCP = @UserEmail 
				                    or PICSourcing = @UserEmail
				                    )
                        group by b.RequestNumber
                    )as TblLeadTime

                    -- Avg LT Buyer
                    select @AvgLeadTimeBuyer = Avg(LeadTime) from (
                        select 
                            b.RequestNumber,
                            datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)) as LeadTime
                            from SMWorkflowLog b left join SMRequestHeader a
					                    on b.RequestNumber = a.RequestNumber
				                    left join SMRequestDetail c
				                    on a.RequestNumber = c.RequestNumber
                        where 1=1
                        and Step in (8,9)
				                    and (
				                    @IsAdmin = 1 
				                    or a.RequestorEmail = @UserEmail 
				                    or (@Plant = null or left(PlantCode, 4) = @Plant)
				                    or Approver like '%'+ @UserEmail +'%' 
				                    or PICBuyerSCCP = @UserEmail 
				                    or PICSourcing = @UserEmail
				                    )
                        group by b.RequestNumber
                    )as TblLeadTime

                    -- YTD Total
                    select @YTDTotal = count(distinct(a.RequestNumber)) from SMRequestHeader a
                    left join SMRequestDetail c
				                    on a.RequestNumber = c.RequestNumber
                    where 1 = 1 
                    --and StatusWorkflow != '01' 
                    and (
	                    @IsAdmin = 1 
	                    or (@Plant = null or left(PlantCode, 4) = @Plant)
	                    or RequestorEmail = @UserEmail 
	                    or Approver like '%'+ @UserEmail +'%' 
	                    or PICBuyerSCCP = @UserEmail 
	                    or PICSourcing = @UserEmail
	                    )

                    -- In-process
                    select @InProcess = count(distinct(a.RequestNumber)) from SMRequestHeader a
                    left join SMRequestDetail c
				                    on a.RequestNumber = c.RequestNumber
                    where 1 = 1
                    and StatusWorkflow not in ('01','03','09') 
                    and (
	                    @IsAdmin = 1 
	                    or (@Plant = null or left(PlantCode, 4) = @Plant)
	                    or RequestorEmail = @UserEmail 
	                    or Approver like '%'+ @UserEmail +'%' 
	                    or PICBuyerSCCP = @UserEmail 
	                    or PICSourcing = @UserEmail
	                    )

                    -- Of Rejected
                    select @OfRejected = count(distinct(a.RequestNumber)) from SMRequestHeader a
                    left join SMRequestDetail c
				                    on a.RequestNumber = c.RequestNumber
                    where 1 = 1 
                    and StatusWorkflow = '03' 
                    and (
	                    @IsAdmin = 1 
	                    or (@Plant = null or left(PlantCode, 4) = @Plant)
	                    or RequestorEmail = @UserEmail 
	                    or Approver like '%'+ @UserEmail +'%' 
	                    or PICBuyerSCCP = @UserEmail 
	                    or PICSourcing = @UserEmail
	                    )
                    -- Of Completed
                    select @OfCompleted = count(distinct(a.RequestNumber)) from SMRequestHeader a
                    left join SMRequestDetail c
				                    on a.RequestNumber = c.RequestNumber
                    where 1 = 1
                    and StatusWorkflow = '09' 
                    and (
	                    @IsAdmin = 1 
	                    or (@Plant = null or left(PlantCode, 4) = @Plant)
	                    or RequestorEmail = @UserEmail 
	                    or Approver like '%'+ @UserEmail +'%' 
	                    or PICBuyerSCCP = @UserEmail 
	                    or PICSourcing = @UserEmail
	                    )

                    select 
                    isnull(@AvgLeadTime, 0) as AvgLeadTime,
                    isnull(@AvgLeadTimeCEG, 0) as AvgLeadTimeCEG,
                    isnull(@AvgLeadTimeSCLead, 0) as AvgLeadTimeSCLead,
                    isnull(@AvgLeadTimeSCApprover, 0) as AvgLeadTimeSCApproval,
                    isnull(@AvgLeadTimeBuyer, 0) as AvgLeadTimeBuyer,
                    @YTDTotal as YTDTotal,
                    @InProcess as InProcess,
                    @OfRejected as OfRejected,
                    @OfCompleted as OfCompleted
                ");

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserEmail", userEmail),
                    new SqlParameter("@IsAdmin", IsAdmin),
                    new SqlParameter("@Plant", PlantCode)
                };

                var GetData = this.Database.SqlQuery<SMDashboardReportDTO>(sqlQuery.ToString(),parameters).FirstOrDefault();

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    DataDashboard = GetData

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent GetSMDashboardInfo2(string userEmail)
        {
            try
            {
                if (String.IsNullOrEmpty(userEmail))
                {
                    var ReturnE = new GeneralContent()
                    {
                        Error = true,
                        Message = "User(email) is Null or Session is Expired!"

                    };
                    return ReturnE;
                }

                bool IsAdmin = false;
                string PlantCode = "";

                List<string> AdminList = SMAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .ToList();

                if (AdminList.Count > 0)
                {
                    IsAdmin = AdminList.Contains(userEmail);
                }

                var emp = EmployeeMaster.Where(p => p.Email == userEmail).FirstOrDefault();
                if (emp != null)
                {
                    var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
                    if (EmpPlant != null)
                    {
                        PlantCode = EmpPlant.PlantId;
                    }
                }

                SMDashboardReportDTO Data = new SMDashboardReportDTO();

                using (SqlConnection conn = (SqlConnection)this.Database.Connection)
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SP_GetSMDashboardInfo", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@UserEmail", userEmail));
                    cmd.Parameters.Add(new SqlParameter("@IsAdmin", IsAdmin));
                    cmd.Parameters.Add(new SqlParameter("@Plant", PlantCode));

                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        while (rdr.ReadAsync().Result)
                        {
                            Data.AvgLeadTimeCEG = Convert.ToInt32(rdr["AvgLeadTimeCEG"].ToString());
                            Data.AvgLeadTimeScLead = Convert.ToInt32(rdr["AvgLeadTimeSCLead"].ToString());
                            Data.AvgLeadTimeScApproval = Convert.ToInt32(rdr["AvgLeadTimeSCApproval"].ToString());
                            Data.AvgLeadTimeBuyer = Convert.ToInt32(rdr["AvgLeadTimeBuyer"].ToString());

                            Data.YTDTotal = Convert.ToInt32(rdr["YTDTotal"].ToString());
                            Data.InProcess = Convert.ToInt32(rdr["InProcess"].ToString());
                            Data.OfRejected = Convert.ToInt32(rdr["OfRejected"].ToString());
                            Data.OfCompleted = Convert.ToInt32(rdr["OfCompleted"].ToString());
                            Data.SLA2HKPercentage = Convert.ToDecimal(rdr["SLA2HKPercentage"].ToString());
                            Data.SLA2HKCEGPercentage = Convert.ToDecimal(rdr["SLA2HKCEGPercentage"].ToString());
                            Data.SLA2HKScLeadPercentage = Convert.ToDecimal(rdr["SLA2HKScLeadPercentage"].ToString());
                            Data.SLA2HKScApproverPercentage = Convert.ToDecimal(rdr["SLA2HKScApproverPercentage"].ToString());
                            Data.SLA2HKBuyerPercentage = Convert.ToDecimal(rdr["SLA2HKBuyerPercentage"].ToString());
                            Data.SLA2HKLeadTimePercentage = Convert.ToDecimal(rdr["SLA2HKLeadTimePercentage"].ToString());

                        }
                    }
                }

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    DataDashboard = Data

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent GetSMTrend(string userEmail, SMReportFilterDTO Entity)
        {
            try
            {
                bool IsAdmin = false;
                string UserPlant = "";

                List<string> AdminList = SMAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .ToList();

                if (AdminList.Count > 0)
                {
                    IsAdmin = AdminList.Contains(userEmail);
                }

                var emp = EmployeeMaster.Where(p => p.Email == userEmail).FirstOrDefault();
                if (emp != null)
                {
                    var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
                    if (EmpPlant != null)
                    {
                        UserPlant = EmpPlant.PlantId;
                    }
                }

                List<SMRequestTrend> ListSMTrend = new List<SMRequestTrend>();
                StringBuilder sqlQuery = new StringBuilder();
                sqlQuery.Append(@"
                    select YEAR(a.requestDate) * 100 + MONTH(a.requestdate) as YearMonth, count(*) as TotalSMReq from SMRequestHeader a 
                    left join  SMRequestDetail b
                    on a.RequestNumber = b.RequestNumber
                    where 1 = 1 and (
	                    @IsAdmin = 1 
	                    or (@Plant = null or left(PlantCode, 4) = @Plant)
	                    or a.RequestorEmail = @CreatedBy 
	                    or a.Approver like '%'+ @CreatedBy +'%' 
	                    or a.PICBuyerSCCP = @CreatedBy 
	                    or a.PICSourcing = @CreatedBy
	                    )
                    and (@StartDate is null or a.RequestDate > @StartDate)
                    and (@EndDate is null or a.RequestDate < @EndDate)
                    and (@Purchasing is null or PurchasingGroup = @Purchasing)
                    and (@ServiceDescription is null or ServiceDesc like '%'+ @ServiceDescription +'%')
                    and (@ServiceGroup is null or ServiceGroup = @ServiceGroup)
                    and (@UOM is null or UOM = @UOM)
                    and (@Valuation is null or ValuationClass = @Valuation)
                    and (@PlantCode is null or PlantCode = @PlantCode)
                    and (@ServiceCategory is null or ServiceCat = @ServiceCategory)
                    "
                );

                if (Entity.StatusWorkflow != null)
                {
                    if (Entity.StatusWorkflow == "09")//completed
                    {
                        sqlQuery.Append(" and a.RequestNumber in (select distinct RequestNumber from SMWorkflowLog where Step = 9)");
                    }
                    if (Entity.StatusWorkflow == "03")//rejected
                    {
                        sqlQuery.Append(" and StatusWorkflow in ('03','16','17','18')");
                        sqlQuery.Append(" and isnull(a.IsModified, 0) <> 1");

                    }
                    if (Entity.StatusWorkflow == "processed")
                    {
                        sqlQuery.Append(" and StatusWorkflow in ('02','04','05','06','07','08')");
                        sqlQuery.Append(" and isnull(a.IsModified, 0) <> 1");

                    }
                    else if (Entity.StatusWorkflow == "submitted")
                    {
                        sqlQuery.Append(" and StatusWorkflow != '01'");
                    }
                    else if (Entity.StatusWorkflow == "01")//Draft
                    {
                        sqlQuery.Append(" and StatusWorkflow = @StatusWorkflow");
                    }
                }

                sqlQuery.Append(" group by MONTH(a.requestDate),YEAR(a.requestdate)");

                using (SqlCommand cmd = new SqlCommand(sqlQuery.ToString(), (SqlConnection)this.Database.Connection))
                {
                    cmd.Parameters.AddWithValue("@CreatedBy", userEmail);
                    cmd.Parameters.AddWithValue("@StartDate", (Entity.StartDate == null ? (object)DBNull.Value : (object)Entity.StartDate));
                    cmd.Parameters.AddWithValue("@EndDate", (Entity.EndDate == null ? (object)DBNull.Value : (object)Entity.EndDate));
                    cmd.Parameters.AddWithValue("@Purchasing", (string.IsNullOrEmpty(Entity.Purchasing) ? (object)DBNull.Value : Entity.Purchasing));
                    cmd.Parameters.AddWithValue("@ServiceDescription", (string.IsNullOrEmpty(Entity.ServiceDescription) ? (object)DBNull.Value : Entity.ServiceDescription));
                    cmd.Parameters.AddWithValue("@ServiceGroup", (string.IsNullOrEmpty(Entity.ServiceGroup) ? (object)DBNull.Value : Entity.ServiceGroup));
                    cmd.Parameters.AddWithValue("@UOM", (string.IsNullOrEmpty(Entity.UOM) ? (object)DBNull.Value : Entity.UOM));
                    cmd.Parameters.AddWithValue("@PlantCode", (string.IsNullOrEmpty(Entity.PlantCode) ? (object)DBNull.Value : Entity.PlantCode));
                    cmd.Parameters.AddWithValue("@Valuation", (string.IsNullOrEmpty(Entity.Valuation) ? (object)DBNull.Value : Entity.Valuation));
                    cmd.Parameters.AddWithValue("@ServiceCategory", (string.IsNullOrEmpty(Entity.ServiceCategory) ? (object)DBNull.Value : Entity.ServiceCategory));
                    cmd.Parameters.AddWithValue("@IsAdmin", IsAdmin);
                    cmd.Parameters.AddWithValue("@Plant", UserPlant);

                    if (!string.IsNullOrEmpty(Entity.StatusWorkflow))
                    {
                        if (Entity.StatusWorkflow == "01")
                        {
                            cmd.Parameters.AddWithValue("@StatusWorkflow", Entity.StatusWorkflow);
                        }
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    foreach (DataRow row in dataTable.Rows)
                    {
                        SMRequestTrend trend = new SMRequestTrend();
                        trend.YearMonth = int.Parse(row["YearMonth"].ToString());
                        trend.TotalSMReq = int.Parse(row["TotalSMReq"].ToString());
                        ListSMTrend.Add(trend);
                    }
                }

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListSMReqTrend = ListSMTrend 

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent ValidationDeletion(string requestnumber, string email)
        {
            try
            {
                var GetStatus = SMRequestHeader
                    .Where(es => es.RequestNumber == requestnumber)
                    .FirstOrDefault().StatusWorkflow;
                var IsDeleted = SMRequestHeader
                    .Where(es => es.RequestNumber == requestnumber)
                    .FirstOrDefault().IsDeleted;
                //if (GetStatus == "10" || GetStatus == "13")
                if (IsDeleted || GetStatus == "10" || GetStatus == "13")
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Message = "The Request Have Been Proceed With Another Active Workflow"

                    };
                    return Return;
                }
                if (GetStatus == "11")
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Request For UnDeletion"

                    };
                    return Return;
                }
                if (GetStatus == "15")
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Request For Deletion"

                    };
                    return Return;
                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Unknown Request"

                    };
                    return Return;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
    
        public GeneralContent DeletionSubmit(string RequestNumber, string Email, string Reason, string Status)
        {
            try
            {
                //BLOCK REQUEST
                if (Status == "Blocked Request")
                {

                    var GetDataHeader = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetDataDetail = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    if (GetDataHeader.RequestorEmail.Trim() != Email.Trim())
                    {
                        var rtn = new GeneralContent()
                        {
                            Error = true,
                            Message = "This Request Should be Proceeded by Authorized Requestor"

                        };
                        return rtn;
                    }

                    GetDataHeader.DeletionApprover = SMDeletionApprover;
                    GetDataHeader.StatusWorkflow = "10";
                    GetDataHeader.RequestDate = DateTime.Now;
                    GetDataHeader.ModifiedBy = Email;
                    GetDataHeader.ModifyDated = DateTime.Now;

                    GetDataDetail.PurposeDeletion = Reason;

                    var DataSMWorkflowLogSubmit = new Data.Domain.ESM.SMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        StatusWorkflow = "Deletion Request Submitted",
                        Reason = Reason,
                        Step = 10
                    };

                    var DataSMWorkflowLogWaiting = new Data.Domain.ESM.SMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        ModifiedBy = SMDeletionApprover,
                        ModifiedDated = DateTime.Now,
                        StatusWorkflow = "Deletion Review By Buyer SCCP",
                        Step = 10
                    };

                    var SLALog = new Data.Domain.ESM.SMSLALogDated()
                    {
                        RequestNumber = RequestNumber,
                        RequestedDated = DateTime.Now,
                        StatusApproval = "10",
                        RequestType = 10
                    };

                    Entry(GetDataHeader).State = EntityState.Modified;
                    Entry(GetDataDetail).State = EntityState.Modified;

                    SMWorkflowLogs.Add(DataSMWorkflowLogSubmit);
                    SMWorkflowLogs.Add(DataSMWorkflowLogWaiting);
                    SMSLALogDated.Add(SLALog);
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                    var EmailServices = _EmailServices
                            .SendMail(
                                GetDataHeader.RequestorName,
                                environment == "Development" ? EmailReceiverDev : SMDeletionApprover,
                                "Request for Deletion of SM Request",
                                GetDataDetail,
                                "",
                                101,
                                GetDataHeader.SMNumber,
                                Reason,
                                GetDataHeader.SMNumber
                                );

                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Request For Deletion Has Been Submited To Buyer SCCP"

                    };
                    return Return;

                }
                else
                {
                    var data = UnDeletionSubmit(RequestNumber, Email, Reason, Status);
                    if (data.Error == true)
                    {
                        var Return = new GeneralContent()
                        {
                            Error = true,
                            Message = "Service UnDeletion Error Occured : " + data.Message

                        };
                        return Return;
                    }
                    else
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = data.Message

                        };
                        return Return;
                    }
                }
            }

            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = "Service Error Occured : " + ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent UnDeletionSubmit(string RequestNumber, string Email, string Reason, string Status)
        {
            try
            {
                var GetDataHeader = SMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                var GetDataDetail = SMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                GetDataDetail.PurposeDeletion = Reason;

                GetDataHeader.DeletionApprover = SMDeletionApprover;
                GetDataHeader.StatusWorkflow = "14";
                GetDataHeader.RequestDate = DateTime.Now;
                GetDataHeader.ModifiedBy = Email;
                GetDataHeader.ModifyDated = DateTime.Now;

                var DataSMWorkflowLogSubmit = new Data.Domain.ESM.SMWorkflowLog()
                {
                    RequestNumber = RequestNumber,
                    ModifiedBy = Email,
                    ModifiedDated = DateTime.Now,
                    StatusWorkflow = "UnDeletion Request Submitted",
                    Reason = Reason,
                    Step = 14
                };

                var DataSMWorkflowLogWaiting = new Data.Domain.ESM.SMWorkflowLog()
                {
                    RequestNumber = RequestNumber,
                    ModifiedBy = SMDeletionApprover,
                    ModifiedDated = DateTime.Now,
                    StatusWorkflow = "UnDeletion Review By Buyer SCCP",
                    Step = 14
                };

                var SLALog = new Data.Domain.ESM.SMSLALogDated()
                {
                    RequestNumber = RequestNumber,
                    RequestedDated = DateTime.Now,
                    RequestType = 14,
                    StatusApproval = "14"
                };

                Entry(GetDataDetail).State = EntityState.Modified;
                Entry(GetDataHeader).State = EntityState.Modified;
                SMWorkflowLogs.Add(DataSMWorkflowLogSubmit);
                SMWorkflowLogs.Add(DataSMWorkflowLogWaiting);
                SMSLALogDated.Add(SLALog);
                SaveChanges();

                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                var EmailServices = _EmailServices
                        .SendMail(
                            GetDataHeader.RequestorName,
                            environment == "Development" ? EmailReceiverDev : SMDeletionApprover,
                            "Request for Un-Deletion of SM Request",
                            GetDataDetail,
                            "",
                            14,
                            GetDataHeader.SMNumber,
                            Reason,
                            GetDataHeader.SMNumber);

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "Request For UnDeletion Has Been Submited To Buyer SCCP"

                };
                return Return;

            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = "Service Error Occured : " + ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public string HitungHariKerja(DateTime startDate, DateTime endDate)
        {
            int count = 0;
            DateTime currentDate = startDate;
            var sla = endDate - startDate;

            if (sla.TotalDays < 1)
            {
                return sla.Hours + " Hour " + sla.Minutes + " Minutes" + sla.Seconds + " Seconds";
            }
            else
            {
                while (currentDate <= endDate)
                {
                    if (currentDate.DayOfWeek != DayOfWeek.Saturday && currentDate.DayOfWeek != DayOfWeek.Sunday)
                    {
                        count++;
                    }

                    currentDate = currentDate.AddDays(1);
                }

                return count + " Working Days";
            }
        }

        public GeneralContent PreModifySMRequest(RequestSM Entity, string Email)
        {
            var RequestSM = new RequestSMNonTrading()
            {
                EmailSourcing = Entity.EmailSourcing,
                RequestNumber = Entity.RequestNumber,
                RequestorName = Entity.RequestorName,
                RequestorEmail = Entity.RequestorEmail,
                PlantCode = Entity.PlantCode,
                PurchasingGroup = Entity.PurchasingGroup,
                SMType = Entity.SMType,
                UOM = Entity.UOM,
                ServiceCategory = Entity.ServiceCategory,
                ServiceGroups = Entity.ServiceCategory,
                GL = Entity.GL,
                GLDesc = Entity.GLDesc,
                Purpose = Entity.Purpose,
                ServiceDescription = Entity.ServiceDescription,
                ValuationClass = Entity.ValuationClass,
                ServiceType = Entity.ServiceType,
                IndustrySector = Entity.IndustrySector,
                WorkflowRole = Entity.WorkflowRole,
                Reason = Entity.Reason,
                AdditionalText = Entity.AdditionalText,
                Files = Entity.Files
            };

            return ModifySMRequest(RequestSM, Email);

        }

        public GeneralContent ModifySMRequest(RequestSMNonTrading Entity, string Email)
        {
            try
            {

                var GetHeader = SMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetDetail = SMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();

                GetHeader.ModifyApprover = GetHeader.Approver.Split(',')[2].Trim(); //System.Configuration.ConfigurationManager.AppSettings["SMModifyApprover"];
                GetHeader.StatusWorkflow = "28";
                GetHeader.IsModified = true;
                GetHeader.ModifiedBy = Email;
                GetHeader.ModifyDated = DateTime.Now;

                GetDetail.PurposeModify = Entity.Reason;
                GetDetail.ServiceDesc = Entity.ServiceDescription;
                GetDetail.PlantCode = Entity.PlantCode;
                GetDetail.PurchasingGroup = Entity.PurchasingGroup;
                GetDetail.MaterialCategory = Entity.ServiceCategory;
                GetDetail.UOM = Entity.UOM;
                GetDetail.ServiceGroup = Entity.ServiceGroups;
                GetDetail.GL = Entity.GL;
                GetDetail.GLDesc = Entity.GLDesc;
                GetDetail.Purpose = Entity.Purpose;
                GetDetail.IndustrySector = Entity.IndustrySector;
                GetDetail.ValuationClass = Entity.ValuationClass;
                GetDetail.AdditionalText = Entity.AdditionalText;

                if (Entity.Files != null && Entity.Files.ContentLength >= 0)
                {
                    string filename = Path.GetFileName(Entity.Files.FileName);
                    var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                    string filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Upload/MM"), filename);
                    Entity.Files.SaveAs(filePath);
                    GetDetail.FileNames = filename;
                    GetDetail.FileUrl = x + "/Upload/MM/" + filename;
                }

                //if (Entity.AdditionalText == null || Entity.AdditionalText == "")
                //{
                //    GetDetail.MaterialDescription = Entity.ServiceDescription + "/" + "-";

                //}
                //else
                //{
                //    GetDetail.MaterialDescription = Entity.ServiceDescription + "/" + Entity.AdditionalText;

                //}

                var GetWFLog = new SMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    StatusWorkflow = "Waiting For Modify Review By Buyer SCCP",
                    Actor = GetHeader.Approver.Split(',')[2].Trim(), //System.Configuration.ConfigurationManager.AppSettings["SMModifyApprover"],
                    Reason = Entity.Reason,
                    ModifiedBy = Email,
                    ModifiedDated = DateTime.Now,
                    Step = 28

                };

                var GetSMLogModify = new SMLogModify()
                {
                    RequestNumber = Entity.RequestNumber,
                    LogDated = DateTime.Now,
                    LoggedBy = Email,
                    Datas = JsonConvert.SerializeObject(GetDetail),
                    IsDeleted = false
                };
                
                var SLALog = new SMSLALogDated()
                {
                    RequestNumber = Entity.RequestNumber,
                    RequestedDated = DateTime.Now,
                    StatusApproval = "28",
                    RequestType = 28
                };

                Entry(GetHeader).State = EntityState.Modified;
                Entry(GetDetail).State = EntityState.Modified;
                SMSLALogDated.Add(SLALog);
                SMWorkflowLogs.Add(GetWFLog);
                SMLogModify.Add(GetSMLogModify);

                SaveChanges();

                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                var EmailServices = _EmailServices.SendMail(
                    GetEmployeeName(Email),
                    environment == "Development" ? EmailReceiverDev : GetHeader.Approver.Split(',')[2].Trim().ToString(), 
                    "New SAP SM Modify Request",
                    GetDetail, "", 28, 
                    GetDetail.RequestNumber, 
                    null, 
                    null);
                var Returnx = new GeneralContent()
                {
                    Error = false,
                    Message = "Modify Request Have Been Submitted To Buyer SCCP"
                };
                return Returnx;
                

            }
            catch (Exception ex)
            {
                var Returns = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message

                };
                return Returns;
            }
        }

        public GeneralContent DeletionNonRequest(string NonRequestSAPNo, string Reason, string Email)
        {
            try
            {
                //var ReqIsExist = ASMDT.Where(p => p.ASNUM.Trim() == NonRequestSAPNo.Trim()).Any();
                var ReqIsExist = SMServiceNumber.Where(p => p.ASNUM.Trim() == NonRequestSAPNo.Trim()).Any();

                if (ReqIsExist)
                {
                    var CekData = SMDeletionNonRequest
                        .Where(es => 
                            es.SAPReqNo == NonRequestSAPNo 
                            && (es.WorkflowStatus == "10" || es.WorkflowStatus== "14"))
                        .Any();

                    //Sudah dalam proses request block/unblock
                    if (CekData)
                    {
                        var Return = new GeneralContent()
                        {
                            Error = true,
                            Code = 500,
                            Message = "The Request Has Been Active in Another Workflow Process"

                        };
                        return Return;
                    }
                    else
                    {
                        var GetDataNRPR = SMServiceNumber
                            .Where(p =>
                                p.ASNUM.Trim() == NonRequestSAPNo.Trim())
                            .FirstOrDefault();

                        string DelApprover = SMDeletionApprover;

                        var Data = new SMDeletionNonRequest()
                        {

                            SAPReqNo = GetDataNRPR.ASNUM.Trim(),
                            Descriptions = GetDataNRPR.ASKTX,
                            UOM = GetDataNRPR.MEINS,
                            ReasonForDeletion = Reason,
                            RequestedDated = DateTime.Now,
                            RequestedBy = Email,
                            ModifiedBy = null,
                            ModifiedDated = null,
                            DeletionApprover = DelApprover
                        };

                        var WorkflowLogOne = new SMWorkflowLog()
                        {
                            RequestNumber =  "NR-" + GetDataNRPR.ASNUM,
                            ModifiedBy = Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Reason,
                            Actor = Email
                        };
                        var WorkflowLog = new SMWorkflowLog()
                        {
                            RequestNumber = "NR-" + GetDataNRPR.ASNUM,
                            ModifiedBy = Email,
                            ModifiedDated = DateTime.Now,
                            Actor = Data.DeletionApprover
                        };

                        if (GetDataNRPR.LVORM == null || GetDataNRPR.LVORM.Trim() == "")
                        {
                            Data.WorkflowStatus = "10";
                            Data.DeletionStatus = "ACTIVE";
                            WorkflowLog.StatusWorkflow = "Deletion Review By Buyer SCCP";
                            WorkflowLogOne.StatusWorkflow = "Submit Deletion Request";
                            WorkflowLogOne.Step = 1;
                            WorkflowLog.Step = 10;
                        }
                        else
                        {
                            Data.WorkflowStatus = "14";
                            Data.DeletionStatus = "INACTIVE";
                            WorkflowLog.StatusWorkflow = "UnDeletion Review By Buyer SCCP";
                            WorkflowLog.Step = 14;
                            WorkflowLogOne.StatusWorkflow = "Submit Un-Deletion Request";
                            WorkflowLogOne.Step = 1;
                        }

                        SMWorkflowLogs.Add(WorkflowLogOne);
                        SMWorkflowLogs.Add(WorkflowLog);
                        SMDeletionNonRequest.Add(Data);
                        SaveChanges();

                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                        var Requestor = EmployeeMaster
                            .Where(
                                p => p.Email.Trim().ToLower() == Data.RequestedBy.Trim().ToLower())
                            .FirstOrDefault();

                        string RequestorName = Requestor == null ? string.Empty : Requestor.Employee_Name;

                        var EmailServices = _EmailServices
                            .SendMailDeletionNonRequest(
                                RequestorName, //Data.DeletionApprover,
                                environment == "Development" ? EmailReceiverDev : Data.DeletionApprover,
                                (Data.WorkflowStatus == "14" ? "Undeletion" : "Deletion" ) + " Request",
                                Data,
                                "",
                                Data.WorkflowStatus == "14" ? 14 : 10,
                                Data.SAPReqNo,
                                Reason,
                                null, null);

                        var Returny = new GeneralContent()
                        {
                            Error = false,
                            Code = 200,
                            Message = "Request For "+ Data.WorkflowStatus == "14" ? "Undeletion" : "Deletion" + " Has Been Proceed To Buyer SCCP"

                        };
                        return Returny;
                        
                    }

                    
                    var Returnx = new GeneralContent()
                    {
                        Error = false,
                        Code = 200,
                        Message = "Request For Deletion Has Been Proceed To Buyer SCCP"

                    };
                    return Returnx;
                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Code = 404,
                        Message = "SM Non Request With Req.No. : " + NonRequestSAPNo + "Does Not Exist!"

                    };
                    return Return;
                }   

            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code = 500,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent GetDeletionNonRequest(string Email)
        {
            try
            {
                var ListData = new List<SMDeletionNonRequestDTO>();
                using (SqlConnection conn = (SqlConnection)this.Database.Connection)
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SP_GetSMDeletionNonRequest", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SQLEmail = new SqlParameter("@Email", Email);

                    cmd.Parameters.Add(SQLEmail);

                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new SMDeletionNonRequestDTO();
                            DataResult.RequestID = Convert.ToInt64(rdr["RequestID"].ToString());
                            DataResult.SAPReqNo = rdr["SAPReqNo"].ToString();
                            DataResult.Descriptions = rdr["Descriptions"].ToString();
                            DataResult.UOM = rdr["UOM"].ToString();
                            DataResult.ReasonForDeletion = rdr["ReasonForDeletion"].ToString();
                            DataResult.RequestedDated = rdr["RequestedDated"].ToString();
                            DataResult.RequestedBy = rdr["RequestedBy"].ToString();
                            DataResult.ModifiedDated = rdr["ModifiedDated"].ToString();
                            DataResult.ModifiedBy = rdr["ModifiedBy"].ToString();
                            DataResult.DeletionStatus = rdr["DeletionStatus"].ToString();
                            DataResult.ApprovalStatus = rdr["ApprovalStatus"].ToString();
                            DataResult.DeletionApprover = rdr["DeletionApprover"].ToString();

                            ListData.Add(DataResult);
                        }
                    }
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListSMDeletionNonRequestDTO = ListData

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code = 500,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent GetDeletionNonRequestForApprover(string Email)
        {
            try
            {
                var ListData = new List<SMDeletionNonRequestDTO>();
                using (SqlConnection conn = (SqlConnection)this.Database.Connection)
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SP_GetSMDeletionNonRequestForApprover", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SQLEmail = new SqlParameter("@Email", Email);

                    cmd.Parameters.Add(SQLEmail);

                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new SMDeletionNonRequestDTO();
                            DataResult.RequestID = Convert.ToInt64(rdr["RequestID"].ToString());
                            DataResult.SAPReqNo = rdr["SAPReqNo"].ToString();
                            DataResult.Descriptions = rdr["Descriptions"].ToString();
                            DataResult.UOM = rdr["UOM"].ToString();
                            DataResult.ReasonForDeletion = rdr["ReasonForDeletion"].ToString();
                            DataResult.RequestedDated = rdr["RequestedDated"].ToString();
                            DataResult.RequestedBy = rdr["RequestedBy"].ToString();
                            DataResult.ModifiedDated = rdr["ModifiedDated"].ToString();
                            DataResult.ModifiedBy = rdr["ModifiedBy"].ToString();
                            DataResult.DeletionStatus = rdr["DeletionStatus"].ToString();
                            DataResult.ApprovalStatus = rdr["ApprovalStatus"].ToString();
                            DataResult.DeletionApprover = rdr["DeletionApprover"].ToString();

                            ListData.Add(DataResult);
                        }
                    }
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListSMDeletionNonRequestDTO = ListData

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code = 500,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        private string GetEmployeeName(string Email)
        {
            string name = string.Empty;
            var emp = EmployeeMaster.Where(p => p.Email.Trim().ToLower() == Email.Trim().ToLower()).FirstOrDefault().Employee_Name;
            if(emp!= null)
            {
                name = emp.ToString(); 
            }
            return name;
        }

        private Data.Domain.ESM.SMWorkflowConfig GetApproverSM(string ServiceGroup, string VClass)
        {
            var GetApprover = SMWorkflowConfig.Where(es => es.MaterialGroup == ServiceGroup && es.ValuationClass == VClass).FirstOrDefault();
            if (GetApprover!= null)
            {
                return GetApprover;
            }
            else
            {
                var GetApproverDef = SMWorkflowConfig.Where(es => es.MaterialGroup == ServiceGroup).FirstOrDefault();
                return GetApproverDef == null ? null : GetApproverDef ;
            }
        }

        public GeneralContent GetReqSAP(string SMSapNo)
        {
            try
            {
                var GetSMNonRequest = SMServiceNumber
                    .Where(a => a.ASNUM == SMSapNo)
                    .Select(a => new AvailabilitySMDTO()
                    {
                        SAPSMNo = a.ASNUM,
                        ReqDesc = a.ASKTX,
                        UOM = a.MEINS,
                        Status = a.LVORM == "" ? "ACTIVE" : "INACTIVE",
                        ServiceCode = a.MATKL,
                        ServiceDesc = a.DESCRIPTION,
                        VClassCode = a.BKLAS,
                        VClassDesc = a.BKBEZ
                    })
                    .FirstOrDefault();

                var GetSAPModify = SMSAPModifyLog
                    .Where(es => es.ASNUM == SMSapNo.Trim())
                    .AsEnumerable()
                    .Select
                    (es => new SMViewSAPModifyLogDTO
                    {
                        ASNUM = es.ASNUM,
                        ServiceDescription = es.ServiceDescription,
                        ServiceGroup = es.ServiceGroup,
                        UOM = es.UOM,
                        ValuationClass = es.ValuationClass,
                        ModifyReason = es.ModifyReason,
                        RequestedDated = es.RequestedDated.ToString(),
                        ModifyRequestor = es.ModifyRequestor,
                        ModifyId = es.ModifyId,
                        ReqType = "Modify Request"
                    }).FirstOrDefault();

                var GetDeletionInfo = SMDeletionNonRequest
                    .Where(ES => ES.SAPReqNo == SMSapNo)
                    .AsEnumerable().
                    Select(es => new SMDeletionNonRequestDTO
                    {
                        RequestID = es.RequestID,
                        SAPReqNo = es.SAPReqNo,
                        Descriptions = es.Descriptions,
                        UOM = es.UOM,
                        ReasonForDeletion = es.ReasonForDeletion,
                        RequestedDated = es.RequestedDated.ToString("dd/MM/yyyy"),
                        RequestedBy = es.RequestedBy,
                        DeletionStatus = es.DeletionStatus,
                        WorkflowStatus = es.WorkflowStatus
                    }).FirstOrDefault();

                NewEmployeeMasterDTO DetailEmployee = new NewEmployeeMasterDTO();

                if (GetSAPModify != null)
                {
                    DetailEmployee = NewGetEmployeeLogon(GetSAPModify.ModifyRequestor.Trim()).EmployeeDetail;

                }
                if (GetDeletionInfo != null)
                {
                    DetailEmployee = NewGetEmployeeLogon(GetDeletionInfo.RequestedBy.Trim()).EmployeeDetail;

                }
                var Return = new GeneralContent()
                {
                    Error = false,
                    Code = 200,
                    Message = "OK",
                    DetailSMDeletionNonRequestDTO = GetDeletionInfo,
                    SMNonRequest = GetSMNonRequest,
                    DataSMSAPModify = GetSAPModify,
                    EmployeeDetail = DetailEmployee
                    
                };
                return Return;

            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code = 500,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;

            }
        }

        public GeneralContent ApproveNonRequest(RejectRequestNonRequestDTO Data, string Email)
        {
            try
            {
                
                if (Data.TypeRequest == "Modify Request")
                {

                    var dataDetail = new SMRequestDetail()
                    {
                        RequestNumber = Data.MATNR,
                        Purpose = Data.Reason,
                        MaterialDescription = Data.MaterialDescription,
                        ServiceDesc = Data.MaterialDescription,
                        ServiceGroup = Data.MaterialGroup,
                        UOM = Data.UOM,
                        ValuationClass = Data.ValuationClass,
                        //PurchasingGroup = string.IsNullOrEmpty(Data.PurchasingGroup) ? "" : Data.PurchasingGroup,
                        PurchasingGroup = "",
                        //PlantCode = Data.PlantCode
                    };
                    var DataSAP = new MMNonRequestDetail()
                    {
                        MATNR = Data.MATNR,
                        RequestNumber = Data.RequestNumber,
                        Purpose = Data.Reason,
                        MaterialDescription = Data.MaterialDescription,
                        MaterialGroup = Data.MaterialGroup,
                        UOM = Data.UOM,
                        ValuationClass = Data.ValuationClass,
                        PurchasingGroup = string.IsNullOrEmpty(Data.PurchasingGroup) ? "" : Data.PurchasingGroup,
                        //PlantCode = Data.PlantCode
                    };
                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                    var ModSMSAP = APIHelper.ModifySAPConnectionSM(dataDetail);

                    if (ModSMSAP.Code == 200)
                    {
                        var SAPReturns = new DataAPI()
                        {
                            SERVICE_NUMBER = ModSMSAP.DataAPI.SERVICE_NUMBER,
                            MESSAGE_TYPE = ModSMSAP.DataAPI.MESSAGE_TYPE,
                            MESSAGE_ID = ModSMSAP.DataAPI.MESSAGE_ID,
                            MESSAGE_TEXT = ModSMSAP.DataAPI.MESSAGE_TEXT,
                        };

                        if (ModSMSAP.DataAPI.MESSAGE_TYPE == "E")
                        {
                            var DataSAPLog = new SMSAPLog()
                            {
                                TipeRequest = 5,
                                Env = environment,
                                PayloadReturn = JsonConvert.SerializeObject(ModSMSAP.DataAPI),
                                UrlSAP = ModSMSAP.SAPUrl,
                                Messages = ModSMSAP.DataAPI.MESSAGE_TEXT,
                                isError = true,
                                Payload = JsonConvert.SerializeObject(ModSMSAP.DataPayload),
                                RequestNumber = Data.MATNR,
                                LogDated = DateTime.Now

                            };
                            var WorkflowLog = new SMWorkflowLog()
                            {
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                StatusWorkflow = "Modify Approval Is Counter Some Error from SAP " + ModSMSAP.DataAPI.MESSAGE_TEXT,
                                ModifiedBy = Email,
                                Actor = Email,

                                ModifiedDated = DateTime.Now,
                                Step = 11
                            };
                            SMSAPLog.Add(DataSAPLog);
                            SMWorkflowLogs.Add(WorkflowLog);
                            SaveChanges();

                            var EmailServicess = _EmailServices.SendMail(
                                GetEmployeeName(Email),
                                environment == "Development" ? EmailReceiverDev : Data.RequestorEmail, 
                                "SAP SM Modify Failure Notification",
                                dataDetail, 
                                null, 
                                999, 
                                Data.RequestNumber, 
                                "Modified", 
                                null);

                            var Returnx = new GeneralContent()
                            {
                                Error = true,
                                Code = 500,
                                Message = "Modify SAP SM Cannot Be Done On SAP Because Some Failure : " + ModSMSAP.DataAPI.MESSAGE_TEXT + " " + ModSMSAP.SAPUrl

                            };
                            return Returnx;
                            
                        }
                        else
                        {
                            var DataSAPLog = new SMSAPLog()
                            {
                                TipeRequest = 5,
                                PayloadReturn = JsonConvert.SerializeObject(ModSMSAP.DataAPI),
                                Env = environment,
                                UrlSAP = ModSMSAP.SAPUrl,
                                isError = false,
                                Messages = ModSMSAP.Reason,
                                Payload = JsonConvert.SerializeObject(ModSMSAP.DataPayload),
                                RequestNumber = Data.MATNR,
                                LogDated = DateTime.Now

                            };

                            var DataWorkflowLogx = new SMWorkflowLog()
                            {
                                RequestNumber = "NR-" + Data.MATNR,
                                ModifiedBy = Email,
                                Actor = Email,
                                ModifiedDated = DateTime.Now,
                                Reason = Data.Reason,
                                Step = 4,
                                StatusWorkflow = "Modify Request is Approved By Buyer SCCP"
                            };
                            var GetDataModify = SMSAPModifyLog.Where(es => es.ASNUM == Data.MATNR).FirstOrDefault();

                            var WriteSLASAPLog = new SMSLASAPLog()
                            {
                                RequestNumber = Data.MATNR,
                                RequestedDated = GetDataModify.RequestedDated,
                                LastApprovedDated = DateTime.Now.Date,
                                StatusApproval = "Modify Approve",
                                RequestType = 5,
                                ProgressDated = HitungHariKerja(GetDataModify.RequestedDated, DateTime.Now)

                            };

                            var GetValClass = T025T.Where(p => p.BKLAS == Data.ValuationClass).FirstOrDefault();

                            var GetDetailSM = SMServiceNumber.Where(es => es.ASNUM == Data.MATNR).FirstOrDefault();

                            GetDetailSM.MEINS = Data.UOM;
                            GetDetailSM.MATKL = Data.MaterialGroup;
                            GetDetailSM.DESCRIPTION = Data.MaterialDescription;
                            GetDetailSM.BKLAS = Data.ValuationClass;
                            
                            if (GetValClass != null)
                            {
                                GetDetailSM.BKBEZ = GetValClass.BKBEZ;
                            }

                            SMSAPLog.Add(DataSAPLog);
                            SMWorkflowLogs.Add(DataWorkflowLogx);
                            SMSLASAPLog.Add(WriteSLASAPLog);
                            SMSAPModifyLog.Remove(GetDataModify);//s
                            Entry(GetDetailSM).State = EntityState.Modified;

                            SaveChanges();
                            var EmailServices = _EmailServices.SendMail(
                                GetEmployeeName(Data.RequestorEmail),
                                environment == "Development" ? EmailReceiverDev : Data.RequestorEmail, 
                                "SAP SM Approval Notification",
                                dataDetail, 
                                null, 
                                90, //template NR Modify Approved for Requestor
                                "_ (Non-Request)",
                                Data.Reason,
                                Data.RequestNumber
                            );

                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Message = "Request Have Been Approved"

                            };
                            return Return;
                        }
                    }
                    else
                    {
                        var DataSAPLog = new SMSAPLog()
                        {
                            TipeRequest = 5,
                            PayloadReturn = JsonConvert.SerializeObject(ModSMSAP.DataAPI),
                            Env = environment,
                            UrlSAP = ModSMSAP.SAPUrl,
                            isError = true,
                            Messages = ModSMSAP.Reason,
                            Payload = JsonConvert.SerializeObject(ModSMSAP.DataPayload),
                            RequestNumber = Data.MATNR,
                            LogDated = DateTime.Now

                        };
                        var WorkflowLog = new SMWorkflowLog()
                        {
                            RequestNumber = "NR-" + Data.MATNR,
                            StatusWorkflow = "Approval for Modifiation is encountering errors from SAP",
                            ModifiedBy = Email,
                            Actor = Email,
                            ModifiedDated = DateTime.Now,
                            Step = 11
                        };
                        SMWorkflowLogs.Add(WorkflowLog);
                        SMSAPLog.Add(DataSAPLog);
                        SaveChanges();
                        var Return = new GeneralContent()
                        {
                            Error = true,
                            Message = ModSMSAP.Reason

                        };
                        return Return;
                    }
                }
                
                if (Data.TypeRequest == "Deletion Request" || Data.TypeRequest == "UnDeletion Request")
                {
                    var GetStatus = SMDeletionNonRequest
                        .Where(es => es.SAPReqNo == Data.RequestNumber)
                        .FirstOrDefault();


                    var DataWorkflowLog = new SMWorkflowLog()
                    {
                        RequestNumber = Data.MATNR,
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Data.Reason,
                        Step = 103
                    };
                    var WriteSLASAPLog = new SMSLASAPLog()
                    {
                        RequestNumber = Data.MATNR,
                        RequestedDated = GetStatus.RequestedDated,
                        LastApprovedDated = DateTime.Now.Date,
                        ProgressDated = HitungHariKerja(GetStatus.RequestedDated, DateTime.Now)
                    };

                    if (GetStatus.WorkflowStatus == "10")
                    {
                        DataWorkflowLog.StatusWorkflow = "Deletion Request is Approved";
                        WriteSLASAPLog.RequestType = 2;
                        WriteSLASAPLog.StatusApproval = "Deletion Approved";
                    }
                    if (GetStatus.WorkflowStatus == "14")
                    {
                        DataWorkflowLog.StatusWorkflow = "UnDeletion Request is Approved";
                        WriteSLASAPLog.RequestType = 3;
                        WriteSLASAPLog.StatusApproval = "UnDeletion Approved";
                    }

                    var dataDetail = new SMRequestDetail()
                    {
                        RequestNumber = Data.MATNR,
                        Purpose = Data.Purpose,
                        MaterialDescription = Data.MaterialDescription,
                        ServiceDesc = Data.MaterialDescription,
                        ServiceGroup = Data.MaterialGroup,
                        UOM = Data.UOM,
                        ValuationClass = Data.ValuationClass,
                        PurchasingGroup = string.IsNullOrEmpty(Data.PurchasingGroup) ? "" : Data.PurchasingGroup,
                        //PlantCode = Data.PlantCode
                    };

                   

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    // Deletion Non Request
                    if (GetStatus.WorkflowStatus == "10")
                    {

                        var SAPDeletion = APIHelper.DeletionSAPConnectionSM(dataDetail, "X");

                        if (SAPDeletion.Code == 200)
                        {
                            var SAPReturns = new DataAPI()
                            {
                                SERVICE_NUMBER = SAPDeletion.DataAPI.SERVICE_NUMBER,
                                MESSAGE_TYPE = SAPDeletion.DataAPI.MESSAGE_TYPE,
                                MESSAGE_ID = SAPDeletion.DataAPI.MESSAGE_ID,
                                MESSAGE_TEXT = SAPDeletion.DataAPI.MESSAGE_TEXT
                            };

                            if (SAPDeletion.DataAPI.MESSAGE_TYPE == "E")
                            {
                                var DataSAPLog = new SMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                    UrlSAP = SAPDeletion.SAPUrl,
                                    Messages = SAPDeletion.DataAPI.MESSAGE_TEXT,
                                    isError = true,
                                    Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                    RequestNumber = Data.MATNR,
                                    LogDated = DateTime.Now

                                };
                                var WorkflowLog = new SMWorkflowLog()
                                {
                                    RequestNumber = "NR-" + Data.MATNR,
                                    StatusWorkflow = "Deletion Approval Is Counter Some Error from SAP " + SAPDeletion.DataAPI.MESSAGE_TEXT,
                                    ModifiedBy = Email,
                                    Actor = Email,
                                    ModifiedDated = DateTime.Now,
                                    Step = 11
                                };

                                SMSAPLog.Add(DataSAPLog);
                                SMWorkflowLogs.Add(WorkflowLog);
                                SaveChanges();

                                var EmailServices = _EmailServices.SendMail(
                                    GetEmployeeName(Email),
                                    environment == "Development" ? EmailReceiverDev : Data.RequestorEmail,
                                    "SAP SM Deletion Failure Notification",
                                    dataDetail,
                                    null,
                                    999,// template email for deletion failed due to some failures .. 
                                    "_ (Non-Request)",
                                    Data.Reason,
                                    Data.RequestNumber
                                    );

                                var Returnx = new GeneralContent()

                                {
                                    Error = true,
                                    Code = 500,
                                    Message = "Deletion SM Cannot Be Done On SAP Because of Some Failure : "
                                        + SAPDeletion.DataAPI.MESSAGE_TEXT + " "
                                        + SAPDeletion.SAPUrl

                                };
                                return Returnx;

                            }
                            else
                            {
                                var DataSAPLog = new SMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                    UrlSAP = SAPDeletion.SAPUrl,
                                    isError = false,
                                    Messages = SAPDeletion.Reason,
                                    Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                    RequestNumber = Data.MATNR,
                                    LogDated = DateTime.Now

                                };
                                var WorkflowLog = new SMWorkflowLog()
                                {
                                    RequestNumber = "NR-" + Data.MATNR,
                                    StatusWorkflow = "Deletion Request is Approved",
                                    ModifiedBy = Email,
                                    Actor = Email,
                                    ModifiedDated = DateTime.Now,
                                    Step = 11
                                };

                                var GetSMNumber = SMServiceNumber.Where(es => es.ASNUM == Data.MATNR).FirstOrDefault();
                                GetSMNumber.LVORM = "X";
                                Entry(GetSMNumber).State = EntityState.Modified;

                                SMWorkflowLogs.Add(WorkflowLog);
                                SMSAPLog.Add(DataSAPLog);
                                SMSLASAPLog.Add(WriteSLASAPLog);
                                SMDeletionNonRequest.Remove(GetStatus);
                                SaveChanges();

                                var EmailServices = _EmailServices.SendMail(
                                        GetEmployeeName(Email),
                                        environment == "Development" ? EmailReceiverDev : Data.RequestorEmail,
                                        "SAP SM Approval Notification",
                                        dataDetail,
                                        null,
                                        10,
                                        "_ (Non-Request)",
                                        Data.Reason,
                                        Data.RequestNumber
                                    );


                                var Return = new GeneralContent()
                                {
                                    Error = false,
                                    Message = "Request Has Been Approved"

                                };
                                return Return;
                            }
                        }
                        else
                        {
                            var DataSAPLog = new SMSAPLog()
                            {
                                TipeRequest = 2,
                                Env = environment,
                                UrlSAP = SAPDeletion.SAPUrl,
                                PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                isError = true,
                                Messages = SAPDeletion.Reason,
                                Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                RequestNumber = Data.RequestNumber,
                                LogDated = DateTime.Now

                            };
                            var WorkflowLog = new SMWorkflowLog()
                            {
                                RequestNumber = "NR-" + Data.MATNR,
                                StatusWorkflow = "Approval for Deletion is encountering errors from SAP",
                                ModifiedBy = Email,
                                Actor = Email,
                                ModifiedDated = DateTime.Now,
                                Step = 11
                            };
                            SMWorkflowLogs.Add(WorkflowLog);
                            SMSAPLog.Add(DataSAPLog);
                            SaveChanges();
                            var Return = new GeneralContent()
                            {
                                Error = true,
                                Message = SAPDeletion.Reason

                            };
                            return Return;
                        }

                    }
                    //UnDeletion Non Request
                    else
                    {
                        var SAPDeletion = APIHelper.DeletionSAPConnectionSM(dataDetail, " ");


                        if (SAPDeletion.Code == 200)
                        {

                            if (SAPDeletion.DataAPI.MESSAGE_TYPE == "E")
                            {

                                var DataSAPLog = new SMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    UrlSAP = SAPDeletion.SAPUrl,
                                    PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                    Messages = SAPDeletion.DataAPI.MESSAGE_TEXT,
                                    isError = true,
                                    Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                    RequestNumber = Data.MATNR,
                                    LogDated = DateTime.Now

                                };
                                var WorkflowLog = new SMWorkflowLog()
                                {
                                    RequestNumber = "NR-" + Data.MATNR,
                                    StatusWorkflow = "Approval for Undeletion is encountering errors from SAP " + SAPDeletion.DataAPI.MESSAGE_TEXT,
                                    ModifiedBy = Email,
                                    Actor = Email,
                                    ModifiedDated = DateTime.Now,
                                    Step = 11
                                };

                                SMSAPLog.Add(DataSAPLog);
                                SMWorkflowLogs.Add(WorkflowLog);
                                SaveChanges();

                                var EmailServicess = _EmailServices.SendMail(
                                    GetEmployeeName(Email),
                                    environment == "Development" ? EmailReceiverDev : Data.RequestorEmail,
                                    "SAP SM UnDeletion Failure Notification",
                                    dataDetail,
                                    null,
                                    9,
                                    Data.RequestNumber,
                                    Data.Reason,
                                    null
                                    );

                                var Returnx = new GeneralContent()

                                {
                                    Error = true,
                                    Code = 500,
                                    Message = "UnDeletion MM Cannot Be Done On SAP Because Some Failure : "
                                    + SAPDeletion.DataAPI.MESSAGE_TEXT + " "
                                    + SAPDeletion.SAPUrl

                                };

                                return Returnx;

                            }
                            else
                            {
                                var DataSAPLog = new SMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    UrlSAP = SAPDeletion.SAPUrl,
                                    PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                    isError = false,
                                    Messages = SAPDeletion.Reason,
                                    Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                    RequestNumber = Data.MATNR,
                                    LogDated = DateTime.Now

                                };
                                var WorkflowLog = new SMWorkflowLog()
                                {
                                    RequestNumber = "NR-" + Data.MATNR,
                                    StatusWorkflow = "UnDeletion Request is Approved",
                                    ModifiedBy = Email,
                                    Actor = Email,
                                    ModifiedDated = DateTime.Now,
                                    Step = 11
                                };

                                var GetSMNumber = SMServiceNumber.Where(es => es.ASNUM == Data.MATNR).FirstOrDefault();
                                GetSMNumber.LVORM = "";
                                Entry(GetSMNumber).State = EntityState.Modified;

                                SMSAPLog.Add(DataSAPLog);
                                SMDeletionNonRequest.Remove(GetStatus);
                                SMSLASAPLog.Add(WriteSLASAPLog);
                                SMWorkflowLogs.Add(WorkflowLog);
                                SaveChanges();

                                var EmailServices = _EmailServices.SendMail(
                                    GetEmployeeName(Email),
                                    environment == "Development" ? EmailReceiverDev : Data.RequestorEmail,
                                    "SAP SM UnDeletion Approval Notification",
                                    dataDetail,
                                    null,
                                    110,
                                    "- (NonRequest)",
                                    Data.Reason,
                                    Data.MATNR
                                    );

                                var Return = new GeneralContent()
                                {
                                    Error = false,
                                    Message = "Request Have Been Approved"

                                };
                                return Return;
                            }
                        }
                        else
                        {
                            var DataSAPLog = new SMSAPLog()
                            {
                                TipeRequest = 2,
                                PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                Env = environment,
                                UrlSAP = SAPDeletion.SAPUrl,
                                isError = true,
                                Messages = SAPDeletion.Reason,
                                Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                RequestNumber = Data.MATNR,
                                LogDated = DateTime.Now

                            };
                            var WorkflowLog = new SMWorkflowLog()
                            {
                                RequestNumber = "NR-" + Data.MATNR,
                                StatusWorkflow = "UnDeletion Request is Counter Some Error From SAP",
                                ModifiedBy = Email,
                                Actor = Email,
                                ModifiedDated = DateTime.Now,
                                Step = 11
                            };

                            SMWorkflowLogs.Add(WorkflowLog);
                            SMSAPLog.Add(DataSAPLog);
                            SaveChanges();

                            var Return = new GeneralContent()
                            {
                                Error = true,
                                Message = SAPDeletion.Reason

                            };
                            return Return;
                        }

                    }
                }
                else
                {
                    var ReturnL = new GeneralContent()
                    {
                        Error = false,
                        Message = "Service Not Found or Not Available Yet"

                    };
                    return ReturnL;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = "Service Error Occured : " + ex.Message + " " + ex.InnerException

                };
                return Return;
            }

        }

        public GeneralContent RejectNonRequest(RejectRequestNonRequestDTO Data, string Email)
        {
            try
            {
                if (Data.TypeRequest == "Modify Request")
                {
                    var GetData = SMSAPModifyLog.Where(es => es.ASNUM == Data.MATNR).FirstOrDefault();

                    if(GetData != null)
                    {
                        if(GetData.ModifyApprover != Email)
                        {
                            var ReturnA = new GeneralContent()
                            {
                                Error = true,
                                Code = 401,
                                Message = "You Are Not Authorized to Submit this Request."

                            };
                            return ReturnA;
                        }
                    }

                    GetData.ValuationClass = Data.ValuationClass;
                    GetData.UOM = Data.UOM;
                    GetData.ServiceDescription = Data.MaterialDescription;
                    GetData.ServiceGroup = Data.MaterialGroup;
                    GetData.WorkflowStatus = "Rejected By Buyer SCCP";
                    GetData.WorkflowStatusCode = 3;

                    var DataWorkflowLog = new SMWorkflowLog()
                    {
                        RequestNumber = "NR-" + Data.MATNR,
                        ModifiedBy = Email,
                        Actor = Email,
                        StatusWorkflow = "Rejected By Buyer SCCP",
                        ModifiedDated = DateTime.Now,
                        Reason = Data.Reason,
                        Step = 3
                    };

                    var dataDetail = new SMRequestDetail()
                    {
                        RequestNumber = Data.MATNR,
                        Purpose = Data.Purpose,
                        MaterialDescription = Data.MaterialDescription,
                        ServiceDesc = Data.MaterialDescription,
                        ServiceGroup = Data.MaterialGroup,
                        UOM = Data.UOM,
                        ValuationClass = Data.ValuationClass,
                        PurchasingGroup = Data.PurchasingGroup,
                        PlantCode = Data.PlantCode
                    };

                    var WriteSLASAPLog = new SMSLASAPLog()
                    {
                        RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                        RequestedDated = GetData.RequestedDated,
                        LastApprovedDated = DateTime.Now.Date,
                        StatusApproval = "Modify Reject",
                        RequestType = 5,
                        ProgressDated = HitungHariKerja(GetData.RequestedDated, DateTime.Now)

                    };

                    SMWorkflowLogs.Add(DataWorkflowLog);
                    SMSLASAPLog.Add(WriteSLASAPLog);

                    SMSAPModifyLog.Remove(GetData);

                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                    var EmailServices = _EmailServices.SendMail(
                        GetEmployeeName(Email),
                        environment == "Development" ? EmailReceiverDev : Data.RequestorEmail,
                        "SAP SM Rejection Notification",
                        dataDetail, 
                        null, 
                        3, 
                        Data.RequestNumber, 
                        Data.Reason, 
                        null
                        );

                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Request Has Been Rejected"

                    };
                    return Return;
                }
                else if (Data.TypeRequest == "Deletion Request" || Data.TypeRequest == "UnDeletion Request")
                {
                    var GetStatus = SMDeletionNonRequest.Where(es => es.SAPReqNo == Data.MATNR).FirstOrDefault();

                    if (GetStatus != null)
                    {
                        if (GetStatus.DeletionApprover != Email)
                        {
                            var ReturnA = new GeneralContent()
                            {
                                Error = true,
                                Code = 401,
                                Message = "You Are Not Authorized To Approve/Reject this Request."

                            };
                            return ReturnA;
                        }
                    }


                    var DataWorkflowLog = new SMWorkflowLog()
                    {
                        RequestNumber = "NR-" + Data.MATNR,
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Data.Reason,
                        Step = 103
                    };
                    var WriteSLASAPLog = new SMSLASAPLog()
                    {
                        RequestNumber = "NR-" + Data.MATNR,
                        RequestedDated = GetStatus.RequestedDated,
                        LastApprovedDated = DateTime.Now.Date,
                        ProgressDated = HitungHariKerja(GetStatus.RequestedDated, DateTime.Now)
                    };
                    if (GetStatus.WorkflowStatus == "10")
                    {
                        DataWorkflowLog.StatusWorkflow = "Deletion Request is Rejected";
                        WriteSLASAPLog.StatusApproval = "Deletion Rejected";
                        WriteSLASAPLog.RequestType = 2;
                    }
                    if (GetStatus.WorkflowStatus == "14")
                    {
                        DataWorkflowLog.StatusWorkflow = "UnDeletion Request is Rejected";
                        WriteSLASAPLog.StatusApproval = "UnDeletion Rejected";
                        WriteSLASAPLog.RequestType = 3;
                    }
                    var dataDetail = new SMRequestDetail()
                    {
                        RequestNumber = Data.MATNR,
                        Purpose = Data.Purpose,
                        MaterialDescription = Data.MaterialDescription,
                        ServiceDesc = Data.MaterialDescription,
                        ServiceGroup = Data.MaterialGroup,
                        UOM = Data.UOM,
                        ValuationClass = Data.ValuationClass,
                        PurchasingGroup = Data.PurchasingGroup,
                        PlantCode = Data.PlantCode
                    };

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                    var EmailServices = _EmailServices.SendMail(
                        GetEmployeeName(Email),
                        environment == "Development" ? EmailReceiverDev : Data.RequestorEmail, 
                        "SAP SM Rejection Notification",
                        dataDetail, 
                        null, 
                        3, 
                        Data.RequestNumber, 
                        Data.Reason, 
                        null
                        );

                    SMWorkflowLogs.Add(DataWorkflowLog);
                    SMDeletionNonRequest.Remove(GetStatus);
                    SMSLASAPLog.Add(WriteSLASAPLog);
                    SaveChanges();
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Request Has Been Rejected"

                    };
                    return Return;
                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Service Not Found or Service Is Not Available"

                    };
                    return Return;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = "Service Error Occured : " + ex.Message + " " + ex.InnerException

                };
                return Return;
            }

        }

        public GeneralContent GetAvailabilitySMNew(string Description)
        {
            try
            {
                var ListData = SMServiceNumber.Where(p => p.ASKTX.Contains(Description)).ToList();

                var Return = new GeneralContent()
                {
                    Error = false,
                    Code = 200,
                    Message = "OK",
                    ListAvailabilitySMDTO = ListData.Select(a => new App.Data.DTO.SM.AvailabilitySMDTO
                    {
                        SAPSMNo = a.ASNUM,
                        ReqDesc = a.ASKTX,
                        UOM = a.MEINS,
                        Status = a.LVORM == "" ? "ACTIVE" : "INACTIVE",
                        ServiceCode = a.MATKL,
                        ServiceDesc = a.DESCRIPTION,
                        VClassCode = a.BKLAS,
                        VClassDesc = a.BKBEZ
                    }
                    ).Distinct().ToList()
                };
                return Return;
                
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code = 500,
                    Message = ex.Message
                };
                return Return;

            }
        }

        public GeneralContent SAPModifySaveDraftReq(SAPModifyRequestDTO Entity, string Email)
        {
            try
            {
                var CheckRole = EmployeeMaster.Where(es => es.Email.Trim() == Email.Trim()).FirstOrDefault().IsRequestor ?? false;

                if (!CheckRole)
                {
                    var ReturnA = new GeneralContent()
                    {
                        Error = true,
                        Code = 401,
                        Message = "You Are Not Authorized to Submit this Request."

                    };
                    return ReturnA;
                }

                var CheckStatus = SMSAPModifyLog.Where(es => es.ASNUM == Entity.MATNR && es.WorkflowStatusCode == 0 ||
                es.ASNUM == Entity.MATNR && es.WorkflowStatusCode == 1
                ).Any();
                if (CheckStatus == true)
                {
                    var ReturnModify = new GeneralContent()
                    {
                        Error = true,
                        Message = "The Request Already Selected On Modify Request",

                    };
                    return ReturnModify;
                }

                var CheckDeletion = SMDeletionNonRequest.Where(es => es.SAPReqNo == Entity.MATNR).Any();
                if (CheckDeletion == true)
                {
                    var ReturnDeletion = new GeneralContent()
                    {
                        Error = true,
                        Message = "The Request Already Active on Deleton/Undeletion Workflow",

                    };
                    return ReturnDeletion;
                }

                var Data = new SMSAPModifyLog()
                {
                    //MarcId = Entity.MarcId,
                    ASNUM = Entity.MATNR,
                    ServiceDescription = Entity.MaterialDescription,
                    ServiceGroup = Entity.MaterialGroup,
                    //BWKEY = Entity.Plant,
                    UOM = Entity.UOM,
                    ValuationClass = Entity.ValuationClass,
                    ModifyApprover = System.Configuration.ConfigurationManager.AppSettings["SMModifyApprover"],
                    ModifyRequestor = Email,
                    ModifyReason = Entity.ModifyReason,
                    RequestedDated = DateTime.Now,
                    WorkflowStatus = "Save as Draft",
                    WorkflowStatusCode = 0

                };
                SMSAPModifyLog.Add(Data);
                SaveChanges();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",


                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException,


                };
                return Return;

            }
        }

        public GeneralContent ViewSAPModify(string Email)
        {
            try
            {
                var ViewDTO = SMSAPModifyLog.Select(es => new SAPModifyLogDTO
                {
                    //MarcId = es.ASNUM,
                    MATNR = es.ASNUM,
                    MaterialDescription = es.ServiceDescription,
                    //BWKEY = es.BWKEY,
                    ValuationClass = es.ValuationClass,
                    UOM = es.UOM,
                    ModifyApprover = es.ModifyApprover,
                    RequestedDated = es.RequestedDated,
                    MaterialGroup = es.ServiceGroup,
                    ModifyRequestor = es.ModifyRequestor,
                    ModifyReason = es.ModifyReason,
                    WorkflowStatus = es.WorkflowStatus,
                    WorkflowStatusCode = es.WorkflowStatusCode

                }).Where(es => es.ModifyRequestor == Email && es.WorkflowStatusCode == 0).AsEnumerable().
                Select(x => new ViewSAPModifyLogDTO
                {
                    //MarcId = x.MarcId,
                    MaterialGroup = x.MaterialGroup,
                    MATNR = x.MATNR,
                    MaterialDescription = x.MaterialDescription,
                    //BWKEY = x.BWKEY,
                    ValuationClass = x.ValuationClass,
                    UOM = x.UOM,
                    ModifyApprover = x.ModifyApprover,
                    RequestedDated = x.RequestedDated.ToString("dd/MM/yyyy"),
                    ModifyRequestor = x.ModifyRequestor,
                    ModifyReason = x.ModifyReason,
                    WorkflowStatus = x.WorkflowStatus,
                    WorkflowStatusCode = x.WorkflowStatusCode
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ViewSAPModify = ViewDTO


                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException,


                };
                return Return;
            }
        }

        public GeneralContent CheckValidationSAPModify(SAPModifyRequestDTO Entity)
        {
            try
            {
                var GetData = SMSAPModifyLog.Where(es => es.ASNUM == Entity.MATNR).FirstOrDefault();
                if (GetData.WorkflowStatusCode >= 1)
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Code = 400,
                        Message = "Proceed"

                    };
                    return Return;

                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Code = 200,
                        Message = "OK"

                    };
                    return Return;
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code = 500,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;

            }
        }

        public GeneralContent GetSMNonRequestDetailForEdit(string RequestNumber)
        {
            try
            {

                var GetModSMNR = SMSAPModifyLog.Where(p => p.ASNUM == RequestNumber).FirstOrDefault();

                var GetEmployee = NewGetEmployeeLogon(GetModSMNR.ModifyRequestor.Trim());

                var GetViewHeader = new SMRequestHeaderViewDTO()
                {
                    Approver = //,
                    RequestNumber = GetModSMNR.ASNUM,
                    RequestorName = GetEmployeeName(GetModSMNR.ModifyRequestor),
                    RequestDate = GetModSMNR.RequestedDated.ToString("dd MMMM yyyy"),
                    RequestorEmail = GetModSMNR.ModifyRequestor,
                    SAPSMNumber = GetModSMNR.ASNUM,
                    WorkflowStatus = GetModSMNR.WorkflowStatusCode.ToString()

                };

                var GetData = SMServiceNumber.Select(es => new SMRequestDetailDTO
                {
                    RequestNumber = es.ASNUM,
                    //ItemCategoryGroup = es.ItemCategoryGroup,
                    //PlantCode = es.PlantCode,
                    //IndustrySector = es.IndustrySector,
                    //StoredLocation = es.StoredLocation,
                    //ProdHierarchy = es.ProdHierarchy,

                    //PurchasingGroup = es.PurchasingGroup,
                    //SMType = es.SMType,
                    AuthorizationGroup = "TUS",
                    ServiceCat = "SERV",
                    //DistrChanel = es.DistrChanel,
                    UOM = es.MEINS,
                    //TaxData = es.TaxData,
                    //Extend = es.Extend,
                    //SerialNumber = es.SerialNumber,
                    //Manufacturer = es.Manufacturer,
                    //LoadingGroup = es.LoadingGrp,
                    //TransGrp = es.TransGrp,
                    //Batch = es.Batch,
                    //Availabilitys = es.Availabilitys,
                    ServiceGroup = es.MATKL,
                    ServiceGroupDesc = "",
                    //SRPType = es.SRPType,
                    //GL = es.GL,
                    //GLDesc = es.GLDesc,
                    //ExternalManufacturer = es.ExternalManufacturer,
                    //SalesOrg = es.SalesOrg,
                    //ProfitCentre = es.ProfitCentre,
                    //WarehouseNumber = es.WarehouseNumber,
                    Purpose = es.ASKTX,
                    ServiceDesc = es.DESCRIPTION,
                    ValuationClass = es.BKLAS,
                    //AcctAssmtGrpMat = es.AcctAssmtGrpMat,
                    //FileNames = es.FileNames,
                    //FileUrl = es.FileUrl,
                    AdditionalText = es.ASKTX,

                }).Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                var SrvGroupDesc = T023.Where(p => p.MATKL == GetData.ServiceGroup).FirstOrDefault();

                if (SrvGroupDesc != null)
                    GetData.ServiceGroupDesc = SrvGroupDesc.Description;

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    SMDetail = GetData,
                    DataSMHeaderView = GetViewHeader,
                    EmployeeDetail = GetEmployee.EmployeeDetail


                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent SAPSubmtiModify(SAPModifyRequestDTO Entity, string Email)
        {
            try
            {
                var GetData = SMSAPModifyLog.Where(es => es.ASNUM == Entity.MATNR && es.ModifyRequestor == Email).FirstOrDefault();

                if(GetData == null)
                {
                    var ReturnA = new GeneralContent()
                    {
                        Error = true,
                        Code = 401,
                        Message = "You Are Not Authorized to Submit this Request."

                    };
                    return ReturnA;
                }

                GetData.UOM = Entity.UOM;
                GetData.ServiceDescription = Entity.MaterialDescription;
                GetData.ServiceGroup = Entity.MaterialGroup;
                GetData.ValuationClass = Entity.ValuationClass;
                GetData.WorkflowStatus = "Waiting For Approval Buyer SCCP";
                GetData.WorkflowStatusCode = 2;

                var WorkflowLog = new SMWorkflowLog()
                {
                    ModifiedDated = DateTime.Now,
                    Actor = GetData.ModifyRequestor,
                    StatusWorkflow = "Submit SAP Modify Request To Buyer SCCP",
                    Reason = Entity.ModifyReason,
                    ModifiedBy = Email,
                    RequestNumber = "NR-" + Entity.MATNR,
                    Step = 1
                };

                var WorkflowLog2 = new SMWorkflowLog()
                {
                    ModifiedDated = DateTime.Now,
                    Actor = GetData.ModifyRequestor,
                    StatusWorkflow = "Waiting For Approval Buyer SCCP",
                    Reason = Entity.ModifyReason,
                    RequestNumber = "NR-" + Entity.MATNR,
                    ModifiedBy = Email,
                    Step = 2
                };

                SMWorkflowLogs.Add(WorkflowLog);
                SMWorkflowLogs.Add(WorkflowLog2);
                Entry(GetData).State = EntityState.Modified;

                SaveChanges();

                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                string approverSMNR = System.Configuration.ConfigurationManager.AppSettings["SMModifyApprover"];

                SMRequestDetail SMNRForEmail = new SMRequestDetail()
                {
                    RequestNumber = Entity.MATNR,
                    Purpose = Entity.ModifyReason,
                    MaterialDescription = Entity.MaterialDescription,
                    UOM = Entity.UOM,
                    ValuationClass = Entity.ValuationClass,
                    GL = String.Empty
                };

                var EmailServices = _EmailServices.SendMail(
                    GetEmployeeName(GetData.ModifyRequestor),
                    environment == "Development" ? EmailReceiverDev : approverSMNR,
                    "New SAP SM Modify Request",
                    SMNRForEmail, 
                    "", 
                    28,
                    "- (Non-Request)",
                    null,
                    Entity.MATNR
                   );

                var Return = new GeneralContent()
                {
                    Error = false,
                    Code = 200,
                    Message = "Request Has Been Submitted"

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code = 500,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent UpdateServiceGroup(RequestSMNonTrading Entity, string Email)
        {
            try
            {
                var GR_SMForApprover = GetSMRequestForApprover(Email);
                var ListSMForApprover = GR_SMForApprover.ListSMHeaderView;
                var isAuthorizedForApproval = ListSMForApprover.Where(p => p.RequestNumber == Entity.RequestNumber).Any();

                if (!isAuthorizedForApproval)
                {
                    var ReturnX = new Data.Domain.ESM.GeneralContent()
                    {
                        Error = true,
                        Message = "You Are Not Authorized To Perform This Action!"
                    };
                    return ReturnX;
                }

                var GetHeader = SMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetDetail = SMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();


                if (
                    Entity.ServiceGroups == GetDetail.ServiceGroup
                    && Entity.ValuationClass == GetDetail.ValuationClass
                    )
                {
                    var ReturnY = new Data.Domain.ESM.GeneralContent()
                    {
                        Error = true,
                        Message = "The Service Group And/Or Valuation Class Are/Is The Same As Before!"
                    };
                    return ReturnY;
                }

                
                var getNewApprover = GetApproverSM(Entity.ServiceGroups, Entity.ValuationClass);
                if(getNewApprover != null)
                {
                    var NewApprover = getNewApprover.CEG + "," + getNewApprover.SourcingLead + "," + getNewApprover.BuyerSCCP;
                    GetHeader.Approver = NewApprover;
                }
                else
                {
                    var ReturnZ = new Data.Domain.ESM.GeneralContent()
                    {
                        Error = true,
                        Message = "Approvers For This Request Does Not Exist."
                    };
                    return ReturnZ;
                }

                GetDetail.ServiceGroup = Entity.ServiceGroups;
                GetHeader.StatusWorkflow = "02";
                GetHeader.ModifiedBy = Email;
                GetHeader.ModifyDated = DateTime.Now;

                GetDetail.RequestNumber = Entity.RequestNumber;
                GetDetail.PlantCode = Entity.PlantCode;
                GetDetail.PurchasingGroup = Entity.PurchasingGroup;
                GetDetail.IndustrySector = Entity.IndustrySector;
                GetDetail.ServiceCat = Entity.ServiceCategory;
                GetDetail.UOM = Entity.UOM;
                GetDetail.GL = Entity.GL;
                GetDetail.GLDesc = Entity.GLDesc;
                GetDetail.Purpose = Entity.Purpose;

                GetDetail.ServiceDesc = Entity.ServiceDescription;
                GetDetail.MaterialDescription = Entity.ServiceDescription;
                GetDetail.ValuationClass = Entity.ValuationClass;
                GetDetail.AdditionalText = Entity.AdditionalText;
                GetHeader.RequestDate = DateTime.Now;

                var DataWorkflowLog = new SMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    StatusWorkflow = "Service Group Have Been Changed",
                    Reason = Entity.Reason,
                    ModifiedDated = DateTime.Now,
                    ModifiedBy = Email,
                    Step = 2
                };

                var DataWorkflowLog2 = new SMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    StatusWorkflow = "Waiting For CEG Approval",
                    Reason = Entity.Reason,
                    ModifiedDated = DateTime.Now,
                    ModifiedBy = GetHeader.Approver.Split(',')[0].ToString().Trim(),
                    Step = 2
                };

                SMWorkflowLogs.Add(DataWorkflowLog);
                SMWorkflowLogs.Add(DataWorkflowLog2);

                Entry(GetHeader).State = EntityState.Modified;
                Entry(GetDetail).State = EntityState.Modified;
                SaveChanges();

                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                _EmailServices.SendMail(
                        Entity.RequestorEmail,
                        environment == "Development" ? EmailReceiverDev : GetHeader.Approver.Split(',')[0].ToString().Trim(),
                        "SM Request Need Approval",
                        GetDetail, 
                        "", 
                        28, 
                        GetDetail.RequestNumber, 
                        null, 
                        null
                    );

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "Service Group and Other Details Has Been Changed",

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException,


                };
                return Return;
            }
        }

        public GeneralContent SLALogicCreateNew(string RequestNumber)
        {
            try
            {
                var ReqDated = SMWorkflowLogs.Where(es => es.RequestNumber == RequestNumber && es.Step == 1).FirstOrDefault().ModifiedDated;
                var LastDated = SMWorkflowLogs.Where(es => es.RequestNumber == RequestNumber && es.Step == 9).FirstOrDefault().ModifiedDated;
                var ProgressDated = HitungHariKerja(ReqDated, LastDated);
                var DataSLA = new SLACreateNew()
                {
                    ReqDated = ReqDated.ToString("dd/MMMM/yyyy hh:mm:ss"),
                    LastDated = LastDated.ToString("dd/MMMM/yyyy hh:mm:ss"),
                    Progress = ProgressDated
                };

                var Returns = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    SLACreate = DataSLA


                };
                return Returns;
            }
            catch (Exception ex)
            {
                var Returns = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message

                };
                return Returns;
            }
        }

        public GeneralContent SLAView(string requestnumber)
        {
            try
            {
                var dataSLADeletion = new List<SLALogDatedViewDTO>();
                var dataSLAUnDeletion = new List<SLALogDatedViewDTO>();
                var dataSLAModify = new List<SLALogDatedViewDTO>();

                var GetSLADeletion = SMSLALogDated
                    .Where(es => es.RequestNumber == requestnumber && es.RequestType == 11).ToList();


                foreach (var x in GetSLADeletion)
                {
                    var data = new SLALogDatedViewDTO();
                    data.SLAId = x.SLAId;
                    data.RequestNumber = x.RequestNumber;
                    data.RequestedDated = x.RequestedDated.Value.ToString();
                    data.LastApprovalDated = x.LastApprovalDated.Value.ToString();
                    data.ProgressDated = HitungHariKerja(x.RequestedDated.Value, x.LastApprovalDated.Value);
                    dataSLADeletion.Add(data);

                }

                var GetSLAUnDeletion = SMSLALogDated
                 .Where(es => 
                    es.RequestNumber == requestnumber 
                    && es.RequestType == 15)
                 .ToList();

                foreach (var x in GetSLAUnDeletion)
                {
                    var data = new SLALogDatedViewDTO();
                    data.SLAId = x.SLAId;

                    data.RequestNumber = x.RequestNumber;
                    data.RequestedDated = x.RequestedDated.Value.ToString();
                    data.LastApprovalDated = x.LastApprovalDated.Value.ToString();
                    data.ProgressDated = HitungHariKerja(x.RequestedDated.Value, x.LastApprovalDated.Value);
                    dataSLAUnDeletion.Add(data);

                }

                var GetSLAModify = SMSLALogDated
                    .Where(es => 
                        es.RequestNumber == requestnumber 
                        && es.RequestType == 19 
                        || es.RequestNumber == requestnumber 
                        && es.RequestType == 20
                    ).ToList();

                foreach (var x in GetSLAModify)
                {
                    var data = new SLALogDatedViewDTO();
                    data.SLAId = x.SLAId;
                    data.RequestType = x.RequestType;
                    data.RequestNumber = x.RequestNumber;
                    data.StatusApproval = KeteranganApproval(x.RequestType);
                    data.RequestedDated = x.RequestedDated.Value.ToString();
                    data.LastApprovalDated = x.LastApprovalDated.Value.ToString();
                    data.ProgressDated = HitungHariKerja(x.RequestedDated.Value, x.LastApprovalDated.Value);
                    dataSLAModify.Add(data);

                }

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    SLADeletionView = dataSLADeletion,
                    SLAUnDeletionView = dataSLAUnDeletion,
                    SLAModifyView = dataSLAModify

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public string KeteranganApproval(long number)
        {
            if (number == 19)
            {
                return "Reject";
            }
            else
            {
                return "Approve";
            }
        }

        public GeneralContent SAPModifyRemoveDraft(string MATNR)
        {
            try
            {
                var CheckData = SMSAPModifyLog.Where(es => es.ASNUM == MATNR).FirstOrDefault();
                if (CheckData.WorkflowStatusCode == 0)
                {
                    SMSAPModifyLog.Remove(CheckData);
                    SaveChanges();

                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;
                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Message = "The Request Cannot Be Deleted, Because It Already Proceed To Another Active Workflow"

                    };
                    return Return;
                }

            }
            catch (Exception EX)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = EX.Message + " " + EX.InnerException,

                };
                return Return;
            }
        }

        public GeneralContent GETSAPSLALog(RequestSAPSLA Entity)
        {
            try
            {
                var ListSLAModify = SMSLASAPLog.Select(es => new SLASAPLogDTO
                {
                    SLASAPId = es.SLASAPId,
                    RequestNumber = es.RequestNumber,
                    RequestedDated = es.RequestedDated,
                    LastApprovedDated = es.LastApprovedDated,
                    StatusApproval = es.StatusApproval,
                    RequestType = es.RequestType,
                    ProgressDated = es.ProgressDated
                }).Where(es => 
                    es.RequestType == 5 
                    && es.RequestNumber == Entity.MATNR).AsEnumerable().
                Select(x => new ViewSLASAPLogDTO
                {
                    SLASAPId = x.SLASAPId,
                    RequestNumber = x.RequestNumber,
                    RequestedDated = x.RequestedDated.ToString(),
                    LastApprovedDated = x.LastApprovedDated.ToString(),
                    StatusApproval = x.StatusApproval,
                    RequestType = x.RequestType,
                    ProgressDated = x.ProgressDated

                }).ToList();

                var ListSLADeletion = SMSLASAPLog.Select(es => new SLASAPLogDTO
                {
                    SLASAPId = es.SLASAPId,
                    RequestNumber = es.RequestNumber,
                    RequestedDated = es.RequestedDated,
                    LastApprovedDated = es.LastApprovedDated,
                    StatusApproval = es.StatusApproval,
                    RequestType = es.RequestType,
                    ProgressDated = es.ProgressDated
                }).Where(es => 
                    es.RequestType == 2 
                    && es.RequestNumber == Entity.MATNR).AsEnumerable().
                Select(x => new ViewSLASAPLogDTO
                {
                    SLASAPId = x.SLASAPId,
                    RequestNumber = x.RequestNumber,
                    RequestedDated = x.RequestedDated.ToString(),
                    LastApprovedDated = x.LastApprovedDated.ToString(),
                    StatusApproval = x.StatusApproval,
                    RequestType = x.RequestType,
                    ProgressDated = x.ProgressDated

                }).ToList();

                var ListSLAUnDeletion = SMSLASAPLog.Select(es => new SLASAPLogDTO
                {
                    SLASAPId = es.SLASAPId,
                    RequestNumber = es.RequestNumber,
                    RequestedDated = es.RequestedDated,
                    LastApprovedDated = es.LastApprovedDated,
                    StatusApproval = es.StatusApproval,
                    RequestType = es.RequestType,
                    ProgressDated = es.ProgressDated
                }).Where(es => 
                    es.RequestType == 3 
                    && es.RequestNumber == Entity.MATNR).AsEnumerable().
                Select(x => new ViewSLASAPLogDTO
                {
                    SLASAPId = x.SLASAPId,
                    RequestNumber = x.RequestNumber,
                    RequestedDated = x.RequestedDated.ToString(),
                    LastApprovedDated = x.LastApprovedDated.ToString(),
                    StatusApproval = x.StatusApproval,
                    RequestType = x.RequestType,
                    ProgressDated = x.ProgressDated

                }).ToList();

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListViewSLASAPModify = ListSLAModify,
                    ListViewSLASAPDeletion = ListSLADeletion,
                    ListViewSLASAPUndeletion = ListSLAUnDeletion

                };
                return Return;

            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = "Service Error Occured : " + ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
    }
}
