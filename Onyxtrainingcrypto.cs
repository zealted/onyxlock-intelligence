using System.Collections.Generic;

namespace SecureLockApp
{
    /// <summary>
    /// Onyx AI — DEEP Crypto & Blockchain Training
    /// Covers: wallets, DeFi, NFTs, trading, scams, on-chain analysis,
    /// Web3, smart contracts, tax, OpSec, and every major coin.
    /// </summary>
    public static class OnyxTrainingCrypto
    {
        public static void Load(AIEducatorPanel ai)
        {
            // ════════════════════════════════════════════════════════════════
            // ── SECTION 1: BITCOIN — THE FOUNDATION ─────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("what is bitcoin how does bitcoin work btc",
                "Bitcoin is the world's first decentralized digital currency, created in 2009 by the pseudonymous Satoshi Nakamoto.\n\n" +
                "HOW IT WORKS:\n" +
                "• It runs on a blockchain — a public ledger of every transaction ever made.\n" +
                "• Transactions are verified by a global network of computers (nodes).\n" +
                "• New BTC is created through 'mining' — computers solving complex math problems.\n" +
                "• There will only EVER be 21 million Bitcoin. That hard cap is written in the code.\n\n" +
                "WHY IT MATTERS:\n" +
                "• No bank, government, or company controls it.\n" +
                "• You can send value anywhere in the world in minutes, without a middleman.\n" +
                "• It's pseudonymous — addresses don't have names, but all transactions are public.\n" +
                "• 'Digital gold' — scarce, portable, verifiable, uncensorable.\n\n" +
                "KEY FACTS:\n" +
                "• Ticker: BTC\n" +
                "• Block time: ~10 minutes\n" +
                "• Halving: Every 210,000 blocks (~4 years), mining reward cuts in half.\n" +
                "• Last halving: 2024 (reward dropped to 3.125 BTC per block)\n" +
                "• Satoshi = smallest unit: 0.00000001 BTC\n\n" +
                "Bitcoin is the foundation of the entire crypto ecosystem. Every other coin exists in its shadow.");

            ai.TrainAI("bitcoin halving what is halving why does it matter",
                "The Bitcoin halving is one of the most important events in crypto.\n\n" +
                "WHAT IT IS:\n" +
                "Every 210,000 blocks (roughly every 4 years), the reward miners receive for\n" +
                "adding a new block to the blockchain is cut in half.\n\n" +
                "HALVING HISTORY:\n" +
                "• 2009: 50 BTC per block (launch)\n" +
                "• 2012: 25 BTC per block\n" +
                "• 2016: 12.5 BTC per block\n" +
                "• 2020: 6.25 BTC per block\n" +
                "• 2024: 3.125 BTC per block\n\n" +
                "WHY IT MATTERS:\n" +
                "• It slows new Bitcoin supply entering the market.\n" +
                "• Historically, price has increased significantly 12–18 months AFTER each halving.\n" +
                "• It's programmatic and predictable — no central authority can change it.\n" +
                "• Eventually (around 2140), all 21M BTC will be mined. Miners then earn only fees.\n\n" +
                "The halving is why Bitcoin is considered deflationary — unlike fiat currencies, it gets harder and harder to produce over time.");

            ai.TrainAI("bitcoin address public key private key how wallets work",
                "Understanding Bitcoin addresses and keys is fundamental to crypto security.\n\n" +
                "THE BASICS:\n" +
                "• Private Key: A 256-bit random number. This is the MASTER KEY to your funds.\n" +
                "  Example format: 5HueCGU8rMjxECyDialwujzdhX4Y6d7nKEBsC4bNktLYvuqXcjY\n" +
                "• Public Key: Derived mathematically from your private key using elliptic curve cryptography.\n" +
                "• Bitcoin Address: A hashed version of your public key. What you share to receive funds.\n" +
                "  Example: 1A1zP1eP5QGefi2DMPTfTL5SLmv7Divf (Satoshi's genesis block address)\n\n" +
                "THE FLOW:\n" +
                "Private Key → (ECDSA) → Public Key → (SHA-256 + RIPEMD-160 + Base58Check) → Address\n\n" +
                "CRITICAL SECURITY RULES:\n" +
                "• NEVER share your private key. Anyone with it owns your Bitcoin. Period.\n" +
                "• Your address is public — safe to share for receiving.\n" +
                "• One private key can generate unlimited addresses (via HD wallets).\n" +
                "• If you lose your private key and have no backup — your Bitcoin is GONE FOREVER.\n\n" +
                "TYPES OF ADDRESSES:\n" +
                "• Legacy (P2PKH): Starts with '1' — oldest format\n" +
                "• SegWit (P2SH): Starts with '3' — cheaper fees\n" +
                "• Native SegWit (Bech32): Starts with 'bc1' — lowest fees, newest standard");

            ai.TrainAI("bitcoin mining how does mining work hash rate proof of work",
                "Bitcoin mining is how new Bitcoin is created and transactions are secured.\n\n" +
                "HOW IT WORKS:\n" +
                "1. Transactions are broadcast to the network.\n" +
                "2. Miners bundle transactions into a block.\n" +
                "3. They race to find a number (nonce) that makes the block's hash start with many zeros.\n" +
                "4. This is called Proof of Work — it requires real computing power (and electricity).\n" +
                "5. First miner to find a valid hash wins the block reward + transaction fees.\n" +
                "6. The block is added to the blockchain and the process starts again.\n\n" +
                "KEY CONCEPTS:\n" +
                "• Hash Rate: How many hashing attempts per second. Higher = more secure network.\n" +
                "• Difficulty Adjustment: Every 2016 blocks, Bitcoin auto-adjusts difficulty to keep\n" +
                "  block time ~10 minutes regardless of how many miners join or leave.\n" +
                "• Mining Pool: Groups of miners combining power and splitting rewards.\n" +
                "• ASIC: Specialized hardware built only for Bitcoin mining.\n\n" +
                "ECONOMICS:\n" +
                "• Profitable mining depends on: hardware cost, electricity cost, BTC price.\n" +
                "• Large operations use cheap energy (hydroelectric, solar, flared gas).\n" +
                "• Home mining is generally not profitable vs. just buying BTC directly.\n\n" +
                "SECURITY SIGNIFICANCE:\n" +
                "The massive hash rate makes attacking Bitcoin astronomically expensive.\n" +
                "A 51% attack on Bitcoin would cost billions of dollars per hour of attack.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 2: ETHEREUM & SMART CONTRACTS ───────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("what is ethereum how does ethereum work ETH",
                "Ethereum is the world's programmable blockchain — think Bitcoin but with a built-in computer.\n\n" +
                "WHAT MAKES ETH DIFFERENT:\n" +
                "• Smart Contracts: Self-executing code stored on the blockchain.\n" +
                "• No intermediaries — code runs exactly as written, automatically.\n" +
                "• DApps (Decentralized Applications) run on Ethereum.\n" +
                "• EVM (Ethereum Virtual Machine) executes smart contract code.\n\n" +
                "KEY FACTS:\n" +
                "• Created by Vitalik Buterin, launched 2015.\n" +
                "• Ticker: ETH\n" +
                "• Gas: Fee paid to execute operations on Ethereum (measured in Gwei).\n" +
                "• No hard supply cap (unlike Bitcoin) — but ETH is now deflationary via burning.\n\n" +
                "THE MERGE (2022):\n" +
                "• Ethereum switched from Proof of Work to Proof of Stake.\n" +
                "• Energy use dropped ~99.95%.\n" +
                "• Validators stake 32 ETH to participate in block validation.\n" +
                "• EIP-1559 burns a portion of each gas fee — reducing supply over time.\n\n" +
                "ETHEREUM'S ECOSYSTEM:\n" +
                "• DeFi (Decentralized Finance) — billions in financial protocols\n" +
                "• NFTs — digital ownership records\n" +
                "• DAOs — decentralized organizations\n" +
                "• Layer 2s — Arbitrum, Optimism, Base, zkSync (faster/cheaper Ethereum)\n\n" +
                "Ethereum is the backbone of most of the crypto ecosystem beyond Bitcoin.");

            ai.TrainAI("smart contracts what are smart contracts solidity",
                "Smart contracts are self-executing programs stored permanently on a blockchain.\n\n" +
                "THE CONCEPT:\n" +
                "Traditional contract: 'If A happens, then B will happen' — enforced by lawyers/courts.\n" +
                "Smart contract: 'If A happens, then B AUTOMATICALLY happens' — enforced by code.\n\n" +
                "KEY PROPERTIES:\n" +
                "• Trustless: No need to trust the other party — trust the code.\n" +
                "• Transparent: Anyone can read the code on-chain.\n" +
                "• Immutable: Once deployed, code cannot be changed (usually).\n" +
                "• Permissionless: Anyone can interact with them.\n\n" +
                "WHAT THEY ENABLE:\n" +
                "• Token creation (ERC-20, ERC-721)\n" +
                "• Decentralized exchanges (Uniswap, etc.)\n" +
                "• Lending protocols (Aave, Compound)\n" +
                "• NFT marketplaces\n" +
                "• DAOs and voting\n" +
                "• Insurance, prediction markets, yield farming\n\n" +
                "SOLIDITY — ETH'S LANGUAGE:\n" +
                "Solidity is the main language for writing Ethereum smart contracts.\n" +
                "Example of a simple contract:\n" +
                "  contract SimpleStorage {\n" +
                "    uint storedData;\n" +
                "    function set(uint x) public { storedData = x; }\n" +
                "    function get() public view returns (uint) { return storedData; }\n" +
                "  }\n\n" +
                "SECURITY RISKS:\n" +
                "• Reentrancy attacks (The DAO hack — $60M stolen in 2016)\n" +
                "• Integer overflow/underflow\n" +
                "• Flash loan attacks\n" +
                "• Unchecked external calls\n" +
                "Always audit smart contracts before trusting them with real money.");

            ai.TrainAI("gas fees ethereum gas gwei how gas works",
                "Gas is the fee system that powers Ethereum.\n\n" +
                "WHAT IS GAS:\n" +
                "• Every operation on Ethereum costs 'gas' — a measure of computational work.\n" +
                "• Simple ETH transfer: ~21,000 gas\n" +
                "• Complex smart contract interaction: 100,000–500,000+ gas\n" +
                "• Gas Price (in Gwei): What you pay per unit of gas. 1 Gwei = 0.000000001 ETH\n" +
                "• Total Fee = Gas Used × Gas Price\n\n" +
                "AFTER EIP-1559 (August 2021):\n" +
                "• Base Fee: Set automatically by the network, gets BURNED (removed from supply).\n" +
                "• Priority Fee (Tip): Goes to validators to include your transaction faster.\n" +
                "• Max Fee: Maximum you're willing to pay total.\n\n" +
                "WHY FEES SPIKE:\n" +
                "• High network demand (NFT drops, DeFi events) = gas wars.\n" +
                "• Users bid higher fees to get their transactions included first.\n\n" +
                "HOW TO SAVE ON GAS:\n" +
                "• Transact during low-demand periods (weekends, late nights UTC).\n" +
                "• Use Layer 2 networks (Arbitrum, Optimism, Base) — 10–100x cheaper.\n" +
                "• Use ETH gas trackers to time transactions.\n" +
                "• Batch operations when possible.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 3: WALLETS — EVERY TYPE ─────────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("crypto wallets types hot cold hardware software wallet",
                "Wallets are how you store, send, and receive crypto. Choosing the right type is critical.\n\n" +
                "HOT WALLETS (Internet-connected):\n" +
                "• Software wallets on your phone or computer\n" +
                "• Convenient but vulnerable to malware and hacks\n" +
                "• Examples: MetaMask, Trust Wallet, Phantom, Exodus\n" +
                "• Best for: Small amounts, frequent trading, DeFi interaction\n\n" +
                "COLD WALLETS (Offline — most secure):\n" +
                "• Hardware Wallets: Physical devices storing keys offline\n" +
                "  - Ledger (Nano X, Nano S Plus) — most popular\n" +
                "  - Trezor (Model T, Model One) — open source firmware\n" +
                "  - Coldcard — Bitcoin-only, maximum security\n" +
                "• Paper Wallets: Private key/seed written on paper, stored securely\n" +
                "• Air-gapped computers: Dedicated offline machine\n" +
                "• Best for: Long-term holdings, large amounts\n\n" +
                "CUSTODIAL vs NON-CUSTODIAL:\n" +
                "• Custodial: Exchange holds your keys (Coinbase, Binance)\n" +
                "  → Convenient, but they control your crypto. If exchange goes down, you lose.\n" +
                "• Non-custodial: YOU hold your keys. (MetaMask, Ledger, Trezor)\n" +
                "  → Full control. If YOU lose keys, there's no recovery — ever.\n\n" +
                "THE GOLDEN RULE:\n" +
                "'Not your keys, not your coins.'\n" +
                "If you don't hold the private key, you don't truly own the crypto.\n" +
                "FTX's collapse proved this — billions of customer funds vanished overnight.");

            ai.TrainAI("seed phrase mnemonic phrase 12 24 words recovery",
                "Your seed phrase is the most important thing in all of crypto. Protect it like your life.\n\n" +
                "WHAT IT IS:\n" +
                "• 12 or 24 random words generated when you create a wallet.\n" +
                "• Based on the BIP-39 standard — 2048 possible words.\n" +
                "• Example (FAKE — never use words from any example):\n" +
                "  abandon ability able about above absent absorb abstract absurd abuse access accident\n\n" +
                "HOW IT WORKS:\n" +
                "• Your seed phrase mathematically generates ALL of your private keys.\n" +
                "• From one seed, you get unlimited addresses across multiple blockchains.\n" +
                "• Anyone with your seed phrase can restore your entire wallet on any device.\n\n" +
                "STORAGE RULES — NON-NEGOTIABLE:\n" +
                "✅ Write it on paper. Multiple copies. Store in different physical locations.\n" +
                "✅ Consider metal backup (fireproof, waterproof) — products like Cryptosteel.\n" +
                "✅ Keep offline. Always. No exceptions.\n" +
                "❌ NEVER photograph it.\n" +
                "❌ NEVER type it into any website, app, or chat — EVER.\n" +
                "❌ NEVER store it in cloud (Google Drive, iCloud, email, notes apps).\n" +
                "❌ NEVER share it with anyone — not support staff, not family, not anyone.\n" +
                "❌ NEVER enter it unless you are RESTORING your wallet on a fresh device.\n\n" +
                "REAL ATTACKS:\n" +
                "• Fake MetaMask support asking for seed phrase — SCAM. Always.\n" +
                "• Clipboard hijackers watching for 12/24 word patterns.\n" +
                "• Fake hardware wallet setup screens asking for existing seed — ATTACK.\n\n" +
                "If someone knows your seed phrase, they own everything in that wallet. Immediately.");

