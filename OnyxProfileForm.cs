using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecureLockApp
{
    // =========================================================================
    //  USER RECORD
    // =========================================================================
    public class UserRecord
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Salt { get; set; } = "";
        public string SecurityAnswer { get; set; } = "";
        public string SecuritySalt { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string AuthMethod { get; set; } = "Email/Password";
        public int FailedAttempts { get; set; } = 0;
        public DateTime? LockoutUntil { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public List<string> LoginHistory { get; set; } = new List<string>();
    }

    // =========================================================================
    //  BUFFERED PANEL
    // =========================================================================
    internal class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.DoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }
        protected override CreateParams CreateParams
        {
            get { var cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; }
        }
    }

    // =========================================================================
    //  ONYXPROFILEFORM
    // =========================================================================
    public class OnyxProfileForm : Form
    {
        // ── Storage ───────────────────────────────────────────────────────────
        private static readonly string DataDir =
            Path.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.CommonApplicationData), "OnyxLock");
        private static readonly string UsersFile = Path.Combine(DataDir, "users.json");
        private static readonly string SessionFile = Path.Combine(DataDir, "session.json");
        private static readonly string AccentFile = Path.Combine(DataDir, "accent.txt");

        // ── Colours ───────────────────────────────────────────────────────────
        static readonly Color BG = Color.FromArgb(7, 7, 11);
        static readonly Color CARD_BG = Color.FromArgb(16, 15, 12);
        static readonly Color PURPLE = Color.FromArgb(180, 140, 30);
        static readonly Color INPUT_BG = Color.FromArgb(24, 22, 16);
        static readonly Color INPUT_BORDER = Color.FromArgb(80, 65, 25);
        static readonly Color TEXT_MAIN = Color.FromArgb(232, 228, 220);
        static readonly Color TEXT_SUB = Color.FromArgb(150, 145, 130);
        static readonly Color DIVIDER = Color.FromArgb(55, 48, 20);
        private Color GOLD = Color.FromArgb(212, 175, 55);
        private Color GOLD_LIGHT = Color.FromArgb(245, 208, 96);

        // ── Carousel ──────────────────────────────────────────────────────────
        private Image[] _slides;
        private string[] _slideCaptions = {
            "OnyxCapital  ·  ...You Gotta See This!",
            "Powered by SoSoValue  ·  Enable Crypto Investment for the Global Masses"
        };
        private int _slideIndex = 0;
        private Timer _slideTimer;
        private float _slideAlpha = 1f;
        private bool _fadingOut = false;
        private Timer _fadeTimer;

        // ── Option C animation state ──────────────────────────────────────────
        private float _borderGlow = 0f;
        private bool _glowGrowing = true;
        private float _topLinePos = 0f;
        private Timer _animTimer;
        private readonly Random _rng = new Random();

        private struct Particle { public float X, Y, Size, Speed, Opacity; }
        private List<Particle> _particles = new List<Particle>();
        private Timer _particleSpawnTimer;

        // ── Auth state ────────────────────────────────────────────────────────
        private enum Screen { SignIn, SignUp, Forgot }
        private Screen _screen = Screen.SignIn;
        private Dictionary<string, UserRecord> _users =
            new Dictionary<string, UserRecord>(StringComparer.OrdinalIgnoreCase);

        // ── Email verification ────────────────────────────────────────────────
        private string _pendingVerifyCode = "";
        private DateTime _codeExpiry = DateTime.MinValue;
        private string _pendingEmail = "";

        // ── Panels ────────────────────────────────────────────────────────────
        private Panel _leftPanel;
        private BufferedPanel _rightPanel;
        private Label _captionLbl;
        private Panel _dotsPanel;

        // ── Screen panels ─────────────────────────────────────────────────────
        private Panel _signInPanel;
        private Panel _signUpPanel;
        private Panel _forgotPanel;

        // ── Sign-In controls ──────────────────────────────────────────────────
        private TextBox _siEmail, _siPass;
        private Button _siPassToggle, _siBtnSignIn;
        private Button _siBtnGoogle, _siBtnGitHub;
        private CheckBox _siRemember;
        private Label _siErr, _siCaps, _siForgotLbl;

        // ── Sign-Up controls ──────────────────────────────────────────────────
        private TextBox _suName, _suEmail, _suPass, _suConf;
        private Button _suPassToggle, _suConfToggle, _suBtnCreate;
        private Button _suBtnGoogle, _suBtnGitHub;
        private Panel _strengthFill;
        private Label _strengthTxt, _suErr, _suCaps;

        // ── Forgot controls ───────────────────────────────────────────────────
        private TextBox _fpEmail, _fpSec, _fpPass;
        private Button _fpPassToggle, _fpBtnReset;
        private Label _fpErr;

        // ── Toast ─────────────────────────────────────────────────────────────
        private Label _toast;
        private Timer _toastTimer;

        // ── Nav dots ──────────────────────────────────────────────────────────
        private Panel[] _navDots;

        // =========================================================================
        public OnyxProfileForm()
        {
            EnsureDataDir();
            LoadUsers();
            LoadAccent();

            Text = "OnyxLock — Sign In";
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            BackColor = BG;
            DoubleBuffered = true;
            StartPosition = FormStartPosition.CenterScreen;

            LoadSlideImages();
            BuildUI();
            StartCarousel();
            InitToastTimer();
            InitAnimations();
        }

        // =========================================================================
        //  OPTION C ANIMATIONS
        // =========================================================================
        private void InitAnimations()
        {
            _animTimer = new Timer { Interval = 16 };
            _animTimer.Tick += (s, e) =>
            {
                if (_glowGrowing) { _borderGlow += 0.02f; if (_borderGlow >= 1f) _glowGrowing = false; }
                else { _borderGlow -= 0.02f; if (_borderGlow <= 0f) _glowGrowing = true; }

                _topLinePos += 0.004f;
                if (_topLinePos > 1f) _topLinePos = 0f;

                for (int i = _particles.Count - 1; i >= 0; i--)
                {
                    var p = _particles[i];
                    p.Y -= p.Speed;
                    p.Opacity -= 0.004f;
                    if (p.Y < 0 || p.Opacity <= 0) _particles.RemoveAt(i);
                    else _particles[i] = p;
                }

                _rightPanel?.Invalidate();
            };
            _animTimer.Start();

            _particleSpawnTimer = new Timer { Interval = 280 };
            _particleSpawnTimer.Tick += (s, e) =>
            {
                if (_rightPanel == null) return;
                _particles.Add(new Particle
                {
                    X = (float)(_rng.NextDouble() * _rightPanel.Width),
                    Y = _rightPanel.Height - 5,
                    Size = (float)(_rng.NextDouble() * 3 + 1),
                    Speed = (float)(_rng.NextDouble() * 0.8 + 0.3),
                    Opacity = (float)(_rng.NextDouble() * 0.45 + 0.15)
                });
            };
            _particleSpawnTimer.Start();
        }

        // =========================================================================
        //  RIGHT PANEL PAINT — Option C effects
        // =========================================================================
        private void RightPanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int W = _rightPanel.Width;
            int H = _rightPanel.Height;

            g.Clear(CARD_BG);

            // Gold glow top-left
            float glowAlpha = 0.08f + _borderGlow * 0.10f;
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(-80, -80, 300, 300);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb((int)(glowAlpha * 255), GOLD);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, path);
                }
            }

            // Purple glow bottom-right
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(W - 160, H - 160, 280, 280);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb((int)((0.07f + _borderGlow * 0.09f) * 255), GOLD);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    g.FillPath(pgb, path);
                }
            }

            // Pulsing border
            float borderAlpha = 0.20f + _borderGlow * 0.55f;
            using (var pen = new Pen(Color.FromArgb((int)(borderAlpha * 255), GOLD), 1.5f))
                g.DrawRectangle(pen, 0, 0, W - 1, H - 1);

            // Animated gold top-line sweep
            int lineCenter = (int)(_topLinePos * (W + 200)) - 100;
            using (var lgb = new LinearGradientBrush(
                new Rectangle(lineCenter - 120, 0, 240, 3),
                Color.Transparent, Color.Transparent,
                LinearGradientMode.Horizontal))
            {
                lgb.InterpolationColors = new ColorBlend(5)
                {
                    Colors = new[] {
                        Color.Transparent,
                        Color.FromArgb(60,  GOLD.R, GOLD.G, GOLD.B),
                        Color.FromArgb(200, GOLD_LIGHT.R, GOLD_LIGHT.G, GOLD_LIGHT.B),
                        Color.FromArgb(60,  GOLD.R, GOLD.G, GOLD.B),
                        Color.Transparent },
                    Positions = new[] { 0f, 0.2f, 0.5f, 0.8f, 1f }
                };
                g.FillRectangle(lgb, lineCenter - 120, 0, 240, 2);
            }

            // Floating gold particles
            foreach (var p in _particles)
            {
                int alpha = Math.Max(0, Math.Min(255, (int)(p.Opacity * 255)));
                using (var br = new SolidBrush(Color.FromArgb(alpha, GOLD)))
                    g.FillEllipse(br, p.X, p.Y, p.Size, p.Size);
            }
        }

        // =========================================================================
        //  API SYNC
        // =========================================================================
        private async void SyncUserToApi(string email, string name)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol =
                    (System.Net.SecurityProtocolType)3072;
                var url = string.Format(
                    "https://onyxlockapi.onrender.com/api/auth/sync?email={0}&name={1}&device={2}",
                    Uri.EscapeDataString(email ?? ""),
                    Uri.EscapeDataString(name ?? ""),
                    Uri.EscapeDataString(Environment.MachineName));
                using (var wc = new System.Net.WebClient())
                {
                    wc.Encoding = System.Text.Encoding.UTF8;
                    await wc.DownloadStringTaskAsync(url);
                }
            }
            catch { }
        }

        // =========================================================================
        //  LOAD SLIDE IMAGES — full cover, no squish
        // =========================================================================
        private void LoadSlideImages()
        {
            _slides = new Image[2];
            string[] names = { "onycapital.jpeg", "sosovalue.jpeg" };
            string[] resNames = { "SecureLockApp.onycapital.jpeg", "SecureLockApp.sosovalue.jpeg" };

            var asm = Assembly.GetExecutingAssembly();
            for (int i = 0; i < 2; i++)
            {
                try
                {
                    using (var s = asm.GetManifestResourceStream(resNames[i]))
                        if (s != null)
                        { _slides[i] = Image.FromStream(new MemoryStream(ReadAll(s))); continue; }
                }
                catch { }

                foreach (string folder in new[] {
                    AppDomain.CurrentDomain.BaseDirectory,
                    Path.GetDirectoryName(Application.ExecutablePath),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images"),
                    @"C:\ProgramData\OnyxLock", @"C:\ProgramData\Onyx" })
                {
                    try
                    {
                        string fp = Path.Combine(folder, names[i]);
                        if (File.Exists(fp))
                        { _slides[i] = Image.FromStream(new MemoryStream(File.ReadAllBytes(fp))); break; }
                    }
                    catch { }
                }
            }
        }

        private byte[] ReadAll(Stream s)
        { using (var ms = new MemoryStream()) { s.CopyTo(ms); return ms.ToArray(); } }

        // =========================================================================
        //  BUILD UI
        // =========================================================================
        private void BuildUI()
        {
            var outer = new Panel { Dock = DockStyle.Fill, BackColor = BG };
            Controls.Add(outer);

            var card = new Panel
            {
                BackColor = CARD_BG,
                Size = new Size(1160, 700),
                Anchor = AnchorStyles.None
            };
            outer.Controls.Add(card);
            outer.Resize += (s, e) => CenterCard(card, outer);
            CenterCard(card, outer);

            // Left panel
            _leftPanel = new Panel
            {
                Size = new Size(460, 700),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(10, 9, 6)
            };
            _leftPanel.Paint += LeftPanel_Paint;
            card.Controls.Add(_leftPanel);

            _captionLbl = new Label
            {
                Text = _slideCaptions[0],
                ForeColor = Color.FromArgb(200, TEXT_MAIN),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10f),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(420, 40),
                Location = new Point(20, 625)
            };
            _leftPanel.Controls.Add(_captionLbl);

            _dotsPanel = new Panel
            {
                Size = new Size(60, 12),
                Location = new Point(200, 672),
                BackColor = Color.Transparent
            };
            _dotsPanel.Paint += DotPanel_Paint;
            _leftPanel.Controls.Add(_dotsPanel);

            // Right panel — BufferedPanel for smooth animation
            _rightPanel = new BufferedPanel
            {
                Size = new Size(700, 700),
                Location = new Point(460, 0),
                BackColor = CARD_BG
            };
            _rightPanel.Paint += RightPanel_Paint;
            card.Controls.Add(_rightPanel);

            BuildNavDots();
            BuildToast(outer);
            BuildSignInScreen();
            BuildSignUpScreen();
            BuildForgotScreen();

            ShowScreen(Screen.SignIn);
        }

        private void CenterCard(Panel card, Panel outer)
        {
            card.Location = new Point(
                (outer.Width - card.Width) / 2,
                (outer.Height - card.Height) / 2);
        }

        // =========================================================================
        //  LEFT PANEL — full cover image, no squish
        // =========================================================================
        private void LeftPanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.Clear(Color.FromArgb(10, 9, 6));

            var img = _slides[_slideIndex];
            if (img != null)
            {
                int alpha = (int)(255 * _slideAlpha);
                var attr = new System.Drawing.Imaging.ImageAttributes();
                float[][] mat = {
                    new float[]{1,0,0,0,0}, new float[]{0,1,0,0,0},
                    new float[]{0,0,1,0,0}, new float[]{0,0,0,alpha/255f,0},
                    new float[]{0,0,0,0,1}
                };
                attr.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix(mat));

                // COVER: fills full panel, crops centre — no squish
                int panelW = _leftPanel.Width;
                int panelH = _leftPanel.Height;
                float scaleX = (float)panelW / img.Width;
                float scaleY = (float)panelH / img.Height;
                float scale = Math.Max(scaleX, scaleY);
                int drawW = (int)(img.Width * scale);
                int drawH = (int)(img.Height * scale);
                int offX = (panelW - drawW) / 2;
                int offY = (panelH - drawH) / 2;

                g.DrawImage(img,
                    new Rectangle(offX, offY, drawW, drawH),
                    0, 0, img.Width, img.Height,
                    GraphicsUnit.Pixel, attr);
            }

            // Bottom fade
            using (var lgb = new LinearGradientBrush(
                new Point(0, _leftPanel.Height - 220), new Point(0, _leftPanel.Height),
                Color.Transparent, Color.FromArgb(245, 10, 9, 6)))
                g.FillRectangle(lgb, 0, _leftPanel.Height - 220, _leftPanel.Width, 220);

            // Top fade
            using (var lgb = new LinearGradientBrush(
                new Point(0, 0), new Point(0, 70),
                Color.FromArgb(160, 10, 9, 6), Color.Transparent))
                g.FillRectangle(lgb, 0, 0, _leftPanel.Width, 70);

            // Gold divider line
            using (var pen = new Pen(Color.FromArgb(80, GOLD), 1f))
                g.DrawLine(pen, _leftPanel.Width - 1, 0, _leftPanel.Width - 1, _leftPanel.Height);
        }

        private void DotPanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 0; i < _slides.Length; i++)
            {
                using (var br = new SolidBrush(i == _slideIndex
                    ? GOLD : Color.FromArgb(80, GOLD)))
                {
                    int w = i == _slideIndex ? 20 : 8;
                    g.FillEllipse(br, i == 0 ? 0 : 30, 2, w, 8);
                }
            }
        }

        // =========================================================================
        //  NAV DOTS
        // =========================================================================
        private void BuildNavDots()
        {
            _navDots = new Panel[3];
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var d = new Panel
                {
                    Size = new Size(8, 8),
                    Cursor = Cursors.Hand,
                    BackColor = Color.Transparent
                };
                d.Paint += (s, ev) => NavDot_Paint(s as Panel, ev);
                d.Click += (s, ev) =>
                {
                    Screen[] m = { Screen.SignIn, Screen.SignUp, Screen.Forgot };
                    ShowScreen(m[idx]);
                };
                _rightPanel.Controls.Add(d);
                _navDots[i] = d;
            }
            LayoutNavDots();
        }

        private void LayoutNavDots()
        {
            int totalW = _navDots.Length * 10 + (_navDots.Length - 1) * 6;
            int startX = (_rightPanel.Width - totalW) / 2;
            for (int i = 0; i < _navDots.Length; i++)
            {
                _navDots[i].Width = i == (int)_screen ? 20 : 8;
                _navDots[i].Location = new Point(startX + i * 16, 12);
                _navDots[i].BringToFront();
                _navDots[i].Invalidate();
            }
        }

        private void NavDot_Paint(Panel p, PaintEventArgs e)
        {
            if (p == null) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color c = p.Width > 10 ? GOLD_LIGHT : Color.FromArgb(60, 255, 255, 255);
            using (var path = RoundRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 4))
            using (var br = new SolidBrush(c))
                g.FillPath(br, path);
        }

        // =========================================================================
        //  TOAST
        // =========================================================================
        private void BuildToast(Panel outer)
        {
            _toast = new Label
            {
                AutoSize = false,
                Size = new Size(300, 38),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = TEXT_MAIN,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            _toast.Paint += Toast_Paint;
            outer.Controls.Add(_toast);
            _toast.BringToFront();
            outer.Resize += (s, e) =>
            {
                _toast.Location = new Point((outer.Width - _toast.Width) / 2, outer.Height - 60);
                _toast.BringToFront();
            };
        }

        private void Toast_Paint(object sender, PaintEventArgs e)
        {
            var p = (Label)sender; var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 10))
            {
                using (var br = new SolidBrush(Color.FromArgb(235, 20, 20, 35))) g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(150, GOLD), 1f)) g.DrawPath(pen, path);
            }
            using (var br = new SolidBrush(TEXT_MAIN))
            using (var sf = Centered())
                g.DrawString(p.Text, p.Font, br, new RectangleF(0, 0, p.Width, p.Height), sf);
        }

        private void InitToastTimer()
        {
            _toastTimer = new Timer { Interval = 2800 };
            _toastTimer.Tick += (s, e) => { _toast.Visible = false; _toastTimer.Stop(); };
        }

        private void ShowToast(string msg)
        {
            if (_toast == null) return;
            _toast.Text = msg; _toast.Visible = true; _toast.BringToFront();
            _toastTimer.Stop(); _toastTimer.Start();
        }

        // =========================================================================
        //  SHOW SCREEN
        // =========================================================================
        private void ShowScreen(Screen s)
        {
            _screen = s;
            if (_signInPanel != null) _signInPanel.Visible = s == Screen.SignIn;
            if (_signUpPanel != null) _signUpPanel.Visible = s == Screen.SignUp;
            if (_forgotPanel != null) _forgotPanel.Visible = s == Screen.Forgot;
            LayoutNavDots();
        }

        // =========================================================================
        //  SIGN-IN SCREEN
        // =========================================================================
        private void BuildSignInScreen()
        {
            _signInPanel = MakeScreenPanel();

            int W = _rightPanel.Width;
            int y = 36;

            AddCentredLabel(_signInPanel, "⬡  OnyxLock",
                new Font("Segoe UI", 13f, FontStyle.Bold), GOLD, W, y); y += 58;

            AddCentredLabel(_signInPanel, "Welcome back",
                new Font("Segoe UI", 28f, FontStyle.Bold), TEXT_MAIN, W, y); y += 46;

            AddCentredLabel(_signInPanel, "Sign in to your vault",
                new Font("Segoe UI", 11f), TEXT_SUB, W, y); y += 38;

            _siBtnGoogle = MakeSocialBtn("G  ·  Google", y, 50);
            _siBtnGitHub = MakeSocialBtn("⬡  ·  GitHub", y, 365);
            _siBtnGoogle.Size = new Size(280, 42);
            _siBtnGitHub.Size = new Size(280, 42);
            _siBtnGoogle.Click += async (s, e) => await HandleGoogleLogin();
            _siBtnGitHub.Click += async (s, e) => await HandleGitHubLogin();
            _signInPanel.Controls.Add(_siBtnGoogle);
            _signInPanel.Controls.Add(_siBtnGitHub);
            y += 54;

            AddOrDivider(_signInPanel, y, 600); y += 36;

            _siErr = MakeErrLabel(600);
            _siErr.Location = new Point(50, y);
            _signInPanel.Controls.Add(_siErr); y += 20;

            AddFieldLabel(_signInPanel, "EMAIL OR USERNAME", new Point(50, y)); y += 22;
            _siEmail = MakeInputBox(_signInPanel, y, "your@email.com or username", 600); y += 54;

            AddFieldLabel(_signInPanel, "PASSWORD", new Point(50, y)); y += 22;
            MakePasswordContainer(_signInPanel, y, 600, out _siPass, out _siPassToggle);
            _siPassToggle.Click += (s, e) => TogglePass(_siPass, _siPassToggle);
            _siPass.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnSignIn_Click(null, null); };
            y += 54;

            _siCaps = MakeCapsLabel(600);
            _siCaps.Location = new Point(50, y);
            _signInPanel.Controls.Add(_siCaps);
            _siPass.KeyDown += (s, e) => _siCaps.Visible = Control.IsKeyLocked(Keys.CapsLock);
            _siPass.KeyUp += (s, e) => _siCaps.Visible = Control.IsKeyLocked(Keys.CapsLock);
            y += 20;

            _siRemember = new CheckBox
            {
                Text = "Remember me",
                ForeColor = TEXT_SUB,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9f),
                Location = new Point(50, y),
                AutoSize = true,
                Checked = true,
                Cursor = Cursors.Hand
            };
            _signInPanel.Controls.Add(_siRemember);

            _siForgotLbl = new Label
            {
                Text = "Forgot password?",
                ForeColor = GOLD,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9f, FontStyle.Underline),
                AutoSize = true,
                Location = new Point(504, y),
                Cursor = Cursors.Hand
            };
            _siForgotLbl.Click += (s, e) => ShowScreen(Screen.Forgot);
            _signInPanel.Controls.Add(_siForgotLbl);
            y += 44;

            _siBtnSignIn = MakePrimaryBtn("Sign In", new Size(600, 52), new Point(50, y));
            _siBtnSignIn.Click += BtnSignIn_Click;
            _signInPanel.Controls.Add(_siBtnSignIn); y += 64;

            var lnk = MakeLinkLabel("No account?  Create one");
            lnk.Location = new Point(50, y); lnk.Size = new Size(600, 18);
            lnk.TextAlign = ContentAlignment.MiddleCenter;
            lnk.LinkClicked += (s, e) => ShowScreen(Screen.SignUp);
            _signInPanel.Controls.Add(lnk); y += 28;

            AddCentredLabel(_signInPanel, "Powered by SoSoValue  ·  OnyxCapital",
                new Font("Segoe UI", 8.5f),
                Color.FromArgb(80, GOLD.R, GOLD.G, GOLD.B), W, y);
        }

        // =========================================================================
        //  SIGN-UP SCREEN
        // =========================================================================
        private void BuildSignUpScreen()
        {
            _signUpPanel = MakeScreenPanel();

            int W = _rightPanel.Width;
            int y = 36;

            AddCentredLabel(_signUpPanel, "⬡  OnyxLock",
                new Font("Segoe UI", 13f, FontStyle.Bold), GOLD, W, y); y += 48;

            AddCentredLabel(_signUpPanel, "Create account",
                new Font("Segoe UI", 24f, FontStyle.Bold), TEXT_MAIN, W, y); y += 38;

            AddCentredLabel(_signUpPanel, "Secure your files with OnyxLock",
                new Font("Segoe UI", 10f), TEXT_SUB, W, y); y += 32;

            _suBtnGoogle = MakeSocialBtn("G  ·  Google", y, 50);
            _suBtnGitHub = MakeSocialBtn("⬡  ·  GitHub", y, 365);
            _suBtnGoogle.Size = new Size(280, 40);
            _suBtnGitHub.Size = new Size(280, 40);
            _suBtnGoogle.Click += async (s, e) => await HandleGoogleLogin();
            _suBtnGitHub.Click += async (s, e) => await HandleGitHubLogin();
            _signUpPanel.Controls.Add(_suBtnGoogle);
            _signUpPanel.Controls.Add(_suBtnGitHub); y += 52;

            AddOrDivider(_signUpPanel, y, 600); y += 32;

            _suErr = MakeErrLabel(600);
            _suErr.Location = new Point(50, y);
            _signUpPanel.Controls.Add(_suErr); y += 18;

            AddFieldLabel(_signUpPanel, "USERNAME", new Point(50, y)); y += 20;
            _suName = MakeInputBox(_signUpPanel, y, "Choose a username", 600); y += 48;

            AddFieldLabel(_signUpPanel, "EMAIL  (optional)", new Point(50, y)); y += 20;
            _suEmail = MakeInputBox(_signUpPanel, y, "your@email.com  —  optional", 600); y += 50;

            AddFieldLabel(_signUpPanel, "PASSWORD", new Point(50, y)); y += 20;
            MakePasswordContainer(_signUpPanel, y, 600, out _suPass, out _suPassToggle);
            _suPassToggle.Click += (s, e) => TogglePass(_suPass, _suPassToggle);
            _suPass.TextChanged += (s, e) => UpdateStrength(_suPass.Text); y += 46;

            var strengthBg = new Panel
            {
                Location = new Point(50, y),
                Size = new Size(600, 4),
                BackColor = Color.FromArgb(30, 255, 255, 255)
            };
            _signUpPanel.Controls.Add(strengthBg);
            _strengthFill = new Panel { Location = new Point(0, 0), Size = new Size(0, 4), BackColor = GOLD };
            strengthBg.Controls.Add(_strengthFill);

            _strengthTxt = new Label
            {
                Location = new Point(50, y + 6),
                Size = new Size(600, 14),
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = TEXT_SUB,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };
            _signUpPanel.Controls.Add(_strengthTxt);

            _suCaps = MakeCapsLabel(600);
            _suCaps.Location = new Point(50, y + 6);
            _signUpPanel.Controls.Add(_suCaps);
            _suPass.KeyDown += (s, e) => _suCaps.Visible = Control.IsKeyLocked(Keys.CapsLock);
            _suPass.KeyUp += (s, e) => _suCaps.Visible = Control.IsKeyLocked(Keys.CapsLock);
            y += 24;

            AddFieldLabel(_signUpPanel, "CONFIRM PASSWORD", new Point(50, y)); y += 20;
            MakePasswordContainer(_signUpPanel, y, 600, out _suConf, out _suConfToggle);
            _suConfToggle.Click += (s, e) => TogglePass(_suConf, _suConfToggle); y += 50;


            _suBtnCreate = MakePrimaryBtn("Create Account", new Size(600, 50), new Point(50, y));
            _suBtnCreate.Click += async (s, e) => await BtnSignUp_ClickAsync();
            _signUpPanel.Controls.Add(_suBtnCreate); y += 62;

            var lnk = MakeLinkLabel("Already have an account?  Sign in");
            lnk.Location = new Point(50, y); lnk.Size = new Size(600, 18);
            lnk.TextAlign = ContentAlignment.MiddleCenter;
            lnk.LinkClicked += (s, e) => ShowScreen(Screen.SignIn);
            _signUpPanel.Controls.Add(lnk);
        }

        // =========================================================================
        //  FORGOT SCREEN
        // =========================================================================
        private void BuildForgotScreen()
        {
            _forgotPanel = MakeScreenPanel();

            int W = _rightPanel.Width;
            int y = 90;

            AddCentredLabel(_forgotPanel, "⬡  OnyxLock",
                new Font("Segoe UI", 13f, FontStyle.Bold), GOLD, W, y); y += 62;

            AddCentredLabel(_forgotPanel, "Reset password",
                new Font("Segoe UI", 28f, FontStyle.Bold), TEXT_MAIN, W, y); y += 46;

            AddCentredLabel(_forgotPanel, "Enter your email and security answer",
                new Font("Segoe UI", 11f), TEXT_SUB, W, y); y += 44;

            _fpErr = MakeErrLabel(600);
            _fpErr.Location = new Point(50, y);
            _forgotPanel.Controls.Add(_fpErr); y += 22;

            AddFieldLabel(_forgotPanel, "EMAIL", new Point(50, y)); y += 22;
            _fpEmail = MakeInputBox(_forgotPanel, y, "your@email.com", 600); y += 54;

            AddFieldLabel(_forgotPanel, "SECURITY ANSWER", new Point(50, y)); y += 22;
            _fpSec = MakeInputBox(_forgotPanel, y, "Your security answer", 600); y += 54;

            AddFieldLabel(_forgotPanel, "NEW PASSWORD", new Point(50, y)); y += 22;
            MakePasswordContainer(_forgotPanel, y, 600, out _fpPass, out _fpPassToggle);
            _fpPassToggle.Click += (s, e) => TogglePass(_fpPass, _fpPassToggle); y += 58;

            _fpBtnReset = MakePrimaryBtn("Reset Password", new Size(600, 52), new Point(50, y));
            _fpBtnReset.Click += BtnReset_Click;
            _forgotPanel.Controls.Add(_fpBtnReset); y += 64;

            var lnk = MakeLinkLabel("← Back to sign in");
            lnk.Location = new Point(50, y); lnk.Size = new Size(600, 18);
            lnk.TextAlign = ContentAlignment.MiddleCenter;
            lnk.LinkClicked += (s, e) => ShowScreen(Screen.SignIn);
            _forgotPanel.Controls.Add(lnk);
        }

        // =========================================================================
        //  BUTTON HANDLERS
        // =========================================================================
        private void BtnSignIn_Click(object sender, EventArgs e)
        {
            _siErr.Text = "";
            string email = _siEmail.Text.Trim().ToLowerInvariant();
            string pass = _siPass.Text;
            if (string.IsNullOrEmpty(email) || email == "your@email.com")
            { _siErr.Text = "Email or username required."; return; }
            if (string.IsNullOrEmpty(pass))
            { _siErr.Text = "Password required."; return; }
            // Accept email or username as login key
            if (!_users.TryGetValue(email, out var user))
            { _siErr.Text = "Account not found. Check your email or username."; return; }
            if (user.LockoutUntil.HasValue && user.LockoutUntil.Value > DateTime.Now)
            { _siErr.Text = $"Account locked until {user.LockoutUntil.Value:HH:mm}."; return; }
            if (!VerifyPassword(pass, user.PasswordHash, user.Salt))
            {
                user.FailedAttempts++;
                if (user.FailedAttempts >= 5)
                { user.LockoutUntil = DateTime.Now.AddMinutes(15); _siErr.Text = "Too many attempts — locked 15 min."; }
                else
                { _siErr.Text = $"Wrong password. {5 - user.FailedAttempts} attempts left."; }
                _users[email] = user; SaveUsers(); return;
            }
            user.FailedAttempts = 0; user.LockoutUntil = null; user.LastLoginAt = DateTime.Now;
            user.LoginHistory.Insert(0, DateTime.Now.ToString("g") + " — " + Environment.MachineName);
            if (user.LoginHistory.Count > 10) user.LoginHistory.RemoveAt(10);
            _users[email] = user; SaveUsers();
            SyncUserToApi(email, user.Name);
            if (_siRemember.Checked) SaveSession(email); else ClearSession();
            _siPass.Text = "";
            ShowToast("Welcome back, " + user.Name.Split(' ')[0] + "!");
            try { File.WriteAllText(@"C:\ProgramData\OnyxLock\email.txt", email + "\n" + user.Name); } catch { }
            Task.Run(() => EmailService.SendLoginAlert(email, user.Name,
                System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName())
                    .AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                    ?.ToString() ?? "Unknown", DateTime.UtcNow));
            LaunchMainApp();
        }

        private async Task BtnSignUp_ClickAsync()
        {
            _suErr.Text = "";
            string nameVal = _suName.Text.Trim();
            string emailVal = _suEmail.Text.Trim();
            string passVal = _suPass.Text;
            string confVal = _suConf.Text;
            if (string.IsNullOrEmpty(nameVal))
            { _suErr.Text = "Username is required."; return; }
            if (nameVal.Length < 3)
            { _suErr.Text = "Username must be at least 3 characters."; return; }
            if (!string.IsNullOrWhiteSpace(emailVal) && !IsValidEmail(emailVal))
            { _suErr.Text = "That doesn't look like a valid email."; return; }
            if (passVal.Length < 6)
            { _suErr.Text = "Password must be at least 6 characters."; return; }
            if (passVal != confVal)
            { _suErr.Text = "Passwords do not match."; return; }
            // Use email as key if provided, else username
            string lookupKey = string.IsNullOrWhiteSpace(emailVal) ? nameVal.ToLowerInvariant() : emailVal.ToLowerInvariant();
            if (_users.ContainsKey(lookupKey))
            { _suErr.Text = string.IsNullOrWhiteSpace(emailVal) ? "Username already taken." : "Email already registered."; return; }
            HashPassword(passVal, out string salt, out string hash);
            HashPassword("verified", out string secSalt, out string secHash);
            var user = new UserRecord
            {
                Name = nameVal,
                Email = string.IsNullOrWhiteSpace(emailVal) ? lookupKey : emailVal,
                PasswordHash = hash,
                Salt = salt,
                SecurityAnswer = secHash,
                SecuritySalt = secSalt,
                CreatedAt = DateTime.Now,
                AuthMethod = "Email/Password",
                LastLoginAt = DateTime.Now
            };
            _users[lookupKey] = user; SaveUsers(); SaveSession(lookupKey);
            SyncUserToApi(lookupKey, nameVal);
            _suName.Text = _suEmail.Text = _suPass.Text = _suConf.Text = "";
            ShowToast("Account created — welcome, " + nameVal + "!");
            try { File.WriteAllText(@"C:\ProgramData\OnyxLock\email.txt", emailVal + "\n" + nameVal); } catch { }
            LaunchMainApp();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            _fpErr.Text = "";
            string email = _fpEmail.Text.Trim();
            string sec = _fpSec.Text.Trim().ToLower();
            string np = _fpPass.Text;
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sec) || string.IsNullOrEmpty(np))
            { _fpErr.Text = "All fields required."; return; }
            bool valid = _users.TryGetValue(email, out var user) &&
                         VerifyPassword(sec, user.SecurityAnswer, user.SecuritySalt);
            if (!valid)
            { ShowToast("If the details match, password has been reset."); ShowScreen(Screen.SignIn); return; }
            if (np.Length < 6) { _fpErr.Text = "Password must be 6+ characters."; return; }
            HashPassword(np, out string s, out string h);
            user.PasswordHash = h; user.Salt = s;
            user.FailedAttempts = 0; user.LockoutUntil = null;
            _users[email] = user; SaveUsers();
            ShowToast("Password reset — please sign in.");
            _fpEmail.Text = _fpSec.Text = _fpPass.Text = "";
            ShowScreen(Screen.SignIn);
        }

        // =========================================================================
        //  OAUTH
        // =========================================================================
        private async Task HandleGoogleLogin()
        {
            try
            {
                ShowToast("Opening Google sign-in…");
                var r = await GoogleAuthService.SignInAsync();
                OAuthLoginSuccess(r.Name, r.Email, "Google");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Google sign-in error:\n\n" + ex.GetType().Name + "\n" + ex.Message,
                    "Google Auth Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task HandleGitHubLogin()
        {
            try
            {
                ShowToast("Opening GitHub sign-in…");
                var r = await GitHubAuthService.SignInAsync();
                OAuthLoginSuccess(r.Name, r.Email, "GitHub");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "GitHub sign-in error:\n\n" + ex.GetType().Name + "\n" + ex.Message,
                    "GitHub Auth Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OAuthLoginSuccess(string name, string email, string provider)
        {
            if (!_users.TryGetValue(email, out var user))
                user = new UserRecord
                { Name = name, Email = email, AuthMethod = provider, CreatedAt = DateTime.Now };
            user.LastLoginAt = DateTime.Now; user.AuthMethod = provider;
            user.LoginHistory.Insert(0, DateTime.Now.ToString("g") + " — " + Environment.MachineName);
            if (user.LoginHistory.Count > 10) user.LoginHistory.RemoveAt(10);
            _users[email] = user; SaveUsers(); SaveSession(email);
            try { File.WriteAllText(@"C:\ProgramData\OnyxLock\email.txt", email + "\n" + name); } catch { }
            // OAuth callbacks can arrive on a background thread — marshal to UI thread
            if (this.InvokeRequired)
                this.Invoke(new Action(() => { ShowToast("Welcome, " + name.Split(' ')[0] + "!"); LaunchMainApp(); }));
            else
            { ShowToast("Welcome, " + name.Split(' ')[0] + "!"); LaunchMainApp(); }
        }

        private void LaunchMainApp()
        {
            Hide();

            // Pricing form visible but disabled (backdrop only — not clickable)
            var pricingForm = new OnyxPricingForm();
            pricingForm.Show();
            pricingForm.Enabled = false;

            // Reviewer gate pops on top immediately
            bool gateAccepted = false;
            using (var gate = new ReviewerGateForm())
            {
                gate.StartPosition = FormStartPosition.CenterScreen;
                gate.TopMost = true;
                gate.ShowDialog(pricingForm);
                gateAccepted = gate.Accepted;
            }

            pricingForm.Close();

            if (!gateAccepted)
            {
                // Return to login instead of killing the app
                this.Show();
                ShowScreen(Screen.SignIn);
                return;
            }

            // Gate accepted — open main app (Form1 shows safety notice then Dashboard)
            var main = new Form1();
            main.FormClosed += (s2, e2) => Close();
            main.Show();
        }

        // =========================================================================
        //  PASSWORD STRENGTH
        // =========================================================================
        private void UpdateStrength(string p)
        {
            int score = 0;
            if (p.Length >= 8) score++;
            if (p.Length >= 12) score++;
            if (Regex.IsMatch(p, @"[A-Z]") && Regex.IsMatch(p, @"[a-z]")) score++;
            if (Regex.IsMatch(p, @"[0-9]")) score++;
            if (Regex.IsMatch(p, @"[^a-zA-Z0-9]")) score++;
            Color[] colors = { Color.FromArgb(210, 70, 70), Color.FromArgb(220, 130, 40), Color.FromArgb(200, 170, 30), Color.FromArgb(60, 170, 100) };
            string[] labels = { "Weak", "Fair", "Good", "Strong" };
            if (p.Length == 0) { _strengthFill.Width = 0; _strengthTxt.Text = ""; return; }
            int idx = Math.Min(score > 0 ? score - 1 : 0, 3);
            _strengthFill.Width = (int)((_strengthFill.Parent?.Width ?? 600) * score / 5.0);
            _strengthFill.BackColor = colors[idx];
            _strengthTxt.Text = labels[idx];
            _strengthTxt.ForeColor = colors[idx];
        }

        // =========================================================================
        //  CAROUSEL
        // =========================================================================
        private void StartCarousel()
        {
            _slideTimer = new Timer { Interval = 5000 };
            _slideTimer.Tick += (s, e) => { _fadingOut = true; _fadeTimer.Start(); };
            _slideTimer.Start();
            _fadeTimer = new Timer { Interval = 16 };
            _fadeTimer.Tick += FadeTimer_Tick;
        }

        private void FadeTimer_Tick(object sender, EventArgs e)
        {
            if (_fadingOut)
            {
                _slideAlpha -= 0.07f;
                if (_slideAlpha <= 0f)
                {
                    _slideAlpha = 0f; _fadingOut = false;
                    _slideIndex = (_slideIndex + 1) % _slides.Length;
                    _captionLbl.Text = _slideCaptions[_slideIndex];
                    _dotsPanel.Invalidate();
                }
            }
            else
            {
                _slideAlpha += 0.07f;
                if (_slideAlpha >= 1f) { _slideAlpha = 1f; _fadeTimer.Stop(); }
            }
            _leftPanel.Invalidate();
        }

        // =========================================================================
        //  FORM PAINT
        // =========================================================================
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(Width / 2 - 400, Height / 2 - 300, 800, 600);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb(18, GOLD);
                    pgb.SurroundColors = new[] { Color.Transparent };
                    e.Graphics.FillEllipse(pgb, Width / 2 - 400, Height / 2 - 300, 800, 600);
                }
            }
        }

        // =========================================================================
        //  UI HELPERS
        // =========================================================================
        private Panel MakeScreenPanel()
        {
            var p = new Panel
            {
                Size = _rightPanel.Size,
                Location = new Point(0, 0),
                BackColor = Color.Transparent,
                Visible = false
            };
            _rightPanel.Controls.Add(p);
            return p;
        }

        private void AddCentredLabel(Panel panel, string text, Font font, Color color, int panelWidth, int y)
        {
            panel.Controls.Add(new Label
            {
                Text = text,
                Font = font,
                ForeColor = color,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(panelWidth - 40, font.Height + 12),
                Location = new Point(20, y)
            });
        }

        private void AddFieldLabel(Panel panel, string text, Point loc)
        {
            panel.Controls.Add(new Label
            {
                Text = text,
                ForeColor = TEXT_SUB,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                AutoSize = true,
                Location = loc
            });
        }

        private TextBox MakeInputBox(Panel panel, int y, string placeholder, int width)
        {
            var tb = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = INPUT_BG,
                ForeColor = TEXT_SUB,
                Font = new Font("Segoe UI", 11f),
                Size = new Size(width, 44),
                Location = new Point(50, y),
                Text = placeholder
            };
            tb.Enter += (s, e) => { if (tb.Text == placeholder) { tb.Text = ""; tb.ForeColor = TEXT_MAIN; } };
            tb.Leave += (s, e) => { if (tb.Text == "") { tb.Text = placeholder; tb.ForeColor = TEXT_SUB; } };
            panel.Controls.Add(tb);
            return tb;
        }

        private Panel MakePasswordContainer(Panel parent, int y, int width,
            out TextBox passBox, out Button toggleBtn)
        {
            var container = new Panel
            {
                Size = new Size(width, 44),
                Location = new Point(50, y),
                BackColor = INPUT_BG
            };
            container.Paint += (s, e) =>
            {
                using (var pen = new Pen(INPUT_BORDER))
                    e.Graphics.DrawRectangle(pen, 0, 0, container.Width - 1, container.Height - 1);
            };
            passBox = new TextBox
            {
                PasswordChar = '●',
                BorderStyle = BorderStyle.None,
                BackColor = INPUT_BG,
                ForeColor = TEXT_MAIN,
                Font = new Font("Segoe UI", 11f),
                Size = new Size(width - 70, 30),
                Location = new Point(12, 8)
            };
            toggleBtn = new Button
            {
                Text = "Show",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = TEXT_SUB,
                Font = new Font("Segoe UI", 8f),
                Size = new Size(50, 28),
                Location = new Point(width - 62, 8),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            toggleBtn.FlatAppearance.BorderSize = 0;
            container.Controls.Add(passBox);
            container.Controls.Add(toggleBtn);
            parent.Controls.Add(container);
            return container;
        }

        private Button MakeSocialBtn(string text, int y, int x)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(280, 42),
                Location = new Point(x, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = INPUT_BG,
                ForeColor = TEXT_MAIN,
                Font = new Font("Segoe UI", 10f),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = INPUT_BORDER;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 40, 15);
            return btn;
        }

        private Button MakePrimaryBtn(string text, Size size, Point loc)
        {
            var btn = new Button
            {
                Text = text,
                Size = size,
                Location = loc,
                FlatStyle = FlatStyle.Flat,
                BackColor = PURPLE,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(190, 155, 40);
            return btn;
        }

        private LinkLabel MakeLinkLabel(string text)
        {
            var lnk = new LinkLabel
            {
                Text = text,
                Font = new Font("Segoe UI", 9f, FontStyle.Underline),
                LinkColor = GOLD_LIGHT,
                ActiveLinkColor = Color.White,
                BackColor = Color.Transparent
            };
            lnk.LinkArea = new LinkArea(0, text.Length);
            return lnk;
        }

        private Label MakeErrLabel(int width) => new Label
        {
            Font = new Font("Segoe UI", 9f),
            ForeColor = Color.FromArgb(220, 80, 80),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = false,
            Size = new Size(width, 18)
        };

        private Label MakeCapsLabel(int width) => new Label
        {
            Text = "⚠ Caps Lock is on",
            Font = new Font("Segoe UI", 8f),
            ForeColor = Color.FromArgb(230, 180, 30),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            Size = new Size(width, 14),
            Visible = false
        };

        private void AddOrDivider(Panel panel, int y, int totalWidth)
        {
            var op = new Panel
            {
                Size = new Size(totalWidth, 20),
                Location = new Point(50, y),
                BackColor = Color.Transparent
            };
            op.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(DIVIDER), 0, 10, totalWidth / 2 - 20, 10);
                e.Graphics.DrawLine(new Pen(DIVIDER), totalWidth / 2 + 20, 10, totalWidth, 10);
                using (var f = new Font("Segoe UI", 9f))
                using (var b = new SolidBrush(TEXT_SUB))
                    e.Graphics.DrawString("or", f, b, totalWidth / 2 - 7, 0);
            };
            panel.Controls.Add(op);
        }

        private static void TogglePass(TextBox txt, Button btn)
        {
            txt.UseSystemPasswordChar = !txt.UseSystemPasswordChar;
            txt.PasswordChar = txt.UseSystemPasswordChar ? '●' : '\0';
            btn.Text = txt.UseSystemPasswordChar ? "Show" : "Hide";
        }

        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(r.Right - radius * 2, r.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(r.Right - radius * 2, r.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(r.X, r.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static StringFormat Centered() => new StringFormat
        { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        // =========================================================================
        //  CRYPTO
        // =========================================================================
        private static void HashPassword(string password, out string saltB64, out string hashB64)
        {
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            saltB64 = Convert.ToBase64String(salt);
            hashB64 = Convert.ToBase64String(
                Rfc2898DeriveBytes.Pbkdf2(password, salt, 310_000, HashAlgorithmName.SHA256, 32));
        }

        private static bool VerifyPassword(string password, string hashB64, string saltB64)
        {
            if (string.IsNullOrEmpty(saltB64) || string.IsNullOrEmpty(hashB64)) return false;
            try
            {
                var salt = Convert.FromBase64String(saltB64);
                byte[] a = Rfc2898DeriveBytes.Pbkdf2(password, salt, 310_000, HashAlgorithmName.SHA256, 32);
                byte[] b = Convert.FromBase64String(hashB64);
                if (a.Length != b.Length) return false;
                int diff = 0;
                for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
                return diff == 0;
            }
            catch { return false; }
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try { var a = new System.Net.Mail.MailAddress(email); return a.Address == email.Trim(); }
            catch { return false; }
        }

        // =========================================================================
        //  PERSISTENCE
        // =========================================================================
        private void EnsureDataDir()
        { if (!Directory.Exists(DataDir)) Directory.CreateDirectory(DataDir); }

        private void LoadUsers()
        {
            try
            {
                if (!File.Exists(UsersFile)) return;
                _users = JsonConvert.DeserializeObject<Dictionary<string, UserRecord>>(
                    File.ReadAllText(UsersFile))
                    ?? new Dictionary<string, UserRecord>(StringComparer.OrdinalIgnoreCase);
            }
            catch { _users = new Dictionary<string, UserRecord>(StringComparer.OrdinalIgnoreCase); }
        }

        private void SaveUsers()
        { try { File.WriteAllText(UsersFile, JsonConvert.SerializeObject(_users, Formatting.Indented)); } catch { } }

        private void SaveSession(string email)
        { try { File.WriteAllText(SessionFile, email); } catch { } }

        private void ClearSession()
        { try { if (File.Exists(SessionFile)) File.Delete(SessionFile); } catch { } }

        private void LoadAccent()
        {
            try
            {
                if (!File.Exists(AccentFile)) return;
                int argb = int.Parse(File.ReadAllText(AccentFile).Trim());
                GOLD = Color.FromArgb(argb);
                GOLD_LIGHT = Color.FromArgb(
                    Math.Min(255, GOLD.R + 26),
                    Math.Min(255, GOLD.G + 32),
                    Math.Min(255, GOLD.B + 32));
            }
            catch { }
        }

        // =========================================================================
        //  DISPOSE
        // =========================================================================
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _slideTimer?.Stop(); _fadeTimer?.Stop(); _toastTimer?.Stop();
            _animTimer?.Stop(); _particleSpawnTimer?.Stop();
            if (_slides != null) foreach (var img in _slides) img?.Dispose();
            base.OnFormClosed(e);
        }
    }

    // =========================================================================
    //  NATIVE HELPERS
    // =========================================================================
    internal static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll",
            CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
    }
}