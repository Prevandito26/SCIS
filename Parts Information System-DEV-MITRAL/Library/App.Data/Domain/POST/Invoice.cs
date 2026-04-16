using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.POST
{
    public class ItemInvoice
    {
        public string InvNo { get; set; }
        public string InvDate { get; set; }      
        public string InvClearingNo { get; set; }
        public string InvClearingDate { get; set; }
        public string InvAmount { get; set; }
        public string InvRemark { get; set; }

    }
    public class PopUp
    {
        public string VendorId { get; set; }
        public Boolean IsAgreeInvoice { get; set; }
        public Boolean IsAgreeHomePage { get; set; }
    }
    public class Itemmapping
    {
        public long AttachmentId { get; set; }
        public long itemId { get; set; }
    }
}
