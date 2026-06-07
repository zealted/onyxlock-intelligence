#pragma warning disable CS0169  // field never used
#pragma warning disable CS0414  // field assigned but value never used
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

// ═══════════════════════════════════════════════════════════════
//  SOCIAL TASKS — USER PANEL
//  Drop this Panel into OnyxRewardsWindow after the tweet section
//
//  Usage:
//      var socialPanel = new SocialTasksUserPanel();
//      this.Controls.Add(socialPanel);
// ═══════════════════════════════════════════════════════════════

namespace SecureLockApp
{
    public class SocialTasksUserPanel : Panel
    {
        private readonly OnyxSocialTaskService _svc = OnyxSocialTaskService.Instance;
        private FlowLayoutPanel _taskFlow;
        private Label _lblStatus;

        public SocialTasksUserPanel()
        {
            Dock = DockStyle.Top;
            AutoSize = true;
            BackColor = OnyxTheme.BgDark;
            Padding = new Padding(0, 8, 0, 8);
            Build();
        }

        private void Build()
        {
            // Section header
            Label hdr = OnyxTheme.MakeLabel("🎯  SOCIAL TASKS", 10f, OnyxTheme.Gold);
            hdr.Dock = DockStyle.Top;
            hdr.Padding = new Padding(4, 0, 0, 6);
            Controls.Add(hdr);

            _lblStatus = new Label();
            _lblStatus.Text = "Loading tasks...";
            _lblStatus.ForeColor = OnyxTheme.GoldDim;
            _lblStatus.BackColor = Color.Transparent;
            _lblStatus.Font = OnyxTheme.FontReg(9f);
            _lblStatus.AutoSize = true;
            _lblStatus.Dock = DockStyle.Top;
            Controls.Add(_lblStatus);

            _taskFlow = new FlowLayoutPanel();
            _taskFlow.Dock = DockStyle.Top;
            _taskFlow.AutoSize = true;
            _taskFlow.FlowDirection = FlowDirection.TopDown;
            _taskFlow.WrapContents = false;
            _taskFlow.BackColor = Color.Transparent;
            Controls.Add(_taskFlow);

            // Load tasks async after paint
            var t = new System.Windows.Forms.Timer();
            t.Interval = 200;
            t.Tick += async (s, e) => { t.Stop(); await RefreshAsync(); };
            t.Start();
        }

        public async Task RefreshAsync()
        {
            SetStatus("Loading tasks...");
            var tasks = await _svc.GetActiveTasksAsync();

            if (InvokeRequired) { Invoke(new Action(() => RenderTasks(tasks))); }
            else { RenderTasks(tasks); }
        }

        private void RenderTasks(List<SocialTask> tasks)
        {
            _taskFlow.Controls.Clear();

            if (tasks == null || tasks.Count == 0)
            {
                SetStatus("No social tasks available right now. Check back soon!");
                return;
            }

            SetStatus("");

            foreach (SocialTask task in tasks)
            {
                SocialTask cap = task;
                Panel card = MakeTaskCard(cap);
                _taskFlow.Controls.Add(card);
            }
        }

