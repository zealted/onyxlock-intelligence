// ═══════════════════════════════════════════════════════════════════════════
//  Form1_LicenseGating.cs
//
//  WHAT THIS FILE DOES
//  ─────────────────────────────────────────────────────────────────────────
//  This is a partial class that extends Form1.  It:
//
//   1. Replaces the NavigateTo() switch so every page is gated through
//      LicenseManager.Can() before being shown.
//
//   2. Provides helper methods called from within BuildEncryptPanel(),
//      ShowAppLock(), ShowStealthModePanel(), and every other feature page
//      to enforce per-action quotas/restrictions.
//
//   3. Updates LoadLicense() to delegate to LicenseManager.Load() so the
//      whole app shares one source of truth.
//
//   4. Adds sidebar badge rendering so locked items show a "lock" icon.
//
//  HOW TO INTEGRATE
//  ─────────────────────────────────────────────────────────────────────────
//  Step 1 — Add LicenseManager.cs and this file to the project.
//
//  Step 2 — In Form1.cs, find the constructor body and REPLACE the line:
//               LoadLicense();
//           with:
//               LicenseManager.Load();
//               licensePlan   = LicenseManager.PlanName;
//               licenseExpiry = LicenseManager.Expiry;
//
//  Step 3 — In Form1.cs, REPLACE the entire NavigateTo() method body with
//           a call to the new gated version defined here:
//               void NavigateTo(string page) => NavigateToGated(page);
//           (Or delete NavigateTo and rename NavigateToGated to NavigateTo.)
//
//  Step 4 — In BuildEncryptPanel(), REPLACE the encBtn.Click and shredBtn.Click
//           handlers with calls to the guarded versions below.
//
//  Step 5 — In ShowAppLock(), REPLACE the lockedApps.Add() calls with the
//           guarded version below.
//
//  Step 6 — In ShowStealthModePanel() / ToggleStealthMode(), add the single
//           gate call shown below.
//
//  Step 7 — In ShowPINSetupPage() / ShowPINSetup(), add the PIN gate.
//
//  Full diff comments are inline below each section.
// ═══════════════════════════════════════════════════════════════════════════

using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;

namespace SecureLockApp
{
    public partial class Form1
    {
        // ═════════════════════════════════════════════════════════════════
        //  STEP 2 — UPDATED LoadLicense()
        //  Replace the existing LoadLicense() body with this.
        // ═════════════════════════════════════════════════════════════════
        void LoadLicense_Gated()
        {
            LicenseManager.Load();
            licensePlan = LicenseManager.PlanName;
            licenseExpiry = LicenseManager.Expiry;
        }
        // ─── Call LoadLicense_Gated() from the constructor instead of LoadLicense() ───

