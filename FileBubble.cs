using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChatClient;
using CuoreUI.Controls;
using Microsoft.AspNetCore.SignalR.Client;

namespace xam
{
    public class FileBubble : cuiPanel
    {
        private string _filePath;
        private int _fileId;
        private HubConnection _hubConnection;
        private string _roomId;
        private string _fullFileName;
        private bool _isDownloading = false;
        private List<byte[]> _chunks = new List<byte[]>();
        private int _totalChunks = 0;
        private Label _statusLabel;
        private Label _downloadLabel;

        public FileBubble(string sender, string fileName, long fileSize, DateTime time, bool isOwnMessage,
            int fileId = 0, HubConnection hubConnection = null, string roomId = "")
        {
            _fileId = fileId;
            _hubConnection = hubConnection;
            _roomId = roomId;
            _fullFileName = fileName;

            this.AutoSize = false;
            this.Padding = new Padding(8);
            this.Margin = new Padding(5);
            if (ThemePalette.HasCustomTheme)
            {
                this.PanelColor = isOwnMessage ? ThemePalette.OwnMessageColor : ThemePalette.OtherMessageColor;
            }
            else
            {
                this.PanelColor = isOwnMessage ? Color.SlateBlue : Color.MediumSlateBlue;
            }
            this.Rounding = new Padding(8, 8, 8, 8);
            this.Cursor = Cursors.Hand;

            int currentY = 6;

            // Иконка по типу файла
            Label icon = new Label
            {
                Text = GetFileIcon(fileName),
                Font = new Font("Segoe UI", 22f),
                Size = new Size(44, 44),
                Location = new Point(12, 12),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Имя файла (обрезанное для отображения)
            string displayName = fileName.Length > 25 ? fileName.Substring(0, 22) + "..." : fileName;
            Label nameLabel = new Label
            {
                Text = displayName,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(155, 22),
                Location = new Point(62, 12),
                BackColor = Color.Transparent
            };

            // Размер файла
            Label sizeLabel = new Label
            {
                Text = FormatSize(fileSize),
                ForeColor = Color.FromArgb(200, 200, 200),
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(62, 36),
                BackColor = Color.Transparent
            };

            // Время
            Label timeLabel = new Label
            {
                Text = time.ToString("HH:mm"),
                ForeColor = Color.FromArgb(180, 200, 200, 200),
                Font = new Font("Segoe UI", 7f, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(62, 54),
                BackColor = Color.Transparent
            };

            // Кнопка скачать/открыть
            _downloadLabel = new Label
            {
                Text = "💾",
                Font = new Font("Segoe UI", 14f),
                Size = new Size(30, 30),
                Location = new Point(this.Width - 40, 10),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            _downloadLabel.Click += async (s, e) => await StartDownload();

            // Статус
            _statusLabel = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(180, 255, 255, 255),
                Font = new Font("Segoe UI", 8f),
                AutoSize = false,
                Size = new Size(100, 18),
                Location = new Point(this.Width - 110, 55),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };

            this.Controls.Add(icon);
            this.Controls.Add(nameLabel);
            this.Controls.Add(sizeLabel);
            this.Controls.Add(timeLabel);
            this.Controls.Add(_statusLabel);
            this.Controls.Add(_downloadLabel);

            // Размеры
            int bubbleWidth = 280;
            int bubbleHeight = 85;

            this.Width = bubbleWidth;
            this.Height = bubbleHeight;

            // Клик по всей панели для скачивания
            this.Click += async (s, e) => await StartDownload();
            icon.Click += async (s, e) => await StartDownload();
            nameLabel.Click += async (s, e) => await StartDownload();
            sizeLabel.Click += async (s, e) => await StartDownload();
            timeLabel.Click += async (s, e) => await StartDownload();

            // Подписка на чанки
            if (_hubConnection != null && _fileId > 0)
            {
                _hubConnection.On<int, int, int, byte[]>("FileChunk", OnFileChunk);
            }
        }

        private async Task StartDownload()
        {
            if (_isDownloading) return;
            _isDownloading = true;
            _chunks.Clear();
            _totalChunks = 0;

            UpdateStatus("Скачивание...");

            try
            {
                await _hubConnection.InvokeAsync("DownloadFile", _fileId);
            }
            catch (Exception ex)
            {
                UpdateStatus("Ошибка");
                _isDownloading = false;
            }
        }

        private void OnFileChunk(int fileId, int chunkIndex, int totalChunks, byte[] data)
        {
            if (fileId != _fileId) return;

            if (this.InvokeRequired)
            {
                this.Invoke((Action)(() => OnFileChunk(fileId, chunkIndex, totalChunks, data)));
                return;
            }

            if (_totalChunks == 0)
                _totalChunks = totalChunks;

            while (_chunks.Count <= chunkIndex)
                _chunks.Add(null);
            _chunks[chunkIndex] = data;

            int percent = (int)((double)_chunks.Count / _totalChunks * 100);
            UpdateStatus($"{percent}%");

            if (_chunks.Count == _totalChunks && _chunks.TrueForAll(c => c != null))
            {
                SaveCompleteFile();
            }
        }

        private void SaveCompleteFile()
        {
            try
            {
                int totalSize = 0;
                foreach (var chunk in _chunks)
                    totalSize += chunk.Length;

                byte[] completeData = new byte[totalSize];
                int offset = 0;
                foreach (var chunk in _chunks)
                {
                    Array.Copy(chunk, 0, completeData, offset, chunk.Length);
                    offset += chunk.Length;
                }

                byte[] decryptedData = CryptoHelper.DecryptFile(completeData, _roomId);

                string tempPath = Path.Combine(Path.GetTempPath(), _fullFileName);
                File.WriteAllBytes(tempPath, decryptedData);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = tempPath,
                    UseShellExecute = true
                });

                UpdateStatus("Открыт ✓");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия файла: {ex.Message}");
            }

            _isDownloading = false;
            _chunks.Clear();
        }

        private void UpdateStatus(string text)
        {
            if (this.InvokeRequired)
            {
                this.Invoke((Action)(() => UpdateStatus(text)));
                return;
            }

            if (_statusLabel != null)
            {
                _statusLabel.Text = text;
            }
        }

        private string GetFileIcon(string fileName)
        {
            string ext = Path.GetExtension(fileName).ToLower();
            switch (ext)
            {
                case ".jpg": case ".jpeg": case ".png": case ".gif": case ".bmp": case ".webp": return "🖼️";
                case ".pdf": return "📕";
                case ".doc": case ".docx": return "📝";
                case ".ppt": case ".pptx": return "📊";
                case ".xls": case ".xlsx": return "📈";
                case ".txt": return "📄";
                case ".zip": case ".rar": case ".7z": return "📦";
                case ".mp3": case ".wav": case ".ogg": return "🎵";
                case ".mp4": case ".avi": case ".mkv": case ".mov": return "🎬";
                default: return "📎";
            }
        }

        private string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} Б";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} КБ";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} МБ";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} ГБ";
        }
    }
}