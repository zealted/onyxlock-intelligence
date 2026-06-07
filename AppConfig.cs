using Microsoft.Extensions.Configuration;
using System.IO;

namespace SecureLockApp
{
    /// <summary>
    /// Central accessor for credentials — backed by appsettings.json.
    /// Copy appsettings.json next to the .exe and fill in your real keys.
    /// </summary>
    internal static class AppConfig
    {
        private static readonly IConfiguration _cfg = new ConfigurationBuilder()
            .SetBasePath(System.AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        public static string GroqApiKey
            => _cfg["GroqApiKey"] ?? "";

        public static string TelegramBotToken
            => _cfg["TelegramBotToken"] ?? "";

        public static string TelegramChatId
            => _cfg["TelegramChatId"] ?? "";

        public static string SmtpPassword
            => _cfg["SmtpPassword"] ?? "";

        // ── The verified sender email you added in your Brevo account ──────
        // Must match EXACTLY what Brevo shows under Senders & IPs.
        public static string SmtpSenderEmail
            => _cfg["SmtpSenderEmail"] ?? "";

        public static string GoogleClientId
            => _cfg["GoogleClientId"] ?? "";

        public static string GoogleClientSecret
            => _cfg["GoogleClientSecret"] ?? "";

        public static string GitHubClientId
            => _cfg["GitHubClientId"] ?? "";

        public static string GitHubClientSecret
            => _cfg["GitHubClientSecret"] ?? "";
    }
}