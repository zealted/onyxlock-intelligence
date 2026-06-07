#pragma warning disable SYSLIB0014 // WebClient obsolete
#pragma warning disable SYSLIB0010 // FtpWebRequest obsolete
#pragma warning disable SYSLIB0001 // WebRequest obsolete
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecureLockApp
{
    public class OnyxPricingForm : Form
    {
        // ── BACKEND ───────────────────────────────────────────────────
        private const string SERVER_URL = "https://onyxlock-backend-1.onrender.com";

        // ── PALETTE ───────────────────────────────────────────────────
        private static readonly Color C_BG = Color.FromArgb(7, 7, 12);
        private static readonly Color C_SURFACE = Color.FromArgb(12, 12, 20);
        private static readonly Color C_CARD = Color.FromArgb(16, 16, 26);
        private static readonly Color C_CARD2 = Color.FromArgb(21, 21, 34);
        private static readonly Color C_BORDER = Color.FromArgb(36, 36, 55);
        private static readonly Color C_GOLD = Color.FromArgb(212, 175, 55);
        private static readonly Color C_GOLD2 = Color.FromArgb(245, 208, 96);
        private static readonly Color C_GOLDDIM = Color.FromArgb(139, 105, 20);
        private static readonly Color C_TEXT = Color.FromArgb(232, 229, 220);
        private static readonly Color C_MUTED = Color.FromArgb(130, 126, 112);
        private static readonly Color C_DIM = Color.FromArgb(62, 60, 50);
        private static readonly Color C_ACCENT = Color.FromArgb(18, 16, 30);

        // ── FONTS ─────────────────────────────────────────────────────
        private static readonly Font F_LOGO = new Font("Palatino Linotype", 13f, FontStyle.Bold);
        private static readonly Font F_TITLE = new Font("Palatino Linotype", 22f, FontStyle.Bold);
        private static readonly Font F_PLAN = new Font("Palatino Linotype", 14f, FontStyle.Bold);
        private static readonly Font F_PRICE = new Font("Palatino Linotype", 20f, FontStyle.Bold);
        private static readonly Font F_BODY = new Font("Segoe UI", 8f, FontStyle.Regular);
        private static readonly Font F_SMALL = new Font("Segoe UI", 7.5f, FontStyle.Regular);
        private static readonly Font F_BTN = new Font("Segoe UI", 8f, FontStyle.Bold);
        private static readonly Font F_MONO = new Font("Consolas", 7f, FontStyle.Bold);
        private static readonly Font F_MONO_SM = new Font("Consolas", 6.5f, FontStyle.Bold);

        // ── STATE ─────────────────────────────────────────────────────
        private string _billing = "monthly";
        private Button _btnMo, _btnQtr, _btnYr;
        private Panel _cardsPanel;
        private bool _layoutInProgress;

        // ── SCROLL (shake-free) ───────────────────────────────────────
        private DoubleBufferedPanel _scrollHost;
        private DoubleBufferedPanel _innerPanel;
        private VScrollBar _vbar;
        private int _scrollValue; // own cached value, no VScrollBar flicker

        // ── PARTICLES ─────────────────────────────────────────────────
        private System.Windows.Forms.Timer _particleTimer;
        private readonly List<Particle> _particles = new List<Particle>();
        private readonly Random _rng = new Random();
        private DoubleBufferedPanel _particleBg;
        private const int PARTICLE_COUNT = 55;

        private class Particle
        {
            public float X, Y, VX, VY, Size;
            public int Alpha;
        }

        private readonly bool _embedded;
        public event EventHandler<string> PlanSelected;

        // ── PLAN MODEL ────────────────────────────────────────────────
        private class Plan
        {
            public string Id, Name, Tier, Desc, BtnLabel, BtnStyle;
            public decimal Mo, Qtr, Yr;
            public bool Featured;
            public (string Text, bool Yes)[] Features;
        }

        private Plan[] _plans;

        // ═════════════════════════════════════════════════════════════
        //  DOUBLE-BUFFERED PANEL  — base for everything to kill flicker
        // ═════════════════════════════════════════════════════════════
        private class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                DoubleBuffered = true;
                SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw, true);
            }
        }

        // ═════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ═════════════════════════════════════════════════════════════
        public OnyxPricingForm() : this(false) { }

        public OnyxPricingForm(bool embedded)
        {
            _embedded = embedded;
            _plans = MakePlans();

            Text = "OnyxLock — Choose Your Plan";
            BackColor = C_BG;
            ForeColor = C_TEXT;
            Font = F_BODY;
            WindowState = FormWindowState.Maximized;
            FormBorderStyle = embedded ? FormBorderStyle.None : FormBorderStyle.Sizable;
            MinimumSize = new Size(960, 620);

            // Full double-buffer on the form itself
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            // Don't kill the whole app when this window closes
            // (Form1 is still running behind it)
            FormClosed += (s, e) => { };

            SuspendLayout();
            Build();
            ResumeLayout(false);

            Load += (s, e) =>
            {
                // Skip particles when embedded — they caused visible shaking
                // because the timer was invalidating the host Form1 on every tick.
                if (!_embedded)
                    InitParticles();
                RefreshLayout();
            };
        }

        // ═════════════════════════════════════════════════════════════
        //  PLAN DATA
        // ═════════════════════════════════════════════════════════════
        private Plan[] MakePlans() => new[]
        {
            new Plan {
                Id="free", Name="Free", Tier="STARTER",
                Desc="Core protection, zero cost forever.",
                Mo=0, Qtr=0, Yr=0,
                BtnLabel="Start Free", BtnStyle="ghost", Featured=false,
                Features=new[]{
                    ("Password lock screen",    true),  ("Failed-attempt tracking", true),
                    ("AES-256 encrypt (3/day)", true),  ("App blocker (2 apps)",    true),
                    ("Activity log (last 20)",  true),  ("Screenshot on intrusion", true),
                    ("PIN code unlock",         false), ("Webcam capture",          false),
                    ("Auto-lock timer",         false), ("Stealth mode",            false),
                }
            },
            new Plan {
                Id="standard", Name="Standard", Tier="ESSENTIAL",
                Desc="Complete protection for daily use.",
                Mo=4.99m, Qtr=13.99m, Yr=39.99m,
                BtnLabel="Get Standard", BtnStyle="outline", Featured=false,
                Features=new[]{
                    ("Everything in Free",         true), ("PIN + custom key unlock",    true),
                    ("Auto-lock timer",            true), ("Unlimited encryption",       true),
                    ("Webcam intruder capture",    true), ("Max-volume alarm",           true),
                    ("Full activity log & export", true), ("Folder hide & lock",         true),
                    ("Secure file shredder",       true), ("Stealth mode",               true),
                    ("Telegram alerts",            true), ("Crypto Feed: post 3/day",    true),
                }
            },
            new Plan {
                Id="pro", Name="Pro", Tier="ADVANCED",
                Desc="Advanced suite for power users & professionals.",
                Mo=12.99m, Qtr=34.99m, Yr=89.99m,
                BtnLabel="Get Pro", BtnStyle="gold", Featured=true,
                Features=new[]{
                    ("Everything in Standard",        true),
                    ("3 devices licensed",            true),
                    ("2-Factor Authentication",       true),
                    ("USB device blocking",           true),
                    ("Adaptive lock (ML risk)",       true),
                    ("Keylogger scanner",             true),
                    ("Ghost environment decoy",       true),
                    ("Risk score engine",             true),
                    ("Email alerts on intrusion",     true),
                    ("Crypto Feed: unlimited posts",  true),
                    ("Priority support",              true),
                }
            },
            new Plan {
                Id="enterprise", Name="Enterprise", Tier="UNLIMITED",
                Desc="Full control for organisations & teams.",
                Mo=49.99m, Qtr=129m, Yr=499m,
                BtnLabel="Contact Sales", BtnStyle="outline", Featured=false,
                Features=new[]{
                    ("Everything in Pro",             true),
                    ("Unlimited devices",             true),
                    ("Remote wipe trigger",           true),
                    ("GPS log on breach",             true),
                    ("Threat intelligence feed",      true),
                    ("Dedicated account manager",     true),
                    ("Custom SLA & contract",         true),
                    ("Admin dashboard",               true),
                    ("Cloud vault backup",            true),
                    ("White-label / custom brand",    true),
                }
            },
        };

        // ═════════════════════════════════════════════════════════════
        //  PARTICLES
        // ═════════════════════════════════════════════════════════════
        private void InitParticles()
        {
            _particles.Clear();
            for (int i = 0; i < PARTICLE_COUNT; i++)
                _particles.Add(SpawnParticle(true));

            _particleTimer = new System.Windows.Forms.Timer { Interval = 33 };
            _particleTimer.Tick += (s, e) =>
            {
                int W = this.Width;
                int H = this.Height;
                foreach (var p in _particles)
                {
                    p.X += p.VX; p.Y += p.VY;
                    if (p.X < 0 || p.X > W || p.Y < 0 || p.Y > H)
                    {
                        var np = SpawnParticle(false);
                        p.X = np.X; p.Y = np.Y; p.VX = np.VX; p.VY = np.VY;
                    }
                }
                // SHAKE FIX: only invalidate the particle panel — never the whole form
                if (_particleBg != null && !_particleBg.IsDisposed)
                    _particleBg.Invalidate();
            };
            _particleTimer.Start();  // FIX11: was missing — timer was created but never started
        }

        private Particle SpawnParticle(bool anywhere)
        {
            int W = _particleBg?.Width ?? Width;
            int H = _particleBg?.Height ?? Height;
            float speed = (float)(_rng.NextDouble() * 0.4 + 0.1);
            float angle = (float)(_rng.NextDouble() * Math.PI * 2);
            return new Particle
            {
                X = anywhere ? _rng.Next(Math.Max(1, W)) : (float)(_rng.Next(4) == 0 ? _rng.Next(Math.Max(1, W)) : (_rng.Next(2) == 0 ? 0 : W)),
                Y = anywhere ? _rng.Next(Math.Max(1, H)) : (float)_rng.Next(Math.Max(1, H)),
                VX = (float)Math.Cos(angle) * speed,
                VY = (float)Math.Sin(angle) * speed,
                Size = (float)(_rng.NextDouble() * 2.5 + 1),
                Alpha = _rng.Next(80, 180),
            };
        }

        private void DrawParticles(Graphics g, int W, int H)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            const float CONNECT_DIST = 110f;
            for (int i = 0; i < _particles.Count; i++)
            {
                var a = _particles[i];
                for (int j = i + 1; j < _particles.Count; j++)
                {
                    var b = _particles[j];
                    float dx = a.X - b.X, dy = a.Y - b.Y;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (d < CONNECT_DIST)
                    {
                        int alpha = (int)(55 * (1 - d / CONNECT_DIST));
                        using (var pen = new Pen(Color.FromArgb(alpha, C_GOLD), 0.6f))
                            g.DrawLine(pen, a.X, a.Y, b.X, b.Y);
                    }
                }
            }
            foreach (var p in _particles)
                using (var br = new SolidBrush(Color.FromArgb(p.Alpha, C_GOLD)))
                    g.FillEllipse(br, p.X - p.Size / 2, p.Y - p.Size / 2, p.Size, p.Size);
        }

        // ═════════════════════════════════════════════════════════════
        //  BUILD  — correct Z-order: content first, bg behind
        // ═════════════════════════════════════════════════════════════
        private void Build()
        {
            // ── Scrollbar ─────────────────────────────────────────────────
            _vbar = new VScrollBar
            {
                Dock = DockStyle.Right,
                LargeChange = 120,
                SmallChange = 40,
                Minimum = 0,
                Maximum = 120,
            };
            _vbar.Scroll += OnVBarScroll;
            Controls.Add(_vbar);

            // ── Scroll host ───────────────────────────────────────────────
            _scrollHost = new DoubleBufferedPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = false,
                BackColor = Color.Transparent,
            };
            _scrollHost.MouseWheel += OnMouseWheel;
            _scrollHost.Resize += (s, e) =>
            {
              
                _scrollHost.BeginInvoke(new Action(() =>
                {
                    if (!_layoutInProgress) RefreshLayout();
                }));
            };
            Controls.Add(_scrollHost);

            // ── Inner panel ───────────────────────────────────────────────
            _innerPanel = new DoubleBufferedPanel { BackColor = Color.Transparent };
            _scrollHost.Controls.Add(_innerPanel);

            _innerPanel.Controls.Add(BuildHero());
            _innerPanel.Controls.Add(BuildTrustBar());

            _cardsPanel = new DoubleBufferedPanel { BackColor = Color.Transparent };
            _innerPanel.Controls.Add(_cardsPanel);

            _innerPanel.Controls.Add(BuildKeyBar());
            _innerPanel.Controls.Add(BuildTable());
            _innerPanel.Controls.Add(BuildFAQSection());
            _innerPanel.Controls.Add(BuildCTA());
            _innerPanel.Controls.Add(BuildFooter());

            // ── Particle background ───────────────────────────────────────
            // SHAKE FIX: always use a dedicated _particleBg panel — never invalidate
            // the whole form.  Calling this.Invalidate() every 33 ms forces Windows to
            // repaint every child control (scroll panel, cards, labels) causing the
            // visible shake/vibration regardless of double-buffering on those panels.
            _particleBg = new DoubleBufferedPanel
            {
                Bounds = new Rectangle(0, 0, this.Width, this.Height),
                BackColor = C_BG,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
            };
            _particleBg.Paint += (s, e) =>
            {
                e.Graphics.Clear(C_BG);
                DrawParticles(e.Graphics, _particleBg.Width, _particleBg.Height);
            };
            // Keep the particle panel filling the form on resize
            this.Resize += (s, e) =>
            {
                if (_particleBg != null && !_particleBg.IsDisposed)
                    _particleBg.Bounds = new Rectangle(0, 0, this.Width, this.Height);
            };
            this.Controls.Add(_particleBg);
            _particleBg.SendToBack();   // all UI panels stay on top

            this.BackColor = C_BG;
        }

        // ═════════════════════════════════════════════════════════════
        //  SCROLL  — shake-free: use cached int, one Top assignment
        // ═════════════════════════════════════════════════════════════
        private void OnVBarScroll(object sender, ScrollEventArgs e)
        {
            _scrollValue = e.NewValue;
            _innerPanel.Top = -_scrollValue;
        }

        private void OnMouseWheel(object sender, MouseEventArgs e)
        {
            int max = Math.Max(0, _innerPanel.Height - _scrollHost.ClientSize.Height);
            _scrollValue = Math.Max(0, Math.Min(max, _scrollValue - e.Delta / 3));

            _vbar.Scroll -= OnVBarScroll;
            _vbar.Value = Math.Min(_vbar.Maximum - _vbar.LargeChange + 1,
                          Math.Max(_vbar.Minimum, _scrollValue));
            _vbar.Scroll += OnVBarScroll;

            _innerPanel.Top = -_scrollValue;
        }

        private void ApplyScroll()
        {
            _innerPanel.Top = -_scrollValue;
        }

        // ═════════════════════════════════════════════════════════════
        //  REFRESH LAYOUT — recalculates all section positions
        // ═════════════════════════════════════════════════════════════
        private void RefreshLayout()
        {
            if (_layoutInProgress || _scrollHost == null || _innerPanel == null) return;
            _layoutInProgress = true;
            // FIX11: suspend layout on the inner panel and scroll host to batch all
            // position changes into one repaint, eliminating the visible shake.
            _innerPanel.SuspendLayout();
            _scrollHost.SuspendLayout();
            try
            {
                int w = Math.Max(1, _scrollHost.ClientSize.Width);
                _innerPanel.Width = w;

                foreach (Control c in _innerPanel.Controls)
                    c.Width = w;

                BuildCards(w);

                int y = 0;
                foreach (Control c in _innerPanel.Controls)
                {
                    c.Location = new Point(0, y);
                    y += c.Height;
                }
                _innerPanel.Height = y;

                int viewH = _scrollHost.ClientSize.Height;
                int maxScroll = Math.Max(0, _innerPanel.Height - viewH);

                _vbar.Maximum = Math.Max(_vbar.LargeChange, maxScroll + _vbar.LargeChange);
                _vbar.Enabled = maxScroll > 0;

                if (_scrollValue > maxScroll)
                {
                    _scrollValue = maxScroll;
                    _vbar.Value = Math.Min(_vbar.Maximum - _vbar.LargeChange + 1, _scrollValue);
                    ApplyScroll();
                }
            }
            finally
            {
                _layoutInProgress = false;
                _innerPanel.ResumeLayout(false);
                _scrollHost.ResumeLayout(false);
                _innerPanel.Invalidate();
            }
        }

        // ═════════════════════════════════════════════════════════════
        //  HERO  — fixed: togRow width always synced, text not clipped
        // ═════════════════════════════════════════════════════════════
        private Panel BuildHero()
        {
            var hero = new DoubleBufferedPanel { Height = 218, BackColor = Color.Transparent };

            hero.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                int W = hero.Width;

                var triPts = new PointF[]
                {
            new PointF(W / 2f, -20),
            new PointF(W / 2f + 340, 130),
            new PointF(W / 2f - 340, 130),
                };
                try
                {
                    using (var gb = new PathGradientBrush(triPts))
                    {
                        gb.CenterColor = Color.FromArgb(28, C_GOLD);
                        gb.SurroundColors = new[] { Color.Transparent };
                        g.FillPolygon(gb, triPts);
                    }
                }
                catch { }

                string badge = "★  CHOOSE YOUR PROTECTION TIER";
                var badgeSz = TextRenderer.MeasureText(badge, F_MONO_SM);
                int bx = Math.Max(8, (W - badgeSz.Width - 28) / 2);
                var bRect = new Rectangle(bx, 22, Math.Min(badgeSz.Width + 28, W - bx - 8), 20);
                using (var gp = RRP(bRect, 10))
                using (var fill = new SolidBrush(Color.FromArgb(22, C_GOLD)))
                using (var pen = new Pen(Color.FromArgb(60, C_GOLD), 1f))
                { g.FillPath(fill, gp); g.DrawPath(pen, gp); }
                TextRenderer.DrawText(g, badge, F_MONO_SM, new Point(bx + 14, 25), C_GOLD);

                string t1 = "Lock. Encrypt. ";
                string t2 = "Defend.";
                var s1 = TextRenderer.MeasureText(t1, F_TITLE);
                var s2 = TextRenderer.MeasureText(t2, F_TITLE);
                int tx = Math.Max(8, (W - s1.Width - s2.Width + 16) / 2);
                TextRenderer.DrawText(g, t1, F_TITLE, new Point(tx, 54), C_TEXT);
                TextRenderer.DrawText(g, t2, F_TITLE, new Point(tx + s1.Width - 8, 54), C_GOLD);

                string sub = "Full Windows security in one app — protect what matters most with military-grade tools.";
                var subF = new Font("Segoe UI", 8.5f, FontStyle.Regular);
                var subS = TextRenderer.MeasureText(sub, subF);
                int subX = Math.Max(8, (W - subS.Width) / 2);
                TextRenderer.DrawText(g, sub, subF, new Point(subX, 102), C_MUTED);
            };

            // ── Billing toggle row ────────────────────────────────────────
            var togRow = new Panel
            {
                Location = new Point(0, 164),
                Height = 48,
                BackColor = Color.Transparent,
            };

            var togBg = new DoubleBufferedPanel
            {
                Size = new Size(260, 32),
                BackColor = Color.FromArgb(18, 18, 28),
            };
            togBg.Paint += (s, e) =>
            {
                using (var path = RRP(new Rectangle(0, 0, togBg.Width - 1, togBg.Height - 1), 8))
                using (var pen = new Pen(Color.FromArgb(50, C_GOLD), 1f))
                    e.Graphics.DrawPath(pen, path);
            };

            _btnMo = TogBtn("Monthly", _billing == "monthly");
            _btnQtr = TogBtn("Quarterly", _billing == "quarterly");
            _btnYr = TogBtn("Yearly", _billing == "yearly");

            _btnMo.Size = _btnQtr.Size = _btnYr.Size = new Size(82, 26);
            _btnMo.Location = new Point(2, 3);
            _btnQtr.Location = new Point(88, 3);
            _btnYr.Location = new Point(174, 3);

            _btnMo.Click += (s, e) => SetBilling("monthly");
            _btnQtr.Click += (s, e) => SetBilling("quarterly");
            _btnYr.Click += (s, e) => SetBilling("yearly");

            togBg.Controls.AddRange(new Control[] { _btnMo, _btnQtr, _btnYr });

            hero.Resize += (s, e) =>
            {
                togRow.Width = hero.Width;
                togBg.Left = Math.Max(0, (togRow.Width - togBg.Width) / 2);
            };

            togBg.Top = (togRow.Height - togBg.Height) / 2;
            togRow.Controls.Add(togBg);
            hero.Controls.Add(togRow);

            return hero;
        }

        // ═════════════════════════════════════════════════════════════
        //  TRUST BAR  — text now centred properly at all widths
        // ═════════════════════════════════════════════════════════════
        private Panel BuildTrustBar()
        {
            var bar = new DoubleBufferedPanel { Height = 36, BackColor = Color.FromArgb(200, 10, 10, 17) };
            bar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                int W = bar.Width;

                using (var p = new Pen(Color.FromArgb(28, C_GOLD), 1f))
                {
                    g.DrawLine(p, 0, 0, W, 0);
                    g.DrawLine(p, 0, bar.Height - 1, W, bar.Height - 1);
                }

                string[] items = {
                    "◆  AES-256 Encryption", "◆  7-Day Free Trial",
                    "◆  Windows 10 & 11",    "◆  Stripe Payments",
                    "◆  No Card for Trial"
                };
                int totalW = 0;
                foreach (var it in items)
                    totalW += TextRenderer.MeasureText(it, F_MONO_SM).Width + 32;

                int ix = Math.Max(12, (W - totalW) / 2);
                foreach (var it in items)
                {
                    var sz = TextRenderer.MeasureText(it, F_MONO_SM);
                    string dot = "◆";
                    int dw = TextRenderer.MeasureText(dot + "  ", F_MONO_SM).Width - 4;
                    string txt = it.Substring(2);
                    TextRenderer.DrawText(g, dot, F_MONO_SM, new Point(ix, 10), Color.FromArgb(90, C_GOLD));
                    TextRenderer.DrawText(g, txt, F_MONO_SM, new Point(ix + dw, 10), C_MUTED);
                    ix += sz.Width + 32;
                }
            };
            return bar;
        }

        // ═════════════════════════════════════════════════════════════
        //  PLAN CARDS  — all cards same height, button always visible
        // ═════════════════════════════════════════════════════════════
        private void BuildCards(int totalWidth)
        {
            if (_cardsPanel == null) return;
            _cardsPanel.SuspendLayout();
            _cardsPanel.Controls.Clear();

            const int PAD = 20;
            const int GAP = 14;
            const int COLS = 4;

            int availW = Math.Max(1, totalWidth - PAD * 2 - GAP * (COLS - 1));
            int cardW = Math.Max(180, availW / COLS);
            int rowW = cardW * COLS + GAP * (COLS - 1);
            int startX = Math.Max(PAD, (totalWidth - rowW) / 2);

            // Measure tallest card first so all cards share same height
            int maxCardH = 0;
            var heights = new int[_plans.Length];
            for (int i = 0; i < _plans.Length; i++)
            {
                heights[i] = MeasureCardHeight(_plans[i], cardW);
                if (heights[i] > maxCardH) maxCardH = heights[i];
            }

            for (int i = 0; i < _plans.Length; i++)
            {
                var card = BuildCard(_plans[i], cardW, maxCardH);
                card.Location = new Point(startX + i * (cardW + GAP), 16);
                _cardsPanel.Controls.Add(card);
            }

            _cardsPanel.Height = maxCardH + 36;
            _cardsPanel.ResumeLayout(false);
            _cardsPanel.Invalidate();
        }

        private int MeasureCardHeight(Plan plan, int w)
        {
            int y = 14;
            if (plan.Featured) y += 28;   // MOST POPULAR badge
            y += 16;                       // tier
            y += 28;                       // name
            y += 22;                       // desc
            y += 32;                       // price
            y += (_billing != "monthly" && Price(plan) != 0m) ? 24 : 6; // save pill
            y += 14;                       // divider
            y += plan.Features.Length * 20;// features
            y += 52;                       // button + bottom pad
            return Math.Max(y, 340);
        }

        private Panel BuildCard(Plan plan, int w, int h)
        {
            decimal price = Price(plan);
            bool isFree = price == 0m;

            var card = new DoubleBufferedPanel
            {
                Size = new Size(w, h),
                BackColor = Color.Transparent,
                Cursor = Cursors.Default,
            };

            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);

                // Glass base
                using (var path = RRP(rect, 12))
                using (var fill = new SolidBrush(plan.Featured
                    ? Color.FromArgb(210, 28, 20, 50)
                    : Color.FromArgb(210, 18, 18, 30)))
                    g.FillPath(fill, path);

                // Top gloss
                using (var gp = RRP(new Rectangle(1, 1, card.Width - 2, card.Height / 2), 12))
                using (var gloss = new LinearGradientBrush(
                    new Point(0, 0), new Point(0, card.Height / 2),
                    Color.FromArgb(35, 255, 255, 255), Color.FromArgb(0, 255, 255, 255)))
                    g.FillPath(gloss, gp);

                // Rim line
                using (var rimPen = new Pen(Color.FromArgb(60, 255, 255, 255), 1f))
                    g.DrawLine(rimPen, 13, 1, card.Width - 13, 1);

                // Border
                using (var path = RRP(rect, 12))
                using (var pen = new Pen(plan.Featured ? C_GOLD : Color.FromArgb(50, 255, 255, 255),
                                          plan.Featured ? 1.5f : 1f))
                    g.DrawPath(pen, path);

                // Gold top bar for featured
                if (plan.Featured)
                {
                    var cb = new ColorBlend(5)
                    {
                        Colors = new[] { Color.Transparent, Color.FromArgb(100, C_GOLD), C_GOLD, Color.FromArgb(100, C_GOLD), Color.Transparent },
                        Positions = new[] { 0f, 0.2f, 0.5f, 0.8f, 1f },
                    };
                    using (var gb = new LinearGradientBrush(new Point(0, 0), new Point(card.Width, 0),
                        Color.Transparent, Color.Transparent))
                    { gb.InterpolationColors = cb; g.FillRectangle(gb, 2, 0, card.Width - 4, 2); }

                    using (var glow = new SolidBrush(Color.FromArgb(10, 212, 175, 55)))
                        g.FillRectangle(glow, 2, 2, card.Width - 4, 80);
                }
            };

            int y = 14;

            // MOST POPULAR badge
            if (plan.Featured)
            {
                var badge = new DoubleBufferedPanel
                {
                    Location = new Point(14, y),
                    Size = new Size(w - 28, 20),
                    BackColor = Color.Transparent,
                };
                badge.Paint += (ss, ee) =>
                {
                    var g = ee.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var gp = RRP(new Rectangle(0, 0, badge.Width - 1, badge.Height - 1), 10))
                    using (var fill = new SolidBrush(C_GOLD))
                        g.FillPath(fill, gp);
                    string txt = "★  MOST POPULAR";
                    var sz = TextRenderer.MeasureText(txt, F_MONO_SM);
                    TextRenderer.DrawText(ee.Graphics, txt, F_MONO_SM,
                        new Point((badge.Width - sz.Width) / 2, 2), Color.Black);
                };
                card.Controls.Add(badge);
                y += 28;
            }

            // Tier label
            var tierLbl = MkLbl(plan.Tier, F_MONO_SM, plan.Featured ? C_GOLDDIM : C_DIM);
            tierLbl.Location = new Point(16, y); tierLbl.AutoSize = true;
            card.Controls.Add(tierLbl);
            y += 16;

            // Name
            var nameLbl = MkLbl(plan.Name, F_PLAN, plan.Featured ? C_GOLD : C_TEXT);
            nameLbl.Location = new Point(14, y); nameLbl.AutoSize = true;
            card.Controls.Add(nameLbl);
            y += 28;

            // Description — fixed width so it never overflows card
            var descLbl = new Label
            {
                Text = plan.Desc,
                Font = F_SMALL,
                ForeColor = C_MUTED,
                BackColor = Color.Transparent,
                Location = new Point(16, y),
                Size = new Size(w - 32, 16),
                AutoSize = false,
            };
            card.Controls.Add(descLbl);
            y += 22;

            // Price
            string priceStr = isFree ? "Free" : "$" + price.ToString("F2");
            var priceLbl = MkLbl(priceStr, F_PRICE, isFree ? C_GOLD : C_TEXT);
            priceLbl.Location = new Point(14, y); priceLbl.AutoSize = true;
            card.Controls.Add(priceLbl);
            if (!isFree)
            {
                string per = _billing == "yearly" ? "/yr" : _billing == "quarterly" ? "/3mo" : "/mo";
                var perLbl = MkLbl(per, F_SMALL, C_DIM);
                int prW = TextRenderer.MeasureText(priceStr, F_PRICE).Width;
                perLbl.Location = new Point(16 + prW, y + 12); perLbl.AutoSize = true;
                card.Controls.Add(perLbl);
            }
            y += 32;
            // Save pill
            if (!isFree && _billing != "monthly")
            {
                string note = _billing == "yearly" ? "Save 35% — billed annually" : "Save 10% — billed quarterly";
                var savePnl = new DoubleBufferedPanel
                {
                    Location = new Point(14, y),
                    Size = new Size(w - 28, 18),
                    BackColor = Color.Transparent,
                };
                savePnl.Paint += (ss, ee) =>
                {
                    var g = ee.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    // measure text first, expand pill if needed
                    var textSz = TextRenderer.MeasureText(note, F_MONO_SM);
                    int pillW = Math.Min(savePnl.Width - 1, Math.Max(textSz.Width + 16, 10));
                    using (var gp = RRP(new Rectangle(0, 0, pillW, savePnl.Height - 1), 8))
                    using (var fill = new SolidBrush(Color.FromArgb(16, C_GOLD)))
                    using (var pen = new Pen(Color.FromArgb(40, C_GOLD), 1f))
                    { g.FillPath(fill, gp); g.DrawPath(pen, gp); }
                    TextRenderer.DrawText(ee.Graphics, note, F_MONO_SM,
                        new Rectangle(8, 2, savePnl.Width - 10, savePnl.Height - 2),
                        C_GOLD, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                };
                card.Controls.Add(savePnl);
                y += 24;
            }
            else { y += 6; }

            // Divider
            var div = new DoubleBufferedPanel
            {
                Location = new Point(14, y),
                Size = new Size(w - 28, 1),
                BackColor = Color.Transparent,
            };
            div.Paint += (ss, ee) =>
            {
                using (var pen = new Pen(Color.FromArgb(plan.Featured ? 55 : 35, C_GOLD), 1f))
                    ee.Graphics.DrawLine(pen, 0, 0, div.Width, 0);
            };
            card.Controls.Add(div);
            y += 14;

            // Feature rows — all shown, none truncated
            foreach (var (feat, yes) in plan.Features)
            {
                var row = new DoubleBufferedPanel
                {
                    Location = new Point(14, y),
                    Size = new Size(w - 28, 20),
                    BackColor = Color.Transparent,
                };
                bool yesCopy = yes;
                string featCopy = feat;
                row.Paint += (ss, ee) =>
                {
                    var g = ee.Graphics;
                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    string mark = yesCopy ? "✓" : "–";
                    Color mc = yesCopy ? C_GOLD : C_DIM;
                    TextRenderer.DrawText(g, mark, new Font("Segoe UI", 8f, yesCopy ? FontStyle.Bold : FontStyle.Regular), new Point(0, 2), mc);
                    TextRenderer.DrawText(g, featCopy, F_SMALL, new Point(18, 2), yesCopy ? Color.FromArgb(200, 196, 178) : C_DIM);
                };
                card.Controls.Add(row);
                y += 20;
            }

            // CTA button — pinned to bottom, always visible
            var btn = new Button
            {
                Text = plan.BtnLabel,
                Size = new Size(w - 28, 34),
                Location = new Point(14, h - 48),
                FlatStyle = FlatStyle.Flat,
                Font = F_BTN,
                Cursor = Cursors.Hand,
            };
            ApplyBtnStyle(btn, plan.BtnStyle);
            btn.Click += (s, e) => OnPlanChosen(plan);
            card.Controls.Add(btn);

            return card;
        }

        private void ApplyBtnStyle(Button btn, string style)
        {
            switch (style)
            {
                case "gold":
                    btn.BackColor = C_GOLD; btn.ForeColor = Color.Black;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.MouseOverBackColor = C_GOLD2;
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(180, 150, 40);
                    break;
                case "outline":
                    btn.BackColor = Color.Transparent; btn.ForeColor = C_TEXT;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(55, C_GOLD);
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(18, 212, 175, 55);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(28, 212, 175, 55);
                    break;
                default: // ghost
                    btn.BackColor = Color.FromArgb(14, 255, 255, 255); btn.ForeColor = C_MUTED;
                    btn.FlatAppearance.BorderColor = C_BORDER;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 255, 255, 255);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 255, 255, 255);
                    break;
            }
        }

        // ═════════════════════════════════════════════════════════════
        //  LICENSE KEY BAR  — fixed centring at all widths
        // ═════════════════════════════════════════════════════════════
        private Panel BuildKeyBar()
        {
            var bar = new DoubleBufferedPanel { BackColor = Color.FromArgb(200, 12, 12, 20), Height = 60 };
            bar.Paint += (s, e) =>
            {
                using (var p = new Pen(Color.FromArgb(28, C_GOLD), 1f))
                {
                    e.Graphics.DrawLine(p, 0, 0, bar.Width, 0);
                    e.Graphics.DrawLine(p, 0, bar.Height - 1, bar.Width, bar.Height - 1);
                }
            };

            // Use a centred inner panel so resizing doesn't misalign controls
            var inner = new Panel { BackColor = Color.Transparent, Height = 60, Width = 600 };
            bar.Resize += (s, e) =>
            {
                inner.Left = Math.Max(0, (bar.Width - inner.Width) / 2);
                inner.Top = 0;
            };

            var lbl = MkLbl("Already have a license key?", F_SMALL, C_MUTED);
            lbl.Location = new Point(0, 20);

            var keyBox = new TextBox
            {
                Location = new Point(208, 18),
                Size = new Size(220, 24),
                BackColor = C_CARD2,
                ForeColor = C_DIM,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 8f),
                Text = "ONYX-XXXX-XXXX-XXXX",
            };
            const string KEY_PH = "ONYX-XXXX-XXXX-XXXX";
            keyBox.Enter += (s, e) => { if (keyBox.Text == KEY_PH) { keyBox.Text = ""; keyBox.ForeColor = C_TEXT; } };
            keyBox.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(keyBox.Text)) { keyBox.Text = KEY_PH; keyBox.ForeColor = C_DIM; } };

            var actBtn = new Button
            {
                Text = "Activate",
                Location = new Point(438, 17),
                Size = new Size(84, 26),
                BackColor = C_GOLD,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = F_BTN,
                Cursor = Cursors.Hand,
            };
            actBtn.FlatAppearance.BorderSize = 0;
            actBtn.FlatAppearance.MouseOverBackColor = C_GOLD2;
            actBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(180, 150, 40);

            var statusLbl = MkLbl("", F_SMALL, Color.MediumSeaGreen);
            statusLbl.Location = new Point(532, 21);

            actBtn.Click += (s, e) =>
            {
                string key = keyBox.Text.Trim().ToUpper();
                if (string.IsNullOrEmpty(key) || key == KEY_PH)
                { statusLbl.Text = "✗  Enter a key first"; statusLbl.ForeColor = Color.IndianRed; return; }
                string plan = ResolveKey(key);
                if (plan == null)
                { statusLbl.Text = "✗  Invalid key"; statusLbl.ForeColor = Color.IndianRed; return; }
                int days = _billing == "yearly" ? 365 : _billing == "quarterly" ? 90 : 30;
                SaveLicense(key, plan, plan == "Free" ? 36500 : days);
                statusLbl.Text = "✓  " + plan + " activated";
                statusLbl.ForeColor = Color.MediumSeaGreen;
            };

            inner.Controls.AddRange(new Control[] { lbl, keyBox, actBtn, statusLbl });
            bar.Controls.Add(inner);
            // trigger initial centre
            bar.Resize += (s, e) => inner.Left = Math.Max(0, (bar.Width - inner.Width) / 2);
            return bar;
        }

        private string ResolveKey(string k)
        {
            if (string.IsNullOrEmpty(k)) return null;
            if (k.StartsWith("ONYX-FREE", StringComparison.Ordinal)) return "Free";
            if (k.StartsWith("ONYX-STD", StringComparison.Ordinal)) return "Standard";
            if (k.StartsWith("ONYX-PRO", StringComparison.Ordinal)) return "Pro";
            if (k.StartsWith("ONYX-ENT", StringComparison.Ordinal)) return "Enterprise";
            return null;
        }

        private void SaveLicense(string key, string plan, int days)
        {
            try
            {
                Directory.CreateDirectory(@"C:\ProgramData\OnyxLock\");
                File.WriteAllLines(@"C:\ProgramData\OnyxLock\license.dat",
                    new[] { key, plan, DateTime.Now.AddDays(days).ToString("yyyy-MM-dd") });
            }
            catch (UnauthorizedAccessException)
            { MessageBox.Show("Could not save license — run as administrator.", "License Save Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex)
            { MessageBox.Show("License save failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ═════════════════════════════════════════════════════════════
        //  COMPARE TABLE  — canvas always fills width, text not clipped
        // ═════════════════════════════════════════════════════════════
        private Panel BuildTable()
        {
            var rows = new (string feat, string fr, string st, string pr, string en, bool cat)[]
            {
                ("LOCK SCREEN",             "", "","","", true),
                ("Password lock screen",    "✓","✓","✓","✓",false),
                ("PIN code unlock",         "—","✓","✓","✓",false),
                ("Custom unlock key",       "—","✓","✓","✓",false),
                ("Auto-lock timer",         "—","✓","✓","✓",false),
                ("2-Factor Authentication", "—","—","✓","✓",false),
                ("FILE SECURITY",           "", "","","", true),
                ("AES-256 encryption",      "3/day","✓","✓","✓",false),
                ("Folder hide & lock",      "—","✓","✓","✓",false),
                ("7-pass secure shredder",  "—","✓","✓","✓",false),
                ("Cloud vault backup",      "—","—","✓","✓",false),
                ("INTRUDER DEFENSE",        "", "","","", true),
                ("Failed-attempt tracking", "✓","✓","✓","✓",false),
                ("Screenshot on breach",    "✓","✓","✓","✓",false),
                ("Webcam capture",          "—","✓","✓","✓",false),
                ("Max-volume alarm",        "—","✓","✓","✓",false),
                ("Panic mode (F12×3)",      "—","—","✓","✓",false),
                ("Remote wipe trigger",     "—","—","—","✓",false),
                ("APP & SYSTEM LOCK",       "", "","","", true),
                ("App blocker",             "2 apps","✓","✓","✓",false),
                ("Stealth mode",            "—","✓","✓","✓",false),
                ("USB device blocking",     "—","—","✓","✓",false),
                ("Network guard",           "—","—","✓","✓",false),
                ("INTELLIGENCE & AI",       "", "","","", true),
                ("AI Cipher Educator",      "✓","✓","✓","✓",false),
                ("Keylogger scanner",       "—","✓","✓","✓",false),
                ("Adaptive lock (ML risk)", "—","—","✓","✓",false),
                ("Ghost environment decoy", "—","—","✓","✓",false),
                ("Risk score engine",       "—","✓","✓","✓",false),
                ("GPS location log",        "—","—","✓","✓",false),
                ("Threat intelligence",     "—","—","✓","✓",false),
                ("LICENSING",               "", "","","", true),
                ("Devices",                 "1","1","3","∞",false),
                ("Priority support",        "—","—","✓","✓",false),
                ("White-label / resell",    "—","—","—","✓",false),
            };

            const int ROW_H = 28;
            const int CAT_H = 28;
            const int HEAD_H = 36;
            const int PAD_X = 28;
            const int SEC_H = 68;

            int totalRowPx = 0;
            foreach (var r in rows) totalRowPx += r.cat ? CAT_H : ROW_H;
            int canvasH = HEAD_H + totalRowPx + 4;
            int wrapH = SEC_H + canvasH + 24;

            var wrap = new DoubleBufferedPanel { BackColor = Color.Transparent, Height = wrapH };

            var headTitle = new Label
            {
                Text = "Compare All Features",
                Font = new Font("Palatino Linotype", 14f, FontStyle.Bold),
                ForeColor = C_TEXT,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 40,
                Dock = DockStyle.Top,
            };
            var headSub = new Label
            {
                Text = "Every plan, every feature — side by side.",
                Font = F_SMALL,
                ForeColor = C_MUTED,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 26,
                Dock = DockStyle.Top,
            };

            var canvas = new DoubleBufferedPanel
            {
                BackColor = Color.FromArgb(210, 16, 16, 26),
                Location = new Point(0, SEC_H),
                Height = canvasH,
            };
            // Canvas always fills wrap width
            wrap.Resize += (s, e) =>
            {
                canvas.Width = wrap.Width;
                canvas.Invalidate();
            };

            canvas.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                int W = canvas.ClientSize.Width;
                int iW = Math.Max(1, W - PAD_X * 2);
                int featW = (int)(iW * 0.38);
                int valW = Math.Max(1, (iW - featW) / 4);

                int[] colX = new int[5];
                colX[0] = PAD_X;
                for (int c = 1; c <= 4; c++) colX[c] = PAD_X + featW + valW * (c - 1);
                int[] colWs = { featW, valW, valW, valW, valW };
                string[] headers = { "FEATURE", "FREE", "STANDARD", "PRO  ★", "ENTERPRISE" };

                // Header row
                using (var hBr = new SolidBrush(Color.FromArgb(200, 12, 12, 20)))
                    g.FillRectangle(hBr, 0, 0, W, HEAD_H);

                for (int c = 0; c < 5; c++)
                {
                    Color hFore = headers[c].StartsWith("PRO") ? C_GOLD : C_MUTED;
                    var hRect = new Rectangle(colX[c], 0, colWs[c], HEAD_H);
                    TextRenderer.DrawText(g, headers[c], F_MONO, hRect, hFore,
                        TextFormatFlags.VerticalCenter |
                        (c == 0 ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter));
                }
                using (var p = new Pen(Color.FromArgb(55, C_GOLD), 1f))
                    g.DrawLine(p, 0, HEAD_H - 1, W, HEAD_H - 1);

                // Data rows
                int ry = HEAD_H;
                foreach (var row in rows)
                {
                    int rH = row.cat ? CAT_H : ROW_H;
                    var vals = new[] { row.feat, row.fr, row.st, row.pr, row.en };

                    using (var br = new SolidBrush(row.cat
                        ? Color.FromArgb(160, 12, 12, 20)
                        : Color.FromArgb(160, 16, 16, 26)))
                        g.FillRectangle(br, 0, ry, W, rH);

                    using (var p = new Pen(Color.FromArgb(row.cat ? 35 : 18, C_GOLD), 1f))
                        g.DrawLine(p, PAD_X, ry + rH - 1, W - PAD_X, ry + rH - 1);

                    for (int c = 0; c < 5; c++)
                    {
                        string v = vals[c];
                        Color fore; Font font; TextFormatFlags tf;

                        if (row.cat)
                        { fore = C_GOLDDIM; font = F_MONO; tf = TextFormatFlags.VerticalCenter | TextFormatFlags.Left; }
                        else if (c == 0)
                        { fore = C_TEXT; font = F_SMALL; tf = TextFormatFlags.VerticalCenter | TextFormatFlags.Left; }
                        else
                        {
                            fore = v == "✓" ? C_GOLD : v == "—" ? C_DIM : Color.FromArgb(215, 145, 28);
                            font = v == "✓" ? new Font("Segoe UI", 8f, FontStyle.Bold) : F_SMALL;
                            tf = TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter;
                        }
                        TextRenderer.DrawText(g, v, font,
                            new Rectangle(colX[c], ry + 1, colWs[c], rH - 2), fore, tf);

                        if (!row.cat && c > 0)
                            using (var p = new Pen(Color.FromArgb(18, C_BORDER), 1f))
                                g.DrawLine(p, colX[c], ry + 4, colX[c], ry + rH - 4);
                    }
                    ry += rH;
                }

                using (var p = new Pen(Color.FromArgb(40, C_GOLD), 1f))
                    g.DrawRectangle(p, 0, 0, W - 1, canvasH - 1);
            };

            wrap.Controls.Add(canvas);
            wrap.Controls.Add(headSub);
            wrap.Controls.Add(headTitle);
            return wrap;
        }

        // ═════════════════════════════════════════════════════════════
        //  FAQ  — no layout shift on expand/collapse
        // ═════════════════════════════════════════════════════════════
        private static readonly (string Q, string A)[] _faqs =
        {
            ("Can I switch plans anytime?",
             "Yes — upgrade or downgrade anytime. Upgrades are prorated; downgrades take effect at next billing cycle."),
            ("Is there a free trial?",
             "All paid plans include a 7-day free trial. No credit card required. You are only charged if you continue."),
            ("Which Windows versions are supported?",
             "Windows 10 and Windows 11 (64-bit). Enterprise plan includes legacy OS support on request."),
            ("What happens to my files if I cancel?",
             "Your encrypted files stay intact. Cancelling does not delete or alter them in any way."),
            ("How many devices can I use?",
             "Free / Standard: 1 device.  Pro: 3 devices.  Enterprise: unlimited devices."),
            ("How does intruder detection work?",
             "After configurable failed attempts, OnyxLock captures a webcam photo, screenshots the screen, and triggers a max-volume alarm."),
        };

        private Panel BuildFAQSection()
        {
            const int ITEM_CLOSED = 38;
            const int ITEM_OPEN = 82;
            const int SEC_H = 66;

            int initialH = SEC_H + _faqs.Length * ITEM_CLOSED + 20;

            var outer = new DoubleBufferedPanel { BackColor = Color.Transparent, Height = initialH };

            var headTitle = new Label
            {
                Text = "Common Questions",
                Font = new Font("Palatino Linotype", 14f, FontStyle.Bold),
                ForeColor = C_TEXT,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 40,
                Dock = DockStyle.Top,
            };
            var headSub = new Label
            {
                Text = "Everything you need to know before purchasing.",
                Font = F_SMALL,
                ForeColor = C_MUTED,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 24,
                Dock = DockStyle.Top,
            };

            var itemsPanel = new Panel
            {
                BackColor = Color.Transparent,
                Location = new Point(24, SEC_H),
                Height = _faqs.Length * ITEM_CLOSED,
            };
            outer.Resize += (s, e) =>
            {
                int iw = Math.Max(0, outer.Width - 48);
                itemsPanel.Width = iw;
                foreach (Control c in itemsPanel.Controls) c.Width = iw;
            };

            int iy = 0;
            foreach (var (q, a) in _faqs)
            {
                bool open = false;
                string qCopy = q, aCopy = a;

                var item = new Panel
                {
                    BackColor = Color.Transparent,
                    Location = new Point(0, iy),
                    Height = ITEM_CLOSED,
                    Width = Math.Max(0, outer.Width - 48),
                };

                var qBtn = new Button
                {
                    Text = "▸   " + qCopy,
                    TextAlign = ContentAlignment.MiddleLeft,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.Transparent,
                    ForeColor = C_TEXT,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Height = 36,
                    Dock = DockStyle.Top,
                };
                qBtn.FlatAppearance.BorderSize = 0;
                qBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
                qBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;

                var aLbl = new Label
                {
                    Text = aCopy,
                    ForeColor = C_MUTED,
                    BackColor = Color.Transparent,
                    Font = F_SMALL,
                    Padding = new Padding(22, 0, 8, 8),
                    Visible = false,
                    AutoSize = false,
                    Height = 44,
                    Dock = DockStyle.Top,
                };

                var divLine = new DoubleBufferedPanel { Height = 1, BackColor = Color.Transparent, Dock = DockStyle.Bottom };
                divLine.Paint += (s, e) =>
                {
                    using (var pen = new Pen(Color.FromArgb(22, C_GOLD), 1f))
                        e.Graphics.DrawLine(pen, 0, 0, divLine.Width, 0);
                };

                qBtn.Click += (s, e) =>
                {
                    open = !open;
                    aLbl.Visible = open;
                    qBtn.Text = (open ? "▾   " : "▸   ") + qCopy;
                    qBtn.ForeColor = open ? C_GOLD : C_TEXT;

                    int newH = open ? ITEM_OPEN : ITEM_CLOSED;
                    int delta = newH - item.Height;
                    item.Height = newH;

                    // Shift siblings below this item
                    foreach (Control sib in itemsPanel.Controls)
                        if (sib.Top > item.Top) sib.Top += delta;

                    itemsPanel.Height += delta;
                    outer.Height += delta;
                    RefreshLayout();
                };

                item.Controls.Add(divLine);
                item.Controls.Add(aLbl);
                item.Controls.Add(qBtn);
                itemsPanel.Controls.Add(item);
                iy += ITEM_CLOSED;
            }

            outer.Controls.Add(itemsPanel);
            outer.Controls.Add(headSub);
            outer.Controls.Add(headTitle);
            return outer;
        }

        // ═════════════════════════════════════════════════════════════
        //  CTA BANNER
        // ═════════════════════════════════════════════════════════════
        private Panel BuildCTA()
        {
            var wrap = new Panel { BackColor = Color.Transparent, Height = 130, Padding = new Padding(24, 14, 24, 14) };
            var cta = new DoubleBufferedPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            cta.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, cta.Width - 1, cta.Height - 1);
                using (var path = RRP(rect, 10))
                using (var fill = new SolidBrush(Color.FromArgb(200, 12, 12, 20)))
                using (var pen = new Pen(Color.FromArgb(44, C_GOLD), 1f))
                { g.FillPath(fill, path); g.DrawPath(pen, path); }

                var cb = new ColorBlend(3)
                {
                    Colors = new[] { Color.Transparent, Color.FromArgb(40, C_GOLD), Color.Transparent },
                    Positions = new[] { 0f, 0.5f, 1f },
                };
                using (var gb = new LinearGradientBrush(new Point(0, 0), new Point(cta.Width, 0),
                    Color.Transparent, Color.Transparent))
                { gb.InterpolationColors = cb; g.FillRectangle(gb, 2, 0, cta.Width - 4, 1); }
            };

            var t = new Label
            {
                Text = "Start protecting your system today.",
                Font = new Font("Palatino Linotype", 13f, FontStyle.Bold),
                ForeColor = C_TEXT,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 36,
                Dock = DockStyle.Top,
            };
            var sub = new Label
            {
                Text = "7-day free trial on all paid plans — no credit card needed.",
                Font = F_SMALL,
                ForeColor = C_MUTED,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 22,
                Dock = DockStyle.Top,
            };

            var btnRow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0),
            };
            var bTrial = GoldBtn("Start Free Trial");
            var bEnt = OutlineBtn("Enterprise Inquiry");
            bTrial.Click += (s, e) => ShowTrialDlg();
            bEnt.Click += (s, e) => ShowEntDlg();
            btnRow.Controls.AddRange(new Control[] { bTrial, bEnt });
            btnRow.Resize += (s, e) =>
                btnRow.Padding = new Padding(Math.Max(0, (btnRow.ClientSize.Width - 338) / 2), 10, 0, 0);

            cta.Controls.Add(btnRow);
            cta.Controls.Add(sub);
            cta.Controls.Add(t);
            wrap.Controls.Add(cta);
            return wrap;
        }

        // ═════════════════════════════════════════════════════════════
        //  FOOTER
        // ═════════════════════════════════════════════════════════════
        private Panel BuildFooter()
        {
            var fp = new DoubleBufferedPanel { BackColor = Color.FromArgb(200, 12, 12, 20), Height = 36 };
            fp.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(25, C_GOLD), 1f))
                    e.Graphics.DrawLine(pen, 0, 0, fp.Width, 0);
            };
            fp.Controls.Add(new Label
            {
                Text = "© 2025  OnyxLock Security Suite  ·  Payments secured by Stripe  ·  All rights reserved",
                Font = F_MONO_SM,
                ForeColor = C_DIM,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Dock = DockStyle.Fill,
            });
            return fp;
        }

        // ═════════════════════════════════════════════════════════════
        //  PLAN CHOSEN
        // ═════════════════════════════════════════════════════════════
        private void Launch(string planId)
        {
            PlanSelected?.Invoke(this, planId);
        }

        private void OnPlanChosen(Plan plan)
        {
            if (plan.Id == "free")
            {
                PlanSelected?.Invoke(this, "free");
                this.Hide();
                var main = new Form1();
                main.FormClosed += (s2, e2) => this.Close();
                main.Show();
                return;
            }
            if (plan.Id == "enterprise") { ShowEntDlg(); return; }

            var dlg = MakeDlg("Complete Your Purchase", 420, 250);
            var sub = MkLbl(
                $"{plan.Name} Plan — ${Price(plan):F2} " +
                $"{(_billing == "yearly" ? "/ year" : _billing == "quarterly" ? "/ quarter" : "/ month")}",
                F_SMALL, C_MUTED);
            sub.Location = new Point(20, 50); sub.Size = new Size(374, 20);

            var em = TB("Your email address (license key sent here)", new Point(20, 80), 374);
            var statusLbl = MkLbl("", F_SMALL, Color.IndianRed);
            statusLbl.Location = new Point(20, 112); statusLbl.Size = new Size(374, 18);

            var btn = GoldBtn("Continue to Payment  →");
            btn.Location = new Point(20, 140); btn.Size = new Size(374, 36);
            var dlgRef = dlg;

            btn.Click += async (s, e) =>
            {
                string email = em.Text.Trim();
                const string PH = "Your email address (license key sent here)";
                if (string.IsNullOrEmpty(email) || email == PH || !email.Contains("@"))
                { statusLbl.Text = "Please enter a valid email address."; return; }

                btn.Text = "Redirecting..."; btn.Enabled = false;
                try
                {
                    var http = new System.Net.Http.HttpClient();
                    string body = Newtonsoft.Json.JsonConvert.SerializeObject(new { plan = plan.Id, email });
                    var response = await http.PostAsync($"{SERVER_URL}/create-checkout",
                        new System.Net.Http.StringContent(body, System.Text.Encoding.UTF8, "application/json"));
                    string json = await response.Content.ReadAsStringAsync();
                    var doc = Newtonsoft.Json.Linq.JObject.Parse(json);
                    string checkoutUrl = doc["url"] != null ? doc["url"].ToString() : null;
                    if (!string.IsNullOrEmpty(checkoutUrl))
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        { FileName = checkoutUrl, UseShellExecute = true });
                        if (!dlgRef.IsDisposed) dlgRef.Close();

                        // Send purchase confirmation email
                        decimal amount = Price(plan);
                        Task.Run(() => EmailService.SendPurchaseConfirmation(
                            email, email, plan.Name, amount, DateTime.UtcNow.AddMonths(1)));

                        // Save email for Form1 notifications
                        File.WriteAllText(@"C:\ProgramData\OnyxLock\email.txt", email + "\n" + email);

                        PlanSelected?.Invoke(this, plan.Id);
                        this.Hide();
                        var main = new Form1();
                        main.FormClosed += (s2, e2) => this.Close();
                        main.Show();
                    }
                    else
                    {
                        statusLbl.Text = doc["error"] != null
                            ? doc["error"].ToString() : "Something went wrong.";
                        btn.Text = "Continue to Payment  →"; btn.Enabled = true;
                    }
                }
                catch (Exception ex)
                {
                    statusLbl.Text = "Network error: " + ex.Message;
                    btn.Text = "Continue to Payment  →"; btn.Enabled = true;
                }
            };

            dlg.Controls.AddRange(new Control[] { sub, em, statusLbl, btn });
            dlg.ShowDialog(this);
        }



        // ═════════════════════════════════════════════════════════════
        //  DIALOGS
        // ═════════════════════════════════════════════════════════════
        private void ShowTrialDlg()
        {
            var dlg = MakeDlg("Start 7-Day Free Trial", 420, 220);
            var sub = MkLbl("No credit card required. Only charged if you continue after 7 days.", F_SMALL, C_MUTED);
            sub.Location = new Point(20, 50); sub.Size = new Size(374, 26);
            var em = TB("Your email address", new Point(20, 86), 374);
            var btn = GoldBtn("Create Free Account  →");
            btn.Click += (s, e) =>
            {
                if (!em.Text.Contains("@") || em.Text == "Your email address")
                { MessageBox.Show("Enter a valid email.", "Validation"); return; }

                string trialEmail = em.Text.Trim();
                DateTime expiry = DateTime.UtcNow.AddDays(7);

                // Save email for Form1 notifications
                try { System.IO.Directory.CreateDirectory(@"C:\ProgramData\OnyxLock"); } catch { }
                File.WriteAllText(@"C:\ProgramData\OnyxLock\email.txt", trialEmail + "\nUser");

                // Write a Pro-level trial license so ALL features are unlocked for 7 days
                try
                {
                    string licPath = @"C:\ProgramData\OnyxLock\license.dat";
                    File.WriteAllLines(licPath, new[]
                    {
                        "TRIAL-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper(),
                        "Pro",
                        expiry.ToString("yyyy-MM-dd"),
                        "trial"
                    });
                    LicenseManager.Load(); // reload immediately
                }
                catch { }

                // Send trial activation email
                Task.Run(() => EmailService.SendTrialActivated(trialEmail, "User", expiry));

                MessageBox.Show(
                    $"7-day Pro trial started for {trialEmail}!\n\n" +
                    "✓ ALL features unlocked\n" +
                    $"✓ Trial expires: {expiry:dd MMM yyyy}\n\n" +
                    "Check your inbox for confirmation.",
                    "Trial Started — Welcome to Pro!");
                dlg.Close();
            };
            dlg.Controls.AddRange(new Control[] { sub, em, btn });
            dlg.ShowDialog(this);
        }

        private void ShowEntDlg()
        {
            var dlg = MakeDlg("Enterprise Inquiry", 440, 320);
            var sub = MkLbl("Tell us about your organisation — we'll build a custom plan.", F_SMALL, C_MUTED);
            sub.Location = new Point(20, 50); sub.Size = new Size(394, 18);
            var n = TB("Full name", new Point(20, 78), 394);
            var em = TB("Work email", new Point(20, 110), 394);
            var co = TB("Company name", new Point(20, 142), 394);
            var sz = TB("Number of devices / users", new Point(20, 174), 394);
            var btn = GoldBtn("Send Inquiry  →");
            btn.Location = new Point(20, 222); btn.Size = new Size(394, 34);
            btn.Click += (s, e) =>
            {
                if (!em.Text.Contains("@") || em.Text == "Work email")
                { MessageBox.Show("Enter your work email.", "Validation"); return; }
                MessageBox.Show("Inquiry received!\nOur team will contact you within 1 business day.", "Sent");
                dlg.Close();
            };
            dlg.Controls.AddRange(new Control[] { sub, n, em, co, sz, btn });
            dlg.ShowDialog(this);
        }

        private Form MakeDlg(string title, int w, int h)
        {
            var dlg = new Form
            {
                Text = title,
                Size = new Size(w, h),
                BackColor = C_CARD,
                ForeColor = C_TEXT,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                Font = F_BODY,
            };
            dlg.Controls.Add(new Label
            {
                Text = title,
                Font = new Font("Palatino Linotype", 11f, FontStyle.Bold),
                ForeColor = C_GOLD,
                Location = new Point(20, 14),
                AutoSize = true,
                BackColor = Color.Transparent,
            });
            return dlg;
        }

        // ═════════════════════════════════════════════════════════════
        //  BILLING TOGGLE
        // ═════════════════════════════════════════════════════════════
        private void SetBilling(string b)
        {
            _billing = b;
            if (_btnMo == null || _btnQtr == null || _btnYr == null) return;

            void S(Button btn, bool on)
            {
                btn.BackColor = on ? C_GOLD : Color.Transparent;
                btn.ForeColor = on ? Color.Black : C_MUTED;
                btn.FlatAppearance.MouseOverBackColor = on ? C_GOLD2 : Color.FromArgb(18, 212, 175, 55);
            }
            S(_btnMo, b == "monthly");
            S(_btnQtr, b == "quarterly");
            S(_btnYr, b == "yearly");

            RefreshLayout();
        }

        private decimal Price(Plan p) =>
            _billing == "yearly" ? p.Yr : _billing == "quarterly" ? p.Qtr : p.Mo;

        // ═════════════════════════════════════════════════════════════
        //  UI HELPERS
        // ═════════════════════════════════════════════════════════════
        private static Label MkLbl(string text, Font font, Color fore) =>
            new Label { Text = text, Font = font, ForeColor = fore, BackColor = Color.Transparent, AutoSize = true };

        private Button TogBtn(string text, bool on)
        {
            var b = new Button
            {
                Text = text,
                Height = 26,
                BackColor = on ? C_GOLD : Color.Transparent,
                ForeColor = on ? Color.Black : C_MUTED,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = on ? C_GOLD2 : Color.FromArgb(18, 212, 175, 55);
            b.FlatAppearance.MouseDownBackColor = on ? Color.FromArgb(180, 150, 40) : Color.FromArgb(26, 212, 175, 55);
            return b;
        }

        private static Button GoldBtn(string text)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(160, 30),
                FlatStyle = FlatStyle.Flat,
                Font = F_BTN,
                Cursor = Cursors.Hand,
                BackColor = C_GOLD,
                ForeColor = Color.Black,
                Margin = new Padding(0, 0, 10, 0),
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = C_GOLD2;
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(180, 150, 40);
            return b;
        }

        private static Button OutlineBtn(string text)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(160, 30),
                FlatStyle = FlatStyle.Flat,
                Font = F_BTN,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent,
                ForeColor = C_TEXT,
            };
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Color.FromArgb(70, C_GOLD);
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(18, 212, 175, 55);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(28, 212, 175, 55);
            return b;
        }

        private TextBox TB(string placeholder, Point loc, int width)
        {
            var tb = new TextBox
            {
                Text = placeholder,
                Location = loc,
                Size = new Size(width, 24),
                BackColor = C_CARD2,
                ForeColor = C_DIM,
                BorderStyle = BorderStyle.FixedSingle,
                Font = F_SMALL,
            };
            string ph = placeholder;
            tb.Enter += (s, e) => { if (tb.Text == ph) { tb.Text = ""; tb.ForeColor = C_TEXT; } };
            tb.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = ph; tb.ForeColor = C_DIM; } };
            return tb;
        }

        private void OnyxPricingForm_Load(object sender, EventArgs e)
        {

        }

        private static GraphicsPath RRP(Rectangle r, int rad)
        {
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, rad * 2, rad * 2, 180, 90);
            p.AddArc(r.Right - rad * 2, r.Y, rad * 2, rad * 2, 270, 90);
            p.AddArc(r.Right - rad * 2, r.Bottom - rad * 2, rad * 2, rad * 2, 0, 90);
            p.AddArc(r.X, r.Bottom - rad * 2, rad * 2, rad * 2, 90, 90);
            p.CloseFigure();
            return p;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // OnyxPricingForm
            // 
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Name = "OnyxPricingForm";
            this.Load += new System.EventHandler(this.OnyxPricingForm_Load);
            this.ResumeLayout(false);

        }
    }
}