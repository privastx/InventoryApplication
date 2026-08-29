using System.Data;
using System.Windows.Forms;
using InventoryApplication.Core.Services;

namespace InventoryApplication
{
    public partial class Users : Form
    {
        private readonly IUserService _userService;
        private DataTable userDataTable = new DataTable("User");

        public Users()
        {
            InitializeComponent();
            _userService = new UserService();
            userDataTable.Columns.Add("UserID", typeof(int));
            userDataTable.Columns.Add("LoginName", typeof(string));
            userDataTable.Columns.Add("FirstName", typeof(string));
            userDataTable.Columns.Add("LastName", typeof(string));
        }

        private void clearFields()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtLoginName.Text = "";
            txtPassword.Text = "";
            txtUserID.Text = "";
            txtUserSearch.Text = "";
        }

        private async void loadUserDataFromDB()
        {
            userDataTable.Clear();
            var users = await _userService.GetUsersAsync();
            foreach (var user in users)
            {
                userDataTable.Rows.Add(user.UserID, user.LoginName, user.FirstName, user.LastName);
            }
            dataGridUser.DataSource = userDataTable;
        }

        private async void User_Load(object sender, EventArgs e)
        {
            loadUserDataFromDB();
        }

        private void btnRefreshUsers_Click(object sender, EventArgs e)
        {
            loadUserDataFromDB();
        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void dataGridUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridUser.SelectedRows.Count == 1)
            {
                txtUserID.Text = dataGridUser.SelectedCells[0].Value.ToString();
                txtLoginName.Text = dataGridUser.SelectedCells[1].Value.ToString();
                txtFirstName.Text = dataGridUser.SelectedCells[2].Value.ToString();
                txtLastName.Text = dataGridUser.SelectedCells[3].Value.ToString();
            }
            else
            {
                MessageBox.Show("Please select a row");
            }
        }

        private Boolean validateUser()
        {
            if (txtUserID.Text != "" && txtFirstName.Text != "" && txtLastName.Text != "" && txtLoginName.Text != "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private Boolean validateUserForCreate()
        {
            if (txtFirstName.Text != "" && txtLastName.Text != "" && txtLoginName.Text != "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private async void btnCreateNewUser_Click(object sender, EventArgs e)
        {
            if (validateUserForCreate() && txtPassword.Text != "")
            {
                try
                {
                    var response = await _userService.CreateUserAsync(txtLoginName.Text, txtPassword.Text, txtFirstName.Text, txtLastName.Text);
                    clearFields();
                    userDataTable.Clear();
                    loadUserDataFromDB();
                    MessageBox.Show(response);
                }
                catch
                {
                    MessageBox.Show("There was an error somewhere :(");
                }
            }
        }

        private async void btnUpdateUserInfo_Click(object sender, EventArgs e)
        {
            if (validateUser() && txtPassword.Text == "")
            {
                try
                {
                    await _userService.UpdateUserInfoAsync(
                        int.Parse(txtUserID.Text),
                        txtLoginName.Text,
                        txtFirstName.Text,
                        txtLastName.Text);
                    userDataTable.Clear();
                    loadUserDataFromDB();
                    MessageBox.Show("Successfully Updated User Info");
                }
                catch
                {
                    MessageBox.Show("ERROR");
                }
            }
            else
            {
                MessageBox.Show("Please fill all fields EXCEPT Password");
            }
        }

        private async void btnUpdateUserPassword_Click(object sender, EventArgs e)
        {
            if (validateUser() && txtPassword.Text != "")
            {
                try
                {
                    var response = await _userService.UpdateUserPasswordAsync(int.Parse(txtUserID.Text), txtPassword.Text);
                    clearFields();
                    MessageBox.Show(response);
                }
                catch
                {
                    MessageBox.Show("There was an error updating user password");
                }
            }
            else
            {
                MessageBox.Show("Please Fill In All Fields");
            }
        }

        private async void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (validateUser())
            {
                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this User?", "Warning", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    try
                    {
                        await _userService.DeleteUserAsync(int.Parse(txtUserID.Text));
                        userDataTable.Clear();
                        loadUserDataFromDB();
                        MessageBox.Show("Successfully Deleted User");
                    }
                    catch
                    {
                        MessageBox.Show("ERROR while deleting from User table");
                    }
                }
            }
            else
            {
                MessageBox.Show("Please Fill In All Fields");
            }
        }

        private void txtUserSearch_TextChanged(object sender, EventArgs e)
        {
            userDataTable.DefaultView.RowFilter = string.Format("LoginName LIKE '{0}%'", txtUserSearch.Text);
        }
    }
}