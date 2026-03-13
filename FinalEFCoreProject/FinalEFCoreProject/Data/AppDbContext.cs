using Microsoft.EntityFrameworkCore;
using FinalEFCoreProject.Models;

namespace FinalEFCoreProject.Data
{
    public class AppDbContext : DbContext
    {
        public virtual DbSet<Productline> Productlines { get; set; } = null!;
        public virtual DbSet<Product> Products { get; set; } = null!;
        public virtual DbSet<Office> Offices { get; set; } = null!;
        public virtual DbSet<Employee> Employees { get; set; } = null!;
        public virtual DbSet<Customer> Customers { get; set; } = null!;
        public virtual DbSet<Order> Orders { get; set; } = null!;
        public virtual DbSet<Order_Product> Order_Products { get; set; } = null!;
        public virtual DbSet<Payment> Payments { get; set; } = null!;

        public AppDbContext() : base() { }

        public AppDbContext(DbContextOptions options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=.;DataBase=SalesDB;Trusted_Connection=true;TrustServerCertificate=true";
            optionsBuilder
                .UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // PKs
            modelBuilder.Entity<Productline>().HasKey(p => p.ID);
            modelBuilder.Entity<Product>().HasKey(p => p.Code);
            modelBuilder.Entity<Office>().HasKey(o => o.Code);
            modelBuilder.Entity<Employee>().HasKey(e => e.ID);
            modelBuilder.Entity<Customer>().HasKey(c => c.ID);
            modelBuilder.Entity<Order>().HasKey(o => o.ID);
            modelBuilder.Entity<Order_Product>().HasKey(op => op.ID);
            modelBuilder.Entity<Payment>().HasKey(p => p.CheckNum);

            // Props
            modelBuilder.Entity<Productline>().Property(p => p.DescInText).HasMaxLength(255);
            modelBuilder.Entity<Productline>().Property(p => p.DescInHTML).HasMaxLength(255);
            modelBuilder.Entity<Productline>().Property(p => p.Image).HasMaxLength(100);

            modelBuilder.Entity<Product>().Property(p => p.Name).HasMaxLength(255);
            modelBuilder.Entity<Product>().Property(p => p.Vendor).HasMaxLength(255);
            modelBuilder.Entity<Product>().Property(p => p.PdtDescription).HasMaxLength(255);
            modelBuilder.Entity<Product>().Property(p => p.MSRP).HasMaxLength(255);
            modelBuilder.Entity<Product>().Property(p => p.BuyPrice).HasColumnType("decimal(19,0)");

            modelBuilder.Entity<Office>().Property(o => o.City).HasMaxLength(255);
            modelBuilder.Entity<Office>().Property(o => o.Phone).HasMaxLength(255);
            modelBuilder.Entity<Office>().Property(o => o.Address1).HasMaxLength(255);
            modelBuilder.Entity<Office>().Property(o => o.Address2).HasMaxLength(255);
            modelBuilder.Entity<Office>().Property(o => o.State).HasMaxLength(255);
            modelBuilder.Entity<Office>().Property(o => o.Country).HasMaxLength(255);
            modelBuilder.Entity<Office>().Property(o => o.Territory).HasMaxLength(200);

            modelBuilder.Entity<Employee>().Property(e => e.LastName).HasMaxLength(255);
            modelBuilder.Entity<Employee>().Property(e => e.FirstName).HasMaxLength(255);
            modelBuilder.Entity<Employee>().Property(e => e.Extension).HasMaxLength(255);
            modelBuilder.Entity<Employee>().Property(e => e.Email).HasMaxLength(255);
            modelBuilder.Entity<Employee>().Property(e => e.JobTitle).HasMaxLength(100);

            modelBuilder.Entity<Customer>().Property(c => c.Name).HasMaxLength(255);
            modelBuilder.Entity<Customer>().Property(c => c.LastName).HasMaxLength(255);
            modelBuilder.Entity<Customer>().Property(c => c.FirstName).HasMaxLength(255);
            modelBuilder.Entity<Customer>().Property(c => c.Phone).HasMaxLength(255);
            modelBuilder.Entity<Customer>().Property(c => c.Address1).HasMaxLength(255);
            modelBuilder.Entity<Customer>().Property(c => c.Address2).HasMaxLength(255);
            modelBuilder.Entity<Customer>().Property(c => c.City).HasMaxLength(255);
            modelBuilder.Entity<Customer>().Property(c => c.State).HasMaxLength(255);
            modelBuilder.Entity<Customer>().Property(c => c.Country).HasMaxLength(255);
            modelBuilder.Entity<Customer>().Property(c => c.CreditLimit).HasColumnType("decimal(19,0)");

            modelBuilder.Entity<Order>().Property(o => o.Comments).HasMaxLength(255);

            modelBuilder.Entity<Order_Product>().Property(op => op.PriceEach).HasColumnType("decimal(19,0)");

            modelBuilder.Entity<Payment>().Property(p => p.Amount).HasColumnType("decimal(19,0)");

            //Delete behaviors
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Productline)
                .WithMany(pl => pl.Products)
                .HasForeignKey(p => p.ProductlineID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Office)
                .WithMany(o => o.Employees)
                .HasForeignKey(e => e.OfficeCode)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Manager)
                .WithMany(m => m.Subordinates)
                .HasForeignKey(e => e.ReportsTo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.SalesRep)
                .WithMany(e => e.Customers)
                .HasForeignKey(c => c.SalesRepEmployeeNum)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order_Product>()
                .HasOne(op => op.Order)
                .WithMany(o => o.OrderProducts)
                .HasForeignKey(op => op.OrderID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order_Product>()
                .HasOne(op => op.Product)
                .WithMany(p => p.OrderProducts)
                .HasForeignKey(op => op.ProductCode)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Customer)
                .WithMany(c => c.Payments)
                .HasForeignKey(p => p.CustomerID)
                .OnDelete(DeleteBehavior.Restrict);


