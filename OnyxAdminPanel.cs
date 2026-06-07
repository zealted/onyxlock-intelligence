#pragma warning disable CS0414  // field assigned but value never used
using System.Collections.Generic;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace SecureLockApp
{
    public class OnyxAdminPanel : Form
    {
        private bool _isAuthenticated = false;
        private Panel pnlLogin;
        private Panel pnlMain;
        private Panel pnlDashboard;
        private Panel pnlUsers;
        private Panel pnlLogs;
        private Panel pnlAdminLogs;
        private Panel pnlTasks;
        private Label lblTotalUsers, lblActiveUsers, lblBannedUsers;
        private Label lblTotalOnyx, lblActiveSessions, lblTodayLogins;
        private Label lblPremiumUsers, lblTotalTransactions;
        private DataGridView dgvUsers;
        private DataGridView dgvLogs;
        private DataGridView dgvAdminLogs;
        private TextBox txtSearch;

        public OnyxAdminPanel()
        {
            this.Text = "Onyx Admin Panel";
            this.Size = new Size(1200, 750);
            this.BackColor = Color.FromArgb(15, 15, 25);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 600);

            BuildLoginPanel();
            BuildMainPanel();
            BuildTasksPanel();

            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlLogin);

            ShowLogin();
        }

        // ─── LOGIN ───────────────────────────────────────────

        private void BuildLoginPanel()
        {
            pnlLogin = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(15, 15, 25) };

            var lblTitle = new Label
            {
                Text = "ONYX ADMIN",
                ForeColor = Color.FromArgb(130, 80, 255),
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(400, 180)
            };

            var lblSub = new Label
            {
                Text = "Restricted Access — Authorized Personnel Only",
                ForeColor = Color.FromArgb(120, 120, 140),
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(370, 230)
            };

            var txtPassword = new TextBox
            {
                PasswordChar = '*',
                Size = new Size(320, 40),
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(30, 30, 45),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(440, 290)
            };

            var btnLogin = new Button
            {
                Text = "ENTER ADMIN PANEL",
                Size = new Size(320, 45),
                Location = new Point(440, 345),
                BackColor = Color.FromArgb(130, 80, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;

            var lblError = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(440, 400)
            };

            btnLogin.Click += async (s, e) =>
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "Verifying...";
                lblError.Text = "";

                var result = await ApiService.VerifyAdminAsync(txtPassword.Text);

                if (result.Success)
                {
                    _isAuthenticated = true;
                    ShowMain();
                    await LoadDashboard();
                }
                else
                {
                    lblError.Text = "Invalid admin password";
                    btnLogin.Enabled = true;
                    btnLogin.Text = "ENTER ADMIN PANEL";
                    txtPassword.Clear();
                }
            };

            txtPassword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    btnLogin.PerformClick();
            };

            pnlLogin.Controls.AddRange(new Control[] {
                lblTitle, lblSub, txtPassword, btnLogin, lblError
            });
        }

        // ─── MAIN ────────────────────────────────────────────

        private void BuildMainPanel()
        {
            pnlMain = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(15, 15, 25) };

            var sidebar = new Panel
            {
                Width = 200,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(20, 20, 35)
            };

            var lblBrand = new Label
            {
                Text = "ONYX ADMIN",
                ForeColor = Color.FromArgb(130, 80, 255),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnDashboard = SidebarButton("Dashboard");
            var btnUsers = SidebarButton("Users");
            
            var btnTasks = SidebarButton("📋 Post Tasks");
            btnTasks.Click += (s, ev) => { ShowPanel(pnlTasks); LoadTasks().GetAwaiter(); };

            var btnLogs = SidebarButton("Activity Logs");
            var btnAdminLogs = SidebarButton("Admin Logs");
            var btnRefresh = SidebarButton("Refresh");

            btnDashboard.Click += async (s, e) => { ShowPanel(pnlDashboard); await LoadDashboard(); };
            btnUsers.Click += async (s, e) => { ShowPanel(pnlUsers); await LoadUsers(); };
            btnLogs.Click += async (s, e) => { ShowPanel(pnlLogs); await LoadLogs(); };
            btnAdminLogs.Click += async (s, e) => { ShowPanel(pnlAdminLogs); await LoadAdminLogs(); };
            btnRefresh.Click += async (s, e) => await RefreshCurrent();

            sidebar.Controls.AddRange(new Control[] {
                lblBrand, btnDashboard, btnUsers, btnLogs, btnAdminLogs, btnRefresh
            });

            var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

            BuildDashboardPanel();
            BuildUsersPanel();
            BuildLogsPanel();
            BuildAdminLogsPanel();

            content.Controls.AddRange(new Control[] {
                pnlDashboard, pnlUsers, pnlLogs, pnlAdminLogs
            });

            pnlMain.Controls.Add(content);
            pnlMain.Controls.Add(sidebar);
        }

        // ─── DASHBOARD ───────────────────────────────────────

        private void BuildDashboardPanel()
        {
            pnlDashboard = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            var lblTitle = new Label
            {
                Text = "Dashboard",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50
            };

            var statsFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 300,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            lblTotalUsers = CreateStatCard(statsFlow, "Total Users", Color.FromArgb(130, 80, 255));
            lblActiveUsers = CreateStatCard(statsFlow, "Active Users", Color.FromArgb(80, 200, 120));
            lblBannedUsers = CreateStatCard(statsFlow, "Banned Users", Color.FromArgb(255, 80, 80));
            lblTotalOnyx = CreateStatCard(statsFlow, "Total Onyx", Color.FromArgb(255, 180, 50));
            lblActiveSessions = CreateStatCard(statsFlow, "Active Sessions", Color.FromArgb(50, 180, 255));
            lblTodayLogins = CreateStatCard(statsFlow, "Logins Today", Color.FromArgb(255, 120, 50));
            lblPremiumUsers = CreateStatCard(statsFlow, "Premium Users", Color.FromArgb(200, 80, 255));
            lblTotalTransactions = CreateStatCard(statsFlow, "Transactions", Color.FromArgb(80, 220, 200));

            pnlDashboard.Controls.Add(statsFlow);
            pnlDashboard.Controls.Add(lblTitle);
        }

        private Label CreateStatCard(FlowLayoutPanel parent, string title, Color accent)
        {
            var card = new Panel
            {
                Size = new Size(200, 110),
                BackColor = Color.FromArgb(25, 25, 40),
                Margin = new Padding(0, 0, 15, 15)
            };

            var bar = new Panel
            {
                Size = new Size(4, 110),
                Location = new Point(0, 0),
                BackColor = accent
            };

            var lTitle = new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(120, 120, 140),
                Font = new Font("Segoe UI", 9),
                Location = new Point(15, 15),
                AutoSize = true
            };

            var lValue = new Label
            {
                Text = "...",
                ForeColor = accent,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                Location = new Point(15, 38),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { bar, lTitle, lValue });
            parent.Controls.Add(card);
            return lValue;
        }

        // ─── USERS ───────────────────────────────────────────

        private void BuildUsersPanel()
        {
            pnlUsers = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Visible = false };

            var lblTitle = new Label
            {
                Text = "User Management",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50
            };

            var toolbar = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.Transparent };

            txtSearch = new TextBox
            {
                Text = "Search by username, email or license...",
                ForeColor = Color.Gray,
                Size = new Size(350, 35),
                Location = new Point(0, 8),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(30, 30, 45),
                BorderStyle = BorderStyle.FixedSingle
            };

            txtSearch.GotFocus += (s, e) => {
                if (txtSearch.Text == "Search by username, email or license...")
                { txtSearch.Text = ""; txtSearch.ForeColor = Color.White; }
            };

            var btnSearch = new Button
            {
                Text = "Search",
                Size = new Size(90, 35),
                Location = new Point(360, 8),
                BackColor = Color.FromArgb(130, 80, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Click += async (s, e) => await SearchUsers();

            var btnRefreshUsers = new Button
            {
                Text = "Refresh",
                Size = new Size(90, 35),
                Location = new Point(460, 8),
                BackColor = Color.FromArgb(40, 40, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefreshUsers.FlatAppearance.BorderSize = 0;
            btnRefreshUsers.Click += async (s, e) => await LoadUsers();

            toolbar.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnRefreshUsers });

            dgvUsers = BuildGrid();
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.CellDoubleClick += async (s, e) => await OpenUserDetails(e.RowIndex);

            pnlUsers.Controls.Add(dgvUsers);
            pnlUsers.Controls.Add(toolbar);
            pnlUsers.Controls.Add(lblTitle);
        }

        // ─── LOGS ────────────────────────────────────────────

        private void BuildLogsPanel()
        {
            pnlLogs = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Visible = false };

            var lblTitle = new Label
            {
                Text = "Activity Logs",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50
            };

            dgvLogs = BuildGrid();
            dgvLogs.Dock = DockStyle.Fill;

            pnlLogs.Controls.Add(dgvLogs);
            pnlLogs.Controls.Add(lblTitle);
        }

        private void BuildAdminLogsPanel()
        {
            pnlAdminLogs = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Visible = false };

            var lblTitle = new Label
            {
                Text = "Admin Action Logs",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50
            };

            dgvAdminLogs = BuildGrid();
            dgvAdminLogs.Dock = DockStyle.Fill;

            pnlAdminLogs.Controls.Add(dgvAdminLogs);
            pnlAdminLogs.Controls.Add(lblTitle);
        }

        // ─── DATA ────────────────────────────────────────────

        private async Task LoadDashboard()
        {
            var result = await ApiService.GetStatsAsync();
            if (!result.Success) return;

            dynamic data = result.Data;
            lblTotalUsers.Text = data.totalUsers != null ? data.totalUsers.ToString() : "0";
            lblActiveUsers.Text = data.activeUsers != null ? data.activeUsers.ToString() : "0";
            lblBannedUsers.Text = data.bannedUsers != null ? data.bannedUsers.ToString() : "0";
            lblTotalOnyx.Text = data.totalOnyx != null ? data.totalOnyx.ToString() : "0";
            lblActiveSessions.Text = data.activeSessions != null ? data.activeSessions.ToString() : "0";
            lblTodayLogins.Text = data.todayLogins != null ? data.todayLogins.ToString() : "0";
            lblPremiumUsers.Text = data.premiumUsers != null ? data.premiumUsers.ToString() : "0";
            lblTotalTransactions.Text = data.totalTransactions != null ? data.totalTransactions.ToString() : "0";
        }

        private async Task LoadUsers()
        {
            var result = await ApiService.GetAllUsersAsync();
            if (!result.Success) return;

            dgvUsers.Rows.Clear();
            dgvUsers.Columns.Clear();
            dgvUsers.Columns.Add("Id", "ID");
            dgvUsers.Columns.Add("Username", "Username");
            dgvUsers.Columns.Add("Email", "Email");
            dgvUsers.Columns.Add("Plan", "Plan");
            dgvUsers.Columns.Add("Balance", "Onyx Balance");
            dgvUsers.Columns.Add("Banned", "Banned");
            dgvUsers.Columns.Add("LastLogin", "Last Login");
            dgvUsers.Columns.Add("LastIp", "Last IP");
            dgvUsers.Columns.Add("Country", "Country");
            dgvUsers.Columns.Add("Created", "Created");

            var users = JsonConvert.DeserializeObject<List<dynamic>>(result.Data.ToString());
            if (users == null) return;

            foreach (var u in users)
            {
                int row = dgvUsers.Rows.Add(
                    u.id != null ? u.id.ToString() : "",
                    u.username != null ? u.username.ToString() : "",
                    u.email != null ? u.email.ToString() : "",
                    u.plan != null ? u.plan.ToString() : "",
                    u.onyxBalance != null ? u.onyxBalance.ToString() : "0",
                    u.isBanned != null ? u.isBanned.ToString() : "False",
                    u.lastLogin != null ? u.lastLogin.ToString() : "",
                    u.lastIp != null ? u.lastIp.ToString() : "",
                    u.country != null ? u.country.ToString() : "",
                    u.createdAt != null ? u.createdAt.ToString() : ""
                );

                if (u.isBanned != null && (bool)u.isBanned)
                    dgvUsers.Rows[row].DefaultCellStyle.ForeColor = Color.FromArgb(255, 80, 80);
            }
        }

        private async Task LoadLogs()
        {
            var result = await ApiService.GetAllLogsAsync();
            if (!result.Success) return;

            dgvLogs.Rows.Clear();
            dgvLogs.Columns.Clear();
            dgvLogs.Columns.Add("UserId", "User ID");
            dgvLogs.Columns.Add("Action", "Action");
            dgvLogs.Columns.Add("Details", "Details");
            dgvLogs.Columns.Add("Ip", "IP Address");
            dgvLogs.Columns.Add("Device", "Device");
            dgvLogs.Columns.Add("Time", "Time");

            var logs = JsonConvert.DeserializeObject<List<dynamic>>(result.Data.ToString());
            if (logs == null) return;

            foreach (var l in logs)
            {
                dgvLogs.Rows.Add(
                    l.userId != null ? l.userId.ToString() : "",
                    l.action != null ? l.action.ToString() : "",
                    l.details != null ? l.details.ToString() : "",
                    l.ipAddress != null ? l.ipAddress.ToString() : "",
                    l.device != null ? l.device.ToString() : "",
                    l.createdAt != null ? l.createdAt.ToString() : ""
                );
            }
        }

        private async Task LoadAdminLogs()
        {
            var result = await ApiService.GetAdminLogsAsync();
            if (!result.Success) return;

            dgvAdminLogs.Rows.Clear();
            dgvAdminLogs.Columns.Clear();
            dgvAdminLogs.Columns.Add("Action", "Action");
            dgvAdminLogs.Columns.Add("Target", "Target User");
            dgvAdminLogs.Columns.Add("Details", "Details");
            dgvAdminLogs.Columns.Add("OldVal", "Old Value");
            dgvAdminLogs.Columns.Add("NewVal", "New Value");
            dgvAdminLogs.Columns.Add("Time", "Time");

            var logs = JsonConvert.DeserializeObject<List<dynamic>>(result.Data.ToString());
            if (logs == null) return;

            foreach (var l in logs)
            {
                dgvAdminLogs.Rows.Add(
                    l.action != null ? l.action.ToString() : "",
                    l.targetUsername != null ? l.targetUsername.ToString() : "",
                    l.details != null ? l.details.ToString() : "",
                    l.oldValue != null ? l.oldValue.ToString() : "",
                    l.newValue != null ? l.newValue.ToString() : "",
                    l.createdAt != null ? l.createdAt.ToString() : ""
                );
            }
        }

        private async Task SearchUsers()
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text) ||
                txtSearch.Text == "Search by username, email or license...")
            {
                await LoadUsers();
                return;
            }

            var result = await ApiService.SearchUsersAsync(txtSearch.Text);
            if (!result.Success) return;

            dgvUsers.Rows.Clear();
            var users = JsonConvert.DeserializeObject<List<dynamic>>(result.Data.ToString());
            if (users == null) return;

            foreach (var u in users)
            {
                dgvUsers.Rows.Add(
                    u.id != null ? u.id.ToString() : "",
                    u.username != null ? u.username.ToString() : "",
                    u.email != null ? u.email.ToString() : "",
                    u.plan != null ? u.plan.ToString() : "",
                    u.onyxBalance != null ? u.onyxBalance.ToString() : "0",
                    u.isBanned != null ? u.isBanned.ToString() : "False",
                    u.lastLogin != null ? u.lastLogin.ToString() : "",
                    u.lastIp != null ? u.lastIp.ToString() : "",
                    u.country != null ? u.country.ToString() : "",
                    u.createdAt != null ? u.createdAt.ToString() : ""
                );
            }
        }

        private async Task OpenUserDetails(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvUsers.Rows.Count) return;
            var userId = dgvUsers.Rows[rowIndex].Cells["Id"].Value != null
                ? dgvUsers.Rows[rowIndex].Cells["Id"].Value.ToString()
                : string.Empty;
            if (string.IsNullOrEmpty(userId)) return;

            var result = await ApiService.GetUserDetailsAsync(userId);
            if (!result.Success)
            {
                MessageBox.Show("Could not load user details: " + result.Message);
                return;
            }

            using (var form = new UserDetailForm(userId))
            {
                form.ShowDialog(this);
            }
            await LoadUsers(); // refresh grid after any changes
        }

        private async Task RefreshCurrent()
        {
            if (pnlDashboard.Visible) await LoadDashboard();
            else if (pnlUsers.Visible) await LoadUsers();
            else if (pnlLogs.Visible) await LoadLogs();
            else if (pnlAdminLogs.Visible) await LoadAdminLogs();
            else if (pnlTasks != null && pnlTasks.Visible) await LoadTasks();
        }


        // ─── TASKS PANEL ──────────────────────────────────────────
        private DataGridView dgvTasks;
        private TextBox txtTaskTitle, txtTaskDesc, txtTaskLink, txtTaskReward, txtTaskType;

        private void BuildTasksPanel()
        {
            pnlTasks = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(15, 15, 25), Visible = false };

            var lbl = new Label
            {
                Text = "Community Tasks",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(212, 160, 23),
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // ── Form to post a new task ──────────────────────
            int fx = 20, fy = 70;
            pnlTasks.Controls.Add(FieldLabel("Title", fx, fy));
            txtTaskTitle = InputBox(fx + 80, fy, 300); pnlTasks.Controls.Add(txtTaskTitle);

            fy += 40;
            pnlTasks.Controls.Add(FieldLabel("Description", fx, fy));
            txtTaskDesc = InputBox(fx + 80, fy, 500); pnlTasks.Controls.Add(txtTaskDesc);

            fy += 40;
            pnlTasks.Controls.Add(FieldLabel("Reward", fx, fy));
            txtTaskReward = InputBox(fx + 80, fy, 100); txtTaskReward.Text = "50"; pnlTasks.Controls.Add(txtTaskReward);
            pnlTasks.Controls.Add(FieldLabel("Onyx", fx + 190, fy));

            fy += 40;
            pnlTasks.Controls.Add(FieldLabel("Type", fx, fy));
            txtTaskType = InputBox(fx + 80, fy, 150); txtTaskType.Text = "custom"; pnlTasks.Controls.Add(txtTaskType);
            var hint = new Label { Text = "follow | retweet | visit | custom", ForeColor = Color.Gray, Font = new Font("Segoe UI", 8), AutoSize = true, Location = new Point(fx + 240, fy + 5) };
            pnlTasks.Controls.Add(hint);

            fy += 40;
            pnlTasks.Controls.Add(FieldLabel("Link (opt.)", fx, fy));
            txtTaskLink = InputBox(fx + 80, fy, 400); pnlTasks.Controls.Add(txtTaskLink);

            fy += 50;
            var btnPost = new Button
            {
                Text = "Post Task",
                Location = new Point(fx + 80, fy),
                Size = new Size(140, 38),
                BackColor = Color.FromArgb(212, 160, 23),
                ForeColor = Color.FromArgb(10, 12, 22),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPost.FlatAppearance.BorderSize = 0;
            btnPost.Click += async (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTaskTitle.Text)) { MessageBox.Show("Title is required."); return; }
                int reward = 0;
                int.TryParse(txtTaskReward.Text, out reward);
                bool ok = await OnyxService.Instance.PostTaskAsync(
                    txtTaskTitle.Text.Trim(),
                    txtTaskDesc.Text.Trim(),
                    reward,
                    txtTaskLink.Text.Trim(),
                    txtTaskType.Text.Trim());
                if (ok)
                {
                    MessageBox.Show("Task posted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtTaskTitle.Clear(); txtTaskDesc.Clear(); txtTaskLink.Clear();
                    await LoadTasks();
                }
                else MessageBox.Show("Failed to post task.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
            pnlTasks.Controls.Add(btnPost);

            // ── Grid of existing tasks ──────────────────────
            var lblGrid = new Label { Text = "Active Tasks", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(212, 160, 23), AutoSize = true, Location = new Point(fx, fy + 60) };
            pnlTasks.Controls.Add(lblGrid);

            dgvTasks = BuildGrid();
            dgvTasks.Location = new Point(fx, fy + 86);
            dgvTasks.Size = new Size(1100, 240);
            pnlTasks.Controls.Add(dgvTasks);

            // Delete selected task button
            var btnDel = new Button
            {
                Text = "Delete Selected Task",
                Location = new Point(fx, fy + 335),
                Size = new Size(200, 34),
                BackColor = Color.FromArgb(180, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnDel.FlatAppearance.BorderSize = 0;
            btnDel.Click += async (s, e) =>
            {
                if (dgvTasks.SelectedRows.Count == 0) return;
                var cell = dgvTasks.SelectedRows[0].Cells["TaskId"].Value;
                if (cell == null) return;
                int id; if (!int.TryParse(cell.ToString(), out id)) return;
                var confirm = MessageBox.Show("Delete this task?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;
                bool ok = await OnyxService.Instance.DeleteTaskAsync(id);
                if (ok) await LoadTasks();
                else MessageBox.Show("Delete failed.");
            };
            pnlTasks.Controls.Add(btnDel);

            pnlTasks.Controls.Add(lbl);
            pnlMain.Controls.Add(pnlTasks);
        }

        private async Task LoadTasks()
        {
            if (dgvTasks == null) return;
            var tasks = await OnyxService.Instance.GetTasksAsync();
            dgvTasks.Rows.Clear();
            dgvTasks.Columns.Clear();
            dgvTasks.Columns.Add("TaskId", "ID");
            dgvTasks.Columns.Add("TaskTitle", "Title");
            dgvTasks.Columns.Add("TaskDesc", "Description");
            dgvTasks.Columns.Add("TaskReward", "Reward (Onyx)");
            dgvTasks.Columns.Add("TaskType", "Type");
            dgvTasks.Columns.Add("TaskLink", "Link");
            dgvTasks.Columns.Add("TaskStatus", "Status");
            if (tasks == null) return;
            foreach (var t in tasks)
            {
                dgvTasks.Rows.Add(
                    t.Id.ToString(),
                    t.Title ?? "",
                    t.Description ?? "",
                    t.Reward.ToString(),
                    t.Type ?? "",
                    t.Link ?? "",
                    t.Status ?? "active");
            }
        }

        private static Label FieldLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(180, 180, 200),
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(x, y + 5)
            };
        }

        private static TextBox InputBox(int x, int y, int width)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 28),
                BackColor = Color.FromArgb(25, 25, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9)
            };
        }


        // ─── HELPERS ─────────────────────────────────────────

        private void ShowLogin()
        {
            pnlLogin.Visible = true;
            pnlMain.Visible = false;
        }

        private void ShowMain()
        {
            pnlLogin.Visible = false;
            pnlMain.Visible = true;
            ShowPanel(pnlDashboard);
        }

        private void ShowPanel(Panel target)
        {
            pnlDashboard.Visible = false;
            pnlUsers.Visible = false;
            pnlLogs.Visible = false;
            pnlAdminLogs.Visible = false;
            if (pnlTasks != null) pnlTasks.Visible = false;
            target.Visible = true;
        }

        private Button SidebarButton(string text)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(180, 180, 200),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(30, 30, 50);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.Transparent;
            return btn;
        }

        private DataGridView BuildGrid()
        {
            return new DataGridView
            {
                BackgroundColor = Color.FromArgb(20, 20, 35),
                ForeColor = Color.White,
                GridColor = Color.FromArgb(40, 40, 60),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(30, 30, 50),
                    ForeColor = Color.FromArgb(130, 80, 255),
                    Font = new Font("Segoe UI", 9, FontStyle.Bold)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(20, 20, 35),
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(130, 80, 255),
                    SelectionForeColor = Color.White
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(25, 25, 40)
                }
            };
        }
    }
}