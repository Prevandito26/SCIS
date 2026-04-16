using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.SPK
{
    [Table("tr_request", Schema = "dbo")]
    public class TrRequest
    {
        [Key]
        [Column("ID")]
        public int ID { get; set; }

        [Column("SPK_Number")]
        public string SPK_Number { get; set; }

        [Column("Project_Name")]
        public string Project_Name { get; set; }

        [Column("Customer_Name")]
        public string Customer_Name { get; set; }

        [Column("Remarks")]
        public string Remarks { get; set; }

        [Column("Division")]
        public string Division { get; set; }

        [Column("Trading")]
        public string Trading { get; set; }

        [Column("SN_Merge")]
        public string SN_Merge { get; set; }

        [Column("Start_Date")]
        public DateTime? Start_Date { get; set; }

        [Column("End_Date")]
        public DateTime? End_Date { get; set; }

        [Column("Type_Product")]
        public string Type_Product { get; set; }

        [Column("Created_Date")]
        public DateTime? Created_Date { get; set; }

        [Column("Created_By")]
        public string Created_By { get; set; }

        [Column("Updated_Date")]
        public DateTime? Updated_Date { get; set; }

        [Column("Updated_By")]
        public string Updated_By { get; set; }

        [Column("Attachment")]
        public string Attachment { get; set; }

        [Column("Status")]
        public string Status { get; set; }

        [Column("PIC")]
        public string PIC { get; set; }

        [Column("By_Allor")]
        public string By_Allor { get; set; }

        [Column("Remarks_Allor")]
        public string Remarks_Allor { get; set; }

        [Column("By_Sourcing")]
        public string By_Sourcing { get; set; }

        [Column("Remarks_Sourcing")]
        public string Remarks_Sourcing { get; set; }

        [Column("By_Lead")]
        public string By_Lead { get; set; }

        [Column("Remarks_Lead")]
        public string Remarks_Lead { get; set; }
    }
}
