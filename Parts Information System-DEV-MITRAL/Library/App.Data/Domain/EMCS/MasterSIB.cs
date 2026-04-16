namespace App.Data.Domain.EMCS
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("dbo.MasterSIB")]
    public class MasterSib
    {
        [Key,Column("ReqNumber",Order = 0)]
        public string ReqNumber { get; set; }
        [Key, Column("DlrWO", Order = 1)]
        public string DlrWO { get; set; }
        [Key, Column("DlrClm", Order = 2)]
        public string DlrClm { get; set; }
        [Key, Column("SvcClm", Order = 3)]
        public string SvcClm { get; set; }
        [Key, Column("PartNo", Order = 4)]
        public string PartNo { get; set; }
        public string SerialNumber { get; set; }
        public string Description { get; set; }
        public string DlrCode { get; set; }
        public decimal UnitPrice { get; set; }

        public string Currency { get; set; }
        public string Qty { get; set; }
        public string CreateBy { get; set; }
        public System.DateTime CreateDate { get; set; }
        public string UpdateBy { get; set; }
        public Nullable<System.DateTime> UpdateDate { get; set; }

    }
}