using System.Data.Entity;
using App.Data.Domain;

namespace App.Data
{
    public partial class DTSContext : DbContext
    {
        public DTSContext()
            : base("name=dtsConnection")
        {
            Configuration.LazyLoadingEnabled = true;
        }

        public virtual DbSet<DeliveryRequisitionAttachment> DeliveryRequisitionAttachments { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DeliveryRequisitionAttachment>().Property(e => e.DR_Id);
            modelBuilder.Entity<DeliveryRequisitionAttachment>().Property(e => e.FileName).HasMaxLength(255)
                .IsUnicode(false);
            modelBuilder.Entity<DeliveryRequisitionAttachment>().Property(e => e.DocumentName).HasMaxLength(255)
                .IsUnicode(false);
            modelBuilder.Entity<DeliveryRequisitionAttachment>().Property(e => e.DocumentType).HasMaxLength(255)
                .IsUnicode(false);
            modelBuilder.Entity<DeliveryRequisitionAttachment>().Property(e => e.DocumentURL).HasMaxLength(255)
                .IsUnicode(false);
            modelBuilder.Entity<DeliveryRequisitionAttachment>().Property(e => e.CreatedBy).HasMaxLength(50)
                .IsUnicode(false);
            modelBuilder.Entity<DeliveryRequisitionAttachment>().Property(e => e.CreatedAt).HasColumnType("datetime");
        }
    }
}