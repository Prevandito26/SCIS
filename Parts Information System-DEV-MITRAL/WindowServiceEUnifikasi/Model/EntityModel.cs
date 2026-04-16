using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowServiceEUnifikasi.Model
{

    public class UnifikasiOrganization
    {
        public string id { get; set; }
        public int month { get; set; }
        public int year { get; set; }
        public string status { get; set; }
        public string npwp { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string postalcode { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
    }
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
    }
    public class UnifikasiDetailNew
    {
        public string id { get; set; }
        public string no { get; set; }
        public string revNo { get; set; }
        public string sptNpwp { get; set; }
        public string sptYear { get; set; }
        public string sptMonth { get; set; }
        public string sptRev { get; set; }
        public string type { get; set; }
        public string reference { get; set; }
        public string identity { get; set; }
        public string identityAs { get; set; }
        public string name { get; set; }
        public string qq { get; set; }
        public string qqName { get; set; }
        public string address { get; set; }
        public string subDistrict { get; set; }
        public string district { get; set; }
        public string city { get; set; }
        public string province { get; set; }
        public string postalCode { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string objectCode { get; set; }
        public string withoutIncome { get; set; }
        public string skb { get; set; }
        public string skbNo { get; set; }
        public string skbDate { get; set; }
        public string dtp { get; set; }
        public string dtpNo { get; set; }
        public string ntpnDtp { get; set; }
        public string skt { get; set; }
        public string sktNo { get; set; }
        public string other { get; set; }
        public string otherNo { get; set; }
        public string bruto { get; set; }
        public string rates { get; set; }
        public string pph { get; set; }
        public string date { get; set; }
        public string report { get; set; }
        public string signerNpwp { get; set; }
        public string signerName { get; set; }
        public string signAs { get; set; }
        public string signAggree { get; set; }
        public List<Int32> refs   { get; set; } 
        public string status { get; set; }
        public string message { get; set; }
        public string channelId { get; set; }
        public string additionalId { get; set; }
        public string additionalUpdateId { get; set; }
        public string createdBy { get; set; }
        public string createdDate { get; set; }
        public string lastModifiedBy { get; set; }
        //public DateTime? lastModifiedDate { get; set; }
    }
    public class UnifikasiDetailLn
    {
        public string id { get; set; }
        public string no { get; set; }
        public string revNo { get; set; }
        public string sptNpwp { get; set; }
        public string sptYear { get; set; }
        public string sptMonth { get; set; }
        public string sptRev { get; set; }
        public string type { get; set; }
        public string reference { get; set; }
        public string identity { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string country { get; set; }
        public string countryName { get; set; }
        public string passportNo { get; set; }
        public string dob { get; set; }
        public string kitasNo { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string objectCode { get; set; }
        public string withoutIncome { get; set; }
        public string skd { get; set; }
        public string skdNo { get; set; }
        public string dtp { get; set; }
        public string dtpNo { get; set; }
        public string ntpnDtp { get; set; }
        public string other { get; set; }
        public string otherNo { get; set; }
        public string bruto { get; set; }
        public string rates { get; set; }
        public string netto { get; set; }
        public string pph { get; set; }
        public string date { get; set; }
        public string report { get; set; }
        public string signerNpwp { get; set; }
        public string signerName { get; set; }
        public string signAs { get; set; }
        public string signAggree { get; set; }       
        public string status { get; set; }
        public string message { get; set; }
        public string channelId { get; set; }
        public string additionalId { get; set; }
        public string additionalUpdateId { get; set; }
        public string createdBy { get; set; }
        public string createdDate { get; set; }
        public string lastModifiedBy { get; set; }
        public string lastModifiedDate { get; set; }
    }

    public class UnifikasiReport
    {
        public int status { get; set; }
        public DataReport data {get;set;}
        public string message { get; set; }
        public string dateAndtime { get; set; }
    }
    public class DataReport
    {
        public string fileName { get; set; }
        public string objectName { get; set; }
        public string url { get; set; }
    }
    public class DataReportExcel
    {
      
        public string url { get; set; }
    }
    public class TrAttachment
    {
        public long ID { get; set; }
        public string Code { get; set; }
        public string FileName { get; set; }
        public string FileNameOri { get; set; }
        public string CodeAttachment { get; set; }
        public string Path { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UploadedDate { get; set; }
        public string UploadedBy { get; set; }
    }
}
