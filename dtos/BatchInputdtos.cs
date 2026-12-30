namespace Al_shifa_pharmacy.dtos;
    using System.ComponentModel.DataAnnotations;

    public class BatchInputdtos
    {
    [Required, StringLength(50)]
    public string Batchnumber { get; set; } = "";

    [Range (0,10000)]

    public int Quantity { get; set; }

    public DateOnly ExpiryDate { get; set; }

    [Range (0.01, 1000000)]
    public decimal PurchasedPrice { get; set; }

    }

