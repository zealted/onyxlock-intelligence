// WmpShim.cs — replaces WMPLib.WindowsMediaPlayer for .NET 10
// WMPLib is a COM type library that requires Windows Media Player registration.
// On .NET 10 SDK-style projects the COM interop cannot be auto-generated at build time
// without WMP being registered. This shim reproduces the surface the app actually uses.
using System;
using System.Diagnostics;
using System.IO;
using System.Media;

namespace WMPLib
{
    // ── Thin wrappers that mirror the WMPLib surface used in this project ──

    public class WMPSettings
    {
        private int _volume = 50;
        public int volume
        {
            get => _volume;
            set { _volume = Math.Clamp(value, 0, 100); }
        }
        public bool mute { get; set; }
        public void setMode(string mode, bool val) { /* loop not needed without COM */ }
    }

    public class WMPControls
    {
        private readonly WindowsMediaPlayer _owner;
        internal WMPControls(WindowsMediaPlayer owner) => _owner = owner;
        public void play()  => _owner.InternalPlay();
        public void stop()  => _owner.InternalStop();
        public void pause() => _owner.InternalStop();
    }

    /// <summary>
    /// Minimal shim for WindowsMediaPlayer.
    /// Plays WAV via SoundPlayer; plays MP3/WMA by launching the system default player.
    /// </summary>
    public class WindowsMediaPlayer : IDisposable
    {
        private string _url = "";
        private SoundPlayer _wav;

        public WMPSettings settings { get; } = new WMPSettings();
        public WMPControls controls { get; }

        public WindowsMediaPlayer() => controls = new WMPControls(this);

        public string URL
        {
            get => _url;
            set { _url = value ?? ""; InternalStop(); }
        }

        internal void InternalPlay()
        {
            if (string.IsNullOrEmpty(_url) || !File.Exists(_url)) return;
            try
            {
                string ext = Path.GetExtension(_url).ToLowerInvariant();
                if (ext == ".wav")
                {
                    _wav?.Dispose();
                    _wav = new SoundPlayer(_url);
                    _wav.Play();
                }
                else
                {
                    // MP3/WMA — open with the system default media player
                    Process.Start(new ProcessStartInfo(_url) { UseShellExecute = true });
                }
            }
            catch { /* audio is non-critical */ }
        }

        internal void InternalStop()
        {
            try { _wav?.Stop(); } catch { }
        }

        public void Dispose()
        {
            InternalStop();
            _wav?.Dispose();
        }
    }
}
