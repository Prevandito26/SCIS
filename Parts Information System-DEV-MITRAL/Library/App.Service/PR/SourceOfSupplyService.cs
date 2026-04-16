using App.Data;
using App.Data.Domain;
using App.Data.Domain.MM;
using App.Data.Domain.PR;
using App.Data.Domain.SPK;
using App.Data.DTO;
using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.PR
{
    public class SourceOfSupplyService : PRContext
    {
        public GeneralContentPR GetSourceOfSupply(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                var query = PRSourceOfSupply.AsQueryable();
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.LIFNR.Contains(searchQuery) || es.NAME1.Contains(searchQuery));
                }
                var orderedQuery = query.OrderBy(es => es.LIFNR);
                var Data = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(es => new SourceOfSupplyDTO
                    {
                        LIFNR = es.LIFNR,
                        NAME1 = es.NAME1
                    })
                    .ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSourceOfSupply = Data
                };

                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListSourceOfSupply = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetSourceOfSupplyEdw(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                StringBuilder sqlQuery = new StringBuilder();

                if (environment == "Production")
                {

                    sqlQuery.Append("SELECT [EINA].[LIFNR], [LFA1].[NAME1] ");
                    sqlQuery.Append("FROM [PIS_EDW].[EDW_STG_SAP_ECC_DAILY].[dbo].[EINA] ");
                    sqlQuery.Append("JOIN [PIS_EDW].[EDW_STG_SAP_ECC_DAILY].[dbo].[EINE] AS [EINE] ON [EINA].[INFNR] = [EINE].[INFNR] ");
                    sqlQuery.Append("JOIN [PIS_EDW].[EDW_STG_SAP_ECC_DAILY].[dbo].[LFA1] AS [LFA1] ON [EINA].[LIFNR] = [LFA1].[LIFNR] ");

                }
                else if (environment == "Development" || environment == "QA")
                {

                    sqlQuery.Append("SELECT [EINA].[LIFNR], [LFA1].[NAME1] ");
                    sqlQuery.Append("FROM [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[EINA] ");
                    sqlQuery.Append("JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[EINE] AS [EINE] ON [EINA].[INFNR] = [EINE].[INFNR] ");
                    sqlQuery.Append("JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[LFA1] AS [LFA1] ON [EINA].[LIFNR] = [LFA1].[LIFNR] ");

                }
                else
                {

                    sqlQuery.Append("SELECT [EINA].[LIFNR], [LFA1].[NAME1] ");
                    sqlQuery.Append("FROM [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[EINA] ");
                    sqlQuery.Append("JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[EINE] AS [EINE] ON [EINA].[INFNR] = [EINE].[INFNR] ");
                    sqlQuery.Append("JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[LFA1] AS [LFA1] ON [EINA].[LIFNR] = [LFA1].[LIFNR] ");

                }

                sqlQuery.Append("WHERE [EINE].[EKORG] IN ('1001', '1002') ");
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    sqlQuery.Append("AND ([EINA].[LIFNR] LIKE @searchQuery OR [LFA1].[NAME1] LIKE @searchQuery) ");
                }
                sqlQuery.Append("GROUP BY [EINA].[LIFNR], [LFA1].[NAME1] ");
                sqlQuery.AppendFormat("ORDER BY [EINA].[LIFNR] OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY",
                                      (pageNumber - 1) * pageSize, pageSize);

                List<SqlParameter> parameters = new List<SqlParameter>();
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    parameters.Add(new SqlParameter("searchQuery", "%" + searchQuery + "%"));
                }

                var Data = this.Database.SqlQuery<SourceOfSupplyDTO>(
                    sqlQuery.ToString(),
                    parameters.ToArray()
                ).ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSourceOfSupply = Data
                };

                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListSourceOfSupply = null
                };
                return Return;
            }
        }

        // Fixed Vendor 20260226
        public GeneralContentPR GetSourceOfSupplySelectOption(string plant, string materialNumber, string purchasingOrganization, string serviceNumber)
        {
            try
            {
                string sql = @"
                SELECT a.LIFNR AS id, v.NAME AS text
                FROM BI_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[EINA] a
                INNER JOIN EDW_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[EINE] b ON a.INFNR = b.INFNR
                INNER JOIN BI_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[A018] c ON a.LIFNR = c.LIFNR
                INNER JOIN [POST_APPS_MITRAL].[dbo].[MtVendor] v ON v.Code = c.LIFNR
                WHERE @materialNumber IS NOT NULL
                  AND a.MATNR = @materialNumber
                  AND c.MATNR = @materialNumber
                  AND b.EKORG = @purchasingOrganization
                  AND c.EKORG = @purchasingOrganization
                  AND b.WERKS = @plant
                  AND c.DATAB <= CAST(GETDATE() AS DATE)
                  AND c.DATBI >= CAST(GETDATE() AS DATE)

                UNION ALL

                SELECT a.LIFNR AS id, v.NAME AS text
                FROM EDW_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[A097] a
                INNER JOIN [POST_APPS_MITRAL].[dbo].[MtVendor] v ON v.Code = a.LIFNR
                WHERE @serviceNumber IS NOT NULL
                  AND a.SRVPOS = @serviceNumber
                  AND a.EKORG = @purchasingOrganization
                  AND a.WERKS = @plant
                  AND a.DATAB <= CAST(GETDATE() AS DATE)
                  AND a.DATBI >= CAST(GETDATE() AS DATE)
                ORDER BY id;";


                var Data = this.Database.SqlQuery<SelectOptionPrDTO>(
                    sql,
                    new SqlParameter("@plant", string.IsNullOrEmpty(plant) ? (object)DBNull.Value : plant),
                    new SqlParameter("@materialNumber", string.IsNullOrEmpty(materialNumber) ? (object)DBNull.Value : materialNumber),
                    new SqlParameter("@purchasingOrganization", string.IsNullOrEmpty(purchasingOrganization) ? (object)DBNull.Value : purchasingOrganization),
                    new SqlParameter("@serviceNumber", string.IsNullOrEmpty(serviceNumber) ? (object)DBNull.Value : serviceNumber)
                ).ToList();

                Data.Insert(0, new SelectOptionPrDTO
                {
                    id = null, 
                    text = "TIDAK MEMILIH VENDOR"
                });

                return new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListSelectOption = Data
                };
            }
            catch (Exception ex)
            {
                return new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListSelectOption = null
                };
            }
        }
    }
}