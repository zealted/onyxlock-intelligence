namespace SecureLockApp
{
    partial class OnyxAdminWindow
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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabTweets = new System.Windows.Forms.TabPage();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblLikes = new System.Windows.Forms.Label();
            this.txtLikes = new System.Windows.Forms.TextBox();
            this.lblComments = new System.Windows.Forms.Label();
            this.txtComments = new System.Windows.Forms.TextBox();
            this.lblReposts = new System.Windows.Forms.Label();
            this.txtReposts = new System.Windows.Forms.TextBox();
            this.btnApproveTweet = new System.Windows.Forms.Button();
            this.btnRejectTweet = new System.Windows.Forms.Button();
            this.lstPendingTweets = new System.Windows.Forms.ListBox();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.txtSearchUser = new System.Windows.Forms.TextBox();
            this.btnSearchUser = new System.Windows.Forms.Button();
            this.lstUsers = new System.Windows.Forms.ListBox();
            this.tabAdjust = new System.Windows.Forms.TabPage();
            this.lblAdjustEmail = new System.Windows.Forms.Label();
            this.txtAdjustEmail = new System.Windows.Forms.TextBox();
            this.lblAdjustAmountLbl = new System.Windows.Forms.Label();
            this.txtAdjustAmount = new System.Windows.Forms.TextBox();
            this.lblAdjustReasonLbl = new System.Windows.Forms.Label();
            this.txtAdjustReason = new System.Windows.Forms.TextBox();
            this.btnApplyAdjustment = new System.Windows.Forms.Button();
            this.lblAdjustStatus = new System.Windows.Forms.Label();
            this.tabDanger = new System.Windows.Forms.TabPage();
            this.lblDangerWarning = new System.Windows.Forms.Label();
            this.txtDangerEmail = new System.Windows.Forms.TextBox();
            this.btnResetBalance = new System.Windows.Forms.Button();
            this.lblDangerStatus = new System.Windows.Forms.Label();
            this.lblAdminStatus = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.tabTweets.SuspendLayout();
            this.tabUsers.SuspendLayout();
            this.tabAdjust.SuspendLayout();
            this.tabDanger.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl.Controls.Add(this.tabTweets);
            this.tabControl.Controls.Add(this.tabUsers);
            this.tabControl.Controls.Add(this.tabAdjust);
            this.tabControl.Controls.Add(this.tabDanger);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(884, 600);
            this.tabControl.TabIndex = 0;
            // 
            // tabTweets
            // 
            this.tabTweets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(11)))), ((int)(((byte)(20)))));
            this.tabTweets.Controls.Add(this.btnRefresh);
            this.tabTweets.Controls.Add(this.lblLikes);
            this.tabTweets.Controls.Add(this.txtLikes);
            this.tabTweets.Controls.Add(this.lblComments);
            this.tabTweets.Controls.Add(this.txtComments);
            this.tabTweets.Controls.Add(this.lblReposts);
            this.tabTweets.Controls.Add(this.txtReposts);
            this.tabTweets.Controls.Add(this.btnApproveTweet);
            this.tabTweets.Controls.Add(this.btnRejectTweet);
            this.tabTweets.Controls.Add(this.lstPendingTweets);
            this.tabTweets.Location = new System.Drawing.Point(4, 29);
            this.tabTweets.Name = "tabTweets";
            this.tabTweets.Size = new System.Drawing.Size(876, 567);
            this.tabTweets.TabIndex = 0;
            this.tabTweets.Text = "Tweet Approvals";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.btnRefresh.Location = new System.Drawing.Point(10, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 28);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblLikes
            // 
            this.lblLikes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(95)))), ((int)(((byte)(16)))));
            this.lblLikes.Location = new System.Drawing.Point(10, 50);
            this.lblLikes.Name = "lblLikes";
            this.lblLikes.Size = new System.Drawing.Size(40, 22);
            this.lblLikes.TabIndex = 1;
            this.lblLikes.Text = "Likes:";
            // 
            // txtLikes
            // 
            this.txtLikes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.txtLikes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLikes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.txtLikes.Location = new System.Drawing.Point(55, 48);
            this.txtLikes.Name = "txtLikes";
            this.txtLikes.Size = new System.Drawing.Size(55, 27);
            this.txtLikes.TabIndex = 2;
            this.txtLikes.Text = "0";
            // 
            // lblComments
            // 
            this.lblComments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(95)))), ((int)(((byte)(16)))));
            this.lblComments.Location = new System.Drawing.Point(120, 50);
            this.lblComments.Name = "lblComments";
            this.lblComments.Size = new System.Drawing.Size(70, 22);
            this.lblComments.TabIndex = 3;
            this.lblComments.Text = "Comments:";
            // 
            // txtComments
            // 
            this.txtComments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.txtComments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtComments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.txtComments.Location = new System.Drawing.Point(195, 48);
            this.txtComments.Name = "txtComments";
            this.txtComments.Size = new System.Drawing.Size(55, 27);
            this.txtComments.TabIndex = 4;
            this.txtComments.Text = "0";
            // 
            // lblReposts
            // 
            this.lblReposts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(95)))), ((int)(((byte)(16)))));
            this.lblReposts.Location = new System.Drawing.Point(260, 50);
            this.lblReposts.Name = "lblReposts";
            this.lblReposts.Size = new System.Drawing.Size(55, 22);
            this.lblReposts.TabIndex = 5;
            this.lblReposts.Text = "Reposts:";
            // 
            // txtReposts
            // 
            this.txtReposts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.txtReposts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReposts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.txtReposts.Location = new System.Drawing.Point(320, 48);
            this.txtReposts.Name = "txtReposts";
            this.txtReposts.Size = new System.Drawing.Size(55, 27);
            this.txtReposts.TabIndex = 6;
            this.txtReposts.Text = "0";
            // 
            // btnApproveTweet
            // 
            this.btnApproveTweet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.btnApproveTweet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveTweet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(255)))), ((int)(((byte)(110)))));
            this.btnApproveTweet.Location = new System.Drawing.Point(390, 46);
            this.btnApproveTweet.Name = "btnApproveTweet";
            this.btnApproveTweet.Size = new System.Drawing.Size(80, 28);
            this.btnApproveTweet.TabIndex = 7;
            this.btnApproveTweet.Text = "Approve";
            this.btnApproveTweet.UseVisualStyleBackColor = false;
            this.btnApproveTweet.Click += new System.EventHandler(this.btnApproveTweet_Click);
            // 
            // btnRejectTweet
            // 
            this.btnRejectTweet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.btnRejectTweet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectTweet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnRejectTweet.Location = new System.Drawing.Point(480, 46);
            this.btnRejectTweet.Name = "btnRejectTweet";
            this.btnRejectTweet.Size = new System.Drawing.Size(80, 28);
            this.btnRejectTweet.TabIndex = 8;
            this.btnRejectTweet.Text = "Reject";
            this.btnRejectTweet.UseVisualStyleBackColor = false;
            this.btnRejectTweet.Click += new System.EventHandler(this.btnRejectTweet_Click);
            // 
            // lstPendingTweets
            // 
            this.lstPendingTweets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.lstPendingTweets.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstPendingTweets.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.lstPendingTweets.ItemHeight = 20;
            this.lstPendingTweets.Location = new System.Drawing.Point(0, 122);
            this.lstPendingTweets.Name = "lstPendingTweets";
            this.lstPendingTweets.Size = new System.Drawing.Size(855, 442);
            this.lstPendingTweets.TabIndex = 9;
            // 
            // tabUsers
            // 
            this.tabUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(11)))), ((int)(((byte)(20)))));
            this.tabUsers.Controls.Add(this.txtSearchUser);
            this.tabUsers.Controls.Add(this.btnSearchUser);
            this.tabUsers.Controls.Add(this.lstUsers);
            this.tabUsers.Location = new System.Drawing.Point(4, 25);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Size = new System.Drawing.Size(876, 571);
            this.tabUsers.TabIndex = 1;
            this.tabUsers.Text = "Users";
            // 
            // txtSearchUser
            // 
            this.txtSearchUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.txtSearchUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.txtSearchUser.Location = new System.Drawing.Point(10, 12);
            this.txtSearchUser.Name = "txtSearchUser";
            this.txtSearchUser.Size = new System.Drawing.Size(300, 27);
            this.txtSearchUser.TabIndex = 0;
            // 
            // btnSearchUser
            // 
            this.btnSearchUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.btnSearchUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.btnSearchUser.Location = new System.Drawing.Point(320, 10);
            this.btnSearchUser.Name = "btnSearchUser";
            this.btnSearchUser.Size = new System.Drawing.Size(80, 28);
            this.btnSearchUser.TabIndex = 1;
            this.btnSearchUser.Text = "Search";
            this.btnSearchUser.UseVisualStyleBackColor = false;
            this.btnSearchUser.Click += new System.EventHandler(this.btnSearchUser_Click);
            // 
            // lstUsers
            // 
            this.lstUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.lstUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.lstUsers.ItemHeight = 20;
            this.lstUsers.Location = new System.Drawing.Point(10, 50);
            this.lstUsers.Name = "lstUsers";
            this.lstUsers.Size = new System.Drawing.Size(855, 482);
            this.lstUsers.TabIndex = 2;
            // 
            // tabAdjust
            // 
            this.tabAdjust.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(11)))), ((int)(((byte)(20)))));
            this.tabAdjust.Controls.Add(this.lblAdjustEmail);
            this.tabAdjust.Controls.Add(this.txtAdjustEmail);
            this.tabAdjust.Controls.Add(this.lblAdjustAmountLbl);
            this.tabAdjust.Controls.Add(this.txtAdjustAmount);
            this.tabAdjust.Controls.Add(this.lblAdjustReasonLbl);
            this.tabAdjust.Controls.Add(this.txtAdjustReason);
            this.tabAdjust.Controls.Add(this.btnApplyAdjustment);
            this.tabAdjust.Controls.Add(this.lblAdjustStatus);
            this.tabAdjust.Location = new System.Drawing.Point(4, 25);
            this.tabAdjust.Name = "tabAdjust";
            this.tabAdjust.Size = new System.Drawing.Size(876, 571);
            this.tabAdjust.TabIndex = 2;
            this.tabAdjust.Text = "Manual Adjust";
            // 
            // lblAdjustEmail
            // 
            this.lblAdjustEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(95)))), ((int)(((byte)(16)))));
            this.lblAdjustEmail.Location = new System.Drawing.Point(20, 20);
            this.lblAdjustEmail.Name = "lblAdjustEmail";
            this.lblAdjustEmail.Size = new System.Drawing.Size(80, 20);
            this.lblAdjustEmail.TabIndex = 0;
            this.lblAdjustEmail.Text = "User Email:";
            // 
            // txtAdjustEmail
            // 
            this.txtAdjustEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.txtAdjustEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdjustEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.txtAdjustEmail.Location = new System.Drawing.Point(20, 42);
            this.txtAdjustEmail.Name = "txtAdjustEmail";
            this.txtAdjustEmail.Size = new System.Drawing.Size(300, 27);
            this.txtAdjustEmail.TabIndex = 1;
            // 
            // lblAdjustAmountLbl
            // 
            this.lblAdjustAmountLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(95)))), ((int)(((byte)(16)))));
            this.lblAdjustAmountLbl.Location = new System.Drawing.Point(20, 76);
            this.lblAdjustAmountLbl.Name = "lblAdjustAmountLbl";
            this.lblAdjustAmountLbl.Size = new System.Drawing.Size(220, 20);
            this.lblAdjustAmountLbl.TabIndex = 2;
            this.lblAdjustAmountLbl.Text = "Onyx Amount (negative to deduct):";
            // 
            // txtAdjustAmount
            // 
            this.txtAdjustAmount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.txtAdjustAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdjustAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.txtAdjustAmount.Location = new System.Drawing.Point(20, 98);
            this.txtAdjustAmount.Name = "txtAdjustAmount";
            this.txtAdjustAmount.Size = new System.Drawing.Size(150, 27);
            this.txtAdjustAmount.TabIndex = 3;
            // 
            // lblAdjustReasonLbl
            // 
            this.lblAdjustReasonLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(95)))), ((int)(((byte)(16)))));
            this.lblAdjustReasonLbl.Location = new System.Drawing.Point(20, 132);
            this.lblAdjustReasonLbl.Name = "lblAdjustReasonLbl";
            this.lblAdjustReasonLbl.Size = new System.Drawing.Size(60, 20);
            this.lblAdjustReasonLbl.TabIndex = 4;
            this.lblAdjustReasonLbl.Text = "Reason:";
            // 
            // txtAdjustReason
            // 
            this.txtAdjustReason.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.txtAdjustReason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdjustReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.txtAdjustReason.Location = new System.Drawing.Point(20, 154);
            this.txtAdjustReason.Name = "txtAdjustReason";
            this.txtAdjustReason.Size = new System.Drawing.Size(400, 27);
            this.txtAdjustReason.TabIndex = 5;
            // 
            // btnApplyAdjustment
            // 
            this.btnApplyAdjustment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.btnApplyAdjustment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyAdjustment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.btnApplyAdjustment.Location = new System.Drawing.Point(20, 192);
            this.btnApplyAdjustment.Name = "btnApplyAdjustment";
            this.btnApplyAdjustment.Size = new System.Drawing.Size(140, 30);
            this.btnApplyAdjustment.TabIndex = 6;
            this.btnApplyAdjustment.Text = "Apply Adjustment";
            this.btnApplyAdjustment.UseVisualStyleBackColor = false;
            this.btnApplyAdjustment.Click += new System.EventHandler(this.btnApplyAdjustment_Click);
            // 
            // lblAdjustStatus
            // 
            this.lblAdjustStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(255)))), ((int)(((byte)(110)))));
            this.lblAdjustStatus.Location = new System.Drawing.Point(20, 232);
            this.lblAdjustStatus.Name = "lblAdjustStatus";
            this.lblAdjustStatus.Size = new System.Drawing.Size(500, 20);
            this.lblAdjustStatus.TabIndex = 7;
            // 
            // tabDanger
            // 
            this.tabDanger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(11)))), ((int)(((byte)(20)))));
            this.tabDanger.Controls.Add(this.lblDangerWarning);
            this.tabDanger.Controls.Add(this.txtDangerEmail);
            this.tabDanger.Controls.Add(this.btnResetBalance);
            this.tabDanger.Controls.Add(this.lblDangerStatus);
            this.tabDanger.Location = new System.Drawing.Point(4, 25);
            this.tabDanger.Name = "tabDanger";
            this.tabDanger.Size = new System.Drawing.Size(876, 571);
            this.tabDanger.TabIndex = 3;
            this.tabDanger.Text = "Danger Zone";
            // 
            // lblDangerWarning
            // 
            this.lblDangerWarning.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.lblDangerWarning.Location = new System.Drawing.Point(20, 16);
            this.lblDangerWarning.Name = "lblDangerWarning";
            this.lblDangerWarning.Size = new System.Drawing.Size(700, 20);
            this.lblDangerWarning.TabIndex = 0;
            this.lblDangerWarning.Text = "⚠  Actions here are IRREVERSIBLE. They permanently modify user data.";
            // 
            // txtDangerEmail
            // 
            this.txtDangerEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.txtDangerEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDangerEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.txtDangerEmail.Location = new System.Drawing.Point(20, 52);
            this.txtDangerEmail.Name = "txtDangerEmail";
            this.txtDangerEmail.Size = new System.Drawing.Size(320, 27);
            this.txtDangerEmail.TabIndex = 1;
            // 
            // btnResetBalance
            // 
            this.btnResetBalance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnResetBalance.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnResetBalance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnResetBalance.Location = new System.Drawing.Point(20, 86);
            this.btnResetBalance.Name = "btnResetBalance";
            this.btnResetBalance.Size = new System.Drawing.Size(170, 30);
            this.btnResetBalance.TabIndex = 2;
            this.btnResetBalance.Text = "Reset Balance to Zero";
            this.btnResetBalance.UseVisualStyleBackColor = false;
            this.btnResetBalance.Click += new System.EventHandler(this.btnResetBalance_Click);
            // 
            // lblDangerStatus
            // 
            this.lblDangerStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblDangerStatus.Location = new System.Drawing.Point(20, 126);
            this.lblDangerStatus.Name = "lblDangerStatus";
            this.lblDangerStatus.Size = new System.Drawing.Size(500, 20);
            this.lblDangerStatus.TabIndex = 3;
            // 
            // lblAdminStatus
            // 
            this.lblAdminStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(95)))), ((int)(((byte)(16)))));
            this.lblAdminStatus.Location = new System.Drawing.Point(10, 610);
            this.lblAdminStatus.Name = "lblAdminStatus";
            this.lblAdminStatus.Size = new System.Drawing.Size(860, 20);
            this.lblAdminStatus.TabIndex = 1;
            this.lblAdminStatus.Text = "Admin Panel Ready";
            // 
            // OnyxAdminWindow
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(11)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(882, 633);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.lblAdminStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "OnyxAdminWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OnyxLock — Admin Panel";
            this.tabControl.ResumeLayout(false);
            this.tabTweets.ResumeLayout(false);
            this.tabTweets.PerformLayout();
            this.tabUsers.ResumeLayout(false);
            this.tabUsers.PerformLayout();
            this.tabAdjust.ResumeLayout(false);
            this.tabAdjust.PerformLayout();
            this.tabDanger.ResumeLayout(false);
            this.tabDanger.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        // Controls
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabTweets;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.TabPage tabAdjust;
        private System.Windows.Forms.TabPage tabDanger;

        private System.Windows.Forms.ListBox lstPendingTweets;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnApproveTweet;
        private System.Windows.Forms.Button btnRejectTweet;
        private System.Windows.Forms.Label lblLikes;
        private System.Windows.Forms.TextBox txtLikes;
        private System.Windows.Forms.Label lblComments;
        private System.Windows.Forms.TextBox txtComments;
        private System.Windows.Forms.Label lblReposts;
        private System.Windows.Forms.TextBox txtReposts;

        private System.Windows.Forms.TextBox txtSearchUser;
        private System.Windows.Forms.Button btnSearchUser;
        private System.Windows.Forms.ListBox lstUsers;

        private System.Windows.Forms.Label lblAdjustEmail;
        private System.Windows.Forms.TextBox txtAdjustEmail;
        private System.Windows.Forms.Label lblAdjustAmountLbl;
        private System.Windows.Forms.TextBox txtAdjustAmount;
        private System.Windows.Forms.Label lblAdjustReasonLbl;
        private System.Windows.Forms.TextBox txtAdjustReason;
        private System.Windows.Forms.Button btnApplyAdjustment;
        private System.Windows.Forms.Label lblAdjustStatus;

        private System.Windows.Forms.Label lblDangerWarning;
        private System.Windows.Forms.TextBox txtDangerEmail;
        private System.Windows.Forms.Button btnResetBalance;
        private System.Windows.Forms.Label lblDangerStatus;

        private System.Windows.Forms.Label lblAdminStatus;
    }
}
