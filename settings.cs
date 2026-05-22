using ChatClient;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace xam
{
    public partial class settings : Form
    {
        private HubConnection _hubConnection;
        private AvatarControl _avatarControl;
        private ConnectionControl _connectionControl;
        private AppearanceControl _appearanceControl;
        private Control _currentControl;
        public bool ConnectionSettingsChanged { get; private set; } = false;

        public settings(HubConnection hubConnection)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;

            panelTitleBar.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, 0xA1, 0x2, 0);
                }
            };

            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            btnClose.Click += (s, e) =>
            {
                var mainForm = Application.OpenForms["main"];
                mainForm?.Close();
            };

            _hubConnection = hubConnection;

            _avatarControl = new AvatarControl(hubConnection);
            _avatarControl.Location = new Point(0, 0);
            SettingPanel.Controls.Add(_avatarControl);

            _avatarControl.AvatarChanged += async () =>
            {
                var mainForm = (main)Application.OpenForms["main"];
                if (mainForm != null)
                {
                    await mainForm.SendAvatarKeyToContacts();
                }
            };

            _connectionControl = new ConnectionControl();
            _connectionControl.Location = new Point(0, 0);
            SettingPanel.Controls.Add(_connectionControl);
            _connectionControl.Visible = false;

            _connectionControl.SettingsSaved += () =>
            {
                ConnectionSettingsChanged = true;
                this.Close();
            };

            _appearanceControl = new AppearanceControl();
            _appearanceControl.Location = new Point(0, 0);
            SettingPanel.Controls.Add(_appearanceControl);
            _appearanceControl.Visible = false;
            
            SettingList.SelectedIndex = 0;
            _avatarControl.LoadAvatar();
        }

        private void settings_Load(object sender, EventArgs e)
        {
            if (ThemePalette.HasCustomTheme)
            {
                this.ApplyTheme();
            }

            if (!string.IsNullOrEmpty(Properties.Settings.Default.AppFontName))
            {
                ThemePalette.ApplyGlobalFont(Properties.Settings.Default.AppFontName, 9f);
            }
        }

        private void SettingList_SelectedIndexChanged(object sender, EventArgs e)
        {
            SettingPanel.SuspendLayout();
            if (_currentControl != null)
                _currentControl.Visible = false;

            switch (SettingList.SelectedIndex)
            {
                case 0:
                    if (_avatarControl != null)
                        _avatarControl.Visible = true;
                    _currentControl = _avatarControl;
                    break;
                case 1:
                    if (_connectionControl != null)
                        _connectionControl.Visible = true;
                    _currentControl = _connectionControl;
                    break;
                case 2:
                    if (_appearanceControl != null)
                        _appearanceControl.Visible = true;
                    _currentControl = _appearanceControl;
                    break;

            }
            if (_currentControl != null)
                _currentControl.Visible = true;
            SettingPanel.ResumeLayout();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wp, int lp);
    }
}