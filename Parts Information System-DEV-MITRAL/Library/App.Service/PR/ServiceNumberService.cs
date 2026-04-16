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
using Spire.Pdf;
using System.Data.SqlClient;

namespace App.Service.PR
{
    public class ServiceNumberService :PRContext
    {
        public GeneralContentPR GetServiceNumber(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                var query = PRServiceNumber.AsQueryable();
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.ASNUM.Contains(searchQuery) || es.ASKTX.Contains(searchQuery));
                }
                query = query.Where(es => !es.DESCRIPTION.Contains("Do Not")); // Addel 20260126
                var orderedQuery = query.OrderBy(es => es.ASNUM);
                var Data = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(es => new ServiceNumberDTO
                    {
                        ASNUM = es.ASNUM,
                        ASKTX = es.ASKTX,
                        MATKL = es.MATKL,
                        DESCRIPTION = es.DESCRIPTION,
                        BKLAS = es.BKLAS,
                        BKBEZ = es.BKBEZ,
                    })
                    .ToList();

                var Return = new GeneralContentPR()
                {
                    Error=false,
                    Message="OK",
                    ListServiceNumber = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListServiceNumber = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetServiceNumberEdw(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                StringBuilder query = new StringBuilder();

                if (environment == "Production")
                {
                    query.Append(" AND ([ASMDT].[ASNUM] LIKE @searchQuery OR [ASMDT].[ASKTX] LIKE @searchQuery)");

                }

                query.AppendFormat(" ORDER BY [ASMDT].[ASNUM] OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY",
                                      (pageNumber - 1) * pageSize, pageSize);

                var Data = this.Database.SqlQuery<ServiceNumberDTO>(
                    query.ToString(),
                    new SqlParameter("searchQuery", "%" + searchQuery + "%")
                ).ToList();

                var Return = new GeneralContentPR()
                {
                    Error=false,
                    Message="OK",
                    ListServiceNumber = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListServiceNumber = null
                };
                return Return;
            }
        }
    }
}
