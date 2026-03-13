namespace FinalEFCoreProject.Models
{
    public class Order_Product
    {
        public int ID { get; set; }
        public int OrderID { get; set; }
        public int ProductCode { get; set; }
        public int? Qty { get; set; }
        public decimal? PriceEach { get; set; }

        public Order? Order { get; set; }
        public Product? Product { get; set; }
    }
}
