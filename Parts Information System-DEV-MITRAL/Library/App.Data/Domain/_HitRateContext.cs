using System.Data.Entity;

namespace App.Data
{
    using App.Data.Domain;

    public partial class HitRateContext: DbContext
    {
        public HitRateContext()
            : base("name=PRConnection")
        {
            this.Configuration.LazyLoadingEnabled = true;
        }
        //protected override void OnModelCreating(DbModelBuilder modelBuilder)
        //{
        //}
    }
}
