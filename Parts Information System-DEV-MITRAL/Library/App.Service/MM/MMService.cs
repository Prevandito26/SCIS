using App.Data;
using App.Data.BodyRequest;
using App.Data.Domain;
using App.Data.Domain.MM;
using App.Data.Domain.POST;
using App.Data.DTO.MM;
using App.Service.EMP;
using NPOI.OpenXmlFormats.Shared;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.ModelBinding;
using App.Data.MMConfig;
using MMWorkflowConfig = App.Data.MMConfig.MMWorkflowConfig;
using Spire.Pdf.Exporting.XPS.Schema;
using Microsoft.SqlServer.Server;
using System.IO;
using Path = System.IO.Path;
using System.Web.UI.WebControls;
using App.Data.Domain.EMCS;
using System.Web;
using static System.Net.WebRequestMethods;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using NPOI.POIFS.FileSystem;
using NPOI.SS.Formula.Functions;
using App.Service.PR;
using App.Data.DTO;
using App.Data.DTO.MM.MMRequestDTO;
using DocumentFormat.OpenXml.Vml.Office;
using System.Web.Mvc;
using ESMGeneralContent = App.Data.Domain.ESM.GeneralContent;

namespace App.Service.MM
{
    public class MMService : MMContext
    {
        HelperAPI APIHelper = new HelperAPI();
        EMPService EmployeeService = new EMPService();
        MMWorkflowConfig _WorkflowStatus = new MMWorkflowConfig();
        EmailService _EmailServices = new EmailService();
        ExcelHelper _ExcelHelper = new ExcelHelper();

        string EmailReceiverDev = System.Configuration.ConfigurationManager.AppSettings["MMCounterEmailDev"];
        string MMAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        string MMModifyApprover = System.Configuration.ConfigurationManager.AppSettings["MMModifyApprover"];
        string MMDeletionApprover = System.Configuration.ConfigurationManager.AppSettings["MMDeletionApprover"];

        public GeneralContent GetID()
        {
           
            try
            {
                int RowID = 0;
                string Campuran = "";
                var GetMaxID = MMRequestHeader.Select(es => es.RequestNumber).Count();
                if (GetMaxID > 0)
                {
                    RowID = GetMaxID + 1;
                }
                else
                {
                    RowID = 1;
                }
                var RowLength = RowID.ToString().Length;
                var GetDate = DateTime.Now.Date.ToString("yy");
                var DataMMRequestHeader = new MMRequestHeader();
                
                if (RowLength == 1)
                {
                    DataMMRequestHeader.RequestNumber = GetDate + "0000" + RowID;
                }
                if (RowLength == 2)
                {
                    DataMMRequestHeader.RequestNumber = GetDate + "000" + RowID;
                }
                if (RowLength == 3)
                {
                    DataMMRequestHeader.RequestNumber = GetDate + "00" + RowID;
                }
                if (RowLength == 4)
                {
                    DataMMRequestHeader.RequestNumber = GetDate + "0" + RowID;
                }
                if (RowLength > 4)
                {
                    DataMMRequestHeader.RequestNumber = GetDate + RowID;
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    RequestNumber = DataMMRequestHeader.RequestNumber


                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message+" "+ex.InnerException,
                   

                };
                return Return;
            }
            }

