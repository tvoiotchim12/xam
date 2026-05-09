namespace xam
{
    partial class AvatarControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnSaveChages = new CuoreUI.Controls.cuiButton();
            this.txtNickname = new System.Windows.Forms.TextBox();
            this.ExitButton = new CuoreUI.Controls.cuiButton();
            this.pbAvatar = new CuoreUI.Controls.cuiPictureBox();
            this.SuspendLayout();
            // 
            // btnSaveChages
            // 
            this.btnSaveChages.CheckButton = false;
            this.btnSaveChages.Checked = false;
            this.btnSaveChages.CheckedBackground = System.Drawing.Color.DarkMagenta;
            this.btnSaveChages.CheckedForeColor = System.Drawing.Color.White;
            this.btnSaveChages.CheckedImageTint = System.Drawing.Color.White;
            this.btnSaveChages.CheckedOutline = System.Drawing.Color.DarkMagenta;
            this.btnSaveChages.Content = "Сохранить";
            this.btnSaveChages.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveChages.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnSaveChages.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveChages.ForeColor = System.Drawing.Color.White;
            this.btnSaveChages.HoverBackground = System.Drawing.Color.SlateBlue;
            this.btnSaveChages.HoverForeColor = System.Drawing.Color.White;
            this.btnSaveChages.HoverImageTint = System.Drawing.Color.DimGray;
            this.btnSaveChages.HoverOutline = System.Drawing.Color.SlateBlue;
            this.btnSaveChages.Image = null;
            this.btnSaveChages.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnSaveChages.Location = new System.Drawing.Point(303, 374);
            this.btnSaveChages.Name = "btnSaveChages";
            this.btnSaveChages.NormalBackground = System.Drawing.Color.SlateBlue;
            this.btnSaveChages.NormalForeColor = System.Drawing.Color.White;
            this.btnSaveChages.NormalImageTint = System.Drawing.Color.Black;
            this.btnSaveChages.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnSaveChages.OutlineThickness = 1F;
            this.btnSaveChages.Padding = new System.Windows.Forms.Padding(12);
            this.btnSaveChages.PressedBackground = System.Drawing.Color.DarkMagenta;
            this.btnSaveChages.PressedForeColor = System.Drawing.Color.White;
            this.btnSaveChages.PressedImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnSaveChages.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnSaveChages.Rounding = new System.Windows.Forms.Padding(8);
            this.btnSaveChages.Size = new System.Drawing.Size(153, 45);
            this.btnSaveChages.TabIndex = 11;
            this.btnSaveChages.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnSaveChages.TextPadding = 12;
            this.btnSaveChages.TextSpacing = 2;
            this.btnSaveChages.Click += new System.EventHandler(this.btnSaveChages_Click);
            // 
            // txtNickname
            // 
            this.txtNickname.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.txtNickname.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNickname.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtNickname.ForeColor = System.Drawing.Color.White;
            this.txtNickname.Location = new System.Drawing.Point(242, 306);
            this.txtNickname.Name = "txtNickname";
            this.txtNickname.Size = new System.Drawing.Size(278, 47);
            this.txtNickname.TabIndex = 13;
            this.txtNickname.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ExitButton
            // 
            this.ExitButton.BackColor = System.Drawing.Color.Transparent;
            this.ExitButton.CheckButton = false;
            this.ExitButton.Checked = false;
            this.ExitButton.CheckedBackground = System.Drawing.Color.Transparent;
            this.ExitButton.CheckedForeColor = System.Drawing.Color.Red;
            this.ExitButton.CheckedImageTint = System.Drawing.Color.White;
            this.ExitButton.CheckedOutline = System.Drawing.Color.Transparent;
            this.ExitButton.Content = "Выйти";
            this.ExitButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ExitButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ExitButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ExitButton.ForeColor = System.Drawing.Color.Red;
            this.ExitButton.HoverBackground = System.Drawing.Color.Transparent;
            this.ExitButton.HoverForeColor = System.Drawing.Color.Red;
            this.ExitButton.HoverImageTint = System.Drawing.Color.DimGray;
            this.ExitButton.HoverOutline = System.Drawing.Color.Transparent;
            this.ExitButton.Image = null;
            this.ExitButton.ImageExpand = new System.Drawing.Point(0, 0);
            this.ExitButton.Location = new System.Drawing.Point(327, 510);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.NormalBackground = System.Drawing.Color.Transparent;
            this.ExitButton.NormalForeColor = System.Drawing.Color.Red;
            this.ExitButton.NormalImageTint = System.Drawing.Color.Black;
            this.ExitButton.NormalOutline = System.Drawing.Color.Transparent;
            this.ExitButton.OutlineThickness = 1F;
            this.ExitButton.Padding = new System.Windows.Forms.Padding(12);
            this.ExitButton.PressedBackground = System.Drawing.Color.Red;
            this.ExitButton.PressedForeColor = System.Drawing.Color.White;
            this.ExitButton.PressedImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.ExitButton.PressedOutline = System.Drawing.Color.Transparent;
            this.ExitButton.Rounding = new System.Windows.Forms.Padding(8);
            this.ExitButton.Size = new System.Drawing.Size(111, 32);
            this.ExitButton.TabIndex = 14;
            this.ExitButton.TextAlignment = System.Drawing.StringAlignment.Center;
            this.ExitButton.TextPadding = 12;
            this.ExitButton.TextSpacing = 2;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // pbAvatar
            // 
            this.pbAvatar.Content = global::xam.Properties.Resources.no_avatar;
            this.pbAvatar.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.pbAvatar.ImageTint = System.Drawing.Color.White;
            this.pbAvatar.Location = new System.Drawing.Point(306, 120);
            this.pbAvatar.Name = "pbAvatar";
            this.pbAvatar.OutlineThickness = 1F;
            this.pbAvatar.PanelOutlineColor = System.Drawing.Color.Empty;
            this.pbAvatar.Rotation = 0;
            this.pbAvatar.Rounding = new System.Windows.Forms.Padding(75);
            this.pbAvatar.Size = new System.Drawing.Size(150, 150);
            this.pbAvatar.TabIndex = 9;
            this.pbAvatar.Click += new System.EventHandler(this.pbAvatar_Click);
            // 
            // AvatarControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.Controls.Add(this.ExitButton);
            this.Controls.Add(this.txtNickname);
            this.Controls.Add(this.btnSaveChages);
            this.Controls.Add(this.pbAvatar);
            this.Name = "AvatarControl";
            this.Size = new System.Drawing.Size(762, 545);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private CuoreUI.Controls.cuiButton btnSaveChages;
        private CuoreUI.Controls.cuiPictureBox pbAvatar;
        private System.Windows.Forms.TextBox txtNickname;
        private CuoreUI.Controls.cuiButton ExitButton;
    }
}
