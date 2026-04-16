using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.IW
{
    public class InvoiceFilesDTO
    {
        public int FilesId { get; set; }
        public int Type { get; set; }
        public string FilesName { get; set; }
        public int FilesStatus { get; set; }
    }
}
