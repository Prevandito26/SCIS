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
    public class RTNService : PRContext
    {
        public GeneralContentPR GetRTN()
        {
            try
            {
                var Data = PRRTN.Where(es => es.BSART == "ZRO1") //update 09-02-2026
                   .Select(es => new RTNDTO
                   {
                    Id = es.Id,
                    BEDNR = es.BEDNR,
                    BSART = es.BSART // UPDATE 28 01 2026 GETRTN
                }).ToList();
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListRTN = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListRTN = null
                };
                return Return;
            }
        }
    }
}