            ai.TrainAI("metamask how to use metamask setup browser wallet",
                "MetaMask is the most popular Ethereum/Web3 wallet. Here's everything you need to know.\n\n" +
                "SETUP:\n" +
                "1. Download ONLY from metamask.io — verify the URL carefully.\n" +
                "2. Install as browser extension (Chrome, Firefox, Brave) or mobile app.\n" +
                "3. Create new wallet → write down seed phrase (offline, on paper).\n" +
                "4. Set a strong password for local device access.\n\n" +
                "WHAT IT DOES:\n" +
                "• Stores ETH and all ERC-20 tokens.\n" +
                "• Connects to DeFi apps, NFT marketplaces, DApps.\n" +
                "• Switch between networks: Ethereum, Polygon, Arbitrum, Optimism, BSC, etc.\n" +
                "• Sign transactions and messages for Web3 apps.\n\n" +
                "ADDING NETWORKS:\n" +
                "• Default: Ethereum Mainnet\n" +
                "• Add others via Settings → Networks or use Chainlist.org\n" +
                "• Each network uses same wallet address but different tokens/assets\n\n" +
                "SECURITY RULES:\n" +
                "• Lock MetaMask when not in use.\n" +
                "• Never connect to unknown sites.\n" +
                "• Revoke unused token approvals regularly (use revoke.cash).\n" +
                "• Use a separate MetaMask account for risky DeFi interactions.\n" +
                "• Always verify transaction details before approving — phishing sites\n" +
                "  show fake amounts or drain approvals.\n\n" +
                "COMMON MISTAKES:\n" +
                "• Approving unlimited token allowances to contracts.\n" +
                "• Connecting to fake DeFi sites (bookmark real ones, don't Google them).\n" +
                "• Importing seed from a phishing prompt.");

            ai.TrainAI("hardware wallet ledger trezor setup use",
                "Hardware wallets are the gold standard for securing significant crypto holdings.\n\n" +
                "HOW THEY WORK:\n" +
                "• Private keys are generated and stored on the physical device.\n" +
                "• Keys NEVER leave the device — even when connected to an infected computer.\n" +
                "• All transactions must be physically confirmed on the device screen.\n" +
                "• Even if your computer is compromised, an attacker can't steal your funds.\n\n" +
                "LEDGER SETUP:\n" +
                "1. Buy ONLY from Ledger.com or authorized resellers. Never secondhand.\n" +
                "2. Check box seal and device for tampering.\n" +
                "3. Install Ledger Live app.\n" +
                "4. Initialize device on the device itself — write seed phrase on the card provided.\n" +
                "5. Set a strong PIN.\n\n" +
                "TREZOR SETUP:\n" +
                "1. Buy from Trezor.io only.\n" +
                "2. Install Trezor Suite.\n" +
                "3. Open source firmware — considered more transparent than Ledger.\n" +
                "4. Trezor Model T has a touchscreen for easier navigation.\n\n" +
                "ADVANCED: PASSPHRASE (25TH WORD):\n" +
                "• An optional extra passphrase added to your seed phrase.\n" +
                "• Creates a completely separate wallet — if someone finds your seed, they still can't\n" +
                "  access funds protected by the passphrase.\n" +
                "• WARNING: If you forget the passphrase, funds are gone. No recovery possible.\n\n" +
                "RED FLAGS — Malicious Hardware Wallets:\n" +
                "• Pre-configured device with seed phrase included in box — SCAM.\n" +
                "• Asking you to enter your existing seed during setup — ATTACK.\n" +
                "• Unboxed or tampered packaging — REFUSE.\n\n" +
                "Rule: A genuine hardware wallet will NEVER ask for your existing seed phrase to set up.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 4: DEFI — DECENTRALIZED FINANCE ─────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("what is defi decentralized finance explained",
                "DeFi is the ecosystem of financial services running on blockchains — without banks.\n\n" +
                "TRADITIONAL FINANCE vs DeFi:\n" +
                "• Bank loan: Application, credit check, approval, paperwork, days/weeks.\n" +
                "• DeFi loan: Connect wallet, deposit collateral, borrow instantly. Minutes.\n\n" +
                "• Stock exchange: Opens 9-5 weekdays. Needs a broker. Nationality-gated.\n" +
                "• DEX: 24/7/365. Permissionless. Anyone with a wallet can trade.\n\n" +
                "KEY DeFi PRIMITIVES:\n\n" +
                "1. DEXs (Decentralized Exchanges):\n" +
                "   • Uniswap, Curve, SushiSwap, dYdX\n" +
                "   • Trade tokens directly from wallet — no sign-up, no KYC\n" +
                "   • Use AMM (Automated Market Maker) model — liquidity pools instead of order books\n\n" +
                "2. Lending/Borrowing:\n" +
                "   • Aave, Compound, MakerDAO\n" +
                "   • Deposit assets, earn interest. Or borrow against your crypto.\n" +
                "   • Over-collateralized: Borrow $100 of DAI by depositing $150 of ETH.\n\n" +
                "3. Yield Farming / Liquidity Mining:\n" +
                "   • Provide liquidity to protocols, earn token rewards.\n" +
                "   • High APYs can be real — or can be unsustainable inflation traps.\n\n" +
                "4. Stablecoins in DeFi:\n" +
                "   • USDC, DAI used for stable-value transactions and lending.\n\n" +
                "5. Liquid Staking:\n" +
                "   • Stake ETH via Lido, get stETH — earns staking rewards while remaining liquid.\n\n" +
                "RISKS:\n" +
                "• Smart contract bugs — billions lost in exploits.\n" +
                "• Impermanent loss as a liquidity provider.\n" +
                "• Rug pulls — developers abandon project and drain funds.\n" +
                "• Oracle manipulation — price feed attacks.\n" +
                "• Liquidation risk if collateral value drops.\n\n" +
                "DeFi is powerful but unforgiving. There is no customer support. Code is law.");

            ai.TrainAI("uniswap how does uniswap work amm liquidity pool",
                "Uniswap is the largest decentralized exchange and the inventor of the AMM model.\n\n" +
                "THE AMM CONCEPT:\n" +
                "Traditional exchange: Buyers/sellers post orders. Matched by price.\n" +
                "AMM: Liquidity pools. Math. No order book needed.\n\n" +
                "HOW UNISWAP WORKS:\n" +
                "• Pairs of tokens are held in pools (e.g., ETH/USDC).\n" +
                "• The formula: x * y = k (constant product formula)\n" +
                "• When you buy ETH: USDC added to pool, ETH removed → price rises.\n" +
                "• When you sell ETH: ETH added, USDC removed → price falls.\n" +
                "• Price is set purely by the ratio of assets in the pool.\n\n" +
                "LIQUIDITY PROVIDERS (LPs):\n" +
                "• Deposit equal value of both tokens into a pool.\n" +
                "• Earn 0.05–1% of every trade through that pool.\n" +
                "• Receive LP tokens representing their share.\n" +
                "• Risk: IMPERMANENT LOSS — if prices diverge significantly, you'd have been\n" +
                "  better off just holding. The loss is 'impermanent' if prices revert.\n\n" +
                "UNISWAP V3:\n" +
                "• Concentrated liquidity: LPs choose a price range.\n" +
                "• 4000x capital efficiency vs V2 — but requires active management.\n" +
                "• Out-of-range positions earn zero fees.\n\n" +
                "USING UNISWAP SAFELY:\n" +
                "• Always access via app.uniswap.org (bookmark it).\n" +
                "• Check token contract address before trading unknown tokens.\n" +
                "• Set slippage tolerance carefully (0.5–1% usually fine; higher = more MEV risk).\n" +
                "• Beware of fake tokens with same symbol as real coins.");

            ai.TrainAI("what is yield farming staking apy apr crypto rewards",
                "Yield farming and staking are ways to earn passive income with crypto.\n\n" +
                "STAKING:\n" +
                "• Lock tokens in a protocol to support network operations or governance.\n" +
                "• Earn rewards paid in the same or different token.\n" +
                "• Types:\n" +
                "  - PoS Network Staking: Validate blocks (ETH: 32 ETH + 4–5% APY)\n" +
                "  - Liquid Staking: Lido, Rocket Pool — no 32 ETH minimum\n" +
                "  - Protocol Staking: Lock tokens in protocol (e.g., stake UNI for rewards)\n\n" +
                "YIELD FARMING:\n" +
                "• Actively move assets between protocols to maximize returns.\n" +
                "• More complex: provide liquidity, earn LP tokens, stake LP tokens elsewhere.\n" +
                "• Example chain: Deposit USDC → earn aUSDC (Aave) → stake aUSDC → earn extra tokens.\n\n" +
                "APY vs APR:\n" +
                "• APR = simple interest (no compounding)\n" +
                "• APY = compound interest (reinvesting rewards)\n" +
                "• 100% APR weekly compounded ≠ 100% APY — the difference is massive at high rates.\n\n" +
                "RED FLAGS IN YIELD:\n" +
                "• APYs above 1000% — almost always unsustainable inflation / rug setup.\n" +
                "• Anonymous teams + unaudited contracts + high APY = classic rug pull recipe.\n" +
                "• 'Deposit and lock' with no exit — check withdraw mechanics BEFORE depositing.\n\n" +
                "IMPERMANENT LOSS (key concept for LPs):\n" +
                "If you provide ETH/USDC liquidity and ETH price doubles, you'd have earned more\n" +
                "by just holding ETH. The difference is impermanent loss. Fees need to cover it.");

            ai.TrainAI("what is a rug pull crypto scam defi exit scam",
                "A rug pull is when developers of a crypto project abandon it and steal all investor funds.\n\n" +
                "HOW IT HAPPENS:\n" +
                "1. Team creates a new token or DeFi protocol.\n" +
                "2. They market it heavily — often with fake partnerships, anonymous team, big promises.\n" +
                "3. Users buy in and deposit funds, driving up price.\n" +
                "4. Developers drain the liquidity pool or dump their pre-mined tokens.\n" +
                "5. Price crashes to zero. Investors lose everything. Team disappears.\n\n" +
                "TYPES OF RUG PULLS:\n" +
                "• Liquidity Pull: Devs remove all liquidity from a DEX pool instantly.\n" +
                "• Dump: Team holds 50%+ of supply and dumps on retail buyers.\n" +
                "• Backdoor: Contract has hidden 'mint' or 'drain' function.\n" +
                "• Slow Rug: Team gradually sells over weeks/months.\n\n" +
                "HOW TO DETECT THEM:\n" +
                "• Check token contract on Etherscan/BSCscan — look for mint functions, owner privileges.\n" +
                "• Use TokenSniffer.com or DEXTools to scan contracts.\n" +
                "• Check liquidity lock — is liquidity locked? For how long?\n" +
                "• Anonymous team + no audit = major red flag.\n" +
                "• Very new token + social media hype + FOMO = be very careful.\n" +
                "• 'Honeypot' test: Can you actually sell the token, or only buy?\n\n" +
                "FAMOUS RUGS:\n" +
                "• Squid Game Token (2021): $3.4M stolen. Sellers were blocked from selling.\n" +
                "• AnubisDAO (2021): $60M stolen in 20 hours.\n" +
                "• Frosties NFT (2022): $1.3M — devs were actually arrested.\n\n" +
                "Rule: If something promises guaranteed returns and uses social pressure — it's a scam.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 5: MAJOR CRYPTOCURRENCIES ───────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("what is solana SOL how does solana work",
                "Solana is a high-performance blockchain designed for speed and low cost.\n\n" +
                "KEY STATS:\n" +
                "• Speed: Up to 65,000 TPS (theoretical), ~3,000–5,000 in practice.\n" +
                "• Block time: ~400 milliseconds.\n" +
                "• Fees: Fractions of a cent per transaction.\n" +
                "• Consensus: Proof of History (PoH) + Proof of Stake hybrid.\n\n" +
                "PROOF OF HISTORY:\n" +
                "• Solana's innovation — creates a cryptographic timestamp for all events.\n" +
                "• Validators don't need to coordinate timing → much faster consensus.\n\n" +
                "ECOSYSTEM:\n" +
                "• Phantom and Backpack wallets are dominant.\n" +
                "• Jupiter is the main DEX aggregator.\n" +
                "• Solana is the #1 chain for memecoins and NFTs (by volume, 2024).\n" +
                "• SPL tokens — Solana's token standard (like ERC-20 on Ethereum).\n\n" +
                "CONCERNS:\n" +
                "• Network outages: Solana has had multiple full network halts.\n" +
                "• More centralized than Ethereum — fewer validators with higher hardware requirements.\n" +
                "• FTX/Alameda Research held large SOL bags — created trust issues in 2022.\n\n" +
                "Solana is fast and cheap but trades some decentralization for performance.\n" +
                "It's the main Ethereum competitor for DeFi and NFTs.");

            ai.TrainAI("what is BNB binance smart chain BSC",
                "BNB Chain (formerly Binance Smart Chain) is Binance's own blockchain.\n\n" +
                "KEY FACTS:\n" +
                "• Created by Binance — the world's largest crypto exchange.\n" +
                "• Fast and cheap: ~3 second blocks, very low fees.\n" +
                "• EVM compatible — MetaMask works with it, Ethereum contracts port easily.\n" +
                "• BNB token: Used for gas fees and benefits on Binance exchange.\n\n" +
                "ECOSYSTEM:\n" +
                "• PancakeSwap: The main DEX (Uniswap equivalent).\n" +
                "• Large DeFi ecosystem but known for scams and cloned protocols.\n\n" +
                "CENTRALIZATION CONCERN:\n" +
                "• Only 21 validators — far fewer than Ethereum (500,000+) or Bitcoin.\n" +
                "• Binance effectively controls the chain.\n" +
                "• Critics argue BSC is not truly decentralized.\n\n" +
                "SECURITY NOTE:\n" +
                "• BSC has been the target of more exploits than almost any other chain.\n" +
                "• Most crypto scams and rug pulls happen on BSC — higher risk ecosystem.\n" +
                "• Always use extra caution with BSC projects.");

            ai.TrainAI("stablecoins usdc usdt dai what are stablecoins",
                "Stablecoins are cryptocurrencies pegged to a stable value — usually 1 USD.\n\n" +
                "TYPES:\n\n" +
                "1. Fiat-Backed (most common):\n" +
                "   • USDT (Tether): Largest by volume. Reserves have been questioned historically.\n" +
                "   • USDC (Circle): More transparent. Audited monthly. Preferred by institutions.\n" +
                "   • BUSD: Binance's stablecoin — being wound down after SEC action.\n" +
                "   • Backed by actual USD in bank accounts.\n\n" +
                "2. Crypto-Backed:\n" +
                "   • DAI (MakerDAO): Over-collateralized by ETH and other crypto.\n" +
                "   • LUSD (Liquity): Only ETH collateral, very decentralized.\n" +
                "   • Risk: If collateral drops sharply, peg can break.\n\n" +
                "3. Algorithmic (DANGEROUS):\n" +
                "   • Terra/LUNA (UST): The most famous failure in crypto history.\n" +
                "   • UST maintained peg via algorithmic relationship with LUNA.\n" +
                "   • In May 2022, the peg broke. UST crashed to nearly $0.\n" +
                "   • LUNA went from $80 to $0.00001. Over $40 billion in value destroyed in days.\n" +
                "   • Never trust algorithmic stablecoins for significant holdings.\n\n" +
                "DEPEGGING RISKS:\n" +
                "• March 2023: USDC briefly depegged to $0.87 when Silicon Valley Bank collapsed.\n" +
                "• Diversify across multiple stablecoins. Nothing is truly riskless in crypto.\n\n" +
                "USE CASES:\n" +
                "• Trading without converting to fiat.\n" +
                "• DeFi lending/borrowing.\n" +
                "• Receiving payments globally without volatility.\n" +
                "• Earning yield in stable assets.");

