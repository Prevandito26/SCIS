using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.PR
{
    public class PurchaseRequestTypeDTO
    {
        public int Id { get; set; }
        public string Prefix { get; set; }
        public string Descriptions { get; set; }
    }
}
