namespace App.Data.Domain.POST
{
    public class PaginationParamUnifikasi
    {
        public int Limit { get; set; }
        public int Offset { get; set; }
        public string Sort { get; set; }
        public string Order { get; set; }
        public string Cabang { get; set; }
        public string Vendor { get; set; }
        public string NpwpVendor { get; set; }
        public string NoBuktiPotong { get; set; }
        public string Nomordokumen1 { get; set; }
        public string TahunPajak { get; set; }
        public string MasaPajak { get; set; }
        public string RevNo { get; set; }
    }
}
