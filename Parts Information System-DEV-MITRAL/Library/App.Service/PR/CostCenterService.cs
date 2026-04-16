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
using System.Data.SqlClient;

namespace App.Service.PR
{
    public class CostCenterService :PRContext
    {
        public GeneralContentPR GetCostCenter(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                var query = PRCostCenter.AsQueryable();
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.KOSTL.Contains(searchQuery) || es.ABTEI.Contains(searchQuery));
                }
                var orderedQuery = query.OrderBy(es => es.KOSTL);
                var Data = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(es => new CostCenterDTO
                    {
                        KOSTL=es.KOSTL,
                        ABTEI=es.ABTEI
                    })
                    .ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListCostCenter = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListCostCenter = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetCostCenterEdw(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                StringBuilder sqlQuery = new StringBuilder();

                if (environment == "Production") {

                    sqlQuery.Append("SELECT [KOSTL], [ABTEI] FROM [PIS_EDW].[EDW_STG_SAP_ECC_DAILY].[dbo].[CSKS]");

                } else if(environment == "Development" || environment == "QA") {

                    sqlQuery.Append("SELECT [KOSTL], [ABTEI] FROM [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[CSKS]");

                } else {

                    sqlQuery.Append("SELECT [KOSTL], [ABTEI] FROM [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[CSKS]");
                    
                }

                if (!string.IsNullOrEmpty(searchQuery))
                {
                    sqlQuery.Append(" WHERE [KOSTL] LIKE @searchQuery OR [ABTEI] LIKE @searchQuery");
                }

                sqlQuery.AppendFormat(" ORDER BY [KOSTL] OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY", 
                                      (pageNumber - 1) * pageSize, pageSize);
                
                var Data = this.Database.SqlQuery<CostCenterDTO>(
                    sqlQuery.ToString(),
                    new SqlParameter("searchQuery", "%" + searchQuery + "%")
                ).ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListCostCenter = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListCostCenter = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetCostCenterSelectOption(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                var query = PRCostCenter.AsQueryable();
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.KOSTL.Contains(searchQuery) || es.ABTEI.Contains(searchQuery));
                }
                var orderedQuery = query.OrderBy(es => es.KOSTL);
                var Data = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(es => new SelectOptionPrDTO
                    {
                        id = es.KOSTL,
                        text = es.ABTEI
                    })
                    .ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSelectOption = Data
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
