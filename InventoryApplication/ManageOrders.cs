using System.Data;
using System.Windows.Forms;
using InventoryApplication.Core.Services;

namespace InventoryApplication
{
    public partial class ManageOrders : Form
    {
        private readonly IOrderService _orderService;
        private readonly ISalesService _salesService;
        DataTable ordersDataTable = new DataTable("Orders");
        DataTable salesDataTable = new DataTable("Sales");

        public ManageOrders()
        {
            InitializeComponent();
            _orderService = new OrderService(_salesService);
            _salesService = new SalesService();
            ordersDataTable.Columns.Add("OrderID", typeof(int));
            ordersDataTable.Columns.Add("CustomerID", typeof(int));
            ordersDataTable.Columns.Add("OrderDate", typeof(DateTime));
            ordersDataTable.Columns.Add("TotalAmount", typeof(decimal));
            salesDataTable.Columns.Add("SaleID", typeof(int));
            salesDataTable.Columns.Add("OrderID", typeof(int));
            salesDataTable.Columns.Add("FirstName", typeof(string));
            salesDataTable.Columns.Add("ProductName", typeof(string));
            salesDataTable.Columns.Add("Quantity", typeof(int));
            salesDataTable.Columns.Add("TotalPrice", typeof(decimal));
        }

        private async void ManageOrders_Load(object sender, EventArgs e)
        {
            await loadOrdersFromDatabase();
            await loadSalesFromDatabase();
        }

        private async Task loadOrdersFromDatabase()
        {
            ordersDataTable.Clear();
            var orders = await _orderService.GetOrdersAsync();
            foreach (var o in orders)
            {
                ordersDataTable.Rows.Add(o.OrderID, o.CustomerID, o.OrderDate, o.TotalAmount);
            }
            dataGridOrders.DataSource = ordersDataTable;
        }

        private async Task loadSalesFromDatabase()
        {
            salesDataTable.Clear();
            var sales = await _salesService.GetSalesAsync();
            foreach (var s in sales)
            {
                salesDataTable.Rows.Add(s.SaleID, s.OrderID, s.FirstName, s.ProductName, s.Quantity, s.TotalPrice);
            }
            dataGridSales.DataSource = salesDataTable;
        }

        private void dataGridOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridOrders.SelectedRows.Count == 1)
            {
            }
            else
            {
                MessageBox.Show("ERROR");
            }
        }

        private void txtOrderID_TextChanged(object sender, EventArgs e)
        {
            salesDataTable.DefaultView.RowFilter = string.Format("convert(OrderID, 'System.String') LIKE '%{0}%'", txtSearchOrderIDs.Text);
        }

        private void txtSearchOrderID_TextChanged(object sender, EventArgs e)
        {
            ordersDataTable.DefaultView.RowFilter = string.Format("convert(OrderID, 'System.String') LIKE '%{0}%'", txtSearchOrderID.Text);
        }
    }
}