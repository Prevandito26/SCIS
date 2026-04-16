using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using App.Domain;
using System.Data.SqlClient;
using App.Data.Domain.EMCS;
using System.Dynamic;
using System.Text.RegularExpressions;

namespace App.Service.EMCS
{
    public class SvcShipmentDhl
    {
        public const string CacheName = "App.EMCS.SvcShipmentDhl";

        public readonly static ICacheManager CacheManager = new MemoryCacheManager();

        public static List<SpShipmentDhlList> ShipmentDhlList(ShipmentDhlListFilter filter)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                //string ConsigneeName = "";
                //if (filter.ConsigneeName != null)
                //{
                //    ConsigneeName = Regex.Replace(filter.ConsigneeName, @"[^0-9a-zA-Z. ]+", "");
                //}
                string AwbNo = "";
                if (filter.AwbNo != null)
                {
                    AwbNo = Regex.Replace(filter.AwbNo, @"[^0-9a-zA-Z. ]+", "");
                }

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();

                //parameterList.Add(new SqlParameter("@ConsigneeName", ConsigneeName ?? ""));
                parameterList.Add(new SqlParameter("@AwbNo", AwbNo ?? ""));
                parameterList.Add(new SqlParameter("@CreateBy", SiteConfiguration.UserName));

                SqlParameter[] parameters = parameterList.ToArray();
                // ReSharper disable once CoVariantArrayConversion
                var data = db.DbContext.Database.SqlQuery<SpShipmentDhlList>(@"[dbo].[SP_ShipmentDhlGetList] @AwbNo, @CreateBy", parameters).ToList();
                return data;
            }
        }

        public static List<Data.Domain.EMCS.MasterAccountDhl> GetListAccountNumber()
        {
            using (var db = new Data.EmcsContext())
            {
                var tb = db.MasterAccountDhl.Where(a => 1 == 1);
                return tb.ToList();
            }
        }

        public static List<Data.Domain.EMCS.MasterCountry> GetListCountry()
        {
            using (var db = new Data.EmcsContext())
            {
                var tb = db.MasterCountry.Where(a => 1 == 1 && a.CreateBy != "XUPJ21TYO");
                return tb.ToList();
            }
        }

        public static List<SpGetShipmentDhlAvailable> GetCiplDhlAvailable(SpGetShipmentDhlAvailable crit)
        {
            using (var db = new Data.EmcsContext())
            {
                var awbId = crit.Id;
                var ciplno = crit.CiplNo ?? "";
                var ciplList = "";
                db.Database.CommandTimeout = 600;

                var sql = @"[dbo].[SP_get_shipment_dhl_available] 
                            @Search='" + ciplno + "'" +
                            ", @CiplList='" + ciplList + "'" +
                            ", @AwbId='" + awbId + "'" +
                            ", @ConsigneePic='" + crit.ConsigneePic + "'" +
                            ", @ConsigneeName='" + crit.ConsigneeName + "'" +
                            ", @ConsigneeTelephone='" + crit.ConsigneeTelephone + "'" +
                            ", @ConsigneeEmail='" + crit.ConsigneeEmail + "'" +
                            ", @ConsigneeAddress='" + crit.ConsigneeAddress + "'" +
                            ", @ConsigneeCountry='" + crit.ConsigneeCountry + "'";

                var data = db.Database.SqlQuery<SpGetShipmentDhlAvailable>(sql).ToList();
                return data;
            }
        }

        public static long DHLShipmentInsertDetail(long DHLShipmentID)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();

                parameterList.Add(new SqlParameter("@DHLShipmentID", DHLShipmentID));
                parameterList.Add(new SqlParameter("@CreateBy", SiteConfiguration.UserName));

                SqlParameter[] parameters = parameterList.ToArray();
                // ReSharper disable once CoVariantArrayConversion
                db.DbContext.Database.ExecuteSqlCommand(@"[dbo].[SP_ShipmentDhlInsertDetail] @DHLShipmentID, @CreateBy", parameters);
                return 1;
            }
        }

        public static long DHLShipmentDelete(long DHLShipmentID)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();

                parameterList.Add(new SqlParameter("@DHLShipmentID", DHLShipmentID));

                SqlParameter[] parameters = parameterList.ToArray();
                // ReSharper disable once CoVariantArrayConversion
                db.DbContext.Database.ExecuteSqlCommand(@"[dbo].[SP_ShipmentDhlDelete] @DHLShipmentID", parameters);
                return 1;
            }
        }

        public static dynamic GetCiplDhlListItem(GridListFilter filter)
        {
            using (var db = new Data.EmcsContext())
            {
                db.Database.CommandTimeout = 600;
                var sql = "EXEC [dbo].[SP_GetDhlShipmentItemList] @AwbId='" + filter.AwbId + "'";
                var data = db.Database.SqlQuery<SpGetDhlShipmentItemList>(sql).ToList();

                dynamic obj = new ExpandoObject();
                obj.rows = data;
                obj.total = data.Count();

                return obj;
            }
        }

        public static dynamic GetCiplDhlTrackingEvent(GridListFilter filter)
        {
            using (var db = new Data.EmcsContext())
            {
                db.Database.CommandTimeout = 600;
                var sql = "EXEC [dbo].[SP_GetDhlShipmentTrackingEvent] @AwbId='" + filter.AwbId + "'";
                var data = db.Database.SqlQuery<SpGetDhlShipmentTrackingEvent>(sql).ToList();

                dynamic obj = new ExpandoObject();
                obj.rows = data;
                obj.total = data.Count();

                return obj;
            }
        }

        public static dynamic GetDhlPackagesItem(long AwbId)
        {
            using (var db = new Data.EmcsContext())
            {
                db.Database.CommandTimeout = 600;
                var sql = "EXEC [dbo].[SP_GetDhlShipmentPackagesList] @AwbId='" + AwbId + "'";
                var data = db.Database.SqlQuery<SpGetDhlShipmentPackagesList>(sql).ToList();
                
                return data;
            }
        }

        public static dynamic GetDhlRateItem(long AwbId)
        {
            using (var db = new Data.EmcsContext())
            {
                db.Database.CommandTimeout = 600;
                var sql = "EXEC [dbo].[SP_GetDhlRateItemList] @AwbId='" + AwbId + "'";
                var data = db.Database.SqlQuery<SpGetDhlRateList>(sql).ToList();

                return data;
            }
        }

        public static bool UpdatePackagesItem(List<PackagesItemInsert> data)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                for (var j = 0; j < data.Count; j++)
                {
                    db.DbContext.Database.CommandTimeout = 600;
                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@Id", data[j].Id));
                    parameterList.Add(new SqlParameter("@PackagesInsured", data[j].PackagesInsured));
                    parameterList.Add(new SqlParameter("@CustReferences", data[j].CustReferences ?? ""));
                    parameterList.Add(new SqlParameter("@UpdateBy", SiteConfiguration.UserName));
                    parameterList.Add(new SqlParameter("@UpdateDate", DateTime.Now));
                    SqlParameter[] parameters = parameterList.ToArray();
                    // ReSharper disable once CoVariantArrayConversion
                    db.DbContext.Database.ExecuteSqlCommand(@" exec [dbo].[SP_PackagesItemUpdate] @Id, @PackagesInsured, @CustReferences, @UpdateBy, @UpdateDate", parameters);
                }
                return true;
            }
        }

        public static List<SPGetDhlTotalHeader> GetTotalHeader(long AwbId)
        {
            using (var db = new Data.EmcsContext())
            {                
                db.Database.CommandTimeout = 600;

                var sql = @"[dbo].[SP_GetTotal_Header] 
                            @AwbId=" + AwbId + "";

                var data = db.Database.SqlQuery<SPGetDhlTotalHeader>(sql).ToList();
                return data;
            }
        }

        public static SPDhlShipmentDetail GetDhlShipmentById(long AwbId)
        {
            using (var db = new Data.EmcsContext())
            {
                db.Database.CommandTimeout = 600;
                var sql = "EXEC [dbo].[sp_get_shipmentdhl_data] @Id = " + AwbId;
                SPDhlShipmentDetail data = db.Database.SqlQuery<SPDhlShipmentDetail>(sql).FirstOrDefault();
                return data;
            }
        }

        public static SPDhlPic GetDhlPic(long AwbId , string PersonType)
        {
            using (var db = new Data.EmcsContext())
            {
                db.Database.CommandTimeout = 600;
                var sql = "EXEC [dbo].[sp_get_picdhl_data] @Id = " + AwbId + " , @PersonType = " + PersonType;
                SPDhlPic data = db.Database.SqlQuery<SPDhlPic>(sql).FirstOrDefault();
                return data;
            }
        }

        public static SpShipmentReceipt GetShipmentReceipt(long Id)
        {
            using (var db = new Data.EmcsContext())
            {
                db.Database.CommandTimeout = 600;
                var sql = "EXEC [dbo].[ShipmentReceiptPdf] @Id = " + Id;
                var data = db.Database.SqlQuery<SpShipmentReceipt>(sql).FirstOrDefault();
                return data;
            }
        }

        public static List<SPReferenceDhl> GetShipmentDhlReferenceById(long AwbId)
        {
            using (var db = new Data.EmcsContext())
            {
                db.Database.CommandTimeout = 600;
                var sql = "EXEC [dbo].[ShipmentDhlReference] @Id = " + AwbId;
                var data = db.Database.SqlQuery<SPReferenceDhl>(sql).ToList();
                return data;
            }
        }

        public static dynamic GetAttachmentDhl(long AwbId)
        {
            using (var db = new Data.EmcsContext())
            {
                db.Database.CommandTimeout = 600;
                var sql = "EXEC [dbo].[ShipmentAttachment] @Id='" + AwbId + "'";
                var data = db.Database.SqlQuery<SpGetDhAttachment>(sql).FirstOrDefault();

                return data;
            }
        }

        public static long DHLSendmailShipmentRequest(long DHLShipmentID)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();

                parameterList.Add(new SqlParameter("@DHLShipmentID", DHLShipmentID));
                parameterList.Add(new SqlParameter("@UserId", SiteConfiguration.UserName));

                SqlParameter[] parameters = parameterList.ToArray();
                db.DbContext.Database.ExecuteSqlCommand(@"[dbo].[SP_sendmail_RequestShipment] @DHLShipmentID, @UserId", parameters);
                return 1;
            }
        }
    }
}
