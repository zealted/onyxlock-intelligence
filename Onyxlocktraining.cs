using System.Collections.Generic;

namespace SecureLockApp
{

    public static class OnyxLockTraining
    {
        public static void Load(AIEducatorPanel ai)
        {
            // ── ABOUT THE APP ────────────────────────────────────────
            ai.TrainAI("what is onyxlock lock c app overview",
                "OnyxLock Security Suite (Lock #C) is enterprise-grade Windows security software. " +
                "It lets you lock your screen, encrypt files, block intruders, monitor activity, " +
                "and protect your system — all in one app. It is trusted by thousands of users " +
                "to guard their data. Available in Free, Standard, Pro, and Enterprise plans. " +
                "A 7-day free trial is available on all paid plans.");

            // ── PLANS & PRICING ──────────────────────────────────────
            ai.TrainAI("plans pricing free standard pro enterprise",
                "OnyxLock has 4 plans:\n" +
                "• FREE — Basic protection: password lock screen, failed attempt tracking, " +
                "  2 app blockers, last 20 activity logs, 3 file encryptions/day, 1 device.\n" +
                "• STANDARD — Full lock screen (PIN, custom key, auto-lock), AES-256 encryption, " +
                "  folder hide & lock, secure file shredder, SHA-256 integrity check, " +
                "  webcam intruder capture, screenshot on intrusion, max volume alarm, " +
                "  app blocker, stealth mode, full activity log. 1 device.\n" +
                "• PRO ★ — Everything in Standard + animated lock themes, cloud vault backup, " +
                "  email alert on intrusion, GPS location log on breach, keylogger detection, " +
                "  USB device blocking, priority support. 3 devices.\n" +
                "• ENTERPRISE — Everything in Pro + remote wipe trigger, unlimited devices, " +
                "  white-label/resell rights, custom branding, priority support.\n" +
                "Billing: Monthly / 3 Months (-10%) / Yearly (-35%).");

            // ── LOCK SCREEN ──────────────────────────────────────────
            ai.TrainAI("lock screen password pin custom key auto lock animated themes",
                "OnyxLock Lock Screen features:\n" +
                "• Password lock screen — available on ALL plans including Free.\n" +
                "• PIN code unlock — Standard, Pro, Enterprise only.\n" +
                "• Custom unlock key — Standard, Pro, Enterprise only.\n" +
                "• Auto-lock timer — automatically locks after inactivity. Standard+ only.\n" +
                "• Animated lock themes — beautiful lock screen animations. Pro & Enterprise only.\n" +
                "To set up: go to Settings → Lock Screen in the OnyxLock dashboard.");

            // ── FILE & FOLDER SECURITY ───────────────────────────────
            ai.TrainAI("file folder security encryption aes sha shredder hide",
                "OnyxLock File & Folder Security features:\n" +
                "• AES-256 file encryption — military-grade encryption. Free gets 3 files/day. " +
                "  Standard/Pro/Enterprise get unlimited.\n" +
                "• Folder hide & lock — completely hide folders from view. Standard+ only.\n" +
                "• Secure file shredder — permanently deletes files so they cannot be recovered. Standard+ only.\n" +
                "• SHA-256 integrity check — verifies files have not been tampered with. Standard+ only.\n" +
                "• Cloud vault backup — encrypted backup to the cloud. Pro & Enterprise only.\n" +
                "AES-256 is the same encryption standard used by governments and banks.");

            // ── INTRUDER DEFENSE ─────────────────────────────────────
            ai.TrainAI("intruder defense webcam capture screenshot alarm email gps remote wipe",
                "OnyxLock Intruder Defense features:\n" +
                "• Failed attempt tracking — logs every wrong password attempt. ALL plans.\n" +
                "• Webcam intruder capture — takes a photo of anyone who fails to log in. Standard+.\n" +
                "• Screenshot on intrusion — captures the screen on failed attempts. Standard+.\n" +
                "• Max volume alarm — triggers loud alarm on intrusion. Standard+.\n" +
                "• Email alert on intrusion — sends you an email when someone tries to break in. Pro+.\n" +
                "• GPS location log on breach — logs the location of the device on breach. Pro+.\n" +
                "• Remote wipe trigger — remotely erase your data if device is stolen. Enterprise only.\n" +
                "These features work together to catch and deter intruders.");

            // ── APP LOCK & MONITORING ────────────────────────────────
            ai.TrainAI("app blocker stealth mode activity log keylogger usb blocking monitoring",
                "OnyxLock App Lock & Monitoring features:\n" +
                "• App blocker — block specific apps from being opened. Free gets 2 apps, " +
                "  Standard/Pro/Enterprise get unlimited.\n" +
                "• Stealth mode — OnyxLock hides itself and runs invisibly in the background. Standard+.\n" +
                "• Activity log & export — full log of all system activity. Free gets last 20 entries, " +
                "  Standard+ gets full unlimited logs with export.\n" +
                "• Keylogger detection — detects and alerts if a keylogger is installed. Pro+ only.\n" +
                "• USB device blocking — prevents unauthorized USB devices from connecting. Pro+ only.");

            // ── SUPPORT & LICENSING ──────────────────────────────────
            ai.TrainAI("support devices licensing white label resell custom branding",
                "OnyxLock Support & Licensing:\n" +
                "• Free & Standard — 1 device only.\n" +
                "• Pro — up to 3 devices.\n" +
                "• Enterprise — unlimited devices.\n" +
                "• Priority support — Pro & Enterprise plans.\n" +
                "• White-label / resell rights — Enterprise only. Sell OnyxLock under your own brand.\n" +
                "• Custom branding — Enterprise only. Add your own logo and brand identity.\n" +
                "For Enterprise inquiries, use the Enterprise Inquiry button on the website.");

            // ── FREE TRIAL ───────────────────────────────────────────
            ai.TrainAI("free trial how to start",
                "OnyxLock offers a 7-day free trial on all paid plans (Standard, Pro, Enterprise). " +
                "No risk. Click 'Start Free Trial' on the OnyxLock website to begin. " +
                "You get full access to all features of your chosen plan during the trial.");

            // ── COMMON USER QUESTIONS ────────────────────────────────
            ai.TrainAI("forgot password locked out cannot access",
                "If you are locked out of OnyxLock:\n" +
                "1. Use your backup unlock key if you set one (Standard+ feature).\n" +
                "2. Check your registered email for a recovery option.\n" +
                "3. Contact OnyxLock priority support (Pro/Enterprise users get faster response).\n" +
                "4. For Free/Standard users, use the standard support channel.\n" +
                "Always set a backup unlock key when setting up — it prevents lockouts.");

            ai.TrainAI("how secure is onyxlock encryption",
                "OnyxLock uses AES-256 encryption — the same standard used by the US military, " +
                "banks, and governments worldwide. AES-256 has never been cracked by brute force. " +
                "SHA-256 integrity checks ensure your files have not been altered. " +
                "All data is encrypted locally on your device before any cloud backup.");

            ai.TrainAI("difference between pro and standard plan upgrade",
                "Key differences between Standard and Pro:\n" +
                "• Pro adds: animated lock themes, cloud vault backup, email alerts on intrusion, " +
                "  GPS location logging, keylogger detection, USB device blocking, priority support.\n" +
                "• Pro supports 3 devices vs Standard's 1 device.\n" +
                "• Pro is ideal if you need remote monitoring and advanced threat detection.\n" +
                "Upgrade anytime from your OnyxLock account dashboard.");

            ai.TrainAI("what is stealth mode how does it work",
                "Stealth Mode in OnyxLock (Standard+ plans) makes the app invisible. " +
                "It does not appear in the taskbar, system tray, or app list. " +
                "It runs silently in the background, monitoring and protecting without detection. " +
                "This is ideal for shared computers or when you do not want others to know " +
                "the system is protected. Only you can access it with your master credentials.");

            ai.TrainAI("remote wipe what is it enterprise",
                "Remote Wipe (Enterprise plan only) lets you erase all data on your device " +
                "from anywhere in the world if it is lost or stolen. " +
                "This protects sensitive business data from falling into the wrong hands. " +
                "Trigger it from your OnyxLock admin dashboard remotely. " +
                "Use this feature carefully — it is irreversible.");

            ai.TrainAI("webcam capture intruder photo how",
                "Webcam Intruder Capture (Standard+ plans) automatically takes a photo " +
                "using your device's webcam when someone enters the wrong password. " +
                "The photo is saved in your OnyxLock activity log with a timestamp. " +
                "Combined with Screenshot on Intrusion, you get full evidence of who tried to access your system.");

            ai.TrainAI("usb device blocking how to enable",
                "USB Device Blocking (Pro & Enterprise) prevents unauthorized USB drives, " +
                "keyboards, or other devices from connecting to your computer. " +
                "This stops data theft via USB and blocks hardware keyloggers. " +
                "Enable it in OnyxLock Settings → Security → USB Control. " +
                "You can whitelist trusted devices so your own USB devices still work.");

            ai.TrainAI("activity log what is logged export",
                "OnyxLock Activity Log records all security events:\n" +
                "• Lock/unlock events with timestamps\n" +
                "• Failed login attempts with photos (if webcam capture enabled)\n" +
                "• File encryption and shredding events\n" +
                "• App block events\n" +
                "• USB connection attempts\n" +
                "• Intrusion alerts\n" +
                "Free plan: last 20 entries only. Standard+ : full history with export to CSV/PDF.");
        }
    }
}