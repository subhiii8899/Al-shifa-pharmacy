using System.Net.ServerSentEvents;

namespace Al_shifa_pharmacy.models;

public class Sale
{
    public int Id { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal TotalAmount { get; set; }
    public List<SaleItem> Items { get; set; } = new List<SaleItem>();
}