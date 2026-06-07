using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SecureLockApp
{
    // Scrollable panel — invisible scrollbar (mouse wheel still works).
    internal class DarkScrollPanel : Panel
    {
        [DllImport("user32.dll")]
        private static extern int ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
        private const int SB_BOTH = 3;

        public DarkScrollPanel()
        {
            AutoScroll = true;
            DoubleBuffered = true;
        }

        // Suppress the native Windows scrollbar entirely
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (IsHandleCreated)
                ShowScrollBar(this.Handle, SB_BOTH, false);
        }

        // No custom scrollbar drawn — panel is completely clean
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
        }

        protected override void OnScroll(ScrollEventArgs se) { base.OnScroll(se); Invalidate(); }
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); Invalidate(); }
        protected override void OnResize(EventArgs e) { base.OnResize(e); Invalidate(); }
    }

    // ── DarkScrollFlowPanel ─────────────────────────────────────────────────
    internal class DarkScrollFlowPanel : FlowLayoutPanel
    {
        [DllImport("user32.dll")]
        private static extern int ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
        private const int SB_BOTH = 3;

        public DarkScrollFlowPanel()
        {
            AutoScroll = true;
            DoubleBuffered = true;
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (IsHandleCreated)
                ShowScrollBar(this.Handle, SB_BOTH, false);
        }

        protected override void OnPaint(PaintEventArgs e) { base.OnPaint(e); }
        protected override void OnScroll(ScrollEventArgs se) { base.OnScroll(se); Invalidate(); }
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); Invalidate(); }
        protected override void OnResize(EventArgs e) { base.OnResize(e); Invalidate(); }
    }

    internal class Box { }
}