        // ═════════════════════════════════════════════════════════════════
        //  STEP 3 — GATED NavigateTo()
        //
        //  Replace the entire NavigateTo() method body in Form1.cs with:
        //      void NavigateTo(string page) => NavigateToGated(page);
        //
        //  This method mirrors the original switch exactly, adding a
        //  LicenseManager.Can() guard before each gated page.
        // ═════════════════════════════════════════════════════════════════
        void NavigateToGated(string page)
        {
            // Refresh the live plan (in case it changed since startup)
            LicenseManager.Load();
            licensePlan = LicenseManager.PlanName;
            licenseExpiry = LicenseManager.Expiry;

            // ── Helper: show upgrade prompt and stay on current page ──────
            Action<Feature> deny = f =>
            {
                LicenseManager.ShowUpgradePrompt(f, this,
                    openPlansPage: () => NavigateToGated("LicensePlans"));
            };

            // ── Always clear content (mirrors original) ────────────────────
            activePage = page;

            if (page != "SystemLock")
            {
                pnlSidebar.Visible = true;
                pnlTopBar.Visible = true;
                content.Visible = true;
                if (_lsPanel != null)
                {
                    this.Controls.Remove(_lsPanel);
                    _lsPanel.Dispose();
                    _lsPanel = null;
                }
                _lsActive = false;
                backBtn.Visible = page != "Dashboard";
            }

            if (page != "SystemLock")
                content.Controls.Clear();

            // ── Human-readable title bar ───────────────────────────────────
            titleBar.Text = ("ONYX LOCK  " + page)
                .Replace("Dashboard", "ONYX LOCK")
                .Replace("FileSecurity", "File Security")
                .Replace("AppLock", "App Lock")
                .Replace("StealthMode", "Stealth Mode")
                .Replace("PINSetup", "PIN Setup")
                .Replace("LicensePlans", "License Plans")
                .Replace("SystemLock", "System Lock")
                .Replace("AdaptiveLock", "Adaptive Lock")
                .Replace("GhostEnv", "Ghost Environment")
                .Replace("PanicLock", "Panic Lock")
                .Replace("RiskEngine", "Risk Engine")
                .Replace("StealthPanel", "Stealth Alerts")
                .Replace("ThreatIntel", "Threat Intelligence")
                .Replace("DeveloperAPI", "Developer API")
                .Replace("UnlockKey", "Unlock Key")
                .Replace("LockTheme", "Lock Themes")
                .Replace("UsbBlock", "USB Blocker")
                .Replace("AdminPanel", "Admin Panel");

            // Rebuild sidebar so lock badges refresh
            BuildSidebar();

            // ══════════════════════════════════════════════════════════════
            //  PAGE ROUTING — every case gated against the plan
            // ══════════════════════════════════════════════════════════════
            switch (page)
            {
                // ── Free (always available) ────────────────────────────────
                case "Dashboard":
                    ShowDashboard();
                    break;

                case "SystemLock":
                    lockDisabled = false;
                    ShowSystemLock(null, null);
                    break;

                case "FileSecurity":
                    // Page is always accessible; quota enforced inside
                    ShowFileLock(null, null);
                    break;

                case "AppLock":
                    // Page is always accessible; quota enforced inside
                    ShowAppLock();
                    break;

                case "LicensePlans":
                    ShowLicensePlans();
                    break;

                case "About":
                    ShowAboutPage();
                    break;

                case "Instructions":
                    ShowInstructionsPage();
                    break;

                // ── Standard+ ─────────────────────────────────────────────
                case "PINSetup":
                    if (!LicenseManager.Can(Feature.PinUnlock)) { deny(Feature.PinUnlock); return; }
                    ShowPINSetupPage();
                    break;

                case "StealthMode":
                    if (!LicenseManager.Can(Feature.StealthMode)) { deny(Feature.StealthMode); return; }
                    ShowStealthModePanel();
                    break;

                case "RiskEngine":
                    if (!LicenseManager.Can(Feature.RiskScoreEngine)) { deny(Feature.RiskScoreEngine); return; }
                    ShowRiskEnginePage();
                    break;

                case "StealthPanel":
                    if (!LicenseManager.Can(Feature.StealthMode)) { deny(Feature.StealthMode); return; }
                    ShowStealthPanelPage();
                    break;

                case "UnlockKey":
                    if (!LicenseManager.Can(Feature.CustomUnlockKey)) { deny(Feature.CustomUnlockKey); return; }
                    CustomUnlockKey.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        msg => LogActivity(msg));
                    break;

                case "LockTheme":
                    // Lock themes are available to all plans (cosmetic)
                    ShowLockThemePage();
                    break;

                case "IntruderGallery":
                    // Gallery is always viewable (screenshots are Free-tier)
                    ShowIntruderGallery();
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

                case "UsbBlock":
                    if (!LicenseManager.Can(Feature.UsbBlocking)) { deny(Feature.UsbBlocking); return; }
                    UsbBlocker.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        msg => LogActivity(msg));
                    break;

