using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class MaterialCategoryDTO
    {
        public long MaterialCategoryID { get; set; }
        public string Descriptions { get; set; }
    }
}
