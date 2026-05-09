namespace xam
{
    partial class RegisterForm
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
            this.lblError = new CuoreUI.Controls.cuiLabel();
            this.btnRegister = new CuoreUI.Controls.cuiButton();
            this.txtPassword = new CuoreUI.Controls.cuiTextBox();
            this.txtUsername = new CuoreUI.Controls.cuiTextBox();
            this.txtNickname = new CuoreUI.Controls.cuiTextBox();
            this.txtPasswordConfirm = new CuoreUI.Controls.cuiTextBox();
            this.SuspendLayout();
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Content = "";
            this.lblError.Font = new System.Drawing.Font("Berlin Sans FB", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.HorizontalAlignment = System.Drawing.StringAlignment.Center;
            this.lblError.Location = new System.Drawing.Point(87, 304);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(266, 29);
            this.lblError.TabIndex = 9;
            this.lblError.VerticalAlignment = System.Drawing.StringAlignment.Near;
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
            this.btnRegister.Location = new System.Drawing.Point(87, 353);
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
            this.btnRegister.Size = new System.Drawing.Size(266, 45);
            this.btnRegister.TabIndex = 8;
            this.btnRegister.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnRegister.TextPadding = 12;
            this.btnRegister.TextSpacing = 2;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click_1);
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
            this.txtPassword.Location = new System.Drawing.Point(87, 199);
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
            this.txtPassword.TabIndex = 7;
            this.txtPassword.TextOffset = new System.Drawing.Size(0, 0);
            this.txtPassword.UnderlinedStyle = true;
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
            this.txtUsername.Location = new System.Drawing.Point(87, 91);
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
            this.txtUsername.TabIndex = 5;
            this.txtUsername.TextOffset = new System.Drawing.Size(0, 0);
            this.txtUsername.UnderlinedStyle = true;
            // 
            // txtNickname
            // 
            this.txtNickname.BackgroundColor = System.Drawing.Color.White;
            this.txtNickname.Content = "";
            this.txtNickname.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNickname.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtNickname.FocusImageTint = System.Drawing.Color.White;
            this.txtNickname.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtNickname.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNickname.ForeColor = System.Drawing.Color.Gray;
            this.txtNickname.Image = null;
            this.txtNickname.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtNickname.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtNickname.Location = new System.Drawing.Point(87, 144);
            this.txtNickname.Margin = new System.Windows.Forms.Padding(4);
            this.txtNickname.Multiline = false;
            this.txtNickname.Name = "txtNickname";
            this.txtNickname.NormalImageTint = System.Drawing.Color.White;
            this.txtNickname.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtNickname.Padding = new System.Windows.Forms.Padding(16, 14, 16, 0);
            this.txtNickname.PasswordChar = false;
            this.txtNickname.PlaceholderColor = System.Drawing.Color.LightGray;
            this.txtNickname.PlaceholderText = "Имя";
            this.txtNickname.Rounding = new System.Windows.Forms.Padding(8);
            this.txtNickname.Size = new System.Drawing.Size(266, 45);
            this.txtNickname.TabIndex = 10;
            this.txtNickname.TextOffset = new System.Drawing.Size(0, 0);
            this.txtNickname.UnderlinedStyle = true;
            // 
            // txtPasswordConfirm
            // 
            this.txtPasswordConfirm.BackgroundColor = System.Drawing.Color.White;
            this.txtPasswordConfirm.Content = "";
            this.txtPasswordConfirm.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPasswordConfirm.FocusBackgroundColor = System.Drawing.Color.White;
            this.txtPasswordConfirm.FocusImageTint = System.Drawing.Color.White;
            this.txtPasswordConfirm.FocusOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.txtPasswordConfirm.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPasswordConfirm.ForeColor = System.Drawing.Color.Gray;
            this.txtPasswordConfirm.Image = null;
            this.txtPasswordConfirm.ImageExpand = new System.Drawing.Point(0, 0);
            this.txtPasswordConfirm.ImageOffset = new System.Drawing.Point(0, 0);
            this.txtPasswordConfirm.Location = new System.Drawing.Point(87, 252);
            this.txtPasswordConfirm.Margin = new System.Windows.Forms.Padding(4);
            this.txtPasswordConfirm.Multiline = false;
            this.txtPasswordConfirm.Name = "txtPasswordConfirm";
            this.txtPasswordConfirm.NormalImageTint = System.Drawing.Color.White;
            this.txtPasswordConfirm.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.txtPasswordConfirm.Padding = new System.Windows.Forms.Padding(16, 14, 16, 0);
            this.txtPasswordConfirm.PasswordChar = true;
            this.txtPasswordConfirm.PlaceholderColor = System.Drawing.Color.LightGray;
            this.txtPasswordConfirm.PlaceholderText = "Повторите пароль";
            this.txtPasswordConfirm.Rounding = new System.Windows.Forms.Padding(8);
            this.txtPasswordConfirm.Size = new System.Drawing.Size(266, 45);
            this.txtPasswordConfirm.TabIndex = 11;
            this.txtPasswordConfirm.TextOffset = new System.Drawing.Size(0, 0);
            this.txtPasswordConfirm.UnderlinedStyle = true;
            // 
            // RegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SlateBlue;
            this.ClientSize = new System.Drawing.Size(455, 450);
            this.Controls.Add(this.txtPasswordConfirm);
            this.Controls.Add(this.txtNickname);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.Name = "RegisterForm";
            this.Text = "RegisterForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CuoreUI.Controls.cuiLabel lblError;
        private CuoreUI.Controls.cuiButton btnRegister;
        private CuoreUI.Controls.cuiTextBox txtPassword;
        private CuoreUI.Controls.cuiTextBox txtUsername;
        private CuoreUI.Controls.cuiTextBox txtNickname;
        private CuoreUI.Controls.cuiTextBox txtPasswordConfirm;
    }
}