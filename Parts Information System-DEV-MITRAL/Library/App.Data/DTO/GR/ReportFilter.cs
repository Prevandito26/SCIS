using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.DTO.GR
{
    public class ReportFilterBusinessAreaDTO
    {
        public string Area { get; set; }
    }

    // TODO Membuat DTO untuk filter plant
    public class ReportFilterPlantDTO
    {
        public string PlantId { get; set; }
        public string Plant { get; set; }
    }

    // TODO Membuat DTO untuk created_by
    public class ReportFilterCreatedByDTO
    {
        public int Employee_Id { get; set; }
        public string Employee_Name { get; set; }
    }

    // zenitlaena
    public class GREGRUserDTO
    {
        public string SAP_USER_ID { get; set; }      // ID SAP
        public string Employee_Name { get; set; }    // Nama Lengkap
        public string Employee_Email { get; set; }
            
    }

    // Tambahan Desfara
    public class ReportFilterRegionDTO
    {
        public string RegionOrSite { get; set; }

    }

    // Tambahan Desfara End

}
