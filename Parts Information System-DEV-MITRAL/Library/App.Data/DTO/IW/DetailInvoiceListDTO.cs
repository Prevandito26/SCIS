using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.IW
{
    public class DetailInvoiceListDTO
    {
        public int DocumentID { get; set; }
        public string DocumentNumber { get; set; }
        public List<InvoiceFilesDTO> InvoiceFiles { get; set; }
        public List<InvoiceFilesDTO> InvoiceBastFiles { get; set; }
        public string Status { get; set; }
        public string StatusDescription { get; set; }
        public DateTime? LastUpdate { get; set; }
        public string CompanyName { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string ContractNumber { get; set; }
    }
}
