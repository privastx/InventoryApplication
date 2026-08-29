using System.Windows.Forms;
using InventoryApplication.Core.Services;

namespace InventoryApplication
{
    public partial class Login : Form
    {
        private readonly IUserService _userService;
        private string responseMessage = string.Empty;

        public Login()
        {
            InitializeComponent();
            _userService = new UserService();
        }

        private async void btnSignIn_Click(object sender, EventArgs e)
        {
            if (txtLoginName.Text != "" && txtPassword.Text != "")
            {
                try
                {
                    responseMessage = await _userService.LoginAsync(txtLoginName.Text, txtPassword.Text);
                }
                catch
                {
                    responseMessage = "Connection error";
                }
            }
            else
            {
                MessageBox.Show("Please Fill In All Fields");
                return;
            }
            validateResponseMessage();
        }

        private void validateResponseMessage()
        {
            if (responseMessage == "Successful Login")
            {
                this.Hide();
                Dashboard dashboard = new Dashboard();
                dashboard.Closed += (s, args) => this.Close();
                dashboard.Show();
            }
        }
    }
}