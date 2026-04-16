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
using System.Drawing;
using System.Data.SqlTypes;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;

namespace App.Service.PR
{
    public class GLAccountService : PRContext
    {
        public GeneralContentPR GetGLAccount(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                var query = PRGLAccount.AsQueryable();
                query = query.Where(es => es.KTOPL == "TUCA");
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.SAKNR.Contains(searchQuery) || es.TXT50.Contains(searchQuery));
                }
                var orderedQuery = query.OrderBy(es => es.SAKNR);
                var Data = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(es => new GLAccountDTO
                    {
                        SAKNR = es.SAKNR,
                        TXT50 = es.TXT50
                    })
                    .ToList();

                //string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                //StringBuilder query = new StringBuilder();

                //if (environment == "Production") {
                //    query.Append("SELECT [SKAT].SAKNR, [SKAT].TXT50 FROM [PIS_EDW].[EDW_STG_SAP_ECC_DAILY].[dbo].[SKAT] WHERE [SKAT].KTOPL = 'TUCA'");
                //}
                //else if (environment == "Development" || environment == "QA")
                //{
                //    query.Append("SELECT [SKAT].SAKNR, [SKAT].TXT50 FROM [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[SKAT] WHERE [SKAT].KTOPL = 'TUCA'");                    
                //}
                //else
                //{
                //    query.Append("SELECT [SKAT].SAKNR, [SKAT].TXT50 FROM [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[SKAT] WHERE [SKAT].KTOPL = 'TUCA'");
                //}

                //if (!string.IsNullOrEmpty(searchQuery))
                //{
                //    query.Append(" AND ([SKAT].[SAKNR] LIKE @searchQuery OR [SKAT].[TXT50] LIKE @searchQuery)");
                //}

                //query.AppendFormat(" ORDER BY [SKAT].[SAKNR] OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY",
                //                      (pageNumber - 1) * pageSize, pageSize);

                //var Data = this.Database.SqlQuery<GLAccountDTO>(
                //    query.ToString(),
                //    new SqlParameter("searchQuery", "%" + searchQuery + "%")
                //).ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListGLAccount = Data
                };

                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListGLAccount = null
                };
                return Return;
            }
        }

        public GeneralContentPR GetGLAccountSelectOptionPR(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                var query = PRGLAccount.AsQueryable();
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.SAKNR.Contains(searchQuery) || es.TXT50.Contains(searchQuery));
                }
                var orderedQuery = query.OrderBy(es => es.SAKNR);
                var paginatedData = orderedQuery
                    .Select(es => new SelectOptionPrDTO
                    {
                        id = es.SAKNR,
                        text = es.TXT50
                    })
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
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
                    Message = ex.Message

                };
                return Return;
            }
        }
        //Addel 20260127
        public GeneralContentPR GetGLAccountByValuation(
            int pageNumber,
            int pageSize,
            string searchQuery,
            string valuation,
            string materialGroup
        )
        {
            string[] autoGroups =
            {
                "N1206","N1207","N1208","N1209", "N1210",
                "N1211","N1212","N1213","N1214","N1215"
            };

            if (!string.IsNullOrEmpty(materialGroup) && autoGroups.Contains(materialGroup))
                {
                    return new GeneralContentPR
                    {
                        Error = false,
                        Message = "AUTO_GL",
                        ListSelectOption = new List<SelectOptionPrDTO>
                    {
                        new SelectOptionPrDTO
                        {
                            id = "7000004900",
                            text = "Others Regulatory Fees-Licence,Levies & Tax"
                        }
                    }
                    };
                }

            return GetGLAccountSelectOptionPR(pageNumber, pageSize, searchQuery);
        }
    }
}
