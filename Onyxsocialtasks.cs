using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace SecureLockApp
{
    public class SocialTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Platform { get; set; } = "";
        public string TaskType { get; set; } = "link";
        public int OnyxReward { get; set; }
        public bool IsActive { get; set; } = true;
        public string CreatedAt { get; set; } = "";
    }

    public class SocialTaskSubmission
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = "";
        public string SubmitType { get; set; } = "";
        public string LinkUrl { get; set; } = "";
        public string ScreenshotB64 { get; set; } = "";
        public int OnyxAwarded { get; set; }
        public string Status { get; set; } = "pending";
        public string SubmittedAt { get; set; } = "";
    }

   

    public class OnyxSocialTaskService
    {
        private static OnyxSocialTaskService _instance;
        public static OnyxSocialTaskService Instance =>
            _instance ?? (_instance = new OnyxSocialTaskService());

        private static readonly HttpClient _http = new HttpClient();
        private const string BaseUrl = "https://YOUR-API-URL-HERE/api";

        private OnyxSocialTaskService() { }

        public async Task<List<SocialTask>> GetActiveTasksAsync()
        {
            try
            {
                var resp = await _http.GetAsync(BaseUrl + "/socialtasks/active");
                if (!resp.IsSuccessStatusCode) return new List<SocialTask>();
                return JsonConvert.DeserializeObject<List<SocialTask>>(
                    await resp.Content.ReadAsStringAsync()) ?? new List<SocialTask>();
            }
            catch { return new List<SocialTask>(); }
        }

        public async Task<List<SocialTaskSubmission>> GetPendingSubmissionsAsync()
        {
            try
            {
                var resp = await _http.GetAsync(BaseUrl + "/socialtasks/submissions/pending");
                if (!resp.IsSuccessStatusCode) return new List<SocialTaskSubmission>();
                return JsonConvert.DeserializeObject<List<SocialTaskSubmission>>(
                    await resp.Content.ReadAsStringAsync()) ?? new List<SocialTaskSubmission>();
            }
            catch { return new List<SocialTaskSubmission>(); }
        }

        public async Task<ApiResult> SubmitLinkTaskAsync(string userId, int taskId, string url)
        {
            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(new { userId, taskId, linkUrl = url, submitType = "link" }),
                    Encoding.UTF8, "application/json");
                var resp = await _http.PostAsync(BaseUrl + "/socialtasks/submit", content);
                return JsonConvert.DeserializeObject<ApiResult>(
                    await resp.Content.ReadAsStringAsync())
                    ?? new ApiResult { Success = false, Message = "No response." };
            }
            catch (Exception ex) { return new ApiResult { Success = false, Message = ex.Message }; }
        }

        public async Task<ApiResult> SubmitScreenshotTaskAsync(string userId, int taskId, string base64Image)
        {
            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(new { userId, taskId, screenshotB64 = base64Image, submitType = "screenshot" }),
                    Encoding.UTF8, "application/json");
                var resp = await _http.PostAsync(BaseUrl + "/socialtasks/submit", content);
                return JsonConvert.DeserializeObject<ApiResult>(
                    await resp.Content.ReadAsStringAsync())
                    ?? new ApiResult { Success = false, Message = "No response." };
            }
            catch (Exception ex) { return new ApiResult { Success = false, Message = ex.Message }; }
        }

        public async Task<bool> ApproveSubmissionAsync(int submissionId)
        {
            try
            {
                var resp = await _http.PostAsync(
                    BaseUrl + "/socialtasks/submissions/" + submissionId + "/approve",
                    new StringContent("", Encoding.UTF8, "application/json"));
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> RejectSubmissionAsync(int submissionId)
        {
            try
            {
                var resp = await _http.PostAsync(
                    BaseUrl + "/socialtasks/submissions/" + submissionId + "/reject",
                    new StringContent("", Encoding.UTF8, "application/json"));
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> CreateTaskAsync(string title, string description,
            string platform, string taskType, int onyxReward)
        {
            try
            {
                var content = new StringContent(
                    JsonConvert.SerializeObject(new { title, description, platform, taskType, onyxReward }),
                    Encoding.UTF8, "application/json");
                var resp = await _http.PostAsync(BaseUrl + "/socialtasks/create", content);
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> DeactivateTaskAsync(int taskId)
        {
            try
            {
                var resp = await _http.PostAsync(
                    BaseUrl + "/socialtasks/" + taskId + "/deactivate",
                    new StringContent("", Encoding.UTF8, "application/json"));
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }
    }
}