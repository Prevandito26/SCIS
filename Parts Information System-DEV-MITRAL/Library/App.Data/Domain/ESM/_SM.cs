using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using App.Data.Domain.MM;
using App.Data.DTO.MM;
using App.Data.Domain;
using App.Data.Domain.ESM;

namespace App.Data
{
    public partial class SMContext
    {
        public virtual DbSet<SMRequestHeader> SMRequestHeader { get; set; }
        public virtual DbSet<SMRequestDetail> SMRequestDetail { get; set; }
        public virtual DbSet<SMWorkflowLog> SMWorkflowLogs { get; set; }
        public virtual DbSet<SMWorkflowConfig> SMWorkflowConfig { get; set; }
        public virtual DbSet<MaterialType> MaterialType { get; set; }
        public virtual DbSet<T137> IndustrySector { get; set; }
        public virtual DbSet<MAKT> MAKT { get; set; }

        public virtual DbSet<MaterialCategory> MaterialCategory { get; set; }

        public virtual DbSet<MMWorkflowLog> MMWorkflowLog { get; set; }
        public virtual DbSet<EmployeeMaster> EmployeeMaster { get; set; }

        public virtual DbSet<MMWorkflowStatus> MMWorkflowStatus { get; set; }
        public virtual DbSet<SKA1> SKA1 { get; set; }
        public virtual DbSet<SMEmailLog> SMEmailLog { get; set; }

        public virtual DbSet<SKAT> SKAT { get; set; }
        public virtual DbSet<T025T> T025T { get; set; }
        public virtual DbSet<Domain.ESM.VCGL> VCGL { get; set; }
        public virtual DbSet<MMRequestHeader> MMRequestHeader { get; set; }
        public virtual DbSet<AccAssmtGrpMat> AccAssmtGrpMat { get; set; }
        public virtual DbSet<ESKN> ESKN { get; set; }

        public virtual DbSet<MMRequestDetail> MMRequestDetail { get; set; }
        public virtual DbSet<MMItemCategoryGroup> MMItemCategoryGroup { get; set; }
        public virtual DbSet<MMPlant> MMPlant { get; set; }

        public virtual DbSet<T001W> T001W { get; set; }
        public virtual DbSet<T024> T024 { get; set; }
        public virtual DbSet<T006> T006 { get; set; }
        public virtual DbSet<T023> T023 { get; set; }
        public virtual DbSet<T362> T362 { get; set; }

        public virtual DbSet<LFA1> LFA1 { get; set; }
        public virtual DbSet<CEPC> CEPC { get; set; }
        public virtual DbSet<MARA> MARA { get; set; }
        public virtual DbSet<SMSAPLog> SMSAPLog { get; set; }
        public virtual DbSet<SMSLALogDated> SMSLALogDated { get; set; }
        public virtual DbSet<SMLogModify> SMLogModify { get; set; }
        public virtual DbSet<SMDeletionNonRequest> SMDeletionNonRequest { get; set; }
        public virtual DbSet<ASMDT> ASMDT { get; set; }
        public virtual DbSet<ASMD> ASMD { get; set; }
        public virtual DbSet<SMSAPModifyLog> SMSAPModifyLog { get; set; }
        public virtual DbSet<ServiceNumber> ServiceNumber { get; set; }
        public virtual DbSet<SMSLASAPLog> SMSLASAPLog { get; set; }
        public virtual DbSet<SMServiceNumber> SMServiceNumber { get; set; }
        public virtual DbSet<EmployeeAdditionalInfo> EmployeeAdditionalInfo { get; set; }
    }
}
