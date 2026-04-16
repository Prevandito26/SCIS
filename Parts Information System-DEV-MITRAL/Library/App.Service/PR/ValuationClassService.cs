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
    public class ValuationClassService :PRContext
    {
        public GeneralContentPR GetValuationClass()
        {
            try
            {
                var Data = PRValuationClass.Select(es => new ValuationClassDTO
                {
                    Id=es.Id,
                    BKLAS=es.BKLAS,
                    BKBEZ=es.BKBEZ
                }).ToList();
                var Return = new GeneralContentPR()
                {
                    Error=false,
                    Message="OK",
                    ListValuationClass = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListValuationClass = null
                };
                return Return;
            }
        }
    }
}