        public GeneralContent UpdateMaterialGroup(string RequestNumber, string MaterialGroup, string Reason, string Email)
        {
            try
            {
                var GetHeader = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                var GetDetail= MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                var getNewApprover = MMWorkflowConfig.Where(es => es.MaterialGroup == MaterialGroup).FirstOrDefault();
                var NewApprover = getNewApprover.CEG + "," + getNewApprover.SourcingLead + "," + getNewApprover.BuyerSCCP;
                GetHeader.Approver = NewApprover;
                GetDetail.MaterialGroup = MaterialGroup;
                GetHeader.StatusWorkflow = "02";
                GetHeader.ModifiedBy = Email;
                GetHeader.ModifyDated = DateTime.Now;

                var DataWorkflowLog = new MMWorkflowLog()
                {
                    RequestNumber = RequestNumber,
                    StatusWorkflow="Material Group Have Been Changed",
                    Reason=Reason,
                    ModifiedDated=DateTime.Now,
                    ModifiedBy=Email,
                    Step=2
                };
                var DataWorkflowLog2 = new MMWorkflowLog()
                {
                    RequestNumber = RequestNumber,
                    StatusWorkflow = "Waiting For Approval CEG",
                    Reason = Reason,
                    ModifiedDated = DateTime.Now,
                    ModifiedBy = Email,
                    Step = 2
                };
                MMWorkflowLog.Add(DataWorkflowLog);
                MMWorkflowLog.Add(DataWorkflowLog2);

                Entry(GetHeader).State = EntityState.Modified;
                Entry(GetDetail).State = EntityState.Modified;

                SaveChanges();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "Material Group Have Been Changed",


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

        public GeneralContent SAPModifyRemoveDraft(string MATNR, string BWKEY)
        {
            try
            {
                var CheckData = SAPModifyLog.Where(es => es.MATNR == MATNR && es.BWKEY == BWKEY).FirstOrDefault();
                if(CheckData.WorkflowStatusCode==0)
                {
                    SAPModifyLog.Remove(CheckData);//sD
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
                        Message ="The Request Cannot Be Deleted, Because It Already Proceed To Another Active Workflow"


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
                public GeneralContent ViewSAPModify(string Email)
        {
            try
            {
                var ViewDTO = SAPModifyLog.Select(es => new SAPModifyLogDTO
                {
                    MarcId = es.MarcId,
                    MATNR = es.MATNR,
                    MaterialDescription = es.MaterialDescription,
                    BWKEY = es.BWKEY,
                    ValuationClass = es.ValuationClass,
                    UOM = es.UOM,
                    ModifyApprover = es.ModifyApprover,
                    RequestedDated = es.RequestedDated,
                    MaterialGroup=es.MaterialGroup,
                    ModifyRequestor = es.ModifyRequestor,
                    ModifyReason = es.ModifyReason,
                    WorkflowStatus = es.WorkflowStatus,
                    WorkflowStatusCode = es.WorkflowStatusCode

                }).Where(es => es.ModifyRequestor == Email).AsEnumerable().
                Select(x => new ViewSAPModifyLogDTO
                {
                    MarcId=x.MarcId,
                    MaterialGroup=x.MaterialGroup,
                    MATNR=x.MATNR,
                    MaterialDescription = x.MaterialDescription,
                    BWKEY = x.BWKEY,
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
                    ViewSAPModify=ViewDTO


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
        public GeneralContent ViewSAPModify2(string Email)
        {
            try
            {
                var ViewDTO = SAPModifyLog.Select(es => new SAPModifyLogDTO
                {
                    MarcId = es.MarcId,
                    MATNR = es.MATNR,
                    MaterialDescription = es.MaterialDescription,
                    BWKEY = es.BWKEY,
                    ValuationClass = es.ValuationClass,
                    UOM = es.UOM,
                    ModifyApprover = es.ModifyApprover,
                    RequestedDated = es.RequestedDated,
                    MaterialGroup = es.MaterialGroup,
                    ModifyRequestor = es.ModifyRequestor,
                    ModifyReason = es.ModifyReason,
                    WorkflowStatus = es.WorkflowStatus,
                    WorkflowStatusCode = es.WorkflowStatusCode

                }).Where(es => es.ModifyRequestor == Email).AsEnumerable().
                Select(x => new ViewSAPModifyLogDTO
                {
                    MarcId = x.MarcId,
                    MaterialGroup = x.MaterialGroup,
                    MATNR = x.MATNR,
                    MaterialDescription = x.MaterialDescription,
                    BWKEY = x.BWKEY,
                    ValuationClass = x.ValuationClass,
                    UOM = x.UOM,
                    ModifyApprover = x.ModifyApprover,
                    //RequestedDated = String.IsNullOrEmpty(x.RequestedDated.ToString()) ? null:x.RequestedDated.ToString("dd/MMMM/yyyy"),
                    RequestedDated =  x.RequestedDated.ToString("dd/MMMM/yyyy"),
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
        public GeneralContent SAPModifySaveDraftReq(SAPModifyRequestDTO Entity,string Email)
        {
            try
            {

                var CheckStatus = SAPModifyLog.Where(es => es.MATNR == Entity.MATNR && es.BWKEY == Entity.Plant && es.WorkflowStatusCode==0 ||
                es.MATNR == Entity.MATNR && es.BWKEY == Entity.Plant && es.WorkflowStatusCode == 1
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

                var CheckExtend = SAPExtendLogxs.Where(es => es.BWKEY == Entity.Plant && es.MATNR == Entity.MATNR).Any();
                if(CheckExtend==true)
                {
                    var ReturnExtend = new GeneralContent()
                    {
                        Error = true,
                        Message = "The Request Already Active on Extend Workflow",


                    };
                    return ReturnExtend;
                }

                var CheckDeletion = MMDeletionNonRequest.Where(es => es.Plant == Entity.Plant && es.RequestNumber == Entity.MATNR).Any();
                if (CheckDeletion== true)
                {
                    var ReturnDeletion= new GeneralContent()
                    {
                        Error = true,
                        Message = "The Request Already Active on Deleton/Undeletion Workflow",


                    };
                    return ReturnDeletion;
                }

                var Data = new SAPModifyLog()
                {
                    MarcId=Entity.MarcId,
                    MATNR=Entity.MATNR,
                    MaterialDescription=Entity.MaterialDescription,
                    MaterialGroup=Entity.MaterialGroup,
                    BWKEY=Entity.Plant,
                    UOM=Entity.UOM,
                    ValuationClass=Entity.ValuationClass,
                    ModifyApprover = System.Configuration.ConfigurationManager.AppSettings["MMModifyApprover"],
                    ModifyRequestor=Email,
                    ModifyReason=Entity.ModifyReason ,
                    RequestedDated=DateTime.Now,
                    WorkflowStatus="Save as Draft",
                    WorkflowStatusCode=0
                    
                };
                SAPModifyLog.Add(Data);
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
                public GeneralContent GetMaterialList(string ExistingCode)
        {
            try
            {
                var Data = MMWorkflowConfig.Select(es => new MMHierarkiApproval
                {
                    MaterialGroup=es.MaterialGroup,
                    CEG=es.CEG,
                    SourcingLead=es.SourcingLead,
                    EmailSourcing=es.EmailSourcing,
                    Descriptions=es.Descriptions,
                    BuyerSCCP=es.BuyerSCCP
                }).Where(es=>es.MaterialGroup!=ExistingCode).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message="OK",
                    ListMMGroup=Data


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

                public GeneralContent GetSKAT()
        {
            try
            {
                var GetData = SKAT.Select(es => new SKATDTO
                {
                    Id = es.Id,
                    SAKNR = es.SAKNR,
                    MCOD1 = es.MCOD1,
                    KTOPL=es.KTOPL
                }
                ).Where(es => es.KTOPL == "TUCA").ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListSKAT = GetData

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

        public GeneralContent GetGLFromValuation(string BKLAS)
        {
            try
            {
                var GetData = VCGL.Select(es => new MMVCGLDTO
                {
                    Id = es.Id,
                    SAKNR = es.SAKNR,
                    BKLAS = es.BKLAS,
                    BSART = es.BSART,
                    Descriptions=SKAT.Where(x=>x.SAKNR==es.SAKNR).FirstOrDefault().MCOD1
                }
                ).Where(es => es.SAKNR !="" && es.BKLAS==BKLAS).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ViewListVCGL = GetData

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

        public GeneralContent GetT025T()
        {
            try
            {
                var GetData = T025T.Select(es => new T025TDTO
                {
                    Id=es.Id,
                    BKLAS=es.BKLAS,
                    BKBEZ=es.BKBEZ
                }
                ).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT025T=GetData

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

                if (Entity.Files.ContentLength > 0 )
                {


                    var GetExt = Path.GetExtension(Entity.Files.FileName).ToLower();

                    if (GetExt == ".pdf" || GetExt == ".docx" || GetExt == ".doc" || GetExt == ".png" || GetExt == ".jpg"
                        ||GetExt==".jpeg"
                        || GetExt == ".xlsx" || GetExt == ".xls")
                    {


                        var FileSize = Entity.Files.ContentLength;
                        if(FileSize>2* 1048576)
                        {
                            var Returnq = new GeneralContent()
                            {
                                Error = true,
                                Code=400,
                                Message = "Filesize of Uploaded File is too Large. The Maximum File Size is 2MB " + FileSize


                            };
                            return Returnq;

                        }

                        string filename = Path.GetFileName(Entity.Files.FileName);
                        var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                        string filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Upload/MM"), filename);

                        if (System.IO.File.Exists(filePath))
                        {
                            var Returnq = new GeneralContent()
                            {
                                Error = true,
                                Code = 400,
                                Message = "A File With The Name "+Entity.Files.FileName + "Already Exist"


                            };
                            return Returnq;
                        }

                        else
                        {
                            Entity.Files.SaveAs(filePath);
                            var GetData = MMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                            GetData.FileNames = filename;
                            GetData.FileUrl = x + "/Upload/MM/" + filename;
                            Entry(GetData).State = EntityState.Modified;
                            SaveChanges();
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Code=200,
                                Message = "OK",
                                Files = new FileContent()
                                {
                                    FileName = filename,
                                    Urls = filePath
                                }

                            };
                            return Return;
                        }

                    }
                    else
                    {
                        var Return = new GeneralContent()
                        {
                            Error = true,
                            Code = 400,
                            Message = "The Extention File Is Not Accepted"


                        };
                        return Return;
                    }
                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Code = 400,
                        Message = "You Must Select and Upload The File, Can Not Be Empty"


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
        public GeneralContent CreateMMNonTrading(RequestMMNonTrading Entity)
        {
            try
            {
                if (Entity.Files == null)
                {
                    var Returnx = new GeneralContent()
                    {
                        Error = true,
                        Code=400,
                        Message = "Attachment is Mandatory"


                    };
                    return Returnx;
                }

                else
                {
                    var GetExt = Path.GetExtension(Entity.Files.FileName).ToLower();
                    if (GetExt == ".pdf" || GetExt == ".docx" || GetExt == ".doc" || GetExt == ".png" || GetExt == ".jpg"
                         || GetExt == ".jpeg"
                         || GetExt == ".xlsx" || GetExt == ".xls")
                    {


                        var FileSize = Entity.Files.ContentLength;

                        if (FileSize > 2 * 1048576)
                        {
                            var Returnq = new GeneralContent()
                            {
                                Error = true,
                                Code=400,
                                Message = "Filesize of Uploaded File is too Large. The Maximum File Size is 2MB "


                            };
                            return Returnq;

                        }



                        var DataMMRequestHeader = new MMRequestHeader()
                        {
                            RequestNumber = GetID().RequestNumber,
                            RequestDate = DateTime.Now,
                            RequestorName = Entity.RequestorName,
                            RequestorEmail = Entity.RequestorEmail,
                            StatusWorkflow = "02",
                            IsDeleted = false,
                            ModifyDated = DateTime.Now,
                            ModifiedBy = null,
                            JenisMM = "Non Trading",
                            Approver=Entity.PICApprover
                            
                        };

                        var DataMMRequestDetail = new MMRequestDetail()
                        {
                            RequestNumber = DataMMRequestHeader.RequestNumber,
                            PlantCode = Entity.PlantCode,
                            MaterialCategory = Entity.MaterialCategory,
                            PurchasingGroup = Entity.PurchasingGroup,
                            MMType = Entity.MMType,
                            UOM = Entity.UOM,

                            MaterialGroup = Entity.MaterialGroups,
                            GL = Entity.GL,
                            GLDesc = Entity.GLDesc,
                            IndustrySector = Entity.IndustrySector,
                            Purpose = Entity.Purpose,
                            MaterialDescription = Entity.MaterialDescription,
                            AdditionalMatDesc = Entity.AdditionalMMDesc,
                            ValuationClass = Entity.ValuationClass,
                        };

                        string filename = Path.GetFileName(Entity.Files.FileName);
                        string filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Upload/MM"), filename);


                        if (System.IO.File.Exists(filePath))
                        {
                            var Returnq = new GeneralContent()
                            {
                                Error = true,
                                Code=400,
                                Message = "A File With The Name "+Entity.Files.FileName + "Already Exist"


                            };
                            return Returnq;
                        }

                        Entity.Files.SaveAs(filePath);
                        var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                        DataMMRequestDetail.FileNames = filename;
                        DataMMRequestDetail.FileUrl = x + "/Upload/MM/" + filename;

                       
                       
                    


                        var DataMMWorkflowLogOne = new MMWorkflowLog()
                        {
                            RequestNumber = DataMMRequestHeader.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.MMWorkflowStepOne(),
                            ModifiedBy = DataMMRequestHeader.RequestorEmail,
                            ModifiedDated = DateTime.Now,
                            Actor=DataMMRequestHeader.RequestorEmail,
                            WorkflowRole = Entity.WorkflowRole,
                            Step = 1

                        };
                      
                        var PICCEG = Entity.PICApprover.Split(',')[0];

                        var DataMMWorkflowLogTwo = new MMWorkflowLog()
                        {
                            RequestNumber = DataMMRequestHeader.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.MMWorkflowStepTwo(),
                            ModifiedBy = DataMMRequestHeader.RequestorEmail,
                            Actor=PICCEG,
                            ModifiedDated = DateTime.Now,
                            WorkflowRole = Entity.WorkflowRole,
                            Step = 2

                        };

                        // var CreateMMSAP = APIHelper.SAPConnectionMM();
                        // DataMMRequestHeader.MMNumber = CreateMMSAP.DataAPI.ROW.MATNR;
                        MMRequestHeader.Add(DataMMRequestHeader);
                        MMRequestDetail.Add(DataMMRequestDetail);
                        MMWorkflowLog.Add(DataMMWorkflowLogOne);
                        MMWorkflowLog.Add(DataMMWorkflowLogTwo);

                        SaveChanges();
                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                        if (environment == "Development")
                        {
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Code=200,
                                Message = "OK"

                            };
                            return Return;
                        }
                        else
                        {
                            var Email = _EmailServices.EmailSender(Entity.RequestorEmail, PICCEG.Trim(),
                              "New SAP MM/SM Request Need Approval",
                                DataMMRequestDetail, "", 2, DataMMRequestHeader.RequestNumber, null, null);
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Code=200,
                                Message = "OK",
                                EmailNotification=Email.EmailNotification

                            };
                            return Return;

                        }


                     
                    }
                    else
                    {
                        var Return = new GeneralContent()
                        {
                            Error = true,
                            Code=400,
                            Message = "Your File is Againts Our Policy",
                         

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
                    Code=500,
                    Message ="File Must Be Uploadded Or Service Error Occured " + ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }


        public GeneralContent CreateMMTradingNewVer(RequestMMTrading Entity)
        {
            try
            {
                var CheckDataExist = MMRequestHeader.Where(es => es.MMNumber.Contains(Entity.ManufacturerPartNumber)).Any();
                if(CheckDataExist==true)
                {
                    var Returnx = new GeneralContent()
                    {
                        Error = true,
                        Code = 400,
                        Message = "Manufacturer Part Number with Number Inserted Already Exists!"


                    };
                    return Returnx;
                }

                if (Entity.Files == null)
                {
                    var Returnx = new GeneralContent()
                    {
                        Error = true,
                        Code = 400,
                        Message = "Attachment is Mandatory"


                    };
                    return Returnx;
                }

                else
                {
                    var GetExt = Path.GetExtension(Entity.Files.FileName).ToLower();
                    if (GetExt == ".pdf" || GetExt == ".docx" || GetExt == ".doc" || GetExt == ".png" || GetExt == ".jpg"
                         || GetExt == ".jpeg"
                         || GetExt == ".xlsx" || GetExt == ".xls")
                    {


                        var FileSize = Entity.Files.ContentLength;

                        if (FileSize > 2 * 1048576)
                        {
                            var Returnq = new GeneralContent()
                            {
                                Error = true,
                                Code = 400,
                                Message = "Filesize of Uploaded File is too Large. The Maximum File Size is 2MB "


                            };
                            return Returnq;

                        }



                        var DataMMRequestHeader = new MMRequestHeader()
                        {
                            RequestNumber = GetID().RequestNumber,
                            RequestDate = DateTime.Now,
                            RequestorName = Entity.RequestorName,
                            RequestorEmail = Entity.RequestorEmail,
                            StatusWorkflow = "02",
                            IsDeleted = false,
                            ModifyDated = DateTime.Now,
                            ModifiedBy = null,
                            JenisMM = "Trading"
                        };

                        var DataMMRequestDetail = new MMRequestDetail()
                        {
                            RequestNumber = DataMMRequestHeader.RequestNumber,
                            MaterialCategory = Entity.MaterialCategory,
                            PlantCode = Entity.PlantCode,
                            PurchasingGroup = Entity.Purchasing,
                            MMType = Entity.MMType,
                            UOM = Entity.UOM,
                            MaterialGroup = Entity.MaterialGroups,
                            Purpose = Entity.Purpose,
                            MaterialDescription = Entity.MaterialDescription,
                            ValuationClass = Entity.ValuationClass,
                            AcctAssmtGrpMat = Entity.AccAssmtGrpMat,
                            IndustrySector = Entity.IndustrySector,
                            MRPType = Entity.MRPType,
                            ItemCategoryGroup = Entity.ItemCategoryGroup,
                            ProdHierarchy = Entity.ProdHierarchy,
                            SerialNumber = Entity.SerialNumber,
                            ProfitCentre = Entity.ProfitCentre,
                            Manufacturer = Entity.ManufacturerPartNumber,
                            ExternalManufacturer = Entity.ExternalManufacturer,
                            SalesOrg = Entity.SalesOrg,
                            TaxData = Entity.Tax,
                            TransGrp = Entity.TransGrp,
                            LoadingGrp = Entity.LoadingGrp,
                            DistrChanel = Entity.DistrChanel,
                            Availabilitys = Entity.Availability,
                            WarehouseNumber = Entity.WarehouseNumber,
                            FileUrl = null,
                            FileNames = null

                        };


                        string filename = Path.GetFileName(Entity.Files.FileName);
                        string filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Upload/MM"), filename);


                        if (System.IO.File.Exists(filePath))
                        {
                            var Returnq = new GeneralContent()
                            {
                                Error = true,
                                Code = 400,
                                Message = "A File With The Name " + Entity.Files.FileName + "Already Exist"


                            };
                            return Returnq;
                        }

                        Entity.Files.SaveAs(filePath);
                        var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                        DataMMRequestDetail.FileNames = filename;
                        DataMMRequestDetail.FileUrl = x + "/Upload/MM/" + filename;

                        var GetApprover = MMWorkflowConfig.Where(es => es.MaterialGroup == DataMMRequestDetail.MaterialGroup).FirstOrDefault();
                        DataMMRequestHeader.Approver = GetApprover.CEG + "," + " " + GetApprover.SourcingLead.Trim() + "," + " " + GetApprover.BuyerSCCP.Trim();


                        var DataMMWorkflowLogOne = new MMWorkflowLog()
                        {
                            RequestNumber = DataMMRequestHeader.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.MMWorkflowStepOne(),
                            ModifiedBy = DataMMRequestHeader.RequestorEmail,
                            ModifiedDated = DateTime.Now,
                            Actor = DataMMRequestHeader.RequestorEmail,
                            WorkflowRole = Entity.WorkflowRole,
                            Step = 1

                        };
                        var DataMMWorkflowLogTwo = new MMWorkflowLog()
                        {
                            RequestNumber = DataMMRequestHeader.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.MMWorkflowStepTwo(),
                            ModifiedBy = DataMMRequestHeader.RequestorEmail,
                            Actor = GetApprover.CEG,
                            ModifiedDated = DateTime.Now,
                            WorkflowRole = Entity.WorkflowRole,
                            Step = 2

                        };

                        // var CreateMMSAP = APIHelper.SAPConnectionMM();
                        // DataMMRequestHeader.MMNumber = CreateMMSAP.DataAPI.ROW.MATNR;
                        MMRequestHeader.Add(DataMMRequestHeader);
                        MMRequestDetail.Add(DataMMRequestDetail);
                        MMWorkflowLog.Add(DataMMWorkflowLogOne);
                        MMWorkflowLog.Add(DataMMWorkflowLogTwo);

                        SaveChanges();
                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                        if (environment == "Development")
                        {
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Code = 200,
                                Message = "OK"

                            };
                            return Return;
                        }
                        else
                        {
                            var Email = _EmailServices.EmailSender(Entity.RequestorEmail, GetApprover.CEG.Trim(),
                              "New SAP MM/SM Request Need Approval",
                                DataMMRequestDetail, "", 2, DataMMRequestHeader.RequestNumber, null, null);
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Code = 200,
                                Message = "OK",
                                EmailNotification = Email.EmailNotification

                            };
                            return Return;

                        }



                    }
                    else
                    {
                        var Return = new GeneralContent()
                        {
                            Error = true,
                            Code = 400,
                            Message = "Your File is Againts Our Policy",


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
                    Code = 500,
                    Message = "File Must Be Uploadded Or Service Error Occured " + ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        //public GeneralContent UploadDoc(string FolderName)
        //{
        //    try
        //    {

        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContent()
        //        {
        //            Error = true,
        //            Message = ex.Message + " " + ex.InnerException

        //        };
        //        return Return;
        //    }

        //}

        public string GetStatusWorkflow(string Status)
        {
            if(Status=="01")
            {
                return "Draft";//s
            }
            if (Status == "02")
            {
                return _WorkflowStatus.MMWorkflowStepTwo();
            }
            if (Status == "03")
            {
                return _WorkflowStatus.MMWorkflowStepThree();
            }
            if (Status == "04")
            {
                return _WorkflowStatus.MMWorkflowStepFour();
            }
            if (Status == "05")
            {//test
                return _WorkflowStatus.MMWorkflowStepFive();

            }
            if (Status == "06")
            {
                return _WorkflowStatus.MMWorkflowStepSix();
            }
            if (Status == "07")
            {
                return _WorkflowStatus.MMWorkflowStepSeven();
            }
            if (Status == "08")
            {
                return _WorkflowStatus.MMWorkflowStepEight();
            }
            if (Status == "09")
            {
                return _WorkflowStatus.MMWorkflowStepNine();
            }
            else
            {
                return "Not Valid";
            }

        }
        public string GetConstring()
        {
            //var connectionString = "Server=tuazvmdb01.tu.tmt.co.id;Database=Proc_PR_MM_SM;User Id=v.sisi;Password=V.SISI12345;";
            var connectionString = ConfigurationManager.ConnectionStrings["MMConnection"];
            return connectionString.ConnectionString;
        }

        public GeneralContent GetMMRequestDeletionNonTradingSP(string Email, string Jenis)
        {
            try
            {
                var ListData = new List<MMRequestHeaderViewDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetMMDeletionNonTrading", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SQLEmail = new SqlParameter("@Email", Email);
                    SqlParameter SQLJenis = new SqlParameter("@JenisRequest", Jenis);

                    cmd.Parameters.Add(SQLEmail);
                    cmd.Parameters.Add(SQLJenis);

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMRequestHeaderViewDTO();
                            DataResult.RequestNumber = rdr["RequestNumber"].ToString();
                            DataResult.RequestDate = rdr["RequestDate"].ToString();
                            DataResult.PurposeModify = rdr["PurposeModify"].ToString();
                            DataResult.PurposeDeletion = rdr["PurposeDeletion"].ToString();
                            DataResult.MaterialDescription = rdr["MaterialDescription"].ToString();
                            DataResult.Purpose = rdr["Purpose"].ToString();
                            DataResult.RequestorName = rdr["RequestorName"].ToString();
                            DataResult.RequestorEmail = rdr["RequestorEmail"].ToString();
                            DataResult.Approver = rdr["Approver"].ToString();
                            DataResult.WorkflowStatus = rdr["WorkflowStatus"].ToString();
                            DataResult.ApprovalStatus = rdr["ApprovalStatus"].ToString();
                            DataResult.ModifyApprover = rdr["ModifyApprover"].ToString();
                            DataResult.DeletionApprover = rdr["DeletionApprover"].ToString();
                            DataResult.PICSourcing = rdr["PICSourcing"].ToString();
                            DataResult.SAPMMNumber = rdr["SAPMMNumber"].ToString();
                            DataResult.JenisMM = rdr["JenisMM"].ToString();

                            ListData.Add(DataResult); 
                        }
                    }
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    //modify
                    ListMMHeaderViewModify = ListData.Where(es => es.WorkflowStatus == "17"|| es.WorkflowStatus == "18").OrderByDescending(ES => ES.ModifyDated).ToList(),

                    //active
                    ListMMHeaderView = ListData.Where(es=>es.WorkflowStatus=="09" || es.WorkflowStatus=="15").OrderByDescending(ES=>ES.ModifyDated).ToList(),
                    //inactive
                    ListMMHeaderViewOnlyDeletion = ListData.Where(es => es.WorkflowStatus == "11").OrderByDescending(ES => ES.ModifyDated).ToList(),

                    //deletion request
                    ListMMHeaderViewDeletion = ListData.Where(es => es.WorkflowStatus == "10" || es.WorkflowStatus=="14"
                   ).OrderByDescending(ES => ES.ModifyDated).ToList()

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

        public GeneralContent GetMaterialGroup()
        {
            try
            {
                var Data = MMWorkflowConfig.Select(es => new MaterialGroupDTO
                {
                    MaterialGroupID = es.MaterialGroup,
                    MaterialDesc = es.Descriptions
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMaterialDTO = Data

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

        public GeneralContent CountForDashboard(string Email)
        {
            try
            {
                var DataReport = new ReportRequestDTO()
                {
                    StartDate=null,
                    EndDate=null,
                    StatusWorkflow=null,
                    Purchasing=null,
                    MaterialGroup=null,
                    UOM=null,
                    Valuation=null,
                    MaterialCategory=null,
                    MaterialDescription=null,
                    CodeWorkflowStatus="*"
                };

                var Data = GetNewMMReport(DataReport, Email);
                
                var CountYTD = Data.ListMMSPReport.Count;
                //mmh.StatusWorkflow in('02', '05', '07', '08', '10', '13', '14', '18')

                var CountProcess = Data.ListMMSPReport
                    .Where(es => 
                        es.CodeWorkflow == "02"
                        || es.CodeWorkflow == "10" 
                        || es.CodeWorkflow == "13" 
                        || es.CodeWorkflow == "14" 
                        || es.CodeWorkflow == "18"
                        || es.CodeWorkflow == "05" 
                        || es.CodeWorkflow == "07"
                    ).Count();
                
                var CountRejected = Data.ListMMSPReport
                    .Where(es => 
                        es.CodeWorkflow == "03" 
                        || es.CodeWorkflow == "0303" 
                        || es.CodeWorkflow == "030303" 
                        || es.CodeWorkflow == "03030303"
                        || es.CodeWorkflow == "12" 
                        || es.CodeWorkflow == "16" 
                        || es.CodeWorkflow == "19"
                    ).Count();

                var CountCompleted = Data.ListMMSPReport
                    .Where(es => 
                        es.CodeWorkflow == "09" 
                        || es.CodeWorkflow == "11" 
                        || es.CodeWorkflow == "15"
                    ).Count();
                               
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    CountYTD=CountYTD.ToString(),
                    CountInProcess=CountProcess.ToString(),
                    CountRejected=CountRejected.ToString(),
                    CountCompleted=CountCompleted.ToString()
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

        public GeneralContent GetMMRequestForReport(ReportRequestDTO Entity, string Email)
        {
            try
            {
                var ListData = new List<MMReportSPDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SP_GetMMRequestsForReport", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter User = new SqlParameter("@User", Email);
                    SqlParameter StartDate = new SqlParameter("@StartDate", Entity.StartDate);
                    SqlParameter EndDate = new SqlParameter("@EndDate", Entity.EndDate);
                    SqlParameter StatusWorkflow = new SqlParameter("@StatusWorkflow", Entity.StatusWorkflow);
                    SqlParameter UserParam = new SqlParameter("@UserParam", Entity.CodeWorkflowStatus);
                    SqlParameter Purchasing = new SqlParameter("@Purchasing", Entity.Purchasing);
                    SqlParameter MaterialGroup = new SqlParameter("@MaterialGroup", Entity.MaterialGroup);
                    SqlParameter UOM = new SqlParameter("@UOM", Entity.UOM);
                    SqlParameter Valuation = new SqlParameter("@Valuation", Entity.Valuation);
                    SqlParameter MaterialDescription = new SqlParameter("@MaterialDescription", Entity.MaterialDescription);
                    SqlParameter MaterialCategory = new SqlParameter("@MaterialCategory", Entity.MaterialCategory);

                    if (Entity.StartDate == null)
                        StartDate.Value = DBNull.Value;

                    if (Entity.CodeWorkflowStatus == null 
                        )
                    {
                        UserParam.Value = DBNull.Value;
                    }
                    if (Entity.EndDate == null)
                    {
                        EndDate.Value = DBNull.Value;
                    }
                    if (Entity.MaterialCategory == null)
                    {
                        MaterialCategory.Value = DBNull.Value;
                    }
                    if (Entity.StatusWorkflow == null
                        || Entity.StatusWorkflow == "Completed"
                        || Entity.StatusWorkflow == "Rejected"
                        || Entity.StatusWorkflow == "InProgress"
                        || Entity.StatusWorkflow == "*"
                        )
                    {
                        StatusWorkflow.Value = DBNull.Value;
                    }
                    if (Entity.Purchasing == null)
                    {
                        Purchasing.Value = DBNull.Value;
                    }
                    if (Entity.MaterialGroup == null)
                    {
                        MaterialGroup.Value = DBNull.Value;
                    }
                    if (Entity.UOM == null)
                    {
                        UOM.Value = DBNull.Value;
                    }
                    if (Entity.Valuation == null)
                    {
                        Valuation.Value = DBNull.Value;
                    }

                    if (Entity.MaterialDescription == null)
                    {
                        MaterialDescription.Value = DBNull.Value;
                    }

                    bool IsAdmin = false;
                    List<string> AdminList = MMAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(s => s.Trim())
                                    .ToList();

                    if (AdminList.Count > 0)
                        IsAdmin = AdminList.Contains(Email);
                    

                    cmd.Parameters.Add(StartDate);
                    cmd.Parameters.Add(EndDate);
                    cmd.Parameters.Add(MaterialCategory);
                    cmd.Parameters.Add(UserParam);
                    cmd.Parameters.Add(StatusWorkflow);
                    cmd.Parameters.Add(Purchasing);
                    cmd.Parameters.Add(MaterialGroup);
                    cmd.Parameters.Add(Valuation);
                    cmd.Parameters.Add(UOM);
                    cmd.Parameters.Add(MaterialDescription);
                    cmd.Parameters.Add(User);
                    cmd.Parameters.Add(new SqlParameter("@IsAdmin", IsAdmin));
                    
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMReportSPDTO();
                            DataResult.RequestNumber = rdr["RequestNumber"].ToString();
                            DataResult.RequestDate = rdr["RequestDate"].ToString();
                            DataResult.RequestorName = rdr["RequestorName"].ToString();
                            DataResult.StatusWorkflow = rdr["StatusWorkflow"].ToString();
                            DataResult.MMNumber = rdr["MMNumber"].ToString();
                            DataResult.PurchasingGroup = rdr["PurchasingGroup"].ToString();
                            DataResult.PlantCode = rdr["PlantCode"].ToString();
                            DataResult.MaterialCategory = rdr["MaterialCategory"].ToString();
                            DataResult.CodeWorkflow = rdr["CodeWorkflow"].ToString();
                            DataResult.MaterialGroup = rdr["MaterialGroup"].ToString();
                            DataResult.MaterialDescription = rdr["MaterialDescription"].ToString();
                            DataResult.UOM = rdr["UOM"].ToString();
                            DataResult.ValuationClass = rdr["ValuationClass"].ToString();
                            DataResult.GL = rdr["GL"].ToString();
                            DataResult.GLDesc = rdr["GLDesc"].ToString();
                            DataResult.Approver = rdr["Approver"].ToString();
                            DataResult.ApprovalStatus = rdr["StatusWorkflow"].ToString();

                            if  (rdr["StatusWorkflow"].ToString() == "ACTIVE")
                            {
                                bool isDeleted = Convert.ToBoolean(rdr["IsDeleted"]);

                                if (isDeleted == false)
                                {
                                    DataResult.SAPStatus = "Active";
                                }
                                else
                                {
                                    DataResult.SAPStatus = "InActive";
                                }
                            } else
                            {
                                DataResult.SAPStatus = "";
                            }

                            var ltCEG = this.Database.SqlQuery<WorkflowLogLeadTime>(@"
                            select 
                            ISNULL(datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)), 0) as LeadTime,
                            max(b.ModifiedDated) AS Date
                            from MMWorkflowLog b 
			                    left join MMRequestHeader a
				                    on b.RequestNumber = a.RequestNumber
			                    left join MMRequestDetail c
				                    on a.RequestNumber = c.RequestNumber
                            where 1=1
			                    and a.RequestNumber in (select distinct RequestNumber from MMWorkflowLog where Step in ('03','04'))
			                    and Step in (1,3,4) -- submitted, rejected, approved 
                            and a.RequestNumber = @p0", rdr["RequestNumber"]).FirstOrDefault();

                            var ltSL = this.Database.SqlQuery<WorkflowLogLeadTime>(@"
                            select 
                            ISNULL(datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)), 0) as LeadTime,
                            max(b.ModifiedDated) AS Date 
                            from MMWorkflowLog b 
				                    left join MMRequestHeader a
				                        on b.RequestNumber = a.RequestNumber
				                    left join MMRequestDetail c
				                        on a.RequestNumber = c.RequestNumber
                            where 1=1
		                    and a.RequestNumber in (select distinct RequestNumber from MMWorkflowLog where Step = 6
								                    union
								                    select RequestNumber from MMRequestHeader where StatusWorkflow = '0303'
								                    ) -- pic has been chosen, rejected by sccp lead
                            and Step in (4,5,6) -- approved by CEG, rejected by sccp lead, pic has been chosen
                            and a.RequestNumber = @p0", rdr["RequestNumber"]).FirstOrDefault();

                            var ltS = this.Database.SqlQuery<WorkflowLogLeadTime>(@"
                            select 
                            ISNULL(datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)), 0) as LeadTime,
                            max(b.ModifiedDated) AS Date 
                            from MMWorkflowLog b 
			                    left join MMRequestHeader a
				                    on b.RequestNumber = a.RequestNumber
			                    left join MMRequestDetail c
			                        on a.RequestNumber = c.RequestNumber
                            where 1=1
		                    and a.RequestNumber in (select distinct RequestNumber from MMWorkflowLog where Step = 8
								                    union
								                    select RequestNumber from MMRequestHeader where StatusWorkflow = '030303'
								                    ) -- Reviewed by Sourcing (Approved, Rejected)
                            and Step in (6,8,17) --pic has been chosen, reviewed by sourcing (Approved, Rejected)
                            and a.RequestNumber = @p0", rdr["RequestNumber"]).FirstOrDefault();

                            var ltB = this.Database.SqlQuery<WorkflowLogLeadTime>(@"
                            select 
                            ISNULL(datediff(minute, min(b.ModifiedDated), max(b.ModifiedDated)), 0) as LeadTime,
                            max(b.ModifiedDated) AS Date 
                            from MMWorkflowLog b 
			                    left join MMRequestHeader a
				                    on b.RequestNumber = a.RequestNumber
			                    left join MMRequestDetail c
				                    on a.RequestNumber = c.RequestNumber
                            where 1=1
		                    and a.RequestNumber in (select distinct RequestNumber from MMWorkflowLog where Step = 9
								                    union
								                    select RequestNumber from MMRequestHeader where StatusWorkflow = '03030303'
								                    ) -- Approved-rejected By Buyer SCCP
                            and Step in (8,9) --reviewed by sourcing, approved-rejected by buyer sccp
                            and a.RequestNumber = @p0", rdr["RequestNumber"]).FirstOrDefault();

                            // Retrieve the approver string and split it by commas
                            string approvers = rdr["Approver"].ToString();
                            string[] approverArray = approvers.Split(',');

                            // Extract the first and second approver email addresses, if they exist
                            string firstApproverEmail = approverArray.Length > 0 ? approverArray[0].Trim() : string.Empty;
                            string secondApproverEmail = approverArray.Length > 1 ? approverArray[1].Trim() : string.Empty;
                            string thirdApproverEmail = approverArray.Length > 1 ? approverArray[1].Trim() : string.Empty;

                            // Query to get the employee name for the first approver
                            string empCEG = this.Database.SqlQuery<string>(@"
                                SELECT ISNULL(Employee_Name, '') FROM dbo.EmployeeMaster WHERE EMAIL = @p0
                            ", firstApproverEmail).FirstOrDefault();

                            // Query to get the employee name for the second approver
                            string empSL = this.Database.SqlQuery<string>(@"
                                SELECT ISNULL(Employee_Name, '') FROM dbo.EmployeeMaster WHERE EMAIL = @p0
                            ", secondApproverEmail).FirstOrDefault();

                            var empS = this.Database.SqlQuery<string>(@"
                                SELECT ISNULL(Employee_Name, '') FROM dbo.EmployeeMaster WHERE EMAIL = @p0
                            ", (!string.IsNullOrEmpty(rdr["PICSourcing"].ToString()) ? rdr["PICSourcing"].ToString() : "")).FirstOrDefault();

                            var empB = this.Database.SqlQuery<string>(@"
                                SELECT ISNULL(Employee_Name, '') FROM dbo.EmployeeMaster WHERE EMAIL = @p0
                            ", thirdApproverEmail).FirstOrDefault();

                            var Dept = this.Database.SqlQuery<string>(@"
                                SELECT CONCAT(Department_Id, '-', Department_Name) FROM dbo.EmployeeMaster WHERE EMAIL = @p0
                            ", (!string.IsNullOrEmpty(rdr["RequestorEmail"].ToString()) ? rdr["RequestorEmail"].ToString() : "")).FirstOrDefault();

                            DataResult.Dept = Dept;
                            DataResult.CEG = empCEG ?? "";
                            DataResult.DateCEG = ltCEG.Date;
                            DataResult.LeadTimeCEG = ltCEG.LeadTime;
                            DataResult.SourcingLead = empSL ?? "";
                            DataResult.DateSL = ltSL.Date;
                            DataResult.LeadTimeSL = ltSL.LeadTime;
                            DataResult.Sourcing = empS ?? "";
                            DataResult.DateSourcing = ltS.Date;
                            DataResult.LeadTimeSourcing = ltS.LeadTime;
                            DataResult.Buyer = empB ?? "";
                            DataResult.DateBuyer = ltB.Date;
                            DataResult.LeadTimeBuyer = ltB.LeadTime;

                            ListData.Add(DataResult);
                        }
                    }
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMSPReport = ListData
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

        public GeneralContent GetNewMMReport(ReportRequestDTO Entity,string Email)
        {
            try
            {
                var ListData = new List<MMReportSPDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("NEWMMREPORT", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter User = new SqlParameter("@User", Email);
                    SqlParameter StartDate = new SqlParameter("@StartDate", Entity.StartDate);

                    SqlParameter EndDate = new SqlParameter("@EndDate", Entity.EndDate);
     
                    SqlParameter StatusWorkflow = new SqlParameter("@StatusWorkflow", Entity.StatusWorkflow);
                    SqlParameter UserParam = new SqlParameter("@UserParam", Entity.CodeWorkflowStatus);

                    SqlParameter Purchasing = new SqlParameter("@Purchasing", Entity.Purchasing);
                    SqlParameter MaterialGroup = new SqlParameter("@MaterialGroup", Entity.MaterialGroup);
                    SqlParameter UOM = new SqlParameter("@UOM", Entity.UOM);
                    SqlParameter Valuation = new SqlParameter("@Valuation", Entity.Valuation);
                    SqlParameter MaterialDescription = new SqlParameter("@MaterialDescription", Entity.MaterialDescription);
                    SqlParameter MaterialCategory = new SqlParameter("@MaterialCategory", Entity.MaterialCategory);

                    if (Entity.StartDate == null)
                    {
                        StartDate.Value = DBNull.Value;
                    }
                    if (Entity.CodeWorkflowStatus == null)
                    {
                        UserParam.Value = DBNull.Value;
                    }
                    if (Entity.EndDate == null)
                    {
                        EndDate.Value = DBNull.Value;
                    }
                  
                    if (Entity.MaterialCategory == null)
                    {
                        MaterialCategory.Value = DBNull.Value;
                    }
                    if (Entity.StatusWorkflow == null)
                    {
                        StatusWorkflow.Value = DBNull.Value;
                    }
                    if (Entity.Purchasing == null)
                    {
                        Purchasing.Value = DBNull.Value;
                    }
                    if (Entity.MaterialGroup == null)
                    {
                        MaterialGroup.Value = DBNull.Value;
                    }
                    if (Entity.UOM == null)
                    {
                        UOM.Value = DBNull.Value;
                    }
                    if (Entity.Valuation == null)
                    {
                        Valuation.Value = DBNull.Value;
                    }
                  
                    if (Entity.MaterialDescription == null)
                    {
                        MaterialDescription.Value = DBNull.Value;
                    }
                    cmd.Parameters.Add(StartDate);
                    cmd.Parameters.Add(EndDate);
                    cmd.Parameters.Add(MaterialCategory);
                    cmd.Parameters.Add(UserParam);

                    cmd.Parameters.Add(StatusWorkflow);
                    cmd.Parameters.Add(Purchasing);
                    cmd.Parameters.Add(MaterialGroup);
                    cmd.Parameters.Add(Valuation);
                    cmd.Parameters.Add(UOM);
                    cmd.Parameters.Add(MaterialDescription);
                    cmd.Parameters.Add(User);
                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMReportSPDTO();
                            DataResult.RequestNumber = rdr["RequestNumber"].ToString();
                            DataResult.RequestDate = rdr["RequestDate"].ToString();
                            DataResult.RequestorName = rdr["RequestorName"].ToString();
                            DataResult.StatusWorkflow = rdr["StatusWorkflow"].ToString();

                            DataResult.MMNumber = rdr["MMNumber"].ToString();
                            DataResult.PurchasingGroup = rdr["PurchasingGroup"].ToString();
                            DataResult.PlantCode = rdr["PlantCode"].ToString();
                            DataResult.MaterialCategory = rdr["MaterialCategory"].ToString();
                            DataResult.CodeWorkflow = rdr["CodeWorkflow"].ToString();

                            DataResult.MaterialGroup = rdr["MaterialGroup"].ToString();
                            //DataResult.MaterialGroupDescription = rdr["MaterialGroupDescription"].ToString();
                            DataResult.MaterialDescription = rdr["MaterialDescription"].ToString();

                            DataResult.UOM = rdr["UOM"].ToString();
                            DataResult.ValuationClass = rdr["ValuationClass"].ToString();
                            DataResult.GL = rdr["GL"].ToString();
                            DataResult.GLDesc = rdr["GLDesc"].ToString();

                          
                            ListData.Add(DataResult);
                        }
                    }
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMSPReport = ListData.Where(es=>es.CodeWorkflow!="01").ToList()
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

        public GeneralContent GetPathGuidance()
        {
            try
            {
                var Title = ConfigurationManager.AppSettings["GuidanceDocTitle"];
                var Folder = ConfigurationManager.AppSettings["GuidanceDocFolder"];

                var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);

                var URLS = x+"/"+Folder+"/"+Title;
               // string filePathTemplate = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Guidance"), Title);
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    GuidanceDoc=URLS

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

        public GeneralContent GetNewExcelMMReport(ReportRequestDTO Entity,string Email)
        {
            try
            {
                var ListData = new List<MMReportSPDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("NEWMMREPORT", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter User = new SqlParameter("@User", Email);
                    SqlParameter StartDate = new SqlParameter("@StartDate", Entity.StartDate);
                    SqlParameter UserParam = new SqlParameter("@UserParam", Entity.CodeWorkflowStatus);

                    SqlParameter EndDate = new SqlParameter("@EndDate", Entity.EndDate);

                    SqlParameter StatusWorkflow = new SqlParameter("@StatusWorkflow", Entity.StatusWorkflow);
                    SqlParameter Purchasing = new SqlParameter("@Purchasing", Entity.Purchasing);
                    SqlParameter MaterialGroup = new SqlParameter("@MaterialGroup", Entity.MaterialGroup);
                    SqlParameter UOM = new SqlParameter("@UOM", Entity.UOM);
                    SqlParameter Valuation = new SqlParameter("@Valuation", Entity.Valuation);
                    SqlParameter MaterialDescription = new SqlParameter("@MaterialDescription", Entity.MaterialDescription);
                    SqlParameter MaterialCategory = new SqlParameter("@MaterialCategory", Entity.MaterialCategory);

                    if (Entity.StartDate == null)
                    {
                        StartDate.Value = DBNull.Value;
                    }
                    if (Entity.CodeWorkflowStatus == null)
                    {
                        UserParam.Value = DBNull.Value;
                    }
                    if (Entity.EndDate == null)
                    {
                        EndDate.Value = DBNull.Value;
                    }

                    if (Entity.MaterialCategory == null)
                    {
                        MaterialCategory.Value = DBNull.Value;
                    }
                    if (Entity.StatusWorkflow == null)
                    {
                        StatusWorkflow.Value = DBNull.Value;
                    }
                    if (Entity.Purchasing == null)
                    {
                        Purchasing.Value = DBNull.Value;
                    }
                    if (Entity.MaterialGroup == null)
                    {
                        MaterialGroup.Value = DBNull.Value;
                    }
                    if (Entity.UOM == null)
                    {
                        UOM.Value = DBNull.Value;
                    }
                    if (Entity.Valuation == null)
                    {
                        Valuation.Value = DBNull.Value;
                    }

                    if (Entity.MaterialDescription == null)
                    {
                        MaterialDescription.Value = DBNull.Value;
                    }
                    cmd.Parameters.Add(UserParam);
                    cmd.Parameters.Add(StartDate);
                    cmd.Parameters.Add(EndDate);
                    cmd.Parameters.Add(MaterialCategory);
                    cmd.Parameters.Add(StatusWorkflow);
                    cmd.Parameters.Add(Purchasing);
                    cmd.Parameters.Add(MaterialGroup);
                    cmd.Parameters.Add(Valuation);
                    cmd.Parameters.Add(UOM);
                    cmd.Parameters.Add(MaterialDescription);
                    cmd.Parameters.Add(User);
                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMReportSPDTO();
                            DataResult.RequestNumber = rdr["RequestNumber"].ToString();
                            DataResult.RequestDate = rdr["RequestDate"].ToString();
                            DataResult.RequestorName = rdr["RequestorName"].ToString();
                            DataResult.StatusWorkflow = rdr["StatusWorkflow"].ToString();
                            DataResult.CodeWorkflow = rdr["CodeWorkflow"].ToString();
                            DataResult.MMNumber = rdr["MMNumber"].ToString();
                            DataResult.PurchasingGroup = rdr["PurchasingGroup"].ToString();
                            DataResult.PlantCode = rdr["PlantCode"].ToString();
                            DataResult.MaterialCategory = rdr["MaterialCategory"].ToString();

                            DataResult.MaterialGroup = rdr["MaterialGroup"].ToString();
                            //DataResult.MaterialGroupDescription = rdr["MaterialGroupDescription"].ToString();
                            DataResult.MaterialDescription = rdr["MaterialDescription"].ToString();

                            DataResult.UOM = rdr["UOM"].ToString();
                            DataResult.ValuationClass = rdr["ValuationClass"].ToString();
                            DataResult.GL = rdr["GL"].ToString();
                            DataResult.GLDesc = rdr["GLDesc"].ToString();


                            ListData.Add(DataResult);
                        }
                    }
                }

                var excel = _ExcelHelper.ConvertToExcel(ListData, Email);
                if (excel.Error == true)
                {
                    var Returnx = new GeneralContent()
                    {
                        Error = true,
                        Message = excel.Message

                    };
                    return Returnx;
                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        File = excel.Url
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

        public GeneralContent GetMMReport(ReportRequestDTO Entity,string Email)
        {
            try
            {
                var ListData = new List<MMReportSPDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("MMReport", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter StartDate = new SqlParameter("@StartDate", Entity.StartDate);
                  
                    SqlParameter EndDate = new SqlParameter("@EndDate", Entity.EndDate);
                  
                    SqlParameter CreatedBy = new SqlParameter("@CreatedBy", Email);
                    SqlParameter StatusWorkflow = new SqlParameter("@StatusWorkflow", Entity.StatusWorkflow);
                    SqlParameter Purchasing = new SqlParameter("@Purchasing", Entity.Purchasing);
                    SqlParameter MaterialGroup = new SqlParameter("@MaterialGroup", Entity.MaterialGroup);
                    SqlParameter UOM = new SqlParameter("@UOM", Entity.UOM);
                    SqlParameter Valuation = new SqlParameter("@Valuation", Entity.Valuation);
                    SqlParameter GL = new SqlParameter("@GL", Entity.GL);
                    SqlParameter MaterialDescription = new SqlParameter("@MaterialDescription", Entity.MaterialDescription);
                    SqlParameter PlantCode = new SqlParameter("@PlantCode", Entity.PlantCode);
                    SqlParameter MaterialCategory = new SqlParameter("@MaterialCategory", Entity.MaterialCategory);

                    if (Entity.StartDate == null)
                    {
                        StartDate.Value = DBNull.Value;
                    }
                    if (Entity.EndDate== null)
                    {
                        EndDate.Value= DBNull.Value;
                    }
                    if (Entity.PlantCode == null)
                    {
                        PlantCode.Value = DBNull.Value;
                    }
                    if (Entity.MaterialCategory == null)
                    {
                        MaterialCategory.Value = DBNull.Value;
                    }
                    if (Entity.StatusWorkflow== null)
                    {
                        StatusWorkflow.Value = DBNull.Value;
                    }
                    if (Entity.Purchasing == null)
                    {
                        Purchasing.Value = DBNull.Value;
                    }
                    if (Entity.MaterialGroup == null)
                    {
                        MaterialGroup.Value = DBNull.Value;
                    }
                    if (Entity.UOM == null)
                    {
                        UOM.Value = DBNull.Value;
                    }
                    if (Entity.Valuation == null)
                    {
                        Valuation.Value = DBNull.Value;
                    }
                    if (Entity.GL== null)
                    {
                        GL.Value = DBNull.Value;
                    }
                    if (Entity.MaterialDescription == null)
                    {
                        MaterialDescription.Value = DBNull.Value;
                    }
                    cmd.Parameters.Add(StartDate);
                    cmd.Parameters.Add(EndDate);
                    cmd.Parameters.Add(PlantCode);
                    cmd.Parameters.Add(MaterialCategory);
                    cmd.Parameters.Add(CreatedBy);
                    cmd.Parameters.Add(StatusWorkflow);
                    cmd.Parameters.Add(Purchasing);
                    cmd.Parameters.Add(MaterialGroup);
                    cmd.Parameters.Add(Valuation);
                    cmd.Parameters.Add(UOM);
                    cmd.Parameters.Add(GL);
                    cmd.Parameters.Add(MaterialDescription);
                 

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMReportSPDTO();
                            DataResult.RequestNumber = rdr["RequestNumber"].ToString();
                            DataResult.RequestDate = rdr["RequestDate"].ToString();
                            DataResult.RequestorName= rdr["RequestorName"].ToString();
                            DataResult.StatusWorkflow = rdr["StatusWorkflow"].ToString();                        
                            DataResult.MMNumber = rdr["MMNumber"].ToString();
                            DataResult.PurchasingGroup = rdr["PurchasingGroup"].ToString();
                            DataResult.PlantCode = rdr["PlantCode"].ToString();
                            DataResult.MaterialCategory = rdr["MaterialCategory"].ToString();

                            DataResult.MaterialGroup = rdr["MaterialGroup"].ToString();
                            DataResult.MaterialGroupDescription = rdr["MaterialGroupDescription"].ToString();
                            DataResult.MaterialDescription = rdr["MaterialDescription"].ToString();

                            DataResult.UOM = rdr["UOM"].ToString();
                            DataResult.ValuationClass = rdr["ValuationClass"].ToString();
                            DataResult.GL = rdr["GL"].ToString();
                            DataResult.GLDesc = rdr["GLDesc"].ToString();

                            DataResult.ModifyApprover = rdr["ModifyApprover"].ToString();
                            //DataResult.ModifyDated = rdr["ModifyDated"].ToString();
                            DataResult.DeletionApprover = rdr["DeletionApprover"].ToString();

                            ListData.Add(DataResult);
                        }
                    }
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMSPReport=ListData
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


        public GeneralContent GetMMReportConvertToExcel(ReportRequestDTO Entity, string Email)
        {
            try
            {
                var ListData = new List<MMReportSPDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("MMReport", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter StartDate = new SqlParameter("@StartDate", Entity.StartDate);

                    SqlParameter EndDate = new SqlParameter("@EndDate", Entity.EndDate);

                    SqlParameter CreatedBy = new SqlParameter("@CreatedBy", Email);
                    SqlParameter StatusWorkflow = new SqlParameter("@StatusWorkflow", Entity.StatusWorkflow);
                    SqlParameter Purchasing = new SqlParameter("@Purchasing", Entity.Purchasing);
                    SqlParameter MaterialGroup = new SqlParameter("@MaterialGroup", Entity.MaterialGroup);
                    SqlParameter UOM = new SqlParameter("@UOM", Entity.UOM);
                    SqlParameter Valuation = new SqlParameter("@Valuation", Entity.Valuation);
                    SqlParameter GL = new SqlParameter("@GL", Entity.GL);
                    SqlParameter MaterialDescription = new SqlParameter("@MaterialDescription", Entity.MaterialDescription);
                    SqlParameter PlantCode = new SqlParameter("@PlantCode", Entity.PlantCode);
                    SqlParameter MaterialCategory = new SqlParameter("@MaterialCategory", Entity.MaterialCategory);
                  
                    if (Entity.StartDate == null)
                    {
                        StartDate.Value = DBNull.Value;
                    }
                    if (Entity.EndDate == null)
                    {
                        EndDate.Value = DBNull.Value;
                    }
                    if (Entity.PlantCode == null)
                    {
                        PlantCode.Value = DBNull.Value;
                    }
                    if (Entity.MaterialCategory == null)
                    {
                        MaterialCategory.Value = DBNull.Value;
                    }
                    if (Entity.StatusWorkflow == null)
                    {
                        StatusWorkflow.Value = DBNull.Value;
                    }
                    if (Entity.Purchasing == null)
                    {
                        Purchasing.Value = DBNull.Value;
                    }
                    if (Entity.MaterialGroup == null)
                    {
                        MaterialGroup.Value = DBNull.Value;
                    }
                    if (Entity.UOM == null)
                    {
                        UOM.Value = DBNull.Value;
                    }
                    if (Entity.Valuation == null)
                    {
                        Valuation.Value = DBNull.Value;
                    }
                    if (Entity.GL == null)
                    {
                        GL.Value = DBNull.Value;
                    }
                    if (Entity.MaterialDescription == null)
                    {
                        MaterialDescription.Value = DBNull.Value;
                    }
                    cmd.Parameters.Add(StartDate);
                    cmd.Parameters.Add(EndDate);
                    cmd.Parameters.Add(PlantCode);
                    cmd.Parameters.Add(MaterialCategory);
                    cmd.Parameters.Add(CreatedBy);
                    cmd.Parameters.Add(StatusWorkflow);
                    cmd.Parameters.Add(Purchasing);
                    cmd.Parameters.Add(MaterialGroup);
                    cmd.Parameters.Add(Valuation);
                    cmd.Parameters.Add(UOM);
                    cmd.Parameters.Add(GL);
                    cmd.Parameters.Add(MaterialDescription);


                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMReportSPDTO();
                            DataResult.RequestNumber = rdr["RequestNumber"].ToString();
                            DataResult.RequestDate = rdr["RequestDate"].ToString();
                            DataResult.RequestorName = rdr["RequestorName"].ToString();
                            DataResult.StatusWorkflow = rdr["StatusWorkflow"].ToString();
                            DataResult.MMNumber = rdr["MMNumber"].ToString();
                            DataResult.PurchasingGroup = rdr["PurchasingGroup"].ToString();
                            DataResult.PlantCode = rdr["PlantCode"].ToString();
                            DataResult.MaterialCategory = rdr["MaterialCategory"].ToString();

                            DataResult.MaterialGroup = rdr["MaterialGroup"].ToString();
                            DataResult.MaterialGroupDescription = rdr["MaterialGroupDescription"].ToString();
                            DataResult.MaterialDescription = rdr["MaterialDescription"].ToString();

                            DataResult.UOM = rdr["UOM"].ToString();
                            DataResult.ValuationClass = rdr["ValuationClass"].ToString();
                            DataResult.GL = rdr["GL"].ToString();
                            DataResult.GLDesc = rdr["GLDesc"].ToString();

                            DataResult.ModifyApprover = rdr["ModifyApprover"].ToString();
                            //DataResult.ModifyDated = rdr["ModifyDated"].ToString();
                            DataResult.DeletionApprover = rdr["DeletionApprover"].ToString();
                            ListData.Add(DataResult);
                        }
                    }
                }

                var excel = _ExcelHelper.ConvertToExcel(ListData, Email);
                if (excel.Error == true)
                {
                    var Returnx = new GeneralContent()
                    {
                        Error = true,
                        Message = excel.Message

                    };
                    return Returnx;
                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        File = excel.Url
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

        public string HitungHariKerja(DateTime startDate, DateTime endDate)
        {
            int count = 0;
            DateTime currentDate = startDate;
            var sla = endDate - startDate;

            if (sla.TotalDays< 1)
            {
                return sla.Hours +" Hour " + sla.Minutes +" Minutes" + sla.Seconds +" Seconds";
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

        public string KeteranganApproval(long number)
        {
            if(number==19)
            {
                return "Reject";
            }
            else
            {
                return "Approve";
            }
        }

        public GeneralContent SLAView(string requestnumber)
        {
            try
            {
                var dataSLADeletion = new List<SLALogDatedViewDTO>();
                var dataSLAUnDeletion = new List<SLALogDatedViewDTO>();
                var dataSLAModify = new List<SLALogDatedViewDTO>();

                var GetSLADeletion = SLALogDated
                    .Where(es => es.RequestNumber == requestnumber && es.RequestType == 11).ToList();
             

                foreach (var x in GetSLADeletion)
                {
                    var data = new SLALogDatedViewDTO();
                    data.SLAId = x.SLAId;
                    data.RequestNumber = x.RequestNumber;
                    data.RequestedDated = x.RequestedDated.Value.ToString();
                    data.LastApprovalDated=x.LastApprovalDated.Value.ToString();
                    data.ProgressDated = HitungHariKerja(x.RequestedDated.Value, x.LastApprovalDated.Value);
                    dataSLADeletion.Add(data);

                }


                var GetSLAUnDeletion = SLALogDated
                 .Where(es => es.RequestNumber == requestnumber && es.RequestType == 15).ToList();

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
                var GetSLAModify= SLALogDated
           .Where(es => es.RequestNumber == requestnumber && es.RequestType == 19 ||
           es.RequestNumber == requestnumber && es.RequestType == 20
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
                    SLADeletionView=dataSLADeletion,
                    SLAUnDeletionView=dataSLAUnDeletion,
                    SLAModifyView=dataSLAModify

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
                public GeneralContent ValidationDeletion(string requestnumber,string email)
        {
            try
            {
                var GetStatus = MMRequestHeader.Where(es => es.RequestNumber == requestnumber).FirstOrDefault().StatusWorkflow;
                if(GetStatus=="10"||GetStatus=="13")
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Message = "The Request Have Been Proceed With Another Active Workflow"

                    };
                    return Return;
                }
             if(GetStatus=="11")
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
                        Message ="Unknown Request"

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
                public GeneralContent GetMMRequestNonTradingSP(string Email, string Jenis)
        {
            try
            {
                var ListData = new List<MMRequestHeaderViewDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetMMRequestNonTrading", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SQLEmail = new SqlParameter("@Email", Email);
                    SqlParameter SQLJenis = new SqlParameter("@JenisRequest", Jenis);

                    cmd.Parameters.Add(SQLEmail);
                    cmd.Parameters.Add(SQLJenis);

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMRequestHeaderViewDTO();
                            DataResult.RequestNumber = rdr["RequestNumber"].ToString();
                            DataResult.RequestDate = rdr["RequestDate"].ToString();
                            DataResult.RequestorName = rdr["RequestorName"].ToString();
                            DataResult.RequestorEmail = rdr["RequestorEmail"].ToString();
                            DataResult.Approver = rdr["Approver"].ToString();
                            DataResult.WorkflowStatus = rdr["WorkflowStatus"].ToString();
                            DataResult.ApprovalStatus = rdr["ApprovalStatus"].ToString();
                            DataResult.PICSourcing = rdr["PICSourcing"].ToString();
                            DataResult.SAPMMNumber = rdr["SAPMMNumber"].ToString();
                            DataResult.JenisMM = rdr["JenisMM"].ToString();
                            DataResult.MaterialDescription = rdr["MaterialDescription"].ToString();
                            DataResult.Purpose = rdr["Purpose"].ToString();
                            ListData.Add(DataResult);
                        }
                    }
                }


                    var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMHeaderView = ListData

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

        public GeneralContent GetMMRequestNonTrading(string Email)
        {
            try
            {
                var GetData = MMRequestHeader.Select(es => new MMRequestHeaderDTO
                {
                    RequestDate = es.RequestDate,
                    RequestorEmail = es.RequestorEmail,
                    RequestNumber = es.RequestNumber,
                    RequestorName = es.RequestorName,
                    StatusWorkflow = es.StatusWorkflow,
                    Approver=es.Approver,
                    PICSourcing=es.PICSourcing,
                    MMNumber = es.MMNumber,
                    JenisMM=es.JenisMM,
                    IsDeleted = es.IsDeleted
                }).Where(es => es.IsDeleted == false && es.RequestorEmail == Email && es.JenisMM=="Non Trading").OrderByDescending(es => es.RequestDate).ToList();

                var ListMM = new List<MMRequestHeaderViewDTO>();
                foreach (var x in GetData)
                {
                    var DataReturn = new MMRequestHeaderViewDTO();
                    DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy hh:mm:ss");
                    DataReturn.RequestNumber = x.RequestNumber;
                    DataReturn.RequestorName = x.RequestorName;
                    DataReturn.Approver = x.Approver;
                    DataReturn.WorkflowStatus = x.StatusWorkflow;
                    DataReturn.PICSourcing = x.PICSourcing;
                    DataReturn.ApprovalStatus = GetStatusWorkflow(x.StatusWorkflow);
                    DataReturn.SAPMMNumber = x.MMNumber;
                    ListMM.Add(DataReturn);
                }
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMHeaderView = ListMM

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



        public GeneralContent LoadT137()
        {
            try
            {
                var Get137 = IndustrySector.Select(es => new T137DTO
                {
                    Id=es.Id,
                    MBRSH=es.MBRSH
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListIndustrySector=Get137

                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }
        public GeneralContent GetMMRequestTradingSP(string Email, string Jenis)
        {
            try
            {
                var ListData = new List<MMRequestHeaderViewDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetMMRequestNonTrading", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SQLEmail = new SqlParameter("@Email", Email);
                    SqlParameter SQLJenis = new SqlParameter("@JenisRequest", Jenis);

                    cmd.Parameters.Add(SQLEmail);
                    cmd.Parameters.Add(SQLJenis);

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMRequestHeaderViewDTO();
                            DataResult.RequestNumber = rdr["RequestNumber"].ToString();
                            DataResult.RequestDate = rdr["RequestDate"].ToString();
                            DataResult.RequestorName = rdr["RequestorName"].ToString();
                            DataResult.RequestorEmail = rdr["RequestorEmail"].ToString();
                            DataResult.Approver = rdr["Approver"].ToString();
                            DataResult.WorkflowStatus = rdr["WorkflowStatus"].ToString();
                            DataResult.ApprovalStatus = rdr["ApprovalStatus"].ToString();
                            DataResult.PICSourcing = rdr["PICSourcing"].ToString();
                            DataResult.SAPMMNumber = rdr["SAPMMNumber"].ToString();
                            DataResult.JenisMM = rdr["JenisMM"].ToString();
                            DataResult.MaterialDescription = rdr["MaterialDescription"].ToString();
                            DataResult.Purpose = rdr["Purpose"].ToString();
                            ListData.Add(DataResult);
                        }
                    }
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMHeaderView = ListData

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

        public class ObjectApprover
        {
            public string Approver { get; set; }
        }

        public GeneralContent GetMMHeaderForApproval(string Email,string Jenis,string WorkflowRole)
        {
            try
            {
                var ListData = new List<MMRequestHeaderViewDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetMMRequestForApproverNonTrading", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SQLEmail = new SqlParameter("@Email", Email);
                    SqlParameter SQLJenis = new SqlParameter("@JenisRequest", Jenis);
                    SqlParameter SQLRole= new SqlParameter("@WorkflowRole", WorkflowRole);

                    cmd.Parameters.Add(SQLEmail);
                    cmd.Parameters.Add(SQLJenis);
                    cmd.Parameters.Add(SQLRole);

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMRequestHeaderViewDTO();
                            DataResult.RequestNumber = rdr["RequestNumber"].ToString();
                           // DataResult.ModifyDated = rdr["ModifyDated"].ToString();
                            DataResult.RequestDate = rdr["RequestDate"].ToString();

                            DataResult.ModifyApprover = rdr["ModifyApprover"].ToString();
                            DataResult.SAPMMNumber = rdr["MMNumber"].ToString();

                            DataResult.RequestorName = rdr["RequestorName"].ToString();
                            DataResult.RequestorEmail = rdr["RequestorEmail"].ToString();
                            DataResult.DeletionApprover = rdr["DeletionApprover"].ToString();
                            DataResult.Approver = rdr["Approver"].ToString();
                            DataResult.StatusWorkflowDesc = rdr["StatusWorkflow"].ToString();
                            DataResult.JenisMM = rdr["JenisMM"].ToString();
                            DataResult.WorkflowCode = rdr["WorkflowCode"].ToString();
                            DataResult.PICSourcing = rdr["PICSourcing"].ToString();
                            DataResult.MaterialDescription = rdr["MaterialDescription"].ToString();
                            DataResult.Purpose= rdr["Purpose"].ToString();
                            DataResult.PurposeModify = rdr["PurposeModify"].ToString();
                            DataResult.PurposeDeletion = rdr["PurposeDeletion"].ToString();
                            ListData.Add(DataResult);
                        }
                    }
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMHeaderView = ListData.Where(es => es.Approver != null || es.Approver != "").ToList()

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


        public GeneralContent GetExtendForApproval(string Email)
        {
            try
            {
                var ListData = new List<Data.DTO.MM.SAPExtendLogDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetExtendRequestForApprover", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SQLEmail = new SqlParameter("@Email", Email);
             

                    cmd.Parameters.Add(SQLEmail);
                  

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new Data.DTO.MM.SAPExtendLogDTO();
                            DataResult.MarcID = rdr["MarcID"].ToString();
                            DataResult.ExtendRequestor = rdr["ExtendRequestor"].ToString();

                            DataResult.ExtendApprover = rdr["ExtendApprover"].ToString();
                            DataResult.RequestedDated = rdr["RequestedDated"].ToString();

                            DataResult.WorkflowStatus = rdr["WorkflowStatus"].ToString();
                            DataResult.WorkflowStatusCode = rdr["WorkflowStatusCode"].ToString();
                            DataResult.MATNR = rdr["MATNR"].ToString();
                            DataResult.BWKEY = rdr["BWKEY"].ToString();
                            DataResult.Descriptions= rdr["MAKTX"].ToString();
                         
                            ListData.Add(DataResult);
                        }
                    }
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    SAPExtendListDTO = ListData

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

        public GeneralContent GetSAPModify(string Email)
        {
            try
            {
                var ListData = new List<Data.DTO.MM.ViewSAPModifyLogDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GETSAPModify", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SQLEmail = new SqlParameter("@Email", Email);


                    cmd.Parameters.Add(SQLEmail);


                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new Data.DTO.MM.ViewSAPModifyLogDTO();
                            DataResult.MarcId = Convert.ToInt64(rdr["RequestNumber"].ToString());
                            DataResult.ModifyRequestor = rdr["Requestor"].ToString();
                            DataResult.MATNR = rdr["SAPMMNumber"].ToString();

                            DataResult.RequestedDated = rdr["RequestedDated"].ToString();
                            DataResult.ModifyApprover = rdr["Approver"].ToString();

                            DataResult.ModifyReason = rdr["Reason"].ToString();
                            DataResult.BWKEY = rdr["PlantCode"].ToString();
                            DataResult.UOM = rdr["UOM"].ToString();
                            DataResult.ValuationClass = rdr["ValuationClass"].ToString();
                            DataResult.MaterialDescription = rdr["Descriptions"].ToString();
                            DataResult.MaterialGroup = rdr["MaterialGroup"].ToString();
                            DataResult.WorkflowStatus= rdr["WorkflowStatus"].ToString();
                            ListData.Add(DataResult);
                        }
                    }
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ViewSAPModify = ListData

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

        //s
        public GeneralContent GetMMRequestForApproverNonTrading(string Email, string Jenis)
        {
            try
            {
    
                var GetWorkflowRole = NewGetEmployeeLogon(Email.Trim()).EmployeeDetail.WorkflowRole;
                var ListMM = new List<MMRequestHeaderViewDTO>();
                var ListMMDeletion = new List<MMRequestHeaderViewDTO>();
                var ListMMDeletionNonReq = new List<MMDeletionNonRequestDTO>();
                var ListMMUnDeletionNonReq = new List<MMDeletionNonRequestDTO>();
                var ListMMModify = new List<MMRequestHeaderViewDTO>();
                var ListMMUnDeletion = new List<MMRequestHeaderViewDTO>();
                var ListAllMM = new List<MMRequestHeaderViewDTO>();
                var ListExtend = new List<Data.DTO.MM.SAPExtendLogDTO>();
                var ListSAPModify = new List<Data.DTO.MM.ViewSAPModifyLogDTO>();


                if (GetWorkflowRole=="CEG" || GetWorkflowRole == "BPO")
                {
         
                   ListMM = GetMMHeaderForApproval(Email.Trim(), Jenis,GetWorkflowRole).ListMMHeaderView
                        .Where(SS => SS.Approver.Split(',')[0].Trim() == Email.Trim() && SS.WorkflowCode=="02").ToList();

                    ListAllMM = GetMMHeaderForApproval(Email.Trim(), Jenis, GetWorkflowRole).ListMMHeaderView
                      .Where(SS => SS.Approver.Split(',')[0].Trim() == Email.Trim() && SS.WorkflowCode != "02" 
                      ).ToList();
                }
                if (GetWorkflowRole == "SCCP")
                {
                    ListMM = GetMMHeaderForApproval(Email.Trim(), Jenis, GetWorkflowRole).ListMMHeaderView
                     .Where(SS => SS.Approver.Split(',')[1].Trim() == Email.Trim() && SS.WorkflowCode=="05").ToList();



                    ListAllMM = GetMMHeaderForApproval(Email.Trim(), Jenis, GetWorkflowRole).ListMMHeaderView
                       .Where(SS => SS.Approver.Split(',')[1].Trim() == Email.Trim() && SS.WorkflowCode != "05"
                       ).ToList();
                }
             
                if (GetWorkflowRole == "Buyer SCCP")
                {
                    ListMM = GetMMHeaderForApproval(Email.Trim(), Jenis, GetWorkflowRole).ListMMHeaderView
                       .Where(SS => SS.Approver.Split(',')[2].Trim() == Email.Trim() && SS.WorkflowCode=="08").ToList();

                    ListMMDeletion = GetMMHeaderForApproval(Email.Trim(), Jenis, GetWorkflowRole).ListMMHeaderView
                     .Where(SS => SS.DeletionApprover == Email.Trim() && SS.WorkflowCode=="10").ToList();

                    ListMMModify = GetMMHeaderForApproval(Email.Trim(), Jenis, GetWorkflowRole).ListMMHeaderView
                    .Where(SS => SS.ModifyApprover == Email.Trim() && SS.WorkflowCode == "18").ToList();                


                    ListMMDeletionNonReq = GetDeletionNonRequestForApprover(Email.Trim()).MMDeletionNonRequestDTO
                   .Where(SS =>SS.WorkflowStatus == "10").ToList();

                    ListMMUnDeletionNonReq = GetDeletionNonRequestForApprover(Email.Trim()).MMDeletionNonRequestDTO
                 .Where(SS => SS.WorkflowStatus == "14").ToList();

                    ListMMUnDeletion = GetMMHeaderForApproval(Email.Trim(), Jenis, GetWorkflowRole).ListMMHeaderView
                     .Where(SS => SS.DeletionApprover == Email.Trim() && SS.WorkflowCode =="14").ToList();

                    ListExtend = GetExtendForApproval(Email.Trim()).SAPExtendListDTO;
                    ListSAPModify = GetSAPModify(Email.Trim()).ViewSAPModify;


                    ListAllMM = GetMMHeaderForApproval(Email.Trim(), Jenis, GetWorkflowRole).ListMMHeaderView
                  .Where(SS => SS.Approver.Split(',')[2].Trim() == Email.Trim() && SS.WorkflowCode!="08").ToList();
                }
                if (GetWorkflowRole == "Sourcing")
                {
                    ListMM = GetMMHeaderForApproval(Email.Trim(), Jenis, GetWorkflowRole).ListMMHeaderView.ToList()

                          .Where(SS => SS.PICSourcing.Trim() == Email.Trim() && (SS.WorkflowCode == "05" || SS.WorkflowCode == "07")).ToList();

                    ListAllMM = GetMMHeaderForApproval(Email.Trim(), Jenis, GetWorkflowRole).ListMMHeaderView
                    .Where(SS => SS.PICSourcing.Trim() == Email.Trim() && (SS.WorkflowCode == "05" || SS.WorkflowCode == "07")).ToList();

                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMHeaderView = ListMM,
                    ListMMHeaderViewDeletion=ListMMDeletion,
                    SAPExtendListDTO=ListExtend,
                    ListMMHeaderViewModify = ListMMModify,
                    ListMMHeaderViewUnDeletion =ListMMUnDeletion,
                    ListMMHAll=ListAllMM,
                    MMDeletionNonRequestDTO = ListMMDeletionNonReq,
                    MMUnDeletionNonRequestDTO=ListMMUnDeletionNonReq,
                    ViewSAPModify=ListSAPModify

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


        //public GeneralContent GetExtendForApproval(string Email)
        //{
        //    try
        //    {
        //        var ListData = new List<Data.DTO.MM.SAPExtendLogDTO>();
        //        using (SqlConnection conn = new SqlConnection(GetConstring()))
        //        {
        //            conn.Open();
        //            // 1.  create a command object identifying the stored procedure
        //            SqlCommand cmd = new SqlCommand("GetExtendRequestForApprover", conn);

        //            // 2. set the command object so it knows to execute a stored procedure
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            SqlParameter SQLEmail = new SqlParameter("@Email", Email);


        //            cmd.Parameters.Add(SQLEmail);


        //            // execute the command
        //            using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
        //            {
        //                // iterate through results, printing each to console
        //                while (rdr.ReadAsync().Result)
        //                {
        //                    var DataResult = new Data.DTO.MM.SAPExtendLogDTO();
        //                    DataResult.MarcID = rdr["MarcID"].ToString();
        //                    DataResult.ExtendRequestor = rdr["ExtendRequestor"].ToString();

        //                    DataResult.ExtendApprover = rdr["ExtendApprover"].ToString();
        //                    DataResult.RequestedDated = rdr["RequestedDated"].ToString();

        //                    DataResult.WorkflowStatus = rdr["WorkflowStatus"].ToString();
        //                    DataResult.WorkflowStatusCode = rdr["WorkflowStatusCode"].ToString();
        //                    DataResult.MATNR = rdr["MATNR"].ToString();
        //                    DataResult.BWKEY = rdr["BWKEY"].ToString();
        //                    DataResult.Descriptions = rdr["MAKTX"].ToString();

        //                    ListData.Add(DataResult);
        //                }
        //            }
        //        }


        //        var Return = new GeneralContent()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            SAPExtendListDTO = ListData

        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContent()
        //        {
        //            Error = true,
        //            Message = ex.Message + " " + ex.InnerException

        //        };
        //        return Return;
        //    }
        //}

        public GeneralContent GetMMRequestForApproverTrading(string Email)
        {
            try
            {
                var GetData = MMRequestHeader.AsQueryable().Select(es => new MMRequestHeaderDTO
                {
                    RequestDate = es.RequestDate,
                    RequestorEmail = es.RequestorEmail,
                    RequestNumber = es.RequestNumber,
                    RequestorName = es.RequestorName,
                    StatusWorkflow = es.StatusWorkflow,
                    Approver=es.Approver,
                    MMNumber = es.MMNumber,
                    JenisMM=es.JenisMM,
                    IsDeleted = es.IsDeleted
                }).Where(es => es.StatusWorkflow== "02"  && es.IsDeleted == false && es.JenisMM == "Trading" && es.Approver.TrimStart().Contains(Email.TrimStart()) 
                ||
                 es.StatusWorkflow == "04" && es.IsDeleted == false &&  es.JenisMM == "Trading" && es.Approver.TrimStart().Contains(Email.TrimStart())).OrderByDescending(es => es.RequestNumber).ToList();
                
                
                //List<string> stringList = new List<string>();

                //foreach (var x in GetData)
                //{
                //    var items = x.Approver.Split(',');
                //    List<string> stringList2 = new List<string>(items);
                //    stringList = stringList2;
                //}



                var ListMM = new List<MMRequestHeaderViewDTO>();
                foreach (var x in GetData)
                {
                    var DataReturn = new MMRequestHeaderViewDTO();
                    DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy");
                    DataReturn.RequestNumber = x.RequestNumber;
                    DataReturn.RequestorName = x.RequestorName;
                    DataReturn.ApprovalStatus = x.StatusWorkflow;
                    DataReturn.StatusWorkflowDesc = GetStatusWorkflow(x.StatusWorkflow);
                    DataReturn.SAPMMNumber = x.MMNumber;
                    ListMM.Add(DataReturn);
                }
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMHeaderView = ListMM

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
        public  GeneralContent SoftDeleteMMRequest(string RequestNumber,string User)
        {
            try
            {
                var Data = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                Data.ModifiedBy=User;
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

        public GeneralContent ValidasiEdit(string RequestNumber, string Email)
        {
            try
            {

                var CheckRole = EmployeeMaster.Where(es => es.Email.Trim() == Email.Trim()).FirstOrDefault().IsRequestor;
                if(CheckRole==true )
                {
                    var CheckStatusWorkflow = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().StatusWorkflow;

                    if (CheckStatusWorkflow == "01")
                    {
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
                            Message = "The Request is not Editable"

                        };
                        return Return;
                    }
                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Message = "You Have no Rights To View The Request"
                        //sssas
                    };
                    return Return;
                }
            }
            catch(Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent CheckAuth(string Email)
        {
            try
            {
                if(Email== ConfigurationManager.AppSettings["PICConfig"])
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Code = 200,
                        Message = "OK"

                    };
                    return Return;
                }
                else
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Code=301,
                        Message = "You Dont Have Permission To Do Such Action"

                    };
                    return Return;

                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code=500,
                    Message ="Service Error Occured : "+ ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent UpdateMMWFRole(int EmployeeID, string WorkflowRole, string Requestor)
        {
            try
            {
                var Data = EmployeeMaster.Where(es => es.Employee_ID == EmployeeID).FirstOrDefault();
                Data.WorkflowRole = WorkflowRole;
                if(Requestor=="Requestor")
                {
                    Data.IsRequestor = true;
                }
                else
                {
                    Data.IsRequestor = false;
                }

                Entry(Data).State = EntityState.Modified;

                SaveChanges();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Code = 200,
                    Message = "Data Have Been Updated"

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Code = 500,
                    Message = "Service Error Occured : " + ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent GetMMWorkflowConfigService(string Email)
        {
            try
            {


                var ListData = new List<MMWorkflowConfigDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetMMWorkflowConfig", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@Email", Email));

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMWorkflowConfigDTO();
                            DataResult.EmployeeID = Convert.ToInt32(rdr["EmployeeID"].ToString());
                            DataResult.EmployeeName = rdr["EmployeeName"].ToString();
                            DataResult.Email = rdr["Email"].ToString();
                            DataResult.WorkflowRole = rdr["WorkflowRole"].ToString();
                            DataResult.IsRequestor = rdr["IsRequestor"].ToString();

                            ListData.Add(DataResult);
                        }
                    }
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Code = 200,
                        Message = "OK",
                        ListMMWorkflowConfigView = ListData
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


        public GeneralContent GetHierarkiMM(string Email)
        {
            try
            {


                var ListData = new List<MMHierarkiApproval>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetHierarkiMM", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@Email", Email));

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMHierarkiApproval();
                            DataResult.Id = Convert.ToInt32(rdr["Id"].ToString());
                            DataResult.MaterialGroup= rdr["MaterialGroup"].ToString();
                            DataResult.CEG = rdr["CEG"].ToString();
                            DataResult.SourcingLead= rdr["SourcingLead"].ToString();
                            DataResult.DisposisiSourcingLead = rdr["DisposisiSourcingLead"].ToString();
                            DataResult.EmailSourcing = rdr["EmailSourcing"].ToString();
                            DataResult.DisposisiEmailSourcing = rdr["DisposisiEmailSourcing"].ToString();
                            DataResult.BuyerSCCP = rdr["BuyerSCCP"].ToString();
                            DataResult.DisposisiBuyerSCCP = rdr["DisposisiBuyerSCCP"].ToString();

                            ListData.Add(DataResult);
                        }
                    }
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Code = 200,
                        Message = "OK",
                        ListHierarkiMM = ListData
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

        public GeneralContent SkipApprovalToBuyerSCCP(string RequestNumber, string User, string Reason)
        {
            try
            {
                var GetHeader = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                var GetBuyer = GetHeader.Approver.Split(',')[2].ToString();
                GetHeader.StatusWorkflow = "08";
                var WorkflowLogA = new MMWorkflowLog()
                {
                    ModifiedBy = User,
                    ModifiedDated = DateTime.Now,
                    Reason = Reason,
                    StatusWorkflow = "Skip Approval To Buyer Review",
                    RequestNumber = RequestNumber,
                    Step = 8,
                    Actor = User
                };
                var WorkflowLog = new MMWorkflowLog()
                {
                    ModifiedBy=User,
                    ModifiedDated=DateTime.Now,
                    Reason=Reason,
                    StatusWorkflow="Buyer SCCP Review",
                    RequestNumber=RequestNumber,
                    Step=8,
                    Actor=GetBuyer
                   
                };
                Entry(GetHeader).State = EntityState.Modified;
                MMWorkflowLog.Add(WorkflowLogA);
                MMWorkflowLog.Add(WorkflowLog);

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

                public GeneralContent DeletionSubmit(string RequestNumber, string Email, string Reason,string Status)
        {
            try
            {
                //BLOCK REQUEST
                if (Status == "Blocked Request")
                {

                    var GetDataHeader = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    GetDataHeader.DeletionApprover = System.Configuration.ConfigurationManager.AppSettings["MMDeletionApprover"];
                    GetDataHeader.StatusWorkflow = "10";
                    GetDataHeader.RequestDate = DateTime.Now;
                    GetDataHeader.ModifiedBy = Email;
                    GetDataHeader.ModifyDated = DateTime.Now;

                    var DataMMWorkflowLog = new MMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        StatusWorkflow = "Deletion Review By Buyer SCCP",
                        Reason = Reason,
                        Step=10

                    };

                    var SLALog = new SLALogDated()
                    {
                        RequestNumber=RequestNumber,
                        RequestedDated=DateTime.Now,
                        StatusApproval="10",
                        RequestType=10
                    };

                    Entry(GetDataHeader).State = EntityState.Modified;
                    MMWorkflowLog.Add(DataMMWorkflowLog);
                    SLALogDated.Add(SLALog);
                    SaveChanges();
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Request For Deletion Have Been Submited To Buyer SCCP"

                    };
                    return Return;

                }
                else
                {
                   var data = UnDeletionSubmit(RequestNumber,Email,Reason,Status);
                    if (data.Error == true)
                    {
                        var Return = new GeneralContent()
                        {
                            Error = true,
                            Message = "Service UnDeleteion Error Occured : " + data.Message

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


        public GeneralContent DeletionSubmit2(string RequestNumber, string Email, string Reason, string Status)
        {
            try
            {
                //BLOCK REQUEST
                if (Status == "Blocked Request")
                {

                    var GetDataHeader = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetDataDetail= MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    GetDataHeader.DeletionApprover = System.Configuration.ConfigurationManager.AppSettings["MMDeletionApprover"];
                    GetDataHeader.StatusWorkflow = "10";
                    GetDataHeader.RequestDate = DateTime.Now;
                    GetDataHeader.ModifiedBy = Email;
                    GetDataHeader.ModifyDated = DateTime.Now;

                    GetDataDetail.PurposeDeletion = Reason;

                    var DataMMWorkflowLog = new MMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        ModifiedBy = Email,
                        Actor= System.Configuration.ConfigurationManager.AppSettings["MMDeletionApprover"],
                        ModifiedDated = DateTime.Now,
                        StatusWorkflow = "Deletion Review By Buyer SCCP",
                        Reason = Reason,
                        Step = 10

                    };

                    var SLALog = new SLALogDated()
                    {
                        RequestNumber = RequestNumber,
                        RequestedDated = DateTime.Now,
                        StatusApproval = "10",
                        RequestType = 10
                    };

                    Entry(GetDataHeader).State = EntityState.Modified;
                    Entry(GetDataDetail).State = EntityState.Modified;

                    MMWorkflowLog.Add(DataMMWorkflowLog);
                    SLALogDated.Add(SLALog);
                    SaveChanges();
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Request For Deletion Have Been Submited To Buyer SCCP"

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
                            Message = "Service UnDeleteion Error Occured : " + data.Message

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
        public GeneralContent UnDeletionSubmit(string RequestNumber, string Email, string Reason,string Status)
        {
            try
            {
                var GetDataHeader = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                var GetDataDetail = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                GetDataDetail.PurposeDeletion = Reason;

                GetDataHeader.DeletionApprover = System.Configuration.ConfigurationManager.AppSettings["MMDeletionApprover"];
                GetDataHeader.StatusWorkflow = "14";
                GetDataHeader.RequestDate = DateTime.Now;
                GetDataHeader.ModifiedBy = Email;
                GetDataHeader.ModifyDated = DateTime.Now;

                var DataMMWorkflowLog = new MMWorkflowLog()
                {
                    RequestNumber = RequestNumber,
                    ModifiedBy = Email,
                    Actor= System.Configuration.ConfigurationManager.AppSettings["MMDeletionApprover"],
                    ModifiedDated = DateTime.Now,
                    StatusWorkflow = "UnDeletion Review By Buyer SCCP",
                    Reason = Reason,
                    Step=14

                };

              
                var SLALog = new SLALogDated()
                {
                    RequestNumber = RequestNumber,
                    RequestedDated = DateTime.Now,
                    RequestType = 14,
                    StatusApproval = "14"
                };
                Entry(GetDataDetail).State = EntityState.Modified;
                Entry(GetDataHeader).State = EntityState.Modified;
                MMWorkflowLog.Add(DataMMWorkflowLog);
                SLALogDated.Add(SLALog);
                SaveChanges();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "Request For UnDeletion Have Been Submited To Buyer SCCP"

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

        public GeneralContent RejectNonRequest(RejectRequestNonRequestDTO Data,string Email)
        {
            try
            {
                if(Data.TypeRequest=="Modify Request")
                {
                    var GetData = SAPModifyLog.Where(es => es.MATNR == Data.MATNR && es.BWKEY == Data.PlantCode).FirstOrDefault();
                    GetData.ValuationClass = Data.ValuationClass;
                    GetData.BWKEY = Data.PlantCode;
                    GetData.UOM = Data.UOM;
                    GetData.MaterialDescription = Data.MaterialDescription;
                    GetData.MaterialGroup = Data.MaterialGroup;
                    GetData.WorkflowStatus = "Rejected By Buyer SCCP";
                    GetData.WorkflowStatusCode = 3;

                    var DataWorkflowLog = new MMWorkflowLog()
                    {
                        RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                        ModifiedBy = Email,
                        Actor = Email,
                        StatusWorkflow="Rejected By Buyer SCCP",
                        ModifiedDated = DateTime.Now,
                        Reason = Data.Reason,
                        Step = 3
                    };

                    var dataDetail = new MMRequestDetail()
                    {
                        RequestNumber = Data.MATNR,
                        Purpose = Data.Purpose,
                        MaterialDescription = Data.MaterialDescription,
                        MaterialGroup = Data.MaterialGroup,
                        UOM = Data.UOM,
                        ValuationClass = Data.ValuationClass,
                        PurchasingGroup = Data.PurchasingGroup,
                        PlantCode = Data.PlantCode
                    };

                    var WriteSLASAPLog = new SLASAPLog()
                    {
                        RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                        RequestedDated = GetData.RequestedDated,
                        LastApprovedDated = DateTime.Now.Date,
                        StatusApproval = "Modify Reject",
                        RequestType = 5,
                        ProgressDated = HitungHariKerja(GetData.RequestedDated, DateTime.Now)

                    };

                    MMWorkflowLog.Add(DataWorkflowLog);
                    SLASAPLog.Add(WriteSLASAPLog);

                    SAPModifyLog.Remove(GetData);

                    SaveChanges();
                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Production")
                    {

                        var EmailServices = _EmailServices.EmailSender(Email, Data.RequestorEmail, "SAP MM/SM Rejection Notification",
          dataDetail, null, 3, Data.RequestNumber, Data.Reason, null);


                    }
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Request Have Been Rejected"

                    };
                    return Return;
                }

                if (Data.TypeRequest == "Deletion Request" || Data.TypeRequest=="UnDeletion Request")
                {
                    var GetStatus = MMDeletionNonRequest.Where(es => es.RequestNumber== Data.MATNR && es.Plant==Data.PlantCode).FirstOrDefault();


                    var DataWorkflowLog = new MMWorkflowLog()
                    {
                        RequestNumber = Data.MATNR+"-"+Data.PlantCode,
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Data.Reason,
                        Step = 103
                    };
                    var WriteSLASAPLog = new SLASAPLog()
                    {
                        RequestNumber = Data.MATNR + "-" + Data.PlantCode,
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
                        WriteSLASAPLog.RequestType= 3;

                    }

                    var dataDetail = new MMRequestDetail()
                    {
                        RequestNumber = Data.MATNR,
                        Purpose = Data.Purpose,
                        MaterialDescription = Data.MaterialDescription,
                        MaterialGroup = Data.MaterialGroup,
                        UOM = Data.UOM,
                        ValuationClass = Data.ValuationClass,
                        PurchasingGroup = Data.PurchasingGroup,
                        PlantCode = Data.PlantCode
                    };


                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Production")
                    {

                        var EmailServices = _EmailServices.EmailSender(Email, Data.RequestorEmail, "SAP MM/SM Rejection Notification",
          dataDetail, null, 3, Data.RequestNumber, Data.Reason, null);


                    }
                    MMWorkflowLog.Add(DataWorkflowLog);
                    MMDeletionNonRequest.Remove(GetStatus);//s
                    SLASAPLog.Add(WriteSLASAPLog);
                    SaveChanges();
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Request Have Been Rejected"

                    };
                    return Return;
                }
                else
                {
                    var getDataExtend = SAPExtendLogxs.Where(es => es.MATNR == Data.MATNR && es.BWKEY == Data.PlantCode).FirstOrDefault();
   
                    var DataWorkflowLog = new MMWorkflowLog()
                    {
                        RequestNumber = Data.MATNR+"-"+Data.PlantCode,
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Data.Reason,
                        Step = 103,
                        StatusWorkflow="Extend Request is Rejected"
                    };

                    var WriteSLASAPLog = new SLASAPLog()
                    {
                        RequestNumber=Data.MATNR+"-"+Data.PlantCode,
                        RequestedDated=getDataExtend.RequestedDated,
                        LastApprovedDated = DateTime.Now.Date,
                        StatusApproval="Extend Reject",
                        RequestType=4,
                        ProgressDated = HitungHariKerja(getDataExtend.RequestedDated, DateTime.Now)

                };


                    var GetDetailMM = MMMaterialNumber.Where(es => es.MATNR == Data.MATNR && es.BWKEY == Data.PlantCode).FirstOrDefault();



                    SAPExtendLogxs.Remove(getDataExtend);//s
                    MMWorkflowLog.Add(DataWorkflowLog);
                    SLASAPLog.Add(WriteSLASAPLog);


                    SaveChanges();

                    var dataDetail = new MMRequestDetail()
                    {
                        RequestNumber = GetDetailMM.MATNR,
                        Purpose = "Extend Request To All Plant",
                        MaterialDescription = GetDetailMM.MAKTX,
                        MaterialGroup = GetDetailMM.MATKL,
                        UOM = GetDetailMM.MEINS,
                        ValuationClass = GetDetailMM.BKLAS,
                        PurchasingGroup = GetDetailMM.EKGRP,
                        PlantCode = GetDetailMM.BWKEY
                    };
                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Production")
                    {

                        var EmailServices = _EmailServices.EmailSender(Email, Data.RequestorEmail, "SAP MM/SM Rejection Notification",
          dataDetail, null, 3, Data.RequestNumber, Data.Reason, null);


                    }
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "Request Have Been Rejected"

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

        public GeneralContent SubmitExtendNonRequest(ReqNewExtend Data, string Email)
        {
            try
            {//sassasas



                var GetStatus = SAPModifyLog.Where(es => es.MATNR == Data.MATNR && es.BWKEY == Data.BWKEY && es.WorkflowStatusCode == 0 ||
                es.MATNR == Data.MATNR && es.BWKEY == Data.BWKEY && es.WorkflowStatusCode == 1
                ).Any();
                var GetExisted = SAPExtendLogxs.Where(es => es.MATNR == Data.MATNR && es.BWKEY==Data.BWKEY).Any();
                var GetExistedDeletion = MMDeletionNonRequest.Where(es => es.RequestNumber == Data.MATNR && es.Plant == Data.BWKEY).Any();

                if (GetExisted==true || GetExistedDeletion==true || GetStatus==true)
                {
                    var Returnx = new GeneralContent()
                    {
                        Error = true,
                        Message = "Already On Process in Another Active Workflow"

                    };
                    return Returnx;
                }

                var ExtendApprover = System.Configuration.ConfigurationManager.AppSettings["MMExtendApprover"];
                var data = new SAPExtendLog()
                {
                    MarcID = Convert.ToInt64(Data.MARCId),
                    MATNR=Data.MATNR,
                    BWKEY=Data.BWKEY,
                    ExtendRequestor = Email,
                    RequestedDated = DateTime.Now,
                    ReasonForExtend = "Set To All",
                    ExtendApprover = ExtendApprover,
                    ApprovedDated=null,
                    WorkflowStatus="Submit For Extend Review",
                    WorkflowStatusCode=1

                };
                var WorkflowLog = new MMWorkflowLog()
                {
                    Reason = "Extend To All Plant",
                    RequestNumber = Data.MATNR+"-"+Data.BWKEY,
                    StatusWorkflow = "Submit For Extend Review",
                    ModifiedDated = DateTime.Now,
                    ModifiedBy = Email,
                    Actor = Email,
                    Step = 1


                };
                var WorkflowLog_2 = new MMWorkflowLog()
                {
                    RequestNumber = Data.MATNR+"-"+Data.BWKEY,
                    StatusWorkflow = "Waiting For Approval",
                    ModifiedDated = DateTime.Now,
                    ModifiedBy = Email,
                    Actor = ExtendApprover,
                    Step = 2


                };

                MMWorkflowLog.Add(WorkflowLog);
                MMWorkflowLog.Add(WorkflowLog_2);
                SAPExtendLogxs.Add(data);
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
                    Message = "Service Error Occured : " + ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent GETSAPSLALog(RequestSAPSLA Entity)
        {
            try
            {
                var ListSLAExtend = SLASAPLog.Select(es => new SLASAPLogDTO
                {
                    SLASAPId=es.SLASAPId,
                    RequestNumber=es.RequestNumber,
                    RequestedDated=es.RequestedDated,
                    LastApprovedDated=es.LastApprovedDated,
                    StatusApproval=es.StatusApproval,
                    RequestType=es.RequestType,
                    ProgressDated=es.ProgressDated
                }).Where(es => es.RequestType==4 && es.RequestNumber == Entity.MATNR + "-" + Entity.BWKEY).AsEnumerable().
                Select(x=>new ViewSLASAPLogDTO
                {
                    SLASAPId = x.SLASAPId,
                    RequestNumber = x.RequestNumber,
                    RequestedDated = x.RequestedDated.ToString(),
                    LastApprovedDated = x.LastApprovedDated.ToString(),
                    StatusApproval = x.StatusApproval,
                    RequestType = x.RequestType,
                    ProgressDated = x.ProgressDated

                }).ToList();

                var ListSLAModify= SLASAPLog.Select(es => new SLASAPLogDTO
                {
                    SLASAPId = es.SLASAPId,
                    RequestNumber = es.RequestNumber,
                    RequestedDated = es.RequestedDated,
                    LastApprovedDated = es.LastApprovedDated,
                    StatusApproval = es.StatusApproval,
                    RequestType = es.RequestType,
                    ProgressDated = es.ProgressDated
                }).Where(es => es.RequestType == 5 && es.RequestNumber == Entity.MATNR + "-" + Entity.BWKEY).AsEnumerable().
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

                var ListSLADeletion= SLASAPLog.Select(es => new SLASAPLogDTO
                {
                    SLASAPId = es.SLASAPId,
                    RequestNumber = es.RequestNumber,
                    RequestedDated = es.RequestedDated,
                    LastApprovedDated = es.LastApprovedDated,
                    StatusApproval = es.StatusApproval,
                    RequestType = es.RequestType,
                    ProgressDated = es.ProgressDated
                }).Where(es => es.RequestType == 2 && es.RequestNumber == Entity.MATNR + "-" + Entity.BWKEY).AsEnumerable().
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

                var ListSLAUnDeletion = SLASAPLog.Select(es => new SLASAPLogDTO
                {
                    SLASAPId = es.SLASAPId,
                    RequestNumber = es.RequestNumber,
                    RequestedDated = es.RequestedDated,
                    LastApprovedDated = es.LastApprovedDated,
                    StatusApproval = es.StatusApproval,
                    RequestType = es.RequestType,
                    ProgressDated = es.ProgressDated
                }).Where(es => es.RequestType == 3 && es.RequestNumber == Entity.MATNR + "-" + Entity.BWKEY).AsEnumerable().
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
                    ListViewSLASAPExtend=ListSLAExtend,
                    ListViewSLASAPModify= ListSLAModify,
                    ListViewSLASAPDeletion= ListSLADeletion,
                     ListViewSLASAPUndeletion= ListSLAUnDeletion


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

                public GeneralContent ApproveNonRequest(RejectRequestNonRequestDTO Data, string Email)
        {
            try
            {
                if(Data.TypeRequest=="Modify Request")
                {
                   

                    var dataDetail = new MMRequestDetail()
                    {
                        RequestNumber = Data.MATNR,
                        Purpose = Data.Reason,
                        MaterialDescription = Data.MaterialDescription,
                        MaterialGroup = Data.MaterialGroup,
                        UOM = Data.UOM,
                        ValuationClass = Data.ValuationClass,
                        PurchasingGroup = string.IsNullOrEmpty(Data.PurchasingGroup) ? "" : Data.PurchasingGroup,
                        PlantCode = Data.PlantCode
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
                        PlantCode = Data.PlantCode
                    };
                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                  


                    var SAPDeletion = APIHelper.SAPConnectionNonReqModifyMM(dataDetail);

                    if (SAPDeletion.Code == 200)
                    {
                        var SAPReturns = new SAPAPIReturn()
                        {
                            MATNR = SAPDeletion.DataAPI.ROW.MATNR,
                            MSGTX = SAPDeletion.DataAPI.ROW.MSGTX,
                            MSGID = SAPDeletion.DataAPI.ROW.MSGID,
                            MSGTY = SAPDeletion.DataAPI.ROW.MSGTY
                            //SSASA
                        };

                        if (SAPDeletion.DataAPI.ROW.MSGTY == "E")
                        {


                            var DataSAPLog = new MMSAPLog()
                            {
                                TipeRequest = 5,
                                Env = environment,
                                PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                UrlSAP = SAPDeletion.SAPUrl,
                                Messagess = SAPDeletion.DataAPI.ROW.MSGTX,
                                isError = true,
                                Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                LogDated = DateTime.Now

                            };
                            var WorkflowLog = new MMWorkflowLog()
                            {
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                StatusWorkflow = "Modify Approval Is Counter Some Error from SAP " + SAPDeletion.DataAPI.ROW.MSGTX,
                                ModifiedBy = Email,
                                Actor = Email,

                                ModifiedDated = DateTime.Now,
                                Step = 11
                            };
                            MMSAPLog.Add(DataSAPLog);
                            MMWorkflowLog.Add(WorkflowLog);
                            SaveChanges();

                            if (environment == "Development")
                            {
                                var Returns = new GeneralContent()
                                {
                                    Error = true,
                                    Message = "Modify MM Non Request Cannot Be Done On SAP Because Some Failure : " + SAPDeletion.DataAPI.ROW.MSGTX + " " + SAPDeletion.SAPUrl

                                };
                                return Returns;
                            }
                            else
                            {
                                var EmailServicess = _EmailServices.EmailSender(Email, Data.RequestorEmail, "SAP MM/SM Modify Failure Notification",
                      dataDetail, null, 9, Data.RequestNumber, Data.Reason, null);
                                var Returnx = new GeneralContent()

                                {
                                    Error = true,
                                    Code = 500,
                                    Message = "Modify MM Cannot Be Done On SAP Because Some Failure : " + SAPDeletion.DataAPI.ROW.MSGTX + " " + SAPDeletion.SAPUrl

                                };
                                return Returnx;
                            }
                        }
                        else
                        {
                            var DataSAPLog = new MMSAPLog()
                            {
                                TipeRequest = 5,
                                PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                Env = environment,
                                UrlSAP = SAPDeletion.SAPUrl,
                                isError = false,
                                Messagess = SAPDeletion.Reason,
                                Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                LogDated = DateTime.Now

                            };

                            var DataWorkflowLogx = new MMWorkflowLog()
                            {
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                ModifiedBy = Email,
                                Actor = Email,
                                ModifiedDated = DateTime.Now,
                                Reason = Data.Reason,
                                Step = 4,
                                StatusWorkflow = "Modify Request is Approved By Buyer SCCP"
                            };
                            var GetDataModify = SAPModifyLog.Where(es => es.MATNR == Data.MATNR && es.BWKEY == Data.PlantCode).FirstOrDefault();

                            var WriteSLASAPLog = new SLASAPLog()
                            {
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                RequestedDated = GetDataModify.RequestedDated,
                                LastApprovedDated = DateTime.Now.Date,
                                StatusApproval = "Modify Approve",
                                RequestType = 5,
                                ProgressDated = HitungHariKerja(GetDataModify.RequestedDated, DateTime.Now)

                            };

                            var GetDetailMM = MMMaterialNumber.Where(es => es.MATNR == Data.MATNR && es.BWKEY == Data.PlantCode).FirstOrDefault();
                            GetDetailMM.BWKEY = Data.PlantCode;
                            GetDetailMM.MEINS = Data.UOM;
                            GetDetailMM.BKLAS = Data.ValuationClass;
                            GetDetailMM.MAKTX = Data.MaterialDescription;
                            GetDetailMM.MATKL = Data.MaterialGroup;

                            MMSAPLog.Add(DataSAPLog);
                            MMWorkflowLog.Add(DataWorkflowLogx);
                            SLASAPLog.Add(WriteSLASAPLog);
                            SAPModifyLog.Remove(GetDataModify);//s
                            Entry(GetDetailMM).State = EntityState.Modified;

                            SaveChanges();
                            var EmailServices = _EmailServices.EmailSender(Email, Data.RequestorEmail, "SAP MM/SM Approval Notification",
      dataDetail, null, 10, Data.RequestNumber, Data.Reason, null);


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
                        var DataSAPLog = new MMSAPLog()
                        {
                            TipeRequest = 5,
                            PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                            Env = environment,
                            UrlSAP = SAPDeletion.SAPUrl,
                            isError = true,
                            Messagess = SAPDeletion.Reason,
                            Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                            RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                            LogDated = DateTime.Now

                        };
                        var WorkflowLog = new MMWorkflowLog()
                        {
                            RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                            StatusWorkflow = "Modify Request is Counter Some Error From SAP",
                            ModifiedBy = Email,
                            Actor = Email,
                            ModifiedDated = DateTime.Now,
                            Step = 11
                        };
                        MMWorkflowLog.Add(WorkflowLog);
                        MMSAPLog.Add(DataSAPLog);
                        SaveChanges();
                        var Return = new GeneralContent()
                        {
                            Error = true,
                            Message = SAPDeletion.Reason

                        };
                        return Return;
                    }
                }
                if (Data.TypeRequest == "Deletion Request" || Data.TypeRequest == "UnDeletion Request")
                {
                    var GetStatus = MMDeletionNonRequest.Where(es => es.RequestNumber == Data.RequestNumber && es.Plant == Data.PlantCode).FirstOrDefault();


                    var DataWorkflowLog = new MMWorkflowLog()
                    {
                        RequestNumber = Data.MATNR+"-"+Data.PlantCode,
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Data.Reason,
                        Step = 103
                    };
                    var WriteSLASAPLog = new SLASAPLog()
                    {
                        RequestNumber = Data.MATNR + "-" + Data.PlantCode,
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

                    var dataDetail = new MMRequestDetail()
                    {
                        RequestNumber = Data.MATNR,
                        Purpose = Data.Purpose,
                        MaterialDescription = Data.MaterialDescription,
                        MaterialGroup = Data.MaterialGroup,
                        UOM = Data.UOM,
                        ValuationClass = Data.ValuationClass,
                        PurchasingGroup = Data.PurchasingGroup,
                        PlantCode = Data.PlantCode
                    };
                    var DataSAP = new MMNonRequestDetail()
                    {
                        MATNR = Data.MATNR,
                        RequestNumber = Data.RequestNumber,
                        Purpose = Data.Purpose,
                        MaterialDescription = Data.MaterialDescription,
                        MaterialGroup = Data.MaterialGroup,
                        UOM = Data.UOM,
                        ValuationClass = Data.ValuationClass,
                        PurchasingGroup = string.IsNullOrEmpty(Data.PurchasingGroup) ? "" : Data.PurchasingGroup,
                        PlantCode = Data.PlantCode
                    };

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    //DELETION
                    if (GetStatus.WorkflowStatus == "10")
                    {

                        var SAPDeletion = APIHelper.SAPNonReqConnectionMM(DataSAP, 10);

                        if (SAPDeletion.Code == 200)
                        {
                            var SAPReturns = new SAPAPIReturn()
                            {
                                MATNR = SAPDeletion.DataAPI.ROW.MATNR,
                                MSGTX = SAPDeletion.DataAPI.ROW.MSGTX,
                                MSGID = SAPDeletion.DataAPI.ROW.MSGID,
                                MSGTY = SAPDeletion.DataAPI.ROW.MSGTY
                                //SSASA
                            };

                            if (SAPDeletion.DataAPI.ROW.MSGTY == "E")
                            {


                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                    UrlSAP = SAPDeletion.SAPUrl,
                                    Messagess = SAPDeletion.DataAPI.ROW.MSGTX,
                                    isError = true,
                                    Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                    RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                    LogDated = DateTime.Now

                                };
                                var WorkflowLog = new MMWorkflowLog()
                                {
                                    RequestNumber = Data.MATNR+"-"+Data.PlantCode,
                                    StatusWorkflow = "Deletion Approval Is Counter Some Error from SAP " + SAPDeletion.DataAPI.ROW.MSGTX,
                                    ModifiedBy = Email,
                                    Actor = Email,
                                    ModifiedDated = DateTime.Now,
                                    Step = 11
                                };

                                MMSAPLog.Add(DataSAPLog);
                                MMWorkflowLog.Add(WorkflowLog);
                                SaveChanges();

                                if (environment == "Development")
                                {
                                    var Returns = new GeneralContent()
                                    {
                                        Error = true,
                                        Message = "Deletion MM Non Request Cannot Be Done On SAP Because Some Failure : " + SAPDeletion.DataAPI.ROW.MSGTX + " " + SAPDeletion.SAPUrl

                                    };
                                    return Returns;
                                }
                                else
                                {
                                    var EmailServicess = _EmailServices.EmailSender(Email, Data.RequestorEmail, "SAP MM/SM Deletion Failure Notification",
                          dataDetail, null, 9, Data.RequestNumber, Data.Reason, null);
                                    var Returnx = new GeneralContent()

                                    {
                                        Error = true,
                                        Code = 500,
                                        Message = "Deletion MM Cannot Be Done On SAP Because Some Failure : " + SAPDeletion.DataAPI.ROW.MSGTX + " " + SAPDeletion.SAPUrl

                                    };
                                    return Returnx;
                                }
                            }
                            else
                            {
                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                    UrlSAP = SAPDeletion.SAPUrl,
                                    isError = false,
                                    Messagess = SAPDeletion.Reason,
                                    Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                    RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                    LogDated = DateTime.Now

                                };
                                var WorkflowLog = new MMWorkflowLog()
                                {
                                    RequestNumber = Data.MATNR+"-"+Data.PlantCode,
                                    StatusWorkflow = "Deletion Request is Approved",
                                    ModifiedBy = Email,
                                    Actor = Email,
                                    ModifiedDated = DateTime.Now,
                                    Step = 11
                                };
                                var GetMMNumber = MMMaterialNumber.Where(es => es.MATNR == Data.MATNR && es.BWKEY == Data.PlantCode).FirstOrDefault();
                                GetMMNumber.LVORM = "X";
                                Entry(GetMMNumber).State = EntityState.Modified;

                                MMWorkflowLog.Add(WorkflowLog);
                                MMSAPLog.Add(DataSAPLog);
                                SLASAPLog.Add(WriteSLASAPLog);
                                MMDeletionNonRequest.Remove(GetStatus);//s
                                SaveChanges();
                                var EmailServices = _EmailServices.EmailSender(Email, Data.RequestorEmail, "SAP MM/SM Approval Notification",
          dataDetail, null, 10, Data.RequestNumber, Data.Reason, null);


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
                            var DataSAPLog = new MMSAPLog()
                            {
                                TipeRequest = 2,
                                Env = environment,
                                UrlSAP = SAPDeletion.SAPUrl,
                                PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                isError = true,
                                Messagess = SAPDeletion.Reason,
                                Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                RequestNumber = Data.RequestNumber,
                                LogDated = DateTime.Now

                            };
                            var WorkflowLog = new MMWorkflowLog()
                            {
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                StatusWorkflow = "Deletion Request is Counter Some Error From SAP",
                                ModifiedBy = Email,
                                Actor = Email,
                                ModifiedDated = DateTime.Now,
                                Step = 11
                            };
                            MMWorkflowLog.Add(WorkflowLog);
                            MMSAPLog.Add(DataSAPLog);
                            SaveChanges();
                            var Return = new GeneralContent()
                            {
                                Error = true,
                                Message = SAPDeletion.Reason

                            };
                            return Return;
                        }

                    }
                  
                    //UNDELETION
                    else
                    {
                        var SAPDeletion = APIHelper.SAPNonReqConnectionMM(DataSAP, 14);


                        if (SAPDeletion.Code == 200)
                        {

                            if (SAPDeletion.DataAPI.ROW.MSGTY == "E")
                            {


                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    UrlSAP = SAPDeletion.SAPUrl,
                                    PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                    Messagess = SAPDeletion.DataAPI.ROW.MSGTX,
                                    isError = true,
                                    Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                    RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                    LogDated = DateTime.Now

                                };
                                var WorkflowLog = new MMWorkflowLog()
                                {
                                    RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                    StatusWorkflow = "UnDeletion  Approval Is Counter Some Error from SAP " + SAPDeletion.DataAPI.ROW.MSGTX,
                                    ModifiedBy = Email,
                                    Actor = Email,
                                    ModifiedDated = DateTime.Now,
                                    Step = 11
                                };

                                MMSAPLog.Add(DataSAPLog);
                                MMWorkflowLog.Add(WorkflowLog);
                                SaveChanges();
                                if (environment == "Development")
                                {
                                    var Returns = new GeneralContent()
                                    {
                                        Error = true,
                                        Message = "UnDeletion  MM Non Request Cannot Be Done On SAP Because Some Failure : " + SAPDeletion.DataAPI.ROW.MSGTX + " " + SAPDeletion.SAPUrl

                                    };
                                    return Returns;
                                }
                                else
                                {
                                    var EmailServicess = _EmailServices.EmailSender(Email, Data.RequestorEmail, "SAP MM/SM UnDeletion Failure Notification",
                          dataDetail, null, 9, Data.RequestNumber, Data.Reason, null);
                                    var Returnx = new GeneralContent()

                                    {
                                        Error = true,
                                        Code = 500,
                                        Message = "UnDeletion MM Cannot Be Done On SAP Because Some Failure : " + SAPDeletion.DataAPI.ROW.MSGTX + " " + SAPDeletion.SAPUrl

                                    };
                                    return Returnx;
                                }
                            }
                            else
                            {
                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    UrlSAP = SAPDeletion.SAPUrl,
                                    PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                    isError = false,
                                    Messagess = SAPDeletion.Reason,
                                    Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                    RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                    LogDated = DateTime.Now

                                };
                                var WorkflowLog = new MMWorkflowLog()
                                {
                                    RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                    StatusWorkflow = "UnDeletion Request is Approved",
                                    ModifiedBy = Email,
                                    Actor = Email,
                                    ModifiedDated = DateTime.Now,
                                    Step = 11
                                };
                                var GetMMNumber = MMMaterialNumber.Where(es => es.MATNR == Data.MATNR && es.BWKEY == Data.PlantCode).FirstOrDefault();
                                GetMMNumber.LVORM = "";
                                Entry(GetMMNumber).State = EntityState.Modified;

                                MMSAPLog.Add(DataSAPLog);
                                MMDeletionNonRequest.Remove(GetStatus);//s
                                SLASAPLog.Add(WriteSLASAPLog);
                                MMWorkflowLog.Add(WorkflowLog);
                                SaveChanges();

                                var EmailServices = _EmailServices.EmailSender(Email, Data.RequestorEmail, "SAP MM/SM UnDeletion  Approval Notification",
             dataDetail, null, 14, Data.RequestNumber, Data.Reason, null);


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
                            var DataSAPLog = new MMSAPLog()
                            {
                                TipeRequest = 2,
                                PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                Env = environment,
                                UrlSAP = SAPDeletion.SAPUrl,
                                isError = true,
                                Messagess = SAPDeletion.Reason,
                                Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                LogDated = DateTime.Now

                            };
                            var WorkflowLog = new MMWorkflowLog()
                            {
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                StatusWorkflow = "UnDeletion Request is Counter Some Error From SAP",
                                ModifiedBy = Email,
                                Actor = Email,
                                ModifiedDated = DateTime.Now,
                                Step = 11
                            };
                            MMWorkflowLog.Add(WorkflowLog);
                            MMSAPLog.Add(DataSAPLog);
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
                    var getDataExtend = SAPExtendLogxs.Where(es => es.MATNR == Data.RequestNumber && es.BWKEY == Data.PlantCode).FirstOrDefault();

                    var DataWorkflowLog = new MMWorkflowLog()
                    {
                        RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                        ModifiedBy = Email,
                        Actor=Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Data.Reason,
                        Step = 103,
                        StatusWorkflow = "Extend Request is Approved"
                    };
                    var GetDetailMM = MMMaterialNumber.Where(es => es.MATNR == Data.RequestNumber && es.BWKEY == Data.PlantCode).FirstOrDefault();



                    var WriteSLASAPLog = new SLASAPLog()
                    {
                        RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                        RequestedDated = getDataExtend.RequestedDated,
                        LastApprovedDated = DateTime.Now.Date,
                        StatusApproval = "Extend Approved",
                        RequestType = 4,
                        ProgressDated = HitungHariKerja(getDataExtend.RequestedDated, DateTime.Now)

                    };


                    var dataDetail = new MMRequestDetail()
                    {
                        RequestNumber = GetDetailMM.MATNR,
                        Purpose = "Extend Request To All Plant",
                        MaterialDescription = GetDetailMM.MAKTX,
                        MaterialGroup = GetDetailMM.MATKL,
                        UOM = GetDetailMM.MEINS,
                        ValuationClass = GetDetailMM.BKLAS,
                        PurchasingGroup = GetDetailMM.EKGRP,
                        PlantCode = GetDetailMM.BWKEY
                    };
                    var DataSAP = new MMNonRequestDetail()
                    {
                        MATNR = GetDetailMM.MATNR,
                        RequestNumber = Data.RequestNumber,
                        Purpose = "Extend to All Plant",
                        MaterialDescription = GetDetailMM.MAKTX,
                        MaterialGroup = GetDetailMM.MATKL,
                        UOM = GetDetailMM.MEINS,
                        ValuationClass = GetDetailMM.BKLAS,
                        PurchasingGroup = string.IsNullOrEmpty(GetDetailMM.EKGRP) ? "" : GetDetailMM.EKGRP,
                        PlantCode = "All"
                    };
                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                    var SAPDeletion = APIHelper.ExtendSAPNonReqConnectionMM(DataSAP);

                    if (SAPDeletion.Code == 200)
                    {
                        var SAPReturns = new SAPAPIReturn()
                        {
                            MATNR = SAPDeletion.DataAPI.ROW.MATNR,
                            MSGTX = SAPDeletion.DataAPI.ROW.MSGTX,
                            MSGID = SAPDeletion.DataAPI.ROW.MSGID,
                            MSGTY = SAPDeletion.DataAPI.ROW.MSGTY
                            //SSASA
                        };

                        if (SAPDeletion.DataAPI.ROW.MSGTY == "E")
                        {


                            var DataSAPLog = new MMSAPLog()
                            {
                                TipeRequest = 4,
                                Env = environment,
                                PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                UrlSAP = SAPDeletion.SAPUrl,
                                Messagess = SAPDeletion.DataAPI.ROW.MSGTX,
                                isError = true,
                                Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                LogDated = DateTime.Now

                            };
                            var WorkflowLog = new MMWorkflowLog()
                            {
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                StatusWorkflow = "Extend Approval Is Counter Some Error from SAP " + SAPDeletion.DataAPI.ROW.MSGTX,
                                ModifiedBy = Email,
                                Actor = Email,
                                
                                ModifiedDated = DateTime.Now,
                                Step = 11
                            };
                            MMSAPLog.Add(DataSAPLog);
                            MMWorkflowLog.Add(WorkflowLog);
                            SaveChanges();

                            if (environment == "Development")
                            {
                                var Returns = new GeneralContent()
                                {
                                    Error = true,
                                    Message = "Extend MM Non Request Cannot Be Done On SAP Because Some Failure : " + SAPDeletion.DataAPI.ROW.MSGTX + " " + SAPDeletion.SAPUrl

                                };
                                return Returns;
                            }
                            else
                            {
                                var EmailServicess = _EmailServices.EmailSender(Email, Data.RequestorEmail, "SAP MM/SM Extend Failure Notification",
                      dataDetail, null, 9, Data.RequestNumber, Data.Reason, null);
                                var Returnx = new GeneralContent()

                                {
                                    Error = true,
                                    Code = 500,
                                    Message = "Extend MM Cannot Be Done On SAP Because Some Failure : " + SAPDeletion.DataAPI.ROW.MSGTX + " " + SAPDeletion.SAPUrl

                                };
                                return Returnx;
                            }
                        }
                        else
                        {
                            var DataSAPLog = new MMSAPLog()
                            {
                                TipeRequest = 4,
                                PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                                Env = environment,
                                UrlSAP = SAPDeletion.SAPUrl,
                                isError = false,
                                Messagess = SAPDeletion.Reason,
                                Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                                RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                                LogDated = DateTime.Now

                            };
                           
                          

                            MMSAPLog.Add(DataSAPLog);
                            MMWorkflowLog.Add(DataWorkflowLog);
                            SLASAPLog.Add(WriteSLASAPLog);
                            SAPExtendLogxs.Remove(getDataExtend);//s

                            SaveChanges();
                            var EmailServices = _EmailServices.EmailSender(Email, Data.RequestorEmail, "SAP MM/SM Approval Notification",
      dataDetail, null, 10, Data.RequestNumber, Data.Reason, null);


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
                        var DataSAPLog = new MMSAPLog()
                        {
                            TipeRequest = 4,
                            PayloadReturn = JsonConvert.SerializeObject(SAPDeletion.DataAPI),
                            Env = environment,
                            UrlSAP = SAPDeletion.SAPUrl,
                            isError = true,
                            Messagess = SAPDeletion.Reason,
                            Payload = JsonConvert.SerializeObject(SAPDeletion.DataPayload),
                            RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                            LogDated = DateTime.Now

                        };
                        var WorkflowLog = new MMWorkflowLog()
                        {
                            RequestNumber = Data.MATNR + "-" + Data.PlantCode,
                            StatusWorkflow = "Extend Request is Counter Some Error From SAP",
                            ModifiedBy = Email,
                            Actor = Email,
                            ModifiedDated = DateTime.Now,
                            Step = 11
                        };
                        MMWorkflowLog.Add(WorkflowLog);
                        MMSAPLog.Add(DataSAPLog);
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


        public GeneralContent Reject(string RequestNumber,string Email,string Reason)
        {
            try
            {
                var CekRole = NewGetEmployeeLogon(Email.Trim()).EmployeeDetail.WorkflowRole;
                if (CekRole == "CEG" || CekRole == "BPO")
                {
                    var DataMMWorkflowLogThree = new MMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepThree(),
                        ModifiedBy = Email,
                        Actor=Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Reason,
                        Step = 3
                    };
                    var DataMMWorkflowLogHalf = new MMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepThreeHalf(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Reason,
                        Step = 0
                    };

                 

                    var GetStatusDetail = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetStatusDetailHeader = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    DataMMWorkflowLogHalf.Actor = GetStatusDetail.RequestorEmail;
                    GetStatusDetail.StatusWorkflow = "03";
                    GetStatusDetail.ModifiedBy = Email;
                    GetStatusDetail.ModifyDated = DateTime.Now;
                    Entry(GetStatusDetail).State = EntityState.Modified;
                    MMWorkflowLog.Add(DataMMWorkflowLogThree);
                    MMWorkflowLog.Add(DataMMWorkflowLogHalf);
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Development")
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;

                    }
                    else
                    {
                        var EmailServices = _EmailServices.EmailSender(Email, GetStatusDetail.RequestorEmail, "SAP MM/SM Rejection Notification",
          GetStatusDetailHeader, null, 3, GetStatusDetail.RequestNumber, Reason, null);
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;

                    }
                      

                }
              
                if(CekRole=="Buyer SCCP")
                {
                    var getLastStatus = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().StatusWorkflow;
                    //deletion
                    if (getLastStatus == "10")
                    {
                        var DataMMWorkflowLogThree = new MMWorkflowLog()
                        {
                            RequestNumber = RequestNumber,
                            StatusWorkflow = _WorkflowStatus.MMWorkflowStepElevenb(),
                            ModifiedBy = Email,
                            Actor=Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Reason,
                            Step = 11
                        };
                      

                        MMWorkflowLog.Add(DataMMWorkflowLogThree);

                        var GetStatusDetail = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                        var GetStatusDetailHeader = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                        GetStatusDetail.StatusWorkflow = "15";
                        GetStatusDetail.ModifiedBy = Email;
                        GetStatusDetail.ModifyDated = DateTime.Now;

                        var GetLog = SLALogDated.Where(es => es.RequestNumber == RequestNumber && es.RequestType == 10 && es.LastApprovalDated == null).FirstOrDefault();
                        GetLog.LastApprovalDated = DateTime.Now;
                        GetLog.StatusApproval = "12";
                        GetLog.RequestType = 12;
                        GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);

                        Entry(GetLog).State = EntityState.Modified;

                        Entry(GetStatusDetail).State = EntityState.Modified;
                        SaveChanges();

                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                        if (environment == "Development")
                        {
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Message = "OK"

                            };
                            return Return;

                        }
                        else
                        {
                            var EmailServices = _EmailServices.EmailSender(Email, GetStatusDetail.RequestorEmail, "SAP MM/SM Rejection Notification",
              GetStatusDetailHeader, null, 3, GetStatusDetail.RequestNumber, Reason, null);
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Message = "OK"

                            };
                            return Return;

                        }
                    }
                  //undeletion
                    if(getLastStatus=="14")
                    {
                        var DataMMWorkflowLogThree = new MMWorkflowLog()
                        {
                            RequestNumber = RequestNumber,
                            StatusWorkflow = _WorkflowStatus.MMWorkflowStepFiveTeenb(),
                            ModifiedBy = Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Reason,
                            Actor=Email,
                            Step = 15
                        };


                        MMWorkflowLog.Add(DataMMWorkflowLogThree);

                        var GetStatusDetail = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                        var GetStatusDetailHeader = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                        GetStatusDetail.StatusWorkflow = "11";
                        GetStatusDetail.ModifiedBy = Email;
                        GetStatusDetail.ModifyDated = DateTime.Now;


                        var GetLog = SLALogDated.Where(es => es.RequestNumber == RequestNumber && es.RequestType == 14 && es.LastApprovalDated == null).FirstOrDefault();
                        GetLog.LastApprovalDated = DateTime.Now;
                        GetLog.StatusApproval = "14";
                        GetLog.RequestType = 14;
                        GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);

                        Entry(GetLog).State = EntityState.Modified;

                        Entry(GetStatusDetail).State = EntityState.Modified;




                        SaveChanges();

                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                        if (environment == "Development")
                        {
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Message = "OK"

                            };
                            return Return;

                        }
                        else
                        {
                            var EmailServices = _EmailServices.EmailSender(Email, GetStatusDetail.RequestorEmail, "Undeletion SAP MM/SM Rejection Notification",
              GetStatusDetailHeader, null, 3, GetStatusDetail.RequestNumber, Reason, null);
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Message = "OK"

                            };
                            return Return;

                        }
                    }

                    //modify
                    if (getLastStatus == "18")
                    {
                        var DataMMWorkflowLogThree = new MMWorkflowLog()
                        {
                            RequestNumber = RequestNumber,
                            StatusWorkflow = _WorkflowStatus.MMWorkflowStepNineTeen(),
                            ModifiedBy = Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Reason,
                            Actor=Email,
                            Step = 19
                        };

                        var getModifyLog = MMLogModify.Where(es => es.RequestNumber == RequestNumber && es.IsDeleted == false).FirstOrDefault();
                        getModifyLog.IsDeleted = true;
                        MMWorkflowLog.Add(DataMMWorkflowLogThree);

                        var GetStatusDetail = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                        var GetStatusDetailHeader = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                        GetStatusDetail.StatusWorkflow = "15";
                        GetStatusDetail.ModifiedBy = Email;
                        GetStatusDetail.ModifyDated = DateTime.Now;


                        var GetLog = SLALogDated.Where(es => es.RequestNumber == RequestNumber && es.RequestType == 18 && es.LastApprovalDated == null).FirstOrDefault();
                        GetLog.LastApprovalDated = DateTime.Now;
                        GetLog.StatusApproval = "19";
                        GetLog.RequestType = 19;
                        GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);

                        Entry(GetLog).State = EntityState.Modified;

                        Entry(GetStatusDetail).State = EntityState.Modified;
                        Entry(getModifyLog).State = EntityState.Modified;




                        SaveChanges();

                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                        if (environment == "Development")
                        {
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Message = "OK"

                            };
                            return Return;

                        }
                        else
                        {
                            var EmailServices = _EmailServices.EmailSender(Email, GetStatusDetail.RequestorEmail, "Modify SAP MM Rejection Notification",
              GetStatusDetailHeader, null, 19, GetStatusDetail.RequestNumber, Reason, null);
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Message = "OK"

                            };
                            return Return;

                        }
                    }

                    //create new
                    else
                    {
                        var DataMMWorkflowLogThree = new MMWorkflowLog()
                        {
                            RequestNumber = RequestNumber,
                            StatusWorkflow = _WorkflowStatus.MMWorkflowStepNineb(),
                            ModifiedBy = Email,
                            Actor=Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Reason,
                            Step = 9
                        };
                        var DataMMWorkflowLogHalf = new MMWorkflowLog()
                        {
                            RequestNumber = RequestNumber,
                            StatusWorkflow = _WorkflowStatus.MMWorkflowStepThreeHalf(),
                            ModifiedBy = Email,
                            ModifiedDated = DateTime.Now,
                            Reason = Reason,
                            Step = 0
                        };

                      

                        var GetStatusDetail = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                        var GetStatusDetailHeader = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                        GetStatusDetail.StatusWorkflow = "03030303";
                        GetStatusDetail.ModifiedBy = Email;
                        GetStatusDetail.ModifyDated = DateTime.Now;
                        DataMMWorkflowLogHalf.Actor = GetStatusDetail.RequestorEmail;
                        Entry(GetStatusDetail).State = EntityState.Modified;
                        MMWorkflowLog.Add(DataMMWorkflowLogThree);
                        MMWorkflowLog.Add(DataMMWorkflowLogHalf);
                        SaveChanges();

                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                        if (environment == "Development")
                        {
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Message = "OK"

                            };
                            return Return;

                        }
                        else
                        {
                            var EmailServices = _EmailServices.EmailSender(Email, GetStatusDetail.RequestorEmail, "SAP MM/SM Rejection Notification",
              GetStatusDetailHeader, null, 3, GetStatusDetail.RequestNumber, Reason, null);
                            var Return = new GeneralContent()
                            {
                                Error = false,
                                Message = "OK"

                            };
                            return Return;

                        }
                    }
                   
                }
                if(CekRole=="SCCP")
                {
                    var DataMMWorkflowLogThree = new MMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepFiveReject(),
                        ModifiedBy = Email,
                        Actor=Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Reason,
                        Step = 5
                    };
                    var DataMMWorkflowLogHalf = new MMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepThreeHalf(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Reason,
                        Step = 5
                    };

                  

                    var GetStatusDetail = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetStatusDetailHeader = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    DataMMWorkflowLogHalf.Actor = GetStatusDetail.RequestorEmail;
                    GetStatusDetail.StatusWorkflow = "030303";
                    GetStatusDetail.ModifiedBy = Email;
                    GetStatusDetail.ModifyDated = DateTime.Now;
                    Entry(GetStatusDetail).State = EntityState.Modified;
                    MMWorkflowLog.Add(DataMMWorkflowLogThree);
                    MMWorkflowLog.Add(DataMMWorkflowLogHalf);
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Development")
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;

                    }
                    else
                    {
                        var EmailServices = _EmailServices.EmailSender(Email, GetStatusDetail.RequestorEmail, "SAP MM/SM Rejection Notification",
                       GetStatusDetailHeader, null, 3, GetStatusDetail.RequestNumber, Reason, null);
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;
                    }
                }
                //sourcing
                else
                {
                    var DataMMWorkflowLogThree = new MMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepSevenReject(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Actor=Email,
                        Reason = Reason,
                        Step = 7
                    };
                    var DataMMWorkflowLogHalf = new MMWorkflowLog()
                    {
                        RequestNumber = RequestNumber,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepThreeHalf(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Reason,
                        Step = 7
                    };

                  

                    var GetStatusDetail = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetStatusDetailHeader = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    DataMMWorkflowLogHalf.Actor = GetStatusDetail.RequestorEmail;
                    GetStatusDetail.StatusWorkflow = "0303";
                    GetStatusDetail.ModifiedBy = Email;
                    GetStatusDetail.ModifyDated = DateTime.Now;
                    MMWorkflowLog.Add(DataMMWorkflowLogThree);
                    MMWorkflowLog.Add(DataMMWorkflowLogHalf);
                    Entry(GetStatusDetail).State = EntityState.Modified;
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Development")
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;

                    }
                    else
                    {
                        var EmailServices = _EmailServices.EmailSender(Email, GetStatusDetail.RequestorEmail, "SAP MM/SM Rejection Notification",
                       GetStatusDetailHeader, null, 3, GetStatusDetail.RequestNumber, Reason, null);
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;
                    }

                    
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
       
        public GeneralContent Approve(string RequestNumber, string Email,string Reason)
        {
            try
            {
                //var CheckWorkflowRole = EmployeeService.GetEmployeeLogon(Email);

                //var CheckStep = MMWorkflowLog.Select(es => new MMWorkflowLog
                //{
                //    RequestNumber = es.RequestNumber,
                //    Step=es.Step
                //}).Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                //if(CheckStep.Step==2 && CheckWorkflowRole.Employee.WorkflowRole!="CEG")
                //{
                //    var Returnx = new GeneralContent()
                //    {
                //        Error = true,
                //        Message = "Tunggu Hingga CEG Melakukan Proses Approval"
                        

                //    };
                //    return Returnx;
                //}
                //if (CheckStep.Step == 3 && CheckWorkflowRole.Employee.WorkflowRole != "SCCP")
                //{
                //    var Returnx = new GeneralContent()
                //    {
                //        Error = true,
                //        Message = "Tunggu Hingga CEG Melakukan Proses Approval"


                //    };
                //    return Returnx;
                //}
                var DataMMWorkflowLogFour = new MMWorkflowLog()
                {
                    RequestNumber = RequestNumber,
                    StatusWorkflow = _WorkflowStatus.MMWorkflowStepFour(),
                    ModifiedBy = Email,
                    ModifiedDated = DateTime.Now,
                    Reason=Reason,
                    Step=4
                };

                var DataMMWorkflowLogFive = new MMWorkflowLog()
                {
                    RequestNumber = RequestNumber,
                    StatusWorkflow = _WorkflowStatus.MMWorkflowStepFive(),
                    ModifiedBy = Email,
                    ModifiedDated = DateTime.Now,
                    Reason = Reason,
                    Step=5
                };
                MMWorkflowLog.Add(DataMMWorkflowLogFour);
                MMWorkflowLog.Add(DataMMWorkflowLogFive);

                var GetStatusDetail = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                var GetMaterialGroup= MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                GetStatusDetail.StatusWorkflow = "05";
                GetStatusDetail.ModifiedBy = Email;
                GetStatusDetail.ModifyDated = DateTime.Now;


                var SAPReturn = new SAPAPIReturn();

                var GetFinalApprover = MMWorkflowConfig.Where(es => es.MaterialGroup == GetMaterialGroup.MaterialGroup).FirstOrDefault();
                if(Email.Trim()==GetFinalApprover.SourcingLead.Trim() || Email.Trim()==GetFinalApprover.DisposisiSourcingLead.Trim())
                {
                    var CreateMMSAP = APIHelper.SAPConnectionMM(GetMaterialGroup);
                    var SAPReturns = new SAPAPIReturn()
                    {
                        MATNR= CreateMMSAP.DataAPI.ROW.MATNR,
                        MSGTX= CreateMMSAP.DataAPI.ROW.MSGTX,
                        MSGID= CreateMMSAP.DataAPI.ROW.MSGID,
                        MSGTY= CreateMMSAP.DataAPI.ROW.MSGTY
                    };
                    if (CreateMMSAP.DataAPI.ROW.MSGTY=="E")
                    {
                        var Returnx = new GeneralContent()
                        {
                            Error = true,
                            Message = CreateMMSAP.DataAPI.ROW.MSGTX,
                            SAPReturn = SAPReturn

                        };
                        return Returnx;
                    }
                    else
                    {
                        GetStatusDetail.MMNumber = CreateMMSAP.DataAPI.ROW.MATNR;
                    }
                }
              

                Entry(GetStatusDetail).State = EntityState.Modified;
                SaveChanges();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    SAPReturn=SAPReturn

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

        public GeneralContent ViewWorkflowLog(string RequestNumber)
        {
            try
            {
                var ViewWorkflow = MMWorkflowLog.Select(es => new MMWorkflowLogDTO
                {
                    WorkflowLogID=es.WorkflowLogID,
                    StatusWorkflow=es.StatusWorkflow,
                    RequestNumber=es.RequestNumber,
                    Reason=es.Reason,
                    ModifiedBy=es.ModifiedBy,
                    Actor=es.Actor,
                    ModifiedDated=es.ModifiedDated


                }).Where(es => es.RequestNumber == RequestNumber).ToList();
                var ListViewWFDTO = new List<ViewWorkflowLogDTO>();
               foreach(var x in ViewWorkflow)
                {
                    var Data = new ViewWorkflowLogDTO();
                    Data.WorkflowLogID = x.WorkflowLogID;
                    Data.StatusWorkflow = x.StatusWorkflow;
                    Data.Actor = x.Actor;
                    Data.RequestNumber = x.RequestNumber;
                    Data.Reason = x.Reason;
                    Data.ModifiedDated = x.ModifiedDated.ToString("dd MMMM yyyy");
                    Data.ModifiedBy = x.ModifiedBy;
                    ListViewWFDTO.Add(Data);
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListViewWorkflowLog=ListViewWFDTO


                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }


        public class ChangeApprover
        {
            public string Email { get; set; }
        }
        public GeneralContent Disposisi(string Disposisi, string Email, string RequestNumber,string Reason)
        {
            try
            {

               


                var CheckRole = NewGetEmployeeLogon(Email.Trim()).EmployeeDetail.WorkflowRole;
                if (CheckRole == "CEG")
                {
                    ////var CheckIsDispo = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().IsDisposisiSCCP;
                    //if (CheckIsDispo == true)
                    //{
                    //    var Returnx = new GeneralContent()
                    //    {
                    //        Error = true,
                    //        Message = "Re-Assign can only be done once "

                    //    };
                    //    return Returnx;
                    //}
                    var InsertWFLog = new MMWorkflowLog()
                    {
                        Actor = Email,
                        Step = 2,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepTwoHalf(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber,
                        Reason = Reason
                    };
                    var InsertWFLog2 = new MMWorkflowLog()
                    {
                        Actor = Disposisi.Trim(),
                        Step = 2,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepTwo(),
                        ModifiedBy = Disposisi,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber,
                        
                    };


                    var GetHeader = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetHeaderDetail = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    //GetHeader.IsDisposisiSCCP = true;
                    GetHeader.StatusWorkflow = "02";

                    var ApproverSCCP = GetHeader.Approver.Split(',')[1].ToString();
                    var ApproverBuyerSCCP = GetHeader.Approver.Split(',')[2].ToString();

                    var NewApprover = Disposisi.Trim() + "," + " " + ApproverSCCP.Trim()+ "," + " " + ApproverBuyerSCCP.Trim();
                    GetHeader.Approver = NewApprover;
                   // GetHeader.IsDisposisiSCCP = true;
                    MMWorkflowLog.Add(InsertWFLog);
                    MMWorkflowLog.Add(InsertWFLog2);

                    Entry(GetHeader).State = EntityState.Modified;
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Development")
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;
                    }
                    else
                    {

                        var SendEmail = _EmailServices.EmailSender(GetHeader.RequestorEmail, Disposisi.Trim(),
                     "New SAP MM/SM Request Need " + Disposisi.Trim() + "Approval",
                     GetHeaderDetail, "", 2, RequestNumber, null, null);

                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;
                    }
                }


                if (CheckRole=="SCCP")
                {
                    var CheckIsDispo = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().IsDisposisiSCCP;
                    if (CheckIsDispo == true)
                    {
                        var Returnx = new GeneralContent()
                        {
                            Error = true,
                            Message = "Re-Assign can only be done once "

                        };
                        return Returnx;
                    }
                    var InsertWFLog = new MMWorkflowLog()
                    {
                        Actor=Email,
                        Step=5,
                        StatusWorkflow=_WorkflowStatus.MMWorkflowStepFiveHalf(),
                        ModifiedBy=Email,
                        ModifiedDated=DateTime.Now,
                        WorkflowRole=CheckRole,
                        RequestNumber=RequestNumber,
                        Reason=Reason
                    };
                    var InsertWFLog2 = new MMWorkflowLog()
                    {
                        Actor = Disposisi.Trim(),
                        Step = 5,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepFive(),
                        ModifiedBy = Disposisi,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber
                    };


                    var GetHeader = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    var GetHeaderDetail = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    GetHeader.IsDisposisiSCCP = true;
                    GetHeader.StatusWorkflow = "05";

                    var ApproverCEG = GetHeader.Approver.Split(',')[0].ToString();
                    var ApproverBuyerSCCP = GetHeader.Approver.Split(',')[2].ToString();

                    var NewApprover = ApproverCEG+","+" "+Disposisi.Trim()+","+" "+ApproverBuyerSCCP.Trim();
                    GetHeader.Approver = NewApprover;
                    GetHeader.IsDisposisiSCCP = true;
                    MMWorkflowLog.Add(InsertWFLog);
                    MMWorkflowLog.Add(InsertWFLog2);

                    Entry(GetHeader).State = EntityState.Modified;
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Development")
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;
                    }
                    else
                    {

                        var SendEmail = _EmailServices.EmailSender(GetHeader.RequestorEmail, Disposisi.Trim(),
                     "New SAP MM/SM Request Need " + Disposisi.Trim() + "Approval",
                     GetHeaderDetail, "", 2, RequestNumber, null, null);

                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;
                    }
                }
                if (CheckRole == "Sourcing")
                {
                    var CheckIsDispo = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().IsDisposisiSourcing;
                    if (CheckIsDispo == true)
                    {
                        var Returnx = new GeneralContent()
                        {
                            Error = true,
                            Message = " Re Assign can only be done once"

                        };
                        return Returnx;
                    }
                    var InsertWFLog = new MMWorkflowLog()
                    {
                        Actor = Email,
                        Step = 7,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepSevenHalf(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber,
                        Reason = Reason
                    };
                    var InsertWFLog2 = new MMWorkflowLog()
                    {
                        Actor = Disposisi.Trim(),
                        Step = 7,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepSeven(),
                        ModifiedBy = Disposisi,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber
                    };


                    var GetHeader = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                    GetHeader.StatusWorkflow = "07";
                    var GetHeaderDetail = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();


                    GetHeader.PICSourcing = Disposisi.Trim();
                    GetHeader.IsDisposisiSourcing = true;
                    MMWorkflowLog.Add(InsertWFLog);
                    MMWorkflowLog.Add(InsertWFLog2);

                    Entry(GetHeader).State = EntityState.Modified;
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Development")
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;
                    }
                    else
                    {

                        var SendEmail = _EmailServices.EmailSender(GetHeader.RequestorEmail, Disposisi.Trim(),
               "New SAP MM/SM Request Need " + Disposisi.Trim() + "Approval",
               GetHeaderDetail, "", 77, RequestNumber, null, null);
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;
                    }
                }
                if (CheckRole=="Buyer SCCP")
                {
                    var CheckIsDispo = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().IsDisposisiBuyerSCCP;
                    if (CheckIsDispo == true)
                    {
                        var Returnx = new GeneralContent()
                        {
                            Error = true,
                            Message = " Re ASSIGN can only be done once"

                        };
                        return Returnx;
                    }
                    var InsertWFLog = new MMWorkflowLog()
                    {
                        Actor = Email,
                        Step = 8,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepEightHalf(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber,
                        Reason=Reason

                    };
                    var InsertWFLog2 = new MMWorkflowLog()
                    {
                        Actor = Disposisi.Trim(),
                        Step = 8,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepEight(),
                        ModifiedBy = Disposisi,
                        ModifiedDated = DateTime.Now,
                        WorkflowRole = CheckRole,
                        RequestNumber = RequestNumber
                    };
                    MMWorkflowLog.Add(InsertWFLog);
                    MMWorkflowLog.Add(InsertWFLog2);
                    var GetHeader = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    var ApproverCEG = GetHeader.Approver.Split(',')[0].ToString();
                    var ApproverSCCP= GetHeader.Approver.Split(',')[1].ToString();

                    var NewApprover = ApproverCEG+","+ApproverSCCP.Trim()+","+Disposisi.Trim();
                    var GetHeaderDetail = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                    GetHeader.Approver = NewApprover;
                    GetHeader.IsDisposisiBuyerSCCP= true;
                    GetHeader.StatusWorkflow = "08";
                    Entry(GetHeader).State = EntityState.Modified;
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Development")
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK"

                        };
                        return Return;
                    }
                    else
                    {
                        var SendEmail = _EmailServices.EmailSender(GetHeader.RequestorEmail, Disposisi.Trim(),
             "New SAP MM/SM Request Need " + Disposisi.Trim() + "Approval",
             GetHeaderDetail, "", 88, RequestNumber, null, null);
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
                        Error = true,
                        Message = "Not Authorize"

                    };
                    return Return;
                }
            }
            catch(Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public string GetStatusWorkflowForApproval(string status)
        {
            if(status=="10")
            {
                return "Deletion Request Non Trading";
            }
            if (status == "18")
            {
                return "Modify Request Non Trading";
            }
            if (status == "14")
            {
                return "UnDeletion Request Non Trading";
            }
            else
            {
                return "New Create Non Trading";
            }
        }
        public GeneralContent GetMMDetail(string RequestNumber,string Email)
        {
            try
            {
                var GetRole = NewGetEmployeeLogon(Email.Trim()).EmployeeDetail.WorkflowRole;
                var GetMaterial = MMRequestDetail.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().MaterialGroup;
                List<NewWorkflowConfigDTO> GetListDisposisi = new List<NewWorkflowConfigDTO>();
                List<NewWorkflowConfigDTO> GetListDisposisiSplit = new List<NewWorkflowConfigDTO>();

                List<NewWorkflowConfigDTO> GetListEmailSourcing = new List<NewWorkflowConfigDTO>();
                List<SplitEmailDisposisi> ds = new List<SplitEmailDisposisi>();

                if (GetRole == "CEG")
                {
                    GetListDisposisi = MMWorkflowConfig.Select(es => new NewWorkflowConfigDTO
                    {
                        DisposisiSourcingLead = es.CEG
                    
                    }).Distinct().ToList();

                    GetListDisposisiSplit = GetListDisposisi;



                }
                if (GetRole == "SCCP")
                {
                     GetListDisposisi = MMWorkflowConfig.Select(es => new NewWorkflowConfigDTO
                    {
                        DisposisiSourcingLead = es.DisposisiSourcingLead,
                        MaterialGroup = es.MaterialGroup
                    }).Where(es => es.MaterialGroup == GetMaterial).ToList();

                    GetListDisposisiSplit = GetListDisposisi;


                    GetListEmailSourcing = MMWorkflowConfig.Select(es => new NewWorkflowConfigDTO
                    {
                        EmailSourcing = es.EmailSourcing,
                        SourcingLead=es.SourcingLead,
                        MaterialGroup = es.MaterialGroup
                    }).Where(es => es.SourcingLead==Email.Trim()).Take(1).ToList();
                    foreach(var x in GetListEmailSourcing)
                    {
                       var s= x.EmailSourcing.Split(',');
                        foreach(var o in s)
                        {
                            var data = new SplitEmailDisposisi();
                            data.EmailSourcings = o;
                            ds.Add(data);
                        }
                       
                    }

                }
                if (GetRole == "Buyer SCCP")
                {
                    GetListDisposisi = MMWorkflowConfig.Select(es => new NewWorkflowConfigDTO
                    {
                        DisposisiSourcingLead = es.DisposisiBuyerSCCP,
                        MaterialGroup = es.MaterialGroup
                    }).Where(es => es.MaterialGroup == GetMaterial).ToList();
                    GetListDisposisiSplit = GetListDisposisi;


                }
                if (GetRole == "Sourcing")
                {
                    GetListDisposisi = MMWorkflowConfig.Select(es => new NewWorkflowConfigDTO
                    {
                        DisposisiSourcingLead = es.DisposisiEmailSourcing,
                        MaterialGroup = es.MaterialGroup
                    }).Where(es => es.MaterialGroup == GetMaterial).ToList();

                    foreach (var x in GetListDisposisi)
                    {
                        var s = x.DisposisiSourcingLead.Split(',');
                        foreach (var o in s)
                        {
                            var data = new NewWorkflowConfigDTO();
                            data.DisposisiSourcingLead = o;
                            GetListDisposisiSplit.Add(data);
                        }

                    }
                }


                var GetHeader = MMRequestHeader.Select(es => new MMRequestHeaderDTO
                {
                    RequestNumber=es.RequestNumber,
                    RequestDate=es.RequestDate,
                    RequestorName=es.RequestorName,
                    Approver=es.Approver,
                    RequestorEmail=es.RequestorEmail,
                    StatusWorkflow=es.StatusWorkflow,
                    JenisMM=es.JenisMM
                    
                }).Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();

                var ViewHeader = new MMRequestHeaderViewDTO()
                {
                    RequestNumber = GetHeader.RequestNumber,
                    RequestDate = GetHeader.RequestDate.ToString("dd MMMM yyyy"),
                    RequestorName = GetHeader.RequestorName,
                    Approver = GetHeader.Approver,
                    RequestorEmail = GetHeader.RequestorEmail,
                    IsDisposisiSCCP=GetHeader.IsDisposisiSCCP,
                    IsDisposisiBuyerSCCP=GetHeader.IsDisposisiBuyerSCCP,
                    IsDisposisiSourcing=GetHeader.IsDisposisiSourcing,
                    RequestType = GetStatusWorkflowForApproval(GetHeader.StatusWorkflow)

                };

                if(GetHeader.StatusWorkflow=="18")
                {
                    var GetData = MMLogModify.Where(es => es.RequestNumber == RequestNumber && es.IsDeleted == false).FirstOrDefault();
                   
                    
                    var DataJson = JsonConvert.DeserializeObject<MMRequestDetailDTO>(GetData.Datas);
                    var DataDTO = new MMRequestDetailDTO()
                    {
                        PlantCode = DataJson.PlantCode,
                        PurchasingGroup=DataJson.PurchasingGroup,
                        MMType=DataJson.MMType,
                        MaterialCategory=DataJson.MaterialCategory,
                        UOM=DataJson.UOM,
                        MaterialGroup=DataJson.MaterialGroup,
                        GL=DataJson.GL,
                        GLDesc=DataJson.GLDesc,
                        Purpose=DataJson.Purpose,
                        IndustrySector=DataJson.IndustrySector,
                        ValuationClass=DataJson.ValuationClass,
                        AdditionalMatDesc=DataJson.AdditionalMatDesc,
                        MaterialDescription=DataJson.MaterialDescription,
                        MatDesc = MMWorkflowConfig.Where(x => x.MaterialGroup == DataJson.MaterialGroup).FirstOrDefault().Descriptions,
                        SerialNumber=DataJson.SerialNumber,
                        Manufacturer=DataJson.Manufacturer,
                        ExternalManufacturer=DataJson.ExternalManufacturer,
                        Availabilitys=DataJson.Availabilitys,
                        LoadingGroup=DataJson.LoadingGroup,
                        TransGrp=DataJson.TransGrp,
                        MRPType=DataJson.MRPType,
                        ProdHierarchy=DataJson.ProdHierarchy,
                        TaxData=DataJson.TaxData,
                        DistrChanel=DataJson.DistrChanel,
                        ItemCategoryGroup=DataJson.ItemCategoryGroup,
                        SalesOrg=DataJson.SalesOrg,
                        ProfitCentre=DataJson.ProfitCentre,
                        WarehouseNumber=DataJson.WarehouseNumber,
                        AcctAssmtGrpMat=DataJson.AcctAssmtGrpMat
                    };
                    
                    
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        MMDetail = DataDTO,
                        DataMMHeaderView = ViewHeader,
                        ListDisposisi = GetListDisposisiSplit,
                        ListSourcing = ds,
                        WorkflowRole = GetRole

                    };
                    return Return;
                }
                else
                {

               
   
                    if (GetHeader.JenisMM == "Non Trading")
                    {
                        var GetData = MMRequestDetail.Select(es => new MMRequestDetailDTO
                        {
                            RequestNumber = es.RequestNumber,
                            ItemCategoryGroup = es.ItemCategoryGroup,
                            PlantCode = es.PlantCode,
                            PurchasingGroup = es.PurchasingGroup,
                            MMType = es.MMType,
                            ProdHierarchy=es.ProdHierarchy,
                            IndustrySector=es.IndustrySector,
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
                            MaterialGroup = es.MaterialGroup,
                            MRPType = es.MRPType,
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
                            AdditionalMatDesc=es.AdditionalMatDesc,
                            FileNames = es.FileNames,
                            MatDesc = MMWorkflowConfig.Where(x => x.MaterialGroup == es.MaterialGroup).FirstOrDefault().Descriptions,
                            FileUrl = es.FileUrl
                        }).Where(es => es.RequestNumber == RequestNumber).AsEnumerable().Select(es => new MMRequestDetailDTO
                        {
                            RequestNumber = es.RequestNumber,
                            ItemCategoryGroup = es.ItemCategoryGroup,
                            PlantCode = es.PlantCode,
                            PurchasingGroup = es.PurchasingGroup,
                            MMType = es.MMType,
                            
                            AuthorizationGroup = es.AuthorizationGroup,
                            MaterialCategory = es.MaterialCategory,
                            DistrChanel = es.DistrChanel,
                            UOM = es.UOM,
                            TaxData = es.TaxData,
                            Extend = es.Extend,
                            SerialNumber = es.SerialNumber,
                            Manufacturer = es.Manufacturer,
                            LoadingGroup = es.LoadingGroup,
                            TransGrp = es.TransGrp,
                            Batch = es.Batch,
                            Availabilitys = es.Availabilitys,
                            MaterialGroup = es.MaterialGroup,
                            MRPType = es.MRPType,
                            GL = es.GL,
                            GLDesc = es.GLDesc,
                            SalesOrg = es.SalesOrg,
                            ProfitCentre = es.ProfitCentre,
                            WarehouseNumber = es.WarehouseNumber,
                            Purpose = es.Purpose,
                            ExternalManufacturer = es.ExternalManufacturer,
                            MaterialDescription = es.MaterialDescription,
                            AdditionalMatDesc = es.AdditionalMatDesc,
                            ValuationClass = es.ValuationClass,
                            MatDesc = es.MatDesc,
                            AcctAssmtGrpMat = es.AcctAssmtGrpMat,
                            FileNames = es.FileNames,
                            FileUrl = es.FileUrl

                        }).FirstOrDefault();
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK",
                            MMDetail = GetData,
                            DataMMHeaderView = ViewHeader,
                            ListDisposisi = GetListDisposisiSplit,
                            ListSourcing = ds,
                            WorkflowRole = GetRole

                        };
                        return Return;
                    }
                    else
                    {
                        var GetData = MMRequestDetail.Select(es => new MMRequestDetailDTO
                        {
                            RequestNumber = es.RequestNumber,
                            ItemCategoryGroup = es.ItemCategoryGroup,
                            PlantCode = es.PlantCode,
                            PurchasingGroup = es.PurchasingGroup,
                            ProdHierarchy=es.ProdHierarchy,
                            IndustrySector=es.IndustrySector,
                            MMType = es.MMType,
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
                            MaterialGroup = es.MaterialGroup,
                            MRPType = es.MRPType,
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
                            MatDesc = MMWorkflowConfig.Where(x => x.MaterialGroup == es.MaterialGroup).FirstOrDefault().Descriptions,
                            FileUrl = es.FileUrl
                        }).Where(es => es.RequestNumber == RequestNumber).AsEnumerable().Select(es => new MMRequestDetailDTO
                        {
                            RequestNumber = es.RequestNumber,
                            ItemCategoryGroup = es.ItemCategoryGroup,
                            PlantCode = es.PlantCode,
                            PurchasingGroup = es.PurchasingGroup,
                            MMType = es.MMType,
                            AuthorizationGroup = es.AuthorizationGroup,
                            ProdHierarchy=es.ProdHierarchy,
                            IndustrySector=es.IndustrySector,
                            MaterialCategory = es.MaterialCategory,
                            DistrChanel = es.DistrChanel,
                            UOM = es.UOM,
                            TaxData = es.TaxData,
                            Extend = es.Extend,
                            SerialNumber = es.SerialNumber,
                            Manufacturer = es.Manufacturer,
                            LoadingGroup = es.LoadingGroup,
                            TransGrp = es.TransGrp,
                            Batch = es.Batch,
                            Availabilitys = es.Availabilitys,
                            MaterialGroup = es.MaterialGroup,
                            MRPType = es.MRPType,
                            GL = es.GL,
                            GLDesc = es.GLDesc,
                            SalesOrg = es.SalesOrg,
                            ProfitCentre = es.ProfitCentre,
                            WarehouseNumber = es.WarehouseNumber,
                            Purpose = es.Purpose,
                            ExternalManufacturer = es.ExternalManufacturer,
                            MaterialDescription = es.MaterialDescription,
                            ValuationClass = es.ValuationClass,
                            MatDesc = es.MatDesc,
                            AcctAssmtGrpMat = es.AcctAssmtGrpMat,
                            FileNames = es.FileNames,
                            FileUrl = es.FileUrl

                        }).FirstOrDefault();
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "OK",
                            MMDetail = GetData,
                            DataMMHeaderView = ViewHeader,
                            ListDisposisi = GetListDisposisiSplit,
                            ListSourcing = ds,
                            WorkflowRole = GetRole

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
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent UpdateMMRequestDraftNonTrading(RequestMMNonTrading Entity)
        {
            try
            {
                var GetDetailMM = MMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetHeaderMM = MMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();

             
              

                GetDetailMM.RequestNumber = Entity.RequestNumber;
                GetDetailMM.PlantCode = Entity.PlantCode;
                GetDetailMM.PurchasingGroup = Entity.PurchasingGroup;
             
                GetDetailMM.MaterialCategory = Entity.MaterialCategory;
                GetDetailMM.UOM = Entity.UOM;
                GetDetailMM.MaterialGroup = Entity.MaterialGroups;
              
            
                GetDetailMM.GL = Entity.GL;
                GetDetailMM.GLDesc = Entity.GLDesc;
              
                GetDetailMM.Purpose = Entity.Purpose;


                GetDetailMM.MaterialDescription = Entity.MaterialDescription;
                GetDetailMM.AdditionalMatDesc = Entity.AdditionalMMDesc;


                
                GetDetailMM.ValuationClass = Entity.ValuationClass;
                GetDetailMM.IndustrySector = Entity.IndustrySector;
                GetDetailMM.MMType = Entity.MaterialType;
                GetHeaderMM.RequestorEmail = Entity.RequestorEmail;
                GetHeaderMM.RequestorName = Entity.RequestorName;
                GetHeaderMM.RequestDate = DateTime.Now;
                GetHeaderMM.StatusWorkflow = "01";
                GetHeaderMM.ModifyDated = DateTime.Now;
                GetHeaderMM.Approver = Entity.PICApprover;
           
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
            catch(Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }


        public GeneralContent UpdateMMRequestDraftTrading(RequestMMTrading Entity)
        {
            try
            {
                var GetDetailMM = MMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetHeaderMM = MMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();




                GetDetailMM.RequestNumber = Entity.RequestNumber;
                GetDetailMM.PlantCode = Entity.PlantCode;
                GetDetailMM.PurchasingGroup = Entity.Purchasing;

                GetDetailMM.MaterialCategory = Entity.MaterialCategory;
                GetDetailMM.UOM = Entity.UOM;
                GetDetailMM.MaterialGroup = Entity.MaterialGroups;
                GetDetailMM.IndustrySector = Entity.IndustrySector;

                GetDetailMM.Purpose = Entity.Purpose;
                GetDetailMM.ProdHierarchy = Entity.ProdHierarchy;
                GetDetailMM.MRPType = Entity.MRPType;
                GetDetailMM.MaterialDescription = Entity.MaterialDescription;
                GetDetailMM.MaterialCategory = Entity.MaterialCategory;
                GetDetailMM.AcctAssmtGrpMat = Entity.AccAssmtGrpMat;
                GetDetailMM.ItemCategoryGroup = Entity.ItemCategoryGroup;
                GetDetailMM.SerialNumber = Entity.SerialNumber;
                GetDetailMM.Manufacturer = Entity.ManufacturerPartNumber;
                GetDetailMM.ExternalManufacturer = Entity.ExternalManufacturer;
                GetDetailMM.ProfitCentre = Entity.ProfitCentre;
                GetDetailMM.SalesOrg = Entity.SalesOrg;
                GetDetailMM.TaxData = Entity.Tax;
                GetDetailMM.TransGrp = Entity.TransGrp;
                GetDetailMM.LoadingGrp = Entity.LoadingGrp;
                GetDetailMM.DistrChanel = Entity.DistrChanel;
                GetDetailMM.Availabilitys = Entity.Availability;
                GetDetailMM.WarehouseNumber = Entity.WarehouseNumber;
                GetDetailMM.ValuationClass = Entity.ValuationClass;
                GetDetailMM.MMType = Entity.MMType;
                GetHeaderMM.RequestorEmail = Entity.RequestorEmail;
                GetHeaderMM.RequestorName = Entity.RequestorName;
                GetHeaderMM.RequestDate = DateTime.Now;
                GetHeaderMM.StatusWorkflow = "01";
                GetHeaderMM.ModifyDated = DateTime.Now;

                if (Entity.MaterialGroups == null)
                {
                    GetHeaderMM.Approver = null;
                }
                else
                {
                    var GetApprover = MMWorkflowConfig.Where(es => es.MaterialGroup == GetDetailMM.MaterialGroup).FirstOrDefault();
                    GetHeaderMM.Approver = GetApprover.CEG + "," + " " + GetApprover.SourcingLead.Trim() + "," + " " + GetApprover.BuyerSCCP.Trim();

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
        public GeneralContent CheckAvailabilitySAP(string Data)
        {
            try
            {
                var data = MAKT.AsQueryable().Where(es => es.MAKTX == Data).Count();
                if(data>0)
                {
                    var Returnx = new GeneralContent()
                    {
                        Error = true,
                        CheckSAP ="Exist",
                        Message = "Request MM dengan Material Description = " + Data + " Sudah Ada"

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

                    }).AsQueryable().OrderBy(es=>es.Id).Where(es => es.KTOPL == "TUCA" && es.SAKNR.Contains(Query)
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
        public GeneralContent GetSKA1()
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

                }).OrderBy(es=>es.Id).Where(es => es.KTOPL == "TUCA").ToList();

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

                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ViewListSKA1=GetData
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

        public GeneralContent UpdateMMRequestSubmitTrading(RequestMMTrading Entity)
        {
            try
            {
                var GetDetailMM = MMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetHeaderMM = MMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();


                if (GetDetailMM.FileUrl == null || GetDetailMM.FileUrl == "" || GetDetailMM.FileNames == null || GetDetailMM.FileUrl == "")
                {
                    var Returnxs = new GeneralContent()
                    {
                        Error = true,
                        Message = "You Must Upload The File To Proceed To The Next Step"

                    };
                    return Returnxs;
                }

                var DataMMWorkflowLog = new MMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    ModifiedBy = Entity.RequestorEmail,
                    ModifiedDated = DateTime.Now,
                    Actor = Entity.RequestorEmail,
                    StatusWorkflow = _WorkflowStatus.MMWorkflowStepOne(),
                    WorkflowRole = Entity.WorkflowRole,
                    Step = 1

                };

                var DataMMWorkflowLogTwo = new MMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    StatusWorkflow = _WorkflowStatus.MMWorkflowStepTwo(),
                    ModifiedBy = Entity.RequestorEmail,
                    Actor = GetHeaderMM.Approver.Split(',')[0].ToString(),
                    ModifiedDated = DateTime.Now,
                    WorkflowRole = Entity.WorkflowRole,
                    Step = 2

                };
                GetDetailMM.RequestNumber = Entity.RequestNumber;
                GetDetailMM.PlantCode = Entity.PlantCode;
                GetDetailMM.PurchasingGroup = Entity.Purchasing;
                GetDetailMM.MMType = Entity.MMType;
                GetDetailMM.IndustrySector = Entity.IndustrySector;

                GetDetailMM.MaterialCategory = Entity.MaterialCategory;
                GetDetailMM.UOM = Entity.UOM;
                GetDetailMM.MaterialGroup = Entity.MaterialGroups;

                GetDetailMM.Purpose = Entity.Purpose;
                GetHeaderMM.ModifyDated = DateTime.Now;


                GetDetailMM.ValuationClass = Entity.ValuationClass;

                GetHeaderMM.RequestorEmail = Entity.RequestorEmail;
                GetHeaderMM.RequestorName = Entity.RequestorName;
                GetHeaderMM.StatusWorkflow = "02";


                GetDetailMM.ProdHierarchy = Entity.ProdHierarchy;
                GetDetailMM.MRPType = Entity.MRPType;
                GetDetailMM.MaterialDescription = Entity.MaterialDescription;
                GetDetailMM.MaterialCategory = Entity.MaterialCategory;
                GetDetailMM.AcctAssmtGrpMat = Entity.AccAssmtGrpMat;
                GetDetailMM.ItemCategoryGroup = Entity.ItemCategoryGroup;
                GetDetailMM.SerialNumber = Entity.SerialNumber;
                GetDetailMM.Manufacturer = Entity.ManufacturerPartNumber;
                GetDetailMM.ExternalManufacturer = Entity.ExternalManufacturer;
                GetDetailMM.ProfitCentre = Entity.ProfitCentre;
                GetDetailMM.SalesOrg = Entity.SalesOrg;
                GetDetailMM.TaxData = Entity.Tax;
                GetDetailMM.TransGrp = Entity.TransGrp;
                GetDetailMM.LoadingGrp = Entity.LoadingGrp;
                GetDetailMM.DistrChanel = Entity.DistrChanel;
                GetDetailMM.Availabilitys = Entity.Availability;
                GetDetailMM.WarehouseNumber = Entity.WarehouseNumber;
                GetDetailMM.ValuationClass = Entity.ValuationClass;
                GetDetailMM.MMType = Entity.MMType;
                GetHeaderMM.RequestorEmail = Entity.RequestorEmail;
                GetHeaderMM.RequestorName = Entity.RequestorName;
                GetHeaderMM.RequestDate = DateTime.Now;

              
                    var GetApprover = MMWorkflowConfig.Where(es => es.MaterialGroup == GetDetailMM.MaterialGroup).FirstOrDefault();
                    GetHeaderMM.Approver = GetApprover.CEG + "," + " " + GetApprover.SourcingLead.Trim() + "," + " " + GetApprover.BuyerSCCP.Trim();

                

                Entry(GetDetailMM).State = EntityState.Modified;
                Entry(GetHeaderMM).State = EntityState.Modified;
                MMWorkflowLog.Add(DataMMWorkflowLog);
                MMWorkflowLog.Add(DataMMWorkflowLogTwo);

                SaveChanges();
                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                if (environment == "Development")
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;
                }
                else
                {
                    var Email = _EmailServices.EmailSender(Entity.RequestorEmail, GetHeaderMM.Approver.Split(',')[0].ToString().Trim(),
                     "New SAP MM/SM Request Need Approval",
                      GetDetailMM, "", 2, GetDetailMM.RequestNumber, null, null);
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        EmailNotification = Email.EmailNotification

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

        public GeneralContent UpdateMMRequestSubmitNonTrading(RequestMMNonTrading Entity)
        {
            try
            {
                var GetDetailMM = MMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetHeaderMM = MMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();

              
                if(GetDetailMM.FileUrl==null || GetDetailMM.FileUrl=="" || GetDetailMM.FileNames==null || GetDetailMM.FileUrl=="")
                {
                    var Returnxs = new GeneralContent()
                    {
                        Error = true,
                        Message = "You Must Upload The File To Proceed To The Next Step"

                    };
                    return Returnxs;
                }

                var DataMMWorkflowLog = new MMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    ModifiedBy = Entity.RequestorEmail,
                    ModifiedDated = DateTime.Now,
                    Actor=Entity.RequestorEmail,
                    StatusWorkflow = _WorkflowStatus.MMWorkflowStepOne(),
                    WorkflowRole=Entity.WorkflowRole,
                    Step=1
                    
                };
              
                var DataMMWorkflowLogTwo = new MMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    StatusWorkflow = _WorkflowStatus.MMWorkflowStepTwo(),
                    ModifiedBy = Entity.RequestorEmail,
                    
                    ModifiedDated = DateTime.Now,
                    WorkflowRole = Entity.WorkflowRole,
                    Step=2

                };
                GetDetailMM.RequestNumber = Entity.RequestNumber;
                GetDetailMM.PlantCode = Entity.PlantCode;
                GetDetailMM.PurchasingGroup = Entity.PurchasingGroup;
                GetDetailMM.MMType = Entity.MaterialType;
                GetDetailMM.IndustrySector = Entity.IndustrySector;
            
                GetDetailMM.MaterialCategory = Entity.MaterialCategory;
                GetDetailMM.UOM = Entity.UOM;
                GetDetailMM.MaterialGroup = Entity.MaterialGroups;
              
                GetDetailMM.GL = Entity.GL;
                GetDetailMM.GLDesc = Entity.GLDesc;
              
                GetDetailMM.Purpose = Entity.Purpose;


                GetDetailMM.MaterialDescription = Entity.MaterialDescription;
                GetDetailMM.AdditionalMatDesc = Entity.AdditionalMMDesc;
              
                GetDetailMM.ValuationClass = Entity.ValuationClass;
             
                GetHeaderMM.RequestorEmail = Entity.RequestorEmail;
                GetHeaderMM.ModifyDated = DateTime.Now;
                GetHeaderMM.RequestorName = Entity.RequestorName;
                GetDetailMM.IndustrySector = Entity.IndustrySector;
                GetHeaderMM.StatusWorkflow = "02";
                GetHeaderMM.Approver = Entity.PICApprover;
              
                    DataMMWorkflowLogTwo.Actor = Entity.PICApprover.Split(',')[0];
              

                Entry(GetDetailMM).State = EntityState.Modified;
                Entry(GetHeaderMM).State = EntityState.Modified;
                MMWorkflowLog.Add(DataMMWorkflowLog);
                MMWorkflowLog.Add(DataMMWorkflowLogTwo);

                SaveChanges();
                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                if (environment == "Development")
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Return;
                }
                else
                {
                    var Email = _EmailServices.EmailSender(Entity.RequestorEmail, GetHeaderMM.Approver.Split(',')[0].ToString().Trim(),
                     "New SAP MM/SM Request Need Approval",
                      GetDetailMM, "", 2, GetDetailMM.RequestNumber, null, null);
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        EmailNotification = Email.EmailNotification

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

        public GeneralContent CheckPermissionMMRequest(string Email)
        {
            try
            {
                var Data = EmployeeMaster.Where(es => es.Email.Trim() == Email.Trim()).FirstOrDefault().IsRequestor;
           if(Data==false)
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Code=301
                    };
                    return Return;
                }
            else
                {
                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Code=200,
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
                    Code=500,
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
                    Email=es.Email,
                    Employee_ID=es.Employee_ID.ToString(),
                    Employee_Name=es.Employee_Name,
                    Department_Id=es.Department_Id,
                    Department_Name=es.Department_Name,
                    Business_Area=es.Business_Area,
                    Business_Area_Desc=es.Business_Area_Desc,
                    SAP_USER_ID=es.SAP_USER_ID,
                    Position_Name=es.Position_Name,
                    WorkflowRole=es.WorkflowRole,
                    IsRequestor= (es.IsRequestor ?? false)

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


        public GeneralContent CheckURL()
        {
            string env = "";
            var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
            if(x.Contains("http://localhost:"))
            {
                env = "LocalHost";
            }
            if(x.Contains("http://devapps.trakindo.co.id:"))
            {
                env = "dev";
            }
            if(x.Contains("http://qaapps.trakindo.co.id:240/"))
            {
                env = "qa";
            }
           

            var Returns = new GeneralContent()
            {
                Error = true,
                Message = "Environtment " + env +" Url :"+x

            };
            return Returns;
        }

        public GeneralContent Modifyvalidation(string RequestNumber,string Email)
        {
            try
            {
                var GetStatusWorkflow = MMRequestHeader.Where(es => es.RequestNumber == RequestNumber).FirstOrDefault().StatusWorkflow;
                if(GetStatusWorkflow=="11" || GetStatusWorkflow=="13" || GetStatusWorkflow=="10")
                {
                    var Returns = new GeneralContent()
                    {
                        Error = true,
                        Message = "Your Request Cannot Be Proceed Because It Already Proceed To Another Active Workflow"

                    };
                    return Returns;
                }
                else
                {
                    var Returns = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK"

                    };
                    return Returns;
                }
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

        public GeneralContent ModifyNewDraft(RequestMMNonTrading Entity, string Email)
        {
            try
            {

                var GetHeader = MMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetDetail = MMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();

                GetHeader.ModifyApprover = System.Configuration.ConfigurationManager.AppSettings["MMModifyApprover"];
                GetHeader.StatusWorkflow = "17";
                GetHeader.IsModify = true;
                GetHeader.ModifiedBy = Email;
                GetHeader.ModifyDated = DateTime.Now;
                GetDetail.PurposeModify = Entity.Purpose;


                var GetMMRequestDetail = new MMRequestDetail()
                {
                    RequestNumber = Entity.RequestNumber,
                    PlantCode = Entity.PlantCode,
                    PurchasingGroup = Entity.PurchasingGroup,
                    MMType = Entity.MMType,
                    MaterialCategory = Entity.MaterialCategory,
                    UOM = Entity.UOM,
                    MaterialGroup = Entity.MaterialGroups,
                    GL = Entity.GL,
                    GLDesc = Entity.GLDesc,
                    Purpose = Entity.Purpose,
                    IndustrySector = Entity.IndustrySector


                };
                if (Entity.AdditionalMMDesc == null || Entity.AdditionalMMDesc == "")
                {
                    GetMMRequestDetail.MaterialDescription = Entity.MaterialDescription + "/" + "-";

                }
                else
                {
                    GetMMRequestDetail.MaterialDescription = Entity.MaterialDescription + "/" + Entity.AdditionalMMDesc;

                }
                var GetMMLogModify = new MMLogModify()
                {
                    RequestNumber = Entity.RequestNumber,
                    LogDated = DateTime.Now,
                    LoggedBy = Email,
                    Datas = JsonConvert.SerializeObject(GetMMRequestDetail)
                };
                Entry(GetHeader).State = EntityState.Modified;
                Entry(GetDetail).State = EntityState.Modified;

                MMLogModify.Add(GetMMLogModify);

                SaveChanges();

               
                    var Returns = new GeneralContent()
                    {
                        Error = false,
                        Message = "Modify Draft Have Been Created"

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


        public GeneralContent ModifyTrading(RequestMMNonTrading Entity, string Email)
        {
            try
            {

                var GetHeader = MMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetDetail = MMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();

                GetHeader.ModifyApprover = System.Configuration.ConfigurationManager.AppSettings["MMModifyApprover"];
                GetHeader.StatusWorkflow = "18";
                GetHeader.IsModify = true;
                GetHeader.ModifiedBy = Email;
                GetHeader.ModifyDated = DateTime.Now;
                GetDetail.PurposeModify = Entity.Purpose;
                var GetWFLog = new MMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    StatusWorkflow = "Waiting For Modify Review By Buyer SCCP",
                    Actor = System.Configuration.ConfigurationManager.AppSettings["MMModifyApprover"],
                    Reason = Entity.Reason,
                    ModifiedBy = Email,
                    ModifiedDated = DateTime.Now,
                    Step = 18

                };

                var GetMMRequestDetail = new MMRequestDetail()
                {
                    RequestNumber = Entity.RequestNumber,
                    PlantCode = Entity.PlantCode,
                    PurchasingGroup = Entity.PurchasingGroup,
                    MMType = Entity.MMType,
                    ItemCategoryGroup=Entity.ItemCategoryGroup,
                    AcctAssmtGrpMat=Entity.AccAssmtGrpMat,
                    ProdHierarchy=Entity.ProdHierarchy,
                    SerialNumber=Entity.SerialNumber,
                    ProfitCentre=Entity.ProfitCentre,
                    Manufacturer=Entity.ManufacturerPartNumber,
                    ExternalManufacturer=Entity.ExternalManufacturer,
                    SalesOrg=Entity.SalesOrg,
                    TaxData=Entity.Tax,
                    TransGrp=Entity.TransGrp,
                    LoadingGrp=Entity.LoadingGrp,
                    DistrChanel=Entity.DistrChanel,
                    Availabilitys=Entity.Availability,
                    MRPType=Entity.MRPType,
                    WarehouseNumber=Entity.WarehouseNumber,
                    MaterialCategory = Entity.MaterialCategory,
                    UOM = Entity.UOM,
                    MaterialGroup = Entity.MaterialGroups,  
                    Purpose = Entity.Purpose,
                    IndustrySector = Entity.IndustrySector,
                    ValuationClass = Entity.ValuationClass,
                    MaterialDescription = Entity.MaterialDescription,
                    AdditionalMatDesc = Entity.AdditionalMMDesc


                };



                var GetMMLogModify = new MMLogModify()
                {
                    RequestNumber = Entity.RequestNumber,
                    LogDated = DateTime.Now,
                    LoggedBy = Email,
                    Datas = JsonConvert.SerializeObject(GetMMRequestDetail),
                    IsDeleted = false
                };
                var SLALog = new SLALogDated()
                {
                    RequestNumber = Entity.RequestNumber,
                    RequestedDated = DateTime.Now,
                    StatusApproval = "18",
                    RequestType = 18
                };
                Entry(GetHeader).State = EntityState.Modified;
                Entry(GetDetail).State = EntityState.Modified;
                SLALogDated.Add(SLALog);
                MMWorkflowLog.Add(GetWFLog);
                MMLogModify.Add(GetMMLogModify);

                SaveChanges();

                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                if (environment == "Development")
                {
                    var Returns = new GeneralContent()
                    {
                        Error = false,
                        Message = "Modify Request Have Been Submitted To Buyer SCCP"

                    };
                    return Returns;
                }
                else
                {
                    var EmailServices = _EmailServices.EmailSender(Email, GetHeader.Approver.Split(',')[2].Trim().ToString(), "New SAP MM Modify Request",
           GetMMRequestDetail, "", 18, GetMMRequestDetail.RequestNumber, null, null);
                    var Returnx = new GeneralContent()
                    {
                        Error = false,
                        Message = "Modify Request Have Been Submitted To Buyer SCCP"
                    };
                    return Returnx;
                }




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


        public GeneralContent Modify(RequestMMNonTrading Entity, string Email)
        {
            try
            {

                var GetHeader = MMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetDetail= MMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();

                GetHeader.ModifyApprover= System.Configuration.ConfigurationManager.AppSettings["MMModifyApprover"];
                GetHeader.StatusWorkflow = "18";
                GetHeader.IsModify = true;
                GetHeader.ModifiedBy = Email;
                GetHeader.ModifyDated = DateTime.Now;
                GetDetail.PurposeModify = Entity.Purpose;
                var GetWFLog = new MMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    StatusWorkflow="Waiting For Modify Review By Buyer SCCP",
                    Actor= System.Configuration.ConfigurationManager.AppSettings["MMModifyApprover"],
                Reason =Entity.Reason,
                    ModifiedBy=Email,
                    ModifiedDated=DateTime.Now,
                    Step=18

                };

                var GetMMRequestDetail = new MMRequestDetail()
                {
                    RequestNumber=Entity.RequestNumber,
                    PlantCode=Entity.PlantCode,
                    
                    PurchasingGroup ="",
                    MMType=Entity.MMType,
                    MaterialCategory=Entity.MaterialCategory,
                    UOM=Entity.UOM,
                    MaterialGroup=Entity.MaterialGroups,
                    GL=Entity.GL,
                    GLDesc=Entity.GLDesc,
                    Purpose=Entity.Purpose,
                  IndustrySector=Entity.IndustrySector,
                  ValuationClass=Entity.ValuationClass,
                  MaterialDescription=Entity.MaterialDescription,
                  AdditionalMatDesc=Entity.AdditionalMMDesc


                };
              

               
                var GetMMLogModify = new MMLogModify()
                {
                    RequestNumber=Entity.RequestNumber,
                    LogDated=DateTime.Now,
                    LoggedBy=Email,
                    Datas=JsonConvert.SerializeObject(GetMMRequestDetail),
                    IsDeleted=false
                };
                var SLALog = new SLALogDated()
                {
                    RequestNumber = Entity.RequestNumber,
                    RequestedDated = DateTime.Now,
                    StatusApproval = "18",
                    RequestType = 18
                };
                Entry(GetHeader).State = EntityState.Modified;
                Entry(GetDetail).State = EntityState.Modified;
                SLALogDated.Add(SLALog);
                MMWorkflowLog.Add(GetWFLog);
                MMLogModify.Add(GetMMLogModify);

                SaveChanges();

                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                if (environment == "Development")
                {
                    var Returns = new GeneralContent()
                    {
                        Error = false,
                        Message = "Modify Request Have Been Submitted To Buyer SCCP"

                    };
                    return Returns;
                }
                else
                {
                    var EmailServices = _EmailServices.EmailSender(Email, GetHeader.Approver.Split(',')[2].Trim().ToString(), "New SAP MM Modify Request",
           GetMMRequestDetail, "", 18, GetMMRequestDetail.RequestNumber, null, null);
                    var Returnx = new GeneralContent()
                    {
                        Error = false,
                        Message = "Modify Request Have Been Submitted To Buyer SCCP"
                    };
                    return Returnx;
                }


              
                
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

        public GeneralContent SLALogicCreateNew(string RequestNumber)
        {
            try
            {
                var ReqDated = MMWorkflowLog.Where(es => es.RequestNumber == RequestNumber && es.Step == 1).FirstOrDefault().ModifiedDated;
                var LastDated= MMWorkflowLog.Where(es => es.RequestNumber == RequestNumber && es.Step == 9).FirstOrDefault().ModifiedDated;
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
                    SLACreate=DataSLA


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
        public GeneralContent CheckSAPConnection()
        {
            try
            {
                var CreateMMSAP = APIHelper.SAPConnectionMMDummy();
             
                if (CreateMMSAP.Code == 200)
                {
                    if (CreateMMSAP.DataAPI.ROW.MSGTY == "E")
                    {
                        var SAPReturns = new SAPAPIReturn()
                        {
                            MATNR = CreateMMSAP.DataAPI.ROW.MATNR,
                            MSGTX = CreateMMSAP.DataAPI.ROW.MSGTX,
                            MSGID = CreateMMSAP.DataAPI.ROW.MSGID,
                            MSGTY = CreateMMSAP.DataAPI.ROW.MSGTY
                            //SSASA
                        };
                        var Returns = new GeneralContent()
                        {
                            Error = true,
                            Code = CreateMMSAP.Code,
                            Message = "Gagal Create SAP MM " + CreateMMSAP.DataAPI.ROW.MSGTX,
                            SAPReturn = SAPReturns

                        };
                        return Returns;
                    }
                    else
                    {
                        var Returns = new GeneralContent()
                        {
                            Error = true,
                            Code = CreateMMSAP.Code,
                            Message = "Create SAP MM " + CreateMMSAP.DataAPI.ROW.MSGTX
                            

                        };
                        return Returns;
                    }
                }
              else
                {
                    var Returnxs = new GeneralContent()
                    {
                        Error = true,
                       Code=CreateMMSAP.Code,
                        Message = "Gagal Terhubung Ke Service SAP " + CreateMMSAP.Reason

                    };
                    return Returnxs;
                }
            }
            catch(Exception ex)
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
        //s
        //public GeneralContent RejectModify(SAPModifyRequestDTO Entity)
        //{
        //    try
        //    {

        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContent()
        //        {
        //            Error = true,
        //            Code = 500,
        //            Message = ex.Message + " " + ex.InnerException

        //        };
        //        return Return;
        //    }
        //}
                public GeneralContent CheckValidationSAPModify(SAPModifyRequestDTO Entity)
        {
            try
            {
                var GetData = SAPModifyLog.Where(es => es.MATNR == Entity.MATNR && es.BWKEY == Entity.Plant).FirstOrDefault();
                if(GetData.WorkflowStatusCode>=1)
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
                public GeneralContent SAPSubmtiModify(SAPModifyRequestDTO Entity,string Email)
        {
            try
            {
                var GetData = SAPModifyLog.Where(es => es.MATNR == Entity.MATNR && es.BWKEY == Entity.Plant).FirstOrDefault();
                GetData.BWKEY = Entity.Plant;
                GetData.UOM = Entity.UOM;
                GetData.MaterialDescription = Entity.MaterialDescription;
                GetData.MaterialGroup = Entity.MaterialGroup;
                GetData.ValuationClass = Entity.ValuationClass;
                GetData.WorkflowStatus = "Waiting For Approval Buyer SCCP";
                GetData.WorkflowStatusCode = 2;

                var WorkflowLog = new MMWorkflowLog()
                {
                    ModifiedDated = DateTime.Now,
                    Actor = GetData.ModifyRequestor,
                    StatusWorkflow="Submit SAP Modify Request To Buyer SCCP",
                    Reason=Entity.ModifyReason,
                    ModifiedBy=Email,
                    RequestNumber=Entity.MATNR+"-"+Entity.Plant,
                    Step=1
                };
                var WorkflowLog2 = new MMWorkflowLog()
                {
                    ModifiedDated = DateTime.Now,
                    Actor = GetData.ModifyRequestor,
                    StatusWorkflow = "Waiting For Approval Buyer SCCP",
                    Reason = Entity.ModifyReason,
                    RequestNumber = Entity.MATNR + "-" + Entity.Plant,
                    ModifiedBy = Email,
                    Step = 2
                };
                MMWorkflowLog.Add(WorkflowLog);
                MMWorkflowLog.Add(WorkflowLog2);
                Entry(GetData).State = EntityState.Modified;

                SaveChanges();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Code = 200,
                    Message = "Request Have Been Submitted"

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

                public GeneralContent GetReqSAP(string MarcID, string Plant)
        {
            try
            {
                

                var GetMMNumber = MMMaterialNumber.Where(es => es.MATNR==MarcID && es.BWKEY==Plant).AsEnumerable().
                    Select(es => new MMMaterialNumberDTO
                    {
                        MATKL=es.MATKL,
                        Id=es.Id,
                        MAKTX=es.MAKTX,
                        MATNR=es.MATNR,
                        EKGRP=es.EKGRP,
                        MEINS=es.MEINS,
                        BWKEY=es.BWKEY,
                       BKLAS =es.BKLAS
                        
                        
                    }).FirstOrDefault();

                var GetSAPModify = SAPModifyLog.Where(es => es.MATNR == MarcID && es.BWKEY == Plant).AsEnumerable().Select
                    (es => new ViewSAPModifyLogDTO
                    {
                        MarcId=es.MarcId,
                        MATNR=es.MATNR,
                        MaterialDescription=es.MaterialDescription,
                        MaterialGroup=es.MaterialGroup,
                        BWKEY=es.BWKEY,
                        UOM=es.UOM,
                        ValuationClass=es.ValuationClass,
                        ModifyReason=es.ModifyReason,
                        RequestedDated=es.RequestedDated.ToString(),
                        ModifyRequestor=es.ModifyRequestor,
                        ModifyId=es.ModifyId,
                        ReqType="Modify Request"

                        
                        
                    }).FirstOrDefault();



                var GetDetailExtend= SAPExtendLogxs.Where(ES => ES.MATNR == MarcID && ES.BWKEY == Plant).AsEnumerable().
              Select(es => new ViewSAPExtendLogDTO
              {
                  ExtendId = es.ExtendId,
                  MarcID = es.MarcID,
                  ExtendApprover = es.ExtendApprover,
                  ReqType="Extend Request",
                  ExtendRequestor = es.ExtendRequestor,
                  RequestedDated = es.RequestedDated.ToString("dd/MM/yyyy"),
                  ReasonForExtend = es.ReasonForExtend,
                  MATNR = es.MATNR,
                  BWKEY = es.BWKEY
              }).FirstOrDefault();

                var GetMarc = MMDeletionNonRequest.Where(ES=>ES.RequestNumber==MarcID && ES.Plant==Plant).AsEnumerable().
                Select(es=>new MMDeletionNonRequestDTO
                {
                    RequestID = es.RequestID,
                    MARCId = es.MARCId,
                    RequestNumber = es.RequestNumber,
                    Descriptions = es.Descriptions,
                    Plant = es.Plant,
                    UOM = es.UOM,
                    ReasonForDeletion = es.ReasonForDeletion,
                    RequestedDated = es.RequestedDated.ToString("dd/MM/yyyy"),
                    RequestedBy = es.RequestedBy,
                    DeletionStatus = es.DeletionStatus,
                    WorkflowStatus = es.WorkflowStatus
                }).FirstOrDefault();

                NewEmployeeMasterDTO DetailEmployee = new NewEmployeeMasterDTO();

                if(GetSAPModify!=null)
                {
                    DetailEmployee = NewGetEmployeeLogon(GetSAPModify.ModifyRequestor.Trim()).EmployeeDetail;

                }
                if (GetDetailExtend != null)
                {
                    DetailEmployee = NewGetEmployeeLogon(GetDetailExtend.ExtendRequestor.Trim()).EmployeeDetail;

                }
                if (GetMarc != null)
                {
                    DetailEmployee = NewGetEmployeeLogon(GetMarc.RequestedBy.Trim()).EmployeeDetail;

                }
                var Return = new GeneralContent()
                {
                    Error = false,
                    Code = 200,
                    Message ="OK",
                    ViewDetailSAPExtend = GetDetailExtend,
                    DetailMMDeletionNonRequestDTO = GetMarc,
                    DetailMaterialNumber=GetMMNumber,
                    DataSAPModify = GetSAPModify,
                    EmployeeDetail=DetailEmployee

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


        public GeneralContent GetReqSAPForExtend(string MarcID, string Plant)
        {
            try
            {


                var GetMMNumber = MMMaterialNumber.Where(es => es.MATNR == MarcID && es.BWKEY == Plant).AsEnumerable().
                    Select(es => new MMMaterialNumberDTO
                    {
                        MATKL = es.MATKL,
                        Id = es.Id,
                        MAKTX = es.MAKTX,
                        MATNR = es.MATNR,
                        EKGRP = es.EKGRP,
                        MEINS = es.MEINS,
                        BWKEY = es.BWKEY,
                        BKLAS = es.BKLAS


                    }).FirstOrDefault();

                var GetMarc = SAPExtendLogxs.Where(ES => ES.MATNR == MarcID && ES.BWKEY == Plant).AsEnumerable().
                Select(es => new ViewSAPExtendLogDTO
                {
                  ExtendId=es.ExtendId,
                  MarcID=es.MarcID,
                  ExtendApprover=es.ExtendApprover,
                  ExtendRequestor=es.ExtendRequestor,
                  RequestedDated=es.RequestedDated.ToString("dd/MMMM/YYYY"),
                  ReasonForExtend=es.ReasonForExtend,
                  MATNR=es.MATNR,
                  BWKEY=es.BWKEY
                }).FirstOrDefault();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Code = 200,
                    Message = "OK",
                    ViewDetailSAPExtend = GetMarc,
                    DetailMaterialNumber = GetMMNumber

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
                var ListData = new List<MMDeletionNonRequestDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetMMDeletionNonRequestForApprover", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SQLEmail = new SqlParameter("@Email", Email);

                    cmd.Parameters.Add(SQLEmail);

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMDeletionNonRequestDTO();
                            DataResult.RequestID = Convert.ToInt64(rdr["RequestID"].ToString());
                            DataResult.MARCId = Convert.ToInt64(rdr["MARCId"].ToString());
                            DataResult.RequestNumber = rdr["RequestNumber"].ToString();
                            DataResult.Descriptions = rdr["Descriptions"].ToString();
                            DataResult.Plant = rdr["Plant"].ToString();
                            DataResult.UOM = rdr["UOM"].ToString();
                            DataResult.ReasonForDeletion = rdr["ReasonForDeletion"].ToString();
                            DataResult.RequestedDated = rdr["RequestedDated"].ToString();
                            DataResult.RequestedBy = rdr["RequestedBy"].ToString();
                            DataResult.ModifiedDated = rdr["ModifiedDated"].ToString();
                            DataResult.ModifiedBy = rdr["ModifiedBy"].ToString();
                            DataResult.DeletionStatus = rdr["DeletionStatus"].ToString();
                            DataResult.ApprovalStatus = rdr["ApprovalStatus"].ToString();
                            DataResult.DeletionApprover = rdr["DeletionApprover"].ToString();
                            DataResult.WorkflowStatus = rdr["WorkflowStatus"].ToString();

                            ListData.Add(DataResult);
                        }
                    }
                }


                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    MMDeletionNonRequestDTO = ListData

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
        public GeneralContent GetDeletionNonRequest(string Email)
        {
            try
            {
                var ListData = new List<MMDeletionNonRequestDTO>();
                using (SqlConnection conn = new SqlConnection(GetConstring()))
                {
                    conn.Open();
                    // 1.  create a command object identifying the stored procedure
                    SqlCommand cmd = new SqlCommand("GetMMDeletionNonRequest", conn);

                    // 2. set the command object so it knows to execute a stored procedure
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter SQLEmail = new SqlParameter("@Email", Email);

                    cmd.Parameters.Add(SQLEmail);

                    // execute the command
                    using (SqlDataReader rdr = cmd.ExecuteReaderAsync().Result)
                    {
                        // iterate through results, printing each to console
                        while (rdr.ReadAsync().Result)
                        {
                            var DataResult = new MMDeletionNonRequestDTO();
                            DataResult.RequestID = Convert.ToInt64(rdr["RequestID"].ToString());
                            DataResult.MARCId= Convert.ToInt64(rdr["MARCId"].ToString());
                            DataResult.RequestNumber = rdr["RequestNumber"].ToString();
                            DataResult.Descriptions = rdr["Descriptions"].ToString();
                            DataResult.Plant = rdr["Plant"].ToString();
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
                    MMDeletionNonRequestDTO = ListData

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

        public GeneralContent ViewExtendNonRequest()
        {
            try
            {
                var ViewData = SAPExtendLogxs.Select(es => new Data.DTO.MM.SAPExtendLogsDTO
                {
                    ExtendId=es.ExtendId,
                    MarcID=es.MarcID,
                    BWKEY=es.BWKEY,
                    ExtendApprover=es.ExtendApprover,
                    ExtendRequestor=es.ExtendRequestor,
                    RequestedDated=es.RequestedDated,
                    ReasonForExtend=es.ReasonForExtend,
                    WorkflowStatus=es.WorkflowStatus,
                    MATNR=es.MATNR,
                    Descriptions= MMMaterialNumber.Where(x => x.BWKEY == es.BWKEY && x.MATNR == es.MATNR).FirstOrDefault().MAKTX,


                }).AsEnumerable().Select(es=>new ViewSAPExtendLogDTO()
                {
                    ExtendId = es.ExtendId,
                    MarcID = es.MarcID,
                    MaterialDescriptions=es.Descriptions,
                    BWKEY=es.BWKEY,
                    ExtendApprover = es.ExtendApprover,
                    ExtendRequestor = es.ExtendRequestor,
                    RequestedDated = es.RequestedDated.ToString("dd/MMMM/yyyy"),
                    ReasonForExtend = es.ReasonForExtend,
                    WorkflowStatus = es.WorkflowStatus,
                    MATNR=es.MATNR
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ViewSAPExtend = ViewData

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
                public GeneralContent DeletionNonRequest(RequestDeletionNonRequest Entity,string Email)
        {
            try
            {
                var GetExisted = SAPExtendLogxs.Where(es => es.MATNR == Entity.SAPMMNumber && es.BWKEY==Entity.Plant).Any();
                var GetStatus = SAPModifyLog.Where(es => es.MATNR == Entity.SAPMMNumber && es.BWKEY == Entity.Plant && es.WorkflowStatusCode == 0 ||
                es.MATNR == Entity.SAPMMNumber && es.BWKEY == Entity.Plant && es.WorkflowStatusCode == 1
                ).Any();
                var CekData = MMDeletionNonRequest.Where(es => es.RequestNumber == Entity.SAPMMNumber && es.Plant == Entity.Plant && es.WorkflowStatus == "10"
                || es.RequestNumber == Entity.SAPMMNumber && es.Plant== Entity.Plant && es.WorkflowStatus == "14").Any();

                if (CekData == true || GetExisted==true || GetStatus==true)
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Code = 500,
                        Message = "The Request Have Been Active in Another Workflow Process"

                    };
                    return Return;
                }
                else
                {

                    var GetDataMarc = MMMaterialNumber.Where(es => es.MATNR == Entity.SAPMMNumber && es.BWKEY==Entity.Plant).FirstOrDefault();
                    var Data = new MMDeletionNonRequest()
                    {
                        MARCId =GetDataMarc.Id,
                        RequestNumber = GetDataMarc.MATNR,
                        Descriptions = Entity.Description,
                        Plant = Entity.Plant,
                        UOM = Entity.UOM,
                        ReasonForDeletion = Entity.Reason,
                        RequestedDated = DateTime.Now,
                        RequestedBy = Email,
                        ModifiedBy = null,
                        ModifiedDated = null,
                        DeletionApprover= System.Configuration.ConfigurationManager.AppSettings["MMDeletionApprover"]

                };

                    var WorkflowLogOne = new MMWorkflowLog()
                    {
                        RequestNumber = Data.RequestNumber+"-"+Data.Plant,
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Entity.Reason,
                        Actor = Email
                    };
                    var WorkflowLog = new MMWorkflowLog()
                    {
                        RequestNumber = Data.RequestNumber+"-"+Data.Plant,
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Actor=Data.DeletionApprover
                    };

                    if (GetDataMarc.LVORM == null || GetDataMarc.LVORM == "")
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
                    MMWorkflowLog.Add(WorkflowLogOne);
                    MMWorkflowLog.Add(WorkflowLog);

                    MMDeletionNonRequest.Add(Data);
                    SaveChanges();
                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                    if (environment == "Development")
                    {
                        var Returns = new GeneralContent()
                        {
                            Error = false,
                            Message = "Request For Deletion Have Been Proceed To Buyer SCCP"

                        };
                        return Returns;
                    }
                    else
                    {
                        var EmailServices = _EmailServices.EmailSenderDeletionNonRequest(Data.DeletionApprover, Data.DeletionApprover, "Deletion Request",
               Data, "", 10, Entity.RowID, Entity.Reason, null,null);
                        var Returnx = new GeneralContent()
                        {
                            Error = false,
                            Code = 200,
                            Message = "Request For Deletion Have Been Proceed To Buyer SCCP"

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
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

                public GeneralContent UpdateMMRequestSubmitNonTradingApproval(RequestMMNonTrading Entity,string Email,string EmailSourcing)
        {
            try
            {
                var GetDetailMM = MMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetHeaderMM = MMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetWorkflowConfigMM = MMWorkflowConfig.Where(es => es.MaterialGroup == Entity.MaterialGroups).FirstOrDefault();
                var GetRole = NewGetEmployeeLogon(Email.Trim()).EmployeeDetail.WorkflowRole;

                if(EmailSourcing=="0")
                {
                    var Return = new GeneralContent()
                    {
                        Error = true,
                        Message = "You Must Select PIC Sourcing From The List"

                    };
                    return Return;
                }

                if (GetRole == "CEG" || GetRole == "BPO")
                {
                    var DataMMWorkflowLogFour = new MMWorkflowLog()
                    {
                        RequestNumber = Entity.RequestNumber,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepFour(),
                        ModifiedBy = Email,
                        Actor=Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Entity.Reason,
                        Step = 4
                    };

                    if (GetRole == "CEG")
                    {                        
                        var DataMMWorkflowLogFive = new MMWorkflowLog()
                        {
                            RequestNumber = Entity.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.MMWorkflowStepFive(),
                            ModifiedBy = Email,
                            Actor = GetHeaderMM.Approver.Split(',')[1],
                            ModifiedDated = DateTime.Now,
                            WorkflowRole = "Sourcing",
                            Step = 5
                        };
                        MMWorkflowLog.Add(DataMMWorkflowLogFive);
                        GetHeaderMM.PICSourcing = GetWorkflowConfigMM.SourcingLead;
                    };
                    if (GetRole == "BPO")
                    {
                        var DataMMWorkflowLogFive = new MMWorkflowLog()
                        {
                            RequestNumber = Entity.RequestNumber,
                            StatusWorkflow = _WorkflowStatus.MMWorkflowStepFive(),
                            ModifiedBy = Email,
                            Actor = GetHeaderMM.Approver.Split(',')[1],
                            ModifiedDated = DateTime.Now,                           
                            Step = 5
                        };
                        MMWorkflowLog.Add(DataMMWorkflowLogFive);
                    };                                     
                    
                    GetHeaderMM.StatusWorkflow = "05";
                    MMWorkflowLog.Add(DataMMWorkflowLogFour);                  
                    
                    GetDetailMM.RequestNumber = Entity.RequestNumber;
                    GetDetailMM.PlantCode = Entity.PlantCode;
                    GetDetailMM.PurchasingGroup = "";
                   GetDetailMM.MMType = Entity.MMType;
                    GetDetailMM.IndustrySector = Entity.IndustrySector;
                    GetDetailMM.MaterialCategory = Entity.MaterialCategory;
                    GetDetailMM.AdditionalMatDesc = Entity.AdditionalMMDesc;
                    GetDetailMM.UOM = Entity.UOM;
                    GetDetailMM.GL = Entity.GL;
                    GetDetailMM.GLDesc = Entity.GLDesc;
                    GetDetailMM.Purpose = Entity.Purpose;
                    GetDetailMM.ProdHierarchy = Entity.ProdHierarchy;
                    GetDetailMM.ProfitCentre = Entity.ProfitCentre;
                    GetDetailMM.WarehouseNumber = Entity.WarehouseNumber;
                    GetDetailMM.SerialNumber = Entity.SerialNumber;
                    GetDetailMM.SalesOrg = Entity.SalesOrg;
                    GetDetailMM.LoadingGrp = Entity.LoadingGrp;
                    GetDetailMM.TransGrp = Entity.TransGrp;
                    GetDetailMM.Manufacturer = Entity.ManufacturerPartNumber;
                    GetDetailMM.ExternalManufacturer = Entity.ExternalManufacturer;
                    GetDetailMM.ItemCategoryGroup = Entity.ItemCategoryGroup;
                    GetDetailMM.Availabilitys = Entity.Availability;
                    GetDetailMM.AcctAssmtGrpMat = Entity.AccAssmtGrpMat;
                    GetDetailMM.MRPType = Entity.MRPType;
                    GetDetailMM.TaxData = Entity.Tax;

                    
                         
                        GetDetailMM.MaterialDescription = Entity.MaterialDescription;
                 
                  
                    GetDetailMM.ValuationClass = Entity.ValuationClass;
                    GetHeaderMM.RequestDate = DateTime.Now;
                    Entry(GetDetailMM).State = EntityState.Modified;
                    Entry(GetHeaderMM).State = EntityState.Modified;
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Development")
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "Material Request Have Been Proceed To Next Step"

                        };
                        return Return;
                    }

                
                    else
                    {
                        var EmailServices = _EmailServices.EmailSender(GetHeaderMM.RequestorEmail, GetHeaderMM.Approver.Split(',')[1].Trim().ToString(), "New SAP MM/SM Request Need Approval",
         GetDetailMM, "", 5, GetHeaderMM.RequestNumber, Entity.Reason, null);
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "Material Request Have Been Proceed To Next Step"

                        };
                        return Return;
                    }

                      
                }
              if(GetRole=="SCCP")
                {
                    var DataMMWorkflowLogSix = new MMWorkflowLog()
                    {
                        RequestNumber = Entity.RequestNumber,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepSix(),
                        ModifiedBy = Email,
                        ModifiedDated = DateTime.Now,
                        Actor = Email,
                        Reason = Entity.Reason,
                        Step = 6
                    };

                    var DataMMWorkflowLogSeven = new MMWorkflowLog()
                    {
                        RequestNumber = Entity.RequestNumber,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepSeven(),
                        ModifiedBy = EmailSourcing,
                        Actor=EmailSourcing,
                        ModifiedDated = DateTime.Now,
                        Step = 7
                    };
                    GetHeaderMM.StatusWorkflow = "07";
                    GetHeaderMM.PICSourcing = EmailSourcing.Trim();

                    MMWorkflowLog.Add(DataMMWorkflowLogSix);
                    MMWorkflowLog.Add(DataMMWorkflowLogSeven);
                 
                    GetHeaderMM.RequestDate = DateTime.Now;
                    GetDetailMM.RequestNumber = Entity.RequestNumber;
                    GetDetailMM.PlantCode = Entity.PlantCode;
                    GetDetailMM.PurchasingGroup = Entity.PurchasingGroup;
                    GetDetailMM.MMType = Entity.MMType;
                    GetDetailMM.IndustrySector = Entity.IndustrySector;
                    GetDetailMM.MaterialCategory = Entity.MaterialCategory;
                    GetDetailMM.UOM = Entity.UOM;
                    GetDetailMM.GL = Entity.GL;
                    GetDetailMM.GLDesc = Entity.GLDesc;
                    GetDetailMM.Purpose = Entity.Purpose;
                    GetDetailMM.ProdHierarchy = Entity.ProdHierarchy;
                    GetDetailMM.ProfitCentre = Entity.ProfitCentre;
                    GetDetailMM.WarehouseNumber = Entity.WarehouseNumber;
                    GetDetailMM.SerialNumber = Entity.SerialNumber;
                    GetDetailMM.SalesOrg = Entity.SalesOrg;
                    GetDetailMM.LoadingGrp = Entity.LoadingGrp;
                    GetDetailMM.TransGrp = Entity.TransGrp;
                    GetDetailMM.Manufacturer = Entity.ManufacturerPartNumber;
                    GetDetailMM.ExternalManufacturer = Entity.ExternalManufacturer;
                    GetDetailMM.ItemCategoryGroup = Entity.ItemCategoryGroup;
                    GetDetailMM.Availabilitys = Entity.Availability;
                    GetDetailMM.AcctAssmtGrpMat = Entity.AccAssmtGrpMat;
                    GetDetailMM.MRPType = Entity.MRPType;
                    GetDetailMM.TaxData = Entity.Tax;

                   
                   
                        GetDetailMM.MaterialDescription = Entity.MaterialDescription;
                    GetDetailMM.AdditionalMatDesc = Entity.AdditionalMMDesc;


                    GetDetailMM.ValuationClass = Entity.ValuationClass;
                    GetHeaderMM.RequestDate = DateTime.Now;
                 
                    Entry(GetDetailMM).State = EntityState.Modified;
                    Entry(GetHeaderMM).State = EntityState.Modified;
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Development")
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "Material Request Have Been Proceed To Next Step"

                        };
                        return Return;
                    }
                    else
                    {
                        var EmailServices = _EmailServices.EmailSender(GetHeaderMM.RequestorEmail, EmailSourcing.Trim(), "New SAP MM/SM Request Need Approval",
            GetDetailMM, "", 7, GetHeaderMM.RequestNumber, Entity.Reason, null);

                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "Material Request Have Been Proceed To Next Step"

                        };
                        return Return;
                    }

                  
                }
              if(GetRole=="Sourcing")
                {
                    var DataMMWorkflowLogSevenb= new MMWorkflowLog()
                    {
                        RequestNumber = Entity.RequestNumber,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepSevenb(),
                        ModifiedBy = Email,
                        Actor=Email,
                        ModifiedDated = DateTime.Now,
                        Reason = Entity.Reason,
                        Step = 7
                    };

                    var DataMMWorkflowLogEight= new MMWorkflowLog()
                    {
                        RequestNumber = Entity.RequestNumber,
                        StatusWorkflow = _WorkflowStatus.MMWorkflowStepEight(),
                        ModifiedBy = Email,
                        
                        Actor = GetHeaderMM.Approver.Split(',')[2],
                        ModifiedDated = DateTime.Now,
                        Step = 8
                    };
                    GetHeaderMM.StatusWorkflow = "08";

                    MMWorkflowLog.Add(DataMMWorkflowLogSevenb);
                    MMWorkflowLog.Add(DataMMWorkflowLogEight);
                  
                    GetHeaderMM.RequestDate = DateTime.Now;
                    GetDetailMM.RequestNumber = Entity.RequestNumber;
                    GetDetailMM.PlantCode = Entity.PlantCode;
                    GetDetailMM.PurchasingGroup = "";
                    GetDetailMM.MMType = Entity.MMType;
                    GetDetailMM.IndustrySector = Entity.IndustrySector;
                    GetDetailMM.MaterialCategory = Entity.MaterialCategory;
                    GetDetailMM.UOM = Entity.UOM;
                    GetDetailMM.GL = Entity.GL;
                    GetDetailMM.GLDesc = Entity.GLDesc;
                    GetDetailMM.Purpose = Entity.Purpose;
                    GetDetailMM.ProdHierarchy = Entity.ProdHierarchy;
                    GetDetailMM.ProfitCentre = Entity.ProfitCentre;
                    GetDetailMM.WarehouseNumber = Entity.WarehouseNumber;
                    GetDetailMM.SerialNumber = Entity.SerialNumber;
                    GetDetailMM.SalesOrg = Entity.SalesOrg;
                    GetDetailMM.LoadingGrp = Entity.LoadingGrp;
                    GetDetailMM.TransGrp = Entity.TransGrp;
                    GetDetailMM.Manufacturer = Entity.ManufacturerPartNumber;
                    GetDetailMM.ExternalManufacturer = Entity.ExternalManufacturer;
                    GetDetailMM.ItemCategoryGroup = Entity.ItemCategoryGroup;
                    GetDetailMM.Availabilitys = Entity.Availability;
                    GetDetailMM.AcctAssmtGrpMat = Entity.AccAssmtGrpMat;
                    GetDetailMM.MRPType = Entity.MRPType;
                    GetDetailMM.TaxData = Entity.Tax;

                    if (GetHeaderMM.JenisMM == "Non Trading")
                    {

                        if (Entity.AdditionalMMDesc == "" || Entity.AdditionalMMDesc == null)
                        {
                            GetDetailMM.MaterialDescription = Entity.MaterialDescription + "/" + " -";

                        }
                        else
                        {
                            GetDetailMM.MaterialDescription = Entity.MaterialDescription + "/" + Entity.AdditionalMMDesc;

                        }
                    }
                    else
                    {
                        GetDetailMM.MaterialDescription = Entity.MaterialDescription;
                    }

                    GetDetailMM.ValuationClass = Entity.ValuationClass;
                    GetHeaderMM.RequestDate = DateTime.Now;
                    Entry(GetDetailMM).State = EntityState.Modified;
                    Entry(GetHeaderMM).State = EntityState.Modified;
                    SaveChanges();

                    string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                    if (environment == "Development")
                    {
                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "Material Request Have Been Proceed To Next Step"

                        };
                        return Return;
                    }
                    else
                    {
                        var EmailServices = _EmailServices.EmailSender(GetHeaderMM.RequestorEmail, GetHeaderMM.Approver.Split(',')[2].Trim().ToString(), "New SAP MM/SM Request Need Approval",
GetDetailMM, "", 8, GetHeaderMM.RequestNumber, Entity.Reason, null);

                        var Return = new GeneralContent()
                        {
                            Error = false,
                            Message = "Material Request Have Been Proceed To Next Step"

                        };
                        return Return;
                    }
     
                }
                if (GetRole == "Buyer SCCP")
                {
                    //BLOCK
                    if (GetHeaderMM.StatusWorkflow == "10")
                    {
                        GeneralResponsesHelperAPI CreateMMSAP = new GeneralResponsesHelperAPI();

                        if (GetHeaderMM.JenisMM == "Non Trading")
                        {
                            CreateMMSAP = APIHelper.DeletionSAPConnectionMM(GetDetailMM, "X");
                        }
                        else
                        {
                            CreateMMSAP = APIHelper.DeletionSAPTradingConnectionMM(GetDetailMM, "X");
                        }

                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                        if (CreateMMSAP.Code == 200)
                        {
                            var SAPReturns = new SAPAPIReturn()
                            {
                                MATNR = CreateMMSAP.DataAPI.ROW.MATNR,
                                MSGTX = CreateMMSAP.DataAPI.ROW.MSGTX,
                                MSGID = CreateMMSAP.DataAPI.ROW.MSGID,
                                MSGTY = CreateMMSAP.DataAPI.ROW.MSGTY
                                //SSASA
                            };
                            if (CreateMMSAP.DataAPI.ROW.MSGTY == "E")
                            {


                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    PayloadReturn=JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                    UrlSAP = CreateMMSAP.SAPUrl,
                                    Messagess = CreateMMSAP.DataAPI.ROW.MSGTX,
                                    isError = true,
                                    Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                    RequestNumber = Entity.RequestNumber,
                                    LogDated = DateTime.Now

                                };
                                MMSAPLog.Add(DataSAPLog);
                                SaveChanges();

                                if (environment == "Development")
                                {
                                    var Returns = new GeneralContent()
                                    {
                                        Error = true,
                                        Message = "Deletion MM Cannot Be Done On SAP Because Some Failure : " + CreateMMSAP.DataAPI.ROW.MSGTX + " " + CreateMMSAP.SAPUrl

                                    };
                                    return Returns;
                                }
                                else
                                {
                                    var EmailServices = _EmailServices.EmailSender(Email, GetHeaderMM.RequestorEmail.Trim(), "Deletion Cannot Be Done on SAP Because Request Is Invalid",
                           GetDetailMM, "", 9, GetHeaderMM.RequestNumber, null, null);
                                    var Returnx = new GeneralContent()
                                    {
                                        Error = true,
                                        Code = 500,
                                        Message = "Deletion MM Cannot Be Done On SAP Because Some Failure : " + CreateMMSAP.DataAPI.ROW.MSGTX + " " + CreateMMSAP.SAPUrl

                                    };
                                    return Returnx;
                                }
                            }



                            else
                            {
                                GetHeaderMM.MMNumber = CreateMMSAP.DataAPI.ROW.MATNR;
                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    PayloadReturn = JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                    UrlSAP = CreateMMSAP.SAPUrl,
                                    isError = false,
                                    Messagess = CreateMMSAP.Reason,
                                    Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                    RequestNumber = Entity.RequestNumber,
                                    LogDated = DateTime.Now

                                };
                                GetHeaderMM.StatusWorkflow = "11";
                                GetHeaderMM.ModifyDated = DateTime.Now;
                                var DataMMWorkflowLogNine = new MMWorkflowLog()
                                {
                                    RequestNumber = Entity.RequestNumber,
                                    StatusWorkflow = _WorkflowStatus.MMWorkflowStepEleven(),
                                    ModifiedBy = Email,
                                    Actor=Email,
                                    ModifiedDated = DateTime.Now,
                                    Step = 11
                                };


                                var GetLog = SLALogDated.Where(es => es.RequestNumber == Entity.RequestNumber && es.RequestType == 10 && es.LastApprovalDated == null).FirstOrDefault();
                                GetLog.LastApprovalDated = DateTime.Now;
                                GetLog.StatusApproval = "11";
                                GetLog.RequestType = 11;
                                GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);
                             
                                Entry(GetLog).State = EntityState.Modified;

                                Entry(GetHeaderMM).State = EntityState.Modified;
                                MMSAPLog.Add(DataSAPLog);
                                MMWorkflowLog.Add(DataMMWorkflowLogNine);
                                Entry(GetHeaderMM).State = EntityState.Modified;
                                SaveChanges();
                                if (environment == "Development")
                                {
                                    var Returnq = new GeneralContent()
                                    {
                                        Error = false,
                                        Message = "Approval Deletion Have Been Successfully Made on SAP"

                                    };
                                    return Returnq;
                                }
                                else
                                {
                                    var EmailServices = _EmailServices.EmailSender(Email, GetHeaderMM.RequestorEmail.Trim(), "Aproval Deletion Have Been Successfully Made on SAP",
                           GetDetailMM, "", 11, GetHeaderMM.RequestNumber, null, null);
                                    var Return = new GeneralContent()
                                    {
                                        Error = false,
                                        Message = "Approval Deletion Have Been Successfully Made on SAP"

                                    };
                                    return Return;
                                }



                            }

                        }
                        else
                        {

                            var DataSAPLog = new MMSAPLog()
                            {
                                TipeRequest = 2,
                                Env = environment,
                                PayloadReturn = JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                UrlSAP = CreateMMSAP.SAPUrl,
                                isError = true,
                                Messagess =  "Gagal Terhubung Ke Service SAP " + CreateMMSAP.Code + CreateMMSAP.Reason + CreateMMSAP.SAPUrl,
                                Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                RequestNumber = Entity.RequestNumber,
                                LogDated = DateTime.Now

                            };
                            MMSAPLog.Add(DataSAPLog);
                            SaveChanges();
                            var Returnxs = new GeneralContent()
                            {
                                Error = true,
                                Code = CreateMMSAP.Code,
                                Message = "Gagal Terhubung Ke Service SAP " + CreateMMSAP.Code + CreateMMSAP.Reason + CreateMMSAP.SAPUrl

                            };
                            return Returnxs;

                        }

                    }
                  //UNBLOCK
                    if(GetHeaderMM.StatusWorkflow=="14")
                    {
                        GeneralResponsesHelperAPI CreateMMSAP = new GeneralResponsesHelperAPI();
                        if (GetHeaderMM.JenisMM == "Non Trading")
                        {
                             CreateMMSAP = APIHelper.DeletionSAPConnectionMM(GetDetailMM, " ");

                        }
                        else
                        {
                             CreateMMSAP = APIHelper.DeletionSAPTradingConnectionMM(GetDetailMM, " ");

                        }
                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                        if (CreateMMSAP.Code == 200)
                        {
                            var SAPReturns = new SAPAPIReturn()
                            {
                                MATNR = CreateMMSAP.DataAPI.ROW.MATNR,
                                MSGTX = CreateMMSAP.DataAPI.ROW.MSGTX,
                                MSGID = CreateMMSAP.DataAPI.ROW.MSGID,
                                MSGTY = CreateMMSAP.DataAPI.ROW.MSGTY
                                //SSASA
                            };
                            if (CreateMMSAP.DataAPI.ROW.MSGTY == "E")
                            {


                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    PayloadReturn = JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                    UrlSAP = CreateMMSAP.SAPUrl,
                                    Messagess = CreateMMSAP.DataAPI.ROW.MSGTX,
                                    isError = true,
                                    Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                    RequestNumber = Entity.RequestNumber,
                                    LogDated = DateTime.Now

                                };
                                MMSAPLog.Add(DataSAPLog);
                                SaveChanges();

                                if (environment == "Development")
                                {
                                    var Returns = new GeneralContent()
                                    {
                                        Error = true,
                                        Message = "UnDeletion MM Cannot Be Done On SAP Because Some Failure : " + CreateMMSAP.DataAPI.ROW.MSGTX + " " + CreateMMSAP.SAPUrl

                                    };
                                    return Returns;
                                }
                                else
                                {
                                    var EmailServices = _EmailServices.EmailSender(Email, GetHeaderMM.RequestorEmail.Trim(), "UnDeletion Request is Error",
                           GetDetailMM, "", 9, GetHeaderMM.RequestNumber, null, null);
                                    var Returnx = new GeneralContent()
                                    {
                                        Error = true,
                                        Code = 500,
                                        Message = "UnDeletion MM Cannot Be Done On SAP Because Some Failure : " + CreateMMSAP.DataAPI.ROW.MSGTX + " " + CreateMMSAP.SAPUrl

                                    };
                                    return Returnx;
                                }
                            }



                            else
                            {
                                GetHeaderMM.MMNumber = CreateMMSAP.DataAPI.ROW.MATNR;
                                GetHeaderMM.ModifyDated = DateTime.Now;
                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 2,
                                    Env = environment,
                                    UrlSAP = CreateMMSAP.SAPUrl,
                                    PayloadReturn = JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                    isError = false,
                                    Messagess = CreateMMSAP.Reason,
                                    Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                    RequestNumber = Entity.RequestNumber,
                                    LogDated = DateTime.Now

                                };
                                GetHeaderMM.StatusWorkflow = "15";
                                var DataMMWorkflowLogNine = new MMWorkflowLog()
                                {
                                    RequestNumber = Entity.RequestNumber,
                                    StatusWorkflow = _WorkflowStatus.MMWorkflowStepFiveTeen(),
                                    ModifiedBy = Email,
                                    Actor=Email,
                                    ModifiedDated = DateTime.Now,
                                    Step = 15
                                };


                                var GetLog = SLALogDated.Where(es => es.RequestNumber == Entity.RequestNumber && es.RequestType == 14 && es.LastApprovalDated == null).FirstOrDefault();
                                GetLog.LastApprovalDated = DateTime.Now;
                                GetLog.StatusApproval = "15";
                                GetLog.RequestType = 15;
                                GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);

                                Entry(GetLog).State = EntityState.Modified;

                                Entry(GetHeaderMM).State = EntityState.Modified;
                                MMSAPLog.Add(DataSAPLog);
                                MMWorkflowLog.Add(DataMMWorkflowLogNine);
                                Entry(GetHeaderMM).State = EntityState.Modified;
                                SaveChanges();
                                if (environment == "Development")
                                {
                                    var Returnq = new GeneralContent()
                                    {
                                        Error = false,
                                        Message = "Approval UnDeletion Have Been Successfully Made on SAP"

                                    };
                                    return Returnq;
                                }
                                else
                                {
                                    var EmailServices = _EmailServices.EmailSender(Email, GetHeaderMM.RequestorEmail.Trim(), "Aproval Deletion Have Been Successfully Made on SAP",
                           GetDetailMM, "", 15, GetHeaderMM.RequestNumber, null, null);
                                    var Return = new GeneralContent()
                                    {
                                        Error = false,
                                        Message = "Approval UnDeletion Have Been Successfully Made on SAP"

                                    };
                                    return Return;
                                }



                            }

                        }
                        else
                        {

                            var DataSAPLog = new MMSAPLog()
                            {
                                TipeRequest = 2,
                                Env = environment,
                                UrlSAP = CreateMMSAP.SAPUrl,
                                PayloadReturn = JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                isError = true,
                                Messagess = "Gagal Terhubung Ke Service SAP " + CreateMMSAP.Code + CreateMMSAP.Reason + CreateMMSAP.SAPUrl,
                                Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                RequestNumber = Entity.RequestNumber,
                                LogDated = DateTime.Now

                            };
                            MMSAPLog.Add(DataSAPLog);
                            SaveChanges();
                            var Returnxs = new GeneralContent()
                            {
                                Error = true,
                                Code = CreateMMSAP.Code,
                                Message = "Gagal Terhubung Ke Service SAP " + CreateMMSAP.Code + CreateMMSAP.Reason + CreateMMSAP.SAPUrl

                            };
                            return Returnxs;

                        }
                    }


                    //Modify
                    if (GetHeaderMM.StatusWorkflow == "18")
                    {
                        var getmmnumber = MMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault().MMNumber;
                        var DataPayload = new MMRequestDetail()
                        {
                            MaterialCategory = Entity.MaterialCategory,
                            MaterialGroup = Entity.MaterialGroups,
                            Purpose = Entity.Purpose,
                            MaterialDescription = Entity.MaterialDescription,
                            MMType = Entity.MMType,
                            ValuationClass = Entity.ValuationClass,
                            PlantCode = Entity.PlantCode,
                            PurchasingGroup = "",
                            UOM = Entity.UOM,
                            SerialNumber = Entity.SerialNumber,
                            Manufacturer = Entity.ManufacturerPartNumber,
                            ExternalManufacturer = Entity.ExternalManufacturer,
                            Availabilitys = Entity.Availability,
                            LoadingGrp = Entity.LoadingGrp,
                            TransGrp = Entity.TransGrp,
                            MRPType = Entity.MRPType,
                            ProdHierarchy = Entity.ProdHierarchy,
                            TaxData = Entity.Tax,
                            DistrChanel = Entity.DistrChanel,
                            ItemCategoryGroup = Entity.ItemCategoryGroup,
                            IndustrySector = Entity.IndustrySector,
                            AdditionalMatDesc = Entity.AdditionalMMDesc,

                            SalesOrg = Entity.SalesOrg,
                            ProfitCentre = Entity.ProfitCentre,
                            WarehouseNumber = Entity.WarehouseNumber,
                            AcctAssmtGrpMat = Entity.AccAssmtGrpMat
                        };

                        GeneralResponsesHelperAPI CreateMMSAP;
                        if (GetHeaderMM.JenisMM == "Non Trading")
                        {
                            CreateMMSAP = APIHelper.SAPConnectionMM(DataPayload);

                        }
                        else
                        {
                            CreateMMSAP = APIHelper.SAPConnectionTradingMM(DataPayload);

                        }
                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                        if (CreateMMSAP.Code == 200)
                        {
                            var SAPReturns = new SAPAPIReturn()
                            {
                                MATNR = CreateMMSAP.DataAPI.ROW.MATNR,
                                MSGTX = CreateMMSAP.DataAPI.ROW.MSGTX,
                                MSGID = CreateMMSAP.DataAPI.ROW.MSGID,
                                MSGTY = CreateMMSAP.DataAPI.ROW.MSGTY
                                //SSASA
                            };
                            if (CreateMMSAP.DataAPI.ROW.MSGTY == "E")
                            {


                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 3,
                                    Env = environment,
                                    PayloadReturn = JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                    UrlSAP = CreateMMSAP.SAPUrl,
                                    Messagess = CreateMMSAP.DataAPI.ROW.MSGTX,
                                    isError = true,
                                    Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                    RequestNumber = Entity.RequestNumber,
                                    LogDated = DateTime.Now

                                };
                                MMSAPLog.Add(DataSAPLog);
                                SaveChanges();

                                if (environment == "Development")
                                {
                                    var Returns = new GeneralContent()
                                    {
                                        Error = true,
                                        Message = "Modify SAP MM Cannot Be Done On SAP Because Some Failure : " + CreateMMSAP.DataAPI.ROW.MSGTX + " " + CreateMMSAP.SAPUrl

                                    };
                                    return Returns;
                                }
                                else
                                {
                                    var EmailServices = _EmailServices.EmailSender(Email, GetHeaderMM.RequestorEmail.Trim(), "Modify SAP MM Request is Error",
                           GetDetailMM, "", 999, GetHeaderMM.RequestNumber, null, null);
                                    var Returnx = new GeneralContent()
                                    {
                                        Error = true,
                                        Code = 500,
                                        Message = "Modify SAP MM Cannot Be Done On SAP Because Some Failure : " + CreateMMSAP.DataAPI.ROW.MSGTX + " " + CreateMMSAP.SAPUrl

                                    };
                                    return Returnx;
                                }
                            }



                            else
                            {
                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 3,
                                    Env = environment,
                                    UrlSAP = CreateMMSAP.SAPUrl,
                                    PayloadReturn = JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                    isError = false,
                                    Messagess = CreateMMSAP.Reason,
                                    Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                    RequestNumber = Entity.RequestNumber,
                                    LogDated = DateTime.Now

                                };
                                GetHeaderMM.StatusWorkflow = "15";
                                GetHeaderMM.ModifyDated = DateTime.Now;
                                var DataMMWorkflowLogNine = new MMWorkflowLog()
                                {
                                    RequestNumber = Entity.RequestNumber,
                                    StatusWorkflow = _WorkflowStatus.MMWorkflowStepTwenty(),
                                    ModifiedBy = Email,
                                    Actor=Email,
                                    ModifiedDated = DateTime.Now,
                                    Step = 20
                                };


                                var GetLog = SLALogDated.Where(es => es.RequestNumber == Entity.RequestNumber && es.RequestType == 18 && es.LastApprovalDated == null).FirstOrDefault();
                                GetLog.LastApprovalDated = DateTime.Now;
                                GetLog.StatusApproval = "20";
                                GetLog.RequestType = 20;
                                GetLog.ProgressDated = HitungHariKerja(GetLog.RequestedDated.Value, GetLog.LastApprovalDated.Value);

                                var GetDetail = MMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                                GetDetail.PlantCode = Entity.PlantCode;
                                GetDetail.MaterialDescription = Entity.MaterialDescription;
                                GetDetailMM.AdditionalMatDesc = Entity.AdditionalMMDesc;
                                GetDetail.UOM = Entity.UOM;
                                GetDetail.MaterialGroup = Entity.MaterialGroups;
                                GetDetail.PurchasingGroup = "";
                                GetDetail.ValuationClass = Entity.ValuationClass;
                                GetDetail.MaterialCategory = Entity.MaterialCategory;
                                GetDetail.ValuationClass = Entity.ValuationClass;
                                GetDetail.IndustrySector = Entity.IndustrySector;
                                GetDetail.GL = Entity.GL;
                                GetDetail.GLDesc = Entity.GLDesc;

                                var GetModifyLog = MMLogModify.Where(es => es.RequestNumber == Entity.RequestNumber && es.IsDeleted == false).FirstOrDefault();
                                GetModifyLog.IsDeleted = true;
                                Entry(GetLog).State = EntityState.Modified;
                                Entry(GetDetail).State = EntityState.Modified;
                                Entry(GetModifyLog).State = EntityState.Modified;

                                Entry(GetHeaderMM).State = EntityState.Modified;
                                MMSAPLog.Add(DataSAPLog);
                                MMWorkflowLog.Add(DataMMWorkflowLogNine);
                                Entry(GetHeaderMM).State = EntityState.Modified;
                                SaveChanges();
                                if (environment == "Development")
                                {
                                    var Returnq = new GeneralContent()
                                    {
                                        Error = false,
                                        Message = "Modify Request Have Been Successfully Made on SAP"

                                    };
                                    return Returnq;
                                }
                                else
                                {
                                    var EmailServices = _EmailServices.EmailSender(Email, GetHeaderMM.RequestorEmail.Trim(), "Aproval Deletion Have Been Successfully Made on SAP",
                           GetDetailMM, "", 20, GetHeaderMM.RequestNumber, null, null);
                                    var Return = new GeneralContent()
                                    {
                                        Error = false,
                                        Message = "Modify Request Have Been Successfully Made on SAP"

                                    };
                                    return Return;
                                }



                            }

                        }
                        else
                        {

                            var DataSAPLog = new MMSAPLog()
                            {
                                TipeRequest = 3,
                                Env = environment,
                                UrlSAP = CreateMMSAP.SAPUrl,
                                PayloadReturn = JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                isError = true,
                                Messagess = "Gagal Terhubung Ke Service SAP " + CreateMMSAP.Code + CreateMMSAP.Reason + CreateMMSAP.SAPUrl,
                                Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                RequestNumber = Entity.RequestNumber,
                                LogDated = DateTime.Now

                            };
                            MMSAPLog.Add(DataSAPLog);
                            SaveChanges();
                            var Returnxs = new GeneralContent()
                            {
                                Error = true,
                                Code = CreateMMSAP.Code,
                                Message = "Gagal Terhubung Ke Service SAP " + CreateMMSAP.Code + CreateMMSAP.Reason + CreateMMSAP.SAPUrl

                            };
                            return Returnxs;

                        }
                    }
                    //create new 
                    else
                    {
                        var DataPayload = new MMRequestDetail()
                        {
                            MaterialCategory=Entity.MaterialCategory,
                            MaterialGroup=Entity.MaterialGroups,
                            Purpose=Entity.Purpose,
                            MaterialDescription=Entity.MaterialDescription,
                            MMType=Entity.MMType,
                            ValuationClass=Entity.ValuationClass,
                            PlantCode=Entity.PlantCode,
                            PurchasingGroup="",
                            UOM=Entity.UOM,
                            SerialNumber=Entity.SerialNumber,
                            Manufacturer=Entity.ManufacturerPartNumber,
                            ExternalManufacturer=Entity.ExternalManufacturer,
                            Availabilitys=Entity.Availability,
                            LoadingGrp=Entity.LoadingGrp,
                            TransGrp=Entity.TransGrp,
                            MRPType=Entity.MRPType,
                            ProdHierarchy=Entity.ProdHierarchy,
                            TaxData=Entity.Tax,
                            DistrChanel=Entity.DistrChanel,
                            ItemCategoryGroup=Entity.ItemCategoryGroup,
                            IndustrySector=Entity.IndustrySector,
                            AdditionalMatDesc=Entity.AdditionalMMDesc,
                            
                            SalesOrg=Entity.SalesOrg,
                            ProfitCentre=Entity.ProfitCentre,
                            WarehouseNumber=Entity.WarehouseNumber,
                            AcctAssmtGrpMat=Entity.AccAssmtGrpMat
                        };
                        GeneralResponsesHelperAPI CreateMMSAP;
                      
                        if(GetHeaderMM.JenisMM=="Trading")
                        {
                            CreateMMSAP = APIHelper.SAPConnectionTradingMM(DataPayload);

                        }
                        else
                        {
                            CreateMMSAP = APIHelper.SAPConnectionMM(DataPayload);


                        }
                        string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];

                        if (CreateMMSAP.Code == 200)
                        {
                            var SAPReturns = new SAPAPIReturn()
                            {
                                MATNR = CreateMMSAP.DataAPI.ROW.MATNR,
                                MSGTX = CreateMMSAP.DataAPI.ROW.MSGTX,
                                MSGID = CreateMMSAP.DataAPI.ROW.MSGID,
                                MSGTY = CreateMMSAP.DataAPI.ROW.MSGTY
                                //SSASA
                            };
                            if (CreateMMSAP.DataAPI.ROW.MSGTY == "E" || CreateMMSAP.DataAPI.ROW.MATNR=="")
                            {

                             
                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 1,
                                    PayloadReturn = JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                    Env = environment,
                                    UrlSAP = CreateMMSAP.SAPUrl,
                                    Messagess = CreateMMSAP.DataAPI.ROW.MSGTX,
                                    isError=true,
                                    Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                    RequestNumber = Entity.RequestNumber,
                                    LogDated = DateTime.Now

                                };
                                MMSAPLog.Add(DataSAPLog);
                                SaveChanges();

                                if (environment == "Development")
                                {
                                    var Return = new GeneralContent()
                                    {
                                        Error = true,
                                        Message = "MM Cannot Be Created On SAP Because Some Failure : " + CreateMMSAP.DataAPI.ROW.MSGTX + " " + CreateMMSAP.SAPUrl

                                    };
                                    return Return;
                                }
                                else
                                {
                                    var EmailServices = _EmailServices.EmailSender(Email, GetHeaderMM.RequestorEmail.Trim(), "New SAP MM/SM Request No " + GetHeaderMM.MMNumber + "Is Completed",
                           GetDetailMM, "", 9, GetHeaderMM.RequestNumber, null, null);
                                    var Returnx = new GeneralContent()
                                    {
                                        Error = true,
                                        Code = 500,
                                        Message = "MM Cannot Be Created On SAP Because Some Failure : " + CreateMMSAP.DataAPI.ROW.MSGTX + " " + CreateMMSAP.SAPUrl

                                    };
                                    return Returnx;
                                }
                            }

                           

                            else
                            {
                                var DataMMWorkflowLogNine = new MMWorkflowLog()
                                {
                                    RequestNumber = Entity.RequestNumber,
                                    StatusWorkflow = _WorkflowStatus.MMWorkflowStepNine(),
                                    ModifiedBy = Email,
                                    Actor=Email,
                                    Reason=Entity.Reason,
                                    ModifiedDated = DateTime.Now,
                                    Step = 9
                                };
                                DataMMWorkflowLogNine.Actor = GetHeaderMM.RequestorEmail;
                                GetHeaderMM.MMNumber = CreateMMSAP.DataAPI.ROW.MATNR;
                                GetHeaderMM.StatusWorkflow = "09";
                                GetDetailMM.RequestNumber = Entity.RequestNumber;
                                GetDetailMM.PlantCode = Entity.PlantCode;
                                GetDetailMM.PurchasingGroup = "";
                                GetDetailMM.MMType = Entity.MMType;
                                GetDetailMM.IndustrySector = Entity.IndustrySector;
                                GetDetailMM.MaterialCategory = Entity.MaterialCategory;
                                GetDetailMM.UOM = Entity.UOM;
                                GetDetailMM.GL = Entity.GL;
                                GetDetailMM.GLDesc = Entity.GLDesc;
                                GetDetailMM.Purpose = Entity.Purpose;
                                GetDetailMM.ProdHierarchy = Entity.ProdHierarchy;
                                GetDetailMM.ProfitCentre = Entity.ProfitCentre;
                                GetDetailMM.WarehouseNumber = Entity.WarehouseNumber;
                                GetDetailMM.SerialNumber = Entity.SerialNumber;
                                GetDetailMM.SalesOrg = Entity.SalesOrg;
                                GetDetailMM.LoadingGrp = Entity.LoadingGrp;
                                GetDetailMM.TransGrp = Entity.TransGrp;
                                GetDetailMM.Manufacturer = Entity.ManufacturerPartNumber;
                                GetDetailMM.ExternalManufacturer = Entity.ExternalManufacturer;
                                GetDetailMM.ItemCategoryGroup = Entity.ItemCategoryGroup;
                                GetDetailMM.Availabilitys = Entity.Availability;
                                GetDetailMM.AcctAssmtGrpMat = Entity.AccAssmtGrpMat;
                                GetDetailMM.MRPType = Entity.MRPType;
                                GetDetailMM.TaxData = Entity.Tax;
                                GetDetailMM.MaterialDescription = Entity.MaterialDescription;
                                GetDetailMM.ValuationClass = Entity.ValuationClass;
                                GetHeaderMM.ModifyDated = DateTime.Now;
                                GetHeaderMM.RequestDate = DateTime.Now;
                                var DataSAPLog = new MMSAPLog()
                                {
                                    TipeRequest = 1,
                                    PayloadReturn = JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                    Env = environment,
                                    UrlSAP = CreateMMSAP.SAPUrl,
                                    isError=false,
                                    Messagess = CreateMMSAP.Reason,
                                    Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                    RequestNumber = Entity.RequestNumber,
                                    LogDated = DateTime.Now

                                };
                                MMSAPLog.Add(DataSAPLog);
                                MMWorkflowLog.Add(DataMMWorkflowLogNine);
                                Entry(GetDetailMM).State = EntityState.Modified;
                                Entry(GetHeaderMM).State = EntityState.Modified;
                                SaveChanges();
                                if (environment == "Development")
                                {
                                    var Return = new GeneralContent()
                                    {
                                        Error = false,
                                        Message = CreateMMSAP.SAPUrl + "MM Request Have Been Successfully Created On SAP With SAP Number  " + GetHeaderMM.MMNumber

                                    };
                                    return Return;
                                }
                                else
                                {
                                    var EmailServices = _EmailServices.EmailSender(Email, GetHeaderMM.RequestorEmail.Trim(), "New SAP MM/SM Request No " + GetHeaderMM.MMNumber + "Is Completed",
                           GetDetailMM, "", 9, GetHeaderMM.RequestNumber, null, null);
                                    var Returnx = new GeneralContent()
                                    {
                                        Error = false,
                                        Code = 200,
                                        Message = "MM Request Have Been Successfully Created On SAP With SAP Number  " + GetHeaderMM.MMNumber

                                    };
                                    return Returnx;
                                }
                             


                            }

                        }
                        else
                        {

                            var DataSAPLog = new MMSAPLog()
                            {
                                TipeRequest = 1,
                                Env = environment,
                                PayloadReturn = JsonConvert.SerializeObject(CreateMMSAP.DataAPI),
                                UrlSAP = CreateMMSAP.SAPUrl,
                                isError = true,
                                Messagess = CreateMMSAP.Reason,
                                Payload = JsonConvert.SerializeObject(CreateMMSAP.DataPayload),
                                RequestNumber = Entity.RequestNumber,
                                LogDated = DateTime.Now

                            };
                            MMSAPLog.Add(DataSAPLog);
                            SaveChanges();
                            var Returnxs = new GeneralContent()
                            {
                                Error = true,
                                Code = CreateMMSAP.Code,
                                Message = "Gagal Terhubung Ke Service SAP " + CreateMMSAP.Code + CreateMMSAP.Reason + CreateMMSAP.SAPUrl

                            };
                            return Returnxs;


                        }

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
            catch (Exception ex)
            {
               
                var Returnqs = new GeneralContent()
                {
                    Error = true,
                    Code=500,
                    Message = $"{ex}"

                };
                return Returnqs;
            }
        }

        public GeneralContent UpdateMMRequestSubmitTradingApproval(RequestMMTrading Entity,string Email)
        {
            try
            {
                var GetDetailMM = MMRequestDetail.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();
                var GetHeaderMM = MMRequestHeader.Where(es => es.RequestNumber == Entity.RequestNumber).FirstOrDefault();

                //if (GetHeaderMM.StatusWorkflow != "03" || GetHeaderMM.StatusWorkflow != "01")
                //{
                //    var Returns = new GeneralContent()
                //    {
                //        Error = true,
                //        Message = "Request Tidak Bisa Di Edit"

                //    };
                //    return Returns;
                //}
                var DataMMWorkflowLog = new MMWorkflowLog()
                {
                    RequestNumber = Entity.RequestNumber,
                    ModifiedBy = Email,
                    ModifiedDated = DateTime.Now,
                    StatusWorkflow = "Approved"

                };

                GetDetailMM.RequestNumber = Entity.RequestNumber;
                GetDetailMM.PlantCode = Entity.PlantCode;
                GetDetailMM.PurchasingGroup = Entity.Purchasing;
                GetDetailMM.MMType = Entity.MMType;
                GetDetailMM.IndustrySector = Entity.IndustrySector;

                GetDetailMM.MaterialCategory = Entity.MaterialCategory;
                GetDetailMM.UOM = Entity.UOM;
                GetDetailMM.MaterialGroup = Entity.MaterialGroups;
                GetDetailMM.AdditionalMatDesc = Entity.AdditionalMatDesc;
             

                GetDetailMM.Purpose = Entity.Purpose;

                GetDetailMM.MaterialDescription = Entity.MaterialDescription;

                GetHeaderMM.RequestorEmail = Entity.RequestorEmail;
                GetHeaderMM.RequestorName = Entity.RequestorName;
                GetHeaderMM.StatusWorkflow = "04";

                Entry(GetDetailMM).State = EntityState.Modified;
                Entry(GetHeaderMM).State = EntityState.Modified;
                MMWorkflowLog.Add(DataMMWorkflowLog);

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
        public GeneralContent GetWorkflowLog(string RequestNumber)
        {
            try
            {
                var Data = MMWorkflowLog.AsQueryable();
                var QueryData = Data.Select(es => new MMWorkflowLogDTO
                {
                    WorkflowLogID=es.WorkflowLogID,
                    RequestNumber=es.RequestNumber,
                    Reason=es.Reason,
                    Actor=es.Actor,
                    StatusWorkflow=es.StatusWorkflow,
                    ModifiedDated=es.ModifiedDated,
                    ModifiedBy=es.ModifiedBy
                }).OrderBy(es=>es.WorkflowLogID).Where(es => es.RequestNumber == RequestNumber).ToList();

                var GetList = QueryData.AsQueryable();
                var List = new List<ViewWorkflowLogDTO>();
                foreach(var x in GetList)
                {
                    var Item = new ViewWorkflowLogDTO();
                    Item.Actor = x.Actor;
                    Item.ModifiedBy = x.ModifiedBy;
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
                    ListViewWorkflowLog = List.OrderBy(es=>es.Step).ToList()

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


        public GeneralContent GetWorkflowLogSAP(string RequestNumber, string Plant)
        {
            try
            {
                var Data = MMWorkflowLog.AsQueryable();
                var QueryData = Data.Select(es => new MMWorkflowLogDTO
                {
                    WorkflowLogID = es.WorkflowLogID,
                    RequestNumber = es.RequestNumber,
                    Reason = es.Reason,
                    Actor = es.Actor,
                    StatusWorkflow = es.StatusWorkflow,
                    ModifiedDated = es.ModifiedDated,
                    ModifiedBy = es.ModifiedBy
                }).OrderBy(es => es.WorkflowLogID).Where(es => es.RequestNumber == RequestNumber+"-"+Plant).ToList();

                var GetList = QueryData.AsQueryable();
                var List = new List<ViewWorkflowLogDTO>();
                foreach (var x in GetList)
                {
                    var Item = new ViewWorkflowLogDTO();
                    Item.Actor = x.Actor;
                    Item.ModifiedBy = x.ModifiedBy;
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
                    ListViewWorkflowLog = List.OrderBy(es => es.Step).ToList()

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
        public GeneralContent ValidasiDeletion(string RequestNumber)
        {
            try
            {
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message ="OK"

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

        public GeneralContent GetDataModified(string RequestNumber)
        {
            try
            {
                var GetMMHeader = MMRequestHeader.Select(es => new MMRequestHeaderViewDTO
                {
                  RequestNumber=es.RequestNumber,
                    SAPMMNumber = es.MMNumber

                }).Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                var Data = MMLogModify.Where(es => es.RequestNumber == RequestNumber && es.IsDeleted == false).FirstOrDefault();
                var DetailData = JsonConvert.DeserializeObject<MMRequestDetailDTO>(Data.Datas);
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    DataMMRequestDetail = DetailData,
                    DataMMHeaderView = GetMMHeader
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
                public GeneralContent GetMMDetailForEdit(string RequestNumber)
        {
            try
            {
                var GetMMHeader = MMRequestHeader.Select(es => new MMRequestHeaderDTO
                {
                    Approver = es.Approver,
                    RequestNumber = es.RequestNumber,
                    RequestorName = es.RequestorName,
                    RequestDate = es.RequestDate,
                    RequestorEmail=es.RequestorEmail,
                    MMNumber=es.MMNumber,
                    StatusWorkflow=es.StatusWorkflow
                    

                }).Where(es => es.RequestNumber == RequestNumber).FirstOrDefault();
                var GetEmployee = NewGetEmployeeLogon(GetMMHeader.RequestorEmail.Trim());

                var GetViewHeader = new MMRequestHeaderViewDTO()
                {
                    Approver = GetMMHeader.Approver,
                    RequestNumber = GetMMHeader.RequestNumber,
                    RequestorName = GetMMHeader.RequestorName,
                    RequestDate = GetMMHeader.RequestDate.ToString("dd MMMM yyyy"),
                    RequestorEmail = GetMMHeader.RequestorEmail,
                    SAPMMNumber=GetMMHeader.MMNumber,
                    WorkflowStatus=GetMMHeader.StatusWorkflow
                };

                if (GetMMHeader.JenisMM == "Non Trading")
                {
                    var GetData = MMRequestDetail.Select(es => new MMRequestDetailDTO
                    {
                        RequestNumber = es.RequestNumber,
                        ItemCategoryGroup = es.ItemCategoryGroup,
                        PlantCode = es.PlantCode,
                        IndustrySector = es.IndustrySector,
                        StoredLocation = es.StoredLocation,
                        ProdHierarchy = es.ProdHierarchy,
                        PurposeDeletion=es.PurposeDeletion,
                        PurposeModify=es.PurposeModify,
                        PurposeUnDeletion=es.PurposeUndeletion,
                        PurchasingGroup = es.PurchasingGroup,
                        MMType = es.MMType,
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
                        MaterialGroup = es.MaterialGroup,
                        MRPType = es.MRPType,
                        GL = es.GL,
                        AdditionalMatDesc=es.AdditionalMatDesc,
                        
                        GLDesc = es.GLDesc,
                        ExternalManufacturer = es.ExternalManufacturer,
                        SalesOrg = es.SalesOrg,
                        ProfitCentre = es.ProfitCentre,
                        WarehouseNumber = es.WarehouseNumber,
                        Purpose = es.Purpose,
                        MaterialDescription = es.MaterialDescription,
                        ValuationClass = es.ValuationClass,
                        AcctAssmtGrpMat = es.AcctAssmtGrpMat,
                        FileNames = es.FileNames,
                        FileUrl = es.FileUrl,
                        MatDesc = MMWorkflowConfig.Where(x => x.MaterialGroup == es.MaterialGroup).FirstOrDefault().Descriptions


                    }).Where(es => es.RequestNumber == RequestNumber).AsEnumerable().Select(es => new MMRequestDetailDTO
                    {
                        RequestNumber = es.RequestNumber,
                        ItemCategoryGroup = es.ItemCategoryGroup,
                        PlantCode = es.PlantCode,
                        IndustrySector = es.IndustrySector,
                        StoredLocation = es.StoredLocation,
                        ProdHierarchy = es.ProdHierarchy,
                        MatDesc = es.MatDesc,
                        PurchasingGroup = es.PurchasingGroup,
                        MMType = es.MMType,
                        AuthorizationGroup = es.AuthorizationGroup,
                        MaterialCategory = es.MaterialCategory,
                        DistrChanel = es.DistrChanel,
                        PurposeDeletion = es.PurposeDeletion,
                        PurposeModify = es.PurposeModify,
                        PurposeUnDeletion = es.PurposeUnDeletion,
                        UOM = es.UOM,
                        TaxData = es.TaxData,
                        Extend = es.Extend,
                        SerialNumber = es.SerialNumber,
                        Manufacturer = es.Manufacturer,
                        LoadingGroup = es.LoadingGroup,
                        TransGrp = es.TransGrp,
                        Batch = es.Batch,
                        Availabilitys = es.Availabilitys,
                        MaterialGroup = es.MaterialGroup,
                        MRPType = es.MRPType,
                        GL = es.GL,
                        GLDesc = es.GLDesc,
                        ExternalManufacturer = es.ExternalManufacturer,
                        SalesOrg = es.SalesOrg,
                        ProfitCentre = es.ProfitCentre,
                        WarehouseNumber = es.WarehouseNumber,
                        Purpose = es.Purpose,
                        MaterialDescription = es.MaterialDescription,
                        AdditionalMatDesc = es.AdditionalMatDesc,
                        ValuationClass = es.ValuationClass,
                        AcctAssmtGrpMat = es.AcctAssmtGrpMat,
                        FileNames = es.FileNames,
                        FileUrl = es.FileUrl
                    }
             ).FirstOrDefault();


                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        DataMMRequestDetail = GetData,
                        DataMMHeaderView = GetViewHeader,
                        EmployeeDetail = GetEmployee.EmployeeDetail


                    };
                    return Return;
                }
               else
                {
                    var GetData = MMRequestDetail.Select(es => new MMRequestDetailDTO
                    {
                        RequestNumber = es.RequestNumber,
                        ItemCategoryGroup = es.ItemCategoryGroup,
                        PlantCode = es.PlantCode,
                        IndustrySector = es.IndustrySector,
                        StoredLocation = es.StoredLocation,
                        ProdHierarchy = es.ProdHierarchy,
                        PurposeDeletion = es.PurposeDeletion,
                        PurposeModify = es.PurposeModify,
                        PurposeUnDeletion = es.PurposeUndeletion,
                        PurchasingGroup = es.PurchasingGroup,
                        MMType = es.MMType,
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
                        MaterialGroup = es.MaterialGroup,
                        MRPType = es.MRPType,
                        GL = es.GL,
                        GLDesc = es.GLDesc,
                        ExternalManufacturer = es.ExternalManufacturer,
                        SalesOrg = es.SalesOrg,
                        ProfitCentre = es.ProfitCentre,
                        WarehouseNumber = es.WarehouseNumber,
                        Purpose = es.Purpose,
                        AdditionalMatDesc=es.AdditionalMatDesc,
                        MaterialDescription = es.MaterialDescription,
                        ValuationClass = es.ValuationClass,
                        AcctAssmtGrpMat = es.AcctAssmtGrpMat,
                        FileNames = es.FileNames,
                        FileUrl = es.FileUrl,
                        MatDesc = MMWorkflowConfig.Where(x => x.MaterialGroup == es.MaterialGroup).FirstOrDefault().Descriptions


                    }).Where(es => es.RequestNumber == RequestNumber).AsEnumerable().Select(es => new MMRequestDetailDTO
                    {
                        RequestNumber = es.RequestNumber,
                        ItemCategoryGroup = es.ItemCategoryGroup,
                        PlantCode = es.PlantCode,
                        IndustrySector = es.IndustrySector,
                        StoredLocation = es.StoredLocation,
                        ProdHierarchy = es.ProdHierarchy,
                        MatDesc = es.MatDesc,
                        PurchasingGroup = es.PurchasingGroup,
                        MMType = es.MMType,
                        AuthorizationGroup = es.AuthorizationGroup,
                        MaterialCategory = es.MaterialCategory,
                        DistrChanel = es.DistrChanel,
                        UOM = es.UOM,
                        TaxData = es.TaxData,
                        Extend = es.Extend,
                        SerialNumber = es.SerialNumber,
                        Manufacturer = es.Manufacturer,
                        LoadingGroup = es.LoadingGroup,
                        TransGrp = es.TransGrp,
                        PurposeDeletion = es.PurposeDeletion,
                        PurposeModify = es.PurposeModify,
                        PurposeUnDeletion = es.PurposeUnDeletion,
                        Batch = es.Batch,
                        Availabilitys = es.Availabilitys,
                        MaterialGroup = es.MaterialGroup,
                        MRPType = es.MRPType,
                        GL = es.GL,
                        GLDesc = es.GLDesc,
                        ExternalManufacturer = es.ExternalManufacturer,
                        SalesOrg = es.SalesOrg,
                        ProfitCentre = es.ProfitCentre,
                        WarehouseNumber = es.WarehouseNumber,
                        Purpose = es.Purpose,
                        MaterialDescription=es.MaterialDescription,
                       AdditionalMatDesc=es.AdditionalMatDesc,
                        ValuationClass = es.ValuationClass,
                        AcctAssmtGrpMat = es.AcctAssmtGrpMat,
                        FileNames = es.FileNames,
                        FileUrl = es.FileUrl
                    }
                    ).FirstOrDefault();


                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        DataMMRequestDetail = GetData,
                        DataMMHeaderView = GetViewHeader,
                        EmployeeDetail = GetEmployee.EmployeeDetail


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


        public GeneralContent GetProdHirarki()
        {
            try
            {
                var Data = T179.Select(es => new T179DTOs
                {
                    Id = es.Id,
                    PRODH = es.PRODH
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListProdHirarki=Data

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

        public GeneralContent GetProfitCentre()
        {
            try
            {
                var Data = CEPC.Select(es => new CEPCDTO
                {
                    Id = es.Id,
                    PRCTR = es.PRCTR
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListProfitCentre = Data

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

        public GeneralContent GetManufPartNumber()
        {
            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
            try
            {
                if(environment=="Development")
                {
                    var Manuf = System.Configuration.ConfigurationManager.AppSettings["ManufPartNumber-DEV"];

                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        ManufPartNumber = Manuf

                    };
                    return Return;
                }
                if(environment=="Production")
                {
                    var Manuf = System.Configuration.ConfigurationManager.AppSettings["ManufPartNumber-PROD"];

                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        ManufPartNumber = Manuf

                    };
                    return Return;
                }
                else
                {
                    var Manuf = System.Configuration.ConfigurationManager.AppSettings["ManufPartNumber-QA"];

                    var Return = new GeneralContent()
                    {
                        Error = false,
                        Message = "OK",
                        ManufPartNumber = Manuf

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

        public GeneralContent GetItemCategory()
        {
            try
            {
                var Data = TPTMT.Select(es => new TPTMTDTO
                {
                    Id = es.Id,
                    MTPOS= es.MTPOS,
                    BEZEI=es.BEZEI
                }).ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListTPTMT = Data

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

        public GeneralContent CreateDraftMMTradingNewVer(RequestMMTrading Entity)
        {
            try
            {
                string filename = "";
                string filepath = "";
                if (Entity.Files == null || Entity.Files.ContentLength < 0)
                {


                    var DataMMRequestHeader = new MMRequestHeader()
                    {
                        RequestNumber = GetID().RequestNumber,
                        RequestDate = DateTime.Now.Date,
                        RequestorName = Entity.RequestorName,
                        RequestorEmail = Entity.RequestorEmail,
                        StatusWorkflow = "01",
                        IsDeleted = false,
                        ModifyDated = DateTime.Now,
                        ModifiedBy = null,
                        JenisMM = "Trading"
                    };

                    var DataMMRequestDetail = new MMRequestDetail()
                    {
                        RequestNumber = DataMMRequestHeader.RequestNumber,
                        MaterialCategory = Entity.MaterialCategory,
                        PlantCode = Entity.PlantCode,
                        PurchasingGroup = Entity.Purchasing,
                        MMType = Entity.MMType,
                        UOM = Entity.UOM,
                        MaterialGroup = Entity.MaterialGroups,
                        Purpose = Entity.Purpose,
                        MaterialDescription = Entity.MaterialDescription,
                        ValuationClass = Entity.ValuationClass,
                        AcctAssmtGrpMat=Entity.AccAssmtGrpMat,
                        IndustrySector=Entity.IndustrySector,
                        MRPType=Entity.MRPType,
                        ItemCategoryGroup=Entity.ItemCategoryGroup,
                       ProdHierarchy=Entity.ProdHierarchy,
                       SerialNumber=Entity.SerialNumber,
                       ProfitCentre= Entity.ProfitCentre,
                       Manufacturer=Entity.ManufacturerPartNumber,
                       ExternalManufacturer=Entity.ExternalManufacturer,
                       SalesOrg=Entity.SalesOrg,
                       TaxData=Entity.Tax,
                       TransGrp=Entity.TransGrp,
                       LoadingGrp=Entity.LoadingGrp,
                       DistrChanel=Entity.DistrChanel,
                       Availabilitys=Entity.Availability,
                       WarehouseNumber=Entity.WarehouseNumber,
                        FileUrl = null,
                        FileNames = null

                    };



                    if (Entity.MaterialGroups == null || Entity.MaterialGroups == "")
                    {
                        DataMMRequestHeader.Approver = null;
                    }
                    else
                    {
                        var GetApprover = MMWorkflowConfig.Where(es => es.MaterialGroup == DataMMRequestDetail.MaterialGroup).FirstOrDefault();
                        DataMMRequestHeader.Approver = GetApprover.CEG + "," + GetApprover.SourcingLead + "," + GetApprover.BuyerSCCP;

                    }


                    MMRequestHeader.Add(DataMMRequestHeader);
                    MMRequestDetail.Add(DataMMRequestDetail);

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
                    var GetExt = Path.GetExtension(Entity.Files.FileName).ToLower();
                    if (GetExt == ".pdf" || GetExt == ".docx" || GetExt == ".doc" || GetExt == ".png" || GetExt == ".jpg"
                         || GetExt == ".jpeg"
                         || GetExt == ".xlsx" || GetExt == ".xls")
                    {

                        var FileSize = Entity.Files.ContentLength;

                        if (FileSize > 2 * 1048576)
                        {
                            var Returnq = new GeneralContent()
                            {
                                Error = true,
                                Message = "Filesize of Uploaded File is too Large. The Maximum File Size is 2MB "


                            };
                            return Returnq;

                        }
                        filename = Path.GetFileName(Entity.Files.FileName);
                        filepath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Upload/MM"), filename);

                        if (System.IO.File.Exists(filepath))
                        {
                            var Returnq = new GeneralContent()
                            {
                                Error = true,
                                Message = "A File With The Name " + Entity.Files.FileName + "Already Exist"


                            };
                            return Returnq;
                        }
                        var DataMMRequestHeader = new MMRequestHeader()
                        {
                            RequestNumber = GetID().RequestNumber,
                            RequestDate = DateTime.Now.Date,
                            RequestorName = Entity.RequestorName,
                            RequestorEmail = Entity.RequestorEmail,
                            StatusWorkflow = "01",
                            IsDeleted = false,
                            ModifyDated = null,
                            ModifiedBy = null,
                            JenisMM = "Trading"
                        };

                        var DataMMRequestDetail = new MMRequestDetail()
                        {
                            RequestNumber = DataMMRequestHeader.RequestNumber,
                            MaterialCategory = Entity.MaterialCategory,
                            PlantCode = Entity.PlantCode,
                            PurchasingGroup = Entity.Purchasing,
                            MMType = Entity.MMType,
                            UOM = Entity.UOM,
                            MaterialGroup = Entity.MaterialGroups,
                            Purpose = Entity.Purpose,
                            MaterialDescription = Entity.MaterialDescription,
                            ValuationClass = Entity.ValuationClass,
                            AcctAssmtGrpMat = Entity.AccAssmtGrpMat,
                            IndustrySector = Entity.IndustrySector,
                            MRPType = Entity.MRPType,
                            ItemCategoryGroup = Entity.ItemCategoryGroup,
                            ProdHierarchy = Entity.ProdHierarchy,
                            SerialNumber = Entity.SerialNumber,
                            ProfitCentre = Entity.ProfitCentre,
                            Manufacturer = Entity.ManufacturerPartNumber,
                            ExternalManufacturer = Entity.ExternalManufacturer,
                            SalesOrg = Entity.SalesOrg,
                            TaxData = Entity.Tax,
                            TransGrp = Entity.TransGrp,
                            LoadingGrp = Entity.LoadingGrp,
                            DistrChanel = Entity.DistrChanel,
                            Availabilitys = Entity.Availability,
                            WarehouseNumber = Entity.WarehouseNumber,
                            FileUrl = null,
                            FileNames = null

                        };



                        if (Entity.MaterialGroups == null || Entity.MaterialGroups == "")
                        {
                            DataMMRequestHeader.Approver = null;
                        }
                        else
                        {
                            var GetApprover = MMWorkflowConfig.Where(es => es.MaterialGroup == DataMMRequestDetail.MaterialGroup).FirstOrDefault();
                            DataMMRequestHeader.Approver = GetApprover.CEG + "," + GetApprover.SourcingLead + "," + GetApprover.BuyerSCCP;

                        }


                        var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                        Entity.Files.SaveAs(filepath);
                        DataMMRequestDetail.FileNames = filename;
                        //DataMMRequestDetail.FileUrl = x+"/Upload/MM/"+filename;
                        DataMMRequestDetail.FileUrl = x + "/Upload/MM/" + filename;

                        MMRequestHeader.Add(DataMMRequestHeader);
                        MMRequestDetail.Add(DataMMRequestDetail);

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
                        var Returnq = new GeneralContent()
                        {
                            Error = true,
                            Message = "Your File Cant Be Uploaded Because It Againts Our Policy"


                        };
                        return Returnq;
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

        public GeneralContent CreateDraftMMNonTrading(RequestMMNonTrading Entity)
        {
            try
            {
                string filename = "";
                string filepath = "";
                if (Entity.Files == null || Entity.Files.ContentLength < 0)
                {


                    var DataMMRequestHeader = new MMRequestHeader()
                    {
                        RequestNumber = GetID().RequestNumber,
                        RequestDate = DateTime.Now.Date,
                        RequestorName = Entity.RequestorName,
                        RequestorEmail = Entity.RequestorEmail,
                        StatusWorkflow = "01",
                        IsDeleted = false,
                        ModifyDated = DateTime.Now,
                        ModifiedBy = null,
                        JenisMM = "Non Trading",
                        Approver=Entity.PICApprover
                    };

                    var DataMMRequestDetail = new MMRequestDetail()
                    {
                        RequestNumber = DataMMRequestHeader.RequestNumber,
                        MaterialCategory = Entity.MaterialCategory,
                        PlantCode = Entity.PlantCode,
                        PurchasingGroup = Entity.PurchasingGroup,
                        MMType = Entity.MMType,
                        UOM = Entity.UOM,
                        MaterialGroup = Entity.MaterialGroups,
                        GL = Entity.GL,
                        GLDesc = Entity.GLDesc,
                        Purpose = Entity.Purpose,
                        MaterialDescription = Entity.MaterialDescription,
                        AdditionalMatDesc= Entity.AdditionalMMDesc,
                        ValuationClass = Entity.ValuationClass,
                        IndustrySector = Entity.IndustrySector,
                        FileUrl = null,
                        FileNames = null

                    };



                  

                    MMRequestHeader.Add(DataMMRequestHeader);
                    MMRequestDetail.Add(DataMMRequestDetail);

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
                    var GetExt = Path.GetExtension(Entity.Files.FileName).ToLower();
                    if (GetExt == ".pdf" || GetExt == ".docx" || GetExt == ".doc" || GetExt == ".png" || GetExt == ".jpg"
                         || GetExt == ".jpeg"
                         || GetExt == ".xlsx" || GetExt == ".xls")
                    {

                        var FileSize = Entity.Files.ContentLength;

                        if (FileSize > 2 * 1048576)
                        {
                            var Returnq = new GeneralContent()
                            {
                                Error = true,
                                Message = "Filesize of Uploaded File is too Large. The Maximum File Size is 2MB "


                            };
                            return Returnq;

                        }
                        filename = Path.GetFileName(Entity.Files.FileName);
                        filepath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/Upload/MM"), filename);

                        if (System.IO.File.Exists(filepath))
                        {
                            var Returnq = new GeneralContent()
                            {
                                Error = true,
                                Message = "A File With The Name " + Entity.Files.FileName + "Already Exist"


                            };
                            return Returnq;
                        }
                        var DataMMRequestHeader = new MMRequestHeader()
                        {
                            RequestNumber = GetID().RequestNumber,
                            RequestDate = DateTime.Now.Date,
                            RequestorName = Entity.RequestorName,
                            RequestorEmail = Entity.RequestorEmail,
                            StatusWorkflow = "01",
                            IsDeleted = false,
                            ModifyDated = null,
                            ModifiedBy = null,
                            JenisMM = "Non Trading",
                            Approver=Entity.PICApprover
                        };

                        var DataMMRequestDetail = new MMRequestDetail()
                        {
                            RequestNumber = DataMMRequestHeader.RequestNumber,
                            MaterialCategory = Entity.MaterialCategory,
                            PlantCode = Entity.PlantCode,
                            PurchasingGroup = Entity.PurchasingGroup,
                            MMType = Entity.MMType,
                            UOM = Entity.UOM,
                            MaterialGroup = Entity.MaterialGroups,
                            GL = Entity.GL,
                            GLDesc = Entity.GLDesc,
                            Purpose = Entity.Purpose,
                            MaterialDescription = Entity.MaterialDescription,
                            AdditionalMatDesc = Entity.AdditionalMMDesc,
                            ValuationClass = Entity.ValuationClass,
                            IndustrySector = Entity.IndustrySector

                        };


                        var x = System.Web.HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
                        Entity.Files.SaveAs(filepath);
                        DataMMRequestDetail.FileNames = filename;
                        //DataMMRequestDetail.FileUrl = x+"/Upload/MM/"+filename;
                        DataMMRequestDetail.FileUrl = x + "/Upload/MM/" + filename;

                        MMRequestHeader.Add(DataMMRequestHeader);
                        MMRequestDetail.Add(DataMMRequestDetail);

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
                        var Returnq = new GeneralContent()
                        {
                            Error = true,
                            Message = "Your File Cant Be Uploaded Because It Againts Our Policy"


                        };
                        return Returnq;
                    }
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = "Service Error Occured : "+ ex.Message+" "+ex.InnerException

                };
                return Return;
            }
        }

        public GeneralContent GetMMDashboardInfo(string userEmail)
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

                List<string> AdminList = MMAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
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

                MMDashboardReportDTO Data = new MMDashboardReportDTO();

                using (SqlConnection conn = (SqlConnection)this.Database.Connection)
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SP_GetMMDashboardInfo", conn);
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
                    DataDashboardMM = Data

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

        public ESMGeneralContent GetMMTrend(string userEmail, MMReportFilterDTO Entity)
        {
            try
            {
                bool IsAdmin = false;
                string UserPlant = "";

                List<string> AdminList = MMAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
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

                List<MMRequestTrend> ListMMTrend = new List<MMRequestTrend>();
                StringBuilder sqlQuery = new StringBuilder();
                sqlQuery.Append(@"
                    select YEAR(a.requestDate) * 100 + MONTH(a.requestdate) as YearMonth, count(*) as TotalMMReq from MMRequestHeader a 
                    left join  MMRequestDetail b
                    on a.RequestNumber = b.RequestNumber
                    where 1 = 1 and (
	                    @IsAdmin = 1 
	                    or (@Plant is null or left(PlantCode, 4) = @Plant)
	                    or a.RequestorEmail = @CreatedBy 
	                    or a.Approver like '%'+ @CreatedBy +'%' 
	                    or a.PICBuyerSCCP = @CreatedBy 
	                    or a.PICSourcing = @CreatedBy
	                    )
                    and (@StartDate is null or a.RequestDate > @StartDate)
                    and (@EndDate is null or a.RequestDate < @EndDate)
                    and (@Purchasing is null or PurchasingGroup = @Purchasing)
                    and (@MaterialDescription is null or MaterialDescription like '%'+ @MaterialDescription +'%')
                    and (@MaterialGroup is null or MaterialGroup = @MaterialGroup)
                    and (@UOM is null or UOM = @UOM)
                    and (@Valuation is null or ValuationClass = @Valuation)
                    and (@MaterialCategory is null or MaterialCategory = @MaterialCategory)
                    "
                );

                if (Entity.StatusWorkflow != null)
                {
                    if (Entity.StatusWorkflow == "InProgress")
                    {
                        sqlQuery.Append(" and StatusWorkflow in ('02','04','05','06','07','08')");
                    }
                    else if (Entity.StatusWorkflow == "Rejected")
                    {
                        sqlQuery.Append(" and StatusWorkflow in ('03','0303','030303','03030303')");
                    }
                    else if (Entity.StatusWorkflow == "Completed")
                    {
                        sqlQuery.Append(" and a.RequestNumber IN (SELECT DISTINCT RequestNumber FROM MMWorkflowLog WHERE Step = 9)");
                    }
                    else if (Entity.StatusWorkflow != "" && Entity.StatusWorkflow != "*")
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
                    cmd.Parameters.AddWithValue("@MaterialDescription", (string.IsNullOrEmpty(Entity.MaterialDescription) ? (object)DBNull.Value : Entity.MaterialDescription));
                    cmd.Parameters.AddWithValue("@MaterialGroup", (string.IsNullOrEmpty(Entity.MaterialGroup) ? (object)DBNull.Value : Entity.MaterialGroup));
                    cmd.Parameters.AddWithValue("@UOM", (string.IsNullOrEmpty(Entity.UOM) ? (object)DBNull.Value : Entity.UOM));
                    cmd.Parameters.AddWithValue("@Valuation", (string.IsNullOrEmpty(Entity.Valuation) ? (object)DBNull.Value : Entity.Valuation));
                    cmd.Parameters.AddWithValue("@MaterialCategory", (string.IsNullOrEmpty(Entity.MaterialCategory) ? (object)DBNull.Value : Entity.MaterialCategory));
                    cmd.Parameters.AddWithValue("@IsAdmin", IsAdmin);
                    cmd.Parameters.AddWithValue("@Plant", UserPlant);

                    if (Entity.StatusWorkflow != null)
                    {
                        if (Entity.StatusWorkflow != "InProgress"
                            && Entity.StatusWorkflow != "Rejected"
                            && Entity.StatusWorkflow != "Completed"
                            && Entity.StatusWorkflow != "*"
                            && Entity.StatusWorkflow != string.Empty
                            )
                        {
                            cmd.Parameters.AddWithValue("@StatusWorkflow", Entity.StatusWorkflow);
                        }
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    foreach (DataRow row in dataTable.Rows)
                    {
                        MMRequestTrend trend = new MMRequestTrend();
                        trend.YearMonth = int.Parse(row["YearMonth"].ToString());
                        trend.TotalMMReq = int.Parse(row["TotalMMReq"].ToString());
                        ListMMTrend.Add(trend);
                    }
                }

                var Return = new ESMGeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMReqTrend = ListMMTrend

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new ESMGeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

        MMContext MMContext = new MMContext();
        public ESMGeneralContent GetMMRequest(string Email, MMReportFilterDTO Entity)
        {
            try
            {
                bool IsAdmin = false;
                string UserPlant = "";

                List<string> AdminList = MMAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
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

                    select  a.RequestNumber from MMRequestHeader a 
                    left join  MMRequestDetail b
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
                    and (@MaterialDescription is null or MaterialDescription like '%'+ @MaterialDescription +'%')
                    and (@MaterialGroup is null or MaterialGroup = @MaterialGroup)
                    and (@UOM is null or UOM = @UOM)
                    and (@Valuation is null or ValuationClass = @Valuation)
                    and (@PlantCode is null or PlantCode = @PlantCode)
                    and (@MaterialCategory is null or MaterialCategory = @MaterialCategory)
                    ");

                if (Entity.StatusWorkflow != null)
                {
                    if (Entity.StatusWorkflow == "processed")
                    {
                        sqlQuery.Append(" and StatusWorkflow not in ('01','03','09')");
                    }
                    else if (Entity.StatusWorkflow == "submitted")
                    {
                        sqlQuery.Append(" and StatusWorkflow != '01'");
                    }
                    else if (Entity.StatusWorkflow != "")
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
                    cmd.Parameters.AddWithValue("@MaterialDescription", (string.IsNullOrEmpty(Entity.MaterialDescription) ? (object)DBNull.Value : Entity.MaterialDescription));
                    cmd.Parameters.AddWithValue("@MaterialGroup", (string.IsNullOrEmpty(Entity.MaterialGroup) ? (object)DBNull.Value : Entity.MaterialGroup));
                    cmd.Parameters.AddWithValue("@UOM", (string.IsNullOrEmpty(Entity.UOM) ? (object)DBNull.Value : Entity.UOM));
                    cmd.Parameters.AddWithValue("@PlantCode", (string.IsNullOrEmpty(Entity.PlantCode) ? (object)DBNull.Value : Entity.PlantCode));
                    cmd.Parameters.AddWithValue("@Valuation", (string.IsNullOrEmpty(Entity.Valuation) ? (object)DBNull.Value : Entity.Valuation));
                    cmd.Parameters.AddWithValue("@MaterialCategory", (string.IsNullOrEmpty(Entity.MaterialCategory) ? (object)DBNull.Value : Entity.MaterialCategory));
                    cmd.Parameters.AddWithValue("@IsAdmin", IsAdmin);
                    cmd.Parameters.AddWithValue("@Plant", UserPlant);

                    if (Entity.StatusWorkflow != null)
                    {
                        if (Entity.StatusWorkflow != "processed" && Entity.StatusWorkflow != "submitted" && Entity.StatusWorkflow != "")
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

                var GetData = MMContext.MMRequestHeader.Select(es => new MMRequestHeaderDTO
                {
                    RequestDate = es.RequestDate,
                    RequestorEmail = es.RequestorEmail,
                    RequestNumber = es.RequestNumber,
                    RequestorName = es.RequestorName,
                    StatusWorkflow = es.StatusWorkflow,
                    Approver = es.Approver,
                    PICSourcing = es.PICSourcing,
                    MMNumber = es.MMNumber,
                    JenisMM = es.JenisMM,
                    IsDeleted = es.IsDeleted,
                    ModifyDated = es.ModifyDated,
                }).Where(es => FReqList.Contains(es.RequestNumber)).ToList();

                var ListView = new List<MMReportView>();
                var listViewDetail = new MMRequestDetail();
                foreach (var x in GetData)
                {
                    var DataReturn = new MMReportView();
                    DataReturn.RequestDate = x.RequestDate.ToString("dd MMMM yyyy hh:mm:ss");
                    DataReturn.RequestNumber = x.RequestNumber;
                    DataReturn.RequestorName = x.RequestorName;
                    DataReturn.Approver = x.Approver;
                    DataReturn.WorkflowStatus = x.StatusWorkflow;
                    DataReturn.PICSourcing = x.PICSourcing;
                    DataReturn.ApprovalStatus = GetStatusWorkflow(x.StatusWorkflow);
                    DataReturn.SAPMMNumber = x.MMNumber;
                    DataReturn.IsDeleted = x.IsDeleted;
                    
                    var GetDataDetail = MMContext.MMRequestDetail.Where(es => es.RequestNumber == x.RequestNumber).FirstOrDefault();

                    if (GetDataDetail != null)
                    {
                        listViewDetail = GetDataDetail;
                    }
                    else
                    {
                        listViewDetail = null;
                    }
                    DataReturn.MMReportDetailView = listViewDetail;

                    ListView.Add(DataReturn);
                }
                var Return = new ESMGeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListMMReportView = ListView

                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new ESMGeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException

                };
                return Return;
            }
        }

    }
}
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    