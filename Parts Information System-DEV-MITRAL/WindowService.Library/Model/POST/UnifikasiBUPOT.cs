using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace WindowService.Library.Model.POST
{
    [Table("dbo.UnifikasiBUPOT")]
    public class UnifikasiBUPOT
    {
        [Key]
        public int UnifikasiId { get; set; }        
        public string NPWP { get; set; }
        public string Profil { get; set; }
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
        public string typeBUPOT { get; set; }
    }
}
