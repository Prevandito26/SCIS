public class PRItem
{
    public long Id { get; set; }
    public long PRHeaderId { get; set; }
    public PRHeader PRHeader { get; set; } 
    public string AccountAssignment { get; set; }
    public string ItemCategory { get; set; }
    public string PurchasingGroup { get; set; }
    public string CostCenter { get; set; }
    public string GLAccount { get; set; }
    public string PurchasingOrganization { get; set; }
    public string MaterialNumber { get; set; }
    public string UOM { get; set; }
    public string ShortText { get; set; }
    public string RTN { get; set; }
    public string ActivityUnit { get; set; }
    public string OrderIO { get; set; }
    public string DescriptionItem { get; set; }
    public string WBS { get; set; }
    public string ValuationClass { get; set; }
    public string MaterialGroup { get; set; }
    public string ServiceNumber { get; set; }
    public DateTime DeliveryDate { get; set; }
    public string Currency { get; set; }
    public string UnitPrice { get; set; }
    public string Quantity { get; set; }
    public string TotalPrice { get; set; }
}