namespace FinalEFCoreProject.Models
{
    public class Employee
    {
        public int ID { get; set; }
        public int OfficeCode { get; set; }
        public int? ReportsTo { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? Extension { get; set; }
        public string? Email { get; set; }
        public string? JobTitle { get; set; }

        public Office? Office { get; set; }
        public Employee? Manager { get; set; }
        public List<Employee>? Subordinates { get; set; }
        public List<Customer>? Customers { get; set; }
    }
}
