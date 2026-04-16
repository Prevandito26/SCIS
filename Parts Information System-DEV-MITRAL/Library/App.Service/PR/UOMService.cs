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
    public class UOMService :PRContext
    {
        public GeneralContentPR GetUOM()
        {
            try
            {
                var Data = PRUOM.Select(es => new UOMDTO
                {
                    Id=es.Id,
                    MSEHI=es.MSEHI,
                    TEXT=es.TEXT
                }).ToList();
                var Return = new GeneralContentPR()
                {
                    Error=false,
                    Message="OK",
                    ListUOM = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListUOM = null
                };
                return Return;
            }
        }
    }
}
