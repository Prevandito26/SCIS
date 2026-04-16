using App.Data.DTO.IW;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Text;

namespace App.Web.Models.InvoiceWarehouse
{
    public class DashboardDocumentViewModel
    {
        public string TotalEstValue { get; set; }
        public int? TotalDraft { get; set; }
        public int? TotalInprogressVendor { get; set; }
        public int? TotalActionNeeded { get; set; }
        public int? TotalNeedVerification { get; set; }
        public int? TotalWaitingForRevision { get; set; }
        public int? TotalWaitingForApproval { get; set; }
        public int? TotalResubmitted { get; set; }
        public int? TotalCompleted { get; set; }
        public int? TotalRejected { get; set; }
        public int? TotalSubmittedToFinance { get; set; }

        public string TotalPaid { get; set; }
        public string TotalOnProgressFinance { get; set; }
        public int TotalInvoice { get; set; }
        public List<DocumentViewModel> DocumentViewModels { get; set; }
    }

}