using System.Windows.Forms;

namespace SecureLockApp
{
    /// <summary>
    /// Drop-in replacement for Microsoft.VisualBasic.Interaction.InputBox
    /// which is not available in .NET 10 without extra baggage.
    /// </summary>
    internal static class WinFormsInputBox
    {
        public static string Show(string prompt, string title = "", string defaultValue = "")
        {
            using var form  = new Form();
            using var label = new Label();
            using var txt   = new TextBox();
            using var ok    = new Button();
            using var cancel = new Button();

            form.Text          = title;
            form.Width         = 420;
            form.Height        = 160;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterParent;
            form.MaximizeBox   = false;
            form.MinimizeBox   = false;

            label.Text   = prompt;
            label.Left   = 12; label.Top = 12;
            label.Width  = 380; label.Height = 28;

            txt.Left  = 12; txt.Top = 44;
            txt.Width = 380; txt.Text = defaultValue;

            ok.Text          = "OK";
            ok.Left          = 228; ok.Top = 80;
            ok.Width         = 80;
            ok.DialogResult  = DialogResult.OK;

            cancel.Text         = "Cancel";
            cancel.Left         = 316; cancel.Top = 80;
            cancel.Width        = 80;
            cancel.DialogResult = DialogResult.Cancel;

            form.Controls.AddRange(new Control[] { label, txt, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;

            return form.ShowDialog() == DialogResult.OK ? txt.Text : "";
        }
    }
}
