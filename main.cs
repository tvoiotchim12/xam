using ChatClient;
using CuoreUI.Controls;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.IO;
using System.Runtime.InteropServices;
using System.Linq;
using System.Net.Http;

namespace xam
{
    public partial class main : Form
    {
        private HubConnection hubConnection;
        private string currentRoomId = "general";
        private string currentRoomName = "Общий чат";
        private Point _lastLocation;
        private Size _lastSize;
        private System.Windows.Forms.Timer _searchTimer;
        private List<object> _searchResults = new List<object>();
        private List<ChatItem> _myChats = new List<ChatItem>();
        private bool _isReconnecting = false;


        public main()
        {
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
            btnClose.Click += (s, e) => this.Close();

            CryptoHelper.LoadKeysFromFile();

            this.Text = $"Мессенджер — {CurrentUser.DisplayName}";
            _searchTimer = new System.Windows.Forms.Timer();
            _searchTimer.Interval = 300;
            _searchTimer.Tick += SearchTimer_Tick;
            Search.ContentChanged += Search_TextChanged;
            chatListBox1.MouseDown += ChatList_MouseClick;
            Messenge.KeyPress += Messenge_KeyPress;
        }

        private void AddMessageToChat(string sender, string message, DateTime time, bool isOwn)
        {
            var bubble = new MessageBubble(sender, message, time, isOwn);

            var wrapper = new Panel
            {
                Width = chatPanel.Width - 30,
                Height = bubble.Height + 8,
                Margin = new Padding(4)
            };

            if (isOwn)
                bubble.Location = new Point(wrapper.Width - bubble.Width - 5, 4);
            else
                bubble.Location = new Point(5, 4);

            wrapper.Controls.Add(bubble);
            chatPanel.Controls.Add(wrapper);
            chatPanel.ScrollControlIntoView(wrapper);
        }

        private async void main_Load(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.HasCustomTheme)
            {
                int savedColor = Properties.Settings.Default.AppThemeColor;
                ThemePalette.SetDynamicTheme(Color.FromArgb(savedColor));
                this.ApplyTheme();
            }
            if (!string.IsNullOrEmpty(Properties.Settings.Default.AppFontName))
            {
                ThemePalette.ApplyGlobalFont(Properties.Settings.Default.AppFontName, 9f);
            }
            await ConnectToServer();
        }

