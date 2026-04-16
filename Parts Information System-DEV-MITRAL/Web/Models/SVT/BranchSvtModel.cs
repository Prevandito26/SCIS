using App.Data.Domain;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Web;

namespace App.Web.Models.SVT
{
    public class BranchSvtModel
    {
        [Required(ErrorMessage = "Business Area Code is required")]
        public string BusinessArea { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; }
        public string[] Branches { get; set; }
    }
}