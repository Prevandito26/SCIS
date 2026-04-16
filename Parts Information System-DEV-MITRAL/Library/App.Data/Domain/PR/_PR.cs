using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using App.Data.Domain;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using App.Data.Domain.PR;
using App.Data.DTO.PR;
using App.Data.Domain.ESM;

namespace App.Data
{
    public partial class PRContext
    {
        public virtual DbSet<PRPurchaseRequestType> PRPurchaseRequestType{ get; set; }
        public virtual DbSet<PRAccountAssignment> PRAccountAssignment{ get; set; }
        public virtual DbSet<PRPlantID> PRPlantID{ get; set; }
        public virtual DbSet<PRPurchasingGroup> PRPurchasingGroup{ get; set; }
        public virtual DbSet<PRPurchasingOrganization> PRPurchasingOrganization{ get; set; }
        public virtual DbSet<PRMaterialGroup> PRMaterialGroup{ get; set; }
        public virtual DbSet<PROrderIO> PROrderIO{ get; set; }
        public virtual DbSet<PRValuationClass> PRValuationClass{ get; set; }
        public virtual DbSet<PRItemCategory> PRItemCategory{ get; set; }
        public virtual DbSet<PRGLAccount> PRGLAccount{ get; set; }
        public virtual DbSet<PRUOM> PRUOM{ get; set; }
        public virtual DbSet<PRCostCenter> PRCostCenter{ get; set; }
        public virtual DbSet<PRRTN> PRRTN{ get; set; }
        public virtual DbSet<PRWBS> PRWBS{ get; set; }
        public virtual DbSet<PRServiceNumber> PRServiceNumber{ get; set; }
        public virtual DbSet<PRMaterialNumber> PRMaterialNumber{ get; set; }
        public virtual DbSet<PRHeaderDB> PRHeaders { get; set; }
        public virtual DbSet<PRApprovalLog> PRApprovalLogs { get; set; }
        public virtual DbSet<PRItemDB> PRItems { get; set; }
        public virtual DbSet<PRSourceOfSupply> PRSourceOfSupply { get; set; }
        public virtual DbSet<PREmployeeMaster> PREmployeeMaster { get; set; }
        public virtual DbSet<PRAddressPoint> PRAddressPoints { get; set; }
        public virtual DbSet<PRVCGL> PRVCGL { get; set; }
        public virtual DbSet<MARC> MARC { get; set; }
        public virtual DbSet<PRASMD> PRASMD { get; set; }
        public virtual DbSet<ReportPr> ReportPr { get; set; }
        public virtual DbSet<ReportPrHeader> ReportPrHeader { get; set; }
        public virtual DbSet<PRItemDistDB> PRItemsDist { get; set; }
        public virtual DbSet<PIRDB> PIR { get; set; }
        public virtual DbSet<EmployeeAdditionalInfo> EmployeeAdditionalInfo { get; set; }
    }
}
