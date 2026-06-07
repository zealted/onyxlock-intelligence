
using System;
using System.Windows.Forms;

namespace SecureLockApp
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ── SILENT MODE: launched by Windows Task Scheduler for App Lock ──
            // Starts minimized to tray, runs the app-lock monitor only.
            bool silent = args != null && System.Array.IndexOf(args, "--silent") >= 0;
            if (silent)
            {
                var f1 = new Form1();
                f1.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                f1.ShowInTaskbar = false;
                Application.Run(f1);
                return;
            }

            // ── ALWAYS show pricing / intro first ─────────────────────────
            Application.Run(new FormIntro());
        }
    }
}
