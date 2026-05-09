using ChatClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xam
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }
        
        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Content) || string.IsNullOrWhiteSpace(txtPassword.Content))
            {
                lblError.Content = "Заполните все поля";
                lblError.Refresh();
                return;
            }
            CurrentUser.Id = 1;
            CurrentUser.Username = txtUsername.Content;
            CurrentUser.Nickname = txtUsername.Content;
            CurrentUser.IsLoggedIn = true;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            RegisterForm regForm = new RegisterForm();

            if (regForm.ShowDialog() == DialogResult.OK)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                this.Show();

            }

        }
    }
}
