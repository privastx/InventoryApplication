using System.Data;
using System.Windows.Forms;
using InventoryApplication.Core.Models;
using InventoryApplication.Core.Services;

namespace InventoryApplication
{
    public partial class CreateOrders : Form
    {
        private readonly ICustomerService _customerService;
        private readonly IInventoryService _inventoryService;
        private readonly IOrderService _orderService;
        private readonly ISalesService _salesService;
        DataTable customersDT = new DataTable("Customers");
        DataTable productsDT = new DataTable("Products");
        DataTable orderDT = new DataTable("OrderItems");
        public int newID;

        public CreateOrders()
        {
            InitializeComponent();
            _customerService = new CustomerService();
            _inventoryService = new InventoryService();
            _salesService = new SalesService();
            _orderService = new OrderService(_salesService);

            orderDT.Columns.Add("ProductID");
            orderDT.Columns.Add("ProductName");
            orderDT.Columns.Add("ProductPrice");
            orderDT.Columns.Add("Quantity");

            customersDT.Columns.Add("CustomerID", typeof(int));
            customersDT.Columns.Add("FirstName", typeof(string));
            customersDT.Columns.Add("LastName", typeof(string));
            customersDT.Columns.Add("Phone", typeof(string));
            customersDT.Columns.Add("Email", typeof(string));
            customersDT.Columns.Add("City", typeof(string));
            customersDT.Columns.Add("Address", typeof(string));
            customersDT.Columns.Add("Balance", typeof(decimal));

            productsDT.Columns.Add("ProductID", typeof(int));
            productsDT.Columns.Add("ProductName", typeof(string));
            productsDT.Columns.Add("ProductPrice", typeof(decimal));
            productsDT.Columns.Add("ProductQuantity", typeof(int));
            productsDT.Columns.Add("CategoryName", typeof(string));
        }

        private async void Orders_Form_Load(object sender, EventArgs e)
        {
            await loadCustomerDataFromDB();
            await loadProductsFromDB();
        }

        private async Task loadCustomerDataFromDB()
        {
            customersDT.Clear();
            var customers = await _customerService.GetCustomersAsync();
            foreach (var c in customers)
            {
                customersDT.Rows.Add(c.CustomerID, c.FirstName, c.LastName, c.Phone, c.Email, c.City, c.Address, c.Balance);
            }
            dataGridCustomers.DataSource = customersDT;
        }

        private async Task loadProductsFromDB()
        {
            productsDT.Clear();
            var products = await _inventoryService.GetProductsAsync();
            foreach (var p in products)
            {
                productsDT.Rows.Add(p.ProductID, p.ProductName, p.ProductPrice, p.ProductQuantity, p.CategoryName);
            }
            dataGridProducts.DataSource = productsDT;
        }

