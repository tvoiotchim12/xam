using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace xam
{
    // 🔹 Вспомогательный класс: обходит ограничение доступа к DoubleBuffered
    internal class BufferedPanel : Panel
    {
        public BufferedPanel() => this.DoubleBuffered = true;
    }

    public class ColorWheelDialog : Form
    {
        private BufferedPanel wheelPanel;
        private BufferedPanel brightnessBar;
        private Panel previewPanel;
        private Label hexLabel;
        private Button btnOk, btnCancel;
        private Bitmap wheelBitmap;
        private Point pickerPos = Point.Empty;
        private bool isDragging = false;
        private float currentHue = 0f, currentSat = 1f, currentBrightness = 1f;
        private Color _selectedColor = Color.White;

        public Color SelectedColor => _selectedColor;

        public ColorWheelDialog(Color initialColor)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(320, 460);
            this.BackColor = ThemePalette.HasCustomTheme ? ThemePalette.Surface : Color.FromArgb(30, 30, 35);
            this.StartPosition = FormStartPosition.CenterParent;
            this.DoubleBuffered = true; // ✅ Разрешено, так как this - это Form

            // 1. Круг выбора цвета
            wheelPanel = new BufferedPanel
            {
                Size = new Size(280, 280),
                Location = new Point(20, 20)
            };
            wheelPanel.Paint += WheelPanel_Paint;
            wheelPanel.MouseDown += WheelPanel_MouseDown;
            wheelPanel.MouseMove += WheelPanel_MouseMove;
            wheelPanel.MouseUp += WheelPanel_MouseUp;

            // 2. Слайдер яркости
            brightnessBar = new BufferedPanel
            {
                Size = new Size(280, 30),
                Location = new Point(20, 310)
            };
            brightnessBar.Paint += BrightnessBar_Paint;
            brightnessBar.MouseDown += BrightnessBar_MouseDown;
            brightnessBar.MouseMove += BrightnessBar_MouseMove;
            brightnessBar.MouseUp += BrightnessBar_MouseUp;

            // 3. Предпросмотр
            previewPanel = new Panel
            {
                Size = new Size(60, 60),
                Location = new Point(20, 350),
                BorderStyle = BorderStyle.FixedSingle
            };

            // 4. HEX-поле
            hexLabel = new Label
            {
                Text = "#FFFFFF",
                AutoSize = false,
                Size = new Size(100, 22),
                Location = new Point(90, 365),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Consolas", 9f)
            };

            // 5. Кнопки
            btnOk = new Button { Text = "Применить", Size = new Size(130, 32), Location = new Point(20, 410), FlatStyle = FlatStyle.Flat };
            btnCancel = new Button { Text = "Отмена", Size = new Size(130, 32), Location = new Point(170, 410), FlatStyle = FlatStyle.Flat };

            btnOk.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            ApplyThemeStyle();
            this.Controls.AddRange(new Control[] { wheelPanel, brightnessBar, previewPanel, hexLabel, btnOk, btnCancel });

            // Инициализация
            FromColor(initialColor);
            GenerateWheel();
        }

        private void ApplyThemeStyle()
        {
            if (ThemePalette.HasCustomTheme)
            {
                btnOk.BackColor = ThemePalette.Primary;
                btnOk.ForeColor = ThemePalette.Text;
                btnCancel.BackColor = Color.Transparent;
                btnCancel.ForeColor = ThemePalette.Primary;
                btnCancel.FlatAppearance.BorderSize = 0;
                hexLabel.BackColor = ThemePalette.PrimaryDark;
                hexLabel.ForeColor = ThemePalette.Text;
            }
            else
            {
                btnOk.BackColor = Color.FromArgb(0, 120, 215);
                btnOk.ForeColor = Color.White;
                btnCancel.BackColor = Color.Transparent;
                btnCancel.ForeColor = Color.Gray;
                btnCancel.FlatAppearance.BorderSize = 0;
                hexLabel.BackColor = Color.FromArgb(40, 40, 45);
                hexLabel.ForeColor = Color.White;
            }
        }

        private void FromColor(Color c)
        {
            ColorToHSV(c, out float h, out float s, out float v);
            currentHue = h; currentSat = s; currentBrightness = v;
            UpdateSelection();
        }

        private void GenerateWheel()
        {
            wheelBitmap = new Bitmap(280, 280);
            int cx = 140, cy = 140, radius = 135;
            for (int y = 0; y < 280; y++)
            {
                for (int x = 0; x < 280; x++)
                {
                    int dx = x - cx, dy = y - cy;
                    double dist = Math.Sqrt(dx * dx + dy * dy);
                    if (dist <= radius)
                    {
                        float angle = (float)Math.Atan2(dy, dx);
                        if (angle < 0) angle += (float)(2 * Math.PI);
                        float hue = angle * (180f / (float)Math.PI);
                        float sat = (float)(dist / radius);
                        wheelBitmap.SetPixel(x, y, HSVToColor(hue, sat, 1f));
                    }
                }
            }
        }

        private void UpdateSelection()
        {
            _selectedColor = HSVToColor(currentHue, currentSat, currentBrightness);
            previewPanel.BackColor = _selectedColor;
            hexLabel.Text = ColorTranslator.ToHtml(_selectedColor).ToUpper();
            wheelPanel.Invalidate();
            brightnessBar.Invalidate();
        }

        private void PickColorFromPoint(Point p)
        {
            int cx = 140, cy = 140, radius = 135;
            int dx = p.X - cx, dy = p.Y - cy;
            double dist = Math.Sqrt(dx * dx + dy * dy);
            if (dist > radius) { dist = radius; dx = (int)(dx * radius / dist); dy = (int)(dy * radius / dist); }
            float angle = (float)Math.Atan2(dy, dx);
            if (angle < 0) angle += (float)(2 * Math.PI);
            currentHue = angle * (180f / (float)Math.PI);
            currentSat = (float)(dist / radius);
            UpdateSelection();
        }

        private void PickBrightnessFromPoint(Point p)
        {
            currentBrightness = 1f - (p.X / 280f);
            if (currentBrightness < 0f) currentBrightness = 0f;
            if (currentBrightness > 1f) currentBrightness = 1f;
            UpdateSelection();
        }

        private void WheelPanel_Paint(object sender, PaintEventArgs e)
        {
            if (wheelBitmap != null) e.Graphics.DrawImage(wheelBitmap, 0, 0);

            int cx = 140, cy = 140;
            double rad = currentHue * Math.PI / 180;
            float dist = currentSat * 135f;
            int mx = (int)(cx + Math.Cos(rad) * dist);
            int my = (int)(cy + Math.Sin(rad) * dist);

            using (var pen = new Pen(Color.White, 2f))
            using (var penInner = new Pen(Color.Black, 1f))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawEllipse(pen, mx - 6, my - 6, 12, 12);
                e.Graphics.DrawEllipse(penInner, mx - 5, my - 5, 10, 10);
            }
        }

        private void BrightnessBar_Paint(object sender, PaintEventArgs e)
        {
            using (var brush = new LinearGradientBrush(new Point(0, 0), new Point(280, 0), Color.White, Color.Black))
                e.Graphics.FillRectangle(brush, 0, 0, 280, 30);

            int markerX = (int)((1 - currentBrightness) * 280);
            using (var pen = new Pen(Color.White, 2f))
                e.Graphics.DrawRectangle(pen, markerX - 3, 2, 6, 26);
        }

        private void WheelPanel_MouseDown(object s, MouseEventArgs e) { isDragging = true; PickColorFromPoint(e.Location); }
        private void WheelPanel_MouseMove(object s, MouseEventArgs e) { if (isDragging) PickColorFromPoint(e.Location); }
        private void WheelPanel_MouseUp(object s, MouseEventArgs e) { isDragging = false; }

        private void BrightnessBar_MouseDown(object s, MouseEventArgs e) { isDragging = true; PickBrightnessFromPoint(e.Location); }
        private void BrightnessBar_MouseMove(object s, MouseEventArgs e) { if (isDragging) PickBrightnessFromPoint(e.Location); }
        private void BrightnessBar_MouseUp(object s, MouseEventArgs e) { isDragging = false; }

        private static void ColorToHSV(Color color, out float hue, out float saturation, out float value)
        {
            int max = Math.Max(color.R, Math.Max(color.G, color.B));
            int min = Math.Min(color.R, Math.Min(color.G, color.B));
            hue = color.GetHue();
            saturation = (max == 0) ? 0 : 1f - (1f * min / max);
            value = max / 255f;
        }

        private static Color HSVToColor(float h, float s, float v)
        {
            if (s == 0) return Color.FromArgb((int)(v * 255), (int)(v * 255), (int)(v * 255));
            float hf = h / 60f;
            int i = (int)Math.Floor(hf);
            float f = hf - i;
            float pv = v * (1 - s);
            float qv = v * (1 - s * f);
            float tv = v * (1 - s * (1 - f));
            switch (i)
            {
                case 0: return Color.FromArgb((int)(v * 255), (int)(tv * 255), (int)(pv * 255));
                case 1: return Color.FromArgb((int)(qv * 255), (int)(v * 255), (int)(pv * 255));
                case 2: return Color.FromArgb((int)(pv * 255), (int)(v * 255), (int)(tv * 255));
                case 3: return Color.FromArgb((int)(pv * 255), (int)(qv * 255), (int)(v * 255));
                case 4: return Color.FromArgb((int)(tv * 255), (int)(pv * 255), (int)(v * 255));
                default: return Color.FromArgb((int)(v * 255), (int)(pv * 255), (int)(qv * 255));
            }
        }
    }
}