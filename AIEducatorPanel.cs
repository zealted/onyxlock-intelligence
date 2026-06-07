using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace SecureLockApp
{
    // ===============================================================
    //  CHAT PERSISTENCE MODELS
    //  (Named ZealChatMsg / ZealChatSession to avoid collision
    //   with AIEducator.cs's internal ChatMessage class)
    // ===============================================================

    public class ZealChatMsg
    {
        public string Sender { get; set; }
        public string MsgText { get; set; }   // NOT named "Text" — avoids Control.Text ambiguity
        public string ColorHex { get; set; }
        public DateTime Time { get; set; }
    }

    public class ZealChatSession
    {
        public string Id { get; set; }
        public DateTime Date { get; set; }
        public string Title { get; set; }
        public List<ZealChatMsg> Messages { get; set; } = new List<ZealChatMsg>();
    }

    // ===============================================================
    //  CHAT HISTORY STORE  (30-day rolling, disk-backed)
    // ===============================================================

    public static class ZealChatStore
    {
        private static readonly string ChatDir =
            Path.Combine(@"C:\ProgramData\OnyxLock", "zeal_chats");

        static ZealChatStore()
        {
            try { Directory.CreateDirectory(ChatDir); } catch { }
        }

        public static List<ZealChatSession> LoadAll()
        {
            var cutoff = DateTime.Today.AddDays(-30);
            var list = new List<ZealChatSession>();
            try
            {
                foreach (var file in Directory.GetFiles(ChatDir, "*.json"))
                {
                    try
                    {
                        var session = JsonConvert.DeserializeObject<ZealChatSession>(File.ReadAllText(file));
                        if (session != null && session.Date.Date >= cutoff)
                            list.Add(session);
                        else
                            File.Delete(file);
                    }
                    catch { }
                }
            }
            catch { }
            return list.OrderByDescending(s => s.Date).ToList();
        }

        public static void Save(ZealChatSession session)
        {
            try
            {
                File.WriteAllText(
                    Path.Combine(ChatDir, session.Id + ".json"),
                    JsonConvert.SerializeObject(session, Formatting.Indented));
            }
            catch { }
        }

        public static void Delete(string id)
        {
            try
            {
                var path = Path.Combine(ChatDir, id + ".json");
                if (File.Exists(path)) File.Delete(path);
            }
            catch { }
        }

        public static void Prune()
        {
            var cutoff = DateTime.Today.AddDays(-30);
            try
            {
                foreach (var file in Directory.GetFiles(ChatDir, "*.json"))
                {
                    try
                    {
                        var s = JsonConvert.DeserializeObject<ZealChatSession>(File.ReadAllText(file));
                        if (s == null || s.Date.Date < cutoff) File.Delete(file);
                    }
                    catch { File.Delete(file); }
                }
            }
            catch { }
        }
    }

    // ===============================================================
    //  AI EDUCATOR PANEL  (with persistent sidebar history)
    // ===============================================================

    public class AIEducatorPanel : Panel
    {
        private readonly AIEducator _ai = new AIEducator();
        private ZealChatSession _currentSession;

        private Panel _headerPanel;
        private Label _titleLabel;
        private Label _statusLabel;
        private RichTextBox _chatBox;
        private TextBox _inputBox;
        private Button _sendBtn;
        private Button _clearBtn;
        private Button _newChatBtn;
        private Panel _inputPanel;
        private Panel _bottomBar;
        private Panel _sidebar;
        private FlowLayoutPanel _historyFlow;

        private static readonly Color BG = Color.FromArgb(4, 9, 10);
        private static readonly Color PANEL = Color.FromArgb(8, 15, 16);
        private static readonly Color SIDEBAR = Color.FromArgb(6, 11, 13);
        private static readonly Color BORDER = Color.FromArgb(15, 42, 46);
        private static readonly Color GREEN = Color.FromArgb(0, 255, 136);
        private static readonly Color BLUE = Color.FromArgb(0, 207, 255);
        private static readonly Color AMBER = Color.FromArgb(255, 187, 0);
        private static readonly Color TEXT = Color.FromArgb(144, 232, 248);
        private static readonly Color TEXT_DIM = Color.FromArgb(58, 106, 120);
        private static readonly Color USER_CLR = Color.FromArgb(0, 207, 255);
        private static readonly Color AI_CLR = Color.FromArgb(0, 255, 136);
        private static readonly Color ERR_CLR = Color.FromArgb(255, 68, 85);
        private static readonly Color SEL_BG = Color.FromArgb(12, 28, 32);

        private static readonly Font FONT_MONO = new Font("Courier New", 9f, FontStyle.Regular);
        private static readonly Font FONT_TITLE = new Font("Courier New", 11f, FontStyle.Bold);
        private static readonly Font FONT_LABEL = new Font("Courier New", 8f, FontStyle.Regular);
        private static readonly Font FONT_SIDE = new Font("Segoe UI", 8f, FontStyle.Regular);
        private static readonly Font FONT_SIDE_B = new Font("Segoe UI", 8f, FontStyle.Bold);

        private const int SIDEBAR_W = 200;

        // ── CONSTRUCTOR ─────────────────────────────────────────
        public AIEducatorPanel()
        {
            ZealChatStore.Prune();
            BuildUI();
            StartNewSession();
            _ai.Train("lock c app security system",
                "Lock #C is an advanced security lock system with a built-in AI Educator named ZEAL. " +
                "It provides access control, security education, and real-time AI assistance.");
            RefreshSidebar();
        }

        // ── BUILD UI ────────────────────────────────────────────
        private void BuildUI()
        {
            this.Size = new Size(740, 640);
            this.BackColor = BG;
            this.BorderStyle = BorderStyle.None;

            // SIDEBAR
            _sidebar = new Panel { Dock = DockStyle.Right, Width = SIDEBAR_W, BackColor = SIDEBAR };
            _sidebar.Paint += (s, e) =>
            {
                using (var p = new Pen(BORDER, 1))
                    e.Graphics.DrawLine(p, 0, 0, 0, _sidebar.Height);
            };

            var sideHeader = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = PANEL };
            sideHeader.Controls.Add(new Label
            {
                Text = "CHAT HISTORY",
                Font = FONT_SIDE_B,
                ForeColor = TEXT_DIM,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });
            sideHeader.Paint += (s, e) =>
            {
                using (var p = new Pen(BORDER, 1))
                    e.Graphics.DrawLine(p, 0, sideHeader.Height - 1, sideHeader.Width, sideHeader.Height - 1);
            };

            var sideScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = SIDEBAR };
            _historyFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                Width = SIDEBAR_W - 2,
                BackColor = SIDEBAR
            };
            sideScroll.Controls.Add(_historyFlow);
            _sidebar.Controls.Add(sideScroll);
            _sidebar.Controls.Add(sideHeader);

            // HEADER
            _headerPanel = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = PANEL };
            _titleLabel = new Label
            {
                Text = "◈  ZEAL — AI EDUCATOR  ◈",
                Font = FONT_TITLE,
                ForeColor = BLUE,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _statusLabel = new Label
            {
                Text = "● ONLINE  |  GEMINI 2.0 FLASH  |  LOCK #C v1.0",
                Font = FONT_LABEL,
                ForeColor = TEXT_DIM,
                AutoSize = false,
                Height = 16,
                Dock = DockStyle.Bottom,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _headerPanel.Controls.Add(_titleLabel);
            _headerPanel.Controls.Add(_statusLabel);

            // CHAT BOX
            _chatBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = BG,
                ForeColor = TEXT,
                Font = FONT_MONO,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                Padding = new Padding(10)
            };

            // INPUT PANEL
            _inputPanel = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = PANEL, Padding = new Padding(6) };
            _inputBox = new TextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(10, 20, 22),
                ForeColor = Color.FromArgb(80, 140, 100),
                Font = FONT_MONO,
                BorderStyle = BorderStyle.None,
                Text = "Ask ZEAL anything..."
            };
            _inputBox.GotFocus += (s, e) =>
            {
                if (_inputBox.Text == "Ask ZEAL anything...")
                { _inputBox.Text = ""; _inputBox.ForeColor = TEXT; }
            };
            _inputBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrEmpty(_inputBox.Text))
                { _inputBox.Text = "Ask ZEAL anything..."; _inputBox.ForeColor = Color.FromArgb(80, 140, 100); }
            };
            _inputBox.KeyDown += InputBox_KeyDown;
            _inputBox.Click += (s, e) => { var f = FindForm(); if (f != null) f.KeyPreview = false; };
            _inputBox.LostFocus += (s2, e2) => { var f = FindForm(); if (f != null) f.KeyPreview = true; };

            _sendBtn = new Button
            {
                Text = "SEND",
                Dock = DockStyle.Right,
                Width = 70,
                BackColor = GREEN,
                ForeColor = BG,
                Font = new Font("Courier New", 8f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _sendBtn.FlatAppearance.BorderSize = 0;
            _sendBtn.Click += SendBtn_Click;
            _inputPanel.Controls.Add(_inputBox);
            _inputPanel.Controls.Add(_sendBtn);

            // BOTTOM BAR
            _bottomBar = new Panel { Dock = DockStyle.Bottom, Height = 32, BackColor = Color.FromArgb(6, 12, 14) };
            _clearBtn = new Button
            {
                Text = "CLEAR CHAT",
                Dock = DockStyle.Left,
                Width = 110,
                BackColor = Color.FromArgb(12, 24, 28),
                ForeColor = TEXT_DIM,
                Font = FONT_LABEL,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _clearBtn.FlatAppearance.BorderColor = BORDER;
            _clearBtn.Click += (s, e) => ClearChat();

            _newChatBtn = new Button
            {
                Text = "+ NEW CHAT",
                Dock = DockStyle.Right,
                Width = 110,
                BackColor = Color.FromArgb(12, 24, 28),
                ForeColor = GREEN,
                Font = FONT_LABEL,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _newChatBtn.FlatAppearance.BorderColor = BORDER;
            _newChatBtn.Click += (s, e) => { SaveCurrentSession(); StartNewSession(); RefreshSidebar(); };
            _bottomBar.Controls.Add(_clearBtn);
            _bottomBar.Controls.Add(_newChatBtn);

            this.Controls.Add(_chatBox);
            this.Controls.Add(_inputPanel);
            this.Controls.Add(_bottomBar);
            this.Controls.Add(_headerPanel);
            this.Controls.Add(_sidebar);
        }

        // ── SESSION MANAGEMENT ──────────────────────────────────
        private void StartNewSession()
        {
            _currentSession = new ZealChatSession
            {
                Id = DateTime.Now.ToString("yyyyMMdd_HHmmss"),
                Date = DateTime.Now,
                Title = "New Chat"
            };
            _chatBox.Clear();
            _ai.ClearHistory();
            WelcomeMessage();
        }

        private void LoadSession(ZealChatSession session)
        {
            SaveCurrentSession();
            _currentSession = session;
            _chatBox.Clear();
            _ai.ClearHistory();
            foreach (var msg in session.Messages)
                AppendMessageRaw(msg.Sender, msg.MsgText, ColorFromHex(msg.ColorHex, TEXT), msg.Time, save: false);
        }

        private void SaveCurrentSession()
        {
            if (_currentSession == null || _currentSession.Messages.Count == 0) return;
            ZealChatStore.Save(_currentSession);
        }

        // ── SIDEBAR ─────────────────────────────────────────────
        private void RefreshSidebar()
        {
            if (_historyFlow.InvokeRequired) { _historyFlow.Invoke(new Action(RefreshSidebar)); return; }
            _historyFlow.Controls.Clear();

            var sessions = ZealChatStore.LoadAll();
            if (sessions.Count == 0)
            {
                _historyFlow.Controls.Add(new Label
                {
                    Text = "No saved chats yet.",
                    Font = FONT_SIDE,
                    ForeColor = TEXT_DIM,
                    AutoSize = false,
                    Width = SIDEBAR_W - 4,
                    Height = 40,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    Padding = new Padding(4)
                });
                return;
            }

            string lastGroup = null;
            foreach (var s in sessions)
            {
                string group = DateGroupLabel(s.Date);
                if (group != lastGroup)
                {
                    lastGroup = group;
                    _historyFlow.Controls.Add(new Label
                    {
                        Text = group,
                        Font = FONT_SIDE_B,
                        ForeColor = AMBER,
                        AutoSize = false,
                        Width = SIDEBAR_W - 4,
                        Height = 22,
                        Padding = new Padding(6, 4, 0, 0),
                        BackColor = Color.Transparent
                    });
                }
                _historyFlow.Controls.Add(MakeSidebarEntry(s));
            }
        }

        private Panel MakeSidebarEntry(ZealChatSession session)
        {
            bool isActive = _currentSession != null && session.Id == _currentSession.Id;
            var row = new Panel
            {
                Width = SIDEBAR_W - 4,
                Height = 48,
                BackColor = isActive ? SEL_BG : SIDEBAR,
                Cursor = Cursors.Hand,
                Margin = new Padding(0)
            };
            row.Paint += (s, e) =>
            {
                using (var p = new Pen(BORDER, 1))
                    e.Graphics.DrawLine(p, 0, row.Height - 1, row.Width, row.Height - 1);
                if (isActive)
                    using (var p = new Pen(BLUE, 2))
                        e.Graphics.DrawLine(p, 0, 0, 0, row.Height);
            };

            var titleLbl = new Label
            {
                Text = TruncateTitle(session.Title, 22),
                Font = FONT_SIDE_B,
                ForeColor = isActive ? BLUE : TEXT,
                AutoSize = false,
                Left = 8,
                Top = 6,
                Width = SIDEBAR_W - 36,
                Height = 18,
                BackColor = Color.Transparent
            };
            var dateLbl = new Label
            {
                Text = session.Date.ToString("HH:mm"),
                Font = FONT_SIDE,
                ForeColor = TEXT_DIM,
                AutoSize = false,
                Left = 8,
                Top = 26,
                Width = SIDEBAR_W - 36,
                Height = 14,
                BackColor = Color.Transparent
            };
            var delLbl = new Label
            {
                Text = "×",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = ERR_CLR,
                AutoSize = false,
                Width = 22,
                Height = 22,
                Left = SIDEBAR_W - 30,
                Top = 13,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Visible = false
            };
            delLbl.Click += (s, e) =>
            {
                ZealChatStore.Delete(session.Id);
                if (_currentSession != null && _currentSession.Id == session.Id) StartNewSession();
                RefreshSidebar();
            };

            Action onEnter = () => { delLbl.Visible = true; row.BackColor = SEL_BG; };
            Action onLeave = () => { delLbl.Visible = false; row.BackColor = isActive ? SEL_BG : SIDEBAR; };
            Action onClick = () => LoadSession(session);

            row.MouseEnter += (s, e) => onEnter();
            row.MouseLeave += (s, e) => onLeave();
            row.Click += (s, e) => onClick();
            titleLbl.MouseEnter += (s, e) => onEnter();
            titleLbl.MouseLeave += (s, e) => onLeave();
            titleLbl.Click += (s, e) => onClick();
            dateLbl.MouseEnter += (s, e) => onEnter();
            dateLbl.MouseLeave += (s, e) => onLeave();
            dateLbl.Click += (s, e) => onClick();

            row.Controls.Add(titleLbl);
            row.Controls.Add(dateLbl);
            row.Controls.Add(delLbl);
            return row;
        }

        private static string DateGroupLabel(DateTime d)
        {
            var today = DateTime.Today;
            if (d.Date == today) return "Today";
            if (d.Date == today.AddDays(-1)) return "Yesterday";
            if (d.Date >= today.AddDays(-7)) return "This Week";
            return d.ToString("dd MMM yyyy");
        }

        private static string TruncateTitle(string s, int max) =>
            s != null && s.Length > max ? s.Substring(0, max - 1) + "\u2026" : s ?? "";

        // ── SEND MESSAGE ────────────────────────────────────────
        private async void SendBtn_Click(object sender, EventArgs e) => await SendMessage();
        private async void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift) { e.SuppressKeyPress = true; await SendMessage(); }
        }

        private async Task SendMessage()
        {
            var text = _inputBox.Text.Trim();
            if (string.IsNullOrEmpty(text) || text == "Ask ZEAL anything...") return;
            _inputBox.Clear();
            _sendBtn.Enabled = false;
            _sendBtn.Text = "...";

            if (_currentSession.Messages.Count(m => m.Sender == "YOU") == 0)
                _currentSession.Title = TruncateTitle(text, 40);

            AppendMessage("YOU", text, USER_CLR);

            // Check for navigation/app-control commands BEFORE calling the AI
            if (TryHandleCommand(text))
            {
                RemoveTyping();
                AppendMessage("ZEAL [CMD]",
                    "Navigating now — switching to that page for you.",
                    Color.FromArgb(77, 255, 110));
                _sendBtn.Enabled = true;
                _sendBtn.Text = "SEND";
                _inputBox.Focus();
                return;
            }

            AppendTyping();

            try
            {
                var response = await _ai.AskAsync(text);
                RemoveTyping();
                var sourceTag = response.Source == ResponseSource.Groq ? "[AI]" :
                                response.Source == ResponseSource.Local ? "[LOCAL]" : "[OFFLINE]";
                var sourceClr = response.Source == ResponseSource.Groq ? AI_CLR :
                                response.Source == ResponseSource.Local ? AMBER : ERR_CLR;
                AppendMessage("ZEAL " + sourceTag, response.Text, sourceClr);
                _statusLabel.Text = response.Source == ResponseSource.Offline
                    ? "● OFFLINE  |  LOCAL KB ONLY"
                    : "● ONLINE  |  GEMINI 2.0 FLASH  |  " + DateTime.Now.ToShortTimeString();
                SaveCurrentSession();
                RefreshSidebar();
            }
            catch (Exception ex) { RemoveTyping(); AppendMessage("ERROR", ex.Message, ERR_CLR); }
            finally { _sendBtn.Enabled = true; _sendBtn.Text = "SEND"; _inputBox.Focus(); }
        }

        // ── CHAT HELPERS ────────────────────────────────────────
        private void AppendMessage(string sender, string message, Color color)
            => AppendMessageRaw(sender, message, color, DateTime.Now, save: true);

        private void AppendMessageRaw(string sender, string message, Color color, DateTime time, bool save)
        {
            if (_chatBox.InvokeRequired)
            {
                _chatBox.Invoke((Action)(() => AppendMessageRaw(sender, message, color, time, save)));
                return;
            }

            _chatBox.SelectionStart = _chatBox.TextLength;
            _chatBox.SelectionLength = 0;
            _chatBox.SelectionColor = TEXT_DIM;
            _chatBox.AppendText(string.Format("\n[{0:HH:mm:ss}] ", time));
            _chatBox.SelectionColor = color;
            _chatBox.SelectionFont = new Font("Courier New", 9f, FontStyle.Bold);
            _chatBox.AppendText(sender + ":\n");
            _chatBox.SelectionColor = TEXT;
            _chatBox.SelectionFont = FONT_MONO;
            _chatBox.AppendText(message + "\n");
            _chatBox.SelectionColor = BORDER;
            _chatBox.AppendText("\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\u2500\n");
            _chatBox.ScrollToCaret();

            if (save && _currentSession != null)
                _currentSession.Messages.Add(new ZealChatMsg
                {
                    Sender = sender,
                    MsgText = message,
                    ColorHex = ColorToHex(color),
                    Time = time
                });
        }

        private void AppendTyping()
        {
            if (_chatBox.InvokeRequired) { _chatBox.Invoke((Action)AppendTyping); return; }
            _chatBox.SelectionColor = TEXT_DIM;
            _chatBox.AppendText("\nZEAL is thinking...\n");
            _chatBox.ScrollToCaret();
        }

        private void RemoveTyping()
        {
            if (_chatBox.InvokeRequired) { _chatBox.Invoke((Action)RemoveTyping); return; }
            var idx = _chatBox.Text.LastIndexOf("\nZEAL is thinking...\n", StringComparison.Ordinal);
            if (idx >= 0) { _chatBox.Select(idx, "\nZEAL is thinking...\n".Length); _chatBox.SelectedText = ""; }
        }

        private void ClearChat()
        {
            _currentSession = new ZealChatSession
            {
                Id = _currentSession != null ? _currentSession.Id : DateTime.Now.ToString("yyyyMMdd_HHmmss"),
                Date = _currentSession?.Date ?? DateTime.Now,
                Title = "New Chat"
            };
            _chatBox.Clear();
            _ai.ClearHistory();
            WelcomeMessage();
        }

        private void WelcomeMessage()
        {
            AppendMessageRaw("ZEAL [AI]",
                "Hello! I am ZEAL, the AI Educator for Security Lock #C.\n\n" +
                "I can help you with:\n" +
                "  \u2022 Crypto safety & wallet security\n" +
                "  \u2022 General cybersecurity & safety\n" +
                "  \u2022 How to use Lock #C & app settings\n" +
                "  \u2022 Any question you have\n\n" +
                "Ask me anything.",
                AI_CLR, DateTime.Now, save: false);
        }

        // ── COLOUR HELPERS ──────────────────────────────────────
        private static string ColorToHex(Color c) =>
            string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);

        private static Color ColorFromHex(string hex, Color fallback)
        {
            try
            {
                if (!string.IsNullOrEmpty(hex) && hex.StartsWith("#") && hex.Length == 7)
                    return Color.FromArgb(
                        Convert.ToInt32(hex.Substring(1, 2), 16),
                        Convert.ToInt32(hex.Substring(3, 2), 16),
                        Convert.ToInt32(hex.Substring(5, 2), 16));
            }
            catch { }
            return fallback;
        }

        // ── PUBLIC API ──────────────────────────────────────────
        public void TrainAI(string topic, string knowledge) => _ai.Train(topic, knowledge);
        public async Task<string> QueryAI(string question)
        {
            var r = await _ai.AskAsync(question);
            return r.Text;
        }

        // ── COMMAND CONTROL API ─────────────────────────────────
        // Raised when user asks Zeal to navigate somewhere in the app.
        public event Action<string> CommandReceived;

        private static readonly (string[] Phrases, string Page)[] _navCommands = new[]
        {
            (new[]{"go to dashboard","open dashboard","show dashboard"},                      "Dashboard"),
            (new[]{"go to settings","open settings","change settings","fix settings"},        "Settings"),
            (new[]{"go to license","open license","show plans","show pricing","upgrade plan"},"LicensePlans"),
            (new[]{"go to rewards","open rewards","show rewards"},                             "Rewards"),
            (new[]{"go to system lock","open system lock"},                                    "SystemLock"),
            (new[]{"go to file security","open file security"},                                "FileSecurity"),
            (new[]{"go to app lock","open app lock"},                                          "AppLock"),
            (new[]{"go to stealth","open stealth mode"},                                       "StealthMode"),
            (new[]{"go to intruder","open intruder gallery"},                                  "IntruderGallery"),
            (new[]{"go to security intel","open security intel"},                              "SecurityIntel"),
            (new[]{"go to activity log","open activity log"},                                  "ActivityLog"),
            (new[]{"go to pin","open pin setup"},                                              "PINSetup"),
            (new[]{"go to about","open about","show about"},                                   "About"),
            (new[]{"go to instructions","open instructions","show instructions","how to use"}, "Instructions"),
        };

        // Returns true and fires CommandReceived if the message is a nav command.
        public bool TryHandleCommand(string userText)
        {
            string lower = userText.ToLowerInvariant();
            foreach (var (phrases, page) in _navCommands)
                foreach (var phrase in phrases)
                    if (lower.Contains(phrase))
                    {
                        CommandReceived?.Invoke(page);
                        return true;
                    }
            return false;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Name = "AIEducatorPanel";
            this.ResumeLayout(false);
        }
    }

    // ===============================================================
    //  TRAIN DIALOG
    // ===============================================================
    public class TrainDialog : Form
    {
        public string Topic { get; private set; }
        public string Knowledge { get; private set; }

        private TextBox _topicBox;
        private RichTextBox _knowledgeBox;

        private static readonly Color BG = Color.FromArgb(4, 9, 10);
        private static readonly Color PANEL = Color.FromArgb(8, 15, 16);
        private static readonly Color GREEN = Color.FromArgb(0, 255, 136);
        private static readonly Color TEXT = Color.FromArgb(144, 232, 248);
        private static readonly Font MONO = new Font("Courier New", 9f);

        public TrainDialog()
        {
            this.Text = "Train ZEAL — Add Knowledge";
            this.Size = new Size(480, 340);
            this.BackColor = BG;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;

            var lbl1 = new Label { Text = "TOPIC / KEYWORDS:", ForeColor = GREEN, Font = MONO, AutoSize = true, Location = new Point(14, 14) };
            _topicBox = new TextBox { Location = new Point(14, 34), Width = 440, BackColor = PANEL, ForeColor = TEXT, Font = MONO, BorderStyle = BorderStyle.FixedSingle };
            var lbl2 = new Label { Text = "KNOWLEDGE CONTENT:", ForeColor = GREEN, Font = MONO, AutoSize = true, Location = new Point(14, 68) };
            _knowledgeBox = new RichTextBox { Location = new Point(14, 88), Size = new Size(440, 150), BackColor = PANEL, ForeColor = TEXT, Font = MONO, BorderStyle = BorderStyle.FixedSingle };

            var saveBtn = new Button
            {
                Text = "SAVE KNOWLEDGE",
                Location = new Point(14, 254),
                Width = 200,
                BackColor = GREEN,
                ForeColor = BG,
                Font = new Font("Courier New", 9f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.OK
            };
            saveBtn.FlatAppearance.BorderSize = 0;
            saveBtn.Click += (s, e) =>
            {
                Topic = _topicBox.Text.Trim();
                Knowledge = _knowledgeBox.Text.Trim();
                if (string.IsNullOrEmpty(Topic) || string.IsNullOrEmpty(Knowledge))
                { MessageBox.Show("Please fill in both fields.", "Lock #C", MessageBoxButtons.OK); this.DialogResult = DialogResult.None; }
            };

            var cancelBtn = new Button { Text = "CANCEL", Location = new Point(230, 254), Width = 100, BackColor = PANEL, ForeColor = TEXT, Font = MONO, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, DialogResult = DialogResult.Cancel };
            this.Controls.AddRange(new Control[] { lbl1, _topicBox, lbl2, _knowledgeBox, saveBtn, cancelBtn });
            this.AcceptButton = saveBtn;
            this.CancelButton = cancelBtn;
        }
    }
}