using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace xam
{
    public static class Toast
    {
        private static Label toastLabel = null;
        private static CancellationTokenSource cts = null;

        public static async Task ShowAsync(Form form, string message, int durationMs = 2000)
        {
            try
            {
                if (form == null || form.IsDisposed) return;

                cts?.Cancel();
                cts = new CancellationTokenSource();
                var token = cts.Token;

                try
                {
                    if (toastLabel != null && !toastLabel.IsDisposed)
                    {
                        if (toastLabel.Parent != null)
                            toastLabel.Parent.Controls.Remove(toastLabel);
                        toastLabel.Dispose();
                    }
                }
                catch { }
                toastLabel = null;

                toastLabel = new Label();
                toastLabel.Text = message;
                toastLabel.ForeColor = Color.White;
                toastLabel.BackColor = Color.FromArgb(90, 79, 207);
                toastLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                toastLabel.AutoSize = true;
                toastLabel.Padding = new Padding(20, 10, 20, 10);

                toastLabel.Paint += (s, e) =>
                {
                    Label lbl = s as Label;
                    if (lbl == null || lbl.IsDisposed) return;
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddArc(0, 0, 20, 20, 180, 90);
                        path.AddArc(lbl.Width - 20, 0, 20, 20, 270, 90);
                        path.AddArc(lbl.Width - 20, lbl.Height - 20, 20, 20, 0, 90);
                        path.AddArc(0, lbl.Height - 20, 20, 20, 90, 90);
                        try { lbl.Region = new Region(path); } catch { }
                    }
                };

                toastLabel.Left = (form.Width - toastLabel.Width) / 2;
                toastLabel.Top = -toastLabel.Height;

                form.Controls.Add(toastLabel);
                toastLabel.BringToFront();

                for (int y = -toastLabel.Height; y <= 20 && !token.IsCancellationRequested; y += 6)
                {
                    if (toastLabel == null || toastLabel.IsDisposed) return;
                    toastLabel.Top = y;
                    await Task.Delay(5);
                    try { form.Invalidate(toastLabel.Bounds); } catch { return; }
                }

                if (token.IsCancellationRequested) return;

                await Task.Delay(durationMs, token).ContinueWith(t => { });

                if (token.IsCancellationRequested) return;

                for (int y = toastLabel.Top; y >= -toastLabel.Height && !token.IsCancellationRequested; y -= 6)
                {
                    if (toastLabel == null || toastLabel.IsDisposed) return;
                    toastLabel.Top = y;
                    await Task.Delay(5);
                    try { form.Invalidate(toastLabel.Bounds); } catch { return; }
                }

                try
                {
                    if (toastLabel != null && !toastLabel.IsDisposed)
                        toastLabel.Dispose();
                }
                catch { }
                toastLabel = null;
            }
            catch (OperationCanceledException) { }
            catch (NullReferenceException) { }
            catch { }
        }
    }
}