using System;

namespace App.Data.Domain
{
    public class DeliveryRequisitionUnitRef
    {
        public long ID { get; set; }
        public long HeaderID { get; set; }
        public string RefNo { get; set; }
        public long RefItemId { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Batch { get; set; }

        public string VeselName { get; set; }
        public string PICName { get; set; }
        public string PICHp { get; set; }
        public string VeselNoPolice { get; set; }
        public string DriverName { get; set; }
        public string DriverHp { get; set; }
        public string DANo { get; set; }
        public DateTime? PickUpPlan { get; set; }
        public DateTime? EstTimeDeparture { get; set; }
        public DateTime? EstTimeArrival { get; set; }
        public DateTime? ActTimeDeparture { get; set; }
        public DateTime? ActTimeArrival { get; set; }
        public string Attachment1 { get; set; }
        public string Attachment2 { get; set; }
        public string Action { get; set; }
        public string ActionDescription { get; set; }
        public string Status { get; set; }
        public string StatusDescription { get; set; }
        public string Position { get; set; }
        public string Notes { get; set; }
        public string LogDescription { get; set; }

        public int Checked { get; set; }

        public string CustID { get; set; }
        public string CustName { get; set; }
        public string CustAddress { get; set; }
        public string Kecamatan { get; set; }
        public string Kabupaten { get; set; }
        public string Province { get; set; }

        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int Selectable { get; set; }
        public decimal FreightCost { get; set; }
        public string UnitType { get; set; }
        public long VendorId { get; set; }
        public string ModaTransport { get; set; }
        public string TruckType { get; set; }
        public string Ddp { get; set; }
        public string ShipmentRoute { get; set; }
        public string VesselText { get; set; }
        public string VendorName { get; set; }
        public string SIONumber { get; set; }
        public DateTime? SIODate { get; set; }
        public string OperatorName { get; set; }
        public string PicEmail { get; set; }
        public decimal? ActualCost { get; set; }
        public decimal? StandardCost { get; set; }
        public decimal? VarianceCost { get; set; }
        public decimal? PercentageVariance { get; set; }
        public decimal? BaseActualCost { get; set; }

        public DeliveryRequisitionUnit CastTo()
        {
            return new DeliveryRequisitionUnit
            {
                HeaderID = HeaderID,
                RefNo = RefNo,
                RefItemId = RefItemId,
                Model = Model,
                SerialNumber = SerialNumber,
                Batch = Batch,
                VeselName = VeselName,
                PICName = PICName,
                PICHp = PICHp,
                VeselNoPolice = VeselNoPolice,
                DriverName = DriverName,
                DriverHp = DriverHp,
                DANo = DANo,
                PickUpPlan = PickUpPlan,
                EstTimeDeparture = EstTimeDeparture,
                EstTimeArrival = EstTimeArrival,
                ActTimeDeparture = ActTimeDeparture,
                ActTimeArrival = ActTimeArrival,
                Attachment1 = Attachment1,
                Attachment2 = Attachment2,
                Action = Action,
                Status = Status,
                Position = Position,
                Notes = Notes,

                CustID = CustID,
                CustName = CustName,
                CustAddress = CustAddress,
                Kecamatan = Kecamatan,
                Kabupaten = Kabupaten,
                Province = Province,

                Checked = Checked == 1,
                CreateBy = CreateBy,
                CreateDate = CreateDate,
                UpdateBy = UpdateBy,
                UpdateDate = UpdateDate,
                VendorId = VendorId,

                ModaTransport = ModaTransport,
                TruckType = TruckType,

                Ddp = Ddp,
                ShipmentRoute = ShipmentRoute,
                VesselText = VesselText,
                VendorName = VendorName,
                SIONumber = SIONumber,
                SIODate = SIODate,
                OperatorName = OperatorName,
                PicEmail = PicEmail,

                ActualCost = ActualCost,
                StandardCost = StandardCost,
                VarianceCost = VarianceCost,
                PercentageVariance = PercentageVariance,
                BaseActualCost = BaseActualCost
            };
        }
    }
}