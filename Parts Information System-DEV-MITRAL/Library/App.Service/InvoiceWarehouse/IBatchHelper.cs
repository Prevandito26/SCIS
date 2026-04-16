using App.Data.Domain.IW.Request;
using App.Data.DTO.IW;
using NPOI.SS.UserModel;
using System.Collections.Generic;

namespace App.Service.InvoiceWarehouse
{
    public interface IBatchHelper
    {
        List<BatchesDTO> GetBatches(InvoiceWarehouseFilterRequest param);
        List<DetailInvoiceListDTO> GetDetailInvoiceList(InvoiceWarehouseFilterRequest param);
        IWorkbook GenerateSummaryGlAccount(GetInvoiceFinanceRequest param);
        string GetTitleById(GetInvoiceFinanceRequest param);
        List<DetailInvoiceListDTO> GetAllInvoices();
    }
}
