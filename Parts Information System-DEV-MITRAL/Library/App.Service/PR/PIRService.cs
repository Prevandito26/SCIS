using App.Data;
using App.Data.Domain;
using App.Data.Domain.PR;
using App.Data.DTO;
using App.Data.DTO.PR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.PR
{
    public class PIRService :PRContext
    {
        public GeneralContentPR GetPIRSelectOption(string materialNumber, string materialGroup, string purchasingOrganization, string sourceOfSupply)
        {
            try
            {
                //PIR 20260226
                string sql = @"
                SELECT 
                    x.INFNR AS id,
                    x.INFNR + ' - ' + CAST(x.KBETR AS VARCHAR(50)) + ' ' + x.KONWA AS text 
                FROM (
                    SELECT 
                        xy.INFNR,
                        zz.KBETR,
                        zz.KONWA
                    FROM BI_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[EINA] AS xy
                    INNER JOIN BI_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[A018] AS xx
                        ON xy.LIFNR = xx.LIFNR
                       AND xy.MATNR = xx.MATNR
                    INNER JOIN [Proc_PR_MM_SM].[dbo].[KONP] AS zz
                        ON xx.KNUMH = zz.KNUMH
                    WHERE xy.MATNR = @materialNumber
                      AND xx.EKORG = @purchasingOrganization
                      AND (@sourceOfSupply IS NULL OR xy.LIFNR = @sourceOfSupply)
                      AND xx.EKORG IN ('1001', '1002')
                      AND xx.DATAB <= CAST(GETDATE() AS DATE)
                      AND xx.DATBI >= CAST(GETDATE() AS DATE)
                ) x
                ORDER BY x.INFNR;";

                var Data = this.Database.SqlQuery<SelectOptionPrDTO>(
                    sql,
                    new SqlParameter("@materialNumber",
                        string.IsNullOrEmpty(materialNumber) ? (object)DBNull.Value : materialNumber),
                    new SqlParameter("@purchasingOrganization",
                        string.IsNullOrEmpty(purchasingOrganization) ? (object)DBNull.Value : purchasingOrganization),
                    new SqlParameter("@sourceOfSupply",
                        string.IsNullOrEmpty(sourceOfSupply) ? (object)DBNull.Value : sourceOfSupply)
                ).ToList();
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
