
namespace Al_shifa_pharmacy.models

{
    public class medicine
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Manufacturer { get; set; } = "";
         public decimal Price { get; set; }
      
        public bool RequiresPrescription { get; set; }
        public List<Batch> Batches { get; set; } = new List<Batch>();
    }
}
