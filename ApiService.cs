using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace SecureLockApp
{
    public class ApiService
    {
        private static HttpClient _client;
        private const string BaseUrl = "https://onyxlock-api.onrender.com/api";
        private static string _authToken = string.Empty;

        private static HttpClient Client
        {
            get
            {
                if (_client == null)
                {
                    _client = new HttpClient();
                    _client.Timeout = TimeSpan.FromSeconds(90);
                    System.Net.ServicePointManager.SecurityProtocol =
                        (System.Net.SecurityProtocolType)3072; // TLS 1.2
                }
                return _client;
            }
        }

        public static void SetToken(string token)
        {
            _authToken = token;
            Client.DefaultRequestHeaders.Remove("Authorization");
            Client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
        }

        // AUTH
        public static async Task<ApiResult> RegisterAsync(string username, string email, string password, string country = "")
        {
            var payload = new { username, email, password, country, device = GetDeviceName() };
            return await PostAsync("/auth/register", payload);
        }

        public static async Task<ApiResult> LoginAsync(string email, string password)
        {
            var payload = new { email, password, device = GetDeviceName() };
            var result = await PostAsync("/auth/login", payload);
            if (result.Success && result.Data != null)
            {
                dynamic data = result.Data;
                string token = data.token != null ? data.token.ToString() : string.Empty;
                if (!string.IsNullOrEmpty(token))
                    SetToken(token);
            }
            return result;
        }

        public static async Task<ApiResult> LogoutAsync()
        {
            return await PostAsync("/auth/logout", new { token = _authToken });
        }

        public static async Task<ApiResult> VerifyAdminAsync(string password)
        {
            return await PostAsync("/admin/verify", new { password });
        }

        public static async Task<ApiResult> GetAllUsersAsync()
        {
            return await GetAsync("/admin/users");
        }

        public static async Task<ApiResult> GetUserDetailsAsync(string userId)
        {
            return await GetAsync("/admin/users/" + userId);
        }

        public static async Task<ApiResult> GetStatsAsync()
        {
            return await GetAsync("/admin/stats");
        }

        public static async Task<ApiResult> BanUserAsync(string userId, string reason)
        {
            return await PostAsync("/admin/users/" + userId + "/ban", new { reason });
        }

        public static async Task<ApiResult> UnbanUserAsync(string userId)
        {
            return await PostAsync("/admin/users/" + userId + "/unban", new { });
        }

        public static async Task<ApiResult> AdjustBalanceAsync(string userId, decimal amount, string reason)
        {
            return await PostAsync("/admin/users/" + userId + "/balance", new { amount, reason });
        }

        public static async Task<ApiResult> ChangePlanAsync(string userId, string plan)
        {
            return await PostAsync("/admin/users/" + userId + "/plan", new { plan });
        }

        public static async Task<ApiResult> ExtendLicenseAsync(string userId, DateTime newExpiry)
        {
            return await PostAsync("/admin/users/" + userId + "/license/extend", new { newExpiry });
        }

        public static async Task<ApiResult> RevokeLicenseAsync(string userId, string reason)
        {
            return await PostAsync("/admin/users/" + userId + "/license/revoke", new { reason });
        }

        public static async Task<ApiResult> DeleteUserAsync(string userId)
        {
            return await DeleteAsync("/admin/users/" + userId);
        }

        public static async Task<ApiResult> UpdateNotesAsync(string userId, string notes)
        {
            return await PostAsync("/admin/users/" + userId + "/notes", new { notes });
        }

        public static async Task<ApiResult> TerminateSessionsAsync(string userId)
        {
            return await PostAsync("/admin/users/" + userId + "/sessions/terminate", new { });
        }

        public static async Task<ApiResult> GetAllLogsAsync()
        {
            return await GetAsync("/admin/logs");
        }

        public static async Task<ApiResult> GetAdminLogsAsync()
        {
            return await GetAsync("/admin/adminlogs");
        }

        public static async Task<ApiResult> SearchUsersAsync(string query)
        {
            return await GetAsync("/admin/users/search/" + Uri.EscapeDataString(query));
        }

        // ── HTTP Helpers ─────────────────────────────────────────────────────
        private static async Task<ApiResult> PostAsync(string path, object payload)
        {
            try
            {
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp = await Client.PostAsync(BaseUrl + path, content);
                var body = await resp.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResult>(body) ?? new ApiResult { Success = false, Message = "Empty response" };
            }
            catch (Exception ex)
            {
                return new ApiResult { Success = false, Message = ex.Message };
            }
        }

        private static async Task<ApiResult> GetAsync(string path)
        {
            try
            {
                var resp = await Client.GetAsync(BaseUrl + path);
                var body = await resp.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResult>(body) ?? new ApiResult { Success = false, Message = "Empty response" };
            }
            catch (Exception ex)
            {
                return new ApiResult { Success = false, Message = ex.Message };
            }
        }

        private static async Task<ApiResult> DeleteAsync(string path)
        {
            try
            {
                var resp = await Client.DeleteAsync(BaseUrl + path);
                var body = await resp.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ApiResult>(body) ?? new ApiResult { Success = false, Message = "Empty response" };
            }
            catch (Exception ex)
            {
                return new ApiResult { Success = false, Message = ex.Message };
            }
        }

        private static string GetDeviceName()
        {
            try { return Environment.MachineName + " / " + Environment.OSVersion.ToString(); }
            catch { return "Unknown"; }
        }
    }
}