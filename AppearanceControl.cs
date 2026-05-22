using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Text;
using System.Linq;
using System.Collections.Generic;

namespace xam
{
    public partial class AppearanceControl : UserControl
    {
        public AppearanceControl()
        {
            InitializeComponent();
        }

        private void AppearanceControl_Load(object sender, EventArgs e)
        {
            string savedFont = Properties.Settings.Default.AppFontName ?? "Segoe UI";
            var parentForm = this.FindForm();
            if (parentForm != null && !parentForm.IsDisposed)
            {
                ThemePalette.ApplyGlobalFont(savedFont, 9f);
            }
            var fontsList = new List<string>();
            using (var fc = new InstalledFontCollection())
            {
                foreach (var family in fc.Families)
                    fontsList.Add(family.Name);
            }
            FontComboBox.Items = fontsList.ToArray();
            int idx = Array.IndexOf(FontComboBox.Items, savedFont);
            if (idx >= 0) FontComboBox.SelectedIndex = idx;
            else FontComboBox.SelectedIndex = Array.IndexOf(FontComboBox.Items, "Segoe UI");
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            Color defaultColor = ThemePalette.HasCustomTheme ? ThemePalette.Primary : Color.SlateBlue;

            using (var dialog = new ColorWheelDialog(defaultColor))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Color chosen = dialog.SelectedColor;
                    ThemePalette.SetDynamicTheme(chosen);
                    this.ApplyTheme();
                    foreach (Form f in Application.OpenForms)
                    {
                        if (!f.IsDisposed && !f.Disposing)
                        {
                            f.ApplyTheme();
                        }
                    }
                    Properties.Settings.Default.HasCustomTheme = true;
                    Properties.Settings.Default.AppThemeColor = chosen.ToArgb();
                    Properties.Settings.Default.Save();
                }
            } 
        }

        private void DefaultThemeButton_Click(object sender, EventArgs e)
        {
            ThemePalette.ResetToDefault();
        }

        private void SelectFontButton_Click(object sender, EventArgs e)
        {
            if (FontComboBox.SelectedIndex >= 0)
            {
                string selectedFont = FontComboBox.Items[FontComboBox.SelectedIndex] as string;
                if (!string.IsNullOrEmpty(selectedFont))
                {
                    ThemePalette.ApplyGlobalFont(selectedFont);
                    Properties.Settings.Default.AppFontName = selectedFont;
                    Properties.Settings.Default.Save();
                }
            }
        }

        private void DefaultFontButton_Click(object sender, EventArgs e)
        {
            int defaultIdx = Array.IndexOf(FontComboBox.Items, "Segoe UI");
            if (defaultIdx >= 0) FontComboBox.SelectedIndex = defaultIdx;

            ThemePalette.ApplyGlobalFont("Segoe UI");
            Properties.Settings.Default.AppFontName = "Segoe UI";
            Properties.Settings.Default.Save();
        }
    }
}