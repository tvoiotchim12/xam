namespace xam
{
    partial class ConnectionControl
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
            this.ConnectionPanel = new CuoreUI.Controls.cuiPanel();
            this.btnSaveConnect = new CuoreUI.Controls.cuiButton();
            this.ProxyPasswordTextBox = new CuoreUI.Controls.cuiTextBox();
            this.ProxyPasswordLabel = new CuoreUI.Controls.cuiLabel();
            this.ProxyLoginTextBox = new CuoreUI.Controls.cuiTextBox();
            this.ProxyLoginLabel = new CuoreUI.Controls.cuiLabel();
            this.ProxyPortTextBox = new CuoreUI.Controls.cuiTextBox();
            this.ProxyPortLabel = new CuoreUI.Controls.cuiLabel();
            this.ProxyAdressTextBox = new CuoreUI.Controls.cuiTextBox();
            this.ProxyAdressLabel = new CuoreUI.Controls.cuiLabel();
            this.ProxyLabel = new CuoreUI.Controls.cuiLabel();
            this.ProxyUseLabel = new CuoreUI.Controls.cuiLabel();
            this.ProxySwitch = new CuoreUI.Controls.cuiSwitch();
            this.HTTPSCheckLabel = new CuoreUI.Controls.cuiLabel();
            this.HTTPSCheckSwitch = new CuoreUI.Controls.cuiSwitch();
            this.PingResult = new CuoreUI.Controls.cuiLabel();
            this.PingButton = new CuoreUI.Controls.cuiButton();
            this.PortTextBox = new CuoreUI.Controls.cuiTextBox();
            this.AddresTextBox = new CuoreUI.Controls.cuiTextBox();
            this.PortLabel = new CuoreUI.Controls.cuiLabel();
            this.AddresLabel = new CuoreUI.Controls.cuiLabel();
            this.ConnectionPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // ConnectionPanel
            // 
            this.ConnectionPanel.Controls.Add(this.btnSaveConnect);
            this.ConnectionPanel.Controls.Add(this.ProxyPasswordTextBox);
            this.ConnectionPanel.Controls.Add(this.ProxyPasswordLabel);
            this.ConnectionPanel.Controls.Add(this.ProxyLoginTextBox);
            this.ConnectionPanel.Controls.Add(this.ProxyLoginLabel);
            this.ConnectionPanel.Controls.Add(this.ProxyPortTextBox);
            this.ConnectionPanel.Controls.Add(this.ProxyPortLabel);
            this.ConnectionPanel.Controls.Add(this.ProxyAdressTextBox);
            this.ConnectionPanel.Controls.Add(this.ProxyAdressLabel);
            this.ConnectionPanel.Controls.Add(this.ProxyLabel);
            this.ConnectionPanel.Controls.Add(this.ProxyUseLabel);
            this.ConnectionPanel.Controls.Add(this.ProxySwitch);
            this.ConnectionPanel.Controls.Add(this.HTTPSCheckLabel);
            this.ConnectionPanel.Controls.Add(this.HTTPSCheckSwitch);
            this.ConnectionPanel.Controls.Add(this.PingResult);
            this.ConnectionPanel.Controls.Add(this.PingButton);
            this.ConnectionPanel.Controls.Add(this.PortTextBox);
            this.ConnectionPanel.Controls.Add(this.AddresTextBox);
            this.ConnectionPanel.Controls.Add(this.PortLabel);
            this.ConnectionPanel.Controls.Add(this.AddresLabel);
            this.ConnectionPanel.Location = new System.Drawing.Point(3, 3);
            this.ConnectionPanel.Name = "ConnectionPanel";
            this.ConnectionPanel.OutlineThickness = 1F;
            this.ConnectionPanel.PanelColor = System.Drawing.Color.DarkSlateBlue;
            this.ConnectionPanel.PanelOutlineColor = System.Drawing.Color.Transparent;
            this.ConnectionPanel.Rounding = new System.Windows.Forms.Padding(8);
            this.ConnectionPanel.Size = new System.Drawing.Size(759, 539);
            this.ConnectionPanel.TabIndex = 0;
            // 
            // btnSaveConnect
            // 
            this.btnSaveConnect.CheckButton = false;
            this.btnSaveConnect.Checked = false;
            this.btnSaveConnect.CheckedBackground = System.Drawing.Color.DarkMagenta;
            this.btnSaveConnect.CheckedForeColor = System.Drawing.Color.White;
            this.btnSaveConnect.CheckedImageTint = System.Drawing.Color.White;
            this.btnSaveConnect.CheckedOutline = System.Drawing.Color.DarkMagenta;
            this.btnSaveConnect.Content = "Сохранить";
            this.btnSaveConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveConnect.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnSaveConnect.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveConnect.ForeColor = System.Drawing.Color.White;
            this.btnSaveConnect.HoverBackground = System.Drawing.Color.SlateBlue;
            this.btnSaveConnect.HoverForeColor = System.Drawing.Color.White;
            this.btnSaveConnect.HoverImageTint = System.Drawing.Color.DimGray;
            this.btnSaveConnect.HoverOutline = System.Drawing.Color.SlateBlue;
            this.btnSaveConnect.Image = null;
            this.btnSaveConnect.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnSaveConnect.Location = new System.Drawing.Point(303, 477);
            this.btnSaveConnect.Name = "btnSaveConnect";
            this.btnSaveConnect.NormalBackground = System.Drawing.Color.SlateBlue;
            this.btnSaveConnect.NormalForeColor = System.Drawing.Color.White;
            this.btnSaveConnect.NormalImageTint = System.Drawing.Color.Black;
            this.btnSaveConnect.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnSaveConnect.OutlineThickness = 1F;
            this.btnSaveConnect.Padding = new System.Windows.Forms.Padding(12);
            this.btnSaveConnect.PressedBackground = System.Drawing.Color.DarkMagenta;
            this.btnSaveConnect.PressedForeColor = System.Drawing.Color.White;
            this.btnSaveConnect.PressedImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.btnSaveConnect.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnSaveConnect.Rounding = new System.Windows.Forms.Padding(8);
            this.btnSaveConnect.Size = new System.Drawing.Size(153, 45);
            this.btnSaveConnect.TabIndex = 20;
            this.btnSaveConnect.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnSaveConnect.TextPadding = 12;
            this.btnSaveConnect.TextSpacing = 2;
            this.btnSaveConnect.Click += new System.EventHandler(this.btnSaveConnect_Click);
            // 
            // ProxyPasswordTextBox
            // 
            this.ProxyPasswordTextBox.BackgroundColor = System.Drawing.Color.SlateBlue;
            this.ProxyPasswordTextBox.Content = "";
            this.ProxyPasswordTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ProxyPasswordTextBox.FocusBackgroundColor = System.Drawing.Color.MediumPurple;
            this.ProxyPasswordTextBox.FocusImageTint = System.Drawing.Color.White;
            this.ProxyPasswordTextBox.FocusOutlineColor = System.Drawing.Color.Transparent;
            this.ProxyPasswordTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProxyPasswordTextBox.ForeColor = System.Drawing.Color.White;
            this.ProxyPasswordTextBox.Image = null;
            this.ProxyPasswordTextBox.ImageExpand = new System.Drawing.Point(0, 0);
            this.ProxyPasswordTextBox.ImageOffset = new System.Drawing.Point(0, 0);
            this.ProxyPasswordTextBox.Location = new System.Drawing.Point(242, 428);
            this.ProxyPasswordTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.ProxyPasswordTextBox.Multiline = false;
            this.ProxyPasswordTextBox.Name = "ProxyPasswordTextBox";
            this.ProxyPasswordTextBox.NormalImageTint = System.Drawing.Color.White;
            this.ProxyPasswordTextBox.OutlineColor = System.Drawing.Color.Transparent;
            this.ProxyPasswordTextBox.Padding = new System.Windows.Forms.Padding(20, 6, 20, 0);
            this.ProxyPasswordTextBox.PasswordChar = true;
            this.ProxyPasswordTextBox.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.ProxyPasswordTextBox.PlaceholderText = "Пароль (опционально)";
            this.ProxyPasswordTextBox.Rounding = new System.Windows.Forms.Padding(8);
            this.ProxyPasswordTextBox.Size = new System.Drawing.Size(350, 32);
            this.ProxyPasswordTextBox.TabIndex = 19;
            this.ProxyPasswordTextBox.TextOffset = new System.Drawing.Size(0, 0);
            this.ProxyPasswordTextBox.UnderlinedStyle = true;
            // 
            // ProxyPasswordLabel
            // 
            this.ProxyPasswordLabel.Content = "Пароль:";
            this.ProxyPasswordLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProxyPasswordLabel.ForeColor = System.Drawing.Color.White;
            this.ProxyPasswordLabel.HorizontalAlignment = System.Drawing.StringAlignment.Center;
            this.ProxyPasswordLabel.Location = new System.Drawing.Point(13, 428);
            this.ProxyPasswordLabel.Name = "ProxyPasswordLabel";
            this.ProxyPasswordLabel.Size = new System.Drawing.Size(222, 32);
            this.ProxyPasswordLabel.TabIndex = 18;
            this.ProxyPasswordLabel.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // ProxyLoginTextBox
            // 
            this.ProxyLoginTextBox.BackgroundColor = System.Drawing.Color.SlateBlue;
            this.ProxyLoginTextBox.Content = "";
            this.ProxyLoginTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ProxyLoginTextBox.FocusBackgroundColor = System.Drawing.Color.MediumPurple;
            this.ProxyLoginTextBox.FocusImageTint = System.Drawing.Color.White;
            this.ProxyLoginTextBox.FocusOutlineColor = System.Drawing.Color.Transparent;
            this.ProxyLoginTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProxyLoginTextBox.ForeColor = System.Drawing.Color.White;
            this.ProxyLoginTextBox.Image = null;
            this.ProxyLoginTextBox.ImageExpand = new System.Drawing.Point(0, 0);
            this.ProxyLoginTextBox.ImageOffset = new System.Drawing.Point(0, 0);
            this.ProxyLoginTextBox.Location = new System.Drawing.Point(242, 388);
            this.ProxyLoginTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.ProxyLoginTextBox.Multiline = false;
            this.ProxyLoginTextBox.Name = "ProxyLoginTextBox";
            this.ProxyLoginTextBox.NormalImageTint = System.Drawing.Color.White;
            this.ProxyLoginTextBox.OutlineColor = System.Drawing.Color.Transparent;
            this.ProxyLoginTextBox.Padding = new System.Windows.Forms.Padding(20, 6, 20, 0);
            this.ProxyLoginTextBox.PasswordChar = false;
            this.ProxyLoginTextBox.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.ProxyLoginTextBox.PlaceholderText = "Логин (опционально)";
            this.ProxyLoginTextBox.Rounding = new System.Windows.Forms.Padding(8);
            this.ProxyLoginTextBox.Size = new System.Drawing.Size(350, 32);
            this.ProxyLoginTextBox.TabIndex = 17;
            this.ProxyLoginTextBox.TextOffset = new System.Drawing.Size(0, 0);
            this.ProxyLoginTextBox.UnderlinedStyle = true;
            // 
            // ProxyLoginLabel
            // 
            this.ProxyLoginLabel.Content = "Логин:";
            this.ProxyLoginLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProxyLoginLabel.ForeColor = System.Drawing.Color.White;
            this.ProxyLoginLabel.HorizontalAlignment = System.Drawing.StringAlignment.Center;
            this.ProxyLoginLabel.Location = new System.Drawing.Point(13, 390);
            this.ProxyLoginLabel.Name = "ProxyLoginLabel";
            this.ProxyLoginLabel.Size = new System.Drawing.Size(222, 32);
            this.ProxyLoginLabel.TabIndex = 16;
            this.ProxyLoginLabel.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // ProxyPortTextBox
            // 
            this.ProxyPortTextBox.BackgroundColor = System.Drawing.Color.SlateBlue;
            this.ProxyPortTextBox.Content = "";
            this.ProxyPortTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ProxyPortTextBox.FocusBackgroundColor = System.Drawing.Color.MediumPurple;
            this.ProxyPortTextBox.FocusImageTint = System.Drawing.Color.White;
            this.ProxyPortTextBox.FocusOutlineColor = System.Drawing.Color.Transparent;
            this.ProxyPortTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProxyPortTextBox.ForeColor = System.Drawing.Color.White;
            this.ProxyPortTextBox.Image = null;
            this.ProxyPortTextBox.ImageExpand = new System.Drawing.Point(0, 0);
            this.ProxyPortTextBox.ImageOffset = new System.Drawing.Point(0, 0);
            this.ProxyPortTextBox.Location = new System.Drawing.Point(242, 348);
            this.ProxyPortTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.ProxyPortTextBox.Multiline = false;
            this.ProxyPortTextBox.Name = "ProxyPortTextBox";
            this.ProxyPortTextBox.NormalImageTint = System.Drawing.Color.White;
            this.ProxyPortTextBox.OutlineColor = System.Drawing.Color.Transparent;
            this.ProxyPortTextBox.Padding = new System.Windows.Forms.Padding(20, 6, 20, 0);
            this.ProxyPortTextBox.PasswordChar = false;
            this.ProxyPortTextBox.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.ProxyPortTextBox.PlaceholderText = "0000";
            this.ProxyPortTextBox.Rounding = new System.Windows.Forms.Padding(8);
            this.ProxyPortTextBox.Size = new System.Drawing.Size(350, 32);
            this.ProxyPortTextBox.TabIndex = 15;
            this.ProxyPortTextBox.TextOffset = new System.Drawing.Size(0, 0);
            this.ProxyPortTextBox.UnderlinedStyle = true;
            // 
            // ProxyPortLabel
            // 
            this.ProxyPortLabel.Content = "Порт:";
            this.ProxyPortLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProxyPortLabel.ForeColor = System.Drawing.Color.White;
            this.ProxyPortLabel.HorizontalAlignment = System.Drawing.StringAlignment.Center;
            this.ProxyPortLabel.Location = new System.Drawing.Point(13, 348);
            this.ProxyPortLabel.Name = "ProxyPortLabel";
            this.ProxyPortLabel.Size = new System.Drawing.Size(222, 32);
            this.ProxyPortLabel.TabIndex = 14;
            this.ProxyPortLabel.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // ProxyAdressTextBox
            // 
            this.ProxyAdressTextBox.BackgroundColor = System.Drawing.Color.SlateBlue;
            this.ProxyAdressTextBox.Content = "";
            this.ProxyAdressTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ProxyAdressTextBox.FocusBackgroundColor = System.Drawing.Color.MediumPurple;
            this.ProxyAdressTextBox.FocusImageTint = System.Drawing.Color.White;
            this.ProxyAdressTextBox.FocusOutlineColor = System.Drawing.Color.Transparent;
            this.ProxyAdressTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProxyAdressTextBox.ForeColor = System.Drawing.Color.White;
            this.ProxyAdressTextBox.Image = null;
            this.ProxyAdressTextBox.ImageExpand = new System.Drawing.Point(0, 0);
            this.ProxyAdressTextBox.ImageOffset = new System.Drawing.Point(0, 0);
            this.ProxyAdressTextBox.Location = new System.Drawing.Point(242, 306);
            this.ProxyAdressTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.ProxyAdressTextBox.Multiline = false;
            this.ProxyAdressTextBox.Name = "ProxyAdressTextBox";
            this.ProxyAdressTextBox.NormalImageTint = System.Drawing.Color.White;
            this.ProxyAdressTextBox.OutlineColor = System.Drawing.Color.Transparent;
            this.ProxyAdressTextBox.Padding = new System.Windows.Forms.Padding(20, 6, 20, 0);
            this.ProxyAdressTextBox.PasswordChar = false;
            this.ProxyAdressTextBox.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.ProxyAdressTextBox.PlaceholderText = "htttps://proxy";
            this.ProxyAdressTextBox.Rounding = new System.Windows.Forms.Padding(8);
            this.ProxyAdressTextBox.Size = new System.Drawing.Size(350, 32);
            this.ProxyAdressTextBox.TabIndex = 13;
            this.ProxyAdressTextBox.TextOffset = new System.Drawing.Size(0, 0);
            this.ProxyAdressTextBox.UnderlinedStyle = true;
            // 
            // ProxyAdressLabel
            // 
            this.ProxyAdressLabel.Content = "Адрес\\ подключения:";
            this.ProxyAdressLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProxyAdressLabel.ForeColor = System.Drawing.Color.White;
            this.ProxyAdressLabel.HorizontalAlignment = System.Drawing.StringAlignment.Center;
            this.ProxyAdressLabel.Location = new System.Drawing.Point(13, 306);
            this.ProxyAdressLabel.Name = "ProxyAdressLabel";
            this.ProxyAdressLabel.Size = new System.Drawing.Size(222, 32);
            this.ProxyAdressLabel.TabIndex = 12;
            this.ProxyAdressLabel.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // ProxyLabel
            // 
            this.ProxyLabel.Content = "Proxy\\ \\(HTTP\\):";
            this.ProxyLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProxyLabel.ForeColor = System.Drawing.Color.White;
            this.ProxyLabel.HorizontalAlignment = System.Drawing.StringAlignment.Near;
            this.ProxyLabel.Location = new System.Drawing.Point(13, 265);
            this.ProxyLabel.Name = "ProxyLabel";
            this.ProxyLabel.Size = new System.Drawing.Size(222, 35);
            this.ProxyLabel.TabIndex = 11;
            this.ProxyLabel.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // ProxyUseLabel
            // 
            this.ProxyUseLabel.Content = "Использовать\\ Proxy";
            this.ProxyUseLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ProxyUseLabel.ForeColor = System.Drawing.Color.White;
            this.ProxyUseLabel.HorizontalAlignment = System.Drawing.StringAlignment.Near;
            this.ProxyUseLabel.Location = new System.Drawing.Point(82, 222);
            this.ProxyUseLabel.Name = "ProxyUseLabel";
            this.ProxyUseLabel.Size = new System.Drawing.Size(328, 26);
            this.ProxyUseLabel.TabIndex = 10;
            this.ProxyUseLabel.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // ProxySwitch
            // 
            this.ProxySwitch.BackColor = System.Drawing.Color.Transparent;
            this.ProxySwitch.Checked = false;
            this.ProxySwitch.CheckedBackground = System.Drawing.Color.MediumPurple;
            this.ProxySwitch.CheckedForeground = System.Drawing.Color.White;
            this.ProxySwitch.CheckedOutlineColor = System.Drawing.Color.Empty;
            this.ProxySwitch.CheckedSymbolColor = System.Drawing.Color.MediumPurple;
            this.ProxySwitch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ProxySwitch.Location = new System.Drawing.Point(13, 222);
            this.ProxySwitch.MinimumSize = new System.Drawing.Size(12, 8);
            this.ProxySwitch.Name = "ProxySwitch";
            this.ProxySwitch.OutlineThickness = 1F;
            this.ProxySwitch.ShowSymbols = false;
            this.ProxySwitch.Size = new System.Drawing.Size(48, 26);
            this.ProxySwitch.TabIndex = 9;
            this.ProxySwitch.ThumbSizeModifier = new System.Drawing.Size(0, 0);
            this.ProxySwitch.UncheckedBackground = System.Drawing.Color.SlateBlue;
            this.ProxySwitch.UncheckedForeground = System.Drawing.Color.White;
            this.ProxySwitch.UncheckedOutlineColor = System.Drawing.Color.Empty;
            this.ProxySwitch.UncheckedSymbolColor = System.Drawing.Color.Gray;
            this.ProxySwitch.CheckedChanged += new System.EventHandler(this.ProxySwitch_CheckedChanged);
            // 
            // HTTPSCheckLabel
            // 
            this.HTTPSCheckLabel.Content = "Проверка\\ сертификата\\ \\(HTTPS\\)";
            this.HTTPSCheckLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HTTPSCheckLabel.ForeColor = System.Drawing.Color.White;
            this.HTTPSCheckLabel.HorizontalAlignment = System.Drawing.StringAlignment.Near;
            this.HTTPSCheckLabel.Location = new System.Drawing.Point(82, 171);
            this.HTTPSCheckLabel.Name = "HTTPSCheckLabel";
            this.HTTPSCheckLabel.Size = new System.Drawing.Size(328, 26);
            this.HTTPSCheckLabel.TabIndex = 8;
            this.HTTPSCheckLabel.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // HTTPSCheckSwitch
            // 
            this.HTTPSCheckSwitch.BackColor = System.Drawing.Color.Transparent;
            this.HTTPSCheckSwitch.Checked = false;
            this.HTTPSCheckSwitch.CheckedBackground = System.Drawing.Color.MediumPurple;
            this.HTTPSCheckSwitch.CheckedForeground = System.Drawing.Color.White;
            this.HTTPSCheckSwitch.CheckedOutlineColor = System.Drawing.Color.Empty;
            this.HTTPSCheckSwitch.CheckedSymbolColor = System.Drawing.Color.MediumPurple;
            this.HTTPSCheckSwitch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HTTPSCheckSwitch.Location = new System.Drawing.Point(13, 171);
            this.HTTPSCheckSwitch.MinimumSize = new System.Drawing.Size(12, 8);
            this.HTTPSCheckSwitch.Name = "HTTPSCheckSwitch";
            this.HTTPSCheckSwitch.OutlineThickness = 1F;
            this.HTTPSCheckSwitch.ShowSymbols = false;
            this.HTTPSCheckSwitch.Size = new System.Drawing.Size(48, 26);
            this.HTTPSCheckSwitch.TabIndex = 7;
            this.HTTPSCheckSwitch.ThumbSizeModifier = new System.Drawing.Size(0, 0);
            this.HTTPSCheckSwitch.UncheckedBackground = System.Drawing.Color.SlateBlue;
            this.HTTPSCheckSwitch.UncheckedForeground = System.Drawing.Color.White;
            this.HTTPSCheckSwitch.UncheckedOutlineColor = System.Drawing.Color.Empty;
            this.HTTPSCheckSwitch.UncheckedSymbolColor = System.Drawing.Color.Gray;
            // 
            // PingResult
            // 
            this.PingResult.Content = "";
            this.PingResult.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PingResult.ForeColor = System.Drawing.Color.White;
            this.PingResult.HorizontalAlignment = System.Drawing.StringAlignment.Center;
            this.PingResult.Location = new System.Drawing.Point(244, 116);
            this.PingResult.Name = "PingResult";
            this.PingResult.Size = new System.Drawing.Size(210, 27);
            this.PingResult.TabIndex = 6;
            this.PingResult.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // PingButton
            // 
            this.PingButton.CheckButton = false;
            this.PingButton.Checked = false;
            this.PingButton.CheckedBackground = System.Drawing.Color.MediumPurple;
            this.PingButton.CheckedForeColor = System.Drawing.Color.White;
            this.PingButton.CheckedImageTint = System.Drawing.Color.White;
            this.PingButton.CheckedOutline = System.Drawing.Color.MediumPurple;
            this.PingButton.Content = "Пинг";
            this.PingButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PingButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.PingButton.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PingButton.ForeColor = System.Drawing.Color.White;
            this.PingButton.HoverBackground = System.Drawing.Color.MediumPurple;
            this.PingButton.HoverForeColor = System.Drawing.Color.White;
            this.PingButton.HoverImageTint = System.Drawing.Color.DimGray;
            this.PingButton.HoverOutline = System.Drawing.Color.Transparent;
            this.PingButton.Image = null;
            this.PingButton.ImageExpand = new System.Drawing.Point(0, 0);
            this.PingButton.Location = new System.Drawing.Point(62, 109);
            this.PingButton.Name = "PingButton";
            this.PingButton.NormalBackground = System.Drawing.Color.SlateBlue;
            this.PingButton.NormalForeColor = System.Drawing.Color.White;
            this.PingButton.NormalImageTint = System.Drawing.Color.Black;
            this.PingButton.NormalOutline = System.Drawing.Color.Transparent;
            this.PingButton.OutlineThickness = 1F;
            this.PingButton.Padding = new System.Windows.Forms.Padding(12);
            this.PingButton.PressedBackground = System.Drawing.Color.DarkMagenta;
            this.PingButton.PressedForeColor = System.Drawing.Color.White;
            this.PingButton.PressedImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.PingButton.PressedOutline = System.Drawing.Color.Transparent;
            this.PingButton.Rounding = new System.Windows.Forms.Padding(8);
            this.PingButton.Size = new System.Drawing.Size(119, 41);
            this.PingButton.TabIndex = 5;
            this.PingButton.TextAlignment = System.Drawing.StringAlignment.Center;
            this.PingButton.TextPadding = 12;
            this.PingButton.TextSpacing = 2;
            this.PingButton.Click += new System.EventHandler(this.PingButton_Click);
            // 
            // PortTextBox
            // 
            this.PortTextBox.BackgroundColor = System.Drawing.Color.SlateBlue;
            this.PortTextBox.Content = "";
            this.PortTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.PortTextBox.FocusBackgroundColor = System.Drawing.Color.MediumPurple;
            this.PortTextBox.FocusImageTint = System.Drawing.Color.White;
            this.PortTextBox.FocusOutlineColor = System.Drawing.Color.Transparent;
            this.PortTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PortTextBox.ForeColor = System.Drawing.Color.White;
            this.PortTextBox.Image = null;
            this.PortTextBox.ImageExpand = new System.Drawing.Point(0, 0);
            this.PortTextBox.ImageOffset = new System.Drawing.Point(0, 0);
            this.PortTextBox.Location = new System.Drawing.Point(242, 55);
            this.PortTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.PortTextBox.Multiline = false;
            this.PortTextBox.Name = "PortTextBox";
            this.PortTextBox.NormalImageTint = System.Drawing.Color.White;
            this.PortTextBox.OutlineColor = System.Drawing.Color.Transparent;
            this.PortTextBox.Padding = new System.Windows.Forms.Padding(20, 6, 20, 0);
            this.PortTextBox.PasswordChar = false;
            this.PortTextBox.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.PortTextBox.PlaceholderText = "0000";
            this.PortTextBox.Rounding = new System.Windows.Forms.Padding(8);
            this.PortTextBox.Size = new System.Drawing.Size(350, 32);
            this.PortTextBox.TabIndex = 4;
            this.PortTextBox.TextOffset = new System.Drawing.Size(0, 0);
            this.PortTextBox.UnderlinedStyle = true;
            // 
            // AddresTextBox
            // 
            this.AddresTextBox.BackgroundColor = System.Drawing.Color.SlateBlue;
            this.AddresTextBox.Content = "";
            this.AddresTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.AddresTextBox.FocusBackgroundColor = System.Drawing.Color.MediumPurple;
            this.AddresTextBox.FocusImageTint = System.Drawing.Color.White;
            this.AddresTextBox.FocusOutlineColor = System.Drawing.Color.Transparent;
            this.AddresTextBox.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddresTextBox.ForeColor = System.Drawing.Color.White;
            this.AddresTextBox.Image = null;
            this.AddresTextBox.ImageExpand = new System.Drawing.Point(0, 0);
            this.AddresTextBox.ImageOffset = new System.Drawing.Point(0, 0);
            this.AddresTextBox.Location = new System.Drawing.Point(242, 15);
            this.AddresTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.AddresTextBox.Multiline = false;
            this.AddresTextBox.Name = "AddresTextBox";
            this.AddresTextBox.NormalImageTint = System.Drawing.Color.White;
            this.AddresTextBox.OutlineColor = System.Drawing.Color.Transparent;
            this.AddresTextBox.Padding = new System.Windows.Forms.Padding(20, 6, 20, 0);
            this.AddresTextBox.PasswordChar = false;
            this.AddresTextBox.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.AddresTextBox.PlaceholderText = "htttps://example";
            this.AddresTextBox.Rounding = new System.Windows.Forms.Padding(8);
            this.AddresTextBox.Size = new System.Drawing.Size(350, 32);
            this.AddresTextBox.TabIndex = 2;
            this.AddresTextBox.TextOffset = new System.Drawing.Size(0, 0);
            this.AddresTextBox.UnderlinedStyle = true;
            // 
            // PortLabel
            // 
            this.PortLabel.Content = "Порт:";
            this.PortLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PortLabel.ForeColor = System.Drawing.Color.White;
            this.PortLabel.HorizontalAlignment = System.Drawing.StringAlignment.Center;
            this.PortLabel.Location = new System.Drawing.Point(13, 56);
            this.PortLabel.Name = "PortLabel";
            this.PortLabel.Size = new System.Drawing.Size(222, 35);
            this.PortLabel.TabIndex = 1;
            this.PortLabel.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // AddresLabel
            // 
            this.AddresLabel.Content = "Адрес\\ подключения:";
            this.AddresLabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddresLabel.ForeColor = System.Drawing.Color.White;
            this.AddresLabel.HorizontalAlignment = System.Drawing.StringAlignment.Center;
            this.AddresLabel.Location = new System.Drawing.Point(13, 15);
            this.AddresLabel.Name = "AddresLabel";
            this.AddresLabel.Size = new System.Drawing.Size(222, 35);
            this.AddresLabel.TabIndex = 0;
            this.AddresLabel.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // ConnectionControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.Controls.Add(this.ConnectionPanel);
            this.Name = "ConnectionControl";
            this.Size = new System.Drawing.Size(762, 545);
            this.ConnectionPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CuoreUI.Controls.cuiPanel ConnectionPanel;
        private CuoreUI.Controls.cuiLabel AddresLabel;
        private CuoreUI.Controls.cuiLabel PortLabel;
        private CuoreUI.Controls.cuiTextBox AddresTextBox;
        private CuoreUI.Controls.cuiTextBox PortTextBox;
        private CuoreUI.Controls.cuiButton PingButton;
        private CuoreUI.Controls.cuiLabel PingResult;
        private CuoreUI.Controls.cuiSwitch HTTPSCheckSwitch;
        private CuoreUI.Controls.cuiLabel HTTPSCheckLabel;
        private CuoreUI.Controls.cuiLabel ProxyUseLabel;
        private CuoreUI.Controls.cuiSwitch ProxySwitch;
        private CuoreUI.Controls.cuiLabel ProxyAdressLabel;
        private CuoreUI.Controls.cuiLabel ProxyLabel;
        private CuoreUI.Controls.cuiLabel ProxyPortLabel;
        private CuoreUI.Controls.cuiTextBox ProxyAdressTextBox;
        private CuoreUI.Controls.cuiTextBox ProxyPortTextBox;
        private CuoreUI.Controls.cuiTextBox ProxyPasswordTextBox;
        private CuoreUI.Controls.cuiLabel ProxyPasswordLabel;
        private CuoreUI.Controls.cuiTextBox ProxyLoginTextBox;
        private CuoreUI.Controls.cuiLabel ProxyLoginLabel;
        private CuoreUI.Controls.cuiButton btnSaveConnect;
    }
}
