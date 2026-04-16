using System.Data.Entity;

namespace App.Data
{
    using App.Data.Domain;
    public partial class SVTContext : DbContext
    {
        public SVTContext() : base("name=strategicVendorToolsConnection")
        {
            this.Configuration.LazyLoadingEnabled = true;
        }
    }
}
