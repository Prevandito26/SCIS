using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.IW
{
    [Table("dbo.GlAccounts")]
    public class GlAccount
    {
        [Key]
        public string GLAccount { get; set; }
        public string GLDesc { get; set; }
        [Column("txt50")]
        public string Txt50 { get; set; }
        [Column("mcod1")]
        public string Mcod1 { get; set; }
        [Column("etl_date")]
        public DateTime ETLDate { get; set; }
    }
}