using App.Data;
using App.Data.BodyRequest;
using App.Data.Domain;
using App.Data.Domain.EMCS;
using App.Data.Domain.ESM;
using App.Data.Domain.GR;
using App.Data.Domain.HitRate;
using App.Data.Domain.MM;
using App.Data.Domain.PR;
using App.Data.DTO.GR;
using App.Framework;
using App.Service.Master;
using App.Service.PR;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Net.PeerToPeer;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;

namespace App.Service.GR
{
    public class GRService : GRContext
    {
        HelperAPIGR APIHelperGR = new HelperAPIGR();

        //    public GeneralContentGR GetPOHeader(string email, int start, int length, string[] columns, string searchValue, int draw)
        //    {
        //        try
        //        {
        //            // start zenitlaena 2601212214
        //            var query = @"
        //		Select Distinct PO.IdRequest,PO.IdPO, (
        //                            SELECT ISNULL(AVG(AveragePerItem), 0)
        //                            FROM (
        //                                SELECT 
        //                                    AVG(gt.PerformanceReview) AS AveragePerItem
        //                                FROM dbo.GRTr gt
        //                                WHERE gt.IdPO = PO.IdPO
        //                                  AND (gt.IsCancel IS NULL OR gt.IsCancel = '')
        //                                GROUP BY gt.IdItem
        //                            ) AS SubTable
        //                        ) AS PerformanceReview,PO.VendorName,PO.PO_Number,PO.PO_Date,Item.DeliveryDate,PO.Shipment
        //                        , CASE
        //				WHEN (select sum(QtyGR) from Proc_PR_MM_SM.dbo.GRTr where IdPO = PO.IdPO and GRNumberCancel is null) >= CAST(item.Qty as float) THEN 'X' -- complete			
        //				WHEN (select sum(QtyGR) from Proc_PR_MM_SM.dbo.GRTr where IdPO = item.IdPO and GRNumberCancel is null) < CAST(item.Qty as float) THEN 'partial' -- partial
        //				ELSE '' -- not yet
        //			END  AS IsGR

        //		FROM TempViewPO PO		
        //		INNER JOIN   POST_APPS.dbo.[TrItem] item ON po.PO_Number = item.PO_Number
        //                    LEFT JOIN 
        //                        EmployeeMaster em2 
        //                        ON PO.CreateBySAP = em2.SAP_USER_ID 
        //                        AND PO.RequestorSAP = 'IDOCADMIN'
        //		WHERE RequestorSAP  like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@Email) +'%'
        //                    AND po.PurchasingDocType in (Select PurchasingDocType From POST_APPS.dbo.PurchasingDoc Where IsActive = 1) 
        //	    AND CompanyCode = 1000 
        //	   AND PurchOrganization in (1001,1002)
        //	   AND VendorId IN (Select Code from POST_APPS.dbo.MtVendor WHERE IsActive = 1 AND AccountGroup in ('2LVE', '3FVE', '4IVE','9CAV','6OTV'))
        //	";

        //            // end zenitlaena 2601212213

        //            // If there's a search value, add a WHERE clause to filter the results
        //            if (!string.IsNullOrEmpty(searchValue))
        //            {
        //                // Construct the WHERE clause dynamically based on the columns and search value
        //                var whereClause = "";
        //                for (int i = 0; i < columns.Length; i++)
        //                {
        //                    // Append conditions for each searchable column
        //                    if (!string.IsNullOrEmpty(columns[i]))
        //                    {
        //                        if (columns[i] != "PerformanceReview")
        //                        {
        //                            if (!string.IsNullOrEmpty(whereClause))
        //                                whereClause += " OR ";

        //                            whereClause += $" PO.[{columns[i]}] LIKE @SearchValue";
        //                        }
        //                    }
        //                }

        //                query += $" AND ({whereClause})"; // Add the WHERE clause to the query
        //            }
        //            query += "ORDER BY PO.PO_date DESC";

        //            var parameters = new SqlParameter[]
        //            {
        //                new SqlParameter("@Email", email),
        //                new SqlParameter("@SearchValue", $"%{searchValue}%") // Use parameterized query to prevent SQL injection
        //};
        //            var Data = this.Database.SqlQuery<POHeaderDTO>(query, parameters).ToList();

        //            var pagedData = Data.Skip(start).Take(length).ToList();

        //            //// Execute the query to get the count of filtered records

        //            // Execute the query to get the total count of records in the table
        //            var totalCountQuery = @"SELECT COUNT(*) FROM dbo.TempViewPO PO WHERE RequestorSAP  like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@Email) +'%'";
        //            var totalCountParameters = new SqlParameter("@Email", email);
        //            var totalRecords = this.Database.SqlQuery<int>(totalCountQuery, totalCountParameters).Single();

        //            var Return = new GeneralContentGR()
        //            {
        //                Error = false,
        //                Message = "OK",
        //                ListDataPOHeader = pagedData,
        //                TotalRecords = totalRecords,
        //                TotalFilteredRecords = Data.Count()
        //            };
        //            return Return;
        //        }
        //        catch (Exception ex)
        //        {
        //            var Return = new GeneralContentGR()
        //            {
        //                Error = true,
        //                Message = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}",
        //                ListDataPOHeader = null
        //            };
        //            return Return;
        //        }
        //    }

        // optimasi
        public GeneralContentGR GetPOHeader(string email, int start, int length, string[] columns, string searchValue, int draw, string grFilter) // zenitlaena 260223
        {
            try
            {
                // optimasi
                var searchParam = string.IsNullOrWhiteSpace(searchValue) ? (object)DBNull.Value : $"%{searchValue}%";

                string businessFilters = @"
                    AND PO.CompanyCode = 1000
                    AND PO.PurchOrganization IN (1001, 1002)
                    AND PO.PurchasingDocType IN (SELECT PurchasingDocType FROM POST_APPS.dbo.PurchasingDoc WHERE IsActive=1)
                    AND PO.VendorId IN (SELECT Code FROM POST_APPS.dbo.MtVendor WHERE IsActive=1 AND AccountGroup IN ('2LVE','3FVE','4IVE','9CAV','6OTV'))";

                string grCondition = "";
                string grConditionCase = "";

                if (!string.IsNullOrEmpty(grFilter))
                {
                    if (grFilter == "X")
                    {
                        grCondition = "AND t.IsGR = 'X'";
                        grConditionCase = "AND cr.IsGR = 'X'";
                    }
                    else if (grFilter == "partial")
                    {
                        grCondition = "AND t.IsGR = 'partial'";
                        grConditionCase = "AND cr.IsGR = 'partial'";
                    }
                    else if (grFilter == "notyet")
                    {
                        grCondition = "AND (t.IsGR = '' OR t.IsGR IS NULL)";
                        grConditionCase = "AND (cr.IsGR = '' OR cr.IsGR IS NULL)";
                    }
                }

                var query = $@"
                    DECLARE @UserSAPID NVARCHAR(50) = (SELECT SAP_User_ID FROM EmployeeMaster WHERE Email = @Email);

                    WITH PerformanceData AS (
                        SELECT IdPO, ISNULL(AVG(AveragePerItem),0) AS AvgPerformance
                        FROM (
                            SELECT gt.IdPO, gt.IdItem, AVG(gt.PerformanceReview) AS AveragePerItem
                            FROM dbo.GRTr gt
                            WHERE (gt.IsCancel IS NULL OR gt.IsCancel = '')
                            GROUP BY gt.IdPO, gt.IdItem
                        ) SubTable
                        GROUP BY IdPO
                    ),
                    GRSummary AS (
                        SELECT IdPO, SUM(QtyGR) AS TotalQtyGR
                        FROM Proc_PR_MM_SM.dbo.GRTr
                        WHERE GRNumberCancel IS NULL
                        GROUP BY IdPO
                    ),
                    AllRelevantPOs AS (
                        SELECT IdPO FROM TempViewPO PO WHERE PO.RequestorSAP LIKE '%' + @UserSAPID + '%' {businessFilters}
                        UNION
                        SELECT PO.IdPO FROM TempViewPO PO
                        INNER JOIN Proc_PR_MM_SM.dbo.ViewPOItem vpi ON PO.PO_Number = vpi.PO_Number
                        INNER JOIN Proc_PR_MM_SM.dbo.PRHEADER prh ON vpi.PR_Number = prh.PRNumberSAP
                        WHERE prh.EUEmail = @Email {businessFilters}
                    ),
                    CombinedResult AS (
                        SELECT DISTINCT
                            PO.IdRequest, PO.IdPO, ISNULL(pd.AvgPerformance,0) AS PerformanceReview,
                            PO.VendorName, PO.PO_Number, PO.PO_Date, Item.DeliveryDate, PO.Shipment,
                            CASE 
                                WHEN gr.TotalQtyGR >= CAST(Item.Qty AS FLOAT) THEN 'X' -- complete
                                WHEN gr.TotalQtyGR < CAST(Item.Qty AS FLOAT) THEN 'partial' -- partial
                                ELSE '' -- not yet
                            END AS IsGR
                        FROM AllRelevantPOs arp
                        INNER JOIN TempViewPO PO ON arp.IdPO = PO.IdPO
                        INNER JOIN POST_APPS.dbo.TrItem Item ON PO.PO_Number = Item.PO_Number
                        LEFT JOIN EmployeeMaster em2 
                            ON PO.CreateBySAP = em2.SAP_USER_ID 
                            AND PO.RequestorSAP = 'IDOCADMIN'
                        LEFT JOIN PerformanceData pd ON pd.IdPO = PO.IdPO
                        LEFT JOIN GRSummary gr ON gr.IdPO = PO.IdPO
                    )
   
                    SELECT t.IdRequest,t.IdPO,t.PerformanceReview,t.VendorName,t.PO_Number,t.PO_Date,t.DeliveryDate,t.Shipment,t.IsGR,t.TotalRecords,t.TotalFilteredRecords
                           FROM(
                               SELECT cr.IdRequest, cr.IdPO, cr.PerformanceReview, cr.VendorName, cr.PO_Number, cr.PO_Date, cr.DeliveryDate, cr.Shipment, cr.IsGR,
                                   COUNT(*) OVER() AS TotalRecords,
                                   COUNT(CASE WHEN((@SearchValue IS NULL
                                                  OR cr.VendorName LIKE @SearchValue
                                                  OR cr.PO_Number LIKE @SearchValue
                                                  OR CONVERT(VARCHAR(10), cr.PO_Date, 120) LIKE @SearchValue
                                                  OR CONVERT(VARCHAR(10), cr.DeliveryDate, 120) LIKE @SearchValue
                                                  OR Shipment LIKE @SearchValue) 
                                                  {grConditionCase})
                               THEN 1 END) OVER() AS TotalFilteredRecords
                               FROM CombinedResult cr
                           ) t
                           WHERE(@SearchValue IS NULL
                                  OR t.VendorName LIKE @SearchValue
                                  OR t.PO_Number LIKE @SearchValue
                                  OR CONVERT(VARCHAR(10), t.PO_Date, 120) LIKE @SearchValue
                                  OR CONVERT(VARCHAR(10), t.DeliveryDate, 120) LIKE @SearchValue
                                  OR t.Shipment LIKE @SearchValue)
                           {grCondition}
                           ORDER BY CASE WHEN t.IsGR = '' OR t.IsGR IS NULL THEN 0 ELSE 1 END ASC,
                                    t.PO_Date DESC
                           OFFSET @Start ROWS FETCH NEXT @Length ROWS ONLY; ";

                var parameters = new[]
                 {
                    new SqlParameter("@Email", email),
                    new SqlParameter("@SearchValue", searchParam),
                    new SqlParameter("@Start", start),
                    new SqlParameter("@Length", length)
                };

                var data = this.Database.SqlQuery<POHeaderDTO>(query, parameters).ToList();

                int totalRecords = data.Any() ? data.First().TotalRecords : 0;
                int totalFilteredRecords = data.Any() ? data.First().TotalFilteredRecords : 0;

                return new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    ListDataPOHeader = data,
                    TotalRecords = totalRecords,
                    TotalFilteredRecords = totalFilteredRecords
                };
            }
            catch (Exception ex)
            {
                return new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListDataPOHeader = null
                };
            }
        }

        // start zenitlaena 2622011618
        public GeneralContentGR GetPOItem(string IdPO, string IdRequest, string PONumber, string Email)
        {
            try
            {
                var Data = this.Database.SqlQuery<POItemDTO>(@"
				    SELECT ti.Id, 
                        ti.IdRequest, 
                        ti.IdPO,
                        ti.IdPR,
                        ti.Id AS IdItem,
                        ti.PO_Number,
                        ti.PR_Number,
                        ti.POItem,
                        ti.PRItem,
                        ti.ItemDescription,
                        ti.Qty,
                        ti.UoM,
                        ti.Currency,
                        ti.PricePerUom,
                        ti.SubTotal,
                        ti.Destination,
                        ti.[User],
                        ti.Position,
                        ti.[Status],
                        ti.DeliveryDate,
                        ti.DeliveryType,
                        ti.ETD,
                        ti.ATD,
                        ti.ATA,
                        ti.ETA,
                        ti.Notes,
                        ti.InvoiceNo,
                        ti.InvoiceDate,
                        ti.InvPostingDate,
                        ti.GRNo,
                        ti.GRDate,
                        ti.GRPostingDate,
                        ti.CreatedBy,
                        ti.CreatedOn,
                        ti.UpdatedBy,
                        ti.UpdatedOn,
                        ti.IsDeleted,
                        ti.IsActive,
                        ti.BranchOrderEmail,
                        ti.IsPartial,
                        ti.QtyPartialId,
                        ti.isDeleteSAP,
                        ti.Freetax,
                        (
                            SELECT COUNT(*) 
                            FROM [POST_APPS].dbo.TrRequestAttachment tra
                            WHERE tra.ItemID = ti.Id AND CodeAttachment = 'BAST' AND IsActive = 1
                        ) AS TotalBAST,
                        CASE
		                    WHEN (SELECT TOP 1 CASE WHEN PSTYP = 9 THEN 'D' WHEN PSTYP = 0 THEN '' ELSE NULL END FROM POST_APPS.dbo.STG_EKPO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination) = ''
		                    THEN (SELECT TOP 1 MENGE FROM POST_APPS.dbo.STG_EKPO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination)
		                    WHEN (SELECT TOP 1 CASE WHEN PSTYP = 9 THEN 'D' WHEN PSTYP = 0 THEN '' ELSE NULL END FROM POST_APPS.dbo.STG_EKPO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination) = 'D'
		                    THEN (SELECT TOP 1 CAST(MENGE as float) FROM POST_APPS.dbo.STG_ESLL WHERE PACKNO IN (SELECT TOP 1 SUB_PACKNO FROM POST_APPS.dbo.STG_EKPO JOIN POST_APPS.dbo.STG_ESLL ON STG_EKPO.PACKNO = STG_ESLL.PACKNO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination))
		                    ELSE 0.0
	                    END AS QtySAP,
                        (SELECT TOP 1 CAST(MENGE as float) FROM POST_APPS.dbo.STG_ESLL WHERE PACKNO IN (SELECT TOP 1 SUB_PACKNO FROM POST_APPS.dbo.STG_EKPO JOIN POST_APPS.dbo.STG_ESLL ON STG_EKPO.PACKNO = STG_ESLL.PACKNO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination)) AS QtyService,
                        (SELECT TOP 1 VendorName FROM TempViewPO WHERE IdPO = ti.IdPO) AS VendorName,
                        (SELECT TOP 1 CASE WHEN PSTYP = 9 THEN 'D' WHEN PSTYP = 0 THEN '' ELSE NULL END FROM POST_APPS.dbo.STG_EKPO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination) AS POType,
                        (SELECT TOP 1 PurchasingDocType FROM TempViewPO WHERE IdPO = ti.IdPO) AS PurchasingDocType,                     
                        ( SELECT ISNULL(
							STUFF(
									(
										SELECT '; ' + ISNULL(ERNAM ,'') +'-' + (SELECT Employee_Name from EmployeeMaster WHERE SAP_User_ID =ERNAM)  FROM POST_APPS.dbo.FN_SAPEBAN_GET()
										WHERE banfn = ti.PR_Number AND bnfpo = ti.PRItem FOR XML PATH('') 
									), 1, 1, ''
								)
						, '') ) as Requestor,
                        (
                            SELECT ISNULL(SUM(QtyGR), 0)
                            FROM dbo.GRTr g2 
                            WHERE ti.Id = g2.IdItem AND (g2.IsCancel IS NULL OR g2.IsCancel = '')
                        ) AS QtyGR,
                        (
                            SELECT ISNULL(SUM(QtyGR), 0)
                            FROM dbo.GRTr g2 
                            WHERE ti.Id = g2.IdItem AND g2.IsCancel = 'X'
                        ) AS QtyGRCancel,
                         isnull((Select sum(WRBTR) from POST_APPS.dbo.STG_EKBE_DELTA WHERE EBELN = ti.PO_number AND EBELP = ti.POItem AND (BEWTP = 'D' OR BWART = 101)),0) TotalPrice,
                        (
                            CASE 
                                WHEN (SELECT TOP 1 CASE WHEN PSTYP = 9 THEN 'D' WHEN PSTYP = 0 THEN '' ELSE NULL END FROM POST_APPS.dbo.STG_EKPO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination) = ''
                                THEN (
                                    SELECT ((ISNULL(SUM(QtyGR), 0) / (SELECT TOP 1 MENGE FROM POST_APPS.dbo.STG_EKPO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination)) * 100)
                                    FROM dbo.GRTr g2 
                                    WHERE ti.Id = g2.IdItem AND (g2.IsCancel IS NULL OR g2.IsCancel = '')
                                )
                                WHEN (SELECT TOP 1 CASE WHEN PSTYP = 9 THEN 'D' WHEN PSTYP = 0 THEN '' ELSE NULL END FROM POST_APPS.dbo.STG_EKPO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination) = 'D'
                                THEN (
                                    SELECT ((ISNULL(SUM(QtyGR), 0) / (SELECT TOP 1 CAST(MENGE as float) FROM POST_APPS.dbo.STG_ESLL WHERE PACKNO IN (SELECT TOP 1 SUB_PACKNO FROM POST_APPS.dbo.STG_EKPO JOIN POST_APPS.dbo.STG_ESLL ON STG_EKPO.PACKNO = STG_ESLL.PACKNO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination))) * 100)
                                    FROM dbo.GRTr g2 
                                    WHERE ti.Id = g2.IdItem AND (g2.IsCancel IS NULL OR g2.IsCancel = '')
                                )
                            END
                        ) AS Percentage,
                        (
                            SELECT ISNULL(AVG(g2.PerformanceReview), 0)
                            FROM dbo.GRTr g2 
                            WHERE ti.Id = g2.IdItem AND (g2.IsCancel IS NULL OR g2.IsCancel = '')
                        ) AS Performance,
                        (SELECT TOP 1 MATNR FROM POST_APPS.dbo.STG_EKPO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination) AS MATNR,
                        (SELECT TOP 1 SRVPOS FROM POST_APPS.dbo.STG_ESLL WHERE PACKNO IN (SELECT TOP 1 SUB_PACKNO FROM POST_APPS.dbo.STG_EKPO JOIN POST_APPS.dbo.STG_ESLL ON STG_EKPO.PACKNO = STG_ESLL.PACKNO WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND WERKS = ti.Destination)) AS SRVPOS,
                        (SELECT TOP 1 ISNULL(VBELN, '') FROM POST_APPS.dbo.STG_EKES WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND EBTYP = 'LA') AS InBoundNumber,
                        (SELECT TOP 1 ISNULL(VBELP, '') FROM POST_APPS.dbo.STG_EKES WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) AND EBELP = ti.POItem AND EBTYP = 'LA') AS InboundItem,
                         CASE
								WHEN (select sum(QtyGR) from Proc_PR_MM_SM.dbo.GRTr where IdRequest = ti.IdRequest and GRNumberCancel is null) >= CAST(ti.Qty as float) THEN 'X' -- complete			
				                WHEN (select sum(QtyGR) from Proc_PR_MM_SM.dbo.GRTr where IdRequest = ti.IdRequest and GRNumberCancel is null) < CAST(ti.Qty as float) THEN 'partial' -- partial
								ELSE '' -- not yet
							END  AS IsGR 
                    FROM dbo.ViewPOItem ti
                    INNER JOIN dbo.PRHeader ph ON ti.PR_Number = ph.PrNumberSAP
                    WHERE ti.IdRequest = @p0 AND ti.IdPO = @p1 AND ti.PO_Number = @p2 AND ph.EUEmail = @p3
                        AND (
                            CASE 
                                WHEN (
                                    SELECT TOP 1 
                                        CASE 
                                            WHEN PSTYP = 9 THEN 'D' 
                                            WHEN PSTYP = 0 THEN '' 
                                            ELSE NULL 
                                        END 
                                    FROM POST_APPS.dbo.STG_EKPO 
                                    WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) 
                                        AND EBELP = ti.POItem 
                                        AND WERKS = ti.Destination
                                ) = 'D' THEN 
                                    CASE WHEN
                                    (
                                        SELECT TOP 1 DEL 
                                        FROM POST_APPS.dbo.STG_ESLL 
                                        WHERE PACKNO IN (
                                                SELECT TOP 1 SUB_PACKNO 
                                                FROM POST_APPS.dbo.STG_EKPO 
                                                JOIN POST_APPS.dbo.STG_ESLL 
                                                ON STG_EKPO.PACKNO = STG_ESLL.PACKNO 
                                                WHERE EBELN = CAST(ti.PO_Number AS VARCHAR) 
                                                    AND EBELP = ti.POItem 
                                                    AND WERKS = ti.Destination
                                            )
                                    ) != 'X'
                                    THEN 1
                                    ELSE 0
                                    END
                                ELSE 1 -- Adjust this part based on your actual condition if necessary
                            END
                        ) = 1
                    GROUP BY 
                        ti.Id,  
                        ti.IdRequest, 
                        ti.IdPO,
                        ti.IdPR,
                        ti.PO_Number,
                        ti.PR_Number,
                        ti.POItem,
                        ti.PRItem,
                        ti.ItemDescription,
                        ti.Qty,
                        ti.UoM,
                        ti.Currency,
                        ti.PricePerUom,
                        ti.SubTotal,
                        ti.Destination,
                        ti.[User],
                        ti.Position,
                        ti.[Status],
                        ti.DeliveryDate,
                        ti.DeliveryType,
                        ti.ETD,
                        ti.ATD,
                        ti.ATA,
                        ti.ETA,
                        ti.Notes,
                        ti.InvoiceNo,
                        ti.InvoiceDate,
                        ti.InvPostingDate,
                        ti.GRNo,
                        ti.GRDate,
                        ti.GRPostingDate,
                        ti.CreatedBy,
                        ti.CreatedOn,
                        ti.UpdatedBy,
                        ti.UpdatedOn,
                        ti.IsDeleted,
                        ti.IsActive,
                        ti.BranchOrderEmail,
                        ti.IsPartial,
                        ti.QtyPartialId,
                        ti.isDeleteSAP,
                        ti.Freetax	
                    ORDER BY ti.Id
                ", IdRequest, IdPO, PONumber, Email)
                    .ToList();
                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    ListDataPOItem = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListDataPOItem = null
                };
                return Return;
            }
        }
        // end zenitlaena 2622011618

        public GeneralContentGR GetPOItemByItem(string IdItem)
        {
            try
            {
                int[] arrayIdItems;

                if (IdItem != "\"\"" && IdItem != "null")
                {
                    // Replace the escaped quotes to avoid issues with deserialization
                    IdItem = IdItem.Replace("\\\"", "\"");

                    // Deserialize the JSON string to an array
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    arrayIdItems = serializer.Deserialize<int[]>(IdItem);

                }
                else
                {
                    arrayIdItems = new int[0];
                }

                // Convert the array of integers to a comma-separated string
                string idItemsString = string.Join(",", arrayIdItems);

                // Define your query as a string
                string sqlQuery = @"
                    SELECT 
                        g.IdPO,
                        g.IdPR,
                        g.IdRequest,
                        g.Id AS IdItem,
                        g.PO_Number,
                        g.POItem,
                        CASE 
                            WHEN se.PSTYP = 9 THEN se3.EXTROW
                            ELSE NULL
                        END AS LineItem, 
                        CASE 
                            WHEN se.PSTYP = 9 THEN 'D'
                            ELSE ''
                        END AS POType,
                        CASE 
                            WHEN se.PSTYP = 9 THEN se3.SRVPOS
                            ELSE NULL
                        END AS SRVPOS, 
                        CASE 
                            WHEN se.PSTYP = 0 THEN se.MATNR
                            ELSE NULL
                        END AS MATNR, 
                        CASE 
                            WHEN se.PSTYP = 9 THEN pn.ASKTX
                            WHEN se.PSTYP = 0 THEN (SELECT TOP (1) MAKTX FROM PRMaterialNumber pn WHERE pn.MATNR = se.MATNR)
                            ELSE NULL
                        END AS ItemDescription, 
                        CASE 
                            WHEN se.PSTYP = 9 THEN TRY_CAST(se3.MENGE AS float)
                            WHEN se.PSTYP = 0 THEN TRY_CAST(se.MENGE AS float)
                            ELSE NULL
                        END AS Qty, 
                        CASE 
                            WHEN se.PSTYP = 9 THEN se3.MEINS
                            WHEN se.PSTYP = 0 THEN g.UoM
                        END AS UoM, 
                        (
                            SELECT ISNULL(SUM(QtyGR), 0)
                            FROM dbo.GRTr g2 
                            WHERE g.Id = g2.IdItem AND (g2.IsCancel IS NULL OR g2.IsCancel = '')
                        ) AS ACT_Qty,
                       CASE 
                            WHEN se.PSTYP = 9 THEN se3.BRTWR
                            WHEN se.PSTYP = 0 THEN (TRY_CAST(g.PricePerUom AS float) * TRY_CAST(g.Qty AS float))
                            ELSE NULL
                        END AS GrossPrice,
                        g.Currency,
                        (SELECT TOP 1 ISNULL(VBELN, '') FROM POST_APPS.dbo.STG_EKES WHERE EBELN = CAST(g.PO_Number AS VARCHAR) AND EBELP = g.POItem AND EBTYP = 'LA') AS InBoundNumber,
                        (SELECT TOP 1 ISNULL(VBELP, '') FROM POST_APPS.dbo.STG_EKES WHERE EBELN = CAST(g.PO_Number AS VARCHAR) AND EBELP = g.POItem AND EBTYP = 'LA') AS InboundItem,
                        (SELECT TOP 1 PurchasingDocType FROM TempViewPO po WHERE g.IdPO = po.IdPO) AS PurchasingDocType
                    FROM 
                        dbo.ViewPOItem g
                    LEFT JOIN POST_APPS.dbo.STG_EKPO se ON g.PO_Number = se.EBELN AND g.POItem = se.EBELP
                    OUTER APPLY (
                        SELECT DISTINCT STG_ESLL.EXTROW, STG_ESLL.DEL, STG_ESLL.SRVPOS, STG_ESLL.MENGE, STG_ESLL.MEINS, STG_ESLL.ACT_MENGE, STG_ESLL.BRTWR, STG_ESLL.MATKL
                        FROM POST_APPS.dbo.STG_ESLL 
                        WHERE PACKNO IN (
                            SELECT TOP 1 SUB_PACKNO 
                            FROM POST_APPS.dbo.STG_EKPO 
                            JOIN POST_APPS.dbo.STG_ESLL ON STG_EKPO.PACKNO = STG_ESLL.PACKNO 
                            WHERE EBELN = g.PO_Number AND EBELP = g.POItem
                        )
                        AND DEL != 'X'
                    ) AS se3
                    LEFT JOIN dbo.PRServiceNumber pn ON se3.SRVPOS = pn.ASNUM
                    WHERE g.Id IN ({0})
                    ORDER BY IdItem";

                // Format the query with the actual parameter
                string formattedQuery = string.Format(sqlQuery, idItemsString);

                // Print the raw SQL query
                Console.WriteLine(formattedQuery);

                // Assuming idItemsString is a valid variable in your context
                var Data = this.Database.SqlQuery<ItemToReviewDTO>(formattedQuery).ToList();


                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    ListItemToReviewDTO = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListDataPOItem = null
                };
                return Return;
            }
        }

        public GeneralResponsesHelperAPIGR CreateGR(RequestGR Entity)
        {
            try
            {
                var PayloadSAP = new PayloadGR()
                {
                    HEADER_NOTE = Entity.DeliveryNote,
                    MATERIAL_DOC = "",
                    ENTRYSHEET_NUMB = "",
                    DATA_PO = GetDataPO(Entity.Items),
                    DATA_ENTRYSHEET = GetDataEntrysheet(Entity.Items)
                };

                var CreateGRSAP = APIHelperGR.SAPConnectionGR(PayloadSAP);
                var serializedPayloadSAP = JsonConvert.SerializeObject(PayloadSAP);

                if (CreateGRSAP == null || CreateGRSAP.DataAPI == null)
                {
                    return new GeneralResponsesHelperAPIGR()
                    {
                        Code = 500,
                        Reason = "SAP does not provide returns",
                        DataAPI = null,
                        Payload = serializedPayloadSAP
                    };
                }

                if (CreateGRSAP.DataAPI.MESSAGE_TYPE == "Error")
                {
                    string sapErrorMessage = CreateGRSAP.DataAPI.MESSAGE_TEXT;

                    if (string.IsNullOrEmpty(sapErrorMessage))
                    {
                        sapErrorMessage = "Message Text SAP is null";
                    }

                    return new GeneralResponsesHelperAPIGR()
                    {
                        Code = 500,
                        Reason = sapErrorMessage,
                        DataAPI = null,
                        Payload = serializedPayloadSAP,
                    };

                }
                else if (CreateGRSAP.DataAPI.MESSAGE_TYPE == "Success")
                {

                    foreach (var item in Entity.Items)
                    {
                        if (string.IsNullOrEmpty(item.POType))
                        {
                            var performance = 0.0;
                            if (item.SHE != 0)
                            {
                                performance = ((item.Quality * 0.35) + (item.Delivery * 0.25) + (item.PriceCompetitiveness * 0.1) + (item.VendorResponseTime * 0.1) + (item.SafetyCompliance * 0.2));
                            }
                            else
                            {
                                performance = ((item.Quality * 0.35) + (item.Delivery * 0.3) + (item.PriceCompetitiveness * 0.2) + (item.VendorResponseTime * 0.15));
                            }
                            var grItem = new GRTrDB
                            {
                                IdPO = item.IdPO,
                                IdRequest = item.IdRequest,
                                IdItem = item.IdItem,
                                IdPR = item.IdPR,
                                GRNumber = (string.IsNullOrEmpty(item.POType) ? CreateGRSAP.DataAPI.GR_NUMBER.ToString() : CreateGRSAP.DataAPI.ENTRYSHEET_NUMBER.ToString()),
                                DeliveryNote = Entity.DeliveryNote,
                                DocDate = Convert.ToDateTime(Entity.DocDate),
                                POItem = item.PO_Item,
                                QtyGR = item.Qty,
                                SHE = item.SHE != 0,
                                Quality = item.Quality,
                                Delivery = item.Delivery,
                                PriceCompetitiveness = item.PriceCompetitiveness,
                                VendorResponseTime = item.VendorResponseTime,
                                SafetyComplance = item.SafetyCompliance,
                                SerialNumber = item.SerialNumber,
                                PerformanceReview = performance,
                                CreatedAt = DateTime.Now,
                            };
                            this.GRPOTrDBs.Add(grItem);
                            this.SaveChanges();
                        }
                        else
                        {
                            foreach (var it in item.Item)
                            {
                                var performance = 0.0;
                                if (it.SHE != 0)
                                {
                                    performance = ((it.Quality * 0.35) + (it.Delivery * 0.25) + (it.PriceCompetitiveness * 0.1) + (it.VendorResponseTime * 0.1) + (it.SafetyCompliance * 0.2));
                                }
                                else
                                {
                                    performance = ((it.Quality * 0.35) + (it.Delivery * 0.3) + (it.PriceCompetitiveness * 0.2) + (it.VendorResponseTime * 0.15));
                                }
                                var grItem = new GRTrDB
                                {
                                    IdPO = item.IdPO,
                                    IdRequest = item.IdRequest,
                                    IdItem = item.IdItem,
                                    IdPR = item.IdPR,
                                    GRNumber = (string.IsNullOrEmpty(item.POType) ? CreateGRSAP.DataAPI.GR_NUMBER.ToString() : CreateGRSAP.DataAPI.ENTRYSHEET_NUMBER.ToString()),
                                    DeliveryNote = Entity.DeliveryNote,
                                    DocDate = Convert.ToDateTime(Entity.DocDate),
                                    POItem = item.PO_Item,
                                    QtyGR = it.Qty,
                                    SHE = it.SHE != 0,
                                    Quality = it.Quality,
                                    Delivery = it.Delivery,
                                    PriceCompetitiveness = it.PriceCompetitiveness,
                                    VendorResponseTime = it.VendorResponseTime,
                                    SafetyComplance = it.SafetyCompliance,
                                    SerialNumber = it.SerialNumber,
                                    PerformanceReview = performance,
                                    CreatedAt = DateTime.Now,
                                    LineItem = it.LineItem
                                };
                                this.GRPOTrDBs.Add(grItem);
                                this.SaveChanges();
                            }
                        }

                    }

                }

                return new GeneralResponsesHelperAPIGR()
                {
                    Code = 200,
                    Reason = "GR/SA successfully created : " + (!string.IsNullOrEmpty(CreateGRSAP.DataAPI.GR_NUMBER) ? CreateGRSAP.DataAPI.GR_NUMBER.ToString() : CreateGRSAP.DataAPI.ENTRYSHEET_NUMBER.ToString()),
                    DataAPI = null,
                    Payload = null,
                };
            }
            catch (Exception ex)
            {
                return new GeneralResponsesHelperAPIGR()
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"
                };
            }
        }

        private List<DataPO> GetDataPO(List<ItemGR> Items)
        {
            var item = Items.Select(x => new DataPO
            {
                PO_NUMBER = x.poNumber,
                PO_ITEM = x.PO_Item,
                INBOUND_NUMBER = x.InboundNumber ?? "",
                INBOUND_ITEM = x.InboundItem ?? "",
                MATERIAL = (string.IsNullOrEmpty(x.POType) ? x.MaterialNumber : ""),
                QTY = (string.IsNullOrEmpty(x.POType) ? x.Qty.ToString() : ""),
                UOM = x.Uom,
                SERIAL_NUMBER = x.SerialNumber ?? ""
            }).ToList();

            return item;
        }

        private List<DataEntrysheet> GetDataEntrysheet(List<ItemGR> Items)
        {
            var item = new List<DataEntrysheet>();

            foreach (var itemGR in Items)
            {
                if (!string.IsNullOrEmpty(itemGR.POType))
                {
                    //var dt = itemGR.Item.Where(v => v.ServiceNumber != null && v.ServiceNumber.Contains('D')).ToList();

                    var dataEntrySheetList = itemGR.Item.Select(x => new DataEntrysheet
                    {
                        PO_ITEM = itemGR.PO_Item,
                        SERVICE_NUMBER = x.ServiceNumber,
                        QTY = x.Qty.ToString()
                    }).ToList();

                    item.AddRange(dataEntrySheetList);

                }
            }

            return item;
        }

        public GeneralContentGR GetGrTr(string IdItem)
        {
            try
            {
                //           var Data = this.Database.SqlQuery<GRTrDTO>(@"
                //SELECT tr.*, pi.PricePerUom 
                //FROM dbo.GRTr tr
                //LEFT JOIN dbo.ViewPOItem pi ON tr.IdItem = pi.Id
                //WHERE tr.IdItem = @p0", IdItem)

                // start zenitlaena 260311
                // update kolom ShortText
                var Data = this.Database.SqlQuery<GRTrDTO>(@"
                SELECT tr.*, pi.PricePerUom,
                    CASE 
                        WHEN tpo.Shipment = 'SERVICE' THEN essr.TXZ01
                        ELSE mkpf.BKTXT
                    END AS ShortText
                FROM dbo.GRTr tr
                LEFT JOIN dbo.ViewPOItem pi ON tr.IdItem = pi.Id
                LEFT JOIN Proc_PR_MM_SM.dbo.TempViewPO tpo 
                    ON pi.PO_Number = tpo.PO_Number
                LEFT JOIN EDW_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[MKPF] mkpf
                    ON tr.GRNumber = mkpf.MBLNR
                LEFT JOIN EDW_PROD.[EDW_STG_SAP_ECC_DAILY].[dbo].[ESSR] essr 
                    ON pi.PO_Number = essr.EBELN
                    AND pi.POItem = essr.EBELP
                    AND tr.GRNumber = essr.LBLNI
                WHERE tr.IdItem = @p0", IdItem)
                .ToList();
                // end zenitlaena 260311

                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    ListDataGRTr = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListDataGRTr = null
                };
                return Return;
            }
        }

        public GeneralResponsesHelperAPIGR CancelGR(string Id, string IdItem)
        {
            try
            {
                long IdGR = Convert.ToInt64(Id.ToString());
                var grData = GRPOTrDBs.Where(x => x.Id.Equals(IdGR)).ToList();
                var itemData = this.Database.SqlQuery<POItemDTO>(@"
					SELECT *
					FROM dbo.ViewPOItem ti
					WHERE ti.Id = @p0", IdItem)
                    .ToList();

                var PayloadSAP = new PayloadGR()
                {
                    HEADER_NOTE = "",
                    MATERIAL_DOC = (string.IsNullOrEmpty(itemData[0].POType) ? grData[0].GRNumber : ""),
                    ENTRYSHEET_NUMB = (!string.IsNullOrEmpty(itemData[0].POType) ? grData[0].GRNumber : ""),
                    DATA_PO = GetDataPO(new List<ItemGR>()),
                    DATA_ENTRYSHEET = GetDataEntrysheet(new List<ItemGR>())
                };

                var CreateGRSAP = APIHelperGR.SAPConnectionGR(PayloadSAP);
                var serializedPayloadSAP = JsonConvert.SerializeObject(PayloadSAP);

                if (CreateGRSAP == null || CreateGRSAP.DataAPI == null)
                {
                    return new GeneralResponsesHelperAPIGR()
                    {
                        Code = 500,
                        Reason = "SAP does not provide returns",
                        DataAPI = null,
                        Payload = serializedPayloadSAP
                    };
                }

                if (CreateGRSAP.DataAPI.MESSAGE_TYPE == "Error")
                {
                    string sapErrorMessage = CreateGRSAP.DataAPI.MESSAGE_TEXT;

                    if (string.IsNullOrEmpty(sapErrorMessage))
                    {
                        sapErrorMessage = "Message Text SAP is null";
                    }

                    return new GeneralResponsesHelperAPIGR()
                    {
                        Code = 500,
                        Reason = sapErrorMessage,
                        DataAPI = null,
                        Payload = serializedPayloadSAP
                    };

                }
                else if (CreateGRSAP.DataAPI.MESSAGE_TYPE == "Success")
                {
                    if (!string.IsNullOrEmpty(CreateGRSAP.DataAPI.GR_NUMBER))
                    {
                        this.Database.ExecuteSqlCommand(
                            "UPDATE [dbo].[GRTr] SET IsCancel = 'X', GRNumberCancel = @p1, CanceledAt = @p2 WHERE GRNumber = @p0",
                            grData[0].GRNumber,
                            CreateGRSAP.DataAPI.GR_NUMBER.ToString(),
                            DateTime.Now
                        );
                    }
                    else
                    {
                        this.Database.ExecuteSqlCommand(
                            "UPDATE [dbo].[GRTr] SET IsCancel = 'X', CanceledAt = @p1 WHERE GRNumber = @p0",
                            grData[0].GRNumber,
                            DateTime.Now
                        );
                    }
                }

                var reason = "";

                if (!string.IsNullOrEmpty(CreateGRSAP.DataAPI.GR_NUMBER))
                {
                    reason = "GR/SA has been deleted with No. " + CreateGRSAP.DataAPI.GR_NUMBER.ToString();
                }
                else
                {
                    reason = "GR/SA has been deleted";
                }


                return new GeneralResponsesHelperAPIGR()
                {
                    Code = 200,
                    Reason = reason,
                    DataAPI = null,
                    Payload = null,
                };
            }
            catch (Exception ex)
            {
                return new GeneralResponsesHelperAPIGR()
                {
                    Code = 500,
                    Reason = $"{ex.Message} | InnerException: {ex.InnerException} | StackTrace: {ex.StackTrace}"
                };
            }
        }

        // START zenitlaena
        public GeneralContentGR GetDetailEmployePR2(string email)
        {
            try
            {
                var user = GREMPloyeeMasters
                    .Where(x => x.Email.ToLower() == email.ToLower())
                    .Select(x => new GREGRUserDTO
                    {
                        SAP_USER_ID = x.SAP_USER_ID,
                        Employee_Name = x.Employee_Name
                    })
                    .FirstOrDefault();

                if (user == null)
                {
                    return new GeneralContentGR
                    {
                        Error = true,
                        Message = "User not found",
                        ListEGRUser = null
                    };
                }

                return new GeneralContentGR
                {
                    Error = false,
                    Message = "OK",
                    ListEGRUser = new List<GREGRUserDTO> { user }
                };
            }
            catch (Exception ex)
            {
                return new GeneralContentGR
                {
                    Error = true,
                    Message = ex.Message,
                    ListEGRUser = null
                };
            }
        }
        // END

        public GeneralContentGR GetUserDetailForViewReport(string Email)
        {
            try
            {
                bool IsAdmin = false;
                UserDetailForViewReport Data = new UserDetailForViewReport();

                var emp = GREMPloyeeMasters.Where(p => p.Email == Email).FirstOrDefault();
                if (emp != null)
                {
                    Data.Name = emp.Employee_Name;
                    Data.BusinessAreaId = emp.Business_Area;
                    Data.BusinessAreaDesc = emp.Business_Area_Desc;
                    Data.Email = emp.Email;

                    var empAddInf = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();

                    if (empAddInf != null)
                    {
                        Data.PlantId = empAddInf.PlantId;
                        var plantDet = Plants.Where(p => p.WERKS.Trim() == Data.PlantId).FirstOrDefault();

                        if (plantDet != null)
                            Data.PlantDesc = plantDet.NAME1;
                    }
                }

                string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
                List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .ToList();
                if (AdminList.Count > 0)
                    IsAdmin = AdminList.Contains(Email);

                if (IsAdmin)
                {
                    Data.Role = "Admin";
                }
                else if (string.IsNullOrEmpty(Data.PlantId))
                {
                    Data.Role = "Branch Manager";
                }
                else
                {
                    Data.Role = "Requestor";
                }

                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    UserDetailForViewReport = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListDataGRTr = null
                };
                return Return;
            }
        }

        //public GeneralContentGR GetCardReport(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        if (bsAreas == "null")
        //            bsAreas = null;
        //        if (plantIds == "null")
        //            plantIds = null;

        //        string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //        bool IsAdmin = false;
        //        string UserPlant = string.Empty;

        //        List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                        .Select(s => s.Trim())
        //                        .ToList();

        //        if (AdminList.Count > 0)
        //        {
        //            IsAdmin = AdminList.Contains(email);
        //        }

        //        var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
        //        if (emp != null)
        //        {
        //            var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
        //            if (EmpPlant != null)
        //            {
        //                UserPlant = EmpPlant.PlantId;

        //                //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
        //                //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
        //            }
        //        }

        //        var query = @"
        //                    CREATE TABLE #ListBsArea (BsArea VARCHAR(4));
        //                    CREATE TABLE #ListPlant (PlantId VARCHAR(4));
        //                    ";

        //        //make bsArea & PlantIds to List
        //        List<string> bsAreaList = new List<string>();
        //        if (!string.IsNullOrWhiteSpace(bsAreas))
        //        {
        //            bsAreaList = bsAreas.Split(',').ToList();
        //        }

        //        List<string> plantIdList = new List<string>();
        //        if (!string.IsNullOrWhiteSpace(plantIds))
        //        {
        //            plantIdList = plantIds.Split(',').ToList();
        //        }

        //        foreach (var area in bsAreaList)
        //        {
        //            query += @" 
        //                    INSERT INTO #ListBsArea VALUES ('" + area.Trim().Substring(0, 4) + "')";
        //        }

        //        foreach (var plant in plantIdList)
        //        {
        //            query += @" 
        //                    INSERT INTO #ListPlant VALUES ('" + plant.Trim().Substring(0, 4) + "')";
        //        }

        //        query += @" 
        //                SELECT DISTINCT vpi.* 
        //             INTO #PO
        //             FROM TempViewPO vp 
        //            -- LEFT JOIN dbo.EmployeeMaster em ON vp.RequestorSAP = em.SAP_User_ID
        //             LEFT JOIN dbo.ViewPOItem vpi ON vp.Id = vpi.IdPO
        //             WHERE 1=1
        //              --AND (@p0 = 0 OR MONTH(vp.PO_Date) = @p0)
        //              --AND YEAR(vp.PO_Date) = @p1 
        //              AND (@p3 = 'null' OR vpi.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
        //              AND (@p2 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Business_Area in (SELECT BsArea FROM #ListBsArea GROUP BY BsArea)) +'%')
        //                    AND (@p4 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@p4) +'%')

        //                    -- AND (@p2 = 'null' OR em.Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea))
        //              -- AND (@p4 = 'null' OR em.Email = @p4)

        //             --SELECT * FROM #PO

        //             SELECT tr.* 
        //             INTO #GTR
        //             FROM dbo.GRTr tr
        //             JOIN #PO po ON tr.IdItem = po.Id AND tr.POItem = po.POItem
        //             WHERE 1=1 
        //              AND (tr.IsSAP IS NULL OR tr.IsSAP = '')

        //             --SELECT * FROM #GTR

        //             SELECT 'Total' AS Status,
        //                COUNT(gtr.Id) AS Count
        //             FROM #GTR gtr
        //             WHERE 1=1
        //              AND (@p0 = 0 OR MONTH(gtr.CreatedAt) = @p0)
        //              AND YEAR(gtr.CreatedAt) = @p1 
        //             UNION ALL
        //             SELECT 
        //              CASE 
        //               WHEN IsCancel IS NULL OR TRIM(IsCancel) = '' THEN 'NonCancelled'
        //               WHEN IsCancel IS NOT NULL THEN 'Cancelled'
        //               ELSE ''
        //              END AS Status,
        //              COUNT(*) AS Count
        //             FROM #GTR gtr
        //             WHERE 1=1
        //              AND (@p0 = 0 OR MONTH(gtr.CreatedAt) = @p0)
        //              AND YEAR(gtr.CreatedAt) = @p1 
        //             GROUP BY 
        //                CASE 
        //                    WHEN IsCancel IS NULL OR TRIM(IsCancel) = '' THEN 'NonCancelled'
        //                    WHEN IsCancel IS NOT NULL THEN 'Cancelled'
        //                    ELSE ''
        //                END                        



        //                DROP TABLE #ListBsArea;
        //                DROP TABLE #ListPlant;
        //                DROP TABLE #PO;
        //                DROP TABLE #GTR;
        //        ";

        //        var parameters = new List<object>();
        //        parameters.Add(string.IsNullOrWhiteSpace(month) ? "0" : month);
        //        parameters.Add(year);
        //        parameters.Add(string.IsNullOrWhiteSpace(bsAreas) ? "null" : bsAreas.Substring(0, 4));
        //        parameters.Add(string.IsNullOrWhiteSpace(plantIds) ? "null" : plantIds);

        //        if (!IsAdmin && !string.IsNullOrEmpty(email)) //&& string.IsNullOrEmpty(UserPlant) 
        //        {
        //            parameters.Add(email);
        //        }
        //        else
        //        {
        //            parameters.Add("null");
        //        }

        //        var Data = this.Database.SqlQuery<ReportCardDTO>(query, parameters.ToArray()).ToList();

        //        if (Data != null)
        //        {
        //            if (Data.Where(p => p.Status == "Cancelled").Any() == false)
        //            {
        //                var c = new ReportCardDTO()
        //                {
        //                    Status = "Cancelled",
        //                    Count = 0
        //                };
        //                Data.Add(c);
        //            }

        //            if (Data.Where(p => p.Status == "NonCancelled").Any() == false)
        //            {
        //                var nc = new ReportCardDTO()
        //                {
        //                    Status = "NonCancelled",
        //                    Count = 0
        //                };
        //                Data.Add(nc);
        //            }
        //        }
        //        else
        //        {
        //            var ReturnX = new GeneralContentGR()
        //            {
        //                Error = false,
        //                Message = "Data Not Found",
        //            };
        //            return ReturnX;
        //        }


        //        var Return = new GeneralContentGR()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            ListCardReport = Data
        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContentGR()
        //        {
        //            Error = true,
        //            Message = ex.Message,
        //            ListCardReport = null
        //        };
        //        return Return;
        //    }
        //}

        //public GeneralContentGR GetCardPerformanceReport(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        if (bsAreas == "null")
        //            bsAreas = null;
        //        if (plantIds == "null")
        //            plantIds = null;

        //        string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //        bool IsAdmin = false;
        //        string UserPlant = string.Empty;

        //        List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                        .Select(s => s.Trim())
        //                        .ToList();

        //        if (AdminList.Count > 0)
        //        {
        //            IsAdmin = AdminList.Contains(email);
        //        }

        //        var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
        //        if (emp != null)
        //        {
        //            var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
        //            if (EmpPlant != null)
        //            {
        //                UserPlant = EmpPlant.PlantId;

        //                //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
        //                //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
        //            }
        //        }

        //        var query = @"
        //                    CREATE TABLE #ListBsArea (BsArea VARCHAR(4));
        //                    CREATE TABLE #ListPlant (PlantId VARCHAR(4));
        //                    ";

        //        //make bsArea & PlantIds to List
        //        List<string> bsAreaList = new List<string>();
        //        if (!string.IsNullOrWhiteSpace(bsAreas))
        //        {
        //            bsAreaList = bsAreas.Split(',').ToList();
        //        }

        //        List<string> plantIdList = new List<string>();
        //        if (!string.IsNullOrWhiteSpace(plantIds))
        //        {
        //            plantIdList = plantIds.Split(',').ToList();
        //        }

        //        foreach (var area in bsAreaList)
        //        {
        //            query += @" 
        //                    INSERT INTO #ListBsArea VALUES ('" + area.Trim().Substring(0, 4) + "')";
        //        }

        //        foreach (var plant in plantIdList)
        //        {
        //            query += @" 
        //                    INSERT INTO #ListPlant VALUES ('" + plant.Trim().Substring(0, 4) + "')";
        //        }

        //        query += @"
        //         SELECT DISTINCT vpi.* 
        //         INTO #PO
        //         FROM TempViewPO vp 	               
        //         LEFT JOIN dbo.ViewPOItem vpi ON vp.Id = vpi.IdPO
        //         WHERE 1=1

        //          AND (@p3 = 'null' OR vpi.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
        //                AND (@p2 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Business_Area in (SELECT BsArea FROM #ListBsArea GROUP BY BsArea)) +'%')
        //                AND (@p4 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@p4) +'%')

        //         --SELECT * FROM #PO

        //         SELECT tr.* 
        //         INTO #GTR
        //         FROM dbo.GRTr tr
        //         JOIN #PO po ON tr.IdItem = po.Id AND tr.POItem = po.POItem
        //         WHERE 1=1 
        //          AND (tr.IsSAP IS NULL OR tr.IsSAP = '')

        //         --SELECT * FROM #GTR

        //            SELECT 
        //          CASE 
        //           WHEN gtr.PerformanceReview > 0 AND gtr.PerformanceReview <= 1.50 THEN 'Poor'
        //           WHEN gtr.PerformanceReview >= 1.51 AND gtr.PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //           WHEN gtr.PerformanceReview >= 2.51 AND gtr.PerformanceReview <= 3.25 THEN 'Satisfied'
        //           WHEN gtr.PerformanceReview >= 3.26 AND gtr.PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //           ELSE ''
        //          END AS Status,
        //          COUNT(*) AS Count
        //         FROM 
        //          #GTR gtr
        //         WHERE 1=1 
        //         AND (gtr.IsCancel IS NULL OR TRIM(gtr.IsCancel) = '') 
        //         AND (@p0 = 0 or MONTH(gtr.CreatedAt) = @p0)
        //         AND YEAR(gtr.CreatedAt) = @p1
        //         GROUP BY 
        //          CASE 
        //           WHEN gtr.PerformanceReview > 0 AND gtr.PerformanceReview <= 1.50 THEN 'Poor'
        //           WHEN gtr.PerformanceReview >= 1.51 AND gtr.PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //           WHEN gtr.PerformanceReview >= 2.51 AND gtr.PerformanceReview <= 3.25 THEN 'Satisfied'
        //           WHEN gtr.PerformanceReview >= 3.26 AND gtr.PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //           ELSE ''
        //          END;

        //         DROP TABLE #ListBsArea
        //         DROP TABLE #ListPlant
        //         DROP TABLE #PO
        //         DROP TABLE #GTR                    
        //            ";

        //        var parameters = new List<object>();
        //        parameters.Add(string.IsNullOrWhiteSpace(month) ? "0" : month);
        //        parameters.Add(year);
        //        parameters.Add(string.IsNullOrWhiteSpace(bsAreas) ? "null" : bsAreas.Substring(0, 4));
        //        parameters.Add(string.IsNullOrWhiteSpace(plantIds) ? "null" : plantIds);

        //        if (!IsAdmin && !string.IsNullOrEmpty(email)) //&& string.IsNullOrEmpty(UserPlant) 
        //        {
        //            parameters.Add(email);
        //        }
        //        else
        //        {
        //            parameters.Add("null");
        //        }

        //        var Data = this.Database.SqlQuery<ReportCardDTO>(query, parameters.ToArray()).ToList();


        //        var Return = new GeneralContentGR()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            ListCardReport = Data
        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContentGR()
        //        {
        //            Error = true,
        //            Message = ex.Message,
        //            ListCardReport = null
        //        };
        //        return Return;
        //    }
        //}

        //    public GeneralContentGR GetPieNonSHE(
        //        string month = null,
        //        string year = null,
        //        string email = null,
        //        string bsAreas = null,
        //        string plantIds = null
        //        )
        //    {
        //        try
        //        {
        //            if (bsAreas == "null")
        //                bsAreas = null;
        //            if (plantIds == "null")
        //                plantIds = null;

        //            string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //            bool IsAdmin = false;
        //            string UserPlant = string.Empty;

        //            List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                            .Select(s => s.Trim())
        //                            .ToList();

        //            if (AdminList.Count > 0)
        //            {
        //                IsAdmin = AdminList.Contains(email);
        //            }

        //            var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
        //            if (emp != null)
        //            {
        //                var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
        //                if (EmpPlant != null)
        //                {
        //                    UserPlant = EmpPlant.PlantId;

        //                    //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
        //                    //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
        //                }
        //            }

        //            var query = @"
        //                        CREATE TABLE #ListBsArea (BsArea VARCHAR(4));
        //                        CREATE TABLE #ListPlant (PlantId VARCHAR(4));
        //                        ";

        //            //make bsArea & PlantIds to List
        //            List<string> bsAreaList = new List<string>();
        //            if (!string.IsNullOrWhiteSpace(bsAreas))
        //            {
        //                bsAreaList = bsAreas.Split(',').ToList();
        //            }

        //            List<string> plantIdList = new List<string>();
        //            if (!string.IsNullOrWhiteSpace(plantIds))
        //            {
        //                plantIdList = plantIds.Split(',').ToList();
        //            }

        //            foreach (var area in bsAreaList)
        //            {
        //                query += @" 
        //                        INSERT INTO #ListBsArea VALUES ('" + area.Trim().Substring(0, 4) + "')";
        //            }

        //            foreach (var plant in plantIdList)
        //            {
        //                query += @" 
        //                        INSERT INTO #ListPlant VALUES ('" + plant.Trim().Substring(0, 4) + "')";
        //            }

        //            query += @"
        //                SELECT DISTINCT vpi.* 
        //             INTO #PO
        //             FROM TempViewPO vp 
        //             LEFT JOIN dbo.ViewPOItem vpi ON vp.Id = vpi.IdPO
        //             WHERE 1=1
        //              AND (@p3 = 'null' OR vpi.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
        //                    AND (@p2 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Business_Area in (SELECT BsArea FROM #ListBsArea GROUP BY BsArea)) +'%')
        //             --  AND (@p2 = 'null' OR em.Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea))
        //                    AND (@p4 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@p4) +'%')

        //             --SELECT * FROM #PO

        //             SELECT tr.* 
        //             INTO #GTR
        //             FROM dbo.GRTr tr
        //             JOIN #PO po ON tr.IdItem = po.Id AND tr.POItem = po.POItem
        //             WHERE 1=1 
        //              AND (tr.IsSAP IS NULL OR tr.IsSAP = '')

        //             --SELECT * FROM #GTR

        //                SELECT 
        //           status_categories.Status,
        //           COALESCE(COUNT(gtr.PerformanceReview), 0) AS Count,
        //           COALESCE(gtr.PerformanceReview, 0) AS PerformanceReview,
        //           CASE 
        //            WHEN total_counts.TotalCount = 0 THEN 0
        //            ELSE COALESCE(COUNT(gtr.PerformanceReview) * 100.0 / total_counts.TotalCount, 0)
        //           END AS Percentage
        //          FROM
        //          (
        //           -- Generating all possible status categories
        //           SELECT 'Poor' AS Status
        //           UNION ALL SELECT 'Unsatisfied'
        //           UNION ALL SELECT 'Satisfied'
        //           UNION ALL SELECT 'Very Satisfied'
        //          ) AS status_categories
        //          LEFT JOIN
        //          (	
        //           SELECT (
        //            CASE 
        //	            WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.3) + (PriceCompetitiveness * 0.2) + (VendorResponseTime * 0.15)
        //	            WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.1) + (VendorResponseTime * 0.1) + (SafetyComplance * 0.2)
        //	            ELSE 0 -- Default value when SHE is not 0 or 1
        //            END
        //           ) AS PerformanceReview
        //           FROM #GTR g 
        //           WHERE 1=1 
        //            AND SHE = 0 
        //            AND (g.IsCancel IS NULL OR TRIM(g.IsCancel) = '') 
        //            AND (@p0 = 0 or MONTH(g.CreatedAt) = @p0) 
        //            AND YEAR(g.CreatedAt) = @p1 
        //          ) AS gtr ON status_categories.Status = 
        //           CASE 
        //            WHEN gtr.PerformanceReview > 0 AND gtr.PerformanceReview <= 1.50 THEN 'Poor'
        //            WHEN gtr.PerformanceReview >= 1.51 AND gtr.PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //            WHEN gtr.PerformanceReview >= 2.51 AND gtr.PerformanceReview <= 3.25 THEN 'Satisfied'
        //            WHEN gtr.PerformanceReview >= 3.26 AND gtr.PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //            ELSE ''
        //           END
        //          LEFT JOIN 
        //          (
        //           -- Getting the total count for all statuses
        //           SELECT COUNT(*) AS TotalCount
        //           FROM (
        //            SELECT (
        //	            CASE 
        //		            WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.3) + (PriceCompetitiveness * 0.2) + (VendorResponseTime * 0.15)
        //		            WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.1) + (VendorResponseTime * 0.1) + (SafetyComplance * 0.2)
        //		            ELSE 0 -- Default value when SHE is not 0 or 1
        //	            END
        //            ) AS PerformanceReview
        //            FROM #GTR g 
        //            WHERE 1=1 
        //	            AND SHE = 0 
        //	            AND (g.IsCancel IS NULL OR TRIM(g.IsCancel) = '')
        //	            AND (@p0 = 0 or MONTH(g.CreatedAt) = @p0) 
        //	            AND YEAR(g.CreatedAt) = @p1 
        //           ) AS total_counts
        //          ) AS total_counts ON 1=1
        //          GROUP BY 
        //           status_categories.Status, gtr.PerformanceReview, total_counts.TotalCount;

        //             DROP TABLE #ListBsArea
        //             DROP TABLE #ListPlant
        //             DROP TABLE #PO
        //             DROP TABLE #GTR
        //";

        //            var parameters = new List<object>();
        //            parameters.Add(string.IsNullOrWhiteSpace(month) ? "0" : month);
        //            parameters.Add(year);
        //            parameters.Add(string.IsNullOrWhiteSpace(bsAreas) ? "null" : bsAreas.Substring(0, 4));
        //            parameters.Add(string.IsNullOrWhiteSpace(plantIds) ? "null" : plantIds);

        //            if (!IsAdmin && !string.IsNullOrEmpty(email)) //&& string.IsNullOrEmpty(UserPlant)
        //            {
        //                parameters.Add(email);
        //            }
        //            else
        //            {
        //                parameters.Add("null");
        //            }

        //            var Data = this.Database.SqlQuery<ReportPieDTO>(query, parameters.ToArray()).ToList();

        //            var Return = new GeneralContentGR()
        //            {
        //                Error = false,
        //                Message = "OK",
        //                ListPieReport = Data
        //            };
        //            return Return;
        //        }
        //        catch (Exception ex)
        //        {
        //            var Return = new GeneralContentGR()
        //            {
        //                Error = true,
        //                Message = ex.Message,
        //                ListPieReport = null
        //            };
        //            return Return;
        //        }
        //    }

        //public GeneralContentGR GetPieSHE(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        if (bsAreas == "null")
        //            bsAreas = null;
        //        if (plantIds == "null")
        //            plantIds = null;

        //        string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //        bool IsAdmin = false;
        //        string UserPlant = string.Empty;

        //        List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                        .Select(s => s.Trim())
        //                        .ToList();

        //        if (AdminList.Count > 0)
        //        {
        //            IsAdmin = AdminList.Contains(email);
        //        }

        //        var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
        //        if (emp != null)
        //        {
        //            var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
        //            if (EmpPlant != null)
        //            {
        //                UserPlant = EmpPlant.PlantId;

        //                //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
        //                //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
        //            }
        //        }

        //        var query = @"
        //                    CREATE TABLE #ListBsArea (BsArea VARCHAR(4));
        //                    CREATE TABLE #ListPlant (PlantId VARCHAR(4));
        //                    ";

        //        //make bsArea & PlantIds to List
        //        List<string> bsAreaList = new List<string>();
        //        if (!string.IsNullOrWhiteSpace(bsAreas))
        //        {
        //            bsAreaList = bsAreas.Split(',').ToList();
        //        }

        //        List<string> plantIdList = new List<string>();
        //        if (!string.IsNullOrWhiteSpace(plantIds))
        //        {
        //            plantIdList = plantIds.Split(',').ToList();
        //        }

        //        foreach (var area in bsAreaList)
        //        {
        //            query += @" 
        //                    INSERT INTO #ListBsArea VALUES ('" + area.Trim().Substring(0, 4) + "')";
        //        }

        //        foreach (var plant in plantIdList)
        //        {
        //            query += @" 
        //                    INSERT INTO #ListPlant VALUES ('" + plant.Trim().Substring(0, 4) + "')";
        //        }

        //        query += @"
        //            SELECT DISTINCT vpi.* 
        //         INTO #PO
        //         FROM TempViewPO vp 	                
        //         LEFT JOIN dbo.ViewPOItem vpi ON vp.Id = vpi.IdPO
        //         WHERE 1=1		               
        //          AND (@p3 = 'null' OR vpi.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
        //        --  AND (@p2 = 'null' OR em.Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea))
        //                AND (@p2 = 'null' OR RequestorSAP IN (Select SAP_User_ID from EmployeeMaster WHERE Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea)))
        //          AND (@p4 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@p4) +'%')

        //         --SELECT * FROM #PO

        //         SELECT tr.* 
        //         INTO #GTR
        //         FROM dbo.GRTr tr
        //         JOIN #PO po ON tr.IdItem = po.Id AND tr.POItem = po.POItem
        //         WHERE 1=1 
        //          AND (tr.IsSAP IS NULL OR tr.IsSAP = '')

        //         --SELECT * FROM #GTR

        //            SELECT 
        //       status_categories.Status,
        //       COALESCE(COUNT(gtr.PerformanceReview), 0) AS Count,
        //       COALESCE(gtr.PerformanceReview, 0) AS PerformanceReview,
        //       CASE 
        //        WHEN total_counts.TotalCount = 0 THEN 0
        //        ELSE COALESCE(COUNT(gtr.PerformanceReview) * 100.0 / total_counts.TotalCount, 0)
        //       END AS Percentage
        //      FROM
        //      (
        //       -- Generating all possible status categories
        //       SELECT 'Poor' AS Status
        //       UNION ALL SELECT 'Unsatisfied'
        //       UNION ALL SELECT 'Satisfied'
        //       UNION ALL SELECT 'Very Satisfied'
        //      ) AS status_categories
        //      LEFT JOIN
        //      (	
        //       SELECT (
        //        CASE 
        //         WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.3) + (PriceCompetitiveness * 0.2) + (VendorResponseTime * 0.15)
        //         WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.1) + (VendorResponseTime * 0.1) + (SafetyComplance * 0.2)
        //         ELSE 0 -- Default value when SHE is not 0 or 1
        //        END
        //       ) AS PerformanceReview
        //       FROM #GTR g 
        //       WHERE 1=1 
        //        AND SHE = 1 
        //        AND (g.IsCancel IS NULL OR TRIM(g.IsCancel) = '') 
        //        AND (@p0 = 0 or MONTH(g.CreatedAt) = @p0) 
        //        AND YEAR(g.CreatedAt) = @p1 
        //      ) AS gtr ON status_categories.Status = 
        //       CASE 
        //        WHEN gtr.PerformanceReview > 0 AND gtr.PerformanceReview <= 1.50 THEN 'Poor'
        //        WHEN gtr.PerformanceReview >= 1.51 AND gtr.PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //        WHEN gtr.PerformanceReview >= 2.51 AND gtr.PerformanceReview <= 3.25 THEN 'Satisfied'
        //        WHEN gtr.PerformanceReview >= 3.26 AND gtr.PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //        ELSE ''
        //       END
        //      LEFT JOIN 
        //      (
        //       -- Getting the total count for all statuses
        //       SELECT COUNT(*) AS TotalCount
        //       FROM (
        //        SELECT (
        //         CASE 
        //          WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.3) + (PriceCompetitiveness * 0.2) + (VendorResponseTime * 0.15)
        //          WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.1) + (VendorResponseTime * 0.1) + (SafetyComplance * 0.2)
        //          ELSE 0 -- Default value when SHE is not 0 or 1
        //         END
        //        ) AS PerformanceReview
        //        FROM #GTR g 
        //        WHERE 1=1 
        //         AND SHE = 1 
        //         AND (g.IsCancel IS NULL OR TRIM(g.IsCancel) = '')
        //         AND (@p0 = 0 or MONTH(g.CreatedAt) = @p0) 
        //         AND YEAR(g.CreatedAt) = @p1 
        //       ) AS total_counts
        //      ) AS total_counts ON 1=1
        //      GROUP BY 
        //       status_categories.Status, gtr.PerformanceReview, total_counts.TotalCount;

        //         DROP TABLE #ListBsArea
        //         DROP TABLE #ListPlant
        //         DROP TABLE #PO
        //         DROP TABLE #GTR
        //        ";

        //        var parameters = new List<object>();
        //        parameters.Add(string.IsNullOrWhiteSpace(month) ? "0" : month);
        //        parameters.Add(year);
        //        parameters.Add(string.IsNullOrWhiteSpace(bsAreas) ? "null" : bsAreas.Substring(0, 4));
        //        parameters.Add(string.IsNullOrWhiteSpace(plantIds) ? "null" : plantIds);

        //        if (!IsAdmin && !string.IsNullOrEmpty(email)) //&& string.IsNullOrEmpty(UserPlant) 
        //        {
        //            parameters.Add(email);
        //        }
        //        else
        //        {
        //            parameters.Add("null");
        //        }

        //        var Data = this.Database.SqlQuery<ReportPieDTO>(query, parameters.ToArray()).ToList();

        //        var Return = new GeneralContentGR()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            ListPieReport = Data
        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContentGR()
        //        {
        //            Error = true,
        //            Message = ex.Message,
        //            ListPieReport = null
        //        };
        //        return Return;
        //    }
        //}

        //public GeneralContentGR GetPieAllSHE(
        //    string month = null,
        //    string year = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null
        //    )
        //{
        //    try
        //    {
        //        if (bsAreas == "null")
        //            bsAreas = null;
        //        if (plantIds == "null")
        //            plantIds = null;

        //        string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //        bool IsAdmin = false;
        //        string UserPlant = string.Empty;

        //        List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                        .Select(s => s.Trim())
        //                        .ToList();

        //        if (AdminList.Count > 0)
        //        {
        //            IsAdmin = AdminList.Contains(email);
        //        }

        //        var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
        //        if (emp != null)
        //        {
        //            var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
        //            if (EmpPlant != null)
        //            {
        //                UserPlant = EmpPlant.PlantId;

        //                //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
        //                //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
        //            }
        //        }

        //        var query = @"
        //                    CREATE TABLE #ListBsArea (BsArea VARCHAR(4));
        //                    CREATE TABLE #ListPlant (PlantId VARCHAR(4));
        //                    ";

        //        //make bsArea & PlantIds to List
        //        List<string> bsAreaList = new List<string>();
        //        if (!string.IsNullOrWhiteSpace(bsAreas))
        //        {
        //            bsAreaList = bsAreas.Split(',').ToList();
        //        }

        //        List<string> plantIdList = new List<string>();
        //        if (!string.IsNullOrWhiteSpace(plantIds))
        //        {
        //            plantIdList = plantIds.Split(',').ToList();
        //        }

        //        foreach (var area in bsAreaList)
        //        {
        //            query += @" 
        //                    INSERT INTO #ListBsArea VALUES ('" + area.Trim().Substring(0, 4) + "')";
        //        }

        //        foreach (var plant in plantIdList)
        //        {
        //            query += @" 
        //                    INSERT INTO #ListPlant VALUES ('" + plant.Trim().Substring(0, 4) + "')";
        //        }

        //        query += query = @"
        //            SELECT DISTINCT vpi.* 
        //         INTO #PO
        //         FROM TempViewPO vp 	             
        //         LEFT JOIN dbo.ViewPOItem vpi ON vp.Id = vpi.IdPO
        //         WHERE 1=1		               
        //          AND (@p3 = 'null' OR vpi.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
        //                AND (@p2 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea)) +'%')
        //       --   AND (@p2 = 'null' OR em.Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea))
        //          AND (@p4 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@p4) +'%')
        //         --SELECT * FROM #PO

        //         SELECT tr.* 
        //         INTO #GTR
        //         FROM dbo.GRTr tr
        //         JOIN #PO po ON tr.IdItem = po.Id AND tr.POItem = po.POItem
        //         WHERE 1=1 
        //          AND (tr.IsSAP IS NULL OR tr.IsSAP = '')

        //         --SELECT * FROM #GTR

        //            SELECT 
        //       status_categories.Status,
        //       COALESCE(COUNT(gtr.PerformanceReview), 0) AS Count,
        //       COALESCE(gtr.PerformanceReview, 0) AS PerformanceReview,
        //       CASE 
        //        WHEN total_counts.TotalCount = 0 THEN 0
        //        ELSE COALESCE(COUNT(gtr.PerformanceReview) * 100.0 / total_counts.TotalCount, 0)
        //       END AS Percentage
        //      FROM
        //      (
        //       -- Generating all possible status categories
        //       SELECT 'Poor' AS Status
        //       UNION ALL SELECT 'Unsatisfied'
        //       UNION ALL SELECT 'Satisfied'
        //       UNION ALL SELECT 'Very Satisfied'
        //      ) AS status_categories
        //      LEFT JOIN
        //      (	
        //       SELECT (
        //        CASE 
        //         WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.3) + (PriceCompetitiveness * 0.2) + (VendorResponseTime * 0.15)
        //         WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.1) + (VendorResponseTime * 0.1) + (SafetyComplance * 0.2)
        //         ELSE 0 -- Default value when SHE is not 0 or 1
        //        END
        //       ) AS PerformanceReview
        //       FROM #GTR g 
        //       WHERE 1=1 
        //        AND (g.IsCancel IS NULL OR TRIM(g.IsCancel) = '') 
        //        AND (@p0 = 0 or MONTH(g.CreatedAt) = @p0) 
        //        AND YEAR(g.CreatedAt) = @p1 
        //      ) AS gtr ON status_categories.Status = 
        //       CASE 
        //        WHEN gtr.PerformanceReview > 0 AND gtr.PerformanceReview <= 1.50 THEN 'Poor'
        //        WHEN gtr.PerformanceReview >= 1.51 AND gtr.PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //        WHEN gtr.PerformanceReview >= 2.51 AND gtr.PerformanceReview <= 3.25 THEN 'Satisfied'
        //        WHEN gtr.PerformanceReview >= 3.26 AND gtr.PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //        ELSE ''
        //       END
        //      LEFT JOIN 
        //      (
        //       -- Getting the total count for all statuses
        //       SELECT COUNT(*) AS TotalCount
        //       FROM (
        //        SELECT (
        //         CASE 
        //          WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.3) + (PriceCompetitiveness * 0.2) + (VendorResponseTime * 0.15)
        //          WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.1) + (VendorResponseTime * 0.1) + (SafetyComplance * 0.2)
        //          ELSE 0 -- Default value when SHE is not 0 or 1
        //         END
        //        ) AS PerformanceReview
        //        FROM #GTR g 
        //        WHERE 1=1 
        //         AND (g.IsCancel IS NULL OR TRIM(g.IsCancel) = '')
        //         AND (@p0 = 0 or MONTH(g.CreatedAt) = @p0) 
        //         AND YEAR(g.CreatedAt) = @p1 
        //       ) AS total_counts
        //      ) AS total_counts ON 1=1
        //      GROUP BY 
        //       status_categories.Status, gtr.PerformanceReview, total_counts.TotalCount;

        //         DROP TABLE #ListBsArea
        //         DROP TABLE #ListPlant
        //         DROP TABLE #PO
        //         DROP TABLE #GTR

        //        ";

        //        var parameters = new List<object>();
        //        parameters.Add(string.IsNullOrWhiteSpace(month) ? "0" : month);
        //        parameters.Add(year);
        //        parameters.Add(string.IsNullOrWhiteSpace(bsAreas) ? "null" : bsAreas.Substring(0, 4));
        //        parameters.Add(string.IsNullOrWhiteSpace(plantIds) ? "null" : plantIds);

        //        if (!IsAdmin && !string.IsNullOrEmpty(email)) //&& string.IsNullOrEmpty(UserPlant) 
        //        {
        //            parameters.Add(email);
        //        }
        //        else
        //        {
        //            parameters.Add("null");
        //        }

        //        var Data = this.Database.SqlQuery<ReportPieDTO>(query, parameters.ToArray()).ToList();


        //        var Return = new GeneralContentGR()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            ListPieReport = Data
        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContentGR()
        //        {
        //            Error = true,
        //            Message = ex.Message,
        //            ListPieReport = null
        //        };
        //        return Return;
        //    }
        //}

        //  public GeneralContentGR GetTrendPerformance(
        //      string month = null,
        //      string year = null,
        //      string email = null,
        //      string bsAreas = null,
        //      string plantIds = null
        //      )
        //  {
        //      try
        //      {
        //          if (bsAreas == "null")
        //              bsAreas = null;
        //          if (plantIds == "null")
        //              plantIds = null;

        //          string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //          bool IsAdmin = false;
        //          string UserPlant = string.Empty;

        //          List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                          .Select(s => s.Trim())
        //                          .ToList();

        //          if (AdminList.Count > 0)
        //          {
        //              IsAdmin = AdminList.Contains(email);
        //          }

        //          var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
        //          if (emp != null)
        //          {
        //              var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
        //              if (EmpPlant != null)
        //              {
        //                  UserPlant = EmpPlant.PlantId;

        //                  //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
        //                  //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
        //              }
        //          }

        //          var query = @"
        //                      CREATE TABLE #ListBsArea (BsArea VARCHAR(4));
        //                      CREATE TABLE #ListPlant (PlantId VARCHAR(4));
        //                      ";

        //          //make bsArea & PlantIds to List
        //          List<string> bsAreaList = new List<string>();
        //          if (!string.IsNullOrWhiteSpace(bsAreas))
        //          {
        //              bsAreaList = bsAreas.Split(',').ToList();
        //          }

        //          List<string> plantIdList = new List<string>();
        //          if (!string.IsNullOrWhiteSpace(plantIds))
        //          {
        //              plantIdList = plantIds.Split(',').ToList();
        //          }

        //          foreach (var area in bsAreaList)
        //          {
        //              query += @" 
        //                      INSERT INTO #ListBsArea VALUES ('" + area.Trim().Substring(0, 4) + "');";
        //          }

        //          foreach (var plant in plantIdList)
        //          {
        //              query += @" 
        //                      INSERT INTO #ListPlant VALUES ('" + plant.Trim().Substring(0, 4) + "');";
        //          }

        //          query += @"
        //              SELECT DISTINCT vpi.* 
        //           INTO #PO
        //           FROM TempViewPO vp 	             
        //           LEFT JOIN dbo.ViewPOItem vpi ON vp.Id = vpi.IdPO
        //           WHERE 1=1		               
        //            AND (@p3 = 'null' OR vpi.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
        //                  AND (@p2 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea)) +'%')
        //            -- AND (@p2 = 'null' OR em.Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea))
        //            AND (@p4 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@p4) +'%')

        //           --SELECT * FROM #PO

        //           SELECT tr.* 
        //           INTO #GTR
        //           FROM dbo.GRTr tr
        //           JOIN #PO po ON tr.IdItem = po.Id AND tr.POItem = po.POItem
        //           WHERE 1=1 
        //            AND (tr.IsSAP IS NULL OR tr.IsSAP = '');

        //           --SELECT * FROM #GTR

        //              WITH Years AS (
        //                    SELECT YEAR(GETDATE()) AS ThisYear, YEAR(GETDATE()) - 1 AS LastYear
        //                  ),
        //                  AllMonths AS (
        //                    SELECT 1 AS MonthNumber
        //                    UNION ALL SELECT 2
        //                    UNION ALL SELECT 3
        //                    UNION ALL SELECT 4
        //                    UNION ALL SELECT 5
        //                    UNION ALL SELECT 6
        //                    UNION ALL SELECT 7
        //                    UNION ALL SELECT 8
        //                    UNION ALL SELECT 9
        //                    UNION ALL SELECT 10
        //                    UNION ALL SELECT 11
        //                    UNION ALL SELECT 12
        //                  )

        //                  SELECT ThisYear AS YearNumber, MonthNumber AS Month INTO #MonthYear
        //                  FROM Years, AllMonths
        //                  UNION ALL
        //                  SELECT LastYear AS YearNumber, MonthNumber AS Month FROM Years, AllMonths;

        //                  WITH Months AS (
        //                      SELECT 1 AS MonthNumber
        //                      UNION ALL
        //                      SELECT MonthNumber + 1
        //                      FROM Months
        //                      WHERE MonthNumber < 12
        //                  ),
        //                  Years AS (
        //                      SELECT (@p1 - 1) AS YearNumber
        //                      UNION ALL
        //                      SELECT YearNumber + 1
        //                      FROM Years
        //                      WHERE YearNumber < @p1  -- Change the end year as needed
        //                  )
        //                  SELECT 
        //                      Years.YearNumber,
        //                      Months.MonthNumber AS Month,
        //                      ISNULL(AVG(y.PerformanceReview), 0) AS PerformanceReview
        //                  INTO #MonthYearPerformance
        //                  FROM 
        //                      Months
        //                  CROSS JOIN 
        //                      Years		
        //                  LEFT JOIN 
        //                      #GTR y ON 1=1
        //                  WHERE 1=1		
        //                      AND MONTH(y.CreatedAt) = Months.MonthNumber 
        //                      AND YEAR(y.CreatedAt) = Years.YearNumber 	
        //                      AND (y.IsCancel IS NULL OR TRIM(y.IsCancel) = '')
        //                  GROUP BY 
        //                      Years.YearNumber, Months.MonthNumber
        //                  ORDER BY 
        //                      Years.YearNumber, Months.MonthNumber
        //                  SELECT 
        //                    my.YearNumber,
        //                    my. [Month],
        //                    cast(isnull(myp.PerformanceReview, 0.00) as decimal(5,2)) as PerformanceReview
        //                  FROM #MonthYear my LEFT JOIN #MonthYearPerformance myp
        //                    ON my.YearNumber = myp.YearNumber
        //                    AND my.[Month] = myp.[Month];

        //       DROP TABLE #ListBsArea
        //       DROP TABLE #ListPlant
        //       DROP TABLE #PO
        //       DROP TABLE #GTR
        //       DROP TABLE #MonthYear
        //       DROP TABLE #MonthYearPerformance
        //";

        //          var parameters = new List<object>();
        //          parameters.Add(string.IsNullOrWhiteSpace(month) ? "0" : month);
        //          parameters.Add(year);
        //          parameters.Add(string.IsNullOrWhiteSpace(bsAreas) ? "null" : bsAreas.Substring(0, 4));
        //          parameters.Add(string.IsNullOrWhiteSpace(plantIds) ? "null" : plantIds);

        //          if (!IsAdmin && !string.IsNullOrEmpty(email)) //&& string.IsNullOrEmpty(UserPlant) 
        //          {
        //              parameters.Add(email);
        //          }
        //          else
        //          {
        //              parameters.Add("null");
        //          }

        //          var Data = this.Database.SqlQuery<ReportTrendDTO>(query, parameters.ToArray()).ToList();

        //          var Return = new GeneralContentGR()
        //          {
        //              Error = false,
        //              Message = "OK",
        //              ListTrendReport = Data
        //          };
        //          return Return;
        //      }
        //      catch (Exception ex)
        //      {
        //          var Return = new GeneralContentGR()
        //          {
        //              Error = true,
        //              Message = ex.Message,
        //              ListTrendReport = null
        //          };
        //          return Return;
        //      }
        //  }


        //  public GeneralContentGR GetSpeedoReport(
        //      string month = null,
        //      string year = null,
        //      string email = null,
        //      string bsAreas = null,
        //      string plantIds = null
        //      )
        //  {
        //      try
        //      {
        //          if (bsAreas == "null")
        //              bsAreas = null;
        //          if (plantIds == "null")
        //              plantIds = null;

        //          string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //          bool IsAdmin = false;
        //          string UserPlant = string.Empty;

        //          List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                          .Select(s => s.Trim())
        //                          .ToList();

        //          if (AdminList.Count > 0)
        //          {
        //              IsAdmin = AdminList.Contains(email);
        //          }

        //          var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
        //          if (emp != null)
        //          {
        //              var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
        //              if (EmpPlant != null)
        //              {
        //                  UserPlant = EmpPlant.PlantId;

        //                  //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
        //                  //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
        //              }
        //          }

        //          var query = @"
        //                      CREATE TABLE #ListBsArea (BsArea VARCHAR(4));
        //                      CREATE TABLE #ListPlant (PlantId VARCHAR(4));
        //                      ";

        //          //make bsArea & PlantIds to List
        //          List<string> bsAreaList = new List<string>();
        //          if (!string.IsNullOrWhiteSpace(bsAreas))
        //          {
        //              bsAreaList = bsAreas.Split(',').ToList();
        //          }

        //          List<string> plantIdList = new List<string>();
        //          if (!string.IsNullOrWhiteSpace(plantIds))
        //          {
        //              plantIdList = plantIds.Split(',').ToList();
        //          }

        //          foreach (var area in bsAreaList)
        //          {
        //              query += @" 
        //                      INSERT INTO #ListBsArea VALUES ('" + area.Trim().Substring(0, 4) + "');";
        //          }

        //          foreach (var plant in plantIdList)
        //          {
        //              query += @" 
        //                      INSERT INTO #ListPlant VALUES ('" + plant.Trim().Substring(0, 4) + "');";
        //          }

        //          query += @"

        //                  declare @AvgLeadTime int;
        //                  declare @TotalGRBAST int;
        //                  declare @SLA2HKPerc decimal(5,2);
        //                  declare @SLAMoreThan2HKPerc decimal(5,2);

        //                  SELECT DISTINCT vpi.* 
        //               INTO #PO
        //               FROM TempViewPO vp 	                  
        //               LEFT JOIN dbo.ViewPOItem vpi ON vp.Id = vpi.IdPO
        //               WHERE 1=1
        //                --AND (@p0 = 0 OR MONTH(vp.PO_Date) = @p0)
        //                --AND YEAR(vp.PO_Date) = @p1 
        //                AND (@p3 = 'null' OR vpi.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
        //                -- AND (@p2 = 'null' OR em.Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea))
        //                      AND (@p2 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea)) +'%')
        //                AND (@p4 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@p4) +'%')

        //               --SELECT * FROM #PO

        //               SELECT tr.* 
        //               INTO #GTR
        //               FROM dbo.GRTr tr
        //               JOIN #PO po ON tr.IdItem = po.Id AND tr.POItem = po.POItem
        //               WHERE 1=1 
        //                AND (tr.IsSAP IS NULL OR tr.IsSAP = '')

        //               --SELECT * FROM #GTR


        //                  select
        //                   a.GRNumber,
        //                   min(a.CreatedAt) as StartDate, 
        //                   max(b.UploadedDate) as EndDate,
        //                   datediff(minute, min(a.CreatedAt), max(b.UploadedDate)) as LeadTime
        //                  into #TblLeadTime
        //                  from #GTR a
        //                  inner join POST_APPS.dbo.TrRequestAttachment b
        //                   on a.IdItem = b.ItemID
        //                  where 
        //                   (trim(a.IsCancel) <> 'X' or a.IsCancel is null)
        //                   and b.CodeAttachment = 'BAST' 
        //                   and b.IsActive = 1
        //                   and b.IsRejected = 0
        //                   AND (@p0 = 0 or MONTH(a.CreatedAt) = @p0)  
        //                     AND YEAR(a.CreatedAt) = @p1 
        //                  group by 
        //                   a.GrNumber

        //                  select @AvgLeadTime = avg(LeadTime) from  #TblLeadTime group by GRNumber
        //                  select @TotalGRBAST = count(GrNumber) from #TblLeadTime group by GRNumber

        //                  if @TotalGRBAST > 0
        //                   begin
        //                    select @SLA2HKPerc = (count(GrNumber)*100)/@TotalGRBAST from #TblLeadTime 
        //                    group by GRNumber having avg(LeadTime) <= (60*24*2)

        //                    select @SLAMoreThan2HKPerc = (count(GrNumber)*100)/@TotalGRBAST from #TblLeadTime 
        //                    group by GRNumber having avg(LeadTime) > (60*24*2)
        //                   end

        //                  select 
        //                      isnull(abs(@AvgLeadTime), 0) as AvgLeadTime,
        //                      isnull(@SLA2HKPerc, 0) as SLA2HKPerc,
        //                      isnull(@SLAMoreThan2HKPerc, 0) as SLAMoreThan2HKPerc

        //              	DROP TABLE #PO
        //               DROP TABLE #GTR
        //                  drop table #TblLeadTime;
        //                  drop table #ListBsArea;
        //                  drop table #ListPlant;
        //";

        //          var parameters = new List<object>();
        //          parameters.Add(string.IsNullOrWhiteSpace(month) ? "0" : month);
        //          parameters.Add(year);
        //          parameters.Add(string.IsNullOrWhiteSpace(bsAreas) ? "null" : bsAreas.Substring(0, 4));
        //          parameters.Add(string.IsNullOrWhiteSpace(plantIds) ? "null" : plantIds);

        //          if (!IsAdmin && !string.IsNullOrEmpty(email)) //&& string.IsNullOrEmpty(UserPlant) 
        //          {
        //              parameters.Add(email);
        //          }
        //          else
        //          {
        //              parameters.Add("null");
        //          }

        //          var Data = this.Database.SqlQuery<GRSpeedoReportDTO>(query, parameters.ToArray()).FirstOrDefault();

        //          var Return = new GeneralContentGR()
        //          {
        //              Error = false,
        //              Message = "OK",
        //              GRSpeedoReport = Data
        //          };
        //          return Return;
        //      }
        //      catch (Exception ex)
        //      {
        //          var Return = new GeneralContentGR()
        //          {
        //              Error = true,
        //              Message = ex.Message,
        //              ListTrendReport = null
        //          };
        //          return Return;
        //      }
        //  }

        //  public GeneralContentGR GetTrendLeadTime(
        //      string month = null,
        //      string year = null,
        //      string email = null,
        //      string bsAreas = null,
        //      string plantIds = null
        //      )
        //  {
        //      try
        //      {
        //          if (bsAreas == "null")
        //              bsAreas = null;
        //          if (plantIds == "null")
        //              plantIds = null;

        //          string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //          bool IsAdmin = false;
        //          string UserPlant = string.Empty;

        //          List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                          .Select(s => s.Trim())
        //                          .ToList();

        //          if (AdminList.Count > 0)
        //          {
        //              IsAdmin = AdminList.Contains(email);
        //          }

        //          var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
        //          if (emp != null)
        //          {
        //              var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
        //              if (EmpPlant != null)
        //              {
        //                  UserPlant = EmpPlant.PlantId;

        //                  //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
        //                  //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
        //              }
        //          }

        //          var query = @"
        //                      CREATE TABLE #ListBsArea (BsArea VARCHAR(4));
        //                      CREATE TABLE #ListPlant (PlantId VARCHAR(4));
        //                      ";

        //          //make bsArea & PlantIds to List
        //          List<string> bsAreaList = new List<string>();
        //          if (!string.IsNullOrWhiteSpace(bsAreas))
        //          {
        //              bsAreaList = bsAreas.Split(',').ToList();
        //          }

        //          List<string> plantIdList = new List<string>();
        //          if (!string.IsNullOrWhiteSpace(plantIds))
        //          {
        //              plantIdList = plantIds.Split(',').ToList();
        //          }

        //          foreach (var area in bsAreaList)
        //          {
        //              query += @" 
        //                      INSERT INTO #ListBsArea VALUES ('" + area.Trim().Substring(0, 4) + "');";
        //          }

        //          foreach (var plant in plantIdList)
        //          {
        //              query += @" 
        //                      INSERT INTO #ListPlant VALUES ('" + plant.Trim().Substring(0, 4) + "');";
        //          }

        //          query += @"
        //                  SELECT DISTINCT vpi.* 
        //               INTO #PO
        //               FROM TempViewPO vp 	                   
        //               LEFT JOIN dbo.ViewPOItem vpi ON vp.Id = vpi.IdPO
        //               WHERE 1=1
        //                --AND (@p0 = 0 OR MONTH(vp.PO_Date) = @p0)
        //                --AND YEAR(vp.PO_Date) = @p1 
        //                AND (@p3 = 'null' OR vpi.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
        //                      AND (@p2 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea)) +'%')
        //                -- AND (@p2 = 'null' OR em.Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea))
        //                AND (@p4 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@p4) +'%')

        //               --SELECT * FROM #PO

        //               SELECT tr.* 
        //               INTO #GTR
        //               FROM dbo.GRTr tr
        //               JOIN #PO po ON tr.IdItem = po.Id AND tr.POItem = po.POItem
        //               WHERE 1=1 
        //                AND (tr.IsSAP IS NULL OR tr.IsSAP = '');

        //               --SELECT * FROM #GTR

        //                  with Years as (
        //                 select year(getdate()) as ThisYear, year(getdate()) - 1 as LastYear
        //               ),
        //               AllMonths as (
        //                 select 1 as MonthNumber
        //                 union all select 2
        //                 union all select 3
        //                 union all select 4
        //                 union all select 5
        //                 union all select 6
        //                 union all select 7
        //                 union all select 8
        //                 union all select 9
        //                 union all select 10
        //                 union all select 11
        //                 union all select 12
        //               )
        //               select ThisYear as YearNumber, MonthNumber as [Month] into #MonthYear
        //               from Years, AllMonths
        //               union all
        //               select LastYear as YearNumber, MonthNumber as [Month] from Years, AllMonths;

        //               select
        //                   a.GRNumber,
        //                   min(a.CreatedAt) as StartDate, 
        //                   --max(b.UploadedDate) as EndDate,
        //                   datediff(minute, min(a.CreatedAt), max(b.UploadedDate)) as LeadTime
        //               into #TblLeadTime
        //               from #GTR a
        //               inner join POST_APPS.dbo.TrRequestAttachment b
        //                   on a.IdItem = b.ItemID
        //               where 
        //                   (trim(a.IsCancel) <> 'X' or a.IsCancel is null)
        //                   and b.CodeAttachment = 'BAST' 
        //                   and b.IsActive = 1
        //                   and b.IsRejected = 0
        //                   AND (@p0 = 0 or MONTH(a.CreatedAt) = @p0) 
        //                           and year(a.CreatedAt) = @p1
        //               group by 
        //                   a.GrNumber

        //               select 
        //                   my.YearNumber,
        //                   my.[Month],
        //                   abs(cast(isnull(tl.AvgLeadTime, 0.00) as decimal(10,2))) as PerformanceReview --alias only to use shared DTO for trends
        //               from #MonthYear my
        //               left join (
        //                       select 	
        //                           year(min(a.StartDate)) as YearNumber,
        //                           month(min(a.StartDate)) as [Month],
        //                           avg(LeadTime) as AvgLeadTime
        //                       from #TblLeadTime a
        //                       group by
        //                           year(a.StartDate),
        //                           month(a.StartDate)
        //                       ) tl --summary lead time by monthyear
        //               on 
        //                   my.YearNumber = tl.YearNumber
        //                   and my.[Month] = tl.[Month];

        //                  	DROP TABLE #ListBsArea
        //                   DROP TABLE #ListPlant
        //                   DROP TABLE #PO
        //                   DROP TABLE #GTR
        //                   DROP TABLE #MonthYear
        //                      DROP TABLE #TblLeadTime
        //";

        //          var parameters = new List<object>();
        //          parameters.Add(string.IsNullOrWhiteSpace(month) ? "0" : month);
        //          parameters.Add(year);
        //          parameters.Add(string.IsNullOrWhiteSpace(bsAreas) ? "null" : bsAreas.Substring(0, 4));
        //          parameters.Add(string.IsNullOrWhiteSpace(plantIds) ? "null" : plantIds);

        //          if (!IsAdmin && !string.IsNullOrEmpty(email)) //&& string.IsNullOrEmpty(UserPlant) 
        //          {
        //              parameters.Add(email);
        //          }
        //          else
        //          {
        //              parameters.Add("null");
        //          }

        //          var Data = this.Database.SqlQuery<ReportTrendDTO>(query, parameters.ToArray()).ToList();

        //          var Return = new GeneralContentGR()
        //          {
        //              Error = false,
        //              Message = "OK",
        //              ListTrendReport = Data
        //          };
        //          return Return;
        //      }
        //      catch (Exception ex)
        //      {
        //          var Return = new GeneralContentGR()
        //          {
        //              Error = true,
        //              Message = ex.Message,
        //              ListTrendReport = null
        //          };
        //          return Return;
        //      }
        //  }

        public GeneralContentGR GetPOST(string PO_Number)
        {
            try
            {
                var Data = this.Database.SqlQuery<POHeaderDTO>(@"
					SELECT [Id] AS IdPO
		              ,[IdRequest]
		              ,[PO_Number]
		              ,[PO_Date]
		              ,[DeliveryDate]
		              ,[PO_STATUS]
		              ,[Shipment]
		              ,[InvPostingDate]
		              ,[GRDate]
		              ,[DeliveryDocDate]
		              ,[VendorId]
		              ,[VendorName]
		              ,[VendorNpwp]
		              ,[Currency]
		              ,[TermOfPayment]
		              ,[SubTotal]
		              ,[SubTotalTax10]
		              ,[PICName]
		              ,[PICEmail]
		              ,[PO_ReceiptDate]
		              ,[PO_ReleaseDate]
		              ,[PO_ConfirmedDate]
		              ,[PO_ProcessedDate]
		              ,[PO_DeliveryDate]
		              ,[InvoiceNo]
		              ,[POLineItem]
		              ,[PurchasingGroup]
		              ,[POType]
		              ,[CreatedBy]
		              ,[CreatedOn]
		              ,[UpdatedBy]
		              ,[UpdatedOn]
		              ,[IsDeleted]
		              ,[IsActive]
		              ,[RevNo]
		              ,[suratketerangantidakpotongpajak]
		              ,[PurchasingDocType]
		              ,[CreateBySAP]
		              ,[PurchOrganization]
		              ,[CompanyCode]
		              ,[ADDRNUMBER]
		              ,[PR_Branch]
		              ,( SELECT ISNULL(
							STUFF(
									(
										SELECT '; ' + ISNULL(EBAN.ERNAM,'') FROM POST_APPS.dbo.STG_EBAN  EBAN  WHERE PO.PO_Number = EBAN.EBELN
										 FOR XML PATH('') 
									), 1, 1, ''
								)
						, '') ) as RequestorSAP
		            FROM TempViewPO PO WHERE PO.PO_Number = @p0", PO_Number)
                    .ToList();
                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    ListDataPOHeader = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListDataPOHeader = null
                };
                return Return;
            }
        }

        public GeneralContentGR GetVendorId(string search = null)
        {
            try
            {
                var query = GRVendor.AsQueryable();
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(x => x.VendorName.Contains(search));
                }
                var Data = query.Select(p => new GRVendorDTO
                {
                    VendorName = p.VendorName,
                    VendorId = p.VendorId
                }).ToList();

                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    ListGRVendor = Data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListGRVendor = null
                };
                return Return;
            }
        }
        // Tambahan Desfara End
        // Tambahan Desfara - Get distinct EGR users dari RequestorSAP
        //public GeneralContentGR GetEGRUserList(string search = null)
        //{
        //    try
        //    {
        //        // 1. Ambil semua RequestorSAP dari TempViewPO
        //        var requestors = GRTempViewPO
        //            .Where(x => x.RequestorSAP != null && x.RequestorSAP != "")
        //            .Select(x => x.RequestorSAP)
        //            .ToList();

        //        // 2. Split dan flatten jadi list individual SAP User ID
        //        var allUserIds = requestors
        //            .SelectMany(x => x.Split(','))
        //            .Select(x => x.Trim())
        //            .Where(x => !string.IsNullOrEmpty(x))
        //            .Distinct()
        //            .ToList();

        //        // 3. JOIN ke EmployeeMaster - PERBAIKAN DI SINI
        //        // Ambil dulu semua data ke memory dengan AsEnumerable()
        //        var users = GREMPloyeeMasters
        //            .AsEnumerable() 
        //            .Where(x => allUserIds.Contains(x.SAP_USER_ID))
        //            .Select(x => new GREGRUserDTO
        //            {
        //                SAP_USER_ID = x.SAP_USER_ID,
        //                Employee_Name = x.Employee_Name
        //            })
        //            .ToList();

        //        // 4. Kalau ada search keyword, filter
        //        if (!string.IsNullOrEmpty(search))
        //        {
        //            users = users
        //                .Where(x =>
        //                    (x.SAP_USER_ID != null && x.SAP_USER_ID.ToLower().Contains(search.ToLower())) ||
        //                    (x.Employee_Name != null && x.Employee_Name.ToLower().Contains(search.ToLower()))
        //                )
        //                .ToList();
        //        }

        //        // 5. Urutkan berdasarkan SAP_USER_ID
        //        var Data = users.OrderBy(x => x.SAP_USER_ID).ToList();

        //        var Return = new GeneralContentGR()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            ListEGRUser = Data
        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContentGR()
        //        {
        //            Error = true,
        //            Message = ex.Message,
        //            ListEGRUser = null
        //        };
        //        return Return;
        //    }
        //}


        // START zenitlaena
        public GeneralContentGR GetEGRUserList(string search = null)
        {
            try
            {
                //var requestorString = GRTempViewPO
                //    .Where(x => !string.IsNullOrEmpty(x.RequestorSAP))
                //    .Select(x => x.RequestorSAP)
                //    .Distinct()
                //    .ToList();

                //var allUserIds = requestorString
                //    .SelectMany(x => x.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                //    .Select(x => x.Trim())
                //    .Distinct()
                //    .ToList();

                //var query = GREMPloyeeMasters
                //    .Where(x => allUserIds.Contains(x.SAP_USER_ID));

                //if (!string.IsNullOrEmpty(search))
                //{
                //    var searchLower = search.ToLower();
                //    query = query.Where(x =>
                //        x.SAP_USER_ID.ToLower().Contains(searchLower) ||
                //        x.Employee_Name.ToLower().Contains(searchLower)
                //    );
                //}

                //var users = query
                //    .OrderBy(x => x.SAP_USER_ID)
                //    .Select(x => new GREGRUserDTO
                //    {
                //        SAP_USER_ID = x.SAP_USER_ID,
                //        Employee_Name = x.Employee_Name
                //    })
                //    .ToList();


                var query =
                    from ph in GRPRHeader
                    join em in GREMPloyeeMasters
                        on ph.EUEmail equals em.Email
                    select new
                    {
                        em.Email,
                        em.SAP_USER_ID,
                        em.Employee_Name
                    };

                if (!string.IsNullOrEmpty(search))
                {
                    var searchLower = search.ToLower();
                    query = query.Where(x =>
                        x.SAP_USER_ID.ToLower().Contains(searchLower) ||
                        x.Employee_Name.ToLower().Contains(searchLower)
                    );
                }

                var users = query
                    .Distinct()
                    .OrderBy(x => x.SAP_USER_ID)
                    .Select(x => new GREGRUserDTO
                    {
                        SAP_USER_ID = x.SAP_USER_ID,
                        Employee_Name = x.Employee_Name,
                        Employee_Email = x.Email
                    })
                    .ToList();

                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    ListEGRUser = users
                };

                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListEGRUser = null
                };
                return Return;
            }
        }
        // END
        // Tambahan Optimasi Desfara

        //   public VPRScoringInfoDTO GetVendorPerformance(
        //       string dateStart = null,
        //       string dateEnd = null,
        //       string email = null,
        //       string bsAreas = null,
        //       string plantIds = null,
        //       string vendorIds = null
        //       )
        //   {
        //       if (bsAreas == "null")
        //           bsAreas = null;
        //       if (plantIds == "null")
        //           plantIds = null;

        //       string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //       bool IsAdmin = false;
        //       string UserPlant = string.Empty;

        //       List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                       .Select(s => s.Trim())
        //                       .ToList();

        //       if (AdminList.Count > 0)
        //       {
        //           IsAdmin = AdminList.Contains(email);
        //       }

        //       var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
        //       if (emp != null)
        //       {
        //           var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
        //           if (EmpPlant != null)
        //           {
        //               UserPlant = EmpPlant.PlantId;

        //               //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
        //               //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
        //           }
        //       }

        //       if (!IsAdmin)
        //       {
        //           bsAreas = null;
        //       }

        //       var query = @"
        //                   CREATE TABLE #ListBsArea (BsArea VARCHAR(4));
        //                   CREATE TABLE #ListPlant (PlantId VARCHAR(4));
        //                   CREATE TABLE #ListVendor (VendorId VARCHAR(100));
        //                   ";

        //       //make bsArea, plantIds, vendorIds to List
        //       List<string> bsAreaList = new List<string>();
        //       if (!string.IsNullOrWhiteSpace(bsAreas))
        //       {
        //           bsAreaList = bsAreas.Split(',').ToList();
        //       }

        //       List<string> plantIdList = new List<string>();
        //       if (!string.IsNullOrWhiteSpace(plantIds))
        //       {
        //           plantIdList = plantIds.Split(',').ToList();
        //       }

        //       List<string> vendorIdList = new List<string>();
        //       if (!string.IsNullOrWhiteSpace(vendorIds))
        //       {
        //           vendorIdList = vendorIds.Split(',').ToList();
        //       }

        //       foreach (var area in bsAreaList)
        //       {
        //           query += @" 
        //                   INSERT INTO #ListBsArea VALUES ('" + area.Trim().Substring(0, 4) + "');";
        //       }

        //       foreach (var plant in plantIdList)
        //       {
        //           query += @" 
        //                   INSERT INTO #ListPlant VALUES ('" + plant.Trim().Substring(0, 4) + "');";
        //       }

        //       foreach (var vendor in vendorIdList)
        //       {
        //           query += @" 
        //                   INSERT INTO #ListVendor VALUES ('" + vendor.Trim() + "');";
        //       }

        //       query += @"

        //                   DECLARE @AvgVendorPerformance decimal(10,2);
        //                   DECLARE @TotalVerySatisfied int;
        //                   DECLARE @TotalSatisfied int;
        //                   DECLARE @TotalUnsatisfied int;
        //                   DECLARE @TotalPoor int;
        //                   DECLARE @Total int;

        //                   SELECT 
        //                       status_categories.Status,
        //                       COALESCE(COUNT(gtr.PerformanceReview), 0) AS Count,
        //                       COALESCE(gtr.PerformanceReview, 0) AS PerformanceReview,
        //                       CASE 
        //                           WHEN total_counts.TotalCount = 0 THEN 0
        //                           ELSE COALESCE(COUNT(gtr.PerformanceReview) * 100.0 / total_counts.TotalCount, 0)
        //                       END AS Percentage
        //                   INTO #Performance
        //                   FROM
        //                   (
        //                       -- Generating all possible status categories
        //                       SELECT 'Poor' AS Status
        //                       UNION ALL SELECT 'Unsatisfied'
        //                       UNION ALL SELECT 'Satisfied'
        //                       UNION ALL SELECT 'Very Satisfied'
        //                   ) AS status_categories
        //                   LEFT JOIN
        //                   (	
        //                       SELECT (
        //                           CASE 
        //                            WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.3) + (PriceCompetitiveness * 0.2) + (VendorResponseTime * 0.15)
        //                               WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.1) + (VendorResponseTime * 0.1) + (SafetyComplance * 0.2)
        //                               ELSE ''
        //                           END
        //                       ) AS PerformanceReview
        //                       FROM GRTr g 
        //                       LEFT JOIN POST_APPS.dbo.TrPO g2 ON g.IdPO = g2.Id
        //                     LEFT JOIN ( SELECT DISTINCT EBELN, ERNAM FROM POST_APPS.dbo.STG_EBAN ) EBAN ON g2.PO_Number = EBAN.EBELN 
        //                       LEFT JOIN EmployeeMaster em ON (
        //                           CASE 
        //                               WHEN EBAN.ERNAM = 'IDOCADMIN' 
        //                               THEN g2.CreateBySAP
        //                               WHEN EBAN.ERNAM = '' OR EBAN.ERNAM IS NULL
        //                               THEN (
        //                                   SELECT TOP 1 em.SAP_User_ID
        //                                   FROM POST_APPS.dbo.TrItem
        //                                   LEFT JOIN dbo.PRHeader ph ON TrItem.PR_Number = ph.PrNumberSAP
        //                                   LEFT JOIN dbo.EmployeeMaster em ON ph.Email = em.Email
        //                                   WHERE g2.Id = TrItem.IdPO
        //                               )
        //                               ELSE EBAN.ERNAM
        //                           END
        //                       ) = em.SAP_User_ID
        //                       LEFT JOIN (SELECT IdPO, Id, Destination FROM POST_APPS.dbo.TrItem Group By IdPO, Id, Destination) gri ON g.IdItem = gri.Id
        //                       WHERE
        //                           1=1
        //                           AND g.IsCancel IS NULL 
        //                   --        AND YEAR(g.CreatedAt) = YEAR(GETDATE())
        //                           AND (
        //                         (@p6 = 'null' AND YEAR(g.CreatedAt) = YEAR(GETDATE()))
        //                         OR (@p6 = '' AND g.CreatedAt >= @p0 AND g.CreatedAt < DATEADD(DAY, 1, @p1))
        //                     )
        //                            AND (@p2 = 'null' or em.Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea))

        //                           AND (@p3 = 'null' or gri.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
        //                            AND (@p4 = 'null' or em.Email = @p4)

        //                           AND (@p5 = 'null' or g2.VendorId IN (SELECT VendorId FROM #ListVendor GROUP BY VendorId))
        //                   ) AS gtr ON status_categories.Status = 
        //                       CASE 
        //                           WHEN gtr.PerformanceReview > 0 AND gtr.PerformanceReview <= 1.50 THEN 'Poor'
        //                           WHEN gtr.PerformanceReview >= 1.51 AND gtr.PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //                           WHEN gtr.PerformanceReview >= 2.51 AND gtr.PerformanceReview <= 3.25 THEN 'Satisfied'
        //                           WHEN gtr.PerformanceReview >= 3.26 AND gtr.PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //                           ELSE ''
        //                       END
        //                   LEFT JOIN 
        //                   (
        //                       -- Getting the total count for all statuses
        //                       SELECT COUNT(*) AS TotalCount
        //                       FROM (
        //                           SELECT (
        //                               CASE 
        //                                WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.3) + (PriceCompetitiveness * 0.2) + (VendorResponseTime * 0.15)
        //                                   WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.1) + (VendorResponseTime * 0.1) + (SafetyComplance * 0.2)
        //                                   ELSE ''
        //                               END
        //                           ) AS PerformanceReview
        //                           FROM GRTr g 
        //                           LEFT JOIN POST_APPS.dbo.TrPO g2 ON g.IdPO = g2.Id
        //                         LEFT JOIN ( SELECT DISTINCT EBELN, ERNAM FROM POST_APPS.dbo.STG_EBAN ) EBAN ON g2.PO_Number = EBAN.EBELN 
        //                           LEFT JOIN EmployeeMaster em ON (
        //                               CASE 
        //                                   WHEN EBAN.ERNAM = 'IDOCADMIN' 
        //                                   THEN g2.CreateBySAP
        //                                   WHEN EBAN.ERNAM = '' OR EBAN.ERNAM IS NULL
        //                                   THEN (
        //                                       SELECT TOP 1 em.SAP_User_ID
        //                                       FROM POST_APPS.dbo.TrItem
        //                                       LEFT JOIN dbo.PRHeader ph ON TrItem.PR_Number = ph.PrNumberSAP
        //                                       LEFT JOIN dbo.EmployeeMaster em ON ph.Email = em.Email
        //                                       WHERE g2.Id = TrItem.IdPO
        //                                   )
        //                                   ELSE EBAN.ERNAM
        //                               END
        //                           ) = em.SAP_User_ID
        //                           LEFT JOIN (SELECT IdPO, Id, Destination FROM POST_APPS.dbo.TrItem Group By IdPO, Id, Destination) gri ON g.IdItem = gri.Id
        //                           WHERE
        //                               1=1
        //                               AND g.IsCancel IS NULL 
        //                   --        AND YEAR(g.CreatedAt) = YEAR(GETDATE())
        //                           AND (
        //                         (@p6 = 'null' AND YEAR(g.CreatedAt) = YEAR(GETDATE()))
        //                         OR (@p6 = '' AND g.CreatedAt >= @p0 AND g.CreatedAt < DATEADD(DAY, 1, @p1))
        //                     )
        //                            AND (@p2 = 'null' or em.Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea))
        //                           -- AND (@p2 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea)) +'%')
        //                           AND (@p3 = 'null' or gri.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
        //                            AND (@p4 = 'null' or em.Email = @p4)
        //                          -- AND (@p4 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@p4) +'%')
        //                           AND (@p5 = 'null' or g2.VendorId IN (SELECT VendorId FROM #ListVendor GROUP BY VendorId))
        //                       ) AS total_counts
        //                   ) AS total_counts ON 1=1
        //                   GROUP BY 
        //                       status_categories.Status, gtr.PerformanceReview, total_counts.TotalCount

        //                   IF (SELECT SUM([Count]) FROM #Performance) = 0
        //		BEGIN
        //			SET @AvgVendorPerformance = 0;
        //		END
        //	ELSE
        //		BEGIN
        //			SELECT @AvgVendorPerformance = SUM(PerformanceReview * [Count]) / SUM([Count]) FROM #Performance
        //		END

        //                   SELECT @TotalVerySatisfied = SUM([Count]) FROM #Performance WHERE [Status] = 'Very Satisfied'
        //                   SELECT @TotalSatisfied = SUM([Count]) FROM #Performance WHERE [Status] = 'Satisfied'
        //                   SELECT @TotalUnsatisfied = SUM([Count]) FROM #Performance WHERE [Status] = 'Unsatisfied'
        //                   SELECT @TotalPoor = SUM([Count]) FROM #Performance WHERE [Status] = 'Poor'
        //                   SELECT @Total = SUM([Count]) FROM #Performance

        //                   SELECT 
        //                     @AvgVendorPerformance as AvgVendorPerformance,
        //                     @TotalVerySatisfied as  TotalVerySatisfied,
        //                     @TotalSatisfied as TotalSatisfied,
        //                     @TotalUnsatisfied as TotalUnsatisfied,
        //                     @TotalPoor as TotalPoor,
        //                     @Total as Total


        //                   DROP TABLE #Performance;
        //                   DROP TABLE #ListBsArea;
        //                   DROP TABLE #ListPlant;
        //                   DROP TABLE #ListVendor;
        //";

        //       var parameters = new List<object>();
        //       if (!string.IsNullOrEmpty(dateStart) && dateStart != "null")
        //       {
        //           parameters.Add(dateStart);
        //       }
        //       else
        //       {
        //           parameters.Add("1990-01-01");
        //       }
        //       if (!string.IsNullOrEmpty(dateEnd) && dateEnd != "null")
        //       {
        //           parameters.Add(dateEnd);
        //       }
        //       else
        //       {
        //           parameters.Add("1990-01-01");
        //       }
        //       parameters.Add(string.IsNullOrWhiteSpace(bsAreas) ? "null" : bsAreas.Substring(0, 4));
        //       parameters.Add(string.IsNullOrWhiteSpace(plantIds) ? "null" : plantIds);

        //       if (!IsAdmin && !string.IsNullOrEmpty(email)) //&& string.IsNullOrEmpty(UserPlant)
        //       {
        //           parameters.Add(email);
        //       }
        //       else
        //       {
        //           parameters.Add("null");
        //       }

        //       parameters.Add(string.IsNullOrWhiteSpace(vendorIds) ? "null" : vendorIds);

        //       if (
        //           (!string.IsNullOrEmpty(dateStart) && dateStart == "null")
        //           || (!string.IsNullOrEmpty(dateEnd) && dateEnd == "null")
        //           )
        //       {
        //           parameters.Add("null");
        //       }
        //       else
        //       {
        //           parameters.Add(string.Empty);
        //       }

        //       string q = query.ToString();
        //       var avg = this.Database.SqlQuery<VPRScoringInfoDTO>(query, parameters.ToArray()).FirstOrDefault();

        //       return avg;
        //   }

        //public VPRScoringInfoDTO GetVendorPerformance(
        //      string dateStart = null,
        //      string dateEnd = null,
        //      string email = null,
        //      string bsAreas = null,
        //      string plantIds = null,
        //      string vendorIds = null,
        //      string param = null // zenitlaena
        //  )
        //{
        //    if (bsAreas == "null") bsAreas = null;
        //    if (plantIds == "null") plantIds = null;
        //    if (vendorIds == "null") vendorIds = null;

        //    string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //    bool isAdmin = false;

        //    if (!string.IsNullOrEmpty(GRAdmins) && !string.IsNullOrEmpty(email))
        //    {
        //        var adminList = GRAdmins
        //            .Split(',')
        //            .Select(x => x.Trim())
        //            .ToList();

        //        isAdmin = adminList.Contains(email);
        //    }

        //    if (!isAdmin)
        //    {
        //        bsAreas = null;
        //    }

        //    // START zenitlaena 2602062038

        //    List<string> bsAreaList = null;
        //    List<string> plantIdList = null;
        //    List<string> vendorIdList = null;

        //    if (!string.IsNullOrEmpty(bsAreas))
        //    {
        //        bsAreaList = bsAreas.Split(',').Select(x => x.Trim().Substring(0, Math.Min(4, x.Trim().Length))).ToList();
        //    }

        //    if (!string.IsNullOrEmpty(plantIds))
        //    {
        //        plantIdList = plantIds.Split(',').Select(x => x.Trim().Substring(0, Math.Min(4, x.Trim().Length))).ToList();
        //    }

        //    if (!string.IsNullOrEmpty(vendorIds))
        //    {
        //        vendorIdList = vendorIds.Split(',').Select(x => x.Trim()).ToList();
        //    }

        //    //// START zenitlaena 2602062038 strict 
        //    //var sql = @"
        //    //        DECLARE @BsAreasTable TABLE (BsArea VARCHAR(10));
        //    //        DECLARE @PlantIdsTable TABLE (PlantId VARCHAR(10));
        //    //        DECLARE @VendorIdsTable TABLE (VendorId VARCHAR(50));

        //    //        IF @BsAreas IS NOT NULL
        //    //            INSERT INTO @BsAreasTable SELECT value FROM STRING_SPLIT(@BsAreas, ',');

        //    //        IF @PlantIds IS NOT NULL
        //    //            INSERT INTO @PlantIdsTable SELECT value FROM STRING_SPLIT(@PlantIds, ',');

        //    //        IF @VendorIds IS NOT NULL
        //    //            INSERT INTO @VendorIdsTable SELECT value FROM STRING_SPLIT(@VendorIds, ',');

        //    //        WITH PO_CTE AS (
        //    //            SELECT DISTINCT 
        //    //                vpi.Id, 
        //    //                vpi.IdPO, 
        //    //                vpi.POItem, 
        //    //                vpi.Destination, 
        //    //                vp.VendorId, 
        //    //                vp.RequestorSAP
        //    //            FROM TempViewPO vp
        //    //            INNER JOIN dbo.ViewPOItem vpi ON vp.Id = vpi.IdPO
        //    //            LEFT JOIN dbo.EmployeeMaster em ON vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
        //    //            WHERE
        //    //                (NOT EXISTS (SELECT 1 FROM @PlantIdsTable) OR vpi.Destination IN (SELECT PlantId FROM @PlantIdsTable))
        //    //                AND (NOT EXISTS (SELECT 1 FROM @VendorIdsTable) OR vp.VendorId IN (SELECT VendorId FROM @VendorIdsTable))
        //    //                AND (NOT EXISTS (SELECT 1 FROM @BsAreasTable) OR em.Business_Area IN (SELECT BsArea FROM @BsAreasTable))
        //    //                AND (@Email IS NULL OR EXISTS (SELECT 1 FROM dbo.EmployeeMaster em2 WHERE em2.Email = @Email AND vp.RequestorSAP LIKE '%' + em2.SAP_User_ID + '%'))
        //    //                AND vp.CompanyCode = '1000'
        //    //                AND vp.PurchOrganization IN ('1001', '1002')
        //    //                AND vp.PO_DATE >= '2022-01-01'
        //    //                AND EXISTS (
        //    //                    SELECT 1 
        //    //                    FROM POST_APPS_MITRAL.dbo.UserPlant up 
        //    //                    WHERE up.PlantCode = vpi.Destination 
        //    //                      AND up.IsActive = 1
        //    //                )
        //    //                AND EXISTS (
        //    //                    SELECT 1 
        //    //                    FROM POST_APPS_MITRAL.dbo.PurchasingDoc pd 
        //    //                    WHERE pd.PurchasingDocType = vp.PurchasingDocType 
        //    //                      AND pd.IsActive = 1
        //    //                )
        //    //        ),
        //    //        GTR_CTE AS (
        //    //            SELECT
        //    //                gtr.Id,
        //    //                gtr.SHE,
        //    //                gtr.Quality,
        //    //                gtr.Delivery,
        //    //                gtr.PriceCompetitiveness,
        //    //                gtr.VendorResponseTime,
        //    //                gtr.SafetyComplance,
        //    //                gtr.CreatedAt,
        //    //                gtr.IsCancel, 
        //    //                CASE 
        //    //                    WHEN gtr.SHE = 0 THEN
        //    //                        (gtr.Quality * 0.35) +
        //    //                        (gtr.Delivery * 0.30) +
        //    //                        (gtr.PriceCompetitiveness * 0.20) +
        //    //                        (gtr.VendorResponseTime * 0.15)
        //    //                    WHEN gtr.SHE = 1 THEN
        //    //                        (gtr.Quality * 0.35) +
        //    //                        (gtr.Delivery * 0.25) +
        //    //                        (gtr.PriceCompetitiveness * 0.10) +
        //    //                        (gtr.VendorResponseTime * 0.10) +
        //    //                        (gtr.SafetyComplance * 0.20)
        //    //                END AS PerformanceReview
        //    //            FROM dbo.GRTr gtr
        //    //            INNER JOIN PO_CTE po
        //    //                ON gtr.IdItem = po.Id
        //    //                AND gtr.POItem = po.POItem
        //    //            WHERE
        //    //                (gtr.IsSAP IS NULL OR gtr.IsSAP = '')
        //    //                AND (@DateStart IS NULL OR gtr.CreatedAt >= @DateStart)
        //    //                AND (@DateEnd IS NULL OR gtr.CreatedAt < DATEADD(DAY, 1, @DateEnd))
        //    //                AND (
        //    //                    (@Param = 'completed' AND (gtr.IsCancel IS NULL OR LTRIM(RTRIM(gtr.IsCancel)) = ''))
        //    //                    OR (@Param = 'rejected' AND gtr.IsCancel = 'X')
        //    //                    OR (@Param = 'ytd' OR @Param IS NULL OR @Param = '')
        //    //                )
        //    //        ),
        //    //        PerformanceStatus AS (
        //    //            SELECT
        //    //                PerformanceReview,
        //    //                CASE
        //    //                    WHEN PerformanceReview > 0 AND PerformanceReview <= 1.50 THEN 'Poor'
        //    //                    WHEN PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //    //                    WHEN PerformanceReview <= 3.25 THEN 'Satisfied'
        //    //                    WHEN PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //    //                END AS Status
        //    //            FROM GTR_CTE
        //    //        )
        //    //        SELECT
        //    //            ISNULL(AVG(PerformanceReview), 0) AS AvgVendorPerformance,
        //    //            ISNULL(SUM(CASE WHEN Status = 'Very Satisfied' THEN 1 ELSE 0 END), 0) AS TotalVerySatisfied,
        //    //            ISNULL(SUM(CASE WHEN Status = 'Satisfied' THEN 1 ELSE 0 END), 0) AS TotalSatisfied,
        //    //            ISNULL(SUM(CASE WHEN Status = 'Unsatisfied' THEN 1 ELSE 0 END), 0) AS TotalUnsatisfied,
        //    //            ISNULL(SUM(CASE WHEN Status = 'Poor' THEN 1 ELSE 0 END), 0) AS TotalPoor,
        //    //            ISNULL(COUNT(*), 0) AS Total
        //    //        FROM PerformanceStatus
        //    //        WHERE Status IS NOT NULL;
        //    //        ";
        //    //// END zenitlaena 2602062038
        //    ///

        //    //// udah bener cuma masih berat
        //    //var sql = @"
        //    //    DECLARE @BsAreasTable TABLE (BsArea VARCHAR(10));
        //    //    DECLARE @PlantIdsTable TABLE (PlantId VARCHAR(10));
        //    //    DECLARE @VendorIdsTable TABLE (VendorId VARCHAR(50));

        //    //    IF @BsAreas IS NOT NULL
        //    //        INSERT INTO @BsAreasTable SELECT value FROM STRING_SPLIT(@BsAreas, ',');

        //    //    IF @PlantIds IS NOT NULL
        //    //        INSERT INTO @PlantIdsTable SELECT value FROM STRING_SPLIT(@PlantIds, ',');

        //    //    IF @VendorIds IS NOT NULL
        //    //        INSERT INTO @VendorIdsTable SELECT value FROM STRING_SPLIT(@VendorIds, ',');

        //    //    WITH EBAN_Base AS (
        //    //        SELECT DISTINCT EBELN, ERNAM 
        //    //        FROM POST_APPS_MITRAL.dbo.STG_EBAN
        //    //    ),
        //    //    EBAN_Summary AS (
        //    //        SELECT 
        //    //            EBELN,
        //    //            MIN(ERNAM) AS FirstERNAM,
        //    //            STUFF((
        //    //                SELECT ',' + e2.ERNAM
        //    //                FROM EBAN_Base e2
        //    //                WHERE e2.EBELN = base.EBELN
        //    //                FOR XML PATH('')), 1, 1, ''
        //    //            ) AS CombinedERNAM
        //    //        FROM EBAN_Base base
        //    //        GROUP BY EBELN
        //    //    ),
        //    //    PO_CTE AS (
        //    //        SELECT DISTINCT
        //    //            vpi.Id,
        //    //            vpi.IdPO,
        //    //            vpi.POItem,
        //    //            vpi.Destination,
        //    //            vp.VendorId,
        //    //            Req.RequestorSAP,
        //    //            em.Business_Area
        //    //        FROM POST_APPS_MITRAL.dbo.TrPO vp
        //    //        INNER JOIN POST_APPS_MITRAL.dbo.TrItem vpi ON vp.Id = vpi.IdPO
        //    //        LEFT JOIN EBAN_Summary ebs ON vp.PO_Number = ebs.EBELN
        //    //        OUTER APPLY (
        //    //            SELECT 
        //    //                CASE 
        //    //                    WHEN ebs.FirstERNAM = 'IDOCADMIN' THEN vp.CreateBySAP
        //    //                    WHEN ISNULL(ebs.FirstERNAM, '') = '' THEN (
        //    //                        SELECT TOP 1 em2.SAP_User_ID
        //    //                        FROM POST_APPS_MITRAL.dbo.TrItem ti
        //    //                        JOIN Proc_PR_MM_SM.dbo.PRHeader ph2 ON ti.PR_Number = ph2.PrNumberSAP
        //    //                        JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em2 ON ph2.Email = em2.Email
        //    //                        WHERE ti.IdPO = vp.Id
        //    //                    )
        //    //                    ELSE ebs.CombinedERNAM
        //    //                END AS RequestorSAP
        //    //        ) Req
        //    //        LEFT JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em ON em.SAP_User_ID = Req.RequestorSAP
        //    //        WHERE
        //    //            (NOT EXISTS (SELECT 1 FROM @PlantIdsTable) OR vpi.Destination IN (SELECT PlantId FROM @PlantIdsTable))
        //    //            AND (NOT EXISTS (SELECT 1 FROM @VendorIdsTable) OR vp.VendorId IN (SELECT VendorId FROM @VendorIdsTable))
        //    //            AND (NOT EXISTS (SELECT 1 FROM @BsAreasTable) OR em.Business_Area IN (SELECT BsArea FROM @BsAreasTable))
        //    //            AND (@Email IS NULL OR EXISTS (
        //    //                SELECT 1 FROM Proc_PR_MM_SM.dbo.EmployeeMaster em2 
        //    //                WHERE em2.Email = @Email AND em2.SAP_User_ID = Req.RequestorSAP
        //    //            ))
        //    //            AND vp.CompanyCode = '1000'
        //    //            AND vp.PurchOrganization IN ('1001', '1002')
        //    //            AND vp.PO_DATE >= '2022-01-01'
        //    //            AND EXISTS (
        //    //                SELECT 1
        //    //                FROM POST_APPS_MITRAL.dbo.UserPlant up
        //    //                WHERE up.PlantCode = vpi.Destination
        //    //                    AND up.IsActive = 1
        //    //            )
        //    //            AND EXISTS (
        //    //                SELECT 1
        //    //                FROM POST_APPS_MITRAL.dbo.PurchasingDoc pd
        //    //                WHERE pd.PurchasingDocType = vp.PurchasingDocType
        //    //                    AND pd.IsActive = 1
        //    //            )
        //    //    ),
        //    //    GTR_CTE AS (
        //    //        SELECT
        //    //            gtr.Id,
        //    //            gtr.SHE,
        //    //            gtr.Quality,
        //    //            gtr.Delivery,
        //    //            gtr.PriceCompetitiveness,
        //    //            gtr.VendorResponseTime,
        //    //            gtr.SafetyComplance,
        //    //            gtr.CreatedAt,
        //    //            gtr.IsCancel,
        //    //            CASE
        //    //                WHEN gtr.SHE = 0 THEN
        //    //                    (gtr.Quality * 0.35) +
        //    //                    (gtr.Delivery * 0.30) +
        //    //                    (gtr.PriceCompetitiveness * 0.20) +
        //    //                    (gtr.VendorResponseTime * 0.15)
        //    //                WHEN gtr.SHE = 1 THEN
        //    //                    (gtr.Quality * 0.35) +
        //    //                    (gtr.Delivery * 0.25) +
        //    //                    (gtr.PriceCompetitiveness * 0.10) +
        //    //                    (gtr.VendorResponseTime * 0.10) +
        //    //                    (gtr.SafetyComplance * 0.20)
        //    //            END AS PerformanceReview
        //    //        FROM Proc_PR_MM_SM.dbo.GRTr gtr
        //    //        INNER JOIN PO_CTE po
        //    //            ON gtr.IdItem = po.Id
        //    //            AND gtr.POItem = po.POItem
        //    //        WHERE
        //    //            (gtr.IsSAP IS NULL OR gtr.IsSAP = '')
        //    //            AND (@DateStart IS NULL OR gtr.CreatedAt >= @DateStart)
        //    //            AND (@DateEnd IS NULL OR gtr.CreatedAt < DATEADD(DAY, 1, @DateEnd))
        //    //            AND (
        //    //                (@Param = 'completed' AND (gtr.IsCancel IS NULL OR LTRIM(RTRIM(gtr.IsCancel)) = ''))
        //    //                OR (@Param = 'rejected' AND gtr.IsCancel = 'X')
        //    //                OR (@Param = 'ytd' OR @Param IS NULL OR @Param = '')
        //    //            )
        //    //    ),
        //    //    PerformanceStatus AS (
        //    //        SELECT
        //    //            PerformanceReview,
        //    //            CASE
        //    //                WHEN PerformanceReview > 0 AND PerformanceReview <= 1.50 THEN 'Poor'
        //    //                WHEN PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //    //                WHEN PerformanceReview <= 3.25 THEN 'Satisfied'
        //    //                WHEN PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //    //            END AS Status
        //    //        FROM GTR_CTE
        //    //    )
        //    //    SELECT
        //    //        ISNULL(AVG(PerformanceReview), 0) AS AvgVendorPerformance,
        //    //        ISNULL(SUM(CASE WHEN Status = 'Very Satisfied' THEN 1 ELSE 0 END), 0) AS TotalVerySatisfied,
        //    //        ISNULL(SUM(CASE WHEN Status = 'Satisfied' THEN 1 ELSE 0 END), 0) AS TotalSatisfied,
        //    //        ISNULL(SUM(CASE WHEN Status = 'Unsatisfied' THEN 1 ELSE 0 END), 0) AS TotalUnsatisfied,
        //    //        ISNULL(SUM(CASE WHEN Status = 'Poor' THEN 1 ELSE 0 END), 0) AS TotalPoor,
        //    //        ISNULL(COUNT(*), 0) AS Total
        //    //    FROM PerformanceStatus
        //    //    WHERE Status IS NOT NULL;
        //    //";

        //    // yg asli cuma tambahan param

        //    //// START zenitlaena 2602062038
        //    //var sql = @"
        //    //        DECLARE @BsAreasTable TABLE (BsArea VARCHAR(10));
        //    //        DECLARE @PlantIdsTable TABLE (PlantId VARCHAR(10));
        //    //        DECLARE @VendorIdsTable TABLE (VendorId VARCHAR(50));

        //    //        IF @BsAreas IS NOT NULL
        //    //            INSERT INTO @BsAreasTable SELECT value FROM STRING_SPLIT(@BsAreas, ',');

        //    //        IF @PlantIds IS NOT NULL
        //    //            INSERT INTO @PlantIdsTable SELECT value FROM STRING_SPLIT(@PlantIds, ',');

        //    //        IF @VendorIds IS NOT NULL
        //    //            INSERT INTO @VendorIdsTable SELECT value FROM STRING_SPLIT(@VendorIds, ',');

        //    //        WITH PO_CTE AS (
        //    //            SELECT DISTINCT 
        //    //                vpi.Id, 
        //    //                vpi.IdPO, 
        //    //                vpi.POItem, 
        //    //                vpi.Destination, 
        //    //                vp.VendorId, 
        //    //                vp.RequestorSAP
        //    //            FROM TempViewPO vp
        //    //            INNER JOIN dbo.ViewPOItem vpi ON vp.Id = vpi.IdPO
        //    //            LEFT JOIN dbo.EmployeeMaster em ON vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
        //    //            WHERE
        //    //                (NOT EXISTS (SELECT 1 FROM @PlantIdsTable) OR vpi.Destination IN (SELECT PlantId FROM @PlantIdsTable))
        //    //                AND (NOT EXISTS (SELECT 1 FROM @VendorIdsTable) OR vp.VendorId IN (SELECT VendorId FROM @VendorIdsTable))
        //    //                AND (NOT EXISTS (SELECT 1 FROM @BsAreasTable) OR em.Business_Area IN (SELECT BsArea FROM @BsAreasTable))
        //    //                AND (@Email IS NULL OR EXISTS (SELECT 1 FROM dbo.EmployeeMaster em2 WHERE em2.Email = @Email AND vp.RequestorSAP LIKE '%' + em2.SAP_User_ID + '%'))
        //    //        ),
        //    //        GTR_CTE AS (
        //    //            SELECT
        //    //                gtr.Id,
        //    //                gtr.SHE,
        //    //                gtr.Quality,
        //    //                gtr.Delivery,
        //    //                gtr.PriceCompetitiveness,
        //    //                gtr.VendorResponseTime,
        //    //                gtr.SafetyComplance,
        //    //                gtr.CreatedAt,
        //    //                CASE 
        //    //                    WHEN gtr.SHE = 0 THEN
        //    //                        (gtr.Quality * 0.35) +
        //    //                        (gtr.Delivery * 0.30) +
        //    //                        (gtr.PriceCompetitiveness * 0.20) +
        //    //                        (gtr.VendorResponseTime * 0.15)
        //    //                    WHEN gtr.SHE = 1 THEN
        //    //                        (gtr.Quality * 0.35) +
        //    //                        (gtr.Delivery * 0.25) +
        //    //                        (gtr.PriceCompetitiveness * 0.10) +
        //    //                        (gtr.VendorResponseTime * 0.10) +
        //    //                        (gtr.SafetyComplance * 0.20)
        //    //                END AS PerformanceReview
        //    //            FROM dbo.GRTr gtr
        //    //            INNER JOIN PO_CTE po
        //    //                ON gtr.IdItem = po.Id
        //    //                AND gtr.POItem = po.POItem
        //    //            WHERE
        //    //                (
        //    //                    (@Param = 'completed' AND (gtr.IsCancel IS NULL OR LTRIM(RTRIM(gtr.IsCancel)) = ''))
        //    //                    OR (@Param = 'rejected' AND gtr.IsCancel = 'X')
        //    //                    OR (@Param = 'ytd' OR @Param IS NULL OR @Param = '')
        //    //                )
        //    //                AND (gtr.IsSAP IS NULL OR gtr.IsSAP = '')
        //    //                AND (@DateStart IS NULL OR gtr.CreatedAt >= @DateStart)
        //    //                AND (@DateEnd IS NULL OR gtr.CreatedAt < DATEADD(DAY, 1, @DateEnd))
        //    //        ),
        //    //        PerformanceStatus AS (
        //    //            SELECT
        //    //                PerformanceReview,
        //    //                CASE
        //    //                    WHEN PerformanceReview > 0 AND PerformanceReview <= 1.50 THEN 'Poor'
        //    //                    WHEN PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //    //                    WHEN PerformanceReview <= 3.25 THEN 'Satisfied'
        //    //                    WHEN PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //    //                END AS Status
        //    //            FROM GTR_CTE
        //    //        )
        //    //        SELECT
        //    //            ISNULL(AVG(PerformanceReview), 0) AS AvgVendorPerformance,
        //    //            ISNULL(SUM(CASE WHEN Status = 'Very Satisfied' THEN 1 ELSE 0 END), 0) AS TotalVerySatisfied,
        //    //            ISNULL(SUM(CASE WHEN Status = 'Satisfied' THEN 1 ELSE 0 END), 0) AS TotalSatisfied,
        //    //            ISNULL(SUM(CASE WHEN Status = 'Unsatisfied' THEN 1 ELSE 0 END), 0) AS TotalUnsatisfied,
        //    //            ISNULL(SUM(CASE WHEN Status = 'Poor' THEN 1 ELSE 0 END), 0) AS TotalPoor,
        //    //            ISNULL(COUNT(*), 0) AS Total
        //    //        FROM PerformanceStatus
        //    //        WHERE Status IS NOT NULL;
        //    //        ";
        //    //// END zenitlaena 2602062038

        //    //// masih salah klo value nya 2

        //    //var sql = @" DECLARE @BsAreasTable TABLE (BsArea VARCHAR(10)); 
        //    //DECLARE @PlantIdsTable TABLE (PlantId VARCHAR(10));
        //    //DECLARE @VendorIdsTable TABLE (VendorId VARCHAR(50));

        //    //IF @BsAreas IS NOT NULL
        //    //    INSERT INTO @BsAreasTable SELECT TRIM(value) FROM STRING_SPLIT(@BsAreas, ',');

        //    //IF @PlantIds IS NOT NULL
        //    //    INSERT INTO @PlantIdsTable SELECT TRIM(value) FROM STRING_SPLIT(@PlantIds, ',');

        //    //IF @VendorIds IS NOT NULL
        //    //    INSERT INTO @VendorIdsTable SELECT TRIM(value) FROM STRING_SPLIT(@VendorIds, ',');

        //    //-- Ambil data EBAN sekali saja
        //    //WITH EBAN_Summary AS (
        //    //    SELECT 
        //    //        EBELN,
        //    //        MIN(ERNAM) AS FirstERNAM,
        //    //        STRING_AGG(ERNAM, ',') AS CombinedERNAM
        //    //    FROM POST_APPS_MITRAL.dbo.STG_EBAN
        //    //    GROUP BY EBELN
        //    //),
        //    //PO_CTE AS (
        //    //    SELECT
        //    //        vpi.Id,
        //    //        vpi.IdPO,
        //    //        vpi.POItem,
        //    //        vpi.Destination,
        //    //        vp.VendorId,
        //    //        COALESCE(
        //    //            CASE WHEN ebs.FirstERNAM = 'IDOCADMIN' THEN vp.CreateBySAP END,
        //    //            ebs.CombinedERNAM,
        //    //            (
        //    //                SELECT TOP 1 em2.SAP_User_ID
        //    //                FROM POST_APPS_MITRAL.dbo.TrItem ti
        //    //                JOIN Proc_PR_MM_SM.dbo.PRHeader ph2 ON ti.PR_Number = ph2.PrNumberSAP
        //    //                JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em2 ON ph2.Email = em2.Email
        //    //                WHERE ti.IdPO = vp.Id
        //    //            )
        //    //        ) AS RequestorSAP,
        //    //        em.Business_Area
        //    //    FROM POST_APPS_MITRAL.dbo.TrPO vp
        //    //    INNER JOIN POST_APPS_MITRAL.dbo.TrItem vpi ON vp.Id = vpi.IdPO
        //    //    LEFT JOIN EBAN_Summary ebs ON vp.PO_Number = ebs.EBELN
        //    //    LEFT JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em ON em.SAP_User_ID = COALESCE(
        //    //        CASE WHEN ebs.FirstERNAM = 'IDOCADMIN' THEN vp.CreateBySAP END,
        //    //        ebs.CombinedERNAM,
        //    //        (
        //    //            SELECT TOP 1 em2.SAP_User_ID
        //    //            FROM POST_APPS_MITRAL.dbo.TrItem ti
        //    //            JOIN Proc_PR_MM_SM.dbo.PRHeader ph2 ON ti.PR_Number = ph2.PrNumberSAP
        //    //            JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em2 ON ph2.Email = em2.Email
        //    //            WHERE ti.IdPO = vp.Id
        //    //        )
        //    //    )
        //    //    WHERE
        //    //        (NOT EXISTS (SELECT 1 FROM @PlantIdsTable) OR vpi.Destination IN (SELECT PlantId FROM @PlantIdsTable))
        //    //        AND (NOT EXISTS (SELECT 1 FROM @VendorIdsTable) OR vp.VendorId IN (SELECT VendorId FROM @VendorIdsTable))
        //    //        AND (NOT EXISTS (SELECT 1 FROM @BsAreasTable) OR em.Business_Area IN (SELECT BsArea FROM @BsAreasTable))
        //    //        AND (@Email IS NULL OR EXISTS (
        //    //            SELECT 1 FROM Proc_PR_MM_SM.dbo.EmployeeMaster em2 
        //    //            WHERE em2.Email = @Email AND em2.SAP_User_ID = COALESCE(
        //    //                CASE WHEN ebs.FirstERNAM = 'IDOCADMIN' THEN vp.CreateBySAP END,
        //    //                ebs.CombinedERNAM,
        //    //                (
        //    //                    SELECT TOP 1 em3.SAP_User_ID
        //    //                    FROM POST_APPS_MITRAL.dbo.TrItem ti
        //    //                    JOIN Proc_PR_MM_SM.dbo.PRHeader ph3 ON ti.PR_Number = ph3.PrNumberSAP
        //    //                    JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em3 ON ph3.Email = em3.Email
        //    //                    WHERE ti.IdPO = vp.Id
        //    //                )
        //    //            )
        //    //        ))
        //    //        AND vp.CompanyCode = '1000'
        //    //        AND vp.PurchOrganization IN ('1001','1002')
        //    //        AND vp.PO_DATE >= '2022-01-01'
        //    //        AND EXISTS (SELECT 1 FROM POST_APPS_MITRAL.dbo.UserPlant up WHERE up.PlantCode = vpi.Destination AND up.IsActive = 1)
        //    //        AND EXISTS (SELECT 1 FROM POST_APPS_MITRAL.dbo.PurchasingDoc pd WHERE pd.PurchasingDocType = vp.PurchasingDocType AND pd.IsActive = 1)
        //    //),
        //    //GTR_CTE AS (
        //    //    SELECT
        //    //        gtr.Id,
        //    //        gtr.SHE,
        //    //        gtr.Quality,
        //    //        gtr.Delivery,
        //    //        gtr.PriceCompetitiveness,
        //    //        gtr.VendorResponseTime,
        //    //        gtr.SafetyComplance,
        //    //        gtr.CreatedAt,
        //    //        gtr.IsCancel,
        //    //        CASE
        //    //            WHEN gtr.SHE = 0 THEN
        //    //                (gtr.Quality * 0.35) +
        //    //                (gtr.Delivery * 0.30) +
        //    //                (gtr.PriceCompetitiveness * 0.20) +
        //    //                (gtr.VendorResponseTime * 0.15)
        //    //            WHEN gtr.SHE = 1 THEN
        //    //                (gtr.Quality * 0.35) +
        //    //                (gtr.Delivery * 0.25) +
        //    //                (gtr.PriceCompetitiveness * 0.10) +
        //    //                (gtr.VendorResponseTime * 0.10) +
        //    //                (gtr.SafetyComplance * 0.20)
        //    //        END AS PerformanceReview
        //    //    FROM Proc_PR_MM_SM.dbo.GRTr gtr
        //    //    INNER JOIN PO_CTE po
        //    //        ON gtr.IdItem = po.Id
        //    //        AND gtr.POItem = po.POItem
        //    //    WHERE
        //    //        (gtr.IsSAP IS NULL OR gtr.IsSAP = '')
        //    //        AND (@DateStart IS NULL OR gtr.CreatedAt >= @DateStart)
        //    //        AND (@DateEnd IS NULL OR gtr.CreatedAt < DATEADD(DAY,1,@DateEnd))
        //    //        AND (
        //    //            (@Param = 'completed' AND (gtr.IsCancel IS NULL OR LTRIM(RTRIM(gtr.IsCancel)) = ''))
        //    //            OR (@Param = 'rejected' AND gtr.IsCancel = 'X')
        //    //            OR (@Param = 'ytd' OR @Param IS NULL OR @Param = '')
        //    //        )
        //    //),
        //    //PerformanceStatus AS (
        //    //    SELECT
        //    //        PerformanceReview,
        //    //        CASE
        //    //            WHEN PerformanceReview > 0 AND PerformanceReview <= 1.50 THEN 'Poor'
        //    //            WHEN PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //    //            WHEN PerformanceReview <= 3.25 THEN 'Satisfied'
        //    //            WHEN PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //    //        END AS Status
        //    //    FROM GTR_CTE
        //    //)
        //    //SELECT
        //    //    ISNULL(AVG(PerformanceReview),0) AS AvgVendorPerformance,
        //    //    ISNULL(SUM(CASE WHEN Status='Very Satisfied' THEN 1 ELSE 0 END),0) AS TotalVerySatisfied,
        //    //    ISNULL(SUM(CASE WHEN Status='Satisfied' THEN 1 ELSE 0 END),0) AS TotalSatisfied,
        //    //    ISNULL(SUM(CASE WHEN Status='Unsatisfied' THEN 1 ELSE 0 END),0) AS TotalUnsatisfied,
        //    //    ISNULL(SUM(CASE WHEN Status='Poor' THEN 1 ELSE 0 END),0) AS TotalPoor,
        //    //    ISNULL(COUNT(*),0) AS Total
        //    //FROM PerformanceStatus
        //    //WHERE Status IS NOT NULL;
        //    //";



        //    var sql = @"
        //        DECLARE @BsAreasTable TABLE (BsArea VARCHAR(10)); 
        //        DECLARE @PlantIdsTable TABLE (PlantId VARCHAR(10));
        //        DECLARE @VendorIdsTable TABLE (VendorId VARCHAR(50));

        //        IF @BsAreas IS NOT NULL
        //            INSERT INTO @BsAreasTable SELECT TRIM(value) FROM STRING_SPLIT(@BsAreas, ',');

        //        IF @PlantIds IS NOT NULL
        //            INSERT INTO @PlantIdsTable SELECT TRIM(value) FROM STRING_SPLIT(@PlantIds, ',');

        //        IF @VendorIds IS NOT NULL
        //            INSERT INTO @VendorIdsTable SELECT TRIM(value) FROM STRING_SPLIT(@VendorIds, ',');

        //        -- Ambil data EBAN sekali saja
        //        WITH EBAN_Summary AS (
        //            SELECT 
        //                EBELN,
        //                MIN(ERNAM) AS FirstERNAM,
        //                STRING_AGG(ERNAM, ',') AS CombinedERNAM
        //            FROM POST_APPS_MITRAL.dbo.STG_EBAN
        //            GROUP BY EBELN
        //        ),
        //        PO_CTE AS (
        //            SELECT
        //                vpi.Id,
        //                vpi.IdPO,
        //                vpi.POItem,
        //                vpi.Destination,
        //                vp.VendorId,
        //                vp.PO_Number,
        //                vp.CreateBySAP,
        //                ebs.FirstERNAM,
        //                ebs.CombinedERNAM
        //            FROM POST_APPS_MITRAL.dbo.TrPO vp
        //            INNER JOIN POST_APPS_MITRAL.dbo.TrItem vpi ON vp.Id = vpi.IdPO
        //            LEFT JOIN EBAN_Summary ebs ON vp.PO_Number = ebs.EBELN
        //            WHERE vp.CompanyCode = '1000'
        //                AND vp.PurchOrganization IN ('1001','1002')
        //                AND vp.PO_DATE >= '2022-01-01'
        //                AND (NOT EXISTS (SELECT 1 FROM @PlantIdsTable) OR vpi.Destination IN (SELECT PlantId FROM @PlantIdsTable))
        //                AND (NOT EXISTS (SELECT 1 FROM @VendorIdsTable) OR vp.VendorId IN (SELECT VendorId FROM @VendorIdsTable))
        //                AND EXISTS (SELECT 1 FROM POST_APPS_MITRAL.dbo.UserPlant up WHERE up.PlantCode = vpi.Destination AND up.IsActive = 1)
        //                AND EXISTS (SELECT 1 FROM POST_APPS_MITRAL.dbo.PurchasingDoc pd WHERE pd.PurchasingDocType = vp.PurchasingDocType AND pd.IsActive = 1)
        //        ),
        //        PO_With_Requestor AS (
        //            SELECT
        //                po.Id,
        //                po.IdPO,
        //                po.POItem,
        //                COALESCE(
        //                    CASE WHEN po.FirstERNAM = 'IDOCADMIN' THEN po.CreateBySAP END,
        //                    po.CombinedERNAM,
        //                    (
        //                        SELECT TOP 1 em2.SAP_User_ID
        //                        FROM POST_APPS_MITRAL.dbo.TrItem ti
        //                        JOIN Proc_PR_MM_SM.dbo.PRHeader ph2 ON ti.PR_Number = ph2.PrNumberSAP
        //                        JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em2 ON ph2.Email = em2.Email
        //                        WHERE ti.IdPO = po.IdPO
        //                    )
        //                ) AS RequestorSAP
        //            FROM PO_CTE po
        //        ),
        //        PO_Final AS (
        //            SELECT
        //                po.Id,
        //                po.POItem
        //            FROM PO_With_Requestor po
        //            WHERE EXISTS (
        //                SELECT 1 
        //                FROM Proc_PR_MM_SM.dbo.EmployeeMaster em
        //                WHERE em.SAP_User_ID = po.RequestorSAP
        //                    AND (@Email IS NULL OR em.Email = @Email)
        //                    AND (NOT EXISTS (SELECT 1 FROM @BsAreasTable) OR em.Business_Area IN (SELECT BsArea FROM @BsAreasTable))
        //            )
        //        ),
        //        GTR_CTE AS (
        //            SELECT
        //                gtr.Id,
        //                gtr.SHE,
        //                gtr.Quality,
        //                gtr.Delivery,
        //                gtr.PriceCompetitiveness,
        //                gtr.VendorResponseTime,
        //                gtr.SafetyComplance,
        //                gtr.CreatedAt,
        //                gtr.IsCancel,
        //                CASE
        //                    WHEN gtr.SHE = 0 THEN
        //                        (gtr.Quality * 0.35) +
        //                        (gtr.Delivery * 0.30) +
        //                        (gtr.PriceCompetitiveness * 0.20) +
        //                        (gtr.VendorResponseTime * 0.15)
        //                    WHEN gtr.SHE = 1 THEN
        //                        (gtr.Quality * 0.35) +
        //                        (gtr.Delivery * 0.25) +
        //                        (gtr.PriceCompetitiveness * 0.10) +
        //                        (gtr.VendorResponseTime * 0.10) +
        //                        (gtr.SafetyComplance * 0.20)
        //                END AS PerformanceReview
        //            FROM Proc_PR_MM_SM.dbo.GRTr gtr
        //            INNER JOIN PO_Final po
        //                ON gtr.IdItem = po.Id
        //                AND gtr.POItem = po.POItem
        //            WHERE (gtr.IsSAP IS NULL OR gtr.IsSAP = '')
        //                AND (@DateStart IS NULL OR gtr.CreatedAt >= @DateStart)
        //                AND (@DateEnd IS NULL OR gtr.CreatedAt < DATEADD(DAY,1,@DateEnd))
        //                AND (
        //                    (@Param = 'completed' AND (gtr.IsCancel IS NULL OR LTRIM(RTRIM(gtr.IsCancel)) = ''))
        //                    OR (@Param = 'rejected' AND gtr.IsCancel = 'X')
        //                    OR (@Param = 'ytd' OR @Param IS NULL OR @Param = '')
        //                )
        //        ),
        //        PerformanceStatus AS (
        //            SELECT
        //                PerformanceReview,
        //                CASE
        //                    WHEN PerformanceReview > 0 AND PerformanceReview <= 1.50 THEN 'Poor'
        //                    WHEN PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //                    WHEN PerformanceReview <= 3.25 THEN 'Satisfied'
        //                    WHEN PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //                END AS Status
        //            FROM GTR_CTE
        //        )
        //        SELECT
        //            ISNULL(AVG(PerformanceReview),0) AS AvgVendorPerformance,
        //            ISNULL(SUM(CASE WHEN Status='Very Satisfied' THEN 1 ELSE 0 END),0) AS TotalVerySatisfied,
        //            ISNULL(SUM(CASE WHEN Status='Satisfied' THEN 1 ELSE 0 END),0) AS TotalSatisfied,
        //            ISNULL(SUM(CASE WHEN Status='Unsatisfied' THEN 1 ELSE 0 END),0) AS TotalUnsatisfied,
        //            ISNULL(SUM(CASE WHEN Status='Poor' THEN 1 ELSE 0 END),0) AS TotalPoor,
        //            ISNULL(COUNT(*),0) AS Total
        //        FROM PerformanceStatus
        //        WHERE Status IS NOT NULL;
        //        ";


        //    var parameters = new[]
        //    {
        //        new SqlParameter("@DateStart",
        //            string.IsNullOrEmpty(dateStart) || dateStart == "null"
        //                ? (object)DBNull.Value
        //                : DateTime.Parse(dateStart)),

        //        new SqlParameter("@DateEnd",
        //            string.IsNullOrEmpty(dateEnd) || dateEnd == "null"
        //                ? (object)DBNull.Value
        //                : DateTime.Parse(dateEnd)),

        //        // START zenitlaena 2602062038
        //        new SqlParameter("@BsAreas",
        //            bsAreaList == null || bsAreaList.Count == 0
        //                ? (object)DBNull.Value
        //                : string.Join(",", bsAreaList)),

        //        new SqlParameter("@PlantIds",
        //            plantIdList == null || plantIdList.Count == 0
        //                ? (object)DBNull.Value
        //                : string.Join(",", plantIdList)),

        //        new SqlParameter("@VendorIds",
        //            vendorIdList == null || vendorIdList.Count == 0
        //                ? (object)DBNull.Value
        //                : string.Join(",", vendorIdList)),
        //        // END zenitlaena 2602062038

        //        new SqlParameter("@Email",
        //            (!isAdmin && !string.IsNullOrEmpty(email))
        //                ? email
        //                : (object)DBNull.Value),

        //        new SqlParameter("@Param",
        //            string.IsNullOrEmpty(param) || param == "null"
        //                ? (object)DBNull.Value
        //                : param.ToLower())
        //    };

        //    return this.Database
        //        .SqlQuery<VPRScoringInfoDTO>(sql, parameters)
        //        .FirstOrDefault();
        //}



        //public VPRScoringInfoDTO GetVendorPerformance(
        //    string dateStart = null,
        //    string dateEnd = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null,
        //    string vendorIds = null,
        //    string param = null // zenitlaena
        //)
        //{
        //    if (bsAreas == "null") bsAreas = null;
        //    if (plantIds == "null") plantIds = null;
        //    if (vendorIds == "null") vendorIds = null;

        //    string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //    bool isAdmin = false;

        //    if (!string.IsNullOrEmpty(GRAdmins) && !string.IsNullOrEmpty(email))
        //    {
        //        var adminList = GRAdmins
        //            .Split(',')
        //            .Select(x => x.Trim())
        //            .ToList();

        //        isAdmin = adminList.Contains(email);
        //    }

        //    //if (!isAdmin)
        //    //{
        //    //    bsAreas = null;
        //    //}

        //    // START zenitlaena 2602062038

        //    List<string> bsAreaList = null;
        //    List<string> plantIdList = null;
        //    List<string> vendorIdList = null;

        //    if (!string.IsNullOrEmpty(bsAreas))
        //    {
        //        bsAreaList = bsAreas.Split(',').Select(x => x.Trim().Substring(0, Math.Min(4, x.Trim().Length))).ToList();
        //    }

        //    if (!string.IsNullOrEmpty(plantIds))
        //    {
        //        plantIdList = plantIds.Split(',').Select(x => x.Trim().Substring(0, Math.Min(4, x.Trim().Length))).ToList();
        //    }

        //    if (!string.IsNullOrEmpty(vendorIds))
        //    {
        //        vendorIdList = vendorIds.Split(',').Select(x => x.Trim()).ToList();
        //    }

        //    var sql = @"
        //    DECLARE @BsAreasTable TABLE (BsArea VARCHAR(10));
        //    DECLARE @PlantIdsTable TABLE (PlantId VARCHAR(10));
        //    DECLARE @VendorIdsTable TABLE (VendorId VARCHAR(50));

        //    IF @BsAreas IS NOT NULL
        //        INSERT INTO @BsAreasTable
        //        SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@BsAreas, ',');

        //    IF @PlantIds IS NOT NULL
        //        INSERT INTO @PlantIdsTable
        //        SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@PlantIds, ',');

        //    IF @VendorIds IS NOT NULL
        //        INSERT INTO @VendorIdsTable
        //        SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@VendorIds, ',');

        //    -- =========================
        //    -- EBAN SUMMARY
        //    -- =========================
        //    WITH EBAN_Summary AS (
        //        SELECT 
        //            EBELN,
        //            MIN(ERNAM) AS FirstERNAM,
        //            STRING_AGG(ERNAM, ',') AS CombinedERNAM
        //        FROM POST_APPS_MITRAL.dbo.STG_EBAN
        //        GROUP BY EBELN
        //    ),

        //    -- =========================
        //    -- PO BASE
        //    -- =========================
        //    PO_CTE AS (
        //        SELECT
        //            vpi.Id,
        //            vpi.IdPO,
        //            vpi.POItem,
        //            vpi.Destination AS PlantId,
        //            vp.VendorId,
        //            vp.PO_Number,
        //            vp.CreateBySAP,
        //            ebs.FirstERNAM,
        //            ebs.CombinedERNAM
        //        FROM POST_APPS_MITRAL.dbo.TrPO vp
        //        JOIN POST_APPS_MITRAL.dbo.TrItem vpi ON vp.Id = vpi.IdPO
        //        LEFT JOIN EBAN_Summary ebs ON vp.PO_Number = ebs.EBELN
        //        WHERE vp.CompanyCode = '1000'
        //          AND vp.PurchOrganization IN ('1001','1002')
        //          AND vp.PO_DATE >= '2022-01-01'

        //          -- =========================
        //          -- FILTER PLANT (OPTIONAL)
        //          -- =========================
        //          AND (
        //                NOT EXISTS (SELECT 1 FROM @PlantIdsTable)
        //                OR vpi.Destination IN (SELECT PlantId FROM @PlantIdsTable)
        //              )

        //          -- =========================
        //          -- FILTER VENDOR (OPTIONAL)
        //          -- =========================
        //          AND (
        //                NOT EXISTS (SELECT 1 FROM @VendorIdsTable)
        //                OR vp.VendorId IN (SELECT VendorId FROM @VendorIdsTable)
        //              )
        //    ),

        //    -- =========================
        //    -- REQUESTOR RESOLUTION
        //    -- =========================
        //    PO_With_Requestor AS (
        //        SELECT
        //            po.Id,
        //            po.POItem,
        //            COALESCE(
        //                CASE WHEN po.FirstERNAM = 'IDOCADMIN' THEN po.CreateBySAP END,
        //                po.CombinedERNAM,
        //                (
        //                    SELECT TOP 1 em2.SAP_User_ID
        //                    FROM POST_APPS_MITRAL.dbo.TrItem ti
        //                    JOIN Proc_PR_MM_SM.dbo.PRHeader ph2
        //                        ON ti.PR_Number = ph2.PrNumberSAP
        //                    JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em2
        //                        ON ph2.EuEmail = em2.Email
        //                    WHERE ti.Id = po.Id
        //                )
        //            ) AS RequestorSAP
        //        FROM PO_CTE po
        //    ),

        //    -- =========================
        //    -- FINAL PO FILTER (ADMIN vs NON ADMIN)
        //    -- =========================
        //    PO_Final AS (
        //        SELECT
        //            po.Id,
        //            po.POItem
        //        FROM PO_With_Requestor po
        //        JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em
        //            ON em.SAP_User_ID = po.RequestorSAP
        //        WHERE
        //            -- =========================
        //            -- NON ADMIN WAJIB MILIK DIA
        //            -- =========================
        //            (
        //                @IsAdmin = 1
        //                OR (
        //                    @IsAdmin = 0
        //                    AND em.Email = @Email
        //                )
        //            )

        //            -- =========================
        //            -- FILTER BS AREA (OPTIONAL)
        //            -- =========================
        //            AND (
        //                NOT EXISTS (SELECT 1 FROM @BsAreasTable)
        //                OR em.Business_Area IN (SELECT BsArea FROM @BsAreasTable)
        //            )
        //    ),

        //    -- =========================
        //    -- GR TRANSACTION
        //    -- =========================
        //    GTR_CTE AS (
        //        SELECT
        //            gtr.Id,
        //            gtr.SHE,
        //            gtr.Quality,
        //            gtr.Delivery,
        //            gtr.PriceCompetitiveness,
        //            gtr.VendorResponseTime,
        //            gtr.SafetyComplance,
        //            gtr.CreatedAt,
        //            gtr.IsCancel,
        //            CASE
        //                WHEN gtr.SHE = 0 THEN
        //                    (gtr.Quality * 0.35) +
        //                    (gtr.Delivery * 0.30) +
        //                    (gtr.PriceCompetitiveness * 0.20) +
        //                    (gtr.VendorResponseTime * 0.15)
        //                ELSE
        //                    (gtr.Quality * 0.35) +
        //                    (gtr.Delivery * 0.25) +
        //                    (gtr.PriceCompetitiveness * 0.10) +
        //                    (gtr.VendorResponseTime * 0.10) +
        //                    (gtr.SafetyComplance * 0.20)
        //            END AS PerformanceReview
        //        FROM Proc_PR_MM_SM.dbo.GRTr gtr
        //        JOIN PO_Final po
        //            ON gtr.IdItem = po.Id
        //           AND gtr.POItem = po.POItem
        //        WHERE
        //            (gtr.IsSAP IS NULL OR gtr.IsSAP = '')

        //            -- =========================
        //            -- FILTER DATE (BASELINE)
        //            -- =========================
        //            AND (@DateStart IS NULL OR gtr.CreatedAt >= @DateStart)
        //            AND (@DateEnd IS NULL OR gtr.CreatedAt < DATEADD(DAY, 1, @DateEnd))

        //            -- =========================
        //            -- FILTER STATUS
        //            -- =========================
        //            AND (
        //                (@Param = 'completed' AND (gtr.IsCancel IS NULL OR LTRIM(RTRIM(gtr.IsCancel)) = ''))
        //                OR (@Param = 'rejected' AND gtr.IsCancel = 'X')
        //                OR (@Param = 'ytd')
        //            )
        //    ),

        //    -- =========================
        //    -- STATUS MAPPING
        //    -- =========================
        //    PerformanceStatus AS (
        //        SELECT
        //            PerformanceReview,
        //            CASE
        //                WHEN PerformanceReview > 0 AND PerformanceReview <= 1.50 THEN 'Poor'
        //                WHEN PerformanceReview <= 2.50 THEN 'Unsatisfied'
        //                WHEN PerformanceReview <= 3.25 THEN 'Satisfied'
        //                WHEN PerformanceReview <= 4.00 THEN 'Very Satisfied'
        //            END AS Status
        //        FROM GTR_CTE
        //    )

        //    -- =========================
        //    -- FINAL RESULT
        //    -- =========================
        //    SELECT
        //        ISNULL(AVG(PerformanceReview), 0) AS AvgVendorPerformance,
        //        ISNULL(SUM(CASE WHEN Status = 'Very Satisfied' THEN 1 ELSE 0 END), 0) AS TotalVerySatisfied,
        //        ISNULL(SUM(CASE WHEN Status = 'Satisfied' THEN 1 ELSE 0 END), 0) AS TotalSatisfied,
        //        ISNULL(SUM(CASE WHEN Status = 'Unsatisfied' THEN 1 ELSE 0 END), 0) AS TotalUnsatisfied,
        //        ISNULL(SUM(CASE WHEN Status = 'Poor' THEN 1 ELSE 0 END), 0) AS TotalPoor,
        //        COUNT(*) AS Total
        //    FROM PerformanceStatus
        //    WHERE Status IS NOT NULL;

        //                    ";


        //    var parameters = new[]
        //    {
        //        new SqlParameter("@DateStart",
        //            string.IsNullOrEmpty(dateStart) || dateStart == "null"
        //                ? (object)DBNull.Value
        //                : DateTime.Parse(dateStart)),

        //        new SqlParameter("@DateEnd",
        //            string.IsNullOrEmpty(dateEnd) || dateEnd == "null"
        //                ? (object)DBNull.Value
        //                : DateTime.Parse(dateEnd)),

        //        // START zenitlaena 2602062038
        //        new SqlParameter("@BsAreas",
        //            bsAreaList == null || bsAreaList.Count == 0
        //                ? (object)DBNull.Value
        //                : string.Join(",", bsAreaList)),

        //        new SqlParameter("@PlantIds",
        //            plantIdList == null || plantIdList.Count == 0
        //                ? (object)DBNull.Value
        //                : string.Join(",", plantIdList)),

        //        new SqlParameter("@VendorIds",
        //            vendorIdList == null || vendorIdList.Count == 0
        //                ? (object)DBNull.Value
        //                : string.Join(",", vendorIdList)),
        //        // END zenitlaena 2602062038

        //        new SqlParameter("@IsAdmin", isAdmin ? 1 : 0),

        //        new SqlParameter("@Email",
        //            (!isAdmin && !string.IsNullOrEmpty(email))
        //                ? email
        //                : (object)DBNull.Value),

        //        new SqlParameter("@Param",
        //            string.IsNullOrEmpty(param) || param == "null"
        //                ? (object)DBNull.Value
        //                : param.ToLower())
        //    };

        //    return this.Database
        //        .SqlQuery<VPRScoringInfoDTO>(sql, parameters)
        //        .FirstOrDefault();
        //}

        // START zenitlaena 260219
        public VPRScoringInfoDTO GetVendorPerformance(
           string dateStart = null,
           string dateEnd = null,
           string email = null,
           string createdBy = null,
           string bsAreas = null,
           string regions = null,
           string plantIds = null,
           string vendorIds = null,
           string param = null, // zenitlaena
           bool isAdmin = false,
           bool isPostViewer = false
       )
        {
            if (bsAreas == "null") bsAreas = null;
            if (regions == "null") regions = null;
            if (plantIds == "null") plantIds = null;
            if (vendorIds == "null") vendorIds = null;
            if (createdBy == "null") createdBy = null;

            // START zenitlaena 2602062038

            List<string> bsAreaList = null;
            List<string> regionList = null;
            List<string> plantIdList = null;
            List<string> vendorIdList = null;
            List<string> createdByList = null;


            if (!string.IsNullOrEmpty(bsAreas))
            {
                bsAreaList = bsAreas.Split(',').Select(x => x.Trim()).ToList();
            }

            if (!string.IsNullOrEmpty(regions))
            {
                regionList = regions.Split(',').Select(x => x.Trim()).ToList();
            }

            if (!string.IsNullOrEmpty(plantIds))
            {
                plantIdList = plantIds.Split(',').Select(x => x.Trim()).ToList();
            }

            if (!string.IsNullOrEmpty(vendorIds))
            {
                vendorIdList = vendorIds.Split(',').Select(x => x.Trim()).ToList();
            }

            if (!string.IsNullOrEmpty(createdBy))
            {
                if (isAdmin || isPostViewer)
                {
                    createdByList = createdBy.Split(',').Select(x => x.Trim()).ToList();
                }
                else
                {
                    createdByList = new List<string> { createdBy.Trim() };
                }
            }

            var sql = @"
               DECLARE @PlantIdsTable TABLE (PlantId VARCHAR(10));
               DECLARE @VendorIdsTable TABLE (VendorId VARCHAR(50));
               DECLARE @CreatedByTable TABLE (CreatedBy VARCHAR(50));
               DECLARE @PostViewerPlantTable TABLE (PlantId VARCHAR(10));
    
               IF @IsPostViewer = 1 AND @Email IS NOT NULL
               BEGIN
                   INSERT INTO @PostViewerPlantTable
                   SELECT DISTINCT up.PlantCode
                   FROM POST_APPS_MITRAL.dbo.UserPlant up
                   JOIN PROC_PR_MM_SM.dbo.EMPLOYEEMASTER em 
                      ON UPPER(up.userid) = UPPER(em.employee_xupj)
                   WHERE em.email = @Email
                   AND up.IsActive = '1'
               END

               IF @BsAreas IS NOT NULL OR @Regions IS NOT NULL
               BEGIN
                    INSERT INTO @PlantIdsTable
                    SELECT DISTINCT ma.PlantId
                    FROM [POST_APPS_MITRAL].[dbo].[Mapping_Area] ma
                    WHERE
                        (@BsAreas IS NULL OR ma.Area IN (
                            SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@BsAreas, ',')
                        ))
                        AND
                        (@Regions IS NULL OR ma.RegionOrSite IN (
                            SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@Regions, ',')
                        ))
                        AND
                        (@PlantIds IS NULL OR ma.PlantId IN (
                            SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@PlantIds, ',')
                        ))
                        AND
                        (@IsPostViewer = 0 OR ma.PlantId IN (
                            SELECT PlantId FROM @PostViewerPlantTable
                        ))
                END
                ELSE IF @IsPostViewer = 1
                BEGIN
                    INSERT INTO @PlantIdsTable
                    SELECT PlantId FROM @PostViewerPlantTable
                END

                IF @VendorIds IS NOT NULL
                    INSERT INTO @VendorIdsTable SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@VendorIds, ',');

                IF @CreatedBy IS NOT NULL
                    INSERT INTO @CreatedByTable SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@CreatedBy, ',');

                WITH EBAN_Summary AS (
                    SELECT
                        EBELN,
                        BANFN,
                        MIN(ERNAM) AS ERNAM
                    FROM POST_APPS_MITRAL.dbo.STG_EBAN
                    GROUP BY EBELN, BANFN
                ),

                PO_CTE AS (
                    SELECT
                        vpi.Id,
                        vpi.IdPO,
                        vpi.POItem,
                        vpi.Destination AS PlantId,
                        vp.VendorId,
                        vp.PO_Number,
                        vp.CreateBySAP,
                        ebs.ERNAM
                    FROM POST_APPS_MITRAL.dbo.TrPO vp
                    JOIN POST_APPS_MITRAL.dbo.TrItem vpi ON vp.Id = vpi.IdPO
                    LEFT JOIN EBAN_Summary ebs ON vp.PO_Number = ebs.EBELN
                    AND vpi.PR_Number = ebs.BANFN
                    WHERE vp.CompanyCode = '1000'
                      AND vp.PurchOrganization IN ('1001','1002')
                      AND vp.PO_DATE >= '2022-01-01'

                      AND (
                            NOT EXISTS (SELECT 1 FROM @PlantIdsTable)
                            OR vpi.Destination IN (SELECT PlantId FROM @PlantIdsTable)
                          )

                      AND (
                            NOT EXISTS (SELECT 1 FROM @VendorIdsTable)
                            OR vp.VendorId IN (SELECT VendorId FROM @VendorIdsTable)
                          )
                ),

                PO_With_Requestor AS (
                    SELECT
                        po.Id,
                        po.IdPO,
                        po.POItem,
                        COALESCE(
                            CASE WHEN po.ERNAM = 'IDOCADMIN' THEN po.CreateBySAP END,
                            CASE WHEN po.ERNAM = '' OR po.ERNAM IS NULL THEN
                                (
                                    SELECT TOP 1 em2.SAP_User_ID
                                    FROM POST_APPS_MITRAL.dbo.TrItem ti
                                    JOIN Proc_PR_MM_SM.dbo.PRHeader ph2
                                        ON ti.PR_Number = ph2.PrNumberSAP
                                    JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em2
                                        ON ph2.EUEmail = em2.Email
                                    WHERE ti.Id = po.Id
                                )
                            END,
                            po.ERNAM
                        ) AS RequestorSAP
                    FROM PO_CTE po
                ),
                    
                PO_Final AS (
                    SELECT
                        po.Id,
                        po.POItem
                    FROM PO_With_Requestor po
                    WHERE
                        (
                            (@IsAdmin = 1 AND (NOT EXISTS (SELECT 1 FROM @CreatedByTable) OR po.RequestorSAP IN (SELECT CreatedBy FROM @CreatedByTable)))
                            OR
                            (
                                (@IsPostViewer = 1 AND @IsAdmin = 0
                                 AND (NOT EXISTS (SELECT 1 FROM @CreatedByTable)
                                      OR po.RequestorSAP IN (SELECT CreatedBy FROM @CreatedByTable)))
                            )OR
                            (@IsAdmin = 0 AND @IsPostViewer = 0 AND EXISTS (SELECT 1 FROM @CreatedByTable) AND po.RequestorSAP IN (SELECT CreatedBy FROM @CreatedByTable))
                        )
                ),

                GTR_CTE AS (
                    SELECT
                        gtr.Id,
                        gtr.SHE,
                        gtr.Quality,
                        gtr.Delivery,
                        gtr.PriceCompetitiveness,
                        gtr.VendorResponseTime,
                        gtr.SafetyComplance,
                        gtr.CreatedAt,
                        gtr.IsCancel,
                        CASE
                            WHEN gtr.SHE = 0 THEN
                                (gtr.Quality * 0.35) +
                                (gtr.Delivery * 0.30) +
                                (gtr.PriceCompetitiveness * 0.20) +
                                (gtr.VendorResponseTime * 0.15)
                            ELSE
                                (gtr.Quality * 0.35) +
                                (gtr.Delivery * 0.25) +
                                (gtr.PriceCompetitiveness * 0.10) +
                                (gtr.VendorResponseTime * 0.10) +
                                (gtr.SafetyComplance * 0.20)
                        END AS AvgScore
                    FROM Proc_PR_MM_SM.dbo.GRTr gtr
                    JOIN PO_Final po
                        ON gtr.IdItem = po.Id
                       AND gtr.POItem = po.POItem
                    WHERE
                        (gtr.IsSAP IS NULL OR gtr.IsSAP = '')
                        AND (@DateStart IS NULL OR gtr.CreatedAt >= @DateStart)
                        AND (@DateEnd IS NULL OR gtr.CreatedAt < DATEADD(DAY, 1, @DateEnd))
                        AND (
                            (@Param = 'completed' AND (gtr.IsCancel IS NULL OR LTRIM(RTRIM(gtr.IsCancel)) = ''))
                            OR (@Param = 'rejected' AND gtr.IsCancel = 'X' AND (gtr.PerformanceReview IS NULL OR gtr.PerformanceReview = ''))
                            OR (@Param = 'ytd' AND ((gtr.IsCancel IS NULL OR LTRIM(RTRIM(gtr.IsCancel)) = '') OR (gtr.IsCancel = 'X' AND (gtr.PerformanceReview IS NULL OR gtr.PerformanceReview = ''))))
                        )
                ),
                PerformanceStatus AS (
                    SELECT
                        AvgScore,
                        CASE
                            WHEN AvgScore > 0 AND AvgScore <= 1.50 THEN 'Poor'
                            WHEN AvgScore >= 1.51 AND AvgScore <= 2.50 THEN 'Unsatisfied'
                            WHEN AvgScore >= 2.51 AND AvgScore <= 3.25 THEN 'Satisfied'
                            WHEN AvgScore >= 3.26 AND AvgScore <= 4.00 THEN 'Very Satisfied'
                            ELSE ''
                        END AS Status
                    FROM GTR_CTE
                )
                SELECT
                    ISNULL(AVG(AvgScore), 0) AS AvgVendorPerformance,
                    ISNULL(SUM(CASE WHEN Status = 'Very Satisfied' THEN 1 ELSE 0 END), 0) AS TotalVerySatisfied,
                    ISNULL(SUM(CASE WHEN Status = 'Satisfied' THEN 1 ELSE 0 END), 0) AS TotalSatisfied,
                    ISNULL(SUM(CASE WHEN Status = 'Unsatisfied' THEN 1 ELSE 0 END), 0) AS TotalUnsatisfied,
                    ISNULL(SUM(CASE WHEN Status = 'Poor' THEN 1 ELSE 0 END), 0) AS TotalPoor,
                    COUNT(*) AS Total
                FROM PerformanceStatus
                WHERE Status IS NOT NULL;
                ";
            var parameters = new[]
            {
                new SqlParameter("@DateStart",
                    string.IsNullOrEmpty(dateStart) || dateStart == "null"
                        ? (object)DBNull.Value
                        : DateTime.Parse(dateStart)),

                new SqlParameter("@DateEnd",
                    string.IsNullOrEmpty(dateEnd) || dateEnd == "null"
                        ? (object)DBNull.Value
                        : DateTime.Parse(dateEnd)),

                // START zenitlaena 2602062038
                new SqlParameter("@BsAreas",
                    bsAreaList == null || bsAreaList.Count == 0
                        ? (object)DBNull.Value
                        : string.Join(",", bsAreaList)),

                new SqlParameter("@Regions",
                    regionList == null || regionList.Count == 0
                        ? (object)DBNull.Value
                        : string.Join(",", regionList)),

                new SqlParameter("@PlantIds",
                    plantIdList == null || plantIdList.Count == 0
                        ? (object)DBNull.Value
                        : string.Join(",", plantIdList)),

                new SqlParameter("@VendorIds",
                    vendorIdList == null || vendorIdList.Count == 0
                        ? (object)DBNull.Value
                        : string.Join(",", vendorIdList)),

                new SqlParameter("@CreatedBy",
                    createdByList == null || createdByList.Count == 0
                        ? (object)DBNull.Value
                        : string.Join(",", createdByList)),

                new SqlParameter("@IsAdmin", isAdmin ? 1 : 0),
                new SqlParameter("@IsPostViewer", isPostViewer ? 1 : 0),
                new SqlParameter("@Email",string.IsNullOrEmpty(email) ? (object)DBNull.Value : email),
                new SqlParameter("@Param",
                    string.IsNullOrEmpty(param) || param == "null"
                        ? (object)DBNull.Value
                        : param.ToLower())
            };

            return this.Database
                .SqlQuery<VPRScoringInfoDTO>(sql, parameters)
                .FirstOrDefault();
        }
        // END

        //   public decimal GetGRProcessCycleTime(
        //       string dateStart = null,
        //       string dateEnd = null,
        //       string email = null,
        //       string bsAreas = null,
        //       string plantIds = null,
        //       string vendorIds = null
        //       )
        //   {
        //       if (bsAreas == "null")
        //           bsAreas = null;
        //       if (plantIds == "null")
        //           plantIds = null;

        //       string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //       bool IsAdmin = false;
        //       string UserPlant = string.Empty;

        //       List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                       .Select(s => s.Trim())
        //                       .ToList();

        //       if (AdminList.Count > 0)
        //       {
        //           IsAdmin = AdminList.Contains(email);
        //       }

        //       var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
        //       if (emp != null)
        //       {
        //           var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
        //           if (EmpPlant != null)
        //           {
        //               UserPlant = EmpPlant.PlantId;

        //               //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
        //               //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
        //           }
        //       }

        //       if (!IsAdmin)
        //       {
        //           bsAreas = null;
        //       }

        //       var query = @"
        //                   CREATE TABLE #ListBsArea (BsArea VARCHAR(4));
        //                   CREATE TABLE #ListPlant (PlantId VARCHAR(4));
        //                   CREATE TABLE #ListVendor (VendorId VARCHAR(100));
        //                   ";

        //       //make bsArea, plantIds, vendorIds to List
        //       List<string> bsAreaList = new List<string>();
        //       if (!string.IsNullOrWhiteSpace(bsAreas))
        //       {
        //           bsAreaList = bsAreas.Split(',').ToList();
        //       }

        //       List<string> plantIdList = new List<string>();
        //       if (!string.IsNullOrWhiteSpace(plantIds))
        //       {
        //           plantIdList = plantIds.Split(',').ToList();
        //       }

        //       List<string> vendorIdList = new List<string>();
        //       if (!string.IsNullOrWhiteSpace(vendorIds))
        //       {
        //           vendorIdList = vendorIds.Split(',').ToList();
        //       }

        //       foreach (var area in bsAreaList)
        //       {
        //           query += @" 
        //                   INSERT INTO #ListBsArea VALUES ('" + area.Trim().Substring(0, 4) + "');";
        //       }

        //       foreach (var plant in plantIdList)
        //       {
        //           query += @" 
        //                   INSERT INTO #ListPlant VALUES ('" + plant.Trim().Substring(0, 4) + "');";
        //       }

        //       foreach (var vendor in vendorIdList)
        //       {
        //           query += @" 
        //                   INSERT INTO #ListVendor VALUES ('" + vendor.Trim() + "');";
        //       }

        //       query += @"

        //                   DECLARE @AvgGRProcessLeadTime DECIMAL (10,2); 

        //                   SELECT
        //                       --a.GRNumber,
        //                       --MIN(a.CreatedAt) AS StartDate, 
        //                       --MAX(b.UploadedDate) AS EndDate,
        //                       ABS(DATEDIFF(MINUTE, MIN(a.CreatedAt), MAX(b.UploadedDate))) AS LeadTime
        //                   INTO #TblLeadTime
        //                   FROM dbo.GRTr a
        //                   INNER JOIN POST_APPS.dbo.TrRequestAttachment b
        //                       on a.IdItem = b.ItemID
        //                   LEFT JOIN TempViewPO g2 ON a.IdPO = g2.IdPO                        
        //                   LEFT JOIN (SELECT IdPO, Id, Destination FROM dbo.ViewPOItem Group By IdPO, Id, Destination) gri ON a.IdItem = gri.Id
        //                   WHERE 
        //                       (TRIM(a.IsCancel) <> 'X' OR a.IsCancel IS NULL)
        //                       AND b.CodeAttachment = 'BAST' 
        //                       AND b.IsActive = 1
        //                       AND b.IsRejected = 0
        //                       AND (
        //                           (@p6 = 'null' AND YEAR(a.CreatedAt) = YEAR(GETDATE()))
        //                           OR (@p6 = '' AND a.CreatedAt >= @p0 AND a.CreatedAt < DATEADD(DAY, 1, @p1))
        //                       )
        //                       AND (@p2 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea)) +'%')
        //                      -- AND (@p2 = 'null' OR em.Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea))
        //                       AND (@p3 = 'null' OR gri.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
        //                      AND (@p4 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@p4) +'%')
        //                    AND (@p5 = 'null' OR g2.VendorId IN (SELECT VendorId FROM #ListVendor GROUP BY VendorId))
        //                   GROUP BY 
        //                       a.GrNumber

        //                   SELECT @AvgGRProcessLeadTime = AVG(CAST(LeadTime AS BIGINT)) FROM #TblLeadTime;
        //                   SELECT ISNULL(@AvgGRProcessLeadTime, 0.00) AS AvgGRProcessLeadTime;

        //                   DROP TABLE #ListBsArea;
        //                   DROP TABLE #ListPlant;
        //                   DROP TABLE #TblLeadTime;
        //                   DROP TABLE #ListVendor;
        //";

        //       var parameters = new List<object>();
        //       if (!string.IsNullOrEmpty(dateStart) && dateStart != "null")
        //       {
        //           parameters.Add(dateStart);
        //       }
        //       else
        //       {
        //           parameters.Add("1990-01-01");
        //       }
        //       if (!string.IsNullOrEmpty(dateEnd) && dateEnd != "null")
        //       {
        //           parameters.Add(dateEnd);
        //       }
        //       else
        //       {
        //           parameters.Add("1990-01-01");
        //       }
        //       parameters.Add(string.IsNullOrWhiteSpace(bsAreas) ? "null" : bsAreas.Substring(0, 4));
        //       parameters.Add(string.IsNullOrWhiteSpace(plantIds) ? "null" : plantIds);
        //       parameters.Add(string.IsNullOrWhiteSpace(vendorIds) ? "null" : vendorIds);

        //       if (!IsAdmin && string.IsNullOrEmpty(UserPlant) && !string.IsNullOrEmpty(email))
        //       {
        //           parameters.Add(email);
        //       }
        //       else
        //       {
        //           parameters.Add("null");
        //       }

        //       if (
        //           (!string.IsNullOrEmpty(dateStart) && dateStart == "null")
        //           || (!string.IsNullOrEmpty(dateEnd) && dateEnd == "null")
        //           )
        //       {
        //           parameters.Add("null");
        //       }
        //       else
        //       {
        //           parameters.Add(string.Empty);
        //       }

        //       string q = query.ToString();
        //       var avg = this.Database.SqlQuery<decimal>(query, parameters.ToArray()).FirstOrDefault();

        //       return avg;
        //   }

        //        public decimal GetGRProcessCycleTime(
        //           string dateStart = null,
        //           string dateEnd = null,
        //           string email = null,
        //           string bsAreas = null,
        //           string plantIds = null,
        //           string vendorIds = null,
        //           string param = null
        //       )
        //        {
        //            if (bsAreas == "null") bsAreas = null;
        //            if (plantIds == "null") plantIds = null;
        //            if (vendorIds == "null") vendorIds = null;


        //            string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //            bool isAdmin = false;

        //            if (!string.IsNullOrEmpty(GRAdmins) && !string.IsNullOrEmpty(email))
        //            {
        //                var adminList = GRAdmins
        //                    .Split(',')
        //                    .Select(x => x.Trim())
        //                    .ToList();

        //                isAdmin = adminList.Contains(email);
        //            }

        //            // START zenitlaena 2602062038
        //            List<string> bsAreaList = null;
        //            List<string> plantIdList = null;
        //            List<string> vendorIdList = null;

        //            if (!string.IsNullOrEmpty(bsAreas))
        //            {
        //                bsAreaList = bsAreas.Split(',').Select(x => x.Trim().Substring(0, Math.Min(4, x.Trim().Length))).ToList();
        //            }

        //            if (!string.IsNullOrEmpty(plantIds))
        //            {
        //                plantIdList = plantIds.Split(',').Select(x => x.Trim().Substring(0, Math.Min(4, x.Trim().Length))).ToList();
        //            }

        //            if (!string.IsNullOrEmpty(vendorIds))
        //            {
        //                vendorIdList = vendorIds.Split(',').Select(x => x.Trim()).ToList();
        //            }


        //            var sql = @" 
        //DECLARE @PlantIdsTable TABLE (PlantId VARCHAR(10));
        //DECLARE @VendorIdsTable TABLE (VendorId VARCHAR(50));
        //DECLARE @BsAreasTable TABLE (BsArea VARCHAR(10));

        //IF @PlantIds IS NOT NULL
        //    INSERT INTO @PlantIdsTable SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@PlantIds, ',');

        //IF @VendorIds IS NOT NULL 
        //    INSERT INTO @VendorIdsTable SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@VendorIds, ',');

        //IF @BsAreas IS NOT NULL
        //    INSERT INTO @BsAreasTable SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@BsAreas, ',');

        //-- =========================
        //-- PO + EMPLOYEE FILTER
        //-- =========================
        //WITH PO_Final AS (
        //    SELECT
        //        vpi.Id,
        //        vpi.POItem,
        //        vp.VendorId,
        //        vp.RequestorSAP,
        //        vpi.Destination
        //    FROM TempViewPO vp
        //    INNER JOIN dbo.ViewPOItem vpi
        //        ON vp.Id = vpi.IdPO
        //    INNER JOIN dbo.EmployeeMaster em
        //        ON em.SAP_User_ID = vp.RequestorSAP
        //    WHERE
        //        (NOT EXISTS (SELECT 1 FROM @PlantIdsTable) OR vpi.Destination IN (SELECT PlantId FROM @PlantIdsTable))
        //        AND (NOT EXISTS (SELECT 1 FROM @VendorIdsTable) OR vp.VendorId IN (SELECT VendorId FROM @VendorIdsTable))
        //        AND (@IsAdmin = 1 OR (@IsAdmin = 0 AND em.Email = @Email))
        //        AND (NOT EXISTS (SELECT 1 FROM @BsAreasTable) OR em.Business_Area IN (SELECT BsArea FROM @BsAreasTable))
        //)

        //-- =========================
        //-- GR + BAST + LeadTime
        //-- =========================
        //, GR_BAST_CTE AS (
        //    SELECT
        //        g.GrNumber,
        //        MIN(g.CreatedAt) AS StartDate,
        //        MAX(a.UploadedDate) AS EndDate
        //    FROM dbo.GRTr g
        //    INNER JOIN POST_APPS.dbo.TrRequestAttachment a
        //        ON g.IdItem = a.ItemID
        //        AND a.CodeAttachment = 'BAST'
        //        AND a.IsActive = 1
        //        AND a.IsApprove = 1
        //        AND a.IsRejected = 0
        //        AND a.UploadedDate <= g.CreatedAt
        //    INNER JOIN PO_Final po
        //        ON g.IdItem = po.Id
        //        AND g.POItem = po.POItem
        //    WHERE
        //        (
        //            (@Param = 'completed' AND (g.IsCancel IS NULL OR LTRIM(RTRIM(g.IsCancel)) = ''))
        //            OR (@Param = 'rejected' AND g.IsCancel = 'X')
        //            OR (@Param = 'ytd')
        //        )
        //        AND (@DateStart IS NULL OR g.CreatedAt >= @DateStart)
        //        AND (@DateEnd IS NULL OR g.CreatedAt < DATEADD(DAY, 1, @DateEnd))
        //        AND (g.IsSAP IS NULL OR LTRIM(RTRIM(g.IsSAP)) = '')
        //    GROUP BY g.GrNumber
        //)

        //-- =========================
        //-- FINAL RESULT
        //-- =========================
        //SELECT
        //    ISNULL(
        //        AVG(
        //            CAST(ABS(DATEDIFF(MINUTE, StartDate, EndDate)) AS DECIMAL(10,2))
        //        ),
        //        0
        //    ) AS AvgGRProcessLeadTime
        //FROM GR_BAST_CTE;
        //";
        //            var parameters = new[]
        //            {
        //                 new SqlParameter("@DateStart",
        //                     string.IsNullOrEmpty(dateStart) || dateStart == "null"
        //                         ? (object)DBNull.Value
        //                         : DateTime.Parse(dateStart)),

        //                 new SqlParameter("@DateEnd",
        //                     string.IsNullOrEmpty(dateEnd) || dateEnd == "null"
        //                         ? (object)DBNull.Value
        //                         : DateTime.Parse(dateEnd)),

        //                 //new SqlParameter("@BsArea",
        //                 //    string.IsNullOrEmpty(bsAreas)
        //                 //        ? (object)DBNull.Value
        //                 //        : bsAreas.Substring(0, 4)),

        //                 //new SqlParameter("@PlantId",
        //                 //    string.IsNullOrEmpty(plantIds)
        //                 //        ? (object)DBNull.Value
        //                 //        : plantIds.Substring(0, 4)),

        //                 //new SqlParameter("@VendorId",
        //                 //    string.IsNullOrEmpty(vendorIds)
        //                 //        ? (object)DBNull.Value
        //                 //        : vendorIds),

        //                 //START zenitlaena 2602062038

        //                 new SqlParameter("@BsAreas",
        //                     bsAreaList == null || bsAreaList.Count == 0
        //                         ? (object)DBNull.Value
        //                         : string.Join(",", bsAreaList)),

        //                 new SqlParameter("@PlantIds",
        //                     plantIdList == null || plantIdList.Count == 0
        //                         ? (object)DBNull.Value
        //                         : string.Join(",", plantIdList)),

        //                 new SqlParameter("@VendorIds",
        //                     vendorIdList == null || vendorIdList.Count == 0
        //                         ? (object)DBNull.Value
        //                         : string.Join(",", vendorIdList)),

        //                 //END zenitlaena 2602062038

        //                 new SqlParameter("@IsAdmin", isAdmin ? 1 : 0),

        //                 new SqlParameter("@Email",
        //                     (!isAdmin && !string.IsNullOrEmpty(email))
        //                         ? email
        //                         : (object)DBNull.Value),

        //                 new SqlParameter("@Param",
        //                     string.IsNullOrEmpty(param) || param == "null"
        //                         ? (object)DBNull.Value
        //                         : param.ToLower())
        //             };

        //            return this.Database
        //                .SqlQuery<decimal>(sql, parameters)
        //                .FirstOrDefault();
        //        }

        //        // Tambahan Optimasi Desfara End

        // START zenitlaena 260219
        public decimal GetGRProcessCycleTime(
            string dateStart = null,
            string dateEnd = null,
            string email = null,
            string createdBy = null,
            string bsAreas = null,
            string regions = null,
            string plantIds = null,
            string vendorIds = null,
            string param = null,
            bool isAdmin = false,
            bool isPostViewer = false
        )
        {
            if (bsAreas == "null") bsAreas = null;
            if (regions == "null") regions = null;
            if (plantIds == "null") plantIds = null;
            if (vendorIds == "null") vendorIds = null;
            if (createdBy == "null") createdBy = null;

            List<string> bsAreaList = null;
            List<string> regionList = null;
            List<string> plantIdList = null;
            List<string> vendorIdList = null;
            List<string> createdByList = null;

            if (!string.IsNullOrEmpty(bsAreas))
            {
                bsAreaList = bsAreas.Split(',').Select(x => x.Trim()).ToList();
            }
            if (!string.IsNullOrEmpty(regions))
            {
                regionList = regions.Split(',').Select(x => x.Trim()).ToList();
            }
            if (!string.IsNullOrEmpty(plantIds))
            {
                plantIdList = plantIds.Split(',').Select(x => x.Trim()).ToList();
            }

            if (!string.IsNullOrEmpty(vendorIds))
            {
                vendorIdList = vendorIds.Split(',').Select(x => x.Trim()).ToList();
            }

            if (!string.IsNullOrEmpty(createdBy))
            {
                if (isAdmin || isPostViewer)
                {
                    createdByList = createdBy.Split(',').Select(x => x.Trim()).ToList();
                }
                else
                {
                    createdByList = new List<string> { createdBy.Trim() };
                }
            }

            var sql = @" 
                DECLARE @PlantIdsTable TABLE (PlantId VARCHAR(10));
                DECLARE @VendorIdsTable TABLE (VendorId VARCHAR(50));
                DECLARE @CreatedByTable TABLE (CreatedBy VARCHAR(50));
                DECLARE @PostViewerPlantTable TABLE (PlantId VARCHAR(10));

                IF @IsPostViewer = 1 AND @Email IS NOT NULL
                BEGIN
                   INSERT INTO @PostViewerPlantTable
                   SELECT DISTINCT up.PlantCode
                   FROM POST_APPS_MITRAL.dbo.UserPlant up
                   JOIN PROC_PR_MM_SM.dbo.EMPLOYEEMASTER em 
                       ON UPPER(up.userid) = UPPER(em.employee_xupj)
                   WHERE em.email = @Email
                   AND up.IsActive = '1'
                END

                IF @BsAreas IS NOT NULL OR @Regions IS NOT NULL
                BEGIN
                    INSERT INTO @PlantIdsTable
                    SELECT DISTINCT ma.PlantId
                    FROM [POST_APPS_MITRAL].[dbo].[Mapping_Area] ma
                    WHERE
                        (@BsAreas IS NULL OR ma.Area IN (
                            SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@BsAreas, ',')
                        ))
                        AND
                        (@Regions IS NULL OR ma.RegionOrSite IN (
                            SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@Regions, ',')
                        ))
                        AND
                        (@PlantIds IS NULL OR ma.PlantId IN (
                            SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@PlantIds, ',')
                        ))
                        AND
                        (@IsPostViewer = 0 OR ma.PlantId IN (
                            SELECT PlantId FROM @PostViewerPlantTable
                        ));
                END
                ELSE IF @IsPostViewer = 1
                BEGIN
                    INSERT INTO @PlantIdsTable
                    SELECT PlantId FROM @PostViewerPlantTable
                END

                IF @VendorIds IS NOT NULL 
                    INSERT INTO @VendorIdsTable SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@VendorIds, ',');

                IF @CreatedBy IS NOT NULL
                    INSERT INTO @CreatedByTable SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@CreatedBy, ',');

                WITH EBAN_Summary AS (
                    SELECT
                        EBELN,
                        BANFN,
                        MIN(ERNAM) AS ERNAM
                    FROM POST_APPS_MITRAL.dbo.STG_EBAN
                    GROUP BY EBELN, BANFN
                ),

                PO_CTE AS (
                    SELECT
                        vpi.Id,
                        vpi.IdPO,
                        vpi.POItem,
                        vpi.Destination AS PlantId,
                        vp.VendorId,
                        vp.PO_Number,
                        vp.CreateBySAP,
                        ebs.ERNAM
                    FROM POST_APPS_MITRAL.dbo.TrPO vp
                    JOIN POST_APPS_MITRAL.dbo.TrItem vpi ON vp.Id = vpi.IdPO
                    LEFT JOIN EBAN_Summary ebs ON vp.PO_Number = ebs.EBELN
                    AND vpi.PR_Number = ebs.BANFN
                    WHERE vp.CompanyCode = '1000'
                      AND vp.PurchOrganization IN ('1001','1002')
                      AND vp.PO_DATE >= '2022-01-01'
                      AND (NOT EXISTS (SELECT 1 FROM @PlantIdsTable) OR vpi.Destination IN (SELECT PlantId FROM @PlantIdsTable))
                      AND (NOT EXISTS (SELECT 1 FROM @VendorIdsTable) OR vp.VendorId IN (SELECT VendorId FROM @VendorIdsTable))
                ),

                PO_With_Requestor AS (
                    SELECT
                        po.Id,
                        po.IdPO,
                        po.POItem,
                        COALESCE(
                            CASE WHEN po.ERNAM = 'IDOCADMIN' THEN po.CreateBySAP END,
                            CASE WHEN po.ERNAM = '' OR po.ERNAM IS NULL THEN
                                (
                                    SELECT TOP 1 em2.SAP_User_ID
                                    FROM POST_APPS_MITRAL.dbo.TrItem ti
                                    JOIN Proc_PR_MM_SM.dbo.PRHeader ph2 ON ti.PR_Number = ph2.PrNumberSAP
                                    JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em2 ON ph2.EuEmail = em2.Email
                                    WHERE ti.Id = po.Id
                                )
                            END,
                            po.ERNAM
                        ) AS RequestorSAP
                    FROM PO_CTE po
                ),

                PO_Final AS (
                    SELECT po.Id, po.POItem
                    FROM PO_With_Requestor po
                    WHERE
                        (
                            (@IsAdmin = 1 AND (NOT EXISTS (SELECT 1 FROM @CreatedByTable) OR po.RequestorSAP IN (SELECT CreatedBy FROM @CreatedByTable)))
                            OR
                        (
                            (@IsPostViewer = 1 AND @IsAdmin = 0
                             AND (NOT EXISTS (SELECT 1 FROM @CreatedByTable)
                                  OR po.RequestorSAP IN (SELECT CreatedBy FROM @CreatedByTable)))
                        )OR
                        (@IsAdmin = 0 AND @IsPostViewer = 0 AND EXISTS (SELECT 1 FROM @CreatedByTable) AND po.RequestorSAP IN (SELECT CreatedBy FROM @CreatedByTable))
                    )
                ),

                GR_BAST_CTE AS (
                    SELECT
                        g.GrNumber,
                        MIN(g.CreatedAt) AS StartDate,
                        MAX(a.UploadedDate) AS EndDate
                    FROM Proc_PR_MM_SM.dbo.GRTr g
                    INNER JOIN POST_APPS.dbo.TrRequestAttachment a
                        ON g.IdItem = a.ItemID
                        AND a.CodeAttachment = 'BAST'
                        AND a.IsActive = 1
                        AND a.IsApprove = 1
                        AND a.IsRejected = 0
                        AND a.UploadedDate <= g.CreatedAt
                    INNER JOIN PO_Final po
                        ON g.IdItem = po.Id
                        AND g.POItem = po.POItem
                    WHERE
                        (g.IsSAP IS NULL OR LTRIM(RTRIM(g.IsSAP)) = '')
                        AND (@DateStart IS NULL OR g.CreatedAt >= @DateStart)
                        AND (@DateEnd IS NULL OR g.CreatedAt < DATEADD(DAY, 1, @DateEnd))
                        AND (
                            (@Param = 'completed' AND (g.IsCancel IS NULL OR LTRIM(RTRIM(g.IsCancel)) = ''))
                            OR (@Param = 'rejected' AND g.IsCancel = 'X' AND (g.PerformanceReview IS NULL OR g.PerformanceReview = ''))
                            OR (@Param = 'ytd' AND ((g.IsCancel IS NULL OR LTRIM(RTRIM(g.IsCancel)) = '') OR (g.IsCancel = 'X' AND (g.PerformanceReview IS NULL OR g.PerformanceReview = ''))))
                       
                        )
                    GROUP BY g.GrNumber
                )

                SELECT
                    ISNULL(
                        AVG(CAST(ABS(DATEDIFF(MINUTE, StartDate, EndDate)) AS DECIMAL(10,2))),
                        0
                    ) AS AvgGRProcessLeadTime
                FROM GR_BAST_CTE;
            ";

            var parameters = new[]
            {
                new SqlParameter("@DateStart",
                    string.IsNullOrEmpty(dateStart) || dateStart == "null"
                        ? (object)DBNull.Value
                        : DateTime.Parse(dateStart)),

                new SqlParameter("@DateEnd",
                    string.IsNullOrEmpty(dateEnd) || dateEnd == "null"
                        ? (object)DBNull.Value
                        : DateTime.Parse(dateEnd)),

                new SqlParameter("@BsAreas",
                    bsAreaList == null || bsAreaList.Count == 0
                        ? (object)DBNull.Value
                        : string.Join(",", bsAreaList)),

                new SqlParameter("@Regions",
                    regionList == null || regionList.Count == 0
                        ? (object)DBNull.Value
                        : string.Join(",", regionList)),

                new SqlParameter("@PlantIds",
                    plantIdList == null || plantIdList.Count == 0
                        ? (object)DBNull.Value
                        : string.Join(",", plantIdList)),

                new SqlParameter("@VendorIds",
                    vendorIdList == null || vendorIdList.Count == 0
                        ? (object)DBNull.Value
                        : string.Join(",", vendorIdList)),

                new SqlParameter("@CreatedBy",
                    createdByList == null || createdByList.Count == 0
                        ? (object)DBNull.Value
                        : string.Join(",", createdByList)),

                new SqlParameter("@IsAdmin", isAdmin ? 1 : 0),
                new SqlParameter("@IsPostViewer", isPostViewer ? 1 : 0),
                new SqlParameter("@Email",string.IsNullOrEmpty(email) ? (object)DBNull.Value : email),
                new SqlParameter("@Param",
                    string.IsNullOrEmpty(param) || param == "null"
                        ? (object)DBNull.Value
                        : param.ToLower())
            };

            return this.Database
                .SqlQuery<decimal>(sql, parameters)
                .FirstOrDefault();
        }
        // END

        public GeneralContentGR GetDashboardDetailInfo(
            string dateStart = null,
            string dateEnd = null,
            string email = null,
            string bsAreas = null,
            string plantIds = null,
            string vendorIds = null
            )
        {
            try
            {
                if (string.IsNullOrEmpty(bsAreas))
                {
                    bsAreas = "null";
                }
                if (string.IsNullOrEmpty(plantIds))
                {
                    plantIds = "null";
                }
                if (string.IsNullOrEmpty(vendorIds))
                {
                    vendorIds = "null";
                }

                var info = GetVendorPerformance(dateStart, dateEnd, email, bsAreas, plantIds, vendorIds);

                var data = new DashboarDetailInfo();
                if (info != null)
                {
                    data.AvgVendorPerformance = info.AvgVendorPerformance;
                    data.TotalVerySatisfied = info.TotalVerySatisfied;
                    data.TotalSatisfied = info.TotalSatisfied;
                    data.TotalUnsatisfied = info.TotalUnsatisfied;
                    data.TotalPoor = info.TotalPoor;
                    data.Total = info.Total;
                }
                else
                {
                    data.AvgVendorPerformance = 0.00M;
                    data.TotalVerySatisfied = 0;
                    data.TotalSatisfied = 0;
                    data.TotalUnsatisfied = 0;
                    data.TotalPoor = 0;
                    data.Total = 0;
                }

                data.AvgGRProcessCycleTime = GetGRProcessCycleTime(dateStart, dateEnd, email, bsAreas, plantIds, vendorIds);

                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    DashboarDetailInfo = data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    DashboarDetailInfo = null
                };
                return Return;
            }
        }


        // START zenitlaena 260213
        public GeneralContentGR GetAvgVPRInfo(
            string dateStart = null,
            string dateEnd = null,
            string email = null,
            string createdBy = null,
            string bsAreas = null,
            string regions = null,
            string plantIds = null,
            string vendorIds = null,
            string param = null,
            bool isAdmin = false,
            bool isPostViewer = false
            )
        {
            try
            {
                if (string.IsNullOrEmpty(bsAreas))
                {
                    bsAreas = "null";
                }
                if (string.IsNullOrEmpty(regions))
                {
                    regions = "null";
                }

                if (string.IsNullOrEmpty(plantIds))
                {
                    plantIds = "null";
                }
                if (string.IsNullOrEmpty(vendorIds))
                {
                    vendorIds = "null";
                }
                if (string.IsNullOrEmpty(createdBy) || createdBy == "undefined" || createdBy == "null")
                {
                    createdBy = null;
                }

                string userCreatedBy = string.Empty;
                string finalCreatedBy = string.Empty;

                var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
                if (emp != null)
                {
                    userCreatedBy = emp.SAP_USER_ID;
                }

                if (isAdmin || isPostViewer)
                {
                    finalCreatedBy = createdBy ?? "";
                }
                else
                {
                    finalCreatedBy = userCreatedBy;
                }

                var info = GetVendorPerformance(dateStart, dateEnd, email, finalCreatedBy, bsAreas, regions, plantIds, vendorIds, param, isAdmin, isPostViewer);

                var data = new DashboarDetailInfo();
                if (info != null)
                {
                    data.AvgVendorPerformance = info.AvgVendorPerformance;
                    data.TotalVerySatisfied = info.TotalVerySatisfied;
                    data.TotalSatisfied = info.TotalSatisfied;
                    data.TotalUnsatisfied = info.TotalUnsatisfied;
                    data.TotalPoor = info.TotalPoor;
                    data.Total = info.Total;
                }
                else
                {
                    data.AvgVendorPerformance = 0.00M;
                    data.TotalVerySatisfied = 0;
                    data.TotalSatisfied = 0;
                    data.TotalUnsatisfied = 0;
                    data.TotalPoor = 0;
                    data.Total = 0;
                }

                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    DashboarDetailInfo = data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    DashboarDetailInfo = null
                };
                return Return;
            }
        }
        // END

        //public GeneralContentGR GetAvgVPRInfo(
        //    string dateStart = null,
        //    string dateEnd = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null,
        //    string vendorIds = null,
        //    string param = null
        //    )
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(bsAreas))
        //        {
        //            bsAreas = "null";
        //        }
        //        if (string.IsNullOrEmpty(plantIds))
        //        {
        //            plantIds = "null";
        //        }
        //        if (string.IsNullOrEmpty(vendorIds))
        //        {
        //            vendorIds = "null";
        //        }

        //        var info = GetVendorPerformance(dateStart, dateEnd, email, bsAreas, plantIds, vendorIds, param);

        //        var data = new DashboarDetailInfo();
        //        if (info != null)
        //        {
        //            data.AvgVendorPerformance = info.AvgVendorPerformance;
        //            data.TotalVerySatisfied = info.TotalVerySatisfied;
        //            data.TotalSatisfied = info.TotalSatisfied;
        //            data.TotalUnsatisfied = info.TotalUnsatisfied;
        //            data.TotalPoor = info.TotalPoor;
        //            data.Total = info.Total;
        //        }
        //        else
        //        {
        //            data.AvgVendorPerformance = 0.00M;
        //            data.TotalVerySatisfied = 0;
        //            data.TotalSatisfied = 0;
        //            data.TotalUnsatisfied = 0;
        //            data.TotalPoor = 0;
        //            data.Total = 0;
        //        }

        //        var Return = new GeneralContentGR()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            DashboarDetailInfo = data
        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContentGR()
        //        {
        //            Error = true,
        //            Message = ex.Message,
        //            DashboarDetailInfo = null
        //        };
        //        return Return;
        //    }
        //}

        //public GeneralContentGR GetGRProcessCycleTimeInfo(
        //    string dateStart = null,
        //    string dateEnd = null,
        //    string email = null,
        //    string bsAreas = null,
        //    string plantIds = null,
        //    string vendorIds = null,
        //    string param = null
        //    )
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(bsAreas))
        //        {
        //            bsAreas = "null";
        //        }
        //        if (string.IsNullOrEmpty(plantIds))
        //        {
        //            plantIds = "null";
        //        }
        //        if (string.IsNullOrEmpty(vendorIds))
        //        {
        //            vendorIds = "null";
        //        }

        //        var data = new DashboarDetailInfo();
        //        data.AvgGRProcessCycleTime = GetGRProcessCycleTime(dateStart, dateEnd, email, bsAreas, plantIds, vendorIds, param);

        //        var Return = new GeneralContentGR()
        //        {
        //            Error = false,
        //            Message = "OK",
        //            DashboarDetailInfo = data
        //        };
        //        return Return;
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContentGR()
        //        {
        //            Error = true,
        //            Message = ex.Message,
        //            DashboarDetailInfo = null
        //        };
        //        return Return;
        //    }
        //}

        // START zenitlaena 260213
        public GeneralContentGR GetGRProcessCycleTimeInfo(
          string dateStart = null,
          string dateEnd = null,
          string email = null,
          string createdBy = null,
          string bsAreas = null,
          string regions = null,
          string plantIds = null,
          string vendorIds = null,
          string param = null,
          bool isAdmin = false,
          bool isPostViewer = false
          )
        {
            try
            {
                if (string.IsNullOrEmpty(bsAreas))
                {
                    bsAreas = "null";
                }
                if (string.IsNullOrEmpty(regions))
                {
                    regions = "null";
                }
                if (string.IsNullOrEmpty(plantIds))
                {
                    plantIds = "null";
                }
                if (string.IsNullOrEmpty(vendorIds))
                {
                    vendorIds = "null";
                }
                if (string.IsNullOrEmpty(createdBy) || createdBy == "undefined" || createdBy == "null")
                {
                    createdBy = null;
                }

                string userCreatedBy = string.Empty;
                string finalCreatedBy = string.Empty;

                var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
                if (emp != null)
                {
                    userCreatedBy = emp.SAP_USER_ID;
                }

                if (isAdmin || isPostViewer)
                {
                    finalCreatedBy = createdBy ?? "";
                }
                else
                {
                    finalCreatedBy = userCreatedBy;
                }

                var data = new DashboarDetailInfo();
                data.AvgGRProcessCycleTime = GetGRProcessCycleTime(dateStart, dateEnd, email, finalCreatedBy, bsAreas, regions, plantIds, vendorIds, param, isAdmin, isPostViewer);

                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    DashboarDetailInfo = data
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    DashboarDetailInfo = null
                };
                return Return;
            }
        }
        // END

        //public GeneralContentGR GetGRReportDtlDataTable(
        //  string dateStart,
        //  string dateEnd,
        //  string email,
        //  string bsAreas,
        //  string plantIds,
        //  string vendorIds,
        //  string param,
        //  bool export,
        //  int start,
        //  int length,
        //  string[] columns,
        //  string searchValue,
        //  int draw
        //  )
        //{
        //    try
        //    {
        //        using (var db = new Data.RepositoryFactory(new Data.GRContext()))
        //        {
        //            if (string.IsNullOrEmpty(bsAreas) || bsAreas == "undefined" || bsAreas == "null")
        //            {
        //                bsAreas = null;
        //            }
        //            if (string.IsNullOrEmpty(plantIds) || plantIds == "undefined" || plantIds == "null")
        //            {
        //                plantIds = null;
        //            }
        //            if (string.IsNullOrEmpty(vendorIds) || vendorIds == "undefined" || vendorIds == "null")
        //            {
        //                vendorIds = null;
        //            }

        //            string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
        //            bool IsAdmin = false;
        //            string UserPlant = string.Empty;
        //            string createdBy = string.Empty;

        //            List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //                            .Select(s => s.Trim())
        //                            .ToList();

        //            if (AdminList.Count > 0)
        //            {
        //                IsAdmin = AdminList.Contains(email);
        //            }

        //            //// Tambahan Desfara
        //            //if (!string.IsNullOrEmpty(bsAreas) &&
        //            //    bsAreas != "undefined" &&
        //            //    bsAreas != "null")
        //            //{
        //            //    bsAreas = bsAreas.Substring(0, 4);
        //            //}
        //            //else
        //            //{
        //            //    bsAreas = null;
        //            //}
        //            //// Tambahan Desfara End

        //            var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
        //            if (emp != null)
        //            {
        //                createdBy = emp.SAP_USER_ID;
        //                var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
        //                if (EmpPlant != null)
        //                {
        //                    //UserPlant = EmpPlant.PlantId;

        //                    //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
        //                    //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
        //                }
        //            }

        //            if (!string.IsNullOrEmpty(dateStart) && !string.IsNullOrEmpty(dateEnd))
        //            {
        //                string format = "yyyy-MM-dd";
        //                DateTime dtst = DateTime.ParseExact(dateStart, format, CultureInfo.InvariantCulture);
        //                DateTime dted = DateTime.ParseExact(dateEnd, format, CultureInfo.InvariantCulture);
        //            }

        //            // START zenitlaena 2602051222
        //            var totalCountParam = new SqlParameter("@TotalCount", SqlDbType.Int) { Direction = ParameterDirection.Output };

        //            var parameters = new List<SqlParameter>
        //            {
        //                new SqlParameter("@IsAdmin", IsAdmin),
        //                new SqlParameter("@createBy", createdBy ?? ""),
        //                new SqlParameter("@userPlant", UserPlant ?? ""),
        //                new SqlParameter("@bsArea", bsAreas ?? ""),
        //                new SqlParameter("@plantId", plantIds ?? ""),
        //                new SqlParameter("@vendorId", vendorIds ?? ""),
        //                new SqlParameter("@startDate", dateStart),
        //                new SqlParameter("@endDate", dateEnd),
        //                new SqlParameter("@searchValue", searchValue ?? ""),
        //                new SqlParameter("@columns", string.Join(",", columns)),
        //                new SqlParameter("@PageNumber", (start / length)),
        //                new SqlParameter("@PageSize", length),
        //                new SqlParameter("@method", (export ? "All" : "")),
        //                new SqlParameter("@type", param ?? ""),
        //                totalCountParam
        //            };

        //            db.DbContext.Database.CommandTimeout = 180;


        //            var query = @"exec [dbo].[SP_DetailGRReport_2026_02_03] 
        //                @IsAdmin, @createBy, @userPlant, @bsArea, @plantId, @vendorId, 
        //                @startDate, @endDate, @searchValue, @columns, @PageNumber, 
        //                @PageSize, @method, @type, @TotalCount OUTPUT";


        //            var data = db.DbContext.Database.SqlQuery<DashboarDetailTableDTO>(query, parameters.ToArray()).ToList();

        //            int totalRecords = (int)totalCountParam.Value;

        //            // END zenitlaena 2602051222

        //            return new GeneralContentGR()
        //            {
        //                Error = false,
        //                Message = "OK",
        //                DashboarDetailTable = data,
        //                TotalRecords = totalRecords,
        //                TotalFilteredRecords = totalRecords
        //            };
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        var Return = new GeneralContentGR()
        //        {
        //            Error = true,
        //            Message = ex.Message,
        //            DashboarDetailInfo = null
        //        };
        //        return Return;
        //    }
        //}

        // START perbaikan penyesuiaan zenitlaena
        // START zenitlaena 260219
        public GeneralContentGR GetGRReportDtlDataTable(
          string dateStart,
          string dateEnd,
          string email,
          string createdBy,
          string bsAreas,
          string regions,
          string plantIds,
          string vendorIds,
          string param,
          bool export,
          int start,
          int length,
          string[] columns,
          string searchValue,
          int draw,
          bool isAdmin,
          bool isPostViewer
          )
        {
            try
            {
                using (var db = new Data.RepositoryFactory(new Data.GRContext()))
                {
                    if (string.IsNullOrEmpty(bsAreas) || bsAreas == "undefined" || bsAreas == "null")
                    {
                        bsAreas = null;
                    }
                    if (string.IsNullOrEmpty(createdBy) || createdBy == "undefined" || createdBy == "null")
                    {
                        createdBy = null;
                    }
                    if (string.IsNullOrEmpty(regions) || regions == "undefined" || regions == "null")
                    {
                        regions = null;
                    }

                    if (string.IsNullOrEmpty(plantIds) || plantIds == "undefined" || plantIds == "null")
                    {
                        plantIds = null;
                    }
                    if (string.IsNullOrEmpty(vendorIds) || vendorIds == "undefined" || vendorIds == "null")
                    {
                        vendorIds = null;
                    }
                    if (string.IsNullOrEmpty(createdBy) || createdBy == "undefined" || createdBy == "null")
                    {
                        createdBy = null;
                    }

                    string UserPlant = string.Empty;
                    string userCreatedBy = string.Empty;
                    string finalCreatedBy = string.Empty;

                    //string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
                    //bool IsAdmin = false;

                    //List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    //                .Select(s => s.Trim())
                    //                .ToList();

                    //if (AdminList.Count > 0)
                    //{
                    //    IsAdmin = AdminList.Contains(email);
                    //}

                    //// Tambahan Desfara
                    //if (!string.IsNullOrEmpty(bsAreas) &&
                    //    bsAreas != "undefined" &&
                    //    bsAreas != "null")
                    //{
                    //    bsAreas = bsAreas.Substring(0, 4);
                    //}
                    //else
                    //{
                    //    bsAreas = null;
                    //}
                    //// Tambahan Desfara End

                    var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
                    if (emp != null)
                    {
                        userCreatedBy = emp.SAP_USER_ID;
                        var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
                        if (EmpPlant != null)
                        {
                            //UserPlant = EmpPlant.PlantId;

                            //if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
                            //    plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
                        }
                    }

                    if (isAdmin || isPostViewer)
                    {
                        finalCreatedBy = createdBy ?? "";
                    }
                    else
                    {
                        finalCreatedBy = userCreatedBy;
                    }

                    if (!string.IsNullOrEmpty(dateStart) && !string.IsNullOrEmpty(dateEnd))
                    {
                        string format = "yyyy-MM-dd";
                        DateTime dtst = DateTime.ParseExact(dateStart, format, CultureInfo.InvariantCulture);
                        DateTime dted = DateTime.ParseExact(dateEnd, format, CultureInfo.InvariantCulture);
                    }

                    // START zenitlaena 2602051222
                    var totalCountParam = new SqlParameter("@TotalCount", SqlDbType.Int) { Direction = ParameterDirection.Output };

                    var parameters = new List<SqlParameter>
                    {
                        new SqlParameter("@IsAdmin", isAdmin),
                        new SqlParameter("@IsPostViewer", isPostViewer),
                        new SqlParameter("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email),
                        new SqlParameter("@createBy", finalCreatedBy ?? ""),
                        new SqlParameter("@userPlant", UserPlant ?? ""),
                        new SqlParameter("@bsArea", bsAreas ?? ""),
                        new SqlParameter("@region", regions ?? ""),
                        new SqlParameter("@plantId", plantIds ?? ""),
                        new SqlParameter("@vendorId", vendorIds ?? ""),
                        new SqlParameter("@startDate", dateStart),
                        new SqlParameter("@endDate", dateEnd),
                        new SqlParameter("@searchValue", searchValue ?? ""),
                        new SqlParameter("@columns", string.Join(",", columns)),
                        new SqlParameter("@PageNumber", (start / length)),
                        new SqlParameter("@PageSize", length),
                        new SqlParameter("@method", (export ? "All" : "")),
                        new SqlParameter("@type", param ?? ""),
                        totalCountParam
                    };

                    db.DbContext.Database.CommandTimeout = 180;


                    var query = @"exec [dbo].[SP_DetailGRReport] 
                        @IsAdmin, @IsPostViewer, @Email, @createBy, @userPlant, @bsArea, @region, @plantId, @vendorId, 
                        @startDate, @endDate, @searchValue, @columns, @PageNumber, 
                        @PageSize, @method, @type, @TotalCount OUTPUT";


                    var data = db.DbContext.Database.SqlQuery<DashboarDetailTableDTO>(query, parameters.ToArray()).ToList();

                    int totalRecords = (int)totalCountParam.Value;

                    // END zenitlaena 2602051222

                    return new GeneralContentGR()
                    {
                        Error = false,
                        Message = "OK",
                        DashboarDetailTable = data,
                        TotalRecords = totalRecords,
                        TotalFilteredRecords = totalRecords
                    };
                }
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    DashboarDetailInfo = null
                };
                return Return;
            }
        }
        // END

        public GeneralContentGR GetGRReportDtlDataTable2(
            string dateStart = null,
            string dateEnd = null,
            string email = null,
            string bsAreas = null,
            string plantIds = null,
            string vendorIds = null
            )
        {
            try
            {
                if (string.IsNullOrEmpty(bsAreas) || bsAreas == "null")
                    bsAreas = null;
                if (string.IsNullOrEmpty(plantIds) || plantIds == "null")
                    plantIds = null;
                if (string.IsNullOrEmpty(vendorIds) || vendorIds == "null")
                    vendorIds = null;

                string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];
                bool IsAdmin = false;
                string UserPlant = string.Empty;
                string createdBy = string.Empty;

                List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .ToList();

                if (AdminList.Count > 0)
                {
                    IsAdmin = AdminList.Contains(email);
                }

                var emp = GREMPloyeeMasters.Where(p => p.Email == email).FirstOrDefault();
                if (emp != null)
                {
                    createdBy = emp.SAP_USER_ID;
                    var EmpPlant = EmployeeAdditionalInfo.Where(p => p.EmployeeId == emp.Employee_ID).FirstOrDefault();
                    if (EmpPlant != null)
                    {
                        UserPlant = EmpPlant.PlantId;

                        if (!IsAdmin && !string.IsNullOrEmpty(UserPlant))
                            plantIds = UserPlant; //to keep to only show user's plant if the role is Branch Manager
                    }
                }

                //make bsArea, plantIds, vendorIds to List
                List<string> bsAreaList = new List<string>();
                if (!string.IsNullOrWhiteSpace(bsAreas))
                {
                    bsAreaList = bsAreas.Split(',').ToList();
                }

                List<string> plantIdList = new List<string>();
                if (!string.IsNullOrWhiteSpace(plantIds))
                {
                    plantIdList = plantIds.Split(',').ToList();
                }

                List<string> vendorIdList = new List<string>();
                if (!string.IsNullOrWhiteSpace(vendorIds))
                {
                    vendorIdList = vendorIds.Split(',').ToList();
                }

                var query = new StringBuilder();
                query.AppendLine(@"
                        CREATE TABLE #ListBsArea (BsArea VARCHAR(4));
                        CREATE TABLE #ListPlant (PlantId VARCHAR(4));
                        CREATE TABLE #ListVendor (VendorId VARCHAR(100));
                    ");

                var bsAreaParams = bsAreaList
                    .Select(
                        (area, index) => new SqlParameter("@bsArea" + index, area.Trim().Substring(0, 4))
                        )
                    .ToArray();

                foreach (var param in bsAreaParams)
                {
                    query.AppendLine($"INSERT INTO #ListBsArea VALUES ({param.ParameterName});");
                }

                var plantIdParams = plantIdList.Select((plant, index) => new SqlParameter("@plantId" + index, plant.Trim().Substring(0, 4))).ToArray();
                foreach (var param in plantIdParams)
                {
                    query.AppendLine($"INSERT INTO #ListPlant VALUES ({param.ParameterName});");
                }

                var vendorIdParams = vendorIdList.Select((vendor, index) => new SqlParameter("@vendorId" + index, vendor.Trim())).ToArray();
                foreach (var param in vendorIdParams)
                {
                    query.AppendLine($"INSERT INTO #ListVendor VALUES ({param.ParameterName});");
                }

                query.AppendLine(@"
                        DECLARE @AvgGRProcessLeadTime DECIMAL (10,2); 
                        SELECT ABS(DATEDIFF(MINUTE, MIN(a.CreatedAt), MAX(b.UploadedDate))) AS LeadTime
                        INTO #TblLeadTime
                        FROM dbo.GRTr a
                        INNER JOIN POST_APPS.dbo.TrRequestAttachment b on a.IdItem = b.ItemID
                        LEFT JOIN TempViewPO g2 ON a.IdPO = g2.IdPO                         
                        LEFT JOIN (SELECT IdPO, Destination FROM dbo.ViewPOItem GROUP By IdPO, Destination) gri on a.IdPO = gri.IdPO
                        WHERE 
                            (TRIM(a.IsCancel) <> 'X' OR a.IsCancel IS NULL)
                            AND b.CodeAttachment = 'BAST' 
                            AND b.IsActive = 1
                            AND b.IsRejected = 0
                            AND (@p6 = 'null' OR (a.CreatedAt>= @p0 AND a.CreatedAt< DATEADD(DAY, 1, @p1)))
                            -- AND (@p2 = 'null' OR em.Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea))
                            AND (@p2 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Business_Area IN (SELECT BsArea FROM #ListBsArea GROUP BY BsArea)) +'%')
                            AND (@p3 = 'null' OR gri.Destination IN (SELECT PlantId FROM #ListPlant GROUP BY PlantId))
                          AND (@p4 = 'null' OR RequestorSAP like '%'+ (Select SAP_User_ID from EmployeeMaster WHERE Email =@p4) +'%')
                            AND (@p5 = 'null' OR g2.VendorId IN (SELECT VendorId FROM #ListVendor GROUP BY VendorId))
                        GROUP BY a.GrNumber;
    
                        SELECT @AvgGRProcessLeadTime = AVG(CAST(LeadTime AS BIGINT)) FROM #TblLeadTime;
                        SELECT ISNULL(@AvgGRProcessLeadTime, 0.00) AS AvgGRProcessLeadTime;
    
                        DROP TABLE #ListBsArea;
                        DROP TABLE #ListPlant;
                        DROP TABLE #TblLeadTime;
                        DROP TABLE #ListVendor;
                    ");

                var parameters = new List<object>();
                parameters.AddRange(bsAreaParams);
                parameters.AddRange(plantIdParams);
                parameters.AddRange(vendorIdParams);

                if (!string.IsNullOrEmpty(dateStart) && dateStart != "null")
                {
                    parameters.Add(new SqlParameter("@p0", dateStart));
                }
                else
                {
                    parameters.Add(new SqlParameter("@p0", "1990-01-01"));
                }
                if (!string.IsNullOrEmpty(dateEnd) && dateEnd != "null")
                {
                    parameters.Add(new SqlParameter("@p1", dateEnd));
                }
                else
                {
                    parameters.Add(new SqlParameter("@p1", "1990-01-01"));
                }
                parameters.Add(new SqlParameter("@p2", string.IsNullOrWhiteSpace(bsAreas) ? "null" : bsAreas.Substring(0, 4)));
                parameters.Add(new SqlParameter("@p3", string.IsNullOrWhiteSpace(plantIds) ? "null" : plantIds));
                parameters.Add(new SqlParameter("@p4", string.IsNullOrWhiteSpace(vendorIds) ? "null" : vendorIds));

                if (!IsAdmin && string.IsNullOrEmpty(UserPlant) && !string.IsNullOrEmpty(email))
                {
                    parameters.Add(new SqlParameter("@p5", email));
                }
                else
                {
                    parameters.Add(new SqlParameter("@p5", "null"));
                }

                parameters.Add(new SqlParameter("@p6", (string.IsNullOrEmpty(dateStart) || dateStart == "null") && (string.IsNullOrEmpty(dateEnd) || dateEnd == "null") ? "null" : string.Empty));

                var avg = this.Database.SqlQuery<decimal>(query.ToString(), parameters.ToArray()).FirstOrDefault();

                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    //DashboarDetailTable = filtered
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    DashboarDetailInfo = null
                };
                return Return;
            }
        }

        // TODO: Membuat service untuk mendapatkan Bussines Area
        public GeneralContentGR GetBussinessAreaFilterService(string role, string userId, string search = null)
        {
            try
            {
                // Pastikan search di-handle jika null agar tidak error saat join string di SQL
                var searchParam = string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : $"%{search}%";


                string sqlQuery = @"
                    SELECT DISTINCT
                        ma.Area
                    FROM Proc_PR_MM_SM.dbo.GRTr tr
                    JOIN Proc_PR_MM_SM.dbo.ViewPOItem vpi 
                        ON tr.IdItem = vpi.Id 
                        AND tr.POItem = vpi.POItem
                    JOIN Proc_PR_MM_SM.dbo.TempViewPO vp 
                        ON vp.Id = vpi.IdPO
                    JOIN Proc_PR_MM_SM.dbo.PRHeader hd
                        ON hd.PrNumberSAP = vpi.PR_Number
                    JOIN POST_APPS_MITRAL.dbo.Mapping_Area ma
                        ON ma.PlantId = vpi.Destination
                    WHERE
                        (@p0 IS NULL OR ma.Area LIKE @p0)
                        -- start zenitlaena 260307
                        AND (
                                @p1 <> 'POSTVIEWER'
                                OR ma.PlantId IN (
                                    SELECT DISTINCT PlantCode
                                    FROM POST_APPS_MITRAL.dbo.UserPlant
                                    WHERE UserID = @p2
                                    AND IsActive = '1'
                                )
                            )
                        -- end
                        ORDER BY ma.Area
                    ";

                // Eksekusi query dengan 4 parameter: @p0 untuk email, @p1 untuk search, @p2 untuk start_date, @p3 untuk end_date
                var bussinessAreas = this.Database
                    .SqlQuery<ReportFilterBusinessAreaDTO>(sqlQuery, searchParam, role, userId)
                    .ToList();

                return new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    ReportFilterBusinessArea = bussinessAreas
                };
            }
            catch (Exception ex)
            {
                return new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ReportFilterBusinessArea = null
                };
            }
        }

        // TODO: Membuat Service untuk mendapatkan Plant ID Filter

        public GeneralContentGR GetPlantFilterService(string role, string userId, string search = null)
        {
            try
            {
                var searchParam = string.IsNullOrWhiteSpace(search)
                    ? (object)DBNull.Value
                    : $"%{search}%";

                string sqlQuery = @"
                    SELECT DISTINCT ma.PlantId, ma.Plant 
                    FROM POST_APPS_MITRAL.dbo.Mapping_Area ma
                    WHERE EXISTS ( 
                        SELECT 1  
                        FROM Proc_PR_MM_SM.dbo.ViewPOItem vpi 
                        INNER JOIN Proc_PR_MM_SM.dbo.GRTr tr 
                            ON tr.IdItem = vpi.Id 
                            AND tr.POItem = vpi.POItem
                        INNER JOIN Proc_PR_MM_SM.dbo.TempViewPO vp 
                            ON vp.Id = vpi.IdPO
                        INNER JOIN Proc_PR_MM_SM.dbo.PRHeader hd 
                            ON hd.PrNumberSAP = vpi.PR_Number
                        WHERE vpi.Destination = ma.PlantId
                    ) 
                    AND ( 
                        @p0 IS NULL 
                        OR ma.PlantId LIKE @p0
                        OR ma.Plant LIKE @p0
                    )
                    -- start zenitlaena 260307
                    AND (@p1  <> 'POSTVIEWER'
                        OR ma.PlantId IN (
                        SELECT DISTINCT PlantCode
                        FROM POST_APPS_MITRAL.dbo.UserPlant
                        WHERE UserID = @p2 AND IsActive = '1'  
                        ))
                  -- end zenitlaena 260307
                           
                    ORDER BY ma.PlantId;";

                var plant = this.Database
                    .SqlQuery<ReportFilterPlantDTO>(sqlQuery, searchParam, role, userId)
                    .ToList();

                return new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    ReportFilterPlant = plant
                };
            }
            catch (Exception ex)
            {
                return new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ReportFilterPlant = null
                };
            }
        }
        // START zenitlaena 2602051227

        public GeneralContentGR GetPlantFilterDetailService(string[] businessAreaIds)
        {
            try
            {
                if (businessAreaIds == null || businessAreaIds.Length == 0)
                {
                    return new GeneralContentGR
                    {
                        Error = false,
                        Message = "OK",
                        ReportFilterPlant = new List<ReportFilterPlantDTO>()
                    };
                }

                string paramList = string.Join(",", businessAreaIds.Select((_, i) => $"@p{i}"));

                var sql = $@"
                    SELECT 
                        mp.PlantCode,
                        mp.Name1
                    FROM POST_APPS.dbo.Mapping_Plant_businessArea m
                    JOIN Proc_PR_MM_SM.dbo.MMPlant mp
                        ON m.WERKS = mp.PlantCode
                    WHERE m.GSBER IS NOT NULL
                        AND m.WERKS IS NOT NULL
                        AND mp.Name2 IS NOT NULL
                        AND mp.Name1 <> '(Do Not Use)' 
                        AND m.GSBER IN ({paramList});
                    ";

                var plant = this.Database.SqlQuery<ReportFilterPlantDTO>(sql, businessAreaIds.Cast<object>().ToArray()).ToList();
                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    ReportFilterPlant = plant
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ReportFilterPlant = null
                };
                return Return;
            }
        }

        // END zenitlaena 2602051227

        // TODO: Membuat Service untuk mendapatkan CreatedBy / Requestor
        public GeneralContentGR GetCreatedByService(string plantId, string search = null)
        {
            try
            {
                List<ReportFilterCreatedByDTO> createdBy;
                if (string.IsNullOrEmpty(search))
                {
                    createdBy = this.Database
                        .SqlQuery<ReportFilterCreatedByDTO>(
                        @"SELECT DISTINCT em.Employee_Id, em.Employee_Name 
                  FROM Proc_PR_MM_SM.dbo.PRHeader prh 
                  JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em 
                    ON em.SAP_USER_ID = prh.EUSNEmployee 
                  WHERE em.Employee_Status = 'Active' 
                    AND NULLIF(LTRIM(RTRIM(prh.EUSNEmployee)), '') IS NOT NULL
                    AND prh.PlantID = @p0;",
                        plantId).ToList();
                }
                else
                {
                    createdBy = this.Database
                        .SqlQuery<ReportFilterCreatedByDTO>(
                        @"SELECT DISTINCT em.Employee_Id, em.Employee_Name 
                  FROM Proc_PR_MM_SM.dbo.PRHeader prh 
                  JOIN Proc_PR_MM_SM.dbo.EmployeeMaster em 
                    ON em.SAP_USER_ID = prh.EUSNEmployee 
                  WHERE em.Employee_Status = 'Active' 
                    AND NULLIF(LTRIM(RTRIM(prh.EUSNEmployee)), '') IS NOT NULL
                    AND prh.PlantID = @p0
                    AND (em.Employee_Name LIKE @p1 OR em.Employee_Id LIKE @p1);",
                        plantId, $"%{search}%").ToList();
                }

                return new GeneralContentGR
                {
                    Error = false,
                    Message = "OK",
                    ReportFilterCreatedBy = createdBy
                };
            }
            catch (Exception ex)
            {
                return new GeneralContentGR
                {
                    Error = true,
                    Message = ex.Message,
                    ReportFilterCreatedBy = null
                };
            }
        }

        // TODO: Optimize By Yafi

        public List<ReportCardDTO> GetReportCardV2(bool isAdmin, bool isPostViewer, string emailSession, List<object> parameters)
        {
            try
            {
                // Update Query Desfara
                //    var rawSQL = @"
                //    WITH PO_CTE AS (
                //    SELECT DISTINCT vpi.*
                //    FROM TempViewPO vp
                //    LEFT JOIN dbo.ViewPOItem vpi
                //        ON vp.Id = vpi.IdPO
                //    WHERE
                //        (
                //        @p3 IS NULL
                //        OR vpi.Destination IN (
                //            SELECT LTRIM(RTRIM(value))
                //            FROM STRING_SPLIT(@p3, ',')
                //        )
                //    )
                //        AND (
                //            @p2 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.EmployeeMaster em
                //                WHERE em.Business_Area IN (
                //                    SELECT LTRIM(RTRIM(value))
                //                    FROM STRING_SPLIT(@p2, ',')
                //                )
                //                AND vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //            )
                //        )
                //        AND (
                //            @p4 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.TempViewPO vp2
                //                JOIN dbo.EmployeeMaster em
                //                    ON vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //                WHERE vp2.Id = vp.Id
                //                AND vp2.VendorId IN (
                //                    SELECT LTRIM(RTRIM(value))
                //                    FROM STRING_SPLIT(@p4, ',')
                //                )
                //            )
                //        )
                //        AND (
                //            @p5 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.EmployeeMaster em2
                //                WHERE em2.Email = @p5
                //                AND vp.RequestorSAP LIKE '%' + em2.SAP_User_ID + '%'
                //            )
                //        )
                //),
                //GTR_CTE AS (
                //    SELECT tr.*
                //    FROM dbo.GRTr tr
                //    INNER JOIN PO_CTE po
                //        ON tr.IdItem = po.Id
                //    AND tr.POItem = po.POItem
                //    WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                //),
                //Totals AS (
                //    SELECT
                //        'Total' AS Status,
                //        COUNT(gtr.Id) AS Count
                //    FROM GTR_CTE gtr
                //    WHERE (@p0 IS NULL OR gtr.CreatedAt >= @p0)
                //    AND (@p1   IS NULL OR gtr.CreatedAt < DATEADD(day, 1, @p1))
                //),
                //Grouped AS (
                //    SELECT
                //        CASE
                //            WHEN IsCancel IS NULL OR LTRIM(RTRIM(IsCancel)) = '' THEN 'NonCancelled'
                //            WHEN IsCancel IS NOT NULL THEN 'Cancelled'
                //            ELSE ''
                //        END AS Status,
                //        COUNT(*) AS Count
                //    FROM GTR_CTE gtr
                //    WHERE (@p0 IS NULL OR gtr.CreatedAt >= @p0)
                //    AND (@p1   IS NULL OR gtr.CreatedAt < DATEADD(day, 1, @p1))
                //    GROUP BY
                //        CASE
                //            WHEN IsCancel IS NULL OR LTRIM(RTRIM(IsCancel)) = '' THEN 'NonCancelled'
                //            WHEN IsCancel IS NOT NULL THEN 'Cancelled'
                //            ELSE ''
                //        END
                //)
                //SELECT * FROM Totals
                //UNION ALL
                //SELECT * FROM Grouped;
                //    ";
                // Update Query Desfara
                var rawSQL = @"
                WITH PO_CTE AS (
                    SELECT DISTINCT vpi.*
                    FROM TempViewPO vp
                    LEFT JOIN dbo.ViewPOItem vpi
                        ON vp.Id = vpi.IdPO
                    LEFT JOIN [POST_APPS_MITRAL].[dbo].[Mapping_Area] ma
                        ON vpi.Destination = ma.PlantId
                    -- LEFT JOIN (
                    --    SELECT DISTINCT vp2.Id
                    --    FROM dbo.TempViewPO vp2
                    --    WHERE vp2.VendorId IN (
                    --        SELECT LTRIM(RTRIM(value))
                    --        FROM STRING_SPLIT(@p4, ',')
                    --   )
                    --) VendorFilter
                    --    ON VendorFilter.Id = vp.Id
                    WHERE
                        (
                            @p3 IS NULL
                            OR vpi.Destination IN (
                                SELECT LTRIM(RTRIM(value))
                                FROM STRING_SPLIT(@p3, ',')
                            )
                        )
                        AND (
                            @p2 IS NULL
                            OR ma.Area IN (
                                SELECT LTRIM(RTRIM(value))
                                FROM STRING_SPLIT(@p2, ',')
                            )
                        )
                        --AND (
                        --    @p4 IS NULL
                        --    OR VendorFilter.Id IS NOT NULL
                        --)
                        AND (
                             @p4 IS NULL 
                             OR vp.VendorId IN (
                                 SELECT LTRIM(RTRIM(value)) 
                                 FROM STRING_SPLIT(@p4, ',')
                             )
                        )
                        AND (
                            @p5 IS NULL
                            OR EXISTS (
                                SELECT 1
                                FROM dbo.PRHeader ph
                                WHERE
                                    ph.EUEMail IN (
                                        SELECT LTRIM(RTRIM(value))
                                        FROM STRING_SPLIT(@p5, ',')
                                    )
                                    AND ph.PRNUMBERSAP = vpi.PR_NUMBER
                            )
                        )
                        AND (
                            @p6 IS NULL
                            OR ma.RegionOrSite IN (
                                SELECT LTRIM(RTRIM(value))
                                FROM STRING_SPLIT(@p6, ',')
                            )
                        )
                      -- start zenitlaena 260307
                        AND (
                            @p7 = 0     
                            OR vpi.Destination IN (
                                SELECT DISTINCT up.PlantCode
                                FROM [POST_APPS_MITRAL].[dbo].[UserPlant] up
                                JOIN [PROC_PR_MM_SM].[dbo].[EMPLOYEEMASTER] em
                                    ON UPPER(up.userid) = UPPER(em.employee_xupj)  
                                WHERE em.email = @p8
                                  AND up.IsActive = '1'
                            )
                        )
                        -- end zenitlaena 260307
                ),
                GTR_CTE AS (
                    SELECT tr.*
                    FROM dbo.GRTr tr
                    INNER JOIN PO_CTE po
                        ON tr.IdItem = po.Id
                        AND tr.POItem = po.POItem
                    WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                ),
                Totals AS (
                    SELECT
                        'Total' AS Status,
                        COUNT(gtr.Id) AS Count
                    FROM GTR_CTE gtr
                    WHERE (@p0 IS NULL OR gtr.CreatedAt >= @p0)
                      AND (@p1 IS NULL OR gtr.CreatedAt < DATEADD(day, 1, @p1))
                ),
                Grouped AS (
                    SELECT
                        CASE
                            WHEN IsCancel IS NULL OR LTRIM(RTRIM(IsCancel)) = '' THEN 'NonCancelled'
                            WHEN IsCancel IS NOT NULL THEN 'Cancelled'
                            ELSE ''
                        END AS Status,
                        COUNT(*) AS Count
                    FROM GTR_CTE gtr
                    WHERE (@p0 IS NULL OR gtr.CreatedAt >= @p0)
                      AND (@p1 IS NULL OR gtr.CreatedAt < DATEADD(day, 1, @p1))
                    GROUP BY
                        CASE
                            WHEN IsCancel IS NULL OR LTRIM(RTRIM(IsCancel)) = '' THEN 'NonCancelled'
                            WHEN IsCancel IS NOT NULL THEN 'Cancelled'
                            ELSE ''
                        END
                )
                SELECT * FROM Totals
                UNION ALL
                SELECT * FROM Grouped;
                ";

                // start debug zenitlaena
                System.Diagnostics.Debug.WriteLine("=== DEBUG GetReportCardV2 ===");
                System.Diagnostics.Debug.WriteLine($"isAdmin: {isAdmin}");
                System.Diagnostics.Debug.WriteLine($"isPostViewer: {isPostViewer}");
                System.Diagnostics.Debug.WriteLine($"emailSession: {emailSession}");

                for (int i = 0; i < parameters.Count; i++)
                {
                    System.Diagnostics.Debug.WriteLine($"parameters[{i}] ({parameters[i]?.GetType().Name ?? "null"}): {parameters[i] ?? "NULL"}");
                }

                System.Diagnostics.Debug.WriteLine($"@p7 (isPostViewer flag): {(isPostViewer ? 1 : 0)}");
                System.Diagnostics.Debug.WriteLine($"@p8 (emailSession): {(string.IsNullOrEmpty(emailSession) ? "DBNull" : emailSession)}");
                System.Diagnostics.Debug.WriteLine("=== END DEBUG ===");
                // end debug zenitlaena

                // start zenitlaena 260307
                var fullParameters = new List<object>(parameters)
                {
                    isPostViewer ? 1 : 0,
                    string.IsNullOrEmpty(emailSession)
                        ? (object)DBNull.Value
                        : emailSession
                };
                // end zenitlaena 260307

                var Data = this.Database.SqlQuery<ReportCardDTO>(rawSQL, fullParameters.ToArray()).ToList();

                if (Data != null)
                {
                    if (Data.Where(p => p.Status == "Cancelled").Any() == false)
                    {
                        var c = new ReportCardDTO()
                        {
                            Status = "Cancelled",
                            Count = 0
                        };
                        Data.Add(c);
                    }

                    if (Data.Where(p => p.Status == "NonCancelled").Any() == false)
                    {
                        var c = new ReportCardDTO()
                        {
                            Status = "NonCancelled",
                            Count = 0
                        };
                        Data.Add(c);
                    }
                }
                else
                {
                    return null;
                }
                return Data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ReportCardDTO> GetCardPerformanceReportV2(bool isAdmin, bool isPostViewer, string emailSession, List<object> parameters)
        {
            try
            {
                // Update Query Desfara
                //    var rawSQL = @"
                //    WITH PO_CTE AS (
                //    SELECT DISTINCT vpi.*
                //    FROM TempViewPO vp
                //    LEFT JOIN dbo.ViewPOItem vpi
                //        ON vp.Id = vpi.IdPO
                //    WHERE
                //        (
                //        @p3 IS NULL
                //        OR vpi.Destination IN (
                //            SELECT LTRIM(RTRIM(value))
                //            FROM STRING_SPLIT(@p3, ',')
                //        )
                //    )
                //        AND (
                //            @p2 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.EmployeeMaster em
                //                WHERE em.Business_Area IN (
                //                    SELECT LTRIM(RTRIM(value))
                //                    FROM STRING_SPLIT(@p2, ',')
                //                )
                //                AND vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //            )
                //        )
                //        AND (
                //            @p4 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.TempViewPO vp2
                //                JOIN dbo.EmployeeMaster em
                //                    ON vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //                WHERE vp2.Id = vp.Id
                //                AND vp2.VendorId IN (
                //                    SELECT LTRIM(RTRIM(value))
                //                    FROM STRING_SPLIT(@p4, ',')
                //                )
                //            )
                //        )
                //        AND (
                //            @p5 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.EmployeeMaster em2
                //                WHERE em2.Email = @p5
                //                AND vp.RequestorSAP LIKE '%' + em2.SAP_User_ID + '%'
                //            )
                //        )
                //),
                //GTR_CTE AS (
                //    SELECT tr.*
                //    FROM dbo.GRTr tr
                //    INNER JOIN PO_CTE po
                //        ON tr.IdItem = po.Id
                //        AND tr.POItem = po.POItem
                //    WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                //),
                //PerformanceStatus AS (
                //    SELECT
                //        CASE
                //            WHEN gtr.PerformanceReview > 0 AND gtr.PerformanceReview <= 1.50 THEN 'Poor'
                //            WHEN gtr.PerformanceReview >= 1.51 AND gtr.PerformanceReview <= 2.50 THEN 'Unsatisfied'
                //            WHEN gtr.PerformanceReview >= 2.51 AND gtr.PerformanceReview <= 3.25 THEN 'Satisfied'
                //            WHEN gtr.PerformanceReview >= 3.26 AND gtr.PerformanceReview <= 4.00 THEN 'Very Satisfied'
                //            ELSE ''
                //        END AS Status
                //    FROM GTR_CTE gtr
                //    WHERE
                //        (gtr.IsCancel IS NULL OR TRIM(gtr.IsCancel) = '')
                //        AND (@p0 IS NULL OR gtr.CreatedAt >= @p0)
                //        AND (@p1 IS NULL OR gtr.CreatedAt < DATEADD(day, 1, @p1))
                //)
                //SELECT
                //    Status,
                //    COUNT(*) AS Count
                //FROM PerformanceStatus
                //WHERE Status <> ''
                //GROUP BY Status;
                //    ";
                // Update Query Desfara
                var rawSQL = @"
                WITH PO_CTE AS (
                SELECT DISTINCT vpi.*
                FROM TempViewPO vp
                LEFT JOIN dbo.ViewPOItem vpi
                    ON vp.Id = vpi.IdPO
                LEFT JOIN [POST_APPS_MITRAL].[dbo].[Mapping_Area] ma
                    ON vpi.Destination = ma.PlantId
                --LEFT JOIN (
                --    SELECT DISTINCT vp2.Id
                --    FROM dbo.TempViewPO vp2
                --    WHERE vp2.VendorId IN (
                --        SELECT LTRIM(RTRIM(value))
                --        FROM STRING_SPLIT(@p4, ',')
                --   )
                --) VendorFilter
                --    ON VendorFilter.Id = vp.Id
                WHERE
                    (
                    @p3 IS NULL
                    OR vpi.Destination IN (
                        SELECT LTRIM(RTRIM(value))
                        FROM STRING_SPLIT(@p3, ',')
                    )
                )
                    AND (
                        @p2 IS NULL
                        OR ma.Area IN (
                            SELECT LTRIM(RTRIM(value))
                            FROM STRING_SPLIT(@p2, ',')
                        )
                    )
                    AND (@p4 IS NULL OR vp.VendorId IN (
                        SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@p4, ',')
                    ))
	                AND (
                        @p5 IS NULL
                        OR EXISTS (
                            SELECT 1
                            FROM dbo.PRHeader ph
                            WHERE
                                ph.EUEMail IN (
                                    SELECT LTRIM(RTRIM(value))
                                    FROM STRING_SPLIT(@p5, ',')
                                )
                                AND ph.PRNUMBERSAP = vpi.PR_NUMBER
                        )
                    )
                    AND (
                        @p6 IS NULL
                        OR ma.RegionOrSite IN (
                            SELECT LTRIM(RTRIM(value))
                            FROM STRING_SPLIT(@p6, ',')
                        )
                    )
                    -- start zenitlaena 260307
                        AND (
                            @p7 = 0     
                            OR vpi.Destination IN (
                                SELECT DISTINCT up.PlantCode
                                FROM [POST_APPS_MITRAL].[dbo].[UserPlant] up
                                JOIN [PROC_PR_MM_SM].[dbo].[EMPLOYEEMASTER] em
                                    ON UPPER(up.userid) = UPPER(em.employee_xupj)  
                                WHERE em.email = @p8
                                  AND up.IsActive = '1'
                            )
                        )
                     -- end zenitlaena 260307
            ),
            GTR_CTE AS (
                SELECT tr.*
                FROM dbo.GRTr tr
                INNER JOIN PO_CTE po
                    ON tr.IdItem = po.Id
                    AND tr.POItem = po.POItem
                WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
            ),
            PerformanceStatus AS (
                SELECT
                    CASE
                        WHEN gtr.PerformanceReview > 0 AND gtr.PerformanceReview <= 1.50 THEN 'Poor'
                        WHEN gtr.PerformanceReview >= 1.51 AND gtr.PerformanceReview <= 2.50 THEN 'Unsatisfied'
                        WHEN gtr.PerformanceReview >= 2.51 AND gtr.PerformanceReview <= 3.25 THEN 'Satisfied'
                        WHEN gtr.PerformanceReview >= 3.26 AND gtr.PerformanceReview <= 4.00 THEN 'Very Satisfied'
                        ELSE ''
                    END AS Status
                FROM GTR_CTE gtr
                WHERE
                    (gtr.IsCancel IS NULL OR TRIM(gtr.IsCancel) = '')
                    AND (@p0 IS NULL OR gtr.CreatedAt >= @p0)
                    AND (@p1 IS NULL OR gtr.CreatedAt < DATEADD(day, 1, @p1))
            )
            SELECT
                Status,
                COUNT(*) AS Count
            FROM PerformanceStatus
            WHERE Status <> ''
            GROUP BY Status;
                ";

                // start zenitlaena 260307
                var fullParameters = new List<object>(parameters)
                {
                    isPostViewer ? 1 : 0,
                    string.IsNullOrEmpty(emailSession)
                        ? (object)DBNull.Value
                        : emailSession
                };
                // end zenitlaena 260307

                var Data = this.Database.SqlQuery<ReportCardDTO>(rawSQL, fullParameters.ToArray()).ToList();
                return Data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public List<ReportPieDTO> GetPieNonSHEV2(bool isAdmin, bool isPostViewer, string emailSession, List<object> parameters)
        {
            try
            {
                // Update Query Desfara
                //var rawSQL = @"
                //    WITH PO_CTE AS (
                //        SELECT DISTINCT vpi.*
                //        FROM TempViewPO vp
                //        LEFT JOIN dbo.ViewPOItem vpi
                //            ON vp.Id = vpi.IdPO
                //        WHERE
                //            (
                //            @p3 IS NULL
                //            OR vpi.Destination IN (
                //                SELECT LTRIM(RTRIM(value))
                //                FROM STRING_SPLIT(@p3, ',')
                //            )
                //        )
                //            AND (
                //                @p2 IS NULL
                //                OR EXISTS (
                //                    SELECT 1
                //                    FROM dbo.EmployeeMaster em
                //                    WHERE em.Business_Area IN (
                //                        SELECT LTRIM(RTRIM(value))
                //                        FROM STRING_SPLIT(@p2, ',')
                //                    )
                //                    AND vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //                )
                //            )
                //            AND (
                //                @p4 IS NULL
                //                OR EXISTS (
                //                    SELECT 1
                //                    FROM dbo.TempViewPO vp2
                //                    JOIN dbo.EmployeeMaster em
                //                        ON vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //                    WHERE vp2.Id = vp.Id
                //                    AND vp2.VendorId IN (
                //                        SELECT LTRIM(RTRIM(value))
                //                        FROM STRING_SPLIT(@p4, ',')
                //                    )
                //                )
                //            )
                //            AND (
                //                @p5 IS NULL
                //                OR EXISTS (
                //                    SELECT 1
                //                    FROM dbo.EmployeeMaster em2
                //                    WHERE em2.Email = @p5
                //                    AND vp.RequestorSAP LIKE '%' + em2.SAP_User_ID + '%'
                //                )
                //            )
                //    ),
                //    GTR_CTE AS (
                //        SELECT tr.*
                //        FROM dbo.GRTr tr
                //        INNER JOIN PO_CTE po
                //            ON tr.IdItem = po.Id
                //            AND tr.POItem = po.POItem
                //        WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                //    ),
                //    PerformanceData_CTE AS (
                //        SELECT
                //            CASE 
                //                WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.3) + (PriceCompetitiveness * 0.2) + (VendorResponseTime * 0.15)
                //                WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.1) + (VendorResponseTime * 0.1) + (SafetyComplance * 0.2)
                //                ELSE 0
                //            END AS PerformanceReview
                //        FROM 
                //            GTR_CTE g
                //        WHERE 
                //            SHE = 0 
                //            AND (g.IsCancel IS NULL OR TRIM(g.IsCancel) = '') 
                //            AND (@p0 IS NULL OR g.CreatedAt >= @p0)
                //            AND (@p1 IS NULL OR g.CreatedAt < DATEADD(day, 1, @p1))
                //    ),
                //    CategorizedData_CTE AS (
                //        SELECT
                //            CASE 
                //                WHEN PerformanceReview > 0 AND PerformanceReview <= 1.50 THEN 'Poor'
                //                WHEN PerformanceReview >= 1.51 AND PerformanceReview <= 2.50 THEN 'Unsatisfied'
                //                WHEN PerformanceReview >= 2.51 AND PerformanceReview <= 3.25 THEN 'Satisfied'
                //                WHEN PerformanceReview >= 3.26 AND PerformanceReview <= 4.00 THEN 'Very Satisfied'
                //                ELSE ''
                //            END AS Status,
                //            PerformanceReview
                //        FROM
                //            PerformanceData_CTE
                //    ),
                //    TotalCount_CTE AS (
                //        SELECT COUNT(*) as TotalCount FROM PerformanceData_CTE
                //    )
                //    SELECT 
                //        sc.Status,
                //        COALESCE(COUNT(cdc.Status), 0) AS Count,
                //        COALESCE(MAX(cdc.PerformanceReview), 0) AS PerformanceReview,
                //        CASE 
                //            WHEN tc.TotalCount = 0 THEN 0
                //            ELSE COALESCE(COUNT(cdc.Status) * 100.0 / tc.TotalCount, 0)
                //        END AS Percentage
                //    FROM
                //        (
                //            SELECT 'Poor' AS Status
                //            UNION ALL SELECT 'Unsatisfied'
                //            UNION ALL SELECT 'Satisfied'
                //            UNION ALL SELECT 'Very Satisfied'
                //        ) AS sc
                //    LEFT JOIN 
                //        CategorizedData_CTE cdc ON sc.Status = cdc.Status
                //    CROSS JOIN 
                //        TotalCount_CTE tc
                //    GROUP BY 
                //        sc.Status, 
                //        tc.TotalCount;
                //    ";
                // Update Query Desfara
                var rawSQL = @"
                    WITH PO_CTE AS (
                        SELECT DISTINCT vpi.*
                        FROM TempViewPO vp
                        LEFT JOIN dbo.ViewPOItem vpi
                            ON vp.Id = vpi.IdPO
                        LEFT JOIN [POST_APPS_MITRAL].[dbo].[Mapping_Area] ma
                            ON vpi.Destination = ma.PlantId
                        --LEFT JOIN (
                        --    SELECT DISTINCT vp2.Id
                        --    FROM dbo.TempViewPO vp2
                        --    WHERE vp2.VendorId IN (
                        --        SELECT LTRIM(RTRIM(value))
                        --        FROM STRING_SPLIT(@p4, ',')
                        --    )
                        --) VendorFilter
                        --    ON VendorFilter.Id = vp.Id
                        WHERE
                            (
                            @p3 IS NULL
                            OR vpi.Destination IN (
                                SELECT LTRIM(RTRIM(value))
                                FROM STRING_SPLIT(@p3, ',')
                                 )
                            )
                            AND (
                                @p2 IS NULL
                                OR ma.Area IN (
                                    SELECT LTRIM(RTRIM(value))
                                    FROM STRING_SPLIT(@p2, ',')
                                )
                            )
                            AND (@p4 IS NULL OR vp.VendorId IN (
                                SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@p4, ',')
                            ))
	                        AND (
                                @p5 IS NULL
                                OR EXISTS (
                                    SELECT 1
                                    FROM dbo.PRHeader ph
                                    WHERE
                                        ph.EUEMail IN (
                                            SELECT LTRIM(RTRIM(value))
                                            FROM STRING_SPLIT(@p5, ',')
                                        )
                                        AND ph.PRNUMBERSAP = vpi.PR_NUMBER
                                )
                            )
                            AND (
                                @p6 IS NULL
                                OR ma.RegionOrSite IN (
                                    SELECT LTRIM(RTRIM(value))
                                    FROM STRING_SPLIT(@p6, ',')
                                )
                            )
                           -- start zenitlaena 260307
                            AND (
                                @p7 = 0     
                                OR vpi.Destination IN (
                                    SELECT DISTINCT up.PlantCode
                                    FROM [POST_APPS_MITRAL].[dbo].[UserPlant] up
                                    JOIN [PROC_PR_MM_SM].[dbo].[EMPLOYEEMASTER] em
                                        ON UPPER(up.userid) = UPPER(em.employee_xupj)  
                                    WHERE em.email = @p8
                                      AND up.IsActive = '1'
                                )
                            )
                        -- end zenitlaena 260307
                    ),
                    GTR_CTE AS (
                        SELECT tr.*
                        FROM dbo.GRTr tr
                        INNER JOIN PO_CTE po
                            ON tr.IdItem = po.Id
                            AND tr.POItem = po.POItem
                        WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                    ),
                    PerformanceData_CTE AS (
                        SELECT
                            CASE 
                                WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.3) + (PriceCompetitiveness * 0.2) + (VendorResponseTime * 0.15)
                                WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.1) + (VendorResponseTime * 0.1) + (SafetyComplance * 0.2)
                                ELSE 0
                            END AS PerformanceReview
                        FROM 
                            GTR_CTE g
                        WHERE 
                            SHE = 0 
                            AND (g.IsCancel IS NULL OR TRIM(g.IsCancel) = '') 
                            AND (@p0 IS NULL OR g.CreatedAt >= @p0)
                            AND (@p1 IS NULL OR g.CreatedAt < DATEADD(day, 1, @p1))
                    ),
                    CategorizedData_CTE AS (
                        SELECT
                            CASE 
                                WHEN PerformanceReview > 0 AND PerformanceReview <= 1.50 THEN 'Poor'
                                WHEN PerformanceReview >= 1.51 AND PerformanceReview <= 2.50 THEN 'Unsatisfied'
                                WHEN PerformanceReview >= 2.51 AND PerformanceReview <= 3.25 THEN 'Satisfied'
                                WHEN PerformanceReview >= 3.26 AND PerformanceReview <= 4.00 THEN 'Very Satisfied'
                                ELSE ''
                            END AS Status,
                            PerformanceReview
                        FROM
                            PerformanceData_CTE
                    ),
                    TotalCount_CTE AS (
                        SELECT COUNT(*) as TotalCount FROM PerformanceData_CTE
                    )
                    SELECT 
                        sc.Status,
                        COALESCE(COUNT(cdc.Status), 0) AS Count,
                        COALESCE(MAX(cdc.PerformanceReview), 0) AS PerformanceReview,
                        CASE 
                            WHEN tc.TotalCount = 0 THEN 0
                            ELSE COALESCE(COUNT(cdc.Status) * 100.0 / tc.TotalCount, 0)
                        END AS Percentage
                    FROM
                        (
                            SELECT 'Poor' AS Status
                            UNION ALL SELECT 'Unsatisfied'
                            UNION ALL SELECT 'Satisfied'
                            UNION ALL SELECT 'Very Satisfied'
                        ) AS sc
                    LEFT JOIN 
                        CategorizedData_CTE cdc ON sc.Status = cdc.Status
                    CROSS JOIN 
                        TotalCount_CTE tc
                    GROUP BY 
                        sc.Status, 
                        tc.TotalCount;
                    ";

                // start zenitlaena 260307
                var fullParameters = new List<object>(parameters)
                {
                    isPostViewer ? 1 : 0,
                    string.IsNullOrEmpty(emailSession)
                        ? (object)DBNull.Value
                        : emailSession
                };
                // end zenitlaena 260307
                var Data = this.Database.SqlQuery<ReportPieDTO>(rawSQL, fullParameters.ToArray()).ToList();
                return Data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ReportPieDTO> GetPieSHEV2(bool isAdmin, bool isPostViewer, string emailSession, List<object> parameters)
        {
            try
            {
                // Update Query Desfara
                //var rawSQL = @"
                //    WITH PO_CTE AS (
                //    SELECT DISTINCT vpi.*
                //    FROM TempViewPO vp
                //    LEFT JOIN dbo.ViewPOItem vpi
                //        ON vp.Id = vpi.IdPO
                //    WHERE
                //        (
                //        @p3 IS NULL
                //        OR vpi.Destination IN (
                //            SELECT LTRIM(RTRIM(value))
                //            FROM STRING_SPLIT(@p3, ',')
                //        )
                //    )
                //        AND (
                //            @p2 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.EmployeeMaster em
                //                WHERE em.Business_Area IN (
                //                    SELECT LTRIM(RTRIM(value))
                //                    FROM STRING_SPLIT(@p2, ',')
                //                )
                //                AND vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //            )
                //        )
                //        AND (
                //            @p4 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.TempViewPO vp2
                //                JOIN dbo.EmployeeMaster em
                //                    ON vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //                WHERE vp2.Id = vp.Id
                //                AND vp2.VendorId IN (
                //                    SELECT LTRIM(RTRIM(value))
                //                    FROM STRING_SPLIT(@p4, ',')
                //                )
                //            )
                //        )
                //        AND (
                //            @p5 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.EmployeeMaster em2
                //                WHERE em2.Email = @p5
                //                AND vp.RequestorSAP LIKE '%' + em2.SAP_User_ID + '%'
                //            )
                //        )
                //),
                //GTR_CTE AS (
                //    SELECT tr.*
                //    FROM dbo.GRTr tr
                //    INNER JOIN PO_CTE po
                //        ON tr.IdItem = po.Id
                //        AND tr.POItem = po.POItem
                //    WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                //),
                //Perf_CTE AS (
                //    SELECT
                //        CASE 
                //            WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.30) + (PriceCompetitiveness * 0.20) + (VendorResponseTime * 0.15)
                //            WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.10) + (VendorResponseTime * 0.10) + (SafetyComplance * 0.20)
                //            ELSE 0
                //        END AS PerformanceReview
                //    FROM GTR_CTE g
                //    WHERE
                //        SHE = 1
                //        AND (g.IsCancel IS NULL OR LTRIM(RTRIM(g.IsCancel)) = '')
                //        AND (@p0 IS NULL OR g.CreatedAt >= @p0)
                //        AND (@p1 IS NULL OR g.CreatedAt < DATEADD(day, 1, @p1))
                //),
                //TotalCounts AS (
                //    SELECT COUNT(*) AS TotalCount
                //    FROM Perf_CTE
                //),
                //StatusCategories AS (
                //    SELECT 'Poor' AS Status
                //    UNION ALL SELECT 'Unsatisfied'
                //    UNION ALL SELECT 'Satisfied'
                //    UNION ALL SELECT 'Very Satisfied'
                //),
                //Scored AS (
                //    SELECT
                //        CASE 
                //            WHEN PerformanceReview > 0   AND PerformanceReview <= 1.50 THEN 'Poor'
                //            WHEN PerformanceReview >= 1.51 AND PerformanceReview <= 2.50 THEN 'Unsatisfied'
                //            WHEN PerformanceReview >= 2.51 AND PerformanceReview <= 3.25 THEN 'Satisfied'
                //            WHEN PerformanceReview >= 3.26 AND PerformanceReview <= 4.00 THEN 'Very Satisfied'
                //            ELSE ''
                //        END AS Status,
                //        PerformanceReview
                //    FROM Perf_CTE
                //)
                //SELECT
                //    sc.Status,
                //    COUNT(s.PerformanceReview) AS Count,
                //    COALESCE(AVG(s.PerformanceReview), 0) AS PerformanceReview, -- gunakan AVG agar tidak perlu GROUP BY nilai
                //    CASE
                //        WHEN tc.TotalCount = 0 THEN 0
                //        ELSE COUNT(s.PerformanceReview) * 100.0 / tc.TotalCount
                //    END AS Percentage
                //FROM StatusCategories sc
                //LEFT JOIN Scored s
                //    ON sc.Status = s.Status
                //CROSS JOIN TotalCounts tc
                //GROUP BY sc.Status, tc.TotalCount
                //ORDER BY sc.Status;
                //    ";
                // Update Query Desfara
                var rawSQL = @"
                    WITH PO_CTE AS (
                    SELECT DISTINCT vpi.*
                    FROM TempViewPO vp
                    LEFT JOIN dbo.ViewPOItem vpi
                        ON vp.Id = vpi.IdPO
                    LEFT JOIN [POST_APPS_MITRAL].[dbo].[Mapping_Area] ma
                        ON vpi.Destination = ma.PlantId
                    --LEFT JOIN (
                    --    SELECT DISTINCT vp2.Id
                    --    FROM dbo.TempViewPO vp2
                    --    WHERE vp2.VendorId IN (
                    --        SELECT LTRIM(RTRIM(value))
                    --        FROM STRING_SPLIT(@p4, ',')
                    --    )
                    --) VendorFilter
                    --    ON VendorFilter.Id = vp.Id
                    WHERE
                        (
                        @p3 IS NULL
                        OR vpi.Destination IN (
                            SELECT LTRIM(RTRIM(value))
                            FROM STRING_SPLIT(@p3, ',')
                        )
                    )
                        AND (
                            @p2 IS NULL
                            OR ma.Area IN (
                                SELECT LTRIM(RTRIM(value))
                                FROM STRING_SPLIT(@p2, ',')
                            )
                        )
                        AND (@p4 IS NULL OR vp.VendorId IN (
                            SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@p4, ',')
                        ))
	                    AND (
                            @p5 IS NULL
                            OR EXISTS (
                                SELECT 1
                                FROM dbo.PRHeader ph
                                WHERE
                                    ph.EUEMail IN (
                                        SELECT LTRIM(RTRIM(value))
                                        FROM STRING_SPLIT(@p5, ',')
                                    )
                                    AND ph.PRNUMBERSAP = vpi.PR_NUMBER
                            )
                        )
                        AND (
                            @p6 IS NULL
                            OR ma.RegionOrSite IN (
                                SELECT LTRIM(RTRIM(value))
                                FROM STRING_SPLIT(@p6, ',')
                            )
                        )
                        -- start zenitlaena 260307
                        AND (
                            @p7 = 0     
                            OR vpi.Destination IN (
                                SELECT DISTINCT up.PlantCode
                                FROM [POST_APPS_MITRAL].[dbo].[UserPlant] up
                                JOIN [PROC_PR_MM_SM].[dbo].[EMPLOYEEMASTER] em
                                    ON UPPER(up.userid) = UPPER(em.employee_xupj)  
                                WHERE em.email = @p8
                                  AND up.IsActive = '1'
                            )
                        )
                        -- end zenitlaena 260307
                ),
                GTR_CTE AS (
                    SELECT tr.*
                    FROM dbo.GRTr tr
                    INNER JOIN PO_CTE po
                        ON tr.IdItem = po.Id
                        AND tr.POItem = po.POItem
                    WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                ),
                Perf_CTE AS (
                    SELECT
                        CASE 
                            WHEN SHE = 0 THEN (Quality * 0.35) + (Delivery * 0.30) + (PriceCompetitiveness * 0.20) + (VendorResponseTime * 0.15)
                            WHEN SHE = 1 THEN (Quality * 0.35) + (Delivery * 0.25) + (PriceCompetitiveness * 0.10) + (VendorResponseTime * 0.10) + (SafetyComplance * 0.20)
                            ELSE 0
                        END AS PerformanceReview
                    FROM GTR_CTE g
                    WHERE
                        SHE = 1
                        AND (g.IsCancel IS NULL OR LTRIM(RTRIM(g.IsCancel)) = '')
                        AND (@p0 IS NULL OR g.CreatedAt >= @p0)
                        AND (@p1 IS NULL OR g.CreatedAt < DATEADD(day, 1, @p1))
                ),
                TotalCounts AS (
                    SELECT COUNT(*) AS TotalCount
                    FROM Perf_CTE
                ),
                StatusCategories AS (
                    SELECT 'Poor' AS Status
                    UNION ALL SELECT 'Unsatisfied'
                    UNION ALL SELECT 'Satisfied'
                    UNION ALL SELECT 'Very Satisfied'
                ),
                Scored AS (
                    SELECT
                        CASE 
                            WHEN PerformanceReview > 0   AND PerformanceReview <= 1.50 THEN 'Poor'
                            WHEN PerformanceReview >= 1.51 AND PerformanceReview <= 2.50 THEN 'Unsatisfied'
                            WHEN PerformanceReview >= 2.51 AND PerformanceReview <= 3.25 THEN 'Satisfied'
                            WHEN PerformanceReview >= 3.26 AND PerformanceReview <= 4.00 THEN 'Very Satisfied'
                            ELSE ''
                        END AS Status,
                        PerformanceReview
                    FROM Perf_CTE
                )
                SELECT
                    sc.Status,
                    COUNT(s.PerformanceReview) AS Count,
                    COALESCE(AVG(s.PerformanceReview), 0) AS PerformanceReview, -- gunakan AVG agar tidak perlu GROUP BY nilai
                    CASE
                        WHEN tc.TotalCount = 0 THEN 0
                        ELSE COUNT(s.PerformanceReview) * 100.0 / tc.TotalCount
                    END AS Percentage
                FROM StatusCategories sc
                LEFT JOIN Scored s
                    ON sc.Status = s.Status
                CROSS JOIN TotalCounts tc
                GROUP BY sc.Status, tc.TotalCount
                ORDER BY sc.Status;
                    ";

                // start zenitlaena 260307
                var fullParameters = new List<object>(parameters)
                {
                    isPostViewer ? 1 : 0,
                    string.IsNullOrEmpty(emailSession)
                        ? (object)DBNull.Value
                        : emailSession
                };
                // end zenitlaena 260307

                var Data = this.Database.SqlQuery<ReportPieDTO>(rawSQL, fullParameters.ToArray()).ToList();
                return Data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ReportPieDTO> GetPieAllSHEV2(bool isAdmin, bool isPostViewer, string emailSession, List<object> parameters)
        {
            try
            {
                // Update Query Desfara
                //var rawSQL = @"
                //    WITH PO_CTE AS (
                //    SELECT DISTINCT vpi.*
                //    FROM TempViewPO vp
                //    LEFT JOIN dbo.ViewPOItem vpi
                //        ON vp.Id = vpi.IdPO
                //    WHERE
                //        (
                //        @p3 IS NULL
                //        OR vpi.Destination IN (
                //            SELECT LTRIM(RTRIM(value))
                //            FROM STRING_SPLIT(@p3, ',')
                //        )
                //    )
                //        AND (
                //            @p2 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.EmployeeMaster em
                //                WHERE em.Business_Area IN (
                //                    SELECT LTRIM(RTRIM(value))
                //                    FROM STRING_SPLIT(@p2, ',')
                //                )
                //                AND vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //            )
                //        )
                //        AND (
                //            @p4 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.TempViewPO vp2
                //                JOIN dbo.EmployeeMaster em
                //                    ON vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //                WHERE vp2.Id = vp.Id
                //                AND vp2.VendorId IN (
                //                    SELECT LTRIM(RTRIM(value))
                //                    FROM STRING_SPLIT(@p4, ',')
                //                )
                //            )
                //        )
                //        AND (
                //            @p5 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.EmployeeMaster em2
                //                WHERE em2.Email = @p5
                //                AND vp.RequestorSAP LIKE '%' + em2.SAP_User_ID + '%'
                //            )
                //        )
                //),
                //GTR_CTE AS (
                //    SELECT tr.*
                //    FROM dbo.GRTr tr
                //    INNER JOIN PO_CTE po
                //        ON tr.IdItem = po.Id
                //    AND tr.POItem = po.POItem
                //    WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                //),
                //Perf_CTE AS (
                //    SELECT
                //        g.Id,
                //        g.IdItem,
                //        g.POItem,
                //        g.SHE,
                //        g.Quality,
                //        g.Delivery,
                //        g.PriceCompetitiveness,
                //        g.VendorResponseTime,
                //        g.SafetyComplance,
                //        g.IsCancel,
                //        g.CreatedAt,
                //        CASE 
                //            WHEN g.SHE = 0 THEN (g.Quality * 0.35) + (g.Delivery * 0.3) + (g.PriceCompetitiveness * 0.2) + (g.VendorResponseTime * 0.15)
                //            WHEN g.SHE = 1 THEN (g.Quality * 0.35) + (g.Delivery * 0.25) + (g.PriceCompetitiveness * 0.1) + (g.VendorResponseTime * 0.1) + (g.SafetyComplance * 0.2)
                //            ELSE 0
                //        END AS PerformanceReviewScore
                //    FROM GTR_CTE g
                //    WHERE
                //        (g.IsCancel IS NULL OR LTRIM(RTRIM(g.IsCancel)) = '')
                //        AND (@p0 IS NULL OR g.CreatedAt >= @p0)
                //        AND (@p1 IS NULL OR g.CreatedAt < DATEADD(day, 1, @p1))
                //),
                //Status_Buckets AS (
                //    SELECT 'Poor' AS Status
                //    UNION ALL SELECT 'Unsatisfied'
                //    UNION ALL SELECT 'Satisfied'
                //    UNION ALL SELECT 'Very Satisfied'
                //),
                //Total_Count AS (
                //    SELECT COUNT(*) AS TotalCount
                //    FROM Perf_CTE
                //)
                //SELECT
                //    sb.Status,
                //    COALESCE(COUNT(p.PerformanceReviewScore), 0) AS Count,
                //    COALESCE(p.PerformanceReviewScore, 0) AS PerformanceReview,
                //    CASE 
                //        WHEN tc.TotalCount = 0 THEN 0
                //        ELSE COALESCE(COUNT(p.PerformanceReviewScore) * 100.0 / tc.TotalCount, 0)
                //    END AS Percentage
                //FROM Status_Buckets sb
                //LEFT JOIN Perf_CTE p
                //    ON sb.Status = CASE 
                //        WHEN p.PerformanceReviewScore > 0    AND p.PerformanceReviewScore <= 1.50 THEN 'Poor'
                //        WHEN p.PerformanceReviewScore >= 1.51 AND p.PerformanceReviewScore <= 2.50 THEN 'Unsatisfied'
                //        WHEN p.PerformanceReviewScore >= 2.51 AND p.PerformanceReviewScore <= 3.25 THEN 'Satisfied'
                //        WHEN p.PerformanceReviewScore >= 3.26 AND p.PerformanceReviewScore <= 4.00 THEN 'Very Satisfied'
                //        ELSE ''
                //    END
                //CROSS JOIN Total_Count tc
                //GROUP BY
                //    sb.Status,
                //    p.PerformanceReviewScore,
                //    tc.TotalCount;
                //    ";
                // Update Query Desfara
                var rawSQL = @"
                    WITH PO_CTE AS (
                    SELECT DISTINCT vpi.*
                    FROM TempViewPO vp
                    LEFT JOIN dbo.ViewPOItem vpi
                        ON vp.Id = vpi.IdPO
                    LEFT JOIN [POST_APPS_MITRAL].[dbo].[Mapping_Area] ma
                        ON vpi.Destination = ma.PlantId
                    --LEFT JOIN (
                    --    SELECT DISTINCT vp2.Id
                    --    FROM dbo.TempViewPO vp2
                    --    WHERE vp2.VendorId IN (
                    --        SELECT LTRIM(RTRIM(value))
                    --        FROM STRING_SPLIT(@p4, ',')
                    --    )
                    --) VendorFilter
                    --    ON VendorFilter.Id = vp.Id
                    WHERE
                        (
                        @p3 IS NULL
                        OR vpi.Destination IN (
                            SELECT LTRIM(RTRIM(value))
                            FROM STRING_SPLIT(@p3, ',')
                        )
                    )
                        AND (
                            @p2 IS NULL
                            OR ma.Area IN (
                                SELECT LTRIM(RTRIM(value))
                                FROM STRING_SPLIT(@p2, ',')
                            )
                        )
                        AND (@p4 IS NULL OR vp.VendorId IN (
                            SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@p4, ',')
                        ))
	                    AND (
                            @p5 IS NULL
                            OR EXISTS (
                                SELECT 1
                                FROM dbo.PRHeader ph
                                WHERE
                                    ph.EUEMail IN (
                                        SELECT LTRIM(RTRIM(value))
                                        FROM STRING_SPLIT(@p5, ',')
                                    )
                                    AND ph.PRNUMBERSAP = vpi.PR_NUMBER
                            )
                        )
                        AND (
                            @p6 IS NULL
                            OR ma.RegionOrSite IN (
                                SELECT LTRIM(RTRIM(value))
                                FROM STRING_SPLIT(@p6, ',')
                            )
                        )
                       -- start zenitlaena 260307
                        AND (
                            @p7 = 0     
                            OR vpi.Destination IN (
                                SELECT DISTINCT up.PlantCode
                                FROM [POST_APPS_MITRAL].[dbo].[UserPlant] up
                                JOIN [PROC_PR_MM_SM].[dbo].[EMPLOYEEMASTER] em
                                    ON UPPER(up.userid) = UPPER(em.employee_xupj)  
                                WHERE em.email = @p8
                                  AND up.IsActive = '1'
                            )
                        )
                        -- end zenitlaena 260307
                ),
                GTR_CTE AS (
                    SELECT tr.*
                    FROM dbo.GRTr tr
                    INNER JOIN PO_CTE po
                        ON tr.IdItem = po.Id
                    AND tr.POItem = po.POItem
                    WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                ),
                Perf_CTE AS (
                    SELECT
                        g.Id,
                        g.IdItem,
                        g.POItem,
                        g.SHE,
                        g.Quality,
                        g.Delivery,
                        g.PriceCompetitiveness,
                        g.VendorResponseTime,
                        g.SafetyComplance,
                        g.IsCancel,
                        g.CreatedAt,
                        CASE 
                            WHEN g.SHE = 0 THEN (g.Quality * 0.35) + (g.Delivery * 0.3) + (g.PriceCompetitiveness * 0.2) + (g.VendorResponseTime * 0.15)
                            WHEN g.SHE = 1 THEN (g.Quality * 0.35) + (g.Delivery * 0.25) + (g.PriceCompetitiveness * 0.1) + (g.VendorResponseTime * 0.1) + (g.SafetyComplance * 0.2)
                            ELSE 0
                        END AS PerformanceReviewScore
                    FROM GTR_CTE g
                    WHERE
                        (g.IsCancel IS NULL OR LTRIM(RTRIM(g.IsCancel)) = '')
                        AND (@p0 IS NULL OR g.CreatedAt >= @p0)
                        AND (@p1 IS NULL OR g.CreatedAt < DATEADD(day, 1, @p1))
                ),
                Status_Buckets AS (
                    SELECT 'Poor' AS Status
                    UNION ALL SELECT 'Unsatisfied'
                    UNION ALL SELECT 'Satisfied'
                    UNION ALL SELECT 'Very Satisfied'
                ),
                Total_Count AS (
                    SELECT COUNT(*) AS TotalCount
                    FROM Perf_CTE
                )
                SELECT
                    sb.Status,
                    COALESCE(COUNT(p.PerformanceReviewScore), 0) AS Count,
                    COALESCE(p.PerformanceReviewScore, 0) AS PerformanceReview,
                    CASE 
                        WHEN tc.TotalCount = 0 THEN 0
                        ELSE COALESCE(COUNT(p.PerformanceReviewScore) * 100.0 / tc.TotalCount, 0)
                    END AS Percentage
                FROM Status_Buckets sb
                LEFT JOIN Perf_CTE p
                    ON sb.Status = CASE 
                        WHEN p.PerformanceReviewScore > 0    AND p.PerformanceReviewScore <= 1.50 THEN 'Poor'
                        WHEN p.PerformanceReviewScore >= 1.51 AND p.PerformanceReviewScore <= 2.50 THEN 'Unsatisfied'
                        WHEN p.PerformanceReviewScore >= 2.51 AND p.PerformanceReviewScore <= 3.25 THEN 'Satisfied'
                        WHEN p.PerformanceReviewScore >= 3.26 AND p.PerformanceReviewScore <= 4.00 THEN 'Very Satisfied'
                        ELSE ''
                    END
                CROSS JOIN Total_Count tc
                GROUP BY
                    sb.Status,
                    p.PerformanceReviewScore,
                    tc.TotalCount;
                    ";

                // start zenitlaena 260307
                var fullParameters = new List<object>(parameters)
                {
                    isPostViewer ? 1 : 0,
                    string.IsNullOrEmpty(emailSession)
                        ? (object)DBNull.Value
                        : emailSession
                };
                // end zenitlaena 260307

                var Data = this.Database.SqlQuery<ReportPieDTO>(rawSQL, fullParameters.ToArray()).ToList();
                return Data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ReportTrendDTO> GetTrendPerformanceV2(bool isAdmin, bool isPostViewer, string emailSession, List<object> parameters)
        {
            try
            {
                // Update Query Desfara
                //var rawSQL = @"
                //WITH 
                //    MonthsCTE AS (
                //        SELECT 1 AS MonthNumber
                //        UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 
                //        UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 
                //        UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10 
                //        UNION ALL SELECT 11 UNION ALL SELECT 12
                //    ),
                //    YearsCTE AS (
                //        SELECT YEAR(GETDATE()) AS YearNumber
                //        UNION ALL
                //        SELECT YEAR(GETDATE()) - 1
                //    ),
                //    CalendarCTE AS (
                //        SELECT y.YearNumber, m.MonthNumber
                //        FROM YearsCTE y
                //        CROSS JOIN MonthsCTE m
                //    ), 
                //    -- HAPUS 'WITH' DI SINI, CUKUP KOMA DARI CTE SEBELUMNYA
                //    PO_CTE AS (
                //        SELECT DISTINCT vpi.*
                //        FROM TempViewPO vp
                //        LEFT JOIN dbo.ViewPOItem vpi
                //            ON vp.Id = vpi.IdPO
                //        WHERE
                //            (
                //            @p3 IS NULL
                //            OR vpi.Destination IN (
                //                SELECT LTRIM(RTRIM(value))
                //                FROM STRING_SPLIT(@p3, ',')
                //            )
                //        )
                //            AND (
                //                @p2 IS NULL
                //                OR EXISTS (
                //                    SELECT 1
                //                    FROM dbo.EmployeeMaster em
                //                    WHERE em.Business_Area IN (
                //                        SELECT LTRIM(RTRIM(value))
                //                        FROM STRING_SPLIT(@p2, ',')
                //                    )
                //                    AND vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //                )
                //            )
                //            AND (
                //                @p4 IS NULL
                //                OR EXISTS (
                //                    SELECT 1
                //                    FROM dbo.TempViewPO vp2
                //                    JOIN dbo.EmployeeMaster em
                //                        ON vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //                    WHERE vp2.Id = vp.Id
                //                    AND vp2.VendorId IN (
                //                        SELECT LTRIM(RTRIM(value))
                //                        FROM STRING_SPLIT(@p4, ',')
                //                    )
                //                )
                //            )
                //            AND (
                //                @p5 IS NULL
                //                OR EXISTS (
                //                    SELECT 1
                //                    FROM dbo.EmployeeMaster em2
                //                    WHERE em2.Email = @p5
                //                    AND vp.RequestorSAP LIKE '%' + em2.SAP_User_ID + '%'
                //                )
                //            )
                //    ),
                //    GTR_CTE AS (
                //        SELECT tr.*
                //        FROM dbo.GRTr tr
                //        INNER JOIN PO_CTE po
                //            ON tr.IdItem = po.Id
                //            AND tr.POItem = po.POItem
                //        WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                //    ),
                //    Performance_CTE AS (
                //        SELECT 
                //            YEAR(gtr.CreatedAt) AS YearNumber,
                //            MONTH(gtr.CreatedAt) AS MonthNumber,
                //            AVG(gtr.PerformanceReview) AS AvgPerformance
                //        FROM GTR_CTE gtr
                //        WHERE 
                //            (gtr.IsCancel IS NULL OR LTRIM(RTRIM(gtr.IsCancel)) = '')
                //        GROUP BY 
                //            YEAR(gtr.CreatedAt), 
                //            MONTH(gtr.CreatedAt)
                //    )
                //    -- SELECT Final
                //    SELECT 
                //        c.YearNumber,
                //        c.MonthNumber AS [Month],
                //        CAST(ISNULL(p.AvgPerformance, 0.00) AS DECIMAL(5,2)) AS PerformanceReview
                //    FROM 
                //        CalendarCTE c
                //    LEFT JOIN 
                //        Performance_CTE p ON c.YearNumber = p.YearNumber AND c.MonthNumber = p.MonthNumber
                //    ORDER BY 
                //        c.YearNumber, 
                //        c.MonthNumber;
                //    ";
                // Update Query Desfara
                var rawSQL = @"
                WITH 
                    MonthsCTE AS (
                        SELECT 1 AS MonthNumber
                        UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 
                        UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 
                        UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10 
                        UNION ALL SELECT 11 UNION ALL SELECT 12
                    ),
                    CalendarCTE AS (
                    SELECT 
                        YEAR(@p0) AS YearNumber,
                        MONTH(@p0) AS MonthNumber,
                        DATEFROMPARTS(YEAR(@p0), MONTH(@p0), 1) AS FirstDate
                    UNION ALL
                    SELECT 
                        YEAR(DATEADD(MONTH, 1, FirstDate)),
                        MONTH(DATEADD(MONTH, 1, FirstDate)),
                        DATEADD(MONTH, 1, FirstDate)
                    FROM CalendarCTE
                    WHERE DATEADD(MONTH, 1, FirstDate) 
                          <= DATEFROMPARTS(YEAR(@p1), MONTH(@p1), 1)
                    ), 
                    -- HAPUS 'WITH' DI SINI, CUKUP KOMA DARI CTE SEBELUMNYA
                    PO_CTE AS (
                        SELECT DISTINCT vpi.*
                        FROM TempViewPO vp
                        LEFT JOIN dbo.ViewPOItem vpi
                            ON vp.Id = vpi.IdPO
                        LEFT JOIN [POST_APPS_MITRAL].[dbo].[Mapping_Area] ma
                            ON vpi.Destination = ma.PlantId
                        --LEFT JOIN (
                        --    SELECT DISTINCT vp2.Id
                        --    FROM dbo.TempViewPO vp2
                        --    WHERE vp2.VendorId IN (
                        --        SELECT LTRIM(RTRIM(value))
                        --        FROM STRING_SPLIT(@p4, ',')
                        --    )
                        --) VendorFilter
                        --    ON VendorFilter.Id = vp.Id
                        WHERE
                            (
                            @p3 IS NULL
                            OR vpi.Destination IN (
                                SELECT LTRIM(RTRIM(value))
                                FROM STRING_SPLIT(@p3, ',')
                            )
                        )
                            AND (
                                @p2 IS NULL
                                OR ma.Area IN (
                                    SELECT LTRIM(RTRIM(value))
                                    FROM STRING_SPLIT(@p2, ',')
                                )
                            )
                            AND (@p4 IS NULL OR vp.VendorId IN (
                                SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@p4, ',')
                            ))
	                        AND (
                                @p5 IS NULL
                                OR EXISTS (
                                    SELECT 1
                                    FROM dbo.PRHeader ph
                                    WHERE
                                        ph.EUEMail IN (
                                            SELECT LTRIM(RTRIM(value))
                                            FROM STRING_SPLIT(@p5, ',')
                                        )
                                        AND ph.PRNUMBERSAP = vpi.PR_NUMBER
                                )
                            )
                            AND (
                                @p6 IS NULL
                                OR ma.RegionOrSite IN (
                                    SELECT LTRIM(RTRIM(value))
                                    FROM STRING_SPLIT(@p6, ',')
                                )
                            )
                           -- start zenitlaena 260307
                            AND (
                                @p7 = 0     
                                OR vpi.Destination IN (
                                    SELECT DISTINCT up.PlantCode
                                    FROM [POST_APPS_MITRAL].[dbo].[UserPlant] up
                                    JOIN [PROC_PR_MM_SM].[dbo].[EMPLOYEEMASTER] em
                                        ON UPPER(up.userid) = UPPER(em.employee_xupj)  
                                    WHERE em.email = @p8
                                      AND up.IsActive = '1'
                                )
                            )
                        -- end zenitlaena 260307
                    ),
                    GTR_CTE AS (
                        SELECT tr.*
                        FROM dbo.GRTr tr
                        INNER JOIN PO_CTE po
                            ON tr.IdItem = po.Id
                            AND tr.POItem = po.POItem
                        WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                    ),
                    Performance_CTE AS (
                        SELECT 
                            YEAR(gtr.CreatedAt) AS YearNumber,
                            MONTH(gtr.CreatedAt) AS MonthNumber,
                            AVG(gtr.PerformanceReview) AS AvgPerformance
                        FROM GTR_CTE gtr
                        WHERE 
                            (gtr.IsCancel IS NULL OR LTRIM(RTRIM(gtr.IsCancel)) = '')
                        GROUP BY 
                            YEAR(gtr.CreatedAt), 
                            MONTH(gtr.CreatedAt)
                    )
                    -- SELECT Final
                    SELECT 
                        c.YearNumber,
                        c.MonthNumber AS [Month],
                        CAST(ISNULL(p.AvgPerformance, 0.00) AS DECIMAL(5,2)) AS PerformanceReview
                    FROM 
                        CalendarCTE c
                    LEFT JOIN 
                        Performance_CTE p ON c.YearNumber = p.YearNumber AND c.MonthNumber = p.MonthNumber
                    ORDER BY 
                        c.YearNumber, 
                        c.MonthNumber;
                    ";

                // start zenitlaena 260307
                var fullParameters = new List<object>(parameters)
                {
                    isPostViewer ? 1 : 0,
                    string.IsNullOrEmpty(emailSession)
                        ? (object)DBNull.Value
                        : emailSession
                };
                // end zenitlaena 260307

                var Data = this.Database.SqlQuery<ReportTrendDTO>(rawSQL, fullParameters.ToArray()).ToList();
                return Data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ReportTrendDTO> GetTrendLeadTimeV2(bool isAdmin, bool isPostViewer, string emailSession, List<object> parameters)
        {
            try
            {
                // Update Query Desfara
                //var rawSQL = @"
                //WITH 
                //    MonthsCTE AS (
                //        SELECT 1 AS MonthNumber
                //        UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 
                //        UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 
                //        UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10 
                //        UNION ALL SELECT 11 UNION ALL SELECT 12
                //    ),
                //    YearsCTE AS (
                //        SELECT YEAR(GETDATE()) AS YearNumber
                //        UNION ALL
                //        SELECT YEAR(GETDATE()) - 1
                //    ),
                //    CalendarCTE AS (
                //        SELECT y.YearNumber, m.MonthNumber
                //        FROM YearsCTE y
                //        CROSS JOIN MonthsCTE m
                //    ),
                //    PO_CTE AS (
                //        SELECT DISTINCT vpi.*
                //        FROM TempViewPO vp
                //        LEFT JOIN dbo.ViewPOItem vpi
                //            ON vp.Id = vpi.IdPO
                //        WHERE
                //            (
                //            @p3 IS NULL
                //            OR vpi.Destination IN (
                //                SELECT LTRIM(RTRIM(value))
                //                FROM STRING_SPLIT(@p3, ',')
                //            )
                //        )
                //            AND (
                //                @p2 IS NULL
                //                OR EXISTS (
                //                    SELECT 1
                //                    FROM dbo.EmployeeMaster em
                //                    WHERE em.Business_Area IN (
                //                        SELECT LTRIM(RTRIM(value))
                //                        FROM STRING_SPLIT(@p2, ',')
                //                    )
                //                    AND vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //                )
                //            )
                //            AND (
                //                @p4 IS NULL
                //                OR EXISTS (
                //                    SELECT 1
                //                    FROM dbo.TempViewPO vp2
                //                    JOIN dbo.EmployeeMaster em
                //                        ON vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //                    WHERE vp2.Id = vp.Id
                //                    AND vp2.VendorId IN (
                //                        SELECT LTRIM(RTRIM(value))
                //                        FROM STRING_SPLIT(@p4, ',')
                //                    )
                //                )
                //            )
                //            AND (
                //                @p5 IS NULL
                //                OR EXISTS (
                //                    SELECT 1
                //                    FROM dbo.EmployeeMaster em2
                //                    WHERE em2.Email = @p5
                //                    AND vp.RequestorSAP LIKE '%' + em2.SAP_User_ID + '%'
                //                )
                //            )
                //    ),
                //    GTR_CTE AS (
                //        SELECT tr.*
                //        FROM dbo.GRTr tr
                //        INNER JOIN PO_CTE po
                //            ON tr.IdItem = po.Id
                //            AND tr.POItem = po.POItem
                //        WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                //    ),
                //    LeadTimeCalc_CTE AS (
                //        SELECT
                //            a.GRNumber,
                //            MIN(a.CreatedAt) as StartDate, 
                //            DATEDIFF(MINUTE, MIN(a.CreatedAt), MAX(b.UploadedDate)) as LeadTime
                //        FROM GTR_CTE a
                //        INNER JOIN POST_APPS.dbo.TrRequestAttachment b ON a.IdItem = b.ItemID
                //        WHERE 
                //            (a.IsCancel IS NULL OR LTRIM(RTRIM(a.IsCancel)) <> 'X')
                //            AND b.CodeAttachment = 'BAST' 
                //            AND b.IsActive = 1
                //            AND b.IsRejected = 0
                //            -- Filter Parameter Tanggal dipindahkan ke sini untuk memfilter data lebih awal
                //        AND (
                //                (@p0 IS NULL OR a.CreatedAt >= @p0)
                //                AND (@p1 IS NULL OR a.CreatedAt <= @p1)
                //            )
                //        GROUP BY 
                //            a.GRNumber
                //    ),
                //    MonthlySummary_CTE AS (
                //        SELECT 	
                //            YEAR(StartDate) as YearNumber,
                //            MONTH(StartDate) as [Month],
                //            AVG(LeadTime) as AvgLeadTime
                //        FROM LeadTimeCalc_CTE
                //        GROUP BY
                //            YEAR(StartDate),
                //            MONTH(StartDate)
                //    )
                //SELECT 
                //    c.YearNumber,
                //    c.MonthNumber as [Month],
                //    ABS(CAST(ISNULL(summ.AvgLeadTime, 0.00) AS DECIMAL(10,2))) as PerformanceReview
                //FROM CalendarCTE c
                //LEFT JOIN MonthlySummary_CTE summ 
                //    ON c.YearNumber = summ.YearNumber 
                //    AND c.MonthNumber = summ.[Month]
                //ORDER BY 
                //    c.YearNumber, 
                //    c.MonthNumber;
                //";
                // Update Query Desfara
                var rawSQL = @"
                WITH 
                    MonthsCTE AS (
                        SELECT 1 AS MonthNumber
                        UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 
                        UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 
                        UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10 
                        UNION ALL SELECT 11 UNION ALL SELECT 12
                    ),
                    CalendarCTE AS (
                    SELECT 
                        YEAR(@p0) AS YearNumber,
                        MONTH(@p0) AS MonthNumber,
                        DATEFROMPARTS(YEAR(@p0), MONTH(@p0), 1) AS FirstDate
                    UNION ALL
                    SELECT 
                        YEAR(DATEADD(MONTH, 1, FirstDate)),
                        MONTH(DATEADD(MONTH, 1, FirstDate)),
                        DATEADD(MONTH, 1, FirstDate)
                    FROM CalendarCTE
                    WHERE DATEADD(MONTH, 1, FirstDate) 
                          <= DATEFROMPARTS(YEAR(@p1), MONTH(@p1), 1)
                    ), 
                    PO_CTE AS (
                        SELECT DISTINCT vpi.*
                        FROM TempViewPO vp
                        LEFT JOIN dbo.ViewPOItem vpi
                            ON vp.Id = vpi.IdPO
                        LEFT JOIN [POST_APPS_MITRAL].[dbo].[Mapping_Area] ma
                            ON vpi.Destination = ma.PlantId
                        --LEFT JOIN (
                        --    SELECT DISTINCT vp2.Id
                        --    FROM dbo.TempViewPO vp2
                        --    WHERE vp2.VendorId IN (
                        --        SELECT LTRIM(RTRIM(value))
                        --        FROM STRING_SPLIT(@p4, ',')
                        --    )
                        --) VendorFilter
                        --     ON VendorFilter.Id = vp.Id
                        WHERE
                            (
                            @p3 IS NULL
                            OR vpi.Destination IN (
                                SELECT LTRIM(RTRIM(value))
                                FROM STRING_SPLIT(@p3, ',')
                            )
                        )
                            AND (
                                @p2 IS NULL
                                OR ma.Area IN (
                                    SELECT LTRIM(RTRIM(value))
                                    FROM STRING_SPLIT(@p2, ',')
                                )
                            )
                            AND (@p4 IS NULL OR vp.VendorId IN (
                                SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@p4, ',')
                            ))
	                        AND (
                                @p5 IS NULL
                                OR EXISTS (
                                    SELECT 1
                                    FROM dbo.PRHeader ph
                                    WHERE
                                        ph.EUEMail IN (
                                            SELECT LTRIM(RTRIM(value))
                                            FROM STRING_SPLIT(@p5, ',')
                                        )
                                        AND ph.PRNUMBERSAP = vpi.PR_NUMBER
                                )
                            )
                            AND (
                                @p6 IS NULL
                                OR ma.RegionOrSite IN (
                                    SELECT LTRIM(RTRIM(value))
                                    FROM STRING_SPLIT(@p6, ',')
                                )
                            )
                           -- start zenitlaena 260307
                            AND (
                                @p7 = 0     
                                OR vpi.Destination IN (
                                    SELECT DISTINCT up.PlantCode
                                    FROM [POST_APPS_MITRAL].[dbo].[UserPlant] up
                                    JOIN [PROC_PR_MM_SM].[dbo].[EMPLOYEEMASTER] em
                                        ON UPPER(up.userid) = UPPER(em.employee_xupj)  
                                    WHERE em.email = @p8
                                      AND up.IsActive = '1'
                                )
                            )
                        -- end zenitlaena 260307
               
                    ),
                    GTR_CTE AS (
                        SELECT tr.*
                        FROM dbo.GRTr tr
                        INNER JOIN PO_CTE po
                            ON tr.IdItem = po.Id
                            AND tr.POItem = po.POItem
                        WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                    ),
                    LeadTimeCalc_CTE AS (
                        SELECT
                            a.GRNumber,
                            MIN(a.CreatedAt) as StartDate, 
                            DATEDIFF(MINUTE, MIN(a.CreatedAt), MAX(b.UploadedDate)) as LeadTime
                        FROM GTR_CTE a
                        INNER JOIN POST_APPS.dbo.TrRequestAttachment b ON a.IdItem = b.ItemID
                        WHERE 
                            (a.IsCancel IS NULL OR LTRIM(RTRIM(a.IsCancel)) <> 'X')
                            AND b.CodeAttachment = 'BAST' 
                            AND b.IsActive = 1
                            AND b.IsRejected = 0
                            -- Filter Parameter Tanggal dipindahkan ke sini untuk memfilter data lebih awal
                        AND (
                                (@p0 IS NULL OR a.CreatedAt >= @p0)
                                AND (@p1 IS NULL OR a.CreatedAt <= @p1)
                            )
                        GROUP BY 
                            a.GRNumber
                    ),
                    MonthlySummary_CTE AS (
                        SELECT 	
                            YEAR(StartDate) as YearNumber,
                            MONTH(StartDate) as [Month],
                            AVG(LeadTime) as AvgLeadTime
                        FROM LeadTimeCalc_CTE
                        GROUP BY
                            YEAR(StartDate),
                            MONTH(StartDate)
                    )
                SELECT 
                    c.YearNumber,
                    c.MonthNumber as [Month],
                    ABS(CAST(ISNULL(summ.AvgLeadTime, 0.00) AS DECIMAL(10,2))) as PerformanceReview
                FROM CalendarCTE c
                LEFT JOIN MonthlySummary_CTE summ 
                    ON c.YearNumber = summ.YearNumber 
                    AND c.MonthNumber = summ.[Month]
                ORDER BY 
                    c.YearNumber, 
                    c.MonthNumber;
                ";
                // start zenitlaena 260307
                var fullParameters = new List<object>(parameters)
                {
                    isPostViewer ? 1 : 0,
                    string.IsNullOrEmpty(emailSession)
                        ? (object)DBNull.Value
                        : emailSession
                };
                // end zenitlaena 260307

                var Data = this.Database.SqlQuery<ReportTrendDTO>(rawSQL, fullParameters.ToArray()).ToList();
                return Data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public GRSpeedoReportDTO GetSpeedoReportV2(bool isAdmin, bool isPostViewer, string emailSession, List<object> parameters)
        {
            try
            {
                // Update Query Desfara
                //    var rawSQL = @"
                //    WITH PO_CTE AS (
                //    SELECT DISTINCT vpi.*
                //    FROM TempViewPO vp
                //    LEFT JOIN dbo.ViewPOItem vpi
                //        ON vp.Id = vpi.IdPO
                //    WHERE
                //        (
                //        @p3 IS NULL
                //        OR vpi.Destination IN (
                //            SELECT LTRIM(RTRIM(value))
                //            FROM STRING_SPLIT(@p3, ',')
                //        )
                //    )
                //        AND (
                //            @p2 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.EmployeeMaster em
                //                WHERE em.Business_Area IN (
                //                    SELECT LTRIM(RTRIM(value))
                //                    FROM STRING_SPLIT(@p2, ',')
                //                )
                //                AND vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //            )
                //        )
                //        AND (
                //            @p4 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.TempViewPO vp2
                //                JOIN dbo.EmployeeMaster em
                //                    ON vp.RequestorSAP LIKE '%' + em.SAP_User_ID + '%'
                //                WHERE vp2.Id = vp.Id
                //                AND vp2.VendorId IN (
                //                    SELECT LTRIM(RTRIM(value))
                //                    FROM STRING_SPLIT(@p4, ',')
                //                )
                //            )
                //        )
                //        AND (
                //            @p5 IS NULL
                //            OR EXISTS (
                //                SELECT 1
                //                FROM dbo.EmployeeMaster em2
                //                WHERE em2.Email = @p5
                //                AND vp.RequestorSAP LIKE '%' + em2.SAP_User_ID + '%'
                //            )
                //        )
                //),
                //    GTR_CTE AS (
                //        SELECT tr.*
                //        FROM dbo.GRTr tr
                //        INNER JOIN PO_CTE po
                //            ON tr.IdItem = po.Id
                //            AND tr.POItem = po.POItem
                //        WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                //    ),

                //    LeadTime_CTE AS (
                //        SELECT
                //            a.GrNumber,
                //            -- Hitung LeadTime dalam menit: (Max Uploaded - Min Created)
                //            DATEDIFF(MINUTE, MIN(a.CreatedAt), MAX(b.UploadedDate)) AS LeadTimeMinutes
                //        FROM GTR_CTE a
                //        INNER JOIN POST_APPS.dbo.TrRequestAttachment b ON a.IdItem = b.ItemID
                //        WHERE 
                //            (ISNULL(a.IsCancel, '') <> 'X') -- Handling null safer than trim check
                //            AND b.CodeAttachment = 'BAST' 
                //            AND b.IsActive = 1
                //            AND b.IsRejected = 0
                //            AND (
                //                    (@p0 IS NULL OR a.CreatedAt >= @p0)
                //                    AND (@p1 IS NULL OR a.CreatedAt <= @p1)
                //                )
                //        GROUP BY 
                //            a.GrNumber
                //    ),

                //    Summary_CTE AS (
                //        SELECT
                //            AVG(LeadTimeMinutes) AS AvgLeadTime,
                //            COUNT(GrNumber) AS TotalGRBAST,
                //            -- Hitung jumlah GR yang <= 2 Hari (2 hari * 24 jam * 60 menit = 2880 menit)
                //            SUM(CASE WHEN LeadTimeMinutes <= (60 * 24 * 2) THEN 1 ELSE 0 END) AS CountSLA_Under2Days,
                //            -- Hitung jumlah GR yang > 2 Hari
                //            SUM(CASE WHEN LeadTimeMinutes > (60 * 24 * 2) THEN 1 ELSE 0 END) AS CountSLA_Over2Days
                //        FROM LeadTime_CTE
                //    )

                //    -- SELECT Final
                //    SELECT 
                //    ISNULL(ABS(AvgLeadTime), 0) AS AvgLeadTime,

                //    -- Kalkulasi Persentase SLA <= 2 Hari
                //    CAST(CASE 
                //        WHEN TotalGRBAST > 0 THEN (CountSLA_Under2Days * 100.0) / TotalGRBAST 
                //        ELSE 0 
                //    END AS DECIMAL(18,2)) AS SLA2HKPerc,

                //    -- Kalkulasi Persentase SLA > 2 Hari
                //    CAST(CASE 
                //        WHEN TotalGRBAST > 0 THEN (CountSLA_Over2Days * 100.0) / TotalGRBAST 
                //        ELSE 0 
                //    END AS DECIMAL(18,2)) AS SLAMoreThan2HKPerc
                //    FROM Summary_CTE;
                //    ";
                // Update Query Desfara
                var rawSQL = @"
                WITH PO_CTE AS (
                SELECT DISTINCT vpi.*
                FROM TempViewPO vp
                LEFT JOIN dbo.ViewPOItem vpi
                    ON vp.Id = vpi.IdPO
                LEFT JOIN [POST_APPS_MITRAL].[dbo].[Mapping_Area] ma
                    ON vpi.Destination = ma.PlantId
                --LEFT JOIN (
                --    SELECT DISTINCT vp2.Id
                --    FROM dbo.TempViewPO vp2
                --    WHERE vp2.VendorId IN (
                --        SELECT LTRIM(RTRIM(value))
                --        FROM STRING_SPLIT(@p4, ',')
                --    )
                --) VendorFilter
                --    ON VendorFilter.Id = vp.Id
                WHERE
                    (
                    @p3 IS NULL
                    OR vpi.Destination IN (
                        SELECT LTRIM(RTRIM(value))
                        FROM STRING_SPLIT(@p3, ',')
                    )
                )
                    AND (
                        @p2 IS NULL
                        OR ma.Area IN (
                            SELECT LTRIM(RTRIM(value))
                            FROM STRING_SPLIT(@p2, ',')
                        )
                    )
                    AND (@p4 IS NULL OR vp.VendorId IN (
                        SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@p4, ',')
                    ))
	                AND (
                        @p5 IS NULL
                        OR EXISTS (
                            SELECT 1
                            FROM dbo.PRHeader ph
                            WHERE
                                ph.EUEMail IN (
                                    SELECT LTRIM(RTRIM(value))
                                    FROM STRING_SPLIT(@p5, ',')
                                )
                                AND ph.PRNUMBERSAP = vpi.PR_NUMBER
                        )
                    )
                    AND (
                        @p6 IS NULL
                        OR ma.RegionOrSite IN (
                            SELECT LTRIM(RTRIM(value))
                            FROM STRING_SPLIT(@p6, ',')
                        )
                    )
                    -- start zenitlaena 260307
                       AND (
                            @p7 = 0     
                            OR vpi.Destination IN (
                                SELECT DISTINCT up.PlantCode
                                FROM [POST_APPS_MITRAL].[dbo].[UserPlant] up
                                JOIN [PROC_PR_MM_SM].[dbo].[EMPLOYEEMASTER] em
                                    ON UPPER(up.userid) = UPPER(em.employee_xupj)  
                                WHERE em.email = @p8
                                  AND up.IsActive = '1'
                            )
                        )
                        -- end zenitlaena 260307
               
            ),
                GTR_CTE AS (
                    SELECT tr.*
                    FROM dbo.GRTr tr
                    INNER JOIN PO_CTE po
                        ON tr.IdItem = po.Id
                        AND tr.POItem = po.POItem
                    WHERE (tr.IsSAP IS NULL OR tr.IsSAP = '')
                ),

                LeadTime_CTE AS (
                    SELECT
                        a.GrNumber,
                        -- Hitung LeadTime dalam menit: (Max Uploaded - Min Created)
                        DATEDIFF(MINUTE, MIN(a.CreatedAt), MAX(b.UploadedDate)) AS LeadTimeMinutes
                    FROM GTR_CTE a
                    INNER JOIN POST_APPS.dbo.TrRequestAttachment b ON a.IdItem = b.ItemID
                    WHERE 
                        (ISNULL(a.IsCancel, '') <> 'X') -- Handling null safer than trim check
                        AND b.CodeAttachment = 'BAST' 
                        AND b.IsActive = 1
                        AND b.IsRejected = 0
                        AND (
                                (@p0 IS NULL OR a.CreatedAt >= @p0)
                                AND (@p1 IS NULL OR a.CreatedAt <= @p1)
                            )
                    GROUP BY 
                        a.GrNumber
                ),

                Summary_CTE AS (
                    SELECT
                        AVG(LeadTimeMinutes) AS AvgLeadTime,
                        COUNT(GrNumber) AS TotalGRBAST,
                        -- Hitung jumlah GR yang <= 2 Hari (2 hari * 24 jam * 60 menit = 2880 menit)
                        SUM(CASE WHEN LeadTimeMinutes <= (60 * 24 * 2) THEN 1 ELSE 0 END) AS CountSLA_Under2Days,
                        -- Hitung jumlah GR yang > 2 Hari
                        SUM(CASE WHEN LeadTimeMinutes > (60 * 24 * 2) THEN 1 ELSE 0 END) AS CountSLA_Over2Days
                    FROM LeadTime_CTE
                )

                -- SELECT Final
                SELECT 
                ISNULL(ABS(AvgLeadTime), 0) AS AvgLeadTime,

                -- Kalkulasi Persentase SLA <= 2 Hari
                CAST(CASE 
                    WHEN TotalGRBAST > 0 THEN (CountSLA_Under2Days * 100.0) / TotalGRBAST 
                    ELSE 0 
                END AS DECIMAL(18,2)) AS SLA2HKPerc,

                -- Kalkulasi Persentase SLA > 2 Hari
                CAST(CASE 
                    WHEN TotalGRBAST > 0 THEN (CountSLA_Over2Days * 100.0) / TotalGRBAST 
                    ELSE 0 
                END AS DECIMAL(18,2)) AS SLAMoreThan2HKPerc
                FROM Summary_CTE;
                ";

                // start zenitlaena 260307
                var fullParameters = new List<object>(parameters)
                {
                    isPostViewer ? 1 : 0,
                    string.IsNullOrEmpty(emailSession)
                        ? (object)DBNull.Value
                        : emailSession
                };
                // end zenitlaena 260307

                var Data = this.Database.SqlQuery<GRSpeedoReportDTO>(rawSQL, fullParameters.ToArray()).FirstOrDefault();
                return Data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public GeneralContentGR GetDashboardReport(string start_date, string end_date, string emailSession, List<string> email = null, List<string> bsAreas = null, List<string> plantId = null, List<string> vendors = null, List<string> regions = null, bool isAdmin = false,
            bool isPostViewer = false
         )
        {
            try
            {
                //bool IsAdmin = false;
                //string GRAdmins = System.Configuration.ConfigurationManager.AppSettings["SMAdmins"];

                //List<string> AdminList = GRAdmins.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
                //if (AdminList.Count > 0 && email != null)
                //{
                //    IsAdmin = email.Any(e => AdminList.Contains(e, StringComparer.OrdinalIgnoreCase));
                //}

                // Validasi data terlebih dahulu - YAFI
                // Proses variabel untuk mengubah string kosong menjadi null
                bsAreas = bsAreas == null || bsAreas.All(string.IsNullOrWhiteSpace) ? null : bsAreas;
                plantId = plantId == null || plantId.All(string.IsNullOrWhiteSpace) ? null : plantId;
                vendors = vendors == null || vendors.All(string.IsNullOrWhiteSpace) ? null : vendors;
                regions = regions == null || regions.All(string.IsNullOrWhiteSpace) ? null : regions;


                // start zenitlaena 260307
                bool isPrivileged = isAdmin || isPostViewer;

                var emailParam = isPrivileged
                    // Admin/PostViewer: filter by pilihan, kalau tidak pilih semua data
                    ? (email != null && email.Any(e => !string.IsNullOrWhiteSpace(e))
                        ? (object)string.Join(",", email.Where(e => !string.IsNullOrWhiteSpace(e)))
                        : DBNull.Value)
                    // User biasa: pake email sendiri dari paramater
                    : (object)emailSession;

                //parameters.Add(emailParam);

                // Buat parameter list
                var parameters = new List<object>
                {
                    string.IsNullOrWhiteSpace(start_date) ? (object)DBNull.Value : start_date,
                    string.IsNullOrWhiteSpace(end_date) ? (object)DBNull.Value : end_date,
                    bsAreas == null ? (object)DBNull.Value : string.Join(",", bsAreas),
                    plantId == null ? (object)DBNull.Value : string.Join(",", plantId),
                    vendors == null ? (object)DBNull.Value : string.Join(",", vendors),
                    emailParam, // update param zenitlaena 260307
                    regions == null ? (object)DBNull.Value : string.Join(",", regions) // update param zenitlaena 260307
                };
                //if (!IsAdmin && email.Any())
                //{
                //    parameters.Add(string.Join(",", email));
                //}else
                //{
                //    parameters.Add((object)DBNull.Value);
                //}
                //var emailParam = (!IsAdmin && email != null && email.Any(e => !string.IsNullOrWhiteSpace(e)))
                //    ? (object)string.Join(",", email.Where(e => !string.IsNullOrWhiteSpace(e)))
                //    : DBNull.Value;

                //parameters.Add(emailParam);


                //parameters.Add(regions == null
                //    ? (object)DBNull.Value
                //    : string.Join(",", regions));

                // Prepare data 
                List<ReportCardDTO> cardReport = GetReportCardV2(isAdmin, isPostViewer, emailSession, parameters);
                List<ReportCardDTO> cardPerformanceReport = GetCardPerformanceReportV2(isAdmin, isPostViewer, emailSession, parameters);
                List<ReportPieDTO> pieNonSHE = GetPieNonSHEV2(isAdmin, isPostViewer, emailSession, parameters);
                List<ReportPieDTO> pieSHE = GetPieSHEV2(isAdmin, isPostViewer, emailSession, parameters);
                List<ReportPieDTO> pieAllSHE = GetPieAllSHEV2(isAdmin, isPostViewer, emailSession, parameters);
                List<ReportTrendDTO> reportTrend = GetTrendPerformanceV2(isAdmin, isPostViewer, emailSession, parameters);
                List<ReportTrendDTO> leadTime = GetTrendLeadTimeV2(isAdmin, isPostViewer, emailSession, parameters);
                GRSpeedoReportDTO reportSpeedo = GetSpeedoReportV2(isAdmin, isPostViewer, emailSession, parameters);


                var Return = new GeneralContentGR()
                {
                    Error = false,
                    Message = "OK",
                    ListCardReport = cardReport,
                    ListCardPerformanceReport = cardPerformanceReport,
                    ListPieReport = pieNonSHE,
                    ListPieSHEReport = pieSHE,
                    ListPieAllSHEReport = pieAllSHE,
                    ListTrendReport = reportTrend,
                    ListTrendLeadTimeReport = leadTime,
                    GRSpeedoReport = reportSpeedo
                };
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListCardReport = null,
                    ListCardPerformanceReport = null,
                    ListPieReport = null,
                    ListPieSHEReport = null,
                    ListPieAllSHEReport = null,
                    ListTrendReport = null,
                    ListTrendLeadTimeReport = null,
                    GRSpeedoReport = null
                };
                return Return;
            }
        }

        // GetVendorV2 dengan filter bsAreas - Yafi
        public GeneralContentGR GetVendorV2(string start_date, string end_date, string search = null)
        {
            try
            {
                // Parameter search diubah menjadi format LIKE SQL, jika kosong kirim DBNull
                var searchParam = string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : $"%{search}%";

                string sqlQuery = @"
                    SELECT DISTINCT 
                        tvp.VendorId, 
                        tvp.VendorName 
                    FROM Proc_PR_MM_SM.dbo.TempViewPO tvp
                    INNER JOIN Proc_PR_MM_SM.dbo.ViewPOItem vp
                        ON tvp.id = vp.IdPO
                    INNER JOIN Proc_PR_MM_SM.dbo.GRTr tr 
                        ON tr.IdItem = vp.Id
                        AND tr.POItem = vp.POItem
                    -- Filter RequestorSAP berdasarkan email (User_CTE) telah dihapus dari sini
                    WHERE 
                        tvp.VendorId IS NOT NULL
                        AND tr.CreatedAt >= @p1 
                        AND tr.CreatedAt <= DATEADD(day, 1, @p2)
                        AND (
                            -- Filter Search dinamis
                            @p1 IS NULL 
                            OR tvp.VendorName LIKE @p0 
                            OR tvp.VendorId LIKE @p0
                        )
                    ORDER BY 
                        tvp.VendorName ASC;";

                // Eksekusi query dengan 2 parameter: @p0 = email, @p1 = search
                var vendors = this.Database
                    .SqlQuery<GRVendorDTO>(sqlQuery, searchParam, start_date, end_date)
                    .ToList();

                return new GeneralContentGR()
                {
                    Error = false,
                    Message = "Success",
                    ListGRVendor = vendors.Select(p => new GRVendorDTO
                    {
                        VendorId = p.VendorId,
                        VendorName = p.VendorName
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                return new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListGRVendor = null
                };
            }
        }


        // Tambahan Desfara
        public GeneralContentGR GetRegion(string role, string userId, string search = null)
        {
            try
            {
                var searchParam = string.IsNullOrWhiteSpace(search)
                    ? (object)DBNull.Value
                    : $"%{search}%";

                string sqlQuery = @"
                    SELECT DISTINCT vpi.Destination
                    INTO #PlantPO
                    FROM Proc_PR_MM_SM.dbo.ViewPOItem vpi
                    JOIN Proc_PR_MM_SM.dbo.GRTr tr
                        ON tr.IdItem = vpi.Id
                        AND tr.POItem = vpi.POItem;

                    SELECT DISTINCT ma.RegionOrSite
                    FROM POST_APPS_MITRAL.dbo.Mapping_Area ma
                    JOIN #PlantPO p
                        ON p.Destination = ma.PlantId
                    WHERE (@p0 IS NULL OR ma.RegionOrSite LIKE @p0)
                    AND (
                        @p1 <> 'POSTVIEWER'
                        OR ma.PlantId IN (
                            SELECT PlantCode
                            FROM POST_APPS_MITRAL.dbo.UserPlant
                            WHERE UserID = @p2
                            AND IsActive = '1'
                        )
                    )
                    ORDER BY ma.RegionOrSite;";

                var regions = this.Database
                    .SqlQuery<string>(sqlQuery, searchParam, role, userId)
                    .ToList();

                return new GeneralContentGR()
                {
                    Error = false,
                    Message = "Success",
                    ReportFilterRegion = regions.Select(r => new ReportFilterRegionDTO
                    {
                        RegionOrSite = r
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                return new GeneralContentGR()
                {
                    Error = true,
                    Message = ex.Message
                };
            }
        }
        // Tambahan Desfara End
    }
}

