namespace Al_shifa_pharmacy.models;


    public class Batch
    {

        public int Id { get; set; }
    public string Batchnumber { get; set; } = "";
        public int MedicineId { get; set; }
        public int Quantity { get; set; }
        public DateOnly ExpiryDate { get; set; }
        public decimal PurchasedPrice { get; set; }
        public DateOnly RecievedDate { get; set; }
    public medicine? Medicine { get; set; }


}
