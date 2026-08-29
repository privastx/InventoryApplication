using System.Data;
using System.Windows.Forms;
using InventoryApplication.Core.Models;
using InventoryApplication.Core.Services;

namespace InventoryApplication
{
    public partial class Customers : Form
    {
        private readonly ICustomerService _customerService;
        DataTable customersDataTable = new DataTable("Customers");

        public Customers()
        {
            InitializeComponent();
            _customerService = new CustomerService();
            customersDataTable.Columns.Add("CustomerID", typeof(int));
            customersDataTable.Columns.Add("FirstName", typeof(string));
            customersDataTable.Columns.Add("LastName", typeof(string));
            customersDataTable.Columns.Add("Phone", typeof(string));
            customersDataTable.Columns.Add("Email", typeof(string));
            customersDataTable.Columns.Add("City", typeof(string));
            customersDataTable.Columns.Add("Address", typeof(string));
            customersDataTable.Columns.Add("Balance", typeof(decimal));
            loadCustomerDataFromDB();
        }

        private async void loadCustomerDataFromDB()
        {
            customersDataTable.Clear();
            var customers = await _customerService.GetCustomersAsync();
            foreach (var cust in customers)
            {
                customersDataTable.Rows.Add(cust.CustomerID, cust.FirstName, cust.LastName, cust.Phone, cust.Email, cust.City, cust.Address, cust.Balance);
            }
            dataGridCustomers.DataSource = customersDataTable;
        }

        private void btnRefreshCustomers_Click(object sender, EventArgs e)
        {
            loadCustomerDataFromDB();
        }

        private void dataGridCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridCustomers.SelectedRows.Count == 1)
            {
                txtCustomerID.Text = dataGridCustomers.SelectedCells[0].Value.ToString();
                txtCustomerFirstName.Text = dataGridCustomers.SelectedCells[1].Value.ToString();
                txtCustomerLastName.Text = dataGridCustomers.SelectedCells[2].Value.ToString();
                txtCustomerPhone.Text = dataGridCustomers.SelectedCells[3].Value.ToString();
                txtCustomerEmail.Text = dataGridCustomers.SelectedCells[4].Value.ToString();
                txtCustomerCity.Text = dataGridCustomers.SelectedCells[5].Value.ToString();
                txtCustomerAddress.Text = dataGridCustomers.SelectedCells[6].Value.ToString();
                txtCustomerBalance.Text = dataGridCustomers.SelectedCells[7].Value.ToString();
            }
            else
            {
                MessageBox.Show("Please select a row");
            }
        }

        private Boolean validCustomer()
        {
            if (txtCustomerFirstName.Text != "" && txtCustomerPhone.Text != "" && txtCustomerLastName.Text != "" && txtCustomerEmail.Text != "" && txtCustomerCity.Text != "" && txtCustomerAddress.Text != "" && txtCustomerBalance.Text != "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            txtCustomerID.Text = "";
            txtCustomerFirstName.Text = "";
            txtCustomerLastName.Text = "";
            txtCustomerPhone.Text = "";
            txtCustomerEmail.Text = "";
            txtCustomerCity.Text = "";
            txtCustomerAddress.Text = "";
            txtCustomerBalance.Text = "";
            txtCustomerSearch.Text = "";
        }

private async void btnCreateNewCustomer_Click(object sender, EventArgs e)
        {
            if (validCustomer())
            {
                try
                {
                    var customer = new Customer
                    {
                        FirstName = txtCustomerFirstName.Text,
                        LastName = txtCustomerLastName.Text,
                        Phone = txtCustomerPhone.Text,
                        Email = txtCustomerEmail.Text,
                        City = txtCustomerCity.Text,
                        Address = txtCustomerAddress.Text,
                        Balance = decimal.Parse(txtCustomerBalance.Text)
                    };
                    await _customerService.CreateCustomerAsync(customer);
                    customersDataTable.Clear();
                    loadCustomerDataFromDB();
                    MessageBox.Show("Successfully Added New Customer");
                }
                catch
                {
                    MessageBox.Show("ERROR while creating customer");
                }
            }
            else
            {
                MessageBox.Show("Invalid fields");
            }
        }

        private async void btnUpdateCustomer_Click(object sender, EventArgs e)
        {
            if (validCustomer())
            {
                try
                {
                    var customer = new Customer
                    {
                        CustomerID = int.Parse(txtCustomerID.Text),
                        FirstName = txtCustomerFirstName.Text,
                        LastName = txtCustomerLastName.Text,
                        Phone = txtCustomerPhone.Text,
                        Email = txtCustomerEmail.Text,
                        City = txtCustomerCity.Text,
                        Address = txtCustomerAddress.Text,
                        Balance = decimal.Parse(txtCustomerBalance.Text)
                    };
                    await _customerService.UpdateCustomerAsync(customer);
                    customersDataTable.Clear();
                    loadCustomerDataFromDB();
                    MessageBox.Show("Successfully Updated Customer");
                }
                catch
                {
                    MessageBox.Show("ERROR while updating customer");
                }
            }
            else
            {
                MessageBox.Show("Invalid fields");
            }
        }

        private async void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (validCustomer())
            {
                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this customer?", "Warning", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    try
                    {
                        await _customerService.DeleteCustomerAsync(int.Parse(txtCustomerID.Text));
                        customersDataTable.Clear();
                        loadCustomerDataFromDB();
                        MessageBox.Show("Successfully Deleted Customer");
                    }
                    catch
                    {
                        MessageBox.Show("ERROR while deleting");
                    }
                }
            }
        }

        private void txtCustomerSearch_TextChanged(object sender, EventArgs e)
        {
            customersDataTable.DefaultView.RowFilter = string.Format("FirstName LIKE '%{0}%'", txtCustomerSearch.Text);
        }
    }
}