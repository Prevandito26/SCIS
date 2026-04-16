using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.POST
{
    [Table("dbo.STG_EKPO")]
    public partial class STGEXPO
    {
        public string EBELN { get; set; } 
        public int EBELP { get; set; } 
        public string KNTTP { get; set; } 
        public decimal? NETWR { get; set; } 
    }
}