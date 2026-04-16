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
//using App.Data.DTO.GR;

namespace App.Service.PR
{
    public class MaterialNumberService : PRContext
    {
        public GeneralContentPR GetMaterialNumber(int pageNumber, int pageSize, string searchQuery, string plant)
        {
            try
            {
                //var query = PRMaterialNumber.AsQueryable();
                //query = query.Where(es => es.BWKEY == plant);
                //if (!string.IsNullOrEmpty(searchQuery))
                //{
                //    query = query.Where(es => es.MATNR.Contains(searchQuery) || es.MAKTX.Contains(searchQuery));
                //}
                //var orderedQuery = query.OrderBy(es => es.MATNR);
                //var Data = orderedQuery
                //    .Skip((pageNumber - 1) * pageSize)
                //    .Take(pageSize)
                //    .Select(es => new MaterialNumberDTO
                //    {
                //        MATNR = es.MATNR,
                //        MAKTX = es.MAKTX,
                //        MATKL = es.MATKL,
                //        DESCRIPTION = es.DESCRIPTION,
                //        MSEHI = es.MSEHI,
                //        BKLAS = es.BKLAS,
                //        BWKEY = es.BWKEY,
                //        BKBEZ = es.BKBEZ,
                //    })
                //    .ToList();
                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                StringBuilder query = new StringBuilder();

                if (environment == "Production")
                {
                    query.Append(@"
                        SELECT PRMaterialNumber.*
                        FROM Proc_PR_MM_SM.dbo.PRMaterialNumber
                        LEFT JOIN PIS_EDW.EDW_STG_SAP_ECC_DAILY.dbo.MARC ON PRMaterialNumber.MATNR = MARC.MATNR
                        WHERE MARC.LVORM != 'X' AND PRMaterialNumber.BWKEY = @plant
                    ");
                }
                else if (environment == "Development" || environment == "QA")
                {
                    query.Append(@"
                    SELECT PRMaterialNumber.*
                    FROM Proc_PR_MM_SM.dbo.PRMaterialNumber
                    LEFT JOIN EDWDEV.EDW_STG_SAP_ECC_DAILY.dbo.MARC ON PRMaterialNumber.MATNR = MARC.MATNR
                    WHERE MARC.LVORM != 'X'  AND PRMaterialNumber.BWKEY = @plant
                ");
                }
                else
                {
                    query.Append(@"
                    SELECT PRMaterialNumber.*
                    FROM Proc_PR_MM_SM.dbo.PRMaterialNumber
                    LEFT JOIN EDWDEV.EDW_STG_SAP_ECC_DAILY.dbo.MARC ON PRMaterialNumber.MATNR = MARC.MATNR
                    WHERE MARC.LVORM != 'X'  AND PRMaterialNumber.BWKEY = @plant
                ");
                }

                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query.Append(" AND ([PRMaterialNumber].[MATNR] LIKE @searchQuery OR [PRMaterialNumber].[MAKTX] LIKE @searchQuery)");
                }

                query.AppendFormat(" ORDER BY [PRMaterialNumber].[MATNR] OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY",
                                      (pageNumber - 1) * pageSize, pageSize);

                var Data = this.Database.SqlQuery<MaterialNumberDTO>(
                    query.ToString(),
                    new SqlParameter("plant", plant),
                    new SqlParameter("searchQuery", "%" + searchQuery + "%")
                ).ToList();
                
                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListMaterialNumber = Data
                };

                return Return;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    var Return = new GeneralContentPR()
                    {
                        Error = true,
                        Message = ex.InnerException.Message,
                        ListMaterialNumber = null
                    };
                    return Return;
                }
                else
                {
                    var Return = new GeneralContentPR()
                    {
                        Error = true,
                        Message = ex.Message,
                        ListMaterialNumber = null
                    };
                    return Return;
                }
            }
        }
        
