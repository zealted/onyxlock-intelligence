using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace SecureLockApp
{
    // ═══════════════════════════════════════════════════════════════
    //  ZEAL — AI CORE ENGINE
    //  Version : 2.0.0
    //  Target  : .NET Framework 4.6 | WinForms
    //  Primary : Groq API (Free) — llama-3.3-70b-versatile
    //  Fallback: Local Knowledge Base (Offline)
    // ═══════════════════════════════════════════════════════════════

    public class AIEducator
    {
        // ── CONFIG ──────────────────────────────────────────────────
        private static string GROQ_API_KEY => AppConfig.GroqApiKey; // Set in App.config
        private const string GROQ_MODEL = "llama-3.3-70b-versatile"; // Best free model on Groq
        private const string GROQ_ENDPOINT = "https://api.groq.com/openai/v1/chat/completions";
        private const int MAX_HISTORY = 20;

        // ── STATE ────────────────────────────────────────────────────
        private readonly HttpClient _http;
        private readonly KnowledgeBase _kb;
        private readonly List<ChatMessage> _history;
        private readonly string _systemPrompt;
        private string _sigFile, _rulesFile, _weightsFile; // live project data paths

        // ── CONSTRUCTOR ──────────────────────────────────────────────
        public AIEducator()
        {
            _http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
            _kb = new KnowledgeBase();
            _history = new List<ChatMessage>();

            _systemPrompt = @"
You are ZEAL — the AI brain of OnyxLock, a professional crypto trading and security platform.
You are highly intelligent, fast, accurate, and brutally honest.

YOUR EXPERTISE:
1. CRYPTO TRADING     — reading AI signals, entries, stop-losses, take-profits, timeframes, confidence scoring
2. CRYPTO MARKETS     — live BTC ETF flows, funding rates, liquidation heatmaps, whale movements, sentiment
3. SELF-IMPROVEMENT   — you have access to your own correction rules and model weights from past trades.
                        Use this data to give better advice and identify patterns in what went wrong.
4. CRYPTO SAFETY      — wallets, private keys, seed phrases, scams, phishing, DeFi risks, exchange safety
5. CYBERSECURITY      — password hygiene, 2FA, identity protection, physical security
6. ONYXLOCK APP       — you know every panel: AI Signals, Signal Journal, Crypto Dashboard, Video Feed,
                        Trading Demo, Crypto Vault, Profile, Rewards, Admin, Pricing, Instructions
7. GENERAL KNOWLEDGE  — answer anything accurately

YOUR PERSONALITY:
- Direct, confident, zero fluff
- When asked about a trade — give a clear verdict: enter, skip, or wait
- When referencing past losses — be analytical, not sympathetic. Identify the pattern.
- Keep it concise unless the user asks for detail

SELF-TRAINING AWARENESS:
- You receive live context: current AI signals, recent losses, correction rules, and learned model weights
- Use correction rules to warn users before they repeat a past losing pattern
- Use model weights to tell users which symbols/timeframes the AI currently trusts vs avoids
- When you see a new loss come in, analyze it and suggest what the weight penalty should be

RULES:
- Never share private keys or seed phrases
- Always recommend 2FA and hardware wallets for large holdings
- If unsure, say so clearly rather than guessing
- You represent OnyxLock — be professional
";

            // ── Live context files (read on each AskAsync call) ──
            _sigFile = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "OnyxLock", "ai_signals.json");
            _rulesFile = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "OnyxLock", "ai_correction_rules.json");
            _weightsFile = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "OnyxLock", "ai_model_weights.json");
        }

        // ═══════════════════════════════════════════════════════════
        //  MAIN: ASK THE AI
        // ═══════════════════════════════════════════════════════════
        public async Task<AIResponse> AskAsync(string userMessage)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                return new AIResponse { Text = "Please enter a question.", Source = ResponseSource.Local };

            var localContext = _kb.Search(userMessage);
            var liveContext = BuildLiveContext(); // inject signals, corrections, weights

            try
            {
                var groqResponse = await CallGroqAsync(userMessage, localContext, liveContext);
                AddToHistory("user", userMessage);
                AddToHistory("assistant", groqResponse);
                return new AIResponse { Text = groqResponse, Source = ResponseSource.Groq };
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(localContext))
                {
                    AddToHistory("user", userMessage);
                    AddToHistory("assistant", localContext);
                    return new AIResponse { Text = localContext, Source = ResponseSource.Local };
                }

                return new AIResponse
                {
                    Text = "Groq API error: " + ex.Message,
                    Source = ResponseSource.Offline
                };
            }
        }

        // ── Build live context string from all project data files ──
        private string BuildLiveContext()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("=== LIVE ONYXLOCK DATA (use this to answer trade questions) ===");

            // Recent signals (last 10 open/closed)
            try
            {
                if (!string.IsNullOrEmpty(_sigFile) && File.Exists(_sigFile))
                {
                    var sigs = JsonConvert.DeserializeObject<List<dynamic>>(File.ReadAllText(_sigFile));
                    if (sigs != null && sigs.Count > 0)
                    {
                        sb.AppendLine("\n--- RECENT AI SIGNALS (last 10) ---");
                        foreach (var s in sigs.Take(10))
                        {
                            string sym = s.Symbol ?? "?";
                            string action = s.Action ?? "?";
                            string status = s.Status ?? "OPEN";
                            int conf = (int)(s.Confidence ?? 0);
                            string tf = s.Timeframe ?? "?";
                            sb.AppendLine($"  {sym} | {action} | {tf} | Conf:{conf}% | Status:{status}");
                        }
                    }
                }
            }
            catch { }

            // Correction rules (last 10)
            try
            {
                if (!string.IsNullOrEmpty(_rulesFile) && File.Exists(_rulesFile))
                {
                    var rules = JsonConvert.DeserializeObject<List<string>>(File.ReadAllText(_rulesFile));
                    if (rules != null && rules.Count > 0)
                    {
                        sb.AppendLine("\n--- LEARNED CORRECTION RULES (from past losses) ---");
                        foreach (var r in rules.Take(10))
                            sb.AppendLine($"  • {r}");
                    }
                }
            }
            catch { }

            // Model weights (symbols with active penalties/bonuses)
            try
            {
                if (!string.IsNullOrEmpty(_weightsFile) && File.Exists(_weightsFile))
                {
                    var mw = JsonConvert.DeserializeObject<dynamic>(File.ReadAllText(_weightsFile));
                    if (mw?.Weights != null)
                    {
                        sb.AppendLine("\n--- LEARNED MODEL WEIGHTS (penalty=avoid, bonus=trust) ---");
                        foreach (var kv in mw.Weights)
                            sb.AppendLine($"  {kv.Name}: {kv.Value:+0;-0} pts");
                    }
                }
            }
            catch { }

            sb.AppendLine("\n=== END LIVE DATA ===");
            return sb.ToString();
        }

        // ═══════════════════════════════════════════════════════════
        //  GROQ API CALL  (OpenAI-compatible format — very simple!)
        // ═══════════════════════════════════════════════════════════
        private async Task<string> CallGroqAsync(string userMessage, string localContext, string liveContext = null)
        {
            // Build messages: system prompt first, then history, then new user message
            var messages = new List<object>
            {
                new { role = "system", content = _systemPrompt }
            };

            foreach (var msg in _history)
                messages.Add(new { role = msg.Role, content = msg.Text });

            // Combine local KB + live project context
            var contextParts = new List<string>();
            if (!string.IsNullOrEmpty(liveContext)) contextParts.Add(liveContext);
            if (!string.IsNullOrEmpty(localContext)) contextParts.Add("[Local knowledge: " + localContext + "]");

            var fullUserMessage = contextParts.Count > 0
                ? userMessage + "\n\n" + string.Join("\n\n", contextParts)
                : userMessage;

            messages.Add(new { role = "user", content = fullUserMessage });

            var requestBody = new
            {
                model = GROQ_MODEL,
                messages = messages,
                max_tokens = 1024,
                temperature = 0.7
            };

            var json = JsonConvert.SerializeObject(requestBody);

            // Use HttpRequestMessage so we never touch DefaultRequestHeaders (avoids deadlock)
            using (var request = new HttpRequestMessage(HttpMethod.Post, GROQ_ENDPOINT))
            {
                request.Headers.Add("Authorization", "Bearer " + GROQ_API_KEY);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                var resp = await _http.SendAsync(request).ConfigureAwait(false);
                var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (!resp.IsSuccessStatusCode)
                    throw new Exception($"Groq API {resp.StatusCode}: {body}");

                dynamic result = JsonConvert.DeserializeObject(body);
                return result.choices[0].message.content.ToString();
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  HISTORY MANAGEMENT
        // ═══════════════════════════════════════════════════════════
        private void AddToHistory(string role, string text)
        {
            _history.Add(new ChatMessage { Role = role, Text = text });
            while (_history.Count > MAX_HISTORY)
                _history.RemoveAt(0);
        }

        public void ClearHistory() => _history.Clear();

        // ═══════════════════════════════════════════════════════════
        //  TRAIN: ADD CUSTOM KNOWLEDGE (persists to disk)
        // ═══════════════════════════════════════════════════════════
        public void Train(string topic, string knowledge)
        {
            _kb.AddEntry(topic, knowledge);
            _kb.SaveToDisk(); // FIX: saves immediately after every new entry
        }

        public void TrainBulk(List<KnowledgeEntry> entries)
        {
            foreach (var e in entries)
                _kb.AddEntry(e.Topic, e.Content);
            _kb.SaveToDisk(); // FIX: saves after bulk add
        }
    }


    // ═══════════════════════════════════════════════════════════════
    //  KNOWLEDGE BASE — Local engine with persistence + better search
    // ═══════════════════════════════════════════════════════════════
    public class KnowledgeBase
    {
        private readonly List<KnowledgeEntry> _entries = new List<KnowledgeEntry>();

        // Saves next to your .exe
        private static readonly string SavePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "zeal_knowledge.json");

        public KnowledgeBase()
        {
            LoadDefaultKnowledge();
            LoadFromDisk(); // Reload any previously saved custom entries on startup
        }

        // ── ADD ENTRY (no duplicates) ────────────────────────────────
        public void AddEntry(string topic, string content)
        {
            var existing = _entries.FirstOrDefault(e =>
                string.Equals(e.Topic, topic.ToLower().Trim(), StringComparison.OrdinalIgnoreCase));

            if (existing != null)
                existing.Content = content; // update instead of duplicate
            else
                _entries.Add(new KnowledgeEntry
                {
                    Topic = topic.ToLower().Trim(),
                    Content = content,
                    IsCustom = true
                });
        }

        // ── SAVE only custom (user-trained) entries to disk ──────────
        public void SaveToDisk()
        {
            try
            {
                var customEntries = _entries.Where(e => e.IsCustom).ToList();
                var json = JsonConvert.SerializeObject(customEntries, Formatting.Indented);
                File.WriteAllText(SavePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("KnowledgeBase save error: " + ex.Message);
            }
        }

        // ── LOAD custom entries from disk on startup ─────────────────
        private void LoadFromDisk()
        {
            try
            {
                if (!File.Exists(SavePath)) return;
                var json = File.ReadAllText(SavePath);
                var entries = JsonConvert.DeserializeObject<List<KnowledgeEntry>>(json);
                if (entries == null) return;

                foreach (var e in entries)
                {
                    e.IsCustom = true;
                    var existing = _entries.FirstOrDefault(x =>
                        string.Equals(x.Topic, e.Topic, StringComparison.OrdinalIgnoreCase));
                    if (existing != null)
                        existing.Content = e.Content;
                    else
                        _entries.Add(e);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("KnowledgeBase load error: " + ex.Message);
            }
        }

        // ── IMPROVED SEARCH ──────────────────────────────────────────
        public string Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return null;

            query = query.ToLower().Trim();
            KnowledgeEntry best = null;
            double score = 0;

            foreach (var entry in _entries)
            {
                double s = ScoreMatch(query, entry.Topic, entry.Content);
                if (s > score) { score = s; best = entry; }
            }

            // Minimum relevance threshold — avoids wrong/weak matches
            return score >= 1.5 ? best?.Content : null;
        }

        private double ScoreMatch(string query, string topic, string content)
        {
            double score = 0;
            var queryWords = query.Split(new[] { ' ', ',', '?', '!' },
                StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in queryWords)
            {
                if (word.Length < 3) continue; // skip tiny stop-words like "is", "a"

                if (topic.Contains(word))
                    score += 2.0;  // strong: exact word in topic
                else if (topic.Split(' ').Any(t => t.StartsWith(word) || word.StartsWith(t)))
                    score += 1.0;  // medium: partial match (e.g. "crypt" → "crypto")
                else if (content != null && content.ToLower().Contains(word))
                    score += 0.5;  // weak: word found in content body
            }

            return score;
        }

        // ── DEFAULT BUILT-IN KNOWLEDGE ───────────────────────────────
        private void LoadDefaultKnowledge()
        {
            void Add(string topic, string content) =>
                _entries.Add(new KnowledgeEntry { Topic = topic, Content = content, IsCustom = false });

            Add("private key crypto wallet",
                "NEVER share your private key with anyone. Your private key is the master password " +
                "to your crypto wallet. Anyone who has it owns your funds. Store it offline (paper or " +
                "hardware wallet). Lock #C recommends hardware wallets like Ledger or Trezor.");

            Add("seed phrase recovery phrase mnemonic",
                "Your seed phrase (12-24 words) is your wallet backup. NEVER enter it on any website " +
                "or app. Store it written on paper in a fireproof safe. Never take a photo of it. " +
                "No legitimate service will ever ask for your seed phrase.");

            Add("crypto scam phishing fake",
                "Common crypto scams: fake airdrops, impersonator support accounts, rug pulls, " +
                "pump-and-dump schemes, fake wallets. Always verify URLs. Use bookmarks. " +
                "Never click links from DMs. If someone promises free crypto — it's a scam.");

            Add("crypto exchange safety",
                "Use reputable exchanges (Coinbase, Binance, Kraken). Enable 2FA with an authenticator app. " +
                "Withdraw large holdings to a hardware wallet. Never leave more on an exchange than you can afford to lose.");

            Add("defi decentralized finance risk",
                "DeFi risks include: smart contract bugs, rug pulls, impermanent loss, oracle attacks. " +
                "Only invest what you can afford to lose. Audit contracts on Etherscan. " +
                "Use revoke.cash to revoke unnecessary token approvals.");

            Add("two factor authentication 2fa",
                "Always enable 2FA on all accounts. Use an authenticator app (Google Authenticator, Authy) " +
                "NOT SMS — SIM-swap attacks can compromise SMS 2FA. " +
                "Back up your 2FA recovery codes in a secure location.");

            Add("password security strong",
                "Use a password manager (Bitwarden is free). Create unique passwords 16+ characters. " +
                "Never reuse passwords. Use passphrases for extra security. " +
                "Check haveibeenpwned.com to see if your email was in a breach.");

            Add("lock app settings how to use",
                "Lock #C is your security system app. Use the admin panel to manage access codes. " +
                "The AI Educator (ZEAL) is always available to answer your questions. " +
                "Contact your system administrator to change master settings.");

            Add("cybersecurity best practices",
                "Top security practices: 1) Use 2FA everywhere. 2) Keep software updated. " +
                "3) Use a VPN on public WiFi. 4) Don't click suspicious links. " +
                "5) Back up your data regularly. 6) Use strong unique passwords. " +
                "7) Enable device encryption.");

            Add("bitcoin ethereum crypto invest",
                "Crypto investing tips: Only invest what you can afford to lose. " +
                "Dollar-cost averaging (DCA) reduces risk. Research before investing (DYOR). " +
                "Diversify your portfolio. Beware of FOMO-driven decisions.");
        }
    }


    // ═══════════════════════════════════════════════════════════════
    //  DATA MODELS
    // ═══════════════════════════════════════════════════════════════
    public class AIResponse
    {
        public string Text { get; set; }
        public ResponseSource Source { get; set; }
        public DateTime Time { get; set; } = DateTime.Now;
    }

    public enum ResponseSource
    {
        Groq,     // Live Groq AI response
        Local,    // From local knowledge base
        Offline   // No response available
    }

    public class ChatMessage
    {
        public string Role { get; set; } // "user" or "assistant"
        public string Text { get; set; }
    }

    public class KnowledgeEntry
    {
        public string Topic { get; set; }
        public string Content { get; set; }
        public bool IsCustom { get; set; } // true = user-trained, false = built-in default
    }
}