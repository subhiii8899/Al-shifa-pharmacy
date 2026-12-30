using System.ComponentModel.DataAnnotations;

namespace Al_shifa_pharmacy.dtos;

public class SupplierInputDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [StringLength(20)]
    public string Phone { get; set; } = "";

    [StringLength(200)]
    public string Address { get; set; } = "";
}
