using App.Data;
using App.Data.Domain.PR;
using App.Data.DTO.PR;
using NPOI.HSSF.Record;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.PR
{
    public class ValuationClassGLAccountService: PRContext
    {
        public GeneralContentPR GetGLAccountByValuation(int pageNumber, int pageSize, string searchQuery, string valuationClass)
        {
            try
            {
                /*Left Join*/
                var query = from es in PRVCGL
                            join ae in PRGLAccount
                            on es.SAKNR equals ae.SAKNR into gj
                            from subAe in gj.DefaultIfEmpty()
                            where subAe != null && subAe.KTOPL == "TUCA" && es.BKLAS == valuationClass
                            select new
                            {
                                PRVCGLData = es,
                                PRGLAccountData = subAe
                            };


                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(result =>
                        result.PRGLAccountData.SAKNR.Contains(searchQuery) ||
                        result.PRGLAccountData.TXT50.Contains(searchQuery));
                }

                var orderedQuery = query.OrderBy(result => result.PRVCGLData.SAKNR);
                var paginatedData = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(result => new SelectOptionPrDTO
                    {
                        id = result.PRVCGLData.SAKNR,
                        text = result.PRGLAccountData.TXT50
                    })
                    .ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSelectOption = paginatedData
                };

                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListSelectOption = null
                };
                return Return;
            }
        }
    }
}
