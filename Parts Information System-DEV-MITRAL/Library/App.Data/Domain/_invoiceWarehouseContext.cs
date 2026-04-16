using App.Data.Domain.EMCS;
using App.Data.Domain.IW;
using System;
using System.Data.Entity;
using System.Linq;

namespace App.Data.Domain
{
    public partial class InvoiceWarehouseContext : DbContext
    {
        public InvoiceWarehouseContext()
            : base("name=invoiceWarehouseConnection")
        {
            this.Configuration.LazyLoadingEnabled = true;
        }

        public virtual DbSet<Document> Document { get; set; }
        public virtual DbSet<PricingDetail> PricingDetail { get; set; }
        public virtual DbSet<FilesStatusHistory> FilesStatusHistory { get; set; }
        public virtual DbSet<Files> Files { get; set; }
        public virtual DbSet<DocumentStatusHistory> DocumentStatusHistory { get; set; }
        public virtual DbSet<FileAssignee> FileAssignee { get; set; }
        public virtual DbSet<AuthorizationLimitSettings> AuthorizationLimitSettings { get; set; }
        public virtual DbSet<IONumber> IONumbers { get; set; }
        public virtual DbSet<GlAccount> GlAccounts { get; set; }
        public virtual DbSet<CostCenter> CostCenters { get; set; }
        public virtual DbSet<Batches> Batches { get; set; }
        public virtual DbSet<EmailAutomation> EmailAutomations { get; set; }
        public virtual DbSet<LogEmail> LogEmail { get; set; }
    }
}
