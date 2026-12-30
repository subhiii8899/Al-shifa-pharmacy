namespace Al_shifa_pharmacy.dtos;

public class BatchAlertDto
{
    public string MedicineName { get; set; } = "";
    public string BatchNumber { get; set; } = "";
    public int Quantity { get; set; }
    public DateOnly ExpiryDate { get; set; }
}