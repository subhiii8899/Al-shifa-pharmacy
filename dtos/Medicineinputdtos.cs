namespace Al_shifa_pharmacy.dtos;
    using System.ComponentModel.DataAnnotations;


public class Medicineinputdtos
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [Required, StringLength(100)]
    public string Category { get; set; } = "";

    [Required, StringLength(100)]
    public string Manufacturer { get; set; } = "";


    [Range(0.01, 1000000)]
    public decimal Price { get; set; }
}
