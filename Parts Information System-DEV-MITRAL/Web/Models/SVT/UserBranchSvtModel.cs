using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace App.Web.Models.SVT
{
    public class UserBranchSvtModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "LanId is required")]
        public string LanId { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        public string[] Branchs { get; set; }
    }
}