using System.Globalization;

namespace MRC
{
    /// <summary>
    /// Small always-on-top badge at the top of the screen that briefly shows the
    /// ON/OFF state — the visual replacement for the removed toggle sound.
    /// </summary>
    class StatusIndicator : Form
    {
        const int VisibleMs = 1500;

        readonly Label stateLabel;
        readonly System.Windows.Forms.Timer hideTimer;

        public StatusIndicator()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Color.FromArgb(25, 25, 25);
            Opacity = 0.94;
            Size = new Size(240, 48);

            stateLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.LightGreen,
                BackColor = Color.Transparent
            };
            Controls.Add(stateLabel);

            hideTimer = new System.Windows.Forms.Timer { Interval = VisibleMs };
            hideTimer.Tick += (_, _) => { hideTimer.Stop(); Hide(); };

            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        /// <summary>Showing the badge must never steal focus from the active window.</summary>
        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000020; // WS_EX_TRANSPARENT - clicks pass through the badge
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE  - never activates
                cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW  - hidden from Alt+Tab
                return cp;
            }
        }

        public void ShowStatus(bool isOn, double sensitivity)
        {
            stateLabel.Text = isOn
                ? $"ON  ·  {sensitivity.ToString(CultureInfo.InvariantCulture)}"
                : "OFF";
            stateLabel.ForeColor = isOn ? Color.LightGreen : Color.LightCoral;

            Rectangle area = Screen.FromPoint(Cursor.Position).WorkingArea;
            Location = new Point(area.Left + (area.Width - Width) / 2, area.Top + 2);

            Show();
            hideTimer.Stop();
            hideTimer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) hideTimer.Dispose();
            base.Dispose(disposing);
        }
    }
}
