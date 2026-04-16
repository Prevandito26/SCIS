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

    public class EmailDestination
    {
        [Key]
        [Required]
        public int Id { get; set; }
        public string LanId { get; set; } 
        public string Name { get; set; }
        public string Email { get; set; }
        public string RoleName { get; set; }
        public string BusinessArea { get; set; }
    }
}
