using System;
using System.Windows.Forms;

namespace ToyStoreApp
{
    public partial class LoginForm : Form
    {
        public dynamic CurrentUser { get; private set; }
        public bool IsGuest { get; private set; }

        public LoginForm() => InitializeComponent();

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = DbHelper.QueryFirst(@"
                SELECT u.*, r.RoleName 
                FROM Users u
                JOIN Roles r ON u.RoleID = r.RoleID
                WHERE u.Login = @Login AND u.Password = @Password",
                new { Login = login, Password = password });

            if (user != null)
            {
                CurrentUser = user;
                IsGuest = false;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuest_Click(object sender, EventArgs e)
        {
            IsGuest = true;
            CurrentUser = null;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}