            ai.TrainAI("what is XRP ripple polkadot cardano chainlink crypto altcoins",
                "Overview of major altcoins beyond Bitcoin and Ethereum:\n\n" +
                "XRP (Ripple):\n" +
                "• Designed for fast, cheap international bank settlements.\n" +
                "• Ripple Labs (company) controls significant XRP supply — centralization debate.\n" +
                "• SEC lawsuit 2020–2023: SEC claimed XRP was an unregistered security.\n" +
                "• Partial court win for Ripple in 2023 — XRP not a security in secondary sales.\n" +
                "• Used by banks for cross-border settlement (Swift alternative).\n\n" +
                "Cardano (ADA):\n" +
                "• Research-driven blockchain, peer-reviewed academic approach.\n" +
                "• Founded by Charles Hoskinson (Ethereum co-founder).\n" +
                "• Smart contract platform — slower development cycle than competitors.\n\n" +
                "Polkadot (DOT):\n" +
                "• Multi-chain network — connects different blockchains.\n" +
                "• Parachains: Independent blockchains plugging into the Polkadot relay chain.\n" +
                "• Founded by Gavin Wood (Ethereum co-founder, created Solidity).\n\n" +
                "Chainlink (LINK):\n" +
                "• Oracle network — provides real-world data to smart contracts.\n" +
                "• Critical infrastructure: ETH price, sports scores, weather, etc. for DeFi.\n" +
                "• Not competing with ETH/SOL — it powers them.\n\n" +
                "Avalanche (AVAX):\n" +
                "• Fast finality (~1 second), subnet architecture for custom blockchains.\n" +
                "• EVM compatible — easy to port Ethereum apps.\n\n" +
                "General advice:\n" +
                "• Most altcoins underperform BTC over long periods.\n" +
                "• The further from Bitcoin/Ethereum, the higher the risk and lower the liquidity.\n" +
                "• Most 'top 100' coins from 2017 no longer exist.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 6: CRYPTO TRADING & ANALYSIS ────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("how to trade crypto technical analysis chart reading",
                "Technical analysis (TA) is reading price charts to predict future moves.\n\n" +
                "CORE CONCEPTS:\n\n" +
                "Support & Resistance:\n" +
                "• Support: Price level where buying historically stops a decline.\n" +
                "• Resistance: Price level where selling historically stops a rise.\n" +
                "• When resistance breaks, it often becomes new support.\n\n" +
                "Trend Analysis:\n" +
                "• Uptrend: Higher highs and higher lows.\n" +
                "• Downtrend: Lower highs and lower lows.\n" +
                "• Sideways/Consolidation: Price moves in a range.\n\n" +
                "Key Indicators:\n" +
                "• Moving Averages (MA/EMA): Smooth price over time. 20, 50, 200 EMA widely used.\n" +
                "• RSI (Relative Strength Index): 0–100 scale. Above 70 = overbought. Below 30 = oversold.\n" +
                "• MACD: Momentum indicator — signal line crossovers show trend changes.\n" +
                "• Bollinger Bands: Volatility bands. Price outside bands often reverts.\n" +
                "• Volume: Confirms moves. High volume breakout = stronger signal.\n\n" +
                "CANDLESTICK PATTERNS:\n" +
                "• Doji: Indecision. Open ≈ Close.\n" +
                "• Hammer: Bullish reversal signal at bottoms.\n" +
                "• Engulfing: Large candle consumes previous — strong reversal signal.\n" +
                "• Death Cross: 50 MA crosses below 200 MA — bearish signal.\n" +
                "• Golden Cross: 50 MA crosses above 200 MA — bullish signal.\n\n" +
                "IMPORTANT REALITY CHECK:\n" +
                "• TA works better on higher timeframes and more liquid assets.\n" +
                "• No indicator is right 100% of the time.\n" +
                "• Most retail traders lose money. The market is adversarial.\n" +
                "• 'Past performance does not guarantee future results' — literally applies here.\n\n" +
                "Best strategy for most people: DCA into BTC/ETH, hold long term.");

            ai.TrainAI("dollar cost averaging DCA investing crypto strategy",
                "DCA (Dollar Cost Averaging) is the most proven low-stress crypto investment strategy.\n\n" +
                "HOW IT WORKS:\n" +
                "• Invest a fixed amount at regular intervals (weekly, monthly) regardless of price.\n" +
                "• Example: $100 every week into BTC, no matter if it's $20k or $80k.\n\n" +
                "WHY IT WORKS:\n" +
                "• You buy more when prices are low, less when high — automatic.\n" +
                "• Removes emotional decision-making (no 'is this the right time?').\n" +
                "• Beats most active trading strategies over 2–5+ year periods.\n" +
                "• Requires almost no time or expertise.\n\n" +
                "DCA MATH EXAMPLE:\n" +
                "Month 1: $100 at $30,000/BTC → 0.00333 BTC\n" +
                "Month 2: $100 at $20,000/BTC → 0.00500 BTC\n" +
                "Month 3: $100 at $25,000/BTC → 0.00400 BTC\n" +
                "Total: $300 invested → 0.01233 BTC\n" +
                "Average cost: $300 / 0.01233 = $24,330/BTC (better than lump sum at $30k)\n\n" +
                "BEST ASSETS FOR DCA:\n" +
                "• Bitcoin (BTC) and Ethereum (ETH) only for most people.\n" +
                "• These have survived multiple 80%+ drawdowns and recovered.\n" +
                "• Most altcoins don't recover — DCA into them can average down to zero.\n\n" +
                "TOOLS:\n" +
                "• Strike: DCA into Bitcoin directly from bank account.\n" +
                "• Swan Bitcoin: Bitcoin-only DCA platform.\n" +
                "• Coinbase, Kraken: Recurring buy features.\n\n" +
                "Rule: Time in the market beats timing the market. Consistency beats prediction.");

            ai.TrainAI("crypto exchanges which exchange is best coinbase binance kraken",
                "Choosing the right exchange matters for security, fees, and legality.\n\n" +
                "TIER 1 EXCHANGES (Most regulated and trusted):\n\n" +
                "Coinbase (US):\n" +
                "• Publicly traded company (NASDAQ: COIN)\n" +
                "• Most regulated US exchange — strong compliance\n" +
                "• Higher fees but extremely trustworthy\n" +
                "• Coinbase Advanced Trade for lower fees\n\n" +
                "Kraken (US):\n" +
                "• Strong security track record — never been hacked\n" +
                "• Good for US and European users\n" +
                "• Offers staking, futures, and margin trading\n\n" +
                "Binance (Global):\n" +
                "• Largest exchange by volume\n" +
                "• Most trading pairs, lowest fees\n" +
                "• Regulatory issues in multiple countries\n" +
                "• Binance.US for American users (limited features)\n\n" +
                "Gemini (US):\n" +
                "• New York-regulated, strong compliance\n" +
                "• Good for institutional and US users\n" +
                "• FDIC insured USD balances\n\n" +
                "EXCHANGES TO AVOID:\n" +
                "• Any exchange without a clear regulatory status\n" +
                "• Exchanges offering impossibly high yields on deposits\n" +
                "• Unlicensed exchanges operating without compliance (see: FTX)\n\n" +
                "EXCHANGE SECURITY PRACTICES:\n" +
                "• Enable 2FA with hardware key or authenticator app (not SMS)\n" +
                "• Whitelist withdrawal addresses\n" +
                "• Use unique strong password\n" +
                "• Verify withdrawal emails come from the real domain\n" +
                "• Never keep large amounts on any exchange long-term\n\n" +
                "FTX LESSON:\n" +
                "FTX was the #2 exchange. Seemed trustworthy. Sam Bankman-Fried stole $8B+\n" +
                "in customer funds. Exchange collapsed overnight. Most customers lost everything.\n" +
                "Always withdraw to self-custody. Never leave more on an exchange than you can lose.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 7: CRYPTO SCAMS — EVERY TYPE ────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("crypto scams types how to spot avoid crypto fraud",
                "Crypto scams cost billions every year. Know every type.\n\n" +
                "1. PHISHING:\n" +
                "• Fake websites that look identical to real exchanges/wallets.\n" +
                "• Sent via email, Discord DM, Twitter, search ads.\n" +
                "• Prevention: Bookmark real sites. Never click links in emails.\n\n" +
                "2. FAKE SUPPORT:\n" +
                "• Someone DMs you claiming to be exchange/wallet support.\n" +
                "• They ask for seed phrase or remote access.\n" +
                "• Reality: Legitimate support NEVER asks for seed phrase. EVER.\n\n" +
                "3. ROMANCE SCAM (Pig Butchering / 杀猪盘):\n" +
                "• Scammer builds romantic relationship over weeks/months.\n" +
                "• Eventually convinces victim to invest in 'their trading platform.'\n" +
                "• Initial withdrawals work. Victim invests more. Then everything is stolen.\n" +
                "• Billions stolen globally each year. Victims often too embarrassed to report.\n\n" +
                "4. GIVEAWAY SCAMS:\n" +
                "• 'Send 0.5 ETH, get 1 ETH back.' Elon Musk / Vitalik verified accounts.\n" +
                "• These accounts are hacked or impersonated.\n" +
                "• No legitimate person will multiply your crypto. Ever.\n\n" +
                "5. PUMP AND DUMP:\n" +
                "• Group artificially pumps low-cap token, then dumps on latecomers.\n" +
                "• Telegrams/Discords promoting 'next 100x gem' — usually pump & dump setup.\n\n" +
                "6. CLIPBOARD HIJACKING:\n" +
                "• Malware monitors clipboard and replaces crypto addresses.\n" +
                "• You copy your wallet address, paste — a different address was inserted.\n" +
                "• Prevention: Always verify first and last 6 characters of pasted address.\n\n" +
                "7. FAKE TOKENS:\n" +
                "• Tokens with same name as real coins (e.g., 'USDT' on a random contract).\n" +
                "• Prevention: Always verify contract address from official sources.\n\n" +
                "8. DRAIN APPROVAL ATTACKS:\n" +
                "• Signing a malicious 'approve' transaction grants unlimited token access.\n" +
                "• One transaction can drain entire wallet.\n" +
                "• Prevention: Use revoke.cash regularly. Never sign unknown approvals.\n\n" +
                "9. CLOUD MINING SCAMS:\n" +
                "• Pay upfront to 'rent' mining power. Returns never materialize.\n" +
                "• Essentially all cloud mining platforms are Ponzis.\n\n" +
                "10. FAKE AIRDROPS:\n" +
                "• 'You have unclaimed tokens!' — leads to phishing site or drain approval.\n" +
                "• Interaction needed to 'claim' = wallet drain mechanism.\n\n" +
                "GOLDEN RULE: If it sounds too good to be true, it is. In crypto, 10x faster.");

            ai.TrainAI("crypto tax how is crypto taxed capital gains",
                "Crypto taxes are real and the IRS (and most tax authorities globally) are paying attention.\n\n" +
                "US TAX TREATMENT:\n" +
                "• The IRS treats cryptocurrency as PROPERTY, not currency.\n" +
                "• Every taxable event generates a gain or loss.\n\n" +
                "TAXABLE EVENTS:\n" +
                "✅ Selling crypto for fiat (USD)\n" +
                "✅ Trading one crypto for another (ETH → BTC)\n" +
                "✅ Using crypto to buy goods/services\n" +
                "✅ Receiving crypto as income (mining, staking rewards, airdrops)\n\n" +
                "NON-TAXABLE EVENTS:\n" +
                "• Buying crypto with fiat\n" +
                "• Transferring between your own wallets\n" +
                "• Holding (no matter how much it gains)\n\n" +
                "SHORT-TERM vs LONG-TERM:\n" +
                "• Held < 1 year: Short-term gains = ordinary income tax rate (up to 37%)\n" +
                "• Held > 1 year: Long-term gains = 0%, 15%, or 20% depending on income\n" +
                "• This is why long-term holding has massive tax advantages.\n\n" +
                "DEFI COMPLEXITY:\n" +
                "• Providing liquidity: Each deposit/withdrawal can be a taxable event.\n" +
                "• Yield farming rewards: Ordinary income when received.\n" +
                "• LP tokens: Cost basis is complex — use tracking software.\n\n" +
                "TOOLS:\n" +
                "• Koinly, TaxBit, CoinTracker, TokenTax — import transaction history and generate reports.\n\n" +
                "KEY WARNING:\n" +
                "• Exchanges report to the IRS. Coinbase sends 1099 forms.\n" +
                "• 'I didn't know' is not a defense. Track everything from day one.\n" +
                "• Consult a crypto-knowledgeable CPA for complex situations.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 8: NFTs & WEB3 ───────────────────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("what are NFTs non fungible tokens how they work",
                "NFTs (Non-Fungible Tokens) are unique digital ownership records on a blockchain.\n\n" +
                "THE CORE CONCEPT:\n" +
                "• Fungible = interchangeable (1 BTC = 1 BTC)\n" +
                "• Non-fungible = unique (this specific token ≠ any other token)\n" +
                "• An NFT is a blockchain record proving who owns a specific digital item.\n\n" +
                "WHAT THEY REPRESENT:\n" +
                "• Digital art and collectibles (most common)\n" +
                "• Gaming items (in-game assets, characters)\n" +
                "• Music and media rights\n" +
                "• Event tickets and memberships\n" +
                "• Real-world asset ownership (emerging use case)\n\n" +
                "IMPORTANT NUANCE:\n" +
                "• The NFT is a RECORD of ownership — not the file itself.\n" +
                "• The actual image/file is usually stored on IPFS or a server.\n" +
                "• If the server goes down, the metadata/image may be gone.\n" +
                "• Owning an NFT does NOT automatically give you copyright on the image.\n\n" +
                "THE NFT LIFECYCLE:\n" +
                "• Minting: Creating a new NFT (paying gas + mint price)\n" +
                "• Trading: Buying/selling on OpenSea, Blur, Magic Eden\n" +
                "• Royalties: Creators can set % paid to them on each secondary sale (increasingly optional)\n\n" +
                "NFTS IN 2023-2024:\n" +
                "• Market collapsed 95%+ from 2021–2022 peak\n" +
                "• Most 2021 'blue chip' NFTs are nearly worthless\n" +
                "• Use cases maturing toward gaming, memberships, ticketing\n\n" +
                "NFT SCAMS:\n" +
                "• Wash trading: Selling to yourself to fake high sale prices\n" +
                "• Fake collections impersonating real ones\n" +
                "• Discord hacks targeting popular NFT communities\n" +
                "• Malicious mint sites with hidden drain approvals");

