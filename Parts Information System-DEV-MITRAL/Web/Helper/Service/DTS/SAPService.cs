using App.Web.DTSToSAP;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace App.Web.Helper.Service.DTS
{
    public class SAPService
    {
        public static string SyncDataDelivery(Data.Domain.DeliveryRequisition dataheader, List<Data.Domain.DeliveryRequisitionUnit> dataunit)
        {
            TRAKINDO_MMM_221_SI_DTSToSAP_SYNC_INPUTClient client = new TRAKINDO_MMM_221_SI_DTSToSAP_SYNC_INPUTClient();
            client.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings["UserIDDTSSAP"];
            client.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings["PasswordDTSSAP"];

            TRAKINDO_MMM_221_DT_DTS_INPUTRECORD data = new TRAKINDO_MMM_221_DT_DTS_INPUTRECORD();

            TRAKINDO_MMM_221_DT_DTS_INPUTRECORD[] listrecord = null;
            List<TRAKINDO_MMM_221_DT_DTS_INPUTRECORD> ListData = new List<TRAKINDO_MMM_221_DT_DTS_INPUTRECORD>();

            foreach (var item in dataunit)
            {
                data.ZVBELN = dataheader.DINo;
                data.ZREQNAME = dataheader.ReqName;
                data.ZREQHP = dataheader.ReqHp;
                data.ZSALESNAME = dataheader.Sales1Name;
                data.ZSALESHP = dataheader.Sales1Hp;
                data.ZPICCUST = dataheader.PicName;
                data.ZPICCUSTHP = dataheader.PicHP;
                data.ZDEST = dataheader.CustAddress;
                data.ZSUBDIST = dataheader.Kecamatan;
                data.ZDIST = dataheader.Kabupaten;
                data.ZPROV = dataheader.Province;
                data.ZDRDATE = dataheader.CreateDate?.ToString("yyyyMMdd");                
                data.ZFORWARDER = "";
                data.ZVESSEL = item.VeselName;               
                data.ZMODTRANS = dataheader.ModaTransport;
                data.ZPICKUP = dataheader.ExpectedTimeLoading?.ToString("yyyyMMdd");
                data.ZETA = item.EstTimeArrival?.ToString("yyyyMMdd");
                data.ZETD = item.EstTimeDeparture?.ToString("yyyyMMdd");
                data.ZCOSTF ="";
                data.ZADDITIONALC = "";
                data.ZCOA = "";
                data.ZDRIVERNAME = item.DriverName;
                data.ZNOPOL = item.VeselNoPolice;
                data.ZDRIVERHP = item.DriverHp;
                data.ZORIGIN = dataheader.Origin;
                data.ZTYPE = dataheader.RefNoType;
                if (dataheader.PenaltyLateness == false)
                {
                    data.ZPENALTY = "No";
                }
                else
                {
                    data.ZPENALTY = "Yes";
                }              
                data.ZSUPPDELIV = dataheader.SupportingOfDelivery;
                data.ZTRANSSA = dataheader.Transportation;

                if (dataheader.IsDemob == false)
                {
                    data.ZMOBDEMOB = "Mob";
                }
                else
                {
                    data.ZMOBDEMOB = "Demob";
                }
             
                ListData.Add(data);
            }
            
            listrecord = ListData.ToArray();

            client.Open();
            //string ApplicationDevelopment = ConfigurationManager.AppSettings["ApplicationDevelopment"];
            string message = "";
            //if (ApplicationDevelopment == "True")
            //{
                try
                {
                    var response = client.TRAKINDO_MMM_221_SI_DTSToSAP_SYNC_INPUT(listrecord);
                    message = response.MESSAGE;
                }
                catch
                {
                    message = "Failed Synchronization";
                }               
               
            //}
            //else
            //{
              
            //}
          
            
            client.Close();

            return message;
        }
       
        public static string GetVendorName(Int64? VendorId)
        {           
            var db = new Data.DTSContext();
            var tb = db.MasterVendors;
            var item = tb.Where(i => i.Id == VendorId).FirstOrDefault();          
            return item.VendorName;
        }
    }
}