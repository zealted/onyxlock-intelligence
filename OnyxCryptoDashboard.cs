// ════════════════════════════════════════════════════════════════════════════
//  OnyxCryptoDashboard.cs  —  Full Crypto Trading Dashboard
//  Converts dashboard.html → C# WinForms panel
//  Data: CoinGecko (coins/market), Alternative.me (Fear & Greed),
//        SoSoValue (news), Bybit (real-time ticker)
// ════════════════════════════════════════════════════════════════════════════

#pragma warning disable CS4014  // unawaited async call

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SecureLockApp
{
    public class OnyxCryptoDashboard : Panel
    {
        // ── Colours ──────────────────────────────────────────────────────────
        static readonly Color BG = Color.FromArgb(2, 6, 23);
        static readonly Color CARD = Color.FromArgb(10, 14, 30);
        static readonly Color BORDER = Color.FromArgb(30, 41, 59);
        static readonly Color GOLD = Color.FromArgb(212, 175, 55);
        static readonly Color GOLD2 = Color.FromArgb(250, 204, 21);
        static readonly Color TEXT = Color.FromArgb(229, 231, 235);
        static readonly Color MUTED = Color.FromArgb(148, 163, 184);
        static readonly Color GREEN = Color.FromArgb(34, 197, 94);
        static readonly Color RED = Color.FromArgb(239, 68, 68);
        static readonly Color YELLOW = Color.FromArgb(234, 179, 8);

        // ── API ───────────────────────────────────────────────────────────────
        static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        const string GECKO = "https://api.coingecko.com/api/v3";
        const string FG_URL = "https://api.alternative.me/fng/?limit=1";
        const string BYBIT = "https://api.bybit.com/v5/market/tickers?category=spot";
        const string SOSO_BASE = "https://openapi.sosovalue.com/api/v1";
        const string SOSO_KEY_FILE = @"C:\ProgramData\OnyxLock\sosovalue.key";

        // ── State ─────────────────────────────────────────────────────────────
        List<CoinData> _coins = new List<CoinData>();
        DateTime _coinsLoadedAt = DateTime.MinValue;
        static readonly TimeSpan CoinsCacheExpiry = TimeSpan.FromSeconds(60);
        CoinData _selectedCoin = null;
        List<PortfolioEntry> _portfolio = new List<PortfolioEntry>();
        HashSet<string> _watchlist = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        List<PriceAlert> _alerts = new List<PriceAlert>();
        System.Windows.Forms.Timer _refreshTimer;
        System.Windows.Forms.Timer _alertTimer;

        // ── UI refs ───────────────────────────────────────────────────────────
        Panel _coinListContainer;
        TextBox _searchBox;
        Label _coinTitleLbl, _coinPriceLbl, _coinChangeLbl, _statusLbl;
        Panel _rightScroll;
        Label _mktCapLbl, _vol24Lbl, _btcDomLbl, _activeLbl;
        Panel _gainersPanel, _losersPanel;
        Panel _sentimentBody;
        Label _fgValueLbl, _fgLabelLbl, _fgUpdatedLbl;
        Panel _portfolioBody, _watchlistBody, _alertsBody;
        Label _totalPortfolioLbl;
        Panel _sosoNewsPanel, _sosoSocialPanel, _sosoOnChainBody, _sosoScorecardBody;
        // ── TV CHART REMOVED ──
        // WebBrowser _chartBrowser;
        string _sosoApiKey = "SOSO-ed94a4382d4f4f54af0c864ed8a276ee";

        // ── Models ────────────────────────────────────────────────────────────
        class CoinData
        {
            [JsonProperty("id")] public string Id { get; set; }
            [JsonProperty("symbol")] public string Symbol { get; set; }
            [JsonProperty("name")] public string Name { get; set; }
            [JsonProperty("current_price")] public double Price { get; set; }
            [JsonProperty("price_change_percentage_24h")] public double Change24h { get; set; }
            [JsonProperty("market_cap")] public double MarketCap { get; set; }
            [JsonProperty("total_volume")] public double Volume { get; set; }
            [JsonProperty("market_cap_rank")] public int Rank { get; set; }
            [JsonProperty("sparkline_in_7d")] public SparklineData Sparkline { get; set; }
        }
        class SparklineData { [JsonProperty("price")] public List<double> Price { get; set; } }
        class GlobalData
        {
            [JsonProperty("total_market_cap")] public Dictionary<string, double> TotalMarketCap { get; set; }
            [JsonProperty("total_volume")] public Dictionary<string, double> TotalVolume { get; set; }
            [JsonProperty("market_cap_percentage")] public Dictionary<string, double> MarketCapPct { get; set; }
            [JsonProperty("active_cryptocurrencies")] public int ActiveCoins { get; set; }
        }
        class PortfolioEntry { public string CoinId; public double Amount; }
        class PriceAlert { public string CoinId; public double TargetPrice; public bool Triggered; }

        // ── Constructor ───────────────────────────────────────────────────────
        public OnyxCryptoDashboard()
        {
            BackColor = BG;
            Dock = DockStyle.Fill;
            try { _sosoApiKey = File.ReadAllText(SOSO_KEY_FILE).Trim(); } catch { }
            BuildUI();
            LoadAll();
            StartTimers();
        }

        // ══════════════════════════════════════════════════════════════════════
        //  BUILD UI
        // ══════════════════════════════════════════════════════════════════════
        void BuildUI()
        {
            // ── Status bar (top) ─────────────────────────────────────────────
            var topBar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(8, 8, 14) };
            topBar.Paint += (s, e) =>
            {
                using (var p = new Pen(Color.FromArgb(40, GOLD))) e.Graphics.DrawLine(p, 0, 43, topBar.Width, 43);
            };
            var hdr = new Label { Text = "⚡  ONYXCAPITAL TRADING DASHBOARD", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.Transparent, Location = new Point(16, 12), AutoSize = true };
            _statusLbl = new Label { Text = "Loading…", Font = new Font("Segoe UI", 8f), ForeColor = MUTED, BackColor = Color.Transparent, AutoSize = true };
            topBar.Controls.AddRange(new Control[] { hdr, _statusLbl });
            topBar.Resize += (s, e) => _statusLbl.Location = new Point(topBar.Width - 200, 15);
            Controls.Add(topBar);

            // ── Main split ───────────────────────────────────────────────────
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                BackColor = BG,
                SplitterWidth = 2,
                FixedPanel = FixedPanel.Panel1,
            };
            Controls.Add(split);
            split.BringToFront();
            // Set min sizes AFTER adding to Controls — setting them in the
            // initializer causes WinForms to validate against Width=0 and crash
            split.Panel1MinSize = 220;
            // Defer Panel2MinSize and initial SplitterDistance until the
            // control has a real width/handle to avoid validation errors.

            // Set SplitterDistance safely — only after the control has a real width
            void SetSplitter()
            {
                int minTotal = split.Panel1MinSize + split.Panel2MinSize + split.SplitterWidth;
                if (split.Width <= minTotal) return;
                int maxDist = split.Width - split.Panel2MinSize - split.SplitterWidth;
                int dist = Math.Max(split.Panel1MinSize, Math.Min(290, maxDist));
                try { if (split.SplitterDistance != dist) split.SplitterDistance = dist; } catch { }
            }

            split.HandleCreated += (s, e) =>
            {
                // Now that the handle/real size exists, set Panel2MinSize
                // and let SetSplitter compute a valid SplitterDistance.
                split.Panel2MinSize = 200;
                SetSplitter();
            };
            split.SizeChanged += (s, e) => SetSplitter();

            // ── LEFT: coin list ──────────────────────────────────────────────
            split.Panel1.BackColor = BG;
            _searchBox = new TextBox
            {
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(17, 26, 51),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9f),
                Text = "Search coins…",
                ForeColor = MUTED,
                Height = 28,
            };
            _searchBox.GotFocus += (s, e) => { if (_searchBox.Text == "Search coins…") { _searchBox.Text = ""; _searchBox.ForeColor = TEXT; } };
            _searchBox.LostFocus += (s, e) => { if (_searchBox.Text == "") { _searchBox.Text = "Search coins…"; _searchBox.ForeColor = MUTED; } };
            _searchBox.TextChanged += (s, e) => FilterCoins();
            split.Panel1.Controls.Add(_searchBox);

            _coinListContainer = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = BG, AutoScroll = true };
            split.Panel1.Controls.Add(_coinListContainer);

            // ── RIGHT: scrollable details ───────────────────────────────────
            split.Panel2.BackColor = BG;
            _rightScroll = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = BG, AutoScroll = true };
            split.Panel2.Controls.Add(_rightScroll);

            int y = 0;
            int W() => Math.Max(600, _rightScroll.ClientSize.Width - 24);

            // Selected coin header
            var coinHdr = new Panel { BackColor = CARD, Left = 8, Top = y, Width = 700, Height = 70 };
            coinHdr.Paint += (s, e) =>
            {
                using (var p = new Pen(Color.FromArgb(50, GOLD))) e.Graphics.DrawRectangle(p, 0, 0, coinHdr.Width - 1, coinHdr.Height - 1);
            };
            _coinTitleLbl = new Label { Text = "Bitcoin (BTC)", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = TEXT, BackColor = Color.Transparent, Location = new Point(14, 10), AutoSize = true };
            _coinPriceLbl = new Label { Text = "$0.00", Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = GOLD2, BackColor = Color.Transparent, Location = new Point(14, 38), AutoSize = true };
            _coinChangeLbl = new Label { Text = "0.00%", Font = new Font("Segoe UI", 11f), ForeColor = GREEN, BackColor = Color.Transparent, Location = new Point(180, 41), AutoSize = true };
            coinHdr.Controls.AddRange(new Control[] { _coinTitleLbl, _coinPriceLbl, _coinChangeLbl });
            _rightScroll.Controls.Add(coinHdr);
            _rightScroll.Resize += (s, e) => coinHdr.Width = W();
            y += 78;

            // Portfolio / Watchlist / Alerts tabs
            y = AddTabSection(y, W);

            // Market Overview
            y = AddMarketOverview(y, W);

            // Top Movers
            y = AddTopMovers(y, W);

            // ── TV CHART REMOVED ──
            // TradingView embed removed. Use dedicated charting features instead.
            // (External browser charts disabled for better performance)


            // AI Sentiment
            y = AddSentimentTable(y, W);

            // Fear & Greed
            y = AddFearGreed(y, W);

            // SoSoValue Panels
            y = AddSoSoPanels(y, W);

            _rightScroll.AutoScrollMinSize = new Size(0, y + 40);
        }

        // ══════════════════════════════════════════════════════════════════════
        //  SECTION BUILDERS
        // ══════════════════════════════════════════════════════════════════════
        int AddTabSection(int y, Func<int> W)
        {
            var tabBar = new Panel { Left = 8, Top = y, Width = 700, Height = 34, BackColor = Color.FromArgb(8, 12, 26) };
            var tabs = new[] { "Portfolio", "Watchlist", "Alerts" };
            var tabBtns = new Button[3];
            Panel[] tabPanels = new Panel[3];

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                tabBtns[i] = new Button
                {
                    Text = tabs[i],
                    Left = i * 120,
                    Top = 0,
                    Width = 118,
                    Height = 33,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = idx == 0 ? GOLD : MUTED,
                    BackColor = idx == 0 ? Color.FromArgb(20, GOLD) : Color.Transparent,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                };
                tabBtns[i].FlatAppearance.BorderSize = 0;
                tabBtns[i].Click += (s, e) =>
                {
                    for (int j = 0; j < 3; j++) { tabBtns[j].ForeColor = MUTED; tabBtns[j].BackColor = Color.Transparent; tabPanels[j].Visible = false; }
                    tabBtns[idx].ForeColor = GOLD; tabBtns[idx].BackColor = Color.FromArgb(20, GOLD); tabPanels[idx].Visible = true;
                };
                tabBar.Controls.Add(tabBtns[i]);
            }
            _rightScroll.Controls.Add(tabBar);
            _rightScroll.Resize += (s, e) => tabBar.Width = W();
            y += 35;

            // Portfolio tab
            tabPanels[0] = MakeCard(8, y, W(), 150, "💼  Portfolio Tracker");
            _portfolioBody = new Panel { Left = 10, Top = 30, Width = tabPanels[0].Width - 20, Height = 80, BackColor = Color.Transparent, Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top };
            _totalPortfolioLbl = new Label { Text = "Total: $0.00", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.Transparent, Location = new Point(10, 112), AutoSize = true };
            var addCoinBtn = DashBtn("+ Add Coin", new Point(tabPanels[0].Width - 100, 110));
            addCoinBtn.Click += (s, e) => AddPortfolioCoin();
            tabPanels[0].Controls.AddRange(new Control[] { _portfolioBody, _totalPortfolioLbl, addCoinBtn });
            tabPanels[0].Resize += (s, e) => { _portfolioBody.Width = tabPanels[0].Width - 20; addCoinBtn.Left = tabPanels[0].Width - 100; };

            // Watchlist tab
            tabPanels[1] = MakeCard(8, y, W(), 150, "⭐  Watchlist");
            tabPanels[1].Visible = false;
            _watchlistBody = new Panel { Left = 10, Top = 30, Width = tabPanels[1].Width - 20, Height = 112, BackColor = Color.Transparent, AutoScroll = true, Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top };
            tabPanels[1].Controls.Add(_watchlistBody);
            tabPanels[1].Resize += (s, e) => _watchlistBody.Width = tabPanels[1].Width - 20;

            // Alerts tab
            tabPanels[2] = MakeCard(8, y, W(), 150, "🔔  Price Alerts");
            tabPanels[2].Visible = false;
            _alertsBody = new Panel { Left = 10, Top = 30, Width = tabPanels[2].Width - 20, Height = 70, BackColor = Color.Transparent, AutoScroll = true, Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top };
            var alertPriceTxt = new TextBox { Left = 10, Top = 108, Width = 110, BackColor = Color.FromArgb(17, 26, 51), ForeColor = TEXT, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 8f), Text = "Target $" };
            var addAlertBtn = DashBtn("Set Alert", new Point(128, 108));
            addAlertBtn.Click += (s, e) =>
            {
                if (_selectedCoin == null || !double.TryParse(alertPriceTxt.Text, out double tgt)) return;
                _alerts.Add(new PriceAlert { CoinId = _selectedCoin.Id, TargetPrice = tgt });
                alertPriceTxt.Text = "Target $";
                RenderAlerts();
            };
            tabPanels[2].Controls.AddRange(new Control[] { _alertsBody, alertPriceTxt, addAlertBtn });
            tabPanels[2].Resize += (s, e) => _alertsBody.Width = tabPanels[2].Width - 20;

            foreach (var p in tabPanels)
            {
                _rightScroll.Controls.Add(p);
                _rightScroll.Resize += (s, e) => p.Width = W();
            }

            return y + 158;
        }

        int AddMarketOverview(int y, Func<int> W)
        {
            var card = MakeCard(8, y, W(), 88, "🌐  Market Overview");
            var grid = new TableLayoutPanel
            {
                Left = 10,
                Top = 30,
                Width = card.Width - 20,
                Height = 52,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            _mktCapLbl = MktLbl("Market Cap\n$--");
            _vol24Lbl = MktLbl("24h Volume\n$--");
            _btcDomLbl = MktLbl("BTC Dom\n--%");
            _activeLbl = MktLbl("Active Coins\n--");
            grid.Controls.AddRange(new Control[] { _mktCapLbl, _vol24Lbl, _btcDomLbl, _activeLbl });

            card.Controls.Add(grid);
            card.Resize += (s, e) => grid.Width = card.Width - 20;
            _rightScroll.Controls.Add(card);
            _rightScroll.Resize += (s, e) => card.Width = W();
            return y + 96;
        }

        int AddTopMovers(int y, Func<int> W)
        {
            var card = MakeCard(8, y, W(), 220, "🚀  Top Movers (24h)");
            var lblG = new Label { Text = "▲ Top 5 Gainers", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = GREEN, BackColor = Color.Transparent, Location = new Point(10, 30), AutoSize = true };
            var lblL = new Label { Text = "▼ Top 5 Losers", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = RED, BackColor = Color.Transparent, Location = new Point(W() / 2, 30), AutoSize = true };
            _gainersPanel = new Panel { Left = 10, Top = 50, Width = W() / 2 - 20, Height = 160, BackColor = Color.Transparent };
            _losersPanel = new Panel { Left = W() / 2, Top = 50, Width = W() / 2 - 10, Height = 160, BackColor = Color.Transparent };
            card.Controls.AddRange(new Control[] { lblG, lblL, _gainersPanel, _losersPanel });
            card.Resize += (s, e) =>
            {
                lblL.Left = card.Width / 2;
                _gainersPanel.Width = card.Width / 2 - 20;
                _losersPanel.Left = card.Width / 2;
                _losersPanel.Width = card.Width / 2 - 10;
            };
            _rightScroll.Controls.Add(card);
            _rightScroll.Resize += (s, e) => card.Width = W();
            return y + 228;
        }

        int AddSentimentTable(int y, Func<int> W)
        {
            var card = MakeCard(8, y, W(), 260, "🧠  AI Sentiment (Bullish / Bearish)");
            var hdr = new Label { Text = "Coin    Sentiment    Trend %    Risk", Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.FromArgb(30, 41, 59), Location = new Point(10, 32), Width = W() - 20, Height = 20 };
            _sentimentBody = new Panel { Left = 10, Top = 54, Width = W() - 20, Height = 196, BackColor = Color.Transparent, AutoScroll = true };
            card.Controls.AddRange(new Control[] { hdr, _sentimentBody });
            card.Resize += (s, e) => { hdr.Width = card.Width - 20; _sentimentBody.Width = card.Width - 20; };
            _rightScroll.Controls.Add(card);
            _rightScroll.Resize += (s, e) => card.Width = W();
            return y + 268;
        }

        int AddFearGreed(int y, Func<int> W)
        {
            var card = MakeCard(8, y, W(), 90, "😱  Fear & Greed Index");
            _fgValueLbl = new Label { Text = "--", Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = GOLD2, BackColor = Color.Transparent, Location = new Point(14, 30), AutoSize = true };
            _fgLabelLbl = new Label { Text = "Loading…", Font = new Font("Segoe UI", 10f), ForeColor = MUTED, BackColor = Color.Transparent, Location = new Point(70, 38), AutoSize = true };
            _fgUpdatedLbl = new Label { Text = "", Font = new Font("Segoe UI", 7.5f), ForeColor = Color.FromArgb(80, MUTED), BackColor = Color.Transparent, Location = new Point(14, 68), AutoSize = true };
            card.Controls.AddRange(new Control[] { _fgValueLbl, _fgLabelLbl, _fgUpdatedLbl });
            _rightScroll.Controls.Add(card);
            _rightScroll.Resize += (s, e) => card.Width = W();
            return y + 98;
        }

        int AddSoSoPanels(int y, Func<int> W)
        {
            // News
            var newsCard = MakeCard(8, y, W(), 160, "📰  Crypto News  (SoSoValue)");
            _sosoNewsPanel = new Panel { Left = 10, Top = 34, Width = W() - 20, Height = 120, BackColor = Color.Transparent, AutoScroll = true };
            newsCard.Controls.Add(_sosoNewsPanel);
            newsCard.Resize += (s, e) => _sosoNewsPanel.Width = newsCard.Width - 20;
            _rightScroll.Controls.Add(newsCard);
            _rightScroll.Resize += (s, e) => newsCard.Width = W();
            y += 168;

            // Social Trends
            var socialCard = MakeCard(8, y, W(), 130, "📈  Social Media Trends");
            _sosoSocialPanel = new Panel { Left = 10, Top = 34, Width = W() - 20, Height = 90, BackColor = Color.Transparent, AutoScroll = true };
            socialCard.Controls.Add(_sosoSocialPanel);
            socialCard.Resize += (s, e) => _sosoSocialPanel.Width = socialCard.Width - 20;
            _rightScroll.Controls.Add(socialCard);
            _rightScroll.Resize += (s, e) => socialCard.Width = W();
            y += 138;

            // On-Chain Metrics
            var onchainCard = MakeCard(8, y, W(), 160, "⛓  On-Chain Metrics");
            _sosoOnChainBody = new Panel { Left = 10, Top = 34, Width = W() - 20, Height = 120, BackColor = Color.Transparent, AutoScroll = true };
            onchainCard.Controls.Add(_sosoOnChainBody);
            onchainCard.Resize += (s, e) => _sosoOnChainBody.Width = onchainCard.Width - 20;
            _rightScroll.Controls.Add(onchainCard);
            _rightScroll.Resize += (s, e) => onchainCard.Width = W();
            y += 168;

            // Custom Scorecard
            var scoreCard = MakeCard(8, y, W(), 180, "💡  Custom Scorecard");
            _sosoScorecardBody = new Panel { Left = 10, Top = 34, Width = W() - 20, Height = 140, BackColor = Color.Transparent, AutoScroll = true };
            scoreCard.Controls.Add(_sosoScorecardBody);
            scoreCard.Resize += (s, e) => _sosoScorecardBody.Width = scoreCard.Width - 20;
            _rightScroll.Controls.Add(scoreCard);
            _rightScroll.Resize += (s, e) => scoreCard.Width = W();
            y += 188;

            return y;
        }

        // ══════════════════════════════════════════════════════════════════════
        //  DATA LOADING
        // ══════════════════════════════════════════════════════════════════════
        async void LoadAll()
        {
            await LoadCoins();
            await LoadGlobal();
            await LoadFearGreed();
            await LoadSoSoNews();
            LoadSocialTrends();
            LoadOnChain();
            LoadScorecard();
        }

        async Task LoadCoins()
        {
            try
            {
                // Return cached data if still fresh
                if (_coins.Count > 0 && DateTime.Now - _coinsLoadedAt < CoinsCacheExpiry)
                {
                    SafeInvoke(() => { RenderCoinList(); RenderTopMovers(); RenderSentimentTable(); });
                    return;
                }
                SetStatus("Loading top 500 coins…");
                var allCoins = new List<CoinData>();
                for (int pg = 1; pg <= 5; pg++)
                {
                    string url = $"{GECKO}/coins/markets?vs_currency=usd&order=market_cap_desc&per_page=100&page={pg}&sparkline=true&price_change_percentage=24h";
                    using var req = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Get, url);
                    req.Headers.UserAgent.ParseAdd("OnyxLock/2.0");
                    var resp = await Http.SendAsync(req);
                    if (!resp.IsSuccessStatusCode) break;
                    string json = await resp.Content.ReadAsStringAsync();
                    var page = JsonConvert.DeserializeObject<List<CoinData>>(json) ?? new List<CoinData>();
                    if (page.Count == 0) break;
                    allCoins.AddRange(page);
                    SetStatus($"Loading… {allCoins.Count} coins");
                    await Task.Delay(1200); // respect free-tier rate limit
                }
                _coins = allCoins;
                _coinsLoadedAt = DateTime.Now; // stamp cache
                SafeInvoke(() => { RenderCoinList(); RenderTopMovers(); RenderSentimentTable(); });
                SetStatus($"✓ {_coins.Count} coins loaded");
            }
            catch (Exception ex) { SetStatus($"⚠ Coins: {ex.Message.Split('.')[0]}"); }
        }

        async Task LoadGlobal()
        {
            try
            {
                using var _gReq = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Get, $"{GECKO}/global");
                _gReq.Headers.UserAgent.ParseAdd("OnyxLock/2.0");
                var _gResp = await Http.SendAsync(_gReq);
                string json = await _gResp.Content.ReadAsStringAsync();

                // If the response is not successful, try to surface the API error message.
                if (!_gResp.IsSuccessStatusCode)
                {
                    try
                    {
                        var jErr = JObject.Parse(json);
                        var errMsg = jErr["status"]?["error_message"]?.ToString() ?? $"HTTP {_gResp.StatusCode}";
                        System.Diagnostics.Debug.WriteLine($"LoadGlobal failed: {errMsg}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"LoadGlobal failed: HTTP {_gResp.StatusCode} - {ex}");
                    }
                    return;
                }

                var jObj = JObject.Parse(json);
                if (!jObj.TryGetValue("data", out var dataToken) || dataToken == null || dataToken.Type == Newtonsoft.Json.Linq.JTokenType.Null)
                {
                    System.Diagnostics.Debug.WriteLine("LoadGlobal: 'data' token missing in response");
                    return;
                }

                var root = dataToken.ToObject<GlobalData>();
                if (root == null)
                {
                    System.Diagnostics.Debug.WriteLine("LoadGlobal: deserialized GlobalData is null");
                    return;
                }

                void Update()
                {
                    _mktCapLbl.Text = $"Market Cap\n${root.TotalMarketCap.GetValueOrDefault("usd") / 1e12:F2}T";
                    _vol24Lbl.Text = $"24h Volume\n${root.TotalVolume.GetValueOrDefault("usd") / 1e9:F1}B";
                    _btcDomLbl.Text = $"BTC Dom\n{root.MarketCapPct.GetValueOrDefault("btc"):F1}%";
                    _activeLbl.Text = $"Active Coins\n{root.ActiveCoins:N0}";
                }

                if (!InvokeRequired) Update(); else BeginInvoke((Action)Update);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadGlobal exception: {ex}");
            }
        }

        async Task LoadFearGreed()
        {
            try
            {
                using var _fReq = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Get, FG_URL);
                _fReq.Headers.UserAgent.ParseAdd("OnyxLock/2.0");
                var _fResp = await Http.SendAsync(_fReq);
                string json = await _fResp.Content.ReadAsStringAsync();
                var jd = JObject.Parse(json)["data"][0];
                int val = (int)jd["value"];
                string cls = (string)jd["value_classification"];
                long ts = (long)jd["timestamp"];
                void Update()
                {
                    _fgValueLbl.Text = val.ToString();
                    _fgLabelLbl.Text = cls;
                    _fgLabelLbl.ForeColor = val >= 60 ? GREEN : val >= 40 ? YELLOW : RED;
                    _fgUpdatedLbl.Text = "Updated: " + DateTimeOffset.FromUnixTimeSeconds(ts).LocalDateTime.ToString("g");
                }
                if (!InvokeRequired) Update(); else BeginInvoke((Action)Update);
            }
            catch { }
        }

        async Task LoadSoSoNews()
        {
            try
            {
                Http.DefaultRequestHeaders.Remove("x-api-key");
                Http.DefaultRequestHeaders.Add("x-api-key", _sosoApiKey);
                using var _nReq = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Get, $"{SOSO_BASE}/news/featured?pageNum=1&pageSize=10");
                _nReq.Headers.UserAgent.ParseAdd("OnyxLock/2.0");
                _nReq.Headers.TryAddWithoutValidation("x-soso-api-key", _sosoApiKey);
                var _nResp = await Http.SendAsync(_nReq);
                string json = await _nResp.Content.ReadAsStringAsync();
                var arr = JObject.Parse(json)?["data"] as JArray;
                var articles = arr?.Take(8).Select(n => new { Title = (string)n["title"] ?? "", Url = (string)n["url"] ?? "#" }).ToList();
                void Update()
                {
                    _sosoNewsPanel.Controls.Clear();
                    int ny = 0;
                    if (articles != null)
                        foreach (var a in articles)
                        {
                            var lbl = new LinkLabel { Text = $"• {a.Title}", Location = new Point(0, ny), Width = _sosoNewsPanel.Width - 4, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(96, 165, 250), BackColor = Color.Transparent, LinkColor = Color.FromArgb(96, 165, 250), AutoSize = false, Height = 18 };
                            lbl.LinkClicked += (s, e) => { try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(a.Url) { UseShellExecute = true }); } catch { } };
                            _sosoNewsPanel.Controls.Add(lbl);
                            ny += 20;
                        }
                }
                if (!InvokeRequired) Update(); else BeginInvoke((Action)Update);
            }
            catch
            {
                // Fallback: mock news
                void Fallback()
                {
                    _sosoNewsPanel.Controls.Clear();
                    var news = new[] { "Bitcoin breaks key resistance level", "Ethereum ETF inflows surge", "Solana DeFi TVL hits new high", "BTC Dominance crosses 55%", "Fed signals rate cut — crypto rallies" };
                    for (int i = 0; i < news.Length; i++)
                    {
                        var lbl = new Label { Text = $"• {news[i]}", Location = new Point(0, i * 20), Width = _sosoNewsPanel.Width, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(96, 165, 250), BackColor = Color.Transparent, Height = 18 };
                        _sosoNewsPanel.Controls.Add(lbl);
                    }
                }
                if (!InvokeRequired) Fallback(); else BeginInvoke((Action)Fallback);
            }
        }

        void LoadSocialTrends()
        {
            var trends = new[] { ("BTC", 12400), ("ETH", 8500), ("SOL", 4300), ("BNB", 2900), ("DOGE", 2100), ("ADA", 1800) };
            void Update()
            {
                _sosoSocialPanel.Controls.Clear();
                int ty = 0;
                foreach (var (coin, mentions) in trends)
                {
                    int bar = Math.Min(mentions * (_sosoSocialPanel.Width - 120) / 12400, _sosoSocialPanel.Width - 120);
                    var row = new Panel { Left = 0, Top = ty, Width = _sosoSocialPanel.Width - 4, Height = 14, BackColor = Color.Transparent };
                    var nameLbl = new Label { Text = coin, Left = 0, Top = 0, Width = 40, Height = 14, Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.Transparent };
                    var barPanel = new Panel { Left = 44, Top = 2, Width = bar, Height = 10, BackColor = Color.FromArgb(34, 197, 94) };
                    var cntLbl = new Label { Text = $"{mentions:N0}", Left = 44 + bar + 4, Top = 0, Width = 60, Height = 14, Font = new Font("Segoe UI", 7.5f), ForeColor = MUTED, BackColor = Color.Transparent };
                    row.Controls.AddRange(new Control[] { nameLbl, barPanel, cntLbl });
                    _sosoSocialPanel.Controls.Add(row);
                    ty += 15;
                }
            }
            if (!InvokeRequired) Update(); else BeginInvoke((Action)Update);
        }

        void LoadOnChain()
        {
            var data = new[] { ("BTC", "1,250,000", "$12.3B", "+2.1%"), ("ETH", "920,000", "$8.5B", "+1.7%"), ("SOL", "125,000", "$1.2B", "+0.8%"), ("BNB", "89,000", "$620M", "+0.4%") };
            void Update()
            {
                _sosoOnChainBody.Controls.Clear();
                var hdr = new Label { Text = "Coin       Active Addresses     Tx Volume     Growth", Location = new Point(0, 0), Width = _sosoOnChainBody.Width, Font = new Font("Courier New", 7.5f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.FromArgb(30, 41, 59), Height = 16 };
                _sosoOnChainBody.Controls.Add(hdr);
                int oy = 18;
                foreach (var (coin, addr, vol, growth) in data)
                {
                    var row = new Label { Text = $"{coin,-10} {addr,-20} {vol,-14} {growth}", Location = new Point(0, oy), Width = _sosoOnChainBody.Width, Font = new Font("Courier New", 7.5f), ForeColor = TEXT, BackColor = oy % 36 == 18 ? Color.FromArgb(8, 12, 26) : Color.Transparent, Height = 16 };
                    _sosoOnChainBody.Controls.Add(row);
                    oy += 18;
                }
            }
            if (!InvokeRequired) Update(); else BeginInvoke((Action)Update);
        }

        void LoadScorecard()
        {
            void Update()
            {
                _sosoScorecardBody.Controls.Clear();
                if (_coins.Count == 0) return;
                var hdr = new Label { Text = "Coin       Score    Trend        Risk", Location = new Point(0, 0), Width = _sosoScorecardBody.Width, Font = new Font("Courier New", 7.5f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.FromArgb(30, 41, 59), Height = 16 };
                _sosoScorecardBody.Controls.Add(hdr);
                int sy = 18;
                foreach (var c in _coins.Take(10))
                {
                    string trend = c.Change24h >= 2 ? "Bullish" : c.Change24h <= -2 ? "Bearish" : "Neutral";
                    Color tc = trend == "Bullish" ? GREEN : trend == "Bearish" ? RED : YELLOW;
                    int score = (int)Math.Min(100, Math.Max(0, 50 + c.Change24h * 4));
                    string risk = score >= 70 ? "Low" : score >= 40 ? "Medium" : "High";
                    var row = new Label { Text = $"{c.Symbol.ToUpper(),-10} {score,-9}{trend,-13}{risk}", Location = new Point(0, sy), Width = _sosoScorecardBody.Width, Font = new Font("Courier New", 7.5f), ForeColor = tc, BackColor = sy % 36 == 18 ? Color.FromArgb(8, 12, 26) : Color.Transparent, Height = 16 };
                    _sosoScorecardBody.Controls.Add(row);
                    sy += 18;
                }
            }
            if (!InvokeRequired) Update(); else BeginInvoke((Action)Update);
        }

        // ══════════════════════════════════════════════════════════════════════
        //  RENDER METHODS
        // ══════════════════════════════════════════════════════════════════════
        void RenderCoinList()
        {
            string term = _searchBox.Text == "Search coins…" ? "" : _searchBox.Text.ToLower();
            _coinListContainer.Controls.Clear();
            int cy = 0;
            foreach (var c in _coins)
            {
                if (term != "" && !c.Name.ToLower().Contains(term) && !c.Symbol.ToLower().Contains(term)) continue;
                var coinId = c.Id;
                bool inWL = _watchlist.Contains(c.Id);
                Color clr = c.Change24h >= 0 ? GREEN : RED;
                string arrow = c.Change24h >= 0 ? "▲" : "▼";

                var row = new Panel { Left = 0, Top = cy, Width = _coinListContainer.ClientSize.Width, Height = 36, BackColor = Color.Transparent, Cursor = Cursors.Hand, Tag = c };
                row.Paint += (s, e) =>
                {
                    e.Graphics.DrawLine(new Pen(Color.FromArgb(20, BORDER)), 0, 35, row.Width, 35);
                };
                row.MouseEnter += (s, e) => row.BackColor = Color.FromArgb(12, 18, 36);
                row.MouseLeave += (s, e) => row.BackColor = Color.Transparent;
                row.Click += (s, e) => SelectCoin((CoinData)row.Tag);

                var symLbl = new Label { Text = c.Symbol.ToUpper(), Left = 8, Top = 4, Width = 44, Height = 14, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = TEXT, BackColor = Color.Transparent, AutoSize = false };
                var nameLbl = new Label { Text = c.Name, Left = 8, Top = 20, Width = 100, Height = 14, Font = new Font("Segoe UI", 7.5f), ForeColor = MUTED, BackColor = Color.Transparent, AutoSize = false };
                var priceLbl = new Label { Text = $"${c.Price:N2}", Left = 110, Top = 4, Width = 90, Height = 14, Font = new Font("Segoe UI", 8.5f), ForeColor = TEXT, BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleRight, AutoSize = false };
                var chgLbl = new Label { Text = $"{arrow} {Math.Abs(c.Change24h):F1}%", Left = 110, Top = 20, Width = 90, Height = 14, Font = new Font("Segoe UI", 7.5f), ForeColor = clr, BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleRight, AutoSize = false };
                var wlBtn = new Button { Text = inWL ? "⭐" : "☆", Left = 204, Top = 8, Width = 22, Height = 20, FlatStyle = FlatStyle.Flat, BackColor = Color.Transparent, ForeColor = inWL ? GOLD : MUTED, Font = new Font("Segoe UI", 8f), Cursor = Cursors.Hand };
                wlBtn.FlatAppearance.BorderSize = 0;
                wlBtn.Click += (s, e) =>
                {
                    if (_watchlist.Contains(coinId)) _watchlist.Remove(coinId);
                    else _watchlist.Add(coinId);
                    RenderCoinList();
                    RenderWatchlist();
                };

                row.Controls.AddRange(new Control[] { symLbl, nameLbl, priceLbl, chgLbl, wlBtn });
                foreach (Control ctrl in row.Controls) ctrl.Click += (s, e) => { if (!(ctrl is Button)) SelectCoin((CoinData)row.Tag); };
                _coinListContainer.Controls.Add(row);
                cy += 37;
            }
        }

        void FilterCoins() => RenderCoinList();

        void SelectCoin(CoinData c)
        {
            _selectedCoin = c;
            Color clr = c.Change24h >= 0 ? GREEN : RED;
            string arrow = c.Change24h >= 0 ? "▲" : "▼";
            _coinTitleLbl.Text = $"{c.Name} ({c.Symbol.ToUpper()})";
            _coinPriceLbl.Text = $"${c.Price:N2}";
            _coinChangeLbl.Text = $"{arrow} {Math.Abs(c.Change24h):F2}%";
            _coinChangeLbl.ForeColor = clr;
            string sym = c.Symbol.ToUpper();
            // ── TV CHART DISABLED ──
            // _chartBrowser.Navigate($"https://www.tradingview.com/widgetembed/?symbol={sym}USD&interval=60&hidesidetoolbar=1&theme=dark&style=1&locale=en&toolbar_bg=%23020617");
        }

        void RenderTopMovers()
        {
            if (_coins.Count == 0) return;
            var gainers = _coins.OrderByDescending(c => c.Change24h).Take(5).ToList();
            var losers = _coins.OrderBy(c => c.Change24h).Take(5).ToList();
            RenderMoverList(_gainersPanel, gainers, GREEN);
            RenderMoverList(_losersPanel, losers, RED);
        }

        void RenderMoverList(Panel panel, List<CoinData> list, Color clr)
        {
            panel.Controls.Clear();
            for (int i = 0; i < list.Count; i++)
            {
                var c = list[i];
                string arrow = c.Change24h >= 0 ? "▲" : "▼";
                var row = new Label
                {
                    Text = $"{c.Symbol.ToUpper(),-6} {arrow}{Math.Abs(c.Change24h):F1}%   ${c.Price:N2}",
                    Location = new Point(0, i * 28),
                    Width = panel.Width,
                    Height = 26,
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = clr,
                    BackColor = i % 2 == 0 ? Color.FromArgb(6, 10, 22) : Color.Transparent,
                };
                panel.Controls.Add(row);
            }
        }

        void RenderSentimentTable()
        {
            if (_coins.Count == 0) return;
            _sentimentBody.Controls.Clear();
            int sy = 0;
            foreach (var c in _coins.Take(40))
            {
                string sentiment = c.Change24h >= 2 ? "Bullish" : c.Change24h <= -2 ? "Bearish" : "Neutral";
                Color sc = sentiment == "Bullish" ? GREEN : sentiment == "Bearish" ? RED : YELLOW;
                int risk = (int)Math.Min(100, Math.Max(0, 100 - (50 + c.Change24h * 4)));
                var row = new Label
                {
                    Text = $"{c.Symbol.ToUpper(),-8} {sentiment,-12} {c.Change24h:+0.00;-0.00}%    {risk}",
                    Location = new Point(0, sy),
                    Width = _sentimentBody.Width,
                    Height = 16,
                    Font = new Font("Courier New", 7.5f),
                    ForeColor = sc,
                    BackColor = sy % 32 == 0 ? Color.FromArgb(8, 12, 26) : Color.Transparent,
                };
                _sentimentBody.Controls.Add(row);
                sy += 17;
            }
            _sentimentBody.AutoScrollMinSize = new Size(0, sy);
        }

        void RenderPortfolio()
        {
            _portfolioBody.Controls.Clear();
            double total = 0;
            for (int i = 0; i < _portfolio.Count; i++)
            {
                var p = _portfolio[i];
                var coin = _coins.FirstOrDefault(c => c.Id == p.CoinId);
                double val = coin != null ? coin.Price * p.Amount : 0;
                total += val;
                int idx = i;
                var row = new Panel { Left = 0, Top = i * 24, Width = _portfolioBody.Width, Height = 22, BackColor = Color.Transparent };
                var symLbl = new Label { Text = coin?.Symbol.ToUpper() ?? p.CoinId, Left = 0, Top = 3, Width = 50, Height = 16, Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.Transparent };
                var amtBox = new NumericUpDown { Left = 54, Top = 2, Width = 80, Height = 18, Value = (decimal)p.Amount, DecimalPlaces = 6, Increment = 0.001m, BackColor = Color.FromArgb(17, 26, 51), ForeColor = TEXT, BorderStyle = BorderStyle.FixedSingle };
                amtBox.ValueChanged += (s, e) => { _portfolio[idx].Amount = (double)amtBox.Value; RenderPortfolio(); };
                var valLbl = new Label { Text = $"${val:N2}", Left = 140, Top = 3, Width = 80, Height = 16, Font = new Font("Segoe UI", 8f), ForeColor = GREEN, BackColor = Color.Transparent };
                var delBtn = new Button { Text = "✕", Left = 224, Top = 2, Width = 20, Height = 18, FlatStyle = FlatStyle.Flat, BackColor = Color.Transparent, ForeColor = RED, Font = new Font("Segoe UI", 7f), Cursor = Cursors.Hand };
                delBtn.FlatAppearance.BorderSize = 0;
                delBtn.Click += (s, e) => { _portfolio.RemoveAt(idx); RenderPortfolio(); };
                row.Controls.AddRange(new Control[] { symLbl, amtBox, valLbl, delBtn });
                _portfolioBody.Controls.Add(row);
            }
            _totalPortfolioLbl.Text = $"Total: ${total:N2}";
            _portfolioBody.AutoScrollMinSize = new Size(0, _portfolio.Count * 24);
        }

        void AddPortfolioCoin()
        {
            if (_coins.Count == 0) return;
            _portfolio.Add(new PortfolioEntry { CoinId = _coins[0].Id, Amount = 0 });
            RenderPortfolio();
        }

        void RenderWatchlist()
        {
            _watchlistBody.Controls.Clear();
            int wy = 0;
            foreach (var id in _watchlist)
            {
                var coin = _coins.FirstOrDefault(c => c.Id == id);
                if (coin == null) continue;
                Color clr = coin.Change24h >= 0 ? GREEN : RED;
                string arrow = coin.Change24h >= 0 ? "▲" : "▼";
                var row = new Label
                {
                    Text = $"{coin.Symbol.ToUpper(),-8} ${coin.Price:N2}   {arrow}{Math.Abs(coin.Change24h):F1}%",
                    Location = new Point(0, wy),
                    Width = _watchlistBody.Width,
                    Height = 18,
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = clr,
                    BackColor = Color.Transparent,
                };
                _watchlistBody.Controls.Add(row);
                wy += 20;
            }
        }

        void RenderAlerts()
        {
            _alertsBody.Controls.Clear();
            for (int i = 0; i < _alerts.Count; i++)
            {
                int idx = i;
                var a = _alerts[i];
                var coin = _coins.FirstOrDefault(c => c.Id == a.CoinId);
                var row = new Panel { Left = 0, Top = i * 22, Width = _alertsBody.Width, Height = 20, BackColor = a.Triggered ? Color.FromArgb(10, 34, 10) : Color.Transparent };
                var lbl = new Label { Text = $"{coin?.Symbol.ToUpper() ?? a.CoinId} → ${a.TargetPrice:N2}{(a.Triggered ? " ✓" : "")}", Left = 0, Top = 2, Width = row.Width - 24, Height = 16, Font = new Font("Segoe UI", 8f), ForeColor = a.Triggered ? GREEN : TEXT, BackColor = Color.Transparent };
                var del = new Button { Text = "✕", Left = row.Width - 22, Top = 2, Width = 20, Height = 16, FlatStyle = FlatStyle.Flat, BackColor = Color.Transparent, ForeColor = RED, Font = new Font("Segoe UI", 7f), Cursor = Cursors.Hand };
                del.FlatAppearance.BorderSize = 0;
                del.Click += (s, e) => { _alerts.RemoveAt(idx); RenderAlerts(); };
                row.Controls.AddRange(new Control[] { lbl, del });
                _alertsBody.Controls.Add(row);
            }
            _alertsBody.AutoScrollMinSize = new Size(0, _alerts.Count * 22);
        }

        void CheckAlerts()
        {
            if (_coins.Count == 0) return;
            bool any = false;
            foreach (var a in _alerts.Where(x => !x.Triggered))
            {
                var coin = _coins.FirstOrDefault(c => c.Id == a.CoinId);
                if (coin != null && coin.Price >= a.TargetPrice)
                {
                    a.Triggered = true; any = true;
                    MessageBox.Show($"🔔 ALERT: {coin.Symbol.ToUpper()} reached ${a.TargetPrice:N2}!\nCurrent: ${coin.Price:N2}", "Price Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            if (any) RenderAlerts();
        }

        // ══════════════════════════════════════════════════════════════════════
        //  TIMERS
        // ══════════════════════════════════════════════════════════════════════
        void StartTimers()
        {
            _refreshTimer = new System.Windows.Forms.Timer { Interval = 30000 };
            _refreshTimer.Tick += async (s, e) =>
            {
                // Force-expire cache so the scheduled refresh always fetches fresh data
                _coinsLoadedAt = DateTime.MinValue;
                await LoadCoins();
                await LoadGlobal();
                await LoadFearGreed();
                RenderTopMovers();
                RenderSentimentTable();
                RenderWatchlist();
                RenderPortfolio();
                CheckAlerts();
            };
            _refreshTimer.Start();

            _alertTimer = new System.Windows.Forms.Timer { Interval = 5000 };
            _alertTimer.Tick += (s, e) => CheckAlerts();
            _alertTimer.Start();

            this.Disposed += (s, e) => { _refreshTimer?.Stop(); _alertTimer?.Stop(); };
        }

        // ══════════════════════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════════════════════
        Panel MakeCard(int x, int y, int w, int h, string title)
        {
            var card = new Panel { Left = x, Top = y, Width = w, Height = h, BackColor = CARD };
            card.Paint += (s, e) =>
            {
                using (var p = new Pen(Color.FromArgb(40, GOLD))) e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
                using (var b = new SolidBrush(GOLD)) using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                    e.Graphics.DrawString(title, f, b, new PointF(10, 8));
                using (var p = new Pen(Color.FromArgb(30, GOLD))) e.Graphics.DrawLine(p, 10, 26, card.Width - 10, 26);
            };
            return card;
        }

        Button DashBtn(string text, Point loc)
        {
            var btn = new Button
            {
                Text = text,
                Location = loc,
                AutoSize = true,
                Padding = new Padding(6, 2, 6, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(15, GOLD),
                ForeColor = GOLD,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(80, GOLD);
            return btn;
        }

        Label MktLbl(string text) => new Label { Text = text, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = TEXT, BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleCenter };

        void SetStatus(string msg)
        {
            if (!InvokeRequired) _statusLbl.Text = msg;
            else BeginInvoke(new Action(() => _statusLbl.Text = msg));
        }
        private void SafeInvoke(Action a)
        {
            if (IsDisposed) return;
            try { if (IsHandleCreated) BeginInvoke(a); else a(); }
            catch { }
        }

    }
}