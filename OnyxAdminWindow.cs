using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecureLockApp
{
    public partial class OnyxAdminWindow : Form      // ← Form, not Window
    {
        private TweetSubmission _selectedTweet = null;

        public OnyxAdminWindow()
        {
            InitializeComponent();
            this.Load += async (s, e) => await LoadPendingTweetsAsync();
        }

        // ── Tab 1: Tweet Approvals ────────────────────────────────────────────

        private async Task LoadPendingTweetsAsync()
        {
            try
            {
                lblAdminStatus.Text = "Loading pending tweets...";
                var tweets = await OnyxService.Instance.GetPendingTweetsAsync();
                lstPendingTweets.DataSource = tweets;             // ← DataSource, not ItemsSource
                lblAdminStatus.Text = tweets.Count + " pending submission(s) loaded.";
            }
            catch (Exception ex)
            {
                lblAdminStatus.Text = "Error loading tweets: " + ex.Message;
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)  // ← EventArgs, not RoutedEventArgs
        {
            await LoadPendingTweetsAsync();
        }

        private async void btnApproveTweet_Click(object sender, EventArgs e)
        {
            _selectedTweet = lstPendingTweets.SelectedItem as TweetSubmission;
            if (_selectedTweet == null)
            {
                lblAdminStatus.Text = "Please select a tweet to approve.";
                return;
            }

            int likes = 0, comments = 0, reposts = 0;
            if (!int.TryParse(txtLikes.Text, out likes) ||
                !int.TryParse(txtComments.Text, out comments) ||
                !int.TryParse(txtReposts.Text, out reposts))
            {
                lblAdminStatus.Text = "Please enter valid numbers for likes, comments and reposts.";
                return;
            }

            try
            {
                lblAdminStatus.Text = "Approving...";
                bool ok = await OnyxService.Instance.ApproveTweetAsync(_selectedTweet.Id, likes, comments, reposts);
                if (ok)
                {
                    lblAdminStatus.Text = "Tweet approved and Onyx awarded.";
                    txtLikes.Text = "0";
                    txtComments.Text = "0";
                    txtReposts.Text = "0";
                    await LoadPendingTweetsAsync();
                }
                else
                {
                    lblAdminStatus.Text = "Approval failed. Please try again.";
                }
            }
            catch (Exception ex)
            {
                lblAdminStatus.Text = "Error: " + ex.Message;
            }
        }

        private async void btnRejectTweet_Click(object sender, EventArgs e)
        {
            _selectedTweet = lstPendingTweets.SelectedItem as TweetSubmission;
            if (_selectedTweet == null)
            {
                lblAdminStatus.Text = "Please select a tweet to reject.";
                return;
            }

            var confirm = MessageBox.Show(
                "Reject this tweet submission from " + _selectedTweet.UserId + "?",
                "Confirm Reject",
                MessageBoxButtons.YesNo,       // ← MessageBoxButtons, not MessageBoxButton
                MessageBoxIcon.Warning);       // ← MessageBoxIcon, not MessageBoxImage

            if (confirm != DialogResult.Yes) return;   // ← DialogResult, not MessageBoxResult

            try
            {
                lblAdminStatus.Text = "Rejecting...";
                bool ok = await OnyxService.Instance.RejectTweetAsync(_selectedTweet.Id);
                if (ok)
                {
                    lblAdminStatus.Text = "Tweet rejected.";
                    await LoadPendingTweetsAsync();
                }
                else
                {
                    lblAdminStatus.Text = "Rejection failed. Please try again.";
                }
            }
            catch (Exception ex)
            {
                lblAdminStatus.Text = "Error: " + ex.Message;
            }
        }

        // ── Tab 2: Users ──────────────────────────────────────────────────────

        private async void btnSearchUser_Click(object sender, EventArgs e)
        {
            string email = txtSearchUser.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                lblAdminStatus.Text = "Enter an email to search.";
                return;
            }

            try
            {
                lblAdminStatus.Text = "Searching...";
                var profile = await OnyxService.Instance.GetProfileByEmailAsync(email);
                if (profile != null)
                {
                    var list = new List<OnyxProfile> { profile };
                    lstUsers.DataSource = list;           // ← DataSource, not ItemsSource
                    lblAdminStatus.Text = "User found.";
                }
                else
                {
                    lstUsers.DataSource = null;
                    lblAdminStatus.Text = "No user found with that email.";
                }
            }
            catch (Exception ex)
            {
                lblAdminStatus.Text = "Error: " + ex.Message;
            }
        }

        // ── Tab 3: Manual Adjust ──────────────────────────────────────────────

        private async void btnApplyAdjustment_Click(object sender, EventArgs e)
        {
            string email = txtAdjustEmail.Text.Trim();
            string reason = txtAdjustReason.Text.Trim();
            int amount = 0;

            if (string.IsNullOrEmpty(email))
            {
                lblAdjustStatus.Text = "Please enter a user email.";
                return;
            }

            if (!int.TryParse(txtAdjustAmount.Text, out amount) || amount == 0)
            {
                lblAdjustStatus.Text = "Please enter a valid non-zero amount.";
                return;
            }

            if (string.IsNullOrEmpty(reason))
            {
                lblAdjustStatus.Text = "Please enter a reason for the adjustment.";
                return;
            }

            var confirm = MessageBox.Show(
                (amount > 0 ? "Add " : "Deduct ") + Math.Abs(amount) + " Onyx " +
                (amount > 0 ? "to " : "from ") + email + "?\n\nReason: " + reason,
                "Confirm Adjustment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                lblAdjustStatus.Text = "Applying...";
                bool ok = await OnyxService.Instance.ManualAdjustAsync(email, amount, reason);
                if (ok)
                {
                    lblAdjustStatus.Text = "Adjustment applied successfully.";
                    txtAdjustEmail.Text = "";
                    txtAdjustAmount.Text = "";
                    txtAdjustReason.Text = "";
                }
                else
                {
                    lblAdjustStatus.Text = "Adjustment failed. Check the email and try again.";
                }
            }
            catch (Exception ex)
            {
                lblAdjustStatus.Text = "Error: " + ex.Message;
            }
        }

        // ── Tab 4: Danger Zone ────────────────────────────────────────────────

        private async void btnResetBalance_Click(object sender, EventArgs e)
        {
            string email = txtDangerEmail.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                lblDangerStatus.Text = "Please enter a user email.";
                return;
            }

            var confirm1 = MessageBox.Show(
                "Are you sure you want to reset " + email + "'s Onyx balance to zero?",
                "Confirm Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm1 != DialogResult.Yes) return;

            var confirm2 = MessageBox.Show(
                "This cannot be undone. Proceed?",
                "Final Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm2 != DialogResult.Yes) return;

            try
            {
                lblDangerStatus.Text = "Resetting...";
                bool ok = await OnyxService.Instance.ResetBalanceAsync(email);
                if (ok)
                {
                    lblDangerStatus.Text = "Balance reset to zero for " + email + ".";
                    txtDangerEmail.Text = "";
                }
                else
                {
                    lblDangerStatus.Text = "Reset failed. Check the email and try again.";
                }
            }
            catch (Exception ex)
            {
                lblDangerStatus.Text = "Error: " + ex.Message;
            }
        }
    }
}