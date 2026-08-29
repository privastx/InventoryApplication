using System.Data;
using System.Windows.Forms;
using InventoryApplication.Core.Models;
using InventoryApplication.Core.Services;

namespace InventoryApplication
{
    public partial class Categories : Form
    {
        private readonly ICategoryService _categoryService;
        DataTable categoriesDataTable = new DataTable("Categories");

        public Categories()
        {
            InitializeComponent();
            _categoryService = new CategoryService();
            categoriesDataTable.Columns.Add("CategoryID", typeof(int));
            categoriesDataTable.Columns.Add("CategoryName", typeof(string));
            loadCategoriesFromDB();
        }

        private async void loadCategoriesFromDB()
        {
            categoriesDataTable.Clear();
            var categories = await _categoryService.GetCategoriesAsync();
            foreach (var cat in categories)
            {
                categoriesDataTable.Rows.Add(cat.CategoryID, cat.CategoryName);
            }
            dataGridCategories.DataSource = categoriesDataTable;
        }

        private void dataGridCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridCategories.SelectedRows.Count == 1)
            {
                txtCategoryID.Text = dataGridCategories.SelectedCells[0].Value.ToString();
                txtCategoryName.Text = dataGridCategories.SelectedCells[1].Value.ToString();
            }
            else
            {
                MessageBox.Show("Please select a row");
            }
        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            txtCategoryID.Text = "";
            txtCategoryName.Text = "";
            txtCategorySearch.Text = "";
        }

        private void btnRefreshCategories_Click(object sender, EventArgs e)
        {
            loadCategoriesFromDB();
        }

        private async void btnAddNewCategory_Click(object sender, EventArgs e)
        {
            if (txtCategoryName.Text != "")
            {
                try
                {
                    var category = new Category { CategoryName = txtCategoryName.Text };
                    await _categoryService.CreateCategoryAsync(category);
                    categoriesDataTable.Clear();
                    loadCategoriesFromDB();
                    MessageBox.Show("Successfully Added New Category");
                }
                catch
                {
                    MessageBox.Show("ERROR while adding category");
                }
            }
        }

        private async void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            if (validateCategory())
            {
                try
                {
                    var category = new Category
                    {
                        CategoryID = int.Parse(txtCategoryID.Text),
                        CategoryName = txtCategoryName.Text
                    };
                    await _categoryService.UpdateCategoryAsync(category);
                    categoriesDataTable.Clear();
                    loadCategoriesFromDB();
                    MessageBox.Show("Successfully Updated a Category");
                }
                catch
                {
                    MessageBox.Show("ERROR while updating category");
                }
            }
            else
            {
                MessageBox.Show("Invalid fields");
            }
        }

        private async void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (validateCategory())
            {
                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this category?", "Warning", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    try
                    {
                        await _categoryService.DeleteCategoryAsync(int.Parse(txtCategoryID.Text));
                        categoriesDataTable.Clear();
                        loadCategoriesFromDB();
                        MessageBox.Show("Successfully Deleted a Category");
                    }
                    catch
                    {
                        MessageBox.Show("ERROR while deleting category");
                    }
                }
            }
        }

        private Boolean validateCategory()
        {
            if (txtCategoryID.Text != "" && txtCategoryName.Text != "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void txtCategorySearch_TextChanged(object sender, EventArgs e)
        {
            categoriesDataTable.DefaultView.RowFilter = string.Format("CategoryName LIKE '%{0}%'", txtCategorySearch.Text);
        }
    }
}