namespace App.Data
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using App.Data.Domain;
    using System.Data.Entity.Core.Objects;
    using System.Data.Entity.Infrastructure;
    using App.Data.Domain.DTS;

    public partial class DTSContext
    {
        //DTS
        public virtual DbSet<ShipmentInbound> ShipmentInbound { get; set; }
        public virtual DbSet<ShipmentInboundDetail> ShipmentInboundDetail { get; set; }
        public virtual DbSet<ShipmentOutbound> ShipmentOutbound { get; set; }
        public virtual DbSet<DeliveryRequisition> DeliveryRequisition { get; set; }
        public virtual DbSet<CVALog> CVALog { get; set; }
        public virtual DbSet<CostRequest> CostRequest { get; set; }
        public virtual DbSet<FieldCode> FieldCode { get; set; }
        public virtual DbSet<ReviseLog> ReviseLog { get; set; }
        public virtual DbSet<DeliveryRequisitionUnit> DeliveryRequisitionUnit { get; set; }
        public virtual DbSet<DeliveryInstruction> DeliveryInstruction { get; set; }
        public virtual DbSet<DeliveryInstructionUnit> DeliveryInstructionUnit { get; set; }
        public virtual DbSet<FreightCalculator> FreightCalculators { get; set; }
        public virtual DbSet<DeliveryRequisitionStatus> DeliveryRequisitionStatus { get; set; }
        public virtual DbSet<MasterVendor> MasterVendors { get; set; }
        public virtual DbSet<CategoryCode> CategoryCode { get; set; }
        public virtual DbSet<DeliveryRequisition_Reroute> DeliveryRequisition_Reroute { get; set; }
        public virtual DbSet<AccessoriesUnit> AccessoriesUnit { get; set; }
    }
}
