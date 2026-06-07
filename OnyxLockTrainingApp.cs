

namespace SecureLockApp
{

    public static class OnyxLockTrainingApp
    {
        public static void Load(AIEducatorPanel ai)
        {
            // ── LOCK SCREEN ──────────────────────────────────────────
            ai.TrainAI("lock screen how it works password pin tabs",
                "OnyxLock uses a custom animated gold lock screen. " +
                "It has two unlock methods accessible via tabs:\n" +
                "• PASSWORD tab — type your master password. " +
                "  Click the 🔒 eye icon to show/hide what you type.\n" +
                "• PIN CODE tab — enter your 4-digit PIN on the numpad. " +
                "  Auto-submits when all 4 digits are entered.\n" +
                "Press Enter or click UNLOCK SYSTEM to verify. " +
                "After unlocking you can go to Dashboard or Exit the app.");

            ai.TrainAI("failed attempts lockout alarm intruder",
                "OnyxLock's security escalation system:\n" +
                "• After 3 failed attempts: 30-second lockout cooldown.\n" +
                "• After 6 failed attempts: Intruder Defense activates — " +
                "  alarm sounds, screenshot taken, webcam photo captured.\n" +
                "• After 9 failed attempts: Full lockout — must verify identity " +
                "  using Master Code or Security Question.\n" +
                "All events are logged to the Activity Log.");

            ai.TrainAI("identity verification master code security question locked out",
                "If fully locked out after too many attempts:\n" +
                "1. Use Master Code — a special backup code you set up in Settings → Recovery Setup.\n" +
                "2. Use Security Question — answer the question you chose during recovery setup.\n" +
                "Either method lets you reset your password without losing your data.\n" +
                "Set these up BEFORE you get locked out: Settings → Recovery Setup.");

            ai.TrainAI("password change update reset how to",
                "To change your OnyxLock password:\n" +
                "1. Unlock the system first.\n" +
                "2. Go to Dashboard → Settings → Change Password.\n" +
                "3. Enter your current password, then your new password twice.\n" +
                "4. Minimum 4 characters required.\n" +
                "Your password is stored as a SHA-256 hash — it is never saved in plain text.");

            // ── FILE SECURITY ────────────────────────────────────────
            ai.TrainAI("encrypt file how to use aes password",
                "To encrypt a file in OnyxLock:\n" +
                "1. Go to Dashboard → File Security → Encrypt/Decrypt tab.\n" +
                "2. Click 'Select File' to choose the file.\n" +
                "3. Click 'Encrypt' and enter an encryption password.\n" +
                "4. The encrypted file is saved as filename.enc in the same folder.\n" +
                "OnyxLock uses AES-256 with 100,000 PBKDF2 iterations — extremely secure.\n" +
                "Keep your encryption password safe — without it the file cannot be recovered.");

            ai.TrainAI("decrypt file how to",
                "To decrypt a file in OnyxLock:\n" +
                "1. Go to Dashboard → File Security → Encrypt/Decrypt tab.\n" +
                "2. Select the .enc file.\n" +
                "3. Click 'Decrypt' and enter the same password used to encrypt.\n" +
                "4. The decrypted file is saved with '_decrypted' added to the name.\n" +
                "If the password is wrong, you will get an error — no data is damaged.");

            ai.TrainAI("secure shred delete file permanently",
                "Secure Shred permanently destroys a file beyond recovery:\n" +
                "1. Select the file in File Security.\n" +
                "2. Click 'Secure Shred'.\n" +
                "3. Confirm the deletion.\n" +
                "OnyxLock overwrites the file with random data before deleting it, " +
                "making recovery impossible even with forensic tools. " +
                "WARNING: This is irreversible. There is no undo.");

            ai.TrainAI("sha256 integrity check file tampered",
                "The SHA-256 Integrity Check verifies a file has not been tampered with:\n" +
                "1. Select the file in File Security.\n" +
                "2. Click 'Check Integrity'.\n" +
                "3. The SHA-256 hash of the file is displayed.\n" +
                "Compare this hash to the original — if even one byte changed, " +
                "the hash will be completely different. " +
                "Useful for verifying downloaded software or backups.");

            ai.TrainAI("lock folder hide folder how to",
                "To lock/hide a folder:\n" +
                "1. Go to Dashboard → File Security → Lock Folders tab.\n" +
                "2. Click 'Add Folder' and select the folder.\n" +
                "3. Click 'Lock All' and enter your password.\n" +
                "4. The folder becomes hidden and inaccessible in Windows Explorer.\n" +
                "To restore access: click 'Unlock All' and enter your password.\n" +
                "Note: Folder locking uses Windows file attributes — " +
                "works best combined with file encryption for full protection.");

            // ── APP LOCK ─────────────────────────────────────────────
            ai.TrainAI("app lock block application how to",
                "To block an application from running:\n" +
                "1. Go to Dashboard → App Lock.\n" +
                "2. Either select a running process from the dropdown OR click 'Type Name' to enter manually.\n" +
                "3. Click 'Block Selected'.\n" +
                "OnyxLock monitors every 1.5 seconds and force-kills the app if it starts.\n" +
                "To remove a block: select it in the list and click 'Remove'.\n" +
                "The Free plan allows up to 2 blocked apps. Standard+ allows unlimited.");

            // ── SECURITY DASHBOARD ───────────────────────────────────
            ai.TrainAI("security dashboard intel what shows",
                "The Security Intelligence dashboard shows:\n" +
                "• Total failed login attempts this session.\n" +
                "• Number of intruder photos/screenshots captured.\n" +
                "• Whether the alarm was triggered.\n" +
                "• Total activity log entries.\n" +
                "• Number of apps currently blocked.\n" +
                "It also shows a graph of failed attempts over time " +
                "and the full live activity log. " +
                "You can export logs to your Desktop as a .txt file.");

            ai.TrainAI("intruder gallery webcam screenshot photos",
                "Every time an intruder triggers the alarm, OnyxLock:\n" +
                "1. Takes a full screenshot of the screen.\n" +
                "2. Captures a photo from your webcam (if connected).\n" +
                "All captures are stored in the Intruder Gallery " +
                "(Dashboard → Intruder Gallery).\n" +
                "You can view full-size photos, delete individual captures, or clear all.\n" +
                "Photos are saved to: C:\\ProgramData\\Onyx\\intruders\\");

            // ── SETTINGS ─────────────────────────────────────────────
            ai.TrainAI("settings what can i change configure",
                "OnyxLock Settings (Dashboard → Settings) lets you:\n" +
                "• Change Password — update your master password.\n" +
                "• Unlock Mode — switch between Password and Key unlock.\n" +
                "• Theme — Dark or Light mode.\n" +
                "• Accent Color — choose from preset colors or pick custom.\n" +
                "• Background Style — Minimal, Gradient, or Abstract.\n" +
                "• Recovery Setup — set Master Code and Security Question for lockout recovery.\n" +
                "• Alarm Settings — choose built-in or custom sound file.\n" +
                "• Auto-Lock Timer — auto-lock after 1-120 minutes of inactivity (0 = off).\n" +
                "• PIN Setup — set a 4-digit PIN as an alternative to your password.\n" +
                "• Stealth Mode — toggle silent background protection.");

            ai.TrainAI("auto lock timer how to set",
                "Auto-lock automatically locks the screen after a set time of inactivity:\n" +
                "1. Go to Settings → Auto-Lock Timer.\n" +
                "2. Set the number of minutes (1-120). Set to 0 to disable.\n" +
                "3. Click Apply.\n" +
                "The timer resets every time you unlock the system. " +
                "Recommended: 5-10 minutes for high-security environments.");

            ai.TrainAI("pin setup how to set 4 digit",
                "To set up a PIN for quick unlock:\n" +
                "1. Go to Dashboard → PIN Setup (or Settings → Quick PIN Setup).\n" +
                "2. Enter your current master password to confirm identity.\n" +
                "3. Enter your 4-digit PIN twice.\n" +
                "4. Click Save PIN.\n" +
                "You can then use the PIN CODE tab on the lock screen instead of your password. " +
                "Both password and PIN work simultaneously.");

            ai.TrainAI("alarm sound custom change how to",
                "To change the alarm sound:\n" +
                "1. Go to Settings → Alarm Settings.\n" +
                "2. Click Browse to select any .wav or .mp3 file.\n" +
                "3. Click Preview to test it.\n" +
                "4. Or select a built-in sound from the dropdown.\n" +
                "The alarm plays on loop at maximum volume during an intrusion. " +
                "OnyxLock prevents the alarm from being muted while active.");

            // ── STARTUP & SYSTEM ─────────────────────────────────────
            ai.TrainAI("startup auto start windows boot registry",
                "OnyxLock automatically adds itself to Windows startup via the registry " +
                "(HKCU\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run). " +
                "This means it launches and protects your system every time Windows boots. " +
                "To disable auto-start: open Registry Editor and remove the OnyxLock entry " +
                "from the Run key, or use Task Manager → Startup tab.");

            ai.TrainAI("stealth mode what is how to toggle",
                "Stealth Mode makes OnyxLock run silently:\n" +
                "• ON: No popup alerts on failed attempts. App runs invisibly.\n" +
                "• OFF: Shows a message box on each wrong password attempt.\n" +
                "Toggle from: Dashboard → Stealth Mode card, or Settings → Stealth Mode.\n" +
                "Recommended: Keep ON for maximum stealth — intruders won't know " +
                "OnyxLock is watching them.");

            ai.TrainAI("activity log what is logged how to view export",
                "OnyxLock logs all security events with timestamps:\n" +
                "• Successful and failed unlock attempts.\n" +
                "• Intruder detections and alarm triggers.\n" +
                "• File encryptions, decryptions, and shreds.\n" +
                "• App blocks and folder locks/unlocks.\n" +
                "• Webcam and screenshot captures.\n" +
                "• Stealth mode changes.\n" +
                "View: Dashboard → Activity Log or Security Intel.\n" +
                "Export: Click 'Export Logs' — saves to your Desktop as OnyxLog.txt.\n" +
                "Logs are stored at: C:\\ProgramData\\OnyxLock\\activity.log");

            ai.TrainAI("license plans upgrade how to",
                "To upgrade your OnyxLock plan:\n" +
                "Go to Dashboard → License & Plans.\n" +
                "Plans available: Free, Standard, Pro ★, Enterprise.\n" +
                "A 7-day free trial is available on all paid plans.\n" +
                "Your current plan determines which features are available to you.");

            // ── DATA STORAGE LOCATIONS ───────────────────────────────
            ai.TrainAI("where data stored files folders locations",
                "OnyxLock stores data in these locations:\n" +
                "• C:\\ProgramData\\OnyxLock\\ — main settings, logs, license.\n" +
                "• C:\\ProgramData\\Onyx\\ — master code, security question, alarm sounds.\n" +
                "• C:\\ProgramData\\Onyx\\intruders\\ — intruder webcam/screenshot captures.\n" +
                "• C:\\ProgramData\\Onyx\\sounds\\ — custom alarm sound files.\n" +
                "All sensitive data (passwords, PINs) is stored as SHA-256 hashes — " +
                "never in plain text.");
        }
    }
}