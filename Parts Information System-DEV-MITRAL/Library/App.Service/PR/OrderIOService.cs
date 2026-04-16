using App.Data;
using App.Data.Domain;
using App.Data.Domain.PR;
using App.Data.DTO;
using App.Data.DTO.PR;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace App.Service.PR
{
    public class OrderIOService :PRContext
    { //Addel 20260209 Order IO 
        public GeneralContentPR GetOrderIO(int pageNumber, int pageSize, string searchQuery, string materialGroup)
        {
            try
                {
                string additionalFilter = "";
                if (!string.IsNullOrEmpty(materialGroup))
                {
                    switch (materialGroup)
                    {
                        case "N1206":
                            additionalFilter = " AND x.AUFNR LIKE '%G11%'";  
                            break;
                        case "N1207":
                            additionalFilter = " AND x.AUFNR LIKE '%G12%'";
                            break;
                        case "N1208":
                            additionalFilter = " AND x.AUFNR LIKE '%G13%'";
                            break;
                        case "N1209":
                            additionalFilter = " AND x.AUFNR LIKE '%G14%'";
                            break;
                        case "N1210":
                            additionalFilter = " AND x.AUFNR LIKE '%G21%'";
                            break;
                        case "N1211":
                            additionalFilter = " AND x.AUFNR LIKE '%G22%'";
                            break;
                        case "N1212":
                            additionalFilter = " AND x.AUFNR LIKE '%G33%'";
                            break;
                        case "N1213":
                            additionalFilter = " AND x.AUFNR LIKE '%G23%'";
                            break;
                        case "N1214":
                            additionalFilter = " AND x.AUFNR LIKE '%G24%'";
                            break;
                        case "N1215":
                            additionalFilter = " AND x.AUFNR LIKE '%G31%'";
                            break;
                    }
                }

                string sql = $@"
                SELECT
                    x.AUFNR as id,
                    x.AUFNR as text
                FROM BI_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[aufk] x
                WHERE (@search IS NULL OR x.AUFNR LIKE @search)
                {additionalFilter}
                ORDER BY x.AUFNR
                OFFSET @offset ROWS
                FETCH NEXT @pageSize ROWS ONLY;
                ";

                var Data = this.Database.SqlQuery<SelectOptionPrDTO>(
                    sql,
                    new SqlParameter("@search",
                        string.IsNullOrEmpty(searchQuery) ? (object)DBNull.Value : "%" + searchQuery + "%"),
                    new SqlParameter("@offset", SqlDbType.Int) { Value = (pageNumber - 1) * pageSize },
                    new SqlParameter("@pageSize", SqlDbType.Int) { Value = pageSize }
                ).ToList();
                
                var Return = new GeneralContentPR()
                {
                    Error=false,
                    Message="OK",
                    ListSelectOption = Data
                };
                return Return;
            }
            catch(Exception ex)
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
