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
    public class WBSService :PRContext
    {
        public GeneralContentPR GetWBS()
        {
            try
            {
                var Data = PRWBS.Select(es => new WBSDTO
                {
                    Id=es.Id,
                    PSPNR=es.PSPNR,
                    POST1=es.POST1,
                    POSKI=es.POSKI
                }).ToList();
                var Return = new GeneralContentPR()
                {
                    Error=false,
                    Message="OK",
                    ListWBS = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListWBS = null
                };
                return Return;
            }
        }
    }
}
