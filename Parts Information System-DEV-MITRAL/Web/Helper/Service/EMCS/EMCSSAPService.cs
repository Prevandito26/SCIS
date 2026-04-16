using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using App.Web.EMCSInbound;

namespace App.Web.Helper.Service.EMCS
{
    public class EMCSSAPService
    {
        public static string SendDataToSAP(List<Data.Domain.EMCS.v_EMCSSAPHeader> dataHeader, List<Data.Domain.EMCS.v_EMCSSAPItem> dataItem)
        {
            string message = "";
            try
            {
                TRAKINDO_FIN_110_SI_EMCSInbound_SYNC_RESClient client = new TRAKINDO_FIN_110_SI_EMCSInbound_SYNC_RESClient();
                client.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings["UserIDSAPEMCS"];
                client.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings["PasswordSAPEMCS"];

                TRAKINDO_FIN_110_DT_EMCSInboundHEADER header = new TRAKINDO_FIN_110_DT_EMCSInboundHEADER();
                TRAKINDO_FIN_110_DT_EMCSInboundITEM item = new TRAKINDO_FIN_110_DT_EMCSInboundITEM();

                TRAKINDO_FIN_110_SI_EMCSInbound_SYNC_RESRequest param = new TRAKINDO_FIN_110_SI_EMCSInbound_SYNC_RESRequest();
                TRAKINDO_FIN_110_DT_EMCSInbound data = new TRAKINDO_FIN_110_DT_EMCSInbound();
                TRAKINDO_FIN_110_DT_EMCSInboundHEADER[] listHeader = null;
                List<TRAKINDO_FIN_110_DT_EMCSInboundHEADER> listDataHeader = new List<TRAKINDO_FIN_110_DT_EMCSInboundHEADER>();
                TRAKINDO_FIN_110_DT_EMCSInboundITEM[] listItem = null;
                List<TRAKINDO_FIN_110_DT_EMCSInboundITEM> listDataItem = new List<TRAKINDO_FIN_110_DT_EMCSInboundITEM>();

                foreach(var tmpDataHeader in dataHeader)
                {
                    TRAKINDO_FIN_110_DT_EMCSInboundHEADER tmp = new TRAKINDO_FIN_110_DT_EMCSInboundHEADER();
                    tmp.id = tmpDataHeader.Id.ToString();
                    tmp.idcl = tmpDataHeader.IdCl.ToString();
                    tmp.month = tmpDataHeader.NpeDate.HasValue ? tmpDataHeader.NpeDate.Value.ToString("MM.yyyy") : "";
                    tmp.ajunumber = tmpDataHeader.AjuNumber.ToString();
                    tmp.ajudate = tmpDataHeader.AjuDate.HasValue ? tmpDataHeader.AjuDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";
                    tmp.pebnumber = tmpDataHeader.PebNumber.ToString();
                    tmp.npenumber = tmpDataHeader.NpeNumber.ToString();
                    tmp.nopen = tmpDataHeader.Nopen.ToString();
                    tmp.nopendate = tmpDataHeader.NopenDate.HasValue ? tmpDataHeader.NopenDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";
                    tmp.peb_approver_name = tmpDataHeader.PEBApproverName.ToString();
                    tmp.peb_approval_date = tmpDataHeader.PEBApprovalDate.HasValue ? tmpDataHeader.PEBApprovalDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";
                    tmp.master_bl_awb_no = tmpDataHeader.MasterBlAwbNumber.ToString();
                    tmp.master_bl_awb_date = tmpDataHeader.MasterBlAwbDate.HasValue ? tmpDataHeader.MasterBlAwbDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";
                    tmp.house_bl_awb_no = tmpDataHeader.HouseBlAwbNumber.ToString();
                    tmp.houser_bl_awb_date = tmpDataHeader.HouseBlAwbDate.HasValue ? tmpDataHeader.HouseBlAwbDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";
                    tmp.liner_ocean_name = tmpDataHeader.LinerAirName.ToString();
                    tmp.liner_ocean_vessel = tmpDataHeader.LinerAirName.ToString();
                    tmp.liner_ocean_sailing = tmpDataHeader.LinerAirName.ToString();
                    tmp.liner_air_name = tmpDataHeader.LinerAirName.ToString();
                    tmp.liner_air_flight = tmpDataHeader.LinerAirFlight.ToString();
                    tmp.liner_air_flight_number = tmpDataHeader.LinerAirFlightNumber.ToString();
                    tmp.exchange_rate = tmpDataHeader.ExchangeRate.ToString();
                    tmp.pebfob = tmpDataHeader.PebFob.ToString();
                    tmp.freightpayment = tmpDataHeader.FreightPayment.ToString();
                    tmp.insuranceamount = tmpDataHeader.InsuranceAmount.ToString();
                    tmp.total = tmpDataHeader.Total.ToString();
                    tmp.export_invoice = tmpDataHeader.ExportInvoice.ToString();
                    tmp.export_peb = tmpDataHeader.ExportPeb.ToString();
                    tmp.status = tmpDataHeader.Status.ToString();

                    listDataHeader.Add(tmp);
                }

                foreach(var tmpDataItem in dataItem)
                {
                    TRAKINDO_FIN_110_DT_EMCSInboundITEM tmp = new TRAKINDO_FIN_110_DT_EMCSInboundITEM();
                    tmp.idcl = tmpDataItem.IdCl.ToString();
               
                    tmp.idcipl = tmpDataItem.IdCipl.ToString();

                    tmp.idciplitem = tmpDataItem.IdCiplItem.ToString();

                    tmp.ciplno = tmpDataItem.CiplNo.ToString();

                    tmp.idno = tmpDataItem.IdNo.ToString();

                    tmp.ccr = tmpDataItem.Ccr.ToString();

                    tmp.referenceno = tmpDataItem.ReferenceNo.ToString();

                    tmp.submitdate = tmpDataItem.SubmitDate.HasValue ? tmpDataItem.SubmitDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";

                    tmp.cipl_approve_date = tmpDataItem.CiplApproveDate.HasValue ? tmpDataItem.CiplApproveDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";

                    tmp.description_of_goods = tmpDataItem.DescriptionOfGoods.ToString();

                    tmp.category = tmpDataItem.Category.ToString();

                    tmp.categoryitem = tmpDataItem.CategoryItem.ToString();

                    tmp.exporttype = tmpDataItem.ExportType.ToString();

                    tmp.pe_rr_r_e = tmpDataItem.pe_rr_r_e.ToString();

                    tmp.remarks = tmpDataItem.Remarks.ToString();

                    tmp.picname = tmpDataItem.PICName.ToString();

                    tmp.picapprover = tmpDataItem.PICApprover.ToString();

                    tmp.pic_department = tmpDataItem.PICDepartment.ToString();

                    tmp.pic_branch = tmpDataItem.PICBranch.ToString();

                    tmp.edino = tmpDataItem.EdiNo.ToString();

                    tmp.edi_date = tmpDataItem.EdiDate.HasValue ? tmpDataItem.EdiDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";

                    tmp.rg_no = tmpDataItem.RGNo.ToString();

                    tmp.rg_date = tmpDataItem.RGDate.HasValue ? tmpDataItem.RGDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";

                    tmp.rg_approver_name = tmpDataItem.RGApproverName.ToString();

                    tmp.rg_approver_date = tmpDataItem.RGApproverDate.HasValue ? tmpDataItem.RGApproverDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";

                    tmp.cl_no = tmpDataItem.ClNo.ToString();

                    tmp.cl_date = tmpDataItem.CLDate.HasValue ? tmpDataItem.CLDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";

                    tmp.cl_approver_name = tmpDataItem.CLApproverName.ToString();

                    tmp.cl_approver_date = tmpDataItem.CLApproverDate.HasValue ? tmpDataItem.CLApproverDate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";

                    tmp.ss_no = tmpDataItem.SsNo.ToString();

                    tmp.ss_date = tmpDataItem.SSdate.HasValue ? tmpDataItem.SSdate.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";

                    tmp.si_no = tmpDataItem.SlNo.ToString();

                    tmp.si_date = tmpDataItem.SIDate.ToString("dd.MM.yyyy HH:mm:ss");

                    tmp.other_name = "";

                    tmp.other_number = "";

                    tmp.other_date = "";

                    tmp.estimated_etd = tmpDataItem.EstimatedETD.HasValue ? tmpDataItem.EstimatedETD.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";

                    tmp.estimated_eta = tmpDataItem.EstimatedETA.HasValue ? tmpDataItem.EstimatedETA.Value.ToString("dd.MM.yyyy HH:mm:ss") : "";

                    tmp.consigneename = tmpDataItem.ConsigneeName.ToString();

                    tmp.consignee_address = tmpDataItem.ConsigneeAddress.ToString();

                    tmp.consigneecountry = tmpDataItem.ConsigneeCountry.ToString();

                    tmp.consignee_pic_name = tmpDataItem.ConsigneePic.ToString();

                    tmp.consignee_email = tmpDataItem.ConsigneeEmail.ToString();

                    tmp.consignee_phone = tmpDataItem.ConsigneeTelephone.ToString();

                    tmp.consignee_fax_number = tmpDataItem.ConsigneeFax.ToString();

                    tmp.notify_party_name = tmpDataItem.NotifyName.ToString();

                    tmp.notify_party_address = tmpDataItem.NotifyAddress.ToString();

                    tmp.notify_party_country = tmpDataItem.NotifyCountry.ToString();

                    tmp.notify_party_pic_name = tmpDataItem.NotifyPic.ToString();

                    tmp.notify_party_email = tmpDataItem.NotifyEmail.ToString();

                    tmp.notify_party_phone_number = tmpDataItem.NotifyTelephone.ToString();

                    tmp.notify_party_fax_number = tmpDataItem.NotifyFax.ToString();

                    tmp.shipto_deliveryto_name = tmpDataItem.SoldToName.ToString();

                    tmp.shipto_deliveryto_address = tmpDataItem.SoldToAddress.ToString();

                    tmp.shipto_deliveryto_country = tmpDataItem.SoldToCountry.ToString();

                    tmp.shipto_deliveryto_pic_name = tmpDataItem.SoldToPic.ToString();

                    tmp.shipto_deliveryto_email = tmpDataItem.SoldToEmail.ToString();

                    tmp.shipto_deliveryto_phone_number = tmpDataItem.SoldToTelephone.ToString();

                    tmp.shipto_deliveryto_fax_number = tmpDataItem.SoldToFax.ToString();

                    tmp.port_of_loading = tmpDataItem.PortOfLoading.ToString();

                    tmp.port_of_discharge = tmpDataItem.PortOfDestination.ToString();

                    tmp.shipping_method = tmpDataItem.ShippingMethod.ToString();

                    tmp.shipping_terms = tmpDataItem.ShippingTerms.ToString();

                    tmp.cargo_type = tmpDataItem.CargoType.ToString();

                    tmp.fcl_cntr = tmpDataItem.FCLCNTR.ToString();

                    tmp.fcl_seal = tmpDataItem.FCLSEAL.ToString();

                    tmp.fcl_type = tmpDataItem.FCLType.ToString();

                    tmp.quanity_total = tmpDataItem.Quantity.ToString();

                    tmp.quanity_uom = tmpDataItem.Uom.ToString();

                    tmp.colly = tmpDataItem.Colly.ToString();

                    //tmp.weight_gross = tmpDataItem.GrossWeight.HasValue ? tmpDataItem.GrossWeight.Value.ToString() : "";
                    tmp.weight_gross = tmpDataItem.GrossWeight.ToString();

                    //tmp.weight_nett = tmpDataItem.NetWeight.HasValue ? tmpDataItem.NetWeight.Value.ToString() : "";
                    tmp.weight_nett = tmpDataItem.NetWeight.ToString() ;

                    //tmp.total_volume_in_m3 = tmpDataItem.Volume.HasValue ? tmpDataItem.Volume.Value.ToString() : "";
                    tmp.total_volume_in_m3 = tmpDataItem.Volume.ToString();

                    tmp.currency = tmpDataItem.Currency.ToString();

                    tmp.wo_number = tmpDataItem.WONumber.ToString();

                    tmp.partnumber = tmpDataItem.PartNumber.ToString();

                    tmp.export_sc_invoice_number = tmpDataItem.ExportSCInvoiceNumber;

                    tmp.export_sc_invoice_currency = tmpDataItem.ExportSCInvoiceCurrency;

                    tmp.export_sc_invoice_total_service = tmpDataItem.ExportSCInvoiceTotalService;

                    tmp.consignee_invoice_number = tmpDataItem.ConsigneeInvoiceNumber;

                    tmp.consignee_currency = tmpDataItem.ConsigneeCurrency;

                    tmp.consignee_total_value = tmpDataItem.ConsigneeTotalValue;

                    tmp.consignee_balance = tmpDataItem.ConsigneeBalance;
                    listDataItem.Add(tmp);
                }

                listHeader = listDataHeader.ToArray();
                listItem = listDataItem.ToArray();
                //param.TRAKINDO_FIN_110_MT_EMCSInbound_REQ.HEADER = listHeader;
                //param.TRAKINDO_FIN_110_MT_EMCSInbound_REQ.ITEM = listItem;
                data.HEADER = listHeader;
                data.ITEM = listItem;

                client.Open();
                
            
                var response = client.TRAKINDO_FIN_110_SI_EMCSInbound_SYNC_RES(data);
                if (response[0].message == "Data successfully processed.")
                    message = "SAP Message : " + response[0].message + ", PEB Number : " + response[0].pebnumber;
                else
                {
                    message = "SAP Error : " + response[0].message + ", PEB Number : " + response[0].pebnumber;
                    throw new ArgumentException(message);
                }
                    
            }
            
            catch (ArgumentNullException ANEx)
            {
                message = "SAP Synchronization Error : Failed send data to SAP with message " + ANEx.Message;
                throw new ArgumentException(message);
            }
            catch(ArgumentOutOfRangeException AOREx)
            {
                message = "SAP Synchronization Error : Failed send data to SAP with message " + AOREx.Message;
                throw new ArgumentException(message);
            }
            catch (ArgumentException AE)
            {
                message = "SAP Synchronization Error : Failed send data to SAP with message " + AE.Message;
                throw new ArgumentException(message);
            }
            catch (InvalidOperationException IoEx)
            {
                throw IoEx;
            }
            catch(InvalidCastException ex)
            {
                message = "SAP Synchronization Error : Failed send data to SAP with message " + ex.Message;
                throw new ArgumentException(message);
            }
            catch (Exception ex)
            {
                message = "SAP Synchronization Error : Failed send data to SAP with message " + ex.Message;
                throw new ArgumentException(message);
            }


            return message;
        }
    }
}