using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data.BodyRequest
{
    public class CompleteRequestGR
    {
        public RequestGR ObjectData { get; set; }
        public string FormData { get; set; }
    }

    public class RequestGR
    {
        public string DeliveryNote { get; set; }
        public string DocDate { get; set; }
        public List<ItemGR> Items { get; set; }
    }

    public class ItemGR
    {
        public long IdItem { get; set; }
        public long IdRequest { get; set; }
        public long IdPO { get; set; }
        public long IdPR { get; set; }
        public string poNumber { get; set; }
        public string PO_Item { get; set; }
        public string POType { get; set; }
        public string MaterialNumber { get; set; }
        public string ServiceNumber { get; set; }
        public double Qty { get; set; }
        public string Uom { get; set; }
        public string SerialNumber { get; set; }
        public string InboundNumber { get; set; }
        public string InboundItem { get; set; }
        public int SHE { get; set; }
        public int Quality { get; set; }
        public int Delivery { get; set; }
        public int PriceCompetitiveness { get; set; }
        public int VendorResponseTime { get; set; }
        public int SafetyCompliance { get; set; }
        public List<ItemService> Item { get; set; }
    }

    public class ItemService
    {
        public string LineItem { get; set; }
        public string ServiceNumber { get; set; }
        public double Qty { get; set; }
        public string Uom { get; set; }
        public string SerialNumber { get; set; }
        public string InboundNumber { get; set; }
        public string InboundItem { get; set; }
        public int SHE { get; set; }
        public int Quality { get; set; }
        public int Delivery { get; set; }
        public int PriceCompetitiveness { get; set; }
        public int VendorResponseTime { get; set; }
        public int SafetyCompliance { get; set; }
    }

    public class PayloadGR
    {
        public string HEADER_NOTE { get; set; }
        public string MATERIAL_DOC { get; set; }
        public string ENTRYSHEET_NUMB { get; set; }
        public List<DataPO> DATA_PO { get; set; }
        public List<DataEntrysheet> DATA_ENTRYSHEET { get; set; }
    }

    public class DataPO
    {
        public string PO_NUMBER { get; set; }
        public string PO_ITEM { get; set; }
        public string INBOUND_NUMBER { get; set; }
        public string INBOUND_ITEM { get; set; }
        public string MATERIAL { get; set; }
        public string QTY { get; set; }
        public string UOM { get; set; }
        public string SERIAL_NUMBER { get; set; }
    }

    public class DataEntrysheet
    {
        public string PO_ITEM { get; set; }
        public string SERVICE_NUMBER { get; set; }
        public string QTY { get; set; }
    }
}
