using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.POST
{

    // start zenitlaena 2601212327
    public class BASTFileDTO
    {
        public long ID { get; set; }
        public string FileName { get; set; }
        public string Path { get; set; }
        public System.DateTime UploadedDate { get; set; }

    }
    // end zenitlaena 2601212327
}
