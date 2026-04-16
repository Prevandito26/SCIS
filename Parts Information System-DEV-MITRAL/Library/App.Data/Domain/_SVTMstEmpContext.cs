using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data
{
    using App.Data.Domain;
    using System.Data.Entity;
    using System.Reflection.Emit;

    public partial class SVTMstEmpContext : DbContext
    {
        public SVTMstEmpContext() : base("name=masterEmployeeConnection")
        {
            this.Configuration.LazyLoadingEnabled = true;
        }

    }
}