            ai.TrainAI("what is web3 decentralized internet blockchain based apps",
                "Web3 is the vision of a decentralized internet built on blockchain technology.\n\n" +
                "THE WEB GENERATIONS:\n" +
                "• Web1 (1990s): Read-only internet. Static websites. You consumed content.\n" +
                "• Web2 (2000s-now): Read-write. Social media. You create content — but platforms own it.\n" +
                "  Google, Meta, Amazon control the data, the identity, the infrastructure.\n" +
                "• Web3 (emerging): Read-write-own. You own your data, identity, and digital assets.\n" +
                "  Blockchains replace central servers. Wallets replace usernames/passwords.\n\n" +
                "WEB3 COMPONENTS:\n" +
                "• Self-sovereign identity: Your wallet IS your identity. No company owns it.\n" +
                "• Token ownership: Actual ownership of digital assets (NFTs, tokens, game items).\n" +
                "• DeFi: Financial services without banks or brokers.\n" +
                "• DAOs: Organizations governed by token holders via smart contracts.\n" +
                "• DApps: Applications where logic runs on blockchain, not corporate servers.\n\n" +
                "CRITICISM OF WEB3:\n" +
                "• Still heavily centralized in practice (most use Infura, Alchemy as infrastructure).\n" +
                "• Complex UX — wallet management, gas fees, seed phrases are barriers.\n" +
                "• Speculation has dominated over utility.\n" +
                "• Environmental concerns (less relevant post-Ethereum Merge).\n\n" +
                "REALISTIC OUTLOOK:\n" +
                "Web3 tech is real and will matter — but the 2021 hype was excessive.\n" +
                "The genuine use cases are financial infrastructure, digital ownership, and identity.\n" +
                "The timeline is longer than believers claim but the direction is real.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 9: CRYPTO OPSEC — STAYING SAFE ──────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("crypto opsec operational security how to stay safe protect crypto",
                "Crypto OpSec is the discipline of protecting your holdings from every angle of attack.\n\n" +
                "WALLET SECURITY:\n" +
                "• Large holdings (>$1k): Hardware wallet mandatory.\n" +
                "• Separate wallets for different activities:\n" +
                "  - 'Vault' wallet: Hardware wallet, never interacts with DeFi/dApps.\n" +
                "  - 'Hot' wallet: Small amounts for frequent transactions and DeFi.\n" +
                "  - 'Burner' wallet: New wallet for risky mints or unknown protocols.\n" +
                "• Never reuse addresses — use new addresses per transaction for max privacy.\n\n" +
                "SEED PHRASE STORAGE:\n" +
                "• Paper copy in fireproof safe.\n" +
                "• Metal backup (Cryptosteel, Bilodger) for fire/flood resistance.\n" +
                "• Multiple geographic locations.\n" +
                "• Tell no one where it is (or that it exists).\n" +
                "• Consider dead man's switch plan for inheritance.\n\n" +
                "DEVICE SECURITY:\n" +
                "• Dedicated device for crypto: A laptop/phone used ONLY for crypto.\n" +
                "• Keep software updated.\n" +
                "• Use reputable antivirus/anti-malware.\n" +
                "• Don't install random software or browser extensions.\n" +
                "• Use a hardware security key for exchange 2FA.\n\n" +
                "NETWORK SECURITY:\n" +
                "• Never use public WiFi for crypto transactions.\n" +
                "• Use a reputable VPN (Mullvad or ProtonVPN) for privacy.\n" +
                "• Consider dedicated home network segment for crypto devices.\n\n" +
                "SOCIAL ENGINEERING DEFENSE:\n" +
                "• Don't publicly brag about holdings.\n" +
                "• Don't reveal which exchanges you use to strangers.\n" +
                "• '$5 wrench attack': Someone can physically threaten you for keys.\n" +
                "  Solution: Plausible deniability — keep small 'decoy' wallet with some funds.\n\n" +
                "TRANSACTION HABITS:\n" +
                "• Always verify receiving address first 4 and last 4 characters after pasting.\n" +
                "• Send a test transaction for large transfers.\n" +
                "• Use revoke.cash monthly to remove unused token approvals.\n" +
                "• Check Etherscan before signing any contract interaction.\n\n" +
                "PRIVACY:\n" +
                "• Bitcoin/Ethereum are pseudonymous, NOT anonymous.\n" +
                "• All transactions are public — chain analysis can trace movement.\n" +
                "• Use privacy best practices: avoid address reuse, consider privacy tools if needed.\n" +
                "• KYC exchanges link your identity to on-chain addresses permanently.");

            ai.TrainAI("crypto privacy bitcoin privacy monero privacy coins",
                "Crypto privacy is more complex than most people realize.\n\n" +
                "BITCOIN PRIVACY REALITY:\n" +
                "• ALL Bitcoin transactions are permanently public on the blockchain.\n" +
                "• Chain analysis firms (Chainalysis, Elliptic) can trace movement.\n" +
                "• When you KYC on an exchange, your identity links to those addresses.\n" +
                "• 'Taint': Once an address is linked to you, all connected addresses can be traced.\n\n" +
                "BITCOIN PRIVACY IMPROVEMENTS:\n" +
                "• Avoid address reuse: New address per transaction.\n" +
                "• Lightning Network: Off-chain payments, harder to trace.\n" +
                "• Coin selection: Use wallet with manual UTXO control.\n" +
                "• CoinJoin: Mix transactions with other users (Wasabi Wallet, JoinMarket).\n\n" +
                "MONERO (XMR) — TRUE PRIVACY COIN:\n" +
                "• Ring signatures: Hide the sender among decoy inputs.\n" +
                "• Stealth addresses: One-time address for each transaction.\n" +
                "• RingCT: Hides transaction amount.\n" +
                "• By default, ALL transactions are private. Public blockchain is unreadable.\n" +
                "• Tradeoff: Harder to verify supply, some exchange delistings due to regulations.\n\n" +
                "ZCASH (ZEC):\n" +
                "• Optional privacy — shielded vs. transparent transactions.\n" +
                "• Uses zk-SNARKs for privacy when chosen.\n" +
                "• Most ZEC transactions are actually unshielded — privacy is opt-in.\n\n" +
                "ETHEREUM PRIVACY:\n" +
                "• Worse than Bitcoin — contract interactions reveal more context.\n" +
                "• Tornado Cash was the main mixer — sanctioned by OFAC in 2022.\n" +
                "• Using Tornado Cash after sanctions = legal risk in the US.\n\n" +
                "IMPORTANT NOTE:\n" +
                "Privacy is a fundamental human right. Using privacy tools is legal in most places.\n" +
                "However, using them to evade taxes or launder money is illegal and traceable.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 10: BLOCKCHAIN FUNDAMENTALS ─────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("how does blockchain work blockchain fundamentals",
                "A blockchain is a distributed ledger — a database shared across thousands of computers simultaneously.\n\n" +
                "THE BLOCK:\n" +
                "Each block contains:\n" +
                "• Block header: Version, timestamp, difficulty target, nonce.\n" +
                "• Previous block's hash: This is what chains them together.\n" +
                "• Merkle root: A hash of all transactions in this block.\n" +
                "• Transactions: The actual data.\n\n" +
                "THE CHAIN:\n" +
                "• Each block references the hash of the previous block.\n" +
                "• Changing any historical block changes its hash — which breaks all subsequent blocks.\n" +
                "• To alter history, you'd need to redo proof of work for ALL subsequent blocks.\n" +
                "• With Bitcoin's hash rate, this is computationally impossible.\n\n" +
                "MERKLE TREES:\n" +
                "• Transactions hashed in pairs, up to a single 'Merkle root' in the block header.\n" +
                "• Allows efficient verification: Prove a transaction is in a block without downloading the whole block (SPV).\n\n" +
                "CONSENSUS MECHANISMS:\n" +
                "• Proof of Work (Bitcoin): Computational competition. Most energy-intensive, most secure.\n" +
                "• Proof of Stake (Ethereum): Validators lock capital. More energy efficient. Newer.\n" +
                "• Delegated PoS (EOS, TRON): Token holders vote for validators. More centralized.\n" +
                "• Proof of History (Solana): Cryptographic timestamps for ordering events.\n" +
                "• Proof of Authority: Pre-approved validators. Centralized but fast. Used in private chains.\n\n" +
                "THE TRILEMMA:\n" +
                "Blockchains can only optimize two of three:\n" +
                "• Decentralization\n" +
                "• Security\n" +
                "• Scalability\n" +
                "Bitcoin: Decentralized + Secure (not scalable on base layer)\n" +
                "BSC: Secure + Scalable (not decentralized)\n" +
                "Layer 2s try to solve scalability without compromising the base layer.");

            ai.TrainAI("layer 2 solutions rollups arbitrum optimism zkEVM",
                "Layer 2 solutions scale blockchains by moving computation off-chain.\n\n" +
                "THE PROBLEM:\n" +
                "Ethereum mainnet: ~15–30 TPS, $1–50 gas fees during peak.\n" +
                "This is too slow and expensive for mass adoption.\n\n" +
                "LAYER 2 APPROACH:\n" +
                "• Process transactions on a faster, cheaper layer.\n" +
                "• Periodically post compressed proof/data back to Ethereum (the 'settlement layer').\n" +
                "• Inherits Ethereum's security while being dramatically faster/cheaper.\n\n" +
                "OPTIMISTIC ROLLUPS:\n" +
                "• Assumes transactions are valid by default ('optimistic').\n" +
                "• Anyone can challenge invalid transactions during a fraud proof window (~7 days).\n" +
                "• Result: ~7 day withdrawal delay back to mainnet.\n" +
                "• Examples: Arbitrum (largest L2 by TVL), Optimism, Base (Coinbase's L2)\n" +
                "• Costs: 10–100x cheaper than mainnet.\n\n" +
                "ZK ROLLUPS (Zero-Knowledge Rollups):\n" +
                "• Use cryptographic proofs (ZK-SNARKs or ZK-STARKs) to prove validity.\n" +
                "• Withdrawals are fast — proof is verified instantly.\n" +
                "• More complex to build but technically superior.\n" +
                "• Examples: zkSync Era, StarkNet, Polygon zkEVM, Scroll\n\n" +
                "LAYER 2 SECURITY CONSIDERATIONS:\n" +
                "• Sequencer risk: Most L2s have a single sequencer (centralization risk).\n" +
                "• Bridge risk: Bridging assets introduces smart contract risk.\n" +
                "• Most L2 bridges are the largest smart contract risk in the ecosystem.\n" +
                "• Use official bridges for large amounts; third-party bridges for small.\n\n" +
                "THE FUTURE:\n" +
                "ZK proofs will likely become the standard — faster finality and better security.\n" +
                "Ethereum is building toward being a 'settlement layer' for hundreds of L2s.");
        }

       
        /// <summary>
        /// Onyx AI — FULL Crypto & Blockchain Master Training
        /// Covers: Bitcoin, Ethereum, DeFi, NFTs, wallets, exchanges, trading,
        /// tokenomics, consensus, Layer 2, regulation, tax, and advanced concepts.
        /// </summary>
        public static class OnyxTrainingCrypto_FULL
        {
            public static void Load(AIEducatorPanel ai)
            {
                // ════════════════════════════════════════════════════════════════
                // ── SECTION 1: BITCOIN — EVERYTHING ──────────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("what is bitcoin how does bitcoin work",
                    "Bitcoin (BTC) is the first decentralized cryptocurrency, created in 2009 by the pseudonymous Satoshi Nakamoto.\n\n" +
                    "CORE CONCEPT:\n" +
                    "• Digital money that operates without banks or governments.\n" +
                    "• Peer-to-peer: Send value directly to anyone in the world.\n" +
                    "• Trustless: Math and code replace trust in institutions.\n" +
                    "• Permissionless: No one can stop you from using it.\n" +
                    "• Censorship-resistant: No entity can freeze or seize Bitcoin.\n\n" +
                    "THE BLOCKCHAIN:\n" +
                    "• A chain of blocks, each containing transactions.\n" +
                    "• Each block references the hash of the previous block — tampering breaks the chain.\n" +
                    "• Distributed across thousands of nodes — no single point of failure.\n" +
                    "• Public: Anyone can view every transaction ever made.\n" +
                    "• Immutable: Once confirmed, transactions cannot be reversed.\n\n" +
                    "HOW A TRANSACTION WORKS:\n" +
                    "1. Alice wants to send 1 BTC to Bob.\n" +
                    "2. Alice signs the transaction with her private key.\n" +
                    "3. Transaction broadcast to the Bitcoin network.\n" +
                    "4. Miners pick it up, validate it, include in a block.\n" +
                    "5. Block is mined (proof of work solved).\n" +
                    "6. Block added to the chain — transaction confirmed.\n" +
                    "7. After 6 confirmations (~60 min), considered irreversible.\n\n" +
                    "SUPPLY:\n" +
                    "• Hard cap: 21 million BTC. Will never exceed this.\n" +
                    "• ~19.7M currently in circulation (as of 2024).\n" +
                    "• Last Bitcoin will be mined ~2140.\n" +
                    "• Halvings every 210,000 blocks (~4 years): Block reward halves.\n" +
                    "  2009: 50 BTC/block → 2012: 25 → 2016: 12.5 → 2020: 6.25 → 2024: 3.125\n" +
                    "• Built-in deflationary model: Decreasing supply growth + increasing demand = price pressure up.\n\n" +
                    "BITCOIN SCRIPT:\n" +
                    "• Bitcoin has a simple scripting language for transaction conditions.\n" +
                    "• P2PKH: Pay to Public Key Hash — most common.\n" +
                    "• P2SH: Pay to Script Hash — enables multisig.\n" +
                    "• P2WPKH / P2WSH: SegWit outputs — lower fees.\n" +
                    "• Taproot (2021): Improves privacy and smart contract capability.\n\n" +
                    "LIGHTNING NETWORK:\n" +
                    "• Layer 2 payment channel network built on top of Bitcoin.\n" +
                    "• Near-instant transactions with near-zero fees.\n" +
                    "• Works by opening payment channels between users.\n" +
                    "• Routing: Payments can route through multiple nodes.\n" +
                    "• Powers microtransactions impractical on mainchain.\n" +
                    "• Limitations: Requires online presence, channel liquidity management.\n\n" +
                    "FORKS:\n" +
                    "• Soft fork: Backward compatible rule change (SegWit, Taproot).\n" +
                    "• Hard fork: Incompatible change — splits the chain.\n" +
                    "• Bitcoin Cash (BCH): 2017 fork — increased block size to 8MB.\n" +
                    "• Bitcoin SV (BSV): 2018 fork from BCH — even larger blocks.\n" +
                    "• Original Bitcoin chain (BTC) remains dominant by every metric.\n\n" +
                    "COMMON MISCONCEPTIONS:\n" +
                    "• 'Bitcoin is anonymous' — FALSE. It's pseudonymous. Transactions are public.\n" +
                    "• 'Bitcoin has no value' — FALSE. It has value because people agree it does, like gold.\n" +
                    "• 'Bitcoin can be hacked' — Network has never been hacked. Exchange hacks ≠ Bitcoin hack.\n" +
                    "• 'Quantum computers will break Bitcoin' — Valid concern, being worked on. Not imminent.");

