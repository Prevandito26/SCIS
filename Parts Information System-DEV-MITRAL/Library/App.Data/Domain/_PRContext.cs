using System.Data.Entity;

namespace App.Data
{
    using App.Data.Domain;

    public partial class PRContext: DbContext
    {
        public PRContext()
            : base("name=PRConnection")
        {
            this.Configuration.LazyLoadingEnabled = true;
        }
        //protected override void OnModelCreating(DbModelBuilder modelBuilder)
        //{
        //}
    }
}
