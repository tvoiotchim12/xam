namespace xam
{
    partial class main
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

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelMain = new CuoreUI.Controls.cuiPanel();
            this.cuiPanel4 = new CuoreUI.Controls.cuiPanel();
            this.CurrentChatAvatar = new CuoreUI.Controls.cuiPictureBox();
            this.cuiPanel2 = new CuoreUI.Controls.cuiPanel();
            this.chatPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SendBotton = new CuoreUI.Controls.cuiButton();
            this.Messenge = new CuoreUI.Controls.cuiTextBox();
            this.PinMediaButton = new CuoreUI.Controls.cuiButton();
            this.chatListPanel = new CuoreUI.Controls.cuiPanel();
            this.chatListBox1 = new CuoreUI.Controls.ChatListBox();
            this.cuiPanel3 = new CuoreUI.Controls.cuiPanel();
            this.flowChats = new System.Windows.Forms.FlowLayoutPanel();
            this.Search = new CuoreUI.Controls.cuiTextBox();
            this.SettingButton = new CuoreUI.Controls.cuiButton();
            this.panelTitleBar = new CuoreUI.Controls.cuiPanel();
            this.btnClose = new CuoreUI.Controls.cuiButton();
            this.btnMinimize = new CuoreUI.Controls.cuiButton();
            this.ChatName = new CuoreUI.Controls.cuiLabel();
            this.panelMain.SuspendLayout();
            this.cuiPanel4.SuspendLayout();
            this.cuiPanel2.SuspendLayout();
            this.chatListPanel.SuspendLayout();
            this.cuiPanel3.SuspendLayout();
            this.panelTitleBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.cuiPanel4);
            this.panelMain.Controls.Add(this.cuiPanel2);
            this.panelMain.Controls.Add(this.chatListPanel);
            this.panelMain.Controls.Add(this.cuiPanel3);
            this.panelMain.Location = new System.Drawing.Point(-2, 17);
            this.panelMain.Name = "panelMain";
            this.panelMain.OutlineThickness = 1F;
            this.panelMain.PanelColor = System.Drawing.Color.Transparent;
            this.panelMain.PanelOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panelMain.Rounding = new System.Windows.Forms.Padding(8);
            this.panelMain.Size = new System.Drawing.Size(1011, 596);
            this.panelMain.TabIndex = 5;
            // 
            // cuiPanel4
            // 
            this.cuiPanel4.BackColor = System.Drawing.Color.Transparent;
            this.cuiPanel4.Controls.Add(this.ChatName);
            this.cuiPanel4.Controls.Add(this.CurrentChatAvatar);
            this.cuiPanel4.Location = new System.Drawing.Point(253, 2);
            this.cuiPanel4.Name = "cuiPanel4";
            this.cuiPanel4.OutlineThickness = 1F;
            this.cuiPanel4.PanelColor = System.Drawing.Color.SlateBlue;
            this.cuiPanel4.PanelOutlineColor = System.Drawing.Color.MediumSlateBlue;
            this.cuiPanel4.Rounding = new System.Windows.Forms.Padding(8, 0, 0, 8);
            this.cuiPanel4.Size = new System.Drawing.Size(760, 46);
            this.cuiPanel4.TabIndex = 9;
            // 
            // CurrentChatAvatar
            // 
            this.CurrentChatAvatar.Content = null;
            this.CurrentChatAvatar.ImageTint = System.Drawing.Color.White;
            this.CurrentChatAvatar.Location = new System.Drawing.Point(20, 7);
            this.CurrentChatAvatar.Name = "CurrentChatAvatar";
            this.CurrentChatAvatar.OutlineThickness = 1F;
            this.CurrentChatAvatar.PanelOutlineColor = System.Drawing.Color.Empty;
            this.CurrentChatAvatar.Rotation = 0;
            this.CurrentChatAvatar.Rounding = new System.Windows.Forms.Padding(15);
            this.CurrentChatAvatar.Size = new System.Drawing.Size(32, 32);
            this.CurrentChatAvatar.TabIndex = 1;
            // 
            // cuiPanel2
            // 
            this.cuiPanel2.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.cuiPanel2.Controls.Add(this.chatPanel);
            this.cuiPanel2.Controls.Add(this.SendBotton);
            this.cuiPanel2.Controls.Add(this.Messenge);
            this.cuiPanel2.Controls.Add(this.PinMediaButton);
            this.cuiPanel2.Location = new System.Drawing.Point(253, 47);
            this.cuiPanel2.Name = "cuiPanel2";
            this.cuiPanel2.OutlineThickness = 1F;
            this.cuiPanel2.PanelColor = System.Drawing.Color.SlateBlue;
            this.cuiPanel2.PanelOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cuiPanel2.Rounding = new System.Windows.Forms.Padding(8, 8, 0, 8);
            this.cuiPanel2.Size = new System.Drawing.Size(757, 549);
            this.cuiPanel2.TabIndex = 7;
            // 
            // chatPanel
            // 
            this.chatPanel.AutoScroll = true;
            this.chatPanel.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.chatPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.chatPanel.Location = new System.Drawing.Point(0, -2);
            this.chatPanel.Name = "chatPanel";
            this.chatPanel.Size = new System.Drawing.Size(778, 512);
            this.chatPanel.TabIndex = 4;
            this.chatPanel.WrapContents = false;
            // 
            // SendBotton
            // 
            this.SendBotton.BackColor = System.Drawing.Color.SlateBlue;
            this.SendBotton.CheckButton = false;
            this.SendBotton.Checked = false;
            this.SendBotton.CheckedBackground = System.Drawing.Color.DarkSlateBlue;
            this.SendBotton.CheckedForeColor = System.Drawing.Color.DarkSlateBlue;
            this.SendBotton.CheckedImageTint = System.Drawing.Color.DarkSlateBlue;
            this.SendBotton.CheckedOutline = System.Drawing.Color.DarkSlateBlue;
            this.SendBotton.Content = "Your text here!";
            this.SendBotton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SendBotton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.SendBotton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.SendBotton.ForeColor = System.Drawing.Color.Black;
            this.SendBotton.HoverBackground = System.Drawing.Color.DarkSlateBlue;
            this.SendBotton.HoverForeColor = System.Drawing.Color.DimGray;
            this.SendBotton.HoverImageTint = System.Drawing.Color.DimGray;
            this.SendBotton.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.SendBotton.Image = null;
            this.SendBotton.ImageExpand = new System.Drawing.Point(0, 0);
            this.SendBotton.Location = new System.Drawing.Point(714, 513);
            this.SendBotton.Name = "SendBotton";
            this.SendBotton.NormalBackground = System.Drawing.Color.DarkSlateBlue;
            this.SendBotton.NormalForeColor = System.Drawing.Color.Black;
            this.SendBotton.NormalImageTint = System.Drawing.Color.Black;
            this.SendBotton.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.SendBotton.OutlineThickness = 1F;
            this.SendBotton.Padding = new System.Windows.Forms.Padding(12);
            this.SendBotton.PressedBackground = System.Drawing.Color.WhiteSmoke;
            this.SendBotton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.SendBotton.PressedImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.SendBotton.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.SendBotton.Rounding = new System.Windows.Forms.Padding(8);
            this.SendBotton.Size = new System.Drawing.Size(33, 31);
            this.SendBotton.TabIndex = 3;
            this.SendBotton.TextAlignment = System.Drawing.StringAlignment.Center;
            this.SendBotton.TextPadding = 12;
            this.SendBotton.TextSpacing = 2;
            this.SendBotton.Click += new System.EventHandler(this.SendBotton_Click_1);
            // 
            // Messenge
            // 
            this.Messenge.BackColor = System.Drawing.Color.Transparent;
            this.Messenge.BackgroundColor = System.Drawing.Color.DarkSlateBlue;
            this.Messenge.Content = "";
            this.Messenge.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Messenge.FocusBackgroundColor = System.Drawing.Color.DarkSlateBlue;
            this.Messenge.FocusImageTint = System.Drawing.Color.DarkSlateBlue;
            this.Messenge.FocusOutlineColor = System.Drawing.Color.DarkSlateBlue;
            this.Messenge.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Messenge.ForeColor = System.Drawing.Color.Gray;
            this.Messenge.Image = null;
            this.Messenge.ImageExpand = new System.Drawing.Point(0, 0);
            this.Messenge.ImageOffset = new System.Drawing.Point(0, 0);
            this.Messenge.Location = new System.Drawing.Point(59, 513);
            this.Messenge.Margin = new System.Windows.Forms.Padding(4);
            this.Messenge.Multiline = false;
            this.Messenge.Name = "Messenge";
            this.Messenge.NormalImageTint = System.Drawing.Color.White;
            this.Messenge.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.Messenge.Padding = new System.Windows.Forms.Padding(16, 7, 16, 0);
            this.Messenge.PasswordChar = false;
            this.Messenge.PlaceholderColor = System.Drawing.Color.LightGray;
            this.Messenge.PlaceholderText = "Написать...";
            this.Messenge.Rounding = new System.Windows.Forms.Padding(8);
            this.Messenge.Size = new System.Drawing.Size(648, 31);
            this.Messenge.TabIndex = 2;
            this.Messenge.TextOffset = new System.Drawing.Size(0, 0);
            this.Messenge.UnderlinedStyle = true;
            // 
            // PinMediaButton
            // 
            this.PinMediaButton.BackColor = System.Drawing.Color.SlateBlue;
            this.PinMediaButton.CheckButton = false;
            this.PinMediaButton.Checked = false;
            this.PinMediaButton.CheckedBackground = System.Drawing.Color.DarkSlateBlue;
            this.PinMediaButton.CheckedForeColor = System.Drawing.Color.DarkSlateBlue;
            this.PinMediaButton.CheckedImageTint = System.Drawing.Color.DarkSlateBlue;
            this.PinMediaButton.CheckedOutline = System.Drawing.Color.DarkSlateBlue;
            this.PinMediaButton.Content = "Your text here!";
            this.PinMediaButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PinMediaButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.PinMediaButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.PinMediaButton.ForeColor = System.Drawing.Color.Black;
            this.PinMediaButton.HoverBackground = System.Drawing.Color.DarkSlateBlue;
            this.PinMediaButton.HoverForeColor = System.Drawing.Color.DimGray;
            this.PinMediaButton.HoverImageTint = System.Drawing.Color.DimGray;
            this.PinMediaButton.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.PinMediaButton.Image = null;
            this.PinMediaButton.ImageExpand = new System.Drawing.Point(0, 0);
            this.PinMediaButton.Location = new System.Drawing.Point(20, 514);
            this.PinMediaButton.Name = "PinMediaButton";
            this.PinMediaButton.NormalBackground = System.Drawing.Color.DarkSlateBlue;
            this.PinMediaButton.NormalForeColor = System.Drawing.Color.Black;
            this.PinMediaButton.NormalImageTint = System.Drawing.Color.Black;
            this.PinMediaButton.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.PinMediaButton.OutlineThickness = 1F;
            this.PinMediaButton.Padding = new System.Windows.Forms.Padding(12);
            this.PinMediaButton.PressedBackground = System.Drawing.Color.WhiteSmoke;
            this.PinMediaButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.PinMediaButton.PressedImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.PinMediaButton.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.PinMediaButton.Rounding = new System.Windows.Forms.Padding(8);
            this.PinMediaButton.Size = new System.Drawing.Size(32, 30);
            this.PinMediaButton.TabIndex = 1;
            this.PinMediaButton.TextAlignment = System.Drawing.StringAlignment.Center;
            this.PinMediaButton.TextPadding = 12;
            this.PinMediaButton.TextSpacing = 2;
            this.PinMediaButton.Click += new System.EventHandler(this.PinMediaButton_Click_1);
            // 
            // chatListPanel
            // 
            this.chatListPanel.AutoScroll = true;
            this.chatListPanel.Controls.Add(this.chatListBox1);
            this.chatListPanel.Location = new System.Drawing.Point(0, 49);
            this.chatListPanel.Name = "chatListPanel";
            this.chatListPanel.OutlineThickness = 1F;
            this.chatListPanel.PanelColor = System.Drawing.Color.MediumSlateBlue;
            this.chatListPanel.PanelOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.chatListPanel.Rounding = new System.Windows.Forms.Padding(0);
            this.chatListPanel.Size = new System.Drawing.Size(257, 547);
            this.chatListPanel.TabIndex = 0;
            // 
            // chatListBox1
            // 
            this.chatListBox1.AvatarMember = "Avatar";
            this.chatListBox1.AvatarSize = 48;
            this.chatListBox1.BackColor = System.Drawing.Color.SlateBlue;
            this.chatListBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.chatListBox1.DisplayMember = "Name";
            this.chatListBox1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.chatListBox1.ForeColor = System.Drawing.Color.White;
            this.chatListBox1.FormattingEnabled = true;
            this.chatListBox1.HasUnreadMember = "HasUnreadMessages";
            this.chatListBox1.HoverItemColor = System.Drawing.Color.DarkSlateBlue;
            this.chatListBox1.IntegralHeight = false;
            this.chatListBox1.LastMessageMember = "LastMessage";
            this.chatListBox1.Location = new System.Drawing.Point(0, 0);
            this.chatListBox1.Name = "chatListBox1";
            this.chatListBox1.OnlineMember = "IsOnline";
            this.chatListBox1.SelectedItemColor = System.Drawing.Color.DarkSlateBlue;
            this.chatListBox1.Size = new System.Drawing.Size(253, 547);
            this.chatListBox1.TabIndex = 0;
            this.chatListBox1.TimeMember = "LastMessageTime";
            this.chatListBox1.UnreadBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.chatListBox1.UnreadCountMember = "UnreadCount";
            // 
            // cuiPanel3
            // 
            this.cuiPanel3.BackColor = System.Drawing.Color.Transparent;
            this.cuiPanel3.Controls.Add(this.flowChats);
            this.cuiPanel3.Controls.Add(this.Search);
            this.cuiPanel3.Controls.Add(this.SettingButton);
            this.cuiPanel3.Location = new System.Drawing.Point(0, 2);
            this.cuiPanel3.Name = "cuiPanel3";
            this.cuiPanel3.OutlineThickness = 1F;
            this.cuiPanel3.PanelColor = System.Drawing.Color.SlateBlue;
            this.cuiPanel3.PanelOutlineColor = System.Drawing.Color.DarkSlateBlue;
            this.cuiPanel3.Rounding = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.cuiPanel3.Size = new System.Drawing.Size(253, 47);
            this.cuiPanel3.TabIndex = 5;
            // 
            // flowChats
            // 
            this.flowChats.AutoSize = true;
            this.flowChats.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowChats.Location = new System.Drawing.Point(0, 45);
            this.flowChats.Name = "flowChats";
            this.flowChats.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.flowChats.Size = new System.Drawing.Size(253, 546);
            this.flowChats.TabIndex = 0;
            this.flowChats.WrapContents = false;
            // 
            // Search
            // 
            this.Search.BackColor = System.Drawing.Color.Transparent;
            this.Search.BackgroundColor = System.Drawing.Color.DarkSlateBlue;
            this.Search.Content = "";
            this.Search.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Search.FocusBackgroundColor = System.Drawing.Color.DarkSlateBlue;
            this.Search.FocusImageTint = System.Drawing.Color.DarkSlateBlue;
            this.Search.FocusOutlineColor = System.Drawing.Color.DarkSlateBlue;
            this.Search.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Search.ForeColor = System.Drawing.Color.Gray;
            this.Search.Image = null;
            this.Search.ImageExpand = new System.Drawing.Point(0, 0);
            this.Search.ImageOffset = new System.Drawing.Point(0, 0);
            this.Search.Location = new System.Drawing.Point(48, 11);
            this.Search.Margin = new System.Windows.Forms.Padding(4);
            this.Search.Multiline = false;
            this.Search.Name = "Search";
            this.Search.NormalImageTint = System.Drawing.Color.DarkSlateBlue;
            this.Search.OutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.Search.Padding = new System.Windows.Forms.Padding(16, 5, 16, 0);
            this.Search.PasswordChar = false;
            this.Search.PlaceholderColor = System.Drawing.Color.LightGray;
            this.Search.PlaceholderText = "Поиск";
            this.Search.Rounding = new System.Windows.Forms.Padding(8);
            this.Search.Size = new System.Drawing.Size(192, 27);
            this.Search.TabIndex = 1;
            this.Search.TextOffset = new System.Drawing.Size(0, 0);
            this.Search.UnderlinedStyle = true;
            // 
            // SettingButton
            // 
            this.SettingButton.BackColor = System.Drawing.Color.Transparent;
            this.SettingButton.CheckButton = false;
            this.SettingButton.Checked = false;
            this.SettingButton.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.SettingButton.CheckedForeColor = System.Drawing.Color.Transparent;
            this.SettingButton.CheckedImageTint = System.Drawing.Color.Transparent;
            this.SettingButton.CheckedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(106)))), ((int)(((byte)(0)))));
            this.SettingButton.Content = "";
            this.SettingButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SettingButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.SettingButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.SettingButton.ForeColor = System.Drawing.Color.Black;
            this.SettingButton.HoverBackground = System.Drawing.Color.Transparent;
            this.SettingButton.HoverForeColor = System.Drawing.Color.DimGray;
            this.SettingButton.HoverImageTint = System.Drawing.Color.DimGray;
            this.SettingButton.HoverOutline = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.SettingButton.Image = global::xam.Properties.Resources.setting;
            this.SettingButton.ImageExpand = new System.Drawing.Point(0, 0);
            this.SettingButton.Location = new System.Drawing.Point(10, 10);
            this.SettingButton.Name = "SettingButton";
            this.SettingButton.NormalBackground = System.Drawing.Color.Transparent;
            this.SettingButton.NormalForeColor = System.Drawing.Color.Black;
            this.SettingButton.NormalImageTint = System.Drawing.Color.Black;
            this.SettingButton.NormalOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.SettingButton.OutlineThickness = 1F;
            this.SettingButton.Padding = new System.Windows.Forms.Padding(12);
            this.SettingButton.PressedBackground = System.Drawing.Color.DarkSlateBlue;
            this.SettingButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.SettingButton.PressedImageTint = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.SettingButton.PressedOutline = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.SettingButton.Rounding = new System.Windows.Forms.Padding(8);
            this.SettingButton.Size = new System.Drawing.Size(31, 28);
            this.SettingButton.TabIndex = 0;
            this.SettingButton.TextAlignment = System.Drawing.StringAlignment.Center;
            this.SettingButton.TextPadding = 12;
            this.SettingButton.TextSpacing = 2;
            this.SettingButton.Click += new System.EventHandler(this.SettingButton_Click);
            // 
            // panelTitleBar
            // 
            this.panelTitleBar.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.panelTitleBar.Controls.Add(this.btnClose);
            this.panelTitleBar.Controls.Add(this.btnMinimize);
            this.panelTitleBar.Location = new System.Drawing.Point(-2, -1);
            this.panelTitleBar.Name = "panelTitleBar";
            this.panelTitleBar.OutlineThickness = 1F;
            this.panelTitleBar.PanelColor = System.Drawing.Color.DarkSlateBlue;
            this.panelTitleBar.PanelOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.panelTitleBar.Rounding = new System.Windows.Forms.Padding(8);
            this.panelTitleBar.Size = new System.Drawing.Size(1013, 24);
            this.panelTitleBar.TabIndex = 6;
            // 
            // btnClose
            // 
            this.btnClose.CheckButton = false;
            this.btnClose.Checked = false;
            this.btnClose.CheckedBackground = System.Drawing.Color.Transparent;
            this.btnClose.CheckedForeColor = System.Drawing.Color.Transparent;
            this.btnClose.CheckedImageTint = System.Drawing.Color.Transparent;
            this.btnClose.CheckedOutline = System.Drawing.Color.Transparent;
            this.btnClose.Content = "✕";
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClose.ForeColor = System.Drawing.Color.MediumSlateBlue;
            this.btnClose.HoverBackground = System.Drawing.Color.Transparent;
            this.btnClose.HoverForeColor = System.Drawing.Color.Transparent;
            this.btnClose.HoverImageTint = System.Drawing.Color.Transparent;
            this.btnClose.HoverOutline = System.Drawing.Color.Transparent;
            this.btnClose.Image = null;
            this.btnClose.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnClose.Location = new System.Drawing.Point(979, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.NormalBackground = System.Drawing.Color.Transparent;
            this.btnClose.NormalForeColor = System.Drawing.Color.MediumSlateBlue;
            this.btnClose.NormalImageTint = System.Drawing.Color.Black;
            this.btnClose.NormalOutline = System.Drawing.Color.Transparent;
            this.btnClose.OutlineThickness = 1F;
            this.btnClose.Padding = new System.Windows.Forms.Padding(12);
            this.btnClose.PressedBackground = System.Drawing.Color.Transparent;
            this.btnClose.PressedForeColor = System.Drawing.Color.BlueViolet;
            this.btnClose.PressedImageTint = System.Drawing.Color.BlueViolet;
            this.btnClose.PressedOutline = System.Drawing.Color.Transparent;
            this.btnClose.Rounding = new System.Windows.Forms.Padding(8);
            this.btnClose.Size = new System.Drawing.Size(28, 17);
            this.btnClose.TabIndex = 2;
            this.btnClose.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnClose.TextPadding = 12;
            this.btnClose.TextSpacing = 2;
            // 
            // btnMinimize
            // 
            this.btnMinimize.CheckButton = false;
            this.btnMinimize.Checked = false;
            this.btnMinimize.CheckedBackground = System.Drawing.Color.Transparent;
            this.btnMinimize.CheckedForeColor = System.Drawing.Color.Transparent;
            this.btnMinimize.CheckedImageTint = System.Drawing.Color.Transparent;
            this.btnMinimize.CheckedOutline = System.Drawing.Color.Transparent;
            this.btnMinimize.Content = "—";
            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinimize.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnMinimize.ForeColor = System.Drawing.Color.MediumSlateBlue;
            this.btnMinimize.HoverBackground = System.Drawing.Color.Transparent;
            this.btnMinimize.HoverForeColor = System.Drawing.Color.Transparent;
            this.btnMinimize.HoverImageTint = System.Drawing.Color.Transparent;
            this.btnMinimize.HoverOutline = System.Drawing.Color.Transparent;
            this.btnMinimize.Image = null;
            this.btnMinimize.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnMinimize.Location = new System.Drawing.Point(945, 0);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.NormalBackground = System.Drawing.Color.Transparent;
            this.btnMinimize.NormalForeColor = System.Drawing.Color.MediumSlateBlue;
            this.btnMinimize.NormalImageTint = System.Drawing.Color.Black;
            this.btnMinimize.NormalOutline = System.Drawing.Color.Transparent;
            this.btnMinimize.OutlineThickness = 1F;
            this.btnMinimize.Padding = new System.Windows.Forms.Padding(12);
            this.btnMinimize.PressedBackground = System.Drawing.Color.Transparent;
            this.btnMinimize.PressedForeColor = System.Drawing.Color.BlueViolet;
            this.btnMinimize.PressedImageTint = System.Drawing.Color.BlueViolet;
            this.btnMinimize.PressedOutline = System.Drawing.Color.Transparent;
            this.btnMinimize.Rounding = new System.Windows.Forms.Padding(8);
            this.btnMinimize.Size = new System.Drawing.Size(28, 21);
            this.btnMinimize.TabIndex = 1;
            this.btnMinimize.TextAlignment = System.Drawing.StringAlignment.Center;
            this.btnMinimize.TextPadding = 12;
            this.btnMinimize.TextSpacing = 2;
            // 
            // ChatName
            // 
            this.ChatName.Content = "Общий\\ чат";
            this.ChatName.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ChatName.ForeColor = System.Drawing.Color.White;
            this.ChatName.HorizontalAlignment = System.Drawing.StringAlignment.Near;
            this.ChatName.Location = new System.Drawing.Point(71, 7);
            this.ChatName.Name = "ChatName";
            this.ChatName.Size = new System.Drawing.Size(197, 30);
            this.ChatName.TabIndex = 2;
            this.ChatName.VerticalAlignment = System.Drawing.StringAlignment.Near;
            // 
            // main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 613);
            this.Controls.Add(this.panelTitleBar);
            this.Controls.Add(this.panelMain);
            this.Name = "main";
            this.Padding = new System.Windows.Forms.Padding(0, 30, 0, 0);
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.main_Load);
            this.panelMain.ResumeLayout(false);
            this.cuiPanel4.ResumeLayout(false);
            this.cuiPanel2.ResumeLayout(false);
            this.chatListPanel.ResumeLayout(false);
            this.cuiPanel3.ResumeLayout(false);
            this.cuiPanel3.PerformLayout();
            this.panelTitleBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private CuoreUI.Controls.cuiPanel panelMain;
        private CuoreUI.Controls.cuiPanel cuiPanel2;
        private System.Windows.Forms.FlowLayoutPanel chatPanel;
        private CuoreUI.Controls.cuiButton SendBotton;
        private CuoreUI.Controls.cuiTextBox Messenge;
        private CuoreUI.Controls.cuiButton PinMediaButton;
        private CuoreUI.Controls.cuiPanel cuiPanel3;
        private CuoreUI.Controls.cuiTextBox Search;
        private CuoreUI.Controls.cuiButton SettingButton;
        private CuoreUI.Controls.cuiPanel cuiPanel4;
        private System.Windows.Forms.FlowLayoutPanel flowChats;
        private CuoreUI.Controls.cuiPanel chatListPanel;
        private CuoreUI.Controls.ChatListBox chatListBox1;
        private CuoreUI.Controls.cuiPanel panelTitleBar;
        private CuoreUI.Controls.cuiButton btnClose;
        private CuoreUI.Controls.cuiButton btnMinimize;
        private CuoreUI.Controls.cuiPictureBox CurrentChatAvatar;
        private CuoreUI.Controls.cuiLabel ChatName;
    }
}

