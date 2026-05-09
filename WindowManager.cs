using System.Drawing;
using System.Windows.Forms;

namespace xam
{
    public static class WindowManager
    {
        private static Point _savedLocation = new Point(100, 100);
        private static Size _savedSize = new Size(900, 600);
        private static FormWindowState _savedState = FormWindowState.Normal;

        public static void SaveState(Form form)
        {
            if (form.WindowState == FormWindowState.Normal)
            {
                _savedLocation = form.Location;
                _savedSize = form.Size;
            }
            _savedState = form.WindowState;
        }

        public static void ApplyState(Form form)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = _savedLocation;
            form.Size = _savedSize;
            form.WindowState = _savedState;
        }

        public static void SwitchForms(Form currentForm, Form newForm)
        {
            SaveState(currentForm);
            currentForm.Hide();
            ApplyState(newForm);
            newForm.FormClosed += (s, e) =>
            {
                if (!currentForm.IsDisposed)
                {
                    SaveState(newForm);
                    ApplyState(currentForm);
                    currentForm.Show();
                }
            };
            newForm.Show();
        }
    }
}