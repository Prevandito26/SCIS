namespace App.Data
{
    using System.Data.Entity;
    using App.Data.Domain;
    using App.Data.Domain.EMCS;

    public partial class SVTContext
    {
        public virtual DbSet<Branch> Branch { get; set; }
        public virtual DbSet<Site> Site { get; set; }
        public virtual DbSet<User> User { get; set; }
        public virtual DbSet<UserBranchs> UserBranchs { get; set; }
        public virtual DbSet<Assessments> Assessments { get; set; }
        public virtual DbSet<Vendors> Vendors{ get; set; }
        public virtual DbSet<AssessmentVendors> AssessmentVendors { get; set; }
        public virtual DbSet<Outbox> Outbox { get; set; }
        public virtual DbSet<EmailTemplate> EmailTemplate { get; set; }
        public virtual DbSet<VendorVisit> VendorVisit { get; set; }
        public virtual DbSet<TransactionDetail> TransactionDetail { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserBranchs>().HasKey(m => new { m.UserId, m.BusinessArea });
        }
    }
}
