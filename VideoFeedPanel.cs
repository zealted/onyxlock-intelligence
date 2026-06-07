using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SecureLockApp
{
    // ═══════════════════════════════════════════════════════════════════════
    //  DATA MODELS
    // ═══════════════════════════════════════════════════════════════════════
    public class VideoPost
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N").Substring(0, 12);
        public string UserId { get; set; }
        public string Username { get; set; }
        public string Caption { get; set; }
        public string VideoPath { get; set; }
        public string ThumbnailPath { get; set; }
        public DateTime PostedAt { get; set; } = DateTime.UtcNow;
        public int Likes { get; set; } = 0;
        public List<string> LikedBy { get; set; } = new List<string>();
        public List<VideoComment> Comments { get; set; } = new List<VideoComment>();
        public string CryptoTag { get; set; } = "";
        public int Downloads { get; set; } = 0;
        public string Transcript { get; set; } = "";
    }

    public class VideoComment
    {
        public string UserId { get; set; }
        public string Username { get; set; }
        public string Text { get; set; }
        public DateTime At { get; set; } = DateTime.UtcNow;
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  VIDEO STORE
    // ═══════════════════════════════════════════════════════════════════════
    public static class VideoStore
    {
        private static readonly string FeedDir = Path.Combine(@"C:\ProgramData\OnyxLock", "video_feed");
        private static readonly string IndexFile = Path.Combine(FeedDir, "feed_index.json");

        static VideoStore() { try { Directory.CreateDirectory(FeedDir); } catch { } }

        public static List<VideoPost> LoadAll()
        {
            try
            {
                if (!File.Exists(IndexFile)) return new List<VideoPost>();
                return JsonConvert.DeserializeObject<List<VideoPost>>(File.ReadAllText(IndexFile))
                       ?? new List<VideoPost>();
            }
            catch { return new List<VideoPost>(); }
        }

        public static void Save(List<VideoPost> posts)
        {
            try { File.WriteAllText(IndexFile, JsonConvert.SerializeObject(posts, Formatting.Indented)); }
            catch { }
        }

        public static void AddPost(VideoPost p) { var a = LoadAll(); a.Insert(0, p); Save(a); }
        public static void UpdatePost(VideoPost p) { var a = LoadAll(); int i = a.FindIndex(x => x.Id == p.Id); if (i >= 0) a[i] = p; Save(a); }

        public static void DeletePost(string id)
        {
            var a = LoadAll();
            var post = a.FirstOrDefault(x => x.Id == id);
            if (post != null)
            {
                try { if (!string.IsNullOrEmpty(post.VideoPath) && File.Exists(post.VideoPath)) File.Delete(post.VideoPath); } catch { }
                a.Remove(post);
            }
            Save(a);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  API KEY STORE
    // ═══════════════════════════════════════════════════════════════════════
    public static class ApiKeyStore
    {
        private static readonly string KeyFile = Path.Combine(@"C:\ProgramData\OnyxLock", "groq_key.dat");

        public static string Load()
        {
            try { return File.Exists(KeyFile) ? File.ReadAllText(KeyFile).Trim() : ""; }
            catch { return ""; }
        }

        public static void Save(string key)
        {
            try { File.WriteAllText(KeyFile, key.Trim()); }
            catch { }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  AI SERVICE  — caption check + video frame vision check
    // ═══════════════════════════════════════════════════════════════════════
    public static class AiService
    {
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };

        // ── Step 1: caption text check ────────────────────────────────────
        /// <summary>
        /// Asks Groq llama3 whether the caption is crypto/trading related.
        /// </summary>
        public static async Task<(bool IsCrypto, string Reason)> IsCryptoRelatedAsync(string description, string apiKey)
        {
            if (string.IsNullOrWhiteSpace(description))
                return (false, "Please add a caption describing your video.");

            var payload = new
            {
                model = "llama-3.3-70b-versatile",   // updated — llama3-8b-8192 is decommissioned
                max_tokens = 80,
                messages = new[]
                {
                    new
                    {
                        role    = "system",
                        content = "You are a content moderator for a crypto video platform. " +
                                  "Reply ONLY with a JSON object like: " +
                                  "{\"crypto\":true,\"reason\":\"one sentence\"}. " +
                                  "No extra text, no markdown."
                    },
                    new
                    {
                        role    = "user",
                        content = $"Is this video about cryptocurrency, blockchain, DeFi, NFTs, " +
                                  $"forex trading, stock trading, or any financial trading topic?\n\n" +
                                  $"Video description: {description}"
                    }
                }
            };

            var req = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
            req.Headers.Add("Authorization", $"Bearer {apiKey}");
            req.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            var resp = await Http.SendAsync(req);
            string body = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
                throw new Exception($"Groq API error {(int)resp.StatusCode}: {body}");

            var outer = JObject.Parse(body);
            string text = outer["choices"]?[0]?["message"]?["content"]?.ToString() ?? "{}";
            text = text.Replace("```json", "").Replace("```", "").Trim();
            var inner = JObject.Parse(text);
            bool isCrypto = inner["crypto"]?.Value<bool>() ?? false;
            string reason = inner["reason"]?.ToString() ?? "";
            return (isCrypto, reason);
        }

        // ── Step 2a: extract a single frame from the video using ffmpeg ───
        /// <summary>
        /// Uses ffmpeg.exe (must be in C:\ProgramData\OnyxLock\ffmpeg.exe)
        /// to grab one JPEG frame at the given second offset.
        /// Returns base64 string or null if extraction fails.
        /// </summary>
        public static async Task<string> ExtractFrameBase64Async(string videoPath, int atSecond = 2)
        {
            try
            {
                string ffmpeg = Path.Combine(@"C:\ProgramData\OnyxLock", "ffmpeg.exe");
                if (!File.Exists(ffmpeg)) return null;

                string tmpFrame = Path.Combine(Path.GetTempPath(),
                    Guid.NewGuid().ToString("N") + ".jpg");

                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = ffmpeg,
                    Arguments = $"-ss {atSecond} -i \"{videoPath}\" -frames:v 1 -q:v 2 \"{tmpFrame}\" -y",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };

                using var proc = System.Diagnostics.Process.Start(psi);
                await Task.Run(() => proc.WaitForExit());

                if (!File.Exists(tmpFrame)) return null;

                byte[] bytes = File.ReadAllBytes(tmpFrame);
                try { File.Delete(tmpFrame); } catch { }
                return Convert.ToBase64String(bytes);
            }
            catch { return null; }
        }

        // ── Step 2b: send frames to Groq vision model ─────────────────────
        /// <summary>
        /// Extracts 3 frames (at 1s, 3s, 6s) and sends them to the Groq
        /// vision model to confirm the VIDEO ITSELF shows trading/crypto content.
        /// Returns (IsCrypto, Reason, UsedVision).
        /// UsedVision=false means ffmpeg was not found — caller should decide
        /// whether to allow the post based on caption check alone.
        /// </summary>
        public static async Task<(bool IsCrypto, string Reason, bool UsedVision)>
            AnalyseVideoFramesAsync(string videoPath, string caption, string apiKey)
        {
            // Extract frames at 1s, 3s, 6s in parallel
            var frameTasks = new[] { 1, 3, 6 }
                .Select(sec => ExtractFrameBase64Async(videoPath, sec))
                .ToArray();

            string[] frames = await Task.WhenAll(frameTasks);
            frames = frames.Where(f => f != null).ToArray();

            // ffmpeg not installed or extraction failed — can't do vision check
            if (frames.Length == 0)
                return (false, "Could not extract video frames. Is ffmpeg.exe placed in C:\\ProgramData\\OnyxLock\\?", false);

            // Build the multi-image message for the vision model
            var contentParts = new List<object>();

            foreach (var frame in frames)
            {
                contentParts.Add(new
                {
                    type = "image_url",
                    image_url = new { url = $"data:image/jpeg;base64,{frame}" }
                });
            }

            // Text prompt comes after the images
            contentParts.Add(new
            {
                type = "text",
                text = $"These are frames extracted from a video. " +
                       $"The uploader's caption is: \"{caption}\"\n\n" +
                       "Look carefully at the frames. Do they show any of the following?\n" +
                       "- Cryptocurrency price charts or candlestick charts\n" +
                       "- Trading platform interfaces (e.g. Binance, MT4, TradingView)\n" +
                       "- Order books, buy/sell panels, portfolio dashboards\n" +
                       "- Blockchain explorer or wallet interfaces\n" +
                       "- DeFi / NFT / Web3 dashboards\n" +
                       "- Forex or stock trading animations or tickers\n" +
                       "- Any financial trading content or analysis\n\n" +
                       "Reply ONLY with valid JSON — no markdown, no extra text:\n" +
                       "{\"crypto\":true,\"reason\":\"one sentence describing what you see\",\"confidence\":\"high/medium/low\"}"
            });

            var payload = new
            {
                model = "llama-3.2-11b-vision-preview",  // Groq free vision model
                max_tokens = 150,
                messages = new[]
                {
                    new
                    {
                        role    = "user",
                        content = contentParts.ToArray()
                    }
                }
            };

            var req = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
            req.Headers.Add("Authorization", $"Bearer {apiKey}");
            req.Content = new StringContent(
                JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            var resp = await Http.SendAsync(req);
            string body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
                throw new Exception($"Groq Vision error {(int)resp.StatusCode}: {body}");

            var outer = JObject.Parse(body);
            string text = outer["choices"]?[0]?["message"]?["content"]?.ToString() ?? "{}";
            text = text.Replace("```json", "").Replace("```", "").Trim();

            var inner = JObject.Parse(text);
            bool isCrypto = inner["crypto"]?.Value<bool>() ?? false;
            string reason = inner["reason"]?.ToString() ?? "";
            string conf = inner["confidence"]?.ToString() ?? "medium";

            return (isCrypto, $"{reason} (confidence: {conf})", true);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  WMP HOST
    // ═══════════════════════════════════════════════════════════════════════
    internal sealed class WmpHost : Panel, IDisposable
    {
        private WebBrowser _browser;
        private bool _disposed;
        private string _currentPath;
        private System.Windows.Forms.Timer _stateTimer;

        public event EventHandler PlaybackEnded;

        public WmpHost()
        {
            this.BackColor = Color.Black;
            _browser = new WebBrowser
            {
                Dock = DockStyle.Fill,
                ScrollBarsEnabled = false,
                IsWebBrowserContextMenuEnabled = false,
                AllowNavigation = true,
                AllowWebBrowserDrop = false,
            };
            this.Controls.Add(_browser);

            _stateTimer = new System.Windows.Forms.Timer { Interval = 500 };
            _stateTimer.Tick += CheckState;
            _stateTimer.Start();
        }

        private string BuildHtml(string filePath, bool muted, int volume)
        {
            string safeUrl = new Uri(filePath).AbsoluteUri;
            string muteStr = muted ? "true" : "false";
            return $@"<!DOCTYPE html>
<html><head><style>
  html,body{{margin:0;padding:0;width:100%;height:100%;background:#000;overflow:hidden}}
  object{{width:100%;height:100%;display:block}}
</style></head><body>
<object id='wmp' classid='clsid:6BF52A52-394A-11d3-B153-00C04F79FAA6' width='100%' height='100%'>
  <param name='URL' value='{safeUrl}'/>
  <param name='uiMode' value='none'/>
  <param name='autoStart' value='true'/>
  <param name='stretchToFit' value='true'/>
  <param name='volume' value='{volume}'/>
  <param name='mute' value='{muteStr}'/>
  <param name='playCount' value='1'/>
</object>
<script>
var wmp=document.getElementById('wmp');
function getState(){{try{{return wmp.playState;}}catch(e){{return -1;}}}}
function getDur(){{try{{return wmp.currentMedia?wmp.currentMedia.duration:0;}}catch(e){{return 0;}}}}
function getPos(){{try{{return wmp.controls.currentPosition;}}catch(e){{return 0;}}}}
function setPos(p){{try{{wmp.controls.currentPosition=p;}}catch(e){{}}}}
function setVol(v){{try{{wmp.settings.volume=v;}}catch(e){{}}}}
function setMute(m){{try{{wmp.settings.mute=m;}}catch(e){{}}}}
function doPlay(){{try{{wmp.controls.play();}}catch(e){{}}}}
function doPause(){{try{{wmp.controls.pause();}}catch(e){{}}}}
function doStop(){{try{{wmp.controls.stop();}}catch(e){{}}}}
</script></body></html>";
        }

        public void Load(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            _currentPath = path;
            _browser.DocumentText = BuildHtml(path, _isMuted, _volume);
        }

        public void Stop()
        {
            try { _browser.Document?.InvokeScript("doStop"); } catch { }
            _currentPath = null;
        }

        public void Pause()
        {
            try
            {
                int st = GetPlayState();
                if (st == 3) _browser.Document?.InvokeScript("doPause");
                else if (st == 2) _browser.Document?.InvokeScript("doPlay");
            }
            catch { }
        }

        private int GetPlayState()
        {
            try { var r = _browser.Document?.InvokeScript("getState"); return r != null ? Convert.ToInt32(r) : -1; }
            catch { return -1; }
        }

        public double Duration
        {
            get { try { var r = _browser.Document?.InvokeScript("getDur"); return r != null ? Convert.ToDouble(r) : 0; } catch { return 0; } }
        }

        public double Position
        {
            get { try { var r = _browser.Document?.InvokeScript("getPos"); return r != null ? Convert.ToDouble(r) : 0; } catch { return 0; } }
        }

        public void SetPosition(double pos)
        {
            try { _browser.Document?.InvokeScript("setPos", new object[] { pos }); } catch { }
        }

        private int _volume = 80;
        public int Volume
        {
            get => _volume;
            set { _volume = value; try { _browser.Document?.InvokeScript("setVol", new object[] { value }); } catch { } }
        }

        private bool _isMuted = false;
        public bool IsMuted
        {
            get => _isMuted;
            set { _isMuted = value; try { _browser.Document?.InvokeScript("setMute", new object[] { value }); } catch { } }
        }

        public bool IsPlaying => GetPlayState() == 3;

        private void CheckState(object s, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentPath)) return;
            int st = GetPlayState();
            if (st == 1 || st == 8) { _currentPath = null; PlaybackEnded?.Invoke(this, EventArgs.Empty); }
        }

        protected override void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                _disposed = true;
                if (disposing) { _stateTimer?.Stop(); _stateTimer?.Dispose(); Stop(); _browser?.Dispose(); }
            }
            base.Dispose(disposing);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  FULL-SCREEN TIKTOK VIEWER
    // ═══════════════════════════════════════════════════════════════════════
    internal sealed class TikTokViewer : Panel
    {
        private static readonly Color BG = Color.Black;
        private static readonly Color GOLD = Color.FromArgb(255, 210, 60);
        private static readonly Color RED = Color.FromArgb(255, 50, 80);
        private static readonly Color ACCENT = Color.FromArgb(0, 220, 255);
        private static readonly Color WHITE = Color.FromArgb(240, 240, 240);

        private List<VideoPost> _posts;
        private int _index;
        private readonly string _userId;
        private readonly string _username;
        private bool _muted = false;
        private bool _paused = false;

        private WmpHost _wmp;
        private Panel _sidebar;
        private PillButton _likeBtn, _commentBtn, _downloadBtn, _muteBtn;
        private Panel _bottomInfo;
        private Label _userLbl, _captionLbl, _tagLbl, _timeLbl;
        private Panel _topBar;
        private Label _indexLbl, _pauseIcon;
        private Panel _progressBg, _progressFill;
        private System.Windows.Forms.Timer _progressTimer;
        private bool _seekDragging = false;
        private int _swipeStartY;
        private bool _swiping;
        private const int SWIPE = 55;

        public event Action OnClose;

        public TikTokViewer(List<VideoPost> posts, int startIndex, string userId, string username)
        {
            _posts = posts;
            _index = Math.Max(0, Math.Min(startIndex, posts.Count - 1));
            _userId = userId;
            _username = username;

            this.Dock = DockStyle.Fill;
            this.BackColor = BG;
            this.DoubleBuffered = true;

            Build();
            LoadVideo(_index);

            this.MouseDown += OnSwipeDown;
            this.MouseUp += OnSwipeUp;
            this.MouseWheel += OnWheel;
        }

        private void Build()
        {
            _wmp = new WmpHost { Bounds = this.ClientRectangle };
            _wmp.PlaybackEnded += (s, e) => SafeInvoke(() => Navigate(+1));
            _wmp.MouseDown += OnSwipeDown;
            _wmp.MouseUp += OnSwipeUp;
            _wmp.MouseWheel += OnWheel;
            _wmp.Click += (s, e) => TogglePause();
            this.Controls.Add(_wmp);

            _progressBg = new Panel { Height = 4, Dock = DockStyle.Bottom, BackColor = Color.FromArgb(50, 255, 255, 255) };
            _progressFill = new Panel { Location = Point.Empty, Height = 4, Width = 0, BackColor = GOLD };
            _progressBg.Controls.Add(_progressFill);
            _progressBg.MouseDown += (s, e) => { _seekDragging = true; SeekTo(e.X); };
            _progressBg.MouseMove += (s, e) => { if (_seekDragging) SeekTo(e.X); };
            _progressBg.MouseUp += (s, e) => _seekDragging = false;
            this.Controls.Add(_progressBg);

            _sidebar = new Panel { Width = 76, BackColor = Color.Transparent, Anchor = AnchorStyles.Right | AnchorStyles.Bottom };
            _likeBtn = new PillButton("♥", "0", RED, false); _likeBtn.Clicked += OnLike; _sidebar.Controls.Add(_likeBtn);
            _commentBtn = new PillButton("💬", "0", ACCENT, false); _commentBtn.Clicked += OnComment; _sidebar.Controls.Add(_commentBtn);
            _downloadBtn = new PillButton("⬇", "Save", Color.FromArgb(100, 220, 100), false); _downloadBtn.Clicked += OnDownload; _sidebar.Controls.Add(_downloadBtn);
            _muteBtn = new PillButton("🔊", "Sound", WHITE, false); _muteBtn.Clicked += OnMuteToggle; _sidebar.Controls.Add(_muteBtn);
            LayoutSidebar();
            this.Controls.Add(_sidebar);

            _bottomInfo = new Panel { Height = 130, Dock = DockStyle.Bottom, BackColor = Color.Transparent };
            _bottomInfo.Paint += (s, e) =>
            {
                var r = new Rectangle(0, 0, _bottomInfo.Width, _bottomInfo.Height);
                using var g = new LinearGradientBrush(r, Color.Transparent, Color.FromArgb(220, 0, 0, 0), LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(g, r);
            };
            _userLbl = MakeLabel(new Font("Segoe UI", 11f, FontStyle.Bold), WHITE, new Point(16, 14), true);
            _captionLbl = MakeLabel(new Font("Segoe UI", 9f), Color.FromArgb(210, 255, 255, 255), new Point(16, 36), false);
            _captionLbl.Size = new Size(300, 42);
            _tagLbl = MakeLabel(new Font("Segoe UI", 8.5f, FontStyle.Bold), GOLD, new Point(16, 84), true);
            _timeLbl = MakeLabel(new Font("Segoe UI", 7.5f), Color.FromArgb(140, 255, 255, 255), new Point(16, 108), true);
            _bottomInfo.Controls.Add(_userLbl);
            _bottomInfo.Controls.Add(_captionLbl);
            _bottomInfo.Controls.Add(_tagLbl);
            _bottomInfo.Controls.Add(_timeLbl);
            _bottomInfo.Resize += (s, e) => _captionLbl.Width = _bottomInfo.Width - 100;
            this.Controls.Add(_bottomInfo);

            _topBar = new Panel { Height = 52, Dock = DockStyle.Top, BackColor = Color.Transparent };
            _topBar.Paint += (s, e) =>
            {
                using var grad = new LinearGradientBrush(new Rectangle(0, 0, _topBar.Width, _topBar.Height),
                    Color.FromArgb(160, 0, 0, 0), Color.Transparent, LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(grad, 0, 0, _topBar.Width, _topBar.Height);
            };
            var closeBtn = MakeIconBtn("✕", 14, 8);
            closeBtn.Click += (s, e) => { _wmp.Stop(); OnClose?.Invoke(); };
            _topBar.Controls.Add(closeBtn);
            _indexLbl = MakeLabel(new Font("Segoe UI", 8.5f, FontStyle.Bold), Color.FromArgb(180, 255, 255, 255), new Point(0, 18), true);
            _topBar.Controls.Add(_indexLbl);
            this.Controls.Add(_topBar);

            _pauseIcon = new Label { Text = "⏸", Font = new Font("Segoe UI", 32f), ForeColor = Color.FromArgb(180, 255, 255, 255), BackColor = Color.Transparent, AutoSize = true, Visible = false };
            this.Controls.Add(_pauseIcon);

            _topBar.BringToFront(); _bottomInfo.BringToFront(); _sidebar.BringToFront(); _progressBg.BringToFront();

            _progressTimer = new System.Windows.Forms.Timer { Interval = 200 };
            _progressTimer.Tick += (s, e) =>
            {
                if (_seekDragging) return;
                double dur = _wmp.Duration, pos = _wmp.Position;
                if (dur > 0 && _progressBg.Width > 0)
                    _progressFill.Width = (int)(pos / dur * _progressBg.Width);
            };
            _progressTimer.Start();

            this.Resize += (s, e) =>
            {
                _wmp.Bounds = this.ClientRectangle;
                LayoutSidebar();
                if (_pauseIcon != null) _pauseIcon.Location = new Point((Width - _pauseIcon.Width) / 2, (Height - _pauseIcon.Height) / 2 - 40);
                if (_indexLbl != null) _indexLbl.Location = new Point(Width - _indexLbl.Width - 16, 18);
            };
        }

        private void LayoutSidebar()
        {
            int btnH = 68, gap = 10;
            int totalH = 4 * (btnH + gap);
            _sidebar.Size = new Size(76, totalH);
            _sidebar.Location = new Point(Width - 84, Math.Max(80, Height - totalH - 140));
            var btns = new[] { _likeBtn, _commentBtn, _downloadBtn, _muteBtn };
            for (int i = 0; i < btns.Length; i++)
            {
                if (btns[i] == null) continue;
                btns[i].Size = new Size(68, btnH);
                btns[i].Location = new Point(4, i * (btnH + gap));
                btns[i].BringToFront();
            }
        }

        private void LoadVideo(int index)
        {
            if (_posts == null || _posts.Count == 0) return;
            _index = Math.Max(0, Math.Min(index, _posts.Count - 1));
            _paused = false;
            var p = _posts[_index];
            _userLbl.Text = "  @" + p.Username;
            _captionLbl.Text = p.Caption ?? "";
            _tagLbl.Text = p.CryptoTag ?? "";
            _timeLbl.Text = TimeAgo(p.PostedAt);
            _indexLbl.Text = $"{_index + 1} / {_posts.Count}";
            _indexLbl.Location = new Point(Width - _indexLbl.Width - 16, 18);
            UpdateLikeBtn(p);
            _commentBtn.SetCount(p.Comments.Count.ToString());
            if (_pauseIcon != null) _pauseIcon.Visible = false;
            _wmp.Stop();
            _progressFill.Width = 0;
            if (!string.IsNullOrEmpty(p.VideoPath) && File.Exists(p.VideoPath))
                _wmp.Load(p.VideoPath);
        }

        private void Navigate(int dir)
        {
            int next = _index + dir;
            if (next < 0 || next >= _posts.Count) return;
            LoadVideo(next);
        }

        private void TogglePause()
        {
            _paused = !_paused;
            _wmp.Pause();
            if (_pauseIcon != null)
            {
                _pauseIcon.Text = _paused ? "⏸" : "▶";
                _pauseIcon.Location = new Point((Width - _pauseIcon.Width) / 2, (Height - _pauseIcon.Height) / 2 - 40);
                _pauseIcon.Visible = true;
                var t = new System.Windows.Forms.Timer { Interval = 800 };
                t.Tick += (s, e) => { t.Stop(); t.Dispose(); if (_pauseIcon != null) _pauseIcon.Visible = false; };
                t.Start();
            }
        }

        private void SeekTo(int x)
        {
            double dur = _wmp.Duration;
            if (dur <= 0 || _progressBg.Width <= 0) return;
            double ratio = Math.Max(0, Math.Min(1, (double)x / _progressBg.Width));
            _wmp.SetPosition(ratio * dur);
            _progressFill.Width = (int)(ratio * _progressBg.Width);
        }

        private void OnSwipeDown(object s, MouseEventArgs e) { _swiping = true; _swipeStartY = e.Y; }
        private void OnSwipeUp(object s, MouseEventArgs e)
        {
            if (!_swiping) return;
            _swiping = false;
            int delta = _swipeStartY - e.Y;
            if (Math.Abs(delta) >= SWIPE) Navigate(delta > 0 ? +1 : -1);
        }
        private void OnWheel(object s, MouseEventArgs e) { Navigate(e.Delta < 0 ? +1 : -1); }

        private void OnLike(object s, EventArgs e)
        {
            if (_posts == null || _index >= _posts.Count) return;
            var p = _posts[_index];
            bool liked = p.LikedBy.Contains(_userId);
            if (liked) { p.Likes = Math.Max(0, p.Likes - 1); p.LikedBy.Remove(_userId); }
            else { p.Likes++; p.LikedBy.Add(_userId); }
            VideoStore.UpdatePost(p);
            UpdateLikeBtn(p);
        }

        private void UpdateLikeBtn(VideoPost p)
        {
            bool liked = p.LikedBy.Contains(_userId);
            _likeBtn.SetActive(liked);
            _likeBtn.SetCount(p.Likes.ToString());
        }

        private void OnComment(object s, EventArgs e)
        {
            if (_posts == null || _index >= _posts.Count) return;
            ShowComments(_posts[_index]);
        }

        private void OnDownload(object s, EventArgs e)
        {
            if (_posts == null || _index >= _posts.Count) return;
            var p = _posts[_index];
            if (string.IsNullOrEmpty(p.VideoPath) || !File.Exists(p.VideoPath))
            { MessageBox.Show("Video file not found.", "Download", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using var dlg = new SaveFileDialog { Title = "Save Video", FileName = Path.GetFileName(p.VideoPath), Filter = "Video files|*.mp4;*.mov;*.avi;*.mkv;*.wmv|All files|*.*" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Copy(p.VideoPath, dlg.FileName, true);
                    p.Downloads++;
                    VideoStore.UpdatePost(p);
                    MessageBox.Show("Saved!", "Download", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void OnMuteToggle(object s, EventArgs e)
        {
            _muted = !_muted;
            _wmp.IsMuted = _muted;
            _muteBtn.SetIcon(_muted ? "🔇" : "🔊");
            _muteBtn.SetActive(_muted);
        }

        private void ShowComments(VideoPost post)
        {
            bool wasPlaying = _wmp.IsPlaying;
            if (wasPlaying) _wmp.Pause();

            var dlg = new Form
            {
                Text = "Comments",
                Size = new Size(440, 480),
                BackColor = Color.FromArgb(8, 8, 14),
                ForeColor = Color.FromArgb(220, 216, 200),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
            };
            dlg.Controls.Add(new Label { Text = $"💬  Comments ({post.Comments.Count})", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.Transparent, Location = new Point(14, 14), AutoSize = true });

            var list = new ListBox { Location = new Point(10, 46), Size = new Size(404, 300), BackColor = Color.FromArgb(12, 12, 22), ForeColor = Color.FromArgb(210, 210, 210), Font = new Font("Segoe UI", 9.5f), BorderStyle = BorderStyle.FixedSingle };
            void RefreshList()
            {
                list.Items.Clear();
                if (post.Comments.Count == 0) list.Items.Add("No comments yet. Be first!");
                else foreach (var c in post.Comments) list.Items.Add($"@{c.Username}:  {c.Text}");
            }
            RefreshList();
            dlg.Controls.Add(list);

            var input = new TextBox { Location = new Point(10, 356), Size = new Size(300, 30), BackColor = Color.FromArgb(18, 18, 30), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10f), PlaceholderText = "Write a comment…" };
            dlg.Controls.Add(input);

            var send = new Button { Text = "Post", Location = new Point(318, 356), Size = new Size(96, 30), BackColor = GOLD, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            send.FlatAppearance.BorderSize = 0;
            send.Click += (ss, ee) =>
            {
                string txt = input.Text.Trim();
                if (string.IsNullOrEmpty(txt)) return;
                post.Comments.Add(new VideoComment { UserId = _userId, Username = _username, Text = txt });
                VideoStore.UpdatePost(post);
                RefreshList();
                _commentBtn.SetCount(post.Comments.Count.ToString());
                input.Text = "";
            };
            dlg.Controls.Add(send);
            dlg.ShowDialog(this);
            if (wasPlaying) _wmp.Pause();
        }

        private Label MakeLabel(Font f, Color c, Point loc, bool autoSize)
            => new Label { Font = f, ForeColor = c, BackColor = Color.Transparent, AutoSize = autoSize, Location = loc };

        private Button MakeIconBtn(string text, int x, int y)
        {
            var b = new Button { Text = text, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(90, 0, 0, 0), FlatStyle = FlatStyle.Flat, Size = new Size(40, 40), Location = new Point(x, y), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void SafeInvoke(Action a) { if (IsDisposed) return; if (InvokeRequired) BeginInvoke(a); else a(); }

        private static string TimeAgo(DateTime dt)
        {
            var d = DateTime.UtcNow - dt;
            if (d.TotalMinutes < 1) return "just now";
            if (d.TotalHours < 1) return $"{(int)d.TotalMinutes}m ago";
            if (d.TotalDays < 1) return $"{(int)d.TotalHours}h ago";
            if (d.TotalDays < 7) return $"{(int)d.TotalDays}d ago";
            return dt.ToString("MMM d");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _progressTimer?.Stop(); _progressTimer?.Dispose(); _wmp?.Stop(); _wmp?.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  MY VIDEOS GRID
    // ═══════════════════════════════════════════════════════════════════════
    internal sealed class MyVideosGrid : Panel
    {
        private static readonly Color BG = Color.FromArgb(4, 4, 8);
        private static readonly Color GOLD = Color.FromArgb(255, 210, 60);
        private static readonly Color MUTED = Color.FromArgb(100, 96, 80);
        private static readonly Color RED = Color.FromArgb(220, 50, 60);
        private static readonly Color CARD = Color.FromArgb(14, 12, 22);

        private readonly string _userId;
        private readonly string _username;
        private FlowLayoutPanel _flow;
        private TikTokViewer _viewer;

        public MyVideosGrid(string userId, string username)
        {
            _userId = userId;
            _username = username;
            this.Dock = DockStyle.Fill;
            this.BackColor = BG;
            this.AutoScroll = true;

            _flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = BG,
                AutoScroll = true,
                Padding = new Padding(12),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
            };
            this.Controls.Add(_flow);
            Refresh();
        }

        public void Refresh()
        {
            _flow.SuspendLayout();
            _flow.Controls.Clear();

            var posts = VideoStore.LoadAll().Where(p => p.UserId == _userId).ToList();

            if (posts.Count == 0)
            {
                _flow.Controls.Add(new Label
                {
                    Text = "You haven't posted any videos yet.\nHit Upload to get started! 🎬",
                    Font = new Font("Segoe UI", 11f),
                    ForeColor = MUTED,
                    BackColor = Color.Transparent,
                    AutoSize = true,
                    Margin = new Padding(20),
                });
            }
            else
            {
                foreach (var post in posts)
                    _flow.Controls.Add(MakeCard(post, posts));
            }

            _flow.ResumeLayout();
        }

        private Panel MakeCard(VideoPost post, List<VideoPost> allMyPosts)
        {
            int cardW = 160, cardH = 200;

            var card = new Panel
            {
                Size = new Size(cardW, cardH),
                BackColor = CARD,
                Margin = new Padding(6),
                Cursor = Cursors.Hand,
            };
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(45, GOLD), 1f);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var thumb = new Panel { Location = Point.Empty, Size = new Size(cardW, 120), BackColor = Color.FromArgb(12, 10, 20), Cursor = Cursors.Hand };
            thumb.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var gr = new LinearGradientBrush(thumb.ClientRectangle,
                    Color.FromArgb(20, 18, 35), Color.FromArgb(8, 6, 16), LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(gr, thumb.ClientRectangle);
                using var fnt = new Font("Segoe UI", 28f);
                using var br = new SolidBrush(Color.FromArgb(60, GOLD));
                string icon = "🎬";
                var sz = e.Graphics.MeasureString(icon, fnt);
                e.Graphics.DrawString(icon, fnt, br, (thumb.Width - sz.Width) / 2f, (thumb.Height - sz.Height) / 2f);
            };
            thumb.Click += (s, e) => PlayVideo(post, allMyPosts);
            card.Controls.Add(thumb);

            var delBtn = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 7f, FontStyle.Bold),
                Size = new Size(22, 22),
                Location = new Point(cardW - 24, 2),
                BackColor = Color.FromArgb(180, 30, 10, 10),
                ForeColor = Color.FromArgb(220, 80, 80),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
            };
            delBtn.FlatAppearance.BorderSize = 0;
            delBtn.Click += (s, e) =>
            {
                var res = MessageBox.Show("Delete this video permanently?", "Delete Video",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res == DialogResult.Yes) { VideoStore.DeletePost(post.Id); Refresh(); }
            };
            card.Controls.Add(delBtn);
            delBtn.BringToFront();

            string capText = string.IsNullOrEmpty(post.Caption) ? "(no caption)" : post.Caption;
            if (capText.Length > 40) capText = capText.Substring(0, 37) + "…";
            var capLbl = new Label
            {
                Text = capText,
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Color.FromArgb(200, 200, 200),
                BackColor = Color.Transparent,
                Location = new Point(6, 124),
                Size = new Size(cardW - 12, 32),
                AutoEllipsis = true,
            };
            card.Controls.Add(capLbl);

            var dateLbl = new Label
            {
                Text = TimeAgo(post.PostedAt),
                Font = new Font("Segoe UI", 6.5f),
                ForeColor = MUTED,
                BackColor = Color.Transparent,
                Location = new Point(6, 158),
                AutoSize = true,
            };
            card.Controls.Add(dateLbl);

            var statsLbl = new Label
            {
                Text = $"♥ {post.Likes}   💬 {post.Comments.Count}",
                Font = new Font("Segoe UI", 7f),
                ForeColor = Color.FromArgb(120, GOLD),
                BackColor = Color.Transparent,
                Location = new Point(6, 174),
                AutoSize = true,
            };
            card.Controls.Add(statsLbl);

            return card;
        }

        private void PlayVideo(VideoPost post, List<VideoPost> allMyPosts)
        {
            if (_viewer != null) return;
            int startIdx = allMyPosts.IndexOf(post);
            _viewer = new TikTokViewer(allMyPosts, Math.Max(0, startIdx), _userId, _username)
            {
                Bounds = this.ClientRectangle,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            };
            _viewer.OnClose += () =>
            {
                this.Controls.Remove(_viewer);
                _viewer.Dispose();
                _viewer = null;
                Refresh();
            };
            this.Controls.Add(_viewer);
            _viewer.BringToFront();
            this.Resize += FitViewer;
        }

        private void FitViewer(object s, EventArgs e)
        {
            if (_viewer != null && !_viewer.IsDisposed)
                _viewer.Bounds = this.ClientRectangle;
        }

        private static string TimeAgo(DateTime dt)
        {
            var d = DateTime.UtcNow - dt;
            if (d.TotalMinutes < 1) return "just now";
            if (d.TotalHours < 1) return $"{(int)d.TotalMinutes}m ago";
            if (d.TotalDays < 1) return $"{(int)d.TotalHours}h ago";
            if (d.TotalDays < 7) return $"{(int)d.TotalDays}d ago";
            return dt.ToString("MMM d");
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  PILL BUTTON
    // ═══════════════════════════════════════════════════════════════════════
    internal sealed class PillButton : Panel
    {
        public event EventHandler Clicked;
        private readonly Label _icon, _count;
        private Color _color;
        private bool _active;

        public PillButton(string icon, string count, Color color, bool active)
        {
            _color = color;
            _active = active;
            this.BackColor = Color.Transparent;
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Hand;

            _icon = new Label { Text = icon, Font = new Font("Segoe UI", 18f), ForeColor = active ? color : Color.FromArgb(220, 220, 220), BackColor = Color.Transparent, AutoSize = true, TextAlign = ContentAlignment.MiddleCenter };
            _count = new Label { Text = count, Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = Color.FromArgb(180, 255, 255, 255), BackColor = Color.Transparent, AutoSize = true, TextAlign = ContentAlignment.MiddleCenter };

            this.Controls.Add(_icon);
            this.Controls.Add(_count);
            this.Resize += (s, e) => Layout2();
            this.Paint += OnPaint;
            this.Click += (s, e) => Clicked?.Invoke(this, e);
            _icon.Click += (s, e) => Clicked?.Invoke(this, e);
            _count.Click += (s, e) => Clicked?.Invoke(this, e);
            this.MouseEnter += (s, e) => this.BackColor = Color.FromArgb(30, 255, 255, 255);
            this.MouseLeave += (s, e) => this.BackColor = Color.Transparent;
        }

        private void Layout2()
        {
            int sz = Math.Min(Width - 8, 50), top = 4;
            int left = (Width - sz) / 2;
            _icon.Location = new Point(left + (sz - _icon.Width) / 2, top + (sz - _icon.Height) / 2);
            _count.Location = new Point((Width - _count.Width) / 2, top + sz + 2);
        }

        private void OnPaint(object s, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int sz = Math.Min(Width - 8, 50), x = (Width - sz) / 2, y = 4;
            using var br = new SolidBrush(_active ? Color.FromArgb(50, _color) : Color.FromArgb(60, 0, 0, 0));
            e.Graphics.FillEllipse(br, x, y, sz, sz);
            using var pen = new Pen(_active ? _color : Color.FromArgb(80, 255, 255, 255), _active ? 2f : 1f);
            e.Graphics.DrawEllipse(pen, x + 1, y + 1, sz - 2, sz - 2);
        }

        public void SetActive(bool a) { _active = a; _icon.ForeColor = a ? _color : Color.FromArgb(220, 220, 220); this.Invalidate(); }
        public void SetCount(string t) { _count.Text = t; Layout2(); }
        public void SetIcon(string i) { _icon.Text = i; Layout2(); }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  VIDEO FEED PANEL
    // ═══════════════════════════════════════════════════════════════════════
    public class VideoFeedPanel : Panel
    {
        private readonly string _userId;
        private readonly string _username;
        private string _displayName;

        private static readonly Color BG = Color.FromArgb(4, 4, 8);
        private static readonly Color GOLD = Color.FromArgb(255, 210, 60);
        private static readonly Color GOLD2 = Color.FromArgb(245, 208, 96);
        private static readonly Color TEXT = Color.FromArgb(220, 216, 200);
        private static readonly Color MUTED = Color.FromArgb(120, 116, 100);
        private static readonly Color ACCENT = Color.FromArgb(0, 207, 255);
        private static readonly Color RED = Color.FromArgb(255, 68, 85);

        private int _activeTab = 0;

        private Panel _tabBar;
        private Button _tabForYou, _tabMyVideos, _tabCrypto;
        private Button _uploadBtn;
        private Label _userLbl;

        private TikTokViewer _viewer;
        private MyVideosGrid _myGrid;
        private Panel _emptyState;

        public VideoFeedPanel(string userId, string username)
        {
            _userId = userId ?? "user";
            _username = username ?? "user";
            _displayName = _username;

            this.DoubleBuffered = true;
            this.BackColor = BG;

            try
            {
                string nf = Path.Combine(@"C:\ProgramData\OnyxLock", "feed_username.txt");
                if (File.Exists(nf)) _displayName = File.ReadAllText(nf).Trim();
            }
            catch { }

            BuildTabBar();
            SwitchTab(0);
        }

        private void BuildTabBar()
        {
            _tabBar = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(10, 8, 18) };
            _tabBar.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(35, GOLD), 1f);
                e.Graphics.DrawLine(pen, 0, _tabBar.Height - 1, _tabBar.Width, _tabBar.Height - 1);
            };

            _tabBar.Controls.Add(new Label { Text = "🎬  CRYPTO FEED", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.Transparent, Location = new Point(16, 15), AutoSize = true });

            _tabForYou = MakeTabBtn("For You");
            _tabForYou.Location = new Point(170, 8);
            _tabForYou.Click += (s, e) => SwitchTab(0);
            _tabBar.Controls.Add(_tabForYou);

            _tabMyVideos = MakeTabBtn("My Videos");
            _tabMyVideos.Location = new Point(262, 8);
            _tabMyVideos.Click += (s, e) => SwitchTab(1);
            _tabBar.Controls.Add(_tabMyVideos);

            _tabCrypto = MakeTabBtn("Crypto");
            _tabCrypto.Location = new Point(360, 8);
            _tabCrypto.Click += (s, e) => SwitchTab(2);
            _tabBar.Controls.Add(_tabCrypto);

            _userLbl = new Label { Text = "@" + _displayName, Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = ACCENT, BackColor = Color.Transparent, AutoSize = true };
            _tabBar.Controls.Add(_userLbl);

            var editBtn = new Button { Text = "✏", Font = new Font("Segoe UI", 8f), BackColor = Color.Transparent, ForeColor = MUTED, FlatStyle = FlatStyle.Flat, Size = new Size(22, 18), Cursor = Cursors.Hand };
            editBtn.FlatAppearance.BorderSize = 0;
            editBtn.Click += (s, e) =>
            {
                string n = Microsoft.VisualBasic.Interaction.InputBox("Enter display name:", "Edit Name", _displayName);
                if (!string.IsNullOrWhiteSpace(n))
                {
                    _displayName = n.Trim().Replace(" ", "_");
                    _userLbl.Text = "@" + _displayName;
                    try { File.WriteAllText(Path.Combine(@"C:\ProgramData\OnyxLock", "feed_username.txt"), _displayName); } catch { }
                }
            };
            _tabBar.Controls.Add(editBtn);

            _uploadBtn = new Button { Text = "＋  Upload", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), BackColor = GOLD, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Size = new Size(100, 30), Cursor = Cursors.Hand };
            _uploadBtn.FlatAppearance.BorderSize = 0;
            _uploadBtn.FlatAppearance.MouseOverBackColor = GOLD2;
            _uploadBtn.Click += OnUploadClicked;
            _tabBar.Controls.Add(_uploadBtn);

            _tabBar.Resize += (s, e) =>
            {
                _uploadBtn.Location = new Point(_tabBar.Width - 116, (_tabBar.Height - _uploadBtn.Height) / 2);
                _userLbl.Location = new Point(_tabBar.Width - 270, 20);
                editBtn.Location = new Point(_tabBar.Width - 270 + _userLbl.Width + 2, 18);
            };

            this.Controls.Add(_tabBar);
        }

        private Button MakeTabBtn(string text)
        {
            var b = new Button { Text = text, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = MUTED, BackColor = Color.Transparent, FlatStyle = FlatStyle.Flat, Size = new Size(90, 34), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void StyleTabs()
        {
            _tabForYou.ForeColor = _activeTab == 0 ? GOLD : MUTED;
            _tabMyVideos.ForeColor = _activeTab == 1 ? GOLD : MUTED;
            _tabCrypto.ForeColor = _activeTab == 2 ? GOLD : MUTED;
        }

        private void SwitchTab(int tab)
        {
            _activeTab = tab;
            StyleTabs();
            ClearContent();

            if (tab == 1)
            {
                _myGrid = new MyVideosGrid(_userId, _displayName ?? _username)
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                    Location = new Point(0, _tabBar.Height),
                    Size = new Size(ClientSize.Width, ClientSize.Height - _tabBar.Height),
                };
                this.Controls.Add(_myGrid);
                _myGrid.BringToFront();
                this.Resize += FitGrid;
            }
            else
            {
                var posts = tab == 2
                    ? VideoStore.LoadAll().Where(p => !string.IsNullOrEmpty(p.CryptoTag)).ToList()
                    : VideoStore.LoadAll().OrderByDescending(p => p.PostedAt).ToList();

                if (posts.Count == 0) { ShowEmpty(); return; }
                HideEmpty();

                _viewer = new TikTokViewer(posts, 0, _userId, _displayName ?? _username)
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                    Location = new Point(0, _tabBar.Height),
                    Size = new Size(ClientSize.Width, ClientSize.Height - _tabBar.Height),
                };
                _viewer.OnClose += () => SwitchTab(_activeTab);
                this.Controls.Add(_viewer);
                _viewer.BringToFront();
                this.Resize += FitViewer;
            }
        }

        private void ClearContent()
        {
            this.Resize -= FitViewer;
            this.Resize -= FitGrid;
            HideEmpty();
            if (_viewer != null) { this.Controls.Remove(_viewer); _viewer.Dispose(); _viewer = null; }
            if (_myGrid != null) { this.Controls.Remove(_myGrid); _myGrid.Dispose(); _myGrid = null; }
        }

        private void FitViewer(object s, EventArgs e)
        {
            if (_viewer != null && !_viewer.IsDisposed)
                _viewer.Bounds = new Rectangle(0, _tabBar.Height, ClientSize.Width, ClientSize.Height - _tabBar.Height);
        }

        private void FitGrid(object s, EventArgs e)
        {
            if (_myGrid != null && !_myGrid.IsDisposed)
                _myGrid.Bounds = new Rectangle(0, _tabBar.Height, ClientSize.Width, ClientSize.Height - _tabBar.Height);
        }

        private void ShowEmpty()
        {
            if (_emptyState != null) return;
            _emptyState = new Panel { Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Location = new Point(0, _tabBar.Height), BackColor = BG };
            _emptyState.Paint += (s, e) =>
            {
                string msg = _activeTab == 2
                    ? "No crypto videos yet.\nUpload one with crypto keywords! 🪙"
                    : "No videos yet.\nUpload the first one! 🎬";
                using var f = new Font("Segoe UI", 13f);
                using var b = new SolidBrush(MUTED);
                var sz = e.Graphics.MeasureString(msg, f);
                e.Graphics.DrawString(msg, f, b, (_emptyState.Width - sz.Width) / 2, (_emptyState.Height - sz.Height) / 2);
            };
            this.Controls.Add(_emptyState);
        }

        private void HideEmpty()
        {
            if (_emptyState != null) { this.Controls.Remove(_emptyState); _emptyState.Dispose(); _emptyState = null; }
        }

        private string ShowFirstTimeKeySetup()
        {
            var dlg = new Form
            {
                Text = "One-Time Setup",
                Size = new Size(480, 230),
                BackColor = Color.FromArgb(10, 8, 18),
                ForeColor = Color.FromArgb(220, 216, 200),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
            };

            dlg.Controls.Add(new Label { Text = "🔑  Enter your Groq API Key to enable AI moderation:", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.Transparent, Location = new Point(16, 18), AutoSize = true });
            dlg.Controls.Add(new Label { Text = "Groq is FREE — no payment needed. Saved locally, entered once.", Font = new Font("Segoe UI", 7.5f), ForeColor = MUTED, BackColor = Color.Transparent, Location = new Point(16, 44), AutoSize = true });
            dlg.Controls.Add(new Label { Text = "Get your free key at: console.groq.com  →  API Keys  →  Create API Key", Font = new Font("Segoe UI", 7.5f), ForeColor = MUTED, BackColor = Color.Transparent, Location = new Point(16, 60), AutoSize = true });

            var box = new TextBox { Location = new Point(16, 84), Size = new Size(432, 28), BackColor = Color.FromArgb(14, 12, 24), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9.5f), PasswordChar = '●', PlaceholderText = "sk-..." };
            dlg.Controls.Add(box);

            var showBtn = new Button { Text = "👁", Location = new Point(452, 84), Size = new Size(10, 28), BackColor = Color.Transparent, ForeColor = MUTED, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            showBtn.FlatAppearance.BorderSize = 0;
            bool showing = false;
            showBtn.Click += (s, e) => { showing = !showing; box.PasswordChar = showing ? '\0' : '●'; };
            dlg.Controls.Add(showBtn);

            var ok = new Button { Text = "Save & Continue", Location = new Point(16, 130), Size = new Size(150, 34), BackColor = GOLD, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Cursor = Cursors.Hand };
            ok.FlatAppearance.BorderSize = 0;
            dlg.Controls.Add(ok);
            dlg.AcceptButton = ok;

            var skip = new Button { Text = "Cancel", Location = new Point(174, 130), Size = new Size(88, 34), BackColor = Color.FromArgb(14, 12, 26), ForeColor = MUTED, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel, Cursor = Cursors.Hand };
            skip.FlatAppearance.BorderColor = Color.FromArgb(40, MUTED);
            skip.FlatAppearance.BorderSize = 1;
            dlg.Controls.Add(skip);

            return dlg.ShowDialog() == DialogResult.OK ? box.Text.Trim() : "";
        }

        // ══════════════════════════════════════════════════════════════════
        //  UPLOAD — TWO-STAGE AI CHECK:
        //    Stage 1 → caption text  (Groq llama-3.3-70b-versatile, fast)
        //    Stage 2 → video frames  (Groq llama-3.2-11b-vision, needs ffmpeg)
        // ══════════════════════════════════════════════════════════════════
        private async void OnUploadClicked(object sender, EventArgs e)
        {
            // Load key silently. First time only, show the one-time setup dialog.
            string apiKey = ApiKeyStore.Load();
            if (string.IsNullOrEmpty(apiKey))
            {
                apiKey = ShowFirstTimeKeySetup();
                if (string.IsNullOrEmpty(apiKey)) return;
                ApiKeyStore.Save(apiKey);
            }

            // ── Build upload overlay ──────────────────────────────────────
            var overlay = new Panel { Bounds = this.ClientRectangle, BackColor = Color.FromArgb(210, 0, 0, 8) };
            this.Controls.Add(overlay); overlay.BringToFront();
            overlay.Resize += (ss, ee) => overlay.Bounds = this.ClientRectangle;

            int cw = Math.Min(500, this.Width - 40), ch = 380;
            var card = new Panel { Size = new Size(cw, ch), BackColor = Color.FromArgb(16, 12, 26) };
            card.Paint += (ss, ee) =>
            {
                ee.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(70, GOLD), 1.5f);
                using var pen2 = new Pen(GOLD, 2.5f);
                ee.Graphics.DrawRectangle(pen, 1, 1, card.Width - 2, card.Height - 2);
                ee.Graphics.DrawLine(pen2, 1, 1, card.Width - 1, 1);
            };

            Action centre = () => card.Location = new Point(
                Math.Max(0, (overlay.Width - cw) / 2),
                Math.Max(0, (overlay.Height - ch) / 2));
            overlay.Resize += (ss, ee) => centre();
            overlay.Controls.Add(card);
            centre();

            // Title
            card.Controls.Add(new Label
            {
                Text = "🎬  Upload Video",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = GOLD,
                BackColor = Color.Transparent,
                Location = new Point(18, 16),
                AutoSize = true
            });
            // Subtitle — now mentions TWO AI checks
            card.Controls.Add(new Label
            {
                Text = "🤖  AI checks caption AND video frames before posting",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, GOLD),
                BackColor = Color.Transparent,
                Location = new Point(18, 44),
                AutoSize = true
            });

            // File picker row
            string chosenPath = null;
            var pathLbl = new Label
            {
                Text = "No file selected",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = MUTED,
                BackColor = Color.Transparent,
                Location = new Point(18, 82),
                Size = new Size(cw - 140, 18)
            };
            card.Controls.Add(pathLbl);

            var browseBtn = new Button
            {
                Text = "Browse…",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(28, 20, 4),
                ForeColor = GOLD,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 28),
                Location = new Point(cw - 118, 76),
                Cursor = Cursors.Hand
            };
            browseBtn.FlatAppearance.BorderColor = Color.FromArgb(60, GOLD);
            browseBtn.FlatAppearance.BorderSize = 1;
            browseBtn.Click += (ss, ee) =>
            {
                using var dlg = new OpenFileDialog
                {
                    Title = "Select Video",
                    Filter = "Video files|*.mp4;*.mov;*.avi;*.mkv;*.wmv;*.webm|All files|*.*"
                };
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    chosenPath = dlg.FileName;
                    string n = Path.GetFileName(chosenPath);
                    pathLbl.Text = n.Length > 38 ? n.Substring(0, 35) + "…" : n;
                    pathLbl.ForeColor = TEXT;
                }
            };
            card.Controls.Add(browseBtn);

            // Caption
            card.Controls.Add(new Label
            {
                Text = "Caption (required — describe your crypto/trading content):",
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = MUTED,
                BackColor = Color.Transparent,
                Location = new Point(18, 116),
                AutoSize = true
            });
            var capBox = new TextBox
            {
                Location = new Point(18, 134),
                Size = new Size(cw - 36, 48),
                Multiline = true,
                BackColor = Color.FromArgb(10, 10, 20),
                ForeColor = TEXT,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f)
            };
            card.Controls.Add(capBox);

            // ffmpeg hint label (shown only when vision check runs)
            var ffmpegHintLbl = new Label
            {
                Location = new Point(18, 190),
                Size = new Size(cw - 36, 16),
                Font = new Font("Segoe UI", 6.8f, FontStyle.Italic),
                ForeColor = Color.FromArgb(80, GOLD),
                BackColor = Color.Transparent,
                Text = "💡 For frame analysis: place ffmpeg.exe in C:\\ProgramData\\OnyxLock\\",
                Visible = false
            };
            card.Controls.Add(ffmpegHintLbl);

            // Status label
            var statusLbl = new Label
            {
                Location = new Point(18, 208),
                Size = new Size(cw - 36, 72),
                Font = new Font("Segoe UI", 8f),
                ForeColor = RED,
                BackColor = Color.Transparent,
                Visible = false
            };
            card.Controls.Add(statusLbl);

            // Transcript/caption preview
            var transcriptLbl = new Label
            {
                Location = new Point(18, 192),
                Size = new Size(cw - 36, 18),
                Font = new Font("Segoe UI", 7.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 200, 255),
                BackColor = Color.Transparent,
                Visible = false
            };
            card.Controls.Add(transcriptLbl);

            // Buttons row
            var postBtn = new Button
            {
                Text = "🚀  Analyse & Post",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                BackColor = GOLD,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(160, 34),
                Location = new Point(18, 278),
                Cursor = Cursors.Hand
            };
            postBtn.FlatAppearance.BorderSize = 0;
            postBtn.FlatAppearance.MouseOverBackColor = GOLD2;

            var cancelBtn = new Button
            {
                Text = "Cancel",
                Font = new Font("Segoe UI", 9f),
                BackColor = Color.FromArgb(16, 12, 26),
                ForeColor = MUTED,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(88, 34),
                Location = new Point(186, 278),
                Cursor = Cursors.Hand
            };
            cancelBtn.FlatAppearance.BorderColor = Color.FromArgb(40, MUTED);
            cancelBtn.FlatAppearance.BorderSize = 1;
            cancelBtn.Click += (ss, ee) => { this.Controls.Remove(overlay); overlay.Dispose(); };

            postBtn.Click += async (ss, ee) =>
            {
                // ── Guard: file + caption required ───────────────────────
                if (string.IsNullOrEmpty(chosenPath))
                {
                    statusLbl.ForeColor = RED;
                    statusLbl.Text = "Please select a video file first.";
                    statusLbl.Visible = true;
                    return;
                }

                string cap = capBox.Text.Trim();
                if (string.IsNullOrEmpty(cap))
                {
                    statusLbl.ForeColor = RED;
                    statusLbl.Text = "Please add a caption describing your video content.";
                    statusLbl.Visible = true;
                    return;
                }

                postBtn.Enabled = false;
                browseBtn.Enabled = false;
                cancelBtn.Enabled = false;
                transcriptLbl.Visible = false;
                ffmpegHintLbl.Visible = false;

                statusLbl.ForeColor = Color.FromArgb(200, 200, 60);
                statusLbl.Visible = true;

                try
                {
                    // ════════════════════════════════════════════════════
                    //  STAGE 1 — Caption text check  (fast, always runs)
                    // ════════════════════════════════════════════════════
                    statusLbl.Text = "🔍  Stage 1/2 — Checking caption text…";

                    string description = cap + " " + Path.GetFileNameWithoutExtension(chosenPath);

                    transcriptLbl.Text = "📝 \"" + (cap.Length > 100 ? cap.Substring(0, 97) + "…" : cap) + "\"";
                    transcriptLbl.Visible = true;

                    var (captionOk, captionReason) = await AiService.IsCryptoRelatedAsync(description, apiKey);

                    if (!captionOk)
                    {
                        // Caption already says it's not crypto — block early
                        statusLbl.ForeColor = RED;
                        statusLbl.Text =
                            $"❌  Stage 1 failed — caption check:\n{captionReason}\n\n" +
                            "Only crypto or trading videos can be posted here.";
                        postBtn.Enabled = true;
                        browseBtn.Enabled = true;
                        cancelBtn.Enabled = true;
                        return;
                    }

                    // ════════════════════════════════════════════════════
                    //  STAGE 2 — Video frame vision check
                    //  Requires ffmpeg.exe in C:\ProgramData\OnyxLock\
                    // ════════════════════════════════════════════════════
                    statusLbl.ForeColor = Color.FromArgb(200, 200, 60);
                    statusLbl.Text = "🎞️  Stage 2/2 — Extracting frames & analysing video…\n(3 frames at 1s / 3s / 6s)";

                    var (visionOk, visionReason, usedVision) =
                        await AiService.AnalyseVideoFramesAsync(chosenPath, cap, apiKey);

                    if (!usedVision)
                    {
                        // ffmpeg not found — show hint and fall through on caption pass only
                        ffmpegHintLbl.Visible = true;
                        statusLbl.ForeColor = Color.FromArgb(200, 180, 60);
                        statusLbl.Text =
                            "⚠️  Frame analysis skipped (ffmpeg not found).\n" +
                            "Caption check passed — posting on caption basis only.";
                        // Small pause so user can read the warning
                        await Task.Delay(1800);
                    }
                    else if (!visionOk)
                    {
                        // Vision says frames are NOT crypto/trading content — block it
                        statusLbl.ForeColor = RED;
                        statusLbl.Text =
                            $"❌  Stage 2 failed — video frame check:\n{visionReason}\n\n" +
                            "The video itself doesn't appear to show trading/crypto content.";
                        postBtn.Enabled = true;
                        browseBtn.Enabled = true;
                        cancelBtn.Enabled = true;
                        return;
                    }
                    else
                    {
                        // Both checks passed
                        statusLbl.ForeColor = Color.FromArgb(80, 220, 80);
                        statusLbl.Text = $"✅  Both checks passed!\n{visionReason}";
                        await Task.Delay(800);
                    }

                    // ════════════════════════════════════════════════════
                    //  STAGE 3 — Copy file and save post
                    // ════════════════════════════════════════════════════
                    statusLbl.ForeColor = Color.FromArgb(80, 220, 80);
                    statusLbl.Text = "💾  Saving video…";

                    string vdir = Path.Combine(@"C:\ProgramData\OnyxLock", "video_feed", "videos");
                    Directory.CreateDirectory(vdir);
                    string dest = Path.Combine(vdir,
                        Guid.NewGuid().ToString("N") + Path.GetExtension(chosenPath));
                    File.Copy(chosenPath, dest, true);

                    // Extract hashtags from caption
                    string autoTags = string.Join(" ",
                        cap.Split(' ')
                           .Where(w => w.StartsWith("#"))
                           .Distinct()
                           .Take(5));

                    // Mark the post as vision-verified if vision ran
                    string verifiedTag = usedVision ? "#vision-verified" : "#caption-only";
                    string finalTags = (autoTags + " " + verifiedTag).Trim();

                    VideoStore.AddPost(new VideoPost
                    {
                        UserId = _userId,
                        Username = _displayName ?? _username,
                        Caption = cap,
                        VideoPath = dest,
                        CryptoTag = finalTags,
                        Transcript = cap,
                        PostedAt = DateTime.UtcNow,
                    });

                    this.Controls.Remove(overlay);
                    overlay.Dispose();
                    SwitchTab(_activeTab);
                }
                catch (Exception ex)
                {
                    statusLbl.ForeColor = RED;
                    statusLbl.Text = "⚠️  Error: " + ex.Message;
                    postBtn.Enabled = true;
                    browseBtn.Enabled = true;
                    cancelBtn.Enabled = true;
                }
            };

            card.Controls.Add(postBtn);
            card.Controls.Add(cancelBtn);
        }
    }
}