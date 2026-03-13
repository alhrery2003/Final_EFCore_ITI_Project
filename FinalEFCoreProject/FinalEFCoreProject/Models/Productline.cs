using System.Collections.Generic;

namespace FinalEFCoreProject.Models
{
    public class Productline
    {
        public int ID { get; set; }
        public string? DescInText { get; set; }
        public string? DescInHTML { get; set; }
        public string? Image { get; set; }

        public List<Product>? Products { get; set; }
    }
}