        private void dataGridCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridCustomers.SelectedRows.Count == 1)
            {
                txtCustomerID.Text = dataGridCustomers.SelectedCells[0].Value.ToString();
            }
            else
            {
                MessageBox.Show("Please select a row");
            }
        }

        private void dataGridProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridProducts.SelectedRows.Count == 1)
            {
                txtProductID.Text = dataGridProducts.SelectedCells[0].Value.ToString();
                txtProductName.Text = dataGridProducts.SelectedCells[1].Value.ToString();
                txtProductPrice.Text = dataGridProducts.SelectedCells[2].Value.ToString();
            }
            else
            {
                MessageBox.Show("Please select a row");
            }
        }

        private void calculateTotalAmount()
        {
            decimal totalAmount = 0;
            foreach (DataRow row in orderDT.Rows)
            {
                totalAmount += Convert.ToDecimal(row["ProductPrice"]) * Convert.ToInt32(row["Quantity"]);
            }
            txtTotalAmount.Text = totalAmount.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridOrder.SelectedRows.Count == 1)
            {
                updateAfterProductDelete(dataGridOrder.SelectedCells[0].Value.ToString(),
 dataGridOrder.SelectedCells[3].Value.ToString());
                dataGridOrder.Rows.RemoveAt(dataGridOrder.CurrentCell.RowIndex);
                calculateTotalAmount();
            }
            else
            {
                MessageBox.Show("Please select a row to delete");
            }
        }

        private void updateAfterProductDelete(string id, string qty)
        {
            int productID = int.Parse(id);
            int productQuantity = int.Parse(qty);
            foreach (DataRow row in productsDT.Rows)
            {
                if (row[0].ToString().Equals(id))
                {
                    row[3] = Convert.ToInt32(row[3]) + productQuantity;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (validateProductQuantity())
            {
                int result = validateOrder(txtProductID.Text);
                if (result == -1)
                {
                    orderDT.Rows.Add(txtProductID.Text, txtProductName.Text, txtProductPrice.Text, txtOrderQuantity.Text);
                    updateDateProductsGrid(int.Parse(txtOrderQuantity.Text));
                    calculateTotalAmount();
                }
                else
                {
                    string temp = orderDT.Rows[result]["Quantity"].ToString();
                    int value = (int.Parse(temp) + int.Parse(txtOrderQuantity.Text));
                    if (validateProductQuantity2(int.Parse(txtOrderQuantity.Text)))
                    {
                        updateDateProductsGrid(int.Parse(txtOrderQuantity.Text));
                        orderDT.Rows[result]["Quantity"] = Convert.ToInt32(orderDT.Rows[result]["Quantity"]) + int.Parse(txtOrderQuantity.Text);
                        calculateTotalAmount();
                    }
                    else
                    {
                        MessageBox.Show("Error Invalid Quantity");
                    }
                }
            }
            else
            {
                MessageBox.Show("Error Invalid Quantity");
            }
        }

        private void updateDateProductsGrid(int value)
        {
            int initialValue = Convert.ToInt32(dataGridProducts.SelectedCells[3].Value.ToString());
            dataGridProducts.SelectedCells[3].Value = (initialValue - value);
        }

        private Boolean validateProductQuantity2(int qtyAdd)
        {
            if (qtyAdd <= Convert.ToInt32(dataGridProducts.SelectedCells[3].Value.ToString()))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private Boolean validateProductQuantity()
        {
            int.TryParse(txtOrderQuantity.Text, out int qty);
            if (qty > Convert.ToInt32(dataGridProducts.SelectedCells[3].Value.ToString()) || qty <= 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private int validateOrder(string id)
        {
            int pos = -1;
            for (int i = 0; i < orderDT.Rows.Count; i++)
            {
                if (id == orderDT.Rows[i]["ProductID"].ToString())
                {
                    pos = i;
                }
            }
            return pos;
        }

        private void txtCustomerSearch_TextChanged(object sender, EventArgs e)
        {
            customersDT.DefaultView.RowFilter = string.Format("FirstName LIKE '%{0}%'", txtCustomerSearch.Text);
        }

        private void txtProductSeatch_TextChanged(object sender, EventArgs e)
        {
            productsDT.DefaultView.RowFilter = string.Format("ProductName LIKE '%{0}%'", txtProductSearch.Text);
        }

        private async void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (validOrder())
            {
                try
                {
                    var order = new Order
                    {
                        CustomerID = int.Parse(txtCustomerID.Text),
                        OrderDate = datePicker.Value.Date,
                        TotalAmount = decimal.Parse(txtTotalAmount.Text)
                    };
                    var created = await _orderService.CreateOrderAsync(order);
                    newID = created.OrderID;

                    await insertIntoSalesTable();
                    await updateProductsAfterOrderCreation();
                }
                catch
                {
                    MessageBox.Show("ERROR while creating new Order");
                }
            }
            else
            {
                MessageBox.Show("Please select a CustomerID or add Products to order");
            }
        }

        private async Task insertIntoSalesTable()
        {
            var sales = new List<Sale>();
            foreach (DataRow row in orderDT.Rows)
            {
                decimal price = Convert.ToDecimal(row["ProductPrice"]);
                int qty = Convert.ToInt32(row["Quantity"]);
                sales.Add(new Sale
                {
                    FirstName = dataGridCustomers.SelectedCells[1].Value.ToString(),
                    ProductName = row["ProductName"].ToString(),
                    Quantity = qty,
                    TotalPrice = qty * price
                });
            }
            await _salesService.CreateSalesFromOrderAsync(newID, sales);
        }

        private async Task updateProductsAfterOrderCreation()
        {
            List<int> productID = new List<int>();
            List<int> productQty = new List<int>();

            foreach (DataRow row in orderDT.Rows)
            {
                productID.Add(int.Parse(row["ProductID"].ToString()));
            }

            foreach (var id in productID)
            {
                foreach (DataRow row in productsDT.Rows)
                {
                    if (row[0].ToString().Equals(id.ToString()))
                    {
                        productQty.Add(Convert.ToInt32(row[3]));
                        break;
                    }
                }
            }

            for (int i = 0; i < productID.Count; i++)
            {
                await _salesService.UpdateProductQuantityAsync(productID[i], productQty[i]);
            }

            MessageBox.Show("Successfully Created New Order");
            dataGridOrder.Rows.Clear();
            orderDT.Clear();
        }

        private Boolean validOrder()
        {
            if (txtCustomerID.Text != "" && orderDT.Rows.Count != 0 && txtTotalAmount.Text != "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
