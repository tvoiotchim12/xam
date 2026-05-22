using System;
using System.Drawing;
using System.Windows.Forms;
using CuoreUI.Controls;
using System.Linq;
using System.Drawing.Text;

namespace xam
{
    public static class ThemePalette
    {
        public static bool HasCustomTheme { get; set; } = false;
        public static Color Primary { get; set; }
        public static Color PrimaryDark { get; set; }
        public static Color PrimaryLight { get; set; }
        public static Color Accent { get; set; }
        public static Color Background { get; set; }
        public static Color Surface { get; set; }
        public static Color Text { get; set; }
        public static Color OwnMessageColor { get; set; }
        public static Color OtherMessageColor { get; set; }

        //Возврат к дефолтным настройкам
        public static void ResetToDefault()
        {
            Properties.Settings.Default.HasCustomTheme = false;
            Properties.Settings.Default.AppThemeColor = 0;
            Properties.Settings.Default.Save();
            HasCustomTheme = true;
            Primary = Color.SlateBlue;
            PrimaryDark = Color.DarkSlateBlue;
            PrimaryLight = Color.MediumSlateBlue;
            Accent = Color.MediumPurple;
            Background = Color.FromArgb(32, 32, 35);
            Surface = Color.White;
            Text = Color.White;
            OwnMessageColor = Color.SlateBlue;
            OtherMessageColor = Color.MediumSlateBlue;
            var formsSnapshot = Application.OpenForms.Cast<Form>().ToList();

            foreach (Form f in formsSnapshot)
            {
                if (!f.IsDisposed && !f.Disposing)
                    f.ApplyTheme();
            }
            HasCustomTheme = false;
        }
        //Возврат к дефолтным настройкам

        public static void SetDynamicTheme(Color baseColor)
        {
            Primary = baseColor;
            PrimaryDark = ControlPaint.Dark(baseColor, 0.2f);
            PrimaryLight = ControlPaint.Light(baseColor, 0.2f);
            Accent = ControlPaint.Light(baseColor, 0.4f);
            Background = ControlPaint.Dark(baseColor, 0.75f);
            Surface = ControlPaint.Dark(baseColor, 0.6f);
            Text = baseColor.GetBrightness() > 0.5 ? Color.FromArgb(45, 45, 50) : Color.FromArgb(220, 220, 225);
            OwnMessageColor = ControlPaint.Light(Background, 0.3f);
            OtherMessageColor = ControlPaint.Light(Background, 0.15f);
            HasCustomTheme = true;
        }

        public static void ApplyTheme(this Control root)
        {
            if (!HasCustomTheme) return;
            if (root == null || root.IsDisposed || root.Disposing) return;

            try
            {
                ApplyRecursive(root);
                root.Refresh();
            }
            catch (ObjectDisposedException) { }
        }

        private static void ApplyRecursive(Control c)
        {
            if (c == null || c.IsDisposed || c.Disposing) return;

            ApplyControlStyle(c); 

            foreach (Control child in c.Controls)
                ApplyRecursive(child);
        }

        private static void ApplyControlStyle(Control c)
        {
            try
            {
                if (c is cuiPanel) ApplyCuiPanel((cuiPanel)c);
                else if (c is Panel) ApplyPanel((Panel)c);
                else if (c is Button) ApplyButton((Button)c);
                else if (c is cuiButton) ApplyCuiButton((cuiButton)c);
                else if (c is TextBox) ApplyTextBox((TextBox)c);
                else if (c is cuiTextBox) ApplyCuiTextBox((cuiTextBox)c);
                else if (c is Label) ApplyLabel((Label)c);
                else if (c is ChatListBox) ApplyChatListBox((ChatListBox)c);
                else if (c is cuiListbox) ApplyCuiListBox((cuiListbox)c);
                else if (c is cuiSwitch) ApplyCuiSwitch((cuiSwitch)c);
                else if (c is cuiComboBox) ApplyCuiCombobox((cuiComboBox)c);
                else if (c is UserControl) ApplyUserControl((UserControl)c);
            }
            catch (ObjectDisposedException) { }
        }

        private static void ApplyCuiPanel(cuiPanel p)
        {
            if (p.Name.Contains("Upper")) p.PanelColor = Primary;
            else if (p.Name.Contains("Title")) p.PanelColor = PrimaryDark;
            else if (p.Name.Contains("ChatList") || p.Name.Contains("Connection")) p.PanelColor = PrimaryDark;
            else if (p.Name.Contains("Setting")) p.PanelColor = Surface;
            else p.PanelColor = Primary;
        }

        private static void ApplyPanel(Panel p)
        {
            if (p.Name == "chatPanel" || p.Name == "panelTitleBar") p.BackColor = PrimaryDark;
            else if (p.Name.Contains("Panel") && !p.Name.Contains("Title")) p.BackColor = Background;
        }

        private static void ApplyButton(Button b)
        {
            b.BackColor = Primary;
            b.ForeColor = Text;
        }

