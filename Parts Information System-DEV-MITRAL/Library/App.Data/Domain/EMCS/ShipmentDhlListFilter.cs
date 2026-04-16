namespace App.Data.Domain.EMCS
{
    using System.ComponentModel.DataAnnotations;
    public class ShipmentDhlListFilter
    {
        [Key]
        public long Id { get; set; }
        public string ConsigneeName { get; set; }
        public string Cipl { get; set; }
        public string AwbNo { get; set; }
        public string CreateBy { get; set; }
    }
}
