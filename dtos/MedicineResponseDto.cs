namespace Al_shifa_pharmacy.dtos;

public class MedicineResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public decimal Price { get; set; }
    public bool RequiresPrescription { get; set; }
    public int TotalStock { get; set; }
    public DateOnly? NearestExpiry { get; set; }
}