        private async Task ConnectToServer()
        {
            string host = Properties.Settings.Default.ServerHost ?? "localhost";
            string port = Properties.Settings.Default.ServerPort ?? "5001";
            bool checkCert = Properties.Settings.Default.CheckCertificate;
            bool useProxy = Properties.Settings.Default.UseProxy;
            string proxyHost = Properties.Settings.Default.ProxyHost;
            string proxyPort = Properties.Settings.Default.ProxyPort;
            string proxyUser = Properties.Settings.Default.ProxyUser;
            string proxyPass = Properties.Settings.Default.ProxyPass;

            string serverUrl = $"https://{host}:{port}/chathub";

            hubConnection = new HubConnectionBuilder()
                .WithUrl(serverUrl, options =>
                {
                    options.HttpMessageHandlerFactory = handler =>
                    {
                        if (handler is HttpClientHandler clientHandler)
                        {
                            if (!checkCert)
                                clientHandler.ServerCertificateCustomValidationCallback =
                                    (sender, cert, chain, sslPolicyErrors) => true;
                            if (useProxy && !string.IsNullOrEmpty(proxyHost))
                            {
                                clientHandler.Proxy = new System.Net.WebProxy
                                {
                                    Address = new Uri($"http://{proxyHost}:{proxyPort}"),
                                    BypassProxyOnLocal = false,
                                    UseDefaultCredentials = false,
                                    Credentials = !string.IsNullOrEmpty(proxyUser)
                                        ? new System.Net.NetworkCredential(proxyUser, proxyPass)
                                        : null
                                };
                                clientHandler.UseProxy = true;
                            }
                        }
                        return handler;
                    };
                })
                .WithAutomaticReconnect()
                .Build();

            if (string.IsNullOrEmpty(CurrentUser.RSAPrivateKey))
            {
                if (File.Exists("rsa_keys.json"))
                {
                    var rsaKeys = Newtonsoft.Json.JsonConvert.DeserializeObject<RSAKeys>(File.ReadAllText("rsa_keys.json"));
                    CurrentUser.RSAPublicKey = rsaKeys.PublicKey;
                    CurrentUser.RSAPrivateKey = rsaKeys.PrivateKey;
                }
                else
                {
                    var (pub, priv) = CryptoHelper.GenerateRSAKeys();
                    CurrentUser.RSAPublicKey = pub;
                    CurrentUser.RSAPrivateKey = priv;
                    var keys = new RSAKeys { PublicKey = pub, PrivateKey = priv };
                    File.WriteAllText("rsa_keys.json", Newtonsoft.Json.JsonConvert.SerializeObject(keys));
                }
            }

            hubConnection.On<string, byte[]>("RoomKeyReceived", (roomId, encryptedAESKey) =>
            {
                if (CryptoHelper.HasKey(roomId)) return;

                try
                {
                    var (key, iv) = CryptoHelper.DecryptAESKeyWithRSA(encryptedAESKey, CurrentUser.RSAPrivateKey);
                    CryptoHelper.StoreRoomKey(roomId, new CryptoHelper.RoomKeys { Key = key, IV = iv });
                    Debug.WriteLine($"[RoomKeyReceived] Ключ получен для комнаты {roomId}");

                    if (roomId.StartsWith("avatar_"))
                    {
                        string userName = roomId.Replace("avatar_", "");
                        _ = hubConnection.InvokeAsync("GetAvatar", userName);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[RoomKeyReceived] Ошибка: {ex.Message}");
                }
            });

            hubConnection.On<string, string>("PublicKeyReceived", async (username, publicKey) =>
            {
                Debug.WriteLine($"[PublicKeyReceived] Получен publicKey для {username}");

                foreach (var chat in _myChats)
                {
                    if (chat.Username == username && CryptoHelper.HasKey(chat.RoomId))
                    {
                        Debug.WriteLine($"[PublicKeyReceived] Отправляем ключ шифрования ЧАТА для {username}, roomId={chat.RoomId}");
                        var keys = CryptoHelper.GetRoomKeys(chat.RoomId);
                        byte[] encryptedKey = CryptoHelper.EncryptAESKeyWithRSA(keys.Key, keys.IV, publicKey);
                        await hubConnection.InvokeAsync("SendEncryptedKey", username, chat.RoomId, encryptedKey);
                        break;
                    }
                }

                string avatarRoomId = $"avatar_{CurrentUser.Username}";
                Debug.WriteLine($"[PublicKeyReceived] Проверяем avatarRoomId={avatarRoomId}, HasKey={CryptoHelper.HasKey(avatarRoomId)}");
                if (CryptoHelper.HasKey(avatarRoomId))
                {
                    var keys = CryptoHelper.GetRoomKeys(avatarRoomId);
                    byte[] encryptedKey = CryptoHelper.EncryptAESKeyWithRSA(keys.Key, keys.IV, publicKey);
                    await hubConnection.InvokeAsync("SendEncryptedKey", username, avatarRoomId, encryptedKey);
                    Debug.WriteLine($"[PublicKeyReceived] Отправлен ключ аватарки для {username}");
                }
            });

            hubConnection.On<string, string, string, DateTime>("ReceiveRoomMessage", (roomId, senderName, encryptedMsg, sentAt) =>
            {
                this.Invoke((Action)(() =>
                {
                    DateTime mskTime = sentAt.ToLocalTime();
                    if (roomId == currentRoomId)
                    {
                        string decrypted = CryptoHelper.DecryptFromRoom(encryptedMsg, roomId);
                        bool isOwn = senderName == CurrentUser.Username;
                        AddMessageToChat(senderName, decrypted, mskTime, isOwn);
                    }

                    foreach (var chat in _myChats)
                    {
                        if (chat.RoomId == roomId)
                        {
                            string decrypted = CryptoHelper.DecryptFromRoom(encryptedMsg, roomId);
                            string preview = senderName == CurrentUser.Username ? "Вы: " : "";
                            preview += decrypted;
                            if (preview.Length > 30) preview = preview.Substring(0, 30) + "...";
                            chat.LastMessage = preview;
                            chat.LastMessageTime = mskTime;
                            break;
                        }
                    }
                    ShowMyChats();
                }));
            });

            hubConnection.On<string, string>("NicknameUpdated", (username, newNickname) =>
            {
                this.Invoke((Action)(() =>
                {
                    foreach (var chat in _myChats)
                    {
                        if (chat.Username == username)
                        {
                            chat.DisplayName = newNickname;
                            chat.RoomName = newNickname; 
                            Debug.WriteLine($"[NicknameUpdated] {username} -> {newNickname}");
                            break;
                        }
                    }
                    ShowMyChats();
                }));
            });

            hubConnection.On<List<object>>("SearchResults", (results) =>
            {
                var users = new List<UserInfo>();
                foreach (var item in results)
                {
                    if (item is System.Text.Json.JsonElement jsonElement)
                    {
                        var user = new UserInfo
                        {
                            Id = jsonElement.GetProperty("id").GetInt32(),
                            Username = jsonElement.GetProperty("username").GetString(),
                            Nickname = jsonElement.GetProperty("nickname").GetString(),
                            IsOnline = jsonElement.GetProperty("isOnline").GetBoolean(),
                            LastSeen = DateTime.TryParse(jsonElement.GetProperty("lastSeen").GetString(), out var dt) ? dt : DateTime.Now
                        };
                        users.Add(user);
                    }
                }
                OnSearchResults(users);
            });

            hubConnection.On<string, string, string, bool>("PrivateChatCreated", OnPrivateChatCreated);

            hubConnection.On<List<object>>("UserChatsList", (chats) =>
            {
                this.Invoke((Action)(async () =>
                {
                    foreach (var item in chats)
                    {
                        if (item is System.Text.Json.JsonElement json)
                        {
                            string id = json.GetProperty("id").GetString();
                            string name = json.GetProperty("name").GetString();
                            bool isGroup = json.GetProperty("isGroup").GetBoolean();

                            DateTime lastTime = DateTime.Now;
                            if (json.TryGetProperty("lastMessageTime", out var timeProp))
                                DateTime.TryParse(timeProp.GetString(), out lastTime);

                            string otherUsername = null;
                            if (json.TryGetProperty("otherUsername", out var uProp) && uProp.ValueKind == System.Text.Json.JsonValueKind.String)
                                otherUsername = uProp.GetString();

                            if (!_myChats.Any(c => c.RoomId == id))
                            {
                                var chatItem = new ChatItem
                                {
                                    RoomId = id,
                                    RoomName = name,
                                    DisplayName = name,
                                    Username = otherUsername, 
                                    IsGroup = isGroup,
                                    LastMessageTime = lastTime
                                };
                                _myChats.Add(chatItem);
                                Debug.WriteLine($"[UserChatsList] Добавлен чат: RoomId={id}, RoomName={name}, Username={otherUsername}, IsGroup={isGroup}");
                            }
                        }
                    }
                    ShowMyChats();
                    foreach (var chat in _myChats.ToList())
                    {
                        string usernameToRequest = chat.Username ?? chat.RoomName;
                        if (!string.IsNullOrEmpty(usernameToRequest))
                        {
                            Debug.WriteLine($"[UserChatsList] Запрос аватарки для {usernameToRequest}");
                            await hubConnection.InvokeAsync("GetAvatar", usernameToRequest);
                        }
                    }

                    string myAvatarRoomId = $"avatar_{CurrentUser.Username}";
                    if (CryptoHelper.HasKey(myAvatarRoomId))
                    {
                        foreach (var chat in _myChats)
                        {
                            if (!chat.IsGroup && !string.IsNullOrEmpty(chat.Username))
                            {
                                Debug.WriteLine($"[UserChatsList] Запрос publicKey для {chat.Username}");
                                _ = hubConnection.InvokeAsync("GetPublicKey", chat.Username);
                            }
                        }
                    }
                }));
            });

            hubConnection.On<string, string, string, string, long, int, DateTime>("ReceiveFileInfo",
                (roomId, senderName, fileName, contentType, fileSize, fileId, sentAt) =>
                {
                    this.Invoke((Action)(() =>
                    {
                        if (roomId == currentRoomId)
                            AddFileToChat(senderName, fileName, fileSize, sentAt.AddHours(3), senderName == CurrentUser.Username, fileId);
                    }));
                });

            hubConnection.On<string, byte[]>("AvatarUpdated", (username, encryptedData) =>
            {
                this.Invoke((Action)(() =>
                {
                    foreach (var chat in _myChats)

                        if (chat.Username == username || (chat.Username == null && chat.RoomName == username))
                        {
                            chat.AvatarData = encryptedData;
                            break;
                        }
                    ShowMyChats();
                }));
            });

            hubConnection.On<string, byte[]>("AvatarReceived", (username, encryptedData) =>
            {
                this.Invoke((Action)(() =>
                {
                    foreach (var chat in _myChats)
                        if (chat.Username == username || (chat.Username == null && chat.RoomName == username))
                        {
                            chat.AvatarData = encryptedData;
                            Debug.WriteLine($"[AvatarReceived] Аватарка получена для {username}");
                            break;
                        }
                    foreach (var item in _searchResults)
                        if (item is SearchResultItem sri && sri.UserData?.Username == username) { sri.AvatarData = encryptedData; break; }

                    if (username == CurrentUser.Username)
                    {
                        CurrentUser.AvatarData = encryptedData;
                    }
                    if (string.IsNullOrEmpty(Search.Content)) ShowMyChats();
                    else { var s = chatListBox1.DataSource; chatListBox1.DataSource = null; chatListBox1.DataSource = s; }

                    if (currentRoomName == username)
                    {
                        var cc = _myChats.Find(c => c.Username == username || (c.Username == null && c.RoomName == username));
                        if (cc?.Avatar != null) CurrentChatAvatar.Content = cc.Avatar;
                    }
                }));
            });

            try
            {
                await hubConnection.StartAsync();
                await hubConnection.InvokeAsync("Register", CurrentUser.Username, CurrentUser.RSAPublicKey);
                _ = hubConnection.InvokeAsync("GetAvatar", CurrentUser.Username);
                await hubConnection.InvokeAsync("JoinRoom", "general");

                _myChats.Add(new ChatItem { RoomId = "general", RoomName = "Общий чат", IsGroup = true });
                ShowMyChats();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}");
            }
        }

