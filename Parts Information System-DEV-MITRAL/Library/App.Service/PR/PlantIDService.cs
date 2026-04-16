using App.Data;
using App.Data.Domain;
using App.Data.Domain.PR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.DTO;
using App.Data.DTO.PR;

namespace App.Service.PR
{
    public class PlantIDService :PRContext
    {
        public GeneralContentPR GetPlantID(string search = null)
        {
            try
            {
                var query = PRPlantID.AsQueryable();
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(x => x.WERKS.Contains(search) || x.NAME1.Contains(search));
                }
                var Data = query.Select(es => new PlantIDDTO
                {
                    WERKS=es.WERKS,
                    NAME1=es.NAME1,
                    STRAS=es.STRAS,
                    ORT01=es.ORT01
                }).ToList();
                var Return = new GeneralContentPR()
                {
                    Error=false,
                    Message="OK",
                    ListPlantID = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListPlantID = null
                };
                return Return;
            }
        }
    }
}
