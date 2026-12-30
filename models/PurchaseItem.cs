namespace Al_shifa_pharmacy.models;

public class PurchaseItem
{
    public int Id { get; set; }
    public int PurchaseId { get; set; }
    public Purchase? Purchase { get; set; }
    public int MedicineId { get; set; }
    public medicine? Medicine { get; set; }
    public string BatchNumber { get; set; } = "";
    public int Quantity { get; set; }
    public DateOnly ExpiryDate { get; set; }
    public decimal UnitCost { get; set; }
}