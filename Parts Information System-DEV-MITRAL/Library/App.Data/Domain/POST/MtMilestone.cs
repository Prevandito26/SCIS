using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Data.Domain.POST
{
    [Table("dbo.MtMilestone")]
    public class MtMilestone
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }

}