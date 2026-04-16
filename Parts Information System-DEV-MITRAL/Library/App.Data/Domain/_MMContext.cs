using System.Data.Entity;

namespace App.Data
{
    using App.Data.Domain;

    public partial class MMContext: DbContext
    {
        public MMContext()
            : base("name=MMConnection")
        {
            this.Configuration.LazyLoadingEnabled = true;
        }
        //protected override void OnModelCreating(DbModelBuilder modelBuilder)
        //{
        //}
    }
}
