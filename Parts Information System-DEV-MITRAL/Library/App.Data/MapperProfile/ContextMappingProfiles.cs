using App.Data.Domain.IW;
using App.Data.Domain.IW.Request;
using App.Data.DTO.IW;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using static App.Data.DTO.IW.EnumCustomHelper;

namespace App.Data.MapperProfile
{
    public class ContextMappingProfiles : Profile
    {
        public ContextMappingProfiles()
        {
            // main class
            CreateMap<DocumentDTO, Document>().PreserveReferences().ReverseMap()
                .ForMember(dest => dest.Files, act => act.MapFrom(src => src.Files.Where(x => x.IsActive == true)))
                .ForMember(dest => dest.StatusDescription, act => act.MapFrom(src => (GetStatusDocumentDescription(src.Status) ?? "")))
                .ForMember(dest => dest.StatusDescriptionReport, act => act.MapFrom(src => GetStatusDocumentDescriptionForReport(src)));
            CreateMap<DocumentStatusHistoryDTO, DocumentStatusHistory>().PreserveReferences().ReverseMap()
                .ForMember(dest => dest.StatusDescription, act => act.MapFrom(src => (GetStatusDocumentDescription(src.Status) ?? "")));
            CreateMap<FilesDTO, Files>().PreserveReferences().ReverseMap()
                .ForMember(src => src.TypeDescription, opt => opt.MapFrom(dst => FileTypeGenerator(dst.Type.Value)))
                .ForMember(src => src.FilesStatusDescription, opt => opt.MapFrom(dst => EnumCustomHelper.GetEnumDescription((EnumCustomHelper.FileStatus)dst.FilesStatus)));
            CreateMap<FilesStatusHistoryDTO, FilesStatusHistory>().PreserveReferences().ReverseMap()
                .ForMember(dest => dest.StatusDescription, act => act.MapFrom(src => (GetStatusFileDescription(src.Status) ?? ""))); ;
            CreateMap<PricingDetailDTO, PricingDetail>().PreserveReferences().ReverseMap();
            CreateMap<FileAssigneeDTO, FileAssignee>().PreserveReferences().ReverseMap();

            CreateMap<PricingDetailsRequest, PricingDetail>().PreserveReferences().ReverseMap();
            CreateMap<Files, FilesRequest>().PreserveReferences().ReverseMap();
            CreateMap<Document, InsertRequest>().PreserveReferences().ReverseMap()
                .ForMember(dest => dest.InvoiceNumber, act => act.MapFrom(src => src.InvoiceNumber))
                .ForMember(dest => dest.FakturPajakNumber, act => act.MapFrom(src => src.FakturPajakNumber))
                .ForMember(dest => dest.ContractNumber, act => act.MapFrom(src => src.ContractNumber))
                .ForMember(dest => dest.InvoiceDate, act => act.MapFrom(src => ParseDate(src.InvoiceDate)));
            CreateMap<Domain.UserAccess, IWUserAccessDto>().PreserveReferences().ReverseMap();

            CreateMap<Batches, BatchesDTO>().PreserveReferences().ReverseMap();
            CreateMap<Document, DetailInvoiceListDTO>().PreserveReferences()
                .ForMember(dest => dest.DocumentID, act => act.MapFrom(src => src.DocumentID))
                .ForMember(dest => dest.InvoiceFiles, act => act.MapFrom(src => src.Files.Where(x => x.Type == Convert.ToInt32(FilesType.Invoice))))
                .ForMember(dest => dest.InvoiceBastFiles, act => act.MapFrom(src => src.Files.Where(x => x.Type == Convert.ToInt32(FilesType.BAST))))
                .ForMember(dest => dest.InvoiceNumber, act => act.MapFrom(src => src.InvoiceNumber))
                .ForMember(dest => dest.ContractNumber, act => act.MapFrom(src => src.ContractNumber))
                .ForMember(dest => dest.InvoiceDate, act => act.MapFrom(src => src.InvoiceDate))
                .ForMember(dest => dest.LastUpdate, act => act.MapFrom(src => src.UpdatedDate))
                .ForMember(dest => dest.Status, act => act.MapFrom(src => src.Status))
                .ForMember(dest => dest.CompanyName, act => act.MapFrom(src => src.CompanyName))
                .ForMember(dest => dest.StatusDescription, act => act.MapFrom(src => FinanceDocStatusGenerator(src.Files.Select(x => x.FilesStatus).ToList())))

                .ReverseMap();

            CreateMap<Files, InvoiceFilesDTO>().PreserveReferences()
                .ForMember(dest => dest.FilesId, act => act.MapFrom(src => src.FilesId))
                .ForMember(dest => dest.FilesName, act => act.MapFrom(src => src.FilesName))
                .ReverseMap();
            CreateMap<AuthorizationLimitSettings, AuthorizationLimitSettingsDTO>().PreserveReferences();
            CreateMap<EmailAutomation, EmailAutomationDTO>().PreserveReferences().ReverseMap();

        }