                ai.TrainAI("bitcoin mining proof of work how mining works",
                    "Bitcoin mining is the process that secures the network and creates new Bitcoin.\n\n" +
                    "PROOF OF WORK (PoW):\n" +
                    "• Miners compete to find a number (nonce) that makes the block hash start with N zeros.\n" +
                    "• Hash: SHA-256 algorithm. Output is a 256-bit number.\n" +
                    "• Finding the correct nonce requires trillions of guesses — brute force computation.\n" +
                    "• First miner to find valid hash broadcasts the block and earns the reward.\n" +
                    "• Difficulty adjusts every 2016 blocks (~2 weeks) to target 10-min block time.\n\n" +
                    "MINING ECONOMICS:\n" +
                    "• Revenue = Block reward + Transaction fees.\n" +
                    "• Block reward (2024): 3.125 BTC (~$200,000 at $64K BTC).\n" +
                    "• Transaction fees increasingly important as block reward halves.\n" +
                    "• Costs: Hardware (ASICs), electricity, cooling, facility.\n" +
                    "• Break-even depends heavily on electricity cost. Miners chase cheap power.\n\n" +
                    "ASIC MINERS:\n" +
                    "• Application-Specific Integrated Circuit — designed only for SHA-256 hashing.\n" +
                    "• Current gen: Bitmain Antminer S21 (~200 TH/s), MicroBT Whatsminer M60.\n" +
                    "• GPU mining Bitcoin is completely uncompetitive today.\n" +
                    "• ASICs become obsolete quickly as new generations release.\n\n" +
                    "MINING POOLS:\n" +
                    "• Solo mining has extremely low probability of success.\n" +
                    "• Pools combine hashrate — more consistent, smaller rewards.\n" +
                    "• Major pools: Foundry USA, AntPool, F2Pool, ViaBTC, Binance Pool.\n" +
                    "• Pool operator takes 1-3% fee.\n" +
                    "• Mining pool ≠ mining farm. Pool is coordination, farm is physical.\n\n" +
                    "HASH RATE & DIFFICULTY:\n" +
                    "• Total Bitcoin hash rate (2024): ~600 EH/s (ExaHashes per second).\n" +
                    "• 1 EH/s = 1,000,000,000,000,000,000 hash attempts per second.\n" +
                    "• Higher hash rate = more secure network.\n" +
                    "• 51% attack: If one entity controls >50% hash rate, can rewrite recent transactions.\n" +
                    "  Cost of attacking Bitcoin: Billions of dollars + would destroy the asset's value.\n\n" +
                    "ENERGY DEBATE:\n" +
                    "• Bitcoin uses ~150 TWh/year (similar to some medium-sized countries).\n" +
                    "• Critics: Energy waste. Supporters: Pays for security, uses stranded energy.\n" +
                    "• Growing % of mining uses renewable energy (estimates 50-70%).\n" +
                    "• Mining can monetize otherwise wasted energy (flared gas, excess hydro).");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 2: ETHEREUM — EVERYTHING ─────────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("what is ethereum how does ethereum work smart contracts",
                    "Ethereum is a decentralized programmable blockchain platform. Created by Vitalik Buterin, launched 2015.\n\n" +
                    "THE KEY DIFFERENCE FROM BITCOIN:\n" +
                    "• Bitcoin: Programmable money (limited scripts).\n" +
                    "• Ethereum: World computer — any program can run on it.\n" +
                    "• Smart contracts: Self-executing code stored on the blockchain.\n" +
                    "  No intermediary needed. Code is law — it runs exactly as written.\n\n" +
                    "SMART CONTRACTS:\n" +
                    "• Programs that run on the Ethereum Virtual Machine (EVM).\n" +
                    "• Written in Solidity (main language), Vyper, or Yul.\n" +
                    "• Deployed to the blockchain — immutable once deployed.\n" +
                    "• Execute automatically when conditions are met.\n" +
                    "• Use cases: Token issuance, DeFi, NFTs, DAOs, games, everything.\n\n" +
                    "ETH (ETHER):\n" +
                    "• Native currency of Ethereum.\n" +
                    "• Used to pay gas fees (transaction costs).\n" +
                    "• No hard cap (unlike Bitcoin) — but EIP-1559 burns fees.\n" +
                    "  Post-merge + high activity can make ETH deflationary.\n\n" +
                    "GAS:\n" +
                    "• Every computation on Ethereum costs gas.\n" +
                    "• Simple ETH transfer: ~21,000 gas.\n" +
                    "• Complex DeFi transaction: 100,000–500,000+ gas.\n" +
                    "• Gas price in Gwei (1 Gwei = 0.000000001 ETH).\n" +
                    "• EIP-1559 (2021): Base fee (burned) + Priority fee (to validators).\n" +
                    "• Fee = Gas used × (Base fee + Priority fee).\n\n" +
                    "THE MERGE (2022):\n" +
                    "• Ethereum switched from Proof of Work to Proof of Stake.\n" +
                    "• Energy consumption dropped ~99.95%.\n" +
                    "• Miners replaced by validators.\n" +
                    "• Validators stake 32 ETH minimum to participate.\n" +
                    "• If validator cheats/goes offline: Slashing (partial loss of stake).\n\n" +
                    "ETHEREUM PROOF OF STAKE:\n" +
                    "• Validators selected randomly (weighted by stake) to propose blocks.\n" +
                    "• Committees of validators attest (vote for) block validity.\n" +
                    "• Finality: After 2 epochs (~12.8 minutes) blocks are finalized.\n" +
                    "• ~900,000+ validators active on mainnet (2024).\n" +
                    "• Staking APY: ~3.5–5% depending on total staked amount.\n\n" +
                    "ERC STANDARDS:\n" +
                    "• ERC-20: Fungible tokens (USDC, LINK, UNI — all ERC-20).\n" +
                    "• ERC-721: Non-fungible tokens (NFTs — each token unique).\n" +
                    "• ERC-1155: Multi-token standard (both fungible and non-fungible).\n" +
                    "• ERC-4626: Tokenized vault standard (DeFi yield vaults).\n\n" +
                    "ETHEREUM ROADMAP:\n" +
                    "• The Surge: Scaling via sharding and rollup support.\n" +
                    "• The Scourge: Anti-censorship and MEV resistance.\n" +
                    "• The Verge: Verkle trees for stateless clients.\n" +
                    "• The Purge: Remove historical data burden.\n" +
                    "• The Splurge: Miscellaneous improvements.");

                ai.TrainAI("ethereum layer 2 rollups scaling solutions",
                    "Ethereum's mainnet is expensive and slow (~15 TPS). Layer 2s solve this.\n\n" +
                    "WHY LAYER 2:\n" +
                    "• L1 Ethereum: ~15 transactions/second. Expensive during congestion.\n" +
                    "• L2 goal: 1000–100,000+ TPS with much lower fees.\n" +
                    "• Security: Inherit Ethereum's security while processing off-chain.\n\n" +
                    "OPTIMISTIC ROLLUPS:\n" +
                    "• Assume transactions are valid by default (optimistic).\n" +
                    "• Batch transactions, post compressed data to L1.\n" +
                    "• Fraud proofs: 7-day challenge window where fraud can be proven.\n" +
                    "• Withdrawal delay: 7 days (mitigated by liquidity providers).\n" +
                    "• Examples: Optimism (OP), Arbitrum (ARB), Base.\n" +
                    "• Cost: ~10–50x cheaper than L1. Speed: 1–2 second confirmations.\n\n" +
                    "ZK ROLLUPS (Zero-Knowledge):\n" +
                    "• Use cryptographic proofs (ZK proofs) to validate every batch.\n" +
                    "• No challenge period — validity proven mathematically.\n" +
                    "• Fast finality (minutes). No withdrawal delay.\n" +
                    "• More complex to implement — EVM compatibility was hard.\n" +
                    "• Examples: zkSync Era, StarkNet, Polygon zkEVM, Scroll.\n" +
                    "• zkEVM: ZK rollup that's compatible with existing Ethereum tools.\n\n" +
                    "SIDECHAINS:\n" +
                    "• Separate blockchains connected to Ethereum via bridge.\n" +
                    "• Own security — NOT secured by Ethereum.\n" +
                    "• Examples: Polygon PoS (largest), Gnosis Chain.\n" +
                    "• Faster and cheaper but different security model.\n\n" +
                    "STATE CHANNELS:\n" +
                    "• Open channel between parties, transact off-chain, close to settle.\n" +
                    "• Best for repeated transactions between same parties.\n" +
                    "• Lightning Network is Bitcoin's version.\n" +
                    "• Raiden Network: Ethereum state channels.\n\n" +
                    "BRIDGES:\n" +
                    "• Move assets between L1 and L2, or between different L2s.\n" +
                    "• Official bridges: Secured by destination chain's smart contracts.\n" +
                    "• Third-party bridges: Often faster but different security models.\n" +
                    "• Bridge hacks: $2B+ lost in bridge exploits (Ronin, Wormhole, Nomad).\n" +
                    "• Bridge security is one of the biggest risk areas in crypto.\n\n" +
                    "L2 ECONOMICS:\n" +
                    "• L2 revenue = L2 transaction fees - L1 data posting costs.\n" +
                    "• EIP-4844 (Dencun upgrade 2024): Proto-danksharding — L1 data 10x cheaper.\n" +
                    "  Dramatically reduced L2 fees — now often <$0.01 per transaction.\n" +
                    "• L2 tokens: OP, ARB — governance + potential fee capture.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 3: DeFi — EVERYTHING ─────────────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("defi decentralized finance how defi works",
                    "DeFi (Decentralized Finance) replicates financial services using smart contracts.\n\n" +
                    "CORE PRINCIPLE:\n" +
                    "• Replace banks, brokers, exchanges with code.\n" +
                    "• Non-custodial: You control your own assets.\n" +
                    "• Permissionless: No KYC, no approval needed.\n" +
                    "• Composable: DeFi protocols combine like Lego blocks.\n" +
                    "• Transparent: All code and transactions are public.\n\n" +
                    "DECENTRALIZED EXCHANGES (DEXs):\n" +
                    "• Trade tokens without a centralized intermediary.\n" +
                    "• Automated Market Maker (AMM) model: Liquidity pools replace order books.\n" +
                    "• Uniswap: Largest DEX. Constant product formula: x * y = k.\n" +
                    "  Price is determined by ratio of tokens in pool.\n" +
                    "• Curve Finance: Specialized for stablecoin swaps (low slippage).\n" +
                    "• dYdX: Perpetual futures DEX (order book model).\n" +
                    "• GMX: Perpetual trading with liquidity pool as counterparty.\n\n" +
                    "LIQUIDITY POOLS & PROVIDING:\n" +
                    "• Liquidity Providers (LPs) deposit token pairs into pools.\n" +
                    "• Earn trading fees proportional to their share.\n" +
                    "• Impermanent Loss (IL): Loss vs holding when prices diverge.\n" +
                    "  If token doubles in price, LP position is worth less than just holding.\n" +
                    "  'Impermanent' if price returns to entry. 'Permanent' if price stays diverged.\n" +
                    "• Concentrated liquidity (Uniswap v3): LPs specify price range.\n" +
                    "  More capital efficient but requires active management.\n\n" +
                    "LENDING & BORROWING:\n" +
                    "• Aave, Compound: Deposit to earn interest. Borrow against collateral.\n" +
                    "• Over-collateralized: Must deposit >150% of borrow amount.\n" +
                    "  Why? Crypto is volatile. Protects lenders.\n" +
                    "• Liquidation: If collateral value drops below threshold, gets liquidated.\n" +
                    "• Flash loans: Borrow unlimited funds — must return in same transaction.\n" +
                    "  No collateral needed. Used for arbitrage, liquidations, collateral swaps.\n" +
                    "  Infamous for exploits when protocols have price oracle vulnerabilities.\n\n" +
                    "YIELD FARMING / LIQUIDITY MINING:\n" +
                    "• Protocols incentivize liquidity by distributing governance tokens.\n" +
                    "• APY can be very high early (inflated by token emissions).\n" +
                    "• Risks: Smart contract bugs, IL, token inflation, rug pulls.\n" +
                    "• 'Chasing yield' without understanding risks = how people get wrecked.\n\n" +
                    "STABLECOINS IN DeFi:\n" +
                    "• USDC/USDT: Centralized, fiat-backed. Most liquid.\n" +
                    "• DAI: Decentralized, over-collateralized by crypto (MakerDAO).\n" +
                    "• FRAX: Partially algorithmic stablecoin.\n" +
                    "• UST (Terra): Algorithmic — COLLAPSED in 2022. $40B wiped out.\n" +
                    "  Lesson: Algorithmic stablecoins without real backing are extremely risky.\n\n" +
                    "DeFi RISKS:\n" +
                    "• Smart contract bugs: Code is public — hackers look for exploits.\n" +
                    "• Oracle manipulation: Price feeds can be manipulated.\n" +
                    "• Economic design flaws: Some models are inherently unstable.\n" +
                    "• Composability risk: One protocol failing cascades to others.\n" +
                    "• Admin key risk: Protocol can be changed/rugged by team.\n" +
                    "• Gas costs: Complex transactions can cost $50-500 on mainnet.\n\n" +
                    "MAJOR DeFi HACKS (learning from losses):\n" +
                    "• Poly Network (2021): $611M hack — biggest ever, attacker returned most.\n" +
                    "• Ronin Bridge (2022): $625M — North Korea linked.\n" +
                    "• Wormhole (2022): $320M bridge hack.\n" +
                    "• Euler Finance (2023): $197M flash loan attack — most returned.\n" +
                    "• Total stolen from DeFi (2016-2024): $8B+.");

