namespace App.Data.Domain
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    [Table("dbo.AccessoriesUnit")]

    public class AccessoriesUnit
    {
        public Int64 ID { get; set; }
        public Int64 HeaderId { get; set; }
        [StringLength(50)]
        public string SerialNumber { get; set; }
        [StringLength(255)]
        public string AccesoriesName { get; set; }
        public bool IsActive { get; set; }

    }
}