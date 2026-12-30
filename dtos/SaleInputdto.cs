using System.ComponentModel.DataAnnotations;

namespace Al_shifa_pharmacy.dtos;

public class SaleInputDto
{
    public bool PrescriptionVerified { get; set; }

    [Required, MinLength(1)]
    public List<SaleItemInputDto> Items { get; set; } = new List<SaleItemInputDto>();
}

public class SaleItemInputDto
{
    public int MedicineId { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; }
}