using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace SecureLockApp
{
    // ── Simple model for admin-posted tasks ──────────────────────────────────
    public class OnyxTask
    {
        public int    Id          { get; set; }
        public string Title       { get; set; }
        public string Description { get; set; }
        public int    Reward      { get; set; }
        public string Link        { get; set; }   // optional action URL
        public string Type        { get; set; }   // "follow", "retweet", "visit", "custom" …
        public string Status      { get; set; }   // "active" | "expired"
    }

    public partial class OnyxRewardsWindow : Form
    {
        private OnyxService _svc => OnyxService.Instance;

        public OnyxRewardsWindow()
        {
            InitializeComponent();
            this.Load += async (s, e) => await LoadAllAsync();
        }

        // ══════════════════════════════════════════════════════
        //  LOAD
        // ══════════════════════════════════════════════════════
        private async Task LoadAllAsync()
        {
            try
            {
                SetStatus("Loading your Onyx profile…");
                await _svc.RefreshProfileAsync();
                RefreshUI();
                await LoadHistoryAsync();
                await LoadTasksAsync();
                SetStatus("Ready");
            }
            catch (Exception ex)
            {
                SetStatus("Error: " + ex.Message);
            }
        }

        // ── Refresh all bound labels from the current profile ────────────────
        private void RefreshUI()
        {
            var p = _svc.CurrentProfile;
            if (p == null) return;

            // Header: email + balance
            if (lblUserEmail != null)
                lblUserEmail.Text = "Logged in as: " + p.UserId;

            if (lblBalance != null)
                lblBalance.Text = "◆ " + p.Balance.ToString("N0") + " Onyx";

            // Daily claim status
            bool canClaim = _svc.CanClaimDaily();
            if (lblDailyStatus != null)
            {
                lblDailyStatus.Text = canClaim
                    ? "✅ Available — claim your +2 Onyx now!"
                    : "⏳ Already claimed today. Come back tomorrow.";
                lblDailyStatus.ForeColor = canClaim ? Color.LimeGreen : Color.Orange;
            }
            if (btnClaimDaily != null)
                btnClaimDaily.Enabled = canClaim;

            // Referral
            if (lblReferralCode != null)
                lblReferralCode.Text = !string.IsNullOrEmpty(p.ReferralCode)
                    ? p.ReferralCode
                    : "LOCK-" + (p.UserId ?? "????").GetHashCode().ToString("X").Substring(0, 6).ToUpper();

            if (lblInviteCount != null)
                lblInviteCount.Text = p.InviteCount.ToString();

            if (lblOnyxFromInvites != null)
                lblOnyxFromInvites.Text = "◆ " + p.OnyxFromInvites.ToString("N0");

            // Redeem buttons – enabled only when balance is sufficient
            if (btnRedeem1 != null) btnRedeem1.Enabled = p.Balance >= 7000;
            if (btnRedeem2 != null) btnRedeem2.Enabled = p.Balance >= 12000;
            if (btnRedeem3 != null) btnRedeem3.Enabled = p.Balance >= 25000;
            if (btnRedeem4 != null) btnRedeem4.Enabled = false; // reserved
        }

        // ── History tab ──────────────────────────────────────────────────────
        private async Task LoadHistoryAsync()
        {
            if (lstHistory == null) return;
            try
            {
                var history = await _svc.GetHistoryAsync();
                lstHistory.Items.Clear();
                if (history == null || history.Count == 0)
                {
                    lstHistory.Items.Add("No transactions yet.");
                    return;
                }
                foreach (var item in history)
                    lstHistory.Items.Add(item);
            }
            catch
            {
                lstHistory.Items.Clear();
                lstHistory.Items.Add("Could not load history.");
            }
        }

        // ── Tasks tab ────────────────────────────────────────────────────────
        private async Task LoadTasksAsync()
        {
            if (pnlTasksList == null) return;
            SetStatus("Loading community tasks…");
            try
            {
                var tasks = await FetchTasksAsync();
                RenderTasks(tasks);
            }
            catch
            {
                RenderTasks(null);
            }
        }

        /// <summary>
        /// Fetches active tasks from the API.
        /// Endpoint: GET /onyx/tasks  → returns JSON array of OnyxTask.
        /// Falls back to an empty list if the endpoint is not yet live.
        /// </summary>
        private async Task<List<OnyxTask>> FetchTasksAsync()
        {
            try
            {
                var http   = _svc.GetHttpClient();
                var resp   = await http.GetAsync("https://onyxlock-api.onrender.com/api/onyx/tasks");
                if (!resp.IsSuccessStatusCode) return new List<OnyxTask>();
                string json = await resp.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<OnyxTask>>(json) ?? new List<OnyxTask>();
            }
            catch
            {
                return new List<OnyxTask>();
            }
        }

        private void RenderTasks(List<OnyxTask> tasks)
        {
            if (pnlTasksList == null) return;
            pnlTasksList.SuspendLayout();
            pnlTasksList.Controls.Clear();

            if (tasks == null || tasks.Count == 0)
            {
                pnlTasksList.Controls.Add(lblTasksEmpty);
                pnlTasksList.ResumeLayout();
                return;
            }

            int y = 8;
            foreach (var task in tasks)
            {
                var card = BuildTaskCard(task, ref y);
                pnlTasksList.Controls.Add(card);
            }
            pnlTasksList.ResumeLayout();
        }

        private Panel BuildTaskCard(OnyxTask task, ref int y)
        {
            var card = new Panel
            {
                Location    = new Point(8, y),
                Size        = new Size(650, 94),
                BackColor   = Color.FromArgb(18, 22, 40),
                BorderStyle = BorderStyle.None,
                Cursor      = Cursors.Default
            };

            // Gold left bar
            var bar = new Panel
            {
                Location  = new Point(0, 0),
                Size      = new Size(4, 94),
                BackColor = Color.FromArgb(212, 160, 23)
            };

            var lblTitle = new Label
            {
                Text      = task.Title ?? "Task",
                Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = true,
                Location  = new Point(16, 10)
            };

            var lblDesc = new Label
            {
                Text      = task.Description ?? "",
                Font      = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(160, 160, 190),
                AutoSize  = false,
                Size      = new Size(460, 34),
                Location  = new Point(16, 30)
            };

            var lblReward = new Label
            {
                Text      = "◆ +" + task.Reward.ToString("N0"),
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(212, 160, 23),
                AutoSize  = true,
                Location  = new Point(16, 66)
            };

            card.Controls.AddRange(new Control[] { bar, lblTitle, lblDesc, lblReward });

            // Optional action button (if task has a link)
            if (!string.IsNullOrEmpty(task.Link))
            {
                var btnGo = new Button
                {
                    Text      = "Open Task ↗",
                    Location  = new Point(548, 30),
                    Size      = new Size(92, 30),
                    BackColor = Color.FromArgb(212, 160, 23),
                    ForeColor = Color.FromArgb(10, 12, 22),
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Cursor    = Cursors.Hand,
                    Tag       = task.Link
                };
                btnGo.FlatAppearance.BorderSize = 0;
                btnGo.Click += (s, e) =>
                {
                    try { System.Diagnostics.Process.Start(btnGo.Tag.ToString()); }
                    catch { }
                };
                card.Controls.Add(btnGo);
            }

            y += 102; // next card position
            return card;
        }

        // ══════════════════════════════════════════════════════
        //  DAILY CLAIM
        // ══════════════════════════════════════════════════════
        private async void btnClaimDaily_Click(object sender, EventArgs e)
        {
            btnClaimDaily.Enabled = false;
            SetStatus("Claiming daily Onyx…");

            var result = await _svc.ClaimDailyAsync();
            if (result.Success)
            {
                RefreshUI();           // updates balance label immediately
                await LoadHistoryAsync();
                SetStatus("✅ Claimed ◆ +2 Onyx!");
                ShowToast("+ ◆ 2 Daily Onyx awarded!\n\nYour new balance: ◆ " +
                          (_svc.CurrentProfile?.Balance.ToString("N0") ?? "?"));
            }
            else
            {
                SetStatus("⚠  " + result.Message);
                btnClaimDaily.Enabled = _svc.CanClaimDaily();
            }
        }

        // ══════════════════════════════════════════════════════
        //  TWEET SUBMIT
        // ══════════════════════════════════════════════════════
        private async void btnSubmitTweet_Click(object sender, EventArgs e)
        {
            string url = txtTweetUrl?.Text.Trim() ?? "";
            if (string.IsNullOrEmpty(url) ||
                (!url.StartsWith("https://twitter.com") && !url.StartsWith("https://x.com")))
            {
                if (lblTweetStatus != null)
                {
                    lblTweetStatus.Text = "Please enter a valid Twitter / X post URL.";
                    lblTweetStatus.ForeColor = Color.Orange;
                }
                return;
            }

            if (lblTweetStatus != null)
            {
                lblTweetStatus.Text = "Submitting…";
                lblTweetStatus.ForeColor = Color.LightBlue;
            }
            SetStatus("Submitting tweet for review (+50 Onyx on approval)…");

            var result = await _svc.SubmitTweetAsync(url);
            if (result.Success)
            {
                if (txtTweetUrl != null) txtTweetUrl.Clear();
                if (lblTweetStatus != null)
                {
                    lblTweetStatus.Text = "✅ Submitted! Pending review — +50 Onyx awarded on approval.";
                    lblTweetStatus.ForeColor = Color.LimeGreen;
                }
                SetStatus("Tweet submitted for review.");
            }
            else
            {
                if (lblTweetStatus != null)
                {
                    lblTweetStatus.Text = "⚠  " + result.Message;
                    lblTweetStatus.ForeColor = Color.Orange;
                }
                SetStatus("Submission failed.");
            }
        }

        // ══════════════════════════════════════════════════════
        //  REDEEM
        // ══════════════════════════════════════════════════════
        private async void btnRedeem_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var parts = btn.Tag?.ToString().Split('|');
            if (parts == null || parts.Length < 2) return;

            string rewardType = parts[0];
            int cost = int.Parse(parts[1]);

            string friendlyName, description;
            switch (rewardType)
            {
                case "1month":
                    friendlyName = "1 Month Free";
                    description  = "Your next billing cycle will be completely free.";
                    break;
                case "discount25":
                    friendlyName = "25% Discount";
                    description  = "25% off your next payment.";
                    break;
                case "month_plus_30":
                    friendlyName = "1 Free Month + 30% Discount";
                    description  = "1 free month plus 30% off Standard & Enterprise plans.";
                    break;
                default:
                    friendlyName = rewardType;
                    description  = "";
                    break;
            }

            var profile = _svc.CurrentProfile;
            if (profile == null) return;

            if (profile.Balance < cost)
            {
                MessageBox.Show(
                    $"Not enough Onyx.\n\nYou need ◆ {cost:N0} but have ◆ {profile.Balance:N0}.",
                    "Insufficient Onyx", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Redeem '{friendlyName}' for ◆ {cost:N0} Onyx?\n\n" +
                $"{description}\n\n" +
                $"Your balance: ◆ {profile.Balance:N0}\n" +
                $"After redemption: ◆ {(profile.Balance - cost):N0}\n\n" +
                "Your points will reset after redemption.\n" +
                "This cannot be undone.",
                "Confirm Redemption", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            btn.Enabled = false;
            SetStatus($"Redeeming {friendlyName}…");

            var result = await _svc.RedeemRewardAsync(rewardType, cost);
            if (result.Success)
            {
                RefreshUI();
                await LoadHistoryAsync();
                SetStatus($"✅ {friendlyName} redeemed! Points reset.");
                MessageBox.Show(
                    $"✅ {friendlyName} has been applied!\n\n{result.Message}\n\nYour Onyx balance has been reset.",
                    "Reward Redeemed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                SetStatus("⚠  " + result.Message);
                MessageBox.Show("Redemption failed: " + result.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btn.Enabled = true;
            }
        }

        // ══════════════════════════════════════════════════════
        //  COPY REFERRAL CODE
        // ══════════════════════════════════════════════════════
        private void btnCopyCode_Click(object sender, EventArgs e)
        {
            string code = lblReferralCode?.Text ?? "";
            if (!string.IsNullOrEmpty(code) && code != "Loading…")
            {
                Clipboard.SetText(code);
                SetStatus("✅ Referral code copied! You earn ◆ +100 Onyx per successful referral.");
                ShowToast("Code copied: " + code + "\n\nShare this code — earn ◆ +100 Onyx for each friend who signs up!");
            }
        }

        // ══════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════
        private void SetStatus(string msg)
        {
            if (lblFooterStatus == null) return;
            if (lblFooterStatus.InvokeRequired)
                lblFooterStatus.Invoke(new Action(() => lblFooterStatus.Text = msg));
            else
                lblFooterStatus.Text = msg;
        }

        private void ShowToast(string msg)
        {
            MessageBox.Show(msg, "OnyxLock Rewards", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OnyxRewardsWindow_Load(object sender, EventArgs e) { }
    }
}
