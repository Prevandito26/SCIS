using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data
{
    public partial class EmployeeMasterContext : DbContext
    {
        public EmployeeMasterContext()
            : base("name=EMPConnection")
        {
        }
    }
}
