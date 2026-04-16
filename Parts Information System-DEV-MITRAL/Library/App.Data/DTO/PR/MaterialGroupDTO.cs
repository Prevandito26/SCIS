using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.PR
{
    public class MaterialGroupDTO
    {
        public long Id { get; set; }
        public string MATKL { get; set; }
        public string DESCRIPTION { get; set; }
    }
}