        private string FinanceDocStatusGenerator(List<int> status)
        {
            if (status.Contains(10))
            {
                return "Payment On Progress";
            }
            else if(status.Contains(11))
            {
                return "Payment Complete";
            }
            return string.Empty;
        }

        private string FileTypeGenerator(int filetype)
        {
            switch (filetype)
            {
                case 1:
                    return FilesType.Invoice.ToString();

                case 2:
                    return FilesType.BAST.ToString();

                default: return FilesType.Others.ToString();
            }
        }

        private DateTime? ParseDate(string dateString)
        {
            DateTime date;
            if (DateTime.TryParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date;
            }
            else
            {
                return null;
            }
        }

        private string GetStatusDocumentDescription(int? docstatus)
        {
            if (!docstatus.HasValue) return null;
            switch (docstatus)
            {
                case 0:
                    return "Draft";

                case -1:
                    return "Rejected";

                case 1:
                    return "In Progress";

                case 2:
                    return "Action Needed";

                case 3:
                    return "Completed";

                default: return null;
            }
        }

        private string GetStatusFileDescription(int? docstatus)
        {
            if (!docstatus.HasValue) return null;
            switch (docstatus)
            {
                case -1: return "Rejected";
                case 0: return "Draft";
                case 1: return "Submitted";
                case 2: return "Resubmitted";
                case 3: return "Need Verification";
                case 4: return "Need Approval";
                case 5: return "Need Approval";
                case 6: return "Need Approval";
                case 7: return "Need Approval";
                case 8: return "Action Needed - Revision Required";
                case 9: return "Action Needed - Waiting For Hard Copy";
                case 10: return "Submitted To Finance";
                case 11: return "Payment Complete";
                default: return null;
            }
        }

        private string GetStatusDocumentDescriptionForReport(Document s)
        {
            var statusFilesNeedApproval = new List<int>
            {
                (int) FileStatus.NeedApprovalYardLeader,
                (int) FileStatus.NeedApprovalWarehouseManager,
                (int) FileStatus.NeedApprovalDivHead,
                (int) FileStatus.NeedApprovalChief
            };

            if (s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => y.FilesStatus == (int)FileStatus.NeedVerificationWarehousePic))
                return GetEnumDescription(StatusDescriptionReport.NeedVerification);
            else if(s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => statusFilesNeedApproval.Contains(y.FilesStatus)))
                return GetEnumDescription(StatusDescriptionReport.NeedApproval);
            else if (s.Status == (int)DocStatus.ActionNeeded && s.Files.Any(y => y.FilesStatus == (int)FileStatus.ActionNeededRevisionRequired))
                return GetEnumDescription(StatusDescriptionReport.ActionNeededRevison);
            else if (s.Status == (int)DocStatus.ActionNeeded && s.Files.Any(y => y.FilesStatus == (int)FileStatus.ActionNeededWaitingHardCopy))
                return GetEnumDescription(StatusDescriptionReport.ActionNeededHardCopy);
            else if (s.Status == (int)DocStatus.Inprogress && s.Files.Any(y => y.FilesStatus == (int)FileStatus.SubmittedToFinance))
                return GetEnumDescription(StatusDescriptionReport.SubmittedToFinance);
            else if (s.Status == (int)DocStatus.Completed)
                return GetEnumDescription(StatusDescriptionReport.Completed);
            else if (s.Status == (int)DocStatus.Rejected)
                return GetEnumDescription(StatusDescriptionReport.Rejected);
            else
                return "Status not found";
        }
    }
}