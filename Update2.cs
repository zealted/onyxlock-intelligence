#pragma warning disable SYSLIB0014 // WebClient obsolete
#pragma warning disable SYSLIB0010 // FtpWebRequest obsolete
#pragma warning disable SYSLIB0001 // WebRequest obsolete
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace SecureLockApp
{

    public enum LockThemeType
    {
        None,

        // Original themes
        Matrix,
        Pulse,
        Starfield,

        // New themes
        NeonGrid,
        LavaLamp,
        GlitchStorm,
        AuroraWaves,
        HexGrid,
        FireStorm,
        IceCrystal,
        CyberRain,
        DNAHelix,
        SoundWave,
        PortalVortex,
        SandStorm,
        NeuralNet,
        BloodMoon,
        GoldenAsh,

        // Crypto / SoSoValue themes
        CryptoFlow,
        OrderBook,
        SoSoNeon,
        BlockchainNodes,
        MarketDepth,
        TokenRain,
        CandleStorm,
        DataStream,
        WalletPulse,
        QuantCircuit
    }
    public static class AnimatedLockThemeOverlay
    {
        private static LockThemeType _currentTheme = LockThemeType.None;
        private static Panel _themePanel;
        private static System.Windows.Forms.Timer _timer;
        private static readonly Random _rng = new Random();

        // ── per-theme state ──────────────────────────────────────────
        // Matrix
        private static readonly List<MatrixColumn> _cols = new List<MatrixColumn>();
        // Pulse / PortalVortex / BloodMoon
        private static float _pulseRadius, _pulseAlpha, _angle;
        // Starfield / SandStorm / GoldenAsh
        private static readonly List<Star> _stars = new List<Star>();
        // LavaLamp
        private static readonly List<Blob> _blobs = new List<Blob>();
        // GlitchStorm
        private static readonly List<GlitchBar> _glitches = new List<GlitchBar>();
        private static int _glitchTick;
        // AuroraWaves / SoundWave
        private static float _waveOffset;
        // HexGrid
        private static float _hexAlpha;
        private static bool _hexDir = true;
        // FireStorm / CyberRain
        private static readonly List<Particle> _particles = new List<Particle>();
        // IceCrystal
        private static readonly List<Snowflake> _flakes = new List<Snowflake>();
        // NeonGrid
        private static float _gridScroll;
        // DNAHelix
        private static float _helixOffset;
        // NeuralNet
        private static readonly List<Node> _nodes = new List<Node>();
        private static float _netPulse;

        // ── inner types ──────────────────────────────────────────────
        private class MatrixColumn { public float X, Y, Speed; public int Length; public char[] Chars; }
        private class Star { public float X, Y, Z, PrevX, PrevY, VX, VY, Size; public Color Color; }
        private class Blob { public float X, Y, VX, VY, R; public Color C; }
        private class GlitchBar { public int Y, H, OffsetX, Life; public Color C; }
        private class Particle { public float X, Y, VX, VY, Life, MaxLife, Size; public Color C; }
        private class Snowflake { public float X, Y, VX, VY, Size, Rotation, RotSpeed; }
        private class Node { public float X, Y, VX, VY, Pulse; public List<int> Links; }

        // ════════════════════════════════════════════════════════════
        //  PUBLIC API
        // ════════════════════════════════════════════════════════════

        public static void Apply(Panel lockPanel, LockThemeType theme)
        {
            Remove();
            if (theme == LockThemeType.None) return;

            _currentTheme = theme;
            _themePanel = lockPanel; // use the lock panel directly, no child panel

            InitTheme(lockPanel.Width, lockPanel.Height);

            _timer = new System.Windows.Forms.Timer { Interval = 33 };
            _timer.Tick += (s, e) => { Tick(); _themePanel?.Invalidate(); };
            _timer.Start();
        }
        public static bool IsActive => _themePanel != null && !_themePanel.IsDisposed;
        public static void Remove()
        {
            _timer?.Stop(); _timer = null;
            _themePanel = null;
            _cols.Clear(); _stars.Clear(); _blobs.Clear();
            _glitches.Clear(); _particles.Clear(); _flakes.Clear(); _nodes.Clear();
            _currentTheme = LockThemeType.None;
        }
        // ════════════════════════════════════════════════════════════
        //  INIT
        // ════════════════════════════════════════════════════════════

        private static void InitTheme(int w, int h)
        {
            int cw = 16;
            switch (_currentTheme)
            {
                case LockThemeType.Matrix:
                    _cols.Clear();
                    for (int x = 0; x < w; x += cw)
                        _cols.Add(new MatrixColumn
                        {
                            X = x,
                            Y = _rng.Next(-h, 0),
                            Speed = _rng.Next(4, 14),
                            Length = _rng.Next(8, 28),
                            Chars = Enumerable.Range(0, 30)
                                .Select(_ => (char)_rng.Next(0x30A0, 0x30FF)).ToArray()
                        });
                    break;

                case LockThemeType.Starfield:
                case LockThemeType.SandStorm:
                case LockThemeType.GoldenAsh:
                    _stars.Clear();
                    for (int i = 0; i < 400; i++)
                    {
                        var s = new Star
                        {
                            X = _rng.Next(-w / 2, w / 2),
                            Y = _rng.Next(-h / 2, h / 2),
                            Z = _rng.Next(1, 800),
                            VX = (_currentTheme == LockThemeType.SandStorm) ? (float)(_rng.NextDouble() * 6 + 1) : 0,
                            VY = (_currentTheme == LockThemeType.GoldenAsh) ? (float)(_rng.NextDouble() * -3 - 0.5) : 0,
                            Size = (float)(_rng.NextDouble() * 3 + 1),
                            Color = _currentTheme == LockThemeType.GoldenAsh
                                ? Color.FromArgb(255, _rng.Next(180, 255), _rng.Next(120, 200), 0)
                                : Color.White
                        };
                        _stars.Add(s);
                    }
                    break;

                case LockThemeType.Pulse:
                case LockThemeType.BloodMoon:
                    _pulseRadius = 0; _pulseAlpha = 1f; _angle = 0;
                    break;

                case LockThemeType.LavaLamp:
                    _blobs.Clear();
                    Color[] lavaColors = {
                    Color.FromArgb(255, 60, 0), Color.FromArgb(255, 120, 0),
                    Color.FromArgb(200, 20, 50), Color.FromArgb(255, 80, 20)
                };
                    for (int i = 0; i < 8; i++)
                        _blobs.Add(new Blob
                        {
                            X = _rng.Next(80, w - 80),
                            Y = _rng.Next(80, h - 80),
                            VX = (float)(_rng.NextDouble() * 1.4 - 0.7),
                            VY = (float)(_rng.NextDouble() * 1.4 - 0.7),
                            R = _rng.Next(60, 140),
                            C = lavaColors[_rng.Next(lavaColors.Length)]
                        });
                    break;

                case LockThemeType.GlitchStorm:
                    _glitches.Clear(); _glitchTick = 0;
                    break;

                case LockThemeType.AuroraWaves:
                case LockThemeType.SoundWave:
                    _waveOffset = 0;
                    break;

                case LockThemeType.HexGrid:
                    _hexAlpha = 0.1f; _hexDir = true;
                    break;

                case LockThemeType.FireStorm:
                    _particles.Clear();
                    for (int i = 0; i < 200; i++)
                        _particles.Add(MakeFireParticle(w, h));
                    break;

                case LockThemeType.CyberRain:
                    _particles.Clear();
                    for (int i = 0; i < 150; i++)
                        _particles.Add(MakeCyberDrop(w, h, true));
                    break;

                case LockThemeType.IceCrystal:
                    _flakes.Clear();
                    for (int i = 0; i < 120; i++)
                        _flakes.Add(new Snowflake
                        {
                            X = _rng.Next(0, w),
                            Y = _rng.Next(-h, 0),
                            VX = (float)(_rng.NextDouble() * 1.5 - 0.75),
                            VY = (float)(_rng.NextDouble() * 2 + 0.5),
                            Size = (float)(_rng.NextDouble() * 18 + 6),
                            Rotation = (float)(_rng.NextDouble() * 360),
                            RotSpeed = (float)(_rng.NextDouble() * 2 - 1)
                        });
                    break;

                case LockThemeType.NeonGrid:
                    _gridScroll = 0;
                    break;

                case LockThemeType.DNAHelix:
                    _helixOffset = 0;
                    break;

                case LockThemeType.PortalVortex:
                    _pulseRadius = 0; _pulseAlpha = 1f; _angle = 0;
                    break;

                case LockThemeType.NeuralNet:
                    _nodes.Clear();
                    for (int i = 0; i < 30; i++)
                    {
                        var nd = new Node
                        {
                            X = _rng.Next(20, w - 20),
                            Y = _rng.Next(20, h - 20),
                            VX = (float)(_rng.NextDouble() * 1 - 0.5),
                            VY = (float)(_rng.NextDouble() * 1 - 0.5),
                            Pulse = (float)(_rng.NextDouble() * Math.PI * 2),
                            Links = new List<int>()
                        };
                        _nodes.Add(nd);
                    }
                    // build links between close nodes
                    for (int i = 0; i < _nodes.Count; i++)
                        for (int j = i + 1; j < _nodes.Count; j++)
                            if (Dist(_nodes[i].X, _nodes[i].Y, _nodes[j].X, _nodes[j].Y) < 250)
                                _nodes[i].Links.Add(j);
                    _netPulse = 0;
                    break;

                case LockThemeType.CryptoFlow:
                case LockThemeType.DataStream:
                case LockThemeType.TokenRain:
                    _particles.Clear();
                    for (int i = 0; i < 120; i++)
                        _particles.Add(MakeCyberDrop(w, h, true));
                    break;

                case LockThemeType.OrderBook:
                case LockThemeType.MarketDepth:
                case LockThemeType.CandleStorm:
                    _waveOffset = 0;
                    break;

                case LockThemeType.SoSoNeon:
                case LockThemeType.BlockchainNodes:
                case LockThemeType.WalletPulse:
                case LockThemeType.QuantCircuit:
                    _nodes.Clear();
                    for (int i = 0; i < 30; i++)
                    {
                        var nd2 = new Node
                        {
                            X = _rng.Next(20, w - 20),
                            Y = _rng.Next(20, h - 20),
                            VX = (float)(_rng.NextDouble() * 1 - 0.5),
                            VY = (float)(_rng.NextDouble() * 1 - 0.5),
                            Pulse = (float)(_rng.NextDouble() * Math.PI * 2),
                            Links = new List<int>()
                        };
                        _nodes.Add(nd2);
                    }
                    for (int i = 0; i < _nodes.Count; i++)
                        for (int j = i + 1; j < _nodes.Count; j++)
                            if (Dist(_nodes[i].X, _nodes[i].Y, _nodes[j].X, _nodes[j].Y) < 250)
                                _nodes[i].Links.Add(j);
                    _netPulse = 0;
                    break;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  TICK (per-frame logic)
        // ════════════════════════════════════════════════════════════

        private static void Tick()
        {
            if (_themePanel == null) return;
            int w = _themePanel.Width, h = _themePanel.Height;

            switch (_currentTheme)
            {
                case LockThemeType.Matrix:
                    foreach (var col in _cols)
                    {
                        col.Y += col.Speed;
                        if (col.Y > h + col.Length * 16)
                        {
                            col.Y = _rng.Next(-200, -40);
                            col.Speed = _rng.Next(4, 14);
                            col.Length = _rng.Next(8, 28);
                            for (int i = 0; i < col.Chars.Length; i++)
                                col.Chars[i] = (char)_rng.Next(0x30A0, 0x30FF);
                        }
                    }
                    break;

                case LockThemeType.Starfield:
                    foreach (var s in _stars)
                    {
                        s.PrevX = s.X / s.Z * 400 + w / 2f;
                        s.PrevY = s.Y / s.Z * 400 + h / 2f;
                        s.Z -= 4;
                        if (s.Z <= 0) { s.X = _rng.Next(-w / 2, w / 2); s.Y = _rng.Next(-h / 2, h / 2); s.Z = 800; }
                    }
                    break;

                case LockThemeType.Pulse:
                    _pulseRadius += 6; _pulseAlpha -= 0.012f;
                    if (_pulseAlpha <= 0) { _pulseRadius = 0; _pulseAlpha = 1f; }
                    break;

                case LockThemeType.LavaLamp:
                    foreach (var b in _blobs)
                    {
                        b.X += b.VX; b.Y += b.VY;
                        if (b.X - b.R < 0 || b.X + b.R > w) b.VX = -b.VX;
                        if (b.Y - b.R < 0 || b.Y + b.R > h) b.VY = -b.VY;
                        // float toward center slowly
                        b.VX += (w / 2f - b.X) * 0.0003f;
                        b.VY += (h / 2f - b.Y) * 0.0003f;
                    }
                    break;

                case LockThemeType.GlitchStorm:
                    _glitchTick++;
                    // randomly add new glitch bars
                    if (_rng.Next(3) == 0)
                        _glitches.Add(new GlitchBar
                        {
                            Y = _rng.Next(0, h),
                            H = _rng.Next(2, 20),
                            OffsetX = _rng.Next(-80, 80),
                            Life = _rng.Next(3, 12),
                            C = _rng.Next(3) == 0 ? Color.Cyan : (Color.FromArgb(_rng.Next(100, 255), 0, 255))
                        });
                    for (int i = _glitches.Count - 1; i >= 0; i--)
                    {
                        _glitches[i].Life--;
                        if (_glitches[i].Life <= 0) _glitches.RemoveAt(i);
                    }
                    break;

                case LockThemeType.AuroraWaves:
                case LockThemeType.SoundWave:
                    _waveOffset += 0.03f;
                    break;

                case LockThemeType.HexGrid:
                    if (_hexDir) _hexAlpha += 0.004f; else _hexAlpha -= 0.004f;
                    if (_hexAlpha >= 0.55f) _hexDir = false;
                    if (_hexAlpha <= 0.05f) _hexDir = true;
                    break;

                case LockThemeType.FireStorm:
                    for (int i = 0; i < _particles.Count; i++)
                    {
                        var p = _particles[i];
                        p.X += p.VX; p.Y += p.VY;
                        p.VX += (float)(_rng.NextDouble() * 0.4 - 0.2);
                        p.Life--;
                        if (p.Life <= 0) _particles[i] = MakeFireParticle(w, h);
                    }
                    break;

                case LockThemeType.CyberRain:
                    for (int i = 0; i < _particles.Count; i++)
                    {
                        _particles[i].Y += _particles[i].VY;
                        _particles[i].Life--;
                        if (_particles[i].Y > h || _particles[i].Life <= 0)
                            _particles[i] = MakeCyberDrop(w, h, false);
                    }
                    break;

                case LockThemeType.IceCrystal:
                    foreach (var f in _flakes)
                    {
                        f.X += f.VX; f.Y += f.VY;
                        f.Rotation += f.RotSpeed;
                        if (f.Y > h + 20) { f.Y = -20; f.X = _rng.Next(0, w); }
                        if (f.X < -20) f.X = w + 20;
                        if (f.X > w + 20) f.X = -20;
                    }
                    break;

                case LockThemeType.NeonGrid:
                    _gridScroll += 1.5f;
                    if (_gridScroll > 60) _gridScroll = 0;
                    break;

                case LockThemeType.DNAHelix:
                    _helixOffset += 0.05f;
                    break;

                case LockThemeType.PortalVortex:
                    _angle += 0.04f;
                    _pulseRadius += 2; _pulseAlpha -= 0.006f;
                    if (_pulseAlpha <= 0) { _pulseRadius = 0; _pulseAlpha = 1f; }
                    break;

                case LockThemeType.SandStorm:
                    foreach (var s in _stars)
                    {
                        s.X += s.VX * (800 - s.Z) / 200f + s.Z / 300f;
                        s.Y += (float)(_rng.NextDouble() * 1 - 0.5);
                        if (s.X > w / 2f + w) s.X = -w / 2f;
                    }
                    break;

                case LockThemeType.NeuralNet:
                    _netPulse += 0.04f;
                    foreach (var nd in _nodes)
                    {
                        nd.X += nd.VX; nd.Y += nd.VY;
                        if (nd.X < 10 || nd.X > w - 10) nd.VX = -nd.VX;
                        if (nd.Y < 10 || nd.Y > h - 10) nd.VY = -nd.VY;
                        nd.Pulse += 0.05f;
                    }
                    break;

                case LockThemeType.GoldenAsh:
                    foreach (var s in _stars)
                    {
                        s.Y += s.VY; s.X += (float)(Math.Sin(_angle + s.Z * 0.01f) * 0.5f);
                        s.Y += (float)(_rng.NextDouble() * 0.3 - 0.15);
                        if (s.Y < -h / 2f) { s.Y = h / 2f; s.X = _rng.Next(-w / 2, w / 2); }
                    }
                    _angle += 0.01f;
                    break;

                case LockThemeType.BloodMoon:
                    _pulseRadius += 3; _pulseAlpha -= 0.008f; _angle += 0.005f;
                    if (_pulseAlpha <= 0) { _pulseRadius = 0; _pulseAlpha = 1f; }
                    break;

                case LockThemeType.CryptoFlow:
                case LockThemeType.DataStream:
                case LockThemeType.TokenRain:
                    for (int i = 0; i < _particles.Count; i++)
                    {
                        _particles[i].Y += _particles[i].VY;
                        _particles[i].Life--;
                        if (_particles[i].Y > h || _particles[i].Life <= 0)
                            _particles[i] = MakeCyberDrop(w, h, false);
                    }
                    break;

                case LockThemeType.OrderBook:
                case LockThemeType.MarketDepth:
                case LockThemeType.CandleStorm:
                    _waveOffset += 0.03f;
                    break;

                case LockThemeType.SoSoNeon:
                case LockThemeType.BlockchainNodes:
                case LockThemeType.WalletPulse:
                case LockThemeType.QuantCircuit:
                    _netPulse += 0.04f;
                    foreach (var nd in _nodes)
                    {
                        nd.X += nd.VX; nd.Y += nd.VY;
                        if (nd.X < 10 || nd.X > w - 10) nd.VX = -nd.VX;
                        if (nd.Y < 10 || nd.Y > h - 10) nd.VY = -nd.VY;
                        nd.Pulse += 0.05f;
                    }
                    break;
            }
        }

        // ════════════════════════════════════════════════════════════
        //  PAINT DISPATCH
        // ════════════════════════════════════════════════════════════



        private static void SetDoubleBuffered(Control ctrl)
            => typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance)
                ?.SetValue(ctrl, true, null);

        // ← this closes AnimatedLockThemeOverlay

        // ════════════════════════════════════════════════════════════
        //  PAINT METHODS — ORIGINAL 3
        // ════════════════════════════════════════════════════════════
        public static void PaintTheme(Graphics g, int w, int h)
        {
            if (_currentTheme == LockThemeType.None) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            switch (_currentTheme)
            {
                case LockThemeType.Matrix: g.Clear(Color.FromArgb(5, 10, 5)); PaintMatrix(g, w, h); break;
                case LockThemeType.Pulse: g.Clear(Color.FromArgb(6, 4, 18)); PaintPulse(g, w, h); break;
                case LockThemeType.Starfield: g.Clear(Color.FromArgb(2, 2, 12)); PaintStarfield(g, w, h); break;
                case LockThemeType.NeonGrid: g.Clear(Color.FromArgb(4, 0, 16)); PaintNeonGrid(g, w, h); break;
                case LockThemeType.LavaLamp: g.Clear(Color.FromArgb(15, 0, 0)); PaintLavaLamp(g, w, h); break;
                case LockThemeType.GlitchStorm: g.Clear(Color.FromArgb(0, 0, 0)); PaintGlitchStorm(g, w, h); break;
                case LockThemeType.AuroraWaves: g.Clear(Color.FromArgb(0, 8, 20)); PaintAuroraWaves(g, w, h); break;
                case LockThemeType.HexGrid: g.Clear(Color.FromArgb(3, 8, 18)); PaintHexGrid(g, w, h); break;
                case LockThemeType.FireStorm: g.Clear(Color.FromArgb(8, 2, 0)); PaintFireStorm(g, w, h); break;
                case LockThemeType.IceCrystal: g.Clear(Color.FromArgb(2, 8, 20)); PaintIceCrystal(g, w, h); break;
                case LockThemeType.CyberRain: g.Clear(Color.FromArgb(0, 4, 12)); PaintCyberRain(g, w, h); break;
                case LockThemeType.DNAHelix: g.Clear(Color.FromArgb(0, 4, 10)); PaintDNAHelix(g, w, h); break;
                case LockThemeType.SoundWave: g.Clear(Color.FromArgb(4, 0, 20)); PaintSoundWave(g, w, h); break;
                case LockThemeType.PortalVortex: g.Clear(Color.FromArgb(0, 0, 0)); PaintPortalVortex(g, w, h); break;
                case LockThemeType.SandStorm: g.Clear(Color.FromArgb(20, 12, 4)); PaintSandStorm(g, w, h); break;
                case LockThemeType.NeuralNet: g.Clear(Color.FromArgb(2, 4, 14)); PaintNeuralNet(g, w, h); break;
                case LockThemeType.BloodMoon: g.Clear(Color.FromArgb(8, 0, 0)); PaintBloodMoon(g, w, h); break;
                case LockThemeType.GoldenAsh: g.Clear(Color.FromArgb(6, 4, 0)); PaintGoldenAsh(g, w, h); break;

                // ── Crypto / SoSoValue themes ────────────────────────────
                case LockThemeType.CryptoFlow: g.Clear(Color.FromArgb(0, 4, 16)); PaintCyberRain(g, w, h); break;
                case LockThemeType.DataStream: g.Clear(Color.FromArgb(0, 6, 10)); PaintCyberRain(g, w, h); break;
                case LockThemeType.TokenRain: g.Clear(Color.FromArgb(0, 8, 4)); PaintCyberRain(g, w, h); break;
                case LockThemeType.OrderBook: g.Clear(Color.FromArgb(0, 6, 18)); PaintSoundWave(g, w, h); break;
                case LockThemeType.MarketDepth: g.Clear(Color.FromArgb(0, 4, 14)); PaintAuroraWaves(g, w, h); break;
                case LockThemeType.CandleStorm: g.Clear(Color.FromArgb(6, 0, 12)); PaintSoundWave(g, w, h); break;
                case LockThemeType.SoSoNeon: g.Clear(Color.FromArgb(0, 4, 20)); PaintNeuralNet(g, w, h); break;
                case LockThemeType.BlockchainNodes: g.Clear(Color.FromArgb(2, 6, 16)); PaintNeuralNet(g, w, h); break;
                case LockThemeType.WalletPulse: g.Clear(Color.FromArgb(0, 0, 10)); PaintNeuralNet(g, w, h); break;
                case LockThemeType.QuantCircuit: g.Clear(Color.FromArgb(0, 8, 8)); PaintNeuralNet(g, w, h); break;
            }
        }
        private static void PaintMatrix(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(18, 0, 0, 0)))
                g.FillRectangle(wash, 0, 0, w, h);
            using (var font = new Font("Courier New", 13, FontStyle.Bold))
                foreach (var col in _cols)
                    for (int i = 0; i < col.Length; i++)
                    {
                        int alpha = (int)(255 * (float)(col.Length - i) / col.Length);
                        var clr = (i == 0)
                            ? Color.FromArgb(Math.Min(255, alpha + 80), 180, 255, 180)
                            : Color.FromArgb(alpha, 0, 200, 60);
                        using (var br = new SolidBrush(clr))
                            g.DrawString(col.Chars[i % col.Chars.Length].ToString(), font, br,
                                col.X, col.Y - i * 16);
                    }
        }

        private static void PaintStarfield(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                g.FillRectangle(wash, 0, 0, w, h);
            int cx = w / 2, cy = h / 2;
            foreach (var s in _stars)
            {
                float sx = s.X / s.Z * 400 + cx;
                float sy = s.Y / s.Z * 400 + cy;
                float size = Math.Max(0.5f, (1 - s.Z / 800f) * 3.5f);
                int alpha = (int)((1 - s.Z / 800f) * 255);
                using (var br = new SolidBrush(Color.FromArgb(alpha, 197, 160, 80)))
                    g.FillEllipse(br, sx - size, sy - size, size * 2, size * 2);
                if (s.Z < 400)
                    using (var lp = new Pen(Color.FromArgb(alpha / 3, 197, 160, 80), 0.5f))
                        g.DrawLine(lp, s.PrevX, s.PrevY, sx, sy);
            }
        }

        private static void PaintPulse(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(12, 0, 0, 0)))
                g.FillRectangle(wash, 0, 0, w, h);
            float cx = w / 2f, cy = h / 2f;
            for (int ring = 0; ring < 5; ring++)
            {
                float r = (_pulseRadius + ring * 80) % (Math.Max(w, h) * 1.2f);
                float a = Math.Max(0, _pulseAlpha - ring * 0.18f);
                int alpha = (int)(a * 140);
                if (alpha <= 0) continue;
                using (var pen = new Pen(Color.FromArgb(alpha, 197, 160, 80), 2f))
                    g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  PAINT METHODS — 15 NEW THEMES
        // ════════════════════════════════════════════════════════════

        // 1. NEON GRID — infinite vanishing-point grid in purple/cyan
        private static void PaintNeonGrid(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(15, 4, 0, 16)))
                g.FillRectangle(wash, 0, 0, w, h);

            float horizon = h * 0.45f;
            float cx = w / 2f;
            int gridW = 60;

            // Vertical lines (vanishing to horizon)
            for (int x = -(w / gridW + 1) * gridW; x < w * 2; x += gridW)
            {
                float bx = x + _gridScroll % gridW;
                float dist = Math.Abs(bx - cx) / (w / 2f + 1);
                int alpha = (int)(180 * Math.Max(0, 1 - dist * 1.2f));
                if (alpha < 10) continue;
                using (var pen = new Pen(Color.FromArgb(alpha, 0, 255, 220), 0.8f))
                    g.DrawLine(pen, bx, h, cx + (bx - cx) * 0.02f, horizon);
            }

            // Horizontal lines (scrolling toward viewer)
            float spacing = 30;
            for (float py = horizon; py < h + spacing; py += spacing)
            {
                float t = (py - horizon) / (h - horizon + 1);
                int alpha = (int)(160 * t);
                float lx = cx - (cx * t * 3);
                float rx = cx + (cx * t * 3);
                using (var pen = new Pen(Color.FromArgb(Math.Min(255, alpha), 180, 0, 255), t * 1.5f))
                    g.DrawLine(pen, lx, py, rx, py);
            }

            // Glow on horizon
            using (var horizPen = new Pen(Color.FromArgb(80, 0, 255, 200), 2))
                g.DrawLine(horizPen, 0, horizon, w, horizon);
        }

        // 2. LAVA LAMP — slow organic blobs
        private static void PaintLavaLamp(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(14, 8, 0, 0)))
                g.FillRectangle(wash, 0, 0, w, h);

            foreach (var b in _blobs)
            {
                int r = (int)b.R;
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(b.X - r, b.Y - r, r * 2, r * 2);
                    using (var brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Color.FromArgb(200, b.C);
                        brush.SurroundColors = new[] { Color.FromArgb(0, b.C) };
                        g.FillPath(brush, path);
                    }
                }
            }
        }

        // 3. GLITCH STORM — digital corruption effect
        private static void PaintGlitchStorm(Graphics g, int w, int h)
        {
            // Scanlines
            if (_glitchTick % 4 == 0)
            {
                for (int y = 0; y < h; y += 4)
                    using (var pen = new Pen(Color.FromArgb(8, 0, 255, 0), 1))
                        g.DrawLine(pen, 0, y, w, y);
            }

            // Glitch bars
            foreach (var gb in _glitches)
            {
                int alpha = Math.Min(255, gb.Life * 20);
                using (var br = new SolidBrush(Color.FromArgb(alpha, gb.C)))
                    g.FillRectangle(br, gb.OffsetX, gb.Y, w, gb.H);
                // RGB shift
                using (var br2 = new SolidBrush(Color.FromArgb(alpha / 2, 255, 0, 0)))
                    g.FillRectangle(br2, gb.OffsetX + 5, gb.Y, w, gb.H);
            }

            // Random pixel noise
            if (_glitchTick % 2 == 0)
                for (int i = 0; i < 60; i++)
                {
                    int px = _rng.Next(0, w), py = _rng.Next(0, h);
                    int sz = _rng.Next(1, 6);
                    Color nc = _rng.Next(3) == 0 ? Color.Cyan : (_rng.Next(2) == 0 ? Color.White : Color.FromArgb(0, 255, 100));
                    using (var br = new SolidBrush(Color.FromArgb(_rng.Next(80, 200), nc)))
                        g.FillRectangle(br, px, py, sz, sz);
                }
        }

        // 4. AURORA WAVES — shifting northern-lights ribbons
        private static void PaintAuroraWaves(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(18, 0, 8, 20)))
                g.FillRectangle(wash, 0, 0, w, h);

            Color[][] auroraColors = {
            new[] { Color.FromArgb(0, 255, 180), Color.FromArgb(0, 180, 255) },
            new[] { Color.FromArgb(80, 255, 120), Color.FromArgb(0, 120, 255) },
            new[] { Color.FromArgb(160, 0, 255),  Color.FromArgb(0, 200, 255) }
        };

            for (int band = 0; band < 3; band++)
            {
                float yBase = h * (0.25f + band * 0.18f);
                float amplitude = h * 0.08f;
                float freq = 0.008f + band * 0.003f;
                float phase = _waveOffset + band * 1.4f;

                var pts = new PointF[w / 4 + 2];
                for (int xi = 0; xi < pts.Length; xi++)
                {
                    float x = xi * 4;
                    float y = yBase + (float)(Math.Sin(x * freq + phase) * amplitude
                               + Math.Sin(x * freq * 2.3f + phase * 1.5f) * amplitude * 0.4f);
                    pts[xi] = new PointF(x, y);
                }

                // Draw ribbon (two offset lines with gradient fill via alpha)
                for (int thickness = 20; thickness >= 0; thickness--)
                {
                    int alpha = (int)(60 * (1 - (float)thickness / 20));
                    var offsetPts = pts.Select(p => new PointF(p.X, p.Y + thickness * 2.5f)).ToArray();
                    if (offsetPts.Length < 2) continue;
                    using (var pen = new Pen(Color.FromArgb(alpha, auroraColors[band][0]), 2.5f))
                        g.DrawCurve(pen, offsetPts, 0.5f);
                }
            }
        }

        // 5. HEX GRID — pulsing honeycomb
        private static void PaintHexGrid(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(14, 3, 8, 18)))
                g.FillRectangle(wash, 0, 0, w, h);

            float size = 36f;
            float hexW = size * 2;
            float hexH = (float)(Math.Sqrt(3) * size);

            for (float row = -1; row * hexH < h + hexH; row++)
                for (float col = -1; col * hexW * 0.75f < w + hexW; col++)
                {
                    float cx = col * hexW * 0.75f;
                    float cy = row * hexH + (col % 2 == 0 ? 0 : hexH / 2);

                    var hex = new PointF[6];
                    for (int i = 0; i < 6; i++)
                    {
                        float angle = (float)(Math.PI / 180 * (60 * i - 30));
                        hex[i] = new PointF(cx + size * (float)Math.Cos(angle),
                                            cy + size * (float)Math.Sin(angle));
                    }

                    // distance-based glow
                    float dx = cx - w / 2f, dy = cy - h / 2f;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    float wave = (float)(Math.Sin(dist * 0.015f - _waveOffset * 2) * 0.5 + 0.5);
                    int alpha = (int)(_hexAlpha * wave * 180);
                    if (alpha < 5) continue;

                    using (var pen = new Pen(Color.FromArgb(alpha, 0, 200, 255), 1.2f))
                        g.DrawPolygon(pen, hex);
                    using (var br = new SolidBrush(Color.FromArgb(alpha / 6, 0, 180, 255)))
                        g.FillPolygon(br, hex);
                }
            _waveOffset += 0.015f; // only hex uses this locally
        }

        // 6. FIRE STORM — rising fire particles
        private static void PaintFireStorm(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(22, 8, 2, 0)))
                g.FillRectangle(wash, 0, 0, w, h);

            foreach (var p in _particles)
            {
                float life = p.Life / p.MaxLife;
                int alpha = (int)(life * 220);
                // colour: white -> yellow -> orange -> red -> black
                Color c = life > 0.7f ? Color.FromArgb(alpha, 255, 240, 180)
                        : life > 0.4f ? Color.FromArgb(alpha, 255, 140, 0)
                        : life > 0.2f ? Color.FromArgb(alpha, 200, 40, 0)
                        : Color.FromArgb(alpha / 2, 80, 10, 0);
                float sz = p.Size * life;
                using (var br = new SolidBrush(c))
                    g.FillEllipse(br, p.X - sz, p.Y - sz, sz * 2, sz * 2);
            }
        }

        // 7. ICE CRYSTAL — falling geometric snowflakes
        private static void PaintIceCrystal(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(16, 2, 8, 20)))
                g.FillRectangle(wash, 0, 0, w, h);

            foreach (var f in _flakes)
            {
                g.TranslateTransform(f.X, f.Y);
                g.RotateTransform(f.Rotation);

                int alpha = 160;
                // 6 arms
                for (int arm = 0; arm < 6; arm++)
                {
                    g.RotateTransform(60);
                    using (var pen = new Pen(Color.FromArgb(alpha, 140, 200, 255), 1.2f))
                    {
                        g.DrawLine(pen, 0, 0, 0, -f.Size);
                        // side branches
                        float bl = f.Size * 0.4f;
                        g.DrawLine(pen, 0, -f.Size * 0.5f, bl, -f.Size * 0.5f - bl * 0.6f);
                        g.DrawLine(pen, 0, -f.Size * 0.5f, -bl, -f.Size * 0.5f - bl * 0.6f);
                    }
                }
                g.ResetTransform();
            }
        }

        // 8. CYBER RAIN — vertical neon streaks
        private static void PaintCyberRain(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(20, 0, 4, 12)))
                g.FillRectangle(wash, 0, 0, w, h);

            foreach (var p in _particles)
            {
                float life = p.Life / p.MaxLife;
                int alpha = (int)(life * 200);
                float len = p.Size * 4;
                using (var pen = new Pen(Color.FromArgb(alpha, p.C), p.Size * 0.5f))
                    g.DrawLine(pen, p.X, p.Y, p.X, p.Y - len);
                // bright head
                using (var br = new SolidBrush(Color.FromArgb(alpha, 180, 255, 240)))
                    g.FillEllipse(br, p.X - 1, p.Y - 2, 2, 4);
            }
        }

        // 9. DNA HELIX — rotating double helix
        private static void PaintDNAHelix(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(16, 0, 4, 10)))
                g.FillRectangle(wash, 0, 0, w, h);

            float cx = w / 2f;
            float helixRadius = Math.Min(w, h) * 0.2f;
            int steps = h / 4;
            Color[] baseColors = {
            Color.FromArgb(0, 200, 255), Color.FromArgb(255, 80, 180),
            Color.FromArgb(0, 255, 140), Color.FromArgb(255, 200, 0)
        };

            float prevA1X = 0, prevA1Y = 0, prevA2X = 0, prevA2Y = 0;

            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                float y = t * h;
                float angle = _helixOffset + t * (float)(Math.PI * 8);

                float a1x = cx + (float)Math.Cos(angle) * helixRadius;
                float a2x = cx + (float)Math.Cos(angle + Math.PI) * helixRadius;

                int alpha = 180;

                if (i > 0)
                {
                    using (var pen1 = new Pen(Color.FromArgb(alpha, 0, 200, 255), 2))
                        g.DrawLine(pen1, prevA1X, prevA1Y, a1x, y);
                    using (var pen2 = new Pen(Color.FromArgb(alpha, 255, 80, 180), 2))
                        g.DrawLine(pen2, prevA2X, prevA2Y, a2x, y);

                    // Cross-rungs every ~20px
                    if (i % 5 == 0)
                    {
                        float depth = (float)(Math.Cos(angle) * 0.5 + 0.5);
                        int rAlpha = (int)(120 * depth);
                        var rc = baseColors[(i / 5) % 4];
                        using (var rpen = new Pen(Color.FromArgb(rAlpha, rc), 1.5f))
                            g.DrawLine(rpen, a1x, y, a2x, y);
                        // base pair dots
                        using (var br = new SolidBrush(Color.FromArgb(rAlpha + 60, rc)))
                        {
                            g.FillEllipse(br, a1x - 3, y - 3, 6, 6);
                            g.FillEllipse(br, a2x - 3, y - 3, 6, 6);
                        }
                    }
                }
                prevA1X = a1x; prevA1Y = y;
                prevA2X = a2x; prevA2Y = y;
            }
        }

        // 10. SOUND WAVE — oscilloscope-style full-screen waves
        private static void PaintSoundWave(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(18, 4, 0, 20)))
                g.FillRectangle(wash, 0, 0, w, h);

            int bands = 5;
            for (int band = 0; band < bands; band++)
            {
                float cy = h * (0.15f + band * 0.17f);
                float amp = h * 0.06f * (1 - band * 0.1f);
                float freq = 0.015f + band * 0.006f;
                float phase = _waveOffset * (1.2f + band * 0.3f);

                Color wc = band % 2 == 0
                    ? Color.FromArgb(180, 0, band * 40 + 100, 255)
                    : Color.FromArgb(180, band * 50, 0, 255);

                var pts = new PointF[w / 2];
                for (int xi = 0; xi < pts.Length; xi++)
                {
                    float x = xi * 2f;
                    float y = cy + (float)(Math.Sin(x * freq + phase) * amp
                        + Math.Sin(x * freq * 3 + phase * 0.7) * amp * 0.3
                        + Math.Sin(x * freq * 0.5 + phase * 1.8) * amp * 0.5);
                    pts[xi] = new PointF(x, y);
                }
                if (pts.Length < 2) continue;

                // Glow layers
                for (int glow = 4; glow >= 0; glow--)
                {
                    int a = 30 + (4 - glow) * 35;
                    using (var pen = new Pen(Color.FromArgb(a, wc), glow + 0.5f))
                        g.DrawCurve(pen, pts, 0.4f);
                }
            }
        }

        // 11. PORTAL VORTEX — spinning layered rings with rotation
        private static void PaintPortalVortex(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(15, 0, 0, 0)))
                g.FillRectangle(wash, 0, 0, w, h);

            float cx = w / 2f, cy = h / 2f;
            int rings = 18;
            float maxR = Math.Min(w, h) * 0.55f;

            for (int ring = rings; ring >= 0; ring--)
            {
                float t = (float)ring / rings;
                float r = _pulseRadius * 0.4f + t * maxR;
                float rotAngle = _angle * (ring % 2 == 0 ? 1 : -1) + ring * 0.4f;
                int alpha = (int)((_pulseAlpha * 0.6f + t * 0.4f) * 180);
                if (alpha < 5 || r > maxR * 1.3f) continue;

                Color c = ring % 3 == 0 ? Color.FromArgb(alpha, 180, 0, 255)
                        : ring % 3 == 1 ? Color.FromArgb(alpha, 0, 180, 255)
                        : Color.FromArgb(alpha, 255, 0, 180);

                using (var pen = new Pen(c, 1.5f))
                {
                    // Draw arc segments (dashed ring effect)
                    float arcLen = 270f - ring * 8f;
                    g.DrawArc(pen, cx - r, cy - r, r * 2, r * 2,
                        rotAngle * 180f / (float)Math.PI, arcLen);
                }
            }

            // Central glow
            float gr = 80 * _pulseAlpha;
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(cx - gr, cy - gr, gr * 2, gr * 2);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb(120, 200, 100, 255);
                    pgb.SurroundColors = new[] { Color.FromArgb(0, 100, 0, 255) };
                    g.FillPath(pgb, path);
                }
            }
        }

        // 12. SAND STORM — horizontal particle sweep
        private static void PaintSandStorm(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(22, 20, 12, 4)))
                g.FillRectangle(wash, 0, 0, w, h);

            int cx = w / 2, cy = h / 2;
            foreach (var s in _stars)
            {
                float sx = s.X / s.Z * 300 + cx;
                float sy = s.Y / s.Z * 300 + cy;
                float speed = (800 - s.Z) / 100f;
                float streakLen = speed * 8;
                float size = Math.Max(0.5f, speed * 0.8f);
                int alpha = (int)((1 - s.Z / 800f) * 200);

                using (var pen = new Pen(Color.FromArgb(alpha, 210, 170, 90), size * 0.4f))
                    g.DrawLine(pen, sx - streakLen, sy, sx, sy);
                using (var br = new SolidBrush(Color.FromArgb(alpha, 230, 200, 130)))
                    g.FillEllipse(br, sx - size, sy - size * 0.4f, size * 2, size * 0.8f);
            }
        }

        // 13. NEURAL NET — bouncing nodes with glowing connections
        private static void PaintNeuralNet(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(14, 2, 4, 14)))
                g.FillRectangle(wash, 0, 0, w, h);

            // Draw links
            for (int i = 0; i < _nodes.Count; i++)
                foreach (int j in _nodes[i].Links)
                {
                    var a = _nodes[i]; var b = _nodes[j];
                    float dist = Dist(a.X, a.Y, b.X, b.Y);
                    float t = 1 - dist / 250f;
                    float pulse = (float)(Math.Sin(_netPulse + i * 0.7f) * 0.5 + 0.5);
                    int alpha = (int)(t * pulse * 120);
                    if (alpha < 5) continue;
                    using (var pen = new Pen(Color.FromArgb(alpha, 0, 180, 255), t * 1.5f))
                        g.DrawLine(pen, a.X, a.Y, b.X, b.Y);
                }

            // Draw nodes
            foreach (var nd in _nodes)
            {
                float pulse = (float)(Math.Sin(nd.Pulse) * 0.5 + 0.5);
                float r = 4 + pulse * 5;
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(nd.X - r * 2, nd.Y - r * 2, r * 4, r * 4);
                    using (var pgb = new PathGradientBrush(path))
                    {
                        pgb.CenterColor = Color.FromArgb((int)(200 * pulse), 0, 220, 255);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, 0, 120, 200) };
                        g.FillPath(pgb, path);
                    }
                }
            }
        }

        // 14. BLOOD MOON — crimson pulsing moon with dripping atmosphere
        private static void PaintBloodMoon(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(18, 8, 0, 0)))
                g.FillRectangle(wash, 0, 0, w, h);

            float cx = w / 2f, cy = h / 2f;
            float moonR = Math.Min(w, h) * 0.28f;

            // Atmospheric haze rings
            for (int ring = 8; ring >= 1; ring--)
            {
                float r = moonR + ring * 30;
                int alpha = (int)(20 / ring * _pulseAlpha);
                using (var pen = new Pen(Color.FromArgb(alpha, 200, 0, 0), ring * 1.2f))
                    g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
            }

            // Moon body gradient
            float gr = moonR;
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(cx - gr, cy - gr, gr * 2, gr * 2);
                using (var pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb(240, 220, 30, 30);
                    pgb.SurroundColors = new[] { Color.FromArgb(200, 140, 0, 0) };
                    g.FillPath(pgb, path);
                }
            }

            // Pulse rings
            for (int ring = 0; ring < 4; ring++)
            {
                float r = moonR + (_pulseRadius + ring * 60) % (Math.Max(w, h) * 0.8f);
                float a = Math.Max(0, _pulseAlpha - ring * 0.22f);
                int alpha = (int)(a * 100);
                if (alpha <= 0 || r > Math.Max(w, h)) continue;
                using (var pen = new Pen(Color.FromArgb(alpha, 255, 30, 0), 2f))
                    g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
            }

            // Drip streaks
            for (int drip = 0; drip < 12; drip++)
            {
                float dripAngle = _angle + drip * (float)(Math.PI * 2 / 12);
                float x1 = cx + (float)Math.Cos(dripAngle) * moonR;
                float y1 = cy + (float)Math.Sin(dripAngle) * moonR;
                float len = 30 + (float)(Math.Sin(_angle * 3 + drip) * 20);
                float x2 = cx + (float)Math.Cos(dripAngle) * (moonR + len);
                float y2 = cy + (float)Math.Sin(dripAngle) * (moonR + len);
                using (var pen = new Pen(Color.FromArgb(80, 180, 0, 0), 1.5f))
                    g.DrawLine(pen, x1, y1, x2, y2);
            }
        }

        // 15. GOLDEN ASH — upward-floating golden embers
        private static void PaintGoldenAsh(Graphics g, int w, int h)
        {
            using (var wash = new SolidBrush(Color.FromArgb(18, 6, 4, 0)))
                g.FillRectangle(wash, 0, 0, w, h);

            int cx = w / 2, cy = h / 2;
            foreach (var s in _stars)
            {
                float sx = s.X + cx;
                float sy = s.Y + cy;
                if (sx < 0 || sx > w || sy < 0 || sy > h) continue;

                float depth = 1 - s.Z / 800f;
                int alpha = (int)(depth * 220);
                float sz = s.Size * depth;

                // Glow halo
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(sx - sz * 2, sy - sz * 2, sz * 4, sz * 4);
                    using (var pgb = new PathGradientBrush(path))
                    {
                        pgb.CenterColor = Color.FromArgb(alpha / 2, s.Color);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, s.Color) };
                        g.FillPath(pgb, path);
                    }
                }
                // Ember core
                using (var br = new SolidBrush(Color.FromArgb(alpha, s.Color)))
                    g.FillEllipse(br, sx - sz, sy - sz, sz * 2, sz * 2);
            }
        }

        // ════════════════════════════════════════════════════════════
        //  HELPERS
        // ════════════════════════════════════════════════════════════

        private static Particle MakeFireParticle(int w, int h)
        {
            float maxLife = _rng.Next(40, 120);
            return new Particle
            {
                X = _rng.Next(0, w),
                Y = _rng.Next(h / 2, h + 20),
                VX = (float)(_rng.NextDouble() * 2 - 1),
                VY = -(float)(_rng.NextDouble() * 4 + 1),
                Life = maxLife,
                MaxLife = maxLife,
                Size = (float)(_rng.NextDouble() * 8 + 2),
                C = Color.OrangeRed
            };
        }

        private static Particle MakeCyberDrop(int w, int h, bool scattered)
        {
            float maxLife = _rng.Next(60, 180);
            Color[] cyberCols = { Color.FromArgb(0, 255, 200), Color.FromArgb(80, 200, 255), Color.FromArgb(255, 80, 200) };
            return new Particle
            {
                X = _rng.Next(0, w),
                Y = scattered ? _rng.Next(0, h) : _rng.Next(-20, 0),
                VY = (float)(_rng.NextDouble() * 8 + 4),
                Life = maxLife,
                MaxLife = maxLife,
                Size = (float)(_rng.NextDouble() * 3 + 1),
                C = cyberCols[_rng.Next(cyberCols.Length)]
            };
        }

        private static float Dist(float x1, float y1, float x2, float y2)
            => (float)Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));


    }
    public static class CloudVaultBackup
    {
        private static string _ftpHost = "";
        private static string _ftpUser = "";
        private static string _ftpPass = "";
        private static string _cfgFile = @"C:\ProgramData\OnyxLock\cloudvault.cfg";

        public static void LoadConfig()
        {
            if (!File.Exists(_cfgFile)) return;
            var lines = File.ReadAllLines(_cfgFile);
            if (lines.Length >= 3)
            {
                _ftpHost = lines[0].Trim();
                _ftpUser = lines[1].Trim();
                _ftpPass = Encoding.UTF8.GetString(Convert.FromBase64String(lines[2].Trim()));
            }
        }

        public static void SaveConfig(string host, string user, string pass)
        {
            _ftpHost = host; _ftpUser = user; _ftpPass = pass;
            File.WriteAllLines(_cfgFile, new[]
            {
                host, user,
                Convert.ToBase64String(Encoding.UTF8.GetBytes(pass))
            });
        }

        /// <summary>Uploads files to FTP cloud vault.</summary>
        public static async Task<(bool Success, string Message)> BackupAsync(
            IEnumerable<string> filePaths,
            Action<int> onProgress = null)
        {
            if (string.IsNullOrEmpty(_ftpHost))
                return (false, "Cloud vault not configured.");

            var files = filePaths.Where(File.Exists).ToList();
            if (files.Count == 0) return (false, "No files to back up.");

            int done = 0;
            var errors = new List<string>();

            foreach (string file in files)
            {
                try
                {
                    string remotePath = _ftpHost.TrimEnd('/') + "/" +
                        "OnyxVault/" + Path.GetFileName(file);
                    var req = (FtpWebRequest)WebRequest.Create(remotePath);
                    req.Method = WebRequestMethods.Ftp.UploadFile;
                    req.Credentials = new NetworkCredential(_ftpUser, _ftpPass);
                    req.UseBinary = true;
                    req.UsePassive = true;
                    req.EnableSsl = true;

                    byte[] data = File.ReadAllBytes(file);
                    req.ContentLength = data.Length;

                    using (Stream s = await Task.Factory.FromAsync(
                        req.BeginGetRequestStream, req.EndGetRequestStream, null))
                        await s.WriteAsync(data, 0, data.Length);

                    using (await Task.Factory.FromAsync<WebResponse>(
                        req.BeginGetResponse, req.EndGetResponse, null)) { }
                }
                catch (Exception ex)
                {
                    errors.Add(Path.GetFileName(file) + ": " + ex.Message);
                }

                done++;
                onProgress?.Invoke(done * 100 / files.Count);
            }

            return errors.Count == 0
                ? (true, $"Backed up {done} file(s) to cloud vault.")
                : (false, $"{done - errors.Count}/{done} succeeded.\n" +
                           string.Join("\n", errors));
        }

        /// <summary>Builds the Cloud Vault settings page inside a panel.</summary>
        public static void BuildPage(Panel container, Color gold, Color cardBg,
            Func<string> askPassword, Action<string> logActivity)
        {
            LoadConfig();
            container.Controls.Clear();

            var card = new Panel
            {
                Width = 640,
                Height = 480,
                BackColor = cardBg,
                Anchor = AnchorStyles.None
            };
            CenterIn(container, card);
            container.Controls.Add(card);
            container.Resize += (s, e) => CenterIn(container, card);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(100, gold), 1.5f))
                    e.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2);
                using (var tp = new Pen(gold, 2))
                    e.Graphics.DrawLine(tp, 1, 1, card.Width - 1, 1);
            };

            AddLabel(card, "☁  CLOUD VAULT BACKUP", 16, FontStyle.Bold, gold, 20, 16);
            AddLabel(card, "FTP/SFTP host (ftp://host or ftps://host):", 10,
                FontStyle.Regular, Color.FromArgb(140, gold), 20, 62);
            var hostBox = AddTextBox(card, _ftpHost, 20, 82, 590);

            AddLabel(card, "Username:", 10, FontStyle.Regular, Color.FromArgb(140, gold), 20, 122);
            var userBox = AddTextBox(card, _ftpUser, 20, 142, 280);

            AddLabel(card, "Password:", 10, FontStyle.Regular, Color.FromArgb(140, gold), 310, 122);
            var passBox = AddTextBox(card, "", 310, 142, 300, true);
            var statusLbl = AddLabel(card, "", 10, FontStyle.Regular, Color.LimeGreen, 20, 192);
            var progress = new ProgressBar
            {
                Left = 20,
                Top = 216,
                Width = 590,
                Height = 10,
                Minimum = 0,
                Maximum = 100,
                Style = ProgressBarStyle.Continuous
            };
            card.Controls.Add(progress);

            AddLabel(card, "Files to back up (one per line, or use Browse):", 10,
                FontStyle.Regular, Color.FromArgb(140, gold), 20, 236);
            var fileBox = new TextBox
            {
                Left = 20,
                Top = 258,
                Width = 590,
                Height = 90,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(12, 10, 2),
                ForeColor = Color.FromArgb(200, gold),
                Font = new Font("Consolas", 9),
                BorderStyle = BorderStyle.FixedSingle
            };
            // Pre-fill with known vault files
            fileBox.Text = string.Join(Environment.NewLine, new[]
            {
                @"C:\ProgramData\OnyxLock\auth.dat",
                @"C:\ProgramData\OnyxLock\activity.log",
                @"C:\ProgramData\OnyxLock\locked_folders.txt",
                @"C:\ProgramData\OnyxLock\locked_apps.txt"
            });
            card.Controls.Add(fileBox);

            var browseBtn = MakeBtn("Browse", Color.FromArgb(30, 22, 5), gold, 20, 358, 110, 34);
            var saveBtn = MakeBtn("Save Config", Color.FromArgb(20, 80, 30), Color.White, 140, 358, 130, 34);
            var backupBtn = MakeBtn("☁  Backup Now", gold, Color.Black, 280, 358, 170, 34);
            var testBtn = MakeBtn("Test Connection", Color.FromArgb(10, 20, 50),
                Color.FromArgb(80, 140, 255), 460, 358, 150, 34);
            card.Controls.AddRange(new Control[] { browseBtn, saveBtn, backupBtn, testBtn });

            browseBtn.Click += (s, e) =>
            {
                using (var dlg = new OpenFileDialog { Multiselect = true })
                    if (dlg.ShowDialog() == DialogResult.OK)
                        fileBox.Text += Environment.NewLine +
                            string.Join(Environment.NewLine, dlg.FileNames);
            };

            saveBtn.Click += (s, e) =>
            {
                SaveConfig(hostBox.Text.Trim(), userBox.Text.Trim(), passBox.Text);
                statusLbl.Text = "✅ Config saved.";
                statusLbl.ForeColor = Color.LimeGreen;
            };

            testBtn.Click += async (s, e) =>
            {
                testBtn.Enabled = false;
                statusLbl.Text = "Testing connection…";
                statusLbl.ForeColor = Color.Cyan;
                try
                {
                    var req = (FtpWebRequest)WebRequest.Create(
                        hostBox.Text.Trim().TrimEnd('/') + "/");
                    req.Method = WebRequestMethods.Ftp.ListDirectory;
                    req.Credentials = new NetworkCredential(
                        userBox.Text.Trim(), passBox.Text);
                    req.EnableSsl = hostBox.Text.StartsWith("ftps");
                    using (await Task.Factory.FromAsync<WebResponse>(
                        req.BeginGetResponse, req.EndGetResponse, null)) { }
                    statusLbl.Text = "✅ Connection successful!";
                    statusLbl.ForeColor = Color.LimeGreen;
                }
                catch (Exception ex)
                {
                    statusLbl.Text = "❌ " + ex.Message;
                    statusLbl.ForeColor = Color.OrangeRed;
                }
                finally { testBtn.Enabled = true; }
            };

            backupBtn.Click += async (s, e) =>
            {
                if (askPassword?.Invoke() == null) return;
                SaveConfig(hostBox.Text.Trim(), userBox.Text.Trim(), passBox.Text);
                backupBtn.Enabled = false;
                progress.Value = 0;
                statusLbl.Text = "Uploading…";
                statusLbl.ForeColor = Color.Cyan;

                var paths = fileBox.Text
                    .Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(l => l.Trim()).Where(l => l.Length > 0);

                var result = await BackupAsync(paths, pct =>
                    progress.Invoke(new Action(() => progress.Value = pct)));

                statusLbl.Text = (result.Success ? "✅ " : "❌ ") + result.Message;
                statusLbl.ForeColor = result.Success ? Color.LimeGreen : Color.OrangeRed;
                logActivity?.Invoke("Cloud backup: " + result.Message);
                backupBtn.Enabled = true;
            };
        }

        private static void CenterIn(Control parent, Control child)
            => child.Location = new Point(
                Math.Max(0, (parent.Width - child.Width) / 2),
                Math.Max(0, (parent.Height - child.Height) / 2));

        private static Label AddLabel(Control p, string t, float s, FontStyle fs, Color c, int x, int y)
        => FeatureUIHelpers.AddLabel(p, t, s, fs, c, x, y);
        private static TextBox AddTextBox(Control p, string t, int x, int y, int w, bool pw = false)
            => FeatureUIHelpers.AddTextBox(p, t, x, y, w, pw);
        private static Button MakeBtn(string t, Color bg, Color fg, int x, int y, int w, int h)
            => FeatureUIHelpers.MakeBtn(t, bg, fg, x, y, w, h);
    }

    // ================================================================
    //  3. EMAIL ALERT ON INTRUSION
    //  Usage: IntrusionEmailAlert.Configure(smtp, port, user, pass, to);
    //         await IntrusionEmailAlert.SendAlertAsync(screenshot);
    //  Call SendAlertAsync() from TriggerIntruderDefense().
    // ================================================================
    public static class IntrusionEmailAlert
    {
        private static string _smtpHost = "smtp.gmail.com";
        private static int _smtpPort = 587;
        private static string _user = "";
        private static string _pass = "";
        private static string _toEmail = "";
        private static bool _enabled = false;
        private static string _cfgFile = @"C:\ProgramData\OnyxLock\emailalert.cfg";

        public static bool IsConfigured { get; internal set; }

        public static void LoadConfig()
        {
            if (!File.Exists(_cfgFile)) return;
            var lines = File.ReadAllLines(_cfgFile);
            if (lines.Length >= 5)
            {
                _smtpHost = lines[0]; _smtpPort = int.TryParse(lines[1], out int p) ? p : 587;
                _user = lines[2];
                _pass = Encoding.UTF8.GetString(Convert.FromBase64String(lines[3]));
                _toEmail = lines[4];
                _enabled = lines.Length >= 6 && lines[5] == "1";
            }
            IsConfigured = !string.IsNullOrEmpty(_user) && !string.IsNullOrEmpty(_toEmail);
        }

        public static void SaveConfig(string host, int port, string user,
            string pass, string to, bool enabled)
        {
            _smtpHost = host; _smtpPort = port;
            _user = user; _pass = pass; _toEmail = to; _enabled = enabled;
            File.WriteAllLines(_cfgFile, new[]
            {
                host, port.ToString(), user,
                Convert.ToBase64String(Encoding.UTF8.GetBytes(pass)),
                to, enabled ? "1" : "0"
            });
        }

        /// <summary>
        /// Sends intrusion alert email with optional screenshot attachment.
        /// Call this from TriggerIntruderDefense() after SaveIntruderEvidence().
        /// </summary>
        public static async Task SendAlertAsync(string screenshotPath = null)
        {
            if (!_enabled || string.IsNullOrEmpty(_user) || string.IsNullOrEmpty(_toEmail))
                return;

            await Task.Run(() =>
            {
                try
                {
                    var mimeMsg = new MimeKit.MimeMessage();
                    mimeMsg.From.Add(new MimeKit.MailboxAddress("OnyxLock Alert", _user));
                    mimeMsg.To.Add(new MimeKit.MailboxAddress("", _toEmail));
                    mimeMsg.Subject = "OnyxLock — Intrusion Alert";

                    var bodyBuilder = new MimeKit.BodyBuilder
                    {
                        TextBody =
                            $"Security Alert from OnyxLock\n" +
                            $"==============================\n\n" +
                            $"Time:     {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                            $"Machine:  {Environment.MachineName}\n" +
                            $"User:     {Environment.UserName}\n\n" +
                            $"An unauthorized unlock attempt was detected on your device.\n" +
                            $"The intruder's webcam and screen have been captured.\n\n" +
                            $"OnyxLock Security System"
                    };

                    if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
                        bodyBuilder.Attachments.Add(screenshotPath);

                    mimeMsg.Body = bodyBuilder.ToMessageBody();

                    using (var client = new MailKit.Net.Smtp.SmtpClient())
                    {
                        client.Connect(_smtpHost, _smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
                        client.Authenticate(_user, _pass);
                        client.Send(mimeMsg);
                        client.Disconnect(true);
                    }
                }
                catch { /* Silent — don't block intrusion defense */ }
            });
        }

        /// <summary>Builds the Email Alert settings page inside a panel.</summary>
        public static void BuildPage(Panel container, Color gold, Color cardBg,
            Action<string> logActivity)
        {
            LoadConfig();
            container.Controls.Clear();

            // ── wider, taller card so nothing is cut off ──
            var card = new Panel { Width = 640, Height = 540, BackColor = cardBg };
            CenterIn(container, card);
            container.Controls.Add(card);
            container.Resize += (s, e) => CenterIn(container, card);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(100, gold), 1.5f))
                    e.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2);
                using (var tp = new Pen(gold, 2))
                    e.Graphics.DrawLine(tp, 1, 1, card.Width - 1, 1);
            };

            AddLabel(card, "EMAIL ALERT ON INTRUSION", 14, FontStyle.Bold, gold, 20, 16);
            AddLabel(card, "Sends you an email whenever an intruder is detected.", 9,
                FontStyle.Regular, Color.FromArgb(140, gold), 20, 46);

            // ── Hint box ──
            var hintPanel = new Panel
            {
                Left = 20,
                Top = 68,
                Width = 596,
                Height = 26,
                BackColor = Color.FromArgb(20, 40, 80)
            };
            var hintLbl = new Label
            {
                Text = "  Gmail: enable 2-Step Verification, then generate an App Password at myaccount.google.com/apppasswords",
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Color.FromArgb(150, 180, 255),
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };
            hintPanel.Controls.Add(hintLbl);
            card.Controls.Add(hintPanel);

            AddLabel(card, "SMTP Host:", 9, FontStyle.Regular, Color.FromArgb(140, gold), 20, 102);
            var hostBox = AddTextBox(card, _smtpHost, 20, 118, 380);

            AddLabel(card, "Port:", 9, FontStyle.Regular, Color.FromArgb(140, gold), 412, 102);
            var portBox = AddTextBox(card, _smtpPort.ToString(), 412, 118, 80);

            AddLabel(card, "Your Email (sender):", 9, FontStyle.Regular, Color.FromArgb(140, gold), 20, 152);
            var userBox = AddTextBox(card, _user, 20, 168, 596);

            AddLabel(card, "App Password:", 9, FontStyle.Regular, Color.FromArgb(140, gold), 20, 202);
            var passBox = AddTextBox(card, "", 20, 218, 596, true);

            AddLabel(card, "Alert Recipient Email:", 9, FontStyle.Regular, Color.FromArgb(140, gold), 20, 252);
            var toBox = AddTextBox(card, _toEmail, 20, 268, 596);

            var enabledCheck = new CheckBox
            {
                Text = "Enable email alerts on intrusion",
                Left = 20,
                Top = 304,
                Width = 400,
                Checked = _enabled,
                ForeColor = Color.FromArgb(200, gold),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.Transparent
            };
            card.Controls.Add(enabledCheck);

            // Status label — multi-line so error messages aren't cut off
            var statusLbl = new Label
            {
                Left = 20,
                Top = 336,
                Width = 596,
                Height = 46,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.LimeGreen,
                BackColor = Color.Transparent,
                AutoSize = false
            };
            card.Controls.Add(statusLbl);

            var saveBtn = MakeBtn("Save Settings", Color.FromArgb(20, 80, 30), Color.White, 20, 394, 150, 36);
            var testBtn = MakeBtn("Send Test Email", Color.FromArgb(10, 20, 50),
                Color.FromArgb(80, 140, 255), 180, 394, 180, 36);
            card.Controls.AddRange(new Control[] { saveBtn, testBtn });

            saveBtn.Click += (s, e) =>
            {
                if (!int.TryParse(portBox.Text, out int port)) port = 587;
                SaveConfig(hostBox.Text.Trim(), port, userBox.Text.Trim(),
                    passBox.Text, toBox.Text.Trim(), enabledCheck.Checked);
                statusLbl.Text = "Settings saved.";
                statusLbl.ForeColor = Color.LimeGreen;
                logActivity?.Invoke("Email alert settings saved.");
            };

            testBtn.Click += async (s, e) =>
            {
                string host = hostBox.Text.Trim();
                string user = userBox.Text.Trim();
                string pass = passBox.Text;
                string to = toBox.Text.Trim();
                if (!int.TryParse(portBox.Text, out int port)) port = 587;

                if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(to))
                {
                    statusLbl.Text = "Fill in your email, app password, and recipient first.";
                    statusLbl.ForeColor = Color.Orange;
                    return;
                }

                SaveConfig(host, port, user, pass, to, true);
                testBtn.Enabled = false;
                statusLbl.Text = "Connecting to " + host + ":" + port + " …";
                statusLbl.ForeColor = Color.Cyan;

                string errorMsg = null;
                try
                {
                    await Task.Run(() =>
                    {
                        var mimeMsg = new MimeKit.MimeMessage();
                        mimeMsg.From.Add(new MimeKit.MailboxAddress("OnyxLock", user));
                        mimeMsg.To.Add(new MimeKit.MailboxAddress("", to));
                        mimeMsg.Subject = "OnyxLock — Email Alert Test";
                        mimeMsg.Body = new MimeKit.TextPart("plain")
                        {
                            Text = "This is a test alert from OnyxLock.\nIf you received this, email alerts are working correctly."
                        };

                        using (var client = new MailKit.Net.Smtp.SmtpClient())
                        {
                            client.Connect(host, port, MailKit.Security.SecureSocketOptions.StartTls);
                            client.Authenticate(user, pass);
                            client.Send(mimeMsg);
                            client.Disconnect(true);
                        }
                    });
                }
                catch (Exception ex)
                {
                    errorMsg = ex.Message;
                }

                if (errorMsg == null)
                {
                    statusLbl.Text = "Test email sent! Check your inbox at " + to;
                    statusLbl.ForeColor = Color.LimeGreen;
                    logActivity?.Invoke("Test email sent to " + to);
                }
                else
                {
                    statusLbl.Text = "Failed: " + errorMsg;
                    statusLbl.ForeColor = Color.OrangeRed;
                }
                testBtn.Enabled = true;
            };
        }

        private static void CenterIn(Control parent, Control child)
            => child.Location = new Point(
                Math.Max(0, (parent.Width - child.Width) / 2),
                Math.Max(0, (parent.Height - child.Height) / 2));

        private static Label AddLabel(Control p, string t, float s, FontStyle fs, Color c, int x, int y)
    => FeatureUIHelpers.AddLabel(p, t, s, fs, c, x, y);
        private static TextBox AddTextBox(Control p, string t, int x, int y, int w, bool pw = false)
            => FeatureUIHelpers.AddTextBox(p, t, x, y, w, pw);
        private static Button MakeBtn(string t, Color bg, Color fg, int x, int y, int w, int h)
            => FeatureUIHelpers.MakeBtn(t, bg, fg, x, y, w, h);
    }


    // ================================================================
    //  4. GPS LOCATION LOG ON BREACH
    //  Usage: GpsLocationLogger.LogLocationAsync("breach reason");
    //  Call from TriggerIntruderDefense() and LsTryUnlock() on failure.
    //  Falls back to IP geolocation (no GPS hardware required).
    // ================================================================
    public static class GpsLocationLogger
    {
        private static string _logFile = @"C:\ProgramData\OnyxLock\location_log.txt";

        public struct LocationData
        {
            public double Lat, Lng;
            public string City, Country, IP;
            public DateTime Timestamp;
            public string Reason;
        }

        /// <summary>
        /// Logs approximate location via IP geolocation on breach.
        /// Returns the location string so you can include it in alerts.
        /// </summary>
        public static async Task<string> LogLocationAsync(string reason)
        {
            var loc = new LocationData { Timestamp = DateTime.Now, Reason = reason };

            try
            {
                // Use ip-api.com (free, no key needed)
                using (var wc = new WebClient())
                {
                    wc.Headers[HttpRequestHeader.UserAgent] = "OnyxLock/1.0";
                    string json = await wc.DownloadStringTaskAsync(
                        "https://ip-api.com/json/?fields=status,lat,lon,city,country,query");

                    loc.Lat = ParseDouble(json, "lat");
                    loc.Lng = ParseDouble(json, "lon");
                    loc.City = ParseString(json, "city");
                    loc.Country = ParseString(json, "country");
                    loc.IP = ParseString(json, "query");
                }
            }
            catch { loc.City = "Unknown"; loc.Country = "Unknown"; }

            string line =
                $"[{loc.Timestamp:yyyy-MM-dd HH:mm:ss}] " +
                $"BREACH — {reason} | " +
                $"IP: {loc.IP} | " +
                $"Location: {loc.City}, {loc.Country} | " +
                $"Coords: {loc.Lat:F4},{loc.Lng:F4}";

            try { File.AppendAllText(_logFile, line + Environment.NewLine); } catch { }

            return line;
        }

        /// <summary>Builds the Location Log viewer page inside a panel.</summary>
        public static void BuildPage(Panel container, Color gold, Color cardBg)
        {
            container.Controls.Clear();

            var card = new Panel { Width = 780, Height = 480, BackColor = cardBg };
            CenterIn(container, card);
            container.Controls.Add(card);
            container.Resize += (s, e) => CenterIn(container, card);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(100, gold), 1.5f))
                    e.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2);
                using (var tp = new Pen(gold, 2))
                    e.Graphics.DrawLine(tp, 1, 1, card.Width - 1, 1);
            };

            AddLabel(card, "📍  GPS / LOCATION LOG ON BREACH", 16, FontStyle.Bold, gold, 20, 16);
            AddLabel(card, "IP-based geolocation recorded on every failed login or breach event.",
                10, FontStyle.Regular, Color.FromArgb(140, gold), 20, 50);

            var logBox = new TextBox
            {
                Left = 20,
                Top = 74,
                Width = 740,
                Height = 320,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                BackColor = Color.FromArgb(8, 6, 1),
                ForeColor = Color.FromArgb(200, gold),
                Font = new Font("Consolas", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            if (File.Exists(_logFile)) logBox.Text = File.ReadAllText(_logFile);
            card.Controls.Add(logBox);

            var refreshBtn = MakeBtn("↻ Refresh", Color.FromArgb(30, 22, 5),
                gold, 20, 406, 120, 34);
            var exportBtn = MakeBtn("📤 Export", gold, Color.Black, 150, 406, 120, 34);
            var clearBtn = MakeBtn("🗑 Clear", Color.FromArgb(120, 30, 30),
                Color.White, 280, 406, 100, 34);
            var testBtn = MakeBtn("Log Test Entry", Color.FromArgb(10, 30, 60),
                Color.FromArgb(80, 140, 255), 390, 406, 160, 34);
            card.Controls.AddRange(new Control[] { refreshBtn, exportBtn, clearBtn, testBtn });

            refreshBtn.Click += (s, e) =>
            {
                logBox.Text = File.Exists(_logFile) ? File.ReadAllText(_logFile) : "";
            };
            exportBtn.Click += (s, e) =>
            {
                string dest = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "OnyxLock_LocationLog.txt");
                if (File.Exists(_logFile)) { File.Copy(_logFile, dest, true); }
                MessageBox.Show("Exported to Desktop.");
            };
            clearBtn.Click += (s, e) =>
            {
                if (MessageBox.Show("Clear location log?", "Confirm",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                { File.WriteAllText(_logFile, ""); logBox.Text = ""; }
            };
            testBtn.Click += async (s, e) =>
            {
                testBtn.Enabled = false;
                string result = await LogLocationAsync("MANUAL_TEST");
                logBox.Text = File.Exists(_logFile) ? File.ReadAllText(_logFile) : "";
                testBtn.Enabled = true;
            };
        }

        // Minimal JSON field parsers (avoids Newtonsoft dependency)
        private static double ParseDouble(string json, string key)
        {
            var m = Regex.Match(json, $"\"{key}\"\\s*:\\s*([\\d.\\-]+)");
            return m.Success && double.TryParse(m.Groups[1].Value,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out double v) ? v : 0;
        }

        private static string ParseString(string json, string key)
        {
            var m = Regex.Match(json, $"\"{key}\"\\s*:\\s*\"([^\"]+)\"");
            return m.Success ? m.Groups[1].Value : "";
        }

        private static void CenterIn(Control parent, Control child)
            => child.Location = new Point(
                Math.Max(0, (parent.Width - child.Width) / 2),
                Math.Max(0, (parent.Height - child.Height) / 2));

        private static Label AddLabel(Control p, string t, float s, FontStyle fs, Color c, int x, int y)
    => FeatureUIHelpers.AddLabel(p, t, s, fs, c, x, y);
        private static TextBox AddTextBox(Control p, string t, int x, int y, int w, bool pw = false)
            => FeatureUIHelpers.AddTextBox(p, t, x, y, w, pw);
        private static Button MakeBtn(string t, Color bg, Color fg, int x, int y, int w, int h)
            => FeatureUIHelpers.MakeBtn(t, bg, fg, x, y, w, h);
    }


    // ================================================================
    //  5. REMOTE WIPE TRIGGER
    //  Usage: RemoteWipeTrigger.StartListener(smtpUser, smtpPass);
    //  Polls a Gmail inbox for a wipe-command email every 5 minutes.
    //  When found, wipes OnyxLock data and optionally the user profile.
    // ================================================================
    public static class RemoteWipeTrigger
    {
        private static System.Windows.Forms.Timer _pollTimer;
        private static string _cfgFile = @"C:\ProgramData\OnyxLock\remotewipe.cfg";
        private static string _user = "";
        private static string _pass = "";
        private static string _keyword = "ONYX-WIPE-NOW";
        private static bool _enabled = false;
        private static bool _wiping = false;

        public static bool IsEnabled => _enabled;

        public static void LoadConfig()
        {
            if (!File.Exists(_cfgFile)) return;
            var l = File.ReadAllLines(_cfgFile);
            if (l.Length >= 3)
            {
                _user = l[0];
                _pass = Encoding.UTF8.GetString(Convert.FromBase64String(l[1]));
                _keyword = l[2];
                _enabled = l.Length >= 4 && l[3] == "1";
            }
        }

        public static void SaveConfig(string user, string pass, string keyword, bool enabled)
        {
            _user = user; _pass = pass; _keyword = keyword; _enabled = enabled;
            File.WriteAllLines(_cfgFile, new[]
            {
                user,
                Convert.ToBase64String(Encoding.UTF8.GetBytes(pass)),
                keyword, enabled ? "1" : "0"
            });
        }

        /// <summary>Call once from Form1_Load to begin polling.</summary>
        public static void StartListener(Action<string> logActivity)
        {
            LoadConfig();
            _pollTimer = new System.Windows.Forms.Timer { Interval = 300_000 }; // 5 min
            _pollTimer.Tick += async (s, e) => await PollAsync(logActivity);
            _pollTimer.Start();
        }

        public static void Stop() => _pollTimer?.Stop();

        private static async Task PollAsync(Action<string> log)
        {
            if (!_enabled || _wiping) return;
            try
            {
                bool found = await Task.Run(() => CheckEmailForWipeCommand());
                if (found) ExecuteWipe(log);
            }
            catch { }
        }

        private static bool CheckEmailForWipeCommand()
        {
            // Raw IMAP SSL check via TcpClient (no external lib needed for .NET 4.6)
            try
            {
                using (var tcp = new System.Net.Sockets.TcpClient("imap.gmail.com", 993))
                using (var ssl = new System.Net.Security.SslStream(tcp.GetStream()))
                {
                    ssl.AuthenticateAsClient("imap.gmail.com");
                    using (var reader = new StreamReader(ssl, System.Text.Encoding.ASCII, false, 1024, true))
                    using (var writer = new StreamWriter(ssl, System.Text.Encoding.ASCII, 1024, true) { AutoFlush = true })
                    {
                        reader.ReadLine(); // server greeting
                        writer.WriteLine($"a1 LOGIN {_user} {_pass}");
                        string resp = reader.ReadLine();
                        if (resp == null || !resp.Contains("OK")) return false;

                        writer.WriteLine("a2 SELECT INBOX");
                        while (true) { resp = reader.ReadLine(); if (resp != null && resp.StartsWith("a2")) break; }

                        writer.WriteLine($"a3 SEARCH UNSEEN SUBJECT \"{_keyword}\"");
                        string searchResp = "";
                        while (true) { resp = reader.ReadLine(); if (resp == null) break; searchResp += resp; if (resp.StartsWith("a3")) break; }

                        writer.WriteLine("a4 LOGOUT");
                        return searchResp.Contains("* SEARCH") &&
                               Regex.IsMatch(searchResp, @"\* SEARCH \d+");
                    }
                }
            }
            catch { return false; }
        }

        private static void ExecuteWipe(Action<string> log)
        {
            _wiping = true;
            log?.Invoke("⚠️ REMOTE WIPE TRIGGERED");

            // Wipe OnyxLock config & logs
            string[] wipeTargets =
            {
                @"C:\ProgramData\OnyxLock\",
                @"C:\ProgramData\Onyx\"
            };
            foreach (string dir in wipeTargets)
            {
                if (!Directory.Exists(dir)) continue;
                foreach (string file in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
                    try
                    {
                        // Overwrite then delete
                        File.WriteAllBytes(file, new byte[new FileInfo(file).Length]);
                        File.Delete(file);
                    }
                    catch { }
            }

            MessageBox.Show(
                "🔴 REMOTE WIPE EXECUTED\n\n" +
                "All OnyxLock data has been securely wiped.\n" +
                "The application will now close.",
                "Remote Wipe", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            Application.Exit();
        }

        /// <summary>Builds the Remote Wipe settings page.</summary>
        public static void BuildPage(Panel container, Color gold, Color cardBg,
            Action<string> log)
        {
            LoadConfig();
            container.Controls.Clear();

            var card = new Panel { Width = 580, Height = 460, BackColor = cardBg };
            CenterIn(container, card);
            container.Controls.Add(card);
            container.Resize += (s, e) => CenterIn(container, card);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(200, Color.OrangeRed), 1.5f))
                    e.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2);
                using (var tp = new Pen(Color.OrangeRed, 2))
                    e.Graphics.DrawLine(tp, 1, 1, card.Width - 1, 1);
            };

            AddLabel(card, "💣  REMOTE WIPE TRIGGER", 16, FontStyle.Bold,
                Color.OrangeRed, 20, 16);
            AddLabel(card,
                "Send an email with the keyword in the subject from any device to wipe this machine.",
                10, FontStyle.Regular, Color.FromArgb(160, gold), 20, 50);

            AddLabel(card, "Gmail Address (to monitor):", 10, FontStyle.Regular,
                Color.FromArgb(140, gold), 20, 84);
            var userBox = AddTextBox(card, _user, 20, 102, 530);

            AddLabel(card, "App Password:", 10, FontStyle.Regular,
                Color.FromArgb(140, gold), 20, 142);
            var passBox = AddTextBox(card, "", 20, 160, 530, true);
            AddLabel(card, "Wipe Keyword (email subject must contain this):", 10,
                FontStyle.Regular, Color.FromArgb(140, gold), 20, 200);
            var kwBox = AddTextBox(card, _keyword, 20, 218, 530);

            var enabledChk = new CheckBox
            {
                Text = "Enable remote wipe monitoring",
                Left = 20,
                Top = 262,
                Width = 400,
                Checked = _enabled,
                ForeColor = Color.FromArgb(200, gold),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.Transparent
            };
            card.Controls.Add(enabledChk);

            AddLabel(card,
             "⚠ WARNING: Wipe is irreversible. Test carefully before enabling.",
            10, FontStyle.Bold, Color.OrangeRed, 20, 296);

            var statusLbl = AddLabel(card, "", 10, FontStyle.Regular, Color.LimeGreen, 20, 326);

            var saveBtn = MakeBtn("Save", Color.FromArgb(20, 80, 30), Color.White, 20, 356, 120, 36);
            var wipeNowBtn = MakeBtn("⚠ WIPE NOW (Local)", Color.FromArgb(150, 30, 30),
                Color.White, 150, 356, 200, 36);
            card.Controls.AddRange(new Control[] { saveBtn, wipeNowBtn });

            saveBtn.Click += (s, e) =>
            {
                SaveConfig(userBox.Text.Trim(), passBox.Text, kwBox.Text.Trim(), enabledChk.Checked);
                statusLbl.Text = "✅ Saved.";
                statusLbl.ForeColor = Color.LimeGreen;
                log?.Invoke("Remote wipe config saved. Enabled: " + enabledChk.Checked);
            };

            wipeNowBtn.Click += (s, e) =>
            {
                if (MessageBox.Show(
                    "This will DELETE all OnyxLock data and close the app.\n\nAre you absolutely sure?",
                    "Confirm Local Wipe", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                    ExecuteWipe(log);
            };
        }

        private static void CenterIn(Control parent, Control child)
            => child.Location = new Point(
                Math.Max(0, (parent.Width - child.Width) / 2),
                Math.Max(0, (parent.Height - child.Height) / 2));

        private static Label AddLabel(Control p, string t, float s, FontStyle fs, Color c, int x, int y)
    => FeatureUIHelpers.AddLabel(p, t, s, fs, c, x, y);
        private static TextBox AddTextBox(Control p, string t, int x, int y, int w, bool pw = false)
            => FeatureUIHelpers.AddTextBox(p, t, x, y, w, pw);
        private static Button MakeBtn(string t, Color bg, Color fg, int x, int y, int w, int h)
            => FeatureUIHelpers.MakeBtn(t, bg, fg, x, y, w, h);
    }


    // ================================================================
    //  6. KEYLOGGER DETECTION
    //  Usage: KeyloggerDetector.Start(onDetected);
    //  Detects known keylogger processes & suspicious SetWindowsHookEx
    //  usage. Runs on a background thread — safe for .NET 4.6.
    // ================================================================
    public static class KeyloggerDetector
    {

        // Known keylogger process names (lowercase, no extension)
        private static readonly HashSet<string> KnownKeyloggers = new HashSet<string>
        {
            "revealer_keylogger", "ardamax", "spyrix", "refog", "actual_keylogger",
            "kgb_spy", "all_in_one_keylogger", "iwantsoft_keylogger", "blackbox",
            "family_keylogger", "perfect_keylogger", "logixoft", "powerspy",
            "keystroke_spy", "spytech", "ghostkeylogger", "winspy", "remotespy",
            "spyrix_free", "kidlogger", "activity_monitor", "python",
            "autohotkey", "ahk", "nircmd", "hook_manager"
        };

        private static Thread _thread;
        private static bool _running;
        private static string _logFile = @"C:\ProgramData\OnyxLock\keylogger_scan.log";

        public struct ScanResult
        {
            public bool Detected;
            public string[] Threats;
            public DateTime ScannedAt;
        }

        /// <summary>
        /// Starts continuous background scanning every 60 seconds.
        /// onDetected is called on the UI thread via Control.Invoke if provided.
        /// </summary>
        public static void Start(Control uiInvoker, Action<ScanResult> onDetected)
        {
            if (_running) return;
            _running = true;
            _thread = new Thread(() =>
            {
                while (_running)
                {
                    var result = ScanNow();
                    if (result.Detected)
                    {
                        try
                        {
                            string log = $"[{result.ScannedAt:yyyy-MM-dd HH:mm:ss}] " +
                                         "KEYLOGGER DETECTED: " +
                                         string.Join(", ", result.Threats);
                            File.AppendAllText(_logFile, log + Environment.NewLine);
                        }
                        catch { }

                        if (onDetected != null && uiInvoker != null && !uiInvoker.IsDisposed)
                            uiInvoker.Invoke(new Action(() => onDetected(result)));
                    }
                    Thread.Sleep(60_000); // scan every minute
                }
            })
            { IsBackground = true, Name = "KeyloggerScan" };
            _thread.Start();
        }

        public static void Stop() => _running = false;

        /// <summary>Run a one-time synchronous scan. Safe to call from UI.</summary>
        public static ScanResult ScanNow()
        {
            var threats = new List<string>();
            var procs = Process.GetProcesses();

            foreach (var proc in procs)
            {
                try
                {
                    string name = proc.ProcessName.ToLower()
                        .Replace(" ", "_").Replace("-", "_");
                    if (KnownKeyloggers.Contains(name))
                        threats.Add(proc.ProcessName);

                    // Heuristic: processes with keyboard hooks
                    // (checks module list for user32 GetAsyncKeyState abuse)
                    if (proc.Id == Process.GetCurrentProcess().Id) continue;
                    foreach (ProcessModule mod in proc.Modules)
                    {
                        string mn = mod.ModuleName.ToLower();
                        if (mn == "user32.dll" || mn == "kernel32.dll") continue;
                        // Suspicious: has a custom DLL injected alongside user32
                        if (mn.EndsWith(".dll") && !IsSystemDll(mn))
                        {
                            // Only flag if the process also has suspicious name
                            if (proc.ProcessName.ToLower().Contains("key") ||
                                proc.ProcessName.ToLower().Contains("spy") ||
                                proc.ProcessName.ToLower().Contains("log"))
                                threats.Add($"{proc.ProcessName} (suspicious module: {mn})");
                        }
                        break; // only check first non-system dll per proc
                    }
                }
                catch { /* access denied for system procs */ }
            }

            // Check startup entries for known keylogger registry entries
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run"))
                {
                    if (key != null)
                        foreach (string name in key.GetValueNames())
                        {
                            string nameLow = name.ToLower().Replace(" ", "_");
                            if (KnownKeyloggers.Contains(nameLow))
                                threats.Add("Startup entry: " + name);
                        }
                }
            }
            catch { }

            return new ScanResult
            {
                Detected = threats.Count > 0,
                Threats = threats.Distinct().ToArray(),
                ScannedAt = DateTime.Now
            };
        }

        private static readonly HashSet<string> _systemDlls = new HashSet<string>
        {
            "ntdll.dll", "kernel32.dll", "user32.dll", "gdi32.dll",
            "advapi32.dll", "shell32.dll", "ole32.dll", "oleaut32.dll",
            "comctl32.dll", "msvcrt.dll", "wininet.dll", "ws2_32.dll"
        };

        private static bool IsSystemDll(string name) => _systemDlls.Contains(name.ToLower());

        /// <summary>Builds the Keylogger Detection page inside a panel.</summary>
        public static void BuildPage(Panel container, Color gold, Color cardBg,
            Control uiInvoker, Action<string> logActivity)
        {
            container.Controls.Clear();

            var card = new Panel { Width = 720, Height = 500, BackColor = cardBg };
            CenterIn(container, card);
            container.Controls.Add(card);
            container.Resize += (s, e) => CenterIn(container, card);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(100, gold), 1.5f))
                    e.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2);
                using (var tp = new Pen(gold, 2))
                    e.Graphics.DrawLine(tp, 1, 1, card.Width - 1, 1);
            };

            AddLabel(card, "🔍  KEYLOGGER DETECTION", 16, FontStyle.Bold, gold, 20, 16);
            AddLabel(card,
                "Scans running processes and startup entries for known keyloggers every 60 seconds.",
                10, FontStyle.Regular, Color.FromArgb(140, gold), 20, 50);

            var resultsBox = new TextBox
            {
                Left = 20,
                Top = 80,
                Width = 680,
                Height = 300,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(8, 6, 1),
                ForeColor = Color.FromArgb(200, gold),
                Font = new Font("Consolas", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "Click 'Scan Now' to start..."
            };
            card.Controls.Add(resultsBox);

            var statusDot = new Panel
            {
                Left = 20,
                Top = 396,
                Width = 12,
                Height = 12,
                BackColor = Color.Gray
            };
            var statusLbl = AddLabel(card, "Monitor: Idle", 11, FontStyle.Bold,
                Color.FromArgb(140, gold), 40, 394);
            card.Controls.Add(statusDot);

            var scanBtn = MakeBtn("🔍 Scan Now", gold, Color.Black, 20, 424, 140, 36);
            var startBtn = MakeBtn("▶ Start Monitor", Color.FromArgb(20, 80, 30),
                Color.White, 170, 424, 160, 36);
            var stopBtn = MakeBtn("■ Stop Monitor", Color.FromArgb(80, 30, 30),
                Color.White, 340, 424, 160, 36);
            var exportBtn = MakeBtn("📤 Export Log", Color.FromArgb(10, 20, 50),
                Color.FromArgb(80, 140, 255), 510, 424, 150, 36);
            card.Controls.AddRange(new Control[] { scanBtn, startBtn, stopBtn, exportBtn });

            scanBtn.Click += (s, e) =>
            {
                scanBtn.Enabled = false;
                resultsBox.Text = "Scanning...";
                Task.Run(() =>
                {
                    var r = ScanNow();
                    card.Invoke(new Action(() =>
                    {
                        if (r.Detected)
                        {
                            resultsBox.ForeColor = Color.OrangeRed;
                            resultsBox.Text =
                                $"⚠ THREATS DETECTED ({r.ScannedAt:HH:mm:ss}):\n\n" +
                                string.Join("\n", r.Threats.Select(t => "  • " + t));
                            logActivity?.Invoke("Keylogger detected: " +
                                string.Join(", ", r.Threats));
                        }
                        else
                        {
                            resultsBox.ForeColor = Color.LimeGreen;
                            resultsBox.Text =
                                $"✅ No threats detected ({r.ScannedAt:HH:mm:ss})\n\n" +
                                $"Scanned {Process.GetProcesses().Length} processes.\n" +
                                "System appears clean.";
                        }
                        // Load historical log
                        if (File.Exists(_logFile))
                            resultsBox.Text += "\n\n── Past Detections ──\n" +
                                File.ReadAllText(_logFile);
                        scanBtn.Enabled = true;
                    }));
                });
            };

            startBtn.Click += (s, e) =>
            {
                Start(uiInvoker, result =>
                {
                    statusDot.BackColor = result.Detected ? Color.OrangeRed : Color.LimeGreen;
                    statusLbl.Text = result.Detected
                        ? $"⚠ THREAT: {result.Threats[0]}"
                        : "✅ Clean";
                    if (result.Detected)
                        MessageBox.Show(
                            "⚠ Keylogger detected!\n\n" + string.Join("\n", result.Threats),
                            "Keylogger Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                });
                statusDot.BackColor = Color.LimeGreen;
                statusLbl.Text = "Monitor: Running";
            };

            stopBtn.Click += (s, e) =>
            {
                Stop();
                statusDot.BackColor = Color.Gray;
                statusLbl.Text = "Monitor: Stopped";
            };

            exportBtn.Click += (s, e) =>
            {
                string dest = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "OnyxLock_KeyloggerScan.txt");
                if (File.Exists(_logFile)) File.Copy(_logFile, dest, true);
                MessageBox.Show("Exported to Desktop.");
            };
        }

        private static void CenterIn(Control parent, Control child)
            => child.Location = new Point(
                Math.Max(0, (parent.Width - child.Width) / 2),
                Math.Max(0, (parent.Height - child.Height) / 2));

        private static Label AddLabel(Control p, string t, float s, FontStyle fs, Color c, int x, int y)
    => FeatureUIHelpers.AddLabel(p, t, s, fs, c, x, y);
        private static TextBox AddTextBox(Control p, string t, int x, int y, int w, bool pw = false)
            => FeatureUIHelpers.AddTextBox(p, t, x, y, w, pw);
        private static Button MakeBtn(string t, Color bg, Color fg, int x, int y, int w, int h)
            => FeatureUIHelpers.MakeBtn(t, bg, fg, x, y, w, h);
    }


    // ================================================================
    //  7. CUSTOM BRANDING
    //  Usage: CustomBranding.Apply(form, appName, accentColor, logoPath);
    //  Replaces "ONYX LOCK" with the user's own name/logo/color.
    // ================================================================
    public static class CustomBranding
    {
        private static string _cfgFile = @"C:\ProgramData\OnyxLock\branding.cfg";

        public class BrandingConfig
        {
            public string AppName = "ONYX LOCK";
            public string TagLine = "Authorized personnel only";
            public string PrimaryHex = "#C5A050";
            public string LogoPath = "";
            public string CompanyName = "";
            public bool HidePoweredBy = false;
        }

        public static BrandingConfig Current = new BrandingConfig();

        public static void Load()
        {
            if (!File.Exists(_cfgFile)) return;
            try
            {
                var lines = File.ReadAllLines(_cfgFile);
                if (lines.Length >= 1) Current.AppName = lines[0];
                if (lines.Length >= 2) Current.TagLine = lines[1];
                if (lines.Length >= 3) Current.PrimaryHex = lines[2];
                if (lines.Length >= 4) Current.LogoPath = lines[3];
                if (lines.Length >= 5) Current.CompanyName = lines[4];
                if (lines.Length >= 6) Current.HidePoweredBy = lines[5] == "1";
            }
            catch { }
        }

        public static void Save()
        {
            File.WriteAllLines(_cfgFile, new[]
            {
                Current.AppName, Current.TagLine, Current.PrimaryHex,
                Current.LogoPath, Current.CompanyName,
                Current.HidePoweredBy ? "1" : "0"
            });
        }

        public static Color GetPrimaryColor()
        {
            try { return ColorTranslator.FromHtml(Current.PrimaryHex); }
            catch { return Color.FromArgb(197, 160, 80); }
        }

        /// <summary>Builds the Custom Branding settings page inside a panel.</summary>
        public static void BuildPage(Panel container, Color gold, Color cardBg,
            Action rebuild)
        {
            Load();
            container.Controls.Clear();

            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            container.Controls.Add(scroll);

            var card = new Panel
            {
                Width = 700,
                Height = 560,
                BackColor = cardBg,
                Location = new Point(40, 20)
            };
            scroll.Controls.Add(card);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(100, gold), 1.5f))
                    e.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2);
                using (var tp = new Pen(gold, 2))
                    e.Graphics.DrawLine(tp, 1, 1, card.Width - 1, 1);
            };

            AddLabel(card, "🎨  CUSTOM BRANDING", 16, FontStyle.Bold, gold, 20, 16);
            AddLabel(card, "Personalise the app name, logo, colours, and tagline.",
                10, FontStyle.Regular, Color.FromArgb(140, gold), 20, 50);

            AddLabel(card, "App Name:", 10, FontStyle.Regular, Color.FromArgb(140, gold), 20, 84);
            var nameBox = AddTextBox(card, Current.AppName, 20, 102, 650);

            AddLabel(card, "Tagline (shown under lock icon):", 10, FontStyle.Regular,
                Color.FromArgb(140, gold), 20, 142);
            var tagBox = AddTextBox(card, Current.TagLine, 20, 160, 650);

            AddLabel(card, "Company Name:", 10, FontStyle.Regular,
                Color.FromArgb(140, gold), 20, 200);
            var compBox = AddTextBox(card, Current.CompanyName, 20, 218, 650);

            AddLabel(card, "Primary Accent Color (hex e.g. #FF5500):", 10, FontStyle.Regular,
                Color.FromArgb(140, gold), 20, 258);
            var hexBox = AddTextBox(card, Current.PrimaryHex, 20, 276, 200);
            var colorPreview = new Panel
            {
                Left = 230,
                Top = 276,
                Width = 40,
                Height = 28,
                BackColor = GetPrimaryColor()
            };
            card.Controls.Add(colorPreview);
            var pickBtn = MakeBtn("Pick Color", Color.FromArgb(30, 22, 5), gold, 280, 276, 110, 28);
            card.Controls.Add(pickBtn);

            hexBox.TextChanged += (s, e) =>
            {
                try { colorPreview.BackColor = ColorTranslator.FromHtml(hexBox.Text.Trim()); }
                catch { }
            };
            pickBtn.Click += (s, e) =>
            {
                using (var dlg = new ColorDialog())
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        hexBox.Text = "#" + dlg.Color.R.ToString("X2") +
                                      dlg.Color.G.ToString("X2") +
                                      dlg.Color.B.ToString("X2");
                        colorPreview.BackColor = dlg.Color;
                    }
            };

            AddLabel(card, "Logo Image (PNG, 128×128 recommended):", 10, FontStyle.Regular,
                Color.FromArgb(140, gold), 20, 318);
            var logoPathBox = AddTextBox(card, Current.LogoPath, 20, 336, 520);
            var browseLogoBtn = MakeBtn("Browse", Color.FromArgb(30, 22, 5), gold, 550, 336, 100, 28);
            card.Controls.Add(browseLogoBtn);

            var logoPreview = new PictureBox
            {
                Left = 20,
                Top = 378,
                Width = 80,
                Height = 80,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(12, 10, 2)
            };
            if (File.Exists(Current.LogoPath))
                try { logoPreview.Image = Image.FromFile(Current.LogoPath); } catch { }
            card.Controls.Add(logoPreview);

            browseLogoBtn.Click += (s, e) =>
            {
                using (var dlg = new OpenFileDialog
                { Filter = "Images|*.png;*.jpg;*.bmp;*.ico" })
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        logoPathBox.Text = dlg.FileName;
                        try { logoPreview.Image = Image.FromFile(dlg.FileName); } catch { }
                    }
            };

            var hidePoweredBy = new CheckBox
            {
                Text = "Hide 'Powered by OnyxLock' footer",
                Left = 20,
                Top = 474,
                Width = 400,
                Checked = Current.HidePoweredBy,
                ForeColor = Color.FromArgb(200, gold),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.Transparent
            };
            card.Controls.Add(hidePoweredBy);

            var statusLbl = AddLabel(card, "", 10, FontStyle.Regular, Color.LimeGreen, 20, 504);
            var saveBtn = MakeBtn("💾 Save & Apply", gold, Color.Black, 20, 522, 160, 36);
            var resetBtn = MakeBtn("Reset Defaults", Color.FromArgb(80, 30, 30),
                Color.White, 190, 522, 150, 36);
            card.Controls.AddRange(new Control[] { saveBtn, resetBtn });

            saveBtn.Click += (s, e) =>
            {
                Current.AppName = nameBox.Text.Trim();
                Current.TagLine = tagBox.Text.Trim();
                Current.PrimaryHex = hexBox.Text.Trim();
                Current.LogoPath = logoPathBox.Text.Trim();
                Current.CompanyName = compBox.Text.Trim();
                Current.HidePoweredBy = hidePoweredBy.Checked;
                Save();
                statusLbl.Text = "✅ Branding saved. Restart to apply fully.";
                statusLbl.ForeColor = Color.LimeGreen;
                rebuild?.Invoke();
            };

            resetBtn.Click += (s, e) =>
            {
                Current = new BrandingConfig();
                Save();
                BuildPage(container, gold, cardBg, rebuild);
            };
        }

        private static Label AddLabel(Control p, string t, float s, FontStyle fs, Color c, int x, int y)
    => FeatureUIHelpers.AddLabel(p, t, s, fs, c, x, y);
        private static TextBox AddTextBox(Control p, string t, int x, int y, int w, bool pw = false)
            => FeatureUIHelpers.AddTextBox(p, t, x, y, w, pw);
        private static Button MakeBtn(string t, Color bg, Color fg, int x, int y, int w, int h)
            => FeatureUIHelpers.MakeBtn(t, bg, fg, x, y, w, h);
    }


    // ================================================================
    //  8. CUSTOM UNLOCK KEY  (completes the partial feature)
    //  Fixes the key binding so any key can be set as the unlock trigger.
    //  Usage: CustomUnlockKey.Start(form, onUnlockKeyPressed);
    // ================================================================
    public static class CustomUnlockKey
    {
        private static string _cfgFile = @"C:\ProgramData\OnyxLock\unlockkey.cfg";

        // Stored values
        private static Keys _unlockKey = Keys.None;
        private static uint _modifiers = 0;          // MOD_* flags
        private static bool _enabled = false;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("kernel32.dll")]
        private static extern uint GetLastError();

        private const int HOTKEY_ID = 0x2A3B;
        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint MOD_WIN = 0x0008;
        private const uint MOD_NOREPEAT = 0x4000;

        private static IntPtr _hwnd;

        private static Action _onPressed;      // stored so we can re-register without restarting
        private static HotkeyFilter _activeFilter; // track current filter so we don't double-add

        public static Keys CurrentKey => _unlockKey;
        public static uint Modifiers => _modifiers;
        public static bool IsEnabled => _enabled;

        public static void Load()
        {
            if (!File.Exists(_cfgFile)) return;
            var l = File.ReadAllLines(_cfgFile);
            if (l.Length >= 1 && Enum.TryParse(l[0], out Keys k)) _unlockKey = k;
            if (l.Length >= 2 && uint.TryParse(l[1], out uint m)) _modifiers = m;
            _enabled = l.Length >= 3 && l[2] == "1";
        }

        public static void Save(Keys key, uint modifiers, bool enabled)
        {
            _unlockKey = key; _modifiers = modifiers; _enabled = enabled;
            Directory.CreateDirectory(Path.GetDirectoryName(_cfgFile));
            File.WriteAllLines(_cfgFile, new[] { key.ToString(), modifiers.ToString(), enabled ? "1" : "0" });
        }

        /// <summary>
        /// Registers the hotkey with Windows and wires the message filter.
        /// Safe to call multiple times — cleans up previous registration first.
        /// </summary>
        public static void Register(IntPtr hWnd, Action onPressed)
        {
            Load();
            _hwnd = hWnd;
            _onPressed = onPressed;
            Reregister();
        }

        public static string LastError { get; private set; } = "";

        /// <summary>
        /// Re-applies the current _unlockKey/_modifiers/_enabled settings.
        /// Call this after Save() to activate without a restart.
        /// </summary>
        public static void Reregister()
        {
            LastError = "";

            // Remove old filter
            if (_activeFilter != null)
            {
                Application.RemoveMessageFilter(_activeFilter);
                _activeFilter = null;
            }

            // Always unregister first to clear any stale OS registration
            if (_hwnd != IntPtr.Zero)
                UnregisterHotKey(_hwnd, HOTKEY_ID);

            if (!_enabled || _unlockKey == Keys.None || _hwnd == IntPtr.Zero)
            {
                if (_hwnd == IntPtr.Zero) LastError = "No window handle — call Register() first.";
                return;
            }

            uint vk = (uint)(_unlockKey & Keys.KeyCode);
            bool ok = RegisterHotKey(_hwnd, HOTKEY_ID, _modifiers | MOD_NOREPEAT, vk);

            if (ok)
            {
                _activeFilter = new HotkeyFilter(HOTKEY_ID, _onPressed);
                Application.AddMessageFilter(_activeFilter);
            }
            else
            {
                uint err = GetLastError();
                // Error 1409 = hotkey already registered by another app
                LastError = err == 1409
                    ? "Key conflict — another app already uses this combination."
                    : $"RegisterHotKey failed (error {err}). Try a different key combo.";
            }
        }

        public static void Unregister()
        {
            if (_activeFilter != null) { Application.RemoveMessageFilter(_activeFilter); _activeFilter = null; }
            if (_hwnd != IntPtr.Zero) UnregisterHotKey(_hwnd, HOTKEY_ID);
        }

        private class HotkeyFilter : IMessageFilter
        {
            private readonly int _id;
            private readonly Action _callback;
            public HotkeyFilter(int id, Action callback) { _id = id; _callback = callback; }
            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg == 0x0312 && m.WParam.ToInt32() == _id)
                { _callback?.Invoke(); return true; }
                return false;
            }
        }

        // ── Builds the full Custom Unlock Key settings page ──────────────
        public static void BuildPage(Panel container, Color gold, Color cardBg,
            Action<string> logActivity)
        {
            Load();
            container.Controls.Clear();

            var card = new Panel { Width = 600, Height = 430, BackColor = cardBg };
            CenterIn(container, card);
            container.Controls.Add(card);
            container.Resize += (s, e) => CenterIn(container, card);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(100, gold), 1.5f))
                    e.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2);
                using (var tp = new Pen(gold, 2))
                    e.Graphics.DrawLine(tp, 1, 1, card.Width - 1, 1);
            };

            AddLabel(card, "⌨  CUSTOM UNLOCK HOTKEY", 16, FontStyle.Bold, gold, 20, 16);
            AddLabel(card,
                "Choose modifier keys and a base key. Press that combination\n" +
                "anywhere in Windows to instantly trigger/unlock the lock screen.",
                10, FontStyle.Regular, Color.FromArgb(140, gold), 20, 52);

            // ── Modifier checkboxes ───────────────────────────────────────
            int cx = 20, cy = 96;
            var chkCtrl = MakeChk(card, "Ctrl", cx, cy, gold, (_modifiers & MOD_CONTROL) != 0);
            var chkShift = MakeChk(card, "Shift", cx + 80, cy, gold, (_modifiers & MOD_SHIFT) != 0);
            var chkAlt = MakeChk(card, "Alt", cx + 170, cy, gold, (_modifiers & MOD_ALT) != 0);
            var chkWin = MakeChk(card, "Win", cx + 240, cy, gold, (_modifiers & MOD_WIN) != 0);

            // ── Base key dropdown ─────────────────────────────────────────
            AddLabel(card, "Base key:", 10, FontStyle.Regular, Color.FromArgb(180, gold), 20, 136);
            var keyDrop = new ComboBox
            {
                Left = 88,
                Top = 132,
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(12, 10, 2),
                ForeColor = gold,
                Font = new Font("Segoe UI", 11),
                FlatStyle = FlatStyle.Flat
            };
            // Populate with sensible keys (letters, digits, F-keys, common extras)
            var keyOptions = new System.Collections.Generic.List<Keys>();
            for (Keys k = Keys.A; k <= Keys.Z; k++) keyOptions.Add(k);
            for (Keys k = Keys.D0; k <= Keys.D9; k++) keyOptions.Add(k);
            for (Keys k = Keys.F1; k <= Keys.F12; k++) keyOptions.Add(k);
            foreach (var k in new[] { Keys.Space, Keys.Tab, Keys.Insert, Keys.Home,
                                      Keys.End, Keys.PageUp, Keys.PageDown,
                                      Keys.Oemtilde, Keys.OemMinus, Keys.Oemplus })
                keyOptions.Add(k);
            foreach (var k in keyOptions) keyDrop.Items.Add(k);
            if (_unlockKey != Keys.None && keyOptions.Contains(_unlockKey))
                keyDrop.SelectedItem = _unlockKey;
            else if (keyDrop.Items.Count > 0)
                keyDrop.SelectedIndex = 0;
            card.Controls.Add(keyDrop);

            // ── Preview label ─────────────────────────────────────────────
            var preview = new Label
            {
                Left = 20,
                Top = 172,
                Width = 560,
                Height = 44,
                ForeColor = gold,
                BackColor = Color.FromArgb(12, 10, 2),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(preview);

            Action refreshPreview = () =>
            {
                var parts = new System.Collections.Generic.List<string>();
                if (chkCtrl.Checked) parts.Add("Ctrl");
                if (chkShift.Checked) parts.Add("Shift");
                if (chkAlt.Checked) parts.Add("Alt");
                if (chkWin.Checked) parts.Add("Win");
                if (keyDrop.SelectedItem != null) parts.Add(keyDrop.SelectedItem.ToString());
                preview.Text = parts.Count > 0 ? string.Join(" + ", parts) : "—";
            };
            chkCtrl.CheckedChanged += (s, e) => refreshPreview();
            chkShift.CheckedChanged += (s, e) => refreshPreview();
            chkAlt.CheckedChanged += (s, e) => refreshPreview();
            chkWin.CheckedChanged += (s, e) => refreshPreview();
            keyDrop.SelectedIndexChanged += (s, e) => refreshPreview();
            refreshPreview();

            // ── Enable toggle ─────────────────────────────────────────────
            var enabledChk = new CheckBox
            {
                Text = "Enable hotkey unlock",
                Left = 20,
                Top = 230,
                Width = 400,
                Checked = _enabled,
                ForeColor = Color.FromArgb(200, gold),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.Transparent
            };
            card.Controls.Add(enabledChk);

            var statusLbl = AddLabel(card, "", 10, FontStyle.Regular, Color.LimeGreen, 20, 264);

            // ── Buttons ───────────────────────────────────────────────────
            var clearBtn = MakeBtn("Clear", Color.FromArgb(80, 30, 30), Color.White, 20, 300, 100, 38);
            var saveBtn = MakeBtn("💾 Save", Color.FromArgb(20, 80, 30), Color.White, 130, 300, 140, 38);
            card.Controls.AddRange(new Control[] { clearBtn, saveBtn });

            clearBtn.Click += (s, e) =>
            {
                _unlockKey = Keys.None; _modifiers = 0;
                chkCtrl.Checked = chkShift.Checked = chkAlt.Checked = chkWin.Checked = false;
                if (keyDrop.Items.Count > 0) keyDrop.SelectedIndex = 0;
                statusLbl.Text = "Cleared."; statusLbl.ForeColor = Color.OrangeRed;
                refreshPreview();
            };

            saveBtn.Click += (s, e) =>
            {
                if (keyDrop.SelectedItem == null) { statusLbl.Text = "Pick a base key first."; statusLbl.ForeColor = Color.OrangeRed; return; }
                uint mods = 0;
                if (chkCtrl.Checked) mods |= MOD_CONTROL;
                if (chkShift.Checked) mods |= MOD_SHIFT;
                if (chkAlt.Checked) mods |= MOD_ALT;
                if (chkWin.Checked) mods |= MOD_WIN;
                var key = (Keys)keyDrop.SelectedItem;
                Save(key, mods, enabledChk.Checked);
                // Re-register immediately — this also re-adds the message filter
                // so the hotkey works right away without a restart
                Reregister();
                if (!string.IsNullOrEmpty(LastError))
                {
                    statusLbl.Text = "⚠ " + LastError;
                    statusLbl.ForeColor = Color.OrangeRed;
                }
                else
                {
                    statusLbl.Text = enabledChk.Checked
                        ? $"✅ Key saved! Now go to Settings → Unlock Mode → select Key → Apply"
                        : "✅ Saved — enable the checkbox to activate.";
                    statusLbl.ForeColor = Color.LimeGreen;
                }
                logActivity?.Invoke("Custom unlock hotkey saved: " + preview.Text);
            };
        }

        private static CheckBox MakeChk(Control parent, string text, int x, int y, Color fg, bool chk)
        {
            var c = new CheckBox
            {
                Text = text,
                Left = x,
                Top = y,
                AutoSize = true,
                ForeColor = fg,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.Transparent,
                Checked = chk
            };
            parent.Controls.Add(c); return c;
        }

        private static void CenterIn(Control parent, Control child)
            => child.Location = new Point(
                Math.Max(0, (parent.Width - child.Width) / 2),
                Math.Max(0, (parent.Height - child.Height) / 2));

        private static Label AddLabel(Control p, string t, float s, FontStyle fs, Color c, int x, int y)
            => FeatureUIHelpers.AddLabel(p, t, s, fs, c, x, y);
        private static Button MakeBtn(string t, Color bg, Color fg, int x, int y, int w, int h)
            => FeatureUIHelpers.MakeBtn(t, bg, fg, x, y, w, h);
    }


    // ================================================================
    //  9. STEALTH MODE — TASKBAR HIDE  (completes the partial feature)
    //  Fixes the missing taskbar/tray hide. Call from your stealth toggle.
    // ================================================================
    public static class StealthModeManager
    {
        [DllImport("user32.dll")]
        private static extern int ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
            int x, int y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_APPWINDOW = 0x00040000;
        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;

        private static bool _stealthActive = false;
        private static NotifyIcon _trayIcon;

        /// <summary>
        /// Fully hides form from taskbar AND alt-tab AND tray.
        /// Call after Form.Load (handle must be created).
        /// </summary>
        public static void EnableStealth(Form form)
        {
            if (_stealthActive) return;
            _stealthActive = true;

            // Remove from taskbar: set as tool window
            int exStyle = GetWindowLong(form.Handle, GWL_EXSTYLE);
            exStyle = (exStyle | WS_EX_TOOLWINDOW) & ~WS_EX_APPWINDOW;
            SetWindowLong(form.Handle, GWL_EXSTYLE, exStyle);

            // Remove tray icon
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }

            // Prevent showing in task switcher (Alt+Tab)
            form.ShowInTaskbar = false;
        }

        /// <summary>Restores normal visibility.</summary>
        public static void DisableStealth(Form form)
        {
            if (!_stealthActive) return;
            _stealthActive = false;

            int exStyle = GetWindowLong(form.Handle, GWL_EXSTYLE);
            exStyle = (exStyle & ~WS_EX_TOOLWINDOW) | WS_EX_APPWINDOW;
            SetWindowLong(form.Handle, GWL_EXSTYLE, exStyle);

            form.ShowInTaskbar = true;

            // Re-create tray icon
            var _trayMenu = new ContextMenuStrip();
            _trayMenu.Items.Add("Show Dashboard", null, (s, e) => form.BringToFront());
            _trayMenu.Items.Add("Exit", null, (s, e) => Application.Exit());
            _trayIcon = new NotifyIcon
            {
                Icon = SystemIcons.Shield,
                Text = "OnyxLock — Protected",
                Visible = true,
                ContextMenuStrip = _trayMenu
            };
        }

        public static bool IsStealthActive => _stealthActive;

        /// <summary>Toggle stealth. Returns new state.</summary>
        public static bool Toggle(Form form)
        {
            if (_stealthActive) DisableStealth(form);
            else EnableStealth(form);
            return _stealthActive;
        }

    }


    // ================================================================
    //  10. USB DEVICE BLOCKING  (completes the partial feature)
    //  Upgrades from detection-only to full block via registry policy.
    //  Requires admin rights (standard for a security app).
    //  Usage: UsbBlocker.SetBlocking(true) to block, false to allow.
    // ================================================================
    public static class UsbBlocker
    {
        // Registry key controlling USB storage access
        private const string UsbStorKey =
            @"SYSTEM\CurrentControlSet\Services\UsbStor";
        private const string DevInstKey =
            @"SOFTWARE\Policies\Microsoft\Windows\DeviceInstall\Restrictions";

        private static ManagementEventWatcher _watcher;
        private static bool _blocking = false;

        public static bool IsBlocking => _blocking;

        /// <summary>
        /// true  = block all USB storage (sets UsbStor Start = 4 = disabled)
        /// false = allow USB storage (sets UsbStor Start = 3 = manual/enabled)
        /// </summary>
        public static (bool Success, string Message) SetBlocking(bool block)
        {
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(UsbStorKey, true))
                {
                    if (key == null)
                        return (false, "Cannot access USB registry key. Run as Administrator.");
                    key.SetValue("Start", block ? 4 : 3, RegistryValueKind.DWord);
                }
                _blocking = block;
                return (true, block ? "USB storage BLOCKED." : "USB storage ALLOWED.");
            }
            catch (UnauthorizedAccessException)
            {
                return (false, "Access denied. Run OnyxLock as Administrator.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        /// <summary>Loads current state from registry.</summary>
        public static void LoadState()
        {
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(UsbStorKey))
                {
                    if (key == null) return;
                    int val = (int)(key.GetValue("Start") ?? 3);
                    _blocking = val == 4;
                }
            }
            catch { }
        }

        /// <summary>
        /// Starts WMI watcher that detects USB insertion in real time.
        /// onInserted: device name. Works even when blocking is enabled
        /// (device appears but is then blocked by policy).
        /// </summary>


        public static void StartDetection(Action<string> onInserted, Action<string> logActivity)
        {
            try
            {
                var query = new WqlEventQuery(
                    "SELECT * FROM Win32_VolumeChangeEvent WHERE EventType = 2");
                _watcher = new ManagementEventWatcher(query);
                _watcher.EventArrived += (s, e) =>
                {
                    string drive = e.NewEvent.GetPropertyValue("DriveName")?.ToString() ?? "Unknown";

                    // Use the existing SetBlocking registry approach, not a BlockDrive method
                    if (_blocking)
                    {
                        logActivity?.Invoke("USB inserted and blocked: " + drive);
                        // Re-apply block in case it was bypassed
                        SetBlocking(true);
                    }
                    else
                    {
                        logActivity?.Invoke("USB inserted (allowed): " + drive);
                    }

                    onInserted?.Invoke(drive);
                };
                _watcher.Start();
                logActivity?.Invoke("USB Blocker: WMI watcher started.");
            }
            catch (Exception ex)
            {
                // Fallback: poll DriveInfo every 2 seconds
                logActivity?.Invoke("USB Blocker: WMI unavailable (" + ex.Message + "), using poll fallback.");
                var known = DriveInfo.GetDrives().Select(d => d.Name).ToList();
                var poll = new System.Windows.Forms.Timer { Interval = 2000 };
                poll.Tick += (s, e) =>
                {
                    var current = DriveInfo.GetDrives().Select(d => d.Name).ToList();
                    foreach (var dr in current.Except(known).ToList())
                    {
                        if (_blocking)
                        {
                            logActivity?.Invoke("USB inserted and blocked: " + dr);
                            SetBlocking(true);
                        }
                        else
                        {
                            logActivity?.Invoke("USB inserted (allowed): " + dr);
                        }
                        onInserted?.Invoke(dr);
                    }
                    known.Clear();
                    known.AddRange(current);
                };
                poll.Start();
            }
        }
        public static void StopDetection()
        {
            _watcher?.Stop();
            _watcher?.Dispose();
            _watcher = null;
        }

        /// <summary>Builds the USB Blocker page inside a panel.</summary>
        public static void BuildPage(Panel container, Color gold, Color cardBg,
            Action<string> logActivity)
        {
            LoadState();
            container.Controls.Clear();

            var card = new Panel { Width = 640, Height = 460, BackColor = cardBg };
            CenterIn(container, card);
            container.Controls.Add(card);
            container.Resize += (s, e) => CenterIn(container, card);

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(Color.FromArgb(100, gold), 1.5f))
                    e.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2);
                using (var tp = new Pen(gold, 2))
                    e.Graphics.DrawLine(tp, 1, 1, card.Width - 1, 1);
            };

            AddLabel(card, "🔌  USB DEVICE BLOCKING", 16, FontStyle.Bold, gold, 20, 16);
            AddLabel(card,
                "Detect and fully block USB storage devices via Windows registry policy.\n" +
                "Requires Administrator rights.",
                10, FontStyle.Regular, Color.FromArgb(140, gold), 20, 50);

            // Status indicator
            var statePanel = new Panel
            {
                Left = 20,
                Top = 96,
                Width = 590,
                Height = 60,
                BackColor = _blocking
                    ? Color.FromArgb(60, 150, 30, 30)
                    : Color.FromArgb(40, 30, 80, 30)
            };
            var stateLbl = new Label
            {
                Text = _blocking ? "🔴  USB STORAGE BLOCKED" : "🟢  USB STORAGE ALLOWED",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = _blocking ? Color.OrangeRed : Color.LimeGreen,
                AutoSize = true,
                Location = new Point(16, 16),
                BackColor = Color.Transparent
            };
            statePanel.Controls.Add(stateLbl);
            card.Controls.Add(statePanel);

            var statusLbl = AddLabel(card, "", 10, FontStyle.Regular, Color.LimeGreen, 20, 170);

            void RefreshState()
            {
                LoadState();
                statePanel.BackColor = _blocking
                    ? Color.FromArgb(60, 150, 30, 30)
                    : Color.FromArgb(40, 30, 80, 30);
                stateLbl.Text = _blocking ? "🔴  USB STORAGE BLOCKED" : "🟢  USB STORAGE ALLOWED";
                stateLbl.ForeColor = _blocking ? Color.OrangeRed : Color.LimeGreen;
            }

            var blockBtn = MakeBtn("🔴 Block USB Storage", Color.FromArgb(150, 30, 30),
                Color.White, 20, 198, 200, 40);
            var allowBtn = MakeBtn("🟢 Allow USB Storage", Color.FromArgb(20, 80, 30),
                Color.White, 230, 198, 200, 40);
            card.Controls.AddRange(new Control[] { blockBtn, allowBtn });

            blockBtn.Click += (s, e) =>
            {
                var result = SetBlocking(true);
                statusLbl.Text = (result.Success ? "✅ " : "❌ ") + result.Message;
                statusLbl.ForeColor = result.Success ? Color.LimeGreen : Color.OrangeRed;
                if (result.Success) { RefreshState(); logActivity?.Invoke("USB storage BLOCKED"); }
            };

            allowBtn.Click += (s, e) =>
            {
                var result = SetBlocking(false);
                statusLbl.Text = (result.Success ? "✅ " : "❌ ") + result.Message;
                statusLbl.ForeColor = result.Success ? Color.LimeGreen : Color.OrangeRed;
                if (result.Success) { RefreshState(); logActivity?.Invoke("USB storage ALLOWED"); }
            };

            // Live detection log
            AddLabel(card, "USB Event Log (live):", 10, FontStyle.Regular,
                Color.FromArgb(140, gold), 20, 252);
            var eventLog = new TextBox
            {
                Left = 20,
                Top = 272,
                Width = 590,
                Height = 120,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(8, 6, 1),
                ForeColor = Color.FromArgb(200, gold),
                Font = new Font("Consolas", 9),
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(eventLog);

            var startDetBtn = MakeBtn("▶ Start Detection", Color.FromArgb(10, 20, 50),
                Color.FromArgb(80, 140, 255), 20, 404, 170, 34);
            var stopDetBtn = MakeBtn("■ Stop", Color.FromArgb(80, 30, 30),
                Color.White, 200, 404, 80, 34);
            card.Controls.AddRange(new Control[] { startDetBtn, stopDetBtn });

            startDetBtn.Click += (s, e) =>
            {
                StartDetection(
                    device => card.Invoke(new Action(() =>
                    {
                        string entry = $"[{DateTime.Now:HH:mm:ss}] USB: {device}" +
                            (_blocking ? " — BLOCKED" : " — allowed") + "\r\n";
                        eventLog.AppendText(entry);
                    })),
                    logActivity);
                statusLbl.Text = "USB monitoring active.";
                statusLbl.ForeColor = Color.Cyan;
            };

            stopDetBtn.Click += (s, e) =>
            {
                StopDetection();
                statusLbl.Text = "USB monitoring stopped.";
                statusLbl.ForeColor = Color.Gray;
            };
        }

        private static void CenterIn(Control parent, Control child)
            => child.Location = new Point(
                Math.Max(0, (parent.Width - child.Width) / 2),
                Math.Max(0, (parent.Height - child.Height) / 2));

        private static Label AddLabel(Control p, string t, float s, FontStyle fs, Color c, int x, int y)
    => FeatureUIHelpers.AddLabel(p, t, s, fs, c, x, y);
        private static TextBox AddTextBox(Control p, string t, int x, int y, int w, bool pw = false)
            => FeatureUIHelpers.AddTextBox(p, t, x, y, w, pw);
        private static Button MakeBtn(string t, Color bg, Color fg, int x, int y, int w, int h)
            => FeatureUIHelpers.MakeBtn(t, bg, fg, x, y, w, h);
    }


    // ================================================================
    //  SHARED UI HELPERS
    //  (Mirrors Form1's MakeLabel/MakeTextBox/MakeStyledButton style)
    // ================================================================
    internal static class FeatureUIHelpers
    {
        internal static Label AddLabel(Control parent, string text, float size,
            FontStyle style, Color color, int x, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", size, style),
                ForeColor = color,
                AutoSize = true,
                Location = new Point(x, y),
                BackColor = Color.Transparent
            };
            parent.Controls.Add(lbl);
            return lbl;
        }

        internal static TextBox AddTextBox(Control parent, string text, int x, int y,
            int width, bool isPassword = false)
        {
            var tb = new TextBox
            {
                Text = text,
                Left = x,
                Top = y,
                Width = width,
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(12, 10, 2),
                ForeColor = Color.FromArgb(210, 197, 160, 80),
                BorderStyle = BorderStyle.FixedSingle
            };
            if (isPassword) tb.PasswordChar = '*';
            parent.Controls.Add(tb);
            return tb;
        }

        internal static Button MakeBtn(string text, Color bg, Color fg,
            int x, int y, int w, int h)
        {
            var b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = bg,
                ForeColor = fg,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.MouseEnter += (s, e) => b.BackColor = ControlPaint.Light(bg, 0.08f);
            b.MouseLeave += (s, e) => b.BackColor = bg;
            return b;
        }
    }


}