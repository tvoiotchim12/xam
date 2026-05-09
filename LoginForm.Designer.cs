namespace xam
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtUsername = new CuoreUI.Controls.cuiTextBox();
            this.btnLogin = new CuoreUI.Controls.cuiButton();
            this.txtPassword = new CuoreUI.Controls.cuiTextBox();
            this.btnRegister = new CuoreUI.Controls.cuiButton();
            this.lblError = new CuoreUI.Controls.cuiLabel();
            this.SuspendLayout();
            // 
            // txtUsername
            // 
            this.txtUsername.BackgroundColor = System.Drawing.Color.White;
            this.txtUsername.Content = "";
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtUsername.FocusImageTint = System.Drawing.Color.White;
            this.txtUsername.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtUsername.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.ForeColor = System.Drawing.Color.Gray;
            this.txtUsername.Image = null;
            this.txtUsername.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtUsername.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtUsername.Location = new System.Drawing.Point(85, 190);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4);
            this.txtUsername.Multiline = false;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.NormalImageTint = System.Drawing.Color.White;
            this.txtUsername.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtUsername.Padding = new System.Windows.Forms.Padding(16, 14, 16, 0);
            this.txtUsername.PasswordChar = false;
            this.txtUsername.PlaceholderColor = System.Drawing.Color.LightGray;
            this.txtUsername.PlaceholderText = "Логин";
            this.txtUsername.Rounding = new System.Windows.Forms.Padding(8);
            this.txtUsername.Size = new System.Drawing.Size(266, 45);
            this.txtUsername.TabIndex = 0;
            this.txtUsername.TextOffset = new System.Drawing.Size(0, 0);
            this.txtUsername.UnderlinedStyle = true;
            // 
            // btnLogin
            // 
            this.btnLogin.CheckButton = false;
            this.btnLogin.Checked = false;
            this.btnLogin.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.btnLogin.CheckedForeColor = System.Drawing.Color.White;
            this.btnLogin.CheckedImageTint = System.Drawing.Color.White;
            this.btnLogin.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.btnLogin.Content = "Войти";
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnLogin.ForeColor = System.Drawing.Color.Black;
            this.btnLogin.HoverBackground = System.Drawing.Color.White;
            this.btnLogin.HoverForeColor = System.Drawing.Color.DimGray;
            this.btnLogin.HoverImageTint = System.Drawing.Color.DimGray;
            this.btnLogin.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnLogin.Image = null;
            this.btnLogin.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnLogin.Location = new System.Drawing.Point(244, 353);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.NormalBackground = System.Drawing.Color.White;
            this.btnLogin.NormalForeColor = System.Drawing.Color.Black;
            this.btnLogin.NormalImageTint = System.Drawing.Color.Black;
            this.btnLogin.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnLogin.OutlineThickness = 1F;
            this.btnLogin.Padding = new System.Windows.Forms.Padding(12);
            this.btnLogin.PressedBackground = System.Drawing.Color.WhiteSmoke;
            this.btnLogin.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnLogin.PressedImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnLogin.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnLogin.Rounding = new System.Windows.Forms.Padding(8);
            this.btnLogin.Size = new System.Drawing.Size(107, 45);
            this.btnLogin.TabIndex = 1;
            this.btnLogin.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnLogin.TextPadding = 12;
            this.btnLogin.TextSpacing = 2;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click_1);
            // 
            // txtPassword
            // 
            this.txtPassword.BackgroundColor = System.Drawing.Color.White;
            this.txtPassword.Content = "";
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtPassword.FocusImageTint = System.Drawing.Color.White;
            this.txtPassword.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtPassword.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.Gray;
            this.txtPassword.Image = null;
            this.txtPassword.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtPassword.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtPassword.Location = new System.Drawing.Point(85, 256);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Multiline = false;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.NormalImageTint = System.Drawing.Color.White;
            this.txtPassword.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtPassword.Padding = new System.Windows.Forms.Padding(16, 14, 16, 0);
            this.txtPassword.PasswordChar = true;
            this.txtPassword.PlaceholderColor = System.Drawing.Color.LightGray;
            this.txtPassword.PlaceholderText = "Пароль...";
            this.txtPassword.Rounding = new System.Windows.Forms.Padding(8);
            this.txtPassword.Size = new System.Drawing.Size(266, 45);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.TextOffset = new System.Drawing.Size(0, 0);
            this.txtPassword.UnderlinedStyle = true;
            // 
            // btnRegister
            // 
            this.btnRegister.CheckButton = false;
            this.btnRegister.Checked = false;
            this.btnRegister.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.btnRegister.CheckedForeColor = System.Drawing.Color.White;
            this.btnRegister.CheckedImageTint = System.Drawing.Color.White;
            this.btnRegister.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.btnRegister.Content = "Регистрация";
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnRegister.ForeColor = System.Drawing.Color.Black;
            this.btnRegister.HoverBackground = System.Drawing.Color.White;
            this.btnRegister.HoverForeColor = System.Drawing.Color.DimGray;
            this.btnRegister.HoverImageTint = System.Drawing.Color.DimGray;
            this.btnRegister.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnRegister.Image = null;
            this.btnRegister.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnRegister.Location = new System.Drawing.Point(85, 353);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.NormalBackground = System.Drawing.Color.White;
            this.btnRegister.NormalForeColor = System.Drawing.Color.Black;
            this.btnRegister.NormalImageTint = System.Drawing.Color.Black;
            this.btnRegister.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnRegister.OutlineThickness = 1F;
            this.btnRegister.Padding = new System.Windows.Forms.Padding(12);
            this.btnRegister.PressedBackground = System.Drawing.Color.WhiteSmoke;
            this.btnRegister.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnRegister.PressedImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnRegister.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnRegister.Rounding = new System.Windows.Forms.Padding(8);
            this.btnRegister.Size = new System.Drawing.Size(153, 45);
            this.btnRegister.TabIndex = 3;
            this.btnRegister.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnRegister.TextPadding = 12;
            this.btnRegister.TextSpacing = 2;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // lblError
            // 
            this.lblError.Content = "";
            this.lblError.Font = new System.Drawing.Font("Berlin Sans FB", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.HorizontalAlignment = System.Drawing.StringAlignment.Center;
            this.lblError.Location = new System.Drawing.Point(106, 308);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(210, 29);
            this.lblError.TabIndex = 4;
            this.lblError.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateBlue;
            this.ClientSize = new System.Drawing.Size(455, 450);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtUsername);
            this.Name = "LoginForm";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private CuoreUI.Controls.cuiTextBox txtUsername;
        private CuoreUI.Controls.cuiButton btnLogin;
        private CuoreUI.Controls.cuiTextBox txtPassword;
        private CuoreUI.Controls.cuiButton btnRegister;
        private CuoreUI.Controls.cuiLabel lblError;
    }
}