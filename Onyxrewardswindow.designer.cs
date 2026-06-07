using System;
using System.Drawing;
using System.Windows.Forms;

namespace SecureLockApp
{
    partial class OnyxRewardsWindow
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // ── Form ────────────────────────────────────────────────────
            this.Text = "Onyx Rewards";
            this.Size = new Size(780, 680);
            this.MinimumSize = new Size(720, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(10, 12, 22);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 9f);

            // ── Header strip ────────────────────────────────────────────
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(14, 18, 34),
                Padding = new Padding(18, 0, 18, 0)
            };

            lblUserEmail = new Label
            {
                AutoSize = true,
                ForeColor = Color.FromArgb(140, 140, 165),
                Font = new Font("Segoe UI", 9f),
                Location = new Point(18, 12)
            };

            lblBalanceLbl = new Label
            {
                Text = "YOUR BALANCE",
                AutoSize = true,
                ForeColor = Color.FromArgb(100, 100, 130),
                Font = new Font("Segoe UI", 7f, FontStyle.Bold),
                Location = new Point(18, 32)
            };

            lblBalance = new Label
            {
                AutoSize = true,
                ForeColor = Color.FromArgb(212, 160, 23),
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                Location = new Point(16, 42)
            };

            lblFooterStatus = new Label
            {
                Text = "Loading...",
                AutoSize = true,
                ForeColor = Color.FromArgb(120, 120, 150),
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(500, 52)
            };

            pnlHeader.Controls.AddRange(new Control[]
            {
                lblUserEmail, lblBalanceLbl, lblBalance, lblFooterStatus
            });

            // ── Tab control ─────────────────────────────────────────────
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5f),
                DrawMode = TabDrawMode.OwnerDrawFixed,
                ItemSize = new Size(110, 32),
                Padding = new Point(12, 6)
            };
            tabControl.DrawItem += TabControl_DrawItem;

            tabEarn    = new TabPage { Text = "Daily",    BackColor = Color.FromArgb(13, 16, 28), Padding = new Padding(18) };
            tabTweet   = new TabPage { Text = "Tweet",    BackColor = Color.FromArgb(13, 16, 28), Padding = new Padding(18) };
            tabTasks   = new TabPage { Text = "Tasks",    BackColor = Color.FromArgb(13, 16, 28), Padding = new Padding(18) };
            tabInvite  = new TabPage { Text = "Referral", BackColor = Color.FromArgb(13, 16, 28), Padding = new Padding(18) };
            tabRewards = new TabPage { Text = "Redeem",   BackColor = Color.FromArgb(13, 16, 28), Padding = new Padding(18) };
            tabHistory = new TabPage { Text = "History",  BackColor = Color.FromArgb(13, 16, 28), Padding = new Padding(18) };

            tabControl.TabPages.AddRange(new TabPage[]
            {
                tabEarn, tabTweet, tabTasks, tabInvite, tabRewards, tabHistory
            });

            // ── TAB: Daily Earn ─────────────────────────────────────────
            BuildDailyTab();

            // ── TAB: Tweet ──────────────────────────────────────────────
            BuildTweetTab();

            // ── TAB: Tasks ──────────────────────────────────────────────
            BuildTasksTab();

            // ── TAB: Invite / Referral ──────────────────────────────────
            BuildInviteTab();

            // ── TAB: Redeem ─────────────────────────────────────────────
            BuildRedeemTab();

            // ── TAB: History ─────────────────────────────────────────────
            BuildHistoryTab();

            // ── Wire up form ────────────────────────────────────────────
            this.Controls.Add(tabControl);
            this.Controls.Add(pnlHeader);

            this.Load += new EventHandler(this.OnyxRewardsWindow_Load);
            this.ResumeLayout(false);
        }

        // ── Custom tab drawing (gold accent on selected) ─────────────────
        private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tab = tabControl.TabPages[e.Index];
            var bounds = tabControl.GetTabRect(e.Index);
            bool selected = (tabControl.SelectedIndex == e.Index);

            using (var bg = new SolidBrush(selected
                ? Color.FromArgb(212, 160, 23)
                : Color.FromArgb(20, 22, 38)))
                e.Graphics.FillRectangle(bg, bounds);

            var textColor = selected ? Color.FromArgb(10, 12, 22) : Color.FromArgb(170, 170, 195);
            TextRenderer.DrawText(e.Graphics, tab.Text, new Font("Segoe UI", 9f, selected ? FontStyle.Bold : FontStyle.Regular),
                bounds, textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void BuildDailyTab()
        {
            var lbl1 = Header("Daily Check-In  ◆ +2 Onyx");
            lbl1.Location = new Point(0, 10);

            var lblSub = SubLabel("Log in every day to earn 2 Onyx. Streak bonuses apply!");
            lblSub.Location = new Point(0, 48);

            lblDailyStatus = new Label
            {
                Text = "Checking...",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 100)
            };

            btnClaimDaily = GoldButton("Claim Daily Onyx  (+2)", new Point(0, 145), new Size(260, 44));
            btnClaimDaily.Click += new EventHandler(this.btnClaimDaily_Click);

            tabEarn.Controls.AddRange(new Control[] { lbl1, lblSub, lblDailyStatus, btnClaimDaily });
        }

        private void BuildTweetTab()
        {
            var lbl1 = Header("Tweet About OnyxLock  ◆ +50 Onyx");
            lbl1.Location = new Point(0, 10);

            lblTweetUrlLbl = SubLabel("Paste your Twitter / X post URL below. Earn +50 Onyx on approval.");
            lblTweetUrlLbl.Location = new Point(0, 48);

            txtTweetUrl = new TextBox
            {
                Location = new Point(0, 100),
                Size = new Size(500, 30),
                BackColor = Color.FromArgb(20, 22, 38),
                ForeColor = Color.Gray,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f),
                Text = "https://x.com/youraccount/status/..."
            };
            txtTweetUrl.GotFocus += (s, e) => {
                if (txtTweetUrl.Text == "https://x.com/youraccount/status/...") {
                    txtTweetUrl.Text = "";
                    txtTweetUrl.ForeColor = Color.White;
                }
            };
            txtTweetUrl.LostFocus += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtTweetUrl.Text)) {
                    txtTweetUrl.Text = "https://x.com/youraccount/status/...";
                    txtTweetUrl.ForeColor = Color.Gray;
                }
            };

            btnSubmitTweet = GoldButton("Submit for Review", new Point(0, 145), new Size(200, 38));
            btnSubmitTweet.Click += new EventHandler(this.btnSubmitTweet_Click);

            lblTweetStatus = new Label
            {
                AutoSize = true,
                Location = new Point(0, 200),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(140, 140, 170)
            };

            tabTweet.Controls.AddRange(new Control[] { lbl1, lblTweetUrlLbl, txtTweetUrl, btnSubmitTweet, lblTweetStatus });
        }

        private void BuildTasksTab()
        {
            var lbl1 = Header("Community Tasks");
            lbl1.Location = new Point(0, 10);

            var lblSub = SubLabel("Complete tasks posted by Onyx admins and earn bonus Onyx points.");
            lblSub.Location = new Point(0, 48);

            pnlTasksList = new Panel
            {
                Location = new Point(0, 80),
                Size = new Size(680, 440),
                AutoScroll = true,
                BackColor = Color.FromArgb(13, 16, 28)
            };

            lblTasksEmpty = new Label
            {
                Text = "No active tasks at the moment. Check back soon!",
                ForeColor = Color.FromArgb(100, 100, 130),
                Font = new Font("Segoe UI", 10f, FontStyle.Italic),
                AutoSize = true,
                Location = new Point(20, 20)
            };
            pnlTasksList.Controls.Add(lblTasksEmpty);

            tabTasks.Controls.AddRange(new Control[] { lbl1, lblSub, pnlTasksList });
        }

        private void BuildInviteTab()
        {
            var lbl1 = Header("Referral Program  ◆ +100 Onyx per invite");
            lbl1.Location = new Point(0, 10);

            var lblSub = SubLabel("Share your unique code. Earn 100 Onyx for every friend who signs up.");
            lblSub.Location = new Point(0, 48);

            lblRefCodeLbl = SubLabel("YOUR REFERRAL CODE");
            lblRefCodeLbl.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            lblRefCodeLbl.ForeColor = Color.FromArgb(100, 100, 130);
            lblRefCodeLbl.Location = new Point(0, 100);

            lblReferralCode = new Label
            {
                Text = "Loading...",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.FromArgb(212, 160, 23),
                AutoSize = true,
                Location = new Point(0, 118)
            };

            btnCopyCode = GoldButton("Copy Code", new Point(0, 175), new Size(160, 38));
            btnCopyCode.Click += new EventHandler(this.btnCopyCode_Click);

            lblInviteCountLbl = SubLabel("FRIENDS INVITED");
            lblInviteCountLbl.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            lblInviteCountLbl.ForeColor = Color.FromArgb(100, 100, 130);
            lblInviteCountLbl.Location = new Point(0, 240);

            lblInviteCount = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(0, 258)
            };

            lblOnyxInviteLbl = SubLabel("ONYX FROM INVITES");
            lblOnyxInviteLbl.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            lblOnyxInviteLbl.ForeColor = Color.FromArgb(100, 100, 130);
            lblOnyxInviteLbl.Location = new Point(200, 240);

            lblOnyxFromInvites = new Label
            {
                Text = "◆ 0",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.FromArgb(212, 160, 23),
                AutoSize = true,
                Location = new Point(200, 258)
            };

            tabInvite.Controls.AddRange(new Control[]
            {
                lbl1, lblSub, lblRefCodeLbl, lblReferralCode,
                btnCopyCode, lblInviteCountLbl, lblInviteCount,
                lblOnyxInviteLbl, lblOnyxFromInvites
            });
        }

        private void BuildRedeemTab()
        {
            var lbl1 = Header("Redeem Your Onyx");
            lbl1.Location = new Point(0, 10);

            var lblSub = SubLabel("Spend your earned Onyx on real subscription rewards.");
            lblSub.Location = new Point(0, 48);

            btnRedeem1 = new Button(); SetupRedeemButton(btnRedeem1, "1 Month Free",                  "1month",        7000,  0, 90);
            btnRedeem2 = new Button(); SetupRedeemButton(btnRedeem2, "25% Discount",                  "discount25",   12000,  0, 140);
            btnRedeem3 = new Button(); SetupRedeemButton(btnRedeem3, "1 Free Month + 30% Discount",   "month_plus_30",25000,  0, 190);
            btnRedeem4 = new Button();
            btnRedeem4.Text = "More rewards coming soon…";
            btnRedeem4.Location = new Point(0, 240);
            btnRedeem4.Size = new Size(360, 36);
            btnRedeem4.BackColor = Color.FromArgb(18, 20, 36);
            btnRedeem4.ForeColor = Color.FromArgb(80, 80, 100);
            btnRedeem4.FlatStyle = FlatStyle.Flat;
            btnRedeem4.FlatAppearance.BorderColor = Color.FromArgb(35, 35, 55);
            btnRedeem4.Enabled = false;

            tabRewards.Controls.AddRange(new Control[] { lbl1, lblSub, btnRedeem1, btnRedeem2, btnRedeem3, btnRedeem4 });
        }

        private void BuildHistoryTab()
        {
            var lbl1 = Header("Points History");
            lbl1.Location = new Point(0, 10);

            lstHistory = new ListBox
            {
                Location = new Point(0, 52),
                Size = new Size(680, 430),
                BackColor = Color.FromArgb(18, 20, 36),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 9f),
                ItemHeight = 22,
                IntegralHeight = false
            };

            tabHistory.Controls.AddRange(new Control[] { lbl1, lstHistory });
        }

        // ── Helper to configure redeem buttons consistently ───────────────
        private void SetupRedeemButton(Button btn, string label, string rewardType, int cost, int x, int y)
        {
            btn.Text = label + "  —  ◆ " + cost.ToString("N0");
            btn.Tag = rewardType + "|" + cost;
            btn.Location = new Point(x, y);
            btn.Size = new Size(360, 38);
            btn.BackColor = Color.FromArgb(12, 17, 32);
            btn.ForeColor = Color.FromArgb(212, 160, 23);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(50, 40, 8);
            btn.Font = new Font("Segoe UI", 10f);
            btn.Cursor = Cursors.Hand;
            btn.Click += new EventHandler(this.btnRedeem_Click);
        }

        // ── Small helpers ────────────────────────────────────────────────
        private Label Header(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(212, 160, 23),
                AutoSize = true
            };
        }

        private Label SubLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(160, 160, 190),
                AutoSize = true
            };
        }

        private Button GoldButton(string text, Point loc, Size size)
        {
            var btn = new Button
            {
                Text = text,
                Location = loc,
                Size = size,
                BackColor = Color.FromArgb(212, 160, 23),
                ForeColor = Color.FromArgb(10, 12, 22),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        #endregion

        // ── Declared controls ────────────────────────────────────────────
        private Label lblUserEmail;
        private Label lblBalanceLbl;
        private Label lblBalance;
        private TabControl tabControl;
        private TabPage tabEarn;
        private TabPage tabTweet;
        private TabPage tabTasks;
        private TabPage tabInvite;
        private TabPage tabRewards;
        private TabPage tabHistory;
        private Label lblDailyStatus;
        private Button btnClaimDaily;
        private Label lblTweetUrlLbl;
        private TextBox txtTweetUrl;
        private Button btnSubmitTweet;
        private Label lblTweetStatus;
        private Panel pnlTasksList;
        private Label lblTasksEmpty;
        private Label lblRefCodeLbl;
        private Label lblReferralCode;
        private Button btnCopyCode;
        private Label lblInviteCountLbl;
        private Label lblInviteCount;
        private Label lblOnyxInviteLbl;
        private Label lblOnyxFromInvites;
        private Button btnRedeem1;
        private Button btnRedeem2;
        private Button btnRedeem3;
        private Button btnRedeem4;
        private ListBox lstHistory;
        private Label lblFooterStatus;
    }
}
