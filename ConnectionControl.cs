using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Net.Sockets;

namespace xam
{
    public partial class ConnectionControl : UserControl
    {
        public event Action SettingsSaved;
        public ConnectionControl()
        {
            InitializeComponent();
            LoadSettings();
        }

        private void LoadSettings()
        {
            AddresTextBox.Content = Properties.Settings.Default.ServerHost ?? "localhost";
            PortTextBox.Content = Properties.Settings.Default.ServerPort ?? "5001";
            HTTPSCheckSwitch.Checked = Properties.Settings.Default.CheckCertificate;
            ProxySwitch.Checked = Properties.Settings.Default.UseProxy;
            ProxyAdressTextBox.Content = Properties.Settings.Default.ProxyHost ?? "";
            ProxyPortTextBox.Content = Properties.Settings.Default.ProxyPort ?? "8080";
            ProxyLoginTextBox.Content = Properties.Settings.Default.ProxyUser ?? "";
            ProxyPasswordTextBox.Content = Properties.Settings.Default.ProxyPass ?? "";

            ToggleProxyFields(ProxySwitch.Checked);
        }

        private async void PingButton_Click(object sender, EventArgs e)
        {
            string host = AddresTextBox.Content?.Trim();
            string portStr = PortTextBox.Content?.Trim();

            if (string.IsNullOrEmpty(host) || !int.TryParse(portStr, out int port))
            {
                PingResult.Content = "Неверный адрес/порт";
                PingResult.ForeColor = Color.Red;
                return;
            }

            PingResult.Content = "Проверка...";
            PingResult.ForeColor = Color.Orange;
            var sw = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                using (var tcp = new TcpClient())
                {
                    var connectTask = tcp.ConnectAsync(host, port);
                    if (await Task.WhenAny(connectTask, Task.Delay(5000)) == connectTask)
                    {
                        sw.Stop();
                        PingResult.Content = $"{sw.ElapsedMilliseconds} мс";
                        PingResult.ForeColor = Color.LightGreen;
                    }
                    else
                    {
                        throw new TimeoutException();
                    }
                }
            }
            catch (Exception ex)
            {
                PingResult.Content = $"❌ {ex.GetType().Name}";
                PingResult.ForeColor = Color.Red;
            }
        }

        private async void btnSaveConnect_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AddresTextBox.Content) ||
                !int.TryParse(PortTextBox.Content, out _))
            {
                await Toast.ShowAsync(this.FindForm(), "Проверьте адрес и порт");
                return;
            }

            Properties.Settings.Default.ServerHost = AddresTextBox.Content?.Trim();
            Properties.Settings.Default.ServerPort = PortTextBox.Content?.Trim();
            Properties.Settings.Default.CheckCertificate = HTTPSCheckSwitch.Checked;
            Properties.Settings.Default.UseProxy = ProxySwitch.Checked;
            Properties.Settings.Default.ProxyHost = ProxyAdressTextBox.Content?.Trim();
            Properties.Settings.Default.ProxyPort = ProxyPortTextBox.Content?.Trim();
            Properties.Settings.Default.ProxyUser = ProxyLoginTextBox.Content?.Trim();
            Properties.Settings.Default.ProxyPass = ProxyPasswordTextBox.Content?.Trim();
            Properties.Settings.Default.Save();
            SettingsSaved?.Invoke();
            await Toast.ShowAsync(this.FindForm(), "Изменения сохранены");
        }

        private void ProxySwitch_CheckedChanged(object sender, EventArgs e)
        {
            ToggleProxyFields(ProxySwitch.Checked);
        }

        private void ToggleProxyFields(bool enabled)
        {
            ProxyAdressTextBox.Enabled = enabled;
            ProxyPortTextBox.Enabled = enabled;
            ProxyLoginTextBox.Enabled = enabled;
            ProxyPasswordTextBox.Enabled = enabled;
        }
    }
}