        // ── Task card ─────────────────────────────────────────────
        private Panel MakeTaskCard(SocialTask task)
        {
            Panel card = new Panel();
            card.Width = 680;
            card.Height = 100;
            card.BackColor = OnyxTheme.BgCard;
            card.Margin = new Padding(0, 0, 0, 8);
            card.Padding = new Padding(12);
            card.Paint += (s, e) =>
            {
                Color accent = PlatformColor(task.Platform);
                Pen pen = new Pen(accent, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                // left accent bar
                e.Graphics.FillRectangle(new SolidBrush(accent), 0, 0, 3, card.Height);
                pen.Dispose();
            };

            // Left: title + desc + platform badge
            Label lblTitle = new Label();
            lblTitle.Text = PlatformIcon(task.Platform) + "  " + task.Title;
            lblTitle.ForeColor = OnyxTheme.Gold;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = OnyxTheme.FontBig(10f);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(16, 10);
            card.Controls.Add(lblTitle);

            Label lblDesc = new Label();
            lblDesc.Text = task.Description;
            lblDesc.ForeColor = OnyxTheme.GoldDim;
            lblDesc.BackColor = Color.Transparent;
            lblDesc.Font = OnyxTheme.FontReg(8.5f);
            lblDesc.AutoSize = true;
            lblDesc.Location = new Point(16, 32);
            card.Controls.Add(lblDesc);

            // Reward badge
            Label lblReward = new Label();
            lblReward.Text = "◆ +" + task.OnyxReward + " Onyx";
            lblReward.ForeColor = OnyxTheme.Green;
            lblReward.BackColor = Color.Transparent;
            lblReward.Font = OnyxTheme.FontBig(9f);
            lblReward.AutoSize = true;
            lblReward.Location = new Point(16, 54);
            card.Controls.Add(lblReward);

            // Type badge
            Label lblType = new Label();
            lblType.Text = task.TaskType == "screenshot" ? "📸 Upload Screenshot" : "🔗 Drop a Link";
            lblType.ForeColor = OnyxTheme.BlueBadge;
            lblType.BackColor = Color.Transparent;
            lblType.Font = OnyxTheme.FontReg(8f);
            lblType.AutoSize = true;
            lblType.Location = new Point(16, 74);
            card.Controls.Add(lblType);

            // Submit button (right side)
            Button btnSubmit = new Button();
            btnSubmit.Text = "SUBMIT";
            btnSubmit.Width = 100;
            btnSubmit.Height = 30;
            btnSubmit.Location = new Point(card.Width - 120, 34);
            btnSubmit.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            OnyxTheme.StyleButton(btnSubmit, OnyxTheme.Gold, OnyxTheme.BgCard);
            btnSubmit.Click += async (s, e) => await HandleSubmitAsync(task, btnSubmit);
            card.Controls.Add(btnSubmit);

            return card;
        }

        // ── Submit handler ────────────────────────────────────────
        private async Task HandleSubmitAsync(SocialTask task, Button btn)
        {
            string userId = OnyxService.Instance.CurrentProfile?.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                MessageBox.Show("You must be logged in.", "Not logged in",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ApiResult result;

            if (task.TaskType == "link")
            {
                // ── Link submission ───────────────────────────────
                string url = WinFormsInputBox.Show(
                    "Paste the link to your submission:", task.Title, "https://");

                if (string.IsNullOrEmpty(url) || url == "https://") return;

                btn.Enabled = false;
                SetStatus("Submitting...");
                result = await _svc.SubmitLinkTaskAsync(userId, task.Id, url);
            }
            else
            {
                // ── Screenshot submission ─────────────────────────
                using (OpenFileDialog dlg = new OpenFileDialog())
                {
                    dlg.Title = "Select your screenshot";
                    dlg.Filter = "Images (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";
                    if (dlg.ShowDialog() != DialogResult.OK) return;

                    btn.Enabled = false;
                    SetStatus("Uploading screenshot...");

                    byte[] bytes = File.ReadAllBytes(dlg.FileName);
                    string base64 = Convert.ToBase64String(bytes);
                    result = await _svc.SubmitScreenshotTaskAsync(userId, task.Id, base64);
                }
            }

            if (result.Success)
            {
                btn.Text = "PENDING ✓";
                btn.Enabled = false;
                SetStatus("✅ Submitted! Awaiting admin review.");
                MessageBox.Show(
                    "Submitted successfully!\n\n◆ +" + task.OnyxReward +
                    " Onyx will be awarded after admin approval.",
                    "Task Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                btn.Enabled = true;
                SetStatus("⚠ " + result.Message);
                MessageBox.Show("Submission failed: " + result.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ── Helpers ───────────────────────────────────────────────
        private void SetStatus(string msg)
        {
            if (_lblStatus.InvokeRequired)
                _lblStatus.Invoke(new Action(() => _lblStatus.Text = msg));
            else
                _lblStatus.Text = msg;
        }

        private static Color PlatformColor(string platform)
        {
            switch ((platform ?? "").ToLower())
            {
                case "twitter": return Color.FromArgb(29, 161, 242);
                case "instagram": return Color.FromArgb(225, 48, 108);
                case "tiktok": return Color.FromArgb(105, 201, 208);
                default: return Color.FromArgb(212, 160, 23);
            }
        }

        private static string PlatformIcon(string platform)
        {
            switch ((platform ?? "").ToLower())
            {
                case "twitter": return "🐦";
                case "instagram": return "📸";
                case "tiktok": return "🎵";
                default: return "🎯";
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════
    //  SOCIAL TASKS — ADMIN TAB
    //  Add this TabPage to OnyxAdminForm's TabControl
    //
    //  Usage inside OnyxAdminForm.BuildForm():
    //      tabs.TabPages.Add(SocialTasksAdminTab.Build(SetStatus));
    // ═══════════════════════════════════════════════════════════════

    public static class SocialTasksAdminTab
    {
        private static OnyxSocialTaskService _svc = OnyxSocialTaskService.Instance;

        private static ListView _lstPending;
        private static ListView _lstTasks;
        private static Label _lblStatus;
        private static Action<string> _setStatus;

        // Currently selected submission (for screenshot preview)
        private static SocialTaskSubmission _selectedSub;

        public static TabPage Build(Action<string> setStatus)
        {
            _setStatus = setStatus;

            TabPage page = new TabPage();
            page.Text = "SOCIAL TASKS";
            page.BackColor = OnyxTheme.BgDark;

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.Orientation = Orientation.Horizontal;
            split.SplitterDistance = 320;
            split.BackColor = OnyxTheme.BgDark;
            split.Panel1.BackColor = OnyxTheme.BgDark;
            split.Panel2.BackColor = OnyxTheme.BgDark;

            // ── TOP: Pending submissions ──────────────────────────
            split.Panel1.Controls.Add(BuildPendingPanel());

            // ── BOTTOM: Task management + create ─────────────────
            split.Panel2.Controls.Add(BuildTaskManagePanel());

            page.Controls.Add(split);
            return page;
        }

        // ── Pending submissions panel ─────────────────────────────
        private static Panel BuildPendingPanel()
        {
            Panel p = new Panel();
            p.Dock = DockStyle.Fill;
            p.BackColor = OnyxTheme.BgDark;

            // Toolbar
            Panel toolbar = new Panel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 44;
            toolbar.BackColor = OnyxTheme.BgSidebar;

            Label lbl = OnyxTheme.MakeLabel("PENDING SUBMISSIONS", 9f, OnyxTheme.Gold);
            lbl.Location = new Point(12, 12);
            toolbar.Controls.Add(lbl);

            Button btnRefresh = new Button();
            btnRefresh.Text = "REFRESH";
            btnRefresh.Width = 100;
            btnRefresh.Height = 28;
            btnRefresh.Location = new Point(260, 8);
            OnyxTheme.StyleButton(btnRefresh, OnyxTheme.Gold, OnyxTheme.BgCard);
            btnRefresh.Click += async (s, e) => await LoadPendingAsync();
            toolbar.Controls.Add(btnRefresh);

            Button btnApprove = new Button();
            btnApprove.Text = "✅ APPROVE";
            btnApprove.Width = 110;
            btnApprove.Height = 28;
            btnApprove.Location = new Point(370, 8);
            OnyxTheme.StyleButton(btnApprove, OnyxTheme.Green, OnyxTheme.BgCard);
            btnApprove.Click += async (s, e) => await ApproveSelectedAsync();
            toolbar.Controls.Add(btnApprove);

            Button btnReject = new Button();
            btnReject.Text = "❌ REJECT";
            btnReject.Width = 100;
            btnReject.Height = 28;
            btnReject.Location = new Point(490, 8);
            OnyxTheme.StyleButton(btnReject, OnyxTheme.RedAlert, OnyxTheme.BgCard);
            btnReject.Click += async (s, e) => await RejectSelectedAsync();
            toolbar.Controls.Add(btnReject);

            Button btnView = new Button();
            btnView.Text = "👁 VIEW";
            btnView.Width = 90;
            btnView.Height = 28;
            btnView.Location = new Point(600, 8);
            OnyxTheme.StyleButton(btnView, OnyxTheme.BlueBadge, OnyxTheme.BgCard);
            btnView.Click += (s, e) => ViewSelectedSubmission();
            toolbar.Controls.Add(btnView);

            p.Controls.Add(toolbar);

            // List
            _lstPending = new ListView();
            _lstPending.Dock = DockStyle.Fill;
            _lstPending.View = View.Details;
            _lstPending.FullRowSelect = true;
            _lstPending.BackColor = OnyxTheme.BgCard;
            _lstPending.ForeColor = OnyxTheme.Gold;
            _lstPending.BorderStyle = BorderStyle.None;
            _lstPending.Font = OnyxTheme.FontReg(9.5f);
            _lstPending.Columns.Add("ID", 40);
            _lstPending.Columns.Add("User", 180);
            _lstPending.Columns.Add("Task", 200);
            _lstPending.Columns.Add("Type", 90);
            _lstPending.Columns.Add("Platform", 90);
            _lstPending.Columns.Add("Onyx", 60);
            _lstPending.Columns.Add("Submitted", 140);
            _lstPending.SelectedIndexChanged += (s, e) =>
            {
                if (_lstPending.SelectedItems.Count > 0)
                    _selectedSub = (SocialTaskSubmission)_lstPending.SelectedItems[0].Tag;
            };
            p.Controls.Add(_lstPending);

            // Load on first show
            var t = new System.Windows.Forms.Timer();
            t.Interval = 300;
            t.Tick += async (s, e) => { t.Stop(); await LoadPendingAsync(); };
            t.Start();

            return p;
        }

        // ── Task management + create panel ────────────────────────
        private static Panel BuildTaskManagePanel()
        {
            Panel p = new Panel();
            p.Dock = DockStyle.Fill;
            p.BackColor = OnyxTheme.BgDark;

            SplitContainer inner = new SplitContainer();
            inner.Dock = DockStyle.Fill;
            inner.Orientation = Orientation.Vertical;
            inner.SplitterDistance = 460;
            inner.BackColor = OnyxTheme.BgDark;

            // ── Left: existing tasks list ─────────────────────────
            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.BackColor = OnyxTheme.BgDark;

            Panel ltoolbar = new Panel();
            ltoolbar.Dock = DockStyle.Top;
            ltoolbar.Height = 44;
            ltoolbar.BackColor = OnyxTheme.BgSidebar;

            Label lbl2 = OnyxTheme.MakeLabel("ACTIVE TASKS", 9f, OnyxTheme.Gold);
            lbl2.Location = new Point(12, 12);
            ltoolbar.Controls.Add(lbl2);

            Button btnDeactivate = new Button();
            btnDeactivate.Text = "DEACTIVATE";
            btnDeactivate.Width = 110;
            btnDeactivate.Height = 28;
            btnDeactivate.Location = new Point(200, 8);
            OnyxTheme.StyleButton(btnDeactivate, OnyxTheme.RedAlert, OnyxTheme.BgCard);
            btnDeactivate.Click += async (s, e) => await DeactivateSelectedTaskAsync();
            ltoolbar.Controls.Add(btnDeactivate);

            Button btnRefreshTasks = new Button();
            btnRefreshTasks.Text = "REFRESH";
            btnRefreshTasks.Width = 90;
            btnRefreshTasks.Height = 28;
            btnRefreshTasks.Location = new Point(320, 8);
            OnyxTheme.StyleButton(btnRefreshTasks, OnyxTheme.Gold, OnyxTheme.BgCard);
            btnRefreshTasks.Click += async (s, e) => await LoadTasksAsync();
            ltoolbar.Controls.Add(btnRefreshTasks);

            leftPanel.Controls.Add(ltoolbar);

            _lstTasks = new ListView();
            _lstTasks.Dock = DockStyle.Fill;
            _lstTasks.View = View.Details;
            _lstTasks.FullRowSelect = true;
            _lstTasks.BackColor = OnyxTheme.BgCard;
            _lstTasks.ForeColor = OnyxTheme.Gold;
            _lstTasks.BorderStyle = BorderStyle.None;
            _lstTasks.Font = OnyxTheme.FontReg(9.5f);
            _lstTasks.Columns.Add("ID", 40);
            _lstTasks.Columns.Add("Title", 180);
            _lstTasks.Columns.Add("Platform", 90);
            _lstTasks.Columns.Add("Type", 90);
            _lstTasks.Columns.Add("Onyx", 60);
            leftPanel.Controls.Add(_lstTasks);

            inner.Panel1.Controls.Add(leftPanel);

            // ── Right: create new task form ───────────────────────
            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.BackColor = OnyxTheme.BgDark;
            rightPanel.Padding = new Padding(14);

            Panel rHeader = new Panel();
            rHeader.Dock = DockStyle.Top;
            rHeader.Height = 36;
            rHeader.BackColor = OnyxTheme.BgSidebar;
            Label rLbl = OnyxTheme.MakeLabel("CREATE NEW TASK", 9f, OnyxTheme.Gold);
            rLbl.Location = new Point(10, 8);
            rHeader.Controls.Add(rLbl);
            rightPanel.Controls.Add(rHeader);

            FlowLayoutPanel form = new FlowLayoutPanel();
            form.Dock = DockStyle.Fill;
            form.FlowDirection = FlowDirection.TopDown;
            form.WrapContents = false;
            form.AutoScroll = true;
            form.Padding = new Padding(10, 10, 10, 10);
            form.BackColor = OnyxTheme.BgDark;

            // Title
            form.Controls.Add(FormLabel("Task Title"));
            TextBox txtTitle = OnyxTheme.MakeInput("e.g. Follow us on TikTok");
            txtTitle.Width = 280;
            txtTitle.Margin = new Padding(0, 2, 0, 8);
            form.Controls.Add(txtTitle);

            // Description
            form.Controls.Add(FormLabel("Description"));
            TextBox txtDesc = OnyxTheme.MakeInput("e.g. Follow @onyxlock on TikTok");
            txtDesc.Width = 280;
            txtDesc.Margin = new Padding(0, 2, 0, 8);
            form.Controls.Add(txtDesc);

            // Platform
            form.Controls.Add(FormLabel("Platform"));
            ComboBox cbPlatform = new ComboBox();
            cbPlatform.Width = 280;
            cbPlatform.BackColor = OnyxTheme.BgCard;
            cbPlatform.ForeColor = OnyxTheme.Gold;
            cbPlatform.Font = OnyxTheme.FontReg(9.5f);
            cbPlatform.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPlatform.Items.AddRange(new object[] { "twitter", "instagram", "tiktok", "custom" });
            cbPlatform.SelectedIndex = 0;
            cbPlatform.Margin = new Padding(0, 2, 0, 8);
            form.Controls.Add(cbPlatform);

            // Task type
            form.Controls.Add(FormLabel("Task Type"));
            ComboBox cbType = new ComboBox();
            cbType.Width = 280;
            cbType.BackColor = OnyxTheme.BgCard;
            cbType.ForeColor = OnyxTheme.Gold;
            cbType.Font = OnyxTheme.FontReg(9.5f);
            cbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbType.Items.AddRange(new object[] { "link", "screenshot" });
            cbType.SelectedIndex = 0;
            cbType.Margin = new Padding(0, 2, 0, 8);
            form.Controls.Add(cbType);

            // Onyx reward
            form.Controls.Add(FormLabel("Onyx Reward"));
            TextBox txtReward = OnyxTheme.MakeInput("e.g. 50 or 200");
            txtReward.Width = 280;
            txtReward.Margin = new Padding(0, 2, 0, 12);
            form.Controls.Add(txtReward);

            // Create button
            Button btnCreate = OnyxTheme.MakeButton("CREATE TASK", OnyxTheme.Gold, OnyxTheme.BgCard);
            btnCreate.Width = 280;
            btnCreate.Click += async (s, e) =>
            {
                string title = OnyxTheme.GetInput(txtTitle, "e.g. Follow us on TikTok");
                string desc = OnyxTheme.GetInput(txtDesc, "e.g. Follow @onyxlock on TikTok");
                string platform = cbPlatform.SelectedItem?.ToString() ?? "custom";
                string taskType = cbType.SelectedItem?.ToString() ?? "link";
                string rewStr = OnyxTheme.GetInput(txtReward, "e.g. 50 or 200");

                if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(desc) || string.IsNullOrEmpty(rewStr))
                {
                    MessageBox.Show("Please fill in all fields.", "Missing fields",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int reward;
                if (!int.TryParse(rewStr, out reward) || reward <= 0)
                {
                    MessageBox.Show("Onyx reward must be a positive number.", "Invalid reward",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                btnCreate.Enabled = false;
                _setStatus("Creating task...");
                bool ok = await _svc.CreateTaskAsync(title, desc, platform, taskType, reward);
                if (ok)
                {
                    _setStatus("Task created!");
                    txtTitle.Text = "e.g. Follow us on TikTok";
                    txtTitle.ForeColor = OnyxTheme.GoldDim;
                    txtDesc.Text = "e.g. Follow @onyxlock on TikTok";
                    txtDesc.ForeColor = OnyxTheme.GoldDim;
                    txtReward.Text = "e.g. 50 or 200";
                    txtReward.ForeColor = OnyxTheme.GoldDim;
                    await LoadTasksAsync();
                }
                else
                {
                    _setStatus("Failed to create task.");
                }
                btnCreate.Enabled = true;
            };
            form.Controls.Add(btnCreate);

            rightPanel.Controls.Add(form);
            inner.Panel2.Controls.Add(rightPanel);

            p.Controls.Add(inner);
            return p;
        }

        // ── Actions ───────────────────────────────────────────────
        private static async Task LoadPendingAsync()
        {
            _setStatus("Loading pending submissions...");
            var list = await _svc.GetPendingSubmissionsAsync();

            if (_lstPending.InvokeRequired)
                _lstPending.Invoke(new Action(() => PopulatePending(list)));
            else
                PopulatePending(list);

            _setStatus(list.Count + " pending submission(s).");
        }

        private static void PopulatePending(List<SocialTaskSubmission> list)
        {
            _lstPending.Items.Clear();
            foreach (SocialTaskSubmission sub in list)
            {
                ListViewItem item = new ListViewItem(sub.Id.ToString());
                item.SubItems.Add(sub.UserId ?? "");
                item.SubItems.Add(sub.TaskTitle ?? "");
                item.SubItems.Add(sub.SubmitType ?? "");
                item.SubItems.Add("");  // platform — enrich from task if needed
                item.SubItems.Add(sub.OnyxAwarded.ToString());
                item.SubItems.Add(sub.SubmittedAt ?? "");
                item.Tag = sub;
                item.ForeColor = sub.SubmitType == "screenshot" ? OnyxTheme.BlueBadge : OnyxTheme.Gold;
                _lstPending.Items.Add(item);
            }
        }

        private static async Task LoadTasksAsync()
        {
            var tasks = await _svc.GetActiveTasksAsync();
            if (_lstTasks.InvokeRequired)
                _lstTasks.Invoke(new Action(() => PopulateTasks(tasks)));
            else
                PopulateTasks(tasks);
        }

        private static void PopulateTasks(List<SocialTask> tasks)
        {
            _lstTasks.Items.Clear();
            foreach (SocialTask t in tasks)
            {
                ListViewItem item = new ListViewItem(t.Id.ToString());
                item.SubItems.Add(t.Title ?? "");
                item.SubItems.Add(t.Platform ?? "");
                item.SubItems.Add(t.TaskType ?? "");
                item.SubItems.Add(t.OnyxReward.ToString());
                item.Tag = t;
                _lstTasks.Items.Add(item);
            }
        }

        private static async Task ApproveSelectedAsync()
        {
            if (_lstPending.SelectedItems.Count == 0) return;
            SocialTaskSubmission sub = (SocialTaskSubmission)_lstPending.SelectedItems[0].Tag;

            DialogResult c = MessageBox.Show(
                "Approve submission from " + sub.UserId + "?\n\n" +
                "Task: " + sub.TaskTitle + "\n" +
                "Onyx to award: ◆ " + sub.OnyxAwarded,
                "Confirm Approval", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (c != DialogResult.Yes) return;

            _setStatus("Approving...");
            bool ok = await _svc.ApproveSubmissionAsync(sub.Id);
            _setStatus(ok ? "✅ Approved — ◆ " + sub.OnyxAwarded + " Onyx awarded." : "Approval failed.");
            if (ok) await LoadPendingAsync();
        }

        private static async Task RejectSelectedAsync()
        {
            if (_lstPending.SelectedItems.Count == 0) return;
            SocialTaskSubmission sub = (SocialTaskSubmission)_lstPending.SelectedItems[0].Tag;

            DialogResult c = MessageBox.Show(
                "Reject submission from " + sub.UserId + "?\nNo Onyx will be awarded.",
                "Confirm Rejection", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (c != DialogResult.Yes) return;

            _setStatus("Rejecting...");
            bool ok = await _svc.RejectSubmissionAsync(sub.Id);
            _setStatus(ok ? "Submission #" + sub.Id + " rejected." : "Rejection failed.");
            if (ok) await LoadPendingAsync();
        }

        private static void ViewSelectedSubmission()
        {
            if (_selectedSub == null)
            {
                MessageBox.Show("Select a submission first.", "Nothing selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_selectedSub.SubmitType == "link")
            {
                MessageBox.Show(
                    "User: " + _selectedSub.UserId + "\n" +
                    "Task: " + _selectedSub.TaskTitle + "\n\n" +
                    "Link: " + _selectedSub.LinkUrl,
                    "Link Submission", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (_selectedSub.SubmitType == "screenshot" &&
                     !string.IsNullOrEmpty(_selectedSub.ScreenshotB64))
            {
                // Show screenshot in a simple viewer form
                try
                {
                    byte[] bytes = Convert.FromBase64String(_selectedSub.ScreenshotB64);
                    MemoryStream ms = new MemoryStream(bytes);
                    Image img = Image.FromStream(ms);

                    Form viewer = new Form();
                    viewer.Text = "Screenshot — " + _selectedSub.UserId + " — " + _selectedSub.TaskTitle;
                    viewer.Size = new Size(700, 560);
                    viewer.BackColor = OnyxTheme.BgDark;
                    viewer.StartPosition = FormStartPosition.CenterScreen;

                    PictureBox pb = new PictureBox();
                    pb.Dock = DockStyle.Fill;
                    pb.Image = img;
                    pb.SizeMode = PictureBoxSizeMode.Zoom;
                    pb.BackColor = OnyxTheme.BgDark;
                    viewer.Controls.Add(pb);
                    viewer.Show();
                }
                catch
                {
                    MessageBox.Show("Could not decode screenshot.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("No preview available for this submission.", "No Preview",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static async Task DeactivateSelectedTaskAsync()
        {
            if (_lstTasks.SelectedItems.Count == 0) return;
            SocialTask task = (SocialTask)_lstTasks.SelectedItems[0].Tag;

            DialogResult c = MessageBox.Show(
                "Deactivate task '" + task.Title + "'?\nUsers will no longer see this task.",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (c != DialogResult.Yes) return;

            _setStatus("Deactivating...");
            bool ok = await _svc.DeactivateTaskAsync(task.Id);
            _setStatus(ok ? "Task deactivated." : "Failed to deactivate.");
            if (ok) await LoadTasksAsync();
        }

        // ── Helpers ───────────────────────────────────────────────
        private static Label FormLabel(string text)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.ForeColor = OnyxTheme.GoldDim;
            lbl.BackColor = Color.Transparent;
            lbl.Font = OnyxTheme.FontBig(8.5f);
            lbl.AutoSize = true;
            lbl.Margin = new Padding(0, 0, 0, 2);
            return lbl;
        }
    }
}