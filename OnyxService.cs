using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace SecureLockApp
{
    // ── Earn constants ────────────────────────────────────────────
    public static class OnyxEarn
    {
        public const int Daily = 2;
        public const int Welcome = 10;
        public const int Invite = 100;
        public const int TwitterBase = 50;
        public const int UpgradeStandard = 1000;
        public const int UpgradePro = 2000;
        public const int UpgradeEnterprise = 5000;
        public const int Streak7Day = 100;
        public const int Streak30Day = 500;
    }

    public static class OnyxRewards
    {
        public const int OneMonthFree = 7000;
        public const int Discount25 = 12000;
        public const int MonthPlus30 = 25000;
    }

    // ── Original ApiResult for OnyxService (has Onyx property) ───
    public class ApiResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public dynamic Data { get; set; }
        public int Onyx { get; set; }
    }

    public class OnyxProfile
    {
        public string UserId { get; set; }
        public int Balance { get; set; }
        public int DayStreak { get; set; }
        public bool ClaimedTodayDaily { get; set; }
        public string LastDailyClaim { get; set; }
        public string ReferralCode { get; set; }
        public int InviteCount { get; set; }
        public int OnyxFromInvites { get; set; }
    }

    public class OnyxTransaction
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string ActionType { get; set; }
        public int Points { get; set; }
        public string Status { get; set; }
        public string CreatedAt { get; set; }

        public string PointsDisplay
        {
            get { return Points >= 0 ? "+" + Points.ToString("N0") : Points.ToString("N0"); }
        }

        public override string ToString()
        {
            return string.Format("[{0}]  {1}  {2}  ({3})", CreatedAt, ActionType, PointsDisplay, Status);
        }
    }

    public class TweetSubmission
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string TweetUrl { get; set; }
        public string Status { get; set; }
        public int Likes { get; set; }
        public int Comments { get; set; }
        public int Reposts { get; set; }
        public int OnyxAwarded { get; set; }
        public string SubmittedAt { get; set; }

        public override string ToString()
        {
            return string.Format("[{0}]  {1}  —  {2}", Status, UserId, TweetUrl);
        }
    }

    public class OnyxService
    {
        private static OnyxService _instance;
        public static OnyxService Instance
        {
            get { return _instance ?? (_instance = new OnyxService()); }
        }

        // TODO: Replace with your production API base URL before release.
        // All rewards features (daily check-in, tweet submission, referral tracking,
        // admin panel) will fall back to mock/demo data until this is set.
        private const string ApiBase = "https://onyxlock-api.onrender.com/api";

        public static readonly Dictionary<string, int> RewardCosts =
            new Dictionary<string, int>
            {
                { "1month",        OnyxRewards.OneMonthFree  },
                { "discount25",    OnyxRewards.Discount25    },
                { "month_plus_30", OnyxRewards.MonthPlus30   },
            };

        public OnyxProfile CurrentProfile { get; private set; }
        public event EventHandler ProfileUpdated;

        private readonly HttpClient _http;
        private string _bearerToken;

        private OnyxService()
        {
            System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)3072;
            _http = new HttpClient();
            _http.Timeout = TimeSpan.FromSeconds(90);
        }

        public async Task InitAsync(string userId, string bearerToken)
        {
            _bearerToken = bearerToken;
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", bearerToken);
            await RefreshProfileAsync();
            await TryClaimDailyAsync();
        }

        public void SignOut()
        {
            CurrentProfile = null;
            _bearerToken = null;
            _http.DefaultRequestHeaders.Authorization = null;
        }

        public HttpClient GetHttpClient()
        {
            return new HttpClient();
        }

        public async Task RefreshProfileAsync()
        {
            if (CurrentProfile == null && string.IsNullOrEmpty(_bearerToken)) return;
            try
            {
                string uid = CurrentProfile != null ? CurrentProfile.UserId : "";
                var resp = await _http.GetAsync(ApiBase + "/onyx/profile/" + Uri.EscapeDataString(uid));
                if (!resp.IsSuccessStatusCode) return;
                string json = await resp.Content.ReadAsStringAsync();
                CurrentProfile = JsonConvert.DeserializeObject<OnyxProfile>(json);
                if (ProfileUpdated != null)
                    ProfileUpdated(this, EventArgs.Empty);
            }
            catch { }
        }

        public async Task<OnyxProfile> GetProfileByEmailAsync(string email)
        {
            try
            {
                var resp = await _http.GetAsync(ApiBase + "/onyx/profile/" + Uri.EscapeDataString(email));
                if (!resp.IsSuccessStatusCode) return null;
                string json = await resp.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<OnyxProfile>(json);
            }
            catch { return null; }
        }

        public bool CanClaimDaily()
        {
            if (CurrentProfile == null) return false;
            if (CurrentProfile.ClaimedTodayDaily) return false;
            if (string.IsNullOrEmpty(CurrentProfile.LastDailyClaim)) return true;
            DateTime last;
            if (!DateTime.TryParse(CurrentProfile.LastDailyClaim, out last)) return true;
            return last.Date < DateTime.UtcNow.Date;
        }

        public async Task TryClaimDailyAsync()
        {
            if (CanClaimDaily()) await ClaimDailyAsync();
        }

        public async Task<ApiResult> ClaimDailyAsync()
        {
            if (CurrentProfile == null)
                return new ApiResult { Success = false, Message = "Not logged in." };
            try
            {
                var resp = await _http.PostAsync(
                    ApiBase + "/onyx/daily/" + Uri.EscapeDataString(CurrentProfile.UserId), null);
                string json = await resp.Content.ReadAsStringAsync();

                if (resp.IsSuccessStatusCode)
                {
                    await RefreshProfileAsync();
                    return new ApiResult { Success = true, Message = "Daily Onyx claimed!", Onyx = OnyxEarn.Daily };
                }
                try
                {
                    return JsonConvert.DeserializeObject<ApiResult>(json)
                               ?? new ApiResult { Success = false, Message = "Already claimed today." };
                }
                catch { return new ApiResult { Success = false, Message = "Already claimed today." }; }
            }
            catch (Exception ex) { return new ApiResult { Success = false, Message = "Error: " + ex.Message }; }
        }

        public async Task<ApiResult> SubmitTweetAsync(string tweetUrl)
        {
            if (CurrentProfile == null)
                return new ApiResult { Success = false, Message = "Not logged in." };
            try
            {
                var content = Json(new { userId = CurrentProfile.UserId, tweetUrl = tweetUrl });
                var resp = await _http.PostAsync(ApiBase + "/onyx/tweet-submit", content);
                string json = await resp.Content.ReadAsStringAsync();
                if (resp.IsSuccessStatusCode)
                    return new ApiResult { Success = true, Message = "Submitted for review." };
                try
                {
                    return JsonConvert.DeserializeObject<ApiResult>(json)
                               ?? new ApiResult { Success = false, Message = "Submission failed." };
                }
                catch { return new ApiResult { Success = false, Message = "Submission failed." }; }
            }
            catch (Exception ex) { return new ApiResult { Success = false, Message = "Error: " + ex.Message }; }
        }

        public async Task<List<TweetSubmission>> GetPendingTweetsAsync()
        {
            try
            {
                var resp = await _http.GetAsync(ApiBase + "/onyx/admin/pending-tweets");
                if (!resp.IsSuccessStatusCode) return new List<TweetSubmission>();
                string json = await resp.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<TweetSubmission>>(json);
            }
            catch { return new List<TweetSubmission>(); }
        }

        public async Task<bool> ApproveTweetAsync(int id, int likes, int comments, int reposts)
        {
            try
            {
                var resp = await _http.PostAsync(ApiBase + "/onyx/tweet-approve",
                    Json(new { submissionId = id, likes = likes, comments = comments, reposts = reposts }));
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> RejectTweetAsync(int id)
        {
            try
            {
                var resp = await _http.PostAsync(ApiBase + "/onyx/tweet-reject",
                    Json(new { submissionId = id }));
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<ApiResult> RedeemRewardAsync(string rewardType, int cost)
        {
            if (CurrentProfile == null)
                return new ApiResult { Success = false, Message = "Not logged in." };
            if (CurrentProfile.Balance < cost)
                return new ApiResult { Success = false, Message = "Insufficient Onyx balance." };
            try
            {
                var content = Json(new { userId = CurrentProfile.UserId, rewardType = rewardType, cost = cost });
                var resp = await _http.PostAsync(ApiBase + "/onyx/redeem", content);
                string json = await resp.Content.ReadAsStringAsync();
                if (resp.IsSuccessStatusCode)
                {
                    await RefreshProfileAsync();
                    return new ApiResult { Success = true, Message = "Reward redeemed successfully!" };
                }
                try
                {
                    return JsonConvert.DeserializeObject<ApiResult>(json)
                               ?? new ApiResult { Success = false, Message = "Redemption failed." };
                }
                catch { return new ApiResult { Success = false, Message = "Redemption failed." }; }
            }
            catch (Exception ex) { return new ApiResult { Success = false, Message = "Error: " + ex.Message }; }
        }

        public async Task<List<OnyxTransaction>> GetHistoryAsync()
        {
            if (CurrentProfile == null) return new List<OnyxTransaction>();
            try
            {
                var resp = await _http.GetAsync(
                    ApiBase + "/onyx/history/" + Uri.EscapeDataString(CurrentProfile.UserId));
                if (!resp.IsSuccessStatusCode) return new List<OnyxTransaction>();
                string json = await resp.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<OnyxTransaction>>(json)
                       ?? new List<OnyxTransaction>();
            }
            catch { return new List<OnyxTransaction>(); }
        }

        public async Task<bool> ManualAdjustAsync(string email, int amount, string reason)
        {
            try
            {
                var resp = await _http.PostAsync(ApiBase + "/onyx/admin/adjust",
                    Json(new { userId = email, amount = amount, reason = reason }));
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> ResetBalanceAsync(string email)
        {
            try
            {
                var resp = await _http.PostAsync(ApiBase + "/onyx/admin/reset",
                    Json(new { userId = email }));
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public static double CalcTwitterOnyx(int likes, int comments, int reposts)
        {
            return OnyxEarn.TwitterBase + (likes * 0.1) + (comments * 0.5) + (reposts * 0.5);
        }


        public async Task<List<OnyxTask>> GetTasksAsync()
        {
            try
            {
                var resp = await _http.GetAsync(ApiBase + "/onyx/tasks");
                if (!resp.IsSuccessStatusCode) return new List<OnyxTask>();
                string json = await resp.Content.ReadAsStringAsync();
                return Newtonsoft.Json.JsonConvert.DeserializeObject<List<OnyxTask>>(json)
                       ?? new List<OnyxTask>();
            }
            catch { return new List<OnyxTask>(); }
        }

        public async Task<bool> PostTaskAsync(string title, string description, int reward, string link, string type)
        {
            try
            {
                var content = Json(new { title, description, reward, link, type });
                var resp = await _http.PostAsync(ApiBase + "/onyx/admin/tasks", content);
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            try
            {
                var resp = await _http.DeleteAsync(ApiBase + "/onyx/admin/tasks/" + taskId);
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        private static StringContent Json(object obj)
        {
            return new StringContent(JsonConvert.SerializeObject(obj), Encoding.UTF8, "application/json");
        }
    }
}