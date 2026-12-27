
namespace Al_shifa_pharmacy.models

{
    public class medicine
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Manufacturer { get; set; } = "";
         public decimal Price { get; set; }
        public  int Stock { get; set; }
        public DateOnly ExpiryDate { get; set; }
        public bool Requiresprescription { get; set; } 
    }
}
