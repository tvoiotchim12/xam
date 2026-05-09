using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace CuoreUI.Controls
{
    public class ChatListBox : ListBox
    {
        // === ВНУТРЕННИЙ КЛАСС ДЛЯ ЭЛЕМЕНТОВ ЧАТА ===
        public class ChatItem
        {
            private string name = "";
            private string lastMessage = "";
            private Image avatar = null;
            private DateTime lastMessageTime = DateTime.Now;
            private bool hasUnreadMessages = false;
            private int unreadCount = 0;
            public object Tag { get; set; }

            public string Name
            {
                get => name;
                set => name = value ?? "";
            }

            public string LastMessage
            {
                get => lastMessage;
                set => lastMessage = value ?? "";
            }

            public Image Avatar
            {
                get => avatar;
                set => avatar = value;
            }

            public DateTime LastMessageTime
            {
                get => lastMessageTime;
                set => lastMessageTime = value;
            }

            public bool HasUnreadMessages
            {
                get => hasUnreadMessages;
                set => hasUnreadMessages = value;
            }

            public int UnreadCount
            {
                get => unreadCount;
                set => unreadCount = Math.Max(0, value);
            }

            public bool IsOnline { get; set; } = false;

            public ChatItem() { }

            public ChatItem(string name, string lastMessage = "", Image avatar = null, DateTime? lastMessageTime = null)
            {
                this.name = name;
                this.lastMessage = lastMessage;
                this.avatar = avatar;
                this.lastMessageTime = lastMessageTime ?? DateTime.Now;
            }

            public override string ToString() => name;
        }

        // === ПОЛЯ КЛАССА ===
        private int avatarSize = 48;
        private Color selectedItemColor = Color.FromArgb(45, 45, 48);
        private Color hoverItemColor = Color.FromArgb(60, 60, 65);
        private Color unreadBackColor = Color.FromArgb(0, 120, 215);
        private Color onlineIndicatorColor = Color.FromArgb(76, 217, 100);
        private int hoverIndex = -1;

        // === ПОЛЯ ДЛЯ DATA SOURCE ===
        private object dataSource;
        private string displayMember = "Name";
        private string lastMessageMember = "LastMessage";
        private string avatarMember = "Avatar";
        private string timeMember = "LastMessageTime";
        private string unreadCountMember = "UnreadCount";
        private string hasUnreadMember = "HasUnreadMessages";
        private string onlineMember = "IsOnline";

        // === КОНСТРУКТОР ===
        public ChatListBox()
        {
            DrawMode = DrawMode.OwnerDrawVariable;
            BackColor = Color.FromArgb(32, 32, 35);
            ForeColor = Color.White;
            BorderStyle = BorderStyle.None;
            DoubleBuffered = true;
            IntegralHeight = false;

            MouseMove += ChatListBox_MouseMove;
            MouseLeave += ChatListBox_MouseLeave;
        }

        // === СВОЙСТВА ВНЕШНЕГО ВИДА ===
        public int AvatarSize
        {
            get => avatarSize;
            set
            {
                if (value > 0 && value != avatarSize)
                {
                    avatarSize = value;
                    Invalidate();
                }
            }
        }

        public Color SelectedItemColor
        {
            get => selectedItemColor;
            set { selectedItemColor = value; Invalidate(); }
        }

        public Color HoverItemColor
        {
            get => hoverItemColor;
            set { hoverItemColor = value; Invalidate(); }
        }

        public Color UnreadBackColor
        {
            get => unreadBackColor;
            set { unreadBackColor = value; Invalidate(); }
        }

        // === СВОЙСТВА DATA SOURCE ===
        [Category("Данные")]
        public object DataSource
        {
            get => dataSource;
            set
            {
                if (dataSource != value)
                {
                    dataSource = value;
                    RefreshItems();
                }
            }
        }

        [Category("Данные")]
        public string DisplayMember
        {
            get => displayMember;
            set
            {
                displayMember = value;
                if (dataSource != null) RefreshItems();
            }
        }

        [Category("Данные")]
        public string LastMessageMember
        {
            get => lastMessageMember;
            set
            {
                lastMessageMember = value;
                if (dataSource != null) RefreshItems();
            }
        }

        [Category("Данные")]
        public string AvatarMember
        {
            get => avatarMember;
            set
            {
                avatarMember = value;
                if (dataSource != null) RefreshItems();
            }
        }

        [Category("Данные")]
        public string TimeMember
        {
            get => timeMember;
            set
            {
                timeMember = value;
                if (dataSource != null) RefreshItems();
            }
        }

        [Category("Данные")]
        public string UnreadCountMember
        {
            get => unreadCountMember;
            set
            {
                unreadCountMember = value;
                if (dataSource != null) RefreshItems();
            }
        }

        [Category("Данные")]
        public string HasUnreadMember
        {
            get => hasUnreadMember;
            set
            {
                hasUnreadMember = value;
                if (dataSource != null) RefreshItems();
            }
        }

        [Category("Данные")]
        public string OnlineMember
        {
            get => onlineMember;
            set
            {
                onlineMember = value;
                if (dataSource != null) RefreshItems();
            }
        }

        // === МЕТОДЫ ДЛЯ DATA SOURCE ===
        private void RefreshItems()
        {
            Items.Clear();

            if (dataSource == null) return;

            try
            {
                IEnumerable enumerable = GetEnumerableFromDataSource();
                if (enumerable != null)
                {
                    foreach (object item in enumerable)
                    {
                        ChatItem chatItem = ConvertToChatItem(item);
                        Items.Add(chatItem);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            }

            Invalidate();
        }

        private IEnumerable GetEnumerableFromDataSource()
        {
            if (dataSource is IEnumerable enumerable)
                return enumerable;

            if (dataSource is IListSource listSource)
                return listSource.GetList();

            return null;
        }

        private ChatItem ConvertToChatItem(object sourceObject)
        {
            var chatItem = new ChatItem();
            chatItem.Tag = sourceObject;  // ← ДОБАВИТЬ

            chatItem.Name = GetPropertyValue(sourceObject, displayMember)?.ToString() ?? "";
            chatItem.LastMessage = GetPropertyValue(sourceObject, lastMessageMember)?.ToString() ?? "";

            PropertyInfo avatarProp = sourceObject.GetType().GetProperty("Avatar");
            if (avatarProp != null)
            {
                object avatarValue = avatarProp.GetValue(sourceObject);
                if (avatarValue is Image img)
                    chatItem.Avatar = img;
            }

            object timeValue = GetPropertyValue(sourceObject, timeMember);
            if (timeValue is DateTime dateTime)
                chatItem.LastMessageTime = dateTime;

            object unreadValue = GetPropertyValue(sourceObject, unreadCountMember);
            if (unreadValue != null)
                chatItem.UnreadCount = Convert.ToInt32(unreadValue);

            object hasUnreadValue = GetPropertyValue(sourceObject, hasUnreadMember);
            if (hasUnreadValue != null)
                chatItem.HasUnreadMessages = Convert.ToBoolean(hasUnreadValue);

            object onlineValue = GetPropertyValue(sourceObject, onlineMember);
            if (onlineValue != null)
                chatItem.IsOnline = Convert.ToBoolean(onlineValue);

            return chatItem;
        }

        private object GetPropertyValue(object obj, string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName) || obj == null)
                return null;

            PropertyInfo prop = obj.GetType().GetProperty(propertyName);
            if (prop != null)
                return prop.GetValue(obj);

            FieldInfo field = obj.GetType().GetField(propertyName);
            if (field != null)
                return field.GetValue(obj);

            return null;
        }

        // === МЕТОДЫ ДЛЯ РУЧНОГО ДОБАВЛЕНИЯ ===
        public void AddChat(string name, string lastMessage = "", Image avatar = null)
        {
            Items.Add(new ChatItem(name, lastMessage, avatar));
        }

        public void AddChatWithTime(string name, string lastMessage, DateTime lastMessageTime, Image avatar = null)
        {
            Items.Add(new ChatItem(name, lastMessage, avatar, lastMessageTime));
        }

        public ChatItem GetChat(int index)
        {
            if (index >= 0 && index < Items.Count)
                return (ChatItem)Items[index];
            return null;
        }

        public void MarkAsRead(int index)
        {
            var chat = GetChat(index);
            if (chat != null)
            {
                chat.HasUnreadMessages = false;
                chat.UnreadCount = 0;
                Invalidate();
            }
        }

        public void UpdateLastMessage(int index, string message, DateTime time)
        {
            var chat = GetChat(index);
            if (chat != null)
            {
                chat.LastMessage = message;
                chat.LastMessageTime = time;
                Invalidate();
            }
        }

        // === ИЗМЕРЕНИЕ ЭЛЕМЕНТА ===
        protected override void OnMeasureItem(MeasureItemEventArgs e)
        {
            base.OnMeasureItem(e);
            e.ItemHeight = avatarSize + 20;
        }

        // === ОТРИСОВКА ЭЛЕМЕНТА ===
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count)
            {
                e.DrawBackground();
                return;
            }

            var chat = (ChatItem)Items[e.Index];
            var bounds = e.Bounds;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            if (bounds.Height <= 0) return;

            // Фон
            Color backColor = BackColor;
            if ((e.State & DrawItemState.Selected) != 0)
                backColor = selectedItemColor;
            else if (hoverIndex == e.Index)
                backColor = hoverItemColor;

            using (var brush = new SolidBrush(backColor))
                g.FillRectangle(brush, bounds);

            int currentX = bounds.X + 12;

            // Аватарка
            if (chat.Avatar != null)
            {
                Debug.WriteLine($"OnDrawItem: рисуем аватарку, size={chat.Avatar.Width}x{chat.Avatar.Height}");
                Rectangle avatarRect = new Rectangle(currentX, bounds.Y + (bounds.Height - avatarSize) / 2, avatarSize, avatarSize);

                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(avatarRect);
                    g.SetClip(path);
                    g.DrawImage(chat.Avatar, avatarRect);
                    g.ResetClip();
                }

                using (var pen = new Pen(Color.FromArgb(80, 80, 85), 1))
                    g.DrawEllipse(pen, avatarRect);

                if (chat.IsOnline)
                {
                    Rectangle onlineRect = new Rectangle(avatarRect.Right - 12, avatarRect.Bottom - 12, 12, 12);
                    using (var brush = new SolidBrush(onlineIndicatorColor))
                    using (var borderPen = new Pen(Color.FromArgb(32, 32, 35), 2))
                    {
                        g.FillEllipse(brush, onlineRect);
                        g.DrawEllipse(borderPen, onlineRect);
                    }
                }

                currentX += avatarSize + 12;
            }

            // Имя
            Rectangle nameRect = new Rectangle(currentX, bounds.Y + 5, bounds.Width - currentX - 65, 22);
            using (var boldFont = new Font(Font, FontStyle.Bold))
            using (var nameBrush = new SolidBrush(chat.HasUnreadMessages ? Color.White : Color.FromArgb(200, 200, 200)))
            {
                g.DrawString(chat.Name, boldFont, nameBrush, nameRect);
            }

            // Сообщение
            Rectangle messageRect = new Rectangle(currentX, bounds.Y + bounds.Height / 2, bounds.Width - currentX - 65, 18);
            using (var messageBrush = new SolidBrush(Color.FromArgb(150, 150, 150)))
            {
                g.DrawString(chat.LastMessage, Font, messageBrush, messageRect);
            }

            // Время
            string timeStr = FormatTime(chat.LastMessageTime);
            Rectangle timeRect = new Rectangle(bounds.Right - 60, bounds.Y + 8, 55, 18);
            using (var timeBrush = new SolidBrush(chat.HasUnreadMessages ? Color.White : Color.FromArgb(120, 120, 120)))
            using (var smallFont = new Font(Font.FontFamily, 8))
            {
                g.DrawString(timeStr, smallFont, timeBrush, timeRect);
            }

            // Непрочитанные
            if (chat.UnreadCount > 0)
            {
                string unreadText = chat.UnreadCount > 99 ? "99+" : chat.UnreadCount.ToString();
                Size textSize = TextRenderer.MeasureText(unreadText, new Font(Font.FontFamily, 8));
                int badgeWidth = Math.Max(20, textSize.Width + 10);
                int badgeHeight = 18;

                Rectangle badgeRect = new Rectangle(bounds.Right - 60, bounds.Bottom - 24, badgeWidth, badgeHeight);

                using (var brush = new SolidBrush(unreadBackColor))
                using (var font = new Font(Font.FontFamily, 8, FontStyle.Bold))
                {
                    g.FillEllipse(brush, badgeRect);

                    using (var textBrush = new SolidBrush(Color.White))
                    using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.DrawString(unreadText, font, textBrush, badgeRect, format);
                    }
                }
            }

            // Разделитель
            using (var pen = new Pen(Color.FromArgb(45, 45, 48), 1))
                g.DrawLine(pen, bounds.X + 12, bounds.Bottom - 1, bounds.Right - 12, bounds.Bottom - 1);

            if ((e.State & DrawItemState.Focus) != 0)
                ControlPaint.DrawFocusRectangle(g, bounds);
            Debug.WriteLine($"OnDrawItem: name={chat.Name}, avatar={chat.Avatar != null}");
        }

        private string FormatTime(DateTime time)
        {
            if (time == DateTime.MinValue || time.Year <= 1)
                return "";

            // Не конвертируем, если уже локальное
            DateTime now = DateTime.Now;
            if (time.Date == now.Date)
                return time.ToString("HH:mm");
            if (time.Date == now.Date.AddDays(-1))
                return "Вчера";

            return time.ToString("dd.MM.yy");
        }

        private void ChatListBox_MouseMove(object sender, MouseEventArgs e)
        {
            int newHover = IndexFromPoint(e.Location);
            if (newHover != hoverIndex)
            {
                hoverIndex = newHover;
                Invalidate();
            }
        }

        private void ChatListBox_MouseLeave(object sender, EventArgs e)
        {
            hoverIndex = -1;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            int index = IndexFromPoint(e.Location);
            if (index >= 0)
                MarkAsRead(index);

            base.OnMouseClick(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (ChatItem chat in Items)
                    chat.Avatar?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}