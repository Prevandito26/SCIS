using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.EMCS
{
    public class v_EMCSSAPHeader
    {
        public long Id { get; set; }
        public long IdCl { get; set; }
        public DateTime? NpeDate { get; set; }
        public string AjuNumber { get; set; }
        public DateTime? AjuDate { get; set; }
        public string PebNumber { get; set; }
        public string NpeNumber { get; set; }
        public string Nopen { get; set; }
        public DateTime? NopenDate { get; set; }
        public string PEBApproverName { get; set; }
        public DateTime? PEBApprovalDate { get; set; }
        public string MasterBlAwbNumber { get; set; }
        public DateTime? MasterBlAwbDate { get; set; }
        public string HouseBlAwbNumber { get; set; }
        public DateTime? HouseBlAwbDate { get; set; }
        public string LinerAirName { get; set; }
        public string LinerAirFlight { get; set; }
        public string LinerAirFlightNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal PebFob { get; set; }
        public decimal FreightPayment { get; set; }
        public decimal InsuranceAmount { get; set; }
        public decimal Total { get; set; }
        public decimal ExportInvoice { get; set; }
        public decimal ExportPeb { get; set; }
        public string Status { get; set; }
    }
}
