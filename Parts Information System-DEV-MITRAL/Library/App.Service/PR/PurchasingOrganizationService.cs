using App.Data;
using App.Data.Domain;
using App.Data.Domain.PR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.DTO;
using App.Data.DTO.PR;

namespace App.Service.PR
{
    public class PurchasingOrganizationService :PRContext
    {
        public GeneralContentPR GetPurchasingOrganization()
        {
            try
            {
                var Data = PRPurchasingOrganization.Select(es => new PurchasingOrganizationDTO
                {
                    EKORG=es.EKORG,
                    EKOTX=es.EKOTX
                }).ToList();
                var Return = new GeneralContentPR()
                {
                    Error=false,
                    Message="OK",
                    ListPurchasingOrganization = Data
                };
                return Return;
            }
            catch(Exception ex)
            {
                var Return = new GeneralContentPR()
                {
                    Error = true,
                    Message = ex.Message,
                    ListPurchasingOrganization = null
                };
                return Return;
            }
        }
    }
}
