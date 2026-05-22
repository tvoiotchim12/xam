using System;
using System.Drawing;
using System.Windows.Forms;
using CuoreUI.Controls; 
using CuoreUI.Components; 
namespace xam
{
    public class MessageBubble : cuiPanel  
    {
        public MessageBubble(string sender, string message, DateTime time, bool isOwnMessage)
        {

            this.AutoSize = false;
            this.Padding = new Padding(8);
            this.Margin = new Padding(5);
            if (xam.ThemePalette.HasCustomTheme)
            {
                this.PanelColor = isOwnMessage ? xam.ThemePalette.OwnMessageColor : xam.ThemePalette.OtherMessageColor;
            }
            else
            {
                this.PanelColor = isOwnMessage ? Color.SlateBlue : Color.MediumSlateBlue;
            }
            this.Rounding = new Padding(8, 8, 8, 8);
            int currentY = 6;

            if (!isOwnMessage)
            {
                Label lblSender = new Label
                {
                    Text = sender,
                    ForeColor = Color.FromArgb(180, 180, 180),
                    Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(10, currentY),
                    BackColor = Color.Transparent
                };
                this.Controls.Add(lblSender);
                currentY = lblSender.Bottom + 2;
            }

            Label lblMessage = new Label
            {
                Text = message,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f),
                AutoSize = true,
                MaximumSize = new Size(350, 0),
                Location = new Point(10, currentY),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblMessage);


            Label lblTime = new Label
            {
                Text = time.ToString("HH:mm"),
                ForeColor = Color.White,  
                Font = new Font("Segoe UI", 7f, FontStyle.Regular),
                AutoSize = true,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.BottomRight
            };
            this.Controls.Add(lblTime);
            int bubbleWidth = Math.Max(lblMessage.Width, 60) + 50;  
            if (!isOwnMessage)
            {
                foreach (Control c in this.Controls)
                    if (c is Label l && l != lblTime)
                        bubbleWidth = Math.Max(bubbleWidth, l.Width + 20);
            }

            int bubbleHeight = lblMessage.Bottom + 8;
            lblTime.Location = new Point(bubbleWidth - lblTime.Width - 12, bubbleHeight - lblTime.Height - 4);
            this.Width = bubbleWidth;
            this.Height = bubbleHeight;
        }
    }
}