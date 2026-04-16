namespace App.Data.Domain
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    [Table("dbo.EmailTemplate")]
    public class EmailTemplate
    {
        [Key]
        [Required]
        public long Id { get; set; }
        public string Name { get; set; }
        public string Subject { get; set; }
        [Column(TypeName = "text")]
        public string Message { get; set; }
        public string Type { get; set; }
        public string AttachmentBody{ get; set; }
        public bool Status { get; set; }

        [StringLength(50)]
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }

        [StringLength(50)]
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string Variables { get; set; }

        public string To { get; set; }
        public string CC { get; set; }
    }
}
