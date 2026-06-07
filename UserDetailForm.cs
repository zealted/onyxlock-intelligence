using System;
using System.Drawing;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace SecureLockApp
{
    public class UserDetailForm : Form
    {
        private readonly string _userId;
        private dynamic _user;

        // ── Info labels ──────────────────────────────────────────────────────
        private Label lblUsername, lblEmail, lblPlan, lblBalance,
                      lblCountry, lblLastIp, lblLastLogin, lblCreated, lblBanned;

        // ── Controls ─────────────────────────────────────────────────────────
        private TextBox txtBanReason, txtAdjustAmount, txtAdjustReason,
                        txtNotes, txtRevokeReason;
        private ComboBox cboPlan;
        private DateTimePicker dtpLicenseExpiry;
        private Button btnBanToggle;
        private Label lblStatus;

        // ── Accent colours (match OnyxAdminPanel) ────────────────────────────
        private static readonly Color BG = Color.FromArgb(15, 15, 25);
        private static readonly Color SURFACE = Color.FromArgb(25, 25, 40);
        private static readonly Color SURFACE2 = Color.FromArgb(30, 30, 50);
        private static readonly Color PURPLE = Color.FromArgb(130, 80, 255);
        private static readonly Color GREEN = Color.FromArgb(80, 200, 120);
        private static readonly Color RED = Color.FromArgb(255, 80, 80);
        private static readonly Color ORANGE = Color.FromArgb(255, 150, 50);
        private static readonly Color MUTED = Color.FromArgb(120, 120, 140);
        private static readonly Color WHITE = Color.White;

        public UserDetailForm(string userId)
        {
            _userId = userId;
            this.Text = "User Details";
            this.Size = new Size(720, 820);
            this.MinimumSize = new Size(680, 750);
            this.BackColor = BG;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            BuildUI();
            this.Load += async (s, e) => await LoadUserAsync();
        }

        // ════════════════════════════════════════════════════════════════════
        // UI LAYOUT
        // ════════════════════════════════════════════════════════════════════

        private void BuildUI()
        {
            // ── Scroll container ─────────────────────────────────────────────
            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = BG,
                Padding = new Padding(20, 20, 20, 20)
            };

            int y = 0;

            // ── Header ───────────────────────────────────────────────────────
            var lblHeader = Heading("User Details", ref y);
            lblStatus = new Label
            {
                AutoSize = false,
                Width = 660,
                Height = 24,
                Location = new Point(0, y),
                ForeColor = GREEN,
                Font = new Font("Segoe UI", 9),
                BackColor = Color.Transparent
            };
            y += 30;

            // ── Info card ────────────────────────────────────────────────────
            var cardInfo = BuildCard(y, 210);
            y += 220;

            var infoFlow = new TableLayoutPanel
            {
                Location = new Point(12, 10),
                Size = new Size(636, 190),
                ColumnCount = 4,
                RowCount = 5,
                BackColor = Color.Transparent
            };
            infoFlow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            infoFlow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            infoFlow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            infoFlow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            lblUsername = InfoPair(infoFlow, "Username", 0, 0);
            lblEmail = InfoPair(infoFlow, "Email", 0, 1);
            lblPlan = InfoPair(infoFlow, "Plan", 0, 2);
            lblBalance = InfoPair(infoFlow, "Onyx", 0, 3);
            lblCountry = InfoPair(infoFlow, "Country", 1, 0);
            lblLastIp = InfoPair(infoFlow, "Last IP", 1, 1);
            lblLastLogin = InfoPair(infoFlow, "Last Login", 1, 2);
            lblCreated = InfoPair(infoFlow, "Created", 1, 3);
            lblBanned = InfoPair(infoFlow, "Banned", 2, 0);

            cardInfo.Controls.Add(SectionLabel("Account Info", 12, -4));
            cardInfo.Controls.Add(infoFlow);

            // ── Ban / Unban ──────────────────────────────────────────────────
            var cardBan = BuildCard(y, 130);
            y += 140;
            cardBan.Controls.Add(SectionLabel("Ban Control", 12, -4));

            var lblBanReason = FieldLabel("Reason (required to ban):", 12, 22);
            txtBanReason = TextField(150, 22, 390, 30);
            btnBanToggle = ActionButton("Ban User", RED, 548, 22, 100);
            btnBanToggle.Click += async (s, e) => await ToggleBanAsync();

            var lblNote = new Label
            {
                Text = "Leave blank to unban — reason only required when banning.",
                ForeColor = MUTED,
                Font = new Font("Segoe UI", 8),
                Location = new Point(12, 60),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            cardBan.Controls.AddRange(new Control[] {
                lblBanReason, txtBanReason, btnBanToggle, lblNote
            });

            // ── Plan ─────────────────────────────────────────────────────────
            var cardPlan = BuildCard(y, 100);
            y += 110;
            cardPlan.Controls.Add(SectionLabel("Change Plan", 12, -4));

            var lblPlanPick = FieldLabel("New plan:", 12, 22);
            cboPlan = new ComboBox
            {
                Location = new Point(100, 22),
                Size = new Size(220, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = SURFACE2,
                ForeColor = WHITE,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            cboPlan.Items.AddRange(new object[] { "free", "basic", "premium", "enterprise" });

            var btnChangePlan = ActionButton("Apply Plan", PURPLE, 340, 22, 110);
            btnChangePlan.Click += async (s, e) => await ChangePlanAsync();

            cardPlan.Controls.AddRange(new Control[] { lblPlanPick, cboPlan, btnChangePlan });

            // ── Balance adjust ───────────────────────────────────────────────
            var cardBal = BuildCard(y, 130);
            y += 140;
            cardBal.Controls.Add(SectionLabel("Onyx Balance Adjustment", 12, -4));

            var lblAmt = FieldLabel("Amount (±):", 12, 22);
            txtAdjustAmount = TextField(100, 22, 140, 30);
            var lblReason2 = FieldLabel("Reason:", 260, 22);
            txtAdjustReason = TextField(330, 22, 220, 30);
            var btnAdj = ActionButton("Apply", GREEN, 565, 22, 80);
            btnAdj.Click += async (s, e) => await AdjustBalanceAsync();

            var lblBalHint = new Label
            {
                Text = "Use positive to add, negative to deduct (e.g. 500 or -200).",
                ForeColor = MUTED,
                Font = new Font("Segoe UI", 8),
                Location = new Point(12, 60),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            cardBal.Controls.AddRange(new Control[] {
                lblAmt, txtAdjustAmount, lblReason2, txtAdjustReason, btnAdj, lblBalHint
            });

            // ── License ──────────────────────────────────────────────────────
            var cardLic = BuildCard(y, 130);
            y += 140;
            cardLic.Controls.Add(SectionLabel("License Management", 12, -4));

            var lblExpiry = FieldLabel("Extend to:", 12, 22);
            dtpLicenseExpiry = new DateTimePicker
            {
                Location = new Point(90, 22),
                Size = new Size(180, 30),
                Format = DateTimePickerFormat.Short,
                CalendarForeColor = WHITE,
                CalendarMonthBackground = SURFACE2,
                Font = new Font("Segoe UI", 10),
                Value = DateTime.Now.AddMonths(1)
            };
            var btnExtend = ActionButton("Extend", GREEN, 285, 22, 90);
            btnExtend.Click += async (s, e) => await ExtendLicenseAsync();

            var lblRevReason = FieldLabel("Revoke reason:", 395, 22);
            txtRevokeReason = TextField(495, 22, 160, 30);

            // second row
            var btnRevoke = ActionButton("Revoke License", ORANGE, 12, 65);
            btnRevoke.Click += async (s, e) => await RevokeLicenseAsync();

            cardLic.Controls.AddRange(new Control[] {
                lblExpiry, dtpLicenseExpiry, btnExtend,
                lblRevReason, txtRevokeReason, btnRevoke
            });

            // ── Sessions ─────────────────────────────────────────────────────
            var cardSess = BuildCard(y, 80);
            y += 90;
            cardSess.Controls.Add(SectionLabel("Sessions", 12, -4));

            var btnTerminate = ActionButton("Terminate All Sessions", ORANGE, 12, 22);
            btnTerminate.Click += async (s, e) => await TerminateSessionsAsync();
            cardSess.Controls.Add(btnTerminate);

            // ── Notes ────────────────────────────────────────────────────────
            var cardNotes = BuildCard(y, 130);
            y += 140;
            cardNotes.Controls.Add(SectionLabel("Admin Notes", 12, -4));

            txtNotes = new TextBox
            {
                Multiline = true,
                Location = new Point(12, 22),
                Size = new Size(540, 75),
                BackColor = SURFACE2,
                ForeColor = WHITE,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9),
                ScrollBars = ScrollBars.Vertical
            };
            var btnSaveNotes = ActionButton("Save Notes", PURPLE, 565, 22);
            btnSaveNotes.Height = 75;
            btnSaveNotes.Click += async (s, e) => await SaveNotesAsync();
            cardNotes.Controls.AddRange(new Control[] { txtNotes, btnSaveNotes });

            // ── Danger zone ──────────────────────────────────────────────────
            var cardDanger = BuildCard(y, 80);
            y += 90;

            var dangerBar = new Panel
            {
                Size = new Size(660, 3),
                Location = new Point(0, 0),
                BackColor = RED
            };
            var lblDangerTitle = new Label
            {
                Text = "⚠  DANGER ZONE",
                ForeColor = RED,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(12, 10),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            var btnDelete = ActionButton("Delete User Permanently", RED, 12, 38);
            btnDelete.Click += async (s, e) => await DeleteUserAsync();

            cardDanger.Controls.AddRange(new Control[] { dangerBar, lblDangerTitle, btnDelete });

            // ── Close button ─────────────────────────────────────────────────
            var btnClose = ActionButton("Close", MUTED, 0, y + 10);
            btnClose.Width = 100;
            btnClose.Click += (s, e) => this.Close();

            // ── Assemble ─────────────────────────────────────────────────────
            scroll.Controls.Add(lblHeader);
            scroll.Controls.Add(lblStatus);
            scroll.Controls.Add(cardInfo);
            scroll.Controls.Add(cardBan);
            scroll.Controls.Add(cardPlan);
            scroll.Controls.Add(cardBal);
            scroll.Controls.Add(cardLic);
            scroll.Controls.Add(cardSess);
            scroll.Controls.Add(cardNotes);
            scroll.Controls.Add(cardDanger);
            scroll.Controls.Add(btnClose);

            this.Controls.Add(scroll);
        }

        // ════════════════════════════════════════════════════════════════════
        // DATA LOAD
        // ════════════════════════════════════════════════════════════════════

        private async System.Threading.Tasks.Task LoadUserAsync()
        {
            SetStatus("Loading...", MUTED);
            var result = await ApiService.GetUserDetailsAsync(_userId);
            if (!result.Success)
            {
                SetStatus("Failed to load user: " + result.Message, RED);
                return;
            }

            _user = result.Data;
            PopulateInfo();
            SetStatus("User loaded.", GREEN);
        }

        private void PopulateInfo()
        {
            if (_user == null) return;

            lblUsername.Text = Val(_user.username);
            lblEmail.Text = Val(_user.email);
            lblPlan.Text = Val(_user.plan);
            lblBalance.Text = Val(_user.onyxBalance) + " Onyx";
            lblCountry.Text = Val(_user.country);
            lblLastIp.Text = Val(_user.lastIp);
            lblLastLogin.Text = Val(_user.lastLogin);
            lblCreated.Text = Val(_user.createdAt);

            bool isBanned = _user.isBanned != null && (bool)_user.isBanned;
            lblBanned.Text = isBanned ? "YES" : "No";
            lblBanned.ForeColor = isBanned ? RED : GREEN;
            btnBanToggle.Text = isBanned ? "Unban User" : "Ban User";
            btnBanToggle.BackColor = isBanned ? GREEN : RED;

            // Pre-select current plan
            string plan = Val(_user.plan).ToLower();
            if (cboPlan.Items.Contains(plan))
                cboPlan.SelectedItem = plan;
            else
                cboPlan.SelectedIndex = 0;

            // Notes
            txtNotes.Text = Val(_user.adminNotes);
        }

        // ════════════════════════════════════════════════════════════════════
        // ACTIONS
        // ════════════════════════════════════════════════════════════════════

        private async System.Threading.Tasks.Task ToggleBanAsync()
        {
            if (_user == null) return;
            bool isBanned = _user.isBanned != null && (bool)_user.isBanned;

            if (!isBanned)
            {
                if (string.IsNullOrWhiteSpace(txtBanReason.Text))
                {
                    SetStatus("Please enter a ban reason.", RED); return;
                }
                if (Confirm("Ban " + Val(_user.username) + "?\n\nReason: " + txtBanReason.Text) != DialogResult.Yes) return;

                SetStatus("Banning...", MUTED);
                var r = await ApiService.BanUserAsync(_userId, txtBanReason.Text);
                SetStatus(r.Success ? "User banned." : "Failed: " + r.Message, r.Success ? RED : ORANGE);
            }
            else
            {
                if (Confirm("Unban " + Val(_user.username) + "?") != DialogResult.Yes) return;

                SetStatus("Unbanning...", MUTED);
                var r = await ApiService.UnbanUserAsync(_userId);
                SetStatus(r.Success ? "User unbanned." : "Failed: " + r.Message, r.Success ? GREEN : ORANGE);
            }

            await LoadUserAsync();
        }

        private async System.Threading.Tasks.Task ChangePlanAsync()
        {
            if (_user == null || cboPlan.SelectedItem == null) return;
            string plan = cboPlan.SelectedItem.ToString();

            if (Confirm("Change plan to \"" + plan + "\" for " + Val(_user.username) + "?") != DialogResult.Yes) return;

            SetStatus("Applying plan...", MUTED);
            var r = await ApiService.ChangePlanAsync(_userId, plan);
            SetStatus(r.Success ? "Plan updated to " + plan + "." : "Failed: " + r.Message, r.Success ? GREEN : ORANGE);
            if (r.Success) await LoadUserAsync();
        }

        private async System.Threading.Tasks.Task AdjustBalanceAsync()
        {
            if (_user == null) return;

            if (!decimal.TryParse(txtAdjustAmount.Text, out decimal amount) || amount == 0)
            {
                SetStatus("Enter a valid non-zero amount.", RED); return;
            }
            if (string.IsNullOrWhiteSpace(txtAdjustReason.Text))
            {
                SetStatus("Enter a reason for the adjustment.", RED); return;
            }

            string verb = amount > 0 ? "Add" : "Deduct";
            if (Confirm(verb + " " + Math.Abs(amount) + " Onyx " + (amount > 0 ? "to" : "from") +
                " " + Val(_user.username) + "?\n\nReason: " + txtAdjustReason.Text) != DialogResult.Yes) return;

            SetStatus("Adjusting balance...", MUTED);
            var r = await ApiService.AdjustBalanceAsync(_userId, amount, txtAdjustReason.Text);
            SetStatus(r.Success ? "Balance adjusted." : "Failed: " + r.Message, r.Success ? GREEN : ORANGE);
            if (r.Success)
            {
                txtAdjustAmount.Clear();
                txtAdjustReason.Clear();
                await LoadUserAsync();
            }
        }

        private async System.Threading.Tasks.Task ExtendLicenseAsync()
        {
            if (_user == null) return;
            if (Confirm("Extend license for " + Val(_user.username) + " until " + dtpLicenseExpiry.Value.ToShortDateString() + "?") != DialogResult.Yes) return;

            SetStatus("Extending license...", MUTED);
            var r = await ApiService.ExtendLicenseAsync(_userId, dtpLicenseExpiry.Value);
            SetStatus(r.Success ? "License extended." : "Failed: " + r.Message, r.Success ? GREEN : ORANGE);
            if (r.Success) await LoadUserAsync();
        }

        private async System.Threading.Tasks.Task RevokeLicenseAsync()
        {
            if (_user == null) return;
            if (string.IsNullOrWhiteSpace(txtRevokeReason.Text))
            {
                SetStatus("Enter a reason before revoking.", RED); return;
            }
            if (Confirm("Revoke license for " + Val(_user.username) + "?\n\nReason: " + txtRevokeReason.Text) != DialogResult.Yes) return;

            SetStatus("Revoking license...", MUTED);
            var r = await ApiService.RevokeLicenseAsync(_userId, txtRevokeReason.Text);
            SetStatus(r.Success ? "License revoked." : "Failed: " + r.Message, r.Success ? GREEN : ORANGE);
            if (r.Success)
            {
                txtRevokeReason.Clear();
                await LoadUserAsync();
            }
        }

        private async System.Threading.Tasks.Task TerminateSessionsAsync()
        {
            if (_user == null) return;
            if (Confirm("Terminate all active sessions for " + Val(_user.username) + "?") != DialogResult.Yes) return;

            SetStatus("Terminating sessions...", MUTED);
            var r = await ApiService.TerminateSessionsAsync(_userId);
            SetStatus(r.Success ? "All sessions terminated." : "Failed: " + r.Message, r.Success ? GREEN : ORANGE);
        }

        private async System.Threading.Tasks.Task SaveNotesAsync()
        {
            if (_user == null) return;

            SetStatus("Saving notes...", MUTED);
            var r = await ApiService.UpdateNotesAsync(_userId, txtNotes.Text);
            SetStatus(r.Success ? "Notes saved." : "Failed: " + r.Message, r.Success ? GREEN : ORANGE);
        }

        private async System.Threading.Tasks.Task DeleteUserAsync()
        {
            if (_user == null) return;

            var c1 = MessageBox.Show(
                "Permanently delete " + Val(_user.username) + "?\n\nThis CANNOT be undone.",
                "Delete User", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (c1 != DialogResult.Yes) return;

            var c2 = MessageBox.Show(
                "Final confirmation — delete " + Val(_user.username) + " forever?",
                "Are you sure?", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
            if (c2 != DialogResult.Yes) return;

            SetStatus("Deleting user...", MUTED);
            var r = await ApiService.DeleteUserAsync(_userId);
            if (r.Success)
            {
                MessageBox.Show("User deleted.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                SetStatus("Failed: " + r.Message, RED);
            }
        }

        // ════════════════════════════════════════════════════════════════════
        // HELPERS & BUILDERS
        // ════════════════════════════════════════════════════════════════════

        private void SetStatus(string msg, Color color)
        {
            if (lblStatus.InvokeRequired)
                lblStatus.Invoke(new Action(() => { lblStatus.Text = msg; lblStatus.ForeColor = color; }));
            else
            { lblStatus.Text = msg; lblStatus.ForeColor = color; }
        }

        private DialogResult Confirm(string msg) =>
            MessageBox.Show(msg, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        private static string Val(dynamic v) => v != null ? v.ToString() : "—";

        // Layout builders ────────────────────────────────────────────────────

        private Label Heading(string text, ref int y)
        {
            var lbl = new Label
            {
                Text = text,
                ForeColor = WHITE,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(0, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            y += 35;
            return lbl;
        }

        private Panel BuildCard(int y, int height)
        {
            return new Panel
            {
                Location = new Point(0, y),
                Size = new Size(660, height),
                BackColor = SURFACE,
                Padding = new Padding(12)
            };
        }

        private Label SectionLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                ForeColor = PURPLE,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private Label FieldLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                ForeColor = MUTED,
                Font = new Font("Segoe UI", 9),
                Location = new Point(x, y + 6),
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private TextBox TextField(int x, int y, int width = 200, int height = 30)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = SURFACE2,
                ForeColor = WHITE,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
        }

        private Button ActionButton(string text, Color color, int x, int y, int width = 160, int height = 34)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = color,
                ForeColor = WHITE,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // Info pair — adds a key+value pair into a TableLayoutPanel cell
        private Label InfoPair(TableLayoutPanel table, string key, int col, int row)
        {
            var wrapper = new Panel { BackColor = Color.Transparent, Margin = new Padding(0, 4, 0, 4) };
            var lKey = new Label
            {
                Text = key,
                ForeColor = MUTED,
                Font = new Font("Segoe UI", 8),
                AutoSize = true,
                Location = new Point(0, 0)
            };
            var lVal = new Label
            {
                Text = "...",
                ForeColor = WHITE,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(145, 20),
                Location = new Point(0, 16)
            };
            wrapper.Controls.Add(lKey);
            wrapper.Controls.Add(lVal);
            wrapper.Size = new Size(155, 42);
            table.Controls.Add(wrapper, col, row);
            return lVal;
        }
    }
}