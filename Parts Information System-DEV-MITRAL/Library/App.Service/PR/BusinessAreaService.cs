using App.Data;
using App.Data.Domain.PR;
using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace App.Service.PR
{
   
    public class BusinessAreaService : PRContext
    {
       
        public GeneralContentPR GetBusinessAreaSelectOption(int pageNumber, int pageSize, string searchQuery)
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
                // FAIZ FERNANDA
                sqlQuery.Append("SELECT LTRIM(RTRIM([business_area])) AS id, ");
                // FAIZ FERNANDA
                sqlQuery.Append("LTRIM(RTRIM([business_area])) + '-' + LTRIM(RTRIM([business_area_name])) AS text ");
                sqlQuery.Append("FROM [BI_PROD].[EDW_MDS].[ECC].[MT_BUSINESS_AREA] ");
                sqlQuery.Append("WHERE [business_area] IS NOT NULL ");
                sqlQuery.Append("AND [business_area_name] IS NOT NULL ");

                if (!string.IsNullOrEmpty(searchQuery))
                {
                    sqlQuery.Append("AND ([business_area] LIKE @searchQuery OR [business_area_name] LIKE @searchQuery) ");
                }

                sqlQuery.Append("ORDER BY [business_area] ");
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
