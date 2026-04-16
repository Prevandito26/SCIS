using System.Data.Entity;

namespace App.Data
{
    using App.Data.Domain;

    public partial class GRContext: DbContext
    {
        public GRContext()
            : base("name=PRConnection")
        {
            this.Configuration.LazyLoadingEnabled = true;
        }
        //protected override void OnModelCreating(DbModelBuilder modelBuilder)
        //{
        //}
    }
}
