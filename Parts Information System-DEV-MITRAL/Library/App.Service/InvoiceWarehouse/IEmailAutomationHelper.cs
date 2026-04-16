using App.Data.DTO.IW;
using System.Collections.Generic;

namespace App.Service.InvoiceWarehouse
{
    public interface IEmailAutomationHelper
    {
        List<EmailAutomationDTO> GetList();
        EmailAutomationDTO GetById(int id);
        bool Update(EmailAutomationDTO param);
    }
}