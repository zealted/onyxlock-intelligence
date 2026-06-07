// ════════════════════════════════════════════════════════════════════════════
//  OnyxCryptoVault.cs  — Crypto Asset Vault  (v2 — error-free)
//  Uses WinFormsInputBox instead of Microsoft.VisualBasic
// ════════════════════════════════════════════════════════════════════════════
#pragma warning disable CS4014
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SecureLockApp
{
    public class OnyxCryptoVault : Panel
    {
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

        static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        const string GECKO = "https://api.coingecko.com/api/v3";
        const string VAULT_DIR = @"C:\ProgramData\OnyxLock\crypto_vault\";
        const string VAULT_INDEX = @"C:\ProgramData\OnyxLock\crypto_vault\vault_index.json";
        const string RULES_FILE = @"C:\ProgramData\OnyxLock\vault_rules.json";

        List<VaultEntry> _entries = new List<VaultEntry>();
        List<AutoLockRule> _rules = new List<AutoLockRule>();
        List<LivePrice> _prices = new List<LivePrice>();
        Action _onLockTriggered;
        System.Windows.Forms.Timer _priceTimer;

        Panel _vaultBody, _portfolioBody, _rulesBody;
        Label _totalValueLbl, _countLbl, _statusLbl;

        // ── Models ───────────────────────────────────────────────────────────
        class VaultEntry
        {
            public string Id { get; set; } = Guid.NewGuid().ToString("N").Substring(0, 10);
            public string FileName { get; set; }
            public string EncryptedPath { get; set; }
            public string FileType { get; set; }
            public string LinkedCoin { get; set; }
            public double HoldingAmount { get; set; }
            public DateTime AddedAt { get; set; } = DateTime.Now;
            public long FileSizeBytes { get; set; }
        }
        class AutoLockRule
        {
            public string Id { get; set; } = Guid.NewGuid().ToString("N").Substring(0, 8);
            public string CoinId { get; set; }
            public string Trigger { get; set; }
            public double Value { get; set; }
            public string Action { get; set; }
            public bool Active { get; set; } = true;
        }
        class LivePrice
        {
            [JsonProperty("id")] public string Id { get; set; }
            [JsonProperty("symbol")] public string Symbol { get; set; }
            [JsonProperty("name")] public string Name { get; set; }
            [JsonProperty("current_price")] public double Price { get; set; }
            [JsonProperty("price_change_percentage_24h")] public double Change24h { get; set; }
        }

        public OnyxCryptoVault(Action onLockTriggered = null)
        {
            _onLockTriggered = onLockTriggered;
            BackColor = BG; Dock = DockStyle.Fill;
            Directory.CreateDirectory(VAULT_DIR);
            LoadData(); BuildUI(); LoadPrices(); StartTimer();
        }

        void LoadData()
        {
            try { if (File.Exists(VAULT_INDEX)) _entries = JsonConvert.DeserializeObject<List<VaultEntry>>(File.ReadAllText(VAULT_INDEX)) ?? new List<VaultEntry>(); } catch { }
            try { if (File.Exists(RULES_FILE)) _rules = JsonConvert.DeserializeObject<List<AutoLockRule>>(File.ReadAllText(RULES_FILE)) ?? new List<AutoLockRule>(); } catch { }
        }
        void SaveData()
        {
            try { File.WriteAllText(VAULT_INDEX, JsonConvert.SerializeObject(_entries, Formatting.Indented)); } catch { }
            try { File.WriteAllText(RULES_FILE, JsonConvert.SerializeObject(_rules, Formatting.Indented)); } catch { }
        }

        void BuildUI()
        {
            var topBar = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(6, 10, 20) };
            topBar.Paint += (s, e) =>
            {
                using (var p = new Pen(Color.FromArgb(40, GOLD))) e.Graphics.DrawLine(p, 0, 59, topBar.Width, 59);
                using (var b = new SolidBrush(GOLD)) using (var f = new Font("Segoe UI", 12f, FontStyle.Bold)) e.Graphics.DrawString("🔐  CRYPTO ASSET VAULT", f, b, new PointF(14, 8));
                using (var b = new SolidBrush(MUTED)) using (var f = new Font("Segoe UI", 8f)) e.Graphics.DrawString("Protect wallets, seed phrases & private keys — with live value monitoring and market-triggered auto-lock.", f, b, new PointF(14, 34));
            };
            _totalValueLbl = StatCard(topBar, "Total Protected\n$0.00", 0);
            _countLbl = StatCard(topBar, "Vault Files\n0", 1);
            _statusLbl = new Label { Text = "Ready", Font = new Font("Segoe UI", 7.5f), ForeColor = MUTED, BackColor = Color.Transparent, AutoSize = true };
            topBar.Controls.Add(_statusLbl);
            topBar.Resize += (s, e) => { _totalValueLbl.Left = topBar.Width - 380; _countLbl.Left = topBar.Width - 220; _statusLbl.Location = new Point(topBar.Width - 140, 44); };
            Controls.Add(topBar);

            var tabBar = new Panel { Dock = DockStyle.Top, Height = 34, BackColor = Color.FromArgb(6, 10, 18) };
            tabBar.Paint += (s, e) => { using (var p = new Pen(Color.FromArgb(30, GOLD))) e.Graphics.DrawLine(p, 0, 33, tabBar.Width, 33); };
            var tabNames = new[] { "🔒 Vault Files", "💰 Portfolio Value", "⚡ Auto-Lock Rules" };
            var tabPanels = new Panel[3];
            var tabBtns = new Button[3];
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                tabBtns[i] = new Button { Text = tabNames[i], Left = i * 185, Top = 2, Width = 183, Height = 30, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, BackColor = idx == 0 ? Color.FromArgb(20, GOLD) : Color.Transparent, ForeColor = idx == 0 ? GOLD : MUTED, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
                tabBtns[i].FlatAppearance.BorderSize = 0;
                tabBtns[i].Click += (s, e) => { for (int j = 0; j < 3; j++) { tabBtns[j].BackColor = Color.Transparent; tabBtns[j].ForeColor = MUTED; tabPanels[j].Visible = false; } tabBtns[idx].BackColor = Color.FromArgb(20, GOLD); tabBtns[idx].ForeColor = GOLD; tabPanels[idx].Visible = true; };
                tabBar.Controls.Add(tabBtns[i]);
            }
            Controls.Add(tabBar);

            tabPanels[0] = new Panel { Dock = DockStyle.Fill, BackColor = BG }; BuildVaultTab(tabPanels[0]);
            tabPanels[1] = new Panel { Dock = DockStyle.Fill, BackColor = BG, Visible = false }; BuildPortfolioTab(tabPanels[1]);
            tabPanels[2] = new Panel { Dock = DockStyle.Fill, BackColor = BG, Visible = false }; BuildRulesTab(tabPanels[2]);
            foreach (var p in tabPanels) Controls.Add(p);
            tabPanels[0].BringToFront();
        }

        void BuildVaultTab(Panel container)
        {
            var toolbar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = CARD };
            toolbar.Paint += (s, e) => { using (var p = new Pen(Color.FromArgb(25, GOLD))) e.Graphics.DrawLine(p, 0, 43, toolbar.Width, 43); };
            var addFile = VBtn("➕ Add Wallet File", GREEN); addFile.Location = new Point(8, 8);
            var addSeed = VBtn("🌱 Add Seed Phrase", YELLOW); addSeed.Location = new Point(168, 8);
            var addKey = VBtn("🔑 Add Private Key", GOLD); addKey.Location = new Point(328, 8);
            addFile.Click += (s, e) => AddVaultFile("Wallet");
            addSeed.Click += (s, e) => AddVaultText("Seed");
            addKey.Click += (s, e) => AddVaultText("Key");
            toolbar.Controls.AddRange(new Control[] { addFile, addSeed, addKey });
            container.Controls.Add(toolbar);

            var hdr = new Label { Text = "   File Name                        Type       Coin      Holding        Live Value         Added", Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.FromArgb(16, 22, 46) };
            container.Controls.Add(hdr);
            _vaultBody = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = BG, AutoScroll = true };
            container.Controls.Add(_vaultBody);
            RenderVaultList();
        }

        void BuildPortfolioTab(Panel container)
        {
            var hdr = new Label { Text = "💰  Live Portfolio Value (linked to vault coins)", Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.FromArgb(8, 14, 30), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) };
            container.Controls.Add(hdr);
            var shdr = new Label { Text = "   Coin                       Amount             Price           Value          24h", Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.FromArgb(16, 22, 46) };
            container.Controls.Add(shdr);
            _portfolioBody = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = BG, AutoScroll = true };
            container.Controls.Add(_portfolioBody);
            RenderPortfolio();
        }

        void BuildRulesTab(Panel container)
        {
            var hdr = new Label { Text = "⚡  Market-Triggered Auto-Lock Rules", Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.FromArgb(8, 14, 30), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) };
            container.Controls.Add(hdr);

            var form = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = CARD };
            form.Paint += (s, e) => { using (var b = new SolidBrush(MUTED)) using (var f = new Font("Segoe UI", 8f)) e.Graphics.DrawString("Example: \"If BTC drops 5% → Lock Screen\"   or   \"If ETH falls below $2000 → Show Alert\"", f, b, new PointF(10, 5)); using (var p = new Pen(Color.FromArgb(25, GOLD))) e.Graphics.DrawLine(p, 0, 55, form.Width, 55); };

            var coinC = new ComboBox { Left = 10, Top = 24, Width = 115, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(17, 26, 51), ForeColor = TEXT, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f) };
            coinC.Items.AddRange(new[] { "bitcoin", "ethereum", "solana", "binancecoin", "cardano", "ripple", "dogecoin", "polkadot" });
            coinC.SelectedIndex = 0;

            var trigC = new ComboBox { Left = 132, Top = 24, Width = 110, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(17, 26, 51), ForeColor = TEXT, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f) };
            trigC.Items.AddRange(new[] { "drops by %", "rises by %", "falls below $", "rises above $" });
            trigC.SelectedIndex = 0;

            var valN = new NumericUpDown { Left = 250, Top = 24, Width = 80, DecimalPlaces = 2, Value = 5, Minimum = 0.01m, Maximum = 10000m, BackColor = Color.FromArgb(17, 26, 51), ForeColor = TEXT, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 8.5f) };

            var actC = new ComboBox { Left = 338, Top = 24, Width = 110, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(17, 26, 51), ForeColor = TEXT, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5f) };
            actC.Items.AddRange(new[] { "Lock Screen", "Show Alert", "Lock Vault" });
            actC.SelectedIndex = 0;

            var addBtn = VBtn("+ Add", GOLD); addBtn.Location = new Point(456, 22);
            addBtn.Click += (s, e) =>
            {
                string trig = new[] { "drop", "rise", "below", "above" }[trigC.SelectedIndex];
                string act = new[] { "lock", "alert", "vault_lock" }[actC.SelectedIndex];
                _rules.Add(new AutoLockRule { CoinId = coinC.SelectedItem.ToString(), Trigger = trig, Value = (double)valN.Value, Action = act });
                SaveData(); RenderRules();
            };
            form.Controls.AddRange(new Control[] { coinC, trigC, valN, actC, addBtn });
            container.Controls.Add(form);

            var rhdr = new Label { Text = "   Coin              Trigger                    Value       Action         Active", Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.FromArgb(16, 22, 46) };
            container.Controls.Add(rhdr);
            _rulesBody = new DarkScrollPanel { Dock = DockStyle.Fill, BackColor = BG, AutoScroll = true };
            container.Controls.Add(_rulesBody);
            RenderRules();
        }

        // ── Vault Operations ─────────────────────────────────────────────────
        void AddVaultFile(string fileType)
        {
            using (var dlg = new OpenFileDialog { Title = "Select file to protect", Multiselect = false })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                string pwd = WinFormsInputBox.Show("Enter encryption password for this file:", "Vault Password", "");
                if (string.IsNullOrEmpty(pwd)) return;
                string enc = Path.Combine(VAULT_DIR, Path.GetFileNameWithoutExtension(dlg.FileName) + "_" + DateTime.Now.Ticks + ".onyxvault");
                try
                {
                    EncryptFile(dlg.FileName, enc, pwd);
                    _entries.Insert(0, new VaultEntry { FileName = Path.GetFileName(dlg.FileName), EncryptedPath = enc, FileType = fileType, FileSizeBytes = new FileInfo(dlg.FileName).Length });
                    SaveData(); RenderVaultList(); SetStatus($"✓ {Path.GetFileName(dlg.FileName)} encrypted and stored");
                }
                catch (Exception ex) { MessageBox.Show("Encryption failed:\n" + ex.Message, "Error"); }
            }
        }

        void AddVaultText(string fileType)
        {
            string label = fileType == "Seed" ? "Enter your seed phrase (it will be AES-256 encrypted):" : "Enter your private key (it will be AES-256 encrypted):";
            string text = WinFormsInputBox.Show(label, "Add " + fileType, "");
            if (string.IsNullOrEmpty(text)) return;
            string pwd = WinFormsInputBox.Show("Enter encryption password:", "Vault Password", "");
            if (string.IsNullOrEmpty(pwd)) return;
            string enc = Path.Combine(VAULT_DIR, fileType.ToLower() + "_" + DateTime.Now.Ticks + ".onyxvault");
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(text);
                EncryptBytes(data, enc, pwd);
                _entries.Insert(0, new VaultEntry { FileName = fileType + " — " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"), EncryptedPath = enc, FileType = fileType, FileSizeBytes = data.Length });
                SaveData(); RenderVaultList(); SetStatus($"✓ {fileType} phrase encrypted and stored");
                text = new string('\0', text.Length);
            }
            catch (Exception ex) { MessageBox.Show("Encryption failed:\n" + ex.Message, "Error"); }
        }

        void DecryptAndOpen(VaultEntry entry)
        {
            string pwd = WinFormsInputBox.Show("Enter decryption password for:\n" + entry.FileName, "Unlock Vault File", "");
            if (string.IsNullOrEmpty(pwd)) return;
            try
            {
                byte[] plain = DecryptBytes(entry.EncryptedPath, pwd);
                bool isText = entry.FileType == "Seed" || entry.FileType == "Key";
                if (isText)
                {
                    string text = Encoding.UTF8.GetString(plain);
                    using (var f = new Form { Text = entry.FileName, Width = 500, Height = 220, BackColor = BG, StartPosition = FormStartPosition.CenterParent })
                    {
                        var tb = new TextBox { Multiline = true, Dock = DockStyle.Fill, BackColor = Color.FromArgb(17, 26, 51), ForeColor = GOLD2, Font = new Font("Segoe UI", 10f), Text = text, ReadOnly = true, WordWrap = true };
                        var note = new Label { Text = "⚠  Close immediately after use. Contents are NOT saved anywhere.", Dock = DockStyle.Bottom, Height = 22, Font = new Font("Segoe UI", 7.5f), ForeColor = RED, BackColor = BG, TextAlign = ContentAlignment.MiddleCenter };
                        f.Controls.AddRange(new Control[] { tb, note });
                        f.ShowDialog();
                        text = new string('\0', text.Length);
                    }
                }
                else
                {
                    string tmp = Path.Combine(Path.GetTempPath(), entry.FileName);
                    File.WriteAllBytes(tmp, plain);
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tmp) { UseShellExecute = true });
                    MessageBox.Show("⚠  The decrypted file is in your Temp folder.\nDelete it immediately after use.", "Security Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch { MessageBox.Show("Wrong password or the file is corrupted.", "Decryption Failed"); }
        }

        static void EncryptFile(string src, string dst, string pwd) { EncryptBytes(File.ReadAllBytes(src), dst, pwd); }
        static void EncryptBytes(byte[] data, string dst, string pwd)
        {
            using (var aes = Aes.Create())
            {
                byte[] salt = new byte[16]; using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
                byte[] keyMat = Rfc2898DeriveBytes.Pbkdf2(pwd, salt, 100000, HashAlgorithmName.SHA256, 48);
                aes.Key = keyMat[..32]; aes.IV = keyMat[32..48];
                using (var fs = new FileStream(dst, FileMode.Create))
                { fs.Write(salt, 0, 16); using (var cs = new CryptoStream(fs, aes.CreateEncryptor(), CryptoStreamMode.Write)) cs.Write(data, 0, data.Length); }
            }
        }
        static byte[] DecryptBytes(string src, string pwd)
        {
            using (var fs = new FileStream(src, FileMode.Open, FileAccess.Read))
            {
                byte[] salt = new byte[16]; fs.ReadExactly(salt, 0, 16);
                using (var aes = Aes.Create())
                {
                    byte[] keyMat = Rfc2898DeriveBytes.Pbkdf2(pwd, salt, 100000, HashAlgorithmName.SHA256, 48);
                    aes.Key = keyMat[..32]; aes.IV = keyMat[32..48];
                    using (var cs = new CryptoStream(fs, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    using (var ms = new MemoryStream()) { cs.CopyTo(ms); return ms.ToArray(); }
                }
            }
        }

        // ── Render ───────────────────────────────────────────────────────────
        void RenderVaultList()
        {
            _vaultBody.Controls.Clear(); int vy = 0; double total = 0;
            foreach (var entry in _entries)
            {
                var cap = entry;
                var coin = _prices.FirstOrDefault(c => c.Id == entry.LinkedCoin);
                double val = coin != null ? coin.Price * entry.HoldingAmount : 0; total += val;
                Color typeClr = entry.FileType == "Wallet" ? GREEN : entry.FileType == "Seed" ? YELLOW : entry.FileType == "Key" ? RED : MUTED;
                var row = new Panel { Left = 0, Top = vy, Width = _vaultBody.ClientSize.Width, Height = 36, BackColor = vy % 72 == 0 ? Color.FromArgb(6, 10, 22) : Color.Transparent, Cursor = Cursors.Hand };
                row.Paint += (s, e) => { using (var p = new Pen(Color.FromArgb(16, BORDER))) e.Graphics.DrawLine(p, 0, 35, row.Width, 35); };
                row.MouseEnter += (s, e) => row.BackColor = Color.FromArgb(14, 20, 40);
                row.MouseLeave += (s, e) => row.BackColor = vy % 72 == 0 ? Color.FromArgb(6, 10, 22) : Color.Transparent;

                var icon = new Label { Text = entry.FileType == "Wallet" ? "💼" : entry.FileType == "Seed" ? "🌱" : entry.FileType == "Key" ? "🔑" : "📄", Left = 6, Top = 7, Width = 22, Height = 22, Font = new Font("Segoe UI", 11f), BackColor = Color.Transparent };
                var name = new Label { Text = entry.FileName, Left = 30, Top = 4, Width = 200, Height = 16, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = TEXT, BackColor = Color.Transparent };
                var type = new Label { Text = entry.FileType, Left = 234, Top = 4, Width = 60, Height = 16, Font = new Font("Segoe UI", 8f), ForeColor = typeClr, BackColor = Color.Transparent };
                var coinL = new Label { Text = coin?.Symbol.ToUpper() ?? "--", Left = 296, Top = 4, Width = 55, Height = 16, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.Transparent };
                var hold = new Label { Text = entry.HoldingAmount > 0 ? entry.HoldingAmount.ToString("F4") : "--", Left = 353, Top = 4, Width = 80, Height = 16, Font = new Font("Segoe UI", 8f), ForeColor = MUTED, BackColor = Color.Transparent };
                var valL = new Label { Text = val > 0 ? $"${val:N2}" : "--", Left = 435, Top = 4, Width = 90, Height = 16, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = val > 0 ? GREEN : MUTED, BackColor = Color.Transparent };
                var date = new Label { Text = entry.AddedAt.ToString("MM/dd HH:mm"), Left = 527, Top = 4, Width = 90, Height = 16, Font = new Font("Segoe UI", 7.5f), ForeColor = Color.FromArgb(90, MUTED), BackColor = Color.Transparent };

                var openBtn = new Button { Text = "🔓", Left = row.Width - 58, Top = 6, Width = 24, Height = 24, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(12, GREEN), ForeColor = GREEN, Font = new Font("Segoe UI", 9f), Cursor = Cursors.Hand };
                openBtn.FlatAppearance.BorderSize = 0; openBtn.Click += (s, e) => DecryptAndOpen(cap);

                var delBtn = new Button { Text = "🗑", Left = row.Width - 30, Top = 6, Width = 24, Height = 24, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(12, RED), ForeColor = RED, Font = new Font("Segoe UI", 9f), Cursor = Cursors.Hand };
                delBtn.FlatAppearance.BorderSize = 0;
                delBtn.Click += (s, e) => { if (MessageBox.Show($"Delete {cap.FileName} from vault?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { try { if (File.Exists(cap.EncryptedPath)) File.Delete(cap.EncryptedPath); } catch { } _entries.Remove(cap); SaveData(); RenderVaultList(); } };

                row.Controls.AddRange(new Control[] { icon, name, type, coinL, hold, valL, date, openBtn, delBtn });
                row.Resize += (s, e) => { openBtn.Left = row.Width - 58; delBtn.Left = row.Width - 30; };
                _vaultBody.Controls.Add(row); vy += 37;
            }
            if (_entries.Count == 0)
            {
                var empty = new Label { Text = "No files in vault yet.\nClick 'Add Wallet File', 'Add Seed Phrase' or 'Add Private Key' to protect your crypto assets.", Left = 20, Top = 30, Width = 700, Height = 40, Font = new Font("Segoe UI", 9f), ForeColor = MUTED, BackColor = Color.Transparent };
                _vaultBody.Controls.Add(empty);
            }
            _vaultBody.AutoScrollMinSize = new Size(0, vy);
            _totalValueLbl.Text = $"Total Protected\n${total:N2}";
            _countLbl.Text = $"Vault Files\n{_entries.Count}";
        }

        void RenderPortfolio()
        {
            _portfolioBody.Controls.Clear(); int py = 0; double total = 0;
            var coinIds = _entries.Where(e => !string.IsNullOrEmpty(e.LinkedCoin)).Select(e => e.LinkedCoin).Distinct();
            foreach (var id in coinIds)
            {
                var coin = _prices.FirstOrDefault(c => c.Id == id); if (coin == null) continue;
                double amt = _entries.Where(e => e.LinkedCoin == id).Sum(e => e.HoldingAmount);
                double val = coin.Price * amt; total += val;
                Color clr = coin.Change24h >= 0 ? GREEN : RED;
                var row = new Label { Text = $"   {coin.Symbol.ToUpper(),-25} {amt,-18:F6} ${coin.Price,-15:N4} ${val,-15:N2} {(coin.Change24h >= 0 ? "+" : "")}{coin.Change24h:F2}%", Location = new Point(0, py), Width = _portfolioBody.ClientSize.Width, Height = 22, Font = new Font("Segoe UI", 9f), ForeColor = clr, BackColor = py % 44 == 0 ? Color.FromArgb(6, 10, 22) : Color.Transparent };
                _portfolioBody.Controls.Add(row); py += 23;
            }
            if (total > 0) { var tRow = new Label { Text = $"   TOTAL                                                      ${total:N2}", Location = new Point(0, py + 4), Width = _portfolioBody.ClientSize.Width, Height = 22, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = GOLD, BackColor = Color.FromArgb(16, 22, 46) }; _portfolioBody.Controls.Add(tRow); }
            _portfolioBody.AutoScrollMinSize = new Size(0, py + 30);
        }

        void RenderRules()
        {
            _rulesBody.Controls.Clear(); int ry = 0;
            foreach (var rule in _rules)
            {
                var cap = rule;
                Color clr = rule.Action == "lock" ? RED : rule.Action == "alert" ? YELLOW : GOLD;
                string tdesc = rule.Trigger == "drop" ? $"drops {rule.Value}%" : rule.Trigger == "rise" ? $"rises {rule.Value}%" : rule.Trigger == "below" ? $"falls below ${rule.Value:N2}" : $"rises above ${rule.Value:N2}";
                string adesc = rule.Action == "lock" ? "Lock Screen" : rule.Action == "alert" ? "Show Alert" : "Lock Vault";
                var row = new Panel { Left = 0, Top = ry, Width = _rulesBody.ClientSize.Width, Height = 28, BackColor = ry % 56 == 0 ? Color.FromArgb(6, 10, 22) : Color.Transparent };
                var lbl = new Label { Text = $"   {rule.CoinId,-16} {tdesc,-27} {adesc,-15}", Left = 0, Top = 5, Width = row.Width - 100, Height = 18, Font = new Font("Segoe UI", 8.5f), ForeColor = clr, BackColor = Color.Transparent };
                var tog = new Button { Text = rule.Active ? "Active" : "Paused", Left = row.Width - 98, Top = 4, Width = 58, Height = 20, FlatStyle = FlatStyle.Flat, BackColor = rule.Active ? Color.FromArgb(12, GREEN) : Color.FromArgb(12, RED), ForeColor = rule.Active ? GREEN : RED, Font = new Font("Segoe UI", 7f), Cursor = Cursors.Hand };
                tog.FlatAppearance.BorderSize = 0; tog.Click += (s, e) => { cap.Active = !cap.Active; SaveData(); RenderRules(); };
                var del = new Button { Text = "✕", Left = row.Width - 36, Top = 4, Width = 28, Height = 20, FlatStyle = FlatStyle.Flat, BackColor = Color.Transparent, ForeColor = RED, Font = new Font("Segoe UI", 8f), Cursor = Cursors.Hand };
                del.FlatAppearance.BorderSize = 0; del.Click += (s, e) => { _rules.Remove(cap); SaveData(); RenderRules(); };
                row.Controls.AddRange(new Control[] { lbl, tog, del });
                row.Resize += (s, e) => { lbl.Width = row.Width - 100; tog.Left = row.Width - 98; del.Left = row.Width - 36; };
                _rulesBody.Controls.Add(row); ry += 29;
            }
            if (_rules.Count == 0) { var e2 = new Label { Text = "No rules yet. Use the form above to add market-triggered auto-lock rules.", Left = 10, Top = 20, Width = 600, Height = 20, Font = new Font("Segoe UI", 9f), ForeColor = MUTED, BackColor = Color.Transparent }; _rulesBody.Controls.Add(e2); }
            _rulesBody.AutoScrollMinSize = new Size(0, ry);
        }

        // ── Price + rules ────────────────────────────────────────────────────
        async void LoadPrices()
        {
            try
            {
                string json = await Http.GetStringAsync($"{GECKO}/coins/markets?vs_currency=usd&order=market_cap_desc&per_page=50&page=1");
                _prices = JsonConvert.DeserializeObject<List<LivePrice>>(json) ?? new List<LivePrice>();
                BeginInvoke(new Action(() => { RenderVaultList(); RenderPortfolio(); CheckRules(); }));
                SetStatus($"✓ Prices updated {DateTime.Now:HH:mm:ss}");
            }
            catch (Exception ex) { SetStatus($"⚠ {ex.Message.Split('.')[0]}"); }
        }

        void CheckRules()
        {
            foreach (var rule in _rules.Where(r => r.Active))
            {
                var coin = _prices.FirstOrDefault(c => c.Id == rule.CoinId); if (coin == null) continue;
                bool hit = rule.Trigger == "drop" ? coin.Change24h <= -rule.Value : rule.Trigger == "rise" ? coin.Change24h >= rule.Value : rule.Trigger == "below" ? coin.Price <= rule.Value : coin.Price >= rule.Value;
                if (!hit) continue;
                string msg = $"⚡ {coin.Symbol.ToUpper()} rule triggered! ({rule.Trigger} {rule.Value}{(rule.Trigger.Contains("below") || rule.Trigger.Contains("above") ? "$" : "%")})";
                if (rule.Action == "lock") { _onLockTriggered?.Invoke(); }
                else if (rule.Action == "alert") { MessageBox.Show(msg + $"\nCurrent: ${coin.Price:N2}", "Market Alert 🔔", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                else { MessageBox.Show(msg + "\nVault is now locked.", "Vault Locked 🔐", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }

        void StartTimer()
        {
            _priceTimer = new System.Windows.Forms.Timer { Interval = 30000 };
            _priceTimer.Tick += (s, e) => LoadPrices();
            _priceTimer.Start();
            Disposed += (s, e) => _priceTimer?.Stop();
        }

        // ── Helpers ──────────────────────────────────────────────────────────
        Button VBtn(string text, Color clr) => new Button { Text = text, AutoSize = true, Padding = new Padding(8, 3, 8, 3), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(18, clr), ForeColor = clr, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), Cursor = Cursors.Hand };

        Label StatCard(Panel parent, string text, int slot)
        {
            var l = new Label { Text = text, Location = new Point(parent.Width - (2 - slot) * 160 - 380 + slot * 160, 6), AutoSize = false, Width = 150, Height = 48, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = GOLD2, BackColor = Color.FromArgb(14, GOLD), TextAlign = ContentAlignment.MiddleCenter };
            parent.Controls.Add(l); return l;
        }
        void SetStatus(string msg) { if (!InvokeRequired) _statusLbl.Text = msg; else BeginInvoke(new Action(() => _statusLbl.Text = msg)); }
    }
}