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
using App.Data.Domain.MM;
using App.Data.DTO.MM;
using EmployeeAdditionalInfo = App.Data.Domain.ESM.EmployeeAdditionalInfo;

namespace App.Data
{
    public partial class MMContext
    {
        public virtual DbSet<T179> T179{ get; set; }
        public virtual DbSet<TPTMT> TPTMT { get; set; }

        public virtual DbSet<MMWorkflowConfig> MMWorkflowConfig{ get; set; }
        public virtual DbSet<MaterialType> MaterialType{ get; set; }
        public virtual DbSet<SAPModifyLog> SAPModifyLog{ get; set; }
        public virtual DbSet<SLASAPLog> SLASAPLog{ get; set; }

        public virtual DbSet<T137> IndustrySector { get; set; }
        public virtual DbSet<Domain.MM.VCGL> VCGL{ get; set; }

        public virtual DbSet<MAKT> MAKT{ get; set; }
        public virtual DbSet<SAPExtendLog> SAPExtendLogxs { get; set; }
        public virtual DbSet<MMMaterialNumber> MMMaterialNumber{ get; set; }
        public virtual DbSet<MaterialCategory> MaterialCategory{ get; set; }
        public virtual DbSet<MMDeletionNonRequest> MMDeletionNonRequest  { get; set; }

        public virtual DbSet<MMWorkflowLog> MMWorkflowLog{ get; set; }
        public virtual DbSet<EmployeeMaster> EmployeeMaster { get; set; }

        public virtual DbSet<MMWorkflowStatus> MMWorkflowStatus{ get; set; }
        public virtual DbSet<SKA1> SKA1{ get; set; }
        public virtual DbSet<MMEmailLog> MMEmailLog{ get; set; }

        public virtual DbSet<SKAT> SKAT{ get; set; }
        public virtual DbSet<T025T> T025T{ get; set; }
        public virtual DbSet<MMRequestMARC> MMRequestMARC { get; set; }
        public virtual DbSet<MARC> MARC{ get; set; }

        public virtual DbSet<SLALogDated> SLALogDated { get; set; }

        public virtual DbSet<MMRequestHeader> MMRequestHeader { get; set; }
        public virtual DbSet<AccAssmtGrpMat> AccAssmtGrpMat { get; set; }
        public virtual DbSet<ESKN> ESKN{ get; set; }
        public virtual DbSet<MMSAPLog> MMSAPLog { get; set; }
        public virtual DbSet<MMLogModify> MMLogModify { get; set; }

        public virtual DbSet<MMRequestDetail> MMRequestDetail{ get; set; }
        public virtual DbSet<MMItemCategoryGroup> MMItemCategoryGroup { get; set; }
        public virtual DbSet<MMPlant> MMPlant{ get; set; }

        public virtual DbSet<T001W> T001W { get; set; }
        public virtual DbSet<T024> T024 { get; set; }
        public virtual DbSet<T006> T006 { get; set; }
        public virtual DbSet<T023> T023{ get; set; }

        public virtual DbSet<LFA1> LFA1 { get; set; }
        public virtual DbSet<CEPC> CEPC { get; set; }
        public virtual DbSet<MARA> MARA{ get; set; }
        public virtual DbSet<EmployeeAdditionalInfo> EmployeeAdditionalInfo { get; set; }
    }
}
