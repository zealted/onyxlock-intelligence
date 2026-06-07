// ══════════════════════════════════════════════════════════════════════
//  TelegramService.cs
//  Sends intruder alerts to:
//    1. The USER's own Telegram (their personal chat ID they linked)
//    2. The OWNER's Telegram (always — hardcoded bot + chat ID)
//
//  Uses a single shared bot. Users link their Telegram by getting
//  their chat ID from the bot and pasting it in Settings.
// ══════════════════════════════════════════════════════════════════════
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SecureLockApp
{
    public static class TelegramService
    {
        // ── Owner credentials (always receives alerts) ────────────────
        private static string BotToken     => AppConfig.TelegramBotToken; // Set in App.config
        private const string OwnerChatId  = "8561694014";

        // ── Where user's linked Telegram chat ID is saved ─────────────
        private static readonly string ChatIdFile =
            @"C:\ProgramData\OnyxLock\telegram_chatid.txt";

        private static readonly string ApiBase =
            $"https://api.telegram.org/bot{BotToken}";

        // ── Get the user's linked chat ID (empty = not linked) ────────
        public static string UserChatId
        {
            get
            {
                try
                {
                    if (File.Exists(ChatIdFile))
                    {
                        string id = File.ReadAllText(ChatIdFile).Trim();
                        return id;
                    }
                }
                catch { }
                return "";
            }
        }

        // ── Save user's chat ID when they link their Telegram ─────────
        public static void SaveUserChatId(string chatId)
        {
            try
            {
                string dir = Path.GetDirectoryName(ChatIdFile);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(ChatIdFile, chatId.Trim());
            }
            catch { }
        }

        // ── Remove user's linked chat ID ──────────────────────────────
        public static void ClearUserChatId()
        {
            try { if (File.Exists(ChatIdFile)) File.Delete(ChatIdFile); }
            catch { }
        }

        // ── Check if user's Telegram is linked ───────────────────────
        public static bool IsUserLinked => !string.IsNullOrEmpty(UserChatId);

        // ── Test the bot connection + verify chat ID is valid ─────────
        public static async Task<bool> TestConnectionAsync(string chatId)
        {
            try
            {
                await SendTextToChatAsync(chatId,
                    "✅ *OnyxLock Connected!*\n\n" +
                    "Your Telegram is now linked to OnyxLock.\n" +
                    "You will receive intruder alerts with snapshots, location, and device info here.",
                    "Markdown");
                return true;
            }
            catch { return false; }
        }

        // ── Main entry point — sends to BOTH user + owner ────────────
        public static async Task SendIntruderAlertAsync(
            string screenshotPath,
            string webcamPath,
            string videoPath,
            int    failedAttempts)
        {
            try
            {
                string deviceInfo   = GetDeviceInfo();
                string locationInfo = await GetLocationAsync();
                string timestamp    = DateTime.Now.ToString("dd MMM yyyy  HH:mm:ss");

                string caption =
                    $"🚨 *INTRUDER ALERT — OnyxLock*\n\n" +
                    $"🕒 *Time:* {timestamp}\n" +
                    $"❌ *Failed attempts:* {failedAttempts}\n\n" +
                    $"💻 *Device Info*\n{deviceInfo}\n\n" +
                    $"📍 *Location*\n{locationInfo}";

                // Collect all recipient chat IDs
                var recipients = new List<string>();

                // Always alert the owner
                recipients.Add(OwnerChatId);

                // Also alert the user if they've linked their Telegram
                string userChatId = UserChatId;
                if (!string.IsNullOrEmpty(userChatId) && userChatId != OwnerChatId)
                    recipients.Add(userChatId);

                // Send to all recipients
                foreach (string chatId in recipients)
                {
                    // 1. Text alert (fires immediately)
                    await SendTextToChatAsync(chatId, caption, "Markdown");

                    // 2. Screenshot
                    if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
                        await SendPhotoToChatAsync(chatId, screenshotPath,
                            "🖥️ Screen capture at time of intrusion");

                    // 3. Webcam photo — wait for AForge to flush the file
                    if (!string.IsNullOrEmpty(webcamPath))
                    {
                        await Task.Delay(3000);
                        if (File.Exists(webcamPath))
                            await SendPhotoToChatAsync(chatId, webcamPath,
                                "📷 Webcam snapshot — intruder face");
                    }

                    // 4. Video
                    if (!string.IsNullOrEmpty(videoPath))
                    {
                        await Task.Delay(2000);
                        if (File.Exists(videoPath))
                            await SendVideoToChatAsync(chatId, videoPath,
                                "🎥 Intruder video recording");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Telegram alert error: " + ex.Message);
            }
        }

        // ── Collect device + system info ──────────────────────────────
        static string GetDeviceInfo()
        {
            try
            {
                return $"  PC Name: `{Environment.MachineName}`\n" +
                       $"  User: `{Environment.UserName}` ({Environment.UserDomainName})\n" +
                       $"  OS: `{Environment.OSVersion}` " +
                       $"{(Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit")}\n" +
                       $"  Uptime: `{TimeSpan.FromMilliseconds(Environment.TickCount):hh\\:mm\\:ss}`";
            }
            catch { return "  Device info unavailable"; }
        }

        // ── Get public IP + geo via ip-api.com ───────────────────────
        static async Task<string> GetLocationAsync()
        {
            try
            {
                // Local IP
                string localIp = "Unknown";
                try
                {
                    foreach (var ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
                        if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        { localIp = ip.ToString(); break; }
                }
                catch { }

                using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(8) })
                {
                    string json = await client.GetStringAsync(
                        "https://ip-api.com/json/?fields=status,country,regionName,city,isp,query");

                    return $"  Public IP: `{ExtractJson(json, "query")}`\n" +
                           $"  Local IP:  `{localIp}`\n" +
                           $"  Location:  `{ExtractJson(json, "city")}, " +
                           $"{ExtractJson(json, "regionName")}, {ExtractJson(json, "country")}`\n" +
                           $"  ISP: `{ExtractJson(json, "isp")}`";
                }
            }
            catch { return "  Location lookup failed"; }
        }

        static string ExtractJson(string json, string key)
        {
            string search = $"\"{key}\":\"";
            int start = json.IndexOf(search);
            if (start < 0) return "N/A";
            start += search.Length;
            int end = json.IndexOf('"', start);
            return end < 0 ? "N/A" : json.Substring(start, end - start);
        }

        // ── Send text ─────────────────────────────────────────────────
        public static async Task SendTextToChatAsync(string chatId, string text,
            string parseMode = "")
        {
            try
            {
                using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) })
                {
                    string pm = string.IsNullOrEmpty(parseMode)
                        ? "" : $",\"parse_mode\":\"{parseMode}\"";
                    string json =
                        $"{{\"chat_id\":\"{chatId}\",\"text\":{JsonEscape(text)}{pm}}}";
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    await client.PostAsync($"{ApiBase}/sendMessage", content);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Telegram sendMessage: " + ex.Message);
            }
        }

        // ── Send photo ────────────────────────────────────────────────
        static async Task SendPhotoToChatAsync(string chatId, string filePath, string caption)
        {
            try
            {
                using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) })
                using (var form = new MultipartFormDataContent())
                {
                    form.Add(new StringContent(chatId),  "chat_id");
                    form.Add(new StringContent(caption), "caption");
                    var fc = new ByteArrayContent(File.ReadAllBytes(filePath));
                    fc.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(
                        filePath.EndsWith(".png") ? "image/png" : "image/jpeg");
                    form.Add(fc, "photo", Path.GetFileName(filePath));
                    await client.PostAsync($"{ApiBase}/sendPhoto", form);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Telegram sendPhoto: " + ex.Message);
            }
        }

        // ── Send video ────────────────────────────────────────────────
        static async Task SendVideoToChatAsync(string chatId, string filePath, string caption)
        {
            try
            {
                using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) })
                using (var form = new MultipartFormDataContent())
                {
                    form.Add(new StringContent(chatId),  "chat_id");
                    form.Add(new StringContent(caption), "caption");
                    var fc = new ByteArrayContent(File.ReadAllBytes(filePath));
                    fc.Headers.ContentType =
                        new System.Net.Http.Headers.MediaTypeHeaderValue("video/mp4");
                    form.Add(fc, "video", Path.GetFileName(filePath));
                    await client.PostAsync($"{ApiBase}/sendVideo", form);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Telegram sendVideo: " + ex.Message);
            }
        }

        // ── Escape a string for inline JSON ──────────────────────────
        static string JsonEscape(string s) =>
            "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"")
                    .Replace("\n", "\\n").Replace("\r", "") + "\"";
    }
}
