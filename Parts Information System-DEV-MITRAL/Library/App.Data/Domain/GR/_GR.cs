using App.Data.Domain;
using App.Data.Domain.ESM;
using App.Data.Domain.GR;
using App.Data.DTO.GR;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data
{
    public partial class GRContext
    {
        public virtual DbSet<GRPODB> GRPODBs { get; set; }
        public virtual DbSet<GREmployeeMaster> GREMPloyeeMasters { get; set; }
        public virtual DbSet<GRPOItemDB> GRPOItemDBs { get; set; }
        public virtual DbSet<GRTrDB> GRPOTrDBs { get; set; }
        public virtual DbSet<EmployeeAdditionalInfo> EmployeeAdditionalInfo { get; set; }
        public virtual DbSet<App.Data.Domain.MM.T001W> Plants { get; set; }
        public virtual DbSet<ViewGRVendor> GRVendor { get; set; }
        public virtual DbSet<ViewGRReportDetail> ViewGRReportDetails { get; set; }

        public virtual DbSet<GRTempViewPO> GRTempViewPO { get; set; }         //  zenitlaena
        public virtual DbSet<GRViewPOItem> GRViewPOItem { get; set; }         //  zenitlaena
        public virtual DbSet<GRPRHeader> GRPRHeader { get; set; }         //  zenitlaena
    }
}