                ai.TrainAI("uniswap automated market maker AMM explained",
                    "Uniswap revolutionized trading with the AMM model. Here's how it works:\n\n" +
                    "THE CONSTANT PRODUCT FORMULA:\n" +
                    "• x * y = k (the key equation)\n" +
                    "• x = amount of Token A in pool\n" +
                    "• y = amount of Token B in pool\n" +
                    "• k = constant (must stay the same after trades)\n\n" +
                    "EXAMPLE:\n" +
                    "• Pool: 100 ETH + 200,000 USDC. k = 20,000,000\n" +
                    "• Trader buys 10 ETH:\n" +
                    "  New ETH amount = 100 - 10 = 90\n" +
                    "  New USDC amount = 20,000,000 / 90 = 222,222\n" +
                    "  Trader paid 222,222 - 200,000 = 22,222 USDC for 10 ETH\n" +
                    "  Price per ETH = $2,222 (was $2,000 — price impact!)\n" +
                    "• Larger trades relative to pool size = more price impact (slippage).\n\n" +
                    "SLIPPAGE:\n" +
                    "• The difference between expected price and execution price.\n" +
                    "• Larger trades in smaller pools = more slippage.\n" +
                    "• Slippage tolerance: Set maximum acceptable slippage (0.5%, 1%, 5%).\n" +
                    "  Higher tolerance = transaction more likely to succeed but worse price.\n\n" +
                    "UNISWAP V2 vs V3:\n" +
                    "• V2: Liquidity spread across entire price range 0 to ∞.\n" +
                    "  Simple, passive, but most capital unused at any given price.\n" +
                    "• V3: Concentrated liquidity — LPs specify price range.\n" +
                    "  10x+ capital efficiency if price stays in range.\n" +
                    "  Earns more fees but requires active management.\n" +
                    "  If price exits range, LP earns zero fees.\n\n" +
                    "MEV (Maximal Extractable Value):\n" +
                    "• Bots front-run transactions: See pending trade, insert their own first.\n" +
                    "• Sandwich attack: Buy before you, sell after you — you get worse price.\n" +
                    "• Flashbots: MEV mitigation infrastructure.\n" +
                    "• Private RPCs: Submit transactions directly to block builders.\n\n" +
                    "FEES:\n" +
                    "• Uniswap V3 fee tiers: 0.01%, 0.05%, 0.3%, 1%.\n" +
                    "• Stable pairs use 0.01-0.05%. Volatile pairs use 0.3-1%.\n" +
                    "• All fees go to LPs (Uniswap has not yet activated protocol fees).");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 4: WALLETS, KEYS & SECURITY ──────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("crypto wallets private keys seed phrases how wallets work",
                    "Understanding wallets is critical. Most crypto losses come from wallet mistakes.\n\n" +
                    "WHAT IS A CRYPTO WALLET:\n" +
                    "• A wallet doesn't store crypto — it stores your KEYS.\n" +
                    "• Crypto lives on the blockchain. Keys let you access and move it.\n" +
                    "• Lose your keys → lose your crypto. No password recovery. No support desk.\n\n" +
                    "PRIVATE KEY:\n" +
                    "• 256-bit random number. Looks like: 7b4c3f9e2a1d8f5b...\n" +
                    "• Whoever has the private key controls the funds. NEVER share.\n" +
                    "• One private key → One Ethereum/Bitcoin address.\n\n" +
                    "PUBLIC KEY & ADDRESS:\n" +
                    "• Public key derived from private key via elliptic curve math (ECDSA).\n" +
                    "• Address derived from public key via hashing.\n" +
                    "• Ethereum: 0x... (42 chars). Bitcoin: bc1... or 1... (26-35 chars).\n" +
                    "• Safe to share — this is your 'receive address.'\n\n" +
                    "SEED PHRASE (MNEMONIC):\n" +
                    "• 12 or 24 random words (BIP-39 standard): 'apple brave cloud dinner...'\n" +
                    "• Human-readable backup of your master private key.\n" +
                    "• Can generate thousands of private keys from one seed.\n" +
                    "• MUST BE KEPT SECRET AND OFFLINE. Never type online. Never in cloud storage.\n" +
                    "• Anyone with your seed phrase has ALL your funds.\n\n" +
                    "HD WALLETS (Hierarchical Deterministic):\n" +
                    "• BIP-32/44 standard: One seed generates a tree of key pairs.\n" +
                    "• Derivation path: m/44'/60'/0'/0/0 = first Ethereum address.\n" +
                    "• m/44'/0'/0'/0/0 = first Bitcoin address.\n" +
                    "• Different paths = different blockchains from same seed.\n\n" +
                    "WALLET TYPES:\n\n" +
                    "Hot Wallets (connected to internet):\n" +
                    "• Software: MetaMask (browser), Trust Wallet (mobile), Rainbow, Exodus.\n" +
                    "• Convenient for frequent use. Less secure.\n" +
                    "• Vulnerable to: Malware, phishing, clipboard hijacking, browser extensions.\n\n" +
                    "Cold Wallets (offline):\n" +
                    "• Hardware: Ledger (Nano X/S+), Trezor (Model T/One), Coldcard (Bitcoin).\n" +
                    "• Private keys never leave the device. Sign transactions offline.\n" +
                    "• Most secure for significant holdings.\n" +
                    "• Still vulnerable to: Supply chain attacks, physical theft, seed phrase exposure.\n\n" +
                    "Paper Wallets:\n" +
                    "• Print private key and address on paper.\n" +
                    "• Secure if generated offline, stored properly.\n" +
                    "• Fragile — paper burns, water damages, fades.\n\n" +
                    "CUSTODIAL vs NON-CUSTODIAL:\n" +
                    "• Custodial (exchange wallet): They hold your keys.\n" +
                    "  'Not your keys, not your coins.'\n" +
                    "  Risk: Exchange hacks, insolvency (FTX, Celsius, BlockFi — all failed).\n" +
                    "• Non-custodial: You hold your keys. Full responsibility.\n" +
                    "  MetaMask, hardware wallets, paper wallets.\n\n" +
                    "MULTISIG:\n" +
                    "• Require M of N keys to authorize transaction (e.g., 2-of-3).\n" +
                    "• Used by: Exchanges, DAOs, institutional investors, high-net-worth.\n" +
                    "• Gnosis Safe: Most popular multisig wallet on Ethereum.\n" +
                    "• Bitcoin multisig: Native with P2SH and Taproot.\n\n" +
                    "WALLET SECURITY BEST PRACTICES:\n" +
                    "• Seed phrase: Write on metal (fireproof). Multiple copies in separate locations.\n" +
                    "• Never store seed phrase digitally — not cloud, not photo, not email.\n" +
                    "• Hardware wallet for anything >$1,000.\n" +
                    "• Separate hot wallet for DeFi — never use primary wallet for risky interactions.\n" +
                    "• Verify addresses: Check first and last 4 characters at minimum.\n" +
                    "• Never sign transactions you don't understand fully.");

                ai.TrainAI("metamask how to use setup security tips",
                    "MetaMask is the most popular Ethereum wallet. Here's everything about it:\n\n" +
                    "SETUP:\n" +
                    "1. Download only from metamask.io — beware fake MetaMask extensions.\n" +
                    "2. Create new wallet → Set strong password (this encrypts local vault only).\n" +
                    "3. Write down seed phrase — 12 words. Never share. Store offline.\n" +
                    "4. Confirm seed phrase — MetaMask tests you know it.\n" +
                    "5. Your Ethereum address is now ready (starts with 0x...).\n\n" +
                    "ADDING NETWORKS:\n" +
                    "• Default: Ethereum Mainnet.\n" +
                    "• Adding L2s: Settings → Networks → Add Network → Enter RPC details.\n" +
                    "• Or use chainlist.org — adds networks with one click.\n" +
                    "• Common networks: Arbitrum One (42161), Optimism (10), Base (8453),\n" +
                    "  Polygon (137), BNB Smart Chain (56).\n\n" +
                    "IMPORTING TOKENS:\n" +
                    "• ETH shows automatically. ERC-20 tokens need importing.\n" +
                    "• Import Tokens → Paste contract address.\n" +
                    "• Or use dApp — they often add tokens automatically.\n\n" +
                    "TRANSACTION TYPES:\n" +
                    "• Send: Transfer ETH or tokens to address.\n" +
                    "• Contract interaction: Approve, swap, stake, etc.\n" +
                    "• Always review: Contract address, amount, gas fee.\n\n" +
                    "GAS SETTINGS:\n" +
                    "• Gas limit: Maximum gas units you'll pay (don't reduce too much — transaction fails).\n" +
                    "• Base fee: Set by network (you can't change this).\n" +
                    "• Priority fee (tip): What you pay validators. Higher = faster inclusion.\n" +
                    "• Edit → Advanced → Set custom values for low-congestion savings.\n\n" +
                    "SECURITY TIPS:\n" +
                    "• Never enter seed phrase on any website ever.\n" +
                    "• MetaMask will never ask for seed phrase in-app.\n" +
                    "• Use Ledger hardware wallet with MetaMask for large amounts.\n" +
                    "• Revoke unused approvals: revoke.cash or etherscan.io/tokenapprovalchecker\n" +
                    "• Separate browser profile for crypto activities.\n" +
                    "• Watch out for fake MetaMask popups on phishing sites.\n\n" +
                    "COMMON MISTAKES:\n" +
                    "• Approving unlimited token spend to unknown contracts.\n" +
                    "• Signing 'permit' messages without checking (can drain wallet).\n" +
                    "• Connecting to fake dApps from search ads.\n" +
                    "• Not verifying contract address when adding tokens.\n" +
                    "• Keeping large amounts on hot wallet.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 5: ALTCOINS & MAJOR PROJECTS ─────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("major altcoins solana BNB cardano polkadot explained",
                    "The major altcoins beyond Bitcoin and Ethereum:\n\n" +
                    "SOLANA (SOL):\n" +
                    "• Created by Anatoly Yakovenko (ex-Qualcomm). Mainnet 2020.\n" +
                    "• Key innovation: Proof of History (PoH) — timestamps before consensus.\n" +
                    "• Speed: ~2,000-4,000 TPS. Theoretical max: 65,000 TPS.\n" +
                    "• Transaction cost: ~$0.00025 (tiny fraction of a cent).\n" +
                    "• Weakness: Centralization concerns. Multiple major outages (2021-2022).\n" +
                    "• Ecosystem: Jupiter (DEX aggregator), Phantom (wallet), Tensor (NFT marketplace).\n" +
                    "• Jito: Liquid staking + MEV infrastructure on Solana.\n" +
                    "• Programming: Rust-based programs (not EVM compatible).\n\n" +
                    "BNB (Binance) / BNB CHAIN:\n" +
                    "• Created by Binance, the world's largest crypto exchange.\n" +
                    "• BNB token: Exchange utility + gas on BNB Chain.\n" +
                    "• BNB Chain (formerly BSC): Fast, cheap, but centralized.\n" +
                    "  Only 21 validators — highly centralized vs Ethereum's 900K+ validators.\n" +
                    "• Used for: Cheap DeFi, gaming, low-fee transactions.\n" +
                    "• Criticism: Security theater — not truly decentralized.\n\n" +
                    "CARDANO (ADA):\n" +
                    "• Founded by Charles Hoskinson (Ethereum co-founder).\n" +
                    "• Academic/peer-reviewed approach — known for slow delivery.\n" +
                    "• Proof of Stake: Ouroboros protocol (one of first provably secure PoS).\n" +
                    "• Smart contracts launched 2021 (years after Ethereum).\n" +
                    "• Strong in developing world for identity/credential use cases.\n\n" +
                    "POLKADOT (DOT):\n" +
                    "• Created by Gavin Wood (Ethereum co-founder, created Solidity).\n" +
                    "• Multi-chain network: Relay chain + parachains.\n" +
                    "• Parachains: Independent blockchains that share Polkadot's security.\n" +
                    "• Use case: Interoperability between different blockchains.\n" +
                    "• XCM: Cross-chain messaging protocol.\n\n" +
                    "AVALANCHE (AVAX):\n" +
                    "• Novel Avalanche consensus: Fast, high-throughput, leaderless.\n" +
                    "• Subnets: Create custom blockchains with own rules.\n" +
                    "• EVM compatible — Ethereum projects can deploy easily.\n" +
                    "• C-Chain: Main DeFi chain. P-Chain: Validators. X-Chain: Asset transfers.\n\n" +
                    "CHAINLINK (LINK):\n" +
                    "• Not a smart contract platform — oracle network.\n" +
                    "• Provides real-world data to smart contracts (price feeds, randomness, etc.).\n" +
                    "• Powers most major DeFi protocols' price feeds.\n" +
                    "• CCIP: Cross-chain interoperability protocol.\n\n" +
                    "COSMOS (ATOM):\n" +
                    "• 'Internet of blockchains' — IBC (Inter-Blockchain Communication).\n" +
                    "• Each app builds its own blockchain (appchain model).\n" +
                    "• Examples: Osmosis (DEX), dYdX, Celestia, Sei.\n" +
                    "• Tendermint/CometBFT: Fast-finality consensus used widely.");

                ai.TrainAI("stablecoins types how stablecoins work USDC USDT DAI",
                    "Stablecoins are cryptocurrencies pegged to stable assets (usually USD).\n\n" +
                    "WHY STABLECOINS MATTER:\n" +
                    "• Hold dollar value without a bank account.\n" +
                    "• Move dollars on-chain instantly, globally, 24/7.\n" +
                    "• Exit volatile crypto without leaving the blockchain.\n" +
                    "• DeFi base currency — most yield farming in stablecoins.\n\n" +
                    "FIAT-BACKED (Centralized):\n\n" +
                    "USDT (Tether):\n" +
                    "• Largest stablecoin by market cap (~$100B+).\n" +
                    "• Issued by Tether Ltd. Backed by USD + US Treasuries + other assets.\n" +
                    "• Controversy: Was not fully backed for years. Settled with CFTC for $41M.\n" +
                    "• Widely used but considered highest counterparty risk of major stablecoins.\n\n" +
                    "USDC (Circle):\n" +
                    "• Issued by Circle. Backed 1:1 by cash + US Treasury bills.\n" +
                    "• Monthly attestations by Grant Thornton accounting firm.\n" +
                    "• More transparent than USDT. Favored by institutions.\n" +
                    "• Risk: Circle can freeze/blacklist addresses (has done so).\n" +
                    "• March 2023: Temporarily depegged to $0.87 when $3.3B stuck in SVB.\n\n" +
                    "CRYPTO-BACKED (Decentralized):\n\n" +
                    "DAI (MakerDAO / Sky):\n" +
                    "• Soft-pegged USD stablecoin. Backed by crypto collateral.\n" +
                    "• Over-collateralized: Must deposit >150% in ETH/WBTC/etc.\n" +
                    "• CDP (Collateralized Debt Position): Deposit → Mint DAI → Pay back to unlock.\n" +
                    "• Liquidation if collateral falls below minimum ratio.\n" +
                    "• Increasingly backed by real-world assets (RWAs) like US Treasuries.\n\n" +
                    "FRAX:\n" +
                    "• Fractional-algorithmic — partially collateralized, partially algorithmic.\n" +
                    "• Evolved to be more collateralized over time after UST collapse.\n\n" +
                    "ALGORITHMIC (High Risk — Multiple Failures):\n\n" +
                    "UST (TerraUSD) — THE COLLAPSE:\n" +
                    "• Maintained peg through mint/burn mechanism with LUNA token.\n" +
                    "• To mint 1 UST: Burn $1 of LUNA. To redeem 1 UST: Get $1 of LUNA.\n" +
                    "• No real collateral backing — purely algorithmic.\n" +
                    "• May 2022: Large UST sell → peg weakened → people rushed to redeem.\n" +
                    "  Redemptions minted LUNA → LUNA supply exploded → LUNA price collapsed.\n" +
                    "  Death spiral: More UST sold → more LUNA minted → hyperinflation.\n" +
                    "• LUNA went from $80 to $0.0001 in days. UST went to $0.02.\n" +
                    "• $40 billion in value destroyed. Countless retail investors wiped out.\n" +
                    "• Lesson: Algorithmic stablecoins without real collateral are extremely dangerous.\n\n" +
                    "YIELD-BEARING STABLECOINS:\n" +
                    "• sDAI (Savings DAI): Earns DSR (DAI Savings Rate) — currently ~5%.\n" +
                    "• Ethena (USDe): Delta-neutral ETH + short perp strategy. ~20% yield at peak.\n" +
                    "  Risk: Funding rate dependent — goes negative in bear markets.\n" +
                    "• Mountain USDM: Yield-bearing backed by US Treasuries.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 6: CRYPTO TRADING ────────────────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("crypto trading technical analysis how to trade",
                    "Trading crypto — what you need to know before risking money:\n\n" +
                    "CRITICAL WARNING FIRST:\n" +
                    "• ~80-95% of day traders lose money. This is not speculation — it's data.\n" +
                    "• Crypto markets are dominated by sophisticated bots and institutions.\n" +
                    "• Retail traders are the exit liquidity for smart money.\n" +
                    "• Best strategy for most people: Dollar-cost average into BTC/ETH, hold.\n\n" +
                    "MARKET STRUCTURE:\n" +
                    "• Spot: Buy/sell actual crypto. Simple. Own the asset.\n" +
                    "• Futures: Agreement to buy/sell at future date. Can short.\n" +
                    "• Perpetuals (Perps): Futures without expiry. Funding rate mechanism.\n" +
                    "  Funding rate: Long pays short when market is bullish (and vice versa).\n" +
                    "• Leverage: Borrow to amplify position size. 10x leverage = 10% move = 100% gain or loss.\n" +
                    "  Most retail traders get liquidated. Avoid high leverage unless expert.\n\n" +
                    "TECHNICAL ANALYSIS TOOLS:\n" +
                    "• Candlestick charts: OHLC (Open, High, Low, Close) per time period.\n" +
                    "• Support/Resistance: Price levels where market consistently reverses.\n" +
                    "• Moving Averages (MA): Average price over N periods.\n" +
                    "  50-day MA, 200-day MA: Short crosses above long = golden cross (bullish).\n" +
                    "• RSI (Relative Strength Index): 0-100. Above 70 = overbought. Below 30 = oversold.\n" +
                    "• MACD: Moving Average Convergence Divergence. Momentum indicator.\n" +
                    "• Bollinger Bands: Price + 2 standard deviations. Measure volatility.\n" +
                    "• Volume: Confirm price moves. High volume = conviction. Low = uncertain.\n" +
                    "• Fibonacci retracement: 61.8% level popular in crypto.\n\n" +
                    "TRADING PATTERNS:\n" +
                    "• Head and Shoulders: Reversal pattern. Left shoulder, head, right shoulder.\n" +
                    "• Double Top/Bottom: Two tests of same level, reversal.\n" +
                    "• Ascending/Descending triangle: Continuation or breakout pattern.\n" +
                    "• Note: TA patterns have limited predictive power in crypto — use as one tool, not gospel.\n\n" +
                    "ORDER TYPES:\n" +
                    "• Market order: Execute immediately at best available price. Guaranteed fill.\n" +
                    "• Limit order: Set your price. Only fills at that price or better.\n" +
                    "• Stop-loss: Automatically sells if price drops to specified level. Essential risk management.\n" +
                    "• Stop-limit: Stop triggers, then limit order placed (may not fill in fast market).\n" +
                    "• Take-profit (TP): Sell at predetermined profit level.\n\n" +
                    "RISK MANAGEMENT:\n" +
                    "• Never risk more than 1-2% of total capital on one trade.\n" +
                    "• Always use stop-losses. Always.\n" +
                    "• Position sizing: Size = Account Risk / (Entry - Stop Loss).\n" +
                    "• Risk:Reward ratio: Minimum 1:2 (risk $1 to make $2).\n" +
                    "• Correlation: Most altcoins move with Bitcoin. Diversification is limited.\n\n" +
                    "ON-CHAIN METRICS FOR TRADING:\n" +
                    "• MVRV Ratio: Market Value vs Realized Value. Measures unrealized profit.\n" +
                    "  MVRV > 3.5 historically signals market top. MVRV < 1 = buy zone.\n" +
                    "• SOPR: Spent Output Profit Ratio. Are sellers in profit or loss?\n" +
                    "• NVT Ratio: Network Value to Transactions. Crypto's PE ratio equivalent.\n" +
                    "• Funding rates: Perpetual futures sentiment indicator.\n" +
                    "• Exchange flows: Large inflows to exchanges = selling pressure.\n" +
                    "• Whale watching: Large wallet movements matter.\n\n" +
                    "MARKET CYCLES:\n" +
                    "• Bitcoin historically follows 4-year cycles linked to halving.\n" +
                    "• Accumulation → Uptrend → Distribution → Downtrend.\n" +
                    "• Bear markets typically -80% to -90% from ATH.\n" +
                    "• Bull markets: Multiple 10x moves with -40-50% corrections along the way.");