            // Seed data
            modelBuilder.Entity<Productline>().HasData(
                new Productline { ID = 1, DescInText = "Classic Cars", DescInHTML = "<b>Classic Cars</b>", Image = "classic.jpg" },
                new Productline { ID = 2, DescInText = "Motorcycles", DescInHTML = "<b>Motorcycles</b>", Image = "moto.jpg" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Code = 1001, ProductlineID = 1, Name = "1957 Chevy", Scale = 1, Vendor = "ClassicVendor", PdtDescription = "Red 1957 Chevy", QtyInStock = 10, BuyPrice = 25000m, MSRP = "30000" },
                new Product { Code = 1002, ProductlineID = 1, Name = "1961 Ford", Scale = 1, Vendor = "ClassicVendor", PdtDescription = "Blue 1961 Ford", QtyInStock = 5, BuyPrice = 22000m, MSRP = "26000" },
                new Product { Code = 1003, ProductlineID = 1, Name = "1955 Porsche", Scale = 1, Vendor = "ClassicVendor", PdtDescription = "Green 1955 Porsche", QtyInStock = 3, BuyPrice = 50000m, MSRP = "65000" },

                new Product { Code = 2001, ProductlineID = 2, Name = "Harley Sport", Scale = 1, Vendor = "MotoVendor", PdtDescription = "Black Harley", QtyInStock = 7, BuyPrice = 15000m, MSRP = "18000" },
                new Product { Code = 2002, ProductlineID = 2, Name = "Ducati Monster", Scale = 1, Vendor = "MotoVendor", PdtDescription = "Red Ducati", QtyInStock = 4, BuyPrice = 14000m, MSRP = "17000" },
                new Product { Code = 2003, ProductlineID = 2, Name = "Kawasaki Ninja", Scale = 1, Vendor = "MotoVendor", PdtDescription = "Green Ninja", QtyInStock = 6, BuyPrice = 12000m, MSRP = "15000" }

            );

