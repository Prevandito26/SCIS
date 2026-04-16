using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.DTO;
using App.Data.DTO.MM;
using App.Data.DTO.EMP;


namespace App.Data.Domain.MM
{
    public class GeneralResponses
    {
        public bool Error { get; set; }
        public string Message { get; set; }
        public GeneralContent Data { get; set; }

    }

    public class GeneralContent
    {
        public bool Error { get; set; }
        public string RequestNumber { get; set; }
        public string Message { get; set; }
        public List<MaterialTypeDTO> ListMaterial { get; set; }
        public List<MaterialCategoryDTO> ListMaterialCategory { get; set; }
        public List<MMItemCategoryGroupDTO> ListItemCategoryGroup{ get; set; }
        public List<MMPlantDTO> ListMMPlant{ get; set; }

        public List<T001WDTO> ListT001W{ get; set; }
        public List<T024DTO> ListT024{ get; set; }
        public List<T006DTO> ListT006{ get; set; }
        public List<LFA1DTO> ListLFA1{ get; set; }
        public List<CEPCDTO> ListCEPC{ get; set; }
        public List<MARADTO> ListMARA{ get; set; }
        public List<MMRequestHeaderDTO> ListMMHeader{ get; set; }


        public EmployeeMasterDTO Employee { get; set; } 
    }
}
