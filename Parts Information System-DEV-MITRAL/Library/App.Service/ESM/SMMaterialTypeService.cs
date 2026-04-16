using App.Data;
using App.Data.Domain;
using App.Data.Domain.ESM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.DTO;
using App.Data.DTO.SM;
using App.Service.MM;

namespace App.Service.ESM
{
    public class SMMaterialTypeService : MaterialTypeService
    {
        SMContext _CTX = new SMContext();
        public GeneralContent GetMaterialCategory()
        {
            try
            {
                var Data = _CTX.T362.Select(es => new T362
                {
                    ASTYP = es.ASTYP,
                }).Where(es=> es.ASTYP== "SERV").ToList();
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    ListT362View = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message,
                    ListT362View = null
                };
                return Return;
            }
        }
    }
}
