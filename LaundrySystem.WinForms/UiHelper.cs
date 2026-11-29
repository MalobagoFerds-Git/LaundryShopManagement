using System.Drawing;
using System.Windows.Forms;

namespace LaundrySystem.WinForms
{
    public static class UiHelper
    {
        public static readonly Color Primary = Color.FromArgb(0, 90, 156);

        public static Button MakeButton(string text, int x, int y, int w, int h, Color? back = null)
        {
            var b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = back ?? Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        public static Label MakeHeader(string text, int height, int fontSize = 18)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = height,
                BackColor = Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        public static Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
        }
    }
}