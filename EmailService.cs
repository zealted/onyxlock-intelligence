using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.IO;
using System.Security.Cryptography;

namespace SecureLockApp
{
    public static class EmailService
    {
        private const string SmtpHost = "zealboniface2021@gmail.com";
        private const int SmtpPort = 587;
        private const string SmtpUser = "a72bfd001@smtp-brevo.com";
        private const string SenderName = "OnyxLock";

        // ── Read from appsettings.json via AppConfig ───────────────────────
        // SmtpPassword  → the Brevo SMTP key (already in appsettings.json)
        // SmtpSenderEmail → the sender address you VERIFIED inside Brevo
        //                   (Brevo → Senders & IPs → Add a sender)
        //                   e.g. "noreply@yourdomain.com" or whatever you verified
        private static string SmtpPassword => AppConfig.SmtpPassword;
        private static string SenderEmail => AppConfig.SmtpSenderEmail;

        private const string LogDir = @"C:\ProgramData\OnyxLock";
        private const string LogFile = @"C:\ProgramData\OnyxLock\email_error.log";

        // ─── Shared Helpers ───────────────────────────────────────────────

        /// <summary>Generates a cryptographically random 6-digit code.</summary>
        public static string GenerateCode()
        {
            // RandomNumberGenerator avoids duplicate codes when called rapidly
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] bytes = new byte[4];
                rng.GetBytes(bytes);
                uint value = BitConverter.ToUInt32(bytes, 0) % 900000 + 100000;
                return value.ToString();
            }
        }

        private static bool Send(MimeMessage message)
        {
            // Guard: if SenderEmail isn't configured yet, log and bail out
            if (string.IsNullOrWhiteSpace(SenderEmail))
            {
                WriteLog("SMTP not configured: SmtpSenderEmail is empty in appsettings.json");
                return false;
            }

            try
            {
                using (var client = new SmtpClient())
                {
                    client.Connect(SmtpHost, SmtpPort, SecureSocketOptions.StartTls);
                    client.Authenticate(SmtpUser, SmtpPassword);
                    client.Send(message);
                    client.Disconnect(true);
                }
                return true;
            }
            catch (Exception ex)
            {
                string err = ex.Message;
                if (ex.InnerException != null) err += " | " + ex.InnerException.Message;
                System.Diagnostics.Debug.WriteLine("Email error: " + err);
                WriteLog(err);
                return false;
            }
        }

        private static void WriteLog(string message)
        {
            try
            {
                Directory.CreateDirectory(LogDir);   // safe if it already exists
                File.AppendAllText(LogFile, DateTime.Now + ": " + message + "\r\n");
            }
            catch { /* logging must never crash the app */ }
        }

        private static MimeMessage BuildBase(string toEmail, string toName, string subject)
        {
            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress(SenderName, SenderEmail));
            msg.To.Add(new MailboxAddress(toName, toEmail));
            msg.Subject = subject;
            return msg;
        }

        // Shared header/footer HTML for consistent branding
        private static string WrapHtml(string innerHtml) => $@"
<div style='font-family:Segoe UI,sans-serif;background:#08080E;padding:40px;'>
  <div style='max-width:460px;margin:auto;background:#0F0F1A;border:1px solid #32291A;
              border-radius:12px;padding:32px;'>
    <h2 style='color:#C9A84C;margin:0 0 4px;'>OnyxLock</h2>
    <p style='color:#7A7890;margin:0 0 28px;font-size:13px;'>Security Suite</p>
    {innerHtml}
    <hr style='border:none;border-top:1px solid #1E1E2A;margin:28px 0 16px;'/>
    <p style='color:#4A4860;font-size:11px;margin:0;'>
      You're receiving this because you have an OnyxLock account.<br/>
      Do not share this email with anyone.
    </p>
  </div>
