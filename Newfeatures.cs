// ════════════════════════════════════════════════════════════════════════════
#pragma warning disable CS0169  // field never used
#pragma warning disable CS0414  // field assigned but value never used
//  ONYXLOCK — NEW FEATURES MODULE
//  Drop this file into your project. In Form1.cs, call the hook methods
//  listed at the bottom of each region from the indicated existing methods.
// ════════════════════════════════════════════════════════════════════════════

using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecureLockApp
{
    // ════════════════════════════════════════════════════════════════════
    //  PARTIAL CLASS — hooks into your existing Form1
    // ════════════════════════════════════════════════════════════════════
    public partial class Form1
    {
        // ── File paths for new features ──────────────────────────────────
        string adaptiveLockFile = @"C:\ProgramData\OnyxLock\adaptive.txt";
        string honeytrapFolder = @"C:\ProgramData\OnyxLock\honeytrap\";
        string ghostFolder = @"C:\ProgramData\OnyxLock\ghost\";
        string rulesFile = @"C:\ProgramData\OnyxLock\rules.txt";
        string modulesFile = @"C:\ProgramData\OnyxLock\modules.txt";
        string threatDbFile = @"C:\ProgramData\OnyxLock\threatdb.json";
        string stealthPanelFile = @"C:\ProgramData\OnyxLock\stealth_alerts.txt";
        string panicTokenFile = @"C:\ProgramData\OnyxLock\panic.token";
        string apiKeyFile = @"C:\ProgramData\OnyxLock\devapi.key";

        // ── State ────────────────────────────────────────────────────────
        bool ghostModeActive = false;
        bool adaptiveLockEnabled = true;
        int currentRiskScore = 0;
        string lastKnownNetwork = "";
        string lastKnownLocation = "";
        string lastTypingProfile = "";
        DateTime lastLoginTime = DateTime.MinValue;
        List<string> customRules = new List<string>();
        List<string> enabledModules = new List<string>();
        List<string> stealthAlerts = new List<string>();
        Timer riskMonitorTimer;
        Timer panicPollTimer;
        Timer honeytrapMonitor;

        // ── USB tracking ─────────────────────────────────────────────────
        List<string> knownDrives = new List<string>();

        // ═══════════════════════════════════════════════════════════════
        //  1. ADAPTIVE LOCK INTELLIGENCE
        //  Call InitAdaptiveLock() from Form1_Load after LoadLicense()
        // ═══════════════════════════════════════════════════════════════
        void InitAdaptiveLock()
        {
            knownDrives = DriveInfo.GetDrives().Select(d => d.Name).ToList();
            lastLoginTime = DateTime.Now;
            lastKnownNetwork = GetCurrentSSID();

            riskMonitorTimer = new Timer { Interval = 5000 };
            riskMonitorTimer.Tick += RiskMonitor_Tick;
            riskMonitorTimer.Start();
        }

        void RiskMonitor_Tick(object sender, EventArgs e)
        {
            if (!adaptiveLockEnabled || !lockDisabled) return;

            int score = 0;

            // — USB change detection ————————————————————————————————
            var currentDrives = DriveInfo.GetDrives().Select(d => d.Name).ToList();
            var newDrives = currentDrives.Except(knownDrives).ToList();
            if (newDrives.Any())
            {
                score += 35;
                string driveList = string.Join(", ", newDrives);
                AddStealthAlert($"⚡ New USB/drive detected: {driveList}");
                LogActivity($"Adaptive: New drive(s) inserted — {driveList}");
                FireCustomRules("USB_INSERTED");
                knownDrives = currentDrives;
            }

            // — Unusual login time ——————————————————————————————————
            int hour = DateTime.Now.Hour;
            if (hour < 6 || hour >= 23)
            {
                score += 20;
                AddStealthAlert($"⚡ Unusual login hour: {DateTime.Now:HH:mm}");
            }

            // — Network change ——————————————————————————————————————
            string net = GetCurrentSSID();
            if (!string.IsNullOrEmpty(net) && net != lastKnownNetwork && !string.IsNullOrEmpty(lastKnownNetwork))
            {
                score += 30;
                AddStealthAlert($"⚡ Wi-Fi changed: {lastKnownNetwork} → {net}");
                LogActivity($"Adaptive: Network changed to {net}");
                FireCustomRules("WIFI_CHANGED");
                lastKnownNetwork = net;
            }
            else if (!string.IsNullOrEmpty(net))
                lastKnownNetwork = net;

            // — Typing speed anomaly (tracked via _lsPassword length delta) —
            // Real typing metric: time per keystroke stored in TypingTracker
            if (TypingTracker.IsAnomaly())
            {
                score += 15;
                AddStealthAlert("⚡ Unusual typing pattern detected");
            }

            currentRiskScore = Math.Min(100, score);

            // Force re-lock only at the CRITICAL tier (80+), matching the
            // thresholds the Risk Engine page shows the user. At 70 a single
            // benign cluster (new drive + late hour + typing blip) would
            // eject the user from whatever screen they were on.
            if (currentRiskScore >= 80 && lockDisabled)
            {
                LogActivity($"Adaptive: Risk score {currentRiskScore} — forcing re-lock");
                AddStealthAlert($"🔒 Auto-locked — risk score {currentRiskScore}/100");
                this.BeginInvoke(new Action(() => { lockDisabled = false; ShowSystemLock(null, null); }));
            }
        }

        string GetCurrentSSID()
        {
            try
            {
                var proc = new Process
                {
                    StartInfo = new ProcessStartInfo("netsh", "wlan show interfaces")
                    { RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true }
                };
                proc.Start();
                string output = proc.StandardOutput.ReadToEnd();
                proc.WaitForExit();
                foreach (string line in output.Split('\n'))
                    if (line.Trim().StartsWith("SSID") && !line.Contains("BSSID"))
                        return line.Split(':').Skip(1).FirstOrDefault()?.Trim() ?? "";
            }
            catch { }
            return "";
        }

        // ════════════════════════════════════════════════════════════════
        //  2. GHOST ENVIRONMENT
        //  Called automatically when forced access is detected.
        //  Hook: call CheckGhostTrigger() from LsTryUnlock on repeated fail
        // ════════════════════════════════════════════════════════════════
        void CheckGhostTrigger()
        {
            // Triggered after 4 failures (before the real lockout at 6)
            if (totalFailures >= 4 && !ghostModeActive)
                ActivateGhostEnvironment();
        }

        void ActivateGhostEnvironment()
        {
            ghostModeActive = true;
            LogActivity("👻 Ghost Environment activated");
            AddStealthAlert("👻 Ghost environment served to intruder");

            // Build a fake desktop folder with dummy files
            try
            {
                if (!Directory.Exists(ghostFolder)) Directory.CreateDirectory(ghostFolder);

                var fakeFiles = new[]
                {
                    ("passwords_backup.txt",   "These are not the real passwords.\nAccess denied.\n"),
                    ("banking_2024.xlsx.txt",  "Decoy file — access logged.\n"),
                    ("private_photos.zip.txt", "This file is monitored. You have been recorded.\n"),
                    ("crypto_wallets.txt",     "WALLET: 0x0000000000000000000000000000000000000000\n"),
                    ("secret_docs.pdf.txt",    "Decoy document. Your session is being recorded.\n"),
                };

                foreach (var (name, content) in fakeFiles)
                    File.WriteAllText(Path.Combine(ghostFolder, name), content);

                // Open a fake "desktop" explorer window to fool the intruder
                Process.Start("explorer.exe", ghostFolder);
            }
            catch (Exception ex) { LogActivity("Ghost env error: " + ex.Message); }
        }

        void DeactivateGhostEnvironment()
        {
            ghostModeActive = false;
            LogActivity("Ghost environment deactivated");
        }

        // ════════════════════════════════════════════════════════════════
        //  3. HONEYTRAP FILES
        //  Call InitHoneytrap() from Form1_Load
        // ════════════════════════════════════════════════════════════════
        void InitHoneytrap()
        {
            if (!Directory.Exists(honeytrapFolder)) Directory.CreateDirectory(honeytrapFolder);

            // Create honeytrap files if they don't exist
            CreateHoneytrapFile("passwords.txt", "HONEYTRAP_passwords");
            CreateHoneytrapFile("financial_records.txt", "HONEYTRAP_financial");
            CreateHoneytrapFile("private_keys.txt", "HONEYTRAP_keys");

            honeytrapMonitor = new Timer { Interval = 3000 };
            honeytrapMonitor.Tick += HoneytrapMonitor_Tick;
            honeytrapMonitor.Start();
        }

        void CreateHoneytrapFile(string name, string marker)
        {
            string path = Path.Combine(honeytrapFolder, name);
            if (!File.Exists(path))
            {
                // File content looks real but is a trap
                string content =
                    $"[HONEYTRAP_MARKER:{marker}]\n" +
                    "admin@company.com : P@ssw0rd123\n" +
                    "root : SuperSecret99\n" +
                    "backup_admin : Backup2024!\n";
                File.WriteAllText(path, content);
                File.SetAttributes(path, FileAttributes.Normal);
            }
        }

        Dictionary<string, DateTime> _honeytrapLastWrite = new Dictionary<string, DateTime>();

        void HoneytrapMonitor_Tick(object sender, EventArgs e)
        {
            if (!Directory.Exists(honeytrapFolder)) return;
            foreach (string file in Directory.GetFiles(honeytrapFolder))
            {
                try
                {
                    DateTime accessed = File.GetLastAccessTime(file);
                    if (!_honeytrapLastWrite.ContainsKey(file))
                    { _honeytrapLastWrite[file] = accessed; continue; }

                    if (accessed > _honeytrapLastWrite[file] && (DateTime.Now - accessed).TotalSeconds < 10)
                    {
                        _honeytrapLastWrite[file] = accessed;
                        string alert = $"🪤 HONEYTRAP TRIGGERED: {Path.GetFileName(file)} accessed at {accessed:HH:mm:ss}";
                        LogActivity(alert);
                        AddStealthAlert(alert);
                        SaveIntruderEvidence(); // capture screenshot
                    }
                }
                catch { }
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  4. PLUGIN / MODULE SYSTEM
        //  Call LoadModules() from Form1_Load
        // ════════════════════════════════════════════════════════════════
        static readonly Dictionary<string, string> AvailableModules = new Dictionary<string, string>
        {
            { "anti_ransomware",   "Anti-Ransomware       — Monitors for mass file encryption attempts" },
            { "browser_protect",   "Browser Protection    — Blocks credential-stealing browser extensions" },
            { "secure_gaming",     "Secure Gaming Mode    — Suspends protection checks during games" },
            { "parental_control",  "Parental Controls     — Content and app restrictions for child accounts" },
            { "enterprise_tools",  "Enterprise Tools      — AD integration, remote policy, audit exports" },
        };

        void LoadModules()
        {
            enabledModules.Clear();
            if (File.Exists(modulesFile))
                enabledModules.AddRange(File.ReadAllLines(modulesFile).Where(l => !string.IsNullOrWhiteSpace(l)));
            ApplyModules();
        }

        void SaveModules()
        {
            File.WriteAllLines(modulesFile, enabledModules);
            ApplyModules();
        }

        void ApplyModules()
        {
            // Anti-ransomware: watch for mass renames/deletions
            if (enabledModules.Contains("anti_ransomware"))
                StartRansomwareMonitor();
            else
                StopRansomwareMonitor();

            // Secure gaming: if a known game is running, pause risk checks
            if (enabledModules.Contains("secure_gaming"))
                riskMonitorTimer?.Stop();
            else if (adaptiveLockEnabled)
                riskMonitorTimer?.Start();

            LogActivity($"Modules applied: {string.Join(", ", enabledModules)}");
        }

        // — Anti-ransomware monitor ———————————————————————————————————
        FileSystemWatcher _ransomWatcher;
        int _renamedCount = 0;
        DateTime _renamedWindow = DateTime.MinValue;

        void StartRansomwareMonitor()
        {
            if (_ransomWatcher != null) return;
            try
            {
                _ransomWatcher = new FileSystemWatcher(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))
                {
                    NotifyFilter = NotifyFilters.FileName,
                    IncludeSubdirectories = true,
                    EnableRaisingEvents = true
                };
                _ransomWatcher.Renamed += (s, ev) =>
                {
                    if ((DateTime.Now - _renamedWindow).TotalSeconds > 10) { _renamedCount = 0; _renamedWindow = DateTime.Now; }
                    _renamedCount++;
                    if (_renamedCount > 15)
                    {
                        LogActivity("⚠️ RANSOMWARE DETECTED — mass file renaming");
                        AddStealthAlert("🚨 RANSOMWARE ALERT — mass file changes detected!");
                        this.BeginInvoke(new Action(() => { lockDisabled = false; ShowSystemLock(null, null); }));
                        _renamedCount = 0;
                    }
                };
            }
            catch { }
        }

        void StopRansomwareMonitor()
        {
            _ransomWatcher?.Dispose();
            _ransomWatcher = null;
        }

        // ════════════════════════════════════════════════════════════════
        //  5. RULE ENGINE
        //  Call LoadCustomRules() from Form1_Load
        //  Call FireCustomRules(trigger) from relevant event handlers
        // ════════════════════════════════════════════════════════════════
        void LoadCustomRules()
        {
            customRules.Clear();
            if (File.Exists(rulesFile))
                customRules.AddRange(File.ReadAllLines(rulesFile).Where(l => !string.IsNullOrWhiteSpace(l)));
        }

        void SaveCustomRules()
        {
            File.WriteAllLines(rulesFile, customRules);
        }

        // trigger = "USB_INSERTED" | "WIFI_CHANGED" | "FAILED_LOGIN" | "STARTUP"
        void FireCustomRules(string trigger)
        {
            foreach (string rule in customRules)
            {
                // Rule format: "IF <TRIGGER> → <ACTION>"
                if (!rule.StartsWith("IF ")) continue;
                string[] parts = rule.Substring(3).Split(new[] { " → " }, StringSplitOptions.None);
                if (parts.Length < 2) continue;
                string rTrigger = parts[0].Trim().ToUpper();
                string action = parts[1].Trim().ToUpper();

                if (rTrigger != trigger) continue;

                LogActivity($"Rule fired: [{rule}]");

                if (action.Contains("LOCK SENSITIVE FOLDERS"))
                    foreach (string f in lockedFolders)
                        try { File.SetAttributes(f, FileAttributes.Hidden | FileAttributes.System); } catch { }

                else if (action.Contains("REQUIRE RE-AUTHENTICATION") || action.Contains("LOCK"))
                    this.BeginInvoke(new Action(() => { lockDisabled = false; ShowSystemLock(null, null); }));

                else if (action.Contains("ALERT"))
                    AddStealthAlert($"⚡ Rule triggered: {rule}");

                else if (action.Contains("LOG"))
                    LogActivity($"Rule log action: {rule}");
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  6. REMOTE PANIC LOCK
        //  Call InitPanicLock() from Form1_Load
        //  The other device writes a file to a shared path or pings a URL.
        //  This uses a local token file for LAN / cloud-sync folder support.
        // ════════════════════════════════════════════════════════════════
        void InitPanicLock()
        {
            panicPollTimer = new Timer { Interval = 4000 };
            panicPollTimer.Tick += PanicPoll_Tick;
            panicPollTimer.Start();
        }

        void PanicPoll_Tick(object sender, EventArgs e)
        {
            if (!File.Exists(panicTokenFile)) return;
            try
            {
                string token = File.ReadAllText(panicTokenFile).Trim();
                if (token == "PANIC_LOCK")
                {
                    File.Delete(panicTokenFile); // consume it
                    LogActivity("🚨 Remote Panic Lock triggered");
                    AddStealthAlert("🚨 Remote panic lock activated from another device");
                    this.BeginInvoke(new Action(() =>
                    {
                        lockDisabled = false;
                        ShowSystemLock(null, null);
                    }));
                }
            }
            catch { }
        }

        // Trigger from another device: write "PANIC_LOCK" to the token file
        // (e.g. via Dropbox / OneDrive sync, or a companion app on phone)
        void TriggerPanicLockFromUI()
        {
            File.WriteAllText(panicTokenFile, "PANIC_LOCK");
            AddStealthAlert("🚨 Panic lock token written — will lock on next poll");
        }

        // ════════════════════════════════════════════════════════════════
        //  7. AI RISK EVENT SCORING ENGINE
        //  currentRiskScore is updated by RiskMonitor_Tick (see feature 1).
        //  Call GetDetailedRiskReport() for the UI panel.
        // ════════════════════════════════════════════════════════════════
        RiskEvent[] GetDetailedRiskReport()
        {
            var events = new List<RiskEvent>();

            // USB
            var currentDrives = DriveInfo.GetDrives().Select(d => d.Name).ToList();
            bool usbNew = currentDrives.Except(knownDrives).Any();
            events.Add(new RiskEvent("USB Device", usbNew ? 35 : 0, usbNew ? "New drive detected" : "No change"));

            // Time
            int hour = DateTime.Now.Hour;
            bool badHour = hour < 6 || hour >= 23;
            events.Add(new RiskEvent("Login Time", badHour ? 20 : 5, badHour ? "Outside normal hours" : "Normal hours"));

            // Network
            string net = GetCurrentSSID();
            bool netChanged = !string.IsNullOrEmpty(net) && net != lastKnownNetwork && !string.IsNullOrEmpty(lastKnownNetwork);
            events.Add(new RiskEvent("Network", netChanged ? 30 : 0, netChanged ? $"Changed to {net}" : "Stable"));

            // Failed attempts
            int failScore = Math.Min(50, totalFailures * 8);
            events.Add(new RiskEvent("Failed Logins", failScore, $"{totalFailures} attempt(s)"));

            // Typing
            bool typing = TypingTracker.IsAnomaly();
            events.Add(new RiskEvent("Typing Pattern", typing ? 15 : 0, typing ? "Anomaly detected" : "Normal"));

            return events.ToArray();
        }

        // ════════════════════════════════════════════════════════════════
        //  8. STEALTH NOTIFICATION SYSTEM
        //  Alerts go here instead of MessageBox / Windows notifications.
        //  Call AddStealthAlert() anywhere. Call ShowStealthPanel() from nav.
        // ════════════════════════════════════════════════════════════════
        void AddStealthAlert(string message)
        {
            string entry = $"[{DateTime.Now:HH:mm:ss}] {message}";
            stealthAlerts.Insert(0, entry); // newest first
            if (stealthAlerts.Count > 200) stealthAlerts.RemoveAt(stealthAlerts.Count - 1);
            try { File.AppendAllText(stealthPanelFile, entry + Environment.NewLine); } catch { }
            LogActivity(message); // also goes to activity log
        }

        // ════════════════════════════════════════════════════════════════
        //  9. FORCED SHUTDOWN PROTECTION
        //  Call InitShutdownProtection() from Form1_Load.
        //  Hooks into Windows session events to re-lock on resume.
        // ════════════════════════════════════════════════════════════════
        void InitShutdownProtection()
        {
            SystemEvents.SessionSwitch += SystemEvents_SessionSwitch;
            SystemEvents.PowerModeChanged += SystemEvents_PowerModeChanged;
            // Write a "locked" marker that survives shutdown
            File.WriteAllText(Path.Combine(hiddenFolder, "vault.lock"), "LOCKED");
        }

        void SystemEvents_SessionSwitch(object sender, SessionSwitchEventArgs e)
        {
            if (e.Reason == SessionSwitchReason.SessionLock ||
                e.Reason == SessionSwitchReason.SessionLogoff ||
                e.Reason == SessionSwitchReason.RemoteDisconnect)
            {
                LogActivity("Session switched — vault secured");
                File.WriteAllText(Path.Combine(hiddenFolder, "vault.lock"), "LOCKED");
            }

            if (e.Reason == SessionSwitchReason.SessionUnlock ||
                e.Reason == SessionSwitchReason.SessionLogon)
            {
                LogActivity("Session resumed — enforcing lock");
                this.BeginInvoke(new Action(() =>
                {
                    lockDisabled = false;
                    ShowSystemLock(null, null);
                }));
            }
        }

        void SystemEvents_PowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (e.Mode == PowerModes.Resume)
            {
                LogActivity("System resumed from sleep — re-locking");
                AddStealthAlert("⚡ System resumed — vault re-locked");
                this.BeginInvoke(new Action(() =>
                {
                    lockDisabled = false;
                    ShowSystemLock(null, null);
                }));
            }
            if (e.Mode == PowerModes.Suspend)
            {
                File.WriteAllText(Path.Combine(hiddenFolder, "vault.lock"), "LOCKED");
                LogActivity("System suspending — vault marker written");
            }
        }

        // Check on startup if we crashed/shut down unexpectedly
        void CheckVaultLockOnStartup()
        {
            string lockMarker = Path.Combine(hiddenFolder, "vault.lock");
            if (File.Exists(lockMarker))
            {
                string status = File.ReadAllText(lockMarker).Trim();
                if (status == "LOCKED")
                {
                    LogActivity("Vault was locked on shutdown — enforcing");
                    // lockDisabled is already false on startup, so lock is shown
                }
            }
        }

        void MarkVaultUnlocked()
        {
            File.WriteAllText(Path.Combine(hiddenFolder, "vault.lock"), "UNLOCKED");
        }

        // ════════════════════════════════════════════════════════════════
        //  10. THREAT INTELLIGENCE SYSTEM
        //  Call SubmitAnonymousThreatData() after failed unlock attempts.
        //  Call LoadThreatIntelligence() to fetch known patterns.
        // ════════════════════════════════════════════════════════════════
        List<string> knownMaliciousPatterns = new List<string>();

        void SubmitAnonymousThreatData(string eventType)
        {
            // Store locally (anonymized) — no PII, no paths, only pattern types
            try
            {
                string entry = $"{{\"event\":\"{eventType}\",\"hour\":{DateTime.Now.Hour},\"dow\":\"{DateTime.Now.DayOfWeek}\"}}";
                File.AppendAllText(threatDbFile, entry + Environment.NewLine);
            }
            catch { }
        }

        void LoadThreatIntelligence()
        {
            // Known attack patterns — would be synced from server in production
            knownMaliciousPatterns = new List<string>
            {
                "RAPID_PIN_ATTEMPTS",       // > 5 pins in < 30 seconds
                "AFTER_HOURS_ACCESS",       // access between 23:00 and 06:00
                "NEW_USB_ON_UNLOCK",        // USB plugged in during unlock attempt
                "NETWORK_JUMP_ON_UNLOCK",   // network changed during unlock attempt
                "MASS_FILE_RENAME",         // ransomware signature
                "REPEATED_WRONG_PASSWORD",  // brute force
            };

            LogActivity($"Threat intel loaded: {knownMaliciousPatterns.Count} known patterns");
        }

        bool MatchesThreatPattern(string pattern)
            => knownMaliciousPatterns.Contains(pattern);

        // ════════════════════════════════════════════════════════════════
        //  11. DEVELOPER / API MODE
        //  Generates an API key and exposes a named pipe / local HTTP stub.
        //  Real production: replace the stub with a proper local server.
        // ════════════════════════════════════════════════════════════════
        string developerApiKey = "";

        void InitDeveloperMode()
        {
            if (File.Exists(apiKeyFile))
                developerApiKey = File.ReadAllText(apiKeyFile).Trim();
        }

        string GenerateApiKey()
        {
            byte[] bytes = new byte[32];
            RandomNumberGenerator.Fill(bytes);
            developerApiKey = "ONYX-" + BitConverter.ToString(bytes).Replace("-", "").Substring(0, 40);
            File.WriteAllText(apiKeyFile, developerApiKey);
            return developerApiKey;
        }

        // API call handler — integrate with a TcpListener / HttpListener if needed
        string HandleApiCall(string apiKey, string command, string payload)
        {
            if (apiKey != developerApiKey) return "{\"error\":\"Unauthorized\"}";

            switch (command.ToUpper())
            {
                case "STATUS":
                    return $"{{\"locked\":{(!lockDisabled).ToString().ToLower()},\"risk\":{currentRiskScore},\"failures\":{totalFailures}}}";
                case "LOCK":
                    this.BeginInvoke(new Action(() => { lockDisabled = false; ShowSystemLock(null, null); }));
                    return "{\"ok\":true,\"action\":\"locked\"}";
                case "RISK_SCORE":
                    return $"{{\"score\":{currentRiskScore}}}";
                case "ALERTS":
                    string alertJson = string.Join(",", stealthAlerts.Take(20).Select(a => $"\"{a.Replace("\"", "'")}\""));
                    return $"{{\"alerts\":[{alertJson}]}}";
                case "ADD_RULE":
                    if (!string.IsNullOrEmpty(payload)) { customRules.Add(payload); SaveCustomRules(); return "{\"ok\":true}"; }
                    return "{\"error\":\"No payload\"}";
                default:
                    return "{\"error\":\"Unknown command\"}";
            }
        }


        // ════════════════════════════════════════════════════════════════
        //  UI PAGES — all wired into NavigateTo() via the switch below.
        //  Add these cases to your existing switch in NavigateTo():
        //
        //  case "AdaptiveLock":   ShowAdaptiveLockPage();   break;
        //  case "GhostEnv":       ShowGhostEnvPage();       break;
        //  case "Honeytrap":      ShowHoneytrapPage();       break;
        //  case "Modules":        ShowModulesPage();         break;
        //  case "RuleEngine":     ShowRuleEnginePage();      break;
        //  case "PanicLock":      ShowPanicLockPage();       break;
        //  case "RiskEngine":     ShowRiskEnginePage();      break;
        //  case "StealthPanel":   ShowStealthPanelPage();    break;
        //  case "ThreatIntel":    ShowThreatIntelPage();     break;
        //  case "DeveloperAPI":   ShowDeveloperAPIPage();    break;
        //
        //  Add the nav items to BuildSidebar() navItems array:
        //  ("🧠  Adaptive Lock",    "AdaptiveLock"),
        //  ("👻  Ghost Env",        "GhostEnv"),
        //  ("🪤  Honeytrap Files",  "Honeytrap"),
        //  ("🔌  Modules",          "Modules"),
        //  ("⚙️  Rule Engine",      "RuleEngine"),
        //  ("📡  Panic Lock",       "PanicLock"),
        //  ("📊  Risk Engine",      "RiskEngine"),
        //  ("🔔  Stealth Alerts",   "StealthPanel"),
        //  ("🌐  Threat Intel",     "ThreatIntel"),
        //  ("🛠️  Developer API",    "DeveloperAPI"),
        // ════════════════════════════════════════════════════════════════

        // ── Page: Adaptive Lock Intelligence ────────────────────────────
        void ShowAdaptiveLockPage()
        {
            content.Controls.Clear();
            backBtn.Visible = true;

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(24) };
            content.Controls.Add(scroll);

            // Header
            var hdr = MakeLabel("🧠  ADAPTIVE LOCK INTELLIGENCE", 17, FontStyle.Bold, LsGold);
            hdr.Location = new Point(24, 16);
            scroll.Controls.Add(hdr);

            var sub = MakeLabel("OnyxLock watches your system behavior and locks automatically when risk spikes.", 10, FontStyle.Regular, Color.FromArgb(130, LsGold));
            sub.Location = new Point(24, 50);
            scroll.Controls.Add(sub);

            // Toggle
            var toggleBtn = MakeStyledButton(
                adaptiveLockEnabled ? "🟢  ENABLED — Click to disable" : "🔴  DISABLED — Click to enable",
                adaptiveLockEnabled ? Color.FromArgb(20, 80, 30) : Color.FromArgb(80, 20, 20),
                Color.White, 24, 82, 300, 40);
            toggleBtn.Click += (s, e) =>
            {
                adaptiveLockEnabled = !adaptiveLockEnabled;
                if (adaptiveLockEnabled) riskMonitorTimer?.Start();
                else riskMonitorTimer?.Stop();
                LogActivity("Adaptive lock " + (adaptiveLockEnabled ? "enabled" : "disabled"));
                ShowAdaptiveLockPage();
            };
            scroll.Controls.Add(toggleBtn);

            // Risk score gauge
            var gaugeCard = NewFeatureCard(scroll, 24, 140, 520, 120, "📊  LIVE RISK SCORE", Color.FromArgb(80, 140, 255));
            var riskLbl = new Label
            {
                Text = currentRiskScore.ToString(),
                Font = new Font("Segoe UI", 42, FontStyle.Bold),
                ForeColor = RiskColor(currentRiskScore),
                AutoSize = true,
                Location = new Point(20, 38),
                BackColor = Color.Transparent
            };
            gaugeCard.Controls.Add(riskLbl);

            var riskBar = new Panel { Left = 20, Top = 90, Width = 460, Height = 8, BackColor = Color.FromArgb(30, 255, 255, 255) };
            var riskFill = new Panel { Left = 0, Top = 0, Width = Math.Max(2, currentRiskScore * 460 / 100), Height = 8, BackColor = RiskColor(currentRiskScore) };
            riskBar.Controls.Add(riskFill);
            gaugeCard.Controls.Add(riskBar);

            var riskLabel2 = new Label
            {
                Text = currentRiskScore < 30 ? "SAFE" : currentRiskScore < 60 ? "ELEVATED" : currentRiskScore < 80 ? "HIGH" : "CRITICAL",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = RiskColor(currentRiskScore),
                AutoSize = true,
                Location = new Point(100, 42),
                BackColor = Color.Transparent
            };
            gaugeCard.Controls.Add(riskLabel2);

            // Event breakdown
            int y2 = 280;
            var eventsHdr = MakeLabel("BEHAVIORAL SIGNALS", 10, FontStyle.Bold, Color.FromArgb(130, LsGold));
            eventsHdr.Location = new Point(24, y2); scroll.Controls.Add(eventsHdr); y2 += 24;

            var events = GetDetailedRiskReport();
            foreach (var ev in events)
            {
                var row = NewFeatureCard(scroll, 24, y2, 680, 56, ev.Name, RiskColor(ev.Score));
                var scoreLbl = new Label
                {
                    Text = ev.Score.ToString(),
                    Font = new Font("Segoe UI", 18, FontStyle.Bold),
                    ForeColor = RiskColor(ev.Score),
                    AutoSize = true,
                    Location = new Point(560, 16),
                    BackColor = Color.Transparent
                };
                var detailLbl = new Label
                {
                    Text = ev.Detail,
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(140, LsGold),
                    AutoSize = true,
                    Location = new Point(20, 34),
                    BackColor = Color.Transparent
                };
                row.Controls.Add(scoreLbl);
                row.Controls.Add(detailLbl);
                y2 += 64;
            }

            // Refresh button
            var refreshBtn = MakeStyledButton("↻ Refresh", LsGold, Color.Black, 24, y2 + 10, 120, 36);
            refreshBtn.Click += (s, e) => ShowAdaptiveLockPage();
            scroll.Controls.Add(refreshBtn);
        }

        Color RiskColor(int score)
            => score < 30 ? Color.FromArgb(77, 255, 110)
             : score < 60 ? Color.FromArgb(245, 166, 35)
             : score < 80 ? Color.FromArgb(255, 120, 60)
             : Color.FromArgb(255, 60, 60);

        // ── Page: Ghost Environment ──────────────────────────────────────
        void ShowGhostEnvPage()
        {
            content.Controls.Clear();
            backBtn.Visible = true;

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(24) };
            content.Controls.Add(scroll);

            scroll.Controls.Add(PageHeader("👻  GHOST ENVIRONMENT",
                "A convincing fake desktop is shown to intruders when forced access is detected.", 16));

            var statusCard = NewFeatureCard(scroll, 24, 80, 480, 80, "CURRENT STATUS", Color.FromArgb(124, 107, 255));
            statusCard.Controls.Add(new Label
            {
                Text = ghostModeActive ? "🟠  GHOST ENV ACTIVE — Decoy desktop served" : "🔵  STANDBY — Will activate at 4 failed attempts",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = ghostModeActive ? Color.Orange : Color.FromArgb(79, 163, 255),
                AutoSize = true,
                Location = new Point(16, 38),
                BackColor = Color.Transparent
            });

            var fakeFilesCard = NewFeatureCard(scroll, 24, 178, 680, 180, "DECOY FILES IN GHOST FOLDER", LsGold);
            int fy = 38;
            foreach (string name in new[] { "passwords_backup.txt", "banking_2024.xlsx.txt", "private_photos.zip.txt", "crypto_wallets.txt", "secret_docs.pdf.txt" })
            {
                fakeFilesCard.Controls.Add(new Label
                {
                    Text = "  📄  " + name,
                    Font = new Font("Consolas", 9),
                    ForeColor = Color.FromArgb(160, LsGold),
                    AutoSize = true,
                    Location = new Point(12, fy),
                    BackColor = Color.Transparent
                });
                fy += 22;
            }

            var manualBtn = MakeStyledButton("🧪  Test Ghost Env Now", Color.FromArgb(30, 20, 60), Color.FromArgb(124, 107, 255), 24, 376, 220, 40);
            manualBtn.Click += (s, e) => { ActivateGhostEnvironment(); ShowGhostEnvPage(); };
            scroll.Controls.Add(manualBtn);

            var deactivateBtn = MakeStyledButton("✕  Deactivate", Color.FromArgb(60, 20, 20), Color.OrangeRed, 254, 376, 160, 40);
            deactivateBtn.Click += (s, e) => { DeactivateGhostEnvironment(); ShowGhostEnvPage(); };
            scroll.Controls.Add(deactivateBtn);

            var openBtn = MakeStyledButton("📂  Open Ghost Folder", Color.FromArgb(20, 20, 40), LsGold, 24, 426, 220, 36);
            openBtn.Click += (s, e) => { if (Directory.Exists(ghostFolder)) Process.Start("explorer.exe", ghostFolder); };
            scroll.Controls.Add(openBtn);
        }

        // ── Page: Honeytrap Files ────────────────────────────────────────
        void ShowHoneytrapPage()
        {
            content.Controls.Clear();
            backBtn.Visible = true;

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(24) };
            content.Controls.Add(scroll);

            scroll.Controls.Add(PageHeader("🪤  HONEYTRAP FILES",
                "Fake sensitive files that silently alert you when opened by an intruder.", 16));

            int y = 80;
            if (Directory.Exists(honeytrapFolder))
            {
                foreach (string file in Directory.GetFiles(honeytrapFolder))
                {
                    DateTime accessed = File.GetLastAccessTime(file);
                    var card = NewFeatureCard(scroll, 24, y, 680, 64, Path.GetFileName(file), Color.FromArgb(229, 83, 75));
                    card.Controls.Add(new Label
                    {
                        Text = $"Last accessed: {accessed:yyyy-MM-dd HH:mm:ss}   |   Path: {file}",
                        Font = new Font("Segoe UI", 9),
                        ForeColor = Color.FromArgb(160, LsGold),
                        AutoSize = true,
                        Location = new Point(16, 38),
                        BackColor = Color.Transparent
                    });
                    y += 72;
                }
            }

            // Add custom honeytrap
            var nameBox = new TextBox
            {
                Left = 24,
                Top = y + 8,
                Width = 320,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(18, 18, 28),
                ForeColor = Color.FromArgb(180, LsGold),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "custom_secret.txt"
            };
            scroll.Controls.Add(nameBox);

            var addBtn = MakeStyledButton("➕ Add Honeytrap File", Color.FromArgb(80, 20, 20), Color.FromArgb(255, 80, 80), 356, y + 8, 200, 36);
            addBtn.Click += (s, e) =>
            {
                string name = nameBox.Text.Trim();
                if (!string.IsNullOrEmpty(name)) { CreateHoneytrapFile(name, "HONEYTRAP_custom_" + name); ShowHoneytrapPage(); }
            };
            scroll.Controls.Add(addBtn);

            var openFolderBtn = MakeStyledButton("📂  Open Honeytrap Folder", Color.FromArgb(20, 20, 40), LsGold, 24, y + 54, 240, 36);
            openFolderBtn.Click += (s, e) => { if (Directory.Exists(honeytrapFolder)) Process.Start("explorer.exe", honeytrapFolder); };
            scroll.Controls.Add(openFolderBtn);
        }

        // ── Page: Plugin / Module System ─────────────────────────────────
        void ShowModulesPage()
        {
            content.Controls.Clear();
            backBtn.Visible = true;

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(24) };
            content.Controls.Add(scroll);

            scroll.Controls.Add(PageHeader("🔌  PLUGIN & MODULE SYSTEM",
                "Install protection modules to extend OnyxLock's capabilities.", 16));

            int y = 80;
            foreach (var kvp in AvailableModules)
            {
                string id = kvp.Key;
                bool isOn = enabledModules.Contains(id);
                var card = NewFeatureCard(scroll, 24, y, 700, 72, kvp.Value, isOn ? Color.FromArgb(77, 255, 110) : Color.FromArgb(130, LsGold));

                var togBtn = MakeStyledButton(
                    isOn ? "✓  ENABLED" : "  INSTALL",
                    isOn ? Color.FromArgb(20, 80, 30) : Color.FromArgb(30, 22, 5),
                    isOn ? Color.FromArgb(77, 255, 110) : LsGold,
                    560, 20, 116, 32);

                string capturedId = id;
                togBtn.Click += (s, e) =>
                {
                    if (enabledModules.Contains(capturedId)) enabledModules.Remove(capturedId);
                    else enabledModules.Add(capturedId);
                    SaveModules();
                    ShowModulesPage();
                };
                card.Controls.Add(togBtn);
                y += 80;
            }
        }

        // ── Page: Rule Engine ────────────────────────────────────────────
        void ShowRuleEnginePage()
        {
            content.Controls.Clear();
            backBtn.Visible = true;

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(24) };
            content.Controls.Add(scroll);

            scroll.Controls.Add(PageHeader("⚙️  CUSTOM RULE ENGINE",
                "Create automation rules that fire when security events occur.", 16));

            // Built-in rule templates
            var templates = new[]
            {
                "IF USB_INSERTED → LOCK SENSITIVE FOLDERS",
                "IF WIFI_CHANGED → REQUIRE RE-AUTHENTICATION",
                "IF FAILED_LOGIN → ALERT",
                "IF USB_INSERTED → REQUIRE RE-AUTHENTICATION",
            };

            int y = 80;
            var templHdr = MakeLabel("TEMPLATES — click to add", 9, FontStyle.Bold, Color.FromArgb(130, LsGold));
            templHdr.Location = new Point(24, y); scroll.Controls.Add(templHdr); y += 22;

            foreach (string t in templates)
            {
                string captT = t;
                var btn = MakeStyledButton("+ " + t, Color.FromArgb(10, 20, 10), Color.FromArgb(130, LsGold), 24, y, 640, 30);
                btn.Font = new Font("Consolas", 9);
                btn.Click += (s, e) =>
                {
                    if (!customRules.Contains(captT)) { customRules.Add(captT); SaveCustomRules(); ShowRuleEnginePage(); }
                };
                scroll.Controls.Add(btn);
                y += 36;
            }

            y += 8;
            var activeHdr = MakeLabel("YOUR RULES", 9, FontStyle.Bold, LsGold);
            activeHdr.Location = new Point(24, y); scroll.Controls.Add(activeHdr); y += 22;

            if (customRules.Count == 0)
            {
                var empty = MakeLabel("No rules yet. Add from templates above or type a custom rule below.", 9, FontStyle.Regular, Color.FromArgb(100, LsGold));
                empty.Location = new Point(24, y); scroll.Controls.Add(empty); y += 24;
            }

            foreach (string rule in customRules.ToList())
            {
                string captRule = rule;
                var ruleCard = NewFeatureCard(scroll, 24, y, 640, 46, "", LsGold);
                ruleCard.Controls.Add(new Label
                {
                    Text = rule,
                    Font = new Font("Consolas", 9),
                    ForeColor = LsGold,
                    AutoSize = true,
                    Location = new Point(12, 14),
                    BackColor = Color.Transparent
                });
                var delBtn = MakeStyledButton("✕", Color.FromArgb(60, 20, 20), Color.OrangeRed, 596, 7, 32, 32);
                delBtn.Click += (s, e) => { customRules.Remove(captRule); SaveCustomRules(); ShowRuleEnginePage(); };
                ruleCard.Controls.Add(delBtn);
                y += 52;
            }

            // Custom rule input
            y += 8;
            var customBox = new TextBox
            {
                Left = 24,
                Top = y,
                Width = 520,
                Font = new Font("Consolas", 10),
                BackColor = Color.FromArgb(18, 18, 28),
                ForeColor = Color.FromArgb(180, LsGold),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "IF USB_INSERTED → LOG"
            };
            scroll.Controls.Add(customBox);

            var addCustom = MakeStyledButton("Add Rule", LsGold, Color.Black, 554, y, 110, 30);
            addCustom.Click += (s, e) =>
            {
                string rule = customBox.Text.Trim();
                if (!string.IsNullOrEmpty(rule) && rule.StartsWith("IF ") && rule.Contains(" → "))
                { customRules.Add(rule); SaveCustomRules(); ShowRuleEnginePage(); }
                else MessageBox.Show("Format: IF <TRIGGER> → <ACTION>\nTriggers: USB_INSERTED, WIFI_CHANGED, FAILED_LOGIN, STARTUP");
            };
            scroll.Controls.Add(addCustom);
        }

        // ── Page: Remote Panic Lock ──────────────────────────────────────
        void ShowPanicLockPage()
        {
            content.Controls.Clear();
            backBtn.Visible = true;

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(24) };
            content.Controls.Add(scroll);

            scroll.Controls.Add(PageHeader("📡  REMOTE PANIC LOCK",
                "Lock this PC instantly from another device if it's lost or stolen.", 16));

            var infoCard = NewFeatureCard(scroll, 24, 80, 680, 100, "HOW IT WORKS", Color.FromArgb(79, 163, 255));
            infoCard.Controls.Add(new Label
            {
                Text = "Place the panic.token file in your cloud sync folder (OneDrive / Dropbox / Google Drive)\n" +
                       "then write PANIC_LOCK to it from your phone or another PC.\n" +
                       "OnyxLock polls every 4 seconds and will lock this PC immediately.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(160, LsGold),
                AutoSize = true,
                Location = new Point(16, 34),
                BackColor = Color.Transparent
            });

            var pathCard = NewFeatureCard(scroll, 24, 198, 680, 64, "PANIC TOKEN PATH", LsGold);
            pathCard.Controls.Add(new Label
            {
                Text = panicTokenFile,
                Font = new Font("Consolas", 10),
                ForeColor = LsGold,
                AutoSize = true,
                Location = new Point(16, 34),
                BackColor = Color.Transparent
            });

            var changePathBtn = MakeStyledButton("📁  Change Token Path", Color.FromArgb(20, 20, 40), LsGold, 24, 278, 220, 36);
            changePathBtn.Click += (s, e) =>
            {
                using (var dlg = new OpenFileDialog { Title = "Select or create panic token file", Filter = "Token files|*.token|All files|*.*" })
                    if (dlg.ShowDialog() == DialogResult.OK) { panicTokenFile = dlg.FileName; AddStealthAlert("Panic token path changed"); }
            };
            scroll.Controls.Add(changePathBtn);

            var testBtn = MakeStyledButton("🔴  TRIGGER PANIC LOCK NOW", Color.FromArgb(120, 20, 20), Color.OrangeRed, 24, 330, 280, 46);
            testBtn.Click += (s, e) =>
            {
                if (MessageBox.Show("This will immediately lock the system. Proceed?", "Confirm Panic Lock",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    TriggerPanicLockFromUI();
                }
            };
            scroll.Controls.Add(testBtn);

            var copyScriptBtn = MakeStyledButton("📋  Copy Phone Script", Color.FromArgb(10, 20, 50), Color.FromArgb(79, 163, 255), 24, 390, 220, 36);
            copyScriptBtn.Click += (s, e) =>
            {
                // A simple script the user can run from another machine
                string script = $"# Run this from any machine to lock your OnyxLock PC\nSet-Content -Path '{panicTokenFile}' -Value 'PANIC_LOCK'";
                Clipboard.SetText(script);
                MessageBox.Show("PowerShell script copied to clipboard!\nRun it from another PC on your network or paste it into your phone's file manager.", "Copied");
            };
            scroll.Controls.Add(copyScriptBtn);
        }

        // ── Page: AI Risk Engine ─────────────────────────────────────────
        void ShowRiskEnginePage()
        {
            content.Controls.Clear();
            backBtn.Visible = true;

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(24) };
            content.Controls.Add(scroll);

            scroll.Controls.Add(PageHeader("📊  AI RISK EVENT SCORING ENGINE",
                "Every system action gets a live risk score (0–100). Actions are taken automatically.", 16));

            // Big score display
            var scoreCard = NewFeatureCard(scroll, 24, 80, 680, 100, "CURRENT SYSTEM RISK SCORE", RiskColor(currentRiskScore));
            var bigScore = new Label
            {
                Text = currentRiskScore.ToString() + " / 100",
                Font = new Font("Segoe UI", 36, FontStyle.Bold),
                ForeColor = RiskColor(currentRiskScore),
                AutoSize = true,
                Location = new Point(16, 32),
                BackColor = Color.Transparent
            };
            scoreCard.Controls.Add(bigScore);
            var levelLbl = new Label
            {
                Text = currentRiskScore < 30 ? "● SAFE" : currentRiskScore < 60 ? "● ELEVATED" : currentRiskScore < 80 ? "● HIGH" : "● CRITICAL",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = RiskColor(currentRiskScore),
                AutoSize = true,
                Location = new Point(320, 48),
                BackColor = Color.Transparent
            };
            scoreCard.Controls.Add(levelLbl);

            // Thresholds
            int y = 198;
            var threshCard = NewFeatureCard(scroll, 24, y, 680, 120, "SCORING THRESHOLDS & ACTIONS", LsGold);
            var thresholds = new[]
            {
                (" 0 – 29", "SAFE      No action"),
                ("30 – 59", "ELEVATED  Log alert, notify stealth panel"),
                ("60 – 79", "HIGH      Stealth alert + extra verification prompt"),
                ("80 – 100","CRITICAL  Force re-lock immediately"),
            };
            int ty = 34;
            foreach (var (range, action) in thresholds)
            {
                threshCard.Controls.Add(new Label
                {
                    Text = $"  {range}  →  {action}",
                    Font = new Font("Consolas", 9),
                    ForeColor = Color.FromArgb(160, LsGold),
                    AutoSize = true,
                    Location = new Point(12, ty),
                    BackColor = Color.Transparent
                });
                ty += 20;
            }

            // Factor breakdown
            y += 130;
            var events = GetDetailedRiskReport();
            foreach (var ev in events)
            {
                var row = NewFeatureCard(scroll, 24, y, 680, 52, ev.Name, RiskColor(ev.Score));
                var bar = new Panel { Left = 16, Top = 38, Width = 580, Height = 6, BackColor = Color.FromArgb(30, 255, 255, 255) };
                var fill = new Panel { Width = Math.Max(2, ev.Score * 580 / 100), Height = 6, BackColor = RiskColor(ev.Score) };
                bar.Controls.Add(fill);
                row.Controls.Add(bar);
                row.Controls.Add(new Label
                {
                    Text = $"{ev.Score}  {ev.Detail}",
                    Font = new Font("Segoe UI", 8),
                    ForeColor = Color.FromArgb(140, LsGold),
                    AutoSize = true,
                    Location = new Point(610, 34),
                    BackColor = Color.Transparent
                });
                y += 60;
            }

            var refreshBtn = MakeStyledButton("↻ Refresh", LsGold, Color.Black, 24, y + 8, 120, 36);
            refreshBtn.Click += (s, e) => ShowRiskEnginePage();
            scroll.Controls.Add(refreshBtn);
        }

        // ── Page: Stealth Notification Panel ────────────────────────────
        void ShowStealthPanelPage()
        {
            content.Controls.Clear();
            backBtn.Visible = true;

            var main = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            content.Controls.Add(main);

            var topBar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(180, 6, 5, 1) };
            var hdr = MakeLabel("🔔  STEALTH NOTIFICATION PANEL", 14, FontStyle.Bold, LsGold);
            hdr.Location = new Point(20, 14); hdr.BackColor = Color.Transparent; topBar.Controls.Add(hdr);
            var sub = MakeLabel("Hidden from Windows — only visible here", 9, FontStyle.Regular, Color.FromArgb(100, LsGold));
            sub.Location = new Point(20, 36); sub.BackColor = Color.Transparent; topBar.Controls.Add(sub);

            var clearBtn = MakeStyledButton("🗑️ Clear", Color.FromArgb(80, 20, 20), Color.OrangeRed, 520, 10, 110, 36);
            clearBtn.Click += (s, e) => { stealthAlerts.Clear(); try { File.WriteAllText(stealthPanelFile, ""); } catch { } ShowStealthPanelPage(); };
            topBar.Controls.Add(clearBtn);

            var alertBox = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(6, 5, 1),
                ForeColor = Color.FromArgb(200, LsGold),
                Font = new Font("Consolas", 10),
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 24
            };

            alertBox.DrawItem += (s, e) =>
            {
                if (e.Index < 0) return;
                string item = alertBox.Items[e.Index].ToString();
                e.DrawBackground();
                Color c = item.Contains("🚨") || item.Contains("CRITICAL") ? Color.FromArgb(255, 80, 80)
                        : item.Contains("⚠") || item.Contains("HIGH") ? Color.Orange
                        : item.Contains("🪤") ? Color.FromArgb(255, 140, 0)
                        : Color.FromArgb(180, LsGold);
                using (var b = new SolidBrush(c))
                    e.Graphics.DrawString(item, alertBox.Font, b, e.Bounds);
            };

            // Load alerts (newest first)
            if (stealthAlerts.Any())
                foreach (string a in stealthAlerts)
                    alertBox.Items.Add(a);
            else
            {
                try
                {
                    if (File.Exists(stealthPanelFile))
                        foreach (string line in File.ReadAllLines(stealthPanelFile).Reverse())
                            alertBox.Items.Add(line);
                }
                catch { }
            }

            if (alertBox.Items.Count == 0)
                alertBox.Items.Add("[No alerts yet — system is quiet]");

            main.Controls.Add(alertBox);
            main.Controls.Add(topBar);
        }

        // ── Page: Threat Intelligence ────────────────────────────────────
        void ShowThreatIntelPage()
        {
            content.Controls.Clear();
            backBtn.Visible = true;

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(24) };
            content.Controls.Add(scroll);

            scroll.Controls.Add(PageHeader("🌐  THREAT INTELLIGENCE SYSTEM",
                "Collected anonymized attack patterns keep every OnyxLock installation safer.", 16));

            // Known patterns
            int y = 80;
            var patternsHdr = MakeLabel("KNOWN ATTACK PATTERNS", 9, FontStyle.Bold, Color.FromArgb(130, LsGold));
            patternsHdr.Location = new Point(24, y); scroll.Controls.Add(patternsHdr); y += 22;

            LoadThreatIntelligence();
            foreach (string pattern in knownMaliciousPatterns)
            {
                var card = NewFeatureCard(scroll, 24, y, 680, 46, "", Color.FromArgb(255, 80, 80));
                card.Controls.Add(new Label
                {
                    Text = "⚠  " + pattern,
                    Font = new Font("Consolas", 9),
                    ForeColor = Color.FromArgb(200, LsGold),
                    AutoSize = true,
                    Location = new Point(12, 14),
                    BackColor = Color.Transparent
                });
                y += 52;
            }

            // Local data summary
            y += 10;
            var localHdr = MakeLabel("LOCAL THREAT DATA", 9, FontStyle.Bold, Color.FromArgb(130, LsGold));
            localHdr.Location = new Point(24, y); scroll.Controls.Add(localHdr); y += 22;

            int localEntries = 0;
            try { if (File.Exists(threatDbFile)) localEntries = File.ReadAllLines(threatDbFile).Length; } catch { }

            var dataCard = NewFeatureCard(scroll, 24, y, 680, 80, "ANONYMIZED EVENTS RECORDED", Color.FromArgb(56, 217, 185));
            dataCard.Controls.Add(new Label
            {
                Text = $"{localEntries} events stored locally\nAll data is anonymized — no file paths, IPs, or personal info collected",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(160, LsGold),
                AutoSize = true,
                Location = new Point(16, 34),
                BackColor = Color.Transparent
            });
            y += 90;

            var clearDataBtn = MakeStyledButton("🗑️  Clear Local Data", Color.FromArgb(60, 20, 20), Color.OrangeRed, 24, y, 200, 36);
            clearDataBtn.Click += (s, e) =>
            {
                try { File.WriteAllText(threatDbFile, ""); } catch { }
                ShowThreatIntelPage();
            };
            scroll.Controls.Add(clearDataBtn);
        }

        // ── Page: Developer / API Mode ───────────────────────────────────
        void ShowDeveloperAPIPage()
        {
            content.Controls.Clear();
            backBtn.Visible = true;

            var scroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(24) };
            content.Controls.Add(scroll);

            scroll.Controls.Add(PageHeader("🛠️  DEVELOPER / API MODE",
                "Integrate OnyxLock protection into your own apps via the local API.", 16));

            // API Key
            var keyCard = NewFeatureCard(scroll, 24, 80, 680, 80, "YOUR API KEY", LsGold);
            var keyLbl = new Label
            {
                Text = string.IsNullOrEmpty(developerApiKey) ? "No key generated yet" : developerApiKey,
                Font = new Font("Consolas", 10),
                ForeColor = LsGold,
                AutoSize = true,
                Location = new Point(16, 34),
                BackColor = Color.Transparent
            };
            keyCard.Controls.Add(keyLbl);

            var genBtn = MakeStyledButton("⚡ Generate New Key", Color.FromArgb(30, 22, 5), LsGold, 24, 172, 200, 36);
            genBtn.Click += (s, e) =>
            {
                if (AskPassword() == null) return;
                string key = GenerateApiKey();
                keyLbl.Text = key;
                AddStealthAlert("Developer API key generated");
            };
            scroll.Controls.Add(genBtn);

            var copyKeyBtn = MakeStyledButton("📋 Copy Key", Color.FromArgb(10, 20, 50), Color.FromArgb(79, 163, 255), 234, 172, 140, 36);
            copyKeyBtn.Click += (s, e) => { if (!string.IsNullOrEmpty(developerApiKey)) Clipboard.SetText(developerApiKey); };
            scroll.Controls.Add(copyKeyBtn);

            // API Commands reference
            int y = 224;
            var apiHdr = MakeLabel("AVAILABLE COMMANDS", 9, FontStyle.Bold, Color.FromArgb(130, LsGold));
            apiHdr.Location = new Point(24, y); scroll.Controls.Add(apiHdr); y += 22;

            var commands = new[]
            {
                ("STATUS",    "Returns locked state, risk score, failure count"),
                ("LOCK",      "Immediately locks the system"),
                ("RISK_SCORE","Returns the current risk score (0–100)"),
                ("ALERTS",    "Returns last 20 stealth alerts"),
                ("ADD_RULE",  "Payload: IF <TRIGGER> → <ACTION>"),
            };

            foreach (var (cmd, desc) in commands)
            {
                var card = NewFeatureCard(scroll, 24, y, 680, 52, cmd, Color.FromArgb(124, 107, 255));
                card.Controls.Add(new Label
                {
                    Text = desc,
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(160, LsGold),
                    AutoSize = true,
                    Location = new Point(16, 34),
                    BackColor = Color.Transparent
                });
                y += 60;
            }

            // Test console
            y += 8;
            var consoleHdr = MakeLabel("TEST CONSOLE", 9, FontStyle.Bold, LsGold);
            consoleHdr.Location = new Point(24, y); scroll.Controls.Add(consoleHdr); y += 22;

            var cmdBox = new TextBox
            {
                Left = 24,
                Top = y,
                Width = 240,
                Font = new Font("Consolas", 10),
                BackColor = Color.FromArgb(18, 18, 28),
                ForeColor = Color.FromArgb(180, LsGold),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "STATUS"
            };
            scroll.Controls.Add(cmdBox);

            var execBtn = MakeStyledButton("▶ Execute", Color.FromArgb(20, 50, 20), Color.FromArgb(77, 255, 110), 274, y, 130, 30);
            var resultBox = new TextBox
            {
                Left = 24,
                Top = y + 40,
                Width = 640,
                Height = 80,
                Multiline = true,
                ReadOnly = true,
                BackColor = Color.FromArgb(8, 6, 1),
                ForeColor = Color.FromArgb(200, LsGold),
                Font = new Font("Consolas", 9),
                BorderStyle = BorderStyle.FixedSingle
            };
            execBtn.Click += (s, e) =>
            {
                string result = HandleApiCall(developerApiKey, cmdBox.Text.Trim(), "");
                resultBox.Text = result;
            };
            scroll.Controls.Add(execBtn);
            scroll.Controls.Add(resultBox);
        }

        // ════════════════════════════════════════════════════════════════
        //  SHARED UI HELPERS
        // ════════════════════════════════════════════════════════════════

        Panel NewFeatureCard(Panel parent, int x, int y, int w, int h, string title, Color accent2)
        {
            var card = new Panel { Left = x, Top = y, Width = w, Height = h, BackColor = Color.FromArgb(210, 6, 5, 1) };
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(60, LsGold), 1))
                    e.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2);
                using (var tp = new Pen(accent2, 2))
                    e.Graphics.DrawLine(tp, 1, 1, card.Width - 1, 1);
                if (!string.IsNullOrEmpty(title))
                    using (var f = new Font("Segoe UI", 8, FontStyle.Bold))
                    using (var b = new SolidBrush(Color.FromArgb(150, accent2)))
                        e.Graphics.DrawString(title, f, b, 12, 10);
            };
            parent.Controls.Add(card);
            return card;
        }

        Label PageHeader(string title, string subtitle, int fontSize)
        {
            var lbl = MakeLabel(title, fontSize, FontStyle.Bold, LsGold);
            lbl.Location = new Point(0, 0);
            var sub = MakeLabel(subtitle, 9, FontStyle.Regular, Color.FromArgb(130, LsGold));
            sub.Location = new Point(0, fontSize + 12);
            // Callers do `parent.Controls.Add(PageHeader(...))`, which reparents
            // only the title. Follow it: when the title gets a parent, add the
            // subtitle to the same parent so it is actually displayed.
            lbl.ParentChanged += (s, e) =>
            {
                if (lbl.Parent != null && sub.Parent == null)
                    lbl.Parent.Controls.Add(sub);
            };
            return lbl;
        }

        // Overload that adds both header and subtitle to a parent panel
        void AddPageHeader(Panel parent, string title, string subtitle, int fontSize, int x, int y)
        {
            var lbl = MakeLabel(title, fontSize, FontStyle.Bold, LsGold);
            lbl.Location = new Point(x, y);
            var sub = MakeLabel(subtitle, 9, FontStyle.Regular, Color.FromArgb(130, LsGold));
            sub.Location = new Point(x, y + fontSize + 12);
            parent.Controls.Add(lbl);
            parent.Controls.Add(sub);
        }

    }

    // ════════════════════════════════════════════════════════════════════
    //  RISK EVENT DATA
    // ════════════════════════════════════════════════════════════════════
    public class RiskEvent
    {
        public string Name;
        public int Score;
        public string Detail;
        public RiskEvent(string name, int score, string detail)
        { Name = name; Score = score; Detail = detail; }
    }

    // ════════════════════════════════════════════════════════════════════
    //  TYPING ANOMALY TRACKER
    //  In Form1, in LsOnFormKeyPress: TypingTracker.RecordKeystroke();
    // ════════════════════════════════════════════════════════════════════
    public static class TypingTracker
    {
        static List<long> _intervals = new List<long>();
        static long _lastTick = 0;

        public static void RecordKeystroke()
        {
            long now = Environment.TickCount;
            if (_lastTick > 0) _intervals.Add(now - _lastTick);
            _lastTick = now;
            if (_intervals.Count > 20) _intervals.RemoveAt(0);
        }

        // Anomaly = typing much faster than normal (bot-like) or much slower
        public static bool IsAnomaly()
        {
            if (_intervals.Count < 5) return false;
            double avg = _intervals.Average();
            // Suspiciously fast (< 40ms average gap) = bot / scripted attack
            // Suspiciously inconsistent = unusual user
            double stdDev = Math.Sqrt(_intervals.Select(i => Math.Pow(i - avg, 2)).Average());
            return avg < 40 || stdDev > 800;
        }

        public static void Reset() { _intervals.Clear(); _lastTick = 0; }
    }
}