                ai.TrainAI("crypto exchanges centralized CEX comparison binance coinbase",
                    "Centralized exchanges are the main onramp and trading venue for most crypto users.\n\n" +
                    "MAJOR EXCHANGES:\n\n" +
                    "Binance:\n" +
                    "• Largest by volume globally. Founded 2017 by Changpeng Zhao (CZ).\n" +
                    "• Widest altcoin selection. Lowest fees (~0.1%, BNB discount to 0.075%).\n" +
                    "• Products: Spot, futures, options, launchpad, staking, NFT marketplace.\n" +
                    "• Regulatory issues: Operating under increased scrutiny. CZ stepped down 2023.\n" +
                    "• Not available to US users — Binance.US is separate (limited).\n\n" +
                    "Coinbase:\n" +
                    "• Most trusted US exchange. Publicly traded (NASDAQ: COIN).\n" +
                    "• Higher fees (~0.5-1.5% for simple trades). Coinbase Advanced: Lower (0.05-0.6%).\n" +
                    "• Best for: Beginners in US. IRA accounts. Institutional custody.\n" +
                    "• Coinbase Wallet: Self-custody option. Base L2: Coinbase's L2.\n\n" +
                    "Kraken:\n" +
                    "• US exchange. Founded 2011. Solid reputation for security.\n" +
                    "• Kraken Pro: Lower fees. Good for advanced traders.\n" +
                    "• Kraken Futures: Regulated perpetual contracts.\n\n" +
                    "OKX:\n" +
                    "• Major global exchange. Large derivatives market.\n" +
                    "• OKX Wallet: Good multi-chain wallet.\n\n" +
                    "Bybit:\n" +
                    "• Popular for derivatives/futures trading.\n" +
                    "• Aggressive maker rebates.\n\n" +
                    "FTX — THE COLLAPSE (Important case study):\n" +
                    "• Founded by Sam Bankman-Fried (SBF). Was #3 exchange globally.\n" +
                    "• November 2022: Revealed customer funds were lent to Alameda Research (SBF's trading firm).\n" +
                    "• Bank run: Users tried to withdraw $6B+ in 72 hours. FTX couldn't pay.\n" +
                    "• Collapsed in days. $8B+ in customer funds missing.\n" +
                    "• SBF convicted on 7 counts of fraud, sentenced to 25 years.\n" +
                    "• Lesson: Even 'reputable' exchanges can be fraudulent. Not your keys, not your coins.\n\n" +
                    "EXCHANGE SECURITY:\n" +
                    "• Enable 2FA: Use authenticator app (not SMS — SIM swap attacks).\n" +
                    "• Whitelist withdrawals: Only pre-approved addresses.\n" +
                    "• Anti-phishing codes: Set in account so legitimate emails show your code.\n" +
                    "• API keys: Restrict permissions. Never give withdrawal permission to trading bots.\n" +
                    "• Don't store large amounts long-term. Exchange is not a bank.\n\n" +
                    "FEES EXPLAINED:\n" +
                    "• Maker: Adds liquidity (limit orders). Usually lower or negative fee.\n" +
                    "• Taker: Removes liquidity (market orders). Usually higher fee.\n" +
                    "• Spread: Hidden fee in simple buy/sell interfaces.\n" +
                    "• Withdrawal fees: Network fee + exchange fee. Varies by asset.\n" +
                    "• Funding rates: Cost to hold leveraged positions.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 7: NFTs ───────────────────────────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("NFTs non-fungible tokens how NFTs work",
                    "NFTs (Non-Fungible Tokens) — what they actually are, and aren't:\n\n" +
                    "WHAT IS AN NFT:\n" +
                    "• A unique token on a blockchain. Unlike BTC/ETH, each NFT is one-of-a-kind.\n" +
                    "• ERC-721 standard on Ethereum. SPL tokens on Solana.\n" +
                    "• The token is the record of ownership. Not the image itself.\n" +
                    "  IMPORTANT: Most NFTs store image data on IPFS or external servers — not on-chain.\n" +
                    "  If that server goes down, the image disappears. The token remains.\n\n" +
                    "ON-CHAIN vs OFF-CHAIN:\n" +
                    "• On-chain: Data stored on blockchain. Truly immutable. More expensive.\n" +
                    "  Examples: CryptoPunks (since moved fully on-chain), Autoglyphs.\n" +
                    "• IPFS: Decentralized storage. Better than central server, still can be lost.\n" +
                    "• Centralized: Image on company server. Disappears if company fails.\n\n" +
                    "NFT USE CASES:\n" +
                    "• Art: Provenance, authenticity, resale royalties for artists.\n" +
                    "• Gaming: Tradeable in-game assets with real ownership.\n" +
                    "• Tickets/Access: Concert tickets, event access, club membership.\n" +
                    "• Domain names: ENS (Ethereum Name Service), Unstoppable Domains.\n" +
                    "• Real World Assets (RWA): Tokenized real estate, collectibles.\n" +
                    "• Digital Identity: Soulbound tokens (non-transferable NFTs).\n\n" +
                    "MAJOR COLLECTIONS:\n" +
                    "• CryptoPunks: 10,000 pixel art characters. Created 2017 by Larva Labs. OG NFT.\n" +
                    "  Acquired by Yuga Labs 2022. Floor price ~$50K+ at peak.\n" +
                    "• Bored Ape Yacht Club (BAYC): 10,000 apes. Yuga Labs. Sold for $100K-$400K at peak.\n" +
                    "  Cultural moment 2021-2022. Celebrities: Eminem, Justin Bieber, Paris Hilton.\n" +
                    "• Azuki: Anime-style. Strong community. By Chiru Labs.\n" +
                    "• Pudgy Penguins: Comeback story. Physical toy collaboration.\n\n" +
                    "NFT ROYALTIES:\n" +
                    "• Artists set royalty % on secondary sales (typically 5-10%).\n" +
                    "• Enforced at smart contract level — but marketplaces can bypass.\n" +
                    "• 2023: Most marketplaces dropped royalty enforcement.\n" +
                    "  Major controversy — hurt artist trust in NFTs.\n\n" +
                    "NFT MARKETPLACE:\n" +
                    "• OpenSea: Largest. Multi-chain. 2.5% fee.\n" +
                    "• Blur: Dominant for pro traders. Airdrop incentives. Very low fees.\n" +
                    "• Magic Eden: Largest on Solana. Expanded to Ethereum.\n\n" +
                    "THE 2021-2022 BUBBLE:\n" +
                    "• NFT market peaked Q4 2021. Monthly volume $2B+.\n" +
                    "• Crash 2022: 95%+ price declines across most collections.\n" +
                    "• Most NFTs from 2021 era now worthless or illiquid.\n" +
                    "• Speculation > utility drove the bubble.\n" +
                    "• Surviving collections have genuine community or cultural significance.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 8: CRYPTO REGULATION & TAX ───────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("crypto regulation law SEC CFTC global regulation",
                    "Regulation is one of the biggest factors affecting crypto markets.\n\n" +
                    "US REGULATORY LANDSCAPE:\n\n" +
                    "SEC (Securities and Exchange Commission):\n" +
                    "• Claims most crypto tokens are securities (must register with SEC).\n" +
                    "• Howey Test: Is it an investment contract?\n" +
                    "  1. Investment of money\n" +
                    "  2. In a common enterprise\n" +
                    "  3. With expectation of profit\n" +
                    "  4. From the efforts of others\n" +
                    "  If yes → Security → SEC jurisdiction.\n" +
                    "• SEC vs Ripple (XRP): Partial victory for Ripple. XRP not a security in secondary markets.\n" +
                    "• SEC brought enforcement against: Binance, Coinbase, Kraken, Tron, many others.\n" +
                    "• Bitcoin ETF: Approved January 2024 (spot). Major milestone.\n" +
                    "• Ethereum ETF: Approved May 2024. SEC acknowledged ETH is a commodity.\n\n" +
                    "CFTC (Commodity Futures Trading Commission):\n" +
                    "• Bitcoin and Ethereum = commodities (CFTC position).\n" +
                    "• Regulates derivatives (futures, options) on crypto.\n" +
                    "• Brought cases against: BitMEX, FTX, Binance.\n\n" +
                    "GLOBAL REGULATION:\n" +
                    "• EU: MiCA (Markets in Crypto-Assets) — comprehensive framework live 2024.\n" +
                    "  Most comprehensive crypto regulation globally. Requires stablecoin reserves, exchange licensing.\n" +
                    "• UK: FCA oversight. Crypto as regulated financial activity.\n" +
                    "• Japan: FSA regulated. Exchanges require license.\n" +
                    "• Singapore: MAS licensing. Friendly but strict.\n" +
                    "• UAE (Dubai): VARA (Virtual Assets Regulatory Authority). Crypto-friendly hub.\n" +
                    "• China: Banned crypto trading and mining (2021). Still has significant mining via proxies.\n\n" +
                    "KEY REGULATIONS:\n" +
                    "• KYC (Know Your Customer): Exchanges must verify user identity.\n" +
                    "• AML (Anti-Money Laundering): Exchanges must report suspicious transactions.\n" +
                    "• FATF Travel Rule: Exchanges must share sender/receiver info for transfers >$1,000.\n" +
                    "• OFAC Sanctions: US can sanction crypto addresses (Tornado Cash sanctioned 2022).\n\n" +
                    "TORNADO CASH CASE:\n" +
                    "• Privacy mixing protocol. OFAC sanctioned smart contract addresses (unprecedented).\n" +
                    "• Developer Roman Storm arrested and charged with money laundering.\n" +
                    "• Controversial: Can you sanction open-source code? Free speech arguments.\n" +
                    "• Chilling effect on privacy tools in crypto.");

