using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using App.Data.Domain;

namespace App.Web.Models
{
	public class TempUploadPartsMappingModel
    {
		public int ID { get; set; }
		public string ManufacturingCode { get; set; }
		public string PartsNumber { get; set; }
		public string PartsDescription { get; set; }
		public string HSCode { get; set; }
		public string PPNBM { get; set; }
		public string PreferensialTarif { get; set; }
		public string AdditionalCharge { get; set; }
		public string IsActive { get; set; }
		public DateTime? CreatedDate { get; set; }
		public string CreatedBy { get; set; }
    }
}