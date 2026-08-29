using System.Data;
using System.Windows.Forms;
using InventoryApplication.Core.Models;
using InventoryApplication.Core.Services;

namespace InventoryApplication
{
    public partial class Inventory : Form
    {
        private readonly IInventoryService _inventoryService;
        private readonly ICategoryService _categoryService;
        DataTable productsDataTable = new DataTable("Products");

        public Inventory()
        {
            InitializeComponent();
            _inventoryService = new InventoryService();
            _categoryService = new CategoryService();
            productsDataTable.Columns.Add("ProductID", typeof(int));
            productsDataTable.Columns.Add("ProductName", typeof(string));
            productsDataTable.Columns.Add("ProductPrice", typeof(decimal));
            productsDataTable.Columns.Add("ProductQuantity", typeof(int));
            productsDataTable.Columns.Add("CategoryName", typeof(string));
        }

        private async void Inventory_Form_Load(object sender, EventArgs e)
        {
            await loadProductsFromDB();
            await loadCategoriesFromDB();
        }

        private async Task loadProductsFromDB()
        {
            productsDataTable.Clear();
            var products = await _inventoryService.GetProductsAsync();
            foreach (var p in products)
            {
                productsDataTable.Rows.Add(p.ProductID, p.ProductName, p.ProductPrice, p.ProductQuantity, p.CategoryName);
            }
            dataGridProducts.DataSource = productsDataTable;
        }

        private async Task loadCategoriesFromDB()
        {
            comboCategories.Items.Clear();
            var categories = await _categoryService.GetCategoriesAsync();
            foreach (var cat in categories)
            {
                comboCategories.Items.Add(cat.CategoryName);
            }
        }

        private async void btnRefreshProducts_Click(object sender, EventArgs e)
        {
            productsDataTable.Clear();
            await loadProductsFromDB();
            await loadCategoriesFromDB();
        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            txtProductID.Text = "";
            txtProductName.Text = "";
            txtProductPrice.Text = "";
            txtProductQuantity.Text = "";
            comboCategories.Text = "";
            txtProductSearch.Text = "";
        }

        private void dataGridProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridProducts.SelectedRows.Count == 1)
            {
                txtProductID.Text = dataGridProducts.SelectedCells[0].Value.ToString();
                txtProductName.Text = dataGridProducts.SelectedCells[1].Value.ToString();
                txtProductPrice.Text = dataGridProducts.SelectedCells[2].Value.ToString();
                txtProductQuantity.Text = dataGridProducts.SelectedCells[3].Value.ToString();
                comboCategories.Text = dataGridProducts.SelectedCells[4].Value.ToString();
            }
            else
            {
                MessageBox.Show("Please select a row");
            }
        }

        private Boolean validateProduct()
        {
            if (txtProductName.Text != "" && comboCategories.Text != "" && decimal.TryParse(txtProductPrice.Text, out decimal price) && int.TryParse(txtProductQuantity.Text, out int qty))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private async void btnCreateNewProduct_Click(object sender, EventArgs e)
        {
            if (validateProduct())
            {
                try
                {
                    var product = new Product
                    {
                        ProductName = txtProductName.Text,
                        ProductPrice = decimal.Parse(txtProductPrice.Text),
                        ProductQuantity = int.Parse(txtProductQuantity.Text),
                        CategoryName = comboCategories.Text
                    };
                    await _inventoryService.CreateProductAsync(product);
                    productsDataTable.Clear();
                    await loadProductsFromDB();
                    MessageBox.Show("Successfully Added New Product");
                }
                catch
                {
                    MessageBox.Show("ERROR while adding product");
                }
            }
            else
            {
                MessageBox.Show("Invalid fields");
            }
        }

        private async void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (validateProduct())
            {
                try
                {
                    var product = new Product
                    {
                        ProductID = int.Parse(txtProductID.Text),
                        ProductName = txtProductName.Text,
                        ProductPrice = decimal.Parse(txtProductPrice.Text),
                        ProductQuantity = int.Parse(txtProductQuantity.Text),
                        CategoryName = comboCategories.Text
                    };
                    await _inventoryService.UpdateProductAsync(product);
                    productsDataTable.Clear();
                    await loadProductsFromDB();
                    MessageBox.Show("Successfully Updated Product");
                }
                catch
                {
                    MessageBox.Show("ERROR while updating");
                }
            }
            else
            {
                MessageBox.Show("Invalid fields");
            }
        }

        private async void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (validateProduct())
            {
                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this product?", "Warning", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    try
                    {
                        await _inventoryService.DeleteProductAsync(int.Parse(txtProductID.Text));
                        productsDataTable.Clear();
                        await loadProductsFromDB();
                        MessageBox.Show("Successfully Deleted Product");
                    }
                    catch
                    {
                        MessageBox.Show("ERROR while deleting");
                    }
                }
            }
            else
            {
                MessageBox.Show("Invalid fields");
            }
        }

        private void txtProductSearch_TextChanged(object sender, EventArgs e)
        {
            productsDataTable.DefaultView.RowFilter = string.Format("ProductName LIKE '%{0}%'", txtProductSearch.Text);
        }
    }
}
