using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.PR
{
    public class PurchasingGroupDTO
    {
        public long Id { get; set; }
        public string EKGRP { get; set; }
        public string EKNAM { get; set; }
    }
}
