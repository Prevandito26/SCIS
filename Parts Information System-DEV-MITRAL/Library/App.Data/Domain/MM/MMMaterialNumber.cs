using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace App.Data.Domain.MM
{
    [Table("dbo.MMMaterialNumber")]

    public class MMMaterialNumber
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string MATNR{ get; set; }

        public string MAKTX { get; set; }
        public string MATKL { get; set; }
        public string DESCRIPTIONS { get; set; }
        public string MSEHI { get; set; }
        public string BKLAS { get; set; }
        public string BWKEY { get; set; }
        public string BKBEZ { get; set; }
        public string LVORM { get; set; }
        public string MEINS { get; set; }
        public string EKGRP { get; set; }
       
    }
}
