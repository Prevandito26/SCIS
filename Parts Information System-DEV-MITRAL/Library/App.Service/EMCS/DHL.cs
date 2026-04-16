using App.Data.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using App.Data.Domain.EMCS;
using System.Data.SqlClient;
using System.Data;

namespace App.Service.EMCS
{
    public class DHL
    {
        public const string CacheName = "App.EMCS.DHL";
        public readonly static ICacheManager CacheManager = new MemoryCacheManager();

        public static App.Data.Domain.EMCS.DHL DHLShipmentInsert(App.Data.Domain.EMCS.DHL DHLData, string IdentityNumber, string ConfirmNumber, string strUserId)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@DropOffType", DHLData.DropOffType ?? ""));
                parameterList.Add(new SqlParameter("@ServiceType", DHLData.ServiceType ?? ""));
                parameterList.Add(new SqlParameter("@PaymentInfo", DHLData.PaymentInfo ?? ""));
                parameterList.Add(new SqlParameter("@Account", DHLData.Account ?? ""));
                parameterList.Add(new SqlParameter("@Currency", DHLData.Currency ?? ""));
                parameterList.Add(new SqlParameter("@TotalNet", DHLData.TotalNet));
                parameterList.Add(new SqlParameter("@UnitOfMeasurement", DHLData.UnitOfMeasurement ?? ""));
                parameterList.Add(new SqlParameter("@PackagesCount", DHLData.PackagesCount));
                parameterList.Add(new SqlParameter("@LabelType", DHLData.LabelType ?? ""));
                parameterList.Add(new SqlParameter("@LabelTemplate", DHLData.LabelTemplate ?? ""));
                parameterList.Add(new SqlParameter("@ShipTimestamp", DHLData.ShipTimestamp ?? ""));
                parameterList.Add(new SqlParameter("@PickupLocation", DHLData.PickupLocation ?? ""));
                parameterList.Add(new SqlParameter("@PickupLocationCloseTime", DHLData.PickupLocationCloseTime ?? ""));
                parameterList.Add(new SqlParameter("@SpecialPickupInstruction", DHLData.SpecialPickupInstruction ?? ""));
                parameterList.Add(new SqlParameter("@CommoditiesDescription", DHLData.CommoditiesDescription ?? ""));
                parameterList.Add(new SqlParameter("@CommoditiesContent", DHLData.CommoditiesContent ?? ""));

                parameterList.Add(new SqlParameter("@ShipperPersonName", DHLData.ShipperPersonName ?? ""));
                parameterList.Add(new SqlParameter("@ShipperCompanyName", DHLData.ShipperCompanyName ?? ""));
                parameterList.Add(new SqlParameter("@ShipperPhoneNumber", DHLData.ShipperPhoneNumber ?? ""));
                parameterList.Add(new SqlParameter("@ShipperEmailAddress", DHLData.ShipperEmailAddress ?? ""));
                parameterList.Add(new SqlParameter("@ShipperStreetLines", DHLData.ShipperStreetLines ?? ""));
                parameterList.Add(new SqlParameter("@ShipperCity", DHLData.ShipperCity ?? ""));
                parameterList.Add(new SqlParameter("@ShipperPostalCode", DHLData.ShipperPostalCode ?? ""));
                parameterList.Add(new SqlParameter("@ShipperCountryCode", DHLData.ShipperCountryCode ?? ""));
                parameterList.Add(new SqlParameter("@RecipientPersonName", DHLData.RecipientPersonName ?? ""));
                parameterList.Add(new SqlParameter("@RecipientCompanyName", DHLData.RecipientCompanyName ?? ""));
                parameterList.Add(new SqlParameter("@RecipientPhoneNumber", DHLData.RecipientPhoneNumber ?? ""));
                parameterList.Add(new SqlParameter("@RecipientEmailAddress", DHLData.RecipientEmailAddress ?? ""));
                parameterList.Add(new SqlParameter("@RecipientStreetLines", DHLData.RecipientStreetLines ?? ""));
                parameterList.Add(new SqlParameter("@RecipientCity", DHLData.RecipientCity ?? ""));
                parameterList.Add(new SqlParameter("@RecipientPostalCode", DHLData.RecipientPostalCode ?? ""));
                parameterList.Add(new SqlParameter("@RecipientCountryCode", DHLData.RecipientCountryCode ?? ""));
                parameterList.Add(new SqlParameter("@PICPersonName", DHLData.PICPersonName ?? ""));
                parameterList.Add(new SqlParameter("@PICPhoneNumber", DHLData.PICPhoneNumber ?? ""));
                parameterList.Add(new SqlParameter("@PICEmailAddress", DHLData.PICEmailAddress ?? ""));
                parameterList.Add(new SqlParameter("@PICStreetLines", DHLData.PICStreetLines ?? ""));
                parameterList.Add(new SqlParameter("@PackagesQty", DHLData.PackagesQty));
                parameterList.Add(new SqlParameter("@PackagesPrice", DHLData.PackagesPrice));

