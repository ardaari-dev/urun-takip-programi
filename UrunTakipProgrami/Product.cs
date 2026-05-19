namespace UrunTakipProgrami
{
    public class Product
    {
        public string ProductId { get; set; } = null!;
        public string Barcode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string StockNumber { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string SalesPrice { get; set; } = null!;
        public string Brand { get; set; } = null!;
        public string Unit { get; set; } = null!;
        public double Vat { get; set; }
        public int Stock { get; set; }
    }
}