        public GeneralContentPR GetMaterialNumberEdw(int pageNumber, int pageSize, string searchQuery)
        {
            try
            {
                string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
                StringBuilder query = new StringBuilder();

                if (environment == "Production") {
                    query.Append("SELECT [MAKT].MATNR, [MAKT].MAKTX, [T023T].MATKL, [T023T].WGBEZ AS DESCRIPTION, [T006].MSEHI FROM	[PIS_EDW].[EDW_STG_SAP_ECC_DAILY].[dbo].[MARA]	JOIN [PIS_EDW].[EDW_STG_SAP_ECC_DAILY].[dbo].[MAKT] ON [MARA].MATNR = [MAKT].MATNR	JOIN [PIS_EDW].[EDW_STG_SAP_ECC_DAILY].[dbo].[T023T] ON [T023T].MATKL = [MARA].MATKL	LEFT JOIN [PIS_EDW].[EDW_STG_SAP_ECC_DAILY].[dbo].[MARC] AS [MARC] ON [MARA].[MATNR] = [MARC].MATNR LEFT JOIN [PIS_EDW].[EDW_STG_SAP_ECC_DAILY].[dbo].[T006] ON [T006].MSEHI COLLATE DATABASE_DEFAULT = [MARA].GEWEI COLLATE DATABASE_DEFAULT WHERE	[MTART] IN ( 'ZNTD', 'ZCTA', 'ZACC', 'ZNCA' ) AND [MARC].LVORM != 'X'");
                }
                else if (environment == "Development" || environment == "QA")
                {
                    query.Append("SELECT [MAKT].MATNR, [MAKT].MAKTX, [T023T].MATKL, [T023T].WGBEZ AS DESCRIPTION, [T006].MSEHI FROM	[EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[MARA] JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[MAKT] ON [MARA].MATNR = [MAKT].MATNR JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[T023T] ON [T023T].MATKL = [MARA].MATKL	LEFT JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[MARC] AS [MARC] ON [MARA].[MATNR] = [MARC].MATNR LEFT JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[T006] ON [T006].MSEHI COLLATE DATABASE_DEFAULT = [MARA].GEWEI COLLATE DATABASE_DEFAULT WHERE [MTART] IN ( 'ZNTD', 'ZCTA', 'ZACC', 'ZNCA' ) AND [MARC].LVORM != 'X'");                    
                }
                else
                {
                    query.Append("SELECT [MAKT].MATNR, [MAKT].MAKTX, [T023T].MATKL, [T023T].WGBEZ AS DESCRIPTION, [T006].MSEHI FROM	[EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[MARA] JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[MAKT] ON [MARA].MATNR = [MAKT].MATNR JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[T023T] ON [T023T].MATKL = [MARA].MATKL	LEFT JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[MARC] AS [MARC] ON [MARA].[MATNR] = [MARC].MATNR LEFT JOIN [EDWDEV].[EDW_STG_SAP_ECC_DAILY].[dbo].[T006] ON [T006].MSEHI COLLATE DATABASE_DEFAULT = [MARA].GEWEI COLLATE DATABASE_DEFAULT WHERE [MTART] IN ( 'ZNTD', 'ZCTA', 'ZACC', 'ZNCA' ) AND [MARC].LVORM != 'X'");
                }

                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query.Append(" AND ([MAKT].[MATNR] LIKE @searchQuery OR [MAKT].[MAKTX] LIKE @searchQuery)");
                }

                query.Append(" GROUP BY [MAKT].MATNR, [MAKT].MAKTX, [T023T].MATKL, [T023T].WGBEZ, [T006].MSEHI");

                query.AppendFormat(" ORDER BY [MAKT].[MATNR] OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY",
                                      (pageNumber - 1) * pageSize, pageSize);

                var Data = this.Database.SqlQuery<MaterialNumberDTO>(
                    query.ToString(),
                    new SqlParameter("searchQuery", "%" + searchQuery + "%")
                ).ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListMaterialNumber = Data
                };

                return Return;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    var Return = new GeneralContentPR()
                    {
                        Error = true,
                        Message = ex.InnerException.Message,
                        ListMaterialNumber = null
                    };
                    return Return;
                }
                else
                {
                    var Return = new GeneralContentPR()
                    {
                        Error = true,
                        Message = ex.Message,
                        ListMaterialNumber = null
                    };
                    return Return;
                }
            }
        }

        public GeneralContentPR GetMaterialNumberSelectOption(int pageNumber, int pageSize, string searchQuery, string plant)
        {
            try
            {
                var query = PRMaterialNumber.AsQueryable();
                query = query.Where(es => es.BWKEY == plant);
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query = query.Where(es => es.MATNR.Contains(searchQuery) || es.MAKTX.Contains(searchQuery));
                }
                query = query.Where(es => !es.DESCRIPTION.Contains("Do Not Use")); // Addel 20260126
                var orderedQuery = query.OrderBy(es => es.MATNR);
                var Data = orderedQuery
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(es => new MaterialNumberDTO
                    {
                        MATNR = es.MATNR,
                        MAKTX = es.MAKTX,
                        MATKL = es.MATKL,
                        DESCRIPTION = es.DESCRIPTION,
                        MSEHI = es.MSEHI,
                        BKLAS = es.BKLAS,
                        BWKEY = es.BWKEY,
                        BKBEZ = es.BKBEZ,
                    })
                    .ToList();

                var Return = new GeneralContentPR()
                {
                    Error = false,
                    Message = "OK",
                    ListMaterialNumber = Data
                };

                return Return;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    var Return = new GeneralContentPR()
                    {
                        Error = true,
                        Message = ex.InnerException.Message,
                        ListMaterialNumber = null
                    };
                    return Return;
                }
                else
                {
                    var Return = new GeneralContentPR()
                    {
                        Error = true,
                        Message = ex.Message,
                        ListMaterialNumber = null
                    };
                    return Return;
                }
            }
        }

    }

}
