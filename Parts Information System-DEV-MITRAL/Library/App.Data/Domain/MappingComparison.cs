using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain
{
    public class MappingComparison
    {
        public long No { get; set; }
        public string ManufacturingCode { get; set; }
        public string PartsNumber { get; set; }
        public string DescriptionBahasa { get; set; }
        public string SCIS_HSCode { get; set; }
        public string SCIS_OM { get; set; }
        public string SAP_HSCode { get; set; }
        public string SAP_OM { get; set; }
        public string Keterangan { get; set; }
    }
    public class MappingComparisonFilter
    {
        public string DescriptionBahasa { get; set; }
        public string ManufacturingCode { get; set; }
        public string PartsNumber { get; set; }
        public string SCIS_HSCode { get; set; }
        public string SAP_HSCode { get; set; }
        public string SCIS_OM { get; set; }
        public string SAP_OM { get; set; }
        public string DisplayUnmatch { get; set; }
        public int startnum { get; set; }
        public int endnum { get; set; }
    }
}
