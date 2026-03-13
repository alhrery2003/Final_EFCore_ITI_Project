namespace FinalEFCoreProject.Models
{
    public class Order
    {
        public int ID { get; set; }
        public int CustomerID { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? RequiredDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public int? Status { get; set; }
        public string? Comments { get; set; }

        public Customer? Customer { get; set; }
        public List<Order_Product>? OrderProducts { get; set; }
    }
}
