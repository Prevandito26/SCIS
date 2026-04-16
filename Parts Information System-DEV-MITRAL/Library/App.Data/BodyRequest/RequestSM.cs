using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace App.Data.BodyRequest
{

    public class APIRequestSM
    {
        public string ACTIVITY_NUMBER { get; set; }
        public string SERVICE_DESCRIPTION { get; set; }
        public string SERVICE_CATEGORY { get; set; }
        public string SERVICE_GROUP { get; set; }
        public string BASE_UOM { get; set; }
        public string VALUATION_CLASS { get; set; }
        public string AUTHORIZATION_GROUP { get; set; }
        public string DIVISION { get; set; }
        public string DELETE { get; set; }
    

    }
    public class RequestSM_
    {
        public string RequestNumber { get; set; }
        public string RequestorName { get; set; }
        public string RequestorEmail { get; set; }
        public string Approver { get; set; }
        public string ServiceCat { get; set; }

        public string ItemCategoryGroup { get; set; }
        public string PlantCode { get; set; }
        public string PurchasingGroup { get; set; }
        public string SMType { get; set; }
        public string AuthorizationGroup { get; set; }
        public string DistrChanel { get; set; }
        public string UOM { get; set; }
        public string TaxData { get; set; }
        public string Extend { get; set; }
        public string SerialNumber { get; set; }
        public string MaterialCategory { get; set; }
        public string Manufacturer { get; set; }
        public string LoadingGrp { get; set; }
        public string TransGrp { get; set; }
        public string Batch { get; set; }
        public string Availability { get; set; }
        public string ServiceGroup { get; set; }
        public string SRPType { get; set; }
        public string GL { get; set; }
        public string GLDesc { get; set; }
        public string ServiceDesc { get; set; }

    }

    public class RequestSM
    {

        public HttpPostedFileBase Files { get; set; }
        //public string FileName { get; set; }
        //public string Urls { get; set; }
        public string EmailSourcing { get; set; }
        public string RequestNumber { get; set; }
        public string RequestorName { get; set; }
        public string RequestorEmail { get; set; }
        public string PlantCode { get; set; }
        public string PurchasingGroup { get; set; }
        public string SMType { get; set; }
        public string UOM { get; set; }
        public string ServiceCategory { get; set; }
        public string ServiceGroups { get; set; }
        public string GL { get; set; }
        public string GLDesc { get; set; }

        public string Purpose { get; set; }
        public string ServiceDescription { get; set; }
        public string ValuationClass { get; set; }
        public string ServiceType { get; set; }
        public string IndustrySector { get; set; }
        public string WorkflowRole { get; set; }
        public string Reason { get; set; }
        public string AdditionalText { get; set; }

    }

    public class RequestSMNonTrading
    {

        public HttpPostedFileBase Files { get; set; }
        //public string FileName { get; set; }
        //public string Urls { get; set; }
        public string EmailSourcing { get; set; }
        public string RequestNumber { get; set; }
        public string RequestorName { get; set; }
        public string RequestorEmail { get; set; }
        public string PlantCode { get; set; }
        public string PurchasingGroup { get; set; }
        public string SMType { get; set; }
        public string UOM { get; set; }
        public string ServiceCategory { get; set; }
        public string ServiceGroups { get; set; }
        public string GL { get; set; }
        public string GLDesc { get; set; }

        public string Purpose { get; set; }
        public string ServiceDescription { get; set; }
        public string ValuationClass { get; set; }
        public string ServiceType { get; set; }
        public string IndustrySector { get; set; }
        public string WorkflowRole { get; set; }
        public string Reason { get; set; }
        public string AdditionalText { get; set; }

    }
}