</div>";

        // ─── 1. Verification Code ─────────────────────────────────────────

        public static bool SendVerificationCode(string toEmail, string toName, string code)
        {
            var msg = BuildBase(toEmail, toName, "Your OnyxLock Verification Code");
            msg.Body = new TextPart("html")
            {
                Text = WrapHtml($@"
<p style='color:#EAE8F0;font-size:15px;'>Hi {toName},</p>
<p style='color:#7A7890;'>Your verification code is:</p>
<div style='background:#14141A;border:1px solid #C9A84C;border-radius:8px;
            padding:18px;text-align:center;margin:20px 0;'>
  <span style='color:#C9A84C;font-size:32px;font-weight:bold;letter-spacing:10px;'>{code}</span>
</div>
<p style='color:#7A7890;font-size:13px;'>
  Expires in <strong style='color:#EAE8F0;'>10 minutes</strong>.<br/>
  If you didn't request this, ignore this email.
</p>")
            };
            return Send(msg);
        }

        // ─── 2. Login Alert ───────────────────────────────────────────────

        public static bool SendLoginAlert(string toEmail, string toName, string ipAddress, DateTime loginTime)
        {
            var msg = BuildBase(toEmail, toName, "New Login to Your OnyxLock Account");
            msg.Body = new TextPart("html")
            {
                Text = WrapHtml($@"
<p style='color:#EAE8F0;font-size:15px;'>Hi {toName},</p>
<p style='color:#7A7890;'>A new login was detected on your OnyxLock account.</p>
<table style='width:100%;border-collapse:collapse;margin:16px 0;'>
  <tr>
    <td style='color:#7A7890;padding:8px 0;border-bottom:1px solid #1E1E2A;'>Time</td>
    <td style='color:#EAE8F0;padding:8px 0;border-bottom:1px solid #1E1E2A;'>{loginTime:yyyy-MM-dd HH:mm:ss} UTC</td>
  </tr>
  <tr>
    <td style='color:#7A7890;padding:8px 0;'>IP Address</td>
    <td style='color:#EAE8F0;padding:8px 0;'>{ipAddress}</td>
  </tr>
</table>
<p style='color:#FF6B6B;font-size:13px;'>
  If this wasn't you, change your password immediately and enable 2FA.
</p>")
            };
            return Send(msg);
        }

        // ─── 3. Trial Activated ───────────────────────────────────────────

        public static bool SendTrialActivated(string toEmail, string toName, DateTime expiryDate)
        {
            var msg = BuildBase(toEmail, toName, "Your 7-Day OnyxLock Pro Trial Has Started");
            msg.Body = new TextPart("html")
            {
                Text = WrapHtml($@"
<p style='color:#EAE8F0;font-size:15px;'>Welcome, {toName}!</p>
<p style='color:#7A7890;'>Your free 7-day Pro trial is now active. Enjoy full access to all features.</p>
<div style='background:#14141A;border:1px solid #C9A84C;border-radius:8px;padding:16px;margin:20px 0;'>
  <p style='color:#C9A84C;margin:0 0 4px;font-size:13px;'>TRIAL EXPIRES</p>
  <p style='color:#EAE8F0;font-size:20px;font-weight:bold;margin:0;'>{expiryDate:MMMM dd, yyyy}</p>
</div>
<p style='color:#7A7890;font-size:13px;'>
  After your trial, you'll be moved to the Free plan unless you upgrade.<br/>
  No charge until you choose a paid plan.
</p>")
            };
            return Send(msg);
        }

        // ─── 4. Purchase Confirmation ─────────────────────────────────────

        public static bool SendPurchaseConfirmation(string toEmail, string toName,
            string planName, decimal amount, DateTime renewalDate)
        {
            var msg = BuildBase(toEmail, toName, $"OnyxLock {planName} Plan — Payment Confirmed");
            msg.Body = new TextPart("html")
            {
                Text = WrapHtml($@"
<p style='color:#EAE8F0;font-size:15px;'>Thank you, {toName}!</p>
<p style='color:#7A7890;'>Your payment was successful. Here's your receipt:</p>
<table style='width:100%;border-collapse:collapse;margin:16px 0;'>
  <tr>
    <td style='color:#7A7890;padding:8px 0;border-bottom:1px solid #1E1E2A;'>Plan</td>
    <td style='color:#C9A84C;font-weight:bold;padding:8px 0;border-bottom:1px solid #1E1E2A;'>{planName}</td>
  </tr>
  <tr>
    <td style='color:#7A7890;padding:8px 0;border-bottom:1px solid #1E1E2A;'>Amount</td>
    <td style='color:#EAE8F0;padding:8px 0;border-bottom:1px solid #1E1E2A;'>${amount:F2} / month</td>
  </tr>
  <tr>
    <td style='color:#7A7890;padding:8px 0;'>Next Renewal</td>
    <td style='color:#EAE8F0;padding:8px 0;'>{renewalDate:MMMM dd, yyyy}</td>
  </tr>
</table>
<p style='color:#7A7890;font-size:13px;'>
  Manage your subscription anytime from OnyxLock Settings.
</p>")
            };
            return Send(msg);
        }

        // ─── 5. Intruder Alert (with photo + data) ────────────────────────

        public static bool SendIntruderAlert(string toEmail, string toName,
            string location, string deviceInfo, byte[] photoBytes = null)
        {
            var msg = BuildBase(toEmail, toName, "⚠️ Intruder Detected — OnyxLock Alert");

            string photoSection = photoBytes != null
                ? "<p style='color:#FF6B6B;font-size:13px;'>📎 Intruder photo attached.</p>"
                : "<p style='color:#7A7890;font-size:13px;'>No photo was captured.</p>";

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.HtmlBody = WrapHtml($@"
<p style='color:#FF6B6B;font-size:17px;font-weight:bold;'>⚠️ Unauthorized Access Attempt</p>
<p style='color:#7A7890;'>Someone tried to access your locked device. Details below:</p>
<table style='width:100%;border-collapse:collapse;margin:16px 0;'>
  <tr>
    <td style='color:#7A7890;padding:8px 0;border-bottom:1px solid #1E1E2A;'>Time</td>
    <td style='color:#EAE8F0;padding:8px 0;border-bottom:1px solid #1E1E2A;'>{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC</td>
  </tr>
  <tr>
    <td style='color:#7A7890;padding:8px 0;border-bottom:1px solid #1E1E2A;'>Location</td>
    <td style='color:#EAE8F0;padding:8px 0;border-bottom:1px solid #1E1E2A;'>{location}</td>
  </tr>
  <tr>
    <td style='color:#7A7890;padding:8px 0;'>Device Info</td>
    <td style='color:#EAE8F0;padding:8px 0;'>{deviceInfo}</td>
  </tr>
</table>
{photoSection}
<p style='color:#FF6B6B;font-size:13px;'>
  If this was you testing OnyxLock, you can ignore this alert.
</p>");

            if (photoBytes != null && photoBytes.Length > 0)
            {
                bodyBuilder.Attachments.Add("intruder.jpg", photoBytes,
                    new ContentType("image", "jpeg"));
            }

            msg.Body = bodyBuilder.ToMessageBody();
            return Send(msg);
        }
    }
}