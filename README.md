Onyxcapital - OnyxLock Intelligence
A Self-Learning Crypto Intelligence & Security Platform, Powered by SoSoValue API

Who We Are

We are Onyxcapital a solo indie builder  pushing the boundaries of what a desktop application can be. **OnyxLock Intelligence** is not a demo or a prototype. It is a fully functioning, production-grade Windows desktop platform built entirely in **C# / .NET WinForms**, combining enterprise-grade system security with a live, AI-driven crypto intelligence suite by  powered by the **SoSoValue API**.

This is one application. One vision. Built completely from scratch.

🎬 Crypto Feed  AI-Moderated Community Video Platform

OnyxLock Intelligence includes a **built-in social video feed**  think TikTok, but exclusively for the crypto and trading community.

Users can post crypto-related video content directly inside the app. But here is where it gets serious: **every single video submission is screened by an external AI (Groq / LLaMA 3.3-70B) before it goes live.** The AI reads the video caption and description, then makes a binary decision  is this content genuinely about cryptocurrency, blockchain, DeFi, NFTs, or financial trading? If the answer is no, the post is **automatically rejected** with a reason. No human review needed. Non-crypto content never reaches the feed.

The platform also performs **visual frame extraction** from the video file itself using ffmpeg, enabling frame-level content scanning. This is a fully automated, AI-enforced content moderation pipeline — not a keyword filter. It reasons about the content.

🤖 ZEAL AI The Fully Integrated Intelligence Layer

ZEAL is our proprietary AI assistant, and it is not just a chatbot bolted onto the side. ZEAL is woven into every part of the platform.

 Floating from any screen a persistent ZEAL button lives on every panel. At any moment, regardless of what tab the user is on, they can open a floating ZEAL chat overlay and ask any question about the current market, their positions, or the signals on screen. ZEAL already knows the user's trading style, their favourite coins, preferred timeframes, and minimum confidence threshold because it was trained on that data.

Trained on user behaviour every time the AI Signals page refreshes, ZEAL's knowledge base is updated with a live snapshot of the user's preferred signal types, their risk tolerance, and the coins they favour. This snapshot is persisted to disk so ZEAL carries memory of your style across sessions.

Learns from your results every loss and every win feeds back into ZEAL's internal model weights (more on this below).

📡 AI Signals  Live Intelligence, Entry to Close

The AI Signals page is the intelligence core of the platform. It pulls multi-timeframe momentum data via the SoSoValue API and synthesises it into actionable signals for every major coin. For each signal, the platform displays:

- **Signal type**: STRONG BUY / BUY / HOLD / SELL / STRONG SELL
- **Position direction**: LONG or SHORT
- **Entry window and entry note** — specific price zones and reasoning
- **Confidence score** with a live progress bar (colour-coded green, amber, red)
- **RSI** — overbought / oversold status
- **Stop Loss and Take Profit** levels — calculated, not guessed
- **1H / 24H / 7D momentum** per coin
- **Live WIN / LOSS / OPEN / EXPIRED badge** on every signal row

Every signal is automatically tracked the moment it is generated. The system monitors live prices against each signal's TP and SL in real time. When price hits TP, the signal is closed as a **WIN**. When price hits SL, it is closed as a **LOSS**. Signals that neither hit within 48 hours are marked **EXPIRED**. The user can also manually mark results.

The platform shows a **live win rate, total correct, total wrong, and open count** at the top of the signals page  a real-time scorecard of the AI's performance.

---

## 🔥 ZEAL Alert System  High-Confidence Signal Interrupts

When a signal crosses **77% confidence**, ZEAL does not wait for the user to check the signals page. It fires a **live alert popup** directly on screen regardless of what tab the user is currently viewing. The popup shows the coin, signal type, entry price, SL, TP, and a one-line entry rationale.

But it goes further: if the AI's own model weights have recorded **past losses on that exact coin, timeframe, and position type**, the alert changes colour from green to amber and shows a **caution warning**: *"AI learned penalty this setup has underperformed historically."* ZEAL is not just alerting you. It is warning you when its own past suggests you should be careful.

---

#Signal Journal — Full Documented Trading History

Every signal the AI generates — win, loss, or expired — is logged in the **Signal Journal**. The journal shows every trade in sequence: coin, signal type, timeframe, exact entry price, SL, TP, result, close price, close reason, and timestamp.

Open and expired signals have manual **WIN / LOSS** close buttons so users can record their actual paper trade outcome if they acted on the signal manually.

This is a complete, persistent, searchable record of every AI signal the platform has ever generated for that user.

---

## 🧠 Self-Learning AI Model — The Feedback Loop

This is the most technically significant feature of the platform. **OnyxLock Intelligence does not just generate signals. It learns from its own mistakes.**

After every signal closes as a WIN or LOSS, the `AutoAnalyzeLosses` engine runs. It examines the closed trade and categorises the failure:

