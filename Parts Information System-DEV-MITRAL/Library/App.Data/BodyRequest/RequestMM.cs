using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;

namespace App.Data.BodyRequest
{

    public class APIRequestMM
    {
        public string MATNR { get; set; }
        public string MTART { get; set; }
        public string  MBRSH { get; set; }
        public string  WERKS { get; set; }
        public string  MAKTX { get; set; }
        public string  MEINS { get; set; }
        public string  MATKL { get; set; }
        public string  MTPOS_MARA { get; set; }
        public string  BRGEW { get; set; }
        public string  NTGEW { get; set; }
        public string  VOLUM { get; set; }
        public string  GEWEI { get; set; }
        public string  VOLEH { get; set; }
        public string STAWN { get; set; }
        public string SPART { get; set; }
        public string PRDHA { get; set; }
        public string EMNFR { get; set; }
        public string MFRPN { get; set; }
        public string MTVFP { get; set; }
        public string TRAGR { get; set; }
        public string LADGR { get; set; }
        public string PRCTR { get; set; }
        public string DISMM { get; set; }
        public string EKGRP { get; set; }
        public string BKLAS { get; set; }
        public string LVORM { get; set; }

    }

    public class RequestMMTrading
    {
        public string Tax { get; set; }
        public string SerialNumber { get; set; }
        public string WorkflowRole { get; set; }
        public string RequestNumber { get; set; }
        public string RequestorName { get; set; }
        public string AdditionalMatDesc { get; set; }
        public string RequestorEmail { get; set; }
        public string Approver { get; set; }

        public string ItemCategoryGroup { get; set; }
        public string PlantCode { get; set; }
        public string Purchasing { get; set; }
        public string MMType { get; set; }
        public string DistrChanel { get; set; }
        public string UOM { get; set; }
        public string MaterialCategory { get; set; }
        public string ManufacturerPartNumber { get; set; }
        public string LoadingGrp { get; set; }
        public string TransGrp { get; set; }
        public string Availability { get; set; }
        public string ValuationClass { get; set; }
        public string MaterialGroups { get; set; }
        public string MRPType { get; set; }
      

        public string SalesOrg { get; set; }
        public string ProfitCentre { get; set; }
        public string WarehouseNumber { get; set; }
        public string Purpose { get; set; }
        public string ExternalManufacturer { get; set; }
        public string MaterialDescription { get; set; }
        public string AccAssmtGrpMat { get; set; }
        public string ProdHierarchy { get; set; }
        public string IndustrySector { get; set; }

        public HttpPostedFileBase Files { get; set; }



    }

    public class UploadModel
    {
        public HttpPostedFileBase Files { get; set; }
        public string RequestNumber { get; set; }


    }
    public class RequestMMNonTrading
    {

        public string PICApprover { get; set; }
        public string Tax { get; set; }
        public string SerialNumber { get; set; }

        public string ItemCategoryGroup { get; set; }
        public string DistrChanel { get; set; }
        public string ManufacturerPartNumber { get; set; }
        public string LoadingGrp { get; set; }
        public string TransGrp { get; set; }
        public string Availability { get; set; }
        public string MRPType { get; set; }


        public string SalesOrg { get; set; }
        public string ProfitCentre { get; set; }
        public string WarehouseNumber { get; set; }
        public string ExternalManufacturer { get; set; }
        public string AccAssmtGrpMat { get; set; }
        public string ProdHierarchy { get; set; }
        public HttpPostedFileBase Files { get; set; }
//public string FileName { get; set; }
        //public string Urls { get; set; }
            public string EmailSourcing { get; set; }
        public string RequestNumber { get; set; }
        public string RequestorName { get; set; }
        public string RequestorEmail { get; set; }
        public string AdditionalMMDesc { get; set; }
        public string PlantCode { get; set; }
        public string PurchasingGroup{ get; set; }
        public string MMType { get; set; }
        public string UOM { get; set; }
        public string MaterialCategory { get; set; }
        public string MaterialGroups { get; set; }
        public string GL { get; set; }
        public string GLDesc { get; set; }

        public string Purpose { get; set; }
        public string MaterialDescription { get; set; }
        public string ValuationClass { get; set; }
        public string MaterialType { get; set; }
        public string IndustrySector { get; set; }
        public string WorkflowRole { get; set; }
        public string Reason { get; set; }
        public bool IsRequestor { get; set; }

    }


}