                // Feature pages from Update2 / Newfeatures.cs
                case "CloudVault":
                    if (!LicenseManager.Can(Feature.CloudVaultBackup)) { deny(Feature.CloudVaultBackup); return; }
                    CloudVaultBackup.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        () => AskPassword(), msg => LogActivity(msg));
                    break;

                case "EmailAlert":
                    if (!LicenseManager.Can(Feature.EmailAlerts)) { deny(Feature.EmailAlerts); return; }
                    IntrusionEmailAlert.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        msg => LogActivity(msg));
                    break;

                case "GpsLog":
                    if (!LicenseManager.Can(Feature.GpsLog)) { deny(Feature.GpsLog); return; }
                    GpsLocationLogger.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1));
                    break;

                case "RemoteWipe":
                    if (!LicenseManager.Can(Feature.RemoteWipe)) { deny(Feature.RemoteWipe); return; }
                    RemoteWipeTrigger.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        msg => LogActivity(msg));
                    break;

                case "KeyloggerDetect":
                    if (!LicenseManager.Can(Feature.KeyloggerScanner)) { deny(Feature.KeyloggerScanner); return; }
                    KeyloggerDetector.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        this, msg => LogActivity(msg));
                    break;

                case "CustomBranding":
                    if (!LicenseManager.Can(Feature.WhiteLabel)) { deny(Feature.WhiteLabel); return; }
                    CustomBranding.BuildPage(content, LsGold, Color.FromArgb(210, 6, 5, 1),
                        () => {
                            titleBar.Text = CustomBranding.Current.AppName;
                            BuildSidebar();
                            pnlTopBar.Invalidate();
                            LogActivity("Custom branding applied: " + CustomBranding.Current.AppName);
                        });
                    break;

                // ── Enterprise only ────────────────────────────────────────
                case "AdminPanel":
                    if (!LicenseManager.Can(Feature.AdminDashboard)) { deny(Feature.AdminDashboard); return; }
                    ShowAdminPanelPage();
                    break;

                case "Modules":
                    ShowModulesPage();
                    break;

                case "RuleEngine":
                    ShowRuleEnginePage();
                    break;

                default:
                    ShowDashboard();
                    break;
            }
        }

        // ═════════════════════════════════════════════════════════════════
        //  STEP 4 — GUARDED ENCRYPT ACTION
        //
        //  In BuildEncryptPanel(), REPLACE the encBtn.Click handler body
        //  with a call to this method:
        //
        //      encBtn.Click += (s, ev) =>
        //          GuardedEncryptFile(selectedFile, ref selectedFile,
        //              fileLabel, status, progressBar, rebuildList);
        // ═════════════════════════════════════════════════════════════════
        internal void GuardedEncryptFile(
            string filePath,
            ref string selectedFileRef,
            Label fileLabel,
            Label status,
            Panel progressBar,
            Action rebuildList)
        {
            if (string.IsNullOrEmpty(filePath))
            { status.Text = "Select a file first."; status.ForeColor = Color.Red; return; }

            // ── Quota check for Free plan ──────────────────────────────────
            if (!LicenseManager.CanEncryptNow(out int used, out int limit))
            {
                string msg = $"Free plan: {used}/{limit} encryptions used today.\n"
                           + "Upgrade to Standard or higher for unlimited encryption.";
                var dr = MessageBox.Show(msg + "\n\nOpen upgrade page?",
                    "Daily Limit Reached", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes) NavigateToGated("LicensePlans");
                return;
            }

            string pass = AskPassword();
            if (pass == null) return;

            try
            {
                string encPath = filePath + ".enc";
                EncryptFile(filePath, encPath, pass);
                File.Delete(filePath);

                if (!encryptedFiles.Contains(encPath)) encryptedFiles.Add(encPath);
                SaveLockedItems();

                // Record toward daily quota (no-op for Standard+)
                LicenseManager.RecordEncryption();

                AnimateProgress(progressBar, 100);
                status.Text = "Encrypted & original deleted: " + Path.GetFileName(encPath);
                status.ForeColor = Color.LimeGreen;
                selectedFileRef = "";
                fileLabel.Text = "No file selected";
                fileLabel.ForeColor = Color.Gray;
                rebuildList?.Invoke();

                // Show remaining quota on Free
                if (LicenseManager.Plan == LicensePlan.Free)
                {
                    LicenseManager.CanEncryptNow(out int usedNow, out int lim);
                    int remaining = lim - usedNow;
                    status.Text += $"  ({remaining} encryption{(remaining == 1 ? "" : "s")} left today)";
                }
            }
            catch (Exception ex) { status.Text = "Error: " + ex.Message; status.ForeColor = Color.Red; }
        }

        // ─── GUARDED SHRED ────────────────────────────────────────────────
        //  In BuildEncryptPanel(), REPLACE shredBtn.Click body with:
        //      shredBtn.Click += (s, ev) =>
        //          GuardedShredFile(selectedFile, ref selectedFile,
        //              fileLabel, status, progressBar, rebuildList);

        internal void GuardedShredFile(
            string filePath,
            ref string selectedFileRef,
            Label fileLabel,
            Label status,
            Panel progressBar,
            Action rebuildList)
        {
            if (string.IsNullOrEmpty(filePath))
            { status.Text = "Select a file first."; status.ForeColor = Color.Red; return; }

            if (!LicenseManager.Can(Feature.SecureShredder))
            {
                LicenseManager.ShowUpgradePrompt(Feature.SecureShredder, this,
                    () => NavigateToGated("LicensePlans"));
                return;
            }

            if (MessageBox.Show(
                $"Permanently destroy '{Path.GetFileName(filePath)}'?",
                "Secure Shred", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                == DialogResult.Yes)
            {
                SecureShred(filePath);
                encryptedFiles.Remove(filePath);
                SaveLockedItems();
                AnimateProgress(progressBar, 100);
                status.Text = "Shredded: " + Path.GetFileName(filePath);
                status.ForeColor = Color.LimeGreen;
                selectedFileRef = "";
                fileLabel.Text = "No file selected";
                fileLabel.ForeColor = Color.Gray;
                rebuildList?.Invoke();
            }
        }

        // ═════════════════════════════════════════════════════════════════
        //  STEP 5 — GUARDED APP LOCK ADD
        //
        //  In ShowAppLock(), REPLACE every  lockedApps.Add(name)  call with:
        //      GuardedAddLockedApp(name, appList, statusLbl);
        // ═════════════════════════════════════════════════════════════════
        internal void GuardedAddLockedApp(string name, ListBox appList, Label statusLbl)
        {
            if (string.IsNullOrEmpty(name)) return;

            if (!LicenseManager.CanAddLockedApp(lockedApps.Count))
            {
                string msg = $"Free plan: max {LicenseManager.FreeAppLockLimit} blocked apps.\n"
                           + "Upgrade to Standard for unlimited app blocking.";
                var dr = MessageBox.Show(msg + "\n\nOpen upgrade page?",
                    "App Lock Limit Reached", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes) NavigateToGated("LicensePlans");
                return;
            }

            if (!name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) name += ".exe";
            if (lockedApps.Contains(name)) return;

            lockedApps.Add(name);
            appList?.Items.Add(name);
            SaveLockedItems();
            LogActivity("App locked: " + name);

            if (statusLbl != null)
            { statusLbl.Text = name + " blocked."; statusLbl.ForeColor = Color.LimeGreen; }

            // Show quota remaining on Free
            if (LicenseManager.Plan == LicensePlan.Free && statusLbl != null)
            {
                int left = LicenseManager.FreeAppLockLimit - lockedApps.Count;
                statusLbl.Text += $"  ({left} slot{(left == 1 ? "" : "s")} remaining)";
            }
        }

        // ═════════════════════════════════════════════════════════════════
        //  STEP 6 — GUARDED STEALTH MODE TOGGLE
        //
        //  In ToggleStealthMode() / the stealth toggle button Click handler,
        //  add this check BEFORE the actual toggle:
        //
        //      if (!GuardStealthMode()) return;
        // ═════════════════════════════════════════════════════════════════
        internal bool GuardStealthMode()
        {
            if (LicenseManager.Can(Feature.StealthMode)) return true;
            LicenseManager.ShowUpgradePrompt(Feature.StealthMode, this,
                () => NavigateToGated("LicensePlans"));
            return false;
        }

        // ═════════════════════════════════════════════════════════════════
        //  STEP 7 — GUARDED PIN SETUP
        //
        //  In ShowPINSetupPage() / ShowPINSetup(), add at the very top:
        //      if (!GuardPin()) return;
        // ═════════════════════════════════════════════════════════════════
        internal bool GuardPin()
        {
            if (LicenseManager.Can(Feature.PinUnlock)) return true;
            LicenseManager.ShowUpgradePrompt(Feature.PinUnlock, this,
                () => NavigateToGated("LicensePlans"));
            return false;
        }

        // ═════════════════════════════════════════════════════════════════
        //  STEP 8 — GUARDED WEBCAM CAPTURE
        //
        //  In the failed-attempt handler where the webcam is triggered,
        //  wrap the capture call with:
        //      if (LicenseManager.Can(Feature.WebcamCapture)) { /* capture */ }
        // ═════════════════════════════════════════════════════════════════
        internal bool CanUseWebcam() => LicenseManager.Can(Feature.WebcamCapture);

        // ═════════════════════════════════════════════════════════════════
        //  STEP 9 — GUARDED ALARM
        //
        //  In the alarm trigger code, wrap with:
        //      if (LicenseManager.Can(Feature.MaxVolumeAlarm)) { /* alarm */ }
        // ═════════════════════════════════════════════════════════════════
        internal bool CanUseAlarm() => LicenseManager.Can(Feature.MaxVolumeAlarm);

        // ═════════════════════════════════════════════════════════════════
        //  STEP 10 — GUARDED AUTO-LOCK TIMER
        //
        //  In LoadSettings() / the auto-lock save path:
        //      if (!LicenseManager.Can(Feature.AutoLockTimer)) autoLockMinutes = 0;
        // ═════════════════════════════════════════════════════════════════
        internal bool CanUseAutoLock() => LicenseManager.Can(Feature.AutoLockTimer);

        // ═════════════════════════════════════════════════════════════════
        //  STEP 11 — GUARDED FOLDER LOCK
        //
        //  In the Folder Lock tab "Add Folder" button Click handler:
        //      if (!GuardFolderLock()) return;
        // ═════════════════════════════════════════════════════════════════
        internal bool GuardFolderLock()
        {
            if (LicenseManager.Can(Feature.FolderLock)) return true;
            LicenseManager.ShowUpgradePrompt(Feature.FolderLock, this,
                () => NavigateToGated("LicensePlans"));
            return false;
        }

        // ═════════════════════════════════════════════════════════════════
        //  STEP 12 — GUARDED ACTIVITY LOG EXPORT
        //
        //  In the Export button Click handler inside the activity log page:
        //      if (!GuardActivityLogExport()) return;
        // ═════════════════════════════════════════════════════════════════
        internal bool GuardActivityLogExport()
        {
            if (LicenseManager.Can(Feature.ActivityLogExport)) return true;
            LicenseManager.ShowUpgradePrompt(Feature.ActivityLogExport, this,
                () => NavigateToGated("LicensePlans"));
            return false;
        }

        // ═════════════════════════════════════════════════════════════════
        //  STEP 13 — GUARDED USB BLOCKER
        //
        //  UsbBlocker.StartDetection() should only run for Pro+.
        //  In Form1 constructor, REPLACE the StartDetection call with:
        //
        //      if (LicenseManager.Can(Feature.UsbBlocking))
        //          UsbBlocker.StartDetection(...);
        // ═════════════════════════════════════════════════════════════════
        internal bool CanUseUsbBlocking() => LicenseManager.Can(Feature.UsbBlocking);

        // ═════════════════════════════════════════════════════════════════
        //  STEP 14 — GUARDED PANIC LOCK
        //
        //  In InitPanicLock() or wherever the F12×3 hotkey is registered:
        //      if (!LicenseManager.Can(Feature.PanicMode)) return;  // at top of method
        // ═════════════════════════════════════════════════════════════════
        internal bool CanUsePanicLock() => LicenseManager.Can(Feature.PanicMode);

        // ═════════════════════════════════════════════════════════════════
        //  STEP 15 — GUARDED ADAPTIVE LOCK
        //
        //  In InitAdaptiveLock():
        //      if (!LicenseManager.Can(Feature.AdaptiveLock)) return;
        // ═════════════════════════════════════════════════════════════════
        internal bool CanUseAdaptiveLock() => LicenseManager.Can(Feature.AdaptiveLock);

        // ═════════════════════════════════════════════════════════════════
        //  SIDEBAR BADGE HELPER
        //  Call this from BuildSidebar() to get the right icon per page.
        //
        //  Usage in BuildSidebar():
        //      string badge = GetSidebarBadge(page);
        //      // append badge to button text or draw it separately
        // ═════════════════════════════════════════════════════════════════
        internal string GetSidebarBadge(string page)
        {
            Feature? f = PageToFeature(page);
            if (f == null) return "";
            if (LicenseManager.Can(f.Value)) return "";

            // Return the minimum plan badge
            LicensePlan req = LicenseManager.RequiredPlanFor(f.Value);
            switch (req)
            {
                case LicensePlan.Standard: return " [STD]";
                case LicensePlan.Pro: return " [PRO]";
                case LicensePlan.Enterprise: return " [ENT]";
                default: return "";
            }
        }

        private static Feature? PageToFeature(string page)
        {
            switch (page)
            {
                case "PINSetup": return Feature.PinUnlock;
                case "StealthMode": return Feature.StealthMode;
                case "StealthPanel": return Feature.StealthMode;
                case "RiskEngine": return Feature.RiskScoreEngine;
                case "UnlockKey": return Feature.CustomUnlockKey;
                case "AdaptiveLock": return Feature.AdaptiveLock;
                case "GhostEnv": return Feature.GhostEnvironment;
                case "Honeytrap": return Feature.GhostEnvironment;
                case "PanicLock": return Feature.PanicMode;
                case "ThreatIntel": return Feature.ThreatIntelligence;
                case "DeveloperAPI": return Feature.MultiDevice;
                case "UsbBlock": return Feature.UsbBlocking;
                case "CloudVault": return Feature.CloudVaultBackup;
                case "EmailAlert": return Feature.EmailAlerts;
                case "GpsLog": return Feature.GpsLog;
                case "RemoteWipe": return Feature.RemoteWipe;
                case "KeyloggerDetect": return Feature.KeyloggerScanner;
                case "CustomBranding": return Feature.WhiteLabel;
                case "AdminPanel": return Feature.AdminDashboard;
                default: return null;
            }
        }

        // ═════════════════════════════════════════════════════════════════
        //  UPGRADE BANNER  — inline panel shown at top of gated pages
        //  when a user somehow reaches them in a degraded state.
        //  (Not usually needed since NavigateToGated blocks entry, but
        //   useful for quota-limited features like encryption.)
        // ═════════════════════════════════════════════════════════════════
        internal Panel BuildUpgradeBanner(Feature f)
        {
            LicensePlan req = LicenseManager.RequiredPlanFor(f);
            string text = $"⚠  {LicenseManager.FriendlyName(f)} requires {req} plan or higher.  " +
                          $"Your plan: {LicenseManager.PlanName}";

            var banner = new Panel
            {
                Dock = DockStyle.Top,
                Height = 38,
                BackColor = Color.FromArgb(60, 197, 160, 80),
            };
            banner.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(100, 197, 160, 80), 1))
                    e.Graphics.DrawLine(pen, 0, banner.Height - 1, banner.Width, banner.Height - 1);
            };

            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(197, 160, 80),
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
            };

            var upgradeBtn = new Button
            {
                Text = "Upgrade →",
                Dock = DockStyle.Right,
                Width = 100,
                BackColor = Color.FromArgb(197, 160, 80),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            upgradeBtn.FlatAppearance.BorderSize = 0;
            upgradeBtn.Click += (s, e) => NavigateToGated("LicensePlans");

            banner.Controls.Add(upgradeBtn);
            banner.Controls.Add(lbl);
            return banner;
        }

        // ═════════════════════════════════════════════════════════════════
        //  ENCRYPTION QUOTA BANNER
        //  Call from BuildEncryptPanel() for Free-plan users:
        //
        //      if (LicenseManager.Plan == LicensePlan.Free)
        //          container.Controls.Add(BuildEncryptQuotaBanner());
        // ═════════════════════════════════════════════════════════════════
        internal Panel BuildEncryptQuotaBanner()
        {
            LicenseManager.CanEncryptNow(out int used, out int limit);
            int remaining = limit - used;
            bool exhausted = remaining <= 0;

            string text = exhausted
                ? $"✗  Daily encryption limit reached ({used}/{limit}).  Resets at midnight."
                : $"◆  Free plan: {used}/{limit} encryptions used today.  {remaining} remaining.";

            var banner = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = exhausted
                    ? Color.FromArgb(60, 180, 30, 30)
                    : Color.FromArgb(40, 197, 160, 80),
            };

            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = exhausted ? Color.FromArgb(255, 100, 100) : Color.FromArgb(197, 160, 80),
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
            };

            var btn = new Button
            {
                Text = "Upgrade →",
                Dock = DockStyle.Right,
                Width = 90,
                BackColor = Color.FromArgb(197, 160, 80),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => NavigateToGated("LicensePlans");

            banner.Controls.Add(btn);
            banner.Controls.Add(lbl);
            return banner;
        }

        // ═════════════════════════════════════════════════════════════════
        //  APP LOCK QUOTA BANNER
        //  Call from ShowAppLock() for Free-plan users.
        // ═════════════════════════════════════════════════════════════════
        internal Panel BuildAppLockQuotaBanner()
        {
            int used = lockedApps.Count;
            int limit = LicenseManager.FreeAppLockLimit;
            bool full = used >= limit;

            string text = full
                ? $"✗  App lock limit reached ({used}/{limit} apps).  Upgrade for unlimited."
                : $"◆  Free plan: {used}/{limit} app slots used.";

            var banner = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = full
                    ? Color.FromArgb(60, 180, 30, 30)
                    : Color.FromArgb(40, 197, 160, 80),
            };

            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = full ? Color.FromArgb(255, 100, 100) : Color.FromArgb(197, 160, 80),
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
            };

            var btn = new Button
            {
                Text = "Upgrade →",
                Dock = DockStyle.Right,
                Width = 90,
                BackColor = Color.FromArgb(197, 160, 80),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => NavigateToGated("LicensePlans");

            banner.Controls.Add(btn);
            banner.Controls.Add(lbl);
            return banner;
        }

        // ═════════════════════════════════════════════════════════════════
        //  ACTIVITY LOG LINE LIMITER
        //  Call from the activity-log display code:
        //
        //      string[] lines = GetActivityLogLines();
        // ═════════════════════════════════════════════════════════════════
        internal string[] GetActivityLogLines()
        {
            if (!File.Exists(logFile)) return Array.Empty<string>();
            var all = File.ReadAllLines(logFile);

            int limit = LicenseManager.ActivityLogLineLimit;
            if (limit < 0) return all; // unlimited

            // Return only the last N lines
            return all.Length <= limit
                ? all
                : all.Skip(all.Length - limit).ToArray();
        }
    }
}