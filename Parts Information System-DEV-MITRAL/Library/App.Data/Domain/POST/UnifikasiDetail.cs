using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace App.Data.Domain.POST
{
    [Table("dbo.UnifikasiDetail")]
    public class UnifikasiDetail
    {        
        public string id { get; set; }
        public string no { get; set; }
        public string revNo { get; set; }
        public string sptNpwp { get; set; }
        public string sptYear { get; set; }
        public string sptMonth { get; set; }
        public string sptRev { get; set; }
        public string reference { get; set; }
        public string identity { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string subDistrict { get; set; }
        public string district { get; set; }
        public string city { get; set; }
        public string province { get; set; }
        public string postalCode { get; set; }
        public string signerNpwp { get; set; }
        public string signerName { get; set; }
        public string status { get; set; }
        public string message { get; set; }
        public string createdBy { get; set; }
        public string createdDate { get; set; }
        public string Type { get; set; }

    }
}