- **Low confidence loss** — the signal had weak multi-timeframe alignment. Penalty: **−12 confidence points** applied to future signals of the same type on that coin.
- **Tight stop loss** — the SL was too close for the asset's volatility. Penalty: **−6 points**. A correction rule is written: *"Increase SL buffer by 1.5× ATR for this asset."*
- **High-confidence reversal** — the signal was strong but macro conditions overrode it. Penalty: **−8 points**. Correction rule: *"Check BTC dominance and Fear & Greed before entering altcoin longs."*

Every WIN applies a **+4 bonus** to that coin/timeframe/position combination.

These weights are stored in a local `ai_model_weights.json` file and loaded every time the signals page refreshes. The **confidence score shown to the user already has the learned weights applied.** If the AI has lost on ETH LONG 4H three times, the next ETH LONG 4H signal will show a lower confidence — automatically, silently, correctly.

The correction rules are also written to a persistent rules log and fed back into ZEAL's knowledge base so the chatbot can reference them in conversation.

**This is a genuine feedback loop: signal → trade → result → penalty or bonus → adjusted confidence on next signal → informed ZEAL response.**

---

## 🚀 Let's Trade — Full Paper Trading Engine

**Let's Trade** is a complete paper trading simulator with live market data.

- **Order entry** — Market, Limit, and Advanced order types with full leverage support
- **Live positions panel** — every open position shows symbol, side (LONG/SHORT), entry price, live mark price (updated every 5 seconds via SoSoValue API), position size, unrealised PnL, and PnL %
- **Per-symbol live pricing** — if you have a BTC position and a DOGE position open simultaneously, each shows its own live mark price from separate concurrent API fetches
- **TP / SL auto-trigger** — the system monitors every open position every 3 seconds. When price hits your Take Profit or Stop Loss, the position closes automatically and the result is recorded
- **ZEAL AI position advisor** — at any time, one tap sends all your open positions to ZEAL AI with the live price. ZEAL responds with a verdict on each: hold, close, or add. The verdict is displayed directly in the positions panel and persisted across sessions
- **Trade history** — every closed trade (win or loss) is logged with entry price, exit price, PnL, PnL %, fees, leverage, open time, and close time
- **Performance analysis** — a dedicated Analysis tab shows running statistics on your paper trading performance, with a ZEAL AI analysis button that sends your full history to the AI for a structured performance review
- **Full persistence** — positions, balance, trade history, chart drawings, AI analysis text, and ZEAL verdicts all survive app restarts. Nothing is lost on close

--
## 📊 Market Intelligence Suite  All SoSoValue Powered

Beyond signals and trading, the platform runs a full crypto intelligence dashboard:

- **Live Market** — real-time prices, 24H change, 7D change, market cap, volume, ATH, circulating supply and dominance for top coins
- **BTC ETF Tracker** — live inflow and outflow monitoring for all major spot ETFs
- **Market Heatmap** — visual tile map of the entire market, sized by cap, coloured by performance
- **Price Ticker** — scrolling live ticker for any watchlist coin
- **Multi-Chart** — up to 4 TradingView charts simultaneously
- **Funding Rates** — live perpetual funding rates from Binance, Bybit, and OKX
- **Liquidation Heatmap** — cluster map of leveraged positions across price levels
- **Whale Tracker** — real-time large on-chain transaction feed
- **Sentiment Dashboard** — Fear & Greed Index, social volume, and crowd psychology metrics
- **Global Macro Overlay** — DXY, SPX, Gold, Treasury yields, and Oil overlaid with crypto
- **On-Chain Intelligence** — exchange flows, miner behaviour, long-term holder accumulation
- **Institutional Flow** — ETF net flows, Grayscale, MicroStrategy tracker
- **Correlation Matrix** — coin-to-coin correlation grid for portfolio diversification
- **Smart Alerts** — multi-condition alert builder (e.g. BTC above $70K AND volume spike AND funding negative)
- **Strategy Backtester** — test any entry/exit rule against 1 year of historical price data
- **Position Sizer** — risk-based position sizing calculator
- 
🛡️ Security Layer

The security foundation that gives the platform its name:

- System lock screen with master password and PIN
- App locker, stealth mode, file encryption (AES-256, 100,000 PBKDF2 iterations)
- Intruder photo capture on failed unlock attempts
- Panic lock hotkey, USB blocker, honeytrap files
- Adaptive AI lock behaviour and threat intelligence feed
- Remote wipe via Telegram

-🛠️ Tech Stack

`C#` · `.NET WinForms` · `SoSoValue API` · `CoinGecko API` · `Groq / LLaMA 3.3-70B` · `TradingView Widgets` · `ffmpeg` · `Telegram Bot API` · `JSON persistence` · `PBKDF2 AES-256`


> Built solo. Built for the world.
> X: [@web3alphazl](https://x.com/web3alphazl)