                ai.TrainAI("crypto taxes how crypto is taxed capital gains",
                    "Crypto taxes — what you actually owe and how to handle it:\n\n" +
                    "US TAX TREATMENT:\n" +
                    "• IRS treats crypto as property, not currency.\n" +
                    "• Every sale, swap, or use is a taxable event.\n\n" +
                    "TAXABLE EVENTS:\n" +
                    "• Selling crypto for fiat (USD) → Capital gain/loss.\n" +
                    "• Trading one crypto for another → Capital gain/loss.\n" +
                    "• Using crypto to buy goods/services → Capital gain/loss.\n" +
                    "• Receiving crypto as income (mining, staking, airdrops, payments) → Ordinary income.\n\n" +
                    "NOT TAXABLE:\n" +
                    "• Buying crypto with USD.\n" +
                    "• Transferring between your own wallets.\n" +
                    "• Gifting crypto (up to annual gift tax exclusion).\n" +
                    "• Holding crypto (no tax until sold).\n\n" +
                    "CAPITAL GAINS RATES:\n" +
                    "• Short-term: Held <1 year → Taxed as ordinary income (10-37%).\n" +
                    "• Long-term: Held >1 year → Lower rates (0%, 15%, 20% depending on income).\n" +
                    "  Significant advantage to holding 1+ year.\n\n" +
                    "COST BASIS METHODS:\n" +
                    "• FIFO: First In, First Out (default if you don't specify).\n" +
                    "• LIFO: Last In, First Out.\n" +
                    "• HIFO: Highest In, First Out — minimizes gains.\n" +
                    "• Specific ID: Choose which units to sell — most control.\n\n" +
                    "DEFI TAX COMPLICATIONS:\n" +
                    "• Every swap on a DEX = taxable event.\n" +
                    "• Providing liquidity: Adding/removing LP tokens = taxable.\n" +
                    "• Staking rewards: Ordinary income when received.\n" +
                    "  Jarrett v. United States: Argued new tokens shouldn't be taxed until sold.\n" +
                    "• Airdrops: Ordinary income at fair market value when received.\n" +
                    "• NFT sales: Capital gain/loss. Creating and selling = ordinary income.\n\n" +
                    "RECORD KEEPING:\n" +
                    "• Keep records of every transaction: Date, amount, price, fee.\n" +
                    "• Export transaction history from every exchange and wallet.\n" +
                    "• On-chain transactions are permanent — IRS can subpoena exchange records.\n\n" +
                    "CRYPTO TAX SOFTWARE:\n" +
                    "• Koinly, CoinTracker, TaxBit, Crypto.com Tax — import from exchanges/wallets.\n" +
                    "• CPA specializing in crypto: Worth it if portfolio is complex.\n\n" +
                    "TAX LOSS HARVESTING:\n" +
                    "• Sell losing positions to offset gains.\n" +
                    "• Wash sale rule (stocks): Can't rebuy same stock within 30 days.\n" +
                    "• Crypto CURRENTLY not subject to wash sale rule (as of 2024).\n" +
                    "  Congress considering closing this loophole.\n\n" +
                    "INTERNATIONAL:\n" +
                    "• UK: CGT on gains. Income tax on mining/staking.\n" +
                    "• Germany: Crypto held >1 year = tax-free on gains.\n" +
                    "• Portugal: No CGT on crypto held >1 year (previously 0%, new tax introduced 2023).\n" +
                    "• UAE, Malta, Singapore: Very favorable crypto tax regimes.\n" +
                    "• Always consult local tax professional — laws change constantly.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 9: ADVANCED CRYPTO CONCEPTS ──────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("tokenomics how tokens work supply distribution vesting",
                    "Tokenomics determines whether a project has sustainable economics.\n\n" +
                    "SUPPLY MECHANICS:\n" +
                    "• Total Supply: Maximum tokens that will ever exist.\n" +
                    "• Circulating Supply: Tokens currently in circulation and tradeable.\n" +
                    "• Market Cap = Circulating Supply × Current Price.\n" +
                    "• Fully Diluted Valuation (FDV) = Total Supply × Current Price.\n" +
                    "  HIGH FDV vs low market cap = lots of unlocks coming = selling pressure.\n\n" +
                    "EMISSION MODELS:\n" +
                    "• Fixed supply: 21M BTC — never more. Deflationary by design.\n" +
                    "• Inflationary: New tokens continuously minted (Solana, Cardano).\n" +
                    "  Inflation offsets staking rewards. Net impact depends on burn rate.\n" +
                    "• Deflationary: Token burns reduce supply over time.\n" +
                    "  ETH: EIP-1559 burns base fees. During high usage, can be net deflationary.\n" +
                    "  BNB: Quarterly burns based on revenue.\n\n" +
                    "TOKEN DISTRIBUTION:\n" +
                    "• Team: Typically 15-20%. Vested over 3-4 years.\n" +
                    "• Investors (VCs): 15-25%. Often cliff + vest schedule.\n" +
                    "• Foundation/Treasury: 20-30%. For future development.\n" +
                    "• Community/Ecosystem: 30-50%. Mining rewards, airdrops, grants.\n" +
                    "• Red flag: Team/VC > 40% of total supply = high dump risk.\n\n" +
                    "VESTING SCHEDULES:\n" +
                    "• Cliff: No tokens for N months, then batch unlocks.\n" +
                    "  Example: 1-year cliff, then 3-year linear vest.\n" +
                    "• Linear: Tokens unlock gradually over time period.\n" +
                    "• Watch unlock schedules: token.unlocks.app — see when large unlocks happen.\n" +
                    "  Large VC/team unlocks = potential selling pressure.\n\n" +
                    "UTILITY TOKENS vs GOVERNANCE TOKENS:\n" +
                    "• Utility: Used to access the protocol. Gas, fees, staking collateral.\n" +
                    "• Governance: Vote on protocol changes. Value depends on meaningful governance.\n" +
                    "• Many 'governance' tokens have no real power (team holds majority).\n\n" +
                    "TOKEN VALUE ACCRUAL:\n" +
                    "• Fee capture: Protocol fees distributed to token holders (xSUSHI, veTokens).\n" +
                    "• Buyback and burn: Protocol buys and burns tokens from revenue.\n" +
                    "• Staking: Lock tokens, receive emissions. Only valuable if protocol generates real demand.\n" +
                    "• veTokens (vote-escrow): Lock for time period → get governance weight + yield.\n" +
                    "  Curve (CRV/veCRV) pioneered this model. Balancer (BAL/veBAL), Aerodrome.\n\n" +
                    "PONZINOMICS RED FLAGS:\n" +
                    "• High APY with no real revenue source — emissions from new investor money.\n" +
                    "• Circular ecosystems: Protocol token used to get more protocol token.\n" +
                    "• Team anonymous + no vesting + no audit.\n" +
                    "• Liquidity not locked (team can rugpull).\n" +
                    "• Copy-pasted contract with minor modifications.");

                ai.TrainAI("zero knowledge proofs ZK proofs cryptography explained",
                    "Zero-Knowledge Proofs are one of the most important cryptographic innovations in crypto.\n\n" +
                    "THE CONCEPT:\n" +
                    "• Prove you know something without revealing what you know.\n" +
                    "• Prover convinces Verifier of a statement's truth without sharing the underlying information.\n\n" +
                    "CLASSIC EXAMPLE:\n" +
                    "• Ali Baba cave: The cave has two paths meeting at a door. Peggy knows the password.\n" +
                    "• Victor waits outside. Peggy goes in (left or right path).\n" +
                    "• Victor calls which path to come out from.\n" +
                    "• If Peggy knows the door code, she can always comply. If not, 50% chance each time.\n" +
                    "• After N trials: Probability she's faking = (1/2)^N. After 20 trials: 1-in-a-million.\n\n" +
                    "THREE PROPERTIES:\n" +
                    "• Completeness: If statement is true, honest prover can convince honest verifier.\n" +
                    "• Soundness: If statement is false, cheating prover can't convince verifier.\n" +
                    "• Zero-Knowledge: Verifier learns nothing except the statement is true.\n\n" +
                    "TYPES:\n" +
                    "• Interactive: Prover and Verifier exchange multiple messages.\n" +
                    "• Non-Interactive (NIZK): Single message from prover. Needed for blockchain.\n\n" +
                    "ZK-SNARKs (Succinct Non-interactive ARguments of Knowledge):\n" +
                    "• Succinct: Very small proof size. Fast to verify.\n" +
                    "• Requires trusted setup: Ceremony to generate public parameters.\n" +
                    "  If ceremony is compromised, system is compromised.\n" +
                    "• Used by: Zcash (privacy), Groth16, PlonK, Halo2 proving systems.\n" +
                    "• ZK-EVM rollups: zkSync Era, Polygon zkEVM use SNARKs.\n\n" +
                    "ZK-STARKs (Scalable Transparent ARguments of Knowledge):\n" +
                    "• No trusted setup — transparent (uses hash functions only).\n" +
                    "• Post-quantum secure (SNARKs use elliptic curves, potentially quantum-vulnerable).\n" +
                    "• Larger proof sizes than SNARKs.\n" +
                    "• Used by: StarkNet, StarkEx (dYdX v3, Immutable X, Sorare).\n\n" +
                    "APPLICATIONS IN CRYPTO:\n" +
                    "• ZK Rollups: Prove batch of transactions valid without revealing all data.\n" +
                    "• Privacy coins: Zcash — ZK proofs hide sender, receiver, amount.\n" +
                    "• Identity: Prove you're over 18 without revealing your birthday.\n" +
                    "• Compliance: Prove your balance is above threshold without revealing exact amount.\n" +
                    "• Bridges: Prove a transaction happened on another chain.\n\n" +
                    "ZK PROOFS IN PRACTICE:\n" +
                    "• Proving a ZK statement: Computationally intensive (requires specialized hardware).\n" +
                    "• Verifying: Very fast and cheap.\n" +
                    "• Recursive proofs: Proof of a proof of a proof... enables extreme compression.\n" +
                    "• Nova/Supernova: New proof systems enabling efficient recursion.");

                ai.TrainAI("MEV maximal extractable value sandwich attacks front running",
                    "MEV (Maximal Extractable Value) — how miners/validators extract value from users:\n\n" +
                    "WHAT IS MEV:\n" +
                    "• Value that can be extracted by reordering, inserting, or censoring transactions in a block.\n" +
                    "• Originally 'Miner Extractable Value' — now validators in PoS systems.\n" +
                    "• Billions extracted per year from regular users.\n\n" +
                    "TYPES OF MEV:\n\n" +
                    "Front-running:\n" +
                    "• Bot sees your pending transaction. Copies it with higher gas fee.\n" +
                    "• Bot's transaction gets included first. You get worse price.\n" +
                    "• Example: You buy 100 ETH on Uniswap. Bot buys before you, price rises, you pay more.\n\n" +
                    "Sandwich Attack:\n" +
                    "• Bot sees your swap. Places buy order BEFORE you, sell order AFTER.\n" +
                    "• Sequence: Bot buys → Your trade → Bot sells.\n" +
                    "• You buy at elevated price, bot profits the spread.\n" +
                    "• Most destructive MEV for retail users.\n\n" +
                    "Arbitrage:\n" +
                    "• Price difference between DEXs. Bot buys cheap on one, sells on another.\n" +
                    "• Generally considered 'good MEV' — keeps prices aligned.\n\n" +
                    "Liquidations:\n" +
                    "• When DeFi positions become undercollateralized, anyone can liquidate for bonus.\n" +
                    "• Bots compete to liquidate first. Bot profits, bad position gets closed.\n" +
                    "• Generally beneficial (keeps lending protocols solvent).\n\n" +
                    "JIT (Just-In-Time) Liquidity:\n" +
                    "• Bot sees large swap, adds liquidity just before, earns fees, removes after.\n" +
                    "• Technically legal but disadvantages regular LPs.\n\n" +
                    "HOW MEV IS EXTRACTED:\n" +
                    "• Mempool monitoring: Bots watch pending transactions.\n" +
                    "• Priority gas auction: Pay more gas to get in before target.\n" +
                    "• Flashbots: Private transaction relay — pay validators directly for ordering.\n" +
                    "• PBS (Proposer-Builder Separation): Block builders specialize in MEV extraction.\n" +
                    "  Validators just propose, builders construct optimal blocks.\n\n" +
                    "HOW TO PROTECT YOURSELF:\n" +
                    "• Set low slippage tolerance (0.5-1%) — sandwich attack won't be profitable.\n" +
                    "• Use private RPCs: Flashbots Protect, MEV Blocker, Cowswap.\n" +
                    "• CowSwap: Batch auctions — orders matched peer-to-peer, excess to AMM.\n" +
                    "• 1inch Fusion Mode: Uses resolvers competing to fill your order.\n" +
                    "• Break trades into smaller sizes on large amounts.\n\n" +
                    "MEVSHARE:\n" +
                    "• Flashbots protocol that shares MEV profits with users.\n" +
                    "• Your transaction gets MEV extracted, but you receive portion of proceeds.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 10: CRYPTO SECURITY & SCAM PREVENTION ────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("crypto scams how to avoid crypto fraud phishing rug pulls",
                    "Crypto scams — this knowledge protects real money:\n\n" +
                    "PHISHING ATTACKS:\n" +
                    "• Fake websites that look identical to real exchanges/wallets.\n" +
                    "• Search 'MetaMask' on Google — first result is often a phishing ad.\n" +
                    "• Email phishing: Fake Ledger/Coinbase emails requesting seed phrase.\n" +
                    "• Discord DM phishing: 'Your NFT is compromised, click here to save it.'\n" +
                    "• Protection: Bookmark sites. Never click email links. Check URL carefully.\n\n" +
                    "RUG PULLS:\n" +
                    "• Exit scam where developers abandon project and steal funds.\n" +
                    "• Types:\n" +
                    "  Hard rug: Team pulls liquidity and disappears immediately.\n" +
                    "  Soft rug: Team slowly sells their allocation over weeks/months.\n" +
                    "• Red flags: Anonymous team, no audit, unlocked liquidity, no vesting.\n" +
                    "• Check: tokensniffer.com, honeypot.is, rugcheck.xyz\n" +
                    "• Look for: Can only buy, can't sell = honeypot.\n\n" +
                    "PUMP AND DUMP:\n" +
                    "• Coordinated price manipulation. Pump via hype, dump on retail.\n" +
                    "• Telegram/Discord groups: 'We're pumping X token at noon!' Don't participate.\n" +
                    "• Often coordinated by insiders with large bags.\n" +
                    "• Technically securities fraud in regulated markets.\n\n" +
                    "ROMANCE SCAM / PIG BUTCHERING:\n" +
                    "• Long-term social engineering. Meet on dating app or LinkedIn.\n" +
                    "• Weeks/months of relationship building.\n" +
                    "• Then: 'I made so much money on this platform, you should try.'\n" +
                    "• Fake platform shows huge gains. You invest more and more.\n" +
                    "• When you try to withdraw: Fake taxes/fees required. Platform disappears.\n" +
                    "• Billions stolen annually. Chinese criminal organizations behind most.\n" +
                    "• RULE: If someone online introduces you to a crypto investment → SCAM.\n\n" +
                    "MALICIOUS SMART CONTRACTS:\n" +
                    "• Approve a contract → Gives unlimited access to drain your tokens.\n" +
                    "• SetApprovalForAll on NFT contracts → Scammer can move all your NFTs.\n" +
                    "• Blind signing: Hardware wallets show hex, not readable transaction details.\n" +
                    "• Protection: Only interact with known, audited contracts.\n" +
                    "  Revoke approvals regularly at revoke.cash.\n\n" +
                    "FAKE TOKENS / ADDRESS POISONING:\n" +
                    "• Fake USDC with identical icon but different contract address.\n" +
                    "• Address poisoning: Send $0 from address starting with same 4 chars as your contacts.\n" +
                    "  Victim copies poisoned address from history instead of correct one.\n" +
                    "• ALWAYS verify FULL address when sending. First AND last 8 characters minimum.\n\n" +
                    "CLIPBOARD HIJACKING:\n" +
                    "• Malware replaces copied crypto address with hacker's address.\n" +
                    "• You copy 0xCorrectAddress, paste, and it's 0xHackerAddress.\n" +
                    "• Protection: Check pasted address matches what you copied. Use hardware wallet QR codes.\n\n" +
                    "SIM SWAP:\n" +
                    "• Attacker convinces carrier to transfer your phone number to their SIM.\n" +
                    "• All SMS 2FA codes now go to attacker.\n" +
                    "• Protection: Never use SMS 2FA for anything crypto-related.\n" +
                    "  Use authenticator app (Google Auth, Authy) or hardware key (YubiKey).\n\n" +
                    "CRYPTO RECOVERY SCAMS:\n" +
                    "• You got scammed. Someone offers to recover funds for upfront fee.\n" +
                    "• Always a scam. Stolen crypto cannot be recovered.\n" +
                    "• FBI's IC3 for reporting, but recovery is extremely rare.\n\n" +
                    "CHECKLIST BEFORE ANY INVESTMENT:\n" +
                    "• Team doxxed and verifiable?\n" +
                    "• Smart contract audited by reputable firm? (Certik, Trail of Bits, Consensys)\n" +
                    "• Liquidity locked? (Check on unicrypt.network)\n" +
                    "• Token distribution reasonable?\n" +
                    "• Realistic roadmap with delivered milestones?\n" +
                    "• Can you sell it? (Test with small amount first)\n" +
                    "• Would you invest if there were no token price?\n" +
                    "• Never invest more than you can afford to lose entirely.");
            }
        }
    }




}
