using FinalEFCoreProject.Data;
using FinalEFCoreProject.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace FinalEFCoreProject
{
    public class MainForm : Form
    {
        private TabControl tabControl = new TabControl();

        private DataGridView dgvProductlines = CreateGrid();
        private DataGridView dgvProducts = CreateGrid();
        private DataGridView dgvOffices = CreateGrid();
        private DataGridView dgvEmployees = CreateGrid();
        private DataGridView dgvCustomers = CreateGrid();
        private DataGridView dgvOrders = CreateGrid();
        private DataGridView dgvPayments = CreateGrid();

        private ComboBox cmbProductlineGlobal = new ComboBox();
        private ComboBox cmbOfficeGlobal = new ComboBox();
        private ComboBox cmbManagerGlobal = new ComboBox();
        private ComboBox cmbSalesRepGlobal = new ComboBox();
        private ComboBox cmbCustomerForOrderGlobal = new ComboBox();
        private ComboBox cmbCustomerForPaymentGlobal = new ComboBox();

        private bool loading = false;
        private Dictionary<DataGridView, Dictionary<string, Func<object, string>>> gridDisplayMappings = new Dictionary<DataGridView, Dictionary<string, Func<object, string>>>();

        public MainForm()
        {
            Text = "Sales DB Admin";
            Width = 1200;
            Height = 800;

            tabControl.Dock = DockStyle.Fill;
            Controls.Add(tabControl);

            CreateTabs();

            Load += (s, e) => RefreshAll();
        }

        void RegisterDisplayMapping(DataGridView dgv, string columnName, string headerText, Func<object, string> getter)
        {
            if (!gridDisplayMappings.TryGetValue(dgv, out var map))
            {
                map = new Dictionary<string, Func<object, string>>();
                gridDisplayMappings[dgv] = map;
                dgv.CellFormatting += Dgv_CellFormatting;
            }

            map[columnName] = getter;

            if (!dgv.Columns.Contains(columnName))
            {
                var col = new DataGridViewTextBoxColumn { Name = columnName, HeaderText = headerText };
                dgv.Columns.Add(col);
            }
        }

        private void Dgv_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView dgv) return;
            if (!gridDisplayMappings.TryGetValue(dgv, out var map)) return;
            if (e.ColumnIndex < 0 || e.RowIndex < 0) return;
            var col = dgv.Columns[e.ColumnIndex];
            if (!map.TryGetValue(col.Name, out var getter)) return;
            var item = dgv.Rows[e.RowIndex].DataBoundItem;
            if (item == null) return;
            try
            {
                e.Value = getter(item) ?? string.Empty;
                e.FormattingApplied = true;
            }
            catch { }
        }

        static DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 300,
                AutoGenerateColumns = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
        }

        void CreateTabs()
        {
            tabControl.TabPages.Add(CreateProductlineTab());
            tabControl.TabPages.Add(CreateProductTab());
            tabControl.TabPages.Add(CreateOfficeTab());
            tabControl.TabPages.Add(CreateEmployeeTab());
            tabControl.TabPages.Add(CreateCustomerTab());
            tabControl.TabPages.Add(CreateOrderTab());
            tabControl.TabPages.Add(CreatePaymentTab());
        }

        TabPage CreateProductlineTab()
        {
            var tab = new TabPage("Productlines");

            var txtDesc = new TextBox();
            var txtHtml = new TextBox();
            var txtImg = new TextBox();

            var panel = CreateInputPanel(
                ("Desc Text", txtDesc),
                ("Desc HTML", txtHtml),
                ("Image", txtImg)
            );

            AddCrudButtons(panel,
                add: () =>
                {
                    if (string.IsNullOrWhiteSpace(txtDesc.Text))
                    {
                        MessageBox.Show("Desc Text is required!");
                        return;
                    }

                    using var db = new AppDbContext();
                    db.Productlines.Add(new Productline
                    {
                        DescInText = txtDesc.Text,
                        DescInHTML = txtHtml.Text,
                        Image = txtImg.Text
                    });
                    db.SaveChanges();
                    RefreshAll();
                    Clear(panel);
                },
                update: () =>
                {
                    if (dgvProductlines.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    var selected = dgvProductlines.SelectedRows[0].DataBoundItem as Productline;
                    using var db = new AppDbContext();
                    var pl = db.Productlines.Find(selected.ID);
                    if (pl != null)
                    {
                        pl.DescInText = txtDesc.Text;
                        pl.DescInHTML = txtHtml.Text;
                        pl.Image = txtImg.Text;
                        db.SaveChanges();
                        RefreshAll();
                    }
                },
                delete: () =>
                {
                    if (dgvProductlines.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    if (!ConfirmDelete()) return;
                    var selected = dgvProductlines.SelectedRows[0].DataBoundItem as Productline;
                    using var db = new AppDbContext();
                    var pl = db.Productlines.Find(selected.ID);
                    if (pl != null)
                    {
                        db.Productlines.Remove(pl);
                        db.SaveChanges();
                        RefreshAll();
                        Clear(panel);
                    }
                },
                clear: () => Clear(panel)
            );

            dgvProductlines.SelectionChanged += (s, e) =>
            {
                if (loading) return;
                if (dgvProductlines.SelectedRows.Count > 0)
                {
                    var selected = dgvProductlines.SelectedRows[0].DataBoundItem as Productline;
                    txtDesc.Text = selected.DescInText;
                    txtHtml.Text = selected.DescInHTML;
                    txtImg.Text = selected.Image;
                }
                else
                {
                    txtDesc.Clear();
                    txtHtml.Clear();
                    txtImg.Clear();
                }
            };

            tab.Controls.Add(panel);
            tab.Controls.Add(dgvProductlines);
            return tab;
        }

        TabPage CreateProductTab()
        {
            var tab = new TabPage("Products");

            var txtName = new TextBox();
            var cmbProductline = cmbProductlineGlobal;
            var txtScale = new TextBox();
            var txtVendor = new TextBox();
            var txtDesc = new TextBox();
            var txtQty = new TextBox();
            var txtBuyPrice = new TextBox();
            var txtMSRP = new TextBox();

            var panel = CreateInputPanel(
                ("Name", txtName),
                ("Productline", cmbProductline),
                ("Scale", txtScale),
                ("Vendor", txtVendor),
                ("Description", txtDesc),
                ("Qty In Stock", txtQty),
                ("Buy Price", txtBuyPrice),
                ("MSRP", txtMSRP)
            );

            cmbProductline.DisplayMember = "DescInText";
            cmbProductline.ValueMember = "ID";
            cmbProductline.DropDownStyle = ComboBoxStyle.DropDownList;

            AddCrudButtons(panel,
                add: () =>
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text))
                    {
                        MessageBox.Show("Name is required!");
                        return;
                    }

                    using var db = new AppDbContext();

                    var product = new Product
                    {
                        Name = txtName.Text,
                        ProductlineID = (int)ParseIntOrNullSafely(cmbProductline.SelectedValue),
                        Scale = int.TryParse(txtScale.Text, out var s) ? (int?)s : null,
                        Vendor = txtVendor.Text,
                        PdtDescription = txtDesc.Text,
                        QtyInStock = int.TryParse(txtQty.Text, out var q) ? (int?)q : null,
                        BuyPrice = decimal.TryParse(txtBuyPrice.Text, out var bp) ? (decimal?)bp : null,
                        MSRP = txtMSRP.Text
                    };

                    db.Products.Add(product);
                    db.SaveChanges();
                    RefreshAll();
                    Clear(panel);
                },
                update: () =>
                {
                    if (dgvProducts.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    var selected = dgvProducts.SelectedRows[0].DataBoundItem as Product;
                    using var db = new AppDbContext();
                    var p = db.Products.Find(selected.Code);
                    if (p != null)
                    {
                        p.Name = txtName.Text;
                        p.ProductlineID = (int)ParseIntOrNullSafely(cmbProductline.SelectedValue);
                        p.Scale = int.TryParse(txtScale.Text, out var s) ? (int?)s : null;
                        p.Vendor = txtVendor.Text;
                        p.PdtDescription = txtDesc.Text;
                        p.QtyInStock = int.TryParse(txtQty.Text, out var q) ? (int?)q : null;
                        p.BuyPrice = decimal.TryParse(txtBuyPrice.Text, out var bp) ? (decimal?)bp : null;
                        p.MSRP = txtMSRP.Text;
                        db.SaveChanges();
                        RefreshAll();
                    }
                },
                delete: () =>
                {
                    if (dgvProducts.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    if (!ConfirmDelete()) return;
                    var selected = dgvProducts.SelectedRows[0].DataBoundItem as Product;
                    using var db = new AppDbContext();
                    var p = db.Products.Find(selected.Code);
                    if (p != null)
                    {
                        db.Products.Remove(p);
                        db.SaveChanges();
                        RefreshAll();
                        Clear(panel);
                    }
                },
                clear: () => Clear(panel)
            );

            dgvProducts.SelectionChanged += (s, e) =>
            {
                if (loading) return;
                if (dgvProducts.SelectedRows.Count > 0)
                {
                    var sel = dgvProducts.SelectedRows[0].DataBoundItem as Product;
                    txtName.Text = sel.Name;
                    TrySetComboBoxSelectedValue(cmbProductline, sel.ProductlineID);
                    txtScale.Text = sel.Scale?.ToString() ?? "";
                    txtVendor.Text = sel.Vendor;
                    txtDesc.Text = sel.PdtDescription;
                    txtQty.Text = sel.QtyInStock?.ToString() ?? "";
                    txtBuyPrice.Text = sel.BuyPrice?.ToString() ?? "";
                    txtMSRP.Text = sel.MSRP;
                }
                else
                {
                    txtName.Clear();
                    TrySetComboBoxSelectedValue(cmbProductline, null);
                    txtScale.Clear();
                    txtVendor.Clear();
                    txtDesc.Clear();
                    txtQty.Clear();
                    txtBuyPrice.Clear();
                    txtMSRP.Clear();
                }
            };

            tab.Controls.Add(panel);
            tab.Controls.Add(dgvProducts);
            return tab;
        }

        TabPage CreateOfficeTab()
        {
            var tab = new TabPage("Offices");

            var txtCity = new TextBox();
            var txtPhone = new TextBox();
            var txtAddress1 = new TextBox();
            var txtAddress2 = new TextBox();
            var txtState = new TextBox();
            var txtCountry = new TextBox();
            var txtPostal = new TextBox();
            var txtTerritory = new TextBox();

            var panel = CreateInputPanel(
                ("City", txtCity),
                ("Phone", txtPhone),
                ("Address1", txtAddress1),
                ("Address2", txtAddress2),
                ("State", txtState),
                ("Country", txtCountry),
                ("PostalCode", txtPostal),
                ("Territory", txtTerritory)
            );

            AddCrudButtons(panel,
                add: () =>
                {
                    if (string.IsNullOrWhiteSpace(txtCity.Text))
                    {
                        MessageBox.Show("City is required!");
                        return;
                    }

                    using var db = new AppDbContext();
                    var newOffice = new Office
                    {
                        City = txtCity.Text,
                        Phone = txtPhone.Text,
                        Address1 = txtAddress1.Text,
                        Address2 = txtAddress2.Text,
                        State = txtState.Text,
                        Country = txtCountry.Text,
                        PostalCode = int.TryParse(txtPostal.Text, out var p) ? (int?)p : null,
                        Territory = txtTerritory.Text
                    };
                    db.Offices.Add(newOffice);
                    db.SaveChanges();
                    RefreshAll();
                    Clear(panel);
                },
                update: () =>
                {
                    if (dgvOffices.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    var selected = dgvOffices.SelectedRows[0].DataBoundItem as Office;
                    using var db = new AppDbContext();
                    var o = db.Offices.Find(selected.Code);
                    if (o != null)
                    {
                        o.City = txtCity.Text;
                        o.Phone = txtPhone.Text;
                        o.Address1 = txtAddress1.Text;
                        o.Address2 = txtAddress2.Text;
                        o.State = txtState.Text;
                        o.Country = txtCountry.Text;
                        o.PostalCode = int.TryParse(txtPostal.Text, out var p) ? (int?)p : null;
                        o.Territory = txtTerritory.Text;
                        db.SaveChanges();
                        RefreshAll();
                    }
                },
                delete: () =>
                {
                    if (dgvOffices.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    if (!ConfirmDelete()) return;
                    var selected = dgvOffices.SelectedRows[0].DataBoundItem as Office;
                    using var db = new AppDbContext();
                    var o = db.Offices.Find(selected.Code);
                    if (o != null)
                    {
                        db.Offices.Remove(o);
                        db.SaveChanges();
                        RefreshAll();
                        Clear(panel);
                    }
                },
                clear: () => Clear(panel)
            );

            dgvOffices.SelectionChanged += (s, e) =>
            {
                if (loading) return;
                if (dgvOffices.SelectedRows.Count > 0)
                {
                    var sel = dgvOffices.SelectedRows[0].DataBoundItem as Office;
                    txtCity.Text = sel.City;
                    txtPhone.Text = sel.Phone;
                    txtAddress1.Text = sel.Address1;
                    txtAddress2.Text = sel.Address2;
                    txtState.Text = sel.State;
                    txtCountry.Text = sel.Country;
                    txtPostal.Text = sel.PostalCode?.ToString() ?? "";
                    txtTerritory.Text = sel.Territory;
                }
                else
                {
                    txtCity.Clear();
                    txtPhone.Clear();
                    txtAddress1.Clear();
                    txtAddress2.Clear();
                    txtState.Clear();
                    txtCountry.Clear();
                    txtPostal.Clear();
                    txtTerritory.Clear();
                }
            };

            tab.Controls.Add(panel);
            tab.Controls.Add(dgvOffices);
            return tab;
        }

        TabPage CreateEmployeeTab()
        {
            var tab = new TabPage("Employees");

            var txtFirst = new TextBox();
            var txtLast = new TextBox();
            var txtExtension = new TextBox();
            var txtEmail = new TextBox();
            var txtJobTitle = new TextBox();
            var cmbOffice = cmbOfficeGlobal;
            var cmbManager = cmbManagerGlobal;

            var panel = CreateInputPanel(
                ("First Name", txtFirst),
                ("Last Name", txtLast),
                ("Extension", txtExtension),
                ("Email", txtEmail),
                ("Job Title", txtJobTitle),
                ("Office", cmbOffice),
                ("Manager", cmbManager)
            );

            cmbOffice.DisplayMember = "City";
            cmbOffice.ValueMember = "Code";
            cmbOffice.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbManager.DisplayMember = "FirstName";
            cmbManager.ValueMember = "ID";
            cmbManager.DropDownStyle = ComboBoxStyle.DropDownList;

            AddCrudButtons(panel,
                add: () =>
                {
                    if (string.IsNullOrWhiteSpace(txtFirst.Text) || string.IsNullOrWhiteSpace(txtLast.Text))
                    {
                        MessageBox.Show("First and Last Name are required!");
                        return;
                    }

                    using var db = new AppDbContext();
                    var employee = new Employee
                    {
                        FirstName = txtFirst.Text,
                        LastName = txtLast.Text,
                        Extension = txtExtension.Text,
                        Email = txtEmail.Text,
                        JobTitle = txtJobTitle.Text,
                        OfficeCode = (int)ParseIntOrNullSafely(cmbOffice.SelectedValue),
                        ReportsTo = ParseIntOrNullSafely(cmbManager.SelectedValue)
                    };
                    db.Employees.Add(employee);
                    db.SaveChanges();
                    RefreshAll();
                    Clear(panel);
                },
                update: () =>
                {
                    if (dgvEmployees.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    var selected = dgvEmployees.SelectedRows[0].DataBoundItem as Employee;
                    using var db = new AppDbContext();
                    var e = db.Employees.Find(selected.ID);
                    if (e != null)
                    {
                        e.FirstName = txtFirst.Text;
                        e.LastName = txtLast.Text;
                        e.Extension = txtExtension.Text;
                        e.Email = txtEmail.Text;
                        e.JobTitle = txtJobTitle.Text;
                        e.OfficeCode = (int)ParseIntOrNullSafely(cmbOffice.SelectedValue);
                        e.ReportsTo = ParseIntOrNullSafely(cmbManager.SelectedValue);
                        db.SaveChanges();
                        RefreshAll();
                    }
                },
                delete: () =>
                {
                    if (dgvEmployees.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    if (!ConfirmDelete()) return;
                    var selected = dgvEmployees.SelectedRows[0].DataBoundItem as Employee;
                    using var db = new AppDbContext();
                    var e = db.Employees.Find(selected.ID);
                    if (e != null)
                    {
                        db.Employees.Remove(e);
                        db.SaveChanges();
                        RefreshAll();
                        Clear(panel);
                    }
                },
                clear: () => Clear(panel)
            );

            dgvEmployees.SelectionChanged += (s, e) =>
            {
                if (loading) return;
                if (dgvEmployees.SelectedRows.Count > 0)
                {
                    var sel = dgvEmployees.SelectedRows[0].DataBoundItem as Employee;
                    txtFirst.Text = sel.FirstName;
                    txtLast.Text = sel.LastName;
                    txtExtension.Text = sel.Extension;
                    txtEmail.Text = sel.Email;
                    txtJobTitle.Text = sel.JobTitle;
                    TrySetComboBoxSelectedValue(cmbOffice, sel.OfficeCode);
                    TrySetComboBoxSelectedValue(cmbManager, sel.ReportsTo);
                }
                else
                {
                    txtFirst.Clear();
                    txtLast.Clear();
                    txtExtension.Clear();
                    txtEmail.Clear();
                    txtJobTitle.Clear();
                    TrySetComboBoxSelectedValue(cmbOffice, null);
                    TrySetComboBoxSelectedValue(cmbManager, null);
                }
            };

            tab.Controls.Add(panel);
            tab.Controls.Add(dgvEmployees);
            return tab;
        }

        TabPage CreateCustomerTab()
        {
            var tab = new TabPage("Customers");

            var txtFirst = new TextBox();
            var txtLast = new TextBox();
            var txtName = new TextBox();
            var txtPhone = new TextBox();
            var txtAddress1 = new TextBox();
            var txtAddress2 = new TextBox();
            var txtCity = new TextBox();
            var txtState = new TextBox();
            var txtPostal = new TextBox();
            var txtCountry = new TextBox();
            var txtCredit = new TextBox();
            var cmbSalesRep = cmbSalesRepGlobal;

            var panel = CreateInputPanel(
                ("First Name", txtFirst),
                ("Last Name", txtLast),
                ("Name", txtName),
                ("Phone", txtPhone),
                ("Address1", txtAddress1),
                ("Address2", txtAddress2),
                ("City", txtCity),
                ("State", txtState),
                ("Postal Code", txtPostal),
                ("Country", txtCountry),
                ("Credit Limit", txtCredit),
                ("Sales Rep", cmbSalesRep)
            );

            cmbSalesRep.DisplayMember = "FirstName";
            cmbSalesRep.ValueMember = "ID";
            cmbSalesRep.DropDownStyle = ComboBoxStyle.DropDownList;

            AddCrudButtons(panel,
                add: () =>
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text))
                    {
                        MessageBox.Show("Name is required!");
                        return;
                    }

                    using var db = new AppDbContext();
                    var customer = new Customer
                    {
                        FirstName = txtFirst.Text,
                        LastName = txtLast.Text,
                        Name = txtName.Text,
                        Phone = txtPhone.Text,
                        Address1 = txtAddress1.Text,
                        Address2 = txtAddress2.Text,
                        City = txtCity.Text,
                        State = txtState.Text,
                        PostalCode = int.TryParse(txtPostal.Text, out var p) ? (int?)p : null,
                        Country = txtCountry.Text,
                        CreditLimit = decimal.TryParse(txtCredit.Text, out var c) ? (decimal?)c : null,
                        SalesRepEmployeeNum = (int)ParseIntOrNullSafely(cmbSalesRep.SelectedValue)
                    };
                    db.Customers.Add(customer);
                    db.SaveChanges();
                    RefreshAll();
                    Clear(panel);
                },
                update: () =>
                {
                    if (dgvCustomers.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    var sel = dgvCustomers.SelectedRows[0].DataBoundItem as Customer;
                    using var db = new AppDbContext();
                    var c = db.Customers.Find(sel.ID);
                    if (c != null)
                    {
                        c.FirstName = txtFirst.Text;
                        c.LastName = txtLast.Text;
                        c.Name = txtName.Text;
                        c.Phone = txtPhone.Text;
                        c.Address1 = txtAddress1.Text;
                        c.Address2 = txtAddress2.Text;
                        c.City = txtCity.Text;
                        c.State = txtState.Text;
                        c.PostalCode = int.TryParse(txtPostal.Text, out var p) ? (int?)p : null;
                        c.Country = txtCountry.Text;
                        c.CreditLimit = decimal.TryParse(txtCredit.Text, out var cred) ? (decimal?)cred : null;
                        c.SalesRepEmployeeNum = (int)ParseIntOrNullSafely(cmbSalesRep.SelectedValue);
                        db.SaveChanges();
                        RefreshAll();
                    }
                },
                delete: () =>
                {
                    if (dgvCustomers.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    if (!ConfirmDelete()) return;
                    var sel = dgvCustomers.SelectedRows[0].DataBoundItem as Customer;
                    using var db = new AppDbContext();
                    var c = db.Customers.Find(sel.ID);
                    if (c != null)
                    {
                        db.Customers.Remove(c);
                        db.SaveChanges();
                        RefreshAll();
                        Clear(panel);
                    }
                },
                clear: () => Clear(panel)
            );

            dgvCustomers.SelectionChanged += (s, e) =>
            {
                if (loading) return;
                if (dgvCustomers.SelectedRows.Count > 0)
                {
                    var sel = dgvCustomers.SelectedRows[0].DataBoundItem as Customer;
                    txtFirst.Text = sel.FirstName;
                    txtLast.Text = sel.LastName;
                    txtName.Text = sel.Name;
                    txtPhone.Text = sel.Phone;
                    txtAddress1.Text = sel.Address1;
                    txtAddress2.Text = sel.Address2;
                    txtCity.Text = sel.City;
                    txtState.Text = sel.State;
                    txtPostal.Text = sel.PostalCode?.ToString() ?? "";
                    txtCountry.Text = sel.Country;
                    txtCredit.Text = sel.CreditLimit?.ToString() ?? "";
                    TrySetComboBoxSelectedValue(cmbSalesRep, sel.SalesRepEmployeeNum);
                }
                else
                {
                    txtFirst.Clear();
                    txtLast.Clear();
                    txtName.Clear();
                    txtPhone.Clear();
                    txtAddress1.Clear();
                    txtAddress2.Clear();
                    txtCity.Clear();
                    txtState.Clear();
                    txtPostal.Clear();
                    txtCountry.Clear();
                    txtCredit.Clear();
                    TrySetComboBoxSelectedValue(cmbSalesRep, null);
                }
            };

            tab.Controls.Add(panel);
            tab.Controls.Add(dgvCustomers);
            return tab;
        }

        TabPage CreateOrderTab()
        {
            var tab = new TabPage("Orders");

            var cmbCustomer = cmbCustomerForOrderGlobal;
            var dtOrder = new DateTimePicker { Format = DateTimePickerFormat.Short };
            var dtRequired = new DateTimePicker { Format = DateTimePickerFormat.Short };
            var dtShipped = new DateTimePicker { Format = DateTimePickerFormat.Short };
            var txtStatus = new TextBox();
            var txtComments = new TextBox();

            var panel = CreateInputPanel(
                ("Customer", cmbCustomer),
                ("Order Date", dtOrder),
                ("Required Date", dtRequired),
                ("Shipped Date", dtShipped),
                ("Status", txtStatus),
                ("Comments", txtComments)
            );

            cmbCustomer.DisplayMember = "Name";
            cmbCustomer.ValueMember = "ID";
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;

            AddCrudButtons(panel,
                add: () =>
                {
                    using var db = new AppDbContext();
                    var order = new Order
                    {
                        CustomerID = (int)ParseIntOrNullSafely(cmbCustomer.SelectedValue),
                        OrderDate = dtOrder.Value,
                        RequiredDate = dtRequired.Value,
                        ShippedDate = dtShipped.Value,
                        Status = int.TryParse(txtStatus.Text, out var st) ? (int?)st : null,
                        Comments = txtComments.Text
                    };
                    db.Orders.Add(order);
                    db.SaveChanges();
                    RefreshAll();
                    Clear(panel);
                },
                update: () =>
                {
                    if (dgvOrders.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    var sel = dgvOrders.SelectedRows[0].DataBoundItem as Order;
                    using var db = new AppDbContext();
                    var o = db.Orders.Find(sel.ID);
                    if (o != null)
                    {
                        o.CustomerID = (int)ParseIntOrNullSafely(cmbCustomer.SelectedValue);
                        o.OrderDate = dtOrder.Value;
                        o.RequiredDate = dtRequired.Value;
                        o.ShippedDate = dtShipped.Value;
                        o.Status = int.TryParse(txtStatus.Text, out var st) ? (int?)st : null;
                        o.Comments = txtComments.Text;
                        db.SaveChanges();
                        RefreshAll();
                    }
                },
                delete: () =>
                {
                    if (dgvOrders.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    if (!ConfirmDelete()) return;
                    var sel = dgvOrders.SelectedRows[0].DataBoundItem as Order;
                    using var db = new AppDbContext();
                    var o = db.Orders.Find(sel.ID);
                    if (o != null)
                    {
                        db.Orders.Remove(o);
                        db.SaveChanges();
                        RefreshAll();
                        Clear(panel);
                    }
                },
                clear: () => Clear(panel)
            );

            dgvOrders.SelectionChanged += (s, e) =>
            {
                if (loading) return;
                if (dgvOrders.SelectedRows.Count > 0)
                {
                    var sel = dgvOrders.SelectedRows[0].DataBoundItem as Order;
                    TrySetComboBoxSelectedValue(cmbCustomer, sel.CustomerID);
                    dtOrder.Value = sel.OrderDate ?? DateTime.Now;
                    dtRequired.Value = sel.RequiredDate ?? DateTime.Now;
                    dtShipped.Value = sel.ShippedDate ?? DateTime.Now;
                    txtStatus.Text = sel.Status?.ToString() ?? "";
                    txtComments.Text = sel.Comments;
                }
                else
                {
                    TrySetComboBoxSelectedValue(cmbCustomer, null);
                    dtOrder.Value = DateTime.Now;
                    dtRequired.Value = DateTime.Now;
                    dtShipped.Value = DateTime.Now;
                    txtStatus.Clear();
                    txtComments.Clear();
                }
            };

            tab.Controls.Add(panel);
            tab.Controls.Add(dgvOrders);
            return tab;
        }

        TabPage CreatePaymentTab()
        {
            var tab = new TabPage("Payments");

            var cmbCustomer = cmbCustomerForPaymentGlobal;
            var dtPayment = new DateTimePicker { Format = DateTimePickerFormat.Short };
            var txtAmount = new TextBox();

            var panel = CreateInputPanel(
                ("Customer", cmbCustomer),
                ("Payment Date", dtPayment),
                ("Amount", txtAmount)
            );

            cmbCustomer.DisplayMember = "Name";
            cmbCustomer.ValueMember = "ID";
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;

            AddCrudButtons(panel,
                add: () =>
                {
                    if (!decimal.TryParse(txtAmount.Text, out var amt))
                    {
                        MessageBox.Show("Amount is required and must be a number!");
                        return;
                    }

                    using var db = new AppDbContext();
                    var pay = new Payment
                    {
                        CustomerID = (int)ParseIntOrNullSafely(cmbCustomer.SelectedValue),
                        PaymentDate = dtPayment.Value,
                        Amount = amt
                    };
                    db.Payments.Add(pay);
                    db.SaveChanges();
                    RefreshAll();
                    Clear(panel);
                },
                update: () =>
                {
                    if (dgvPayments.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    var sel = dgvPayments.SelectedRows[0].DataBoundItem as Payment;
                    using var db = new AppDbContext();
                    var p = db.Payments.Find(sel.CheckNum);
                    if (p != null)
                    {
                        p.CustomerID = (int)ParseIntOrNullSafely(cmbCustomer.SelectedValue);
                        p.PaymentDate = dtPayment.Value;
                        p.Amount = decimal.TryParse(txtAmount.Text, out var amt) ? (decimal?)amt : null;
                        db.SaveChanges();
                        RefreshAll();
                    }
                },
                delete: () =>
                {
                    if (dgvPayments.SelectedRows.Count == 0) { MessageBox.Show("Select a row"); return; }
                    if (!ConfirmDelete()) return;
                    var sel = dgvPayments.SelectedRows[0].DataBoundItem as Payment;
                    using var db = new AppDbContext();
                    var p = db.Payments.Find(sel.CheckNum);
                    if (p != null)
                    {
                        db.Payments.Remove(p);
                        db.SaveChanges();
                        RefreshAll();
                        Clear(panel);
                    }
                },
                clear: () => Clear(panel)
            );

            dgvPayments.SelectionChanged += (s, e) =>
            {
                if (loading) return;
                if (dgvPayments.SelectedRows.Count > 0)
                {
                    var sel = dgvPayments.SelectedRows[0].DataBoundItem as Payment;
                    TrySetComboBoxSelectedValue(cmbCustomer, sel.CustomerID);
                    dtPayment.Value = sel.PaymentDate ?? DateTime.Now;
                    txtAmount.Text = sel.Amount?.ToString() ?? "";
                }
                else
                {
                    TrySetComboBoxSelectedValue(cmbCustomer, null);
                    dtPayment.Value = DateTime.Now;
                    txtAmount.Clear();
                }
            };

            tab.Controls.Add(panel);
            tab.Controls.Add(dgvPayments);
            return tab;
        }

        Panel CreateInputPanel(params (string label, Control ctrl)[] inputs)
        {
            var outer = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(6)
            };

            var inputsFlow = new FlowLayoutPanel
            {
                Name = "inputsFlow",
                Dock = DockStyle.Top,
                AutoScroll = true,
                Height = 140,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
            };

            foreach (var (label, ctrl) in inputs)
            {
                var lbl = new Label { Text = label, Width = 100, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                inputsFlow.Controls.Add(lbl);
                if (ctrl is TextBox) ctrl.Width = 180;
                else ctrl.Width = 200;
                inputsFlow.Controls.Add(ctrl);
            }

            var buttonsFlow = new FlowLayoutPanel
            {
                Name = "buttonsFlow",
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true
            };

            outer.Controls.Add(buttonsFlow);
            outer.Controls.Add(inputsFlow);
            return outer;
        }

        void AddCrudButtons(Control panel, Action add, Action update, Action delete, Action clear)
        {
            var buttonsFlow = panel.Controls.OfType<FlowLayoutPanel>().FirstOrDefault(p => p.Name == "buttonsFlow");
            if (buttonsFlow == null)
            {
                buttonsFlow = new FlowLayoutPanel { Name = "buttonsFlow", FlowDirection = FlowDirection.LeftToRight, WrapContents = false, AutoSize = true };
                panel.Controls.Add(buttonsFlow);
            }

            var btnAdd = new Button { Text = "Add" };
            btnAdd.Size = new System.Drawing.Size(100, 32);
            btnAdd.Click += (s, e) => add();

            var btnUpdate = new Button { Text = "Update" };
            btnUpdate.Size = new System.Drawing.Size(100, 32);
            btnUpdate.Click += (s, e) => update();

            var btnDelete = new Button { Text = "Delete" };
            btnDelete.Size = new System.Drawing.Size(100, 32);
            btnDelete.Click += (s, e) => delete();

            var btnClear = new Button { Text = "Clear" };
            btnClear.Size = new System.Drawing.Size(100, 32);
            btnClear.Click += (s, e) => clear();

            var spacer = new Label { Width = 12 };

            buttonsFlow.Controls.Add(spacer);
            buttonsFlow.Controls.Add(btnAdd);
            buttonsFlow.Controls.Add(btnUpdate);
            buttonsFlow.Controls.Add(btnDelete);
            buttonsFlow.Controls.Add(btnClear);
        }

        void Clear(Control panel)
        {
            var inputsFlow = panel.Controls.OfType<FlowLayoutPanel>().FirstOrDefault(p => p.Name == "inputsFlow");
            if (inputsFlow == null)
            {
                inputsFlow = panel as FlowLayoutPanel;
            }

            if (inputsFlow != null)
            {
                foreach (Control c in inputsFlow.Controls)
                {
                    if (c is TextBox t) t.Clear();
                    else if (c is ComboBox cb) TrySetComboBoxSelectedValue(cb, null);
                    else if (c is DateTimePicker dt) dt.Value = DateTime.Now;
                }
            }
        }

        void RefreshAll()
        {
            try
            {
                loading = true;

                using var db = new AppDbContext();

                var productlines = db.Productlines.AsNoTracking().ToList();

                var products = db.Products
                    .Include(p => p.Productline)
                    .AsNoTracking()
                    .ToList();

                var offices = db.Offices.AsNoTracking().ToList();

                var employees = db.Employees
                    .Include(e => e.Office)
                    .Include(e => e.Manager)
                    .AsNoTracking()
                    .ToList();

                var customers = db.Customers
                    .Include(c => c.SalesRep)
                    .AsNoTracking()
                    .ToList();

                var orders = db.Orders
                    .Include(o => o.Customer)
                    .AsNoTracking()
                    .ToList();

                var payments = db.Payments
                    .Include(p => p.Customer)
                    .AsNoTracking()
                    .ToList();

                dgvProductlines.DataSource = productlines;
                dgvProducts.DataSource = products;
                dgvOffices.DataSource = offices;
                dgvEmployees.DataSource = employees;
                dgvCustomers.DataSource = customers;
                dgvOrders.DataSource = orders;
                dgvPayments.DataSource = payments;

                string[] navProps = new[] { "Productline", "Office", "Manager", "SalesRep", "Customer", "OrderProducts", "Products", "Payments", "Subordinates", "Customers" };

                void HideNavColumns(DataGridView dgv)
                {
                    foreach (DataGridViewColumn c in dgv.Columns.Cast<DataGridViewColumn>().ToList())
                    {
                        if (navProps.Contains(c.DataPropertyName)) c.Visible = false;
                    }
                }

                RegisterDisplayMapping(dgvProducts, "ProductlineName", "Productline", obj =>
                {
                    var p = obj as Product;
                    return p?.Productline?.DescInText ?? p?.ProductlineID.ToString() ?? string.Empty;
                });

                RegisterDisplayMapping(dgvEmployees, "OfficeName", "Office", obj =>
                {
                    var e = obj as Employee;
                    return e?.Office?.City ?? e?.OfficeCode.ToString() ?? string.Empty;
                });
                RegisterDisplayMapping(dgvEmployees, "ManagerName", "Manager", obj =>
                {
                    var e = obj as Employee;
                    return e?.Manager != null ? ($"{e.Manager.FirstName} {e.Manager.LastName}".Trim()) : (e?.ReportsTo?.ToString() ?? string.Empty);
                });

                RegisterDisplayMapping(dgvCustomers, "SalesRepName", "Sales Rep", obj =>
                {
                    var c = obj as Customer;
                    return c?.SalesRep != null ? ($"{c.SalesRep.FirstName} {c.SalesRep.LastName}".Trim()) : (c?.SalesRepEmployeeNum.ToString() ?? string.Empty);
                });

                RegisterDisplayMapping(dgvOrders, "CustomerName", "Customer", obj =>
                {
                    var o = obj as Order;
                    return o?.Customer?.Name ?? o?.CustomerID.ToString() ?? string.Empty;
                });

                RegisterDisplayMapping(dgvPayments, "CustomerName", "Customer", obj =>
                {
                    var p = obj as Payment;
                    return p?.Customer?.Name ?? p?.CustomerID.ToString() ?? string.Empty;
                });

                HideNavColumns(dgvProducts);
                HideNavColumns(dgvEmployees);
                HideNavColumns(dgvCustomers);
                HideNavColumns(dgvOrders);
                HideNavColumns(dgvPayments);

                cmbProductlineGlobal.DataSource = null;
                cmbProductlineGlobal.DataSource = productlines;
                cmbProductlineGlobal.DisplayMember = "DescInText";
                cmbProductlineGlobal.ValueMember = "ID";

                cmbOfficeGlobal.DataSource = null;
                cmbOfficeGlobal.DataSource = offices;
                cmbOfficeGlobal.DisplayMember = "City";
                cmbOfficeGlobal.ValueMember = "Code";

                cmbManagerGlobal.DataSource = null;
                cmbManagerGlobal.DataSource = employees;
                cmbManagerGlobal.DisplayMember = "FirstName";
                cmbManagerGlobal.ValueMember = "ID";

                cmbSalesRepGlobal.DataSource = null;
                cmbSalesRepGlobal.DataSource = employees;
                cmbSalesRepGlobal.DisplayMember = "FirstName";
                cmbSalesRepGlobal.ValueMember = "ID";

                cmbCustomerForOrderGlobal.DataSource = null;
                cmbCustomerForOrderGlobal.DataSource = customers;
                cmbCustomerForOrderGlobal.DisplayMember = "Name";
                cmbCustomerForOrderGlobal.ValueMember = "ID";

                cmbCustomerForPaymentGlobal.DataSource = null;
                cmbCustomerForPaymentGlobal.DataSource = customers;
                cmbCustomerForPaymentGlobal.DisplayMember = "Name";
                cmbCustomerForPaymentGlobal.ValueMember = "ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error refreshing data: " + ex.Message);
            }
            finally
            {
                loading = false;
            }
        }

        bool TrySetComboBoxSelectedValue(ComboBox cb, object value)
        {
            if (cb == null) return false;
            if (value == null)
            {
                cb.SelectedIndex = -1;
                return false;
            }

            var valueMember = cb.ValueMember;
            if (string.IsNullOrWhiteSpace(valueMember))
            {
                for (int i = 0; i < cb.Items.Count; i++)
                {
                    if (Equals(cb.Items[i], value))
                    {
                        cb.SelectedIndex = i;
                        return true;
                    }
                }

                cb.SelectedIndex = -1;
                return false;
            }

            for (int i = 0; i < cb.Items.Count; i++)
            {
                var item = cb.Items[i];
                if (item == null) continue;
                var prop = item.GetType().GetProperty(valueMember, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (prop == null) continue;
                var itemValue = prop.GetValue(item);
                if (Equals(itemValue, value))
                {
                    cb.SelectedIndex = i;
                    return true;
                }
            }

            cb.SelectedIndex = -1;
            return false;
        }

        int? ParseIntOrNullSafely(object value)
        {
            if (value == null) return null;
            if (value is int i) return i;
            if (value is long l) return (int)l;
            if (int.TryParse(value.ToString(), out var parsed)) return parsed;
            return null;
        }

        bool ConfirmDelete()
        {
            return MessageBox.Show(
                "Are you sure you want to delete this record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            ) == DialogResult.Yes;
        }
    }
}