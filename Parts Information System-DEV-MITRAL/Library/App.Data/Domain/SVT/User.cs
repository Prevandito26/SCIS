namespace App.Data.Domain
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    [Table("dbo.Users")]
    public class User
    {
        [Key]
        [Required]
        public int Id { get; set; }
        public string LanId { get; set; } 
        public string Name { get; set; }
        public string Email { get; set; }
        public ICollection<UserBranchs> UserBranchs { get; set; } = new List<UserBranchs>();

        [NotMapped]
        [DisplayName("Branchs / Site")]
        public IEnumerable<Branch> Branchs
        {
            get { return UserBranchs.Select(r => r.Branch); }
            set
            {
                UserBranchs = value.Select(v => new UserBranchs()
                {
                    BusinessArea = v.BusinessArea,
                    UserId = Id
                }).ToList();
            }

        }

        [StringLength(50)]
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }

        [StringLength(50)]
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
