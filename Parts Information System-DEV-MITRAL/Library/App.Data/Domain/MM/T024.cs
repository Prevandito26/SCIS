using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.T024")]

    public class T024
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string EKGRP { get; set; }
        public string EKNAM { get; set; }
    }
}
