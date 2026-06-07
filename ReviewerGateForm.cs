using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SecureLockApp
{
    /// <summary>
    /// Reviewer entry gate — shown before the app opens.
    /// A single elegant splash screen with an "Enter" button.
    /// Accepted = true when the user presses Enter.
    /// </summary>
    public class ReviewerGateForm : Form
    {
        public bool Accepted { get; private set; } = false;

        // ── Palette ──────────────────────────────────────────────────
        static readonly Color BgDeep    = Color.FromArgb(6, 8, 16);
        static readonly Color BgCard    = Color.FromArgb(11, 15, 28);
        static readonly Color Gold      = Color.FromArgb(212, 168, 28);
        static readonly Color GoldGlow  = Color.FromArgb(80, 212, 168, 28);
        static readonly Color GoldDim   = Color.FromArgb(90, 75, 14);
        static readonly Color TextWhite = Color.FromArgb(235, 235, 248);
        static readonly Color TextDim   = Color.FromArgb(130, 130, 155);
        static readonly Color Accent    = Color.FromArgb(40, 180, 255);

        // ── Animation ────────────────────────────────────────────────
        System.Windows.Forms.Timer _pulse;
        float _pulsePhase = 0f;

        public ReviewerGateForm()
        {
            this.Text             = "OnyxLock";
            this.Size             = new Size(500, 460);
            this.MinimumSize      = new Size(500, 460);
            this.MaximumSize      = new Size(500, 460);
            this.StartPosition    = FormStartPosition.CenterScreen;
            this.BackColor        = BgDeep;
            this.FormBorderStyle  = FormBorderStyle.None;
            this.MaximizeBox      = false;
            this.MinimizeBox      = false;
            this.TopMost          = true;

            Build();
        }

        void Build()
        {
            // ── Background canvas ─────────────────────────────────────
            var canvas = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            canvas.Paint += PaintBackground;
            this.Controls.Add(canvas);

            // ── Top accent line ───────────────────────────────────────
            var topLine = new Panel
            {
                Bounds    = new Rectangle(0, 0, 500, 2),
                BackColor = Gold
            };
            canvas.Controls.Add(topLine);

            // ── Hex logo mark ─────────────────────────────────────────
            var logo = new Label
            {
                Text      = "⬡",
                Font      = new Font("Segoe UI", 38f, FontStyle.Bold),
                ForeColor = Gold,
                BackColor = Color.Transparent,
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds    = new Rectangle(0, 40, 500, 64)
            };
            canvas.Controls.Add(logo);

            // ── App name ──────────────────────────────────────────────
            var appName = new Label
            {
                Text      = "ONYX LOCK",
                Font      = new Font("Segoe UI", 26f, FontStyle.Bold),
                ForeColor = TextWhite,
                BackColor = Color.Transparent,
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds    = new Rectangle(0, 110, 500, 46),
                UseMnemonic = false
            };
            canvas.Controls.Add(appName);

            // ── Tagline ───────────────────────────────────────────────
            var tagLine = new Label
            {
                Text      = "Advanced System Security  ·  Reviewer Preview",
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(140, 140, 165),
                BackColor = Color.Transparent,
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds    = new Rectangle(30, 162, 440, 22)
            };
            canvas.Controls.Add(tagLine);

            // ── Divider ───────────────────────────────────────────────
            var divLine = new Panel
            {
                BackColor = GoldDim,
                Bounds    = new Rectangle(140, 196, 220, 1)
            };
            canvas.Controls.Add(divLine);

            // ── Card ──────────────────────────────────────────────────
            var card = new Panel
            {
                BackColor = BgCard,
                Bounds    = new Rectangle(70, 218, 360, 130)
            };
            RoundRect(card, 12);
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(45, Gold), 1f))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                using (var pen2 = new Pen(Color.FromArgb(160, Gold), 1.5f))
                    e.Graphics.DrawLine(pen2, 1, 0, card.Width - 1, 0);
            };
            canvas.Controls.Add(card);

            var welcomeMsg = new Label
            {
                Text      = "Welcome, Reviewer",
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Gold,
                BackColor = Color.Transparent,
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds    = new Rectangle(0, 18, 360, 28)
            };
            card.Controls.Add(welcomeMsg);

            var subMsg = new Label
            {
                Text      = "You are about to enter the OnyxLock reviewer build.\nPress  Enter  to begin your evaluation.",
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(190, 190, 210),
                BackColor = Color.Transparent,
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds    = new Rectangle(10, 52, 340, 44)
            };
            card.Controls.Add(subMsg);

            // ── Enter button ──────────────────────────────────────────
            var btnEnter = new Button
            {
                Text      = "Enter  →",
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                BackColor = Gold,
                ForeColor = Color.FromArgb(12, 10, 3),
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Bounds    = new Rectangle(110, 90, 140, 28)
            };
            btnEnter.FlatAppearance.BorderSize  = 0;
            btnEnter.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 188, 55);
            card.Controls.Add(btnEnter);

            // ── Footer note ───────────────────────────────────────────
            var footer = new Label
            {
                Text      = "This build is for authorised reviewers only  ·  Not for public distribution",
                Font      = new Font("Segoe UI", 7.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(65, 65, 85),
                BackColor = Color.Transparent,
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds    = new Rectangle(0, 420, 500, 22)
            };
            canvas.Controls.Add(footer);

            // ── Pulse animation ───────────────────────────────────────
            _pulse = new System.Windows.Forms.Timer { Interval = 32 };
            _pulse.Tick += (s, e) =>
            {
                _pulsePhase += 0.06f;
                if (_pulsePhase > (float)(2 * Math.PI)) _pulsePhase -= (float)(2 * Math.PI);
                logo.ForeColor = InterpolateColor(
                    Gold,
                    Color.FromArgb(255, 220, 100),
                    (float)(Math.Sin(_pulsePhase) * 0.5 + 0.5));
                canvas.Invalidate(new Rectangle(100, 360, 300, 20)); // sparkle row
            };
            _pulse.Start();
            this.FormClosed += (s, e) => _pulse.Stop();

            // ── Actions ───────────────────────────────────────────────
            btnEnter.Click += Accept;
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) Accept(s, e); };
        }

        void Accept(object s, EventArgs e)
        {
            Accepted = true;
            _pulse.Stop();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ── Background with subtle grid + corner glow ─────────────────
        void PaintBackground(object s, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Corner gold glow
            using (var glow = new PathGradientBrush(new PointF[]
            {
                new PointF(250, 0), new PointF(500, 0),
                new PointF(500, 200), new PointF(250, 200)
            }))
            {
                glow.CenterPoint  = new PointF(500, 0);
                glow.CenterColor  = Color.FromArgb(22, Gold);
                glow.SurroundColors = new[] { Color.Transparent };
                g.FillRectangle(glow, 200, 0, 300, 200);
            }

            // Subtle dot-grid
            using (var dot = new SolidBrush(Color.FromArgb(12, Gold)))
            {
                for (int x = 20; x < 500; x += 28)
                    for (int y = 20; y < 460; y += 28)
                        g.FillEllipse(dot, x, y, 1.5f, 1.5f);
            }

            // Sparkle row under card
            float alpha = (float)(Math.Sin(_pulsePhase * 1.4f) * 0.5 + 0.5) * 55 + 10;
            using (var spark = new LinearGradientBrush(
                new Rectangle(80, 355, 340, 2),
                Color.Transparent, Color.Transparent,
                LinearGradientMode.Horizontal))
            {
                spark.LinearColors = new[]
                {
                    Color.FromArgb(0, Gold),
                    Color.FromArgb((int)alpha, Gold),
                    Color.FromArgb(0, Gold)
                };
                g.FillRectangle(spark, 80, 358, 340, 1);
            }
        }

        static Color InterpolateColor(Color a, Color b, float t)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        static void RoundRect(Panel p, int r)
        {
            var path = new GraphicsPath();
            path.AddArc(0, 0, r * 2, r * 2, 180, 90);
            path.AddArc(p.Width - r * 2, 0, r * 2, r * 2, 270, 90);
            path.AddArc(p.Width - r * 2, p.Height - r * 2, r * 2, r * 2, 0, 90);
            path.AddArc(0, p.Height - r * 2, r * 2, r * 2, 90, 90);
            path.CloseAllFigures();
            p.Region = new Region(path);
        }
    }
}
