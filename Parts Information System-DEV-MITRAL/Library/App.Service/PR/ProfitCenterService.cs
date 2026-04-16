using App.Data;
using App.Data.Domain.PR;
using App.Data.DTO.PR;
using System;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace App.Service.PR
{

    public class ProfitCenterService : PRContext
    {
        
        public GeneralContentPR GetProfitCenterSelectOption(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                if (pageNumber < 1)
                {
                    pageNumber = 1;
                }

                if (pageSize < 1)
                {
                    pageSize = 50;
                }

                var sqlQuery = new StringBuilder();
                sqlQuery.Append("SELECT DISTINCT [PRCTR] AS id, [PRCTR] AS text ");
                sqlQuery.Append("FROM [BI_PROD].[EDW_STG_SAP_ECC_DAILY].[dbo].[cepct] ");
                sqlQuery.Append("WHERE [PRCTR] IS NOT NULL ");

                if (!string.IsNullOrEmpty(searchQuery))
                {
                    sqlQuery.Append("AND [PRCTR] LIKE @searchQuery ");
                }

                sqlQuery.Append("ORDER BY [PRCTR] ");
                sqlQuery.Append("OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY");

                var offset = (pageNumber - 1) * pageSize;

                var data = this.Database.SqlQuery<SelectOptionPrDTO>(
                    sqlQuery.ToString(),
                    new SqlParameter("searchQuery", "%" + searchQuery + "%"),
                    new SqlParameter("offset", offset),
                    new SqlParameter("pageSize", pageSize)
                ).ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSelectOption = data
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
