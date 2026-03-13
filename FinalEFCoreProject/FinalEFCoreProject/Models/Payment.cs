namespace FinalEFCoreProject.Models
{
    public class Payment
    {
        public int CheckNum { get; set; }
        public int CustomerID { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? Amount { get; set; }

        public Customer? Customer { get; set; }
    }
}
