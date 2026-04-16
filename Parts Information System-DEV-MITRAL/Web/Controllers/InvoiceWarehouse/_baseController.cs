using App.Service.InvoiceWarehouse;
using System;
using System.Globalization;

namespace App.Web.Controllers.InvoiceWarehouse
{
    public partial class InvoiceWarehouseController : Framework.Mvc.BaseController
    {
        private readonly IBatchHelper _batchHelper;
        private readonly IDocumentHelper _documentHelper;
        private readonly IEmailAutomationHelper _emailAutomationHelper;

        public InvoiceWarehouseController(IDocumentHelper documentHelper,IBatchHelper batchHelper, IEmailAutomationHelper emailAutomationHelper)
        {
            _documentHelper = documentHelper;
            _batchHelper = batchHelper;
            _emailAutomationHelper = emailAutomationHelper;
        }
        public string GetShortenedNumber(decimal? number,bool isIDR = false)
        {
            if (!number.HasValue) return "";
            string shortenedNumber = number.Value.ToString("0.0");

            if (number >= 1000000000)
            {
                shortenedNumber = $"{Math.Round(Convert.ToDouble(number) / 1000000000, 1)} {(isIDR ? "M" : "B")}";
            }
            else if (number >= 1000000)
            {
                shortenedNumber = $"{Math.Round(Convert.ToDouble(number) / 1000000, 1)}{(isIDR ? "JT" : "M")}";
            }
            else if (number >= 1000)
            {
                shortenedNumber = $"{Math.Round(Convert.ToDouble(number) / 1000, 1)}{(isIDR ? "RB" : "K")}";
            }

            return shortenedNumber;
        }

        private DateTime? ParseDate(string dateString)
        {
            DateTime date;
            if (DateTime.TryParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date;
            }
            else
            {
                return null;
            }
        }
    }
}