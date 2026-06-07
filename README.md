# 🔐 OnyxLock Intelligence
### A Self-Learning Crypto Intelligence & Security Platform
**Built by [@web3alphazl](https://x.com/web3alphazl) (Onyxcapital) · Powered by [SoSoValue API](https://sosovalue.com/developer)**


![Platform](https://img.shields.io/badge/Platform-Windows-blue?style=flat-square)
![Language](https://img.shields.io/badge/Language-C%23%20.NET-purple?style=flat-square)
![API](https://img.shields.io/badge/Powered%20by-SoSoValue%20API-gold?style=flat-square)
![AI](https://img.shields.io/badge/AI-Groq%20%7C%20LLaMA%203.3--70B-green?style=flat-square)
![Status](https://img.shields.io/badge/Status-Production-brightgreen?style=flat-square)


## 🎥 Demo Video

[![Watch the Demo](https://img.youtube.com/vi/0mVkx-0cOhQ/maxresdefault.jpg)](https://youtu.be/0mVkx-0cOhQ)

> Click the thumbnail above to watch the full platform demo


## 📌 Overview

**OnyxLock Intelligence** is a production-grade Windows desktop application that merges enterprise-grade system security with a full live crypto intelligence platform. Built entirely in **C# / WinForms** from scratch — no templates, no frameworks.

At its core is a **self-learning AI feedback loop**: the platform generates trading signals, tracks every outcome (win or loss), and continuously adjusts its own confidence model based on results — getting smarter with every trade.


## ✨ Key Features

### 🎬 Crypto Feed — AI-Moderated Community Video Platform
- Users post crypto/trading video content inside the app
- Every submission is screened by **Groq LLaMA 3.3-70B** before going live
- AI reads the caption, reasons about the content, and **auto-rejects non-crypto posts**
- Visual frame extraction via **ffmpeg** for frame-level content scanning
- Zero human moderation required — fully automated pipeline


### 📡 AI Signals — Live Multi-Timeframe Intelligence
Powered by the **SoSoValue API**, signals are generated for every major coin with:

| Field | Description |
|---|---|
| Signal | STRONG BUY / BUY / HOLD / SELL / STRONG SELL |
| Position | LONG / SHORT |
| Confidence | Live % score with learned weight adjustments applied |
| Entry Window | Specific price zone and reasoning |
| RSI | Overbought / Oversold status |
| SL / TP | Calculated stop loss and take profit levels |
| Momentum | 1H / 24H / 7D price change |
| Status | WIN / LOSS / OPEN / EXPIRED — auto-tracked live |

Every signal is **automatically monitored** against live prices. When price hits TP → **WIN**. When price hits SL → **LOSS**. Signals expire after 48h.


### 🔥 ZEAL Alert System — Real-Time Signal Interrupts
- When confidence crosses **77%**, a live popup fires on screen from any tab
- Shows coin, signal, entry, SL, TP, and entry rationale
- If the AI's own model has **recorded past losses** on that exact coin/timeframe/position — the alert turns **amber with a caution warning**: *"AI learned penalty — this setup has underperformed historically"*


### 🧠 Self-Learning AI Model — The Feedback Loop

```
Signal Generated → Tracked → Price Hits TP or SL → WIN or LOSS recorded
       ↓
AutoAnalyzeLosses() runs:
  - Low confidence loss  → −12 confidence penalty on future signals
  - Stop loss too tight  → −6 penalty + ATR correction rule written
  - High-conf reversal   → −8 penalty + macro context rule written
  - WIN                  → +4 bonus applied

       ↓
ModelWeights saved to ai_model_weights.json
       ↓
Next signal refresh loads weights → confidence score already adjusted
       ↓
ZEAL AI chatbot reads correction rules → references them in conversation
```

The confidence score displayed to the user **already has the learned weights baked in.** This is a genuine closed-loop learning system.


### 🤖 ZEAL AI — Platform-Wide Intelligence Layer
- **Accessible from every screen** via floating overlay button
- Knows the user's trading style, favourite coins, risk tolerance, preferred timeframes
- Updated with a live snapshot of matching signals on every refresh
- Persists knowledge across sessions via `zeal_knowledge.json`
- **Position advisor** — sends open trades to AI and returns hold/close/add verdict per position
- **Performance analyst** — analyses full trade history and returns structured feedback
- References learned correction rules in conversation


### 🚀 Let's Trade — Full Paper Trading Engine
- Market, Limit, and Advanced order types with leverage
- **Live mark price per position** — updated every 5 seconds via SoSoValue API
- Multiple positions open simultaneously, each tracked with its own live price feed
- **TP/SL auto-trigger** — positions close automatically when price hits target
- ZEAL AI position verdict displayed inline in the positions panel
- Full trade history: entry, exit, PnL, PnL%, fees, leverage, timestamps
- Performance Analysis tab with AI-driven review of all closed trades
- **Everything persists across restarts** — positions, balance, history, chart drawings, AI verdicts


### 📋 Signal Journal — Complete Documented History
- Every signal ever generated — WIN, LOSS, EXPIRED — logged in full
- Manual WIN/LOSS buttons for open signals
- Running win rate, total correct, total wrong displayed live
- Loss analysis notes written per trade explaining exactly why it failed


### 📊 Market Intelligence Suite
All powered by the **SoSoValue API**:

- 📈 **Live Market** — prices, 24H/7D change, market cap, volume, ATH, supply, dominance
- 🏦 **BTC ETF Tracker** — live inflow/outflow for all major spot ETFs
- 🌡️ **Market Heatmap** — visual tile map sized by cap, coloured by performance
- 💹 **Price Ticker** — scrolling live ticker for any watchlist coin
- 📐 **Multi-Chart** — up to 4 simultaneous TradingView charts
- 💹 **Funding Rates** — live perpetual rates from Binance, Bybit & OKX
- 🔥 **Liquidation Heatmap** — leveraged position cluster map across price levels
- 🐳 **Whale Tracker** — real-time large on-chain transaction feed
- 😱 **Sentiment Dashboard** — Fear & Greed, social volume, crowd psychology
- 🌍 **Global Macro** — DXY, SPX, Gold, Treasury yields, Oil overlaid with crypto
- ⛓️ **On-Chain Intelligence** — exchange flows, miner behaviour, LTH accumulation
- 🏦 **Institutional Flow** — ETF flows, Grayscale, MicroStrategy tracker
- 🔗 **Correlation Matrix** — coin-to-coin correlation grid
- ⚡ **Smart Alerts** — multi-condition alert builder
- 🧪 **Strategy Backtester** — test strategies against 1 year of historical data
- 📉 **Position Sizer** — risk-based position sizing calculator


### 🛡️ Security Layer
- System lock screen — master password + PIN
- App locker, stealth mode, file encryption (AES-256 / 100,000 PBKDF2 iterations)
- Intruder photo capture on failed unlock attempts
- Panic lock hotkey, USB blocker, honeytrap files
- Adaptive AI lock behaviour and threat intelligence feed
- Remote wipe via Telegram


## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Language | C# / .NET WinForms |
| Market Data | SoSoValue API |
| Price Fallback | CoinGecko API |
| AI Moderation | Groq / LLaMA 3.3-70B |
| Charts | TradingView Widgets |
| Video Processing | ffmpeg |
| Alerts | Telegram Bot API |
| Encryption | AES-256 / PBKDF2 |
| Persistence | JSON (local) |


## 🚀 Getting Started

1. Clone the repo
2. Open `SecureLockApp.sln` in Visual Studio 2022+
3. Build in Release mode
4. Add your SoSoValue API key in Settings on first launch
5. Optionally add a Groq API key to enable AI content moderation on the Crypto Feed


## 📁 Project Structure

```
SecureLockApp/
├── SoSoValuePanel.cs        # Full crypto intelligence platform (AI Signals, ZEAL, Market)
├── LetsTrade.cs             # Paper trading engine + ZEAL position advisor
├── VideoFeedPanel.cs        # Crypto Feed with AI content moderation
├── AIEducator.cs            # Built-in crypto education module
├── OnyxCryptoDashboard.cs   # Trading dashboard
├── OnyxCryptoVault.cs       # Encrypted crypto vault
├── Form1.cs                 # Main application shell
├── Licensemanager.cs        # Plan/feature gating
├── AuthServices.cs          # Authentication
├── TelegramService.cs       # Remote alerts & wipe
└── EmailService.cs          # Email notifications
```


## 🏆 Built For

**SoSoValue Buildathon** — demonstrating what is possible when the SoSoValue API is used as the intelligence backbone of a full-stack, self-learning trading platform.


> Built solo. Built in Nigeria. Built for the world.
> 
> **X:** [@web3alphazl](https://x.com/web3alphazl)
