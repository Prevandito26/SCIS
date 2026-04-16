using System;

namespace App.Data.Domain.POST.Ebupot
{
    public class UnifikasiList
    {
        public string id { get; set; }               
        public string NamaCabang { get; set; }
        public string npwp { get; set; }      
        public int masa { get; set; }
        public int tahun { get; set; }
        public string NamaVendor { get; set; }
        public string NPWPVendor { get; set; }
        public string pesanBupot { get; set; }
        public string noBupot { get; set; }
        public string RevBUPOT { get; set; }
        public string statusBUPOT { get; set; }      
        public string createdBy { get; set; }
        public string createdDate { get; set; }       
        public string FileNameOri { get; set; }
        public string Path { get; set; }
    }
    public class UnifikasiNewList
    {

        public string ID { get; set; }
        public string Cabang { get; set; }
        public string NamaVendor { get; set; }
        public string NPWPProfil { get; set; }
        public string MasaPajak { get; set; }
        public string TahunPajak { get; set; }
        public string Pembetulan { get; set; }
        public string TanggalPemotongan { get; set; }
        public string NPWPNIK { get; set; }
        public string NPWPPenerimaPenghasilan { get; set; }
        public string NamaPenerimaPenghasilan { get; set; }
        public string AlamatPenerimaPenghasilan { get; set; }
        public string NoBUPOT { get; set; }
        public string StatusBUPOT { get; set; }
        public string Message { get; set; }
        public string JenisPenghasilan { get; set; }
        public string KOP { get; set; }
        public string PenghasilanBruto { get; set; }
        public string PerkiraanPenghNeto { get; set; }
        public string Fasilitas { get; set; }
        public string NPWPPenandatangan { get; set; }
        public string NIKPenandatangan { get; set; }
        public string Referensi { get; set; }
        public string Persetujuan { get; set; }
        public string Jenisdokumen1 { get; set; }
        public string Nomordokumen1 { get; set; }
        public string Tgldokumen1 { get; set; }
        public string Jenisdokumen2 { get; set; }
        public string Nomordokumen2 { get; set; }
        public string Tgldokumen2 { get; set; }
        public string TypeBUPOT { get; set; }
        public string FileNameOri { get; set; }
        public string Path { get; set; }
    }
}
