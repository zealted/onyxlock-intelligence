using System.Drawing;
using System.Windows.Forms;

namespace SecureLockApp
{
    internal static class OnyxTheme
    {
        public static readonly Color BgDark = Color.FromArgb(7, 11, 20);
        public static readonly Color BgCard = Color.FromArgb(12, 17, 32);
        public static readonly Color BgSidebar = Color.FromArgb(8, 12, 23);
        public static readonly Color Gold = Color.FromArgb(212, 160, 23);
        public static readonly Color GoldDim = Color.FromArgb(100, 75, 10);
        public static readonly Color GoldFaint = Color.FromArgb(30, 22, 5);
        public static readonly Color Green = Color.FromArgb(77, 255, 110);
        public static readonly Color BlueBadge = Color.FromArgb(80, 160, 255);
        public static readonly Color RedAlert = Color.FromArgb(255, 80, 80);
        public static readonly Color Border = Color.FromArgb(50, 40, 10);

        public static Font FontBig(float size) { return new Font("Segoe UI", size, FontStyle.Bold); }
        public static Font FontReg(float size) { return new Font("Segoe UI", size, FontStyle.Regular); }
        public static Font FontMono(float size) { return new Font("Courier New", size, FontStyle.Regular); }

        public static void StyleButton(Button btn, Color fore, Color back)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = fore;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, fore.R, fore.G, fore.B);
            btn.BackColor = back;
            btn.ForeColor = fore;
            btn.Font = FontBig(9f);
            btn.Cursor = Cursors.Hand;
        }

        public static TextBox MakeInput(string watermark)
        {
            TextBox tb = new TextBox();
            tb.BackColor = BgCard;
            tb.ForeColor = GoldDim;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Font = FontReg(10f);
            tb.Text = watermark;
            tb.GotFocus += (s, e) =>
            {
                TextBox t = (TextBox)s;
                if (t.Text == watermark) { t.Text = ""; t.ForeColor = Gold; }
            };
            tb.LostFocus += (s, e) =>
            {
                TextBox t = (TextBox)s;
                if (string.IsNullOrEmpty(t.Text)) { t.Text = watermark; t.ForeColor = GoldDim; }
            };
            return tb;
        }

        public static string GetInput(TextBox tb, string watermark)
        {
            if (tb.Text == watermark) return "";
            return tb.Text.Trim();
        }

        public static System.Windows.Forms.Label MakeLabel(string text, float size, Color col)
        {
            System.Windows.Forms.Label lbl = new System.Windows.Forms.Label();
            lbl.Text = text;
            lbl.ForeColor = col;
            lbl.BackColor = Color.Transparent;
            lbl.Font = FontBig(size);
            lbl.AutoSize = true;
            return lbl;
        }

        public static Button MakeButton(string text, Color fore, Color back)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Width = 200;
            btn.Height = 34;
            btn.Margin = new Padding(0, 6, 0, 0);
            StyleButton(btn, fore, back);
            return btn;
        }
    }
}