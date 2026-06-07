using Google.Apis.Auth;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SecureLockApp
{
    // ── Auth result types ─────────────────────────────────────────────
    // Defined here once. OnyxService.cs references these — do NOT
    // redefine them anywhere else or you'll get duplicate class errors.
    public class GoogleAuthResult
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class GitHubAuthResult
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }

    // ── Google Auth ───────────────────────────────────────────────────
    public static class GoogleAuthService
    {
        private const string ClientId = "326323196463-a8l508pbrd9l8mtl3rt0g86du3veas5o.apps.googleusercontent.com";
        private static string ClientSecret => AppConfig.GoogleClientSecret;

        public static async Task<GoogleAuthResult> SignInAsync()
        {
            var flow = new GoogleAuthorizationCodeFlow(
                new GoogleAuthorizationCodeFlow.Initializer
                {
                    ClientSecrets = new ClientSecrets
                    {
                        ClientId = ClientId,
                        ClientSecret = ClientSecret
                    },
                    Scopes = new[] { "openid", "email", "profile" }
                });

            var credential = await new AuthorizationCodeInstalledApp(
                flow, new LocalServerCodeReceiver("http://localhost:5000/"))
                .AuthorizeAsync("user", CancellationToken.None);

            var payload = await GoogleJsonWebSignature.ValidateAsync(
                credential.Token.IdToken);

            var authResult = new GoogleAuthResult
            {
                Name = payload.Name,
                Email = payload.Email
            };

            try { await OnyxService.Instance.InitAsync(authResult.Email, credential.Token.IdToken); } catch { }

            return authResult;
        }
    }

    // ── GitHub Auth ───────────────────────────────────────────────────
    public static class GitHubAuthService
    {
        private static string ClientId => AppConfig.GitHubClientId;
        private static string ClientSecret => AppConfig.GitHubClientSecret;

        public static async Task<GitHubAuthResult> SignInAsync()
        {
            string state = Guid.NewGuid().ToString("N");
            string authUrl = $"https://github.com/login/oauth/authorize" +
                             $"?client_id={ClientId}&scope=user:email&state={state}";

            string code = null;
            using (var http = new System.Net.HttpListener())
            {
                http.Prefixes.Add("http://localhost:5001/");
                http.Start();

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = authUrl,
                    UseShellExecute = true
                });

                var ctx = await http.GetContextAsync();
                code = ctx.Request.QueryString["code"];

                string html = "<html><body style='font-family:sans-serif;text-align:center;padding-top:80px'>" +
                              "<h2>&#10004; Signed in &mdash; you can close this tab.</h2></body></html>";
                var buf = System.Text.Encoding.UTF8.GetBytes(html);
                ctx.Response.ContentLength64 = buf.Length;
                await ctx.Response.OutputStream.WriteAsync(buf, 0, buf.Length);
                ctx.Response.OutputStream.Close();
                http.Stop();
            }

            if (string.IsNullOrEmpty(code))
                throw new Exception("GitHub did not return an authorisation code.");

            using (var client = new System.Net.Http.HttpClient())
            {
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                client.DefaultRequestHeaders.Add("User-Agent", "OnyxLock");

                var tokenResp = await client.PostAsync(
                    "https://github.com/login/oauth/access_token",
                    new System.Net.Http.StringContent(
                        Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            client_id = ClientId,
                            client_secret = ClientSecret,
                            code = code
                        }),
                        System.Text.Encoding.UTF8, "application/json"));

                var tokenJson = await tokenResp.Content.ReadAsStringAsync();
                dynamic tokenObj = Newtonsoft.Json.JsonConvert.DeserializeObject(tokenJson);
                string accessToken = (string)tokenObj.access_token;

                if (string.IsNullOrEmpty(accessToken))
                    throw new Exception("Failed to obtain GitHub access token.");

                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var userJson = await (await client.GetAsync("https://api.github.com/user")).Content.ReadAsStringAsync();
                dynamic user = Newtonsoft.Json.JsonConvert.DeserializeObject(userJson);

                string name = (string)user.name ?? (string)user.login ?? "GitHub User";
                string email = (string)user.email ?? "";

                if (string.IsNullOrEmpty(email))
                {
                    var emailsJson = await (await client.GetAsync("https://api.github.com/user/emails")).Content.ReadAsStringAsync();
                    var emails = Newtonsoft.Json.JsonConvert.DeserializeObject<
                                     System.Collections.Generic.List<dynamic>>(emailsJson);
                    foreach (var e in emails)
                        if ((bool)e.primary) { email = (string)e.email; break; }
                }

                var result = new GitHubAuthResult { Name = name, Email = email };
                try { await OnyxService.Instance.InitAsync(result.Email, accessToken); } catch { }
                return result;
            }
        }
    }
}