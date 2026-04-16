using App.Data.DTO.GR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.GR
{
    public class GeneralResponsesGR
    {
        public bool Error { get; set; }
        public string Message { get; set; }
        public GeneralContentGR Data { get; set; }
    }

    public class GeneralContentGR
    {
        public bool Error { get; set; }
        public string Message { get; set; }
        public string DataAPI { get; set; }
        public List<POHeaderDTO> ListDataPOHeader { get; set; }
        public List<POItemDTO> ListDataPOItem { get; set; }
        public List<GRTrDTO> ListDataGRTr { get; set; }
        public List<ReportCardDTO> ListCardReport { get; set; }
        public List<ReportCardDTO> ListCardPerformanceReport { get; set; }
        public List<ReportPieDTO> ListPieReport { get; set; }
        public List<ReportPieDTO> ListPieSHEReport { get; set; }
        public List<ReportPieDTO> ListPieAllSHEReport { get; set; }
        public List<ReportTrendDTO> ListTrendReport { get; set; }
        public List<ReportTrendDTO> ListTrendLeadTimeReport { get; set; }
        public string draw { get; set; }
        public int TotalRecords { get; set; }
        public int TotalFilteredRecords { get; set; }
        public List<ItemToReviewDTO> ListItemToReviewDTO { get; set; }
        public UserDetailForViewReport UserDetailForViewReport { get; set; }
        public GRSpeedoReportDTO GRSpeedoReport { get; set; }
        public List<GRVendorDTO> ListGRVendor { get; set; }
        public DashboarDetailInfo DashboarDetailInfo { get; set; }
        public List<DashboarDetailTableDTO> DashboarDetailTable { get; set; }

        // Dev Yafi
        public List<ReportFilterBusinessAreaDTO> ReportFilterBusinessArea { get; set; }
        public List<ReportFilterPlantDTO> ReportFilterPlant { get; set; }
        public List<ReportFilterCreatedByDTO> ReportFilterCreatedBy { get; set; }

        public List<ReportFilterRegionDTO> ReportFilterRegion { get; set; } // Tambahan Desfara

        public List<GREGRUserDTO> ListEGRUser { get; set; }         // zenitlaena
    }
}
