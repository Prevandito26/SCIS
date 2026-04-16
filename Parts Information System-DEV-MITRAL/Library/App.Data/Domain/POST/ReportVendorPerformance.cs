using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.Domain.POST
{
    public class ParamSearchVendorPerformance
    {
        public string isHaveParam { get; set; }
        public bool isExport { get; set; }
        public bool isTotal { get; set; }
        public string startPODate { get; set; }
        public string endPODate { get; set; }
        public string startDeliveryDate { get; set; }
        public string endDeliveryDate { get; set; }
        public string area { get; set; }
        public string bussinessArea { get; set; }
        public string branch { get; set; }
        public string vendorId { get; set; }
        public string performanceVendor { get; set; }
        public string orderingPerformanceBy  { get; set; }
        public string order  { get; set; }
        public string sort  { get; set; }
        public string poDocType { get; set; }
        public string poDocTypeCategory { get; set; }
        public int limit  { get; set; }
        public int offset { get; set; }
    }

    public class ParamSearchFeedbackPerformance 
    {
        public string periodYear { get; set; }
        public string periodMonth { get; set; }
        public string vendorId { get; set; }
        public string poDocType { get; set; }
        public string letterType { get; set; }
        public string order { get; set; }
        public int limit { get; set; }
        public int offset { get; set; }
    }

    public class ReportVendorPerformanceModel
    {
        public string VendorName { get; set; }
        public string VendorId { get; set; }
        public int TotalOrder { get; set; }
        public int TotalPoor { get; set; }
        public int TotalMeet { get; set; }
        public int TotalGood { get; set; }
        public string Poor { get; set; }
        public string Good { get; set; }
        public string Amount { get; set; }
        public int TotalDelay { get; set; }
        public int TotalAccelerate { get; set; }
        public int TotalPerformance { get; set; }
    }


    public class FeedbackFromVendorModel
    {
        public int Id { get; set; }
        public string VendorName { get; set; }
        public string VendorId { get; set;}
        public string LetterNumber { get; set; }
        public string LetterType { get; set; }
        public string Pic { get; set; }
        public string PicId { get; set; }
        public int TotalItemPo { get; set; }
        public int TotalGood { get; set; }
        public int TotalMeet { get; set; }
        public int TotalPoor { get; set; }
        public string PercentageGood { get; set; }
        public string PercentagePoor { get; set; }
        public string PeriodFrom { get; set; }
        public string PeriodTo { get; set; }
        public string ProblemRootCaused { get; set; }
        public string CorrectingAction { get; set; }
        public string ImprovementActionPlan { get; set; }
        public string FeedbackByName { get; set; }
        public string FeedbackDate { get; set; }
        public string ImprovementTimeplan { get; set;}
        public string Position { get; set; }
        public string SubmitDate { get; set; }
        public string FileName { get; set; }
        public string Category { get; set; }
    }

    public class ParamSentPerformanceModel
    {
        public string VendorName { get; set; }
        public string VendorId { get; set; }
        public int TotalOrder { get; set; }
        public int TotalPoor { get; set; }
        public int TotalMeet { get; set; }
        public int TotalGood { get; set; }
        public string Poor { get; set; }
        public string Good { get; set; }
        public string Amount { get; set; }
        public int TotalDelay { get; set; }
        public int TotalAccelerate { get; set; }
        public int TotalPerformance { get; set; }
        public string PeriodFrom { get; set; }
        public string PeriodTo { get; set; }
    }

    public class CountingSummaryFeedback
    {
        public int LetterGood { get; set; }
        public int LetterPoor { get; set; }
        public int OutstandingFeedback { get; set; }
        public int LetterDelivered { get; set; }
        public int Feedback { get; set; }
    }

}
