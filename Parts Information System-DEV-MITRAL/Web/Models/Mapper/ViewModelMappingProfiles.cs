using App.Data.Domain.IW;
using App.Data.DTO.IW;
using App.Web.Models.InvoiceWarehouse;
using AutoMapper;

namespace App.Web.Models.Mapper
{
    public class ViewModelMappingProfiles : Profile
    {
        public ViewModelMappingProfiles()
        {
            CreateMap<DocumentDTO, DocumentViewModel>().PreserveReferences().ReverseMap()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<DocumentStatusHistoryDTO, DocumentStatusHistoryViewModel>().PreserveReferences().ReverseMap()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<FilesDTO, FilesViewModel>().PreserveReferences().ReverseMap()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<FilesStatusHistoryDTO, FilesStatusHistoryViewModel>().PreserveReferences().ReverseMap()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)); 
            CreateMap<PricingDetailDTO, PricingDetailViewModel>().PreserveReferences().ReverseMap().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)); 
            CreateMap<FileAssigneeDTO, FileAssigneeViewModel>().PreserveReferences().ReverseMap().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<DetailInvoiceListDTO, DetailInvoiceListViewModel>().PreserveReferences().ReverseMap();
            CreateMap<InvoiceFilesDTO, InvoiceFilesViewModel>().PreserveReferences().ReverseMap();
            CreateMap<AuthorizationLimitSettingsDTO, AuthorizationLimitSettingsViewModel>().PreserveReferences();
        }
    }
}