        private static void ApplyCuiButton(cuiButton b)
        {
            if (b.Name.Contains("Close") || b.Name.Contains("Minimize"))
            {
                b.BackColor = Color.Transparent;
                b.ForeColor = Primary;
            }
            else if (b.Name.Contains("Send") || b.Name.Contains("Media"))
            {
                b.BackColor = Color.Transparent;
                b.PressedBackground = PrimaryDark;
                b.HoverBackground = PrimaryDark;
                b.CheckedForeColor = Primary;
                b.CheckedImageTint = PrimaryDark;
                b.CheckedOutline = PrimaryDark;
                b.NormalBackground = PrimaryDark;
            }
            else
            {
                b.BackColor = Color.Transparent;
                b.HoverBackground = Primary;
                b.PressedBackground = PrimaryDark;
                b.NormalBackground = Primary;
                b.ForeColor = Text;
            }
        }

        private static void ApplyTextBox(TextBox tb)
        {
            tb.BackColor = PrimaryDark;
            tb.ForeColor = Text;
        }

        private static void ApplyCuiTextBox(cuiTextBox tb)
        {
            if (tb.Name == "Messenge" || tb.Name == "Search")
            {
                tb.BackgroundColor = PrimaryDark;
                tb.FocusBackgroundColor = PrimaryDark;
                tb.ForeColor = Primary;
                tb.PlaceholderColor = Color.LightGray;
                tb.OutlineColor = Color.FromArgb(128, 128, 128, 128);
                tb.FocusOutlineColor = PrimaryLight;
                tb.NormalImageTint = PrimaryDark;
                tb.FocusImageTint = PrimaryLight;
            }
            else
            {
                tb.BackgroundColor = Primary;
                tb.FocusBackgroundColor = PrimaryLight;
                tb.ForeColor = Text;
                tb.PlaceholderColor = Color.LightGray;
                tb.OutlineColor = Color.FromArgb(128, 128, 128, 128);
                tb.FocusOutlineColor = Primary;
                tb.NormalImageTint = Primary;
                tb.FocusImageTint = Primary;
            }
        }

        private static void ApplyLabel(Label l)
        {
            if (l.Name == "lblError") l.ForeColor = Color.Red;
            else if (l.Name != "PingResult") l.ForeColor = Text;
        }

        private static void ApplyChatListBox(ChatListBox lb)
        {
            lb.BackColor = Primary;
            lb.ForeColor = Text;
            lb.HoverItemColor = PrimaryDark;
            lb.SelectedItemColor = PrimaryDark;
            lb.UnreadBackColor = Accent;
        }

        private static void ApplyCuiListBox(cuiListbox lb)
        {
            lb.BackColor = Primary;
            lb.BackgroundColor = Primary;
            lb.ForeColor = Text;
            lb.ItemSelectedBackgroundColor = PrimaryDark;
        }

        private static void ApplyCuiSwitch(cuiSwitch s)
        {
            s.CheckedBackground = PrimaryLight;
            s.UncheckedBackground = Primary;
        }

        private static void ApplyCuiCombobox(cuiComboBox cb)
        {
            cb.BackColor = Color.Transparent;
            cb.BackgroundColor = Primary;
            cb.DropDownBackgroundColor = Primary;
            cb.ExpandArrowColor = PrimaryDark;
            cb.ForeColor = Text; 
        }

        private static void ApplyUserControl(UserControl uc)
        {
            if (uc.Name.Contains("Control")) uc.BackColor = PrimaryDark;
        }

        public static void ApplyGlobalFont(string fontName, float defaultSize = 9f)
        {
            if (string.IsNullOrWhiteSpace(fontName)) return;

            var formsSnapshot = Application.OpenForms.Cast<Form>().ToList();
            foreach (Form f in formsSnapshot)
            {
                if (f == null || f.IsDisposed || f.Disposing) continue;
                var sizeBackup = new System.Collections.Generic.Dictionary<Control, Size>();
                var autoSizeBackup = new System.Collections.Generic.Dictionary<Control, bool>();
                foreach (Control ctrl in f.Controls)
                {
                    sizeBackup[ctrl] = ctrl.Size;
                    autoSizeBackup[ctrl] = ctrl.AutoSize;
                    ctrl.AutoSize = false;
                    ctrl.MinimumSize = ctrl.Size;
                    ctrl.MaximumSize = ctrl.Size;
                }

                f.SuspendLayout();
                try
                {
                    var oldAutoScale = f.AutoScaleMode;
                    f.AutoScaleMode = AutoScaleMode.None;

                    ApplyFontRecursive(f, fontName, defaultSize);

                    f.AutoScaleMode = oldAutoScale;
                }
                finally
                {
                    foreach (var ctrl in sizeBackup.Keys)
                    {
                        if (!ctrl.IsDisposed && !ctrl.Disposing)
                        {
                            ctrl.Size = sizeBackup[ctrl];
                            ctrl.MinimumSize = Size.Empty;
                            ctrl.MaximumSize = Size.Empty;
                            ctrl.AutoSize = autoSizeBackup[ctrl];
                        }
                    }
                    f.ResumeLayout(true);
                    f.PerformLayout();
                }
            }
        }

        private static void ApplyFontRecursive(Control c, string fontName, float defaultSize)
        {
            if (c == null || c.IsDisposed || c.Disposing) return;
            try
            {
                float size = c.Font != null && c.Font.Size > 0 ? c.Font.Size : defaultSize;
                FontStyle style = c.Font != null ? c.Font.Style : FontStyle.Regular;
                c.Font = new Font(fontName, size, style, GraphicsUnit.Point);
            }
            catch
            {
                try { c.Font = Control.DefaultFont; } catch { }
            }
            foreach (Control child in c.Controls)
                ApplyFontRecursive(child, fontName, defaultSize);
        }
    }
}