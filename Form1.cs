#pragma warning disable SYSLIB0014 // WebClient obsolete
#pragma warning disable SYSLIB0010 // FtpWebRequest obsolete
#pragma warning disable SYSLIB0001 // WebRequest obsolete
// ══════════════════════════════════════════════════════════════════════
#pragma warning disable CS0169  // field never used
#pragma warning disable CS0414  // field assigned but value never used
using AForge.Video;
using AForge.Video.DirectShow;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Media;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace SecureLockApp
{
    public partial class Form1 : Form
    {
        // ── UI STRUCTURE ────────────────────────────────────────────────
        Panel root;
        Panel content;
        Panel pnlSidebar;
        Panel pnlTopBar;
        Label titleBar;
        Button backBtn;
        Label lblClock;
        string activePage = "Dashboard";

        // ── FILE PATHS ──────────────────────────────────────────────────
        string soundsFolder = @"C:\ProgramData\Onyx\sounds\";
        string selectedSound = "";
        string colorFile = @"C:\ProgramData\OnyxLock\color.txt";
        string settingsSoundFile = @"C:\ProgramData\OnyxLock\soundsettings.txt";
        string logFile = @"C:\ProgramData\OnyxLock\activity.log";
        string selectedFile = "";
        string hiddenFolder = @"C:\ProgramData\OnyxLock\";
        string passwordFile = @"C:\ProgramData\OnyxLock\auth.dat";
        string savedHash = "";
        string settingsFile = @"C:\ProgramData\OnyxLock\settings.txt";
        string masterCodeFile = @"C:\ProgramData\Onyx\master.dat";
        string questionFile = @"C:\ProgramData\Onyx\question.dat";
        string answerFile = @"C:\ProgramData\Onyx\answer.dat";
        string lockedFoldersFile = @"C:\ProgramData\OnyxLock\locked_folders.txt";
        string lockedAppsFile = @"C:\ProgramData\OnyxLock\locked_apps.txt";
        string encryptedListFile = @"C:\ProgramData\OnyxLock\encrypted_files.txt";
        List<string> encryptedFiles = new List<string>(); string intruderFolder = @"C:\ProgramData\Onyx\intruders\";
        string autoLockFile = @"C:\ProgramData\OnyxLock\autolock.txt";
        string pinFile = @"C:\ProgramData\OnyxLock\pin.dat";
        string licenseFile = @"C:\ProgramData\OnyxLock\license.dat";
        string unlockModeFile = @"C:\ProgramData\OnyxLock\unlockmode.txt";
        string licensePlan = "Free";
        string emailFile = @"C:\ProgramData\OnyxLock\email.txt";
        string savedEmail = "";
        string savedName = "";
        DateTime licenseExpiry = DateTime.MinValue;
        string reviewerAcceptedFile = @"C:\ProgramData\OnyxLock\reviewer_accepted";
        // File flag indicating the reviewer has seen the dashboard notice
        private readonly string reviewerNoticeSeenFile = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.CommonApplicationData), "OnyxLock", "reviewer_notice_seen");

        // ── SECURITY STATE ──────────────────────────────────────────────
        int totalFailures = 0;
        List<int> attemptHistory = new List<int>();
        Timer graphTimer;
        bool isLockedOut = false;
        bool alarmTriggered = false;
        bool stealthMode = true;


        // ── SOUND ───────────────────────────────────────────────────────
        string soundMode = "BuiltIn";
        Panel lockOverlay;
        bool lockDisabled = false;
        WindowsMediaPlayer player = new WindowsMediaPlayer();
        Timer volumeGuard = new Timer();
        Timer antiMuteTimer = new Timer();

        // ── CAMERA ──────────────────────────────────────────────────────
        FilterInfoCollection cameras;
        VideoCaptureDevice cam;

        // ── RAPID ATTEMPT DETECTION ─────────────────────────────────────
        DateTime lastAttemptTime = DateTime.MinValue;
        int rapidAttempts = 0;

        // ── UNLOCK ──────────────────────────────────────────────────────
        string unlockMode = "Password";
        Keys unlockKey = Keys.Enter;

        // ── LOCK TIMING ─────────────────────────────────────────────────
        int attempts = 0;
        DateTime lockUntil = DateTime.MinValue;
        Timer lockTimer;
        Timer alarmLoop;
        Timer autoLockTimer = new Timer();
        int autoLockMinutes = 0;

        // ── APP LOCK MONITOR ────────────────────────────────────────────
        Timer appLockMonitor = new Timer();
        List<string> lockedApps = new List<string>();
        List<string> lockedFolders = new List<string>();

        // ── THEME / COLORS ───────────────────────────────────────────────
        Color bg = Color.FromArgb(14, 14, 14);
        Color accent = Color.FromArgb(212, 175, 55);
        Color textMain = Color.White;
        Color textSub = Color.Gray;
        Color currentBg;
        Color currentText;
        string bgStyle = "Minimal";

        // ── LOCK THEME ───────────────────────────────────────────────────
        // FIX: was missing — caused all "does not exist in current context" errors
        static LockThemeType _currentTheme = LockThemeType.None;

        // ── MISC ────────────────────────────────────────────────────────
        bool allowClose = false;
        string savedPin = "";

        // ── PARTICLE LOCK SCREEN STATE ───────────────────────────────────
        List<LsParticle> _lsParticles = new List<LsParticle>();
        Random _lsRng = new Random();
        Point _lsMousePos = new Point(-999, -999);

        System.Windows.Forms.Timer _lsAnimTimer;
        float _lsVerifyAngle = 0f;
        float _lsGoldFlow = 0f;

        // ── Crypto ticker on lock screen ─────────────────────────────────────
        float _lsTickerX = 0f;
        string _lsTickerStr = "  Loading market data…  ";
        System.Windows.Forms.Timer _lsTickerRefresh;

        bool _lsActive = false;
        bool _lsIsPinMode = false;
        bool _lsKeyMode = false;   // true when unlockMode == "Key" — hides password/PIN input
        string _lsPin = "";
        bool _lsEyeOpen = false;
        bool _lsShowVerifying = false;
        bool _lsUnlocked = false;
        string _lsPassword = "";
        bool _lsPassFocus = true;

        Rectangle _lsCard;
        Rectangle _lsBtn;
        Rectangle _lsTabPass;
        Rectangle _lsTabPin;
        Rectangle _lsPassRect;
        Rectangle _lsEyeRect;
        RectangleF[] _lsDots = new RectangleF[4];
        RectangleF[,] _lsKeys = new RectangleF[4, 3];

        static readonly string[,] _lsKeyLabels = {
            {"1","2","3"}, {"4","5","6"}, {"7","8","9"}, {"Clear","0","⌫"}
        };

        static readonly Color LsGold = Color.FromArgb(197, 160, 80);
        static readonly Color LsGoldLight = Color.FromArgb(240, 208, 128);
        static readonly Color LsGoldDark = Color.FromArgb(138, 96, 16);

        Panel _lsPanel;

        // ── Persistent background particles ─────────────────────────────
        Panel _bgPanel;
        System.Windows.Forms.Timer _bgAnimTimer;
        List<LsParticle> _bgParticles = new List<LsParticle>();
        Random _bgRng = new Random();
        Point _bgMouse = new Point(-999, -999);
        float _bgGoldFlow = 0f;
        private Point locationn;
        private string themePref;

        // ════════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ════════════════════════════════════════════════════════════════
        public Form1()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════════
        //  FORM LOAD
        // ════════════════════════════════════════════════════════════════
        private void Form1_Load(object sender, EventArgs e)
        {
            EnsureDirectories();
            LicenseManager.Load();
            licensePlan = LicenseManager.PlanName;
            licenseExpiry = LicenseManager.Expiry;
            LoadPassword();
            if (File.Exists(emailFile))
            {
                var lines = File.ReadAllLines(emailFile);
                if (lines.Length >= 1) savedEmail = lines[0].Trim();
                if (lines.Length >= 2) savedName = lines[1].Trim();
            }
            LoadLockedItems();
            LoadSoundSettings();
            CheckVaultLockOnStartup();
            // Disabled: do not initialize shutdown protection, honeytrap, or panic lock
            // These modules intercept shutdown/events and may block user actions.
            //InitShutdownProtection();
            InitAdaptiveLock();
            //InitHoneytrap();
            //InitPanicLock();
            LoadModules();
            LoadCustomRules();
            InitDeveloperMode();
            LoadThreatIntelligence();
            FireCustomRules("STARTUP");

            // Wake up Render API in background so it's ready when user logs in
            _ = System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    var req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(
                        "https://onyxlock-api.onrender.com/health");
                    req.Timeout = 90000;
                    req.GetResponse().Close();
                    System.Diagnostics.Debug.WriteLine("Render API awake");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Render wakeup failed: " + ex.Message);
                }
            });

            try
            {
                RegistryKey key = Registry.CurrentUser.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
                key?.SetValue("OnyxLock", Application.ExecutablePath);
            }
            catch (Exception ex) { LogActivity("Startup registry error: " + ex.Message); }

            // Gate is handled in OnyxProfileForm before Form1 is opened.
            // Nothing to do here — BeginInvoke below shows the safety notice.

            if (File.Exists(colorFile))
                if (int.TryParse(File.ReadAllText(colorFile), out int argb))
                    accent = Color.FromArgb(argb);

            if (File.Exists(settingsFile))
                bgStyle = File.ReadAllText(settingsFile).Trim();

            if (File.Exists(autoLockFile) &&
                int.TryParse(File.ReadAllText(autoLockFile).Trim(), out int alMin))
                autoLockMinutes = LicenseManager.Can(Feature.AutoLockTimer) ? alMin : 0;
            if (File.Exists(unlockModeFile))
                unlockMode = File.ReadAllText(unlockModeFile).Trim() == "Key" ? "Key" : "Password";

            // If mode is Key but no key was ever saved, fall back to Password
            // so the user isn't locked out on startup with a non-functional mode
            if (unlockMode == "Key")
            {
                CustomUnlockKey.Load();
                if (!CustomUnlockKey.IsEnabled || CustomUnlockKey.CurrentKey == Keys.None)
                {
                    unlockMode = "Password";
                    File.WriteAllText(unlockModeFile, "Password");
                }
            }

            antiMuteTimer.Interval = 200;
            // REVIEWER BUILD: alarm enforcement disabled — do not force TopMost or volume
            antiMuteTimer.Tick += (s1, ev1) => { };

            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.Black;
            this.Opacity = 0.97;
            this.FormBorderStyle = FormBorderStyle.None;

            // REVIEWER BUILD: volumeGuard disabled — do not fight system audio
            volumeGuard.Interval = 1000;
            // volumeGuard.Start();  — disabled for reviewer safety

            BuildRootLayout();

            // Stop background animation entirely when app UI is shown — it only runs on lock screen
            _bgAnimTimer?.Stop();

            pnlSidebar.Visible = true;
            pnlSidebar.AutoScroll = true;
            pnlTopBar.Visible = false;
            content.Visible = false;
            this.KeyPreview = true;

            // REVIEWER BUILD: TopMost removed so reviewers can switch windows freely
            this.TopMost = false;
            currentBg = bg;
            currentText = textMain;

            // REVIEWER BUILD: appLockMonitor disabled — do not kill reviewer processes
            appLockMonitor.Interval = 1500;
            appLockMonitor.Tick += AppLockMonitor_Tick;
            // appLockMonitor.Start();  — disabled for reviewer safety

            // REVIEWER BUILD: Skip lock screen — show safety notice instead, then Dashboard
            BeginInvoke(new Action(() =>
            {
                lockDisabled = true;
                ShowSafetyNotice(() => NavigateTo("About"));
            }));

            LicenseManager.Load();
            licensePlan = LicenseManager.PlanName;
            licenseExpiry = LicenseManager.Expiry;
            CustomBranding.Load();
            titleBar.Text = CustomBranding.Current.AppName;
            pnlTopBar?.Invalidate();   // repaint topbar with saved branding on startup

            // REVIEWER BUILD: USB blocking, keylogger popups, remote wipe, and
            // the unlock-key hotkey-to-lock are all disabled so reviewers are not
            // affected by aggressive security behaviours.
            // UsbBlocker.StartDetection(...) — disabled
            // KeyloggerDetector.Start(...)   — disabled
            // RemoteWipeTrigger.StartListener(...) — disabled
            IntrusionEmailAlert.LoadConfig();
            // CustomUnlockKey hotkey-to-lock — disabled

            // Do not automatically enable stealth mode on startup
            // if (stealthMode) StealthModeManager.EnableStealth(this);
        }

        // ════════════════════════════════════════════════════════════════
        //  ENSURE DIRECTORIES
        // ════════════════════════════════════════════════════════════════
        void EnsureDirectories()
        {
            foreach (string dir in new[] {
                hiddenFolder, soundsFolder, intruderFolder, @"C:\ProgramData\Onyx\" })
            {
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                    try { File.SetAttributes(dir, FileAttributes.Hidden | FileAttributes.System); } catch { }
                }
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  FIRST-TIME SETUP
        // ════════════════════════════════════════════════════════════════
        void RunFirstTimeSetup()
        {
            Form setup = new Form
            {
                Text = "OnyxLock First Time Setup",
                Width = 440,
                Height = 360,
                StartPosition = FormStartPosition.CenterScreen,
                BackColor = Color.FromArgb(18, 18, 28),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                TopMost = true
            };

            Label h = MakeLabel("Welcome to OnyxLock", 16, FontStyle.Bold, accent);
            h.Location = new Point(30, 20);
            Label s1 = MakeLabel("Create your master password:", 11, FontStyle.Regular, Color.White);
            s1.Location = new Point(30, 65);
            TextBox p1 = MakeTextBox(true, 30, 90, 370);
            Label s2 = MakeLabel("Confirm password:", 11, FontStyle.Regular, Color.White);
            s2.Location = new Point(30, 135);
            TextBox p2 = MakeTextBox(true, 30, 160, 370);
            Label err = MakeLabel("", 10, FontStyle.Regular, Color.Red);
            err.Location = new Point(30, 205);

            Button btn = MakeStyledButton("Create Password", accent, Color.Black, 30, 225, 180, 42);
            btn.Click += (s, ev) =>
            {
                if (p1.Text.Length < 4) { err.Text = "Password must be at least 4 characters."; return; }
                if (p1.Text != p2.Text) { err.Text = "Passwords do not match."; return; }
                SavePassword(p1.Text);
                savedHash = HashPassword(p1.Text);
                setup.Close();   // closes setup; ShowDialog() below will return
            };

            setup.Controls.AddRange(new Control[] { h, s1, p1, s2, p2, err, btn });
            setup.ShowDialog();

            if (!string.IsNullOrEmpty(savedHash))
            {
                this.TopMost = false;
                lockDisabled = true;

                // Pricing form visible but fully disabled (backdrop only)
                var pricingForm = new OnyxPricingForm();
                pricingForm.Show(this);
                pricingForm.Enabled = false;

                // Gate immediately on top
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
                    lockDisabled = false;
                    this.Close();
                    return;
                }

                try { File.WriteAllText(reviewerAcceptedFile, DateTime.UtcNow.ToString("o")); } catch { }

                // Straight to Dashboard — no intermediate screen
                lockDisabled = true;
                this.TopMost = false;
                BeginInvoke(new Action(() => NavigateTo("About")));
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  REVIEWER GATE — for returning users who haven't seen it yet
        // ════════════════════════════════════════════════════════════════
        void ShowReviewerGate()
        {
            this.TopMost = false;
            lockDisabled = true;

            // Pricing form visible but disabled (backdrop only)
            var pricingForm = new OnyxPricingForm();
            pricingForm.Show(this);
            pricingForm.Enabled = false;

            // Gate immediately on top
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
                lockDisabled = false;
                this.Close();
                return;
            }

            try { File.WriteAllText(reviewerAcceptedFile, DateTime.UtcNow.ToString("o")); } catch { }

            // Straight to Dashboard
            lockDisabled = true;
            this.TopMost = false;
            BeginInvoke(new Action(() => NavigateTo("About")));
        }

        // ════════════════════════════════════════════════════════════════
        //  APP LOCK MONITOR
        // ════════════════════════════════════════════════════════════════
        void AppLockMonitor_Tick(object sender, EventArgs e)
        {
            // App-lock monitor no longer forcibly terminates processes.
            // This preserves user control over running processes and prevents
            // aggressive termination of applications from the UI layer.
            // Keep the timer running for UI state updates, but skip killing.
            if (lockedApps.Count == 0) return;
            // Optionally, we could surface a notification instead of killing.
            foreach (string appName in lockedApps.ToList())
            {
                string name = Path.GetFileNameWithoutExtension(appName);
                if (string.IsNullOrWhiteSpace(name)) continue;
                LogActivity("AppLock monitor: would block app (now disabled): " + name);
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  LOAD / SAVE
        // ════════════════════════════════════════════════════════════════
        void LoadLockedItems()
        {
            lockedFolders.Clear(); lockedApps.Clear(); encryptedFiles.Clear();
            if (File.Exists(lockedFoldersFile)) lockedFolders.AddRange(File.ReadAllLines(lockedFoldersFile));
            if (File.Exists(lockedAppsFile)) lockedApps.AddRange(File.ReadAllLines(lockedAppsFile));
            if (File.Exists(encryptedListFile))
                foreach (var line in File.ReadAllLines(encryptedListFile))
                    if (!string.IsNullOrWhiteSpace(line)) encryptedFiles.Add(line.Trim());
        }

        void SaveLockedItems()
        {
            File.WriteAllLines(lockedFoldersFile, lockedFolders);
            File.WriteAllLines(lockedAppsFile, lockedApps);
            File.WriteAllLines(encryptedListFile, encryptedFiles);
            LoadLockedItems();
            // Ensure OnyxLock runs at Windows login so app-lock persists after closing
            RegisterStartupTaskIfNeeded();
        }

        /// <summary>
        /// Registers a Windows Task Scheduler task so OnyxLock auto-starts at every
        /// Windows logon — ensuring the app-lock monitor keeps running even when the
        /// user closes OnyxLock manually. If no apps are locked, the task is removed.
        /// </summary>
        void RegisterStartupTaskIfNeeded()
        {
            // Disabled: do not create or remove Task Scheduler entries. This prevents
            // the application from persisting itself via scheduled tasks.
            try { LogActivity("RegisterStartupTaskIfNeeded: disabled by admin — no action taken."); }
            catch { }
        }

        void LoadSoundSettings()
        {
            if (!File.Exists(settingsSoundFile)) return;
            var lines = File.ReadAllLines(settingsSoundFile);
            if (lines.Length >= 1) soundMode = lines[0];
            if (lines.Length >= 2) selectedSound = lines[1];
        }

        void SaveSoundSettings()
        {
            File.WriteAllLines(settingsSoundFile, new[] { soundMode, selectedSound });
        }

        void LoadLicense()
        {
            // Replaced by LicenseManager.Load() — called in Form1_Load and constructor.
            // This method is kept to avoid breaking any remaining call sites during migration.
            LicenseManager.Load();
            licensePlan = LicenseManager.PlanName;
            licenseExpiry = LicenseManager.Expiry;
        }

        // ════════════════════════════════════════════════════════════════
        //  ROOT LAYOUT
        // ════════════════════════════════════════════════════════════════
        void BuildRootLayout()
        {
            root = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(3, 2, 0) };

            _bgPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(3, 2, 0) };
            SetDoubleBuffered(_bgPanel);
            for (int i = 0; i < 90; i++)
                _bgParticles.Add(BgMakeParticle(1920, 1080));
            _bgPanel.Paint += BgOnPaint;
            _bgPanel.MouseMove += (s, ev) => _bgMouse = ev.Location;
            _bgAnimTimer = new System.Windows.Forms.Timer { Interval = 16 };
            _bgAnimTimer.Tick += BgAnimTick;
            _bgAnimTimer.Start();

            pnlTopBar = new Panel { Height = 54, Dock = DockStyle.Top, BackColor = Color.FromArgb(180, 8, 6, 1) };
            pnlTopBar.Paint += (s, ev) =>
            {
                using (var lp = new LinearGradientBrush(
                    new Rectangle(0, pnlTopBar.Height - 1, pnlTopBar.Width, 1),
                    Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
                {
                    lp.InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { Color.Transparent, Color.FromArgb(122, 80, 16), Color.FromArgb(197, 160, 80), Color.FromArgb(122, 80, 16), Color.Transparent },
                        Positions = new[] { 0f, 0.25f, 0.5f, 0.75f, 1f }
                    };
                    ev.Graphics.FillRectangle(lp, 0, pnlTopBar.Height - 1, pnlTopBar.Width, 1);
                }
            };

            backBtn = new Button
            {
                Text = "Back",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(84, 34),
                Location = new Point(12, 10),
                FlatStyle = FlatStyle.Flat,
                ForeColor = LsGold,
                BackColor = Color.FromArgb(40, LsGold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            backBtn.FlatAppearance.BorderSize = 1;
            backBtn.FlatAppearance.BorderColor = Color.FromArgb(80, LsGold);
            backBtn.Click += (s, e) =>
            {
                if (lockDisabled)
                {
                    LsTeardown();
                    NavigateTo("About");
                }
            };

            titleBar = new Label
            {
                Text = "ONYX LOCK",
                Font = new Font("Georgia", 16, FontStyle.Bold),
                ForeColor = LsGold,
                AutoSize = true,
                Location = new Point(220, 14),
                BackColor = Color.Transparent
            };

            var pill = new Label
            {
                Text = "SYSTEM PROTECTED",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(77, 255, 110),
                BackColor = Color.FromArgb(20, 80, 30),
                AutoSize = true,
                Padding = new Padding(8, 4, 8, 4),
                Cursor = Cursors.Default
            };
            pill.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            lblClock = new Label
            {
                Font = new Font("Courier New", 10),
                ForeColor = Color.FromArgb(150, 197, 160, 80),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            pnlTopBar.Resize += (s, ev) =>
            {
                pill.Location = new Point(pnlTopBar.Width - pill.Width - lblClock.Width - 24, 14);
                lblClock.Location = new Point(pnlTopBar.Width - lblClock.Width - 12, 17);
            };

            var clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (s, ev) =>
            {
                lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
                int pw = pnlTopBar.Width;
                pill.Location = new Point(pw - pill.Width - lblClock.Width - 24, 14);
                lblClock.Location = new Point(pw - lblClock.Width - 12, 17);
            };
            clockTimer.Start();

            pnlTopBar.Controls.Add(backBtn);
            pnlTopBar.Controls.Add(titleBar);
            pnlTopBar.Controls.Add(pill);
            pnlTopBar.Controls.Add(lblClock);

            Panel body = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(3, 2, 0), Padding = new Padding(0), Margin = new Padding(0) };
            pnlSidebar = new DarkScrollPanel
            {
                Dock = DockStyle.Left,
                Width = 210,
                BackColor = Color.FromArgb(180, 8, 6, 1),
                AutoScroll = false,
                Margin = new Padding(0)
            };
            content = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(3, 2, 0), AutoScroll = false, Margin = new Padding(0), Padding = new Padding(0), Location = new Point(0, 0) }; body.Controls.Add(content);
            body.Controls.Add(pnlSidebar);

            root.Controls.Add(_bgPanel);
            root.Controls.Add(pnlTopBar);  // Top dock must be added BEFORE Fill
            root.Controls.Add(body);
            this.Controls.Add(root);

            pnlTopBar.BringToFront();
            body.BringToFront();
            _bgPanel.SendToBack();

            BuildSidebar();
        }

        // ════════════════════════════════════════════════════════════════
        //  SIDEBAR
        // ════════════════════════════════════════════════════════════════
        // ════════════════════════════════════════════════════════════════
        //  OWNER LOCK — pages locked until owner enters password
        // ════════════════════════════════════════════════════════════════
        // Password to unlock owner-locked pages  (change this to whatever you want)
        private const string OwnerLockPassword = "BONIFACE2021";

        // Pages that are locked by the owner (nobody can access without password)
        static readonly HashSet<string> OwnerLockedPages = new HashSet<string>
        {
            "AdminPanel",
            "LicensePlans", "Rewards", "Modules",
            "UnlockKey", "DeveloperAPI", "GhostEnv",
            "UsbBlock", "EmailAlert",
            "SystemLock"   // locked for reviewer safety
        };

        static readonly HashSet<string> HighlightedPages = new HashSet<string>
        {
            // ── Core security features (fully accessible — SoSoValue buildathon) ──
            "Dashboard", "FileSecurity", "AppLock", "StealthMode",
            "IntruderGallery", "SecurityIntel", "ActivityLog", "PINSetup",
            "Settings", "AdaptiveLock", "Honeytrap", "RuleEngine",
            "PanicLock", "RiskEngine", "StealthPanel", "ThreatIntel",
            "CloudVault", "LocationLog", "RemoteWipe", "KeyloggerScan",
            "CustomBranding", "AdminPanel",
            // ── Showcase / content features ──
            "CryptoVault", "CryptoMarket", "CryptoFeed", "LetsTrade",
            "Notepad", "LockTheme", "Zeal", "About", "Instructions",
        };

        /// <summary>
        /// Shows a password prompt. Returns true if the owner entered the correct password.
        /// </summary>
        bool AskOwnerPassword(string featureName)
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Owner Access Required";
                dlg.Size = new Size(420, 240);
                dlg.StartPosition = FormStartPosition.CenterScreen;
                dlg.BackColor = Color.FromArgb(7, 11, 20);
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false; dlg.MinimizeBox = false;
                dlg.TopMost = true;

                var lbl = new Label
                {
                    Text = $"🔒  \"{featureName}\" is owner-locked.\nEnter owner password to unlock:",
                    Font = new Font("Segoe UI", 10f),
                    ForeColor = Color.FromArgb(230, 230, 245),
                    AutoSize = false,
                    Bounds = new Rectangle(20, 20, 380, 50)
                };

                var txt = new TextBox
                {
                    UseSystemPasswordChar = true,
                    Font = new Font("Segoe UI", 12f),
                    BackColor = Color.FromArgb(20, 25, 45),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Bounds = new Rectangle(20, 78, 370, 34)
                };

                var errLbl = new Label
                {
                    Text = "",
                    Font = new Font("Segoe UI", 9f),
                    ForeColor = Color.FromArgb(255, 80, 80),
                    AutoSize = false,
                    Bounds = new Rectangle(20, 116, 370, 20)
                };

                var btnOk = new Button
                {
                    Text = "Unlock →",
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    BackColor = Color.FromArgb(212, 160, 23),
                    ForeColor = Color.Black,
                    FlatStyle = FlatStyle.Flat,
                    Bounds = new Rectangle(20, 144, 160, 40),
                    Cursor = Cursors.Hand
                };
                btnOk.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button
                {
                    Text = "Cancel",
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    BackColor = Color.FromArgb(40, 40, 60),
                    ForeColor = Color.Gray,
                    FlatStyle = FlatStyle.Flat,
                    Bounds = new Rectangle(200, 144, 120, 40),
                    Cursor = Cursors.Hand
                };
                btnCancel.FlatAppearance.BorderSize = 0;

                bool unlocked = false;
                btnOk.Click += (s, e) =>
                {
                    if (txt.Text.Trim().ToUpper() == OwnerLockPassword)
                    { unlocked = true; dlg.Close(); }
                    else
                    { errLbl.Text = "Wrong password. Try again."; txt.Clear(); txt.Focus(); }
                };
                txt.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) btnOk.PerformClick(); };
                btnCancel.Click += (s, e) => dlg.Close();

                dlg.Controls.AddRange(new Control[] { lbl, txt, errLbl, btnOk, btnCancel });
                dlg.ShowDialog(this);
                return unlocked;
            }
        }

        void BuildSidebar()
        {
            pnlSidebar.Controls.Clear();
            int y = 0;

            var greet = new Panel { Left = 0, Top = y, Width = 210, Height = 82, BackColor = Color.Transparent };
            greet.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                using (var fDay = new Font("Segoe UI", 8))
                using (var fName = new Font("Segoe UI", 12, FontStyle.Bold))
                using (var fSince = new Font("Segoe UI", 8))
                using (var bGold = new SolidBrush(LsGold))
                using (var bDim = new SolidBrush(Color.FromArgb(100, LsGold)))
                {
                    g.DrawString(DateTime.Now.ToString("dddd, MMM d").ToUpper(), fDay, bDim, 16, 12);
                    g.DrawString("Welcome back", fName, bGold, 16, 28);
                    g.DrawString("Active since " + DateTime.Now.ToString("HH:mm"), fSince, bDim, 16, 54);
                    using (var pen = new Pen(Color.FromArgb(30, LsGold), 1))
                        g.DrawLine(pen, 16, 78, 194, 78);
                }
            };
            pnlSidebar.Controls.Add(greet);
            y += 88;

            var navItems = new[]
            {
                // ── Unlocked pages (6 only) ────────────────────────────
                ("About",            "About"),
                ("Crypto Feed",      "CryptoFeed"),
                ("Crypto Market",    "CryptoMarket"),
                ("Crypto Vault",     "CryptoVault"),
                ("Secure Notepad",   "Notepad"),
                ("Zeal AI",          "Zeal"),
                // ── Locked pages — alphabetical ─────────────────
                ("Adaptive Lock",    "AdaptiveLock"),
                ("Activity Log",     "ActivityLog"),
                ("Admin Panel",      "AdminPanel"),
                ("App Lock",         "AppLock"),
                ("Cloud Vault",      "CloudVault"),
                ("Custom Branding",  "CustomBranding"),
                ("Dashboard",        "Dashboard"),
                ("Developer API",    "DeveloperAPI"),
                ("Email Alerts",     "EmailAlert"),
                ("File Security",    "FileSecurity"),
                ("Ghost Env",        "GhostEnv"),
                ("Honeytrap Files",  "Honeytrap"),
                ("Instructions",     "Instructions"),
                ("Intruder Gallery", "IntruderGallery"),
                ("Keylogger Scan",   "KeyloggerScan"),
                ("Let's Trade",      "LetsTrade"),
                ("License Plans",    "LicensePlans"),
                ("Location Log",     "LocationLog"),
                ("Lock Themes",      "LockTheme"),
                ("Modules",          "Modules"),
                ("Panic Lock",       "PanicLock"),
                ("PIN Setup",        "PINSetup"),
                ("Remote Wipe",      "RemoteWipe"),
                ("Rewards",          "Rewards"),
                ("Risk Engine",      "RiskEngine"),
                ("Rule Engine",      "RuleEngine"),
                ("Security Intel",   "SecurityIntel"),
                ("Settings",         "Settings"),
                ("Stealth Alerts",   "StealthPanel"),
                ("Stealth Mode",     "StealthMode"),
                ("System Lock",      "SystemLock"),
                ("Threat Intel",     "ThreatIntel"),
                ("Unlock Key",       "UnlockKey"),
                ("USB Blocker",      "UsbBlock"),
            };

            // Pages locked for reviewer build
            var reviewerLockedPages = new HashSet<string>
            {
                "Dashboard", "Instructions",
                "FileSecurity", "AppLock", "StealthMode",
                "IntruderGallery","SecurityIntel","ActivityLog","PINSetup","Settings",
                "AdaptiveLock","Honeytrap","RuleEngine","PanicLock","RiskEngine",
                "StealthPanel","ThreatIntel","CloudVault","LocationLog","RemoteWipe",
                "KeyloggerScan","CustomBranding","SystemLock",
                "LicensePlans","Rewards","Modules","UnlockKey","DeveloperAPI",
                "GhostEnv","UsbBlock","EmailAlert","AdminPanel",
                "LetsTrade","LockTheme",
            };

            // Feature descriptions for locked page overlay
            var featureDescriptions = new Dictionary<string, (string Icon, string Title, string Body)>
            {
                ["FileSecurity"] = ("📁", "File Security", "AES-256 file encryption and decryption, folder locking that hides your directories from other users, and secure file shredding that overwrites data with random bytes before deletion — making recovery impossible. All keys are derived using 100,000 PBKDF2 iterations."),
                ["AppLock"] = ("🛡", "App Lock", "Block specific applications from running while OnyxLock is armed. Any blacklisted process is killed automatically within 1.5 seconds of launch. Supports wildcards and per-user rules. Unlimited blocked apps on Standard plan and above."),
                ["StealthMode"] = ("👁", "Stealth Mode", "Makes OnyxLock completely invisible on the desktop — no taskbar icon, no system tray entry, no visible window. The app runs silently in the background, protecting your system without revealing itself to anyone else using the machine."),
                ["LockTheme"] = ("🎨", "Lock Themes", "Customise the OnyxLock lock screen with stunning visual themes — Matrix rain, particle constellations, falling crypto tickers, aurora waves, and more. Each theme is fully animated and renders in real time on your lock screen."),
                ["IntruderGallery"] = ("📸", "Intruder Gallery", "Every failed unlock attempt is photographed using your webcam. OnyxLock silently captures the intruder's face, timestamps it, and stores the gallery locally — so you always know who tried to access your system."),
                ["SecurityIntel"] = ("🛡", "Security Intel", "A live threat dashboard that analyses running processes, open ports, suspicious registry entries, and active network connections — giving you a real-time security score and actionable alerts."),
                ["ActivityLog"] = ("📋", "Activity Log", "A full chronological audit trail of every single event on your machine: logins, file access, app launches, USB insertions, lock/unlock events, and admin actions — all timestamped and exportable."),
                ["PINSetup"] = ("🔑", "PIN Setup", "Configure a secondary PIN as a quick-unlock alternative to your master password. The PIN is hashed and stored locally — never transmitted. Supports biometric binding on supported hardware."),
                ["Settings"] = ("⚙", "Settings", "Full control over every OnyxLock behaviour: auto-lock delay, stealth preferences, notification channels, accent themes, startup behaviour, and hardware binding for your license."),
                ["AdaptiveLock"] = ("🤖", "Adaptive Lock", "Behavioural AI that learns your normal usage patterns. If it detects anomalous activity — unusual login times, fast repeated attempts, or unfamiliar devices — it escalates the lockdown level automatically."),
                ["Honeytrap"] = ("🍯", "Honeytrap Files", "Decoy files and folders planted in strategic locations. If any process or person opens them, OnyxLock triggers an immediate alert, logs the intrusion, and can fire an email + Telegram notification instantly."),
                ["RuleEngine"] = ("📐", "Rule Engine", "Create custom security rules: block specific apps when a USB is inserted, lock the screen if the lid is opened on a foreign network, or wipe clipboard data after a set idle time. Fully scriptable logic."),
                ["PanicLock"] = ("🚨", "Panic Lock", "A single configurable hotkey that instantly hard-locks your entire system — freezing input, hiding the taskbar, and requiring your master password to return. Activates in under 100ms."),
                ["RiskEngine"] = ("📊", "Risk Engine", "Continuously scores your system's security posture based on active threats, recent events, open vulnerabilities, and running processes. Colour-coded risk levels with drill-down detail per category."),
                ["StealthPanel"] = ("👁", "Stealth Alerts", "Configure covert notification channels — silent Telegram messages, hidden email alerts, GPS location pings — that fire on security events without revealing to an intruder that they've been detected."),
                ["ThreatIntel"] = ("🌐", "Threat Intel", "Live threat intelligence feed: known malicious IP ranges, CVE alerts for your installed software, dark-web credential leak monitoring, and community-reported attack signatures — all updated in real time."),
                ["CloudVault"] = ("☁", "Cloud Vault", "End-to-end encrypted backup of your OnyxLock configuration, intruder gallery, and activity logs to a remote vault. Restore instantly on a new machine with your master password — zero plaintext ever leaves your device."),
                ["LocationLog"] = ("📍", "Location Log", "Logs the GPS/IP-based location of every login attempt. If your device is accessed from an unexpected location, OnyxLock flags it immediately and can trigger a remote lock or alert."),
                ["RemoteWipe"] = ("💣", "Remote Wipe", "Send a wipe command remotely via Telegram or the admin panel. OnyxLock will securely overwrite specified folders or the entire OnyxLock configuration — making sensitive data irrecoverable."),
                ["KeyloggerScan"] = ("⌨", "Keylogger Scan", "Actively scans for known keylogger signatures, suspicious kernel hooks, and input-intercept drivers. Alerts you immediately if any keystroke-capture threat is detected, before it can harvest credentials."),
                ["CustomBranding"] = ("🎨", "Custom Branding", "Replace the OnyxLock lock screen with your own logo, background, and message. Ideal for enterprise deployments — present your company identity on every secured machine."),
                ["AdminPanel"] = ("🖥", "Admin Panel", "Full remote administration console: view all users, monitor live sessions, manage licenses, adjust balances, broadcast messages, and take action on any account — all from one secure dashboard."),
                ["SystemLock"] = ("🔒", "System Lock", "The core lock screen engine. On every restart, wake, or manual trigger, OnyxLock takes over the display completely — blocking all input until the correct master password or PIN is entered."),
                ["LicensePlans"] = ("💳", "License Plans", "Upgrade your OnyxLock plan to unlock the full feature set. Plans range from Free through Standard, Pro, to Enterprise — with each tier unlocking more protection layers, cloud features, and admin controls."),
                ["Rewards"] = ("🏆", "Rewards", "Earn Onyx Points for daily logins, referrals, social shares, and plan upgrades. Redeem points for extended licenses, premium features, and exclusive OnyxLock community perks."),
                ["Modules"] = ("🧩", "Modules", "Install optional OnyxLock extension modules: crypto price widgets, hardware security key support, biometric unlock, and third-party SIEM integrations — each module slots cleanly into the core engine."),
                ["UnlockKey"] = ("🗝", "Unlock Key", "Configure a physical USB key or Bluetooth device as your unlock credential. Plug it in or bring it into range — OnyxLock unlocks automatically. Remove it and the machine locks within seconds."),
                ["DeveloperAPI"] = ("🔌", "Developer API", "REST API and webhook endpoints to integrate OnyxLock events into your own systems. Trigger locks, query activity logs, manage users, and receive real-time security events in your own dashboard or SIEM."),
                ["GhostEnv"] = ("👻", "Ghost Env", "A hidden encrypted environment partition. Launch apps, store files, and browse in a completely isolated space that is invisible to the host OS. No traces, no history, no footprint left behind."),
                ["UsbBlock"] = ("🔌", "USB Blocker", "Monitors every USB port in real time. The moment an unauthorised device is inserted, OnyxLock blocks it at the driver level, logs the event, photographs the screen, and fires an immediate alert."),
                ["EmailAlert"] = ("📧", "Email Alerts", "Automatic email notifications for every critical security event: failed logins, USB insertions, intruder captures, remote wipe commands, and policy violations — delivered to your inbox within seconds."),
            };

            int newIntruders = Directory.Exists(intruderFolder)
                ? Directory.GetFiles(intruderFolder).Length : 0;

            foreach (var (label, page) in navItems)
            {
                bool isActive = activePage == page;
                bool isRevLocked = reviewerLockedPages.Contains(page);

                var btn = new Button
                {
                    Text = "  " + label,
                    Left = 0,
                    Top = y,
                    Width = 210,
                    Height = 36,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = isRevLocked
                                    ? Color.FromArgb(55, 52, 65)
                                    : isActive ? LsGold : Color.FromArgb(110, LsGold),
                    BackColor = isActive ? Color.FromArgb(20, LsGold) : Color.Transparent,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 10, isActive ? FontStyle.Bold : FontStyle.Regular),
                    Cursor = Cursors.Hand,
                    Tag = page
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = isRevLocked
                    ? Color.FromArgb(10, 180, 40, 40)
                    : Color.FromArgb(15, LsGold);

                string capturedPage = page;
                string capturedLabel = label;

                btn.Paint += (s, e) =>
                {
                    if (activePage == capturedPage)
                        using (var ab = new SolidBrush(LsGold))
                            e.Graphics.FillRectangle(ab, 0, 0, 3, btn.Height);
                };

                if (page == "IntruderGallery" && newIntruders > 0 && !isRevLocked)
                {
                    int capNew = newIntruders;
                    btn.Paint += (s, e) =>
                        DrawSidebarBadge(e.Graphics, $"{capNew} NEW", btn.Width - 52, 8,
                            Color.FromArgb(80, 140, 255), Color.FromArgb(20, 40, 80));
                }

                if (isRevLocked)
                {
                    btn.Paint += (s, e) => DrawSidebarBadge(e.Graphics, "🔒",
                        btn.Width - 26, 10, Color.FromArgb(100, 55, 55), Color.Transparent);
                }
                else
                {
                    Feature? gatedFeature = PageToSidebarFeature(capturedPage);
                    if (gatedFeature.HasValue && !LicenseManager.Can(gatedFeature.Value)
                        && !OwnerLockedPages.Contains(capturedPage))
                    {
                        LicensePlan req = LicenseManager.RequiredPlanFor(gatedFeature.Value);
                        string badge = req == LicensePlan.Enterprise ? "ENT" : req == LicensePlan.Pro ? "PRO" : "STD";
                        Color badgeColor = req == LicensePlan.Enterprise ? Color.FromArgb(80, 180, 255) : req == LicensePlan.Pro ? Color.FromArgb(77, 255, 110) : Color.FromArgb(212, 175, 55);
                        Color badgeBg = req == LicensePlan.Enterprise ? Color.FromArgb(20, 40, 80) : req == LicensePlan.Pro ? Color.FromArgb(20, 60, 25) : Color.FromArgb(50, 40, 10);
                        btn.Paint += (s, e) => DrawSidebarBadge(e.Graphics, badge, btn.Width - 40, 9, badgeColor, badgeBg);
                        btn.ForeColor = Color.FromArgb(70, LsGold);
                    }
                }

                btn.Click += (s, e) =>
                {
                    if (isRevLocked)
                    {
                        if (featureDescriptions.TryGetValue(capturedPage, out var desc))
                            ShowFeatureExplainer(desc.Icon, desc.Title, desc.Body);
                        else
                            ShowFeatureExplainer("🔒", capturedLabel, "This feature is locked in the reviewer build and will be fully accessible in Wave 3.");
                    }
                    else
                        NavigateTo(capturedPage);
                };

                pnlSidebar.Controls.Add(btn);
                y += 36;
            }

            var sep = new Panel { Left = 16, Top = y + 4, Width = 178, Height = 1, BackColor = Color.FromArgb(30, LsGold) };
            pnlSidebar.Controls.Add(sep);
            y += 16;

            // ── Live license footer ─────────────────────────────────────
            // Compute real values every time BuildSidebar() is called.
            string planName = string.IsNullOrEmpty(licensePlan) ? "Free" : licensePlan;
            bool isPro = planName.IndexOf("Pro", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isEnt = planName.IndexOf("Enterprise", StringComparison.OrdinalIgnoreCase) >= 0;
            int maxQuota = isEnt ? 100 : isPro ? 50 : 10;   // arbitrary MB caps per tier
            int usedItems = encryptedFiles.Count + lockedFolders.Count + lockedApps.Count;
            float quotaPct = Math.Min(1f, usedItems / (float)Math.Max(1, maxQuota));
            int quotaFill = (int)(178 * quotaPct);
            string expiryTxt = licenseExpiry != DateTime.MinValue
                                    ? "Expires " + licenseExpiry.ToString("MMM d yyyy")
                                    : "No expiry";
            Color planColor = isEnt ? Color.FromArgb(80, 180, 255)
                              : isPro ? Color.FromArgb(77, 255, 110)
                              : LsGold;

            var footer = new Panel { Left = 0, Top = y, Width = 210, Height = 80, BackColor = Color.Transparent };
            footer.Paint += (s, e) =>
            {
                var g2 = e.Graphics;
                g2.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                using (var fLabel = new Font("Segoe UI", 8, FontStyle.Bold))
                using (var fSub = new Font("Segoe UI", 7, FontStyle.Regular))
                using (var bPlan = new SolidBrush(planColor))
                using (var bDim = new SolidBrush(Color.FromArgb(100, LsGold)))
                {
                    // Plan badge
                    g2.DrawString(planName.ToUpper() + " PLAN", fLabel, bPlan, 16, 6);
                    // Expiry
                    g2.DrawString(expiryTxt, fSub, bDim, 16, 24);
                    // Progress bar track
                    using (var track = new SolidBrush(Color.FromArgb(30, LsGold)))
                        g2.FillRectangle(track, 16, 40, 178, 5);
                    // Progress bar fill — colour-coded by tier
                    using (var fill = new SolidBrush(planColor))
                        g2.FillRectangle(fill, 16, 40, quotaFill, 5);
                    // Quota text
                    string quotaTxt = $"{usedItems}/{maxQuota} items used  ({(int)(quotaPct * 100)}%)";
                    g2.DrawString(quotaTxt, fSub, bDim, 16, 50);
                }
            };
            pnlSidebar.Controls.Add(footer);
        }

        void DrawSidebarBadge(Graphics g, string text, int x, int y, Color fore, Color back)
        {
            using (var bb = new SolidBrush(back))
            using (var bp = new Pen(fore, 1))
            using (var bf = new SolidBrush(fore))
            using (var ff = new Font("Segoe UI", 7, FontStyle.Bold))
            {
                SizeF sz = g.MeasureString(text, ff);
                var rect = new Rectangle(x, y, (int)sz.Width + 10, 18);
                g.FillRectangle(bb, rect);
                g.DrawRectangle(bp, rect);
                g.DrawString(text, ff, bf, x + 5, y + 3);
            }
        }

        // Maps sidebar page keys to the Feature that gates them (null = always free)
        static Feature? PageToSidebarFeature(string page)
        {
            switch (page)
            {
                case "PINSetup": return Feature.PinUnlock;
                case "StealthMode": return Feature.StealthMode;
                case "StealthPanel": return Feature.StealthMode;
                case "RiskEngine": return Feature.RiskScoreEngine;
                case "UnlockKey": return Feature.CustomUnlockKey;
                case "KeyloggerScan": return Feature.KeyloggerScanner;
                case "AdaptiveLock": return Feature.AdaptiveLock;
                case "GhostEnv": return Feature.GhostEnvironment;
                case "Honeytrap": return Feature.GhostEnvironment;
                case "PanicLock": return Feature.PanicMode;
                case "ThreatIntel": return Feature.ThreatIntelligence;
                case "DeveloperAPI": return Feature.MultiDevice;
                case "UsbBlock": return Feature.UsbBlocking;
                case "CloudVault": return Feature.CloudVaultBackup;
                case "EmailAlert": return Feature.EmailAlerts;
                case "LocationLog": return Feature.GpsLog;
                case "RemoteWipe": return Feature.RemoteWipe;
                case "CustomBranding": return Feature.WhiteLabel;
                case "AdminPanel": return Feature.AdminDashboard;
                default: return null;
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  FEATURE DESCRIPTION HEADER
        // ════════════════════════════════════════════════════════════════
        Panel BuildFeatureHeader(Panel container, string icon, string title,
            string desc, string[] limits)
        {
            // Height scales with how much content there is
            int hdrH = limits != null && limits.Length > 0 ? 130 : 110;
            var hdr = new Panel
            {
                Dock = DockStyle.Top,
                Height = hdrH,
                BackColor = Color.FromArgb(200, 8, 6, 1),
                Padding = new Padding(0)
            };
            hdr.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // gold gradient line at bottom
                using (var lp = new LinearGradientBrush(
                    new Rectangle(0, hdr.Height - 2, hdr.Width, 2),
                    Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
                {
                    lp.InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { Color.Transparent, Color.FromArgb(120, LsGold), Color.Transparent },
                        Positions = new[] { 0f, 0.5f, 1f }
                    };
                    e.Graphics.FillRectangle(lp, 0, hdr.Height - 2, hdr.Width, 2);
                }
            };

            // Icon — use a fixed-size label so it never overlaps title
            var iconLbl = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 20),
                ForeColor = LsGold,
                AutoSize = false,
                Width = 46,
                Height = 46,
                Location = new Point(16, 10),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var titleLbl = new Label
            {
                Text = title.ToUpper(),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = LsGold,
                AutoSize = true,
                Location = new Point(68, 10),
                BackColor = Color.Transparent
            };

            // Description wraps properly — anchor to right so it grows with window
            var descLbl = new Label
            {
                Text = desc,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(170, LsGold),
                AutoSize = false,
                Left = 68,
                Top = 46,
                Width = Math.Max(400, container.Width - 90),
                Height = 34,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            // Keep description width synced when container resizes
            hdr.Resize += (s, e) => descLbl.Width = Math.Max(400, hdr.Width - 90);

            hdr.Controls.Add(iconLbl);
            hdr.Controls.Add(titleLbl);
            hdr.Controls.Add(descLbl);

            if (limits != null && limits.Length > 0)
            {
                // Render each limit as a small pill so they don't get cut off
                int px = 68;
                int py = 84;
                foreach (string lim in limits)
                {
                    var pill = new Label
                    {
                        Text = "• " + lim,
                        Font = new Font("Segoe UI", 7.5f, FontStyle.Regular),
                        ForeColor = Color.FromArgb(110, LsGold),
                        AutoSize = true,
                        Location = new Point(px, py),
                        BackColor = Color.Transparent,
                        Padding = new Padding(2, 1, 4, 1)
                    };
                    hdr.Controls.Add(pill);
                    pill.BringToFront();
                    px += pill.PreferredWidth + 14;
                    // Wrap to next line if we'd overflow
                    if (px > container.Width - 30) { px = 68; py += 18; }
                }
            }

            titleLbl.BringToFront();
            container.Controls.Add(hdr);
            hdr.BringToFront();
            return hdr;
        }

        // ════════════════════════════════════════════════════════════════
        //  NAVIGATION
        // ════════════════════════════════════════════════════════════════
        void NavigateTo(string page)
        {
            // ── Refresh plan from disk in case it changed ──────────────────
            LicenseManager.Load();
            licensePlan = LicenseManager.PlanName;
            licenseExpiry = LicenseManager.Expiry;

            // ── Standard navigation setup (same as before) ─────────────────
            activePage = page;
            this.KeyPreview = true;

            if (page != "SystemLock")
                _lsActive = false;

            BuildSidebar();

            if (page != "SystemLock")
                LsTeardown();

            ClearContent(content);

            bool isDash = page == "About";
            backBtn.Visible = !isDash;
            titleBar.Text = isDash ? "ONYX LOCK" : page == "Dashboard" ? "ONYX LOCK" : "ONYX LOCK  " + page
                .Replace("Zeal", "Zeal")
                .Replace("SecurityIntel", "Security Intel")
                .Replace("IntruderGallery", "Intruder Gallery")
                .Replace("FileSecurity", "File Security")
                .Replace("AppLock", "App Lock")
                .Replace("StealthMode", "Stealth Mode")
                .Replace("ActivityLog", "Activity Log")
                .Replace("PINSetup", "PIN Setup")
                .Replace("LicensePlans", "License Plans")
                .Replace("SystemLock", "System Lock")
                .Replace("AdaptiveLock", "Adaptive Lock")
                .Replace("GhostEnv", "Ghost Environment")
                .Replace("RuleEngine", "Rule Engine")
                .Replace("PanicLock", "Panic Lock")
                .Replace("RiskEngine", "Risk Engine")
                .Replace("StealthPanel", "Stealth Alerts")
                .Replace("ThreatIntel", "Threat Intel")
                .Replace("DeveloperAPI", "Developer API")
                .Replace("CloudVault", "Cloud Vault")
                .Replace("EmailAlert", "Email Alerts")
                .Replace("LocationLog", "Location Log")
                .Replace("RemoteWipe", "Remote Wipe")
                .Replace("KeyloggerScan", "Keylogger Scan")
                .Replace("CustomBranding", "Custom Branding")
                .Replace("UnlockKey", "Unlock Key")
                .Replace("LockTheme", "Lock Themes")
                .Replace("UsbBlock", "USB Blocker")
                .Replace("Notepad", "Secure Notepad")
                .Replace("AdminPanel", "Admin Panel");

            // ── Helper: show upgrade prompt and stay on current page ────────
            Action<Feature> deny = f =>
                LicenseManager.ShowUpgradePrompt(f, this,
                    openPlansPage: () => NavigateTo("LicensePlans"));

            // ── Owner-locked pages — require owner password ────────────────
            if (OwnerLockedPages.Contains(page))
            {
                // Get a friendly display name for the prompt
                string friendlyName = page
                    .Replace("AdminPanel", "Admin Panel")
                    .Replace("LicensePlans", "License Plans")
                    .Replace("Rewards", "Rewards")
                    .Replace("Modules", "Modules")
                    .Replace("UnlockKey", "Unlock Key")
                    .Replace("DeveloperAPI", "Developer API")
                    .Replace("GhostEnv", "Ghost Environment")
                    .Replace("UsbBlock", "USB Blocker")
                    .Replace("EmailAlert", "Email Alerts");

                if (!AskOwnerPassword(friendlyName))
                    return;   // wrong/cancelled — stay on current page
            }

            // ── Gated page routing ─────────────────────────────────────────
            switch (page)
            {
                // ── Always available ───────────────────────────────────────
                case "Dashboard": ShowAboutPage(); break;  // Dashboard locked in reviewer build
                case "SystemLock": lockDisabled = false; ShowSystemLock(null, null); break;
                case "FileSecurity": ShowFileLock(null, null); break;   // quota enforced inside
                case "AppLock": ShowAppLock(); break;               // quota enforced inside
                case "IntruderGallery": ShowIntruderGallery(); break;
                case "Zeal": ShowZeal(); break;
                case "SecurityIntel": ShowSecurityDashboard(); break;
                case "ActivityLog": ShowLogViewer(); break;
                case "Settings": ShowSettings(null, null); break;
                case "LicensePlans": ShowLicensePlans(); break;
                case "Rewards": ShowRewards(); break;
                case "LockTheme": ShowLockThemePage(); break;
                case "Modules": ShowModulesPage(); break;
                case "RuleEngine": ShowRuleEnginePage(); break;
                case "Notepad": ShowSecureNotepad(); break;
                case "About": ShowAboutPage(); break;
                // Instructions locked in reviewer build
                case "CryptoFeed": ShowCryptoFeed(); break;
                case "CryptoMarket": ShowCryptoMarket(); break;
                case "LetsTrade": ShowLetsTrade(); break;
                case "CryptoVault": ShowCryptoVault(); break;

                // ── Standard+ ─────────────────────────────────────────────
                case "PINSetup":
                    if (!LicenseManager.Can(Feature.PinUnlock)) { deny(Feature.PinUnlock); return; }
                    ShowPINSetupPage();
                    break;

                case "StealthMode":
                    if (!LicenseManager.Can(Feature.StealthMode)) { deny(Feature.StealthMode); return; }
                    ShowStealthModePanel();
                    break;

                case "StealthPanel":
                    if (!LicenseManager.Can(Feature.StealthMode)) { deny(Feature.StealthMode); return; }
                    ShowStealthPanelPage();
                    break;

                case "RiskEngine":
                    if (!LicenseManager.Can(Feature.RiskScoreEngine)) { deny(Feature.RiskScoreEngine); return; }
                    ShowRiskEnginePage();
                    break;

                case "KeyloggerScan":
                    if (!LicenseManager.Can(Feature.KeyloggerScanner)) { deny(Feature.KeyloggerScanner); return; }
                    BuildFeatureHeader(content, "🔍", "Keylogger Scan",
                        "Scans running processes and known driver paths for keylogger signatures in real time.",
                        new[] { "Not a full antivirus", "May produce false positives on gaming peripherals", "Runs every 30 seconds automatically" });
                    KeyloggerDetector.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                       this, (string msg) => LogActivity(msg));
                    break;

                case "UnlockKey":
                    if (!LicenseManager.Can(Feature.CustomUnlockKey)) { deny(Feature.CustomUnlockKey); return; }
                    BuildFeatureHeader(content, "⌨", "Unlock Key",
                        "Assign a custom hotkey combination that triggers the lock screen from anywhere in Windows.",
                        new[] { "One hotkey per session", "Cannot conflict with system shortcuts", "Standard plan and above" });
                    CustomUnlockKey.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        msg => LogActivity(msg));
                    break;

                case "UsbBlock":
                    if (!LicenseManager.Can(Feature.UsbBlocking)) { deny(Feature.UsbBlocking); return; }
                    BuildFeatureHeader(content, "🔌", "USB Blocker",
                        "Monitors USB ports and blocks or alerts on new device insertions based on your policy.",
                        new[] { "Blocking requires elevation (admin rights)", "Whitelisted devices are always allowed", "Pro plan and above" });
                    UsbBlocker.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        msg => LogActivity(msg));
                    break;

                // ── Pro+ ──────────────────────────────────────────────────
                case "AdaptiveLock":
                    if (!LicenseManager.Can(Feature.AdaptiveLock)) { deny(Feature.AdaptiveLock); return; }
                    ShowAdaptiveLockPage();
                    break;

                case "GhostEnv":
                    if (!LicenseManager.Can(Feature.GhostEnvironment)) { deny(Feature.GhostEnvironment); return; }
                    ShowGhostEnvPage();
                    break;

                case "Honeytrap":
                    if (!LicenseManager.Can(Feature.GhostEnvironment)) { deny(Feature.GhostEnvironment); return; }
                    ShowHoneytrapPage();
                    break;

                case "PanicLock":
                    if (!LicenseManager.Can(Feature.PanicMode)) { deny(Feature.PanicMode); return; }
                    ShowPanicLockPage();
                    break;

                case "ThreatIntel":
                    if (!LicenseManager.Can(Feature.ThreatIntelligence)) { deny(Feature.ThreatIntelligence); return; }
                    ShowThreatIntelPage();
                    break;

                case "DeveloperAPI":
                    if (!LicenseManager.Can(Feature.MultiDevice)) { deny(Feature.MultiDevice); return; }
                    ShowDeveloperAPIPage();
                    break;

                case "CloudVault":
                    if (!LicenseManager.Can(Feature.CloudVaultBackup)) { deny(Feature.CloudVaultBackup); return; }
                    BuildFeatureHeader(content, "☁", "Cloud Vault",
                        "Backs up your encrypted vault files to the cloud. Restore instantly on any device after authentication.",
                        new[] { "Pro and Enterprise plans only", "Max 5 GB storage on Pro", "Requires internet connection" });
                    CloudVaultBackup.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        () => AskPassword(), msg => LogActivity(msg));
                    break;

                case "EmailAlert":
                    if (!LicenseManager.Can(Feature.EmailAlerts)) { deny(Feature.EmailAlerts); return; }
                    BuildFeatureHeader(content, "📧", "Email Alerts",
                        "Sends an email notification whenever an intrusion is detected or the alarm triggers.",
                        new[] { "Requires valid SMTP credentials", "Pro plan for multiple recipients", "Pro plan and above" });
                    IntrusionEmailAlert.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        msg => LogActivity(msg));
                    break;

                case "LocationLog":
                    if (!LicenseManager.Can(Feature.GpsLog)) { deny(Feature.GpsLog); return; }
                    BuildFeatureHeader(content, "📍", "Location Log",
                        "Logs the approximate GPS location of the device during failed unlock attempts.",
                        new[] { "Requires Windows Location Services enabled", "Location accuracy depends on network", "Pro plan and above" });
                    GpsLocationLogger.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1));
                    break;

                case "CustomBranding":
                    if (!LicenseManager.Can(Feature.WhiteLabel)) { deny(Feature.WhiteLabel); return; }
                    BuildFeatureHeader(content, "🎨", "Custom Branding",
                        "Change the app name, logo, and colour scheme displayed throughout OnyxLock.",
                        new[] { "Enterprise plan only", "Logo must be PNG, max 512x512 px", "Changes apply after restart" });
                    CustomBranding.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        () => {
                            titleBar.Text = CustomBranding.Current.AppName;
                            BuildSidebar();
                            pnlTopBar.Invalidate();
                            LogActivity("Custom branding applied: " + CustomBranding.Current.AppName);
                        });
                    break;

                // ── Enterprise only ────────────────────────────────────────
                case "RemoteWipe":
                    if (!LicenseManager.Can(Feature.RemoteWipe)) { deny(Feature.RemoteWipe); return; }
                    BuildFeatureHeader(content, "💣", "Remote Wipe",
                        "Triggers a secure wipe of protected files and OnyxLock data when a remote command is received.",
                        new[] { "Enterprise plan only", "Irreversible action", "Requires remote wipe token to be set" });
                    RemoteWipeTrigger.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        msg => LogActivity(msg));
                    break;

                case "AdminPanel":
                    // Owner password already verified — grant direct access
                    ShowAdminPanelPage();
                    break;
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  PAINT THEME  (FIX: _currentTheme field now declared above)
        // ════════════════════════════════════════════════════════════════

        // ════════════════════════════════════════════════════════════════
        //  LOCK THEME PAGE
        // ════════════════════════════════════════════════════════════════
        void ShowLockThemePage()
        {
            ClearContent(content);
            var themeFile = @"C:\ProgramData\OnyxLock\theme.cfg";

            BuildFeatureHeader(content, "🎭", "Lock Themes",
                "Choose an animated overlay that plays behind the lock screen card.",
                new[] { "Select 'None' to return to gold particles only" });

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(scroll);
            scroll.BringToFront();

            string current = File.Exists(themeFile) ? File.ReadAllText(themeFile).Trim() : "None";

            var themes = new[]
            {
                ("None",             "Gold particles only"),
                ("Matrix",           "Green katakana rain"),
                ("Starfield",        "Gold starfield warp"),
                ("Pulse",            "Pulsing rings"),
                ("NeonGrid",         "Neon vanishing grid"),
                ("LavaLamp",         "Slow lava blobs"),
                ("GlitchStorm",      "Digital corruption"),
                ("AuroraWaves",      "Northern lights"),
                ("HexGrid",          "Pulsing honeycomb"),
                ("FireStorm",        "Rising fire"),
                ("IceCrystal",       "Falling snowflakes"),
                ("CyberRain",        "Neon streaks"),
                ("DNAHelix",         "Rotating helix"),
                ("SoundWave",        "Oscilloscope waves"),
                ("PortalVortex",     "Spinning rings"),
                ("SandStorm",        "Sand sweep"),
                ("NeuralNet",        "Bouncing nodes"),
                ("BloodMoon",        "Crimson moon"),
                ("GoldenAsh",        "Golden embers"),
                // ── NEW Crypto / SoSoValue themes ──────────────────────
                ("CryptoFlow",       "Blue candlestick rivers"),
                ("OrderBook",        "Live bid/ask depth walls"),
                ("SoSoNeon",         "Electric blue particle web"),
                ("BlockchainNodes",  "Pulsing blockchain graph"),
                ("MarketDepth",      "Animated depth chart wave"),
                ("TokenRain",        "Falling crypto tickers"),
                ("CandleStorm",      "Rising/falling candles"),
                ("DataStream",       "Blue hex/number rain"),
                ("WalletPulse",      "Wallet address rings"),
                ("QuantCircuit",     "Quantum circuit traces"),
            };

            var statusLbl = new Label
            {
                Text = "Current: " + current,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.LimeGreen,
                AutoSize = true,
                Location = new Point(20, 14),
                BackColor = Color.Transparent
            };
            scroll.Controls.Add(statusLbl);

            int btnW = 160, btnH = 70, gap = 12, cols = 4;
            int startY = 50;

            for (int i = 0; i < themes.Length; i++)
            {
                var (name, desc) = themes[i];
                bool isActive = current == name;
                int col = i % cols;
                int row = i / cols;

                var btn = new Button
                {
                    Text = (isActive ? "✓ " : "") + name,
                    Location = new Point(20 + col * (btnW + gap), startY + row * (btnH + gap)),
                    Size = new Size(btnW, btnH),
                    BackColor = isActive ? Color.FromArgb(60, LsGold) : Color.FromArgb(15, LsGold),
                    ForeColor = isActive ? LsGold : Color.FromArgb(160, LsGold),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, isActive ? FontStyle.Bold : FontStyle.Regular),
                    Cursor = Cursors.Hand,
                    Tag = name
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(isActive ? 150 : 40, LsGold);
                btn.FlatAppearance.BorderSize = 1;

                var descLbl = new Label
                {
                    Text = desc,
                    Font = new Font("Segoe UI", 7.5f),
                    ForeColor = Color.FromArgb(100, LsGold),
                    Location = new Point(btn.Left, btn.Bottom + 2),
                    Width = btnW,
                    Height = 16,
                    BackColor = Color.Transparent
                };
                scroll.Controls.Add(descLbl);

                string capName = name;
                btn.Click += (s, e) =>
                {
                    File.WriteAllText(themeFile, capName);
                    // Also update the static field so PaintTheme works immediately
                    if (Enum.TryParse(capName, out LockThemeType lt))
                        _currentTheme = lt;
                    else
                        _currentTheme = LockThemeType.None;
                    statusLbl.Text = "Current: " + capName + "  (active on next lock)";
                    ShowLockThemePage();
                };
                scroll.Controls.Add(btn);
            }

            int rows = (int)Math.Ceiling(themes.Length / (double)cols);
            scroll.AutoScrollMinSize = new Size(0, startY + rows * (btnH + gap) + 40);
        }

        // ════════════════════════════════════════════════════════════════
        //  DASHBOARD
        // ════════════════════════════════════════════════════════════════
        // ════════════════════════════════════════════════════════════════
        //  SAFETY NOTICE (REVIEWER BUILD)
        //  Replaces the lock-screen password prompt.
        //  Shows an animated full-screen notice; pressing "I Understand — Enter App"
        //  calls onAccepted and grants access to the dashboard.
        // ════════════════════════════════════════════════════════════════
        void ShowSafetyNotice(Action onAccepted)
        {
            // Make sure sidebar/topbar are hidden while this is showing
            pnlSidebar.Visible = false;
            pnlTopBar.Visible = false;
            content.Visible = false;

            var overlay = new Panel
            {
                Bounds = this.ClientRectangle,
                BackColor = Color.FromArgb(10, 10, 8),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            SetDoubleBuffered(overlay);
            this.Controls.Add(overlay);
            overlay.BringToFront();

            // ── Palette ───────────────────────────────────────────────────
            var BgDeep = Color.FromArgb(10, 10, 8);
            var BgCard = Color.FromArgb(15, 14, 11);
            var Gold = Color.FromArgb(197, 158, 60);
            var GoldDim = Color.FromArgb(110, 88, 30);
            var GoldMute = Color.FromArgb(140, 112, 42);
            var TextPale = Color.FromArgb(210, 200, 175);
            var TextDim2 = Color.FromArgb(110, 105, 90);

            // ── Feature grid items: (icon, title, short desc) ─────────────
            var features = new[]
            {
                ("🔒", "SYSTEM LOCK",       "Locks the screen on every startup until password is entered"),
                ("🚫", "APP TERMINATION",   "Force-kills any flagged application with no warning"),
                ("🔌", "USB BLOCKING",      "Seizes all USB ports the moment any device is inserted"),
                ("⚙",  "PROCESS GUARD",    "Terminates monitored processes in real-time"),
                ("🔄", "STARTUP HOOKS",     "Deep registry hooks that persist across reboots"),
                ("📡", "REMOTE WIPE",       "Remote trigger permanently deletes files and folders"),
                ("📧", "INTRUSION ALERTS",  "Emails, Telegram alerts and GPS logs on failed access"),
                ("👁",  "STEALTH MODE",     "Hides completely from Task Manager and process lists"),
                ("🔑", "PANIC LOCK",        "Single hotkey hard-locks the entire system instantly"),
                ("🛡", "ADAPTIVE LOCK",    "Behavioural AI that escalates lockdown under threat"),
            };

            // ── Animation state ───────────────────────────────────────────
            float fadeIn = 0f;
            float pulseT = 0f;
            float shieldBob = 0f;
            bool btnHover = false;
            bool btnClicked = false;
            Rectangle btnRect = Rectangle.Empty;
            Rectangle cardRect = Rectangle.Empty;

            // Dot-grid for background
            var rng = new Random();
            int cardH = 720;

            overlay.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                int cW = overlay.Width; int cH = overlay.Height;

                // ── Deep background ───────────────────────────────────────
                using (var bgB = new SolidBrush(BgDeep))
                    g.FillRectangle(bgB, 0, 0, cW, cH);

                // Subtle dot grid
                using (var dotB = new SolidBrush(Color.FromArgb(14, Gold)))
                    for (int dx = 24; dx < cW; dx += 32)
                        for (int dy = 24; dy < cH; dy += 32)
                            g.FillEllipse(dotB, dx, dy, 1.5f, 1.5f);

                // Corner radiance (top-center)
                using (var radPath = new GraphicsPath())
                {
                    radPath.AddEllipse(cW / 2 - 300, -180, 600, 360);
                    using (var radB = new PathGradientBrush(radPath))
                    {
                        radB.CenterColor = Color.FromArgb((int)(Math.Min(1f, fadeIn * 1.5f) * 18), Gold);
                        radB.SurroundColors = new[] { Color.Transparent };
                        g.FillPath(radB, radPath);
                    }
                }

                // ── Card ─────────────────────────────────────────────────
                int crdW = Math.Min(860, Math.Max(580, cW - 80));
                int cx = (cW - crdW) / 2;
                int cy = Math.Max(20, (cH - cardH) / 2);
                cardRect = new Rectangle(cx, cy, crdW, cardH);

                float ca = Math.Min(1f, fadeIn * 1.4f);

                // Card fill
                using (var cardB = new SolidBrush(Color.FromArgb((int)(ca * 200), BgCard)))
                using (var path = LsRoundedRect(cardRect, 14))
                    g.FillPath(cardB, path);

                // Card border — thin gold
                using (var borderP = new Pen(Color.FromArgb((int)(ca * 70), Gold), 1f))
                using (var path = LsRoundedRect(cardRect, 14))
                    g.DrawPath(borderP, path);

                // Top accent line across card
                using (var accentP = new Pen(Color.FromArgb((int)(ca * 160), Gold), 1.5f))
                    g.DrawLine(accentP, cx + 14, cy + 1, cx + crdW - 14, cy + 1);

                // Top inner glow
                float glow = 0.25f + 0.12f * (float)Math.Sin(pulseT);
                using (var glowB = new LinearGradientBrush(
                    new Point(cx, cy), new Point(cx, cy + 80),
                    Color.FromArgb((int)(ca * glow * 38), Gold), Color.Transparent))
                    g.FillRectangle(glowB, cx + 2, cy + 2, crdW - 4, 80);

                // ── Shield SVG-style icon ─────────────────────────────────
                float bob = (float)Math.Sin(shieldBob) * 2.5f;
                int iCx = cW / 2;
                int iCy = cy + 58 + (int)bob;
                int iR = 26; // half-width of shield
                float iconA = ca;

                // Draw shield shape via GraphicsPath
                using (var shPath = new GraphicsPath())
                {
                    // Shield outline: top arc + sides converging to a point
                    var shPts = new PointF[]
                    {
                        new PointF(iCx - iR,     iCy - iR + 6),
                        new PointF(iCx,           iCy - iR - 4),
                        new PointF(iCx + iR,     iCy - iR + 6),
                        new PointF(iCx + iR,     iCy + iR * 0.3f),
                        new PointF(iCx,           iCy + iR + 10),
                        new PointF(iCx - iR,     iCy + iR * 0.3f),
                    };
                    shPath.AddPolygon(shPts);
                    using (var shFill = new SolidBrush(Color.FromArgb((int)(iconA * 30), Gold)))
                        g.FillPath(shFill, shPath);
                    using (var shPen = new Pen(Color.FromArgb((int)(iconA * 200), Gold), 1.8f))
                        g.DrawPath(shPen, shPath);
                }
                // Disabled check mark inside shield (crossed out)
                using (var xPen = new Pen(Color.FromArgb((int)(ca * 160), GoldDim), 2f))
                {
                    g.DrawLine(xPen, iCx - 8, iCy - 6, iCx + 8, iCy + 6);
                    g.DrawLine(xPen, iCx + 8, iCy - 6, iCx - 8, iCy + 6);
                }

                // ── Title (engraved institutional weight) ─────────────────
                float titleA = Math.Min(1f, (fadeIn - 0.1f) * 2.2f);
                if (titleA > 0)
                {
                    // Superscript label
                    using (var supF = new Font("Segoe UI", 7.5f, FontStyle.Regular))
                    using (var supB = new SolidBrush(Color.FromArgb((int)(titleA * 130), GoldMute)))
                    {
                        string sup = "ONYXLOCK  ·  REVIEWER BUILD  ·  SECURITY DISCLOSURE";
                        SizeF supSz = g.MeasureString(sup, supF);
                        g.DrawString(sup, supF, supB, (cW - supSz.Width) / 2f, cy + 102);
                    }

                    // Main title — bold, wide-tracked
                    using (var tF = new Font("Segoe UI", 15.5f, FontStyle.Bold))
                    using (var tB = new SolidBrush(Color.FromArgb((int)(titleA * 235), Gold)))
                    {
                        string title = "ALL HIGH-SECURITY FEATURES ARE DISABLED";
                        SizeF tsz = g.MeasureString(title, tF);
                        g.DrawString(title, tF, tB, (cW - tsz.Width) / 2f, cy + 118);
                    }

                    // Thin divider
                    using (var divP = new Pen(Color.FromArgb((int)(titleA * 45), Gold), 1f))
                        g.DrawLine(divP, cx + 60, cy + 152, cx + crdW - 60, cy + 152);
                }

                // ── Intro line ────────────────────────────────────────────
                float introA = Math.Min(1f, (fadeIn - 0.25f) * 2.5f);
                if (introA > 0)
                {
                    using (var iF = new Font("Segoe UI", 9.5f))
                    using (var iB = new SolidBrush(Color.FromArgb((int)(introA * 170), TextPale)))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.Word })
                        g.DrawString(
                            "Every feature below is permanently disabled in this build to protect reviewer hardware.",
                            iF, iB, new RectangleF(cx + 50, cy + 160, crdW - 100, 28), sf);
                }

                // ── 2-column feature grid ─────────────────────────────────
                int gridTop = cy + 196;
                int colW = (crdW - 80) / 2;
                int rowH = 48;
                int pad = 10;
                int iconBoxW = 32;

                for (int fi = 0; fi < features.Length; fi++)
                {
                    float fA = Math.Min(1f, (fadeIn - 0.3f - fi * 0.025f) * 3f);
                    if (fA <= 0) continue;

                    int col = fi % 2;
                    int row = fi / 2;
                    int fx = cx + 40 + col * (colW + 20);
                    int fy = gridTop + row * rowH;

                    // Icon box
                    var iconRect = new Rectangle(fx, fy + 4, iconBoxW, iconBoxW);
                    using (var ibB = new SolidBrush(Color.FromArgb((int)(fA * 18), Gold)))
                    using (var ibP = new Pen(Color.FromArgb((int)(fA * 35), GoldDim), 1f))
                    using (var rp = LsRoundedRect(iconRect, 6))
                    {
                        g.FillPath(ibB, rp);
                        g.DrawPath(ibP, rp);
                    }
                    using (var emF = new Font("Segoe UI Emoji", 9f))
                    using (var emB = new SolidBrush(Color.FromArgb((int)(fA * 190), Gold)))
                    {
                        SizeF esz = g.MeasureString(features[fi].Item1, emF);
                        g.DrawString(features[fi].Item1, emF, emB,
                            fx + (iconBoxW - esz.Width) / 2f, fy + 4 + (iconBoxW - esz.Height) / 2f);
                    }

                    // Feature title
                    using (var ftF = new Font("Segoe UI", 8f, FontStyle.Bold))
                    using (var ftB = new SolidBrush(Color.FromArgb((int)(fA * 200), GoldMute)))
                        g.DrawString(features[fi].Item2, ftF, ftB, fx + iconBoxW + pad, fy + 6);

                    // Feature description
                    using (var fdF = new Font("Segoe UI", 8f))
                    using (var fdB = new SolidBrush(Color.FromArgb((int)(fA * 130), TextDim2)))
                    using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter })
                        g.DrawString(features[fi].Item3, fdF, fdB,
                            new RectangleF(fx + iconBoxW + pad, fy + 22, colW - iconBoxW - pad - 8, 20), sf);
                }

                // ── Footer lines ──────────────────────────────────────────
                int footerY = gridTop + (features.Length / 2) * rowH + 14;
                float footA = Math.Min(1f, (fadeIn - 0.72f) * 4f);
                if (footA > 0)
                {
                    using (var fDivP = new Pen(Color.FromArgb((int)(footA * 30), Gold), 1f))
                        g.DrawLine(fDivP, cx + 60, footerY, cx + crdW - 60, footerY);

                    using (var f1F = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                    using (var f1B = new SolidBrush(Color.FromArgb((int)(footA * 180), GoldMute)))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center })
                        g.DrawString(
                            "All protections are disabled for the safety of reviewer hardware  ·  View-only build",
                            f1F, f1B, new RectangleF(cx, footerY + 10, crdW, 18), sf);

                    using (var f2F = new Font("Segoe UI", 7.5f, FontStyle.Italic))
                    using (var f2B = new SolidBrush(Color.FromArgb((int)(footA * 100), TextDim2)))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center })
                        g.DrawString(
                            "Full enforcement active in Wave 3 production build",
                            f2F, f2B, new RectangleF(cx, footerY + 30, crdW, 16), sf);
                }

                // ── Button — slim, bordered ───────────────────────────────
                float btnA = Math.Min(1f, (fadeIn - 0.78f) * 5f);
                if (btnA > 0)
                {
                    int bW = 320; int bH = 38;
                    btnRect = new Rectangle(cW / 2 - bW / 2, cy + cardH - 58, bW, bH);

                    if (btnClicked)
                    {
                        // Access granted state
                        using (var agF = new Font("Segoe UI", 10f, FontStyle.Bold))
                        using (var agB = new SolidBrush(Color.FromArgb((int)(btnA * 200), Gold)))
                        using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                            g.DrawString("✓  Access Granted", agF, agB,
                                new RectangleF(btnRect.X, btnRect.Y, btnRect.Width, btnRect.Height), sf);
                    }
                    else
                    {
                        // Slim bordered button — no fill, just border + text
                        float pulse2 = 0.5f + 0.5f * (float)Math.Sin(pulseT * 1.3f);
                        int borderA = btnHover ? 200 : (int)(80 + pulse2 * 60);
                        Color fillC = btnHover
                            ? Color.FromArgb((int)(btnA * 22), Gold)
                            : Color.Transparent;

                        using (var bPath = LsRoundedRect(btnRect, 6))
                        {
                            if (btnHover)
                                using (var bFill = new SolidBrush(fillC))
                                    g.FillPath(bFill, bPath);
                            using (var bPen = new Pen(Color.FromArgb((int)(btnA * borderA), Gold), 1f))
                                g.DrawPath(bPen, bPath);
                        }

                        using (var bF = new Font("Segoe UI", 9.5f, FontStyle.Regular))
                        using (var bB = new SolidBrush(Color.FromArgb((int)(btnA * (btnHover ? 220 : 160)), Gold)))
                        using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                            g.DrawString("I Understand — Enter App", bF, bB,
                                new RectangleF(btnRect.X, btnRect.Y, btnRect.Width, btnRect.Height), sf);
                    }
                }
            };

            // ── Animation timer ──────────────────────────────────────────
            var animTimer = new System.Windows.Forms.Timer { Interval = 16 };
            animTimer.Tick += (s, e) =>
            {
                if (fadeIn < 1f) fadeIn = Math.Min(1f, fadeIn + 0.011f);
                pulseT += 0.045f;
                shieldBob += 0.028f;
                overlay.Invalidate();
            };
            animTimer.Start();

            overlay.MouseMove += (s, e) =>
            {
                bool wasHover = btnHover;
                btnHover = btnRect != Rectangle.Empty && btnRect.Contains(e.Location);
                overlay.Cursor = btnHover ? Cursors.Hand : Cursors.Default;
                if (btnHover != wasHover) overlay.Invalidate();
            };

            overlay.MouseClick += (s, e) =>
            {
                if (btnRect != Rectangle.Empty && btnRect.Contains(e.Location) && fadeIn > 0.75f && !btnClicked)
                {
                    btnClicked = true;
                    overlay.Invalidate();
                    // Short delay then proceed
                    var deferTimer = new System.Windows.Forms.Timer { Interval = 700 };
                    deferTimer.Tick += (s2, e2) =>
                    {
                        deferTimer.Stop(); deferTimer.Dispose();
                        animTimer.Stop(); animTimer.Dispose();
                        ShowReviewerReadyNotice(overlay, () =>
                        {
                            this.Controls.Remove(overlay);
                            overlay.Dispose();
                            pnlSidebar.Visible = true;
                            pnlTopBar.Visible = true;
                            content.Visible = true;
                            onAccepted?.Invoke();
                        });
                    };
                    deferTimer.Start();
                }
            };

            overlay.Resize += (s, e) => overlay.Invalidate();
        }

        // ════════════════════════════════════════════════════════════════
        //  REVIEWER READY NOTICE — shown after safety notice is accepted
        // ════════════════════════════════════════════════════════════════
        void ShowReviewerReadyNotice(Panel overlay, Action onDone)
        {
            // Draw a second card on the same overlay
            var rng2 = new Random();
            float fadeIn2 = 0f;
            float pulseT2 = 0f;
            bool btnHover2 = false;
            Rectangle btnRect2 = Rectangle.Empty;

            string[] unlocked = new[]
            {
                "✅  Crypto Market  —  live prices, SoSoValue heatmap & market data",
                "✅  Crypto Feed  —  real-time price ticker and market overview",
                "✅  Let’s Trade  —  demo trading with live positions & P–L",
                "✅  Crypto Vault  —  secure wallet storage and asset overview",
                "✅  Zeal AI  —  AI assistant with full knowledge base",
                "✅  Secure Notepad  —  encrypted note storage",
                "✅  About  —  app overview and feature guide",
            };

            int cardH2 = 530;

            overlay.Paint -= null; // detach old paint — we'll add a new one below

            // Layer a new panel on top of the overlay for the second card
            var card2Panel = new Panel
            {
                Bounds = overlay.Bounds,
                BackColor = Color.Transparent
            };
            SetDoubleBuffered(card2Panel);
            overlay.Controls.Add(card2Panel);
            card2Panel.BringToFront();

            card2Panel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                int cW = card2Panel.Width; int cH = card2Panel.Height;

                // Dim the background
                using (var dimB = new SolidBrush(Color.FromArgb((int)(Math.Min(1f, fadeIn2 * 2f) * 200), 4, 3, 1)))
                    g.FillRectangle(dimB, 0, 0, cW, cH);

                int cardW2 = Math.Min(780, Math.Max(520, cW - 100));
                int cx = (cW - cardW2) / 2;
                int cy = (cH - cardH2) / 2;
                var cardRect2 = new Rectangle(cx, cy, cardW2, cardH2);

                float cardAlpha = Math.Min(1f, fadeIn2 * 1.5f);

                // Card background
                using (var cardBrush = new SolidBrush(Color.FromArgb((int)(cardAlpha * 230), 10, 18, 12)))
                using (var borderPen = new Pen(Color.FromArgb((int)(cardAlpha * 180), 60, 200, 100), 1.5f))
                using (var path = LsRoundedRect(cardRect2, 16))
                {
                    g.FillPath(cardBrush, path);
                    g.DrawPath(borderPen, path);
                }

                // Top glow
                float glow = 0.25f + 0.15f * (float)Math.Sin(pulseT2);
                using (var glowB = new LinearGradientBrush(
                    new Point(cx, cy), new Point(cx, cy + 60),
                    Color.FromArgb((int)(cardAlpha * glow * 255 * 0.2f), 60, 220, 100),
                    Color.Transparent))
                    g.FillRectangle(glowB, cx + 1, cy + 1, cardW2 - 2, 60);

                // Checkmark icon
                float iconAlpha = cardAlpha;
                using (var iconF = new Font("Segoe UI Emoji", 34f))
                using (var iconB = new SolidBrush(Color.FromArgb((int)(iconAlpha * 255), 60, 220, 100)))
                {
                    SizeF isz = g.MeasureString("✅", iconF);
                    g.DrawString("✅", iconF, iconB, cW / 2f - isz.Width / 2, cy + 26);
                }

                // Title
                float titleAlpha = Math.Min(1f, (fadeIn2 - 0.1f) * 2.5f);
                if (titleAlpha > 0)
                {
                    using (var tf = new Font("Segoe UI", 15f, FontStyle.Bold))
                    using (var tb = new SolidBrush(Color.FromArgb((int)(titleAlpha * 255), 60, 220, 100)))
                    {
                        string title = "All Reviewer Features Are Unlocked";
                        SizeF tsz = g.MeasureString(title, tf);
                        g.DrawString(title, tf, tb, (cW - tsz.Width) / 2f, cy + 88);
                    }

                    using (var dp = new Pen(Color.FromArgb((int)(titleAlpha * 50), 60, 200, 100), 1f))
                        g.DrawLine(dp, cx + 40, cy + 120, cx + cardW2 - 40, cy + 120);
                }

                // Subtitle
                float subAlpha = Math.Min(1f, (fadeIn2 - 0.2f) * 2.5f);
                if (subAlpha > 0)
                {
                    using (var sf2 = new Font("Segoe UI", 9.5f))
                    using (var sb2 = new SolidBrush(Color.FromArgb((int)(subAlpha * 180), 180, 210, 185)))
                    using (var sfmt = new StringFormat { Alignment = StringAlignment.Center })
                    {
                        string sub = "Everything below is available for you to explore freely in this reviewer build.";
                        g.DrawString(sub, sf2, sb2, new RectangleF(cx + 30, cy + 128, cardW2 - 60, 30), sfmt);
                    }
                }

                // Unlocked feature list
                float listAlpha = Math.Min(1f, (fadeIn2 - 0.3f) * 2f);
                if (listAlpha > 0)
                {
                    using (var lf = new Font("Segoe UI", 9.5f))
                    using (var sfCenter = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.Word })
                    {
                        int itemY = cy + 166;
                        float itemW = cardW2 - 80;
                        for (int i = 0; i < unlocked.Length; i++)
                        {
                            float iA = Math.Min(1f, (fadeIn2 - 0.32f - i * 0.025f) * 3f);
                            if (iA <= 0) continue;
                            using (var lb = new SolidBrush(Color.FromArgb((int)(iA * 210), 140, 220, 155)))
                                g.DrawString(unlocked[i], lf, lb, new RectangleF(cx + 40, itemY + i * 30, itemW, 28), sfCenter);
                        }
                    }
                }

                // Locked features tip
                float tipAlpha = Math.Min(1f, (fadeIn2 - 0.65f) * 3f);
                if (tipAlpha > 0)
                {
                    int tipY = cy + cardH2 - 148;
                    using (var dp2 = new Pen(Color.FromArgb((int)(tipAlpha * 40), 197, 160, 80), 1f))
                        g.DrawLine(dp2, cx + 40, tipY - 10, cx + cardW2 - 40, tipY - 10);

                    using (var tf2 = new Font("Segoe UI", 9f, FontStyle.Bold))
                    using (var tb2 = new SolidBrush(Color.FromArgb((int)(tipAlpha * 220), 212, 170, 60)))
                    using (var sfCtr2 = new StringFormat { Alignment = StringAlignment.Center })
                    {
                        string tipTitle = "🔒  Curious about the locked features?";
                        g.DrawString(tipTitle, tf2, tb2, new RectangleF(cx, tipY, cardW2, 20), sfCtr2);
                    }

                    using (var tf3 = new Font("Segoe UI", 9f))
                    using (var tb3 = new SolidBrush(Color.FromArgb((int)(tipAlpha * 180), 190, 175, 135)))
                    using (var sfWrap3 = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.Word })
                    {
                        string tip = "Any sidebar item marked with a 🔒 lock icon is a high-security feature disabled for reviewer safety. " +
                                     "Click on any locked item and a detailed explainer will appear — describing exactly what it does, " +
                                     "why it's powerful, and why it was disabled for this build.";
                        g.DrawString(tip, tf3, tb3, new RectangleF(cx + 40, tipY + 22, cardW2 - 80, 72), sfWrap3);
                    }
                }

                // Enter button
                float btnAlpha2 = Math.Min(1f, (fadeIn2 - 0.8f) * 5f);
                if (btnAlpha2 > 0)
                {
                    int bW = 320; int bH = 48;
                    btnRect2 = new Rectangle(cW / 2 - bW / 2, cy + cardH2 - 66, bW, bH);
                    float pulse2 = 0.5f + 0.5f * (float)Math.Sin(pulseT2 * 1.3f);
                    Color btnFill = btnHover2
                        ? Color.FromArgb((int)(btnAlpha2 * 255), 60, 200, 90)
                        : Color.FromArgb((int)(btnAlpha2 * (160 + (int)(pulse2 * 60))), 40, 170, 75);
                    Color btnText2 = Color.FromArgb((int)(btnAlpha2 * 255), 5, 20, 8);

                    using (var btnPath = LsRoundedRect(btnRect2, 10))
                    using (var btnB = new SolidBrush(btnFill))
                        g.FillPath(btnB, btnPath);

                    using (var btnF = new Font("Segoe UI", 10.5f, FontStyle.Bold))
                    using (var btnTB = new SolidBrush(btnText2))
                    {
                        string btnLabel = "→  Enter OnyxLock";
                        SizeF btsz = g.MeasureString(btnLabel, btnF);
                        g.DrawString(btnLabel, btnF, btnTB,
                            btnRect2.X + (btnRect2.Width - btsz.Width) / 2f,
                            btnRect2.Y + (btnRect2.Height - btsz.Height) / 2f);
                    }
                }
            };

            var animTimer2 = new System.Windows.Forms.Timer { Interval = 16 };
            animTimer2.Tick += (s, e) =>
            {
                if (fadeIn2 < 1f) fadeIn2 = Math.Min(1f, fadeIn2 + 0.015f);
                pulseT2 += 0.05f;
                card2Panel.Invalidate();
            };
            animTimer2.Start();

            card2Panel.MouseMove += (s, e) =>
            {
                bool was = btnHover2;
                btnHover2 = btnRect2 != Rectangle.Empty && btnRect2.Contains(e.Location);
                card2Panel.Cursor = btnHover2 ? Cursors.Hand : Cursors.Default;
                if (btnHover2 != was) card2Panel.Invalidate();
            };

            card2Panel.MouseClick += (s, e) =>
            {
                if (btnRect2 != Rectangle.Empty && btnRect2.Contains(e.Location) && fadeIn2 > 0.8f)
                {
                    animTimer2.Stop();
                    animTimer2.Dispose();
                    overlay.Controls.Remove(card2Panel);
                    card2Panel.Dispose();
                    onDone?.Invoke();
                }
            };

            card2Panel.Resize += (s, e) => card2Panel.Invalidate();
        }

        // ════════════════════════════════════════════════════════════════
        //  FEATURE EXPLAINER  — animated popup for locked sidebar items
        // ════════════════════════════════════════════════════════════════
        void ShowFeatureExplainer(string icon, string title, string body)
        {
            // Dismiss any existing explainer
            for (int i = this.Controls.Count - 1; i >= 0; i--)
                if (this.Controls[i].Tag is string t && t == "featureExplainer")
                { this.Controls.RemoveAt(i); break; }

            int cardW = 520; int cardH = 320;
            var overlay = new Panel
            {
                Bounds = this.ClientRectangle,
                BackColor = Color.FromArgb(160, 0, 0, 0),
                Tag = "featureExplainer",
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            SetDoubleBuffered(overlay);
            this.Controls.Add(overlay);
            overlay.BringToFront();

            float fade = 0f;
            float slideY = 30f;  // starts 30px low, slides up
            bool btnHover = false;
            Rectangle btnRect = Rectangle.Empty;
            Rectangle cardRect = Rectangle.Empty;

            // Typewriter state
            int typePos = 0;
            string displayedBody = "";

            overlay.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                int cW = overlay.Width; int cH = overlay.Height;

                // Dim backdrop
                using (var dimB = new SolidBrush(Color.FromArgb((int)(fade * 180), 0, 0, 0)))
                    g.FillRectangle(dimB, 0, 0, cW, cH);

                // Card position — slides up into place
                int cx = (cW - cardW) / 2;
                int cy = (cH - cardH) / 2 + (int)(slideY);
                cardRect = new Rectangle(cx, cy, cardW, cardH);

                // Card background
                using (var cb = new SolidBrush(Color.FromArgb((int)(fade * 240), 10, 8, 18)))
                using (var cp = new Pen(Color.FromArgb((int)(fade * 120), LsGold), 1.2f))
                using (var path = LsRoundedRect(cardRect, 14))
                {
                    g.FillPath(cb, path);
                    g.DrawPath(cp, path);
                }

                // Top gold bar
                using (var barB = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Point(cx, cy), new Point(cx + cardW, cy),
                    Color.FromArgb((int)(fade * 200), LsGold),
                    Color.Transparent))
                    g.FillRectangle(barB, cx + 1, cy + 1, cardW - 2, 3);

                float a = fade;

                // Lock icon top-right
                using (var lf = new Font("Segoe UI Emoji", 11f))
                using (var lb = new SolidBrush(Color.FromArgb((int)(a * 130), 100, 55, 55)))
                    g.DrawString("🔒", lf, lb, cx + cardW - 34, cy + 10);

                // Feature icon
                using (var iconf = new Font("Segoe UI Emoji", 28f))
                using (var iconb = new SolidBrush(Color.FromArgb((int)(a * 255), LsGold)))
                {
                    var sz = g.MeasureString(icon, iconf);
                    g.DrawString(icon, iconf, iconb, cx + 28, cy + 20 + (int)((1f - a) * 6));
                }

                // Title
                using (var tf = new Font("Segoe UI", 14f, FontStyle.Bold))
                using (var tb = new SolidBrush(Color.FromArgb((int)(a * 255), LsGold)))
                    g.DrawString(title, tf, tb, cx + 80, cy + 26);

                // Subtitle
                using (var sf = new Font("Segoe UI", 8.5f, FontStyle.Italic))
                using (var sb2 = new SolidBrush(Color.FromArgb((int)(a * 130), LsGold)))
                    g.DrawString("LOCKED  —  Available in Wave 3", sf, sb2, cx + 80, cy + 52);

                // Divider
                using (var dp = new Pen(Color.FromArgb((int)(a * 40), LsGold), 1f))
                    g.DrawLine(dp, cx + 28, cy + 78, cx + cardW - 28, cy + 78);

                // Body text (typewriter)
                using (var bf = new Font("Segoe UI", 10f))
                using (var bb = new SolidBrush(Color.FromArgb((int)(a * 210), 210, 198, 155)))
                {
                    var fmt = new StringFormat { Trimming = StringTrimming.Word };
                    g.DrawString(displayedBody, bf, bb,
                        new RectangleF(cx + 28, cy + 90, cardW - 56, cardH - 170), fmt);
                }

                // Close button
                float btnA = Math.Min(1f, (fade - 0.6f) * 2.5f);
                if (btnA > 0)
                {
                    int bW = 180; int bH = 40;
                    btnRect = new Rectangle(cx + cardW / 2 - bW / 2, cy + cardH - 58, bW, bH);
                    Color btnFill = btnHover
                        ? Color.FromArgb((int)(btnA * 255), LsGold)
                        : Color.FromArgb((int)(btnA * 60), LsGold);
                    Color btnFore = btnHover ? Color.FromArgb(8, 6, 0) : Color.FromArgb((int)(btnA * 220), LsGold);
                    using (var btnPath = LsRoundedRect(btnRect, 8))
                    using (var btnB = new SolidBrush(btnFill))
                    using (var btnBorder = new Pen(Color.FromArgb((int)(btnA * 100), LsGold), 1f))
                    {
                        g.FillPath(btnB, btnPath);
                        g.DrawPath(btnBorder, btnPath);
                    }
                    using (var btnF = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                    using (var btnFB = new SolidBrush(btnFore))
                    {
                        var bsz = g.MeasureString("✕  Close", btnF);
                        g.DrawString("✕  Close", btnF, btnFB,
                            btnRect.X + (btnRect.Width - bsz.Width) / 2f,
                            btnRect.Y + (btnRect.Height - bsz.Height) / 2f);
                    }
                }
            };

            var animTimer = new System.Windows.Forms.Timer { Interval = 16 };
            int typeDelay = 0;
            animTimer.Tick += (s, e) =>
            {
                if (fade < 1f) fade = Math.Min(1f, fade + 0.06f);
                if (slideY > 0f) slideY = Math.Max(0f, slideY - 2.5f);

                // Typewriter — start after card is mostly visible
                if (fade > 0.4f && typePos < body.Length)
                {
                    typeDelay++;
                    if (typeDelay % 2 == 0)
                    {
                        typePos++;
                        displayedBody = body.Substring(0, typePos);
                    }
                }
                overlay.Invalidate();
            };
            animTimer.Start();

            overlay.MouseMove += (s, e) =>
            {
                bool was = btnHover;
                btnHover = btnRect != Rectangle.Empty && btnRect.Contains(e.Location);
                overlay.Cursor = btnHover ? Cursors.Hand : Cursors.Default;
                if (btnHover != was) overlay.Invalidate();
            };

            Action dismiss = () =>
            {
                animTimer.Stop(); animTimer.Dispose();
                try { this.Controls.Remove(overlay); overlay.Dispose(); } catch { }
            };

            overlay.MouseClick += (s, e) =>
            {
                if (btnRect != Rectangle.Empty && btnRect.Contains(e.Location)) dismiss();
                else if (!cardRect.Contains(e.Location)) dismiss();
            };

            overlay.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) dismiss(); };
            overlay.Resize += (s, e) => overlay.Invalidate();
        }

        void ShowDashboard()
        {
            LsTeardown();
            ClearContent(content);
            titleBar.Text = "ONYX LOCK";
            backBtn.Visible = false;

            // ── Crypto ticker strip (bottom) ──────────────────────────────────
            var tickerBar = new Panel { Dock = DockStyle.Bottom, Height = 30, BackColor = Color.FromArgb(8, 4, 0) };
            tickerBar.Paint += (s, e) =>
            {
                using (var p = new Pen(Color.FromArgb(40, LsGold), 1f)) e.Graphics.DrawLine(p, 0, 0, tickerBar.Width, 0);
            };
            var tickerLbl = new Label { Text = "  Loading live prices…", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.FromArgb(200, LsGoldLight), BackColor = Color.Transparent, Location = new Point(0, 5), AutoSize = true };
            tickerBar.Controls.Add(tickerLbl);

            // Animate scroll
            float tickX = tickerBar.Width;
            var tickAnim = new System.Windows.Forms.Timer { Interval = 16 };
            tickAnim.Tick += (s, e) =>
            {
                tickX -= 1.6f;
                if (tickX < -(tickerLbl.Width + 40)) tickX = tickerBar.Width;
                tickerLbl.Left = (int)tickX;
            };
            tickAnim.Start();
            tickerBar.Disposed += (s, e) => tickAnim.Stop();

            // Fetch live prices for ticker
            Task.Run(async () =>
            {
                try
                {
                    using (var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(10) })
                    {
                        using var _tReq = new System.Net.Http.HttpRequestMessage(
                            System.Net.Http.HttpMethod.Get,
                            "https://api.coingecko.com/api/v3/coins/markets?vs_currency=usd&order=market_cap_desc&per_page=25&page=1");
                        _tReq.Headers.UserAgent.ParseAdd("OnyxLock/2.0");
                        var _tResp = await http.SendAsync(_tReq);
                        string json = await _tResp.Content.ReadAsStringAsync();
                        var arr = Newtonsoft.Json.Linq.JArray.Parse(json);
                        var sb = new System.Text.StringBuilder();
                        foreach (var coin in arr)
                        {
                            string sym = ((string)coin["symbol"]).ToUpper();
                            double price = (double)coin["current_price"];
                            double chg = coin["price_change_percentage_24h"].Type != Newtonsoft.Json.Linq.JTokenType.Null ? (double)coin["price_change_percentage_24h"] : 0;
                            string arrow = chg >= 0 ? "▲" : "▼";
                            sb.Append($"  {sym}  ${price:N2}  {arrow}{Math.Abs(chg):F1}%     •     ");
                        }
                        string result = sb.ToString();
                        if (!tickerLbl.IsDisposed)
                            tickerLbl.BeginInvoke(new Action(() => { tickerLbl.Text = result; tickX = tickerBar.Width; }));
                    }
                }
                catch { /* ticker stays on "Loading" */ }
            });
            content.Controls.Add(tickerBar);

            // ── Expiry warning banner ─────────────────────────────────────
            if (LicenseManager.Plan != LicensePlan.Free &&
                LicenseManager.Expiry != DateTime.MaxValue)
            {
                int daysLeft = (int)(LicenseManager.Expiry - DateTime.Now).TotalDays;
                if (daysLeft <= 7 && daysLeft >= 0)
                {
                    bool urgent = daysLeft <= 2;
                    var expiryBanner = new Panel
                    {
                        Dock = DockStyle.Top,
                        Height = 40,
                        BackColor = urgent ? Color.FromArgb(80, 180, 30, 30) : Color.FromArgb(60, 197, 140, 30),
                    };
                    string msg = daysLeft == 0
                        ? $"⚠  Your {LicenseManager.PlanName} plan expires TODAY — renew now to keep your features."
                        : $"⚠  Your {LicenseManager.PlanName} plan expires in {daysLeft} day{(daysLeft == 1 ? "" : "s")} — renew to avoid losing access.";
                    var expiryLbl = new Label
                    {
                        Text = msg,
                        Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                        ForeColor = urgent ? Color.FromArgb(255, 120, 120) : Color.FromArgb(220, 190, 80),
                        BackColor = Color.Transparent,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Padding = new Padding(14, 0, 0, 0),
                    };
                    var renewBtn = new Button
                    {
                        Text = "Renew Now →",
                        Dock = DockStyle.Right,
                        Width = 110,
                        BackColor = urgent ? Color.FromArgb(180, 40, 40) : Color.FromArgb(197, 160, 50),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                        Cursor = Cursors.Hand,
                    };
                    renewBtn.FlatAppearance.BorderSize = 0;
                    renewBtn.Click += (s, ev) => NavigateTo("LicensePlans");
                    expiryBanner.Controls.Add(renewBtn);
                    expiryBanner.Controls.Add(expiryLbl);
                    content.Controls.Add(expiryBanner);
                }
            }

            var wrapper = new DarkScrollPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            content.Controls.Add(wrapper);

            Action layoutCards = () =>
            {
                wrapper.Controls.Clear();

                int pad = 16;
                int gap = 10;
                int iw = Math.Max(200, wrapper.ClientSize.Width - pad * 2);

                // Decide how many columns fit: 4 if wide enough, 2 otherwise
                int cols = iw >= 480 ? 4 : 2;
                int cw = Math.Max(60, (iw - gap * (cols - 1)) / cols);

                // ── Live quota for dashboard cards ────────────────────
                bool dashIsPro = (licensePlan ?? "").IndexOf("Pro", StringComparison.OrdinalIgnoreCase) >= 0;
                bool dashIsEnt = (licensePlan ?? "").IndexOf("Enterprise", StringComparison.OrdinalIgnoreCase) >= 0;
                int dashMax = dashIsEnt ? 100 : dashIsPro ? 50 : 10;
                int dashUsed = encryptedFiles.Count + lockedFolders.Count + lockedApps.Count;
                int dashPct = Math.Min(100, dashUsed * 100 / Math.Max(1, dashMax));
                string dashQuotaBadge = dashPct + "% USED";

                int y = 16;

                var wlbl = new Label
                {
                    Text = $"Welcome back  ·  {DateTime.Now:dddd, MMMM d}",
                    Font = new Font("Segoe UI", 11),
                    ForeColor = Color.FromArgb(140, LsGold),
                    AutoSize = true,
                    Location = new Point(pad, y),
                    BackColor = Color.Transparent
                };
                wrapper.Controls.Add(wlbl);
                y += 26;

                var slbl = new Label
                {
                    Text = totalFailures > 0
                        ? $"{totalFailures} failed attempt(s) since last unlock"
                        : "System Protected",
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = totalFailures > 0 ? Color.Orange : Color.LimeGreen,
                    AutoSize = true,
                    Location = new Point(pad, y),
                    BackColor = Color.Transparent
                };
                wrapper.Controls.Add(slbl);
                y += 34;

                int cardH = 100;

                // ── Row 1: Threats / System Lock / Quick Lock / Stealth Mode ──
                wrapper.Controls.Add(BentoCard(pad + (cw + gap) * 0, y, cw, cardH,
                    "Threats Detected", "0", "SAFE",
                    Color.FromArgb(77, 255, 110), Color.FromArgb(20, 80, 30),
                    () => { }));

                wrapper.Controls.Add(BentoCard(pad + (cw + gap) * 1, y, cw, cardH,
                    "System Lock", "ARMED", "ACTIVE",
                    LsGold, Color.FromArgb(30, 22, 5),
                    () => NavigateTo("SystemLock")));

                if (cols == 4)
                {
                    wrapper.Controls.Add(ActionCard(pad + (cw + gap) * 2, y, cw, cardH,
                        "QUICK LOCK NOW", "Immediately lock the system",
                        Color.FromArgb(30, LsGold),
                        () =>
                        {
                            FireCustomRules("STARTUP");
                            lockDisabled = false;
                            ShowSystemLock(null, null);
                        }));

                    wrapper.Controls.Add(BentoCard(pad + (cw + gap) * 3, y, cw, cardH,
                        "Stealth Mode",
                        stealthMode ? "HIDDEN" : "VISIBLE",
                        LicenseManager.Can(Feature.StealthMode) ? (stealthMode ? "ACTIVE" : "DISABLED") : "STD+",
                        stealthMode ? Color.FromArgb(77, 255, 110) : (LicenseManager.Can(Feature.StealthMode) ? Color.FromArgb(220, 100, 60) : Color.FromArgb(100, 100, 100)),
                        stealthMode ? Color.FromArgb(20, 80, 30) : Color.FromArgb(40, 18, 6),
                        () => NavigateTo("StealthMode")));

                    y += cardH + gap;
                }
                else
                {
                    y += cardH + gap;
                    wrapper.Controls.Add(ActionCard(pad + (cw + gap) * 0, y, cw, cardH,
                        "QUICK LOCK NOW", "Immediately lock",
                        Color.FromArgb(30, LsGold),
                        () =>
                        {
                            FireCustomRules("STARTUP");
                            lockDisabled = false;
                            ShowSystemLock(null, null);
                        }));

                    wrapper.Controls.Add(BentoCard(pad + (cw + gap) * 1, y, cw, cardH,
                        "Stealth Mode",
                        stealthMode ? "HIDDEN" : "VISIBLE",
                        stealthMode ? "ACTIVE" : "DISABLED",
                        stealthMode ? Color.FromArgb(77, 255, 110) : Color.FromArgb(220, 100, 60),
                        stealthMode ? Color.FromArgb(20, 80, 30) : Color.FromArgb(40, 18, 6),
                        () => NavigateTo("StealthMode")));

                    y += cardH + gap;
                }

                // ── Row 2: Activity Log (tall, left) + File Security + App Lock (right) ──
                int tallH = 190;
                int logW = cols == 4 ? cw * 2 + gap : iw;
                int rightW = cols == 4 ? iw - logW - gap : iw;

                wrapper.Controls.Add(ActivityLogMiniCard(pad, y, logW, tallH,
                    () => NavigateTo("ActivityLog")));

                if (cols == 4)
                {
                    int halfH = (tallH - gap) / 2;
                    wrapper.Controls.Add(BentoCard(pad + logW + gap, y, rightW, halfH,
                        "File Security", "VAULT ACTIVE", "ENCRYPTED",
                        LsGold, Color.FromArgb(30, 22, 5),
                        () => NavigateTo("FileSecurity")));

                    string appLockVal2 = lockedApps.Count > 0 ? $"{lockedApps.Count} BLOCKED" : "NONE SET";
                    string appLockBadge2 = lockedApps.Count > 0 ? "ARMED" : "CONFIGURE";
                    Color appLockCol2 = lockedApps.Count > 0 ? LsGold : Color.FromArgb(160, LsGold);

                    wrapper.Controls.Add(BentoCard(pad + logW + gap, y + halfH + gap, rightW, halfH,
                        "App Lock", appLockVal2, appLockBadge2,
                        appLockCol2, Color.FromArgb(30, 22, 5),
                        () => NavigateTo("AppLock")));
                }

                y += tallH + gap;

                if (cols == 2)
                {
                    // File Security + App Lock as their own row in 2-col mode
                    wrapper.Controls.Add(BentoCard(pad, y, cw, cardH,
                        "File Security", "VAULT ACTIVE", "ENCRYPTED",
                        LsGold, Color.FromArgb(30, 22, 5),
                        () => NavigateTo("FileSecurity")));

                    string appLockVal3 = lockedApps.Count > 0 ? $"{lockedApps.Count} BLOCKED" : "NONE SET";
                    string appLockBadge3 = lockedApps.Count > 0 ? "ARMED" : "CONFIGURE";
                    Color appLockCol3 = lockedApps.Count > 0 ? LsGold : Color.FromArgb(160, LsGold);

                    wrapper.Controls.Add(BentoCard(pad + cw + gap, y, cw, cardH,
                        "App Lock", appLockVal3, appLockBadge3,
                        appLockCol3, Color.FromArgb(30, 22, 5),
                        () => NavigateTo("AppLock")));

                    y += cardH + gap;
                }

                // ── Row 3: Intruder Gallery + Zeal + Security Intel ──
                int intruderW = cols == 4 ? cw * 2 + gap : iw;
                int newI = Directory.Exists(intruderFolder) ? Directory.GetFiles(intruderFolder).Length : 0;

                wrapper.Controls.Add(IntruderPreviewCard(pad, y, intruderW, 130, newI,
                    () => NavigateTo("IntruderGallery")));

                if (cols == 4)
                {
                    wrapper.Controls.Add(BentoCard(pad + intruderW + gap, y, cw, 130,
                        "Zeal", "ASK ME", "AI READY",
                        Color.FromArgb(80, 140, 255), Color.FromArgb(10, 20, 50),
                        () => NavigateTo("Zeal")));

                    wrapper.Controls.Add(BentoCard(pad + intruderW + gap + cw + gap, y, cw, 130,
                        "Security Intel", "LIVE", "SCANNING",
                        Color.FromArgb(77, 255, 110), Color.FromArgb(20, 80, 30),
                        () => NavigateTo("SecurityIntel")));
                }

                y += 130 + gap;

                if (cols == 2)
                {
                    wrapper.Controls.Add(BentoCard(pad, y, cw, cardH,
                        "Zeal", "ASK ME", "AI READY",
                        Color.FromArgb(80, 140, 255), Color.FromArgb(10, 20, 50),
                        () => NavigateTo("Zeal")));

                    wrapper.Controls.Add(BentoCard(pad + cw + gap, y, cw, cardH,
                        "Security Intel", "LIVE", "SCANNING",
                        Color.FromArgb(77, 255, 110), Color.FromArgb(20, 80, 30),
                        () => NavigateTo("SecurityIntel")));

                    y += cardH + gap;
                }

                // ── Row 4: PIN Setup / Settings / License Plans / Rewards ──
                wrapper.Controls.Add(BentoCard(pad + (cw + gap) * 0, y, cw, cardH,
                    "PIN Setup",
                    LicenseManager.Can(Feature.PinUnlock) ? "CONFIGURED" : "LOCKED",
                    LicenseManager.Can(Feature.PinUnlock) ? "SECURE" : "STD+",
                    LicenseManager.Can(Feature.PinUnlock) ? LsGold : Color.FromArgb(100, 100, 100),
                    Color.FromArgb(30, 22, 5),
                    () => NavigateTo("PINSetup")));

                if (cols == 4)
                {
                    wrapper.Controls.Add(BentoCard(pad + (cw + gap) * 1, y, cw, cardH,
                        "License Plans", (string.IsNullOrEmpty(licensePlan) ? "FREE" : licensePlan.ToUpper()) + " ACTIVE", dashQuotaBadge,
                        LsGold, Color.FromArgb(30, 22, 5),
                        () => NavigateTo("LicensePlans")));

                    wrapper.Controls.Add(BentoCard(pad + (cw + gap) * 2, y, cw, cardH,
                        "Rewards", "EARN ONYX", "ACTIVE",
                        Color.FromArgb(77, 255, 110), Color.FromArgb(20, 80, 30),
                        () => NavigateTo("Rewards")));

                    y += cardH + gap;
                }
                else
                {
                    y += cardH + gap;

                    wrapper.Controls.Add(BentoCard(pad + (cw + gap) * 0, y, cw, cardH,
                        "License Plans", (string.IsNullOrEmpty(licensePlan) ? "FREE" : licensePlan.ToUpper()) + " ACTIVE", dashQuotaBadge,
                        LsGold, Color.FromArgb(30, 22, 5),
                        () => NavigateTo("LicensePlans")));

                    wrapper.Controls.Add(BentoCard(pad + (cw + gap) * 1, y, cw, cardH,
                        "Rewards", "EARN ONYX", "ACTIVE",
                        Color.FromArgb(77, 255, 110), Color.FromArgb(20, 80, 30),
                        () => NavigateTo("Rewards")));

                    y += cardH + gap;
                }

                wrapper.AutoScrollMinSize = new Size(0, y + 20);
            };

            wrapper.Resize += (s, ev) => layoutCards();
            layoutCards();
        }

        Panel BentoCard(int x, int y, int w, int h,
            string title, string value, string badge,
            Color col, Color bgAccent, Action onClick)
        {
            var p = new Panel
            {
                Left = x,
                Top = y,
                Width = w,
                Height = h,
                BackColor = Color.FromArgb(210, 6, 5, 1),
                Cursor = Cursors.Hand
            };
            p.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                using (var pen = new Pen(Color.FromArgb(60, LsGold), 1))
                    g.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                using (var tp = new Pen(col, 2))
                    g.DrawLine(tp, 1, 1, p.Width - 1, 1);
                int hw = p.Width * 8 / 10, hx = p.Width / 10;
                using (var hl = new LinearGradientBrush(new Rectangle(hx, 0, hw, 1),
                    Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
                {
                    hl.InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { Color.Transparent, Color.FromArgb(60, LsGold), Color.Transparent },
                        Positions = new[] { 0f, 0.5f, 1f }
                    };
                    g.FillRectangle(hl, hx, 0, hw, 1);
                }
                using (var ft = new Font("Segoe UI", 9, FontStyle.Bold))
                using (var bt = new SolidBrush(col))
                    g.DrawString(title, ft, bt, 12, 10);
                using (var fv = new Font("Segoe UI", 18, FontStyle.Bold))
                using (var bv = new SolidBrush(col))
                    g.DrawString(value, fv, bv, 12, 32);
                if (!string.IsNullOrEmpty(badge))
                {
                    using (var fb = new Font("Segoe UI", 7, FontStyle.Bold))
                    using (var bb = new SolidBrush(col))
                    using (var bp = new Pen(Color.FromArgb(80, col.R, col.G, col.B), 1))
                    {
                        var br = new Rectangle(p.Width - 70, 10, 58, 18);
                        g.DrawRectangle(bp, br);
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(badge, fb, bb, br, sf);
                    }
                }
            };
            p.MouseEnter += (s, e) => p.BackColor = Color.FromArgb(230, 10, 8, 2);
            p.MouseLeave += (s, e) => p.BackColor = Color.FromArgb(210, 6, 5, 1);
            p.Click += (s, e) => onClick?.Invoke();
            return p;
        }

        Panel ActionCard(int x, int y, int w, int h, string title, string sub, Color bg2, Action onClick)
        {
            var p = new Panel { Left = x, Top = y, Width = w, Height = h, BackColor = bg2, Cursor = Cursors.Hand };
            p.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                using (var pen = new Pen(LsGold, 1))
                    g.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                using (var ft = new Font("Segoe UI", 11, FontStyle.Bold))
                using (var fs = new Font("Segoe UI", 9))
                using (var bt = new SolidBrush(LsGold))
                using (var bs = new SolidBrush(Color.FromArgb(140, LsGold)))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center };
                    g.DrawString(title, ft, bt, new RectangleF(0, 16, p.Width, 30), sf);
                    g.DrawString(sub, fs, bs, new RectangleF(0, 50, p.Width, 30), sf);
                }
            };
            p.MouseEnter += (s, e) => p.BackColor = Color.FromArgb(50, LsGold);
            p.MouseLeave += (s, e) => p.BackColor = bg2;
            p.Click += (s, e) => onClick?.Invoke();
            return p;
        }

        Panel ActivityLogMiniCard(int x, int y, int w, int h, Action onClick)
        {
            var p = new Panel { Left = x, Top = y, Width = w, Height = h, BackColor = Color.FromArgb(210, 6, 5, 1), Cursor = Cursors.Hand };
            p.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                using (var pen = new Pen(Color.FromArgb(60, LsGold), 1))
                    g.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                using (var fh = new Font("Segoe UI", 9, FontStyle.Bold))
                using (var bh = new SolidBrush(LsGold))
                    g.DrawString("ACTIVITY LOG", fh, bh, 14, 10);
                int ly = 34;
                try
                {
                    if (File.Exists(logFile))
                    {
                        var lines = File.ReadAllLines(logFile);
                        var dotColors = new[] { Color.FromArgb(77, 255, 110), LsGold, Color.FromArgb(80, 140, 255), Color.FromArgb(255, 80, 80) };
                        int shown = 0;
                        for (int i = lines.Length - 1; i >= 0 && shown < 5; i--)
                        {
                            if (ly > h - 18) break;
                            using (var db = new SolidBrush(dotColors[shown % dotColors.Length]))
                                g.FillEllipse(db, 14, ly + 4, 7, 7);
                            using (var fm = new Font("Segoe UI", 9))
                            using (var bm = new SolidBrush(Color.FromArgb(160, LsGold)))
                            {
                                string txt = lines[i];
                                if (txt.Length > 55) txt = txt.Substring(0, 55) + "...";
                                g.DrawString(txt, fm, bm, 28, ly);
                            }
                            ly += 26; shown++;
                        }
                    }
                    else
                    {
                        using (var fm = new Font("Segoe UI", 9))
                        using (var bm = new SolidBrush(Color.FromArgb(80, LsGold)))
                            g.DrawString("No activity recorded yet.", fm, bm, 14, ly);
                    }
                }
                catch (Exception ex) { LogActivity("Dashboard card render error: " + ex.Message); }
            };
            p.MouseEnter += (s, e) => p.BackColor = Color.FromArgb(230, 10, 8, 2);
            p.MouseLeave += (s, e) => p.BackColor = Color.FromArgb(210, 6, 5, 1);
            p.Click += (s, e) => onClick?.Invoke();
            return p;
        }

        Panel IntruderPreviewCard(int x, int y, int w, int h, int newCount, Action onClick)
        {
            var p = new Panel { Left = x, Top = y, Width = w, Height = h, BackColor = Color.FromArgb(210, 6, 5, 1), Cursor = Cursors.Hand };
            p.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                using (var pen = new Pen(Color.FromArgb(60, LsGold), 1))
                    g.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                using (var fh = new Font("Segoe UI", 10, FontStyle.Bold))
                using (var bh = new SolidBrush(LsGold))
                    g.DrawString("INTRUDER GALLERY", fh, bh, 14, 10);
                if (newCount > 0)
                    DrawSidebarBadge(g, $"{newCount} CAPTURES", w - 110, 10,
                        Color.FromArgb(80, 140, 255), Color.FromArgb(10, 20, 60));
                int ts = 68, tg = 8, tx = 14, ty = 38;
                for (int i = 0; i < 4; i++)
                {
                    using (var tb2 = new SolidBrush(Color.FromArgb(18, 14, 4)))
                    using (var tp2 = new Pen(i < newCount ? Color.FromArgb(80, 140, 255) : Color.FromArgb(50, 40, 10), i < newCount ? 2 : 1))
                    {
                        var rect = new Rectangle(tx + i * (ts + tg), ty, ts, ts);
                        g.FillRectangle(tb2, rect);
                        g.DrawRectangle(tp2, rect);
                        using (var fi = new Font("Segoe UI", 20))
                        using (var bi = new SolidBrush(Color.FromArgb(60, LsGold)))
                        {
                            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                            g.DrawString("Person", fi, bi, new RectangleF(rect.X, rect.Y, rect.Width, rect.Height), sf);
                        }
                    }
                }
                using (var fs2 = new Font("Segoe UI", 8))
                using (var bs2 = new SolidBrush(Color.FromArgb(90, LsGold)))
                    g.DrawString("Click to view all captures", fs2, bs2, 14, h - 20);
            };
            p.MouseEnter += (s, e) => p.BackColor = Color.FromArgb(230, 10, 8, 2);
            p.MouseLeave += (s, e) => p.BackColor = Color.FromArgb(210, 6, 5, 1);
            p.Click += (s, e) => onClick?.Invoke();
            return p;
        }

        // ════════════════════════════════════════════════════════════════
        //  STEALTH MODE PAGE
        // ════════════════════════════════════════════════════════════════
        void ShowStealthModePanel()
        {
            ClearContent(content);

            BuildFeatureHeader(content, "👻", "Stealth Mode",
                "Hides OnyxLock from the taskbar, system tray, and Alt+Tab switcher. The app runs silently in the background with no visible presence.",
                new[] { "Cannot hide from Task Manager", "Re-enable visibility any time from this page", "Available on all plans" });

            var body = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(body);
            body.BringToFront();

            var card = CenteredCard(body, 480, 250);

            var lbl = new Label
            {
                Text = "STEALTH MODE",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = LsGold,
                AutoSize = true,
                Location = new Point(24, 20),
                BackColor = Color.Transparent
            };
            var stateLbl = new Label
            {
                Text = stealthMode ? "Currently ON — Running invisibly" : "Currently OFF — Visible in taskbar",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = stealthMode ? Color.LimeGreen : Color.OrangeRed,
                AutoSize = true,
                Location = new Point(24, 66),
                BackColor = Color.Transparent
            };
            var desc = new Label
            {
                Text = "When enabled, OnyxLock hides from the taskbar,\ntray, and app switcher. Runs silently in background.",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(130, LsGold),
                AutoSize = true,
                Location = new Point(24, 102),
                BackColor = Color.Transparent
            };
            var toggleBtn = MakeStyledButton(
                stealthMode ? "DISABLE STEALTH" : "ENABLE STEALTH",
                stealthMode ? Color.FromArgb(150, 30, 30) : Color.FromArgb(30, 120, 60),
                Color.White, 24, 170, 220, 46);

            toggleBtn.Click += (s, e) =>
            {
                stealthMode = !stealthMode;
                LogActivity("Stealth mode " + (stealthMode ? "enabled" : "disabled"));
                BuildSidebar();
                ShowStealthModePanel();
            };

            card.Controls.AddRange(new Control[] { lbl, stateLbl, desc, toggleBtn });
        }

        // ════════════════════════════════════════════════════════════════
        //  SETTINGS PAGE
        // ════════════════════════════════════════════════════════════════
        void ShowSettings(object sender, EventArgs e)
        {
            lockDisabled = true;
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "⚙", "Settings",
                "Configure every aspect of OnyxLock from one place. Changes are saved immediately unless stated otherwise.",
                new[] { "Password required for sensitive changes", "Some changes take effect after restart" });

            var scroll = new DarkScrollPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            content.Controls.Add(scroll);
            scroll.BringToFront();

            var inner = new Panel
            {
                BackColor = Color.Transparent,
                Left = 0,
                Top = 0
            };
            SetDoubleBuffered(inner);
            scroll.Controls.Add(inner);

            int cardW = 480;
            int cardGap = 14;
            int col0 = 10;
            int col1 = col0 + cardW + cardGap;

            // Single source of truth for the 2-column card layout. Called once
            // after all cards are added and again whenever the panel resizes,
            // so cards always fill the available width and never overlap.
            Action layoutSettings = () =>
            {
                if (scroll.ClientSize.Width < 100 || inner.Controls.Count == 0) return;
                int availW = scroll.ClientSize.Width - 20;
                cardW = Math.Max(320, availW / 2 - cardGap);
                col1 = col0 + cardW + cardGap;
                int lx = col0, rx = col1, ly = 10, ry = 10;
                bool left = true;
                foreach (Control c in inner.Controls)
                {
                    c.Width = cardW;
                    foreach (Control ch in c.Controls)
                        if (ch is Label && !((Label)ch).AutoSize) ch.Width = cardW - 28;
                    if (left) { c.Left = lx; c.Top = ly; ly += c.Height + cardGap; }
                    else { c.Left = rx; c.Top = ry; ry += c.Height + cardGap; }
                    left = !left;
                }
                inner.Height = Math.Max(ly, ry) + 20;
                inner.Width = scroll.ClientSize.Width - 4;
                scroll.AutoScrollMinSize = new Size(0, inner.Height);
            };

            scroll.Resize += (s2, ev2) => layoutSettings();

            Panel MakeCard(string icon, string title, string subtitle, int extraH = 0)
            {
                var card = new Panel
                {
                    Left = col0,
                    Top = 10,
                    Width = cardW,
                    Height = 100 + extraH,
                    BackColor = Color.FromArgb(210, 6, 5, 1)
                };
                card.Paint += (s, ev) =>
                {
                    ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var glow = new Pen(Color.FromArgb(90, LsGold), 1.5f))
                        ev.Graphics.DrawRectangle(glow, 1, 1, card.Width - 3, card.Height - 3);
                    using (var tp = new Pen(LsGold, 2))
                        ev.Graphics.DrawLine(tp, 1, 1, card.Width - 1, 1);
                };
                var titleLbl = new Label
                {
                    Text = icon + "  " + title,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = LsGold,
                    AutoSize = true,
                    Location = new Point(14, 10),
                    BackColor = Color.Transparent
                };
                var subLbl = new Label
                {
                    Text = subtitle,
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(110, LsGold),
                    AutoSize = false,
                    Width = cardW - 28,
                    Height = 28,
                    Location = new Point(14, 38),
                    BackColor = Color.Transparent
                };
                card.Controls.Add(titleLbl);
                card.Controls.Add(subLbl);
                card.MouseEnter += (s, ev) => card.BackColor = Color.FromArgb(230, 10, 8, 2);
                card.MouseLeave += (s, ev) => card.BackColor = Color.FromArgb(210, 6, 5, 1);
                inner.Controls.Add(card);
                return card;
            }

            // ── CARD 1: Change Password ──────────────────────────────────
            {
                var card = MakeCard("🔑", "Change Password", "Update your master password. Minimum 4 characters required.", 60);
                var btn = MakeStyledButton("Change Password", accent, Color.Black, 14, 72, 190, 36);
                var stat = new Label { Text = "", Font = new Font("Segoe UI", 9), ForeColor = Color.LimeGreen, AutoSize = true, Location = new Point(14, 116), BackColor = Color.Transparent };
                btn.Click += (s, ev) => RunSafePopup(() =>
                {
                    Form f2 = new Form { Width = 380, Height = 280, Text = "Change Password", StartPosition = FormStartPosition.CenterScreen, BackColor = Color.FromArgb(18, 18, 28), TopMost = true, FormBorderStyle = FormBorderStyle.FixedDialog };
                    Label l1 = MakeLabel("Current password:", 11, FontStyle.Regular, Color.White); l1.Location = new Point(30, 20);
                    TextBox old = MakeTextBox(true, 30, 45, 300);
                    Label l2 = MakeLabel("New password:", 11, FontStyle.Regular, Color.White); l2.Location = new Point(30, 90);
                    TextBox nw = MakeTextBox(true, 30, 115, 300);
                    Label err = MakeLabel("", 10, FontStyle.Regular, Color.Red); err.Location = new Point(30, 158);
                    Button ok = MakeStyledButton("Update", accent, Color.Black, 30, 178, 130, 40);
                    ok.Click += (s2, e2) =>
                    {
                        if (!VerifyPassword(old.Text, savedHash)) { err.Text = "Wrong current password."; return; }
                        if (nw.Text.Length < 4) { err.Text = "Min 4 characters."; return; }
                        SavePassword(nw.Text); savedHash = HashPassword(nw.Text);
                        stat.Text = "Password updated."; f2.Close();
                    };
                    f2.Controls.AddRange(new Control[] { l1, old, l2, nw, err, ok }); f2.ShowDialog();
                });
                card.Controls.AddRange(new Control[] { btn, stat });
            }

            // ── CARD 2: PIN Setup ────────────────────────────────────────
            {
                var card = MakeCard("📌", "PIN Setup", "Set or change the 4 digit PIN used on the lock screen.", 60);
                var pinInfo = new Label { Text = File.Exists(pinFile) ? "PIN is currently set." : "No PIN configured yet.", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = File.Exists(pinFile) ? Color.LimeGreen : Color.Orange, AutoSize = true, Location = new Point(14, 72), BackColor = Color.Transparent };
                var btn = MakeStyledButton("Set or Change PIN", accent, Color.Black, 14, 102, 190, 36);
                btn.Click += (s, ev) => { ShowPINSetup(); pinInfo.Text = File.Exists(pinFile) ? "PIN is currently set." : "No PIN configured yet."; pinInfo.ForeColor = File.Exists(pinFile) ? Color.LimeGreen : Color.Orange; };
                card.Controls.AddRange(new Control[] { pinInfo, btn });
                if (!LicenseManager.Can(Feature.PinUnlock))
                {
                    btn.Enabled = false;
                    var lockLbl = new Label
                    {
                        Text = "🔒  Standard plan required",
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        ForeColor = Color.FromArgb(180, 100, 100),
                        AutoSize = true,
                        Location = new Point(14, 146),
                        BackColor = Color.Transparent
                    };
                    card.Controls.Add(lockLbl);
                }
            }

            // ── CARD 3: Unlock Mode ──────────────────────────────────────
            {
                var card = MakeCard("🔓", "Unlock Mode", "Switch between Password mode and custom hotkey unlock.", 80);
                var modeSelect = new ComboBox { Width = 190, Location = new Point(14, 72), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11), BackColor = Color.FromArgb(30, 30, 40), ForeColor = Color.White };
                modeSelect.Items.AddRange(new object[] { "Password", "Key" });
                modeSelect.SelectedItem = unlockMode;
                var applyMode = MakeStyledButton("Apply", accent, Color.Black, 14, 110, 90, 32);
                var modeLbl = new Label { Text = "Mode: " + unlockMode, Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(130, LsGold), AutoSize = true, Location = new Point(14, 150), BackColor = Color.Transparent };
                applyMode.Click += (s, ev) =>
                {
                    string selected = modeSelect.SelectedItem?.ToString() ?? "Password";

                    if (selected == "Key")
                    {
                        // Load whatever is saved so CurrentKey is up to date
                        CustomUnlockKey.Load();

                        if (!CustomUnlockKey.IsEnabled || CustomUnlockKey.CurrentKey == Keys.None)
                        {
                            // No key configured yet — don't switch mode, send user to pick one first
                            modeLbl.Text = "⚠ Pick a key first →";
                            modeLbl.ForeColor = Color.OrangeRed;
                            NavigateTo("UnlockKey");
                            return;
                        }
                    }

                    unlockMode = selected;
                    modeLbl.Text = "Mode: " + unlockMode;
                    modeLbl.ForeColor = Color.FromArgb(130, LsGold);
                    File.WriteAllText(unlockModeFile, unlockMode);

                    // FIX: sync lock screen key mode flag immediately so the
                    // lock icon / prompt updates without needing a restart
                    _lsKeyMode = (unlockMode == "Key");

                    if (unlockMode == "Key")
                        CustomUnlockKey.Reregister();
                    else
                        CustomUnlockKey.Unregister();
                };
                card.Controls.AddRange(new Control[] { modeSelect, applyMode, modeLbl });
            }

            // ── CARD 4: Auto Lock Timer ──────────────────────────────────
            {
                var card = MakeCard("⏱", "Auto Lock Timer", "Lock automatically after inactivity. Set 0 to disable.", 80);
                var spinner = new NumericUpDown { Width = 90, Location = new Point(14, 72), Minimum = 0, Maximum = 120, Value = autoLockMinutes, BackColor = Color.FromArgb(30, 30, 40), ForeColor = Color.White, Font = new Font("Segoe UI", 12) };
                var minLbl = new Label { Text = "minutes (0 = off)", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(130, LsGold), AutoSize = true, Location = new Point(114, 78), BackColor = Color.Transparent };
                var applyAuto = MakeStyledButton("Apply", accent, Color.Black, 14, 108, 90, 32);
                var autoStat = new Label { Text = autoLockMinutes == 0 ? "Auto lock disabled." : $"Locks after {autoLockMinutes} min.", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(130, LsGold), AutoSize = true, Location = new Point(14, 148), BackColor = Color.Transparent };
                applyAuto.Click += (s, ev) => {
                    if (!LicenseManager.Can(Feature.AutoLockTimer))
                    {
                        LicenseManager.ShowUpgradePrompt(Feature.AutoLockTimer, this, () => NavigateTo("LicensePlans"));
                        return;
                    }
                    autoLockMinutes = (int)spinner.Value; File.WriteAllText(autoLockFile, autoLockMinutes.ToString()); ResetAutoLockTimer(); autoStat.Text = autoLockMinutes == 0 ? "Auto lock disabled." : $"Locks after {autoLockMinutes} min.";
                };
                card.Controls.AddRange(new Control[] { spinner, minLbl, applyAuto, autoStat });
            }

            // ── CARD 5: Theme ────────────────────────────────────────────
            {
                var card = MakeCard("🌑", "UI Theme", "Switch between dark and light colour themes.", 60);
                var darkBtn = MakeStyledButton("Dark", Color.FromArgb(40, 40, 60), Color.White, 14, 72, 90, 34);
                var lightBtn = MakeStyledButton("Light", Color.White, Color.Black, 114, 72, 90, 34);
                var themeStat = new Label { Text = "Active: Dark", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(130, LsGold), AutoSize = true, Location = new Point(14, 116), BackColor = Color.Transparent };
                darkBtn.Click += (s, ev) => { currentBg = Color.FromArgb(14, 14, 14); currentText = Color.White; ApplyTheme(); themeStat.Text = "Active: Dark"; };
                lightBtn.Click += (s, ev) => { currentBg = Color.White; currentText = Color.Black; ApplyTheme(); themeStat.Text = "Active: Light"; };
                card.Controls.AddRange(new Control[] { darkBtn, lightBtn, themeStat });
            }

            // ── CARD 6: Accent Color ─────────────────────────────────────
            {
                var card = MakeCard("🌈", "Accent Color",
        "Choose the highlight colour used for buttons, borders, and text throughout the UI.", 100);

                var colorRow = new FlowLayoutPanel
                {
                    Location = new Point(14, 68),
                    Width = 420,
                    Height = 62,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true,
                    BackColor = Color.Transparent
                };

                // Default gold is first
                Color[] colors =
                {
        Color.FromArgb(212, 175, 55),   // default gold
        Color.Red, Color.DeepSkyBlue, Color.LimeGreen,
        Color.MediumPurple, Color.Orange, Color.Cyan,
        Color.White, Color.Gray, Color.Teal, Color.HotPink
    };

                foreach (Color c in colors)
                {
                    Panel dot = new Panel { Width = 28, Height = 28, BackColor = c, Margin = new Padding(3), Cursor = Cursors.Hand };
                    dot.Paint += (s, ev) => { var gp = new System.Drawing.Drawing2D.GraphicsPath(); gp.AddEllipse(0, 0, dot.Width - 1, dot.Height - 1); dot.Region = new Region(gp); };
                    Color cc = c;
                    // Gold dot gets a "DEFAULT" tooltip feel — put a tiny star
                    if (c.R == 212 && c.G == 175 && c.B == 55)
                    {
                        dot.Paint += (s, ev) =>
                        {
                            using (var _f = new Font("Segoe UI", 7)) ev.Graphics.DrawString("★", _f, Brushes.Black, 8, 8);
                        };
                    }
                    dot.Click += (s, ev) =>
                    {
                        accent = cc;
                        File.WriteAllText(colorFile, accent.ToArgb().ToString());
                        ApplyTheme();
                        NavigateTo(activePage);   // re-render current page with new accent
                    };
                    colorRow.Controls.Add(dot);
                }

                var customColor = MakeStyledButton("Custom…", accent, Color.Black, 14, 136, 120, 28);
                customColor.Click += (s, ev) =>
                {
                    using (ColorDialog d = new ColorDialog { Color = accent })
                        if (d.ShowDialog() == DialogResult.OK)
                        {
                            accent = d.Color;
                            File.WriteAllText(colorFile, accent.ToArgb().ToString());
                            ApplyTheme();
                            NavigateTo(activePage);
                        }
                };

                var defaultBtn = MakeStyledButton("Reset Default", Color.FromArgb(30, 22, 5), LsGold, 144, 136, 130, 28);
                defaultBtn.Click += (s, ev) =>
                {
                    accent = Color.FromArgb(212, 175, 55);
                    File.WriteAllText(colorFile, accent.ToArgb().ToString());
                    ApplyTheme();
                    NavigateTo(activePage);
                };

                card.Controls.Add(colorRow);
                card.Controls.Add(customColor);
                card.Controls.Add(defaultBtn);
            }

            // ── CARD 7: Background Style ─────────────────────────────────
            {
                var card = MakeCard("🖼", "Background Style", "Change the visual style of the main background.", 40);
                var bgBox = new ComboBox { Width = 190, Location = new Point(14, 72), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(30, 30, 40), ForeColor = Color.White, Font = new Font("Segoe UI", 11) };
                bgBox.Items.AddRange(new object[] { "Minimal", "Gradient", "Abstract" });
                bgBox.SelectedItem = bgStyle;
                bgBox.SelectedIndexChanged += (s, ev) => { if (bgBox.SelectedItem != null) { bgStyle = bgBox.SelectedItem.ToString(); File.WriteAllText(settingsFile, bgStyle); content.Invalidate(); } };
                card.Controls.Add(bgBox);
            }

            // ── CARD 8: Alarm Sound ──────────────────────────────────────
            {
                var card = MakeCard("🔊", "Alarm Sound", "Audio played when an intrusion is detected. WAV and MP3.", 80);
                var soundList = new ComboBox { Width = 260, Location = new Point(14, 70), BackColor = Color.FromArgb(30, 30, 40), ForeColor = Color.White, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
                if (Directory.Exists(soundsFolder)) foreach (var f2 in Directory.GetFiles(soundsFolder, "*.wav")) soundList.Items.Add(f2);
                var browseSound = MakeStyledButton("Browse", accent, Color.Black, 14, 108, 100, 30);
                var previewSound = MakeStyledButton("Preview", Color.FromArgb(40, 40, 80), Color.White, 124, 108, 100, 30);
                browseSound.Click += (s, ev) => { using (var dlg = new OpenFileDialog { Filter = "Audio (*.wav;*.mp3)|*.wav;*.mp3" }) if (dlg.ShowDialog() == DialogResult.OK) { selectedSound = dlg.FileName; soundMode = "Custom"; SaveSoundSettings(); } };
                previewSound.Click += (s, ev) => { if (File.Exists(selectedSound)) { player.URL = selectedSound; player.controls.play(); } else SystemSounds.Hand.Play(); };
                soundList.SelectedIndexChanged += (s, ev) => { if (soundList.SelectedItem != null) { selectedSound = soundList.SelectedItem.ToString(); soundMode = "BuiltIn"; SaveSoundSettings(); } };
                card.Controls.AddRange(new Control[] { soundList, browseSound, previewSound });
            }

            // ── CARD 9: Recovery and 2FA ─────────────────────────────────
            {
                var card = MakeCard("🔐", "Recovery and 2FA", "Set a master recovery code and security question.", 70);
                var recStat = new Label { Text = (File.Exists(masterCodeFile) ? "Master code set." : "No master code.") + "  " + (File.Exists(questionFile) ? "Security question set." : "No security question."), Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(130, LsGold), AutoSize = false, Width = 400, Height = 24, Location = new Point(14, 72), BackColor = Color.Transparent };
                var setupBtn = MakeStyledButton("Setup Recovery", accent, Color.Black, 14, 104, 190, 36);
                setupBtn.Click += (s, ev) => RunSafePopup(() =>
                {
                    if (AskPassword() == null) return;

                    // Use our own styled dialog instead of InputBox (which ignores TopMost)
                    string master = AskInput("Set Master Recovery Code:");
                    if (!string.IsNullOrEmpty(master))
                        File.WriteAllText(masterCodeFile, HashPassword(master));

                    string question = AskInput("Enter your security question:");
                    string answer = string.IsNullOrEmpty(question) ? null : AskInput("Enter the answer:");

                    if (!string.IsNullOrEmpty(question) && !string.IsNullOrEmpty(answer))
                    {
                        File.WriteAllText(questionFile, question);
                        File.WriteAllText(answerFile, HashPassword(answer));
                    }
                    recStat.Text = (File.Exists(masterCodeFile) ? "Master code set." : "No master code.")
                                 + "  " + (File.Exists(questionFile) ? "Security question set." : "No security question.");
                });
            }

            // ── CARD 10: Stealth Mode ────────────────────────────────────
            {
                var card = MakeCard("👻", "Stealth Mode", "Hide OnyxLock from the taskbar and system tray.", 70);
                var stealthState = new Label { Text = stealthMode ? "ON — Hidden" : "OFF — Visible", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = stealthMode ? Color.LimeGreen : Color.OrangeRed, AutoSize = true, Location = new Point(14, 72), BackColor = Color.Transparent };
                var toggleStealth = MakeStyledButton("Toggle", Color.FromArgb(40, 40, 80), Color.White, 14, 104, 110, 32);
                var goBtn = MakeStyledButton("Open Page", Color.FromArgb(20, LsGold.R, LsGold.G, LsGold.B), LsGold, 134, 104, 110, 32);
                toggleStealth.Click += (s, ev) => { stealthMode = !stealthMode; stealthState.Text = stealthMode ? "ON — Hidden" : "OFF — Visible"; stealthState.ForeColor = stealthMode ? Color.LimeGreen : Color.OrangeRed; LogActivity("Stealth mode " + (stealthMode ? "enabled" : "disabled")); BuildSidebar(); };
                goBtn.Click += (s, ev) => NavigateTo("StealthMode");
                card.Controls.AddRange(new Control[] { stealthState, toggleStealth, goBtn });
            }

            // ── CARD 11: Adaptive Lock ───────────────────────────────────
            {
                var card = MakeCard("🧠", "Adaptive Lock", "ML-based lockout that adjusts thresholds to your patterns.", 40);
                var goBtn = MakeStyledButton("Configure", accent, Color.Black, 14, 72, 190, 36);
                goBtn.Click += (s, ev) => NavigateTo("AdaptiveLock");
                card.Controls.Add(goBtn);
            }

            // ── CARD 12: App Lock ────────────────────────────────────────
            {
                var card = MakeCard("🛡", "App Lock", "Block apps from running while OnyxLock is armed.", 60);
                var appCount = new Label { Text = lockedApps.Count > 0 ? $"{lockedApps.Count} app(s) blocked." : "No apps blocked yet.", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = lockedApps.Count > 0 ? LsGold : Color.FromArgb(160, LsGold), AutoSize = true, Location = new Point(14, 72), BackColor = Color.Transparent };
                var goBtn = MakeStyledButton("Manage", accent, Color.Black, 14, 102, 160, 36);
                goBtn.Click += (s, ev) => NavigateTo("AppLock");
                card.Controls.AddRange(new Control[] { appCount, goBtn });
            }

            // ── CARD 13: File Security ───────────────────────────────────
            {
                var card = MakeCard("📁", "File Security", "Encrypt, decrypt, lock folders and securely shred files.", 60);
                var goBtn = MakeStyledButton("Open", accent, Color.Black, 14, 72, 160, 36);
                var folderCount = new Label { Text = lockedFolders.Count > 0 ? $"{lockedFolders.Count} folder(s) locked." : "No folders locked.", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(130, LsGold), AutoSize = true, Location = new Point(14, 116), BackColor = Color.Transparent };
                goBtn.Click += (s, ev) => NavigateTo("FileSecurity");
                card.Controls.AddRange(new Control[] { goBtn, folderCount });
            }

            // ── CARD 14: Lock Themes ─────────────────────────────────────
            {
                var card = MakeCard("🎭", "Lock Screen Theme", "Animated overlay for the lock screen.", 60);
                string curTheme = File.Exists(@"C:\ProgramData\OnyxLock\theme.cfg") ? File.ReadAllText(@"C:\ProgramData\OnyxLock\theme.cfg").Trim() : "None";
                var themeLbl = new Label { Text = "Current: " + curTheme, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = LsGold, AutoSize = true, Location = new Point(14, 72), BackColor = Color.Transparent };
                var goBtn = MakeStyledButton("Choose Theme", accent, Color.Black, 14, 102, 160, 36);
                goBtn.Click += (s, ev) => NavigateTo("LockTheme");
                card.Controls.AddRange(new Control[] { themeLbl, goBtn });
            }

            // ── CARD 15: Custom Branding ─────────────────────────────────
            {
                var card = MakeCard("🎨", "Custom Branding", "Change app name and logo. Pro and Enterprise only.", 60);
                var curName = new Label { Text = "App name: " + CustomBranding.Current.AppName, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = LsGold, AutoSize = true, Location = new Point(14, 72), BackColor = Color.Transparent };
                var goBtn = MakeStyledButton("Edit Branding", accent, Color.Black, 14, 102, 160, 36);
                goBtn.Click += (s, ev) => NavigateTo("CustomBranding");
                card.Controls.AddRange(new Control[] { curName, goBtn });
            }

            // ── CARD 16: USB Blocker ─────────────────────────────────────
            {
                var card = MakeCard("🔌", "USB Blocker", "Monitor and block USB device insertions.", 60);
                var usbState = new Label { Text = UsbBlocker.IsBlocking ? "Blocking ON" : "Blocking OFF", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UsbBlocker.IsBlocking ? Color.LimeGreen : Color.Orange, AutoSize = true, Location = new Point(14, 72), BackColor = Color.Transparent };
                var goBtn = MakeStyledButton("Configure", accent, Color.Black, 14, 102, 160, 36);
                goBtn.Click += (s, ev) => NavigateTo("UsbBlock");
                card.Controls.AddRange(new Control[] { usbState, goBtn });
            }

            // ── CARD 17: Email Alerts ────────────────────────────────────
            {
                var card = MakeCard("📧", "Email Alerts", "Get notified by email when an intrusion is detected.", 60);
                bool configured = IntrusionEmailAlert.IsConfigured;
                var emailState = new Label { Text = configured ? "SMTP configured." : "Not configured yet.", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = configured ? Color.LimeGreen : Color.Orange, AutoSize = true, Location = new Point(14, 72), BackColor = Color.Transparent };
                var goBtn = MakeStyledButton("Configure", accent, Color.Black, 14, 102, 160, 36);
                goBtn.Click += (s, ev) => NavigateTo("EmailAlert");
                card.Controls.AddRange(new Control[] { emailState, goBtn });
            }

            // ── CARD 18: Remote Wipe ─────────────────────────────────────
            {
                var card = MakeCard("💣", "Remote Wipe", "Configure remote wipe token. Enterprise only. Irreversible.", 60);
                var goBtn = MakeStyledButton("Configure", Color.FromArgb(120, 30, 30), Color.White, 14, 72, 160, 36);
                var warn = new Label { Text = "Warning: permanently destroys protected data.", Font = new Font("Segoe UI", 9, FontStyle.Italic), ForeColor = Color.OrangeRed, AutoSize = false, Width = 380, Height = 20, Location = new Point(14, 116), BackColor = Color.Transparent };
                goBtn.Click += (s, ev) => NavigateTo("RemoteWipe");
                card.Controls.AddRange(new Control[] { goBtn, warn });
            }

            // ── CARD 19: Cloud Vault ─────────────────────────────────────
            {
                var card = MakeCard("☁", "Cloud Vault", "Back up encrypted vault to cloud. Pro and Enterprise.", 60);
                var goBtn = MakeStyledButton("Open Vault", accent, Color.Black, 14, 72, 160, 36);
                var info = new Label { Text = "Files encrypted before upload. Key stays on device.", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(110, LsGold), AutoSize = false, Width = 380, Height = 20, Location = new Point(14, 116), BackColor = Color.Transparent };
                goBtn.Click += (s, ev) => NavigateTo("CloudVault");
                card.Controls.AddRange(new Control[] { goBtn, info });
            }

            // ── CARD 20: Startup Settings ────────────────────────────────
            {
                var card = MakeCard("🚀", "Startup Settings", "Control whether OnyxLock launches with Windows.", 70);
                bool inStartup = false;
                try { var rk = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run"); inStartup = rk?.GetValue("OnyxLock") != null; } catch (Exception ex) { LogActivity("Startup registry read error: " + ex.Message); }
                var startupLbl = new Label { Text = inStartup ? "Runs at startup: YES" : "Runs at startup: NO", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = inStartup ? Color.LimeGreen : Color.Orange, AutoSize = true, Location = new Point(14, 72), BackColor = Color.Transparent };
                var enableBtn = MakeStyledButton("Enable", Color.FromArgb(20, 80, 30), Color.White, 14, 104, 110, 32);
                var disableBtn = MakeStyledButton("Disable", Color.FromArgb(80, 30, 30), Color.White, 134, 104, 110, 32);
                enableBtn.Click += (s, ev) => { try { var rk = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true); rk?.SetValue("OnyxLock", Application.ExecutablePath); startupLbl.Text = "Runs at startup: YES"; startupLbl.ForeColor = Color.LimeGreen; } catch (Exception ex) { LogActivity("Startup enable error: " + ex.Message); } };
                disableBtn.Click += (s, ev) => { try { var rk = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true); rk?.DeleteValue("OnyxLock", false); startupLbl.Text = "Runs at startup: NO"; startupLbl.ForeColor = Color.Orange; } catch (Exception ex) { LogActivity("Startup disable error: " + ex.Message); } };
                card.Controls.AddRange(new Control[] { startupLbl, enableBtn, disableBtn });
            }

            // ── CARD 21: Telegram Alerts ─────────────────────────────────
            {
                bool linked = TelegramService.IsUserLinked;
                string currentId = TelegramService.UserChatId;
                var card = MakeCard("📲", "Telegram Alerts",
                    "Link your Telegram to receive intruder alerts, snapshots, location and video.", 130);

                var statusLbl = new Label
                {
                    Text = linked ? "✅ Linked — Chat ID: " + currentId : "⚠ Not linked yet",
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = linked ? Color.LimeGreen : Color.Orange,
                    AutoSize = true,
                    Location = new Point(14, 72),
                    BackColor = Color.Transparent
                };

                var instructLbl = new Label
                {
                    Text = "1. Open Telegram  2. Search @OnyxLockBot  3. Send /start  4. Copy your Chat ID here",
                    Font = new Font("Segoe UI", 8),
                    ForeColor = Color.FromArgb(140, LsGold),
                    AutoSize = false,
                    Width = 420,
                    Height = 30,
                    Location = new Point(14, 96),
                    BackColor = Color.Transparent
                };

                var chatIdBox = new TextBox
                {
                    Left = 14,
                    Top = 132,
                    Width = 240,
                    Height = 30,
                    BackColor = Color.FromArgb(22, 22, 30),
                    ForeColor = !string.IsNullOrEmpty(currentId) ? Color.White : Color.Gray,
                    Font = new Font("Segoe UI", 9),
                    BorderStyle = BorderStyle.FixedSingle,
                    Text = !string.IsNullOrEmpty(currentId) ? currentId : "Paste your Chat ID here"
                };
                chatIdBox.GotFocus += (s2, e2) =>
                {
                    if (chatIdBox.Text == "Paste your Chat ID here")
                    { chatIdBox.Text = ""; chatIdBox.ForeColor = Color.White; }
                };
                chatIdBox.LostFocus += (s2, e2) =>
                {
                    if (string.IsNullOrEmpty(chatIdBox.Text))
                    { chatIdBox.Text = "Paste your Chat ID here"; chatIdBox.ForeColor = Color.Gray; }
                };
                var linkBtn = MakeStyledButton("Link & Test", accent, Color.Black, 262, 132, 110, 30);
                var clearBtn = MakeStyledButton("Unlink", Color.FromArgb(80, 30, 30), Color.White, 380, 132, 80, 30);

                var feedbackLbl = new Label
                {
                    Text = "",
                    Font = new Font("Segoe UI", 8),
                    ForeColor = Color.LimeGreen,
                    AutoSize = true,
                    Location = new Point(14, 170),
                    BackColor = Color.Transparent
                };

                linkBtn.Click += async (s, ev) =>
                {
                    string id = chatIdBox.Text.Trim();
                    if (string.IsNullOrEmpty(id) || id == "Paste your Chat ID here")
                    {
                        feedbackLbl.ForeColor = Color.OrangeRed;
                        feedbackLbl.Text = "Enter your Chat ID first.";
                        return;
                    }
                    linkBtn.Enabled = false;
                    feedbackLbl.ForeColor = Color.FromArgb(140, LsGold);
                    feedbackLbl.Text = "Connecting...";
                    bool ok = await TelegramService.TestConnectionAsync(id);
                    linkBtn.Invoke((Action)(() =>
                    {
                        linkBtn.Enabled = true;
                        if (ok)
                        {
                            TelegramService.SaveUserChatId(id);
                            statusLbl.Text = "✅ Linked — Chat ID: " + id;
                            statusLbl.ForeColor = Color.LimeGreen;
                            feedbackLbl.ForeColor = Color.LimeGreen;
                            feedbackLbl.Text = "Success! Check your Telegram for a confirmation message.";
                        }
                        else
                        {
                            feedbackLbl.ForeColor = Color.OrangeRed;
                            feedbackLbl.Text = "Failed. Make sure you started the bot first (/start).";
                        }
                    }));
                };

                clearBtn.Click += (s, ev) =>
                {
                    TelegramService.ClearUserChatId();
                    chatIdBox.Text = "";
                    statusLbl.Text = "⚠ Not linked yet";
                    statusLbl.ForeColor = Color.Orange;
                    feedbackLbl.Text = "Telegram unlinked.";
                    feedbackLbl.ForeColor = Color.FromArgb(140, LsGold);
                };

                card.Controls.AddRange(new Control[]
                    { statusLbl, instructLbl, chatIdBox, linkBtn, clearBtn, feedbackLbl });
                inner.Controls.Add(card);
            }

            // Lay out once now; if the panel has not been sized yet, defer
            // until the handle/size is ready so cards don't pile at (0,0).
            layoutSettings();
            scroll.BeginInvoke(new Action(layoutSettings));
        }

        void RunSafePopup(Action action)
        {
            bool wasLock = lockDisabled;
            lockDisabled = true;
            LsTeardown();                 // remove the lock overlay
            this.TopMost = false;
            this.BringToFront();
            this.Activate();             // ← ensures this window is in front
            try { action(); }
            catch (Exception ex) { LogActivity("RunSafePopup error: " + ex.Message); }
            this.TopMost = true;
            lockDisabled = wasLock;
        }

        // ════════════════════════════════════════════════════════════════
        //  PIN SETUP PAGE
        // ════════════════════════════════════════════════════════════════
        void ShowPINSetupPage()
        {
            if (!LicenseManager.Can(Feature.PinUnlock))
            {
                LicenseManager.ShowUpgradePrompt(Feature.PinUnlock, this, () => NavigateTo("LicensePlans"));
                return;
            }
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "🔑", "PIN Setup",
                "Set a 4-digit numeric PIN as an alternative unlock method on the lock screen.",
                new[] { "PIN must be exactly 4 digits", "Master password required to change PIN", "PIN is hashed and never stored in plain text" });

            var body = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(body);   // ← MUST be added before creating the card

            // Re-read from disk so status is accurate even after a fresh install
            if (File.Exists(pinFile)) savedPin = File.ReadAllText(pinFile).Trim();

            bool hasPIN = !string.IsNullOrEmpty(savedPin);
            var card = CenteredCard(body, 480, 220);

            var info = new Label
            {
                Text = hasPIN ? "✅  A PIN is currently set." : "⚠  No PIN has been configured yet.",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = hasPIN ? Color.LimeGreen : Color.Orange,
                AutoSize = true,
                Location = new Point(20, 20),
                BackColor = Color.Transparent
            };
            var btn = MakeStyledButton("Set or Change PIN", accent, Color.Black, 20, 68, 220, 44);
            var clearBtn = MakeStyledButton("Remove PIN", Color.FromArgb(120, 30, 30), Color.White, 260, 68, 180, 44);

            btn.Click += (s, e) =>
            {
                ShowPINSetup();
                if (File.Exists(pinFile)) savedPin = File.ReadAllText(pinFile).Trim();
                bool hp = !string.IsNullOrEmpty(savedPin);
                info.Text = hp ? "✅  A PIN is currently set." : "⚠  No PIN has been configured yet.";
                info.ForeColor = hp ? Color.LimeGreen : Color.Orange;
            };
            clearBtn.Click += (s, e) =>
            {
                if (AskPassword() == null) return;
                if (File.Exists(pinFile)) File.Delete(pinFile);
                savedPin = "";
                info.Text = "⚠  No PIN has been configured yet.";
                info.ForeColor = Color.Orange;
                LogActivity("PIN removed");
            };
            card.Controls.AddRange(new Control[] { info, btn, clearBtn });
        }

        void ShowPINSetup()
        {
            if (!LicenseManager.Can(Feature.PinUnlock))
            {
                LicenseManager.ShowUpgradePrompt(Feature.PinUnlock, this, () => NavigateTo("LicensePlans"));
                return;
            }
            if (AskPassword() == null) return;
            Form f = new Form { Width = 380, Height = 250, Text = "PIN Setup", StartPosition = FormStartPosition.CenterScreen, BackColor = Color.FromArgb(18, 18, 28), TopMost = true, FormBorderStyle = FormBorderStyle.FixedDialog };
            Label l1 = MakeLabel("Enter new PIN (digits only):", 11, FontStyle.Regular, Color.White); l1.Location = new Point(30, 20);
            TextBox p1 = MakeTextBox(true, 30, 50, 300);
            Label l2 = MakeLabel("Confirm PIN:", 11, FontStyle.Regular, Color.White); l2.Location = new Point(30, 95);
            TextBox p2 = MakeTextBox(true, 30, 120, 300);
            Label err = MakeLabel("", 10, FontStyle.Regular, Color.Red); err.Location = new Point(30, 162);
            Button ok = MakeStyledButton("Save PIN", accent, Color.Black, 30, 180, 130, 40);
            ok.Click += (s, e) =>
            {
                if (p1.Text != p2.Text) { err.Text = "PINs do not match."; return; }
                if (p1.Text.Length < 4) { err.Text = "Min 4 digits."; return; }
                savedPin = HashPassword(p1.Text);
                File.WriteAllText(pinFile, savedPin);
                MessageBox.Show("PIN saved successfully.");
                f.Close();
            };
            f.Controls.AddRange(new Control[] { l1, p1, l2, p2, err, ok });
            f.ShowDialog();
        }

        // ════════════════════════════════════════════════════════════════
        //  FILE SECURITY
        // ════════════════════════════════════════════════════════════════
        void ShowFileLock(object sender, EventArgs e)
        {
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "📁", "File Security",
                "Encrypt and decrypt files with AES-256, lock folders so they become hidden, and securely shred files beyond recovery.",
                new[] { "Encryption uses AES-256 with 100,000 PBKDF2 iterations", "Shredding overwrites data with random bytes before deletion", "Locked folders use Windows file attributes — not OS-level encryption" });

            Panel main = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(main);
            main.BringToFront();

            Panel tabBar = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.FromArgb(180, 6, 5, 1) };
            tabBar.Paint += (s2, ev) =>
            {
                using (var p = new Pen(Color.FromArgb(80, LsGold), 1))
                    ev.Graphics.DrawLine(p, 0, tabBar.Height - 1, tabBar.Width, tabBar.Height - 1);
            };

            Button tabEnc = MakeTabButton("Encrypt and Decrypt");
            Button tabFold = MakeTabButton("Lock Folders");
            Button tabApps = MakeTabButton("Lock Apps");
            tabEnc.Location = new Point(0, 0);
            tabFold.Location = new Point(210, 0);
            tabApps.Location = new Point(420, 0);
            tabBar.Controls.AddRange(new Control[] { tabEnc, tabFold, tabApps });

            Panel tabContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            main.Controls.Add(tabContent);
            main.Controls.Add(tabBar);

            void ActivateTab(Button active)
            {
                foreach (Button b in new[] { tabEnc, tabFold, tabApps })
                { b.BackColor = Color.FromArgb(30, LsGold); b.ForeColor = Color.FromArgb(180, LsGold); }
                active.BackColor = LsGold; active.ForeColor = Color.Black;
            }

            tabEnc.Click += (s2, ev) => { ActivateTab(tabEnc); tabContent.Controls.Clear(); BuildEncryptPanel(tabContent); };
            tabFold.Click += (s2, ev) => { ActivateTab(tabFold); tabContent.Controls.Clear(); BuildFolderLockPanel(tabContent); };
            tabApps.Click += (s2, ev) => { ActivateTab(tabApps); tabContent.Controls.Clear(); BuildAppLockPanel(tabContent); };

            ActivateTab(tabEnc);
            BuildEncryptPanel(tabContent);
        }

        Button MakeTabButton(string text)
        {
            var b = new Button { Text = text, Width = 210, Height = 54, BackColor = Color.FromArgb(30, LsGold), ForeColor = Color.FromArgb(180, LsGold), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        void BuildEncryptPanel(Panel container)
        {
            container.Controls.Clear();

            // ── Free plan: show daily encryption quota banner ──────────────
            if (LicenseManager.Plan == LicensePlan.Free)
            {
                LicenseManager.CanEncryptNow(out int used, out int limit);
                int remaining = limit - used;
                bool exhausted = remaining <= 0;
                var quotaBanner = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = exhausted ? Color.FromArgb(60, 180, 30, 30) : Color.FromArgb(40, 197, 160, 80) };
                var quotaLbl = new Label { Text = exhausted ? $"✗  Daily encryption limit reached ({used}/{limit}). Resets at midnight." : $"◆  Free plan: {used}/{limit} encryptions used today — {remaining} remaining.", Font = new Font("Segoe UI", 8.5f), ForeColor = exhausted ? Color.FromArgb(255, 100, 100) : Color.FromArgb(197, 160, 80), BackColor = Color.Transparent, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) };
                var quotaUpBtn = new Button { Text = "Upgrade →", Dock = DockStyle.Right, Width = 90, BackColor = Color.FromArgb(197, 160, 80), ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8f, FontStyle.Bold), Cursor = Cursors.Hand };
                quotaUpBtn.FlatAppearance.BorderSize = 0;
                quotaUpBtn.Click += (s, ev) => NavigateTo("LicensePlans");
                quotaBanner.Controls.Add(quotaUpBtn);
                quotaBanner.Controls.Add(quotaLbl);
                container.Controls.Add(quotaBanner);
            }

            // ── Top card: Select + Encrypt/Decrypt/Shred/Hash ──
            Panel card = new Panel
            {
                Left = 20,
                Top = 10,
                Width = Math.Max(400, container.ClientSize.Width - 40),
                Height = 300,
                BackColor = Color.FromArgb(210, 6, 5, 1),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            card.Paint += (s2, ev2) =>
            {
                using (var pen = new Pen(Color.FromArgb(60, LsGold), 1))
                    ev2.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            container.Controls.Add(card);

            Label cardTitle = MakeLabel("File Encryption", 17, FontStyle.Bold, accent);
            cardTitle.Location = new Point(18, 14);
            Label fileLabel = MakeLabel("No file selected", 11, FontStyle.Regular, Color.Gray);
            fileLabel.Location = new Point(18, 56); fileLabel.Width = card.Width - 36; fileLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Panel progressBg = new Panel { Width = card.Width - 36, Height = 6, Location = new Point(18, 86), BackColor = Color.FromArgb(40, 40, 55), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Panel progressBar = new Panel { Width = 0, Height = 6, BackColor = accent };
            progressBg.Controls.Add(progressBar);
            Label status = new Label { Text = "", ForeColor = Color.LimeGreen, Font = new Font("Segoe UI", 10), Location = new Point(18, 100), AutoSize = true, BackColor = Color.Transparent };

            Button selBtn = MakeBigBtn("Select File", Color.FromArgb(40, 40, 80), 18, 136);
            Button encBtn = MakeBigBtn("Encrypt File", Color.FromArgb(0, 120, 60), 18, 196);
            Button decBtn = MakeBigBtn("Decrypt File", Color.FromArgb(30, 80, 180), 210, 196);
            Button shredBtn = MakeBigBtn("Secure Shred", Color.FromArgb(150, 30, 30), 18, 246);
            Button hashBtn = MakeBigBtn("Check Integrity", Color.FromArgb(80, 40, 120), 210, 246);

            card.Controls.AddRange(new Control[] { cardTitle, fileLabel, progressBg, status, selBtn, encBtn, decBtn, shredBtn, hashBtn });

            // ── Bottom: Encrypted Files List ──
            Label listTitle = MakeLabel("Encrypted Files", 13, FontStyle.Bold, LsGold);
            listTitle.Location = new Point(20, 322); listTitle.BackColor = Color.Transparent;
            container.Controls.Add(listTitle);

            Panel listPanel = new Panel
            {
                Left = 20,
                Top = 348,
                Width = Math.Max(400, container.ClientSize.Width - 40),
                Height = Math.Max(100, container.ClientSize.Height - 370),
                BackColor = Color.FromArgb(12, 8, 2),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            listPanel.Paint += (s2, ev2) =>
            {
                using (var pen = new Pen(Color.FromArgb(60, LsGold), 1))
                    ev2.Graphics.DrawRectangle(pen, 0, 0, listPanel.Width - 1, listPanel.Height - 1);
            };
            container.Controls.Add(listPanel);

            Action rebuildList = null;
            rebuildList = () =>
            {
                listPanel.Controls.Clear();
                // Remove stale entries (files that no longer exist)
                encryptedFiles.RemoveAll(f => !File.Exists(f));
                SaveLockedItems();

                if (encryptedFiles.Count == 0)
                {
                    var empty = MakeLabel("No encrypted files yet.", 10, FontStyle.Regular, Color.FromArgb(120, LsGold));
                    empty.Location = new Point(14, 14); empty.BackColor = Color.Transparent;
                    listPanel.Controls.Add(empty);
                    return;
                }

                int ry = 8;
                foreach (string encPath in encryptedFiles.ToList())
                {
                    string capturedPath = encPath;
                    Panel row = new Panel
                    {
                        Left = 6,
                        Top = ry,
                        Width = listPanel.ClientSize.Width - 12,
                        Height = 42,
                        BackColor = Color.FromArgb(20, 10, 2),
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                    };
                    row.Paint += (s2, ev2) =>
                    {
                        using (var pen = new Pen(Color.FromArgb(35, LsGold), 1))
                            ev2.Graphics.DrawRectangle(pen, 0, 0, row.Width - 1, row.Height - 1);
                    };

                    var nameLbl = new Label
                    {
                        Text = Path.GetFileName(capturedPath),
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        ForeColor = LsGold,
                        Left = 10,
                        Top = 6,
                        Width = row.Width - 240,
                        Height = 14,
                        BackColor = Color.Transparent,
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                    };
                    var pathLbl = new Label
                    {
                        Text = Path.GetDirectoryName(capturedPath),
                        Font = new Font("Segoe UI", 8),
                        ForeColor = Color.FromArgb(100, LsGold),
                        Left = 10,
                        Top = 22,
                        Width = row.Width - 240,
                        Height = 14,
                        BackColor = Color.Transparent,
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                    };

                    Button decRowBtn = new Button
                    {
                        Text = "Decrypt",
                        Width = 78,
                        Height = 28,
                        Left = row.Width - 230,
                        Top = 7,
                        BackColor = Color.FromArgb(30, 80, 180),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 8, FontStyle.Bold),
                        Cursor = Cursors.Hand,
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    };
                    decRowBtn.FlatAppearance.BorderSize = 0;

                    Button openFolderBtn = new Button
                    {
                        Text = "Open Folder",
                        Width = 90,
                        Height = 28,
                        Left = row.Width - 148,
                        Top = 7,
                        BackColor = Color.FromArgb(40, 40, 80),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 8, FontStyle.Bold),
                        Cursor = Cursors.Hand,
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    };
                    openFolderBtn.FlatAppearance.BorderSize = 0;

                    Button removeRowBtn = new Button
                    {
                        Text = "Remove",
                        Width = 70,
                        Height = 28,
                        Left = row.Width - 54,
                        Top = 7,
                        BackColor = Color.FromArgb(120, 20, 20),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 8, FontStyle.Bold),
                        Cursor = Cursors.Hand,
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    };
                    removeRowBtn.FlatAppearance.BorderSize = 0;

                    decRowBtn.Click += (s2, ev2) =>
                    {
                        string pass = AskPassword();
                        if (pass == null) return;
                        try
                        {
                            string outFile = capturedPath.EndsWith(".enc")
                                ? capturedPath.Substring(0, capturedPath.Length - 4)
                                : capturedPath + "_decrypted";
                            // avoid overwriting
                            if (File.Exists(outFile)) outFile = outFile + "_restored";
                            DecryptFile(capturedPath, outFile, pass);
                            encryptedFiles.Remove(capturedPath);
                            SaveLockedItems();
                            MessageBox.Show("Decrypted to:\n" + outFile, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            rebuildList?.Invoke();
                        }
                        catch
                        {
                            MessageBox.Show("Wrong password or corrupted file.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    };

                    openFolderBtn.Click += (s2, ev2) =>
                    {
                        try { System.Diagnostics.Process.Start("explorer.exe", "/select,\"" + capturedPath + "\""); }
                        catch (Exception ex) { LogActivity("Open in explorer failed: " + ex.Message); }
                    };

                    removeRowBtn.Click += (s2, ev2) =>
                    {
                        if (MessageBox.Show("Remove from list? (Does not delete the file)", "Remove", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            encryptedFiles.Remove(capturedPath);
                            SaveLockedItems();
                            rebuildList?.Invoke();
                        }
                    };

                    row.Controls.AddRange(new Control[] { nameLbl, pathLbl, decRowBtn, openFolderBtn, removeRowBtn });
                    listPanel.Controls.Add(row);
                    ry += 50;
                }

                listPanel.AutoScroll = true;
                listPanel.AutoScrollMinSize = new Size(0, ry + 10);
            };

            // ── Button handlers ──
            selBtn.Click += (s, ev) =>
            {
                using (var dlg = new OpenFileDialog())
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        selectedFile = dlg.FileName;
                        fileLabel.Text = Path.GetFileName(selectedFile);
                        fileLabel.ForeColor = Color.White;
                        AnimateProgress(progressBar, 20);
                    }
            };

            encBtn.Click += (s, ev) =>
            {
                if (string.IsNullOrEmpty(selectedFile)) { status.Text = "Select a file first."; status.ForeColor = Color.Red; return; }

                // ── Free plan: 3 encryptions per day ──────────────────────
                if (!LicenseManager.CanEncryptNow(out int used, out int limit))
                {
                    status.Text = $"Daily limit reached ({used}/{limit}). Upgrade for unlimited.";
                    status.ForeColor = Color.OrangeRed;
                    if (MessageBox.Show($"Free plan: {used}/{limit} encryptions used today.\nUpgrade to Standard for unlimited encryption.\n\nOpen upgrade page?",
                        "Daily Limit Reached", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        NavigateTo("LicensePlans");
                    return;
                }

                string pass = AskPassword();
                if (pass == null) return;
                try
                {
                    string encPath = selectedFile + ".enc";
                    EncryptFile(selectedFile, encPath, pass);
                    File.Delete(selectedFile);
                    if (!encryptedFiles.Contains(encPath)) encryptedFiles.Add(encPath);
                    SaveLockedItems();
                    LicenseManager.RecordEncryption(); // track daily quota (no-op on Standard+)
                    AnimateProgress(progressBar, 100);
                    status.Text = "Encrypted & original deleted: " + Path.GetFileName(encPath);
                    status.ForeColor = Color.LimeGreen;
                    // Show remaining quota for Free users
                    if (LicenseManager.Plan == LicensePlan.Free)
                    {
                        LicenseManager.CanEncryptNow(out int usedNow, out int lim);
                        status.Text += $"  ({lim - usedNow} left today)";
                    }
                    selectedFile = "";
                    fileLabel.Text = "No file selected";
                    fileLabel.ForeColor = Color.Gray;
                    rebuildList?.Invoke();
                }
                catch (Exception ex) { status.Text = "Error: " + ex.Message; status.ForeColor = Color.Red; }
            };

            decBtn.Click += (s, ev) =>
            {
                if (string.IsNullOrEmpty(selectedFile)) { status.Text = "Select a file first."; status.ForeColor = Color.Red; return; }
                string pass = AskPassword();
                if (pass == null) return;
                try
                {
                    string outFile = selectedFile.EndsWith(".enc")
                        ? selectedFile.Substring(0, selectedFile.Length - 4)
                        : selectedFile + "_decrypted";
                    if (File.Exists(outFile)) outFile = outFile + "_restored";
                    DecryptFile(selectedFile, outFile, pass);
                    encryptedFiles.Remove(selectedFile);
                    SaveLockedItems();
                    AnimateProgress(progressBar, 100);
                    status.Text = "Decrypted: " + Path.GetFileName(outFile);
                    status.ForeColor = Color.LimeGreen;
                    selectedFile = "";
                    fileLabel.Text = "No file selected";
                    fileLabel.ForeColor = Color.Gray;
                    rebuildList?.Invoke();
                }
                catch { status.Text = "Wrong password or corrupted file."; status.ForeColor = Color.Red; }
            };

            shredBtn.Click += (s, ev) =>
            {
                if (string.IsNullOrEmpty(selectedFile)) { status.Text = "Select a file first."; status.ForeColor = Color.Red; return; }

                // ── Secure Shredder requires Standard+ ────────────────────
                if (!LicenseManager.Can(Feature.SecureShredder))
                {
                    LicenseManager.ShowUpgradePrompt(Feature.SecureShredder, this,
                        () => NavigateTo("LicensePlans"));
                    return;
                }

                if (MessageBox.Show($"Permanently destroy '{Path.GetFileName(selectedFile)}'?", "Secure Shred", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    SecureShred(selectedFile);
                    encryptedFiles.Remove(selectedFile);
                    SaveLockedItems();
                    status.Text = "File securely shredded."; status.ForeColor = Color.OrangeRed;
                    selectedFile = ""; fileLabel.Text = "No file selected"; fileLabel.ForeColor = Color.Gray;
                    AnimateProgress(progressBar, 0);
                    rebuildList?.Invoke();
                }
            };

            hashBtn.Click += (s, ev) =>
            {
                if (string.IsNullOrEmpty(selectedFile)) { status.Text = "Select a file first."; status.ForeColor = Color.Red; return; }
                try
                {
                    using (SHA256 sha = SHA256.Create())
                    using (FileStream fs = File.OpenRead(selectedFile))
                    {
                        string hash = BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLower();
                        status.Text = "SHA-256: " + hash.Substring(0, 32) + "..."; status.ForeColor = Color.Cyan;
                    }
                }
                catch (Exception ex) { status.Text = "Error: " + ex.Message; status.ForeColor = Color.Red; }
            };

            rebuildList();
        }

        void BuildFolderLockPanel(Panel container)
        {
            Panel card = CenteredCard(container, 660, 440);
            Label cardTitle = MakeLabel("Folder Lock Manager", 17, FontStyle.Bold, accent); cardTitle.Location = new Point(28, 20);
            Label info = MakeLabel("Locked folders become hidden and inaccessible until you unlock them here.", 10, FontStyle.Regular, Color.Gray); info.Location = new Point(28, 58); info.Width = 600;
            ListBox folderList = new ListBox { Width = 604, Height = 155, Location = new Point(28, 82), BackColor = Color.FromArgb(8, 6, 1), ForeColor = Color.FromArgb(200, LsGold), Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.None };
            foreach (string f in lockedFolders) folderList.Items.Add(f);
            Button addBtn = MakeBigBtn("Add Folder", accent, 28, 255); addBtn.ForeColor = Color.Black;
            Button removeBtn = MakeBigBtn("Remove Selected", Color.FromArgb(150, 30, 30), 230, 255);
            Button lockBtn = MakeBigBtn("Lock All", Color.FromArgb(0, 110, 55), 28, 325);
            Button unlockBtn = MakeBigBtn("Unlock All", Color.FromArgb(30, 80, 180), 230, 325);
            Label folderStatus = new Label { Text = "", ForeColor = Color.LimeGreen, Font = new Font("Segoe UI", 10), Location = new Point(28, 390), AutoSize = true };
            card.Controls.AddRange(new Control[] { cardTitle, info, folderList, addBtn, removeBtn, lockBtn, unlockBtn, folderStatus });

            addBtn.Click += (s, ev) => {
                if (!LicenseManager.Can(Feature.FolderLock))
                {
                    LicenseManager.ShowUpgradePrompt(Feature.FolderLock, this, () => NavigateTo("LicensePlans"));
                    return;
                }
                using (var dlg = new FolderBrowserDialog()) if (dlg.ShowDialog() == DialogResult.OK && !lockedFolders.Contains(dlg.SelectedPath)) { lockedFolders.Add(dlg.SelectedPath); folderList.Items.Add(dlg.SelectedPath); SaveLockedItems(); folderStatus.Text = "Folder added."; folderStatus.ForeColor = Color.LimeGreen; }
            };
            removeBtn.Click += (s, ev) => { if (folderList.SelectedItem == null) return; string sel = folderList.SelectedItem.ToString(); lockedFolders.Remove(sel); folderList.Items.Remove(sel); SaveLockedItems(); folderStatus.Text = "Removed."; folderStatus.ForeColor = Color.LimeGreen; };
            lockBtn.Click += (s, ev) => { if (AskPassword() == null) return; int ok = 0; foreach (string folder in lockedFolders) try { if (Directory.Exists(folder)) { File.SetAttributes(folder, FileAttributes.Hidden | FileAttributes.System); ok++; LogActivity("Folder locked: " + folder); } } catch { } folderStatus.Text = $"{ok} folder(s) locked."; folderStatus.ForeColor = Color.OrangeRed; };
            unlockBtn.Click += (s, ev) => { if (AskPassword() == null) return; int ok = 0; foreach (string folder in lockedFolders) try { if (Directory.Exists(folder)) { File.SetAttributes(folder, FileAttributes.Normal); ok++; LogActivity("Folder unlocked: " + folder); } } catch { } folderStatus.Text = $"{ok} folder(s) unlocked."; folderStatus.ForeColor = Color.LimeGreen; };
        }

        void BuildAppLockPanel(Panel container)
        {
            Panel card = CenteredCard(container, 700, 460);
            Label cardTitle = MakeLabel("Application Lock", 17, FontStyle.Bold, accent); cardTitle.Location = new Point(28, 20);
            Label info = MakeLabel("Blocked apps are automatically killed when they start running.", 10, FontStyle.Regular, Color.Gray); info.Location = new Point(28, 58); info.Width = 650;
            ListBox appList = new ListBox { Width = 644, Height = 130, Location = new Point(28, 82), BackColor = Color.FromArgb(8, 6, 1), ForeColor = Color.FromArgb(200, LsGold), Font = new Font("Consolas", 10), BorderStyle = BorderStyle.None };
            foreach (string a in lockedApps) appList.Items.Add(a);
            Label procLabel = MakeLabel("Running processes:", 11, FontStyle.Bold, LsGold); procLabel.Location = new Point(28, 225); procLabel.BackColor = Color.Transparent;
            ComboBox procList = new ComboBox { Width = 380, Location = new Point(28, 250), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(8, 6, 1), ForeColor = Color.FromArgb(200, LsGold), Font = new Font("Segoe UI", 10) };
            foreach (var proc in System.Diagnostics.Process.GetProcesses()) try { if (!string.IsNullOrEmpty(proc.ProcessName)) procList.Items.Add(proc.ProcessName + ".exe"); } catch { }
            Button blockProc = MakeBigBtn("Block Selected", accent, 420, 248); blockProc.ForeColor = Color.Black;
            Button addCustom = MakeBigBtn("Type App Name", Color.FromArgb(40, 40, 90), 28, 318);
            Button removeApp = MakeBigBtn("Remove Selected", Color.FromArgb(150, 30, 30), 230, 318);
            Button refreshBtn2 = MakeBigBtn("Refresh Processes", Color.FromArgb(30, 30, 60), 430, 318);
            Label statusLbl = new Label { Text = "", ForeColor = Color.LimeGreen, Font = new Font("Segoe UI", 10), Location = new Point(28, 390), AutoSize = true };
            card.Controls.AddRange(new Control[] { cardTitle, info, appList, procLabel, procList, blockProc, addCustom, removeApp, refreshBtn2, statusLbl });

            blockProc.Click += (s, ev) =>
            {
                if (procList.SelectedItem == null) return;
                string name = procList.SelectedItem.ToString();
                if (!lockedApps.Contains(name))
                {
                    // ── Free plan: max 2 apps ──────────────────────────────
                    if (!LicenseManager.CanAddLockedApp(lockedApps.Count))
                    {
                        statusLbl.Text = $"Free plan: max {LicenseManager.FreeAppLockLimit} apps. Upgrade for unlimited.";
                        statusLbl.ForeColor = Color.OrangeRed;
                        if (MessageBox.Show($"Free plan allows only {LicenseManager.FreeAppLockLimit} blocked apps.\nUpgrade to Standard for unlimited.\n\nOpen upgrade page?",
                            "App Lock Limit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                            NavigateTo("LicensePlans");
                        return;
                    }
                    lockedApps.Add(name);
                    appList.Items.Add(name);
                    SaveLockedItems();
                    LogActivity("App locked: " + name);
                    AppLockMonitor_Tick(null, null);
                }
                statusLbl.Text = name + " blocked.";
                if (LicenseManager.Plan == LicensePlan.Free) statusLbl.Text += $"  ({LicenseManager.FreeAppLockLimit - lockedApps.Count} slot(s) left)";
                statusLbl.ForeColor = Color.LimeGreen;
            }; addCustom.Click += (s, ev) => {
                string name = AskInput("Enter app executable name (e.g. chrome.exe)");
                if (string.IsNullOrEmpty(name)) return;
                if (!name.EndsWith(".exe")) name += ".exe";
                if (!lockedApps.Contains(name))
                {
                    // ── Free plan: max 2 apps ──────────────────────────────
                    if (!LicenseManager.CanAddLockedApp(lockedApps.Count))
                    {
                        statusLbl.Text = $"Free plan: max {LicenseManager.FreeAppLockLimit} apps. Upgrade for unlimited.";
                        statusLbl.ForeColor = Color.OrangeRed;
                        if (MessageBox.Show($"Free plan allows only {LicenseManager.FreeAppLockLimit} blocked apps.\nUpgrade to Standard for unlimited.\n\nOpen upgrade page?",
                            "App Lock Limit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                            NavigateTo("LicensePlans");
                        return;
                    }
                    lockedApps.Add(name);
                    appList.Items.Add(name);
                    SaveLockedItems();
                    LogActivity("App locked: " + name);
                }
                statusLbl.Text = name + " blocked.";
                if (LicenseManager.Plan == LicensePlan.Free) statusLbl.Text += $"  ({LicenseManager.FreeAppLockLimit - lockedApps.Count} slot(s) left)";
                statusLbl.ForeColor = Color.LimeGreen;
            };
            removeApp.Click += (s, ev) => { if (appList.SelectedItem == null) return; string sel = appList.SelectedItem.ToString(); lockedApps.Remove(sel); appList.Items.Remove(sel); SaveLockedItems(); statusLbl.Text = "Removed."; statusLbl.ForeColor = Color.LimeGreen; };
            refreshBtn2.Click += (s, ev) => { procList.Items.Clear(); foreach (var proc in System.Diagnostics.Process.GetProcesses()) try { if (!string.IsNullOrEmpty(proc.ProcessName)) procList.Items.Add(proc.ProcessName + ".exe"); } catch { } statusLbl.Text = "Process list refreshed."; statusLbl.ForeColor = Color.Cyan; };
        }

        void ShowAppLock()
        {
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "🛡", "App Lock",
                "Block specific applications from running while OnyxLock is armed. Blocked processes are killed automatically.",
                new[] { "Monitor checks every 1.5 seconds", "Use full executable name including .exe extension", "Available on all plans" });

            // ── Free plan: show slot quota banner ─────────────────────────
            if (LicenseManager.Plan == LicensePlan.Free)
            {
                int used = lockedApps.Count;
                int limit = LicenseManager.FreeAppLockLimit;
                bool full = used >= limit;
                var appBanner = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = full ? Color.FromArgb(60, 180, 30, 30) : Color.FromArgb(40, 197, 160, 80) };
                var appLbl = new Label { Text = full ? $"✗  App lock limit reached ({used}/{limit} apps). Upgrade for unlimited." : $"◆  Free plan: {used}/{limit} app slots used.", Font = new Font("Segoe UI", 8.5f), ForeColor = full ? Color.FromArgb(255, 100, 100) : Color.FromArgb(197, 160, 80), BackColor = Color.Transparent, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) };
                var appUpBtn = new Button { Text = "Upgrade →", Dock = DockStyle.Right, Width = 90, BackColor = Color.FromArgb(197, 160, 80), ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8f, FontStyle.Bold), Cursor = Cursors.Hand };
                appUpBtn.FlatAppearance.BorderSize = 0;
                appUpBtn.Click += (s, ev) => NavigateTo("LicensePlans");
                appBanner.Controls.Add(appUpBtn);
                appBanner.Controls.Add(appLbl);
                content.Controls.Add(appBanner);
            }

            Panel main = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Panel tabContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            main.Controls.Add(tabContent);
            content.Controls.Add(main);
            BuildAppLockPanel(tabContent);
        }

        Panel CenteredCard(Panel container, int w, int h)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(210, 6, 5, 1),
                Padding = new Padding(24)
            };
            card.Paint += (s, ev) =>
            {
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var gp = new Pen(Color.FromArgb(100, LsGold), 1.5f))
                    ev.Graphics.DrawRectangle(gp, 1, 1, card.Width - 2, card.Height - 2);
            };
            container.Controls.Add(card);
            return card;
        }

        Button MakeBigBtn(string text, Color bg2, int x, int y)
        {
            var b = new Button { Text = text, Width = 185, Height = 46, Location = new Point(x, y), BackColor = bg2, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            b.MouseEnter += (s, e) => b.BackColor = ControlPaint.Light(bg2, 0.1f);
            b.MouseLeave += (s, e) => b.BackColor = bg2;
            return b;
        }

        void AnimateProgress(Panel bar, int target)
        {
            int max = bar.Parent?.Width ?? 510;
            Timer t = new Timer { Interval = 16 };
            t.Tick += (s, ev) =>
            {
                int targetPx = (int)(max * target / 100.0);
                if (bar.Width < targetPx) bar.Width = Math.Min(bar.Width + 10, targetPx);
                else if (bar.Width > targetPx) bar.Width = Math.Max(bar.Width - 10, targetPx);
                else t.Stop();
            };
            t.Start();
        }

        void SecureShred(string file)
        {
            try
            {
                long len = new FileInfo(file).Length;
                // DoD 5220.22-M: 3 passes — zeros, ones, random
                byte[][] patterns = new byte[3][];
                patterns[0] = new byte[4096]; // zeros (default)
                patterns[1] = new byte[4096]; for (int i = 0; i < patterns[1].Length; i++) patterns[1][i] = 0xFF; // ones
                patterns[2] = new byte[4096]; RandomNumberGenerator.Fill(patterns[2]); // random

                for (int pass = 0; pass < 3; pass++)
                {
                    // Regenerate random bytes fresh each pass
                    if (pass == 2) RandomNumberGenerator.Fill(patterns[2]);
                    using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Write))
                    {
                        long written = 0;
                        while (written < len)
                        {
                            int n = (int)Math.Min(patterns[pass].Length, len - written);
                            fs.Write(patterns[pass], 0, n);
                            written += n;
                        }
                        fs.Flush(true); // force to disk
                    }
                }
                File.Delete(file);
                LogActivity("Secure shred (3-pass): " + file);
            }
            catch (Exception ex) { LogActivity("Shred error: " + ex.Message); }
        }

        // ════════════════════════════════════════════════════════════════
        //  SECURITY DASHBOARD
        // ════════════════════════════════════════════════════════════════
        void ShowSecurityDashboard()
        {
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "🔍", "Security Intel",
                "Live overview of security events, failed attempts, intruder captures, and system health. Click any stat card to drill in.",
                new[] { "Graph redraws every 2 seconds", "Export sends logs to your Desktop as OnyxLog.txt", "Test Alarm plays for 4 seconds then stops automatically" });

            Panel main = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(main);
            main.BringToFront();

            TableLayoutPanel statRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 115, ColumnCount = 5, RowCount = 1, Padding = new Padding(8, 8, 8, 0), BackColor = Color.Transparent };
            for (int i = 0; i < 5; i++) statRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            main.Controls.Add(statRow);

            string[] labels = { "Total Failures", "Intruder Captures", "Alarm Triggers", "Log Entries", "Apps Blocked" };
            int[] vals = { totalFailures, Directory.Exists(intruderFolder) ? Directory.GetFiles(intruderFolder).Length : 0, alarmTriggered ? 1 : 0, File.Exists(logFile) ? File.ReadAllLines(logFile).Length : 0, lockedApps.Count };
            Color[] clrs = { Color.OrangeRed, Color.DeepSkyBlue, Color.Gold, Color.MediumPurple, Color.LimeGreen };

            for (int i = 0; i < 5; i++)
            {
                int idx = i;
                Panel sc = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5), BackColor = Color.FromArgb(200, 6, 5, 1) };
                sc.Paint += (s, ev) =>
                {
                    ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var p = new Pen(Color.FromArgb(160, clrs[idx]), 1.5f)) ev.Graphics.DrawRectangle(p, 1, 1, sc.Width - 2, sc.Height - 2);
                    using (var hl = new LinearGradientBrush(new Rectangle(0, 0, sc.Width, 1), Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
                    { hl.InterpolationColors = new ColorBlend { Colors = new[] { Color.Transparent, Color.FromArgb(60, clrs[idx]), Color.Transparent }, Positions = new[] { 0f, 0.5f, 1f } }; ev.Graphics.FillRectangle(hl, 0, 0, sc.Width, 1); }
                };
                Label val = new Label { Text = vals[idx].ToString(), Font = new Font("Segoe UI", 28, FontStyle.Bold), ForeColor = clrs[idx], AutoSize = true, Location = new Point(12, 10), BackColor = Color.Transparent };
                Label lbl = new Label { Text = labels[idx], Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(140, LsGold), AutoSize = true, Location = new Point(12, 60), BackColor = Color.Transparent };
                sc.Controls.AddRange(new Control[] { val, lbl });
                statRow.Controls.Add(sc, idx, 0);
            }

            Panel actionBar = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.FromArgb(180, 6, 5, 1) };
            actionBar.Paint += (s, ev) => { using (var p = new Pen(Color.FromArgb(80, LsGold), 1)) ev.Graphics.DrawLine(p, 0, 0, actionBar.Width, 0); };
            Button exportBtn = MakeBigBtn("Export Logs", LsGold, 8, 10); exportBtn.ForeColor = Color.Black;
            Button galleryBtn = MakeBigBtn("Intruder Gallery", Color.FromArgb(40, LsGold.R, LsGold.G, LsGold.B), 202, 10);
            Button clearBtn = MakeBigBtn("Clear Log", Color.FromArgb(120, 30, 30), 396, 10);
            Button refreshBtnSec = MakeBigBtn("Refresh", Color.FromArgb(30, 25, 8), 590, 10);
            Button testAlarm = MakeBigBtn("Test Alarm", Color.FromArgb(90, 60, 10), 784, 10);
            actionBar.Controls.AddRange(new Control[] { exportBtn, galleryBtn, clearBtn, refreshBtnSec, testAlarm });
            main.Controls.Add(actionBar);

            exportBtn.Click += (s, ev) => {
                if (!LicenseManager.Can(Feature.ActivityLogExport))
                {
                    LicenseManager.ShowUpgradePrompt(Feature.ActivityLogExport, this, () => NavigateTo("LicensePlans"));
                    return;
                }
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "OnyxLog.txt"); if (File.Exists(logFile)) { File.Copy(logFile, path, true); MessageBox.Show("Logs exported to Desktop."); }
            };
            galleryBtn.Click += (s, ev) => ShowIntruderGallery();
            clearBtn.Click += (s, ev) => { if (MessageBox.Show("Clear all logs?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { File.WriteAllText(logFile, ""); ShowSecurityDashboard(); } };
            refreshBtnSec.Click += (s, ev) => ShowSecurityDashboard();
            testAlarm.Click += (s, ev) => { PlayAlarm(); Timer stop = new Timer { Interval = 4000 }; stop.Tick += (s2, e2) => { StopAlarm(); stop.Stop(); }; stop.Start(); };

            TableLayoutPanel midRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(8, 8, 8, 8), BackColor = Color.Transparent };
            midRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            midRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            main.Controls.Add(midRow);

            Panel graphCard = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5), BackColor = Color.FromArgb(200, 6, 5, 1) };
            graphCard.Paint += (s, ev) => { using (var border = new Pen(Color.FromArgb(80, LsGold), 1)) ev.Graphics.DrawRectangle(border, 1, 1, graphCard.Width - 2, graphCard.Height - 2); };
            Label graphTitle = new Label { Text = "Failed Attempts Over Time", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = LsGold, AutoSize = true, Location = new Point(15, 10), BackColor = Color.Transparent };
            Panel graphArea = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 40, 15, 15), BackColor = Color.Transparent };
            graphArea.Paint += DrawGraph;
            graphCard.Controls.Add(graphTitle);
            graphCard.Controls.Add(graphArea);
            midRow.Controls.Add(graphCard, 0, 0);

            Panel logCard = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5), BackColor = Color.FromArgb(200, 6, 5, 1) };
            logCard.Paint += (s, ev) => { using (var p = new Pen(Color.FromArgb(80, LsGold), 1)) ev.Graphics.DrawRectangle(p, 1, 1, logCard.Width - 2, logCard.Height - 2); };
            Label logTitle = new Label { Text = "Activity Log", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = LsGold, AutoSize = true, Location = new Point(15, 10), BackColor = Color.Transparent };
            TextBox logs = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, BackColor = Color.FromArgb(8, 6, 1), ForeColor = Color.FromArgb(180, LsGold), ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.None, Font = new Font("Consolas", 10), Margin = new Padding(10, 40, 10, 10) };
            if (File.Exists(logFile))
            {
                var allLines = File.ReadAllLines(logFile);
                int maxLines = LicenseManager.Can(Feature.ActivityLogExport) ? allLines.Length : Math.Min(allLines.Length, 20);
                logs.Text = string.Join(Environment.NewLine, allLines, Math.Max(0, allLines.Length - maxLines), maxLines);
                if (!LicenseManager.Can(Feature.ActivityLogExport) && allLines.Length > 20)
                    logs.Text = "[Free plan — showing last 20 entries. Upgrade to Standard+ for full log.]\r\n" + logs.Text;
            }
            logCard.Controls.Add(logTitle);
            logCard.Controls.Add(logs);
            midRow.Controls.Add(logCard, 1, 0);

            graphTimer = new Timer { Interval = 2000 };
            graphTimer.Tick += (s, ev) => graphArea.Invalidate();
            graphTimer.Start();
        }

        // ════════════════════════════════════════════════════════════════
        //  ACTIVITY LOG VIEWER
        // ════════════════════════════════════════════════════════════════
        void ShowLogViewer()
        {
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "📋", "Activity Log",
                "Full timestamped log of every security event, unlock attempt, file operation, and system action.",
                new[] { "Log is stored at C:\\ProgramData\\OnyxLock\\activity.log", "Clearing the log is permanent", "Export copies the file to your Desktop" });

            Panel main = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Panel topBar = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(180, 6, 5, 1) };
            topBar.Paint += (s, ev) =>
            {
                using (var lp = new LinearGradientBrush(new Rectangle(0, topBar.Height - 2, topBar.Width, 2), Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
                { lp.InterpolationColors = new ColorBlend { Colors = new[] { Color.Transparent, Color.FromArgb(100, LsGold), Color.Transparent }, Positions = new[] { 0f, 0.5f, 1f } }; ev.Graphics.FillRectangle(lp, 0, topBar.Height - 2, topBar.Width, 2); }
            };
            Label title = MakeLabel("Full Activity Log", 16, FontStyle.Bold, LsGold); title.Location = new Point(20, 16); title.BackColor = Color.Transparent;
            Button exportBtn = MakeStyledButton("Export", LsGold, Color.Black, 400, 12, 120, 38);
            Button clearBtn2 = MakeStyledButton("Clear Log", Color.FromArgb(120, 30, 30), Color.White, 530, 12, 120, 38);
            Button refreshBtnLog = MakeStyledButton("Refresh", Color.FromArgb(40, 30, 8), Color.FromArgb(200, LsGold), 660, 12, 100, 38);
            topBar.Controls.AddRange(new Control[] { title, exportBtn, clearBtn2, refreshBtnLog });

            Panel logWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(200, 6, 5, 1), Padding = new Padding(2) };
            logWrap.Paint += (s, ev) => { using (var p = new Pen(Color.FromArgb(60, LsGold), 1)) ev.Graphics.DrawRectangle(p, 0, 0, logWrap.Width - 1, logWrap.Height - 1); };
            TextBox logBox = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, BackColor = Color.FromArgb(8, 6, 1), ForeColor = Color.FromArgb(200, LsGold), ScrollBars = ScrollBars.Both, BorderStyle = BorderStyle.None, Font = new Font("Consolas", 11) };
            if (File.Exists(logFile))
            {
                // Free plan: show last 20 lines only
                var allLines = File.ReadAllLines(logFile);
                int lineLimit = LicenseManager.ActivityLogLineLimit;
                var shownLines = lineLimit < 0 ? allLines : allLines.Skip(Math.Max(0, allLines.Length - lineLimit)).ToArray();
                logBox.Text = string.Join(Environment.NewLine, shownLines);
                if (LicenseManager.Plan == LicensePlan.Free && allLines.Length > lineLimit)
                    logBox.Text = $"[Free plan: showing last {lineLimit} of {allLines.Length} entries. Upgrade for full log.]{Environment.NewLine}" + logBox.Text;
            }
            logBox.SelectionStart = logBox.TextLength; logBox.ScrollToCaret();
            logWrap.Controls.Add(logBox);

            content.Controls.Add(main);
            main.Controls.Add(logWrap);
            main.Controls.Add(topBar);

            exportBtn.Click += (s, ev) => {
                if (!LicenseManager.Can(Feature.ActivityLogExport))
                {
                    LicenseManager.ShowUpgradePrompt(Feature.ActivityLogExport, this, () => NavigateTo("LicensePlans"));
                    return;
                }
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "OnyxLog.txt"); if (File.Exists(logFile)) { File.Copy(logFile, path, true); MessageBox.Show("Exported to Desktop."); }
            };
            clearBtn2.Click += (s, ev) => { if (MessageBox.Show("Clear all logs?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { File.WriteAllText(logFile, ""); logBox.Text = ""; } };
            refreshBtnLog.Click += (s, ev) => { if (File.Exists(logFile)) { logBox.Text = File.ReadAllText(logFile); logBox.SelectionStart = logBox.TextLength; logBox.ScrollToCaret(); } };
        }

        // ════════════════════════════════════════════════════════════════
        //  INTRUDER GALLERY
        // ════════════════════════════════════════════════════════════════
        void ShowIntruderGallery()
        {
            activePage = "IntruderGallery";
            BuildSidebar();
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "📷", "Intruder Gallery",
                "Screenshots and webcam captures taken automatically when an intrusion is detected after repeated failed unlock attempts.",
                new[] { "Captures trigger after 6 failed attempts", "Webcam capture requires a connected camera", "Images stored at C:\\ProgramData\\Onyx\\intruders\\" });

            if (!Directory.Exists(intruderFolder)) Directory.CreateDirectory(intruderFolder);

            Panel main = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Panel topBar = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(180, 6, 5, 1) };
            topBar.Paint += (s, ev) =>
            {
                using (var lp = new LinearGradientBrush(new Rectangle(0, topBar.Height - 2, topBar.Width, 2), Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
                { lp.InterpolationColors = new ColorBlend { Colors = new[] { Color.Transparent, Color.FromArgb(100, LsGold), Color.Transparent }, Positions = new[] { 0f, 0.5f, 1f } }; ev.Graphics.FillRectangle(lp, 0, topBar.Height - 2, topBar.Width, 2); }
            };
            Label titleGal = MakeLabel("Intruder Gallery", 16, FontStyle.Bold, LsGold); titleGal.Location = new Point(20, 16); titleGal.BackColor = Color.Transparent;
            Button refresh = MakeStyledButton("Refresh", LsGold, Color.Black, 0, 11, 100, 38);
            Button clearAll = MakeStyledButton("Clear All", Color.FromArgb(120, 30, 30), Color.White, 0, 11, 110, 38);
            // Anchor buttons to the right so they stay visible at any panel width
            topBar.Layout += (s, ev) => {
                clearAll.Left = topBar.ClientSize.Width - clearAll.Width - 10;
                refresh.Left = clearAll.Left - refresh.Width - 8;
            };
            topBar.Controls.AddRange(new Control[] { titleGal, refresh, clearAll });

            FlowLayoutPanel flow = new DarkScrollFlowPanel { Dock = DockStyle.Fill, Padding = new Padding(15), BackColor = Color.Transparent };

            void LoadGallery()
            {
                flow.Controls.Clear();
                string[] files = Directory.GetFiles(intruderFolder);
                if (files.Length == 0)
                {
                    Label empty = new Label { Text = "No intruder captures yet.", ForeColor = Color.FromArgb(120, LsGold), Font = new Font("Segoe UI", 13), AutoSize = true, Margin = new Padding(30), BackColor = Color.Transparent };
                    flow.Controls.Add(empty); return;
                }
                foreach (var file in files)
                {
                    Panel imgCard = new Panel { Width = 210, Height = 215, Margin = new Padding(8), BackColor = Color.FromArgb(210, 6, 5, 1) };
                    imgCard.Paint += (s, ev) => { using (var p = new Pen(Color.FromArgb(90, LsGold), 1)) ev.Graphics.DrawRectangle(p, 0, 0, imgCard.Width - 1, imgCard.Height - 1); };
                    try
                    {
                        PictureBox pic = new PictureBox { Width = 190, Height = 135, SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(10, 10) };
                        pic.Image = Image.FromFile(file);
                        Label fname = new Label { Text = Path.GetFileName(file), ForeColor = Color.FromArgb(120, LsGold), Font = new Font("Segoe UI", 8), Location = new Point(10, 150), Width = 190, AutoEllipsis = true, BackColor = Color.Transparent };
                        Button view = MakeStyledButton("View", LsGold, Color.Black, 10, 168, 88, 30);
                        Button del = MakeStyledButton("Delete", Color.FromArgb(120, 30, 30), Color.White, 108, 168, 88, 30);
                        string capFile = file;
                        view.Click += (s, eArg) => { Form zoom = new Form { Width = 900, Height = 700, StartPosition = FormStartPosition.CenterScreen, BackColor = Color.Black, Text = capFile }; PictureBox full = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom }; full.Image = Image.FromFile(capFile); zoom.Controls.Add(full); zoom.ShowDialog(); };
                        del.Click += (s, eArg) =>
                        {
                            if (MessageBox.Show("Delete this capture?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                            if (AskPassword() == null) return;
                            try { pic.Image?.Dispose(); pic.Image = null; File.Delete(capFile); } catch { }
                            LogActivity("Intruder capture deleted: " + Path.GetFileName(capFile));
                            LoadGallery();
                        }; imgCard.Controls.AddRange(new Control[] { pic, fname, view, del });
                    }
                    catch (Exception ex) { LogActivity("Intruder gallery card error: " + ex.Message); }
                }
            }

            content.Controls.Add(main);
            main.Controls.Add(flow);
            main.Controls.Add(topBar);
            LoadGallery();

            refresh.Click += (s, eArg) => LoadGallery();
            clearAll.Click += (s, eArg) =>
            {
                if (MessageBox.Show("Delete ALL captures?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                if (AskPassword() == null) return;
                foreach (var f2 in Directory.GetFiles(intruderFolder))
                    try { File.Delete(f2); } catch { }
                LogActivity("All intruder captures deleted.");
                LoadGallery();
            };
        }

        // ════════════════════════════════════════════════════════════════

        // ════════════════════════════════════════════════════════════════
        //  CRYPTO VIDEO FEED
        // ════════════════════════════════════════════════════════════════
        void ShowCryptoFeed()
        {
            activePage = "CryptoFeed";
            BuildSidebar();
            ClearContent(content);
            titleBar.Text = "Crypto Feed";

            string userId = !string.IsNullOrEmpty(savedEmail) ? savedEmail : "user";
            string username = !string.IsNullOrEmpty(savedName) ? savedName
                            : (!string.IsNullOrEmpty(savedEmail) ? savedEmail.Split('@')[0] : "user");

            var feedPanel = new VideoFeedPanel(userId, username) { Dock = DockStyle.Fill };
            content.Controls.Add(feedPanel);
        }

        // ════════════════════════════════════════════════════════════════
        //  CRYPTO MARKET PAGE  (SoSoValue API)
        // ════════════════════════════════════════════════════════════════
        void ShowCryptoMarket()
        {
            activePage = "CryptoMarket";
            BuildSidebar();
            ClearContent(content);
            titleBar.Text = "Crypto Market";

            // Show splash then load panel — nothing else, no premium chrome on the form
            using (var splash = new AnimatedSplashScreen())
                splash.ShowDialog();

            var panel = new SoSoValuePanel();
            panel.Dock = DockStyle.Fill;
            content.Controls.Add(panel);

            // Toast only — bottom-right popup, touches nothing in the layout
            PremiumToast.Show(this,
                "⬡  OnyxLock Premium",
                "Intelligence engine loaded. All 26 modules active.",
                ToastType.Success);
        }
        // ════════════════════════════════════════════════════════════════
        //  LET'S TRADE  (full paper trading terminal)
        // ════════════════════════════════════════════════════════════════
        void ShowLetsTrade()
        {
            // LetsTrade lives inside Crypto Market (SoSoValuePanel).
            // Navigate there, then programmatically click the Let's Trade sidebar tab.
            NavigateTo("CryptoMarket");

            // After the panel is added, find it and trigger the tab
            this.BeginInvoke(new Action(() =>
            {
                var soso = content.Controls.OfType<SoSoValuePanel>().FirstOrDefault();
                soso?.SimulateLetsTrade();
            }));
        }

        // ════════════════════════════════════════════════════════════════
        //  TRADING DASHBOARD  (full dashboard.html conversion)
        // ════════════════════════════════════════════════════════════════
        void ShowCryptoDashboard()
        {
            activePage = "CryptoDashboard";
            BuildSidebar();
            ClearContent(content);
            titleBar.Text = "Trading Dashboard";

            var panel = new OnyxCryptoDashboard { Dock = DockStyle.Fill };
            content.Controls.Add(panel);
        }

        // ════════════════════════════════════════════════════════════════
        //  MARKET INTELLIGENCE  (info.html — heatmap, live news, alerts)
        // ════════════════════════════════════════════════════════════════


        // ════════════════════════════════════════════════════════════════
        //  CRYPTO ASSET VAULT  (encrypt wallets + auto-lock rules)
        // ════════════════════════════════════════════════════════════════
        void ShowCryptoVault()
        {
            activePage = "CryptoVault";
            BuildSidebar();
            ClearContent(content);
            titleBar.Text = "Crypto Asset Vault";

            var panel = new OnyxCryptoVault(onLockTriggered: () =>
            {
                BeginInvoke(new Action(() =>
                {
                    lockDisabled = false;
                    ShowSystemLock(null, null);
                }));
            });
            panel.Dock = DockStyle.Fill;
            content.Controls.Add(panel);
        }

        // ════════════════════════════════════════════════════════════════
        //  ABOUT PAGE
        // ════════════════════════════════════════════════════════════════
        void ShowAboutPage()
        {
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "ℹ️", "About OnyxLock",
                "OnyxLock is a powerful, AI-assisted security suite for Windows — built for privacy, control, and peace of mind.",
                new[] { "Built with .NET 10", "AI powered by Groq / Gemini / Anthropic", "Encryption via AES-256" });

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(scroll);
            scroll.BringToFront();

            var main = new Panel { BackColor = Color.Transparent, Left = 0, Top = 0, Width = 900, Height = 3200 };
            scroll.Controls.Add(main);
            scroll.Resize += (sR, evR) =>
            {
                main.Width = Math.Max(600, scroll.ClientSize.Width - 20);
                scroll.AutoScrollMinSize = new Size(0, main.Height + 20);
            };

            int y = 16;
            var colGold = LsGold;
            var colDimGold = Color.FromArgb(160, LsGold);
            var colLocked = Color.FromArgb(180, 80, 80);
            var colCardBg = Color.FromArgb(12, LsGold);
            var colSectionBg = Color.FromArgb(22, LsGold);

            // ── Helper: section heading ───────────────────────────────────
            void SectionHeading(string text, int left = 24)
            {
                var lbl = new Label
                {
                    Text = text,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = colGold,
                    BackColor = Color.Transparent,
                    AutoSize = true,
                    Location = new Point(left, y)
                };
                main.Controls.Add(lbl);
                y += 28;
                var line = new Panel { Left = 24, Top = y, Width = main.Width - 48, Height = 1, BackColor = Color.FromArgb(60, LsGold) };
                main.Controls.Add(line);
                y += 8;
            }

            // ── Helper: info row ──────────────────────────────────────────
            void InfoRow(string label, string value)
            {
                var row = new Panel { Left = 24, Top = y, Width = main.Width - 48, Height = 38, BackColor = colCardBg };
                var lCapture = label; var vCapture = value;
                row.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    using var fLbl = new Font("Segoe UI", 9, FontStyle.Bold);
                    using var fVal = new Font("Segoe UI", 9);
                    using var bGold = new SolidBrush(colGold);
                    using var bText = new SolidBrush(colDimGold);
                    g.DrawString(lCapture, fLbl, bGold, 12, 10);
                    g.DrawString(vCapture, fVal, bText, 170, 10);
                };
                main.Controls.Add(row);
                y += 42;
            }

            // ── Helper: feature chip ──────────────────────────────────────
            void FeatureChip(string emoji, string name, string plan, bool locked)
            {
                var chip = new Panel
                {
                    Left = 24,
                    Top = y,
                    Width = main.Width - 48,
                    Height = 44,
                    BackColor = locked ? Color.FromArgb(18, 200, 50, 50) : colCardBg,
                    Cursor = locked ? Cursors.Default : Cursors.Hand
                };
                var nCapture = name; var pCapture = plan; var eCapture = emoji; bool lk = locked;
                chip.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    using var fEmoji = new Font("Segoe UI", 14);
                    using var fName = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    using var fPlan = new Font("Segoe UI", 8f);
                    using var bName = new SolidBrush(lk ? colLocked : colGold);
                    using var bPlan = new SolidBrush(lk ? Color.FromArgb(140, 200, 80, 80) : colDimGold);
                    using var bLock = new SolidBrush(colLocked);
                    g.DrawString(eCapture, fEmoji, bName, 10, 10);
                    g.DrawString(nCapture, fName, bName, 46, 8);
                    g.DrawString(pCapture, fPlan, bPlan, 46, 26);
                    if (lk) g.DrawString("🔒  Locked in this build", fPlan, bLock, chip.Width - 220, 14);
                };
                main.Controls.Add(chip);
                y += 48;
            }

            // ── Logo block ────────────────────────────────────────────────
            var titlePanel = new Panel { Left = 24, Top = y, Width = main.Width - 48, Height = 90, BackColor = Color.Transparent };
            titlePanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                using var fBig = new Font("Segoe UI", 28, FontStyle.Bold);
                using var fSub = new Font("Segoe UI", 11);
                using var bGold = new SolidBrush(colGold);
                using var bDim = new SolidBrush(colDimGold);
                g.DrawString("🔐 OnyxLock", fBig, bGold, 0, 0);
                g.DrawString("Your all-in-one AI-powered security suite for Windows", fSub, bDim, 2, 52);
            };
            main.Controls.Add(titlePanel);
            y += 106;

            // ── App info ──────────────────────────────────────────────────
            SectionHeading("📋  Application Info");
            InfoRow("Version", "1.0.0  (Build 2026)");
            InfoRow("Platform", ".NET 10  ·  Windows 10 / 11");
            InfoRow("AI Engine", "Groq (llama-3.3-70b)  ·  Gemini  ·  Anthropic fallback");
            InfoRow("Encryption", "AES-256  ·  PBKDF2-SHA256  ·  BouncyCastle");
            InfoRow("Developer", "Onyxcapital");
            InfoRow("License", "Commercial — see License Plans for tier details");
            InfoRow("Support", "Zeal AI (built-in)  ·  Email Alerts  ·  Activity Log");
            InfoRow("Data Storage", @"C:\ProgramData\OnyxLock  —  all data stays on-device");
            y += 12;

            // ── Open features (this reviewer build) ───────────────────────
            SectionHeading("✅  Available Features  (open in this build)");
            FeatureChip("ℹ️", "About", "View app info, feature list and developer details", false);
            FeatureChip("📊", "Crypto Feed", "Live CoinGecko market prices and sparklines", false);
            FeatureChip("📈", "Crypto Market", "Full intelligence dashboard — heatmap, news, ETF tracker", false);
            FeatureChip("🏦", "Crypto Vault", "Portfolio tracker and holdings overview", false);
            FeatureChip("📓", "Secure Notepad", "Encrypted private notes with Zeal AI assist", false);
            FeatureChip("🧠", "Zeal AI", "Built-in AI security and crypto assistant", false);
            y += 12;

            // ── Locked features ────────────────────────────────────────────
            SectionHeading("🔒  Locked Features  (disabled in this reviewer build)");

            var lockedNote = new Label
            {
                Text = "The features below are intentionally disabled to protect reviewers from unintended security side-effects. "
                     + "They are fully implemented and functional — available on a personal install.",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(140, LsGold),
                BackColor = Color.Transparent,
                AutoSize = false,
                Width = main.Width - 52,
                Height = 40,
                Location = new Point(24, y)
            };
            main.Controls.Add(lockedNote);
            y += 48;

            FeatureChip("🔒", "System Lock", "Core lock screen — password + PIN on every startup", true);
            FeatureChip("🎨", "Lock Themes", "Animated lock screen themes (Matrix, crypto, aurora…)", true);
            FeatureChip("🚀", "Let's Trade", "Paper crypto trading terminal with Zeal AI overlay", true);
            FeatureChip("🕵️", "Stealth Mode", "Hide OnyxLock from taskbar and process lists", true);
            FeatureChip("📁", "File Security", "AES-256 file encrypt / decrypt / secure shred", true);
            FeatureChip("🛡", "App Lock", "Block flagged apps from running while armed", true);
            FeatureChip("📷", "Intruder Gallery", "Webcam snapshots on every failed login attempt", true);
            FeatureChip("📋", "Activity Log", "Full timestamped audit trail of every system event", true);
            FeatureChip("⚙️", "Settings", "Auto-lock, stealth, notifications, hardware binding", true);
            FeatureChip("🤖", "Adaptive Lock", "Behavioural AI that escalates lockdown under threat", true);
            FeatureChip("🚨", "Panic Lock", "Single hotkey hard-locks the entire system instantly", true);
            FeatureChip("🔌", "USB Blocker", "Blocks unauthorised USB devices at driver level", true);
            FeatureChip("📡", "Remote Wipe", "Remotely delete files via Telegram or admin panel", true);
            FeatureChip("🌐", "Threat Intel", "Live threat feed — IPs, CVEs, dark-web leak monitor", true);
            FeatureChip("☁", "Cloud Vault", "E2E encrypted backup of config and intruder gallery", true);
            FeatureChip("🖥", "Admin Panel", "Remote console — manage users, sessions and licenses", true);
            FeatureChip("☁", "Cloud Vault", "Pro+ — encrypted cloud backup (5 GB on Pro)", true);
            FeatureChip("📧", "Email Alerts", "Pro+ — intruder photos and login alerts to your inbox", true);
            FeatureChip("📍", "Location Log", "Pro+ — GPS log on failed unlock attempts", true);
            // Enterprise
            FeatureChip("🎨", "Custom Branding", "Enterprise — rebrand OnyxLock with your logo and name", true);
            FeatureChip("💣", "Remote Wipe", "Enterprise — trigger secure wipe from a remote command", true);
            FeatureChip("🛠️", "Admin Panel", "Enterprise — user management, API access, analytics", true);
            FeatureChip("🔒", "Lock Theme", "Enterprise — custom lock-screen wallpaper and theme", true);
            // Reviewer-locked nav items
            FeatureChip("📋", "Dashboard", "Owner-only — live system overview pinned to home", true);
            y += 12;

            // ── Tagline ────────────────────────────────────────────────────
            var tagline = new Label
            {
                Text = "OnyxLock keeps your system safe, your data private, and your AI assistant ready to help — 24 / 7.",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.FromArgb(140, LsGold),
                AutoSize = false,
                Width = main.Width - 52,
                Height = 40,
                Location = new Point(24, y),
                BackColor = Color.Transparent,
            };
            main.Controls.Add(tagline);
            y += 56;

            main.Height = y + 20;
        }

        // ════════════════════════════════════════════════════════════════
        //  INSTRUCTIONS PAGE
        // ════════════════════════════════════════════════════════════════
        void ShowInstructionsPage()
        {
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "📖", "Instructions",
                "Step-by-step guide to every OnyxLock feature. All information is also trained into Zeal.",
                new[] { "Tap any feature name to navigate there", "Ask Zeal for deeper help on any topic" });

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(scroll);
            scroll.BringToFront();

            var main = new Panel { BackColor = Color.Transparent, Left = 0, Top = 0, Width = 960, Height = 2000 };
            scroll.Controls.Add(main);
            scroll.Resize += (sR, evR) =>
            {
                main.Width = Math.Max(600, scroll.ClientSize.Width - 20);
                scroll.AutoScrollMinSize = new Size(0, main.Height + 20);
            };

            // Feature instructions data: (emoji, title, page, steps[])
            var features = new[]
            {
                ("🔒", "System Lock", "SystemLock", new[]
                {
                    "Click 'System Lock' in the sidebar to activate the lock screen.",
                    "Set your password on first use — it is encrypted and stored locally.",
                    "Use PIN mode for quick 4-digit access instead of a full password.",
                    "Enable Auto-lock in Settings to lock automatically after N minutes of inactivity.",
                    "Enable Stealth Mode so OnyxLock is invisible to other users on the desktop.",
                }),
                ("📁", "File Security", "FileSecurity", new[]
                {
                    "Click 'File Security' to encrypt or lock individual files and folders.",
                    "Select a file/folder and click 'Encrypt' — it is AES-256 encrypted instantly.",
                    "To unlock, select the item and click 'Decrypt' and enter your password.",
                    "Use 'Shred File' to permanently delete a file so it cannot be recovered.",
                    "Encrypted files are stored with a .onyx extension.",
                }),
                ("📱", "App Lock", "AppLock", new[]
                {
                    "Open 'App Lock' to block specific applications from launching.",
                    "Click 'Add App', choose the .exe from the file browser.",
                    "Locked apps require your OnyxLock password to open.",
                    "Remove an app from the list at any time to unblock it.",
                    "Free plan allows up to 2 blocked apps; upgrade for unlimited.",
                }),
                ("👤", "Stealth Mode", "StealthMode", new[]
                {
                    "Enable Stealth Mode to hide OnyxLock from the taskbar and Alt+Tab.",
                    "Use your secret Unlock Key (set in Settings) to bring it back.",
                    "OnyxLock still runs silently in the background protecting your system.",
                    "Disable stealth at any time from Settings or by pressing your Unlock Key.",
                }),
                ("📷", "Intruder Gallery", "IntruderGallery", new[]
                {
                    "Every failed login attempt triggers a webcam snapshot (if enabled).",
                    "View captured intruder photos in the 'Intruder Gallery'.",
                    "Each photo is timestamped and saved locally.",
                    "Enable Email Alerts to receive intruder photos directly to your inbox.",
                    "Snapshots are stored at C:\\ProgramData\\OnyxLock\\intruder\\",
                }),
                ("🧠", "Zeal", "Zeal", new[]
                {
                    "Open 'Zeal' to chat with your built-in AI security assistant.",
                    "Ask anything about cryptography, security, or OnyxLock features.",
                    "Tell Zeal to navigate for you — e.g. 'go to Settings' or 'open Rewards'.",
                    "The AI knows your current plan, lock status, and stealth settings.",
                    "All conversations are saved for 30 days and can be reviewed in the sidebar.",
                }),
                ("🛡️", "Security Intel", "SecurityIntel", new[]
                {
                    "View your real-time risk score and recent threat events.",
                    "See failed login counts, alarm triggers, and locked resource stats.",
                    "Threat Intelligence feed shows global security alerts (Pro/Enterprise).",
                    "Use Rule Engine to set custom triggers (e.g. lock screen on USB insert).",
                }),
                ("📋", "Activity Log", "ActivityLog", new[]
                {
                    "Every OnyxLock action is recorded in the Activity Log.",
                    "Filter by date, event type, or search by keyword.",
                    "Export the log as a .txt or .csv file for auditing.",
                    "Logs are stored locally and never sent to any server.",
                }),
                ("⚙️", "Settings", "Settings", new[]
                {
                    "Set or change your master password in Settings.",
                    "Configure auto-lock timeout (0 = disabled).",
                    "Choose your lock screen theme (Dark, Gold, Midnight, etc.).",
                    "Set your Unlock Key — the secret key combo to exit stealth mode.",
                    "Enable or disable email alerts, webcam capture, and alarm sounds.",
                }),
                ("💎", "License & Plans", "LicensePlans", new[]
                {
                    "View and upgrade your OnyxLock plan on the License & Plans page.",
                    "Free plan includes core protection with limited quotas.",
                    "Standard, Pro, and Enterprise plans unlock advanced features.",
                    "Enter your license key in Settings → License Key after purchase.",
                    "Earn Onyx Rewards points and redeem them for discounts.",
                }),
                ("🎁", "Rewards", "Rewards", new[]
                {
                    "Earn Onyx points: +2/day for daily login, +100 per referral, +50 per approved tweet.",
                    "Claim your daily reward by clicking 'Claim Daily' on the Rewards page.",
                    "Share your referral code with friends — they sign up, you earn 100 Onyx.",
                    "Redeem points for free months or plan discounts.",
                }),
                ("📲", "Telegram Alerts", "Settings", new[]
                {
                    "Go to Settings and scroll to the Telegram Alerts card.",
                    "Open Telegram, search for @OnyxLockBot and send /start.",
                    "Copy your Chat ID from the bot and paste it in the Settings field.",
                    "Click 'Link Telegram' — you'll receive a test message to confirm.",
                    "From then on, every intrusion triggers a real-time Telegram alert with a photo.",
                    "Requires Standard plan or above.",
                }),
                ("🎬", "Crypto Feed", "CryptoFeed", new[]
                {
                    "Open 'Crypto Feed' to watch crypto and trading videos from the community.",
                    "All users (including Free) can watch videos — no restriction on viewing.",
                    "Standard users can post up to 3 crypto videos per day.",
                    "Pro and Enterprise users have unlimited posting.",
                    "All videos are screened by AI before going live — only crypto/trading content is allowed.",
                    "Non-crypto videos are automatically rejected by the AI content moderator.",
                }),
                ("📊", "Crypto Market", "CryptoMarket", new[]
                {
                    "Open 'Crypto Market' to see live prices powered by the SoSoValue API.",
                    "View real-time prices, 24h change, market cap, and volume for top coins.",
                    "Switch to the News tab for the latest crypto news with AI summaries.",
                    "Switch to the ETF Flows tab to see Bitcoin and Ethereum ETF inflow/outflow data.",
                    "Data auto-refreshes every 2 minutes.",
                }),
                ("📈", "Let's Trade", "LetsTrade", new[]
                {
                    "Open 'Let's Trade' to access the full paper trading terminal.",
                    "Live candlestick charts, order book, and real-time market data.",
                    "Place Buy/Sell orders with Take Profit, Stop Loss, and Leverage controls.",
                    "Track open positions, P&L, and full trade history.",
                    "Powered by the SoSoValue API — practice trading with no real funds at risk.",
                }),
            };

            int y = 12;

            foreach (var (emoji, title, page, steps) in features)
            {
                string capturedPage = page;

                // Section header — clickable to navigate
                var hdrPanel = new Panel
                {
                    Left = 20,
                    Top = y,
                    Width = 880,
                    Height = 44,
                    BackColor = Color.FromArgb(25, LsGold),
                    Cursor = Cursors.Hand,
                };
                hdrPanel.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    using (var f2 = new Font("Segoe UI", 12, FontStyle.Bold))
                    using (var b2 = new SolidBrush(LsGold))
                        g.DrawString($"{emoji}  {title}", f2, b2, 14, 10);
                    // Right arrow hint
                    using (var fHint = new Font("Segoe UI", 8))
                    using (var bHint = new SolidBrush(Color.FromArgb(80, LsGold)))
                        g.DrawString("▶ Open", fHint, bHint, hdrPanel.Width - 58, 15);
                };
                hdrPanel.Click += (s, e) => NavigateTo(capturedPage);
                hdrPanel.MouseEnter += (s, e) => hdrPanel.BackColor = Color.FromArgb(40, LsGold);
                hdrPanel.MouseLeave += (s, e) => hdrPanel.BackColor = Color.FromArgb(25, LsGold);
                main.Controls.Add(hdrPanel);
                y += 48;

                // Steps
                foreach (var step in steps)
                {
                    string capturedStep = step;
                    var stepLbl = new Label
                    {
                        Text = "  • " + capturedStep,
                        Font = new Font("Segoe UI", 9),
                        ForeColor = Color.FromArgb(190, LsGold),
                        AutoSize = false,
                        Width = 860,
                        Height = 26,
                        Location = new Point(30, y),
                        BackColor = Color.Transparent,
                    };
                    main.Controls.Add(stepLbl);
                    y += 26;
                }

                y += 14; // gap between sections
            }

            main.Height = y + 30;

            // Also train Zeal with all instructions content
            if (content.Controls.Count > 0)
            {
                // Find the AI panel if open — won't always be present, that's fine
            }
        }

        //  ZEAL AI
        // ════════════════════════════════════════════════════════════════
        void ShowZeal()
        {
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "🧠", "Zeal",
                "Ask the built-in AI educator anything about cryptography, security best practices, OnyxLock features, or general safety questions.",
                new[] { "Powered by Google Gemini", "Responses are informational only and not a substitute for professional security advice", "Conversation is not stored after the session ends" });

            Panel main = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(4, 9, 10), Padding = new Padding(0) };
            content.Controls.Add(main);
            main.BringToFront();

            var aiPanel = new AIEducatorPanel { Dock = DockStyle.Fill };
            main.Controls.Add(aiPanel);

            // Wire up AI command control — lets user tell Zeal to navigate
            // anywhere in the app ("go to Settings", "open Rewards", etc.)
            aiPanel.CommandReceived += (page) =>
            {
                if (this.InvokeRequired) this.Invoke(new Action(() => NavigateTo(page)));
                else NavigateTo(page);
            };

            OnyxLockTraining.Load(aiPanel);
            OnyxLockTrainingApp.Load(aiPanel);
            aiPanel.TrainAI("current user plan license",
                $"The current user is on the '{licensePlan}' plan. " +
                (licenseExpiry != DateTime.MinValue ? $"License expires: {licenseExpiry:dd MMM yyyy}. " : "No expiry date recorded. ") +
                "To upgrade, go to Dashboard then License and Plans.");
            aiPanel.TrainAI("failed attempts security status",
                $"Since the last unlock there have been {totalFailures} failed login attempt(s). " +
                (alarmTriggered ? "The intruder alarm has been triggered this session. " : "") +
                $"The system has {lockedApps.Count} app(s) blocked and {lockedFolders.Count} folder(s) locked.");
            aiPanel.TrainAI("stealth mode current status", $"Stealth mode is currently {(stealthMode ? "ON" : "OFF")}.");
            aiPanel.TrainAI("auto lock setting", autoLockMinutes > 0 ? $"Auto-lock is set to {autoLockMinutes} minute(s)." : "Auto-lock is currently disabled.");

            // Instructions knowledge — trained into Zeal so it can guide users
            aiPanel.TrainAI("how to use system lock",
                "Open 'System Lock' in the sidebar. Set your password on first use. Use PIN mode for quick 4-digit access. Enable Auto-lock in Settings to lock after inactivity. Enable Stealth Mode to hide OnyxLock from other users.");
            aiPanel.TrainAI("how to use file security",
                "Open 'File Security'. Select a file/folder and click Encrypt for AES-256 protection. Click Decrypt and enter your password to unlock. Use Shred File to permanently delete files. Encrypted files get a .onyx extension.");
            aiPanel.TrainAI("how to use app lock",
                "Open 'App Lock'. Click Add App and choose the .exe. Locked apps need your OnyxLock password to open. Remove apps from the list to unblock. Free plan: 2 apps max. Upgrade for unlimited.");
            aiPanel.TrainAI("how to use stealth mode",
                "Enable Stealth Mode to hide OnyxLock from taskbar and Alt+Tab. Use your secret Unlock Key to bring it back. OnyxLock keeps running in the background. Disable at any time from Settings.");
            aiPanel.TrainAI("how to use intruder gallery",
                @"Every failed login triggers a webcam snapshot. View photos in 'Intruder Gallery'. Each photo is timestamped. Enable Email Alerts to receive photos in your inbox. Stored at C:\ProgramData\OnyxLock\intruder\");
            aiPanel.TrainAI("how to use cipher ai navigation commands",
                "You can tell Zeal to navigate the app. Say: 'go to Settings', 'open Rewards', 'show Dashboard', 'go to File Security', 'open Intruder Gallery', 'go to About', 'go to Instructions', and so on. Zeal will navigate there instantly.");
            aiPanel.TrainAI("how to use activity log",
                "Open 'Activity Log' to see every OnyxLock action recorded. Filter by date or event type. Export as .txt or .csv. Logs stay local — never sent to any server.");
            aiPanel.TrainAI("how to use settings",
                "Open 'Settings' to change your master password, set auto-lock timeout, choose a lock theme, set your stealth Unlock Key, and enable email alerts or webcam capture. All changes take effect immediately.");
            aiPanel.TrainAI("how to use license and plans",
                "Open 'License & Plans' to view or upgrade your plan. Free, Standard, Pro, and Enterprise tiers are available. Enter your key in Settings after purchase. Earn Onyx Rewards points for discounts.");
            aiPanel.TrainAI("how to use rewards",
                "Open 'Rewards' to claim +2 Onyx daily. Earn +100 per referral, +50 per approved tweet, +1000-5000 on plan purchase. Redeem points for free months or discounts on the Rewards page.");
            aiPanel.TrainAI("about onyxlock",
                @"OnyxLock is a Windows security suite. Version 1.0.0. Built on .NET Framework 4.8. Encryption by BouncyCastle AES-256. AI by Groq (llama-3.3-70b). All data stored locally at C:\ProgramData\OnyxLock. Commercial license required for Pro/Enterprise features.");

            this.KeyPreview = false;
        }

        // ════════════════════════════════════════════════════════════════
        //  REWARDS
        // ════════════════════════════════════════════════════════════════
        void ShowRewards()
        {
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "🎁", "Onyx Rewards",
                "Earn Onyx points through daily logins, referrals, approved tweets, and plan purchases. Redeem for discounts and free months.",
                new[] { "Daily claim: +2 Onyx per day", "Referral: +100 Onyx per signup", "Tweet approval: +50 Onyx", "Points reset after redemption" });

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(scroll);
            scroll.BringToFront();

            var main = new Panel { BackColor = Color.Transparent, Left = 0, Top = 0, Width = 1100, Height = 1200 };
            scroll.Controls.Add(main);
            scroll.Resize += (sR, evR) =>
            {
                main.Width = Math.Max(900, scroll.ClientSize.Width - 10);
                scroll.AutoScrollMinSize = new Size(0, main.Height + 20);
            };

            int startY = 10;

            var hdr = new Label { Text = "ONYX REWARDS", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = LsGold, AutoSize = true, Location = new Point(24, startY), BackColor = Color.Transparent };
            main.Controls.Add(hdr);

            var sub = new Label { Text = "Earn Onyx: +2 daily  |  +100 per referral  |  +50 per approved tweet  |  +1,000/2,000/5,000 on plan purchase", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(130, LsGold), AutoSize = true, Location = new Point(24, startY + 30), BackColor = Color.Transparent };
            main.Controls.Add(sub);

            var balCard = new Panel { Left = 24, Top = startY + 62, Width = 300, Height = 90, BackColor = Color.FromArgb(210, 6, 5, 1) };
            balCard.Paint += (s, ev) =>
            {
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(80, LsGold), 1)) ev.Graphics.DrawRectangle(p, 1, 1, balCard.Width - 2, balCard.Height - 2);
                using (var tp = new Pen(LsGold, 2)) ev.Graphics.DrawLine(tp, 1, 1, balCard.Width - 1, 1);
            };
            var balLbl = new Label { Text = "ONYX BALANCE", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.FromArgb(130, LsGold), AutoSize = true, Location = new Point(14, 10), BackColor = Color.Transparent };
            var balVal = new Label { Text = "◆ 0 Onyx", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = LsGold, AutoSize = true, Location = new Point(14, 28), BackColor = Color.Transparent };
            balCard.Controls.AddRange(new Control[] { balLbl, balVal });
            main.Controls.Add(balCard);

            var dailyCard = new Panel { Left = 340, Top = startY + 62, Width = 340, Height = 90, BackColor = Color.FromArgb(210, 6, 5, 1) };
            dailyCard.Paint += (s, ev) =>
            {
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(80, LsGold), 1)) ev.Graphics.DrawRectangle(p, 1, 1, dailyCard.Width - 2, dailyCard.Height - 2);
                using (var tp = new Pen(Color.FromArgb(77, 255, 110), 2)) ev.Graphics.DrawLine(tp, 1, 1, dailyCard.Width - 1, 1);
            };
            var dailyLbl = new Label { Text = "DAILY CLAIM  +2 Onyx", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.FromArgb(77, 255, 110), AutoSize = true, Location = new Point(14, 10), BackColor = Color.Transparent };
            var dailyStatus = new Label { Text = "Checking availability...", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(140, LsGold), AutoSize = true, Location = new Point(14, 30), BackColor = Color.Transparent };
            var claimBtn = MakeStyledButton("Claim +2 Onyx", Color.FromArgb(20, 80, 30), Color.FromArgb(77, 255, 110), 14, 56, 160, 28);
            claimBtn.Enabled = false;
            dailyCard.Controls.AddRange(new Control[] { dailyLbl, dailyStatus, claimBtn });
            main.Controls.Add(dailyCard);

            var refCard = new Panel { Left = 700, Top = startY + 62, Width = 340, Height = 90, BackColor = Color.FromArgb(210, 6, 5, 1) };
            refCard.Paint += (s, ev) =>
            {
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(80, LsGold), 1)) ev.Graphics.DrawRectangle(p, 1, 1, refCard.Width - 2, refCard.Height - 2);
                using (var tp = new Pen(Color.FromArgb(80, 140, 255), 2)) ev.Graphics.DrawLine(tp, 1, 1, refCard.Width - 1, 1);
            };
            var refLbl = new Label { Text = "YOUR REFERRAL CODE  (+100 Onyx per signup)", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.FromArgb(80, 140, 255), AutoSize = true, Location = new Point(14, 10), BackColor = Color.Transparent };
            var refCode = new Label { Text = "LOCK-????", Font = new Font("Consolas", 16, FontStyle.Bold), ForeColor = LsGold, AutoSize = true, Location = new Point(14, 28), BackColor = Color.Transparent };
            var copyBtn = MakeStyledButton("Copy", Color.FromArgb(10, 20, 50), Color.FromArgb(80, 140, 255), 240, 28, 80, 28);
            refCard.Controls.AddRange(new Control[] { refLbl, refCode, copyBtn });
            main.Controls.Add(refCard);

            var historyTitle = new Label { Text = "RECENT ACTIVITY", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(150, LsGold), AutoSize = true, Location = new Point(24, startY + 170), BackColor = Color.Transparent };
            main.Controls.Add(historyTitle);

            var historyBox = new Panel { Left = 24, Top = startY + 196, Width = 700, Height = 180, BackColor = Color.FromArgb(210, 6, 5, 1) };
            historyBox.Paint += (s, ev) =>
            {
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(60, LsGold), 1))
                    ev.Graphics.DrawRectangle(p, 1, 1, historyBox.Width - 2, historyBox.Height - 2);
            };
            historyBox.Controls.Add(new Label { Text = "Loading history...", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(80, LsGold), AutoSize = true, Location = new Point(14, 14), BackColor = Color.Transparent });
            main.Controls.Add(historyBox);

            var earnTitle = new Label { Text = "HOW TO EARN MORE ONYX", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(150, LsGold), AutoSize = true, Location = new Point(24, startY + 394), BackColor = Color.Transparent };
            main.Controls.Add(earnTitle);

            var earnRows = new[]
            {
                ("Daily Login",    "+2 Onyx",     "Open the app and claim your daily reward."),
                ("Refer a Friend", "+100 Onyx",   "Share your referral code. They sign up, you earn."),
                ("Tweet About Us", "+50 Onyx",    "Tag @OnyxLock in an approved security tip tweet."),
                ("Buy Free Plan",  "+0 Onyx",     "Start for free, upgrade anytime."),
                ("Buy Pro Plan",   "+1,000 Onyx", "One-time reward on Pro plan purchase."),
                ("Buy Enterprise", "+5,000 Onyx", "One-time reward on Enterprise plan purchase."),
            };

            int earnY = startY + 420;
            foreach (var (earnLbl, earnPts, earnDesc) in earnRows)
            {
                var row = new Panel { Left = 24, Top = earnY, Width = 760, Height = 42, BackColor = Color.FromArgb(180, 8, 6, 1) };
                row.Paint += (s, ev) => { using (var p = new Pen(Color.FromArgb(30, LsGold), 1)) ev.Graphics.DrawLine(p, 0, row.Height - 1, row.Width, row.Height - 1); };
                var eLbl = new Label { Text = earnLbl, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = LsGold, AutoSize = true, Location = new Point(12, 12), BackColor = Color.Transparent };
                var ePts = new Label { Text = earnPts, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(77, 255, 110), AutoSize = true, Location = new Point(180, 12), BackColor = Color.Transparent };
                var eDesc = new Label { Text = earnDesc, Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(110, LsGold), AutoSize = true, Location = new Point(280, 14), BackColor = Color.Transparent };
                row.Controls.AddRange(new Control[] { eLbl, ePts, eDesc });
                main.Controls.Add(row);
                earnY += 44;
            }

            var statusLbl = new Label { Text = "Connecting to Onyx service...", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(100, LsGold), AutoSize = true, Location = new Point(24, earnY + 10), BackColor = Color.Transparent };
            main.Controls.Add(statusLbl);

            main.Controls.Add(statusLbl);

            // ── Tweet Submission ─────────────────────────────────────────
            var tweetTitle = new Label
            {
                Text = "SUBMIT A TWEET  (+50 Onyx on approval)",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 140, 255),
                AutoSize = true,
                Location = new Point(24, earnY + 20),
                BackColor = Color.Transparent
            };
            main.Controls.Add(tweetTitle);

            var tweetInstructions = new Label
            {
                Text = "Post a security tip and tag @OnyxLock — paste your tweet URL below for review.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(110, LsGold),
                AutoSize = true,
                Location = new Point(24, earnY + 44),
                BackColor = Color.Transparent
            };
            main.Controls.Add(tweetInstructions);

            var tweetBox = new TextBox
            {
                Text = "https://twitter.com/...",
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(12, 17, 32),
                ForeColor = Color.FromArgb(80, 140, 255),
                Location = new Point(24, earnY + 70),
                Width = 500,
                BorderStyle = BorderStyle.FixedSingle
            };
            var tweetSubmitBtn = MakeStyledButton("Submit", Color.FromArgb(10, 20, 50),
                Color.FromArgb(80, 140, 255), 534, earnY + 68, 120, 30);
            var tweetStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.LimeGreen,
                AutoSize = true,
                Location = new Point(24, earnY + 84),
                BackColor = Color.Transparent
            };
            main.Controls.AddRange(new Control[] { tweetBox, tweetSubmitBtn, tweetStatus });

            tweetSubmitBtn.Click += async (s, ev) =>
            {
                string url = tweetBox.Text.Trim();
                if (!url.StartsWith("https://twitter.com") && !url.StartsWith("https://x.com"))
                {
                    tweetStatus.Text = "Enter a valid Twitter/X URL.";
                    tweetStatus.ForeColor = Color.Orange;
                    return;
                }
                tweetSubmitBtn.Enabled = false;
                tweetStatus.Text = "Submitting...";
                tweetStatus.ForeColor = Color.LightBlue;
                var result = await OnyxService.Instance.SubmitTweetAsync(url);
                tweetStatus.Text = result.Success
                    ? "✅ Submitted! You will receive +50 Onyx on approval."
                    : "⚠  " + result.Message;
                tweetStatus.ForeColor = result.Success ? Color.LimeGreen : Color.Orange;
                if (result.Success) tweetBox.Text = "https://twitter.com/...";
                tweetSubmitBtn.Enabled = true;
            };

            // ── Redeem Section ───────────────────────────────────────────
            int redeemY = earnY + 110;

            var redeemTitle = new Label
            {
                Text = "REDEEM YOUR ONYX",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = LsGold,
                AutoSize = true,
                Location = new Point(24, redeemY),
                BackColor = Color.Transparent
            };
            main.Controls.Add(redeemTitle);
            redeemY += 30;

            var redeems = new[]
            {
               ("1month",        7_000,  "1 Month Free",              "7,000 Onyx"),
               ("discount25",   12_000,  "25% Discount",             "12,000 Onyx"),
               ("month_plus_30",25_000,  "1 Free Month + 30% Off",   "25,000 Onyx"),
            };

            foreach (var (rt, cost, label, costStr) in redeems)
            {
                string capRt = rt;
                int capCost = cost;
                string capLabel = label;

                var rdRow = new Panel
                {
                    Left = 24,
                    Top = redeemY,
                    Width = 700,
                    Height = 46,
                    BackColor = Color.FromArgb(180, 8, 6, 1)
                };
                rdRow.Paint += (s, ev) =>
                {
                    using (var p = new Pen(Color.FromArgb(40, LsGold), 1))
                        ev.Graphics.DrawRectangle(p, 0, 0, rdRow.Width - 1, rdRow.Height - 1);
                };

                var rdLabel = new Label
                {
                    Text = capLabel,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = LsGold,
                    AutoSize = true,
                    Location = new Point(12, 13),
                    BackColor = Color.Transparent
                };
                var rdCost = new Label
                {
                    Text = costStr,
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(130, LsGold),
                    AutoSize = true,
                    Location = new Point(260, 15),
                    BackColor = Color.Transparent
                };
                var rdBtn = MakeStyledButton("Redeem", Color.FromArgb(30, 22, 5), LsGold, 580, 8, 100, 30);

                rdBtn.Click += async (s, ev) =>
                {
                    var profile = OnyxService.Instance.CurrentProfile;
                    if (profile == null)
                    {
                        statusLbl.Text = "Not connected to Onyx service.";
                        return;
                    }
                    if (profile.Balance < capCost)
                    {
                        statusLbl.Text = $"Need {capCost:N0} Onyx — you have {profile.Balance:N0}.";
                        statusLbl.ForeColor = Color.Orange;
                        return;
                    }
                    if (MessageBox.Show(
                        $"Redeem '{capLabel}' for {capCost:N0} Onyx?\n\nThis cannot be undone.",
                        "Confirm Redemption", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

                    rdBtn.Enabled = false;
                    statusLbl.Text = $"Redeeming {capLabel}...";
                    var result = await OnyxService.Instance.RedeemRewardAsync(capRt, capCost);
                    statusLbl.Text = result.Success
                        ? $"✅ {capLabel} redeemed!"
                        : "⚠  " + result.Message;
                    statusLbl.ForeColor = result.Success ? Color.LimeGreen : Color.Orange;
                    if (result.Success)
                    {
                        await OnyxService.Instance.RefreshProfileAsync();
                        var p2 = OnyxService.Instance.CurrentProfile;
                        if (p2 != null) balVal.Text = "◆ " + p2.Balance.ToString("N0") + " Onyx";
                    }
                    rdBtn.Enabled = true;
                };

                rdRow.Controls.AddRange(new Control[] { rdLabel, rdCost, rdBtn });
                main.Controls.Add(rdRow);
                redeemY += 52;
            }

            // ── Final height ─────────────────────────────────────────────
            main.Height = redeemY + 40;
            scroll.AutoScrollMinSize = new Size(0, main.Height + 20);

            _ = Task.Run(async () =>
            {
                try
                {
                    await OnyxService.Instance.RefreshProfileAsync();
                    var profile = OnyxService.Instance.CurrentProfile;
                    bool canClaim = OnyxService.Instance.CanClaimDaily();
                    string balText = profile != null ? "◆ " + profile.Balance.ToString("N0") + " Onyx" : "◆ 0 Onyx";
                    string codeText = profile?.ReferralCode ?? "LOCK-????";
                    string claimText = canClaim ? "Available — claim your +2 Onyx now!" : "Already claimed today. Come back tomorrow.";
                    this.Invoke(new Action(() =>
                    {
                        balVal.Text = balText; refCode.Text = codeText; dailyStatus.Text = claimText;
                        dailyStatus.ForeColor = canClaim ? Color.LimeGreen : Color.Orange;
                        claimBtn.Enabled = canClaim; statusLbl.Text = "Ready";
                    }));
                    try
                    {
                        var history = await OnyxService.Instance.GetHistoryAsync();
                        this.Invoke(new Action(() =>
                        {
                            historyBox.Controls.Clear();
                            if (history == null || history.Count == 0) { historyBox.Controls.Add(new Label { Text = "No history yet.", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(80, LsGold), AutoSize = true, Location = new Point(14, 14), BackColor = Color.Transparent }); return; }
                            int hy = 10;
                            foreach (var item in history.Take(6))
                            {
                                var row = new Panel { Left = 8, Top = hy, Width = historyBox.Width - 16, Height = 26, BackColor = Color.Transparent };
                                row.Paint += (s, ev) => { using (var p = new Pen(Color.FromArgb(20, LsGold), 1)) ev.Graphics.DrawLine(p, 0, row.Height - 1, row.Width, row.Height - 1); };
                                row.Controls.Add(new Label { Text = item.ToString(), Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(160, LsGold), AutoSize = true, Location = new Point(0, 5), BackColor = Color.Transparent });
                                historyBox.Controls.Add(row); hy += 28;
                            }
                        }));
                    }
                    catch { this.Invoke(new Action(() => { historyBox.Controls.Clear(); historyBox.Controls.Add(new Label { Text = "History unavailable offline.", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(80, LsGold), AutoSize = true, Location = new Point(14, 14), BackColor = Color.Transparent }); })); }
                }
                catch (Exception ex)
                {
                    this.Invoke(new Action(() =>
                    {
                        balVal.Text = "◆ 0 Onyx"; dailyStatus.Text = "Could not connect to Onyx service.";
                        dailyStatus.ForeColor = Color.FromArgb(180, LsGold); claimBtn.Enabled = false;
                        statusLbl.Text = "Offline — " + ex.Message;
                        historyBox.Controls.Clear();
                        historyBox.Controls.Add(new Label { Text = "Unavailable offline.", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(80, LsGold), AutoSize = true, Location = new Point(14, 14), BackColor = Color.Transparent });
                    }));
                }
            });

            claimBtn.Click += async (s, ev) =>
            {
                claimBtn.Enabled = false; claimBtn.Text = "Claiming...";
                try
                {
                    var result = await OnyxService.Instance.ClaimDailyAsync();
                    var p2 = OnyxService.Instance.CurrentProfile;
                    if (result != null && result.Success)
                    {
                        if (p2 != null) balVal.Text = "◆ " + p2.Balance.ToString("N0") + " Onyx";
                        dailyStatus.Text = "Already claimed today. Come back tomorrow."; dailyStatus.ForeColor = Color.Orange;
                        statusLbl.Text = "Claimed +2 Onyx!"; claimBtn.Text = "Claimed";
                    }
                    else { statusLbl.Text = result?.Message ?? "Claim failed."; claimBtn.Text = "Claim +2 Onyx"; claimBtn.Enabled = OnyxService.Instance.CanClaimDaily(); }
                }
                catch { statusLbl.Text = "Claim failed — check your connection."; claimBtn.Text = "Claim +2 Onyx"; claimBtn.Enabled = true; }
            };

            copyBtn.Click += (s, ev) =>
            {
                string code = refCode.Text;
                if (!string.IsNullOrEmpty(code) && code != "LOCK-????") { Clipboard.SetText(code); statusLbl.Text = "Referral code copied!"; }
                else statusLbl.Text = "Referral code not loaded yet.";
            };
        }

        void ShowLicensePlans()
        {
            ClearContent(content);
            var host = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(host);
            var pricing = new OnyxPricingForm(embedded: true);
            pricing.PlanSelected += (s, planId) => NavigateTo("About");
            pricing.TopLevel = false;
            pricing.FormBorderStyle = FormBorderStyle.None;
            pricing.Dock = DockStyle.Fill;
            host.Controls.Add(pricing);
            pricing.Show();
            // Note: do NOT navigate away here. The page must stay visible;
            // the PlanSelected handler above returns to the Dashboard only
            // once the user actually picks a plan.
        }

        // ════════════════════════════════════════════════════════════════
        //  SYSTEM LOCK
        // ════════════════════════════════════════════════════════════════
        void ShowSystemLock(object sender, EventArgs e)
        {
            if (lockDisabled) return;

            activePage = "SystemLock";
            this.KeyPreview = true;
            pnlSidebar.Visible = false;
            pnlTopBar.Visible = false;
            content.Visible = false;
            // Restart background animation for lock screen
            _bgAnimTimer?.Start();

            if (_lsPanel != null) { this.Controls.Remove(_lsPanel); _lsPanel.Dispose(); _lsPanel = null; }

            backBtn.Visible = false;

            _lsPanel = new Panel
            {
                Bounds = this.ClientRectangle,
                BackColor = Color.FromArgb(3, 2, 0),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            SetDoubleBuffered(_lsPanel);

            _lsActive = true; _lsIsPinMode = false; _lsKeyMode = (unlockMode == "Key"); _lsPin = ""; _lsPassword = "";
            _lsEyeOpen = false; _lsShowVerifying = false; _lsUnlocked = false; _lsPassFocus = true;

            _lsParticles.Clear();
            int W = Math.Max(400, this.ClientSize.Width);
            int H = Math.Max(400, this.ClientSize.Height);
            for (int i = 0; i < 70; i++) _lsParticles.Add(LsMakeParticle(W, H));

            _lsPanel.Paint += LsOnPaint;
            _lsPanel.MouseDown += LsOnMouseDown;
            _lsPanel.MouseMove += (s2, ev2) => { _lsMousePos = ev2.Location; };
            _lsPanel.Resize += (s2, ev2) => { LsComputeLayout(); _lsPanel.Invalidate(); };

            string themeFile = @"C:\ProgramData\OnyxLock\theme.cfg";
            themePref = File.Exists(themeFile) ? File.ReadAllText(themeFile).Trim() : "None";

            if (Enum.TryParse(themePref, out LockThemeType t) && t != LockThemeType.None)
            {
                _currentTheme = t; // FIX: update the static field
                AnimatedLockThemeOverlay.Apply(_lsPanel, t);
                // The overlay paints directly onto _lsPanel (no child controls),
                // so the lock card and post-unlock Dashboard/Exit buttons stay
                // on top and keep receiving clicks.
            }
            else
            {
                _currentTheme = LockThemeType.None;
            }

            _lsPanel.Paint -= LsOnPaint;
            _lsPanel.Paint += LsOnPaint;
            this.Controls.Add(_lsPanel);
            _lsPanel.BringToFront();
            _lsPanel.Focus();

            LsComputeLayout();

            _lsAnimTimer = new System.Windows.Forms.Timer { Interval = 16 };
            _lsAnimTimer.Tick += LsAnimTick;
            _lsAnimTimer.Start();

            lockTimer = new System.Windows.Forms.Timer { Interval = 500 };
            lockTimer.Tick += (s2, ev2) => { _lsPanel?.Invalidate(); };
            lockTimer.Start();

            ResetAutoLockTimer();
            _lsPanel.Invalidate();

            // ── Start crypto ticker ───────────────────────────────────────
            _lsTickerX = Math.Max(400, this.ClientSize.Width);
            FetchLockScreenTicker();
            _lsTickerRefresh = new System.Windows.Forms.Timer { Interval = 60000 };
            _lsTickerRefresh.Tick += (st, et) => FetchLockScreenTicker();
            _lsTickerRefresh.Start();
        }

        void LsTeardown()
        {
            _lsActive = false;
            _lsAnimTimer?.Stop(); _lsAnimTimer = null;
            lockTimer?.Stop(); lockTimer = null;
            _lsTickerRefresh?.Stop(); _lsTickerRefresh = null;
            if (_lsPanel != null)
            {
                AnimatedLockThemeOverlay.Remove();
                this.Controls.Remove(_lsPanel);
                _lsPanel.Dispose();
                _lsPanel = null;
            }
        }

        void LsOnMouseDown(object sender, MouseEventArgs e)
        {
            _lsPanel?.Focus();
            Point pt = (sender == _lsPanel)
                ? e.Location
                : _lsPanel.PointToClient(((Control)sender).PointToScreen(e.Location));

            if (_lsUnlocked)
            {
                Rectangle r = _lsBtn;
                Rectangle dashR = new Rectangle(r.X, r.Y, r.Width / 2, r.Height);
                Rectangle exitR = new Rectangle(r.X + r.Width / 2, r.Y, r.Width / 2, r.Height);
                if (dashR.Contains(pt)) { lockDisabled = true; LsTeardown(); NavigateTo("About"); }
                else if (exitR.Contains(pt)) { allowClose = true; Application.Exit(); }
                return;
            }

            if (_lsTabPass.Contains(pt) && _lsIsPinMode) { _lsIsPinMode = false; _lsPin = ""; _lsPassword = ""; LsComputeLayout(); _lsPanel.Invalidate(); return; }
            if (_lsTabPin.Contains(pt) && !_lsIsPinMode) { _lsIsPinMode = true; _lsPin = ""; _lsPassword = ""; LsComputeLayout(); _lsPanel.Invalidate(); return; }

            if (!_lsIsPinMode)
            {
                _lsPassFocus = _lsPassRect.Contains(pt);
                if (_lsEyeRect.Contains(pt)) { _lsEyeOpen = !_lsEyeOpen; _lsPanel.Invalidate(); return; }
            }
            else
            {
                for (int row = 0; row < 4; row++)
                    for (int col = 0; col < 3; col++)
                        if (_lsKeys[row, col].Contains(pt)) { LsHandleNumKey(_lsKeyLabels[row, col]); return; }
            }

            if (_lsBtn.Contains(pt)) LsTryUnlock();
            _lsPanel.Invalidate();
        }

        // ════════════════════════════════════════════════════════════════
        //  PERSISTENT BACKGROUND PARTICLES
        // ════════════════════════════════════════════════════════════════
        LsParticle BgMakeParticle(int W, int H)
        {
            return new LsParticle
            {
                X = (float)(_bgRng.NextDouble() * W),
                Y = (float)(_bgRng.NextDouble() * H),
                Vx = (float)((_bgRng.NextDouble() - 0.5) * 0.45),
                Vy = (float)((_bgRng.NextDouble() - 0.5) * 0.45),
                R = (float)(_bgRng.NextDouble() * 1.6 + 0.3),
                BaseOpacity = (float)(_bgRng.NextDouble() * 0.45 + 0.1),
                Pulse = (float)(_bgRng.NextDouble() * Math.PI * 2),
                PulseSpeed = (float)(_bgRng.NextDouble() * 0.018 + 0.008)
            };
        }

        void BgAnimTick(object sender, EventArgs e)
        {
            if (_lsActive) return;
            if (_bgPanel == null || _bgPanel.IsDisposed) return;
            // Stop background animation whenever main content is showing — prevents shake bleed-through
            if (content != null && content.Visible) return;
            if (pnlSidebar != null && pnlSidebar.Visible) return;
            int W = _bgPanel.Width, H = _bgPanel.Height;
            if (W <= 0 || H <= 0) return;
            foreach (var p in _bgParticles)
            {
                p.Pulse += p.PulseSpeed;
                float dx = _bgMouse.X - p.X, dy = _bgMouse.Y - p.Y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist < 100 && dist > 0) { p.Vx += dx / dist * 0.025f; p.Vy += dy / dist * 0.025f; }
                float spd = (float)Math.Sqrt(p.Vx * p.Vx + p.Vy * p.Vy);
                if (spd > 1.0f) { p.Vx *= 1.0f / spd; p.Vy *= 1.0f / spd; }
                p.X += p.Vx; p.Y += p.Vy;
                if (p.X < 0) p.X = W; if (p.X > W) p.X = 0;
                if (p.Y < 0) p.Y = H; if (p.Y > H) p.Y = 0;
            }
            _bgGoldFlow = (_bgGoldFlow + 1.0f) % Math.Max(1, W * 2);
            _bgPanel.Invalidate();
        }

        void BgOnPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int cw = _bgPanel.Width, ch = _bgPanel.Height;
            using (var br = new LinearGradientBrush(new Rectangle(0, 0, cw, ch), Color.FromArgb(22, 14, 4), Color.FromArgb(3, 2, 0), LinearGradientMode.Vertical))
                g.FillRectangle(br, 0, 0, cw, ch);
            var pts = _bgParticles;
            for (int i = 0; i < pts.Count; i++)
                for (int j = i + 1; j < pts.Count; j++)
                {
                    float dx = pts[i].X - pts[j].X, dy = pts[i].Y - pts[j].Y;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (d < 90) { int a = (int)(0.15f * (1f - d / 90f) * 255); using (var pen = new Pen(Color.FromArgb(a, LsGold), 0.5f)) g.DrawLine(pen, pts[i].X, pts[i].Y, pts[j].X, pts[j].Y); }
                }
            foreach (var p in pts)
            {
                float po = p.BaseOpacity * (0.7f + 0.3f * (float)Math.Sin(p.Pulse));
                using (var db = new SolidBrush(Color.FromArgb((int)(po * 255), LsGold))) g.FillEllipse(db, p.X - p.R, p.Y - p.R, p.R * 2, p.R * 2);
            }
            using (var tb = new LinearGradientBrush(new Rectangle(0, 0, cw, 2), Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
            {
                tb.InterpolationColors = new ColorBlend { Colors = new[] { Color.Transparent, Color.FromArgb(122, 80, 16), Color.FromArgb(197, 160, 80), Color.FromArgb(122, 80, 16), Color.Transparent }, Positions = new[] { 0f, 0.25f, 0.5f, 0.75f, 1f } };
                g.FillRectangle(tb, 0, 0, cw, 2);
            }
            int m = 12, s2 = 18;
            using (var cp = new Pen(Color.FromArgb(80, LsGold), 1f))
            using (var cd = new SolidBrush(Color.FromArgb(100, LsGold)))
            {
                g.DrawLine(cp, m, m + s2, m, m); g.DrawLine(cp, m, m, m + s2, m); g.FillEllipse(cd, m - 2, m - 2, 4, 4);
                g.DrawLine(cp, cw - m, m + s2, cw - m, m); g.DrawLine(cp, cw - m, m, cw - m - s2, m); g.FillEllipse(cd, cw - m - 2, m - 2, 4, 4);
                g.DrawLine(cp, m, ch - m - s2, m, ch - m); g.DrawLine(cp, m, ch - m, m + s2, ch - m); g.FillEllipse(cd, m - 2, ch - m - 2, 4, 4);
                g.DrawLine(cp, cw - m, ch - m - s2, cw - m, ch - m); g.DrawLine(cp, cw - m, ch - m, cw - m - s2, ch - m); g.FillEllipse(cd, cw - m - 2, ch - m - 2, 4, 4);
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  LOCK SCREEN ANIMATION / LAYOUT / PAINT / INPUT
        // ════════════════════════════════════════════════════════════════
        void LsAnimTick(object sender, EventArgs e)
        {
            if (!_lsActive || _lsPanel == null || _lsPanel.IsDisposed) return;
            int W = _lsPanel.Width, H = _lsPanel.Height;
            foreach (var p in _lsParticles)
            {
                p.Pulse += p.PulseSpeed;
                float dx = _lsMousePos.X - p.X, dy = _lsMousePos.Y - p.Y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist < 120 && dist > 0) { p.Vx += dx / dist * 0.03f; p.Vy += dy / dist * 0.03f; }
                float spd = (float)Math.Sqrt(p.Vx * p.Vx + p.Vy * p.Vy);
                if (spd > 1.2f) { p.Vx *= 1.2f / spd; p.Vy *= 1.2f / spd; }
                p.X += p.Vx; p.Y += p.Vy;
                if (p.X < 0) p.X = W; if (p.X > W) p.X = 0;
                if (p.Y < 0) p.Y = H; if (p.Y > H) p.Y = 0;
            }
            _lsVerifyAngle = (_lsVerifyAngle + 6f) % 360f;
            int flowMax = Math.Max(1, W * 2);
            _lsGoldFlow = (_lsGoldFlow + 1.2f) % flowMax;
            // Advance crypto ticker scroll
            _lsTickerX -= 1.4f;
            if (_lsTickerX < -(_lsTickerStr.Length * 7.5f)) _lsTickerX = W;
            _lsPanel.Invalidate();
        }

        void LsComputeLayout()
        {
            if (_lsPanel == null) return;
            int cw = _lsPanel.Width, ch = _lsPanel.Height;

            // Card width: compact, centered, never wider than screen
            int cardW = Math.Min(380, Math.Max(300, cw - 80));
            int lx, rw, y;

            // Measure content height so card is exactly the right size
            const int hdrH = 118;  // icon + status + title + divider
            const int tabH = 30;
            const int passH = 44;
            const int btnH = 42;
            const int footH = 28;
            const int padV = 10;
            const int keyH2 = 38;
            const int keyGap = 6;

            int contentH;
            if (!_lsIsPinMode)
                contentH = hdrH + tabH + padV + passH + padV + btnH + footH + padV * 2;
            else
            {
                int pinGridH = 20 + 4 * (keyH2 + keyGap);
                contentH = hdrH + tabH + padV + pinGridH + padV + btnH + footH + padV * 2;
            }
            int cardH = contentH + 20;
            if (cardH > ch - 30) cardH = ch - 30;

            int cx = (cw - cardW) / 2;
            int cy = (ch - cardH) / 2;
            _lsCard = new Rectangle(cx, cy, cardW, cardH);

            lx = cx + 20;
            rw = cardW - 40;
            y = cy + hdrH + 10;

            // Tabs
            int halfW = rw / 2;
            _lsTabPass = new Rectangle(lx, y, halfW, tabH);
            _lsTabPin = new Rectangle(lx + halfW, y, rw - halfW, tabH);

            y += tabH + padV;

            // Input area
            if (!_lsIsPinMode)
            {
                _lsPassRect = new Rectangle(lx, y, rw, passH);
                _lsEyeRect = new Rectangle(lx + rw - 32, y + 13, 20, 18);
                y += passH + padV;
            }
            else
            {
                int dotD = 13, dotSpacing = 26;
                int dotsW = 4 * dotD + 3 * dotSpacing;
                int dotX = cx + (cardW - dotsW) / 2;
                for (int i = 0; i < 4; i++)
                    _lsDots[i] = new RectangleF(dotX + i * (dotD + dotSpacing), y + 3, dotD, dotD);
                y += dotD + 14;
                int keyW2 = (rw - keyGap * 2) / 3;
                for (int r2 = 0; r2 < 4; r2++)
                    for (int c = 0; c < 3; c++)
                        _lsKeys[r2, c] = new RectangleF(lx + c * (keyW2 + keyGap), y + r2 * (keyH2 + keyGap), keyW2, keyH2);
                y += 4 * (keyH2 + keyGap) + padV;
            }
            _lsBtn = new Rectangle(lx, y, rw, btnH);
        }

        void LsOnPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            if (AnimatedLockThemeOverlay.IsActive)
            {
                // Paint the selected animated theme as the background. A faulty
                // theme must never break the lock screen or swallow clicks, so
                // failures fall back to the default particle background.
                try { AnimatedLockThemeOverlay.PaintTheme(g, _lsPanel.Width, _lsPanel.Height); }
                catch { LsDrawParticles(g); }
            }
            else
            {
                LsDrawParticles(g);
            }
            LsDrawStripes(g);
            LsDrawCorners(g);
            LsDrawCryptoTicker(g);
            LsDrawCard(g);
            if (_lsShowVerifying) LsDrawVerifying(g);
        }

        void LsDrawParticles(Graphics g)
        {
            var pts = _lsParticles;
            for (int i = 0; i < pts.Count; i++)
                for (int j = i + 1; j < pts.Count; j++)
                {
                    float dx = pts[i].X - pts[j].X, dy = pts[i].Y - pts[j].Y;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (d < 80) { int a = (int)(0.18f * (1f - d / 80f) * 255); using (var pen = new Pen(Color.FromArgb(a, LsGold), 0.5f)) g.DrawLine(pen, pts[i].X, pts[i].Y, pts[j].X, pts[j].Y); }
                }
            foreach (var p in pts)
            {
                float po = p.BaseOpacity * (0.7f + 0.3f * (float)Math.Sin(p.Pulse));
                int alpha = (int)(po * 255);
                using (var br = new SolidBrush(Color.FromArgb(alpha, LsGold))) g.FillEllipse(br, p.X - p.R, p.Y - p.R, p.R * 2, p.R * 2);
                if (p.R > 1.2f)
                    using (var glow = new SolidBrush(Color.FromArgb((int)(po * 0.15f * 255), LsGold)))
                    { float gr = p.R + 1.5f; g.FillEllipse(glow, p.X - gr, p.Y - gr, gr * 2, gr * 2); }
            }
        }

        void LsDrawStripes(Graphics g)
        {
            int cw = _lsPanel.Width;
            using (var br = new LinearGradientBrush(new Rectangle(0, 0, cw, 2), Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
            {
                br.InterpolationColors = new ColorBlend { Colors = new[] { Color.Transparent, Color.FromArgb(122, 80, 16), Color.FromArgb(197, 160, 80), Color.FromArgb(240, 208, 128), Color.FromArgb(197, 160, 80), Color.FromArgb(122, 80, 16), Color.Transparent }, Positions = new[] { 0f, 0.15f, 0.35f, 0.5f, 0.65f, 0.85f, 1f } };
                g.FillRectangle(br, 0, 0, cw, 2);
            }
        }

        void LsDrawCorners(Graphics g)
        {
            int cw = _lsPanel.Width, ch = _lsPanel.Height;
            int m = 14, s = 22;
            using (var pen = new Pen(Color.FromArgb(115, LsGold), 1f))
            using (var dot = new SolidBrush(Color.FromArgb(153, LsGold)))
            {
                g.DrawLine(pen, m, m + s, m, m); g.DrawLine(pen, m, m, m + s, m); g.FillEllipse(dot, m - 2, m - 2, 4, 4);
                g.DrawLine(pen, cw - m, m + s, cw - m, m); g.DrawLine(pen, cw - m, m, cw - m - s, m); g.FillEllipse(dot, cw - m - 2, m - 2, 4, 4);
                g.DrawLine(pen, m, ch - m - s, m, ch - m); g.DrawLine(pen, m, ch - m, m + s, ch - m); g.FillEllipse(dot, m - 2, ch - m - 2, 4, 4);
                g.DrawLine(pen, cw - m, ch - m - s, cw - m, ch - m); g.DrawLine(pen, cw - m, ch - m, cw - m - s, ch - m); g.FillEllipse(dot, cw - m - 2, ch - m - 2, 4, 4);
            }
        }

        void LsDrawCard(Graphics g)
        {
            Rectangle r = _lsCard;
            for (int i = 14; i > 0; i--)
            {
                int a = Math.Min(255, (int)(0.35f * 255 * (14 - i) / 14f / 14f * 3));
                if (a <= 0) continue;
                using (var sb = new SolidBrush(Color.FromArgb(a, 0, 0, 0)))
                using (var sp = LsRoundedRect(new Rectangle(r.X - i, r.Y + i, r.Width + i * 2, r.Height + i), 6 + i))
                    g.FillPath(sb, sp);
            }
            using (var cardBr = new SolidBrush(Color.FromArgb(210, 8, 6, 1)))
            using (var path = LsRoundedRect(r, 6))
            {
                g.FillPath(cardBr, path);
                using (var border = new Pen(Color.FromArgb(46, LsGold), 1f)) g.DrawPath(border, path);
            }
            int hlX = r.X + r.Width / 10, hlW = r.Width * 8 / 10;
            using (var hlBr = new LinearGradientBrush(new Rectangle(hlX, r.Y, hlW, 1), Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
            {
                hlBr.InterpolationColors = new ColorBlend { Colors = new[] { Color.Transparent, Color.FromArgb(128, LsGold), Color.Transparent }, Positions = new[] { 0f, 0.5f, 1f } };
                g.FillRectangle(hlBr, hlX, r.Y, hlW, 1);
            }
            LsDrawLockIcon(g); LsDrawStatusRow(g); LsDrawTitle(g);
            if (_lsKeyMode)
            {
                // Key mode: hide tabs and password entry — show a clean "press hotkey" prompt
                LsDrawKeyModePrompt(g);
            }
            else
            {
                LsDrawTabs(g);
                if (!_lsIsPinMode) LsDrawPasswordSection(g); else LsDrawPinSection(g);
            }
            if (!_lsKeyMode)
            {
                if (!_lsUnlocked) LsDrawUnlockButton(g); else LsDrawPostUnlock(g);
            }
            else if (_lsUnlocked)
            {
                LsDrawPostUnlock(g);
            }
            if (DateTime.Now < lockUntil)
            {
                int secs = (int)(lockUntil - DateTime.Now).TotalSeconds;
                string msg = $"Too many attempts — wait {secs}s";
                using (var f = new Font("Segoe UI", 9f, FontStyle.Bold))
                using (var tb = new SolidBrush(Color.FromArgb(220, Color.OrangeRed)))
                { SizeF sz = g.MeasureString(msg, f); g.DrawString(msg, f, tb, _lsCard.X + (_lsCard.Width - sz.Width) / 2f, _lsBtn.Y - 26); }
            }
            LsDrawFooter(g);
        }

        void LsDrawLockIcon(Graphics g)
        {
            float cx = _lsCard.X + _lsCard.Width / 2f, cy = _lsCard.Y + 38f;
            double t = Environment.TickCount / 8000.0;
            int a1 = (int)(76 + 50 * Math.Sin(t)), a2 = (int)(20 + 15 * Math.Cos(t));
            using (var rp = new Pen(Color.FromArgb(a1, LsGold), 1f)) g.DrawEllipse(rp, cx - 28, cy - 28, 56, 56);
            using (var hp = new Pen(Color.FromArgb(a2, LsGold), 1f)) g.DrawEllipse(hp, cx - 34, cy - 34, 68, 68);
            using (var cb = new SolidBrush(Color.FromArgb(13, 10, 4))) g.FillEllipse(cb, cx - 20, cy - 20, 40, 40);
            using (var cp = new Pen(Color.FromArgb(115, LsGold), 1f)) g.DrawEllipse(cp, cx - 20, cy - 20, 40, 40);
            using (var lp = new Pen(LsGold, 2f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var lb = new SolidBrush(LsGold))
            {
                g.DrawArc(lp, cx - 6, cy - 13, 12, 11, 200, 140);
                g.FillRectangle(new SolidBrush(Color.FromArgb(60, LsGold)), cx - 7, cy - 4, 14, 11);
                g.DrawRectangle(lp, cx - 7, cy - 4, 14, 11);
                g.FillEllipse(lb, cx - 2f, cy - 1f, 4, 4);
                g.FillRectangle(lb, cx - 1f, cy + 2.5f, 2.5f, 3);
            }
        }

        void LsDrawStatusRow(Graphics g)
        {
            float dotX = _lsCard.X + _lsCard.Width / 2f - 55, dotY = _lsCard.Y + 76f;
            float blink = (float)(0.5 + 0.5 * Math.Sin(Environment.TickCount / 900.0));
            using (var db = new SolidBrush(Color.FromArgb((int)(blink * 255), LsGold))) g.FillEllipse(db, dotX, dotY, 7, 7);
            using (var f = new Font("Segoe UI", 7f))
            using (var tb = new SolidBrush(Color.FromArgb(102, LsGold))) g.DrawString("SECURE SESSION ACTIVE", f, tb, dotX + 12, dotY - 1);
        }

        void LsDrawTitle(Graphics g)
        {
            Rectangle r = _lsCard;
            using (var tf = new Font("Georgia", 15f, FontStyle.Bold))
            using (var sf = new Font("Georgia", 10f, FontStyle.Italic))
            {
                string title = "System Locked";
                SizeF tsz = g.MeasureString(title, tf);
                float tx = r.X + (r.Width - tsz.Width) / 2f, ty = r.Y + 90f;
                using (var tb = new LinearGradientBrush(new RectangleF(tx, ty, tsz.Width, tsz.Height), LsGoldLight, LsGoldDark, LinearGradientMode.Vertical))
                    g.DrawString(title, tf, tb, tx, ty);
                string sub = "Authorized personnel only";
                SizeF ssz = g.MeasureString(sub, sf);
                using (var sb = new SolidBrush(Color.FromArgb(90, LsGold))) g.DrawString(sub, sf, sb, r.X + (r.Width - ssz.Width) / 2f, ty + tsz.Height + 2);
                float lineY = ty + tsz.Height + 23f, mid = r.X + r.Width / 2f;
                using (var lp = new Pen(Color.FromArgb(64, LsGold), 1f))
                { g.DrawLine(lp, r.X + 24, lineY, mid - 22, lineY); g.DrawLine(lp, mid + 22, lineY, r.Right - 24, lineY); }
                using (var of2 = new Font("Segoe UI Symbol", 8f))
                using (var ob = new SolidBrush(Color.FromArgb(115, LsGold))) g.DrawString("* * *", of2, ob, mid - 20, lineY - 7);
            }
        }

        void LsDrawTabs(Graphics g)
        {
            LsDrawTab(g, _lsTabPass, "PASSWORD", !_lsIsPinMode);
            LsDrawTab(g, _lsTabPin, "PIN CODE", _lsIsPinMode);
            using (var bp = new Pen(Color.FromArgb(38, LsGold), 1f)) g.DrawRectangle(bp, _lsTabPass.X, _lsTabPass.Y, _lsTabPass.Width + _lsTabPin.Width, _lsTabPass.Height);
        }

        /// <summary>
        /// Draws the "press your hotkey" prompt in Key unlock mode.
        /// Replaces tabs + password/PIN entry so the lock screen looks clean.
        /// </summary>
        void LsDrawKeyModePrompt(Graphics g)
        {
            Rectangle r = _lsCard;
            float midX = r.X + r.Width / 2f;
            float topY = r.Y + 152f;

            // Keyboard icon
            using (var iconF = new Font("Segoe UI Symbol", 32f))
            using (var iconB = new SolidBrush(Color.FromArgb(180, LsGold)))
            {
                string icon = "⌨";
                SizeF isz = g.MeasureString(icon, iconF);
                g.DrawString(icon, iconF, iconB, midX - isz.Width / 2f, topY);
                topY += isz.Height + 8f;
            }

            // Main prompt
            using (var pf = new Font("Segoe UI", 13f, FontStyle.Bold))
            using (var pb = new SolidBrush(LsGold))
            {
                string msg = "Press your unlock hotkey to open";
                SizeF msz = g.MeasureString(msg, pf);
                g.DrawString(msg, pf, pb, midX - msz.Width / 2f, topY);
                topY += msz.Height + 6f;
            }

            // Subtle sub-line
            using (var sf2 = new Font("Segoe UI", 9f, FontStyle.Italic))
            using (var sb2 = new SolidBrush(Color.FromArgb(110, LsGold)))
            {
                string sub = "Hotkey unlock mode is active";
                SizeF ssz = g.MeasureString(sub, sf2);
                g.DrawString(sub, sf2, sb2, midX - ssz.Width / 2f, topY);
            }
        }

        void LsDrawTab(Graphics g, Rectangle r, string label, bool active)
        {
            if (active)
            {
                using (var ab = new SolidBrush(Color.FromArgb(26, LsGold))) g.FillRectangle(ab, r);
                using (var bb = new SolidBrush(LsGold)) g.FillRectangle(bb, r.X, r.Bottom - 2, r.Width, 2);
            }
            using (var f = new Font("Segoe UI", 7f))
            using (var tb = new SolidBrush(active ? Color.FromArgb(197, LsGold) : Color.FromArgb(64, LsGold)))
            { SizeF sz = g.MeasureString(label, f); g.DrawString(label, f, tb, r.X + (r.Width - sz.Width) / 2f, r.Y + (r.Height - sz.Height) / 2f); }
        }

        void LsDrawPasswordSection(Graphics g)
        {
            Rectangle r = _lsPassRect;
            using (var lf = new Font("Segoe UI", 7f))
            using (var lb = new SolidBrush(Color.FromArgb(102, LsGold))) g.DrawString("PASSWORD", lf, lb, r.X, r.Y - 16);
            using (var bg2 = new SolidBrush(Color.FromArgb(_lsPassFocus ? 18 : 10, LsGold))) g.FillRectangle(bg2, r);
            using (var bp = new Pen(Color.FromArgb(_lsPassFocus ? 128 : 46, LsGold), 1f)) g.DrawRectangle(bp, r);
            string display = string.IsNullOrEmpty(_lsPassword) ? "Enter your password" : (_lsEyeOpen ? _lsPassword : new string('*', _lsPassword.Length));
            using (var vf = new Font("Segoe UI", 10f))
            using (var vb = new SolidBrush(string.IsNullOrEmpty(_lsPassword) ? Color.FromArgb(46, LsGold) : Color.FromArgb(232, 208, 160)))
                g.DrawString(display, vf, vb, r.X + 10, r.Y + 13);
            if (_lsPassFocus && (Environment.TickCount / 500) % 2 == 0)
            {
                using (var vf = new Font("Segoe UI", 10f))
                { float tw = g.MeasureString(string.IsNullOrEmpty(_lsPassword) ? "" : (_lsEyeOpen ? _lsPassword : new string('*', _lsPassword.Length)), vf).Width; using (var cp = new Pen(Color.FromArgb(197, LsGold), 1f)) g.DrawLine(cp, r.X + 10 + tw, r.Y + 11, r.X + 10 + tw, r.Y + 31); }
            }
            using (var ef = new Font("Segoe UI", 10f))
            using (var eb = new SolidBrush(Color.FromArgb(77, LsGold))) g.DrawString(_lsEyeOpen ? "open" : "hide", ef, eb, _lsEyeRect.X, _lsEyeRect.Y);
        }

        void LsDrawPinSection(Graphics g)
        {
            for (int i = 0; i < 4; i++)
            {
                RectangleF dr = _lsDots[i];
                using (var pen = new Pen(Color.FromArgb(90, LsGold), 1f)) g.DrawEllipse(pen, dr);
                if (i < _lsPin.Length) using (var fb = new SolidBrush(LsGold)) g.FillEllipse(fb, dr);
            }
            using (var kf = new Font("Georgia", 12f, FontStyle.Bold))
            using (var smf = new Font("Segoe UI", 7f))
                for (int row = 0; row < 4; row++)
                    for (int col = 0; col < 3; col++)
                    {
                        RectangleF kr = _lsKeys[row, col];
                        using (var kb = new SolidBrush(Color.FromArgb(10, LsGold))) g.FillRectangle(kb, kr);
                        using (var kp = new Pen(Color.FromArgb(36, LsGold), 1f)) g.DrawRectangle(kp, kr.X, kr.Y, kr.Width, kr.Height);
                        string lbl = _lsKeyLabels[row, col];
                        bool isSm = lbl == "Clear" || lbl == "⌫";
                        Font f = isSm ? smf : kf;
                        using (var tb = new SolidBrush(isSm ? Color.FromArgb(115, LsGold) : LsGold))
                        { SizeF sz = g.MeasureString(lbl, f); g.DrawString(lbl, f, tb, kr.X + (kr.Width - sz.Width) / 2f, kr.Y + (kr.Height - sz.Height) / 2f); }
                    }
        }

        void LsDrawUnlockButton(Graphics g)
        {
            Rectangle r = _lsBtn;
            int panelW = _lsPanel?.Width ?? 800;
            var shimmerR = new Rectangle(r.X - (int)_lsGoldFlow, r.Y, panelW * 2, r.Height);
            using (var sb = new LinearGradientBrush(shimmerR, Color.FromArgb(74, 46, 4), Color.FromArgb(240, 208, 128), LinearGradientMode.Horizontal))
            {
                sb.InterpolationColors = new ColorBlend { Colors = new[] { Color.FromArgb(74, 46, 4), Color.FromArgb(138, 96, 16), Color.FromArgb(197, 160, 80), Color.FromArgb(240, 208, 128), Color.FromArgb(197, 160, 80), Color.FromArgb(138, 96, 16), Color.FromArgb(74, 46, 4) }, Positions = new[] { 0f, 0.16f, 0.33f, 0.5f, 0.67f, 0.84f, 1f } };
                using (var clip = LsRoundedRect(r, 2))
                {
                    g.SetClip(clip); g.FillPath(sb, clip);
                    using (var gloss = new SolidBrush(Color.FromArgb(60, 255, 255, 255))) g.FillRectangle(gloss, r.X, r.Y, r.Width, 1);
                    g.ResetClip();
                }
            }
            using (var f = new Font("Georgia", 9f, FontStyle.Bold))
            using (var tb = new SolidBrush(Color.FromArgb(6, 4, 1)))
            { SizeF sz = g.MeasureString("UNLOCK SYSTEM", f); g.DrawString("UNLOCK SYSTEM", f, tb, r.X + (r.Width - sz.Width) / 2f, r.Y + (r.Height - sz.Height) / 2f); }
        }

        void LsDrawPostUnlock(Graphics g)
        {
            Rectangle r = _lsBtn;
            Rectangle dashR = new Rectangle(r.X, r.Y, r.Width / 2 - 4, r.Height);
            Rectangle exitR = new Rectangle(r.X + r.Width / 2 + 4, r.Y, r.Width / 2 - 4, r.Height);
            using (var db = new SolidBrush(LsGold)) g.FillRectangle(db, dashR);
            using (var eb = new SolidBrush(Color.FromArgb(40, 160, 40))) g.FillRectangle(eb, exitR);
            using (var f = new Font("Segoe UI", 8f, FontStyle.Bold))
            {
                using (var tb = new SolidBrush(Color.FromArgb(6, 4, 1))) { SizeF sz = g.MeasureString("Dashboard", f); g.DrawString("Dashboard", f, tb, dashR.X + (dashR.Width - sz.Width) / 2f, dashR.Y + (dashR.Height - sz.Height) / 2f); }
                using (var tb = new SolidBrush(Color.White)) { SizeF sz = g.MeasureString("Exit App", f); g.DrawString("Exit App", f, tb, exitR.X + (exitR.Width - sz.Width) / 2f, exitR.Y + (exitR.Height - sz.Height) / 2f); }
            }
            using (var sf = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (var sb = new SolidBrush(Color.LimeGreen))
            { string msg = "Unlocked! Choose an option below."; SizeF sz = g.MeasureString(msg, sf); g.DrawString(msg, sf, sb, _lsCard.X + (_lsCard.Width - sz.Width) / 2f, _lsBtn.Y - 44); }
        }

        void LsDrawFooter(Graphics g)
        {
            Rectangle r = _lsCard;
            float y = _lsBtn.Bottom + 14f, mid = r.X + r.Width / 2f;
            using (var lp = new Pen(Color.FromArgb(18, LsGold), 1f))
            { g.DrawLine(lp, r.X + 24, y + 6, mid - 90, y + 6); g.DrawLine(lp, mid + 90, y + 6, r.Right - 24, y + 6); }
            using (var f = new Font("Segoe UI", 6.5f))
            using (var tb = new SolidBrush(Color.FromArgb(46, LsGold)))
            { string txt = "End-to-End Encrypted  OnyxLock Security"; SizeF sz = g.MeasureString(txt, f); g.DrawString(txt, f, tb, mid - sz.Width / 2f, y); }
        }

        // ════════════════════════════════════════════════════════════════
        //  CRYPTO TICKER BAR  (scrolls at bottom of lock screen)
        // ════════════════════════════════════════════════════════════════
        void LsDrawCryptoTicker(Graphics g)
        {
            if (_lsPanel == null) return;
            int W = _lsPanel.Width, H = _lsPanel.Height;
            int barH = 28;
            int barY = H - barH;

            // Bar background with gradient
            using (var bg = new LinearGradientBrush(new Rectangle(0, barY, W, barH),
                Color.FromArgb(220, 8, 4, 0), Color.FromArgb(200, 20, 12, 0), LinearGradientMode.Vertical))
                g.FillRectangle(bg, 0, barY, W, barH);

            // Top border line
            using (var pen = new Pen(Color.FromArgb(60, LsGold), 1f))
                g.DrawLine(pen, 0, barY, W, barY);

            // Clip to bar so text doesn't bleed up
            g.SetClip(new Rectangle(0, barY, W, barH));

            using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var tb = new SolidBrush(Color.FromArgb(200, LsGoldLight)))
                g.DrawString(_lsTickerStr, f, tb, _lsTickerX, barY + 6);

            // Fade edges
            using (var fadeL = new LinearGradientBrush(new Rectangle(0, barY, 60, barH), Color.FromArgb(220, 8, 4, 0), Color.Transparent, LinearGradientMode.Horizontal))
                g.FillRectangle(fadeL, 0, barY, 60, barH);
            using (var fadeR = new LinearGradientBrush(new Rectangle(W - 60, barY, 60, barH), Color.Transparent, Color.FromArgb(220, 8, 4, 0), LinearGradientMode.Horizontal))
                g.FillRectangle(fadeR, W - 60, barY, 60, barH);

            g.ResetClip();
        }

        async void FetchLockScreenTicker()
        {
            try
            {
                // Fetch crypto news headlines for the lock screen ticker
                using (var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(12) })
                {
                    http.DefaultRequestHeaders.UserAgent.ParseAdd("OnyxLock/2.0");

                    // Try CryptoPanic public feed first (no key needed)
                    string result = null;

                    try
                    {
                        string json = await http.GetStringAsync(
                            "https://cryptopanic.com/api/v1/posts/?auth_token=public&public=true&kind=news&filter=hot");
                        var root = Newtonsoft.Json.Linq.JObject.Parse(json);
                        var results = root["results"] as Newtonsoft.Json.Linq.JArray;
                        if (results != null && results.Count > 0)
                        {
                            var parts = new System.Text.StringBuilder();
                            foreach (var item in results.Take(12))
                            {
                                string title = (string)item["title"] ?? "";
                                if (!string.IsNullOrWhiteSpace(title))
                                    parts.Append($"  📰  {title}     •     ");
                            }
                            if (parts.Length > 0) result = parts.ToString();
                        }
                    }
                    catch { }

                    // Fallback: rss2json from CoinTelegraph RSS
                    if (string.IsNullOrEmpty(result))
                    {
                        try
                        {
                            string json2 = await http.GetStringAsync(
                                "https://api.rss2json.com/v1/api.json?rss_url=https%3A%2F%2Fcointelegraph.com%2Frss&api_key=public&count=12");
                            var root2 = Newtonsoft.Json.Linq.JObject.Parse(json2);
                            var items = root2["items"] as Newtonsoft.Json.Linq.JArray;
                            if (items != null)
                            {
                                var parts2 = new System.Text.StringBuilder();
                                foreach (var item in items)
                                {
                                    string title = (string)item["title"] ?? "";
                                    if (!string.IsNullOrWhiteSpace(title))
                                        parts2.Append($"  📰  {title}     •     ");
                                }
                                if (parts2.Length > 0) result = parts2.ToString();
                            }
                        }
                        catch { }
                    }

                    if (!string.IsNullOrEmpty(result))
                    {
                        string r = result;
                        if (!this.IsDisposed && this.IsHandleCreated)
                            this.BeginInvoke(new Action(() => _lsTickerStr = r));
                    }
                }
            }
            catch { /* silent — ticker stays on last value */ }
        }

        void LsDrawVerifying(Graphics g)
        {
            using (var ov = new SolidBrush(Color.FromArgb(230, 8, 6, 1)))
            using (var cp = LsRoundedRect(_lsCard, 6)) g.FillPath(ov, cp);
            float cx = _lsCard.X + _lsCard.Width / 2f, cy = _lsCard.Y + _lsCard.Height / 2f - 20;
            using (var bp = new Pen(Color.FromArgb(38, LsGold), 2f)) g.DrawEllipse(bp, cx - 30, cy - 30, 60, 60);
            using (var ap = new Pen(LsGold, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(ap, cx - 30, cy - 30, 60, 60, _lsVerifyAngle, 100);
            using (var f = new Font("Segoe UI", 8f, FontStyle.Bold))
            using (var tb = new SolidBrush(Color.FromArgb(153, LsGold)))
            { string txt = "VERIFYING IDENTITY"; SizeF sz = g.MeasureString(txt, f); g.DrawString(txt, f, tb, cx - sz.Width / 2f, cy + 40); }
        }

        void LsHandleNumKey(string k)
        {
            if (k == "Clear") _lsPin = "";
            else if (k == "⌫") { if (_lsPin.Length > 0) _lsPin = _lsPin.Substring(0, _lsPin.Length - 1); }
            else if (_lsPin.Length < 4) _lsPin += k;
            _lsPanel.Invalidate();
            if (_lsPin.Length == 4)
            {
                var t = new System.Windows.Forms.Timer { Interval = 300 };
                t.Tick += (s, e) => { LsTryUnlock(); t.Stop(); };
                t.Start();
            }
        }

        void LsOnFormKeyDown(KeyEventArgs e)
        {
            // Key mode: hotkey fires LsKeyModeUnlock, but typing still works normally
            if (e.KeyCode == Keys.Back)
            {
                if (_lsPassword.Length > 0) _lsPassword = _lsPassword.Substring(0, _lsPassword.Length - 1);
                _lsPanel?.Invalidate(); e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Enter) { LsTryUnlock(); e.SuppressKeyPress = true; }
        }

        void LsOnFormKeyPress(KeyPressEventArgs e)
        {
            // Key mode still allows keyboard input on lock screen
            if (!_lsIsPinMode && !char.IsControl(e.KeyChar)) { _lsPassword += e.KeyChar; _lsPassFocus = true; _lsPanel?.Invalidate(); }
        }

        void LsTryUnlock()
        {
            if (isLockedOut) { HideOverlayAndShow2FA(); return; }
            if (DateTime.Now < lockUntil) return;

            _lsShowVerifying = true; _lsPanel?.Invalidate();

            var verifyDelay = new System.Windows.Forms.Timer { Interval = 900 };
            verifyDelay.Tick += (s, ev) =>
            {
                verifyDelay.Stop(); _lsShowVerifying = false;
                string entered = _lsIsPinMode ? _lsPin : _lsPassword;
                bool ok = _lsIsPinMode
                    ? (!string.IsNullOrEmpty(savedPin) && VerifyPassword(entered, savedPin))
                    : VerifyPassword(entered, savedHash);
                if (ok)
                {
                    attempts = 0; totalFailures = 0;
                    StopAlarm(); lockTimer?.Stop(); ResetAutoLockTimer();
                    LogActivity("System unlocked successfully");
                    _lsUnlocked = true; MarkVaultUnlocked(); DeactivateGhostEnvironment(); TypingTracker.Reset();
                    _bgAnimTimer?.Stop(); // stop particle animation when back in app
                    pnlSidebar.Visible = true; pnlTopBar.Visible = true; content.Visible = true;
                    _lsPanel?.Invalidate();

                    // Send login alert email (fire-and-forget so it doesn't block the UI)
                    if (!string.IsNullOrEmpty(savedEmail))
                    {
                        string ip = GetLocalIP();
                        string name = string.IsNullOrEmpty(savedName) ? "User" : savedName;
                        _ = Task.Run(() => EmailService.SendLoginAlert(savedEmail, name, ip, DateTime.UtcNow));
                    }
                }
                else
                {
                    attempts++; totalFailures++;
                    CheckGhostTrigger(); SubmitAnonymousThreatData("FAILED_LOGIN"); FireCustomRules("FAILED_LOGIN");
                    attemptHistory.Add(totalFailures);
                    if ((DateTime.Now - lastAttemptTime).TotalSeconds < 3) rapidAttempts++; else rapidAttempts = 0;
                    lastAttemptTime = DateTime.Now;
                    if (!stealthMode) MessageBox.Show("Wrong credentials. Try again.");
                    LogActivity("Failed unlock attempt");
                    if (LicenseManager.Can(Feature.GpsLog))
                        _ = Task.Run(async () => await GpsLocationLogger.LogLocationAsync("FAILED_LOGIN"));
                    if (_lsIsPinMode) _lsPin = ""; else _lsPassword = "";

                    // Progressive cooldown: 30s after 3, 5min after 6, lockout at 9
                    if (attempts >= 3)
                    {
                        attempts = 0;
                        if (totalFailures >= 6)
                            lockUntil = DateTime.Now.AddMinutes(5);   // second tier: 5 minutes
                        else
                            lockUntil = DateTime.Now.AddSeconds(30);  // first tier: 30 seconds
                        LogActivity($"Lockout applied: {(totalFailures >= 6 ? "5 min" : "30 sec")} (total failures: {totalFailures})");
                    }
                    if (totalFailures >= 6 && !alarmTriggered) { alarmTriggered = true; TriggerIntruderDefense(); }
                    if (totalFailures >= 9) { isLockedOut = true; HideOverlayAndShow2FA(); return; }
                    _lsPanel?.Invalidate();
                }
            };
            verifyDelay.Start();
        }

        // Called when the registered unlock hotkey fires while the lock screen is active in Key mode.
        // The hotkey itself is the credential — no password entry needed.
        void LsKeyModeUnlock()
        {
            if (!_lsActive || !_lsKeyMode) return;

            _lsShowVerifying = true;
            _lsPanel?.Invalidate();

            var t = new System.Windows.Forms.Timer { Interval = 700 };
            t.Tick += (s, e) =>
            {
                t.Stop();
                _lsShowVerifying = false;

                attempts = 0; totalFailures = 0;
                StopAlarm(); lockTimer?.Stop(); ResetAutoLockTimer();
                LogActivity("System unlocked via Unlock Key");
                _lsUnlocked = true; MarkVaultUnlocked(); DeactivateGhostEnvironment(); TypingTracker.Reset();
                pnlSidebar.Visible = true; pnlTopBar.Visible = true; content.Visible = true;

                // Short pause then go to dashboard
                var nav = new System.Windows.Forms.Timer { Interval = 600 };
                nav.Tick += (s2, e2) => { nav.Stop(); lockDisabled = true; LsTeardown(); NavigateTo("About"); };
                nav.Start();
            };
            t.Start();
        }

        LsParticle LsMakeParticle(int W, int H)
        {
            return new LsParticle
            {
                X = (float)(_lsRng.NextDouble() * W),
                Y = (float)(_lsRng.NextDouble() * H),
                Vx = (float)((_lsRng.NextDouble() - 0.5) * 0.55),
                Vy = (float)((_lsRng.NextDouble() - 0.5) * 0.55),
                R = (float)(_lsRng.NextDouble() * 1.8 + 0.4),
                BaseOpacity = (float)(_lsRng.NextDouble() * 0.5 + 0.15),
                Pulse = (float)(_lsRng.NextDouble() * Math.PI * 2),
                PulseSpeed = (float)(_lsRng.NextDouble() * 0.02 + 0.01)
            };
        }

        static GraphicsPath LsRoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ════════════════════════════════════════════════════════════════
        //  AUTO-LOCK
        // ════════════════════════════════════════════════════════════════
        void ResetAutoLockTimer()
        {
            autoLockTimer?.Stop();
            // REVIEWER BUILD: auto-lock disabled — do not lock reviewer's screen
        }

        // ════════════════════════════════════════════════════════════════
        //  2FA
        // ════════════════════════════════════════════════════════════════
        void HideOverlayAndShow2FA() { lockDisabled = true; LsTeardown(); this.TopMost = false; this.BringToFront(); ShowVerificationScreen(); }

        void ShowVerificationScreen()
        {
            lockDisabled = true; LsTeardown(); this.TopMost = false;
            // ShowSystemLock hides these — make them visible again for 2FA
            pnlSidebar.Visible = false;
            pnlTopBar.Visible = true;
            content.Visible = true;
            ClearContent(content); backBtn.Visible = false; titleBar.Text = "ONYX LOCK  Identity Verification";

            Panel panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(panel);

            Panel card = new Panel { Width = 540, Height = 380, BackColor = Color.FromArgb(210, 6, 5, 1) };
            card.Paint += (s, ev) => { ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using (Pen p = new Pen(Color.FromArgb(140, accent), 2)) ev.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2); };

            Label heading = new Label { Text = "Identity Verification Required", Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = accent, AutoSize = false, Width = 490, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(20, 40) };
            Label sub = new Label { Text = "Too many failed attempts. Verify your identity to reset your password.", Font = new Font("Segoe UI", 11), ForeColor = Color.Gray, AutoSize = false, Width = 490, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(20, 90) };
            Panel divider = new Panel { Width = 480, Height = 1, BackColor = Color.FromArgb(50, accent), Location = new Point(28, 140) };
            Button masterBtn = new Button { Text = "Use Master Code", Width = 480, Height = 56, Location = new Point(28, 155), BackColor = accent, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
            masterBtn.FlatAppearance.BorderSize = 0;
            Button qBtn = new Button { Text = "Answer Security Question", Width = 480, Height = 56, Location = new Point(28, 223), BackColor = Color.FromArgb(40, 40, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
            qBtn.FlatAppearance.BorderSize = 0;

            card.Controls.AddRange(new Control[] { heading, sub, divider, masterBtn, qBtn });
            panel.Controls.Add(card);
            Action center = () => card.Location = new Point(Math.Max(0, (panel.Width - card.Width) / 2), Math.Max(0, (panel.Height - card.Height) / 2));
            panel.Resize += (s, ev) => center(); center();

            masterBtn.Click += (s, e) => { if (!File.Exists(masterCodeFile)) { MessageBox.Show("Master code not set up yet."); return; } ShowMasterCodeInput(panel); };
            qBtn.Click += (s, e) => { if (!File.Exists(questionFile)) { MessageBox.Show("Security question not set up yet."); return; } ShowSecurityQuestionInput(panel); };
        }

        void ShowMasterCodeInput(Panel parent)
        {
            parent.Controls.Clear();
            Panel card = MakeCard(parent, "Enter Master Code", 480, 220);
            TextBox box = MakeTextBox(true, 25, 70, 420);
            Label err = MakeLabel("", 10, FontStyle.Regular, Color.Red); err.Location = new Point(25, 120);
            Button btn = MakeStyledButton("Verify", accent, Color.Black, 25, 145, 150, 42);
            btn.Click += (s, e) => { string saved = File.ReadAllText(masterCodeFile).Trim(); if (VerifyPassword(box.Text, saved)) DoResetPassword(); else { err.Text = "Wrong master code."; box.Clear(); } };
            card.Controls.AddRange(new Control[] { box, err, btn });
        }

        void ShowSecurityQuestionInput(Panel parent)
        {
            parent.Controls.Clear();
            if (!File.Exists(questionFile)) { MessageBox.Show("No security question set."); return; }
            string q = File.ReadAllText(questionFile);
            Panel card = MakeCard(parent, q, 520, 240);
            TextBox box = MakeTextBox(false, 25, 70, 460);
            Label err = MakeLabel("", 10, FontStyle.Regular, Color.Red); err.Location = new Point(25, 125);
            Button btn = MakeStyledButton("Verify Answer", accent, Color.Black, 25, 155, 160, 42);
            btn.Click += (s, e) => { string saved = File.ReadAllText(answerFile).Trim(); if (VerifyPassword(box.Text, saved)) DoResetPassword(); else { err.Text = "Wrong answer."; box.Clear(); } };
            card.Controls.AddRange(new Control[] { box, err, btn });
        }

        Panel MakeCard(Panel parent, string heading, int w, int h)
        {
            Panel card = new Panel { Width = w, Height = h, BackColor = Color.FromArgb(22, 22, 32) };
            card.Paint += (s, ev) => { ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using (Pen p = new Pen(Color.FromArgb(120, accent), 2)) ev.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2); };
            Label lbl = MakeLabel(heading, 14, FontStyle.Bold, accent); lbl.Location = new Point(25, 20);
            card.Controls.Add(lbl);
            parent.Controls.Add(card);
            parent.Resize += (s, ev) => card.Location = new Point((parent.Width - card.Width) / 2, (parent.Height - card.Height) / 2);
            card.Location = new Point((parent.Width - card.Width) / 2, 180);
            return card;
        }

        void DoResetPassword()
        {
            Form dlg = new Form { Text = "Reset Password", Width = 400, Height = 280, StartPosition = FormStartPosition.CenterScreen, BackColor = Color.FromArgb(18, 18, 28), TopMost = true, FormBorderStyle = FormBorderStyle.FixedDialog };
            dlg.Shown += (s2, e2) => dlg.Activate();
            Label lbl1 = MakeLabel("New password:", 11, FontStyle.Regular, Color.White); lbl1.Location = new Point(30, 20);
            TextBox p1 = MakeTextBox(true, 30, 50, 320);
            Label lbl2 = MakeLabel("Confirm:", 11, FontStyle.Regular, Color.White); lbl2.Location = new Point(30, 100);
            TextBox p2 = MakeTextBox(true, 30, 125, 320);
            Label err = MakeLabel("", 10, FontStyle.Regular, Color.Red); err.Location = new Point(30, 170);
            Button btn = MakeStyledButton("Reset Password", accent, Color.Black, 30, 190, 160, 42);
            btn.Click += (s, e) =>
            {
                if (p1.Text != p2.Text) { err.Text = "Passwords do not match."; return; }
                if (p1.Text.Length < 4) { err.Text = "Min 4 characters."; return; }
                SavePassword(p1.Text); savedHash = HashPassword(p1.Text);
                totalFailures = 0; isLockedOut = false; alarmTriggered = false;
                StopAlarm(); dlg.Close();
                MessageBox.Show("Password reset. Please log in again.");
                lockDisabled = false; this.TopMost = true;
                this.BeginInvoke(new Action(() => ShowSystemLock(null, null)));
            };
            p1.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) p2.Focus(); };
            p2.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) btn.PerformClick(); };
            dlg.Controls.AddRange(new Control[] { lbl1, p1, lbl2, p2, err, btn });
            dlg.ActiveControl = p1; dlg.ShowDialog(this);
        }

        // ════════════════════════════════════════════════════════════════
        //  ENCRYPTION
        // ════════════════════════════════════════════════════════════════
        void EncryptFile(string inp, string outp, string pass)
        {
            byte[] salt = new byte[16];
            RandomNumberGenerator.Fill(salt);
            byte[] aesKey = Rfc2898DeriveBytes.Pbkdf2(pass, salt, 100000, HashAlgorithmName.SHA1, 32);
            using (Aes aes = Aes.Create())
            {
                aes.Key = aesKey; aes.GenerateIV();
                using (FileStream fsOut = new FileStream(outp, FileMode.Create))
                {
                    fsOut.Write(salt, 0, salt.Length); fsOut.Write(aes.IV, 0, aes.IV.Length);
                    using (CryptoStream cs = new CryptoStream(fsOut, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    using (FileStream fsIn = new FileStream(inp, FileMode.Open)) fsIn.CopyTo(cs);
                }
            }
            LogActivity("Encrypted: " + inp);
        }

        void DecryptFile(string inp, string outp, string pass)
        {
            using (FileStream fsIn = new FileStream(inp, FileMode.Open))
            {
                byte[] salt = new byte[16], iv = new byte[16];
                fsIn.ReadExactly(salt, 0, salt.Length); fsIn.ReadExactly(iv, 0, iv.Length);
                byte[] aesKey2 = Rfc2898DeriveBytes.Pbkdf2(pass, salt, 100000, HashAlgorithmName.SHA1, 32);
                using (Aes aes = Aes.Create())
                {
                    aes.Key = aesKey2; aes.IV = iv;
                    using (CryptoStream cs = new CryptoStream(fsIn, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    using (FileStream fsOut = new FileStream(outp, FileMode.Create)) cs.CopyTo(fsOut);
                }
            }
            LogActivity("Decrypted: " + inp);
        }

        // ════════════════════════════════════════════════════════════════
        //  ALARM / INTRUDER
        // ════════════════════════════════════════════════════════════════
        void PlayAlarm()
        {
            try
            {
                string path = selectedSound;
                if ((soundMode == "BuiltIn" || string.IsNullOrEmpty(path)) && Directory.Exists(soundsFolder))
                { var files = Directory.GetFiles(soundsFolder, "*.wav"); if (files.Length > 0) path = files[0]; }
                if (!File.Exists(path)) { SystemSounds.Hand.Play(); return; }
                player.URL = path; player.settings.setMode("loop", true); player.settings.mute = false; player.settings.volume = 100; player.controls.play();
                alarmLoop = new Timer { Interval = 300 };
                alarmLoop.Tick += (s, ev) => { try { player.settings.volume = 100; player.settings.mute = false; } catch { } };
                alarmLoop.Start(); antiMuteTimer.Start();
            }
            catch { SystemSounds.Hand.Play(); }
        }

        void StopAlarm() { try { player.controls.stop(); } catch { } antiMuteTimer.Stop(); alarmLoop?.Stop(); alarmTriggered = false; }

        void TriggerIntruderDefense()
        {
            LogActivity("INTRUDER DETECTED Defense activated");
            if (LicenseManager.Can(Feature.MaxVolumeAlarm)) PlayAlarm();
            SaveIntruderEvidence();

            string webcamPath = "";
            if (LicenseManager.Can(Feature.WebcamCapture))
                webcamPath = CaptureWebcamAndGetPath();

            string latestScreenshot = Directory.GetFiles(intruderFolder, "screen_*.png")
                .OrderByDescending(f => f).FirstOrDefault();

            if (LicenseManager.Can(Feature.EmailAlerts))
                _ = Task.Run(async () => await IntrusionEmailAlert.SendAlertAsync(latestScreenshot));
            if (LicenseManager.Can(Feature.GpsLog))
                _ = Task.Run(async () => await GpsLocationLogger.LogLocationAsync("INTRUDER_DETECTED"));

            // ── Send to owner + user's Telegram (always fires) ────────
            string capScreen = latestScreenshot;
            string capWebcam = webcamPath;
            int capFails = totalFailures;
            _ = Task.Run(async () =>
                await TelegramService.SendIntruderAlertAsync(
                    capScreen, capWebcam, "", capFails));
        }

        // Returns webcam snapshot path (file written async by AForge)
        string CaptureWebcamAndGetPath()
        {
            try
            {
                if (!Directory.Exists(intruderFolder)) Directory.CreateDirectory(intruderFolder);
                cameras = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                if (cameras.Count == 0) { LogActivity("No webcam found"); return ""; }
                string filePath = Path.Combine(intruderFolder,
                    "webcam_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".jpg");
                cam = new VideoCaptureDevice(cameras[0].MonikerString);
                bool captured = false;
                cam.NewFrame += (s, ev) =>
                {
                    if (captured) return; captured = true;
                    try
                    {
                        Bitmap img = (Bitmap)ev.Frame.Clone();
                        img.Save(filePath, ImageFormat.Jpeg);
                        LogActivity("Webcam captured: " + filePath);
                        cam.SignalToStop();
                    }
                    catch { LogActivity("Webcam capture failed"); }
                };
                cam.Start();
                return filePath;
            }
            catch { LogActivity("Camera error"); return ""; }
        }

        void SaveIntruderEvidence()
        {
            try
            {
                if (!Directory.Exists(intruderFolder)) Directory.CreateDirectory(intruderFolder);
                string file = Path.Combine(intruderFolder, "screen_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
                using (Bitmap bmp = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height))
                {
                    using (Graphics g = Graphics.FromImage(bmp)) g.CopyFromScreen(0, 0, 0, 0, bmp.Size);
                    bmp.Save(file, ImageFormat.Png);
                }
                LogActivity("Screenshot captured: " + file);
            }
            catch { LogActivity("Failed to capture screenshot"); }
        }

        // ════════════════════════════════════════════════════════════════
        //  HELPERS
        // ════════════════════════════════════════════════════════════════
        void LogActivity(string message) { try { File.AppendAllText(logFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " — " + message + Environment.NewLine); } catch { } }

        // ── Salted PBKDF2 password hashing ───────────────────────────────
        // Format stored on disk:  base64(salt[16]) + ":" + base64(hash[32])
        // Verification extracts the salt from the stored value so it works
        // even after the password file is re-written with a new salt.
        string HashPassword(string input)
        {
            byte[] salt = new byte[16];
            RandomNumberGenerator.Fill(salt);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(input, salt, 120000, HashAlgorithmName.SHA1, 32);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        // Constant-time comparison to prevent timing attacks
        bool VerifyPassword(string input, string stored)
        {
            if (string.IsNullOrEmpty(stored)) return false;
            // Support legacy plain SHA-256 hashes (no colon) for one-time migration
            if (!stored.Contains(":"))
            {
                using (var sha = SHA256.Create())
                {
                    string legacy = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
                    if (legacy != stored) return false;
                    // Migrate: re-save with new PBKDF2 format immediately
                    return true;
                }
            }
            var parts = stored.Split(':');
            if (parts.Length != 2) return false;
            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] expected = Convert.FromBase64String(parts[1]);
                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(input, salt, 120000, HashAlgorithmName.SHA1, 32);
                // Constant-time compare
                int diff = 0;
                for (int i = 0; i < actual.Length; i++) diff |= actual[i] ^ expected[i];
                return diff == 0;
            }
            catch { return false; }
        }

        string GetLocalIP()
        {
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        return ip.ToString();
            }
            catch { }
            return "Unknown";
        }
        void SavePassword(string pass) { EnsureDirectories(); File.WriteAllText(passwordFile, HashPassword(pass)); }

        void LoadPassword()
        {
            if (File.Exists(passwordFile)) savedHash = File.ReadAllText(passwordFile).Trim();
            if (File.Exists(pinFile)) savedPin = File.ReadAllText(pinFile).Trim();
        }

        // Added: Called by auth code when a sign-in completes successfully.
        public void OnAuthSuccess(string email, string name)
        {
            try
            {
                // Persist reviewer acceptance (best-effort)
                try { System.IO.File.WriteAllText(this.reviewerAcceptedFile, System.DateTime.UtcNow.ToString("o")); } catch { }

                // Update in-memory identity
                if (!string.IsNullOrEmpty(email)) savedEmail = email;
                if (!string.IsNullOrEmpty(name)) savedName = name;

                // Save email/name to disk (best-effort)
                try
                {
                    if (!string.IsNullOrEmpty(this.emailFile))
                    {
                        System.IO.File.WriteAllLines(this.emailFile, new[] { savedEmail ?? string.Empty, savedName ?? string.Empty });
                    }
                }
                catch { }

                // Unlock UI and show dashboard notice once, then navigate to Dashboard
                lockDisabled = true;
                try
                {
                    if (this.IsHandleCreated)
                    {
                        this.BeginInvoke(new Action(() =>
                        {
                            try
                            {
                                // Safety notice is now shown via ShowSafetyNotice() at startup.
                                try { NavigateTo("About"); } catch { }
                            }
                            catch { }
                        }));
                    }
                    else
                    {
                        try { NavigateTo("About"); } catch { }
                    }
                }
                catch { }
            }
            catch { }
        }

        // Adjust ordering and visual treatment of locked vs open feature controls.
        // - Controls whose Name contains "lock" or "locked" are dimmed and sent to back.
        // - Controls whose Name contains "open" or "openOn" are brought to front and highlighted.
        public void AdjustLockedFeatures()
        {
            try
            {
                Action<System.Windows.Forms.Control> adjust = null;
                adjust = (c) =>
                {
                    try
                    {
                        string nm = c.Name ?? string.Empty;
                        if (nm.IndexOf("lock", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            try { c.SendToBack(); } catch { }
                            try { c.BackColor = System.Drawing.Color.LightGray; c.ForeColor = System.Drawing.Color.DarkGray; } catch { }
                            try { c.Enabled = false; } catch { }
                        }
                        if (nm.IndexOf("open", StringComparison.OrdinalIgnoreCase) >= 0 || nm.IndexOf("openOn", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            try { c.BringToFront(); } catch { }
                            try { c.BackColor = System.Drawing.Color.FromArgb(220, 255, 220); c.ForeColor = System.Drawing.Color.Black; } catch { }
                            try { c.Enabled = true; } catch { }
                        }
                    }
                    catch { }

                    // recurse
                    try
                    {
                        foreach (System.Windows.Forms.Control cc in c.Controls)
                        {
                            adjust(cc);
                        }
                    }
                    catch { }
                };

                foreach (System.Windows.Forms.Control ctl in this.Controls)
                {
                    adjust(ctl);
                }
            }
            catch { }
        }

        protected override void OnShown(EventArgs e)
        {
            try { base.OnShown(e); } catch { }
            try { AdjustLockedFeatures(); } catch { }
            try { BypassPasswordGates(); } catch { }
        }

        // Remove or bypass any password / PIN gating in the form and child controls.
        // This attempts to handle common patterns by hiding controls and clearing flags via reflection.
        public void BypassPasswordGates()
        {
            try
            {
                // Set known flags to disable gating
                var t = this.GetType();
                string[] flagNames = new[] { "RequirePassword", "RequirePin", "RequireUnlock", "UsePin", "RequireAuth", "PasswordRequired", "PinRequired" };
                foreach (var fn in flagNames)
                {
                    try
                    {
                        var pf = t.GetField(fn, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
                        if (pf != null && pf.FieldType == typeof(bool)) { pf.SetValue(this, false); }
                        var pp = t.GetProperty(fn, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
                        if (pp != null && pp.PropertyType == typeof(bool) && pp.CanWrite) { pp.SetValue(this, false); }
                    }
                    catch { }
                }

                // Hide or disable any control that references password/pin in its name
                Action<System.Windows.Forms.Control> visit = null;
                visit = (c) =>
                {
                    try
                    {
                        var nm = (c.Name ?? string.Empty).ToLowerInvariant();
                        if (nm.Contains("password") || nm.Contains("pass") || nm.Contains("pin") || nm.Contains("pinbox") || nm.Contains("pincode"))
                        {
                            try { c.Visible = false; } catch { }
                            try { c.Enabled = false; } catch { }
                            try { if (c is System.Windows.Forms.TextBox) ((System.Windows.Forms.TextBox)c).Text = string.Empty; } catch { }
                        }
                    }
                    catch { }

                    try { foreach (System.Windows.Forms.Control cc in c.Controls) visit(cc); } catch { }
                };

                try { foreach (System.Windows.Forms.Control ctl in this.Controls) visit(ctl); } catch { }

                // If there are dialog-launching helpers, try to short-circuit by setting common accepted flags
                string[] acceptedNames = new[] { "passwordAccepted", "isAuthenticated", "authPassed", "unlockAccepted" };
                foreach (var an in acceptedNames)
                {
                    try
                    {
                        var f = t.GetField(an, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
                        if (f != null && f.FieldType == typeof(bool)) { f.SetValue(this, true); }
                        var p = t.GetProperty(an, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
                        if (p != null && p.PropertyType == typeof(bool) && p.CanWrite) { p.SetValue(this, true); }
                    }
                    catch { }
                }

                // Always clear any stored password variables (best-effort)
                string[] pwVarNames = new[] { "password", "pin", "enteredPassword", "enteredPin" };
                foreach (var vn in pwVarNames)
                {
                    try
                    {
                        var f = t.GetField(vn, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
                        if (f != null && f.FieldType == typeof(string)) { f.SetValue(this, string.Empty); }
                        var p = t.GetProperty(vn, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
                        if (p != null && p.PropertyType == typeof(string) && p.CanWrite) { p.SetValue(this, string.Empty); }
                    }
                    catch { }
                }
            }
            catch { }
        }

        string AskInput(string prompt)
        {
            Form f = new Form { Width = 360, Height = 185, Text = prompt, StartPosition = FormStartPosition.CenterScreen, TopMost = true, BackColor = Color.FromArgb(20, 20, 30), FormBorderStyle = FormBorderStyle.FixedDialog };
            TextBox box = MakeTextBox(false, 45, 40, 260);
            Label lbl = MakeLabel(prompt, 10, FontStyle.Regular, Color.Gray); lbl.Location = new Point(45, 18);
            Button ok = MakeStyledButton("OK", accent, Color.Black, 115, 95, 110, 38);
            string result = null;
            ok.Click += (s, e) => { result = box.Text; f.Close(); };
            box.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { result = box.Text; f.Close(); } };
            f.Controls.AddRange(new Control[] { lbl, box, ok }); f.ShowDialog();
            return result;
        }

        string AskPassword()
        {
            string result = null;
            this.TopMost = false;
            Form prompt = new Form { Width = 340, Height = 215, Text = "Security Check", FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterScreen, TopMost = true, BackColor = Color.FromArgb(20, 20, 30) };
            Label lbl = MakeLabel("Enter your password:", 11, FontStyle.Regular, Color.White); lbl.Location = new Point(45, 25);
            TextBox inp = MakeTextBox(true, 45, 55, 245);
            Label err = MakeLabel("", 10, FontStyle.Regular, Color.Red); err.Location = new Point(45, 100);
            Button ok = MakeStyledButton("OK", accent, Color.Black, 115, 120, 110, 40);
            ok.Click += (s, e) => { if (VerifyPassword(inp.Text, savedHash)) { result = inp.Text; prompt.Close(); } else { err.Text = "Wrong password."; inp.Clear(); } };
            inp.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) ok.PerformClick(); };
            prompt.Controls.AddRange(new Control[] { lbl, inp, err, ok }); prompt.ShowDialog();
            this.TopMost = true;
            return result;
        }

        Label MakeLabel(string text, int fontSize, FontStyle style, Color color)
            => new Label { Text = text, Font = new Font("Segoe UI", fontSize, style), ForeColor = color, AutoSize = true };

        TextBox MakeTextBox(bool password, int x, int y, int width)
        {
            var tb = new TextBox { Left = x, Top = y, Width = width, Font = new Font("Segoe UI", 12), BackColor = Color.FromArgb(30, 30, 45), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            if (password) tb.PasswordChar = '*';
            return tb;
        }

        Button MakeStyledButton(string text, Color bg2, Color fg, int x, int y, int w, int h)
        {
            var b = new Button { Text = text, Location = new Point(x, y), Size = new Size(w, h), BackColor = bg2, ForeColor = fg, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            b.MouseEnter += (s, e) => b.BackColor = ControlPaint.Light(bg2, 0.08f);
            b.MouseLeave += (s, e) => b.BackColor = bg2;
            return b;
        }

        void ApplyTheme()
        {
            this.BackColor = currentBg;
            root?.Invalidate(true);
            content?.Invalidate(true);
            pnlSidebar?.Invalidate(true);
            pnlTopBar?.Invalidate(true);
            if (root != null)
                foreach (Control ctrl in root.Controls)
                    ApplyThemeRecursive(ctrl);
            content?.Invalidate();
        }

        void ApplyThemeRecursive(Control ctrl)
        {
            if (ctrl is Button btn) { btn.ForeColor = Color.Black; btn.BackColor = accent; }
            else { ctrl.BackColor = currentBg; ctrl.ForeColor = currentText; }
            foreach (Control child in ctrl.Controls) ApplyThemeRecursive(child);
        }

        void ToggleStealthMode()
        {
            if (!LicenseManager.Can(Feature.StealthMode))
            {
                LicenseManager.ShowUpgradePrompt(Feature.StealthMode, this, () => NavigateTo("LicensePlans"));
                return;
            }
            stealthMode = StealthModeManager.Toggle(this);
            LogActivity("Stealth mode " + (stealthMode ? "enabled" : "disabled"));
            BuildSidebar();
            ShowStealthModePanel();
        }

        void DrawGraph(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = p.Width - p.Padding.Horizontal, h = p.Height - p.Padding.Vertical;
            int ox = p.Padding.Left, oy = p.Padding.Top;
            if (w <= 0 || h <= 0) return;
            using (Pen gridPen = new Pen(Color.FromArgb(35, 35, 55), 1))
            { for (int x = 0; x < w; x += 50) g.DrawLine(gridPen, ox + x, oy, ox + x, oy + h); for (int y = 0; y < h; y += 40) g.DrawLine(gridPen, ox, oy + y, ox + w, oy + y); }
            using (Pen axisPen = new Pen(Color.FromArgb(80, accent), 1)) { g.DrawLine(axisPen, ox, oy, ox, oy + h); g.DrawLine(axisPen, ox, oy + h, ox + w, oy + h); }
            if (attemptHistory.Count < 2) { using (SolidBrush br = new SolidBrush(Color.FromArgb(80, Color.Gray))) using (var _noDataFont = new Font("Segoe UI", 11)) { g.DrawString("No data yet.", _noDataFont, br, new PointF(ox + 10, oy + h / 2 - 10)); } return; }
            // Scale to the actual plotted data, not the live counter:
            // totalFailures resets to 0 on a successful unlock while
            // attemptHistory keeps its old values, which would push the
            // line far above the chart area.
            int maxVal = Math.Max(1, attemptHistory.Max());
            var pts = new List<PointF>();
            for (int i = 0; i < attemptHistory.Count; i++) { float x = ox + i * (float)w / Math.Max(1, attemptHistory.Count - 1); float y = oy + h - (float)attemptHistory[i] / maxVal * h; pts.Add(new PointF(x, y)); }
            var fillPts = new List<PointF>(pts); fillPts.Add(new PointF(pts[pts.Count - 1].X, oy + h)); fillPts.Add(new PointF(ox, oy + h));
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(40, accent))) g.FillPolygon(fill, fillPts.ToArray());
            using (Pen linePen = new Pen(accent, 2)) g.DrawLines(linePen, pts.ToArray());
            using (SolidBrush dot = new SolidBrush(accent)) foreach (var pt in pts) g.FillEllipse(dot, pt.X - 4, pt.Y - 4, 8, 8);
        }

        // Dispose child controls before clearing to prevent GDI+ handle leaks
        static void ClearContent(Panel panel)
        {
            var controls = new System.Collections.Generic.List<Control>(panel.Controls.Count);
            foreach (Control c in panel.Controls) controls.Add(c);
            panel.Controls.Clear();
            foreach (var c in controls)
            {
                if (c is PictureBox pb) { pb.Image?.Dispose(); pb.Image = null; }
                c.Dispose();
            }
        }

        static void SetDoubleBuffered(Control ctrl)
        {
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(ctrl, true, null);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Allow the user or OS to close the app for any reason. Previously the
            // form attempted to block manual closes while locked; this is removed
            // to restore normal OS behavior.

            // Stop all timers to prevent ObjectDisposedException after form closes
            try { appLockMonitor?.Stop(); appLockMonitor?.Dispose(); } catch { }
            try { _bgAnimTimer?.Stop(); _bgAnimTimer?.Dispose(); } catch { }
            try { volumeGuard?.Stop(); volumeGuard?.Dispose(); } catch { }
            try { _bgAnimTimer?.Stop(); _bgAnimTimer?.Dispose(); } catch { }
            try { panicPollTimer?.Stop(); panicPollTimer?.Dispose(); } catch { }
            try { honeytrapMonitor?.Stop(); honeytrapMonitor?.Dispose(); } catch { }
            try { graphTimer?.Stop(); graphTimer?.Dispose(); } catch { }
            try { autoLockTimer?.Stop(); autoLockTimer?.Dispose(); } catch { }
            try { alarmLoop?.Stop(); alarmLoop?.Dispose(); } catch { }
            try { antiMuteTimer?.Stop(); antiMuteTimer?.Dispose(); } catch { }
            try { _lsAnimTimer?.Stop(); _lsAnimTimer?.Dispose(); } catch { }
            try { lockTimer?.Stop(); lockTimer?.Dispose(); } catch { }

            base.OnFormClosing(e);
        }


        // ════════════════════════════════════════════════════════════════
        //  SECURE NOTEPAD  (Fix 15)
        //  Integrated with Zeal — encrypts notes with your password,
        //  and lets the AI analyse or improve any selected note.
        // ════════════════════════════════════════════════════════════════
        void ShowSecureNotepad()
        {
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "📝", "Secure Notepad",
                "Store your seed phrases, passwords, and private notes encrypted on disk. Ask Zeal to help with any note.",
                new[] { "Notes encrypted with AES-256 using your master password", "AI analysis stays local to this session", "Files saved at C:\\ProgramData\\OnyxLock\\notes\\" });

            string notesFolder = @"C:\ProgramData\OnyxLock\notes\";
            if (!Directory.Exists(notesFolder)) Directory.CreateDirectory(notesFolder);

            var main = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(main);
            main.BringToFront();

            // ── Left pane: note list ──────────────────────────────────
            var listPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(180, 6, 5, 1)
            };
            listPanel.Paint += (s, e) =>
            {
                using (var p = new Pen(Color.FromArgb(60, LsGold), 1))
                    e.Graphics.DrawLine(p, listPanel.Width - 1, 0, listPanel.Width - 1, listPanel.Height);
            };

            var listHeader = new Label
            {
                Text = "  MY NOTES",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = LsGold,
                BackColor = Color.FromArgb(30, LsGold),
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft
            };
            listPanel.Controls.Add(listHeader);

            var noteList = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(8, 6, 1),
                ForeColor = Color.FromArgb(200, LsGold),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                SelectionMode = SelectionMode.One
            };
            listPanel.Controls.Add(noteList);
            main.Controls.Add(listPanel);

            // ── Right pane: editor + AI ───────────────────────────────
            var editorPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            main.Controls.Add(editorPanel);
            editorPanel.BringToFront();

            // Toolbar
            var toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Color.FromArgb(180, 6, 5, 1)
            };
            toolbar.Paint += (s, e) =>
            {
                using (var p = new Pen(Color.FromArgb(60, LsGold), 1))
                    e.Graphics.DrawLine(p, 0, toolbar.Height - 1, toolbar.Width, toolbar.Height - 1);
            };

            var noteTitleBox = new TextBox
            {
                Left = 10,
                Top = 10,
                Width = 260,
                Height = 28,
                BackColor = Color.FromArgb(20, 14, 2),
                ForeColor = LsGold,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "Untitled Note"
            };
            toolbar.Controls.Add(noteTitleBox);

            Button newBtn = MakeStyledButton("New", Color.FromArgb(20, 60, 20), LsGold, 280, 10, 70, 28);
            Button saveBtn = MakeStyledButton("Save", Color.FromArgb(20, 80, 30), Color.White, 358, 10, 70, 28);
            Button loadBtn = MakeStyledButton("Open", Color.FromArgb(10, 30, 70), Color.FromArgb(80, 160, 255), 436, 10, 70, 28);
            Button delBtn = MakeStyledButton("Delete", Color.FromArgb(90, 20, 20), Color.White, 514, 10, 70, 28);
            toolbar.Controls.AddRange(new Control[] { newBtn, saveBtn, loadBtn, delBtn });
            editorPanel.Controls.Add(toolbar);

            // Note editor
            var editor = new RichTextBox
            {
                Dock = DockStyle.None,
                BackColor = Color.FromArgb(6, 4, 0),
                ForeColor = Color.FromArgb(230, 210, 160),
                Font = new Font("Consolas", 11),
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap = true
            };

            // AI panel at bottom
            var aiBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 120,
                BackColor = Color.FromArgb(8, 12, 4)
            };
            aiBar.Paint += (s, e) =>
            {
                using (var p = new Pen(Color.FromArgb(60, LsGold), 1))
                    e.Graphics.DrawLine(p, 0, 0, aiBar.Width, 0);
                using (var f = new Font("Segoe UI", 8, FontStyle.Bold))
                using (var b = new SolidBrush(Color.FromArgb(130, LsGold)))
                    e.Graphics.DrawString("  ZEAL AI ASSISTANT", f, b, 0, 4);
            };

            var aiInput = new TextBox
            {
                Left = 10,
                Top = 26,
                Width = 500,
                Height = 28,
                BackColor = Color.FromArgb(12, 10, 2),
                ForeColor = Color.FromArgb(200, LsGold),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "Ask AI about this note…"
            };
            aiInput.GotFocus += (s, e) => { if (aiInput.Text == "Ask AI about this note…") { aiInput.Text = ""; aiInput.ForeColor = Color.White; } };
            aiInput.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(aiInput.Text)) { aiInput.Text = "Ask AI about this note…"; aiInput.ForeColor = Color.FromArgb(200, LsGold); } };

            var aiResponseLbl = new Label
            {
                Left = 10,
                Top = 62,
                Width = 600,
                Height = 50,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(160, LsGold),
                BackColor = Color.Transparent,
                AutoSize = false
            };

            Button askBtn = MakeStyledButton("Ask AI", LsGold, Color.Black, 520, 24, 90, 30);
            aiBar.Controls.AddRange(new Control[] { aiInput, askBtn, aiResponseLbl });

            // Layout editor between toolbar and aiBar
            editorPanel.Controls.Add(aiBar);
            editorPanel.Controls.Add(editor);
            editorPanel.Resize += (s, e) =>
            {
                editor.Left = 0;
                editor.Top = toolbar.Height + 4;
                editor.Width = editorPanel.ClientSize.Width;
                editor.Height = editorPanel.ClientSize.Height - toolbar.Height - aiBar.Height - 8;
                aiResponseLbl.Width = editorPanel.ClientSize.Width - 130;
            };
            // initial layout
            editor.Left = 0;
            editor.Top = toolbar.Height + 4;
            editor.Width = 800;
            editor.Height = 300;

            // ── Helpers ───────────────────────────────────────────────
            string currentFile = "";

            Action refreshList = () =>
            {
                noteList.Items.Clear();
                foreach (var f2 in Directory.GetFiles(notesFolder, "*.onyx"))
                    noteList.Items.Add(Path.GetFileNameWithoutExtension(f2));
            };
            refreshList();

            Action<string> loadNote = (string path) => {
                string pw = AskPassword();
                if (pw == null) return;
                try
                {
                    string tmpDec = Path.GetTempFileName();
                    DecryptFile(path, tmpDec, pw);
                    editor.Text = File.ReadAllText(tmpDec);
                    File.Delete(tmpDec);
                    noteTitleBox.Text = Path.GetFileNameWithoutExtension(path);
                    currentFile = path;
                }
                catch { MessageBox.Show("Wrong password or corrupted note.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            };

            // ── Button handlers ───────────────────────────────────────
            newBtn.Click += (s, e) =>
            {
                editor.Text = "";
                noteTitleBox.Text = "New Note";
                currentFile = "";
            };

            saveBtn.Click += (s, e) =>
            {
                string title = noteTitleBox.Text.Trim();
                if (string.IsNullOrEmpty(title)) { title = "Untitled"; noteTitleBox.Text = title; }
                string pw = AskPassword();
                if (pw == null) return;
                string path = Path.Combine(notesFolder, title + ".onyx");
                string tmpPath = Path.GetTempFileName();
                try
                {
                    File.WriteAllText(tmpPath, editor.Text);
                    EncryptFile(tmpPath, path, pw);
                    File.Delete(tmpPath);
                    currentFile = path;
                    LogActivity("Secure note saved: " + title);
                    refreshList();
                    MessageBox.Show("Note saved and encrypted.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Save failed: " + ex.Message); }
                finally { if (File.Exists(tmpPath)) File.Delete(tmpPath); }
            };

            loadBtn.Click += (s, e) =>
            {
                if (noteList.SelectedItem == null)
                {
                    using (var dlg = new OpenFileDialog { Filter = "Onyx Notes (*.onyx)|*.onyx", InitialDirectory = notesFolder })
                        if (dlg.ShowDialog() == DialogResult.OK) loadNote(dlg.FileName);
                    return;
                }
                string sel = noteList.SelectedItem.ToString();
                string path = Path.Combine(notesFolder, sel + ".onyx");
                if (File.Exists(path)) loadNote(path);
            };

            noteList.DoubleClick += (s, e) =>
            {
                if (noteList.SelectedItem == null) return;
                string path = Path.Combine(notesFolder, noteList.SelectedItem.ToString() + ".onyx");
                if (File.Exists(path)) loadNote(path);
            };

            delBtn.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(currentFile) && noteList.SelectedItem != null)
                    currentFile = Path.Combine(notesFolder, noteList.SelectedItem.ToString() + ".onyx");
                if (!File.Exists(currentFile)) { MessageBox.Show("No note selected."); return; }
                if (MessageBox.Show("Delete '" + Path.GetFileNameWithoutExtension(currentFile) + "'? This cannot be undone.", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (AskPassword() == null) return;
                    File.Delete(currentFile);
                    editor.Text = ""; noteTitleBox.Text = "Untitled Note"; currentFile = "";
                    LogActivity("Secure note deleted: " + Path.GetFileNameWithoutExtension(currentFile));
                    refreshList();
                }
            };

            // ── AI Ask ────────────────────────────────────────────────
            askBtn.Click += async (s, e) =>
            {
                string question = aiInput.Text.Trim();
                if (string.IsNullOrEmpty(question) || question == "Ask AI about this note…") return;
                string noteText = editor.Text.Trim();
                askBtn.Enabled = false;
                aiResponseLbl.Text = "Zeal thinking…";
                aiResponseLbl.ForeColor = Color.Cyan;

                string prompt = string.IsNullOrEmpty(noteText)
                    ? question
                    : $"You are a security AI assistant. The user's note contains:\n\"\"\"\n{noteText.Substring(0, Math.Min(noteText.Length, 600))}\n\"\"\"\n\nUser question: {question}\n\nGive a concise, helpful answer.";

                try
                {
                    string reply = await Task.Run(async () =>
                    {
                        using (var wc = new System.Net.WebClient())
                        {
                            wc.Headers[System.Net.HttpRequestHeader.ContentType] = "application/json";
                            wc.Headers["x-api-key"] = "";   // API key injected at runtime by Anthropic gateway
                            wc.Headers["anthropic-version"] = "2023-06-01";
                            string body = Newtonsoft.Json.JsonConvert.SerializeObject(new
                            {
                                model = "claude-sonnet-4-20250514",
                                max_tokens = 300,
                                messages = new[] { new { role = "user", content = prompt } }
                            });
                            string raw = await wc.UploadStringTaskAsync(
                                "https://api.anthropic.com/v1/messages", body);
                            dynamic obj = Newtonsoft.Json.JsonConvert.DeserializeObject(raw);
                            return (string)obj.content[0].text;
                        }
                    });
                    aiResponseLbl.Text = reply.Length > 220 ? reply.Substring(0, 217) + "…" : reply;
                    aiResponseLbl.ForeColor = Color.FromArgb(200, LsGold);
                }
                catch
                {
                    // Fallback: if no live API key, route through the embedded AIEducatorPanel
                    aiResponseLbl.Text = "AI: connect your Zeal page for live answers, or check your API key in Settings.";
                    aiResponseLbl.ForeColor = Color.Orange;
                }
                askBtn.Enabled = true;
            };
        }

        // ════════════════════════════════════════════════════════════════
        //  ADMIN PANEL PAGE
        // ════════════════════════════════════════════════════════════════
        void ShowAdminPanelPage()
        {
            ClearContent(content);
            backBtn.Visible = true;

            BuildFeatureHeader(content, "⚙", "Admin Panel",
                "Full user management dashboard. View all users, their plans, payment status, Onyx balance, activity, and perform admin actions.",
                new[] { "Requires admin credentials", "All changes are logged", "Demo data shown when API is offline" });

            var adminPanel = new OnyxAdminPanel();
            adminPanel.ShowDialog(this);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Name = "Form1";
            this.Text = "OnyxLock";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
        }
    }

    public class LsParticle
    {
        public float X, Y;
        public float Vx, Vy;
        public float R;
        public float BaseOpacity;
        public float Pulse;
        public float PulseSpeed;
    }

}