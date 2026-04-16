using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.ESM
{

    [Table("dbo.SMEmailLog")]
    public class SMEmailLog
    {
            [Key]
            [Required]
            public long Id { get; set; }
            public int Step { get; set; }
            public string Subjects { get; set; }
            public string Body { get; set; }
            public bool IsSend { get; set; }
            public string Descriptions { get; set; }
            public DateTime createddated { get; set; }
            public string createdby { get; set; }
            public string RequestNumber { get; set; }
            public string Receiver { get; set; }
    }
}
