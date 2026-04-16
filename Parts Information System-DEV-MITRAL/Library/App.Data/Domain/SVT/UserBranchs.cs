namespace App.Data.Domain
{

    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    [Table("dbo.UserRegional")]
    public class UserBranchs
    {
        [Required]
        public int UserId { get; set; }
        [NotMapped]
        public User User { get; set; }
        [Required]
        public string BusinessArea { get; set; }
        //[NotMapped]
        public Branch Branch { get; set; }
    }
}
