using ChatClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xam
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Content) ||
                string.IsNullOrWhiteSpace(txtPassword.Content) ||
                string.IsNullOrWhiteSpace(txtNickname.Content))
            {
                lblError.Content = "Заполните все поля";
                lblError.Refresh();
                return;
            }

            if (txtPassword.Content != txtPasswordConfirm.Content)
            {
                lblError.Content = "Пароли не совпадают";
                lblError.Refresh();
                return;
            }

            // ЗАГЛУШКА - потом заменим на запрос к серверу
            CurrentUser.Id = new Random().Next(1000, 9999);
            CurrentUser.Username = txtUsername.Content;
            CurrentUser.Nickname = txtNickname.Content;
            CurrentUser.IsLoggedIn = true;

            DialogResult = DialogResult.OK;
            Close();
        }
    }    
}
