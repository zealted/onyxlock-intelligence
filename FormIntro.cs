#pragma warning disable CS0414  // field assigned but value never used
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SecureLockApp
{
    public partial class FormIntro : Form
    {
        // ── colours ──────────────────────────────────────────────
        private readonly Color BG = Color.FromArgb(13, 13, 15);
        private readonly Color GOLD = Color.FromArgb(200, 164, 90);
        private readonly Color GOLD_LIGHT = Color.FromArgb(226, 196, 122);
        private readonly Color TEXT_MAIN = Color.FromArgb(232, 228, 220);
        private readonly Color TEXT_SUB = Color.FromArgb(194, 189, 180);

        // ── animation state ──────────────────────────────────────
        private struct Line
        {
            public string Text;
            public float FontSize;
            public FontStyle Style;
            public Color TextColor;
            public bool IsFinal;
        }

        private readonly Line[] _lines;

        private string _displayed = "";
        private int _lineIndex = 0;
        private bool _animDone = false;
        private bool _showCursor = true;
        private bool _showButton = false;
        private float _textOpacity = 1f;
        private Line _currentLine;

        // cancellation token — cancelled when user clicks Skip
        private System.Threading.CancellationTokenSource _animCts = new System.Threading.CancellationTokenSource();

        // particles
        private readonly List<Particle> _particles = new List<Particle>();
        private readonly Random _rng = new Random();

        // gold rule at top
        private float _ruleOpacity = 0f;
        private float _waterOpacity = 0f;

        // timers
        private Timer _cursorTimer;
        private Timer _renderTimer;

        // buttons
        private Button _btnStart;
        private Button _btnSkip;

        // ── fonts ─────────────────────────────────────────────────
        private Font _fontSerif;
        private Font _fontSans;

        // ── background music (MCI - no UI popup) ─────────────────
        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string command, System.Text.StringBuilder returnString, int returnLength, IntPtr hwndCallback);

        private bool _musicPlaying = false;

        public FormIntro()
        {
            this.Text = "OnyxLock";
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = BG;
            this.DoubleBuffered = true;

            try { _fontSerif = new Font("Cormorant Garamond", 24f, FontStyle.Regular); }
            catch { _fontSerif = new Font("Georgia", 24f, FontStyle.Regular); }

            try { _fontSans = new Font("Jost", 16f, FontStyle.Regular); }
            catch { _fontSans = new Font("Segoe UI", 16f, FontStyle.Regular); }

            _lines = new Line[]
            {
                new Line { Text = "Welcome to OnyxLock.",                                                        FontSize = 32, Style = FontStyle.Regular, TextColor = TEXT_MAIN,  IsFinal = false },
                new Line { Text = "The crypto market never sleeps.\nNeither do the threats.",                   FontSize = 18, Style = FontStyle.Regular, TextColor = TEXT_SUB,   IsFinal = false },
                new Line { Text = "Seed phrases stolen.\nWallets drained.\nSignals leaked before you act.",    FontSize = 18, Style = FontStyle.Regular, TextColor = GOLD,       IsFinal = false },
                new Line { Text = "SoSoValue gives you the brain —\nmarket data, research, intelligence.",      FontSize = 19, Style = FontStyle.Regular, TextColor = TEXT_SUB,   IsFinal = false },
                new Line { Text = "SoDEX gives you the hands —\non-chain execution, real trading flows.",       FontSize = 18, Style = FontStyle.Regular, TextColor = TEXT_SUB,   IsFinal = false },
                new Line { Text = "OnyxLock protects both.\nHides your files. Locks your screen.\nCatches every intruder.", FontSize = 18, Style = FontStyle.Regular, TextColor = GOLD, IsFinal = false },
                new Line { Text = "Use the brain. Move with the hands.\nLet nothing compromise the mission.",   FontSize = 19, Style = FontStyle.Regular, TextColor = TEXT_MAIN,  IsFinal = false },
                new Line { Text = "Your keys. Your signals. Your silence.",                                      FontSize = 23, Style = FontStyle.Regular, TextColor = TEXT_MAIN,  IsFinal = false },
                new Line { Text = "Let's secure your world.",                                                   FontSize = 30, Style = FontStyle.Regular, TextColor = TEXT_MAIN,  IsFinal = true  },
            };

            // ── GET STARTED button ────────────────────────────────
            _btnStart = new Button
            {
                Text = "GET STARTED",
                FlatStyle = FlatStyle.Flat,
                BackColor = BG,
                ForeColor = GOLD,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                Size = new Size(200, 46),
                Visible = false,
                Cursor = Cursors.Hand
            };
            _btnStart.FlatAppearance.BorderColor = GOLD;
            _btnStart.FlatAppearance.BorderSize = 1;
            _btnStart.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 200, 164, 90);
            _btnStart.Click += BtnStart_Click;
            this.Controls.Add(_btnStart);

            // ── SKIP button ───────────────────────────────────────
            _btnSkip = new Button
            {
                Text = "SKIP  ›",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 200, 164, 90),
                ForeColor = Color.FromArgb(200, 164, 90),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Size = new Size(100, 34),
                Cursor = Cursors.Hand,
                Visible = true,
                TabStop = false
            };
            _btnSkip.FlatAppearance.BorderColor = Color.FromArgb(80, 200, 164, 90);
            _btnSkip.FlatAppearance.BorderSize = 1;
            _btnSkip.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 200, 164, 90);
            _btnSkip.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 200, 164, 90);
            _btnSkip.Click += BtnSkip_Click;
            this.Controls.Add(_btnSkip);

            // Cursor blink timer
            _cursorTimer = new Timer { Interval = 550 };
            _cursorTimer.Tick += (s, e) => { _showCursor = !_showCursor; this.Invalidate(); };
            _cursorTimer.Start();

            // Render / particle timer
            _renderTimer = new Timer { Interval = 16 };
            _renderTimer.Tick += (s, e) => { UpdateParticles(); this.Invalidate(); };
            _renderTimer.Start();

            this.Paint += FormIntro_Paint;
            this.Resize += (s, e) => PositionButtons();

            this.Shown += (s, e) =>
            {
                PositionButtons();
                _btnSkip.BringToFront();
                _btnSkip.Visible = true;
                _btnSkip.Refresh();
                StartIntroMusic();   // FIX6: begin music when intro is shown
            };

            RunAnimation();
        }

        // ─────────────────────────────────────────────────────────
        //  Intro music helpers  (Lovers.mp3 embedded as resource)
        // ─────────────────────────────────────────────────────────

        // Holds the path to the temp file we extract the MP3 into at runtime.
        private string _musicTempPath = null;
        private string _mciAlias = "onyxintro";

        private void StartIntroMusic()
        {
            try
            {
                // ── 1. Extract the embedded MP3 to a temp file ──────────
                var asm = System.Reflection.Assembly.GetExecutingAssembly();
                string resName = "SecureLockApp.Lovers.mp3";

                using (var stream = asm.GetManifestResourceStream(resName))
                {
                    if (stream == null) return;

                    _musicTempPath = System.IO.Path.Combine(
                        System.IO.Path.GetTempPath(),
                        "onyxlock_intro_" + System.IO.Path.GetRandomFileName() + ".mp3");

                    using (var fs = System.IO.File.Create(_musicTempPath))
                        stream.CopyTo(fs);
                }

                // ── 2. Play silently via MCI (no UI, no popup) ──────────
                mciSendString("open \"" + _musicTempPath + "\" type mpegvideo alias " + _mciAlias, null, 0, IntPtr.Zero);
                mciSendString("play " + _mciAlias + " repeat", null, 0, IntPtr.Zero);
                _musicPlaying = true;
            }
            catch { /* audio unavailable — silent fallback */ }
        }

        private void StopIntroMusic()
        {
            try
            {
                if (_musicPlaying)
                {
                    mciSendString("stop " + _mciAlias, null, 0, IntPtr.Zero);
                    mciSendString("close " + _mciAlias, null, 0, IntPtr.Zero);
                    _musicPlaying = false;
                }
            }
            catch { }

            // Clean up the temp MP3 extracted from the embedded resource
            try
            {
                if (!string.IsNullOrEmpty(_musicTempPath) &&
                    System.IO.File.Exists(_musicTempPath))
                {
                    System.IO.File.Delete(_musicTempPath);
                    _musicTempPath = null;
                }
            }
            catch { }
        }

        // ─────────────────────────────────────────────────────────
        //  SKIP HANDLER
        // ─────────────────────────────────────────────────────────
        private void BtnSkip_Click(object sender, EventArgs e)
        {
            _animCts.Cancel();   // instantly cancels ALL pending Task.Delays
            ShowGetStarted();
        }

        private void ShowGetStarted()
        {
            _animDone = true;
            _showButton = true;
            _displayed = "";

            _currentLine = _lines[_lines.Length - 1];
            _displayed = _currentLine.Text;
            _textOpacity = 1f;

            _btnSkip.Visible = false;
            PositionButtons();

            if (_btnStart.InvokeRequired)
                _btnStart.Invoke(new Action(() => _btnStart.Visible = true));
            else
                _btnStart.Visible = true;

            this.Invalidate();
        }

        // ─────────────────────────────────────────────────────────
        //  ANIMATION SEQUENCER
        // ─────────────────────────────────────────────────────────
        private async void RunAnimation()
        {
            var ct = _animCts.Token;
            try
            {
                await Task.Delay(400, ct);

                _ruleOpacity = 1f;
                _waterOpacity = 1f;
                await Task.Delay(700, ct);

                for (int i = 0; i < _lines.Length; i++)
                {
                    _currentLine = _lines[i];
                    await TypeLine(_lines[i], ct);

                    if (!_lines[i].IsFinal)
                    {
                        int pause = _lines[i].TextColor == GOLD ? 1700 : 1250;
                        await Task.Delay(pause, ct);
                        await DustOut(ct);
                        await Task.Delay(280, ct);
                    }
                }

                // Natural end — hide skip, show Get Started
                _btnSkip.Visible = false;
                _animDone = true;
                _showButton = true;
                PositionButtons();

                if (_btnStart.InvokeRequired)
                    _btnStart.Invoke(new Action(() => _btnStart.Visible = true));
                else
                    _btnStart.Visible = true;
            }
            catch (TaskCanceledException)
            {
                // Skip was pressed — ShowGetStarted() has already handled the UI
            }
        }

        private async Task TypeLine(Line line, System.Threading.CancellationToken ct)
        {
            _displayed = "";
            _textOpacity = 1f;
            _currentLine = line;

            string[] segments = line.Text.Split('\n');
            string full = "";

            foreach (string seg in segments)
            {
                foreach (char c in seg)
                {
                    if (ct.IsCancellationRequested) { _displayed = line.Text; return; }
                    full += c;
                    _displayed = full;
                    try { await Task.Delay(30 + _rng.Next(28), ct); } catch (OperationCanceledException) { _displayed = line.Text; return; }
                }
                if (seg != segments[segments.Length - 1])
                    full += "\n";
            }

            _displayed = full;
            try { await Task.Delay(950, ct); } catch (OperationCanceledException) { }
        }

        private async Task DustOut(System.Threading.CancellationToken ct)
        {
            SpawnParticles();
            for (float f = 1f; f >= 0f; f -= 0.07f)
            {
                if (ct.IsCancellationRequested) { _textOpacity = 0f; _displayed = ""; return; }
                _textOpacity = Math.Max(0f, f);
                try { await Task.Delay(16, ct); } catch (OperationCanceledException) { _textOpacity = 0f; _displayed = ""; return; }
            }
            _textOpacity = 0f;
            _displayed = "";
            try { await Task.Delay(240, ct); } catch (OperationCanceledException) { }
        }

        // ─────────────────────────────────────────────────────────
        //  PARTICLES
        // ─────────────────────────────────────────────────────────
        private class Particle
        {
            public float X, Y, VX, VY, Size, Life, MaxLife;
            public Color Col;
        }

        private void SpawnParticles()
        {
            float cx = this.Width / 2f;
            float cy = this.Height / 2f;

            Color[] cols = { Color.FromArgb(200,164,90), Color.FromArgb(226,196,122),
                             Color.FromArgb(160,120,48), Color.FromArgb(212,176,106),
                             Color.FromArgb(240,208,144) };

            for (int i = 0; i < 70; i++)
            {
                double angle = _rng.NextDouble() * Math.PI * 2;
                float dist = 50 + (float)_rng.NextDouble() * 130;
                float dur = 0.5f + (float)_rng.NextDouble() * 0.8f;

                _particles.Add(new Particle
                {
                    X = cx + (float)(_rng.NextDouble() - 0.5) * 300,
                    Y = cy + (float)(_rng.NextDouble() - 0.5) * 80,
                    VX = (float)Math.Cos(angle) * dist / (dur * 60f),
                    VY = (float)Math.Sin(angle) * dist / (dur * 60f) - 0.5f,
                    Size = 1.5f + (float)_rng.NextDouble() * 4f,
                    Life = dur * 60f,
                    MaxLife = dur * 60f,
                    Col = cols[_rng.Next(cols.Length)]
                });
            }
        }

        private void UpdateParticles()
        {
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                var p = _particles[i];
                p.X += p.VX;
                p.Y += p.VY;
                p.Life -= 1f;
                if (p.Life <= 0) _particles.RemoveAt(i);
            }
        }

        // ─────────────────────────────────────────────────────────
        //  PAINT
        // ─────────────────────────────────────────────────────────
        private void FormIntro_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            g.Clear(BG);

            // Radial glow
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(this.Width / 2 - 300, this.Height / 2 - 200, 600, 400);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb(18, 200, 164, 90);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillEllipse(pgb, this.Width / 2 - 300, this.Height / 2 - 200, 600, 400);
                }
            }

            // Top gold rule
            if (_ruleOpacity > 0)
            {
                int alpha = (int)(153 * _ruleOpacity);
                using (var lgb = new LinearGradientBrush(
                    new Point(0, 0), new Point(this.Width, 0),
                    Color.Transparent, Color.Transparent))
                {
                    lgb.InterpolationColors = new ColorBlend
                    {
                        Colors = new[]
                        {
                            Color.Transparent,
                            Color.FromArgb(alpha, GOLD),
                            Color.FromArgb(alpha, GOLD),
                            Color.Transparent
                        },
                        Positions = new[] { 0f, 0.3f, 0.7f, 1f }
                    };
                    g.FillRectangle(lgb, 0, 0, this.Width, 1);
                }
            }

            // Watermark
            if (_waterOpacity > 0)
            {
                int alpha = (int)(64 * _waterOpacity);
                using (var f = new Font("Georgia", 9f, FontStyle.Regular))
                using (var b = new SolidBrush(Color.FromArgb(alpha, GOLD)))
                {
                    g.DrawString("ONYXLOCK", f, b, 28, this.Height - 28);
                }
            }

            // Particles
            foreach (var p in _particles)
            {
                float t = p.Life / p.MaxLife;
                int alpha = (int)(255 * t);
                float sz = p.Size * t;
                if (sz < 0.5f) continue;
                using (var b = new SolidBrush(Color.FromArgb(alpha, p.Col)))
                    g.FillEllipse(b, p.X - sz / 2, p.Y - sz / 2, sz, sz);
            }

            // Main text
            if (_displayed.Length > 0 && _textOpacity > 0)
            {
                int alpha = (int)(255 * _textOpacity);
                Color tColor = Color.FromArgb(alpha, _currentLine.TextColor);

                float fontSize = _currentLine.FontSize;
                bool isSerif = _currentLine.TextColor == TEXT_MAIN;

                Font drawFont;
                try
                {
                    drawFont = isSerif
                        ? new Font("Cormorant Garamond", fontSize, _currentLine.Style)
                        : new Font("Segoe UI", fontSize * 0.75f, _currentLine.Style);
                }
                catch
                {
                    drawFont = new Font("Georgia", fontSize * 0.75f, _currentLine.Style);
                }

                string drawText = _displayed;
                if (_showCursor && !_animDone) drawText += "|";

                using (drawFont)
                using (var b = new SolidBrush(tColor))
                {
                    var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    RectangleF rect = new RectangleF(
                        this.Width / 2f - 350,
                        this.Height / 2f - 100,
                        700, 200);
                    g.DrawString(drawText, drawFont, b, rect, sf);
                }
            }
        }

        // ─────────────────────────────────────────────────────────
        //  BUTTON POSITIONING
        // ─────────────────────────────────────────────────────────
        private void PositionButtons()
        {
            int w = this.Width > 0 ? this.Width : Screen.PrimaryScreen.Bounds.Width;
            int h = this.Height > 0 ? this.Height : Screen.PrimaryScreen.Bounds.Height;

            // GET STARTED — centred, slightly below middle
            _btnStart.Location = new Point(
                (w - _btnStart.Width) / 2,
                (h - _btnStart.Height) / 2 + 120);

            // SKIP — bottom-right corner, always visible during animation
            _btnSkip.Location = new Point(
                w - _btnSkip.Width - 32,
                h - _btnSkip.Height - 28);
        }

        // ─────────────────────────────────────────────────────────
        //  BUTTON CLICK HANDLERS
        // ─────────────────────────────────────────────────────────
        private void BtnStart_Click(object sender, EventArgs e)
        {
            StopIntroMusic();   // FIX6: stop music when Get Started is clicked
            var signIn = new OnyxProfileForm();
            signIn.Show();
            this.Hide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopIntroMusic();   // FIX6: also stop if form is closed any other way
            _cursorTimer?.Stop();
            _renderTimer?.Stop();
            _animCts?.Cancel();
            _animCts?.Dispose();
            base.OnFormClosed(e);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "FormIntro";
            this.Load += new System.EventHandler(this.FormIntro_Load);
            this.ResumeLayout(false);
        }

        private void FormIntro_Load(object sender, EventArgs e)
        {
            PositionButtons();
        }
    }
}