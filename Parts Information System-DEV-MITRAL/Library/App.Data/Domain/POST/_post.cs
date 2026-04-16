

namespace App.Data
{
    using System.Data.Entity;
    using Domain.POST;
    using DTO.POST;
    public partial class POSTContext
     {

        public virtual DbSet<StParameter> StParameter { get; set; }
        public virtual DbSet<MtVendor> MtVendor { get; set; }
        public virtual DbSet<TrRequest> TrRequest { get; set; }
        public virtual DbSet<TrRequestAttachment> TrRequestAttachment { get; set; }
        public virtual DbSet<TrItem> TrItem { get; set; }
        public virtual DbSet<CKBInvoiceVerification> CKBInvoiceVerification { get; set; }
        public virtual DbSet<TrPO> TrPO { get; set; }         
        public virtual DbSet<DestinationCode> DestinationCode { get; set; }        
        public virtual DbSet<TrPoMilestone> TrPoMilestone { get; set; }        
        public virtual DbSet<CKBInvoiceApproval> CKBInvoiceApproval { get; set; }        
        public virtual DbSet<AddressCode> AddressCode { get; set; }
        public virtual DbSet<ShipmentCKB> ShipmentCKB { get; set; }
        public virtual DbSet<ShipmentLog> ShipmentLog { get; set; }
        public virtual DbSet<ShipmentCKBDetail> ShipmentCKBDetail { get; set; }        
        public virtual DbSet<TrGRMilestone> TrGRMilestone { get; set; }        
        public virtual DbSet<MtMilestone> MtMilestone { get; set; }        
        public virtual DbSet<MappingUploadItem> MappingUploadItem { get; set; }
        public virtual DbSet<TrRequestComment> TrRequestComment { get; set; }
        public virtual DbSet<TrRequestCommentRead> TrRequestCommentRead { get; set; }
        public virtual DbSet<BupotSpt23> BupotSpt23 { get; set; }
        public virtual DbSet<BupotOrganizationDetail> BupotOrganizationDetail { get; set; }
        public virtual DbSet<BupotSpt23Detail> BupotSpt23Detail { get; set; }
        public virtual DbSet<BupotSpt23Ref> BupotSpt23Ref { get; set; }
        public virtual DbSet<TrAttachment> TrAttachment { get; set; }
        public virtual DbSet<MtMappingUserBranch> MtMappingUserBranch { get; set; }
        public virtual DbSet<TrItemPartialQty> TrItemPartialQty { get; set; }
        public virtual DbSet<KOFAXUploadLog> KOFAXUploadLog { get; set; }
        public virtual DbSet<InvoiceHardCopy> InvoiceHardCopy { get; set; }
        public virtual DbSet<UnifikasiDetail> UnifikasiDetail { get; set; }
        public virtual DbSet<LogUser> LogUsers { get; set; }
    }
}
