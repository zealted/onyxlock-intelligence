using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace SecureLockApp
{
    // ── Plan enum ─────────────────────────────────────────────────────────
    public enum LicensePlan { Free = 0, Standard = 1, Pro = 2, Enterprise = 3 }

    // ── Feature enum ──────────────────────────────────────────────────────
    public enum Feature
    {
        // ── Always available (Free+) ──────────────────────────────────────
        PasswordLock,
        FailedAttemptTracking,
        ScreenshotOnBreach,
        AiCipherEducator,

        // ── Quota-limited on Free ─────────────────────────────────────────
        FileEncryption,      // Free: 3/day  |  Standard+: unlimited
        AppLock,             // Free: 2 apps |  Standard+: unlimited
        ActivityLog,         // Free: last 20 lines | Standard+: unlimited

        // ── Standard+ ─────────────────────────────────────────────────────
        PinUnlock,
        CustomUnlockKey,
        AutoLockTimer,
        WebcamCapture,
        MaxVolumeAlarm,
        ActivityLogExport,
        FolderLock,
        SecureShredder,
        StealthMode,
        KeyloggerScanner,
        RiskScoreEngine,
        SecureNotepad,       // AES-256 encrypted notes — Standard+

        // ── Pro+ ──────────────────────────────────────────────────────────
        TwoFactorAuth,
        UsbBlocking,
        AdaptiveLock,
        GhostEnvironment,
        PanicMode,
        EmailAlerts,
        GpsLog,
        ThreatIntelligence,
        CloudVaultBackup,
        MultiDevice,         // 3 devices

        // ── Enterprise only ───────────────────────────────────────────────
        RemoteWipe,
        AdminDashboard,
        WhiteLabel,
        UnlimitedDevices,

        // ── New features ──────────────────────────────────────────────
        TelegramAlerts,      // Standard+: receive Telegram alerts for lock events
        CryptoFeedWatch,     // Free: watch videos  (always free)
        CryptoFeedPost,      // Standard: 3 posts/day | Pro+: unlimited
    }

    public static class LicenseManager
    {
        // ── Constants ─────────────────────────────────────────────────────
        private static readonly string LicenseFile =
            @"C:\ProgramData\OnyxLock\license.dat";

        private static readonly string DailyEncryptCountFile =
            @"C:\ProgramData\OnyxLock\enc_daily.dat";

        // ── State ─────────────────────────────────────────────────────────
        public static LicensePlan Plan { get; private set; } = LicensePlan.Free;
        public static DateTime Expiry { get; private set; } = DateTime.MaxValue;
        public static string PlanName => Plan.ToString();
        public static bool IsExpired => Expiry != DateTime.MaxValue && DateTime.Now > Expiry;

        // Quotas
        public const int FreeAppLockLimit = 2;
        public const int FreeEncryptionsPerDay = 3;
        public const int FreeActivityLogLines = 20;

        // ── Load from disk ────────────────────────────────────────────────
        public static void Load()
        {
            Plan = LicensePlan.Free;
            Expiry = DateTime.MaxValue;

            if (!File.Exists(LicenseFile)) return;

            try
            {
                var lines = File.ReadAllLines(LicenseFile);
                // Line 0: license key (ignored here)
                // Line 1: plan name
                // Line 2: expiry date yyyy-MM-dd
                if (lines.Length >= 2)
                {
                    string rawPlan = lines[1].Trim();
                    if (Enum.TryParse(rawPlan, true, out LicensePlan parsed))
                        Plan = parsed;
                    else if (rawPlan.Equals("Standard", StringComparison.OrdinalIgnoreCase))
                        Plan = LicensePlan.Standard;
                    else if (rawPlan.Equals("Pro", StringComparison.OrdinalIgnoreCase))
                        Plan = LicensePlan.Pro;
                    else if (rawPlan.Equals("Enterprise", StringComparison.OrdinalIgnoreCase))
                        Plan = LicensePlan.Enterprise;
                }
                if (lines.Length >= 3 && DateTime.TryParse(lines[2], out DateTime exp))
                    Expiry = exp;
            }
            catch { /* corrupt file — stay Free */ }

            // Expired paid plans fall back to Free
            if (IsExpired) Plan = LicensePlan.Free;
        }

        // ── Core permission check ─────────────────────────────────────────
        public static bool Can(Feature f)
        {
            if (IsExpired) return IsAlwaysFree(f);

            switch (f)
            {
                // Always available
                case Feature.PasswordLock:
                case Feature.FailedAttemptTracking:
                case Feature.ScreenshotOnBreach:
                case Feature.AiCipherEducator:
                    return true;

                // Quota-limited — always accessible, quota enforced separately
                case Feature.FileEncryption:
                case Feature.AppLock:
                case Feature.ActivityLog:
                    return true;

                // Standard+
                case Feature.PinUnlock:
                case Feature.CustomUnlockKey:
                case Feature.AutoLockTimer:
                case Feature.WebcamCapture:
                case Feature.MaxVolumeAlarm:
                case Feature.ActivityLogExport:
                case Feature.FolderLock:
                case Feature.SecureShredder:
                case Feature.StealthMode:
                case Feature.KeyloggerScanner:
                case Feature.RiskScoreEngine:
                case Feature.SecureNotepad:
                    return Plan >= LicensePlan.Standard;

                // Pro+
                case Feature.TwoFactorAuth:
                case Feature.UsbBlocking:
                case Feature.AdaptiveLock:
                case Feature.GhostEnvironment:
                case Feature.PanicMode:
                case Feature.EmailAlerts:
                case Feature.GpsLog:
                case Feature.ThreatIntelligence:
                case Feature.CloudVaultBackup:
                case Feature.MultiDevice:
                    return Plan >= LicensePlan.Pro;

                // Enterprise only
                case Feature.RemoteWipe:
                case Feature.AdminDashboard:
                case Feature.WhiteLabel:
                case Feature.UnlimitedDevices:
                    return Plan >= LicensePlan.Enterprise;

                // New features
                case Feature.TelegramAlerts:
                    return Plan >= LicensePlan.Standard;

                case Feature.CryptoFeedWatch:
                    return true; // everyone can watch

                case Feature.CryptoFeedPost:
                    return Plan >= LicensePlan.Standard; // posting requires Standard+

                default:
                    return false;
            }
        }

        // ── Quota helpers ─────────────────────────────────────────────────

        /// <summary>Returns true if the user can encrypt a file right now.</summary>
        public static bool CanEncryptNow(out int used, out int limit)
        {
            if (Plan >= LicensePlan.Standard) { used = 0; limit = -1; return true; }

            limit = FreeEncryptionsPerDay;
            used = GetDailyEncryptCount();
            return used < limit;
        }

        /// <summary>Increments the daily encryption counter.</summary>
        public static void RecordEncryption()
        {
            if (Plan >= LicensePlan.Standard) return;
            int count = GetDailyEncryptCount() + 1;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DailyEncryptCountFile)!);
                File.WriteAllText(DailyEncryptCountFile,
                    DateTime.Now.ToString("yyyy-MM-dd") + "|" + count);
            }
            catch { }
        }

        private static int GetDailyEncryptCount()
        {
            try
            {
                if (!File.Exists(DailyEncryptCountFile)) return 0;
                var parts = File.ReadAllText(DailyEncryptCountFile).Split('|');
                if (parts.Length != 2) return 0;
                if (!DateTime.TryParse(parts[0], out DateTime d)) return 0;
                if (d.Date != DateTime.Today) return 0; // reset on new day
                return int.TryParse(parts[1], out int n) ? n : 0;
            }
            catch { return 0; }
        }

        /// <summary>
        /// Returns true if the user can add another locked app.
        /// currentCount = lockedApps.Count BEFORE adding the new entry.
        /// </summary>
        public static bool CanAddLockedApp(int currentCount)
        {
            if (Plan >= LicensePlan.Standard) return true;
            return currentCount < FreeAppLockLimit;
        }

        /// <summary>
        /// Max lines to show in the activity log for this plan.
        /// Returns -1 for unlimited.
        /// </summary>
        public static int ActivityLogLineLimit =>
            Plan >= LicensePlan.Standard ? -1 : FreeActivityLogLines;

        /// <summary>
        /// Daily video post limit. 0 = cannot post, -1 = unlimited.
        /// Free=0, Standard=3/day, Pro/Enterprise=unlimited.
        /// </summary>
        public static int VideoPostDailyLimit =>
            Plan == LicensePlan.Free ? 0 :
            Plan == LicensePlan.Standard ? 3 : -1;

        /// <summary>
        /// Returns how many videos the user has posted today (reads from disk counter).
        /// </summary>
        public static int GetTodayPostCount()
        {
            try
            {
                string path = @"C:\ProgramData\OnyxLockideo_posts_today.dat";
                if (!File.Exists(path)) return 0;
                var parts = File.ReadAllText(path).Split('|');
                if (parts.Length != 2) return 0;
                if (!DateTime.TryParse(parts[0], out DateTime d) || d.Date != DateTime.Today) return 0;
                return int.TryParse(parts[1], out int n) ? n : 0;
            }
            catch { return 0; }
        }

        /// <summary>Increments the today post counter.</summary>
        public static void RecordVideoPost()
        {
            try
            {
                string path = @"C:\ProgramData\OnyxLockideo_posts_today.dat";
                int count = GetTodayPostCount() + 1;
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, DateTime.Today.ToString("yyyy-MM-dd") + "|" + count);
            }
            catch { }
        }

        /// <summary>Returns true if user can post a video right now.</summary>
        public static bool CanPostVideo(out string reason)
        {
            reason = "";
            if (Plan == LicensePlan.Free)
            {
                reason = "Free plan cannot post videos. Upgrade to Standard to post up to 3 videos/day.";
                return false;
            }
            if (Plan == LicensePlan.Standard)
            {
                int used = GetTodayPostCount();
                if (used >= 3)
                {
                    reason = $"Standard plan: daily limit of 3 posts reached ({used}/3). Resets at midnight. Upgrade to Pro for unlimited posts.";
                    return false;
                }
            }
            return true;
        }

        // ── Upgrade prompt ────────────────────────────────────────────────

        /// <summary>
        /// Shows a consistent "upgrade required" dialog and optionally opens
        /// the License Plans page.
        /// Returns DialogResult.OK if the user clicked "Upgrade Now".
        /// </summary>
        public static DialogResult ShowUpgradePrompt(
            Feature f, IWin32Window owner, Action openPlansPage = null)
        {
            string required = RequiredPlanFor(f).ToString();
            string featureTxt = FriendlyName(f);

            var dlg = new Form
            {
                Text = "Upgrade Required",
                Width = 420,
                Height = 230,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(12, 8, 2),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                TopMost = true,
            };

            // Gold top accent line
            var topLine = new Panel
            {
                Dock = DockStyle.Top,
                Height = 3,
                BackColor = Color.FromArgb(197, 160, 80),
            };

            var icon = new Label
            {
                Text = "🔒",
                Font = new Font("Segoe UI", 22f),
                ForeColor = Color.FromArgb(197, 160, 80),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(24, 20),
            };

            var title = new Label
            {
                Text = featureTxt + " requires " + required + " plan",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(197, 160, 80),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(70, 22),
            };

            var sub = new Label
            {
                Text = "Your current plan: " + PlanName + "\n"
                          + "Upgrade to " + required + " or higher to unlock this feature.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(170, 160, 140),
                BackColor = Color.Transparent,
                Size = new Size(370, 40),
                Location = new Point(70, 46),
            };

            var upgradeBtn = new Button
            {
                Text = "Upgrade Now  →",
                Location = new Point(70, 106),
                Size = new Size(160, 34),
                BackColor = Color.FromArgb(197, 160, 80),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.OK,
            };
            upgradeBtn.FlatAppearance.BorderSize = 0;

            var cancelBtn = new Button
            {
                Text = "Maybe Later",
                Location = new Point(240, 106),
                Size = new Size(120, 34),
                BackColor = Color.FromArgb(30, 197, 160, 80),
                ForeColor = Color.FromArgb(197, 160, 80),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel,
            };
            cancelBtn.FlatAppearance.BorderColor = Color.FromArgb(60, 197, 160, 80);
            cancelBtn.FlatAppearance.BorderSize = 1;

            dlg.Controls.AddRange(new Control[] { topLine, icon, title, sub, upgradeBtn, cancelBtn });
            dlg.AcceptButton = upgradeBtn;
            dlg.CancelButton = cancelBtn;

            upgradeBtn.Click += (s, e) => openPlansPage?.Invoke();

            return dlg.ShowDialog(owner);
        }

        // ── Sidebar item locking helper ───────────────────────────────────

        /// <summary>
        /// Call from NavigateTo() before showing a page. Returns false and
        /// shows the upgrade dialog if the user cannot access the feature.
        /// </summary>
        public static bool CheckAndPrompt(
            Feature f, IWin32Window owner, Action openPlansPage = null)
        {
            if (Can(f)) return true;
            ShowUpgradePrompt(f, owner, openPlansPage);
            return false;
        }

        // ── Internal helpers ──────────────────────────────────────────────
        private static bool IsAlwaysFree(Feature f) =>
            f == Feature.PasswordLock ||
            f == Feature.FailedAttemptTracking ||
            f == Feature.ScreenshotOnBreach ||
            f == Feature.AiCipherEducator ||
            f == Feature.FileEncryption ||
            f == Feature.AppLock ||
            f == Feature.ActivityLog;

        public static LicensePlan RequiredPlanFor(Feature f)
        {
            switch (f)
            {
                case Feature.PasswordLock:
                case Feature.FailedAttemptTracking:
                case Feature.ScreenshotOnBreach:
                case Feature.AiCipherEducator:
                case Feature.FileEncryption:
                case Feature.AppLock:
                case Feature.ActivityLog:
                    return LicensePlan.Free;

                case Feature.PinUnlock:
                case Feature.CustomUnlockKey:
                case Feature.AutoLockTimer:
                case Feature.WebcamCapture:
                case Feature.MaxVolumeAlarm:
                case Feature.ActivityLogExport:
                case Feature.FolderLock:
                case Feature.SecureShredder:
                case Feature.StealthMode:
                case Feature.KeyloggerScanner:
                case Feature.RiskScoreEngine:
                case Feature.SecureNotepad:
                    return LicensePlan.Standard;

                case Feature.TwoFactorAuth:
                case Feature.UsbBlocking:
                case Feature.AdaptiveLock:
                case Feature.GhostEnvironment:
                case Feature.PanicMode:
                case Feature.EmailAlerts:
                case Feature.GpsLog:
                case Feature.ThreatIntelligence:
                case Feature.CloudVaultBackup:
                case Feature.MultiDevice:
                    return LicensePlan.Pro;

                default:
                    return LicensePlan.Enterprise;
            }
        }

        public static string FriendlyName(Feature f)
        {
            switch (f)
            {
                case Feature.PasswordLock: return "Password Lock Screen";
                case Feature.FailedAttemptTracking: return "Failed-Attempt Tracking";
                case Feature.ScreenshotOnBreach: return "Screenshot on Breach";
                case Feature.AiCipherEducator: return "AI Cipher Educator";
                case Feature.FileEncryption: return "File Encryption";
                case Feature.AppLock: return "App Blocker";
                case Feature.ActivityLog: return "Activity Log";
                case Feature.PinUnlock: return "PIN Unlock";
                case Feature.CustomUnlockKey: return "Custom Unlock Key";
                case Feature.AutoLockTimer: return "Auto-Lock Timer";
                case Feature.WebcamCapture: return "Webcam Intruder Capture";
                case Feature.MaxVolumeAlarm: return "Max-Volume Alarm";
                case Feature.ActivityLogExport: return "Activity Log Export";
                case Feature.FolderLock: return "Folder Hide & Lock";
                case Feature.SecureShredder: return "Secure File Shredder";
                case Feature.StealthMode: return "Stealth Mode";
                case Feature.KeyloggerScanner: return "Keylogger Scanner";
                case Feature.RiskScoreEngine: return "Risk Score Engine";
                case Feature.TwoFactorAuth: return "2-Factor Authentication";
                case Feature.UsbBlocking: return "USB Device Blocking";
                case Feature.AdaptiveLock: return "Adaptive Lock (ML Risk)";
                case Feature.GhostEnvironment: return "Ghost Environment Decoy";
                case Feature.PanicMode: return "Panic Mode";
                case Feature.EmailAlerts: return "Email Alerts on Intrusion";
                case Feature.GpsLog: return "GPS Location Log";
                case Feature.ThreatIntelligence: return "Threat Intelligence";
                case Feature.CloudVaultBackup: return "Cloud Vault Backup";
                case Feature.MultiDevice: return "Multi-Device (3 devices)";
                case Feature.RemoteWipe: return "Remote Wipe Trigger";
                case Feature.AdminDashboard: return "Admin Dashboard";
                case Feature.WhiteLabel: return "White-Label / Custom Brand";
                case Feature.UnlimitedDevices: return "Unlimited Devices";
                default: return f.ToString();
            }
        }

        // ── Plan display colour (matches UI) ─────────────────────────────
        public static Color PlanColor =>
            Plan == LicensePlan.Enterprise ? Color.FromArgb(80, 180, 255) :
            Plan == LicensePlan.Pro ? Color.FromArgb(77, 255, 110) :
            Plan == LicensePlan.Standard ? Color.FromArgb(212, 175, 55) :
                                             Color.FromArgb(160, 160, 160);
    }
}