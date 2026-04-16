using App.Data.Domain.SPK;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace App.Data
{
    public class SpkDbContext : DbContext
    {
        public SpkDbContext() : base("name=spkConnection")
        {
            this.Configuration.LazyLoadingEnabled = true;
        }

        public virtual DbSet<MtEmailTemplate> MtEmailTemplates { get; set; }
        public virtual DbSet<MtCategory> MtCategorys { get; set; } // note: tetap 'MtCategorys' sesuai referensi lain
        public virtual DbSet<MtVendor> MtVendors { get; set; }
        public virtual DbSet<TrRequest> TrRequests { get; set; }
        public virtual DbSet<TrApprover> TrApprovers { get; set; }
        public virtual DbSet<TrRequestDetail> TrRequestDetails { get; set; }
        public virtual DbSet<MtModel> MtModels { get; set; } // NEW: untuk lookup Model

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // ===== mt_email_template =====
            modelBuilder.Entity<MtEmailTemplate>().ToTable("mt_email_template", "dbo");
            modelBuilder.Entity<MtEmailTemplate>().Property(e => e.Type).IsUnicode(false);
            modelBuilder.Entity<MtEmailTemplate>().Property(e => e.Name).IsUnicode(false);
            modelBuilder.Entity<MtEmailTemplate>().Property(e => e.Subject).IsUnicode(false);
            modelBuilder.Entity<MtEmailTemplate>().Property(e => e.Body).IsUnicode(false);

            // ===== tr_request =====
            modelBuilder.Entity<TrRequest>().ToTable("tr_request", "dbo");
            modelBuilder.Entity<TrRequest>().Property(e => e.SPK_Number).IsUnicode(false);
            modelBuilder.Entity<TrRequest>().Property(e => e.Project_Name).IsUnicode(false);
            modelBuilder.Entity<TrRequest>().Property(e => e.Customer_Name).IsUnicode(false);
            modelBuilder.Entity<TrRequest>().Property(e => e.Type_Product).IsUnicode(false);
            modelBuilder.Entity<TrRequest>().Property(e => e.Created_By).IsUnicode(false);
            modelBuilder.Entity<TrRequest>().Property(e => e.Attachment).IsUnicode(false);
            modelBuilder.Entity<TrRequest>().Property(e => e.Status).IsUnicode(false);
            modelBuilder.Entity<TrRequest>().Property(e => e.PIC).IsUnicode(false);
            modelBuilder.Entity<TrRequest>().Property(e => e.Trading).IsUnicode(false);
             modelBuilder.Entity<TrRequest>().Property(e => e.Remarks).IsUnicode(false);

            // ===== mt_category =====
            modelBuilder.Entity<MtCategory>().ToTable("mt_category", "dbo");
            modelBuilder.Entity<MtCategory>().Property(e => e.Type).IsUnicode(false);     // NEW
            modelBuilder.Entity<MtCategory>().Property(e => e.Category).IsUnicode(false);
            modelBuilder.Entity<MtCategory>().Property(e => e.Name).IsUnicode(false);
            modelBuilder.Entity<MtCategory>().Property(e => e.UOM).IsUnicode(false);      // NEW
            modelBuilder.Entity<MtCategory>().Property(e => e.Created_By).IsUnicode(false);

            // ===== mt_vendor =====
            modelBuilder.Entity<MtVendor>().ToTable("mt_vendor", "dbo");
            modelBuilder.Entity<MtVendor>().Property(e => e.Vendor_Name).IsUnicode(false);
            modelBuilder.Entity<MtVendor>().Property(e => e.Email).IsUnicode(false);
            modelBuilder.Entity<MtVendor>().Property(e => e.Level_Risk).IsUnicode(false);
            modelBuilder.Entity<MtVendor>().Property(e => e.Business_Field_Name).IsUnicode(false);
            modelBuilder.Entity<MtVendor>().Property(e => e.Loa).IsUnicode(false);
            modelBuilder.Entity<MtVendor>().Property(e => e.Created_By).IsUnicode(false);

            // ===== tr_approver =====
            modelBuilder.Entity<TrApprover>().ToTable("tr_approver", "dbo");
            modelBuilder.Entity<TrApprover>().Property(e => e.Username).IsUnicode(false);
            modelBuilder.Entity<TrApprover>().Property(e => e.Full_Name).IsUnicode(false);
            modelBuilder.Entity<TrApprover>().Property(e => e.Position).IsUnicode(false);
            modelBuilder.Entity<TrApprover>().Property(e => e.Branch).IsUnicode(false);
            modelBuilder.Entity<TrApprover>().Property(e => e.Approver_Level).IsUnicode(false);
            modelBuilder.Entity<TrApprover>().Property(e => e.Created_By).IsUnicode(false);

            // ===== tr_request_detail =====
            modelBuilder.Entity<TrRequestDetail>().ToTable("tr_request_detail", "dbo");
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Vendor).IsUnicode(false);
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Request_Type).IsUnicode(false);
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Category).IsUnicode(false);
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Type_Unit).IsUnicode(false);     // Detail Category
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Model).IsUnicode(false);         // NEW
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.UOM).IsUnicode(false);           // NEW
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Qty);                            // int? (no unicode)
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Serial_Number).IsUnicode(false);
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Email_Vendor).IsUnicode(false);
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Number_PR).IsUnicode(false);
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Attachment).IsUnicode(false);
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Notes).IsUnicode(false);
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Created_By).IsUnicode(false);
            modelBuilder.Entity<TrRequestDetail>().Property(e => e.Updated_By).IsUnicode(false);

            // ===== mt_model =====
            modelBuilder.Entity<MtModel>().ToTable("mt_model", "dbo"); // NEW
            modelBuilder.Entity<MtModel>().Property(e => e.Name).IsUnicode(false);
            modelBuilder.Entity<MtModel>().Property(e => e.Created_By).IsUnicode(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