                if (DHLData.Referrence != null)
                    parameterList.Add(new SqlParameter("@Referrence", string.Join(",", DHLData.Referrence.ToArray())));
                else
                    parameterList.Add(new SqlParameter("@Referrence", ""));

                parameterList.Add(new SqlParameter("@ShipmentIdentificationNumber", IdentityNumber ?? ""));
                parameterList.Add(new SqlParameter("@DispatchConfirmationNumber", ConfirmNumber ?? ""));
                parameterList.Add(new SqlParameter("@UserId", strUserId ?? ""));
                parameterList.Add(new SqlParameter("@DHLShipmentID", DHLData.DHLShipmentID));

                SqlParameter[] parameters = parameterList.ToArray();

                //var strQuery = " exec [dbo].[SP_DHLShipmentInsert] @DropOffType, @ServiceType, @PaymentInfo, @Account, @Currency, @UnitOfMeasurement, @PackagesCount" +
                //        ",@LabelType, @LabelTemplate, @ShipTimestamp, @PickupLocation, @PickupLocationCloseTime, @SpecialPickupInstruction, @CommoditiesDescription, @CommoditiesContent" +
                //        ",@ShipperPersonName, @ShipperCompanyName, @ShipperPhoneNumber, @ShipperEmailAddress, @ShipperStreetLines, @ShipperCity, @ShipperPostalCode, @ShipperCountryCode" +
                //        ",@RecipientPersonName, @RecipientCompanyName, @RecipientPhoneNumber, @RecipientEmailAddress, @RecipientStreetLines, @RecipientCity, @RecipientPostalCode, @RecipientCountryCode" +
                //        ",@PICPersonName, @PICPhoneNumber, @PICEmailAddress, @PICStreetLines, @PackagesQty, @PackagesPrice, @ShipmentIdentificationNumber, @DispatchConfirmationNumber, @UserId";


                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLShipmentInsert] @DropOffType, @ServiceType, @PaymentInfo, @Account, @Currency, @TotalNet, @UnitOfMeasurement, @PackagesCount" +
                        ",@LabelType, @LabelTemplate, @ShipTimestamp, @PickupLocation, @PickupLocationCloseTime, @SpecialPickupInstruction, @CommoditiesDescription, @CommoditiesContent" +
                        ",@ShipperPersonName, @ShipperCompanyName, @ShipperPhoneNumber, @ShipperEmailAddress, @ShipperStreetLines, @ShipperCity, @ShipperPostalCode, @ShipperCountryCode" +
                        ",@RecipientPersonName, @RecipientCompanyName, @RecipientPhoneNumber, @RecipientEmailAddress, @RecipientStreetLines, @RecipientCity, @RecipientPostalCode, @RecipientCountryCode" +
                        ",@PICPersonName, @PICPhoneNumber, @PICEmailAddress, @PICStreetLines, @PackagesQty, @PackagesPrice, @Referrence, @ShipmentIdentificationNumber, @DispatchConfirmationNumber" +
                        ",@UserId, @DHLShipmentID", parameters).FirstOrDefault();

                return data;
            }
        }

        public static App.Data.Domain.EMCS.DHL DHLPackageInsert(App.Data.Domain.EMCS.DHL DHLData, Int64 DHLShipmentID, string strUserId)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("ID", typeof(Int64)));
            dt.Columns.Add(new DataColumn("ItemCode", typeof(string)));
            dt.Columns.Add(new DataColumn("ItemValue", typeof(string)));
            dt.Columns.Add(new DataColumn("ItemDesc", typeof(string)));
            dt.Columns.Add(new DataColumn("UserId", typeof(string)));

            foreach (var item in DHLData.RequestedPackages)
            {
                string DataValue = item.InsuredValue + "|" + item.Weight + "|" + item.Length + "|" + item.Width + "|" + item.Height + "|" + item.CaseNumber + "|" + item.CiplNumber;
                dt.Rows.Add(DHLShipmentID, item.Number, DataValue, item.CustomerReferences, strUserId);
            }

            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                var param = new SqlParameter("@dtDHLDataType", dt) { TypeName = "dbo.DHLDataType", SqlDbType = SqlDbType.Structured };
                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLPackageInsert] @dtDHLDataType", param).FirstOrDefault();

                return data;
            }
        }

        public static App.Data.Domain.EMCS.DHL DHLTrackingNumberInsert(App.Data.Domain.EMCS.DHLForm DHLFormData, Int64 DHLShipmentID, string strUserId)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("ID", typeof(Int64)));
            dt.Columns.Add(new DataColumn("ItemCode", typeof(string)));
            dt.Columns.Add(new DataColumn("ItemValue", typeof(string)));
            dt.Columns.Add(new DataColumn("ItemDesc", typeof(string)));
            dt.Columns.Add(new DataColumn("UserId", typeof(string)));

            foreach (var item in DHLFormData.ShipmentResponse.PackagesResult.PackageResult)
            {
                dt.Rows.Add(DHLShipmentID, item.Number, item.TrackingNumber, "", strUserId);
            }

            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                var param = new SqlParameter("@dtDHLDataType", dt) { TypeName = "dbo.DHLDataType", SqlDbType = SqlDbType.Structured };
                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLTrackingNumberInsert] @dtDHLDataType", param).FirstOrDefault();

                return data;
            }
        }

        public static App.Data.Domain.EMCS.DHL DHLRateInsert(App.Data.Domain.EMCS.DHL DHLData, Int64 DHLShipmentID, string strUserId)
        {
            var svcType = DHLData.ServiceType;
            var Currency = DHLData.Currency;
            var DeliveryTime = DHLData.DeliveryTime;
            var CutoffTime = DHLData.CutoffTime;
            var NextBusinessDay = DHLData.NextBusinessDay;

            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("DHLShipmentID", typeof(Int64)));
            dt.Columns.Add(new DataColumn("ServiceType", typeof(string)));
            dt.Columns.Add(new DataColumn("Currency", typeof(string)));
            dt.Columns.Add(new DataColumn("ChargeCode", typeof(string)));
            dt.Columns.Add(new DataColumn("ChargeType", typeof(string)));
            dt.Columns.Add(new DataColumn("ChargeAmount", typeof(string)));
            dt.Columns.Add(new DataColumn("DeliveryTime", typeof(string)));
            dt.Columns.Add(new DataColumn("CutoffTime", typeof(string)));
            dt.Columns.Add(new DataColumn("NextBusinessDay", typeof(string)));
            dt.Columns.Add(new DataColumn("UserId", typeof(string)));

            foreach (var item in DHLData.ServiceCharges)
            {
                dt.Rows.Add(DHLShipmentID, svcType, Currency, item.ChargeCode, item.ChargeType, item.ChargeAmount, DeliveryTime, CutoffTime, NextBusinessDay, strUserId);
            }

            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                var param = new SqlParameter("@dtDHLRateType", dt) { TypeName = "dbo.DHLRateType", SqlDbType = SqlDbType.Structured };
                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLRateInsert] @dtDHLRateType", param).FirstOrDefault();

                return data;
            }
        }

        public static App.Data.Domain.EMCS.DHL DHLAttachmentInsert(string strLabelImageFormat, string strGraphicImage, Int64 DHLShipmentID, string strUserId)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@DHLShipmentID", DHLShipmentID));
                parameterList.Add(new SqlParameter("@LabelImageFormat", strLabelImageFormat ?? ""));
                parameterList.Add(new SqlParameter("@GraphicImage", strGraphicImage ?? ""));
                parameterList.Add(new SqlParameter("@UserId", strUserId ?? ""));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLAttachmentInsert] @DHLShipmentID, @LabelImageFormat, @GraphicImage,@UserId", parameters).FirstOrDefault();
                return data;
            }            
        }

        public static App.Data.Domain.EMCS.DHL DHLTrackingShipmentCheckStatus(Int64 DHLShipmentID, string strUserId)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@DHLShipmentID", DHLShipmentID));
                parameterList.Add(new SqlParameter("@UserId", strUserId ?? ""));

                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLTrackingShipmentCheckStatus] @DHLShipmentID, @UserId", parameters).FirstOrDefault();

                return data;
            }
        }

        public static App.Data.Domain.EMCS.DHL DHLUpdateStatusCipl(Int64 DHLShipmentID, string strType, string strUserId)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@DHLShipmentID", DHLShipmentID));
                parameterList.Add(new SqlParameter("@Type", strType ?? ""));
                parameterList.Add(new SqlParameter("@UserId", strUserId ?? ""));

                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLUpdStatusCipl] @DHLShipmentID, @Type, @UserId", parameters).FirstOrDefault();

                return data;
            }
        }

        public static App.Data.Domain.EMCS.DHL DHLTrackingShipmentInsert(App.Data.Domain.EMCS.DHLForm DHLFormData, Int64 DHLShipmentID, string strUserId)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                ServiceHeader2 DHLServiceHeaderData = DHLFormData.trackShipmentRequestResponse.trackingResponse.TrackingResponse2.Response.ServiceHeader2;
                ArrayOfAWBInfoItem DHLResponseData = DHLFormData.trackShipmentRequestResponse.trackingResponse.TrackingResponse2.AWBInfo.ArrayOfAWBInfoItem;
                
                string strReferenceID = "";
                if (DHLResponseData.ShipmentInfo.ShipperReference != null)
                {
                    strReferenceID = DHLResponseData.ShipmentInfo.ShipperReference.ReferenceID;
                }

                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@DHLShipmentID", DHLShipmentID));
                parameterList.Add(new SqlParameter("@AWBNumber", DHLResponseData.AWBNumber));
                parameterList.Add(new SqlParameter("@ServiceAreaCode", DHLResponseData.ShipmentInfo.OriginServiceArea.ServiceAreaCode ?? ""));
                parameterList.Add(new SqlParameter("@ServiceAreaDescription", DHLResponseData.ShipmentInfo.OriginServiceArea.Description ?? ""));
                parameterList.Add(new SqlParameter("@DestinationAreaCode", DHLResponseData.ShipmentInfo.DestinationServiceArea.ServiceAreaCode ?? ""));
                parameterList.Add(new SqlParameter("@DestinationAreaDescription", DHLResponseData.ShipmentInfo.DestinationServiceArea.Description ?? ""));
                parameterList.Add(new SqlParameter("@DestinationAreaFacilityCode", DHLResponseData.ShipmentInfo.DestinationServiceArea.FacilityCode ?? ""));
                parameterList.Add(new SqlParameter("@ShipperName", DHLResponseData.ShipmentInfo.ShipperName ?? ""));
                parameterList.Add(new SqlParameter("@ConsigneeName", DHLResponseData.ShipmentInfo.ConsigneeName ?? ""));
                parameterList.Add(new SqlParameter("@ShipmentDate", DHLResponseData.ShipmentInfo.ShipmentDate));
                parameterList.Add(new SqlParameter("@Pieces", DHLResponseData.ShipmentInfo.Pieces));
                parameterList.Add(new SqlParameter("@Weight", DHLResponseData.ShipmentInfo.Weight));
                parameterList.Add(new SqlParameter("@WeightUnit", DHLResponseData.ShipmentInfo.WeightUnit ?? ""));
                parameterList.Add(new SqlParameter("@ServiceType", DHLResponseData.ShipmentInfo.ServiceType ?? ""));
                parameterList.Add(new SqlParameter("@ShipmentDescription", DHLResponseData.ShipmentInfo.ShipmentDescription ?? ""));
                parameterList.Add(new SqlParameter("@ShipperCity", DHLResponseData.ShipmentInfo.Shipper.City ?? ""));
                parameterList.Add(new SqlParameter("@ShipperSuburb", DHLResponseData.ShipmentInfo.Shipper.Suburb ?? ""));
                parameterList.Add(new SqlParameter("@ShipperPostalCode", DHLResponseData.ShipmentInfo.Shipper.PostalCode ?? ""));
                parameterList.Add(new SqlParameter("@ShipperCountryCode", DHLResponseData.ShipmentInfo.Shipper.CountryCode ?? ""));
                parameterList.Add(new SqlParameter("@ConsigneeCity", DHLResponseData.ShipmentInfo.Consignee.City ?? ""));
                parameterList.Add(new SqlParameter("@ConsigneePostalCode", DHLResponseData.ShipmentInfo.Consignee.PostalCode ?? ""));
                parameterList.Add(new SqlParameter("@ConsigneeCountryCode", DHLResponseData.ShipmentInfo.Consignee.CountryCode ?? ""));
                parameterList.Add(new SqlParameter("@ReferenceID", strReferenceID ?? ""));
                parameterList.Add(new SqlParameter("@ServiceInvocationID", DHLServiceHeaderData.ServiceInvocationID ?? ""));
                parameterList.Add(new SqlParameter("@UserId", strUserId ?? ""));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLTrackingShipmentInsert] @DHLShipmentID, @AWBNumber, @ServiceAreaCode, @ServiceAreaDescription" +
                        ", @DestinationAreaCode, @DestinationAreaDescription, @DestinationAreaFacilityCode, @ShipperName, @ConsigneeName, @ShipmentDate, @Pieces, @Weight, @WeightUnit" +
                        ", @ServiceType, @ShipmentDescription, @ShipperCity, @ShipperSuburb, @ShipperPostalCode, @ShipperCountryCode, @ConsigneeCity, @ConsigneePostalCode, @ConsigneeCountryCode" +
                        ", @ReferenceID, @ServiceInvocationID, @UserId", parameters).FirstOrDefault();

                return data;
            }
        }

        public static App.Data.Domain.EMCS.DHL DHLTrackingShipmentEventInsert(App.Data.Domain.EMCS.DHLForm DHLFormData, Int64 DHLTrackingShipmentID, string strUserId)
        {
            var data = new App.Data.Domain.EMCS.DHL();
            ShipmentInfoTrackResponse DHLResponseInfoData = DHLFormData.trackShipmentRequestResponse.trackingResponse.TrackingResponse2.AWBInfo.ArrayOfAWBInfoItem.ShipmentInfo;
            ShipmentEvent DHLResponseData = DHLFormData.trackShipmentRequestResponse.trackingResponse.TrackingResponse2.AWBInfo.ArrayOfAWBInfoItem.ShipmentInfo.ShipmentEvent;            

            if (DHLResponseInfoData.ShipmentEvent != null)
            {

                DataTable dt = new DataTable();
                dt.Columns.Add(new DataColumn("DHLTrackingShipmentID", typeof(Int64)));
                dt.Columns.Add(new DataColumn("EventType", typeof(string)));
                dt.Columns.Add(new DataColumn("EventDate", typeof(string)));
                dt.Columns.Add(new DataColumn("EventTime", typeof(string)));
                dt.Columns.Add(new DataColumn("EventCode", typeof(string)));
                dt.Columns.Add(new DataColumn("EventDesc", typeof(string)));
                dt.Columns.Add(new DataColumn("SvcAreaCode", typeof(string)));
                dt.Columns.Add(new DataColumn("SvcAreaDesc", typeof(string)));
                dt.Columns.Add(new DataColumn("Signatory", typeof(string)));
                dt.Columns.Add(new DataColumn("ReferenceID", typeof(string)));
                dt.Columns.Add(new DataColumn("LicensePlate", typeof(string)));
                dt.Columns.Add(new DataColumn("UserID", typeof(string)));

                foreach (var item in DHLResponseData.ArrayOfShipmentEventItem)
                {
                    dt.Rows.Add(DHLTrackingShipmentID, "SHIPMENT", item.Date, item.Time, item.ServiceEvent.EventCode, item.ServiceEvent.Description, item.ServiceArea.ServiceAreaCode, item.ServiceArea.Description, item.Signatory, "", "", strUserId);
                }

                using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;
                    var param = new SqlParameter("@dtDHLTrackingEvent", dt) { TypeName = "dbo.DHLTrackingEvent", SqlDbType = SqlDbType.Structured };
                    data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLTrackingShipmentEventInsert] @dtDHLTrackingEvent", param).FirstOrDefault();

                    return data;
                }
            }
            return data;
        }

        public static App.Data.Domain.EMCS.DHL DHLTrackingShipmentPieceEventInsert(App.Data.Domain.EMCS.DHLForm DHLFormData, Int64 DHLTrackingShipmentID, string strUserId)
        {
            PieceInfo DHLResponseData = DHLFormData.trackShipmentRequestResponse.trackingResponse.TrackingResponse2.AWBInfo.ArrayOfAWBInfoItem.Pieces.PieceInfo;

            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("DHLTrackingShipmentID", typeof(Int64)));
            dt.Columns.Add(new DataColumn("EventType", typeof(string)));
            dt.Columns.Add(new DataColumn("EventDate", typeof(string)));
            dt.Columns.Add(new DataColumn("EventTime", typeof(string)));
            dt.Columns.Add(new DataColumn("EventCode", typeof(string)));
            dt.Columns.Add(new DataColumn("EventDesc", typeof(string)));
            dt.Columns.Add(new DataColumn("SvcAreaCode", typeof(string)));
            dt.Columns.Add(new DataColumn("SvcAreaDesc", typeof(string)));
            dt.Columns.Add(new DataColumn("Signatory", typeof(string)));
            dt.Columns.Add(new DataColumn("ReferenceID", typeof(string)));
            dt.Columns.Add(new DataColumn("LicensePlate", typeof(string)));
            dt.Columns.Add(new DataColumn("UserID", typeof(string)));

            foreach (var item in DHLResponseData.ArrayOfPieceInfoItem)
            {
                if (item.PieceEvent != null)
                {
                    foreach (var itemchild in item.PieceEvent.ArrayOfPieceEventItem)
                    {
                        dt.Rows.Add(DHLTrackingShipmentID, "PIECE", itemchild.Date, itemchild.Time, itemchild.ServiceEvent.EventCode, itemchild.ServiceEvent.Description
                        , itemchild.ServiceArea.ServiceAreaCode, itemchild.ServiceArea.Description, itemchild.Signatory, itemchild.ShipperReference.ReferenceID, item.PieceDetails.LicensePlate, strUserId);
                    }
                }
            }

            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                var param = new SqlParameter("@dtDHLTrackingEvent", dt) { TypeName = "dbo.DHLTrackingEvent", SqlDbType = SqlDbType.Structured };
                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLTrackingShipmentEventInsert] @dtDHLTrackingEvent", param).FirstOrDefault();

                return data;
            }
        }

        public static App.Data.Domain.EMCS.DHL DHLTrackingShipmentPieceInsert(App.Data.Domain.EMCS.DHLForm DHLFormData, Int64 DHLTrackingShipmentID, string strUserId)
        {
            PieceInfo DHLResponseData = DHLFormData.trackShipmentRequestResponse.trackingResponse.TrackingResponse2.AWBInfo.ArrayOfAWBInfoItem.Pieces.PieceInfo;

            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("DHLTrackingShipmentID", typeof(Int64)));
            dt.Columns.Add(new DataColumn("AWBNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("LicensePlate", typeof(string)));
            dt.Columns.Add(new DataColumn("PieceNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Depth", typeof(decimal)));
            dt.Columns.Add(new DataColumn("Width", typeof(decimal)));
            dt.Columns.Add(new DataColumn("Height", typeof(decimal)));
            dt.Columns.Add(new DataColumn("Weight", typeof(decimal)));
            dt.Columns.Add(new DataColumn("PackageType", typeof(string)));
            dt.Columns.Add(new DataColumn("DimWeight", typeof(decimal)));
            dt.Columns.Add(new DataColumn("WeightUnit", typeof(string)));
            dt.Columns.Add(new DataColumn("UserID", typeof(string)));

            foreach (var item in DHLResponseData.ArrayOfPieceInfoItem)
            {
                dt.Rows.Add(DHLTrackingShipmentID, item.PieceDetails.AWBNumber, item.PieceDetails.LicensePlate, item.PieceDetails.PieceNumber, item.PieceDetails.Depth, item.PieceDetails.Width
                            , item.PieceDetails.Height, item.PieceDetails.Weight, item.PieceDetails.PackageType, item.PieceDetails.DimWeight, item.PieceDetails.WeightUnit, strUserId);
            }

            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                var param = new SqlParameter("@dtDHLTrackingPiece", dt) { TypeName = "dbo.DHLTrackingPiece", SqlDbType = SqlDbType.Structured };
                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLTrackingShipmentPieceInsert] @dtDHLTrackingPiece", param).FirstOrDefault();

                return data;
            }
        }

        public static App.Data.Domain.EMCS.DHL DHLLogRequestInsert(Int64 DHLShipmentID, Int64 DHLTrackingShipmentID, string strReqType, string strParam, string strUserId)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@ReqType", strReqType));
                parameterList.Add(new SqlParameter("@DHLShipmentID", DHLShipmentID));
                parameterList.Add(new SqlParameter("@DHLTrackingShipmentID", DHLTrackingShipmentID));
                parameterList.Add(new SqlParameter("@Param", strParam));
                parameterList.Add(new SqlParameter("@UserId", strUserId ?? ""));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLLogRequestInsert] @ReqType, @DHLShipmentID, @DHLTrackingShipmentID, @Param, @UserId", parameters).FirstOrDefault();

                return data;
            }
        }

        public static App.Data.Domain.EMCS.DHL DHLLogResponseInsert(Int64 DHLLogRequestID, string strReqStatus, string strResponseCode, string strResponseMsg, string strUserId)
        {
            using (var db = new Data.RepositoryFactory(new Data.EmcsContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@DHLLogRequestID", DHLLogRequestID));
                parameterList.Add(new SqlParameter("@ReqStatus", strReqStatus));
                parameterList.Add(new SqlParameter("@ResponseCode", strResponseCode));
                parameterList.Add(new SqlParameter("@ResponseMsg", strResponseMsg ?? ""));
                parameterList.Add(new SqlParameter("@UserId", strUserId ?? ""));

                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<App.Data.Domain.EMCS.DHL>(" exec [dbo].[SP_DHLLogResponseInsert] @DHLLogRequestID, @ReqStatus, @ResponseCode, @ResponseMsg, @UserId", parameters).FirstOrDefault();

                return data;
            }
        }
    }
}
