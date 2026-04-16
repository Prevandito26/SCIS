using System.Data.Entity;

namespace App.Data
{
    using App.Data.Domain;

    public partial class SMContext : DbContext
    {
        public SMContext()
            : base("name=MMConnection")
        {
            this.Configuration.LazyLoadingEnabled = true;
        }
        //protected override void OnModelCreating(DbModelBuilder modelBuilder)
        //{
        //}
    }
}
