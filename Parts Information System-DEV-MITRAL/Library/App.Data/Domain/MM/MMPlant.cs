using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.MM
{
    [Table("dbo.MMPlant")]
    public class MMPlant
    {
        [Key]
        [Required]
        public string PlantCode { get; set; }
        public string Name1 { get; set; }
        public string Name2 { get; set; }
        public string HouseNumberandStreet { get; set; }
        public string PostCode { get; set; }
        public string City { get; set; }
        public string CTR { get; set; }
        public string CTRName { get; set; }
        public string RG { get; set; }
        public string Descriptions { get; set; }
        public string Addresss { get; set; }


    }
}
