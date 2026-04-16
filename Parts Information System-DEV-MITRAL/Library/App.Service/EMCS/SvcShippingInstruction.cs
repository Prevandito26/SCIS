using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using App.Domain;
using System.Data.SqlClient;
using App.Data.Domain.EMCS;
using System.Text.RegularExpressions;
using System.Dynamic;

namespace App.Service.EMCS
{

    /// <summary>
    /// Services Proses Shipment inbound.</summary>                
    public class SvcShippingInstruction
    {
        public const string CacheName = "App.EMCS.SvcShippingInstruction";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();

        public static dynamic SIList(GridListFilter crit)
        {
            try
            {
                using (var db = new Data.EmcsContext())
                {
                    string Term = "";
                    string Order = "";
                    crit.Sort = crit.Sort ?? "Id";
                    db.Database.CommandTimeout = 600;

                    if (crit.Term != null)
                    {
                        Term = Regex.Replace(crit.Term, @"[^0-9a-zA-Z]+", "");
                    }

                    if (crit.Order != null)
                    {
                        Order = Regex.Replace(crit.Order, @"[^0-9a-zA-Z]+", "");
                    }

                    var SlNo = (crit._SiNo != null) ? crit._SiNo : "";
                    var ClNo = (crit._ClNo != null) ? crit._ClNo : "";
                    var CreateDate = (crit._CreateDate != null) ? crit._CreateDate : "";
                    var CreateBy = (crit._CreateBy != null) ? crit._CreateBy : "";
                    var Referrence = (crit._Referrence != null) ? crit._Referrence : "";
                    var BookingNumber = (crit._BookingNumber != null) ? crit._BookingNumber : "";
                    var BookingDate = (crit._BookingDate != null) ? crit._BookingDate : "";
                    var SailingSchedule = (crit._SailingSchedule != null) ? crit._SailingSchedule : "";
                    var ArrivalDestination = (crit._ArrivalDestination != null) ? crit._ArrivalDestination : "";
                    var StatusViewByUser = (crit._StatusViewByUser != null) ? crit._StatusViewByUser : "";


                    var sql = @"[dbo].[sp_get_shippinginstruction_list] @Username='" + SiteConfiguration.UserName + "', " +
                        "@Search = '" + crit.Term + "', "+
                        "@SlNo = '" + SlNo + "', "+
                        "@ClNo = '" + ClNo + "', "+
                        "@CreateDate = '" + CreateDate + "', "+
                        "@CreateBy = '" + CreateBy + "', "+
                        "@Referrence = '" + Referrence + "', "+
                        "@BookingNumber = '" + BookingNumber + "', "+
                        "@BookingDate = '" + BookingDate + "', "+
                        "@SailingSchedule = '" + SailingSchedule + "', "+
                        "@ArrivalDestination = '" + ArrivalDestination + "', "+
                        "@StatusViewByUser = '" + StatusViewByUser + "' ";
                    var count = db.Database.SqlQuery<CountData>(sql + ", @isTotal=1").FirstOrDefault();
                    var data = db.Database.SqlQuery<SPShippingInstruction>(sql + ", @isTotal=0, @sort='" + crit.Sort + "', @order='" + Order + "', @offset='" + crit.Offset + "', @limit='" + crit.Limit + "'").ToList();

                    
                    dynamic result = new ExpandoObject();
                    if (count != null) result.total = count.Total;
                    result.rows = data;
                    return result;
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public static Data.Domain.EMCS.ShippingInstructions GetIdSi(long id)
        {
            
            using (var db = new Data.EmcsContext())

            { 
                var data = db.ShippingInstruction.Where(a => a.Id == id && a.IsDelete == false).FirstOrDefault();
                return data;
            }
        }

        public static Data.Domain.EMCS.ShippingInstructions GetById(string id)
        {
            using (var db = new Data.EmcsContext())
            {
                var data = db.ShippingInstruction.Where(a => a.IdCl == id && a.IsDelete == false).FirstOrDefault();
                return data;
            }
        }

        public static List<Data.Domain.EMCS.Documents> GetDocumentsSi(long idRequest)
        {
            using (var db = new Data.EmcsContext())
            {
                var data = db.Documents.Where(a => a.IdRequest == idRequest && a.Category == "SI" && a.IsDelete == false);
                return data.ToList();
            }
        }

        public static long InsertDocumentSi(Data.Domain.EMCS.RequestCl step, string filename, string typeDoc)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@IdRequest", long.Parse(step.IdCl)));
                parameterList.Add(new SqlParameter("@Category", "SI"));
                parameterList.Add(new SqlParameter("@Status", step.Status));
                parameterList.Add(new SqlParameter("@Step", step.IdStep));
                parameterList.Add(new SqlParameter("@Name", filename));
                parameterList.Add(new SqlParameter("@Tag", typeDoc));
                parameterList.Add(new SqlParameter("@FileName", filename));
                parameterList.Add(new SqlParameter("@Date", DateTime.Now));
                parameterList.Add(new SqlParameter("@CreateBy", SiteConfiguration.UserName));
                parameterList.Add(new SqlParameter("@CreateDate", DateTime.Now));
                parameterList.Add(new SqlParameter("@UpdateBy", DBNull.Value));
                parameterList.Add(new SqlParameter("@UpdateDate", DateTime.Now));
                parameterList.Add(new SqlParameter("@IsDelete", false));

                SqlParameter[] parameters = parameterList.ToArray();
                // ReSharper disable once CoVariantArrayConversion
                db.DbContext.Database.ExecuteSqlCommand(@"[dbo].[sp_insert_document] @IdRequest, @Category, @Status, @Step, @Name, @Tag, @FileName, @Date, @CreateBy, @CreateDate, @UpdateBy, @UpdateDate, @IsDelete", parameters);
                return 1;
            }
        }

    }
}
