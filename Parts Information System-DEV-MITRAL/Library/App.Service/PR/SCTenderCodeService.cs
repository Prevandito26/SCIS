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
//Tambah Tender Code
namespace App.Service.PR
{
    public class SCTenderCodeService :PRContext
    {
        public GeneralContentPR GetSCTenderCodeSelectOption(string plant, string serviceNumber, string purchasingOrganization, string sourceOfSupply)
        {
            try
            { //Perubahan asal data Tender Code 20260317
                string sql = @"
                SELECT 
                    x.ZREF AS id,
                    x.ZREF + ' - ' + CAST(x.KBETR AS VARCHAR(50)) + ' ' + x.KONWA AS text
                FROM (
                    SELECT DISTINCT 
                        xy.ZREF,
                        zz.KBETR,
                        zz.KONWA
                    FROM EDW_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[ZLDB_M_CND_EPROC] AS xy
                    INNER JOIN EDW_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[A097] AS xx
                        ON xy.LIFNR = xx.LIFNR
 	                    AND xy.ASNUM = xx.SRVPOS
 	                    AND xy.EKORG = xx.EKORG
	                    AND xy.DATAB = xx.DATAB
	                    AND xy.DATBI = xx.DATBI
                    INNER JOIN [Proc_PR_MM_SM].[dbo].[KONP] AS zz
                        ON xx.KNUMH = zz.KNUMH
                    WHERE (xx.SRVPOS = @serviceNumber)
                      AND (xx.EKORG = @purchasingOrganization)
                      AND (@sourceOfSupply IS NULL OR xy.LIFNR = @sourceOfSupply)
                      AND (xy.WERKS = @plant)
                      AND (xx.WERKS = @plant)
                      AND xx.EKORG IN ('1001', '1002')
                      AND xx.DATAB <= CAST(GETDATE() AS DATE)
                      AND xx.DATBI >= CAST(GETDATE() AS DATE)
                ) x
                ORDER BY x.ZREF;";

                var Data = this.Database.SqlQuery<SelectOptionPrDTO>(
                    sql,
                    new SqlParameter("@plant", plant),
                    new SqlParameter("@serviceNumber", serviceNumber),
                    new SqlParameter("@purchasingOrganization", purchasingOrganization),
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