        public void RefreshChatBubbles()
        {
            if (chatPanel == null) return;
            foreach (Control wrapper in chatPanel.Controls)
            {
                foreach (Control ctrl in wrapper.Controls)
                {
                    if (ctrl is CuoreUI.Controls.cuiPanel bubble)
                    {
                        bool isOwn = bubble.Location.X > (chatPanel.Width / 2);

                        bubble.PanelColor = isOwn
                            ? ThemePalette.OwnMessageColor
                            : ThemePalette.OtherMessageColor;
                    }
                }
            }
            chatPanel.Refresh();
        }

        private async void SendBotton_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Messenge.Content)) return;

            string plainMessage = Messenge.Content;

            Debug.WriteLine($"========== ОТПРАВКА СООБЩЕНИЯ ==========");
            Debug.WriteLine($"Исходное сообщение: '{plainMessage}'");
            Debug.WriteLine($"Текущая комната: {currentRoomId}");
            Debug.WriteLine($"Наличие ключа: {CryptoHelper.HasKey(currentRoomId)}");

            string encrypted = CryptoHelper.EncryptForRoom(plainMessage, currentRoomId);

            Debug.WriteLine($"Зашифрованное сообщение: '{encrypted}'");

            if (plainMessage == encrypted)
            {
                Debug.WriteLine($"⚠️ ВНИМАНИЕ! Сообщение НЕ зашифровано!");
                MessageBox.Show(
                    "Внимание! Сообщение не зашифровано!\n\n" +
                    "Возможно, ключ для этого чата отсутствует.\n" +
                    "Сообщение будет отправлено в открытом виде.",
                    "Предупреждение безопасности",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                Debug.WriteLine($"✅ Сообщение УСПЕШНО зашифровано!");
            }

            try
            {
                await hubConnection.InvokeAsync("SendMessageToRoom", currentRoomId, CurrentUser.Username, encrypted);
                Debug.WriteLine($"✅ Сообщение отправлено на сервер");
                Messenge.Content = "";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Ошибка отправки: {ex.Message}");
                MessageBox.Show($"Ошибка отправки: {ex.Message}");
            }

            Debug.WriteLine($"=========================================");
        }

        private async void SearchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            string query = Search.Content?.Trim() ?? "";
            if (string.IsNullOrEmpty(query) || query.Length < 2) { ShowMyChats(); return; }
            try { await hubConnection.InvokeAsync("SearchUsers", query); } catch { }
        }

        public async Task ReconnectAsync()
        {
            if (_isReconnecting) return; 
            _isReconnecting = true;

            try
            {
                if (hubConnection != null)
                {
                    if (hubConnection.State != HubConnectionState.Disconnected)
                        await hubConnection.StopAsync();

                    await hubConnection.DisposeAsync();
                    hubConnection = null; 
                }
                _myChats.Clear();
                chatPanel.Controls.Clear();
                currentRoomId = "general";
                currentRoomName = "Общий чат";
                ChatName.Content = "Общий чат";
                CurrentChatAvatar.Content = Properties.Resources.no_avatar;
                ShowMyChats();
                await ConnectToServer();

                await Toast.ShowAsync(this, "Переподключено");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка переподключения: {ex.Message}", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _isReconnecting = false;
            }
        }

        private void SettingButton_Click(object sender, EventArgs e)
        {
            var settingsForm = new settings(hubConnection);

            settingsForm.FormClosed += async (s, args) =>
            {
                if (settingsForm.ConnectionSettingsChanged)
                {
                    await ReconnectAsync();
                }
            };

            WindowManager.SwitchForms(this, settingsForm);
        }

        private void AddFileToChat(string sender, string fileName, long fileSize, DateTime time, bool isOwn, int fileId = 0)
        {
            var fileBubble = new FileBubble(sender, fileName, fileSize, time, isOwn, fileId, hubConnection, currentRoomId);
            var wrapper = new Panel { Width = chatPanel.Width - 30, Height = fileBubble.Height + 8, Margin = new Padding(4) };
            fileBubble.Location = isOwn ? new Point(wrapper.Width - fileBubble.Width - 5, 4) : new Point(5, 4);
            wrapper.Controls.Add(fileBubble);
            chatPanel.Controls.Add(wrapper);
            chatPanel.ScrollControlIntoView(wrapper);
        }

        private void ShowMyChats()
        {
            chatListBox1.DataSource = null;
            chatListBox1.DataSource = _myChats;
            chatListBox1.DisplayMember = "Name";
            chatListBox1.LastMessageMember = "LastMessage";
            chatListBox1.TimeMember = "LastMessageTime";
            chatListBox1.OnlineMember = "IsOnline";
            chatListBox1.AvatarMember = "Avatar";
        }

        private void OnSearchResults(List<UserInfo> results)
        {
            this.Invoke((Action)(() =>
            {
                var combinedResults = new List<object>();
                string query = Search.Content?.Trim().ToLower() ?? "";
                foreach (var chat in _myChats)
                    if (string.IsNullOrEmpty(query) || chat.RoomName.ToLower().Contains(query))
                        combinedResults.Add(chat);

                foreach (var user in results)
                {
                    if (user.Username == CurrentUser.Username) continue;
                    bool hasChat = _myChats.Any(c => c.Username == user.Username);
                    if (!hasChat)
                        combinedResults.Add(new SearchResultItem { Type = "user", UserData = user, DisplayText = $"➕ {user.Nickname ?? user.Username} (@{user.Username}) {(user.IsOnline ? "🟢" : "")}" });
                }
                _searchResults = combinedResults;
                chatListBox1.DataSource = null;
                chatListBox1.DataSource = combinedResults;
                foreach (var user in results)
                    if (user.Username != CurrentUser.Username)
                        _ = hubConnection.InvokeAsync("GetAvatar", user.Username);
            }));
        }

        private void Messenge_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; SendBotton_Click_1(sender, e); }
        }

        private void OnPrivateChatCreated(string roomId, string username, string nickname, bool isCreator)
        {
            Debug.WriteLine($"[OnPrivateChatCreated] roomId={roomId}, username={username}, isCreator={isCreator}");

            this.Invoke((Action)(() =>
            {
                foreach (var chat in _myChats)
                {
                    if (chat.RoomId == roomId)
                    {
                        Search.Content = "";
                        ShowMyChats();
                        return;
                    }
                }

                if (isCreator && !CryptoHelper.HasKey(roomId))
                {
                    var keys = CryptoHelper.GenerateRoomKey();
                    CryptoHelper.StoreRoomKey(roomId, keys);
                    Debug.WriteLine($"[OnPrivateChatCreated] Ключ создан для {roomId}");
                }

                _myChats.Add(new ChatItem
                {
                    RoomId = roomId,
                    RoomName = nickname ?? username,
                    DisplayName = nickname ?? username,
                    Username = username, 
                    IsGroup = false
                });

                Search.Content = "";
                ShowMyChats();

                _ = hubConnection.InvokeAsync("GetAvatar", username);
                _ = hubConnection.InvokeAsync("GetPublicKey", username);
            }));
        }

        public async Task SendAvatarKeyToContacts()
        {
            string myAvatarRoomId = $"avatar_{CurrentUser.Username}";
            if (CryptoHelper.HasKey(myAvatarRoomId))
            {
                foreach (var chat in _myChats)
                {
                    if (!chat.IsGroup && !string.IsNullOrEmpty(chat.Username))
                    {
                        _ = hubConnection.InvokeAsync("GetPublicKey", chat.Username);
                    }
                }
            }
        }

        private async Task SendFileAsync(string filePath)
        {
            try
            {
                string fileName = Path.GetFileName(filePath);
                string contentType = GetContentType(filePath);
                long fileSize = new FileInfo(filePath).Length;
                byte[] fileData = File.ReadAllBytes(filePath);
                byte[] encryptedData = CryptoHelper.EncryptFile(fileData, currentRoomId);
                int chunkSize = 256 * 1024;
                int totalChunks = (int)Math.Ceiling((double)encryptedData.Length / chunkSize);
                int fileId = await hubConnection.InvokeAsync<int>("StartFileUpload", currentRoomId, CurrentUser.Username, fileName, contentType, fileSize, totalChunks);
                if (fileId <= 0) { MessageBox.Show("Ошибка: сервер не выделил ID для файла"); return; }
                for (int i = 0; i < totalChunks; i++)
                {
                    int offset = i * chunkSize;
                    int size = Math.Min(chunkSize, encryptedData.Length - offset);
                    byte[] chunk = new byte[size];
                    Array.Copy(encryptedData, offset, chunk, 0, size);
                    await hubConnection.InvokeAsync("UploadFileChunk", fileId, i, totalChunks, chunk);
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка отправки файла: {ex.Message}"); }
        }

        private string GetContentType(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();
            switch (ext)
            {
                case ".jpg": case ".jpeg": return "image/jpeg";
                case ".png": return "image/png";
                case ".gif": return "image/gif";
                case ".bmp": return "image/bmp";
                case ".webp": return "image/webp";
                case ".pdf": return "application/pdf";
                case ".doc": case ".docx": return "application/msword";
                case ".xls": case ".xlsx": return "application/excel";
                case ".ppt": case ".pptx": return "application/powerpoint";
                case ".txt": return "text/plain";
                case ".zip": case ".rar": case ".7z": return "application/zip";
                case ".mp3": case ".wav": case ".ogg": case ".flac": return "audio/mpeg";
                case ".mp4": case ".avi": case ".mkv": case ".mov": case ".webm": return "video/mp4";
                default: return "application/octet-stream";
            }
        }

        private async Task StartChatWithUser(UserInfo user)
        {
            try
            {
                await hubConnection.InvokeAsync("CreatePrivateChat", user.Id, CurrentUser.Username);
            }
            catch { MessageBox.Show("Ошибка создания чата"); }
        }

        private async void ChatList_MouseClick(object sender, MouseEventArgs e)
        {
            int index = chatListBox1.IndexFromPoint(e.Location);
            if (index == ListBox.NoMatches) return;

            object item = chatListBox1.Items[index];
            string itemName = item.ToString();

            foreach (var chat in _myChats)
            {
                if (itemName == chat.DisplayText || itemName == chat.RoomName)
                {
                    if (!string.IsNullOrEmpty(currentRoomId))
                        await hubConnection.InvokeAsync("LeaveRoom", currentRoomId);
                    currentRoomId = chat.RoomId;
                    currentRoomName = chat.RoomName;
                    ChatName.Content = chat.RoomName;
                    chatPanel.Controls.Clear();
                    CurrentChatAvatar.Content = chat.Avatar;
                    await hubConnection.InvokeAsync("JoinRoom", chat.RoomId);
                    return;
                }
            }

            if (item is CuoreUI.Controls.ChatListBox.ChatItem chatBoxItem && chatBoxItem.Tag is SearchResultItem sri)
                await StartChatWithUser(sri.UserData);
        }

        private void Search_TextChanged(object sender, EventArgs e) { _searchTimer.Stop(); _searchTimer.Start(); }

        private void PinMediaButton_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog { Filter = "Все файлы|*.*|Изображения|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Документы|*.pdf;*.doc;*.docx;*.txt", Title = "Выберите файл" };
            if (openFile.ShowDialog() == DialogResult.OK) _ = SendFileAsync(openFile.FileName);
        }

        private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (hubConnection != null) { await hubConnection.StopAsync(); await hubConnection.DisposeAsync(); }
        }

        public class SearchResultItem
        {
            public string Type { get; set; }
            public UserInfo UserData { get; set; }
            public string DisplayText { get; set; }
            public string Name => DisplayText;
            public byte[] AvatarData { get; set; }
            public Image Avatar
            {
                get
                {
                    if (AvatarData != null && AvatarData.Length > 0)
                    {
                        try { return CryptoHelper.ByteArrayToImage(CryptoHelper.DecryptAvatar(AvatarData, UserData?.Username ?? "")); } catch { }
                    }
                    return Properties.Resources.no_avatar;
                }
            }
            public override string ToString() => DisplayText;
        }

        public class UserInfo
        {
            public int Id { get; set; }
            public string Username { get; set; }
            public string Nickname { get; set; }
            public bool IsOnline { get; set; }
            public DateTime LastSeen { get; set; }
        }

        public class ChatItem
        {
            public string RoomId { get; set; }
            public string RoomName { get; set; }
            public string Username { get; set; } 
            public bool IsGroup { get; set; } = true;
            public string Name => DisplayName ?? RoomName;
            public string LastMessage { get; set; } = "";
            public string DisplayName { get; set; }
            public DateTime LastMessageTime { get; set; } = DateTime.Now;
            public bool HasUnreadMessages { get; set; } = false;
            public int UnreadCount { get; set; } = 0;
            public bool IsOnline { get; set; } = false;
            public byte[] AvatarData { get; set; }
            public Image Avatar
            {
                get
                {
                    if (AvatarData != null && AvatarData.Length > 0)
                    {
                        try
                        {
                            string decryptTarget = IsGroup ? RoomName : Username;
                            return CryptoHelper.ByteArrayToImage(CryptoHelper.DecryptAvatar(AvatarData, decryptTarget));
                        }
                        catch (Exception ex) { Debug.WriteLine($"[Avatar] ERROR: {ex.Message}"); }
                    }
                    return Properties.Resources.no_avatar;
                }
            }
            public override string ToString() => IsGroup ? $"👥 {RoomName}" : $"👤 {RoomName}";
            public string DisplayText => ToString();
        }

        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern int SendMessage(IntPtr hWnd, int msg, int wp, int lp);
    }
}