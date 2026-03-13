using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalEFCoreProject.Migrations
{
    /// <inheritdoc />
    public partial class V01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Offices",
                columns: table => new
                {
                    Code = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    City = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Address1 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    State = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PostalCode = table.Column<int>(type: "int", nullable: true),
                    Territory = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offices", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Productlines",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescInText = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    DescInHTML = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Image = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productlines", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfficeCode = table.Column<int>(type: "int", nullable: false),
                    ReportsTo = table.Column<int>(type: "int", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Extension = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    JobTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Employees_Employees_ReportsTo",
                        column: x => x.ReportsTo,
                        principalTable: "Employees",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Employees_Offices_OfficeCode",
                        column: x => x.OfficeCode,
                        principalTable: "Offices",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Code = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductlineID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Scale = table.Column<int>(type: "int", nullable: true),
                    Vendor = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PdtDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    QtyInStock = table.Column<int>(type: "int", nullable: true),
                    BuyPrice = table.Column<decimal>(type: "decimal(19,0)", nullable: true),
                    MSRP = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Code);
                    table.ForeignKey(
                        name: "FK_Products_Productlines_ProductlineID",
                        column: x => x.ProductlineID,
                        principalTable: "Productlines",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalesRepEmployeeNum = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Address1 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    City = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    State = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PostalCode = table.Column<int>(type: "int", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreditLimit = table.Column<decimal>(type: "decimal(19,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Customers_Employees_SalesRepEmployeeNum",
                        column: x => x.SalesRepEmployeeNum,
                        principalTable: "Employees",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerID = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequiredDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ShippedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "Customers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    CheckNum = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerID = table.Column<int>(type: "int", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(19,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.CheckNum);
                    table.ForeignKey(
                        name: "FK_Payments_Customers_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "Customers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Order_Products",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderID = table.Column<int>(type: "int", nullable: false),
                    ProductCode = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: true),
                    PriceEach = table.Column<decimal>(type: "decimal(19,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order_Products", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Order_Products_Orders_OrderID",
                        column: x => x.OrderID,
                        principalTable: "Orders",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Order_Products_Products_ProductCode",
                        column: x => x.ProductCode,
                        principalTable: "Products",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Offices",
                columns: new[] { "Code", "Address1", "Address2", "City", "Country", "Phone", "PostalCode", "State", "Territory" },
                values: new object[,]
                {
                    { 1, "1 NY Street", null, "New York", "USA", "212-555-0100", null, null, "NA" },
                    { 2, "1 London Road", null, "London", "UK", "020-555-0100", null, null, "EMEA" }
                });

            migrationBuilder.InsertData(
                table: "Productlines",
                columns: new[] { "ID", "DescInHTML", "DescInText", "Image" },
                values: new object[,]
                {
                    { 1, "<b>Classic Cars</b>", "Classic Cars", "classic.jpg" },
                    { 2, "<b>Motorcycles</b>", "Motorcycles", "moto.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "ID", "Email", "Extension", "FirstName", "JobTitle", "LastName", "OfficeCode", "ReportsTo" },
                values: new object[] { 1, "john.smith@example.com", null, "John", "Manager", "Smith", 1, null });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Code", "BuyPrice", "MSRP", "Name", "PdtDescription", "ProductlineID", "QtyInStock", "Scale", "Vendor" },
                values: new object[,]
                {
                    { 1001, 25000m, "30000", "1957 Chevy", "Red 1957 Chevy", 1, 10, 1, "ClassicVendor" },
                    { 1002, 22000m, "26000", "1961 Ford", "Blue 1961 Ford", 1, 5, 1, "ClassicVendor" },
                    { 1003, 50000m, "65000", "1955 Porsche", "Green 1955 Porsche", 1, 3, 1, "ClassicVendor" },
                    { 2001, 15000m, "18000", "Harley Sport", "Black Harley", 2, 7, 1, "MotoVendor" },
                    { 2002, 14000m, "17000", "Ducati Monster", "Red Ducati", 2, 4, 1, "MotoVendor" },
                    { 2003, 12000m, "15000", "Kawasaki Ninja", "Green Ninja", 2, 6, 1, "MotoVendor" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "ID", "Address1", "Address2", "City", "Country", "CreditLimit", "FirstName", "LastName", "Name", "Phone", "PostalCode", "SalesRepEmployeeNum", "State" },
                values: new object[,]
                {
                    { 1, null, null, null, "USA", 100000m, "Ahmed", "Fathi", "Acme Corp", "212-111-0000", null, 1, null },
                    { 2, null, null, null, "USA", 50000m, "Ahmed", "Ashraf", "Beta LLC", "212-222-0000", null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "ID", "Email", "Extension", "FirstName", "JobTitle", "LastName", "OfficeCode", "ReportsTo" },
                values: new object[,]
                {
                    { 2, "jane.doe@example.com", null, "Jane", "Sales Rep", "Doe", 1, 1 },
                    { 3, "charlie.brown@example.com", null, "Charlie", "Sales Rep", "Brown", 2, 1 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "ID", "Address1", "Address2", "City", "Country", "CreditLimit", "FirstName", "LastName", "Name", "Phone", "PostalCode", "SalesRepEmployeeNum", "State" },
                values: new object[,]
                {
                    { 3, null, null, null, "UK", 75000m, "Basel", "Ashraf", "Gamma Co", "020-333-0000", null, 2, null },
                    { 4, null, null, null, "UK", 25000m, "Salah", "Ayman", "Delta Ltd", "020-444-0000", null, 2, null }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "ID", "Comments", "CustomerID", "OrderDate", "RequiredDate", "ShippedDate", "Status" },
                values: new object[,]
                {
                    { 1, "Urgent", 1, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1 },
                    { 2, null, 2, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "CheckNum", "Amount", "CustomerID", "PaymentDate" },
                values: new object[,]
                {
                    { 1, 1000m, 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 2000m, 1, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 1000m, 2, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 2000m, 2, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Order_Products",
                columns: new[] { "ID", "OrderID", "PriceEach", "ProductCode", "Qty" },
                values: new object[,]
                {
                    { 1, 1, 25000m, 1001, 1 },
                    { 2, 1, 15000m, 2001, 2 },
                    { 3, 2, 22000m, 1002, 1 },
                    { 4, 2, 14000m, 2002, 3 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "ID", "Comments", "CustomerID", "OrderDate", "RequiredDate", "ShippedDate", "Status" },
                values: new object[] { 3, null, 3, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1 });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "CheckNum", "Amount", "CustomerID", "PaymentDate" },
                values: new object[,]
                {
                    { 5, 1000m, 3, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 2000m, 3, new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 1000m, 4, new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 2000m, 4, new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Order_Products",
                columns: new[] { "ID", "OrderID", "PriceEach", "ProductCode", "Qty" },
                values: new object[,]
                {
                    { 5, 3, 50000m, 1003, 2 },
                    { 6, 3, 12000m, 2003, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_SalesRepEmployeeNum",
                table: "Customers",
                column: "SalesRepEmployeeNum");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_OfficeCode",
                table: "Employees",
                column: "OfficeCode");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ReportsTo",
                table: "Employees",
                column: "ReportsTo");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Products_OrderID",
                table: "Order_Products",
                column: "OrderID");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Products_ProductCode",
                table: "Order_Products",
                column: "ProductCode");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerID",
                table: "Orders",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CustomerID",
                table: "Payments",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductlineID",
                table: "Products",
                column: "ProductlineID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Order_Products");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Productlines");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Offices");
        }
    }
}