            modelBuilder.Entity<Office>().HasData(
                new Office { Code = 1, City = "New York", Phone = "212-555-0100", Address1 = "1 NY Street", Country = "USA", Territory = "NA" },
                new Office { Code = 2, City = "London", Phone = "020-555-0100", Address1 = "1 London Road", Country = "UK", Territory = "EMEA" }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { ID = 1, OfficeCode = 1, LastName = "Smith", FirstName = "John", Email = "john.smith@example.com", JobTitle = "Manager" },
                new Employee { ID = 2, OfficeCode = 1, ReportsTo = 1, LastName = "Doe", FirstName = "Jane", Email = "jane.doe@example.com", JobTitle = "Sales Rep" },
                new Employee { ID = 3, OfficeCode = 2, ReportsTo = 1, LastName = "Brown", FirstName = "Charlie", Email = "charlie.brown@example.com", JobTitle = "Sales Rep" }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { ID = 1, SalesRepEmployeeNum = 1, Name = "Acme Corp", LastName = "Fathi", FirstName = "Ahmed", Phone = "212-111-0000", Country = "USA", CreditLimit = 100000m },
                new Customer { ID = 2, SalesRepEmployeeNum = 1, Name = "Beta LLC", LastName = "Ashraf", FirstName = "Ahmed", Phone = "212-222-0000", Country = "USA", CreditLimit = 50000m },
                new Customer { ID = 3, SalesRepEmployeeNum = 2, Name = "Gamma Co", LastName = "Ashraf", FirstName = "Basel", Phone = "020-333-0000", Country = "UK", CreditLimit = 75000m },
                new Customer { ID = 4, SalesRepEmployeeNum = 2, Name = "Delta Ltd", LastName = "Ayman", FirstName = "Salah", Phone = "020-444-0000", Country = "UK", CreditLimit = 25000m }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { ID = 1, CustomerID = 1, OrderDate = new DateTime(2025, 1, 10), RequiredDate = new DateTime(2025, 1, 20), Status = 1, Comments = "Urgent" },
                new Order { ID = 2, CustomerID = 2, OrderDate = new DateTime(2025, 1, 12), RequiredDate = new DateTime(2025, 1, 22), Status = 2 },
                new Order { ID = 3, CustomerID = 3, OrderDate = new DateTime(2025, 1, 15), RequiredDate = new DateTime(2025, 1, 25), Status = 1 }
            );

            modelBuilder.Entity<Order_Product>().HasData(
                new Order_Product { ID = 1, OrderID = 1, ProductCode = 1001, Qty = 1, PriceEach = 25000m },
                new Order_Product { ID = 2, OrderID = 1, ProductCode = 2001, Qty = 2, PriceEach = 15000m },
                                                                                                                          
                new Order_Product { ID = 3, OrderID = 2, ProductCode = 1002, Qty = 1, PriceEach = 22000m },
                new Order_Product { ID = 4, OrderID = 2, ProductCode = 2002, Qty = 3, PriceEach = 14000m },
                                                                                                                          
                new Order_Product { ID = 5, OrderID = 3, ProductCode = 1003, Qty = 2, PriceEach = 50000m },
                new Order_Product { ID = 6, OrderID = 3, ProductCode = 2003, Qty = 1, PriceEach = 12000m }
            );

            modelBuilder.Entity<Payment>().HasData(
                new Payment { CheckNum = 1, CustomerID = 1, PaymentDate = new DateTime(2025, 1, 1), Amount = 1000m },
                new Payment { CheckNum = 2, CustomerID = 1, PaymentDate = new DateTime(2025, 1, 2), Amount = 2000m },

                new Payment { CheckNum = 3, CustomerID = 2, PaymentDate = new DateTime(2025, 1, 3), Amount = 1000m },
                new Payment { CheckNum = 4, CustomerID = 2, PaymentDate = new DateTime(2025, 1, 4), Amount = 2000m },

                new Payment { CheckNum = 5, CustomerID = 3, PaymentDate = new DateTime(2025, 1, 5), Amount = 1000m },
                new Payment { CheckNum = 6, CustomerID = 3, PaymentDate = new DateTime(2025, 1, 6), Amount = 2000m },

                new Payment { CheckNum = 7, CustomerID = 4, PaymentDate = new DateTime(2025, 1, 7), Amount = 1000m },
                new Payment { CheckNum = 8, CustomerID = 4, PaymentDate = new DateTime(2025, 1, 8), Amount = 2000m }
            );


        }
    }
}
