using System.ComponentModel.DataAnnotations;

namespace Al_shifa_pharmacy.dtos;

public class PurchaseInputDto
{
    public int SupplierId { get; set; }

    [Required, MinLength(1)]
    public List<PurchaseItemInputDto> Items { get; set; } = new List<PurchaseItemInputDto>();
}

public class PurchaseItemInputDto
{
    public int MedicineId { get; set; }

    [Required, StringLength(50)]
    public string BatchNumber { get; set; } = "";

    [Range(1, 100000)]
    public int Quantity { get; set; }

    public DateOnly ExpiryDate { get; set; }

    [Range(0.01, 1000000)]
    public decimal UnitCost { get; set; }
}