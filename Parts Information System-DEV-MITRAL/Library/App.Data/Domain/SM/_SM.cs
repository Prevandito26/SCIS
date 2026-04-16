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

namespace App.Data
{
    public partial class SMContext
    {
        public virtual DbSet<MaterialType> MaterialType{ get; set; }
        public virtual DbSet<MaterialCategory> MaterialCategory{ get; set; }

        public virtual DbSet<MMWorkflowLog> MMWorkflowLog{ get; set; }

        public virtual DbSet<MMWorkflowStatus> MMWorkflowStatus{ get; set; }
        public virtual DbSet<MMRequestHeader> MMRequestHeader { get; set; }
        public virtual DbSet<MMRequestDetail> MMRequestDetail{ get; set; }
        public virtual DbSet<MMItemCategoryGroup> MMItemCategoryGroup { get; set; }
        public virtual DbSet<MMPlant> MMPlant{ get; set; }

        public virtual DbSet<T001W> T001W { get; set; }
        public virtual DbSet<T024> T024 { get; set; }
        public virtual DbSet<T006> T006 { get; set; }
        public virtual DbSet<LFA1> LFA1 { get; set; }
        public virtual DbSet<CEPC> CEPC { get; set; }
        public virtual DbSet<MARA> MARA{ get; set; }



    }
}
