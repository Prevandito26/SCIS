using App.Data.DTO.IW;
using System.Collections.Generic;

namespace App.Web.Models.InvoiceWarehouse
{
    public class InvoiceRequestViewModel
    {
        public List<IWUserAccessDto> UsersYardLeader { get; set; }
        public List<DisplayValueDto> IONumbers { get; set; }
        public List<DisplayValueDto> GlAccounts { get; set; }
        public List<DisplayValueDto> CostCenters { get; set; }
        public List<AuthLimitDTO> AuthLimits { get; set; }
        public CurrencyDTO CurrencyRate { get; set; }
    }
}