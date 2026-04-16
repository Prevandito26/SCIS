using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.MM
{
    public class MaterialTypeDTO
    {
        public long MaterialTypeID { get; set; }
        public string Descriptions { get; set; }
        public string Jenis { get; set; }

    }
}
