using System.Data.Entity;
using App.Data.Domain.EMP;

namespace App.Data
{
    public partial class EmployeeMasterContext
    {
        public virtual DbSet<EmployeeMaster> EmployeeMaster { get; set; }
    }
}