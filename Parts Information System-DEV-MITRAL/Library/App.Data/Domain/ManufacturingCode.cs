namespace App.Data.Domain
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("mp.MasterManufacture")]
    public partial class MasterManufacture
    {
        [Key]
        public int ID { get; set; }
        public string ManufacturingCode { get; set; }

    }
}
