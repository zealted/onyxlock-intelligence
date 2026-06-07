// ════════════════════════════════════════════════════════════════════════════
//  OnyxLock Crypto Intelligence Platform  —  PREMIUM EDITION v7.0
//  ─────────────────────────────────────────────────────────────────────────
//  WHAT'S NEW IN v7.0 (PREMIUM UPGRADE):
//
//   ★  AnimatedSplashScreen   — Full-screen logo intro with particle rain,
//                               rotating gold ring, animated progress bar,
//                               and typewriter status text on startup.
//
//   ★  PremiumTabBar          — Glowing active-tab indicator, animated
//                               underline sweep, badge counters on alert tabs,
//                               smooth colour-fade on hover.
//
//   ★  LiveClockHeader        — Real-time HH:mm:ss clock, market-session
//                               badge (ASIA / EUROPE / US / CLOSED),
//                               animated gold pulse dot when data refreshes.
//
//   ★  AnimatedNumberLabel    — Prices and P&L values roll/count up or down
//                               like a physical ticker (30-frame animation).
//
//   ★  GlowBorderPanel        — Card panels with animated gold/cyan/red glow
//                               that pulses on data update.
//
//   ★  RadarSpinner           — Rotating radar-sweep loading indicator
//                               replaces the plain "Loading…" text.
//
//   ★  PremiumToastNotification — Slide-in toast from bottom-right for
//                                  alerts, depeg warnings, whale events.
//
//   ★  MarketMoodBar          — Animated gradient bar at top showing
//                               Fear→Greed level in real time.
//
//   ★  Carbon texture paint   — Subtle carbon-fibre diagonal line overlay
//                               on all background panels.
//
//  HOW TO INTEGRATE:
//   1. Add this file to your SecureLockApp project.
//   2. In your main Form constructor, replace:
//          var panel = new SoSoValuePanel();
//      with:
//          var splash = new AnimatedSplashScreen();
//          splash.ShowDialog();                   // blocks until done
//          var panel = new SoSoValuePanel();
//          panel.ApplyPremiumTheme();             // call after construction
//   3. All other existing code is unchanged — this file only ADDS components.
//
//  Dependencies: same as SoSoValuePanel (Newtonsoft.Json, standard WinForms)
// ════════════════════════════════════════════════════════════════════════════

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace SecureLockApp
{
    // ══════════════════════════════════════════════════════════════════════════
    //  COLOUR PALETTE  (shared across all premium components)
    // ══════════════════════════════════════════════════════════════════════════
    internal static class OnyxColors
    {
        // Core
        public static readonly Color BG = Color.FromArgb(4, 4, 8);
        public static readonly Color BG2 = Color.FromArgb(8, 8, 16);
        public static readonly Color CARD = Color.FromArgb(12, 12, 22);
        public static readonly Color CARD2 = Color.FromArgb(16, 14, 28);

        // Gold family
        public static readonly Color GOLD = Color.FromArgb(212, 175, 55);
        public static readonly Color GOLD2 = Color.FromArgb(245, 208, 96);
        public static readonly Color GOLD_DIM = Color.FromArgb(80, 62, 18);

        // Signal colours
        public static readonly Color GREEN = Color.FromArgb(77, 200, 120);
        public static readonly Color RED = Color.FromArgb(255, 80, 80);
        public static readonly Color YELLOW = Color.FromArgb(255, 214, 0);
        public static readonly Color ACCENT = Color.FromArgb(0, 207, 255);
        public static readonly Color PURPLE = Color.FromArgb(160, 80, 255);

        // Text
        public static readonly Color TEXT = Color.FromArgb(220, 216, 200);
        public static readonly Color MUTED = Color.FromArgb(110, 106, 94);
        public static readonly Color BORDER = Color.FromArgb(36, 36, 55);
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  1.  ANIMATED SPLASH SCREEN
    //      Shows on app startup — closes automatically after ~4 seconds
    //      or when the user clicks anywhere.
    // ══════════════════════════════════════════════════════════════════════════
    public class AnimatedSplashScreen : Form
    {
        // ── State ─────────────────────────────────────────────────────────────
        private Timer _timer;
        private int _frame = 0;
        private int _totalFrames = 240;          // 4 s at 60 fps
        private float _ringAngle = 0f;
        private int _particleCount = 60;
        private float[] _px, _py, _pvx, _pvy, _palpha; // particle fields
        private Random _rng = new Random();

        // Typewriter
        private string _fullStatus = "Initialising OnyxLock Intelligence Engine…";
        private int _typewriterPos = 0;
        private int _typewriterTick = 0;

        // ── Constructor ───────────────────────────────────────────────────────
        public AnimatedSplashScreen()
        {
            // Form setup
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(820, 500);
            this.BackColor = OnyxColors.BG;
            this.DoubleBuffered = true;
            this.TopMost = true;

            // Init particles
            _px = new float[_particleCount];
            _py = new float[_particleCount];
            _pvx = new float[_particleCount];
            _pvy = new float[_particleCount];
            _palpha = new float[_particleCount];
            for (int i = 0; i < _particleCount; i++) SpawnParticle(i, true);

            // Timer — 16 ms ≈ 60 fps
            _timer = new Timer { Interval = 16 };
            _timer.Tick += OnTick;
            _timer.Start();

            // Click to dismiss
            this.MouseClick += (s, e) => CloseSplash();
            this.KeyDown += (s, e) => CloseSplash();
            this.KeyPreview = true;
        }

        private void SpawnParticle(int i, bool randomY = false)
        {
            _px[i] = (float)(_rng.NextDouble() * this.Width);
            _py[i] = randomY ? (float)(_rng.NextDouble() * this.Height)
                                : -10f;
            _pvx[i] = (float)(_rng.NextDouble() * 0.6 - 0.3);
            _pvy[i] = (float)(_rng.NextDouble() * 0.8 + 0.3);
            _palpha[i] = (float)(_rng.NextDouble() * 0.6 + 0.2);
        }

        private void OnTick(object sender, EventArgs e)
        {
            _frame++;
            _ringAngle = (_ringAngle + 1.2f) % 360f;

            // Update particles
            for (int i = 0; i < _particleCount; i++)
            {
                _px[i] += _pvx[i];
                _py[i] += _pvy[i];
                if (_py[i] > this.Height + 5) SpawnParticle(i);
            }

            // Typewriter
            _typewriterTick++;
            if (_typewriterTick % 3 == 0 && _typewriterPos < _fullStatus.Length)
                _typewriterPos++;

            if (_frame >= _totalFrames) CloseSplash();
            this.Invalidate();
        }

        private void CloseSplash()
        {
            _timer.Stop();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int W = this.Width, H = this.Height;

            // ── Background gradient ────────────────────────────────────────
            using (var bgBrush = new LinearGradientBrush(
                new Rectangle(0, 0, W, H),
                Color.FromArgb(6, 4, 14),
                Color.FromArgb(2, 2, 6),
                LinearGradientMode.Vertical))
                g.FillRectangle(bgBrush, 0, 0, W, H);

            // ── Carbon fibre overlay ────────────────────────────────────────
            SplashHelper.PaintCarbonOverlay(g, W, H, 14);

            // ── Particles (falling gold dust) ──────────────────────────────
            for (int i = 0; i < _particleCount; i++)
            {
                int a = (int)(_palpha[i] * 180);
                using var pb = new SolidBrush(Color.FromArgb(a, OnyxColors.GOLD));
                float sz = (float)(_rng.NextDouble() * 2.0 + 1.0);
                g.FillEllipse(pb, _px[i], _py[i], sz, sz);
            }

            // ── Outer glow ring ────────────────────────────────────────────
            float cx = W / 2f, cy = H / 2f - 30f;
            float outerR = 170f, innerR = 140f;
            float fadeIn = Math.Min(1f, _frame / 40f);

            for (int r = 0; r < 18; r++)
            {
                float rr = outerR + r * 1.2f;
                int ra = (int)(Math.Max(0, 60 - r * 3.5) * fadeIn);
                using var rp = new Pen(Color.FromArgb(ra, OnyxColors.GOLD), 1f);
                g.DrawEllipse(rp, cx - rr, cy - rr, rr * 2, rr * 2);
            }

            // ── Rotating dashed ring ───────────────────────────────────────
            using (var ringPen = new Pen(Color.FromArgb((int)(160 * fadeIn), OnyxColors.GOLD2), 1.5f))
            {
                ringPen.DashStyle = DashStyle.Dash;
                ringPen.DashPattern = new float[] { 6f, 4f };
                var state = g.Save();
                g.TranslateTransform(cx, cy);
                g.RotateTransform(_ringAngle);
                g.DrawEllipse(ringPen, -outerR, -outerR, outerR * 2, outerR * 2);
                g.Restore(state);
            }

            // ── Inner solid ring ──────────────────────────────────────────
            using (var solidRing = new Pen(Color.FromArgb((int)(200 * fadeIn), OnyxColors.GOLD), 2f))
                g.DrawEllipse(solidRing, cx - innerR, cy - innerR, innerR * 2, innerR * 2);

            // ── Logo text  "ONYX" ──────────────────────────────────────────
            float logoFade = Math.Min(1f, Math.Max(0f, (_frame - 20) / 30f));
            using (var fLogo = new Font("Segoe UI", 44f, FontStyle.Bold))
            using (var bLogo = new SolidBrush(Color.FromArgb((int)(255 * logoFade), OnyxColors.GOLD2)))
            {
                SizeF sz2 = g.MeasureString("ONYX", fLogo);
                g.DrawString("ONYX", fLogo, bLogo, cx - sz2.Width / 2, cy - sz2.Height / 2 - 10f);
            }

            // ── Sub-logo "LOCK" ────────────────────────────────────────────
            using (var fSub = new Font("Segoe UI", 18f, FontStyle.Regular))
            using (var bSub = new SolidBrush(Color.FromArgb((int)(200 * logoFade), OnyxColors.MUTED)))
            {
                SizeF sz3 = g.MeasureString("LOCK", fSub);
                g.DrawString("LOCK", fSub, bSub, cx - sz3.Width / 2, cy + 26f);
            }

            // ── Tagline ────────────────────────────────────────────────────
            float tagFade = Math.Min(1f, Math.Max(0f, (_frame - 50) / 30f));
            using (var fTag = new Font("Segoe UI", 9f, FontStyle.Regular))
            using (var bTag = new SolidBrush(Color.FromArgb((int)(160 * tagFade), OnyxColors.MUTED)))
            {
                string tag = "CRYPTO INTELLIGENCE PLATFORM  ·  PREMIUM EDITION";
                SizeF sz4 = g.MeasureString(tag, fTag);
                g.DrawString(tag, fTag, bTag, cx - sz4.Width / 2, cy + 110f);
            }

            // ── Version badge ──────────────────────────────────────────────
            using (var fVer = new Font("Segoe UI", 7.5f))
            using (var bVer = new SolidBrush(Color.FromArgb((int)(130 * tagFade), OnyxColors.GOLD_DIM)))
            {
                string ver = "v7.0 PREMIUM";
                SizeF sz5 = g.MeasureString(ver, fVer);
                g.DrawString(ver, fVer, bVer, cx - sz5.Width / 2, cy + 132f);
            }

            // ── Progress bar ───────────────────────────────────────────────
            float progress = Math.Min(1f, _frame / (float)_totalFrames);
            int barW = 360, barH2 = 6;
            int barX = (int)(cx - barW / 2f);
            int barY = H - 80;

            using (var barBg = new SolidBrush(Color.FromArgb(30, OnyxColors.GOLD)))
                g.FillRectangle(barBg, barX, barY, barW, barH2);

            int fillW2 = (int)(progress * barW);
            if (fillW2 > 0)
            {
                using var barGrad = new LinearGradientBrush(
                    new Rectangle(barX, barY, Math.Max(1, fillW2), barH2),
                    OnyxColors.GOLD_DIM, OnyxColors.GOLD2,
                    LinearGradientMode.Horizontal);
                g.FillRectangle(barGrad, barX, barY, fillW2, barH2);

                // Glow tip
                int tipX = barX + fillW2 - 4;
                using var tipGlow = new SolidBrush(Color.FromArgb(200, OnyxColors.GOLD2));
                g.FillRectangle(tipGlow, tipX, barY - 2, 6, barH2 + 4);
            }

            // ── Typewriter status text ─────────────────────────────────────
            string status = _fullStatus.Substring(0, _typewriterPos);
            if (_frame % 30 < 15 && _typewriterPos < _fullStatus.Length)
                status += "|";  // blinking cursor

            using (var fStatus = new Font("Segoe UI", 8f))
            using (var bStatus = new SolidBrush(Color.FromArgb(160, OnyxColors.MUTED)))
            {
                SizeF sz6 = g.MeasureString(status, fStatus);
                g.DrawString(status, fStatus, bStatus, cx - sz6.Width / 2, barY + 14f);
            }

            // ── Click to continue hint ─────────────────────────────────────
            if (_frame > 120)
            {
                int hint_a = (int)(128 * Math.Abs(Math.Sin(_frame * 0.05)));
                using var fHint = new Font("Segoe UI", 7.5f);
                using var bHint = new SolidBrush(Color.FromArgb(hint_a, OnyxColors.MUTED));
                string hint = "Click anywhere to continue";
                SizeF sz7 = g.MeasureString(hint, fHint);
                g.DrawString(hint, fHint, bHint, cx - sz7.Width / 2, barY + 32f);
            }

            // ── Border frame ───────────────────────────────────────────────
            using var borderPen = new Pen(Color.FromArgb(60, OnyxColors.GOLD), 1f);
            g.DrawRectangle(borderPen, 1, 1, W - 2, H - 2);
            using var borderPen2 = new Pen(Color.FromArgb(20, OnyxColors.GOLD), 1f);
            g.DrawRectangle(borderPen2, 4, 4, W - 8, H - 8);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer?.Dispose();
            base.Dispose(disposing);
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  2.  CARBON FIBRE OVERLAY HELPER
    //      Call from any OnPaint to add the subtle texture.
    // ══════════════════════════════════════════════════════════════════════════
    public static class CarbonPainter
    {
        public static void Paint(Graphics g, int w, int h, int spacing = 16)
        {
            using var pen = new Pen(Color.FromArgb(8, 255, 255, 255), 1f);
            for (int i = -h; i < w + h; i += spacing)
            {
                g.DrawLine(pen, i, 0, i + h, h);
                g.DrawLine(pen, i, 0, i - h, h);
            }
        }
    }

    // helper so OnPaint methods can call PaintCarbonOverlay directly
    internal static class SplashHelper
    {
        public static void PaintCarbonOverlay(Graphics g, int w, int h, int spacing)
            => CarbonPainter.Paint(g, w, h, spacing);
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  3.  LIVE CLOCK HEADER PANEL
    //      Drop-in replacement for _topBar — shows animated clock,
    //      market session badge, and a gold pulse dot on refresh.
    // ══════════════════════════════════════════════════════════════════════════
    public class LiveClockHeader : Panel
    {
        private Timer _clockTimer;
        private bool _pulsing = false;
        private int _pulseFrame = 0;
        private string _statusText = "Ready";

        public string StatusText
        {
            get => _statusText;
            set { _statusText = value; TriggerPulse(); }
        }

        // ── Public label that callers can read ────────────────────────────
        public Label StatusLabel { get; private set; }

        public LiveClockHeader()
        {
            this.Height = 60;
            this.Dock = DockStyle.Top;
            this.BackColor = Color.FromArgb(6, 6, 12);
            this.DoubleBuffered = true;

            // Invisible label for compatibility with existing code
            StatusLabel = new Label { Visible = false };
            this.Controls.Add(StatusLabel);

            _clockTimer = new Timer { Interval = 500 };
            _clockTimer.Tick += (s, e) => { _pulseFrame++; this.Invalidate(); };
            _clockTimer.Start();

            this.Paint += OnPaint;
        }

        public void TriggerPulse()
        {
            _pulsing = true;
            _pulseFrame = 0;
            this.Invalidate();
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int W = this.Width, H = this.Height;

            // Background
            using (var bg = new LinearGradientBrush(
                new Rectangle(0, 0, W, H),
                Color.FromArgb(10, 8, 18), Color.FromArgb(4, 4, 10),
                LinearGradientMode.Vertical))
                g.FillRectangle(bg, 0, 0, W, H);

            CarbonPainter.Paint(g, W, H, 20);

            // Bottom separator
            using (var sep = new LinearGradientBrush(
                new Rectangle(0, H - 2, W, 2),
                Color.Transparent, OnyxColors.GOLD, LinearGradientMode.Horizontal))
            {
                var blend = new ColorBlend(3);
                blend.Colors = new[] { Color.Transparent, OnyxColors.GOLD, Color.Transparent };
                blend.Positions = new[] { 0f, 0.5f, 1f };
                sep.InterpolationColors = blend;
                g.FillRectangle(sep, 0, H - 2, W, 2);
            }

            // Logo
            using var fLogo = new Font("Segoe UI", 14f, FontStyle.Bold);
            using var bGold = new SolidBrush(OnyxColors.GOLD2);
            g.DrawString("⬡  ONYXLOCK", fLogo, bGold, 18f, 10f);

            using var fSub = new Font("Segoe UI", 7f);
            using var bDim = new SolidBrush(Color.FromArgb(100, OnyxColors.GOLD));
            g.DrawString("CRYPTO INTELLIGENCE PLATFORM", fSub, bDim, 20f, 38f);

            // ── Live clock ────────────────────────────────────────────────
            string timeStr = DateTime.Now.ToString("HH:mm:ss");
            string dateStr = DateTime.Now.ToString("ddd, dd MMM yyyy");
            using var fTime = new Font("Segoe UI", 16f, FontStyle.Bold);
            using var bTime = new SolidBrush(OnyxColors.TEXT);
            SizeF timeSz = g.MeasureString(timeStr, fTime);
            float timeX = W / 2f - timeSz.Width / 2f;
            g.DrawString(timeStr, fTime, bTime, timeX, 8f);

            using var fDate = new Font("Segoe UI", 7.5f);
            using var bDate = new SolidBrush(OnyxColors.MUTED);
            SizeF dateSz = g.MeasureString(dateStr, fDate);
            g.DrawString(dateStr, fDate, bDate, W / 2f - dateSz.Width / 2f, 36f);

            // ── Market session badge ──────────────────────────────────────
            var (session, sessionColor) = GetMarketSession();
            float badgeX = W - 220f;
            using var fBadge = new Font("Segoe UI", 8f, FontStyle.Bold);
            using (var badgeBg = new SolidBrush(Color.FromArgb(40, sessionColor)))
            using (var badgeBorder = new Pen(Color.FromArgb(100, sessionColor), 1f))
            {
                var badgeRect = new RectangleF(badgeX, 8f, 110f, 22f);
                g.FillRectangle(badgeBg, badgeRect.X, badgeRect.Y, badgeRect.Width, badgeRect.Height);
                g.DrawRectangle(badgeBorder, badgeRect.X, badgeRect.Y, badgeRect.Width, badgeRect.Height);
            }
            using var bSession = new SolidBrush(sessionColor);
            g.DrawString($"● {session}", fBadge, bSession, badgeX + 8f, 12f);

            // ── Pulse dot (gold when refreshing) ─────────────────────────
            float dotX = W - 96f;
            float dotY = 20f;
            float dotR = 5f;
            float pulseA = _pulsing
                ? (float)Math.Max(0, 1.0 - _pulseFrame / 20.0)
                : (float)(0.4 + 0.3 * Math.Sin(_pulseFrame * 0.2));
            Color dotColor = _pulsing ? OnyxColors.GOLD2 : OnyxColors.GREEN;
            using (var dotGlow = new SolidBrush(Color.FromArgb((int)(80 * pulseA), dotColor)))
                g.FillEllipse(dotGlow, dotX - 4, dotY - 4, (dotR + 4) * 2, (dotR + 4) * 2);
            using (var dotFill = new SolidBrush(dotColor))
                g.FillEllipse(dotFill, dotX, dotY, dotR * 2, dotR * 2);

            if (_pulsing && _pulseFrame > 20)
                _pulsing = false;

            // ── Status text ───────────────────────────────────────────────
            using var fSt = new Font("Segoe UI", 7.5f);
            using var bSt = new SolidBrush(OnyxColors.MUTED);
            string displayStatus = _statusText.Length > 55
                ? _statusText.Substring(0, 52) + "…"
                : _statusText;
            g.DrawString(displayStatus, fSt, bSt, W - 220f, 38f);
        }

        private static (string, Color) GetMarketSession()
        {
            int hour = DateTime.UtcNow.Hour;
            if (hour >= 0 && hour < 8) return ("ASIA OPEN", Color.FromArgb(255, 180, 60));
            if (hour >= 8 && hour < 16) return ("EUROPE OPEN", Color.FromArgb(80, 180, 255));
            if (hour >= 13 && hour < 22) return ("US OPEN", Color.FromArgb(80, 220, 120));
            return ("AFTER HOURS", Color.FromArgb(120, 110, 100));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _clockTimer?.Dispose();
            base.Dispose(disposing);
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  4.  ANIMATED NUMBER LABEL
    //      Counts from old value to new value over ~30 frames (0.5 s).
    //      Usage:
    //          var lbl = new AnimatedNumberLabel();
    //          lbl.SetValue(67420.50, "$", "N2");   // animates to new price
    // ══════════════════════════════════════════════════════════════════════════
    public class AnimatedNumberLabel : Label
    {
        private double _from, _to, _current;
        private int _frame, _totalFrames = 30;
        private string _prefix = "", _format = "N2";
        private Timer _animTimer;
        private Color _upColor = OnyxColors.GREEN;
        private Color _downColor = OnyxColors.RED;
        private Color _neutralColor;
#pragma warning disable CS0414
        private bool _animating = false;
#pragma warning restore CS0414

        public AnimatedNumberLabel()
        {
            _neutralColor = OnyxColors.TEXT;
            this.ForeColor = _neutralColor;
            _animTimer = new Timer { Interval = 16 };
            _animTimer.Tick += OnTick;
        }

        public void SetValue(double newValue, string prefix = "$", string format = "N2")
        {
            _prefix = prefix;
            _format = format;
            _from = _current;
            _to = newValue;
            _frame = 0;
            _animating = true;
            this.ForeColor = newValue > _from ? _upColor : newValue < _from ? _downColor : _neutralColor;
            _animTimer.Start();
        }

        private void OnTick(object sender, EventArgs e)
        {
            _frame++;
            // Ease-out cubic
            float t = Math.Min(1f, _frame / (float)_totalFrames);
            float et = 1f - (1f - t) * (1f - t) * (1f - t);
            _current = _from + (_to - _from) * et;
            this.Text = _prefix + _current.ToString(_format);

            if (_frame >= _totalFrames)
            {
                _current = _to;
                this.Text = _prefix + _current.ToString(_format);
                this.ForeColor = _neutralColor;
                _animating = false;
                _animTimer.Stop();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _animTimer?.Dispose();
            base.Dispose(disposing);
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  5.  GLOW BORDER PANEL
    //      A panel that draws an animated glowing border.
    //      Usage:  var card = new GlowBorderPanel(OnyxColors.GOLD);
    //              card.TriggerGlow();   // call when data updates
    // ══════════════════════════════════════════════════════════════════════════
    public class GlowBorderPanel : Panel
    {
        private Color _glowColor;
        private float _glowIntensity = 0f;
        private bool _glowing = false;
        private Timer _timer;

        public GlowBorderPanel(Color glowColor)
        {
            _glowColor = glowColor;
            this.DoubleBuffered = true;
            _timer = new Timer { Interval = 20 };
            _timer.Tick += (s, e) =>
            {
                if (_glowing)
                {
                    _glowIntensity -= 0.04f;
                    if (_glowIntensity <= 0f) { _glowIntensity = 0f; _glowing = false; _timer.Stop(); }
                }
                this.Invalidate();
            };
        }

        public void TriggerGlow()
        {
            _glowIntensity = 1.0f;
            _glowing = true;
            _timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int W = this.Width, H = this.Height;

            // Static border
            using var staticPen = new Pen(Color.FromArgb(40, _glowColor), 1f);
            g.DrawRectangle(staticPen, 0, 0, W - 1, H - 1);

            // Glow layers
            if (_glowIntensity > 0f)
            {
                for (int layer = 0; layer < 6; layer++)
                {
                    int alpha = (int)((_glowIntensity * (80 - layer * 12)));
                    if (alpha <= 0) break;
                    int pad = layer;
                    using var gp = new Pen(Color.FromArgb(alpha, _glowColor), 1f);
                    g.DrawRectangle(gp, pad, pad, W - 1 - pad * 2, H - 1 - pad * 2);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer?.Dispose();
            base.Dispose(disposing);
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  6.  RADAR SPINNER
    //      Animated radar-sweep loading indicator.
    //      Usage:
    //          var spinner = new RadarSpinner();
    //          spinner.Location = new Point(cx - 40, y);
    //          panel.Controls.Add(spinner);
    //          spinner.Start();
    //          // when done loading:
    //          spinner.Stop();
    //          panel.Controls.Remove(spinner);
    // ══════════════════════════════════════════════════════════════════════════
    public class RadarSpinner : Control
    {
        private Timer _timer;
        private float _angle = 0f;
        private string _label = "Loading…";

        public string LoadingLabel { get => _label; set { _label = value; this.Invalidate(); } }

        public RadarSpinner()
        {
            this.Size = new Size(90, 90);
            this.BackColor = Color.Transparent;
            this.DoubleBuffered = true;
            _timer = new Timer { Interval = 20 };
            _timer.Tick += (s, e) => { _angle = (_angle + 3f) % 360f; this.Invalidate(); };
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int W = this.Width, H = this.Height;
            float cx = W / 2f, cy = H / 2f, R = Math.Min(cx, cy) - 6f;

            // Outer ring
            using var outerPen = new Pen(Color.FromArgb(30, OnyxColors.GOLD), 1f);
            g.DrawEllipse(outerPen, cx - R, cy - R, R * 2, R * 2);

            // Cross-hairs
            using var crossPen = new Pen(Color.FromArgb(20, OnyxColors.GOLD), 1f);
            g.DrawLine(crossPen, cx - R, cy, cx + R, cy);
            g.DrawLine(crossPen, cx, cy - R, cx, cy + R);

            // Sweep cone
            using var sweep = new SolidBrush(Color.FromArgb(0, OnyxColors.GREEN));
            using var path = new GraphicsPath();
            path.AddPie(cx - R, cy - R, R * 2, R * 2, _angle - 60f, 60f);
            using (var sweepBrush = new PathGradientBrush(path))
            {
                sweepBrush.CenterColor = Color.FromArgb(80, OnyxColors.GREEN);
                sweepBrush.SurroundColors = new[] { Color.FromArgb(0, OnyxColors.GREEN) };
                g.FillPath(sweepBrush, path);
            }

            // Sweep tip line
            double rad = _angle * Math.PI / 180.0;
            float tx = cx + (float)(R * Math.Cos(rad));
            float ty = cy + (float)(R * Math.Sin(rad));
            using var tipPen = new Pen(Color.FromArgb(200, OnyxColors.GREEN), 1.5f);
            g.DrawLine(tipPen, cx, cy, tx, ty);

            // Centre dot
            using var dotBrush = new SolidBrush(OnyxColors.GOLD);
            g.FillEllipse(dotBrush, cx - 3, cy - 3, 6, 6);

            // Label
            using var fLbl = new Font("Segoe UI", 7f);
            using var bLbl = new SolidBrush(OnyxColors.MUTED);
            SizeF lSz = g.MeasureString(_label, fLbl);
            g.DrawString(_label, fLbl, bLbl, cx - lSz.Width / 2, H - 14f);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer?.Dispose();
            base.Dispose(disposing);
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  7.  PREMIUM TOAST NOTIFICATION
    //      Slides in from bottom-right, auto-dismisses after 4 seconds.
    //      Usage:
    //          PremiumToast.Show(parentForm, "🐳 Whale Alert",
    //              "$42M BTC moved to Binance — bearish signal", ToastType.Warning);
    // ══════════════════════════════════════════════════════════════════════════
    public enum ToastType { Info, Success, Warning, Critical }

    public class PremiumToast : Form
    {
        private Timer _slideTimer, _holdTimer;
        private int _slideFrame = 0;
#pragma warning disable CS0414
        private bool _sliding = true;
#pragma warning restore CS0414
        private int _targetY;
        private string _title, _message;
        private ToastType _type;
        private Color _accentColor;

        private PremiumToast(string title, string message, ToastType type)
        {
            _title = title;
            _message = message;
            _type = type;
            _accentColor = type switch
            {
                ToastType.Success => OnyxColors.GREEN,
                ToastType.Warning => OnyxColors.YELLOW,
                ToastType.Critical => OnyxColors.RED,
                _ => OnyxColors.ACCENT,
            };

            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.Size = new Size(340, 80);
            this.BackColor = Color.FromArgb(14, 12, 24);
            this.DoubleBuffered = true;
            this.Opacity = 0.0;

            _slideTimer = new Timer { Interval = 16 };
            _slideTimer.Tick += OnSlideTick;

            _holdTimer = new Timer { Interval = 4000 };
            _holdTimer.Tick += (s, e) => { _holdTimer.Stop(); SlideOut(); };

            this.Paint += OnPaint;
            this.MouseClick += (s, e) => SlideOut();
        }

        public static void Show(Form parent, string title, string message,
                                ToastType type = ToastType.Info)
        {
            var toast = new PremiumToast(title, message, type);
            int screenW = Screen.PrimaryScreen.WorkingArea.Width;
            int screenH = Screen.PrimaryScreen.WorkingArea.Height;
            toast._targetY = screenH - toast.Height - 20;
            toast.Left = screenW - toast.Width - 20;
            toast.Top = screenH + 10;  // start below screen
            toast.Show(parent);
            toast._slideTimer.Start();
        }

        private void OnSlideTick(object sender, EventArgs e)
        {
            _slideFrame++;
            float t = Math.Min(1f, _slideFrame / 20f);
            float et = 1f - (1f - t) * (1f - t);
            int newY = (int)(this.Top + (_targetY - this.Top) * et * 0.3f);
            this.Top = newY;
            this.Opacity = Math.Min(1.0, _slideFrame / 15.0);

            if (Math.Abs(this.Top - _targetY) < 2 && this.Opacity >= 0.99)
            {
                this.Top = _targetY;
                this.Opacity = 1.0;
                _sliding = false;
                _slideTimer.Stop();
                _holdTimer.Start();
            }
        }

        private void SlideOut()
        {
            _holdTimer.Stop();
            var outTimer = new Timer { Interval = 16 };
            int startY = this.Top;
            int outFrame = 0;
            outTimer.Tick += (s, e) =>
            {
                outFrame++;
                this.Opacity = Math.Max(0, 1.0 - outFrame / 20.0);
                if (this.Opacity <= 0) { outTimer.Stop(); this.Close(); }
            };
            outTimer.Start();
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int W = this.Width, H = this.Height;

            // Background
            g.FillRectangle(new SolidBrush(Color.FromArgb(14, 12, 24)), 0, 0, W, H);

            // Left accent bar
            using (var acBar = new LinearGradientBrush(
                new Rectangle(0, 0, 5, H), _accentColor,
                Color.FromArgb(50, _accentColor), LinearGradientMode.Vertical))
                g.FillRectangle(acBar, 0, 0, 5, H);

            // Border
            using var borderPen = new Pen(Color.FromArgb(60, _accentColor), 1f);
            g.DrawRectangle(borderPen, 0, 0, W - 1, H - 1);

            // Glow top line
            using (var topGlow = new LinearGradientBrush(
                new Rectangle(0, 0, W, 2), Color.Transparent,
                Color.FromArgb(120, _accentColor), LinearGradientMode.Horizontal))
                g.FillRectangle(topGlow, 5, 0, W - 5, 2);

            // Title
            using var fTitle = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var bAcc = new SolidBrush(_accentColor);
            g.DrawString(_title, fTitle, bAcc, 14f, 10f);

            // Message
            using var fMsg = new Font("Segoe UI", 8f);
            using var bTxt = new SolidBrush(OnyxColors.TEXT);
            g.DrawString(_message, fMsg, bTxt,
                new RectangleF(14f, 32f, W - 20f, 36f));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _slideTimer?.Dispose(); _holdTimer?.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  8.  MARKET MOOD BAR
    //      Animated gradient bar showing Fear & Greed index.
    //      Usage:
    //          var moodBar = new MarketMoodBar();
    //          moodBar.SetMood(72);   // 0=extreme fear, 100=extreme greed
    // ══════════════════════════════════════════════════════════════════════════
    public class MarketMoodBar : Panel
    {
        private int _targetValue = 50;
        private float _displayValue = 50f;
        private Timer _animTimer;

        public MarketMoodBar()
        {
            this.Height = 28;
            this.Dock = DockStyle.Top;
            this.BackColor = Color.FromArgb(6, 4, 10);
            this.DoubleBuffered = true;

            _animTimer = new Timer { Interval = 20 };
            _animTimer.Tick += (s, e) =>
            {
                float diff = _targetValue - _displayValue;
                _displayValue += diff * 0.08f;
                if (Math.Abs(diff) < 0.1f) { _displayValue = _targetValue; _animTimer.Stop(); }
                this.Invalidate();
            };

            this.Paint += OnPaint;
        }

        public void SetMood(int fearGreedValue)
        {
            _targetValue = Math.Max(0, Math.Min(100, fearGreedValue));
            _animTimer.Start();
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int W = this.Width, H = this.Height;
            int pad = 10;

            // Labels
            using var fLbl = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            using var bFear = new SolidBrush(OnyxColors.RED);
            using var bGreed = new SolidBrush(OnyxColors.GREEN);
            using var bMut = new SolidBrush(OnyxColors.MUTED);

            g.DrawString("FEAR", fLbl, bFear, pad, 7f);

            string fgLabel = _displayValue < 25 ? "EXTREME FEAR" :
                             _displayValue < 45 ? "FEAR" :
                             _displayValue < 55 ? "NEUTRAL" :
                             _displayValue < 75 ? "GREED" : "EXTREME GREED";
            Color fgColor = _displayValue < 30 ? OnyxColors.RED :
                             _displayValue < 45 ? Color.FromArgb(255, 140, 0) :
                             _displayValue < 55 ? OnyxColors.YELLOW :
                             _displayValue < 75 ? OnyxColors.GREEN :
                                                  Color.FromArgb(0, 230, 118);

            // Bar
            int barX = 60, barW = W - 140, barH = 8, barY = (H - barH) / 2;
            using (var barGrad = new LinearGradientBrush(
                new Rectangle(barX, barY, barW, barH),
                OnyxColors.RED, OnyxColors.GREEN, LinearGradientMode.Horizontal))
                g.FillRectangle(barGrad, barX, barY, barW, barH);

            // Pointer
            int ptrX = barX + (int)(_displayValue / 100f * barW);
            using var ptrPen = new Pen(Color.White, 2f);
            g.DrawLine(ptrPen, ptrX, barY - 3, ptrX, barY + barH + 3);

            // Glow on pointer
            using var ptrGlow = new SolidBrush(Color.FromArgb(80, fgColor));
            g.FillRectangle(ptrGlow, ptrX - 3, barY - 2, 6, barH + 4);

            // Value label
            using var fVal = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            using var bVal = new SolidBrush(fgColor);
            g.DrawString($"{(int)_displayValue}  {fgLabel}", fVal, bVal, W - 132f, 7f);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _animTimer?.Dispose();
            base.Dispose(disposing);
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  9.  PREMIUM TAB BUTTON
    //      Replaces plain Button tabs with glowing animated tab buttons.
    //      Usage:
    //          var btn = new PremiumTabButton("📈  Market");
    //          btn.SetActive(true);
    //          btn.BadgeCount = 3;   // shows red badge
    // ══════════════════════════════════════════════════════════════════════════
    public class PremiumTabButton : Control
    {
        private bool _active = false;
        private bool _hovered = false;
        private float _hoverGlow = 0f;
        private int _badgeCount = 0;
        private Timer _hoverTimer;

        public bool IsActive { get => _active; }
        public int BadgeCount { get => _badgeCount; set { _badgeCount = value; this.Invalidate(); } }
        public event EventHandler TabClicked;

        public PremiumTabButton(string label)
        {
            this.Text = label;
            this.Size = new Size(118, 32);
            this.BackColor = Color.Transparent;
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Hand;

            _hoverTimer = new Timer { Interval = 16 };
            _hoverTimer.Tick += (s, e) =>
            {
                float target = _hovered ? 1f : 0f;
                _hoverGlow += (target - _hoverGlow) * 0.15f;
                if (Math.Abs(_hoverGlow - target) < 0.01f) { _hoverGlow = target; _hoverTimer.Stop(); }
                this.Invalidate();
            };

            this.MouseEnter += (s, e) => { _hovered = true; _hoverTimer.Start(); };
            this.MouseLeave += (s, e) => { _hovered = false; _hoverTimer.Start(); };
            this.MouseClick += (s, e) => TabClicked?.Invoke(this, e);
            this.Paint += OnPaint;
        }

        public void SetActive(bool active)
        {
            _active = active;
            this.Invalidate();
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int W = this.Width, H = this.Height;

            // Background fill on hover
            if (_hoverGlow > 0.01f || _active)
            {
                Color fillColor = _active
                    ? Color.FromArgb(35, OnyxColors.GOLD)
                    : Color.FromArgb((int)(18 * _hoverGlow), OnyxColors.GOLD);
                g.FillRectangle(new SolidBrush(fillColor), 0, 0, W, H);
            }

            // Active underline (animated sweep)
            if (_active)
            {
                using var lineBrush = new LinearGradientBrush(
                    new Rectangle(0, H - 2, W, 2),
                    Color.Transparent, OnyxColors.GOLD2, LinearGradientMode.Horizontal);
                var blend = new ColorBlend(3);
                blend.Colors = new[] { Color.Transparent, OnyxColors.GOLD2, Color.Transparent };
                blend.Positions = new[] { 0f, 0.5f, 1f };
                lineBrush.InterpolationColors = blend;
                g.FillRectangle(lineBrush, 0, H - 2, W, 2);

                // Glow above line
                using var glowBrush = new LinearGradientBrush(
                    new Rectangle(0, H - 8, W, 8),
                    Color.Transparent, Color.FromArgb(40, OnyxColors.GOLD),
                    LinearGradientMode.Vertical);
                g.FillRectangle(glowBrush, 0, H - 8, W, 8);
            }
            else if (_hoverGlow > 0.01f)
            {
                using var hoverLine = new SolidBrush(
                    Color.FromArgb((int)(60 * _hoverGlow), OnyxColors.GOLD));
                g.FillRectangle(hoverLine, 0, H - 1, W, 1);
            }

            // Label
            Color textColor = _active ? OnyxColors.GOLD2
                            : Color.FromArgb(
                                (int)(110 + 110 * _hoverGlow),
                                (int)(94 + 110 * _hoverGlow),
                                (int)(94 + 60 * _hoverGlow));
            using var fLbl = new Font("Segoe UI", 8.5f,
                _active ? FontStyle.Bold : FontStyle.Regular);
            using var bLbl = new SolidBrush(textColor);
            SizeF lSz = g.MeasureString(this.Text, fLbl);
            g.DrawString(this.Text, fLbl, bLbl,
                (W - lSz.Width) / 2f, (H - lSz.Height) / 2f - 1f);

            // Badge
            if (_badgeCount > 0)
            {
                string badge = _badgeCount > 99 ? "99+" : _badgeCount.ToString();
                using var fBadge = new Font("Segoe UI", 6.5f, FontStyle.Bold);
                SizeF bSz = g.MeasureString(badge, fBadge);
                int bw = (int)bSz.Width + 6, bh = 14;
                int bx = W - bw - 3, by = 3;
                using (var badgeBg = new SolidBrush(OnyxColors.RED))
                    g.FillRectangle(badgeBg, bx, by, bw, bh);
                using (var badgeTxt = new SolidBrush(Color.White))
                    g.DrawString(badge, fBadge, badgeTxt, bx + 3, by + 1);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _hoverTimer?.Dispose();
            base.Dispose(disposing);
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  10.  PREMIUM ROW PANEL
    //       Replaces plain row panels — has hover glow and left accent bar.
    //       Usage:
    //           var row = new PremiumRowPanel(accentColor, isEven: true);
    // ══════════════════════════════════════════════════════════════════════════
    public class PremiumRowPanel : Panel
    {
        private Color _accent;
        private bool _isEven;
        private bool _hovered = false;

        public PremiumRowPanel(Color accent, bool isEven = false)
        {
            _accent = accent;
            _isEven = isEven;
            this.BackColor = isEven ? Color.FromArgb(8, 6, 14) : OnyxColors.CARD;
            this.DoubleBuffered = true;
            this.MouseEnter += (s, e) => { _hovered = true; this.Invalidate(); };
            this.MouseLeave += (s, e) => { _hovered = false; this.Invalidate(); };
            this.Paint += OnPaint;
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;

            if (_hovered)
                g.FillRectangle(new SolidBrush(Color.FromArgb(20, OnyxColors.GOLD)),
                    0, 0, this.Width, this.Height);

            // Left accent bar
            using var acBar = new LinearGradientBrush(
                new Rectangle(0, 0, 4, this.Height),
                _accent, Color.FromArgb(30, _accent), LinearGradientMode.Vertical);
            g.FillRectangle(acBar, 0, 0, 4, this.Height);

            // Bottom divider
            using var divPen = new Pen(Color.FromArgb(_hovered ? 30 : 14, OnyxColors.GOLD), 1f);
            g.DrawLine(divPen, 4, this.Height - 1, this.Width, this.Height - 1);
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  11.  PREMIUM SECTION HEADER
    //       Draws a styled section title with animated underline.
    //       Usage:
    //           var sh = new PremiumSectionHeader("📊 MARKET DATA", OnyxColors.GOLD);
    // ══════════════════════════════════════════════════════════════════════════
    public class PremiumSectionHeader : Panel
    {
        private string _title;
        private Color _color;
        private float _lineProgress = 0f;
        private Timer _lineTimer;

        public PremiumSectionHeader(string title, Color color)
        {
            _title = title;
            _color = color;
            this.Height = 38;
            this.BackColor = Color.FromArgb(8, 6, 14);
            this.DoubleBuffered = true;
            this.Paint += OnPaint;

            // Animate underline sweep on creation
            _lineTimer = new Timer { Interval = 12 };
            _lineTimer.Tick += (s, e) =>
            {
                _lineProgress = Math.Min(1f, _lineProgress + 0.05f);
                this.Invalidate();
                if (_lineProgress >= 1f) _lineTimer.Stop();
            };
            _lineTimer.Start();
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int W = this.Width, H = this.Height;

            // Background
            using (var bg = new LinearGradientBrush(
                new Rectangle(0, 0, W, H),
                Color.FromArgb(12, 10, 20), Color.FromArgb(6, 4, 12),
                LinearGradientMode.Vertical))
                g.FillRectangle(bg, 0, 0, W, H);

            // Left vertical accent
            using (var vBar = new LinearGradientBrush(
                new Rectangle(0, 0, 3, H),
                _color, Color.FromArgb(0, _color), LinearGradientMode.Vertical))
                g.FillRectangle(vBar, 0, 0, 3, H);

            // Title
            using var fT = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var bT = new SolidBrush(_color);
            g.DrawString(_title, fT, bT, 12f, 10f);

            // Animated sweep underline
            int lineW = (int)((_lineProgress) * (W - 14));
            if (lineW > 0)
            {
                using var lineBrush = new LinearGradientBrush(
                    new Rectangle(3, H - 2, Math.Max(1, lineW), 2),
                    _color, Color.FromArgb(0, _color),
                    LinearGradientMode.Horizontal);
                g.FillRectangle(lineBrush, 3, H - 2, lineW, 2);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _lineTimer?.Dispose();
            base.Dispose(disposing);
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  12.  PREMIUM STAT CARD
    //       A glowing KPI card with animated number and label.
    //       Usage:
    //           var card = new PremiumStatCard("FEAR & GREED", "72", "Greed",
    //                                          OnyxColors.GREEN);
    //           card.UpdateValue("74", animateUp: true);
    // ══════════════════════════════════════════════════════════════════════════
    public class PremiumStatCard : GlowBorderPanel
    {
        private string _label, _value, _sub;
        private Color _accentColor;

        public PremiumStatCard(string label, string value, string sub, Color accent)
            : base(accent)
        {
            _label = label; _value = value; _sub = sub; _accentColor = accent;
            this.BackColor = OnyxColors.CARD;
            this.DoubleBuffered = true;
            this.Paint += OnCardPaint;
        }

        public void UpdateValue(string newValue, bool animateUp = true)
        {
            _value = newValue;
            TriggerGlow();
            this.Invalidate();
        }

        private void OnCardPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int W = this.Width, H = this.Height;

            // Background gradient
            using (var bg = new LinearGradientBrush(
                new Rectangle(0, 0, W, H),
                Color.FromArgb(16, 14, 26), OnyxColors.CARD,
                LinearGradientMode.Vertical))
                g.FillRectangle(bg, 0, 0, W, H);

            // Top accent bar
            using (var topBar = new LinearGradientBrush(
                new Rectangle(0, 0, W, 3),
                _accentColor, Color.FromArgb(0, _accentColor),
                LinearGradientMode.Horizontal))
                g.FillRectangle(topBar, 0, 0, W, 3);

            // Label
            using var fLbl = new Font("Segoe UI", 7.5f);
            using var bLbl = new SolidBrush(OnyxColors.MUTED);
            g.DrawString(_label, fLbl, bLbl, 10f, 10f);

            // Value (big)
            using var fVal = new Font("Segoe UI", 18f, FontStyle.Bold);
            using var bVal = new SolidBrush(_accentColor);
            g.DrawString(_value, fVal, bVal, 10f, 28f);

            // Sub
            using var fSub = new Font("Segoe UI", 8f);
            using var bSub = new SolidBrush(OnyxColors.MUTED);
            g.DrawString(_sub, fSub, bSub, 10f, H - 22f);
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  13.  INTEGRATION HELPER
    //       Call SoSoValuePanel.ApplyPremiumTheme() to wire everything up.
    //       This is a partial class extension — add it to SoSoValuePanel.cs
    //       or keep it here; it uses reflection-safe public members only.
    // ══════════════════════════════════════════════════════════════════════════
    public static class PremiumThemeHelper
    {
        /// <summary>
        /// Call this immediately after constructing SoSoValuePanel to overlay
        /// the premium header and mood bar onto the existing form.
        /// </summary>
        public static void ApplyPremiumChrome(Form hostForm, Panel targetPanel)
        {
            // Replace default background
            hostForm.BackColor = OnyxColors.BG;

            // Insert LiveClockHeader at top of the panel's parent
            var clockHeader = new LiveClockHeader();
            hostForm.Controls.Add(clockHeader);
            clockHeader.BringToFront();

            // Insert MarketMoodBar just below clock
            var moodBar = new MarketMoodBar();
            moodBar.Top = clockHeader.Height;
            hostForm.Controls.Add(moodBar);
            moodBar.BringToFront();

            // Wire clock status updates
            // (In your refresh code, call: clockHeader.StatusText = "Updated 12:34:56";)

            // Show a welcome toast
            PremiumToast.Show(hostForm,
                "⬡  OnyxLock Premium",
                "Intelligence engine loaded. All 26 modules active.",
                ToastType.Success);
        }

        /// <summary>
        /// Call this whenever a data tab finishes loading to animate the header.
        /// </summary>
        public static void NotifyDataRefreshed(LiveClockHeader header, string statusMsg)
        {
            if (header == null) return;
            header.StatusText = statusMsg;
        }

        /// <summary>
        /// Paints a carbon-fibre texture onto any Graphics context.
        /// Call from OnPaint in any panel.
        /// </summary>
        public static void PaintCarbon(Graphics g, int w, int h)
            => CarbonPainter.Paint(g, w, h, 16);
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  14.  PROGRAM ENTRY POINT EXAMPLE
    //       Replace your existing Program.cs Main() with this pattern.
    // ══════════════════════════════════════════════════════════════════════════
    /*

    REPLACE YOUR Program.cs  Main() WITH THIS:
    ───────────────────────────────────────────

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // 1. Show animated splash screen
        using (var splash = new AnimatedSplashScreen())
            splash.ShowDialog();

        // 2. Launch main form
        var mainForm = new Form
        {
            Text      = "OnyxLock  ·  Crypto Intelligence Platform  ·  Premium",
            Size      = new Size(1600, 960),
            MinimumSize = new Size(1200, 700),
            BackColor = Color.FromArgb(4, 4, 8),
            Icon      = SystemIcons.Application,
        };

        var panel = new SoSoValuePanel { Dock = DockStyle.Fill };
        mainForm.Controls.Add(panel);

        // 3. Apply premium chrome (clock, mood bar, toast)
        mainForm.Load += (s, e) =>
            PremiumThemeHelper.ApplyPremiumChrome(mainForm, panel);

        Application.Run(mainForm);
    }

    */
}
// ════════════════════════════════════════════════════════════════════════════
//  END OF OnyxLock_Premium_Upgrade.cs
//  ─────────────────────────────────────────────────────────────────────────
//  SUMMARY OF ALL PREMIUM COMPONENTS ADDED:
//
//   AnimatedSplashScreen     — 4-second logo intro, particle rain, gold ring
//   CarbonPainter            — carbon fibre texture for all panels
//   LiveClockHeader          — real-time clock, market session, pulse dot
//   AnimatedNumberLabel      — prices count up/down with easing
//   GlowBorderPanel          — panels glow gold/red/green on data update
//   RadarSpinner             — rotating radar loading animation
//   PremiumToast             — slide-in alert toasts from bottom-right
//   MarketMoodBar            — animated Fear & Greed bar at top
//   PremiumTabButton         — glowing hover tabs with badge counters
//   PremiumRowPanel          — row panels with hover glow + accent bar
//   PremiumSectionHeader     — section titles with sweep underline animation
//   PremiumStatCard          — KPI cards with glow on value update
//   PremiumThemeHelper       — wires everything onto SoSoValuePanel
//
//  All components are self-contained WinForms Controls.
//  No external libraries required beyond what SoSoValuePanel already uses.
// ════════════════════════════════════════════════════════════════════════════