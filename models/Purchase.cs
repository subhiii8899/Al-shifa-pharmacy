namespace Al_shifa_pharmacy.models;

public class Purchase
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalAmount { get; set; }
    public List<PurchaseItem> Items { get; set; } = new List<PurchaseItem>();
}