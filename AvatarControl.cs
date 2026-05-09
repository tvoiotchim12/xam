using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ChatClient;
using Microsoft.AspNetCore.SignalR.Client;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace xam
{
    public partial class AvatarControl : UserControl
    {
        private HubConnection _hubConnection;
        private byte[] _selectedAvatarData;
        public event Action AvatarChanged;

        public AvatarControl(HubConnection hubConnection)
        {
            InitializeComponent();
            _hubConnection = hubConnection;
            txtNickname.Text = CurrentUser.Nickname ?? CurrentUser.Username;
            if (CurrentUser.AvatarData != null)
            {
                byte[] decrypted = CryptoHelper.DecryptAvatar(CurrentUser.AvatarData, CurrentUser.Username);
                pbAvatar.Content = CryptoHelper.ByteArrayToImage(decrypted);
            }
        }

        public void LoadAvatar()
        {
            if (CurrentUser.AvatarData != null && CurrentUser.AvatarData.Length > 0)
            {
                try
                {
                    byte[] decrypted = CryptoHelper.DecryptAvatar(CurrentUser.AvatarData, CurrentUser.Username);
                    pbAvatar.Content = CryptoHelper.ByteArrayToImage(decrypted);
                }
                catch
                {
                    pbAvatar.Content = Properties.Resources.no_avatar;
                }
            }
        }

        private void pbAvatar_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                _selectedAvatarData = File.ReadAllBytes(openFile.FileName);
                pbAvatar.Content = Image.FromFile(openFile.FileName);
            }
        }

        private async void btnSaveChages_Click(object sender, EventArgs e)
        {
            if (_selectedAvatarData != null)
            {
                byte[] encrypted = CryptoHelper.EncryptAvatar(_selectedAvatarData, CurrentUser.Username);
                CurrentUser.AvatarData = encrypted;
                await _hubConnection.InvokeAsync("SetAvatar", CurrentUser.Username, encrypted);
            }
            string newName = txtNickname.Text?.Trim();
            if (!string.IsNullOrEmpty(newName) && newName != CurrentUser.Nickname)
            {
                CurrentUser.Nickname = newName;
                await _hubConnection.InvokeAsync("UpdateNickname", newName);
            }

            AvatarChanged?.Invoke();
            Form parent = this.FindForm();
            await Toast.ShowAsync(parent, "Изменения сохранены");
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            //TO DO
        }
    }
}