namespace Al_shifa_pharmacy.models;

public class SaleItem
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public Sale? Sale { get; set; }
    public int MedicineId { get; set; }
    public medicine? Medicine { get; set; }
    public int BatchId { get; set; }
    public Batch? Batch { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}