using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.SPK
{
    [Table("tr_request_detail", Schema = "dbo")]
    public class TrRequestDetail
    {
        [Key]
        [Column("ID")]
        public int ID { get; set; }

        [Column("ID_SPK")]
        public int ID_SPK { get; set; }                // FK -> tr_request.ID

        [Column("Vendor")]
        public string Vendor { get; set; }             // (Nama Vendor)

        [Column("Category")]
        public string Category { get; set; }           // mt_category.Category

        [Column("Type_Unit")]
        public string Type_Unit { get; set; }          // = Detail Category (mt_category.Name)

        // Alias untuk binding dari UI (rows[].Detail_Category)
        [NotMapped]
        public string Detail_Category
        {
            get { return Type_Unit; }
            set { Type_Unit = value; }
        }

        [Column("Model")]
        public string Model { get; set; }              // mt_model.Name

        [Column("UOM")]
        public string UOM { get; set; }                // mt_category.UOM (hasil filter type+category+name)

        [Column("Qty")]
        public int? Qty { get; set; }                  // default 1 jika null (dibetulkan di service)

        [Column("Serial_Number")]
        public string Serial_Number { get; set; }      // max 12 alfanumerik (divalidasi di UI)

        [Column("Email_Vendor")]
        public string Email_Vendor { get; set; }       // opsional

        [Column("Number_PR")]
        public string Number_PR { get; set; }          // opsional

        [Column("Attachment")]
        public string Attachment { get; set; }         // semicolon-separated filenames (opsional)

        [Column("Notes")]
        public string Notes { get; set; }              // opsional

        [Column("Created_Date")]
        public DateTime? Created_Date { get; set; }

        [Column("Created_By")]
        public string Created_By { get; set; }

        [Column("Updated_Date")]
        public DateTime? Updated_Date { get; set; }

        [Column("Updated_By")]
        public string Updated_By { get; set; }

        [Column("Request_Type")]
        public string Request_Type { get; set; }
    }
}
