using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace SecureLockApp
{
    // ════════════════════════════════════════════════════════════════════════
    //  OHLCV
    // ════════════════════════════════════════════════════════════════════════
    // Double-buffered panel -- eliminates all flicker on custom-painted panels
    public class TradeBufferedPanel : Panel
    {
        public TradeBufferedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            UpdateStyles();
        }
    }

    public record OHLCV(DateTime Time, double Open, double High, double Low, double Close, double Volume);

    public class TradeCoinRow
    {
        public int Rank;
        public string Symbol = "";
        public string Name = "";
        public double Price;
        public double Chg24h;
        public double Vol24h;
        public double MarketCap;
        public string Id = "";
    }

    // ════════════════════════════════════════════════════════════════════════
    //  Trade execution models
    // ════════════════════════════════════════════════════════════════════════
    public class OpenPosition
    {
        public string Symbol { get; set; } = "";
        public string Side { get; set; } = "Buy";
        public double EntryPrice { get; set; }
        public double Qty { get; set; }
        public double TpPrice { get; set; }
        public double SlPrice { get; set; }
        public int Leverage { get; set; } = 1;
        public DateTime OpenTime { get; set; } = DateTime.UtcNow;
        public double UnrealizedPnl(double currentPrice) =>
            Side == "Buy"
                ? (currentPrice - EntryPrice) * Qty
                : (EntryPrice - currentPrice) * Qty;
        public double PnlPct(double currentPrice) =>
            EntryPrice > 0 ? UnrealizedPnl(currentPrice) / (EntryPrice * Qty) * 100 : 0;
    }

    public class ClosedTrade
    {
        public string Symbol { get; set; } = "";
        public string Side { get; set; } = "Buy";
        public double EntryPrice { get; set; }
        public double ExitPrice { get; set; }
        public double Qty { get; set; }
        public int Leverage { get; set; } = 1;
        public double Pnl { get; set; }
        public double PnlPct { get; set; }
        public DateTime OpenTime { get; set; }
        public DateTime CloseTime { get; set; } = DateTime.UtcNow;
        public double Fee { get; set; }
    }

    // ════════════════════════════════════════════════════════════════════════
    //  Candle chart panel
    // ════════════════════════════════════════════════════════════════════════
    public class CandleChartPanel : Panel
    {
        private List<OHLCV> _candles;
        private double _livePrice = 0;
        private double _chgPct = 0;

        static readonly Color CG = Color.FromArgb(2, 192, 118);
        static readonly Color CR = Color.FromArgb(246, 70, 93);
        static readonly Color CBG = Color.FromArgb(14, 16, 20);
        static readonly Color CGRID = Color.FromArgb(28, 32, 40);
        static readonly Color CTXT = Color.FromArgb(80, 90, 105);
        static readonly Color CTXT2 = Color.FromArgb(140, 150, 165);
        static readonly Color CBDR = Color.FromArgb(38, 42, 52);
        static readonly Color CGold = Color.FromArgb(240, 185, 11);

        const int LABEL_W = 68;
        const int LEFT_W = 56;
        const int BOTTOM_H = 28;
        const int VOL_FRAC = 18;
        const int GRID_ROWS = 6;
        const int CANDLE_MIN_W = 3;

        private Point _mouse = new Point(-1, -1);
        private int _hoverIdx = -1;
        private int _visibleCount = 60;
        private int _scrollOffset = 0;

        private string _activeTool = "crosshair";
        private readonly string[] _tools = { "cursor", "crosshair", "trend", "fib", "hrule", "measure", "text", "shapes" };
        private readonly string[] _toolGlyphs = { "↖", "⊕", "╱", "ψ", "─", "↔", "T", "⬡" };

        // Drawing state
        private bool _drawing = false;
        private Point _drawStart = Point.Empty;
        private Point _drawEnd = Point.Empty;
        private readonly List<(string tool, Point a, Point b)> _drawings = new();

        private string _rangeBtn = "1d";
        private readonly string[] _rangeBtns = { "5y", "1y", "3m", "1m", "5d", "1d" };

        // ── Indicators ────────────────────────────────────────────────────────
        public bool ShowEMA = false;
        public bool ShowSMA = false;
        public bool ShowVWAP = false;
        public bool ShowBB = false;
        public bool ShowRSI = false;
        public bool ShowMACD = false;
        public bool ShowATR = false;
        public bool ShowStoch = false;
        public bool ShowWillR = false;
        public bool ShowADX = false;
        public bool ShowPSAR = false;
        public bool ShowIchimoku = false;
        public int EMA_Period = 20;
        public int SMA_Period = 50;
        public int BB_Period = 20;
        public double BB_Mult = 2.0;

        public CandleChartPanel(List<OHLCV> candles)
        {
            _candles = candles;
            DoubleBuffered = true;
            ResizeRedraw = true;

            MouseMove += OnMouseMove;
            MouseLeave += (s, e) => { _mouse = new Point(-1, -1); _hoverIdx = -1; Invalidate(); };
            MouseWheel += OnMouseWheel;
            MouseClick += OnMouseClick;
            MouseDown += OnMouseDown;
            MouseUp += OnMouseUp;
        }

        public void UpdateCandles(List<OHLCV> candles) { _candles = candles; Invalidate(); }

        /// <summary>Returns a snapshot of all chart drawings for persistence.</summary>
        public List<(string tool, Point a, Point b)> GetDrawings() =>
            new List<(string tool, Point a, Point b)>(_drawings);

        /// <summary>Restores chart drawings from persisted data.</summary>
        public void SetDrawings(IEnumerable<(string tool, Point a, Point b)> drawings)
        {
            _drawings.Clear();
            foreach (var d in drawings) _drawings.Add(d);
            Invalidate();
        }

        public void SetLivePrice(double price, double chgPct)
        {
            _livePrice = price;
            _chgPct = chgPct;
            Invalidate();
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            _mouse = e.Location;
            int oldHoverIdx = _hoverIdx;
            Point oldMouse = _mouse;
            UpdateHover();

            bool needRedraw = false;

            // Redraw if hover candle changed
            if (_hoverIdx != oldHoverIdx)
                needRedraw = true;

            // Redraw crosshair only if mouse actually moved significantly (>= 1px)
            if (_activeTool == "crosshair" &&
                (Math.Abs(e.Location.X - oldMouse.X) >= 1 || Math.Abs(e.Location.Y - oldMouse.Y) >= 1))
                needRedraw = true;

            if (_drawing)
            {
                _drawEnd = e.Location;
                needRedraw = true;
            }

            if (needRedraw)
                Invalidate();
        }

        private void OnMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            // Only start drawing if in a drawing tool mode and inside chart area
            if (_activeTool is "trend" or "hrule" or "fib" or "measure")
            {
                if (e.X > LEFT_W && e.X < Width - LABEL_W && e.Y > 0 && e.Y < Height - BOTTOM_H)
                {
                    _drawing = true;
                    _drawStart = e.Location;
                    _drawEnd = e.Location;
                }
            }
        }

        private void OnMouseUp(object sender, MouseEventArgs e)
        {
            if (_drawing)
            {
                _drawing = false;
                if (_drawStart != _drawEnd)
                    _drawings.Add((_activeTool, _drawStart, _drawEnd));
                Invalidate();
            }
        }

        private void OnMouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0) _visibleCount = Math.Max(20, _visibleCount - 10);
            else _visibleCount = Math.Min(300, _visibleCount + 10);
            Invalidate();
        }

        private void OnMouseClick(object sender, MouseEventArgs e)
        {
            // Left toolbar tool select
            int toolY = 52;
            for (int i = 0; i < _tools.Length; i++)
            {
                var r = new Rectangle(2, toolY + i * 44, LEFT_W - 4, 40);
                if (r.Contains(e.Location)) { _activeTool = _tools[i]; Invalidate(); return; }
            }
            // Trash — clear drawings
            var trashR = new Rectangle(2, toolY + _tools.Length * 44 + 8, LEFT_W - 4, 40);
            if (trashR.Contains(e.Location)) { _drawings.Clear(); Invalidate(); return; }

            // Bottom range buttons
            int bx = LEFT_W + 8, by = Height - BOTTOM_H + 5;
            foreach (var rb in _rangeBtns)
            {
                int rw = 28;
                if (new Rectangle(bx, by, rw, 16).Contains(e.Location))
                { _rangeBtn = rb; Invalidate(); return; }
                bx += rw + 4;
            }
            // Zoom buttons
            int zbx = Width - LABEL_W - 56;
            if (new Rectangle(zbx, Height - BOTTOM_H + 5, 22, 16).Contains(e.Location))
            { _visibleCount = Math.Max(20, _visibleCount - 10); Invalidate(); return; }
            if (new Rectangle(zbx + 26, Height - BOTTOM_H + 5, 22, 16).Contains(e.Location))
            { _visibleCount = Math.Min(300, _visibleCount + 10); Invalidate(); return; }
        }

        private void UpdateHover()
        {
            if (_candles == null || _candles.Count < 2) { _hoverIdx = -1; return; }
            var (slice, cw2, chartW, chartH, volH, hi, lo, range, maxVol) = ComputeLayout();
            if (slice.Count == 0) { _hoverIdx = -1; return; }
            int mx = _mouse.X - LEFT_W;
            if (mx < 0 || mx > chartW) { _hoverIdx = -1; return; }
            int idx = (int)(mx / cw2);
            _hoverIdx = idx >= 0 && idx < slice.Count ? idx : -1;
        }

        private (List<OHLCV> slice, double cw2, int chartW, int chartH,
                 int volH, double hi, double lo, double range, double maxVol)
        ComputeLayout()
        {
            int w = Width - LEFT_W;
            int h = Height - BOTTOM_H;
            int volH = (int)(h * VOL_FRAC / 100.0);
            int chartH = h - volH - 6;
            int chartW = w - LABEL_W;

            int cnt = Math.Min(_candles.Count, _visibleCount);
            // Latest candle always anchors to the right; scroll goes into history
            int end = Math.Max(0, _candles.Count - _scrollOffset);
            int start = Math.Max(0, end - cnt);
            var slice = _candles.GetRange(start, end - start);

            double hi = double.MinValue, lo = double.MaxValue, maxVol = 1;
            foreach (var c in slice)
            {
                if (c.High > hi) hi = c.High;
                if (c.Low < lo) lo = c.Low;
                if (c.Volume > maxVol) maxVol = c.Volume;
            }
            double range = hi - lo; if (range == 0) range = 1;
            double cw2 = slice.Count > 0 ? (double)chartW / slice.Count : 8;
            return (slice, cw2, chartW, chartH, volH, hi, lo, range, maxVol);
        }

        // ════════════════════════════════════════════════════════════════════
        //  PAINT
        // ════════════════════════════════════════════════════════════════════
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(CBG);

            if (_candles == null || _candles.Count < 2)
            {
                DrawLeftToolbar(g);
                DrawBottomBar(g);
                TextRenderer.DrawText(g, "Loading chart data...",
                    new Font("Segoe UI", 10f), ClientRectangle, CTXT,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            var (slice, cw2, chartW, chartH, volH, hi, lo, range, maxVol) = ComputeLayout();
            if (slice.Count < 2) return;

            int ox = LEFT_W;
            int totalH = Height - BOTTOM_H;

            DrawGrid(g, ox, chartW, chartH, hi, range);

            // ── Clip drawing to chart area so nothing bleeds past price axis ──
            var chartClip = new Rectangle(ox, 0, chartW, chartH);
            g.SetClip(chartClip);
            DrawCandles(g, slice, ox, chartH, volH, totalH, cw2, hi, range, maxVol);
            DrawIndicators(g, slice, ox, chartW, chartH, hi, range, cw2);
            g.ResetClip();
            // ─────────────────────────────────────────────────────────────────

            DrawHighLowLabels(g, ox, chartW, chartH, hi, lo, range);
            DrawPriceAxis(g, ox, chartW, chartH, hi, range, slice);
            DrawTimeAxis(g, slice, ox, chartW, chartH, volH, cw2);

            // Persistent drawings
            DrawUserDrawings(g, ox, chartW, chartH, hi, range, slice, cw2);

            // In-progress drawing
            if (_drawing && _drawStart != _drawEnd)
                DrawSingleLine(g, _activeTool, _drawStart, _drawEnd, true);

            if (_mouse.X > LEFT_W && _mouse.X < ox + chartW &&
                _mouse.Y > 0 && _mouse.Y < totalH)
                DrawCrosshair(g, ox, chartW, chartH, volH, hi, range, slice, cw2);

            DrawOHLCTooltip(g, ox, slice);
            DrawLeftToolbar(g);
            DrawBottomBar(g);

            if (slice.Count > 0)
                TextRenderer.DrawText(g, $"Volume  {slice[^1].Volume:F4}",
                    new Font("Segoe UI", 7.5f), new Point(ox + 6, chartH + 4), CG);
        }

        // ── User drawing layer ────────────────────────────────────────────────
        private void DrawUserDrawings(Graphics g, int ox, int chartW, int chartH,
                                      double hi, double range, List<OHLCV> slice, double cw2)
        {
            foreach (var (tool, a, b) in _drawings)
                DrawSingleLine(g, tool, a, b, false);
        }

        private void DrawSingleLine(Graphics g, string tool, Point a, Point b, bool preview)
        {
            var clr = preview ? Color.FromArgb(180, CGold) : Color.FromArgb(220, CGold);
            using var pen = new Pen(clr, 1.5f) { DashStyle = preview ? DashStyle.Dash : DashStyle.Solid };
            g.SmoothingMode = SmoothingMode.AntiAlias;
            switch (tool)
            {
                case "trend":
                    g.DrawLine(pen, a, b);
                    // arrowhead
                    var dx = b.X - a.X; var dy = b.Y - a.Y;
                    var len = Math.Sqrt(dx * dx + dy * dy);
                    if (len > 8)
                    {
                        var nx = dx / len; var ny = dy / len;
                        var p1 = new PointF(b.X - (float)(nx * 10 + ny * 5), b.Y - (float)(ny * 10 - nx * 5));
                        var p2 = new PointF(b.X - (float)(nx * 10 - ny * 5), b.Y - (float)(ny * 10 + nx * 5));
                        g.DrawLine(pen, b, Point.Round(p1));
                        g.DrawLine(pen, b, Point.Round(p2));
                    }
                    break;
                case "hrule":
                    using (var hp = new Pen(clr, 1.2f) { DashStyle = DashStyle.Dash })
                        g.DrawLine(hp, 0, a.Y, Width, a.Y);
                    break;
                case "fib":
                    int y0 = Math.Min(a.Y, b.Y), y1 = Math.Max(a.Y, b.Y);
                    double[] fibs = { 0, 0.236, 0.382, 0.5, 0.618, 0.786, 1.0 };
                    foreach (var f in fibs)
                    {
                        int fy = y0 + (int)((y1 - y0) * f);
                        using var fp = new Pen(Color.FromArgb(160, CGold), 1f) { DashStyle = DashStyle.Dash };
                        g.DrawLine(fp, LEFT_W, fy, Width - LABEL_W, fy);
                        TextRenderer.DrawText(g, $"{f:P0}", new Font("Segoe UI", 6.5f),
                            new Point(Width - LABEL_W + 2, fy - 7), CGold);
                    }
                    break;
                case "measure":
                    g.DrawLine(pen, a, b);
                    g.DrawLine(pen, a.X, a.Y - 8, a.X, a.Y + 8);
                    g.DrawLine(pen, b.X, b.Y - 8, b.X, b.Y + 8);
                    break;
                default:
                    g.DrawLine(pen, a, b);
                    break;
            }
            g.SmoothingMode = SmoothingMode.None;
        }

        // ── Grid ──────────────────────────────────────────────────────────────
        private void DrawGrid(Graphics g, int ox, int chartW, int chartH, double hi, double range)
        {
            using var gp = new Pen(CGRID, 1);
            for (int i = 0; i <= GRID_ROWS; i++)
            {
                int gy = (int)(chartH * i / (double)GRID_ROWS);
                g.DrawLine(gp, ox, gy, ox + chartW, gy);
            }
            int vLines = Math.Max(1, chartW / 80);
            for (int i = 0; i <= vLines; i++)
            {
                int gx = ox + (int)(chartW * i / (double)vLines);
                g.DrawLine(gp, gx, 0, gx, chartH);
            }
        }

        // ── Candles + volume ──────────────────────────────────────────────────
        private void DrawCandles(Graphics g, List<OHLCV> slice, int ox, int chartH,
                                 int volH, int totalH, double cw2, double hi, double range, double maxVol)
        {
            for (int i = 0; i < slice.Count; i++)
            {
                var c = slice[i];
                bool bull = c.Close >= c.Open;
                var clr = bull ? CG : CR;
                int cx = ox + (int)(i * cw2 + cw2 / 2);
                int bw = Math.Max(CANDLE_MIN_W, (int)(cw2 * 0.6));

                int oY = (int)((hi - c.Open) / range * chartH);
                int cY = (int)((hi - c.Close) / range * chartH);
                int hY = (int)((hi - c.High) / range * chartH);
                int lY = (int)((hi - c.Low) / range * chartH);

                using var wp = new Pen(clr, 1);
                g.DrawLine(wp, cx, hY, cx, lY);
                int top = Math.Min(oY, cY), bh = Math.Max(2, Math.Abs(oY - cY));
                using var br = new SolidBrush(clr);
                g.FillRectangle(br, cx - bw / 2, top, bw, bh);
                if (i == _hoverIdx)
                {
                    using var hlbr = new SolidBrush(Color.FromArgb(40, 255, 255, 255));
                    g.FillRectangle(hlbr, cx - bw / 2, top, bw, bh);
                }

                int vH = (int)(c.Volume / maxVol * (volH - 6));
                int vy = totalH - vH - 2;
                int vx = ox + (int)(i * cw2);
                int vbw = Math.Max(1, (int)(cw2 * 0.75));
                using var vbr = new SolidBrush(Color.FromArgb(110, clr));
                g.FillRectangle(vbr, vx, vy, vbw, vH);
            }
        }

        // ── Indicator overlays ────────────────────────────────────────────────
        private static List<double> CalcEMA(List<OHLCV> data, int period)
        {
            var ema = new List<double>(new double[data.Count]);
            if (data.Count < period) return ema;
            double k = 2.0 / (period + 1);
            double sum = 0;
            for (int i = 0; i < period; i++) sum += data[i].Close;
            ema[period - 1] = sum / period;
            for (int i = period; i < data.Count; i++)
                ema[i] = data[i].Close * k + ema[i - 1] * (1 - k);
            return ema;
        }

        private static List<double> CalcSMA(List<OHLCV> data, int period)
        {
            var sma = new List<double>(new double[data.Count]);
            for (int i = period - 1; i < data.Count; i++)
            {
                double s = 0; for (int j = i - period + 1; j <= i; j++) s += data[j].Close;
                sma[i] = s / period;
            }
            return sma;
        }

        private static (List<double> upper, List<double> mid, List<double> lower) CalcBB(List<OHLCV> data, int period, double mult)
        {
            var upper = new List<double>(new double[data.Count]);
            var mid = new List<double>(new double[data.Count]);
            var lower = new List<double>(new double[data.Count]);
            for (int i = period - 1; i < data.Count; i++)
            {
                double s = 0; for (int j = i - period + 1; j <= i; j++) s += data[j].Close;
                double m = s / period;
                double variance = 0; for (int j = i - period + 1; j <= i; j++) variance += Math.Pow(data[j].Close - m, 2);
                double sd = Math.Sqrt(variance / period);
                mid[i] = m; upper[i] = m + mult * sd; lower[i] = m - mult * sd;
            }
            return (upper, mid, lower);
        }

        private static List<double> CalcVWAP(List<OHLCV> data)
        {
            var vwap = new List<double>(new double[data.Count]);
            double cumPV = 0, cumV = 0;
            for (int i = 0; i < data.Count; i++)
            {
                double tp = (data[i].High + data[i].Low + data[i].Close) / 3.0;
                cumPV += tp * data[i].Volume; cumV += data[i].Volume;
                vwap[i] = cumV > 0 ? cumPV / cumV : data[i].Close;
            }
            return vwap;
        }

        private static (List<double> macdLine, List<double> signal, List<double> hist) CalcMACD(List<OHLCV> data)
        {
            var ema12 = CalcEMA(data, 12); var ema26 = CalcEMA(data, 26);
            var macd = new List<double>(new double[data.Count]);
            for (int i = 0; i < data.Count; i++) macd[i] = ema12[i] - ema26[i];
            // Signal: EMA9 of macd
            var fakeOhlcv = data.Select((c, i) => new OHLCV(c.Time, macd[i], macd[i], macd[i], macd[i], 0)).ToList();
            var sig = CalcEMA(fakeOhlcv, 9);
            var hist = new List<double>(new double[data.Count]);
            for (int i = 0; i < data.Count; i++) hist[i] = macd[i] - sig[i];
            return (macd, sig, hist);
        }

        private static List<double> CalcRSI(List<OHLCV> data, int period = 14)
        {
            var rsi = new List<double>(new double[data.Count]);
            if (data.Count <= period) return rsi;
            double avgGain = 0, avgLoss = 0;
            for (int i = 1; i <= period; i++)
            { double d = data[i].Close - data[i - 1].Close; if (d > 0) avgGain += d; else avgLoss -= d; }
            avgGain /= period; avgLoss /= period;
            rsi[period] = avgLoss == 0 ? 100 : 100 - 100 / (1 + avgGain / avgLoss);
            for (int i = period + 1; i < data.Count; i++)
            {
                double d = data[i].Close - data[i - 1].Close;
                double g = d > 0 ? d : 0, l = d < 0 ? -d : 0;
                avgGain = (avgGain * (period - 1) + g) / period;
                avgLoss = (avgLoss * (period - 1) + l) / period;
                rsi[i] = avgLoss == 0 ? 100 : 100 - 100 / (1 + avgGain / avgLoss);
            }
            return rsi;
        }

        // ── ATR ───────────────────────────────────────────────────────────────
        private static List<double> CalcATR(List<OHLCV> data, int period = 14)
        {
            var atr = new List<double>(new double[data.Count]);
            if (data.Count < period + 1) return atr;
            double sumTr = 0;
            for (int i = 1; i <= period; i++)
            {
                double tr = Math.Max(data[i].High - data[i].Low,
                            Math.Max(Math.Abs(data[i].High - data[i - 1].Close),
                                     Math.Abs(data[i].Low - data[i - 1].Close)));
                sumTr += tr;
            }
            atr[period] = sumTr / period;
            for (int i = period + 1; i < data.Count; i++)
            {
                double tr = Math.Max(data[i].High - data[i].Low,
                            Math.Max(Math.Abs(data[i].High - data[i - 1].Close),
                                     Math.Abs(data[i].Low - data[i - 1].Close)));
                atr[i] = (atr[i - 1] * (period - 1) + tr) / period;
            }
            return atr;
        }

        // ── Stochastic %K/%D ─────────────────────────────────────────────────
        private static (List<double> k, List<double> d) CalcStoch(List<OHLCV> data, int kPeriod = 14, int dPeriod = 3)
        {
            var k = new List<double>(new double[data.Count]);
            var d = new List<double>(new double[data.Count]);
            for (int i = kPeriod - 1; i < data.Count; i++)
            {
                double lo = double.MaxValue, hi = double.MinValue;
                for (int j = i - kPeriod + 1; j <= i; j++) { if (data[j].Low < lo) lo = data[j].Low; if (data[j].High > hi) hi = data[j].High; }
                k[i] = hi == lo ? 50 : (data[i].Close - lo) / (hi - lo) * 100;
            }
            for (int i = kPeriod + dPeriod - 2; i < data.Count; i++)
            {
                double s = 0; for (int j = i - dPeriod + 1; j <= i; j++) s += k[j]; d[i] = s / dPeriod;
            }
            return (k, d);
        }

        // ── Williams %R ──────────────────────────────────────────────────────
        private static List<double> CalcWillR(List<OHLCV> data, int period = 14)
        {
            var wr = new List<double>(new double[data.Count]);
            for (int i = period - 1; i < data.Count; i++)
            {
                double lo = double.MaxValue, hi = double.MinValue;
                for (int j = i - period + 1; j <= i; j++) { if (data[j].Low < lo) lo = data[j].Low; if (data[j].High > hi) hi = data[j].High; }
                wr[i] = hi == lo ? -50 : (hi - data[i].Close) / (hi - lo) * -100;
            }
            return wr;
        }

        // ── ADX ──────────────────────────────────────────────────────────────
        private static List<double> CalcADX(List<OHLCV> data, int period = 14)
        {
            var adx = new List<double>(new double[data.Count]);
            if (data.Count < period * 2 + 1) return adx;
            var dmPlus = new double[data.Count]; var dmMinus = new double[data.Count]; var tr = new double[data.Count];
            for (int i = 1; i < data.Count; i++)
            {
                double upMove = data[i].High - data[i - 1].High;
                double downMove = data[i - 1].Low - data[i].Low;
                dmPlus[i] = upMove > downMove && upMove > 0 ? upMove : 0;
                dmMinus[i] = downMove > upMove && downMove > 0 ? downMove : 0;
                tr[i] = Math.Max(data[i].High - data[i].Low, Math.Max(Math.Abs(data[i].High - data[i - 1].Close), Math.Abs(data[i].Low - data[i - 1].Close)));
            }
            double sumTr = 0, sumDmP = 0, sumDmM = 0;
            for (int i = 1; i <= period; i++) { sumTr += tr[i]; sumDmP += dmPlus[i]; sumDmM += dmMinus[i]; }
            var dx = new List<double>(new double[data.Count]);
            for (int i = period; i < data.Count; i++)
            {
                if (i > period) { sumTr = sumTr - sumTr / period + tr[i]; sumDmP = sumDmP - sumDmP / period + dmPlus[i]; sumDmM = sumDmM - sumDmM / period + dmMinus[i]; }
                double diP = sumTr > 0 ? sumDmP / sumTr * 100 : 0;
                double diM = sumTr > 0 ? sumDmM / sumTr * 100 : 0;
                dx[i] = (diP + diM) > 0 ? Math.Abs(diP - diM) / (diP + diM) * 100 : 0;
            }
            double sumDx = 0; for (int i = period; i < 2 * period; i++) sumDx += dx[i];
            adx[2 * period - 1] = sumDx / period;
            for (int i = 2 * period; i < data.Count; i++) adx[i] = (adx[i - 1] * (period - 1) + dx[i]) / period;
            return adx;
        }

        // ── Parabolic SAR ────────────────────────────────────────────────────
        private static List<double> CalcPSAR(List<OHLCV> data, double step = 0.02, double max = 0.2)
        {
            var sar = new List<double>(new double[data.Count]);
            if (data.Count < 2) return sar;
            bool bull = true; double af = step; double ep = data[0].High; double psarVal = data[0].Low;
            sar[0] = psarVal;
            for (int i = 1; i < data.Count; i++)
            {
                psarVal += af * (ep - psarVal);
                if (bull)
                {
                    if (data[i].Low < psarVal) { bull = false; psarVal = ep; af = step; ep = data[i].Low; }
                    else { if (data[i].High > ep) { ep = data[i].High; af = Math.Min(af + step, max); } psarVal = Math.Min(psarVal, data[Math.Max(0, i - 1)].Low); psarVal = Math.Min(psarVal, data[Math.Max(0, i - 2)].Low); }
                }
                else
                {
                    if (data[i].High > psarVal) { bull = true; psarVal = ep; af = step; ep = data[i].High; }
                    else { if (data[i].Low < ep) { ep = data[i].Low; af = Math.Min(af + step, max); } psarVal = Math.Max(psarVal, data[Math.Max(0, i - 1)].High); psarVal = Math.Max(psarVal, data[Math.Max(0, i - 2)].High); }
                }
                sar[i] = psarVal;
            }
            return sar;
        }

        // ── Ichimoku ─────────────────────────────────────────────────────────
        private static (List<double> tenkan, List<double> kijun, List<double> senkouA, List<double> senkouB, List<double> chikou)
        CalcIchimoku(List<OHLCV> data)
        {
            double Midpoint(int i, int p) { double lo = double.MaxValue, hi = double.MinValue; for (int j = Math.Max(0, i - p + 1); j <= i; j++) { if (data[j].Low < lo) lo = data[j].Low; if (data[j].High > hi) hi = data[j].High; } return (hi + lo) / 2.0; }
            var tenkan = new List<double>(new double[data.Count]);
            var kijun = new List<double>(new double[data.Count]);
            var sA = new List<double>(new double[data.Count]);
            var sB = new List<double>(new double[data.Count]);
            var chikou = new List<double>(new double[data.Count]);
            for (int i = 0; i < data.Count; i++)
            {
                tenkan[i] = i >= 8 ? Midpoint(i, 9) : 0;
                kijun[i] = i >= 25 ? Midpoint(i, 26) : 0;
                if (i >= 25) { sA[i] = (tenkan[i] + kijun[i]) / 2; }
                if (i >= 51) { sB[i] = Midpoint(i, 52); }
                if (i - 26 >= 0) chikou[i - 26] = data[i].Close;
            }
            return (tenkan, kijun, sA, sB, chikou);
        }

        // ── High/Low labels on chart ──────────────────────────────────────────
        private void DrawHighLowLabels(Graphics g, int ox, int chartW, int chartH, double hi, double lo, double range)
        {
            if (range <= 0) return;
            int hiY = 2;
            int loY = chartH - 14;
            var f = new Font("Segoe UI", 7f);
            // High label
            using var hbr = new SolidBrush(Color.FromArgb(180, 14, 16, 20));
            string hiStr = $"▲ {hi:N2}";
            string loStr = $"▼ {lo:N2}";
            int hiW = TextRenderer.MeasureText(hiStr, f).Width + 6;
            int loW = TextRenderer.MeasureText(loStr, f).Width + 6;
            g.FillRectangle(hbr, ox + 4, hiY, hiW, 14);
            TextRenderer.DrawText(g, hiStr, f, new Point(ox + 7, hiY + 1), CG);
            g.FillRectangle(hbr, ox + 4, loY, loW, 14);
            TextRenderer.DrawText(g, loStr, f, new Point(ox + 7, loY + 1), CR);
        }

        private void DrawIndicators(Graphics g, List<OHLCV> slice, int ox, int chartW, int chartH,
                                    double hi, double range, double cw2)
        {
            if (slice.Count < 2) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            PointF PriceToPoint(int i, double price) =>
                new((float)(ox + i * cw2 + cw2 / 2), (float)((hi - price) / range * chartH));

            void DrawLine(List<double> vals, Color clr, float thickness = 1.4f, DashStyle dash = DashStyle.Solid)
            {
                using var pen = new Pen(clr, thickness) { DashStyle = dash };
                PointF? prev = null;
                for (int i = 0; i < vals.Count; i++)
                {
                    if (vals[i] == 0) { prev = null; continue; }
                    var pt = PriceToPoint(i, vals[i]);
                    if (pt.Y < 0 || pt.Y > chartH) { prev = null; continue; }
                    if (prev.HasValue) g.DrawLine(pen, prev.Value, pt);
                    prev = pt;
                }
            }

            if (ShowEMA) { var ema = CalcEMA(slice, EMA_Period); DrawLine(ema, Color.FromArgb(255, 200, 50), 1.6f); }
            if (ShowSMA) { var sma = CalcSMA(slice, SMA_Period); DrawLine(sma, Color.FromArgb(100, 180, 255), 1.6f); }
            if (ShowVWAP) { var vwap = CalcVWAP(slice); DrawLine(vwap, Color.FromArgb(180, 80, 255), 1.8f, DashStyle.Dash); }
            if (ShowBB)
            {
                var (upper, mid, lower) = CalcBB(slice, BB_Period, BB_Mult);
                DrawLine(upper, Color.FromArgb(140, 120, 200, 255), 1.2f, DashStyle.Dot);
                DrawLine(mid, Color.FromArgb(200, 120, 200, 255), 1.0f, DashStyle.Dash);
                DrawLine(lower, Color.FromArgb(140, 120, 200, 255), 1.2f, DashStyle.Dot);
            }

            // RSI sub-panel (drawn in bottom 60px of chart area)
            if (ShowRSI)
            {
                var rsi = CalcRSI(slice);
                int subH = 55, subY = chartH - subH - 2;
                using var subBr = new SolidBrush(Color.FromArgb(200, 14, 16, 20));
                g.FillRectangle(subBr, ox, subY, chartW, subH);
                using var subPen = new Pen(Color.FromArgb(50, 80, 90, 105), 1);
                g.DrawLine(subPen, ox, subY, ox + chartW, subY);
                // 70/30 levels
                using var lvlP = new Pen(Color.FromArgb(60, 246, 70, 93), 1) { DashStyle = DashStyle.Dot };
                int y70 = subY + (int)(subH * 0.14), y30 = subY + (int)(subH * 0.71);
                g.DrawLine(lvlP, ox, y70, ox + chartW, y70);
                using var lvlP2 = new Pen(Color.FromArgb(60, 2, 192, 118), 1) { DashStyle = DashStyle.Dot };
                g.DrawLine(lvlP2, ox, y30, ox + chartW, y30);
                TextRenderer.DrawText(g, "RSI(14)", new Font("Segoe UI", 6.5f), new Point(ox + 4, subY + 2), Color.FromArgb(100, 110, 125));
                // Draw line
                using var rsiP = new Pen(Color.FromArgb(220, 200, 150), 1.3f);
                PointF? prev2 = null;
                for (int i = 0; i < rsi.Count; i++)
                {
                    if (rsi[i] == 0) { prev2 = null; continue; }
                    float px = (float)(ox + i * cw2 + cw2 / 2);
                    float py = subY + (float)(1 - rsi[i] / 100.0) * subH;
                    var pt = new PointF(px, py);
                    if (prev2.HasValue) g.DrawLine(rsiP, prev2.Value, pt);
                    prev2 = pt;
                }
            }

            // MACD sub-panel
            if (ShowMACD)
            {
                var (macdLine, signal, hist) = CalcMACD(slice);
                int subH = 55, subY = chartH - subH - (ShowRSI ? 62 : 2);
                using var subBr2 = new SolidBrush(Color.FromArgb(200, 14, 16, 20));
                g.FillRectangle(subBr2, ox, subY, chartW, subH);
                using var subPen2 = new Pen(Color.FromArgb(50, 80, 90, 105), 1);
                g.DrawLine(subPen2, ox, subY, ox + chartW, subY);
                TextRenderer.DrawText(g, "MACD(12,26,9)", new Font("Segoe UI", 6.5f), new Point(ox + 4, subY + 2), Color.FromArgb(100, 110, 125));

                double maxVal = 0;
                foreach (var v in hist) if (Math.Abs(v) > maxVal) maxVal = Math.Abs(v);
                if (maxVal == 0) maxVal = 1;

                for (int i = 0; i < hist.Count; i++)
                {
                    if (hist[i] == 0) continue;
                    float px = (float)(ox + i * cw2);
                    float py0 = subY + subH / 2f;
                    float barH = (float)(hist[i] / maxVal * (subH / 2f - 2));
                    var clr2 = hist[i] >= 0 ? Color.FromArgb(80, 2, 192, 118) : Color.FromArgb(80, 246, 70, 93);
                    using var hbr = new SolidBrush(clr2);
                    g.FillRectangle(hbr, px, py0 - barH, Math.Max(1, (float)cw2 - 1), Math.Abs(barH));
                }
                // MACD and signal lines
                using var mp = new Pen(Color.FromArgb(220, 100, 200, 255), 1.2f);
                using var sp2 = new Pen(Color.FromArgb(220, 255, 160, 60), 1.0f);
                PointF? pm = null, ps = null;
                for (int i = 0; i < macdLine.Count; i++)
                {
                    if (macdLine[i] == 0) { pm = null; ps = null; continue; }
                    float px = (float)(ox + i * cw2 + cw2 / 2);
                    float mY = subY + subH / 2f - (float)(macdLine[i] / maxVal * (subH / 2f - 2));
                    float sY = subY + subH / 2f - (float)(signal[i] / maxVal * (subH / 2f - 2));
                    var ptM = new PointF(px, mY); var ptS = new PointF(px, sY);
                    if (pm.HasValue) g.DrawLine(mp, pm.Value, ptM);
                    if (ps.HasValue) g.DrawLine(sp2, ps.Value, ptS);
                    pm = ptM; ps = ptS;
                }
            }

            // ── Stochastic sub-panel ──────────────────────────────────────────
            if (ShowStoch)
            {
                var (stK, stD) = CalcStoch(slice);
                int subH = 50, stackOffset = (ShowRSI ? 62 : 0) + (ShowMACD ? 62 : 0);
                int subY = chartH - subH - 2 - stackOffset;
                using var sBr = new SolidBrush(Color.FromArgb(200, 14, 16, 20));
                g.FillRectangle(sBr, ox, subY, chartW, subH);
                using var sPen = new Pen(Color.FromArgb(50, 80, 90, 105), 1);
                g.DrawLine(sPen, ox, subY, ox + chartW, subY);
                TextRenderer.DrawText(g, "Stoch(14,3)", new Font("Segoe UI", 6.5f), new Point(ox + 4, subY + 2), Color.FromArgb(100, 110, 125));
                // 80/20 levels
                using var lv80p = new Pen(Color.FromArgb(50, 246, 70, 93), 1) { DashStyle = DashStyle.Dot };
                using var lv20p = new Pen(Color.FromArgb(50, 2, 192, 118), 1) { DashStyle = DashStyle.Dot };
                int y80 = subY + (int)(subH * 0.2f), y20 = subY + (int)(subH * 0.8f);
                g.DrawLine(lv80p, ox, y80, ox + chartW, y80);
                g.DrawLine(lv20p, ox, y20, ox + chartW, y20);
                using var kPen = new Pen(Color.FromArgb(220, 0, 210, 255), 1.2f);
                using var dPen = new Pen(Color.FromArgb(200, 255, 120, 40), 1.0f);
                PointF? pk = null, pd2 = null;
                for (int i = 0; i < stK.Count; i++)
                {
                    if (stK[i] == 0 && stD[i] == 0) { pk = null; pd2 = null; continue; }
                    float px = (float)(ox + i * cw2 + cw2 / 2);
                    if (stK[i] != 0) { var pt = new PointF(px, subY + (float)(1.0 - stK[i] / 100.0) * subH); if (pk.HasValue) g.DrawLine(kPen, pk.Value, pt); pk = pt; }
                    if (stD[i] != 0) { var pt = new PointF(px, subY + (float)(1.0 - stD[i] / 100.0) * subH); if (pd2.HasValue) g.DrawLine(dPen, pd2.Value, pt); pd2 = pt; }
                }
            }

            // ── Williams %R sub-panel ──────────────────────────────────────────
            if (ShowWillR)
            {
                var wr = CalcWillR(slice);
                int subH = 50, stackOffset = (ShowRSI ? 62 : 0) + (ShowMACD ? 62 : 0) + (ShowStoch ? 57 : 0);
                int subY = chartH - subH - 2 - stackOffset;
                using var wBr = new SolidBrush(Color.FromArgb(200, 14, 16, 20));
                g.FillRectangle(wBr, ox, subY, chartW, subH);
                using var wPen = new Pen(Color.FromArgb(50, 80, 90, 105), 1);
                g.DrawLine(wPen, ox, subY, ox + chartW, subY);
                TextRenderer.DrawText(g, "Williams %R(14)", new Font("Segoe UI", 6.5f), new Point(ox + 4, subY + 2), Color.FromArgb(100, 110, 125));
                using var ob = new Pen(Color.FromArgb(50, 246, 70, 93), 1) { DashStyle = DashStyle.Dot };
                using var os = new Pen(Color.FromArgb(50, 2, 192, 118), 1) { DashStyle = DashStyle.Dot };
                g.DrawLine(ob, ox, subY + (int)(subH * 0.2), ox + chartW, subY + (int)(subH * 0.2));
                g.DrawLine(os, ox, subY + (int)(subH * 0.8), ox + chartW, subY + (int)(subH * 0.8));
                using var wrPen = new Pen(Color.FromArgb(220, 180, 80, 255), 1.3f);
                PointF? pw = null;
                for (int i = 0; i < wr.Count; i++)
                {
                    if (wr[i] == 0) { pw = null; continue; }
                    float px = (float)(ox + i * cw2 + cw2 / 2);
                    var pt = new PointF(px, subY + (float)((wr[i] + 100) / 100.0) * subH);
                    if (pw.HasValue) g.DrawLine(wrPen, pw.Value, pt); pw = pt;
                }
            }

            // ── ADX sub-panel ─────────────────────────────────────────────────
            if (ShowADX)
            {
                var adxVals = CalcADX(slice);
                int subH = 50, stackOffset = (ShowRSI ? 62 : 0) + (ShowMACD ? 62 : 0) + (ShowStoch ? 57 : 0) + (ShowWillR ? 57 : 0);
                int subY = chartH - subH - 2 - stackOffset;
                using var aBr = new SolidBrush(Color.FromArgb(200, 14, 16, 20));
                g.FillRectangle(aBr, ox, subY, chartW, subH);
                using var aPen = new Pen(Color.FromArgb(50, 80, 90, 105), 1);
                g.DrawLine(aPen, ox, subY, ox + chartW, subY);
                TextRenderer.DrawText(g, "ADX(14)", new Font("Segoe UI", 6.5f), new Point(ox + 4, subY + 2), Color.FromArgb(100, 110, 125));
                // 25 level
                using var adxLv = new Pen(Color.FromArgb(60, 240, 185, 11), 1) { DashStyle = DashStyle.Dot };
                g.DrawLine(adxLv, ox, subY + (int)(subH * 0.5), ox + chartW, subY + (int)(subH * 0.5));
                using var adxPen = new Pen(Color.FromArgb(220, 240, 185, 11), 1.3f);
                PointF? pa = null;
                for (int i = 0; i < adxVals.Count; i++)
                {
                    if (adxVals[i] == 0) { pa = null; continue; }
                    float px = (float)(ox + i * cw2 + cw2 / 2);
                    float py = subY + (float)(1.0 - Math.Min(adxVals[i], 100) / 100.0) * subH;
                    var pt = new PointF(px, py);
                    if (pa.HasValue) g.DrawLine(adxPen, pa.Value, pt); pa = pt;
                }
            }

            // ── Parabolic SAR (dots overlay on main chart) ────────────────────
            if (ShowPSAR)
            {
                var psar = CalcPSAR(slice);
                for (int i = 0; i < psar.Count; i++)
                {
                    if (psar[i] == 0) continue;
                    float px = (float)(ox + i * cw2 + cw2 / 2);
                    float py = (float)((hi - psar[i]) / range * chartH);
                    bool aboveCandle = psar[i] > slice[i].High;
                    var dotClr = aboveCandle ? CR : CG;
                    using var dotBr = new SolidBrush(dotClr);
                    g.FillEllipse(dotBr, px - 2, py - 2, 4, 4);
                }
            }

            // ── Ichimoku Cloud ────────────────────────────────────────────────
            if (ShowIchimoku)
            {
                var (tenkan, kijun, sA, sB, chikou) = CalcIchimoku(slice);
                PointF PriceToPointI(int i, double price) =>
                    new((float)(ox + i * cw2 + cw2 / 2), (float)((hi - price) / range * chartH));

                // Kumo (cloud) fill between senkouA and senkouB
                for (int i = 1; i < slice.Count; i++)
                {
                    if (sA[i] == 0 || sB[i] == 0) continue;
                    float x1 = (float)(ox + (i - 1) * cw2 + cw2 / 2), x2 = (float)(ox + i * cw2 + cw2 / 2);
                    float aY1 = (float)((hi - sA[i - 1]) / range * chartH), aY2 = (float)((hi - sA[i]) / range * chartH);
                    float bY1 = (float)((hi - sB[i - 1]) / range * chartH), bY2 = (float)((hi - sB[i]) / range * chartH);
                    bool bullKumo = sA[i] >= sB[i];
                    var kumoClr = Color.FromArgb(18, bullKumo ? 2 : 246, bullKumo ? 192 : 70, bullKumo ? 118 : 93);
                    using var kb = new SolidBrush(kumoClr);
                    g.FillPolygon(kb, new PointF[] { new(x1, aY1), new(x2, aY2), new(x2, bY2), new(x1, bY1) });
                }
                // Tenkan (red), Kijun (blue), senkouA (green), senkouB (red), chikou (purple)
                void IchLine(List<double> vals, Color clr, float thick = 1.2f, DashStyle ds = DashStyle.Solid)
                {
                    using var pen = new Pen(clr, thick) { DashStyle = ds };
                    PointF? prev = null;
                    for (int i = 0; i < vals.Count; i++)
                    {
                        if (vals[i] == 0) { prev = null; continue; }
                        var pt = PriceToPointI(i, vals[i]);
                        if (pt.Y < 0 || pt.Y > chartH) { prev = null; continue; }
                        if (prev.HasValue) g.DrawLine(pen, prev.Value, pt);
                        prev = pt;
                    }
                }
                IchLine(tenkan, Color.FromArgb(200, 255, 80, 80), 1.2f);
                IchLine(kijun, Color.FromArgb(200, 80, 120, 255), 1.5f);
                IchLine(sA, Color.FromArgb(160, 2, 192, 118), 1.0f, DashStyle.Dot);
                IchLine(sB, Color.FromArgb(160, 246, 70, 93), 1.0f, DashStyle.Dot);
                IchLine(chikou, Color.FromArgb(140, 180, 80, 255), 1.0f, DashStyle.Dash);
            }

            g.SmoothingMode = SmoothingMode.None;
        }
        private void DrawPriceAxis(Graphics g, int ox, int chartW, int chartH,
                                   double hi, double range, List<OHLCV> slice)
        {
            var f = new Font("Segoe UI", 7.5f);
            int axX = ox + chartW;
            using var axBr = new SolidBrush(Color.FromArgb(20, 23, 28));
            g.FillRectangle(axBr, axX, 0, LABEL_W, chartH);
            using var axPen = new Pen(CBDR);
            g.DrawLine(axPen, axX, 0, axX, chartH);
            for (int i = 0; i <= GRID_ROWS; i++)
            {
                double price = hi - (range * i / GRID_ROWS);
                int gy = (int)(chartH * i / (double)GRID_ROWS);
                TextRenderer.DrawText(g, $"{price:N0}", f,
                    new Rectangle(axX + 2, gy - 8, LABEL_W - 4, 16),
                    CTXT, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
            double last = slice[^1].Close;
            int py = (int)((hi - last) / range * chartH);
            bool rising = _chgPct >= 0;
            var priceClr = rising ? CG : CR;
            using var dashPen = new Pen(priceClr, 1) { DashStyle = DashStyle.Dash };
            g.DrawLine(dashPen, ox, py, axX, py);
            using var tagBr = new SolidBrush(priceClr);
            g.FillRectangle(tagBr, axX, py - 10, LABEL_W - 1, 20);
            TextRenderer.DrawText(g, $"{last:N0}", new Font("Segoe UI", 7.5f, FontStyle.Bold),
                new Rectangle(axX, py - 10, LABEL_W - 1, 20),
                Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // ── Time axis ─────────────────────────────────────────────────────────
        private void DrawTimeAxis(Graphics g, List<OHLCV> slice, int ox, int chartW,
                                  int chartH, int volH, double cw2)
        {
            if (slice.Count == 0) return;
            int axY = chartH + volH + 2;
            var f = new Font("Segoe UI", 7f);
            using var axPen = new Pen(CBDR);
            g.DrawLine(axPen, ox, axY, ox + chartW, axY);
            int step = Math.Max(1, (int)(100 / cw2));
            DateTime? prev = null;
            for (int i = 0; i < slice.Count; i += step)
            {
                int lx = ox + (int)(i * cw2 + cw2 / 2);
                var dt = slice[i].Time;
                string lbl = (prev == null || dt.Date != prev.Value.Date)
                           ? dt.ToString("MMM d") : dt.ToString("HH:mm");
                TextRenderer.DrawText(g, lbl, f, new Point(lx - 16, axY + 2), CTXT);
                using var tick = new Pen(CGRID);
                g.DrawLine(tick, lx, axY, lx, axY + 3);
                prev = dt;
            }
        }

        // ── Crosshair ─────────────────────────────────────────────────────────
        private void DrawCrosshair(Graphics g, int ox, int chartW, int chartH,
                                   int volH, double hi, double range, List<OHLCV> slice, double cw2)
        {
            int mx = _mouse.X, my = _mouse.Y;
            using var cp = new Pen(Color.FromArgb(100, 150, 160, 180), 1) { DashStyle = DashStyle.Dash };
            g.DrawLine(cp, ox, my, ox + chartW, my);
            g.DrawLine(cp, mx, 0, mx, chartH + volH);
            if (my >= 0 && my <= chartH)
            {
                double hoverPrice = hi - ((double)my / chartH * range);
                using var hpBr = new SolidBrush(Color.FromArgb(60, 70, 85));
                int axX = ox + chartW;
                g.FillRectangle(hpBr, axX, my - 10, LABEL_W - 1, 20);
                using var hpPen = new Pen(CBDR);
                g.DrawRectangle(hpPen, axX, my - 10, LABEL_W - 2, 20);
                TextRenderer.DrawText(g, $"{hoverPrice:N0}", new Font("Segoe UI", 7.5f),
                    new Rectangle(axX, my - 10, LABEL_W - 1, 20),
                    CTXT2, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            if (_hoverIdx >= 0 && _hoverIdx < slice.Count)
            {
                var c = slice[_hoverIdx];
                bool bull = c.Close >= c.Open;
                string tip = $"O {c.Open:N0}  H {c.High:N0}  L {c.Low:N0}  C {c.Close:N0}";
                int tw = TextRenderer.MeasureText(tip, new Font("Segoe UI", 7.5f)).Width + 12;
                int tx = Math.Min(mx + 12, ox + chartW - tw - 4);
                int ty = Math.Max(2, my - 22);
                using var tbBr = new SolidBrush(Color.FromArgb(220, 20, 23, 30));
                g.FillRectangle(tbBr, tx, ty, tw, 20);
                using var tbPen = new Pen(CBDR);
                g.DrawRectangle(tbPen, tx, ty, tw, 20);
                TextRenderer.DrawText(g, tip, new Font("Segoe UI", 7.5f),
                    new Rectangle(tx + 4, ty + 2, tw, 20), bull ? CG : CR);
            }
        }

        // ── OHLC tooltip ──────────────────────────────────────────────────────
        private void DrawOHLCTooltip(Graphics g, int ox, List<OHLCV> slice)
        {
            OHLCV c = _hoverIdx >= 0 && _hoverIdx < slice.Count ? slice[_hoverIdx] : slice[^1];
            bool bull = c.Close >= c.Open;
            var clr = bull ? CG : CR;
            var f = new Font("Segoe UI", 7.5f);
            var fb = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            int x = ox + 8, y = 6;
            TextRenderer.DrawText(g, "Trades", f, new Point(x, y), CTXT); y += 16;
            var pairs = new (string lbl, string val)[] { ("O", $"{c.Open:N0}"), ("H", $"{c.High:N0}"),
                                ("L", $"{c.Low:N0}"),  ("C", $"{c.Close:N0}") };
            foreach (var (lbl, val) in pairs)
            {
                TextRenderer.DrawText(g, lbl, f, new Point(x, y), CTXT);
                x += 14;
                TextRenderer.DrawText(g, val, fb, new Point(x, y), clr);
                x += TextRenderer.MeasureText(val, fb).Width + 8;
            }
        }

        // ── Left toolbar ──────────────────────────────────────────────────────
        private void DrawLeftToolbar(Graphics g)
        {
            int h = Height - BOTTOM_H;
            using var tbBr = new SolidBrush(Color.FromArgb(16, 19, 24));
            g.FillRectangle(tbBr, 0, 0, LEFT_W, h);
            using var tbPen = new Pen(CBDR);
            g.DrawLine(tbPen, LEFT_W - 1, 0, LEFT_W - 1, h);
            DrawToolIcon(g, 0, "grid", false);
            using var sep = new Pen(Color.FromArgb(45, 50, 62));
            g.DrawLine(sep, 6, 46, LEFT_W - 6, 46);
            int ty = 52;
            for (int i = 0; i < _tools.Length; i++)
            {
                bool active = _tools[i] == _activeTool;
                if (active)
                {
                    using var abr = new SolidBrush(Color.FromArgb(55, CGold.R, CGold.G, CGold.B));
                    g.FillRectangle(abr, 3, ty, LEFT_W - 6, 40);
                    using var accentBr = new SolidBrush(CGold);
                    g.FillRectangle(accentBr, 0, ty + 6, 3, 28);
                }
                DrawToolIcon(g, ty, _tools[i], active);
                ty += 44;
            }
            g.DrawLine(sep, 6, ty + 2, LEFT_W - 6, ty + 2);
            DrawToolIcon(g, ty + 8, "trash", false);
        }

        private void DrawToolIcon(Graphics g, int ty, string tool, bool active)
        {
            var clr = active ? CGold : CTXT2;
            var pen = new Pen(clr, 1.8f);
            var br = new SolidBrush(clr);
            int cx = LEFT_W / 2;
            int cy = ty + 20;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            switch (tool)
            {
                case "grid":
                    for (int row = 0; row < 2; row++)
                        for (int col = 0; col < 2; col++)
                        {
                            var r = new Rectangle(cx - 10 + col * 12, ty + 8 + row * 12, 9, 9);
                            using var gp2 = new Pen(CTXT, 1.2f);
                            g.DrawRectangle(gp2, r);
                        }
                    break;
                case "cursor":
                    var arrowPts = new Point[] {
                        new(cx-8,cy-10),new(cx-8,cy+4),new(cx-4,cy),
                        new(cx+2,cy+10),new(cx+4,cy+8),new(cx-2,cy-2),
                        new(cx+4,cy-2),new(cx-8,cy-10) };
                    g.DrawLines(pen, arrowPts);
                    break;
                case "crosshair":
                    g.DrawLine(pen, cx - 9, cy, cx + 9, cy);
                    g.DrawLine(pen, cx, cy - 9, cx, cy + 9);
                    g.DrawEllipse(pen, cx - 5, cy - 5, 10, 10);
                    break;
                case "trend":
                    g.DrawLine(pen, cx - 9, cy + 8, cx + 8, cy - 8);
                    g.DrawLine(pen, cx + 8, cy - 8, cx + 2, cy - 8);
                    g.DrawLine(pen, cx + 8, cy - 8, cx + 8, cy - 2);
                    break;
                case "fib":
                    g.DrawLine(pen, cx - 9, cy - 7, cx + 9, cy - 7);
                    g.DrawLine(pen, cx - 6, cy, cx + 6, cy);
                    g.DrawLine(pen, cx - 9, cy + 7, cx + 9, cy + 7);
                    using (var dimPen = new Pen(Color.FromArgb(active ? 200 : 60, clr), 1f))
                        g.DrawLine(dimPen, cx - 9, cy - 7, cx - 9, cy + 7);
                    break;
                case "hrule":
                    g.DrawLine(pen, cx - 10, cy, cx + 10, cy);
                    g.DrawLine(pen, cx - 10, cy - 4, cx - 10, cy + 4);
                    g.DrawLine(pen, cx + 10, cy - 4, cx + 10, cy + 4);
                    break;
                case "measure":
                    g.DrawLine(pen, cx - 9, cy, cx + 9, cy);
                    g.DrawLine(pen, cx - 9, cy, cx - 4, cy - 4);
                    g.DrawLine(pen, cx - 9, cy, cx - 4, cy + 4);
                    g.DrawLine(pen, cx + 9, cy, cx + 4, cy - 4);
                    g.DrawLine(pen, cx + 9, cy, cx + 4, cy + 4);
                    g.DrawLine(pen, cx - 9, cy - 5, cx - 9, cy + 5);
                    g.DrawLine(pen, cx + 9, cy - 5, cx + 9, cy + 5);
                    break;
                case "text":
                    using (var tf = new Font("Segoe UI", 12f, FontStyle.Bold))
                        TextRenderer.DrawText(g, "T", tf, new Rectangle(cx - 10, cy - 12, 20, 24), clr,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    break;
                case "shapes":
                    g.DrawEllipse(pen, cx - 8, cy - 8, 16, 16);
                    break;
                case "trash":
                    g.DrawLine(pen, cx - 7, cy - 7, cx + 7, cy - 7);
                    g.DrawLine(pen, cx - 2, cy - 7, cx - 2, cy - 10);
                    g.DrawLine(pen, cx + 2, cy - 7, cx + 2, cy - 10);
                    g.DrawLine(pen, cx - 2, cy - 10, cx + 2, cy - 10);
                    g.DrawRectangle(pen, cx - 6, cy - 6, 12, 13);
                    using (var dimP2 = new Pen(Color.FromArgb(100, clr.R, clr.G, clr.B), 1f))
                    {
                        g.DrawLine(dimP2, cx - 2, cy - 4, cx - 2, cy + 5);
                        g.DrawLine(dimP2, cx + 2, cy - 4, cx + 2, cy + 5);
                    }
                    break;
            }
            pen.Dispose(); br.Dispose();
            g.SmoothingMode = SmoothingMode.None;
        }

        // ── Bottom range bar ──────────────────────────────────────────────────
        private void DrawBottomBar(Graphics g)
        {
            int by = Height - BOTTOM_H;
            using var bbBr = new SolidBrush(Color.FromArgb(10, 12, 16));
            g.FillRectangle(bbBr, 0, by, Width, BOTTOM_H);
            using var bbPen = new Pen(CBDR);
            g.DrawLine(bbPen, 0, by, Width, by);
            var f = new Font("Segoe UI", 7.5f);
            int bx = LEFT_W + 4;
            foreach (var rb in _rangeBtns)
            {
                bool active = rb == _rangeBtn;
                int rw = TextRenderer.MeasureText(rb, f).Width + 10;
                if (active)
                {
                    using var abr = new SolidBrush(Color.FromArgb(35, CGold.R, CGold.G, CGold.B));
                    g.FillRectangle(abr, bx - 2, by + 4, rw, 16);
                }
                TextRenderer.DrawText(g, rb, f, new Point(bx, by + 6), active ? CGold : CTXT);
                bx += rw + 4;
            }
            string timeStr = DateTime.UtcNow.ToString("HH:mm:ss") + " UTC+1";
            TextRenderer.DrawText(g, timeStr, f, new Point(Width - 200, by + 6), CTXT);
            string[] rbtns = { "%", "log", "auto" };
            int rx = Width - 90;
            foreach (var rb in rbtns)
            {
                int rbw = TextRenderer.MeasureText(rb, f).Width + 8;
                using var rbbr = new SolidBrush(CBDR);
                g.FillRectangle(rbbr, rx, by + 4, rbw, 16);
                using var rbpen = new Pen(Color.FromArgb(50, 55, 65));
                g.DrawRectangle(rbpen, rx, by + 4, rbw, 16);
                TextRenderer.DrawText(g, rb, f, new Rectangle(rx, by + 4, rbw, 16), CTXT2,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                rx += rbw + 4;
            }
            // Zoom buttons
            int zbx = Width - LABEL_W - 56;
            using var zbp = new Pen(CBDR);
            g.DrawRectangle(zbp, zbx, by + 4, 22, 16);
            TextRenderer.DrawText(g, "−", new Font("Segoe UI", 9f), new Rectangle(zbx, by + 2, 22, 18), CTXT2, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            g.DrawRectangle(zbp, zbx + 26, by + 4, 22, 16);
            TextRenderer.DrawText(g, "+", new Font("Segoe UI", 9f), new Rectangle(zbx + 26, by + 2, 22, 18), CTXT2, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    //  Main Form
    // ════════════════════════════════════════════════════════════════════════
    public partial class TradingForm : Form
    {
        static readonly Color BG = Color.FromArgb(14, 16, 20);
        static readonly Color BG2 = Color.FromArgb(20, 23, 28);
        static readonly Color BG3 = Color.FromArgb(26, 29, 36);
        static readonly Color Border = Color.FromArgb(38, 42, 52);
        static readonly Color TMain = Color.FromArgb(220, 220, 220);
        static readonly Color TDim = Color.FromArgb(100, 110, 125);
        static readonly Color Green = Color.FromArgb(2, 192, 118);
        static readonly Color Red = Color.FromArgb(246, 70, 93);
        static readonly Color Gold = Color.FromArgb(240, 185, 11);

        const string ApiKey = "SOSO-ed94a4382d4f4f54af0c864ed8a276ee";
        const string Base = "https://openapi.sosovalue.com/openapi/v1";
        const string BTC_ID = "1673723677362319866";
        const string ETH_ID = "1673723677362319867";
        const string SOL_ID = "1687882983498022913";
        const string SOSO_ID = "1787823694536056832";
        static readonly HttpClient Http = new HttpClient();

        // ── Live data ─────────────────────────────────────────────────────────
        private double _price = 0;
        private double _chg24h = 0;
        // Per-symbol live price map so positions always show the correct mark price
        private readonly Dictionary<string, double> _symbolPrices = new(StringComparer.OrdinalIgnoreCase);
        private double _high24h = 0;
        private double _low24h = 0;
        private double _vol24h = 0;
        private List<OHLCV> _candles = new();

        private (string sym, double price, double chg)[] _tickerData = new[]
        {
            ("BTC/USDC",0.0,0.0),("ETH/USDC",0.0,0.0),("SOSO/USDC",0.0,0.0),
            ("SOL/USDC",0.0,0.0),("MAG7si/USDC",0.0,0.0),("XAUT/USDC",0.0,0.0)
        };

        // Paper trading wallet — $10,000 USDC starting balance
        private double _usdcBalance = 10000.0;
        private double _btcBalance = 0.0;

        // ── Market intelligence data ───────────────────────────────────────────
        private (string sym, double chg, double price)[] _topGainers = Array.Empty<(string, double, double)>();
        private (string sym, double chg, double price)[] _topLosers = Array.Empty<(string, double, double)>();
        private (string sym, double spike)[] _spikes = Array.Empty<(string, double)>();
        private (DateTime time, string side, double price, double qty)[] _recentTrades =
            Array.Empty<(DateTime, string, double, double)>();

        // ── UI state ──────────────────────────────────────────────────────────
        private string _chartTab = "Chart";
        private string _bottomTab = "Balances";
        private string _bookTab = "Order Book";
        private string _timeframe = "1h";
        private string _marketIntelTab = "Gainers";

        // ── Order book ────────────────────────────────────────────────────────
        private (double price, double amt, double total)[] _asks = Array.Empty<(double, double, double)>();
        private (double price, double amt, double total)[] _bids = Array.Empty<(double, double, double)>();
        private Random _rng = new();

        // ── Panel refs ────────────────────────────────────────────────────────
        private Panel pnlTickerBar = null;
        private Panel pnlHeader = null;
        private Panel pnlChartTabs = null;
        private Panel pnlTimebar = null;
        private CandleChartPanel pnlChart = null;
        private List<(string tool, Point a, Point b)> _pendingDrawings = null; // drawings loaded before pnlChart exists
        private Panel pnlOrderBook = null;
        private Panel pnlBotTabs = null;
        private Panel pnlBalTable = null;
        private Panel pnlMarketIntel = null;
        private System.Windows.Forms.Timer _refreshTimer = new();
        private System.Windows.Forms.Timer _uiTimer = new(); // fast UI-only refresh (no data fetch)
        private System.Windows.Forms.Timer _priceTimer = new(); // 5s live price update for positions

        // ── Execution Dashboard panels ────────────────────────────────────────
        private Panel pnlTabTrade = null;
        private Panel pnlTabHistory = null;
        private Panel pnlTabAnalysis = null;

        // ── Embedded content panels (left tabs) ───────────────────────────────
        private Panel _pnlEmbeddedMarket = null;      // Market → SoSoValue News tab
        private Panel _pnlEmbeddedSignals = null;     // Signals → SoSoValue AI Signals tab
        private Panel _pnlEmbeddedDashboard = null;   // Dashboard → OnyxCryptoDashboard
        private Panel _pnlEmbeddedEducation = null;   // Education → AIEducatorPanel

        // ── Paper trading state ───────────────────────────────────────────────
        private string _orderType = "Limit";   // Limit | Market | Stop-Limit
        private string _orderSide = "Buy";     // Buy | Sell
        private int _leverage = 1;
        private TextBox? _tbPrice, _tbQty, _tbTp, _tbSl;
        private Panel? _pnlTradeEntry;
        private Panel? _pnlPositions;       // open positions panel (fast-refresh target)
        private Panel? _pnlSummaryPanel;    // order summary (fast-refresh target)
        private Panel? _pnlAvailBar;        // available balance bar (fast-refresh target)
        private bool _tbPriceManuallyEdited = false;

        // Open positions & trade log
        private readonly List<OpenPosition> _openPositions = new();
        private readonly List<ClosedTrade> _tradeHistory = new();
        private double _startingBalance = 10000.0;

        private Panel pnlCoinList = null;
        private Panel pnlCoinTable = null;
        private Panel pnlTradeView = null;
        private Panel? pnlCoinColHdr = null;
        private Panel? pnlCoinListHdr = null;
        private string _selectedCoin = "BTC";
        private string _selectedCoinId = "1673723677362319866";

        // Coin list data
        private List<TradeCoinRow> _coins = new();
        private List<TradeCoinRow> _filteredCoins = new();
        private int _coinScrollOffset = 0;
        private string _coinSearch = "";
        private System.Windows.Forms.Timer _coinScrollTimer = new();
        private int _coinListHoverIdx = -1;

        // ── ZEAL AI (shared across positions / history / analysis) ────────────
        private readonly AIEducator _zealAi = new AIEducator();
        private string _positionAiResult = "";          // last AI verdict for open positions
        private bool _positionAiLoading = false;
        private string _historyAiResult = "";           // last AI feedback for history tab
        private bool _historyAiLoading = false;
        private string _analysisAiResult = "";          // last AI feedback for analysis tab
        private bool _analysisAiLoading = false;

        // Market page filter tabs
        private string _marketTab = "All";
        private readonly string[] _marketTabs =
            { "All", "Gainers", "Losers", "Top Volume", "New Highs", "New Lows", "Watchlist" };

        // Sidebar hover
        private int _sidebarGainerHov = -1;
        private int _sidebarLoserHov = -1;
        private int _sidebarVolHov = -1;

        // Watchlist (symbols)
        private readonly HashSet<string> _watchlist = new(StringComparer.OrdinalIgnoreCase);

        // Market overview stats (seeded/updated alongside coins)
        private double _totalMarketCap = 0;
        private double _btcDominance = 0;
        private double _ethDominance = 0;
        private int _advancers = 0;
        private int _decliners = 0;
        private int _fearGreedIndex = 42; // seeded

        // Inline coin-switcher overlay (shown on header click)
        private Panel? _switcherOverlay = null;
        private bool _switcherVisible = false;
        private string _switcherSearch = "";
        private List<TradeCoinRow> _switcherFiltered = new();
        private int _switcherScroll = 0;

        public TradingForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            Http.DefaultRequestHeaders.Add("x-soso-api-key", ApiKey);
            BuildUI();
            LoadPersistedData();  // restore trade history and balance from disk
            _ = LoadInitialDataAsync();
            _ = FetchRestoredPositionPricesAsync(); // immediately fetch prices for restored positions
            StartRefreshTimer();
            // Save when the control handle is destroyed (fires reliably even for embedded forms)
            this.HandleDestroyed += (s, e) => SavePersistedData();
            // Also keep FormClosing for standalone/testing scenarios
            FormClosing += (s, e) => SavePersistedData();
        }

        // Immediately fetches live prices for all positions restored from disk
        // so PnL shows correct values right away instead of waiting 5s for timer
        private async Task FetchRestoredPositionPricesAsync()
        {
            if (_openPositions.Count == 0) return;
            var symbols = _openPositions.Select(p => p.Symbol).Distinct().ToList();
            foreach (var sym in symbols)
            {
                if (CgId.TryGetValue(sym, out var cgId))
                    await LoadMarketSnapshotForCoin("", sym);
            }
            if (InvokeRequired) Invoke(() => { _pnlPositions?.Invalidate(); _pnlSummaryPanel?.Invalidate(); });
            else { _pnlPositions?.Invalidate(); _pnlSummaryPanel?.Invalidate(); }
        }

        // ════════════════════════════════════════════════════════════════════
        //  Data loading
        // ════════════════════════════════════════════════════════════════════
        private async Task LoadInitialDataAsync()
        {
            await Task.WhenAll(
                LoadMarketSnapshotAsync(),
                LoadKlinesAsync(_timeframe),
                LoadTickerBarAsync()
            );
            GenerateOrderBook();
            SeedMarketIntelligence();
            SeedRecentTrades();
            if (InvokeRequired) Invoke(RefreshDataPanels);
            else RefreshDataPanels();
        }

        private async Task LoadMarketSnapshotAsync()
        {
            await LoadMarketSnapshotForCoin(BTC_ID, "BTC");
        }

        private async Task LoadKlinesAsync(string tf)
        {
            await LoadKlinesForCoin(BTC_ID, "BTC", tf);
        }

        private void SeedFallbackCandles()
        {
            double p = _price > 0 ? _price : 100;
            double swing = p * 0.015; // 1.5% swing relative to price
            var now = DateTime.UtcNow;
            _candles.Clear();
            for (int i = 90; i >= 0; i--)
            {
                double o = p;
                double h = o + _rng.NextDouble() * swing;
                double ll = o - _rng.NextDouble() * swing;
                double c = ll + _rng.NextDouble() * (h - ll);
                _candles.Add(new OHLCV(now.AddDays(-i), o, h, ll, c, 0.05 + _rng.NextDouble() * 0.4));
                p = c;
            }
        }

        // ── CoinGecko symbol → id map ─────────────────────────────────────────
        private static readonly Dictionary<string, string> CgId = new(StringComparer.OrdinalIgnoreCase)
        {
            {"BTC","bitcoin"},{"ETH","ethereum"},{"USDT","tether"},{"BNB","binancecoin"},
            {"USDC","usd-coin"},{"XRP","ripple"},{"SOL","solana"},{"DOGE","dogecoin"},
            {"ADA","cardano"},{"AVAX","avalanche-2"},{"LINK","chainlink"},{"DOT","polkadot"},
            {"MATIC","matic-network"},{"SHIB","shiba-inu"},{"TRX","tron"},{"LTC","litecoin"},
            {"UNI","uniswap"},{"ATOM","cosmos"},{"XLM","stellar"},{"ICP","internet-computer"},
            {"NEAR","near"},{"ETC","ethereum-classic"},{"FIL","filecoin"},{"HBAR","hedera-hashgraph"},
            {"APT","aptos"},{"ARB","arbitrum"},{"OP","optimism"},{"MKR","maker"},{"VET","vechain"},
            {"ALGO","algorand"},{"FTM","fantom"},{"SAND","the-sandbox"},{"MANA","decentraland"},
            {"AAVE","aave"},{"GRT","the-graph"},{"THETA","theta-token"},{"EOS","eos"},
            {"XTZ","tezos"},{"CAKE","pancakeswap-token"},{"AXS","axie-infinity"},{"CHZ","chiliz"},
            {"FLOW","flow"},{"EGLD","elrond-erd-2"},{"ZEC","zcash"},{"XMR","monero"},
            {"CRO","crypto-com-chain"},{"FTT","ftx-token"},{"LDO","lido-dao"},{"IMX","immutable-x"},
            {"PEPE","pepe"},{"WIF","dogwifcoin"},{"BONK","bonk"},{"JTO","jito-governance-token"},
            {"SEI","sei-network"},{"SUI","sui"},{"TIA","celestia"},{"PYTH","pyth-network"},
            {"JUP","jupiter-exchange-solana"},{"RNDR","render-token"},{"INJ","injective-protocol"},
            {"SOSO","sosovalue"},
        };

        private static readonly HttpClient CgHttp = new HttpClient();

        private async Task LoadMarketSnapshotForCoin(string coinId, string symbol)
        {
            // Determine if this fetch is for the currently selected (primary) coin.
            // Background fetches (for open positions on other coins) must NOT overwrite
            // the global _price / _chg24h / _high24h / _low24h / _vol24h fields.
            bool isPrimary = string.Equals(symbol, _selectedCoin, StringComparison.OrdinalIgnoreCase);

            // Try SoSoValue first (has real ID)
            if (!string.IsNullOrEmpty(coinId))
            {
                try
                {
                    var json = await Http.GetStringAsync($"{Base}/currencies/{coinId}/market-snapshot");
                    using var doc = JsonDocument.Parse(json);
                    var data = doc.RootElement.GetProperty("data");
                    double fetchedPrice = data.GetProperty("price").GetDouble();
                    _symbolPrices[symbol] = fetchedPrice;   // always update per-symbol map
                    if (isPrimary)
                    {
                        _price = fetchedPrice;
                        _chg24h = data.GetProperty("change_pct_24h").GetDouble();
                        _high24h = data.GetProperty("high_24h").GetDouble();
                        _low24h = data.GetProperty("low_24h").GetDouble();
                        _vol24h = data.GetProperty("turnover_24h").GetDouble();
                    }
                    return;
                }
                catch { }
            }
            // CoinGecko fallback
            if (!CgId.TryGetValue(symbol, out var cgid)) return;
            try
            {
                var json = await CgHttp.GetStringAsync(
                    $"https://api.coingecko.com/api/v3/coins/{cgid}?localization=false&tickers=false&market_data=true&community_data=false&developer_data=false");
                using var doc = JsonDocument.Parse(json);
                var md = doc.RootElement.GetProperty("market_data");
                double fetchedPrice = md.GetProperty("current_price").GetProperty("usd").GetDouble();
                _symbolPrices[symbol] = fetchedPrice;   // always update per-symbol map
                if (isPrimary)
                {
                    _price = fetchedPrice;
                    _chg24h = md.GetProperty("price_change_percentage_24h").GetDouble();
                    _high24h = md.GetProperty("high_24h").GetProperty("usd").GetDouble();
                    _low24h = md.GetProperty("low_24h").GetProperty("usd").GetDouble();
                    _vol24h = md.GetProperty("total_volume").GetProperty("usd").GetDouble();
                }
            }
            catch { }
        }

        private async Task LoadKlinesForCoin(string coinId, string symbol, string tf)
        {
            // Try SoSoValue first
            if (!string.IsNullOrEmpty(coinId))
            {
                try
                {
                    string interval = tf switch
                    {
                        "1m" => "1m",
                        "5m" => "5m",
                        "15m" => "15m",
                        "30m" => "30m",
                        "1h" => "1h",
                        "4h" => "4h",
                        "1D" => "1d",
                        "1W" => "1w",
                        "1M" => "1w",   // monthly view — weekly candles over 6 months
                        "3M" => "1d",   // 3-month view — daily candles
                        "6M" => "1d",   // 6-month view — daily candles
                        "1Y" => "1w",   // 1-year view — weekly candles
                        _ => "1h"
                    };
                    int days = tf switch
                    {
                        "1m" => 1,
                        "5m" => 2,
                        "15m" => 3,
                        "30m" => 5,
                        "1h" => 7,
                        "4h" => 30,
                        "1D" => 90,
                        "1W" => 365,
                        "1M" => 180,
                        "3M" => 90,
                        "6M" => 180,
                        "1Y" => 365,
                        _ => 7
                    };
                    long end = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                    long start = end - (long)days * 24 * 3600 * 1000;
                    var json = await Http.GetStringAsync(
                        $"{Base}/currencies/{coinId}/klines?interval={interval}&start_time={start}&end_time={end}&limit=200");
                    using var doc = JsonDocument.Parse(json);
                    var arr = doc.RootElement.GetProperty("data");
                    var list = new List<OHLCV>();
                    foreach (var el in arr.EnumerateArray())
                    {
                        long ts = el.GetProperty("timestamp").GetInt64();
                        list.Add(new OHLCV(
                            DateTimeOffset.FromUnixTimeMilliseconds(ts).UtcDateTime,
                            el.GetProperty("open").GetDouble(),
                            el.GetProperty("high").GetDouble(),
                            el.GetProperty("low").GetDouble(),
                            el.GetProperty("close").GetDouble(),
                            el.GetProperty("volume").GetDouble()));
                    }
                    if (list.Count > 0) { _candles = list; return; }
                }
                catch { }
            }

            // CoinGecko fallback — use /ohlc endpoint (free, no key needed)
            if (!CgId.TryGetValue(symbol, out var cgid)) { SeedFallbackCandles(); return; }
            try
            {
                // CoinGecko ohlc days: 1,7,14,30,90,180,365
                int cgDays = tf switch
                {
                    "1m" or "5m" => 1,
                    "15m" or "30m" => 1,
                    "1h" => 7,
                    "4h" => 14,
                    "1D" => 90,
                    "1W" => 365,
                    "1M" => 180,
                    "3M" => 90,
                    "6M" => 180,
                    "1Y" => 365,
                    _ => 7
                };
                var json = await CgHttp.GetStringAsync(
                    $"https://api.coingecko.com/api/v3/coins/{cgid}/ohlc?vs_currency=usd&days={cgDays}");
                using var doc = JsonDocument.Parse(json);
                var list = new List<OHLCV>();
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    var arr2 = el.EnumerateArray().ToArray();
                    if (arr2.Length < 5) continue;
                    long ts = arr2[0].GetInt64();
                    list.Add(new OHLCV(
                        DateTimeOffset.FromUnixTimeMilliseconds(ts).UtcDateTime,
                        arr2[1].GetDouble(), arr2[2].GetDouble(),
                        arr2[3].GetDouble(), arr2[4].GetDouble(), 0));
                }
                if (list.Count > 0) { _candles = list; return; }
            }
            catch { }

            SeedFallbackCandles();
        }

        private async Task LoadTickerBarAsync()
        {
            try
            {
                string[] ids = { BTC_ID, ETH_ID, SOSO_ID, SOL_ID };
                string[] syms = { "BTC/USDC", "ETH/USDC", "SOSO/USDC", "SOL/USDC", "MAG7si/USDC", "XAUT/USDC" };
                var results = new (string sym, double price, double chg)[_tickerData.Length];
                for (int i = 0; i < ids.Length && i < syms.Length; i++)
                {
                    try
                    {
                        var json = await Http.GetStringAsync($"{Base}/currencies/{ids[i]}/market-snapshot");
                        using var doc = JsonDocument.Parse(json);
                        var d = doc.RootElement.GetProperty("data");
                        double p = d.GetProperty("price").GetDouble();
                        double c = d.GetProperty("change_pct_24h").GetDouble();
                        results[i] = (syms[i], p, c);
                    }
                    catch { results[i] = (syms[i], _tickerData[i].price, _tickerData[i].chg); }
                }
                results[4] = ("MAG7si/USDC", 0, results[0].chg * 0.8);
                results[5] = ("XAUT/USDC", 0, -2.92);
                _tickerData = results;
                // Keep per-symbol price map in sync with ticker bar data
                foreach (var (sym, pr, _) in results)
                    if (pr > 0) _symbolPrices[sym.Replace("/USDC", "").Trim()] = pr;
            }
            catch { }
        }

        // ── Market intelligence (seeded from real ticker data) ────────────────
        private void SeedMarketIntelligence()
        {
            // Use live coin list if available
            if (_coins.Count > 0)
            {
                _totalMarketCap = _coins.Sum(c => c.MarketCap);
                double btcMc = _coins.FirstOrDefault(c => c.Symbol == "BTC")?.MarketCap ?? 0;
                double ethMc = _coins.FirstOrDefault(c => c.Symbol == "ETH")?.MarketCap ?? 0;
                _btcDominance = _totalMarketCap > 0 ? btcMc / _totalMarketCap * 100 : 0;
                _ethDominance = _totalMarketCap > 0 ? ethMc / _totalMarketCap * 100 : 0;
                _advancers = _coins.Count(c => c.Chg24h > 0);
                _decliners = _coins.Count(c => c.Chg24h < 0);
                // Fear & Greed: approximate from advancer ratio + avg change
                double advRatio = _coins.Count > 0 ? (double)_advancers / _coins.Count : 0.5;
                double avgChg = _coins.Count > 0 ? _coins.Average(c => c.Chg24h) : 0;
                double fgRaw = (advRatio * 60) + (Math.Clamp(avgChg, -10, 10) * 2) + 20;
                _fearGreedIndex = (int)Math.Clamp(fgRaw, 0, 100);
            }

            var allAssets = new List<(string sym, double chg, double price)>();
            foreach (var t in _tickerData)
                if (t.price > 0) allAssets.Add((t.sym.Split('/')[0], t.chg, t.price));

            // Augment with simulated alts
            var fakeAlts = new[] {
                ("AVAX",12.4,38.2),("LINK",8.7,14.8),("ADA",6.2,0.54),
                ("DOGE",5.1,0.12),("XRP",3.8,0.58),("DOT",2.1,7.2),
                ("MATIC",-4.3,0.88),("ATOM",-6.1,8.4),("FTM",-8.2,0.41),
                ("NEAR",-9.7,5.2),("SAND",-11.3,0.38),("MANA",-3.6,0.29)
            };
            foreach (var (s, c, p) in fakeAlts) allAssets.Add((s, c, p));

            var sorted = allAssets.OrderByDescending(x => x.chg).ToList();
            _topGainers = sorted.Where(x => x.chg > 0).Take(5).ToArray();
            _topLosers = sorted.Where(x => x.chg < 0).OrderBy(x => x.chg).Take(5).ToArray();

            // Spikes = unusual volume moves (simulated)
            _spikes = new[] {
                ("AVAX", 142.0), ("LINK", 98.0), ("ADA", 67.0),
                ("BTC",  54.0),  ("SOL",  41.0)
            };
        }

        private void SeedRecentTrades()
        {
            var trades = new List<(DateTime, string, double, double)>();
            var now = DateTime.UtcNow;
            double baseP = _price > 0 ? _price : 61800;
            for (int i = 0; i < 30; i++)
            {
                double p = baseP + (_rng.NextDouble() - 0.5) * 40;
                double qty = Math.Round(0.001 + _rng.NextDouble() * 0.05, 4);
                string side = _rng.NextDouble() > 0.5 ? "Buy" : "Sell";
                trades.Add((now.AddSeconds(-i * 12), side, p, qty));
            }
            _recentTrades = trades.ToArray();
        }

        private void GenerateOrderBook()
        {
            if (_price <= 0) return;
            var asks = new List<(double, double, double)>();
            var bids = new List<(double, double, double)>();
            double cumAsk = 0, cumBid = 0;
            for (int i = 0; i < 18; i++)
            {
                double ap = Math.Round(_price + (i + 1) * 1 + _rng.NextDouble() * 0.5, 0);
                double aa = Math.Round(0.10 + _rng.NextDouble() * 0.20, 5);
                cumAsk += aa;
                asks.Add((ap, aa, Math.Round(cumAsk, 5)));
            }
            asks.Reverse();
            for (int i = 0; i < 18; i++)
            {
                double bp = Math.Round(_price - i * 1 - _rng.NextDouble() * 0.5, 0);
                double ba = Math.Round(0.10 + _rng.NextDouble() * 0.20, 5);
                cumBid += ba;
                bids.Add((bp, ba, Math.Round(cumBid, 5)));
            }
            _asks = asks.ToArray();
            _bids = bids.ToArray();
        }

        private void StartRefreshTimer()
        {
            // ── Slow timer: fetch live data every 30s ─────────────────────────
            _refreshTimer.Interval = 30000;
            _refreshTimer.Tick += async (s, e) =>
            {
                try
                {
                    await LoadMarketSnapshotForCoin(_selectedCoinId, _selectedCoin);
                    await LoadKlinesForCoin(_selectedCoinId, _selectedCoin, _timeframe);
                    // Refresh price for every coin that has an open position
                    foreach (var sym in _openPositions.Select(p => p.Symbol).Distinct()
                                 .Where(s => !string.Equals(s, _selectedCoin, StringComparison.OrdinalIgnoreCase)))
                    {
                        string bgCoinId = CgId.TryGetValue(sym, out var cgSym) ? cgSym : "";
                        await LoadMarketSnapshotForCoin(bgCoinId, sym);
                    }
                    await LoadTickerBarAsync();
                    GenerateOrderBook();
                    SeedMarketIntelligence();
                    SeedRecentTrades();
                    if (InvokeRequired) Invoke(RefreshDataPanels);
                    else RefreshDataPanels();
                }
                catch { /* never let a network error kill the refresh timer */ }
            };
            _refreshTimer.Start();

            // ── FAST 5s price timer: updates mark price for open positions ───
            _priceTimer.Interval = 5000;
            _priceTimer.Tick += async (s, e) =>
            {
                try
                {
                    // Always refresh the currently viewed coin
                    await LoadMarketSnapshotForCoin(_selectedCoinId, _selectedCoin);

                    // Also refresh price for any open position on a different coin
                    foreach (var sym in _openPositions.Select(p => p.Symbol).Distinct()
                                 .Where(s2 => !string.Equals(s2, _selectedCoin, StringComparison.OrdinalIgnoreCase)))
                    {
                        // Pass the real CoinGecko ID so SoSoValue / CoinGecko fallback both work
                        string bgCoinId = CgId.TryGetValue(sym, out var cgId2) ? cgId2 : "";
                        await LoadMarketSnapshotForCoin(bgCoinId, sym);
                    }
                }
                catch { /* never let a network error kill the timer */ }

                // Update UI on main thread
                try
                {
                    if (InvokeRequired) Invoke(() =>
                    {
                        pnlHeader?.Invalidate();
                        _pnlPositions?.Invalidate();
                        _pnlAvailBar?.Invalidate();
                        _pnlSummaryPanel?.Invalidate();
                        pnlChart?.SetLivePrice(_price, _chg24h);
                    });
                    else
                    {
                        pnlHeader?.Invalidate();
                        _pnlPositions?.Invalidate();
                        _pnlAvailBar?.Invalidate();
                        _pnlSummaryPanel?.Invalidate();
                        pnlChart?.SetLivePrice(_price, _chg24h);
                    }
                }
                catch { }
            };
            _priceTimer.Start();

            // ── DISABLED: Constant timer was causing constant redraws and shaking ─
            // Instead invalidate only when UpdateLivePrice() is called with actual price change
            // _uiTimer.Interval = 1000;
            // _uiTimer.Tick += (s, e) => { pnlHeader?.Invalidate(); ... };
            // Fast 1s timer: refreshes open position P&L display (no network calls)
            _uiTimer.Interval = 1000;
            int _autoSaveTick = 0;
            _uiTimer.Tick += (s, e) =>
            {
                // Sync _price from symbolPrices so positions always see fresh mark price
                if (_symbolPrices.TryGetValue(_selectedCoin, out double latestPx) && latestPx > 0)
                    _price = latestPx;

                // Auto-save every 60 seconds so trades are never lost on crash
                _autoSaveTick++;
                if (_autoSaveTick >= 60) { _autoSaveTick = 0; SavePersistedData(); }

                _pnlPositions?.Invalidate();
                _pnlAvailBar?.Invalidate();
                _pnlSummaryPanel?.Invalidate();
                CheckTpSlTriggers();
            };
            _uiTimer.Start();
        }

        // Refreshes only data-driven panels (called after data loads)
        private void RefreshDataPanels()
        {
            if (InvokeRequired) { Invoke(RefreshDataPanels); return; }
            pnlOrderBook?.Invalidate();
            pnlMarketIntel?.Invalidate();
            pnlBalTable?.Invalidate();
            pnlChart?.UpdateCandles(_candles);
            pnlChart?.SetLivePrice(_price, _chg24h);
            RefreshTradeEntry();
            _pnlPositions?.Invalidate();   // live P&L on every data tick
            pnlHeader?.Invalidate();        // live price header
            pnlTickerBar?.Invalidate();     // ticker strip
            _pnlAvailBar?.Invalidate();     // available balance bar
            if (_chartTab == "History") pnlTabHistory?.Invalidate();
            if (_chartTab == "Analysis") pnlTabAnalysis?.Invalidate();
        }

        // ════════════════════════════════════════════════════════════════════
        //  UI Build
        // ════════════════════════════════════════════════════════════════════
        private void BuildUI()
        {
            Text = "CryptoTrader – BTC/USDC";
            BackColor = BG;
            ForeColor = TMain;
            Size = new Size(1480, 860);
            MinimumSize = new Size(1280, 740);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 8.5f);

            // ── Ticker bar (always visible at top) ───────────────────────────
            BuildTickerBar();

            // ── Two full views: coin list and trade chart ────────────────────
            pnlCoinList = BuildCoinListView();
            pnlTradeView = BuildTradeView();

            Controls.Add(pnlTradeView);
            Controls.Add(pnlCoinList);

            pnlCoinList.BringToFront();
            pnlTradeView.BringToFront();

            ShowCoinList();
        }

        private void ShowCoinList()
        {
            HideCoinSwitcher();
            pnlCoinList.Dock = DockStyle.Fill;
            pnlCoinList.Visible = true;
            pnlTradeView.Visible = false;
            Text = "CryptoTrader – Markets";
            SavePersistedData();  // persist positions/balance whenever navigating away
            _ = LoadCoinsAsync();
        }

        private void ShowTradeView(string coin, string coinId, double knownPrice = 0, double knownChg = 0)
        {
            HideCoinSwitcher();
            _selectedCoin = coin;
            _selectedCoinId = coinId;
            // Pre-seed with known coin list data so header shows correct price immediately
            _price = knownPrice; _chg24h = knownChg; _high24h = 0; _low24h = 0; _vol24h = 0;
            if (knownPrice > 0) _symbolPrices[coin] = knownPrice;
            _candles.Clear();
            _tbPriceManuallyEdited = false; // reset so price auto-fills for new coin
            pnlTradeView.Visible = true;
            pnlCoinList.Visible = false;
            Text = $"CryptoTrader – {coin}/USDC";
            _timeframe = "1h";
            pnlHeader?.Invalidate();
            pnlChart?.UpdateCandles(_candles);
            // Populate price field immediately with known price
            if (_tbPrice != null && knownPrice > 0 && _orderType != "Market")
                _tbPrice.Text = knownPrice.ToString("F2");
            _ = Task.Run(async () =>
            {
                await LoadMarketSnapshotForCoin(coinId, coin);
                await LoadKlinesForCoin(coinId, coin, _timeframe);
                GenerateOrderBook();
                Invoke(RefreshDataPanels);
            });
        }

        // ── Coin list view ────────────────────────────────────────────────────
        private Panel BuildCoinListView()
        {
            var pnl = new TradeBufferedPanel { BackColor = BG, Dock = DockStyle.Fill };

            // ── Top header bar ────────────────────────────────────────────────
            var hdr = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 52, BackColor = BG2 };
            hdr.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG2);
                var fb = new Font("Segoe UI", 13f, FontStyle.Bold);
                var fs = new Font("Segoe UI", 8.5f);
                TextRenderer.DrawText(g, "Crypto Markets", fb, new Point(16, 6), TMain);
                int total = _coins.Count;
                string sub = total > 0
                    ? $"Top {total} coins  ·  {_advancers} ↑  {_decliners} ↓  ·  Live"
                    : "Loading market data...";
                TextRenderer.DrawText(g, sub, fs, new Point(18, 30), TDim);

                // Total market cap + BTC dominance on the right
                if (_totalMarketCap > 0)
                {
                    string mcStr = $"Total Cap: {FormatBig(_totalMarketCap)}";
                    string btcStr = $"BTC Dom: {_btcDominance:F1}%";
                    string ethStr = $"ETH Dom: {_ethDominance:F1}%";
                    int rx = hdr.Width - 16;
                    TextRenderer.DrawText(g, ethStr, fs,
                        new Rectangle(rx - 110, 30, 110, 16), TDim, TextFormatFlags.Right);
                    TextRenderer.DrawText(g, btcStr, fs,
                        new Rectangle(rx - 230, 30, 110, 16), Color.FromArgb(247, 147, 26), TextFormatFlags.Right);
                    TextRenderer.DrawText(g, mcStr, fs,
                        new Rectangle(rx - 380, 30, 140, 16), TMain, TextFormatFlags.Right);
                }
                using var dp = new Pen(Border);
                g.DrawLine(dp, 0, 51, hdr.Width, 51);
            };
            pnlCoinListHdr = hdr;

            // ── Search + filter tab bar ───────────────────────────────────────
            var filterBar = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 42, BackColor = BG3 };
            var searchBox = new TextBox
            {
                BackColor = Color.FromArgb(26, 30, 40),
                ForeColor = TMain,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9f),
                Left = 10,
                Top = 10,
                Width = 230,
                Height = 20,
            };
            searchBox.PlaceholderText = "🔍  Search...";
            filterBar.Controls.Add(searchBox);
            filterBar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG3);
                // Search box border
                using (var rp = new Pen(Border))
                    g.DrawRectangle(rp, 8, 7, 234, 26);
                // Filter tabs
                int tx = 256;
                var f = new Font("Segoe UI", 8.5f);
                var fb2 = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                foreach (var t in _marketTabs)
                {
                    bool active = t == _marketTab;
                    var ft = active ? fb2 : f;
                    int tw = TextRenderer.MeasureText(t, ft).Width + 16;
                    if (active)
                    {
                        using var abr = new SolidBrush(Color.FromArgb(40, Gold.R, Gold.G, Gold.B));
                        g.FillRectangle(abr, tx, 6, tw, 28);
                        using var ap = new Pen(Color.FromArgb(140, Gold.R, Gold.G, Gold.B));
                        g.DrawRectangle(ap, tx, 6, tw, 28);
                    }
                    TextRenderer.DrawText(g, t, ft,
                        new Rectangle(tx, 6, tw, 28), active ? Gold : TDim,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    tx += tw + 4;
                }
                using var dp = new Pen(Border);
                g.DrawLine(dp, 0, 41, filterBar.Width, 41);
            };
            filterBar.MouseClick += (s, e) =>
            {
                if (e.X < 248) return;
                int tx = 256;
                var f = new Font("Segoe UI", 8.5f);
                foreach (var t in _marketTabs)
                {
                    int tw = TextRenderer.MeasureText(t, f).Width + 16;
                    if (e.X >= tx && e.X <= tx + tw)
                    {
                        _marketTab = t;
                        _coinScrollOffset = 0;
                        _coinListHoverIdx = -1;
                        filterBar.Invalidate();
                        pnlCoinColHdr?.Invalidate();
                        pnlCoinTable?.Invalidate();
                        break;
                    }
                    tx += tw + 4;
                }
            };

            searchBox.TextChanged += (s, e) =>
            {
                _coinSearch = searchBox.Text.Trim();
                _coinScrollOffset = 0;
                _coinListHoverIdx = -1;
                if (_coinSearch.Length > 0)
                {
                    string q = _coinSearch.ToLowerInvariant();
                    _filteredCoins = _coins.Where(c =>
                        c.Symbol.ToLowerInvariant().Contains(q) ||
                        c.Name.ToLowerInvariant().Contains(q)).ToList();
                }
                pnlCoinTable?.Invalidate();
                pnlCoinColHdr?.Invalidate();
            };

            // ── Body: sidebar (left) + main table (fill) ─────────────────────
            var body = new TradeBufferedPanel { Dock = DockStyle.Fill, BackColor = BG };

            // Sidebar (fixed 228px)
            var sidebar = BuildMarketSidebar();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 228;

            // Thin divider
            var div = new TradeBufferedPanel
            {
                Dock = DockStyle.Left,
                Width = 1,
                BackColor = Border,
            };

            // Right side: col header + table
            var rightSide = new TradeBufferedPanel { Dock = DockStyle.Fill, BackColor = BG };

            var colHdr = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 30, BackColor = BG3 };
            colHdr.Paint += (s, e) => DrawCoinListHeader(e.Graphics, colHdr.Width);
            pnlCoinColHdr = colHdr;

            var tableContainer = new TradeBufferedPanel { Dock = DockStyle.Fill, BackColor = BG };
            var vscroll = new VScrollBar
            {
                Dock = DockStyle.Right,
                Width = 14,
                Minimum = 0,
                Maximum = 20,
                SmallChange = 1,
                LargeChange = 5
            };
            var table = new TradeBufferedPanel { BackColor = BG };
            pnlCoinTable = table;
            table.SetBounds(0, 0, tableContainer.Width - 14, tableContainer.Height);
            tableContainer.Controls.Add(table);
            tableContainer.Controls.Add(vscroll);
            tableContainer.Resize += (s, e) =>
                table.SetBounds(0, 0, tableContainer.Width - 14, tableContainer.Height);

            vscroll.ValueChanged += (s, e) => { _coinScrollOffset = vscroll.Value; table.Invalidate(); };

            table.MouseEnter += (s, e) => table.Focus();
            table.MouseWheel += (s, e) =>
            {
                var src = GetDisplayCoins();
                int visible = Math.Max(1, table.Height / 38);
                int maxScroll = Math.Max(0, src.Count - visible);
                int delta = e.Delta > 0 ? -3 : 3;
                _coinScrollOffset = Math.Max(0, Math.Min(maxScroll, _coinScrollOffset + delta));
                vscroll.Value = Math.Min(_coinScrollOffset, Math.Max(0, vscroll.Maximum - vscroll.LargeChange + 1));
                table.Invalidate();
            };
            table.MouseMove += (s, e) =>
            {
                int newHov = _coinScrollOffset + e.Y / 38;
                var src = GetDisplayCoins();
                if (newHov >= src.Count) newHov = -1;
                if (newHov != _coinListHoverIdx) { _coinListHoverIdx = newHov; table.Invalidate(); }
            };
            table.MouseLeave += (s, e) =>
            {
                if (_coinListHoverIdx != -1) { _coinListHoverIdx = -1; table.Invalidate(); }
            };
            // Update scrollbar when coin list changes (but NOT inside Paint to avoid repaint loops)
            void SyncScrollBar()
            {
                if (table.InvokeRequired) { table.Invoke(SyncScrollBar); return; }
                var src2 = GetDisplayCoins();
                int rowH2 = 38;
                int vis2 = Math.Max(1, table.Height / rowH2);
                int max2 = Math.Max(0, src2.Count - vis2);
                int safeMax = max2 + vscroll.LargeChange - 1;
                if (vscroll.Maximum != safeMax) vscroll.Maximum = safeMax;
                vscroll.Enabled = max2 > 0;
                _coinScrollOffset = Math.Min(_coinScrollOffset, max2);
                if (vscroll.Value != _coinScrollOffset)
                {
                    vscroll.ValueChanged -= null; // handled separately
                    vscroll.Value = _coinScrollOffset;
                }
            }

            table.Paint += (s, e) =>
            {
                DrawCoinTable(e.Graphics, table.Width, table.Height);
            };

            // Sync scrollbar when the table resizes or coins load (safe – not in Paint)
            table.Resize += (s, e) => SyncScrollBar();
            // Hook into existing coin load paths via a post-load refresh
            // (called by pnlCoinTable?.Invalidate() sites which already exist)
            table.MouseClick += (s, e) => OnCoinTableClick(e, table);

            rightSide.Controls.Add(tableContainer);
            rightSide.Controls.Add(colHdr);

            body.Controls.Add(rightSide);
            body.Controls.Add(div);
            body.Controls.Add(sidebar);

            pnl.Controls.Add(body);
            pnl.Controls.Add(filterBar);
            pnl.Controls.Add(hdr);

            return pnl;
        }

        // ── Returns the list to display given current tab + search ────────────
        private List<TradeCoinRow> GetDisplayCoins()
        {
            // Search overrides tab
            if (_coinSearch.Length > 0) return _filteredCoins;

            return _marketTab switch
            {
                "Gainers" => _coins.Where(c => c.Chg24h > 0)
                                      .OrderByDescending(c => c.Chg24h).ToList(),
                "Losers" => _coins.Where(c => c.Chg24h < 0)
                                      .OrderBy(c => c.Chg24h).ToList(),
                "Top Volume" => _coins.OrderByDescending(c => c.Vol24h).ToList(),
                "New Highs" => _coins.Where(c => c.Chg24h > 5)
                                      .OrderByDescending(c => c.Chg24h).ToList(),
                "New Lows" => _coins.Where(c => c.Chg24h < -5)
                                      .OrderBy(c => c.Chg24h).ToList(),
                "Watchlist" => _coins.Where(c => _watchlist.Contains(c.Symbol)).ToList(),
                _ => _coins, // "All"
            };
        }

        // ── Market Sidebar ────────────────────────────────────────────────────
        private Panel BuildMarketSidebar()
        {
            var sb = new TradeBufferedPanel { BackColor = Color.FromArgb(16, 19, 24) };

            sb.Paint += (s, e) =>
            {
                var g = e.Graphics;
                int w = sb.Width;
                g.Clear(Color.FromArgb(16, 19, 24));

                int y = 0;

                // ── Fear & Greed ──────────────────────────────────────────────
                DrawSidebarSection(g, "Market Sentiment", w, ref y);
                DrawFearGreed(g, w, ref y);

                // ── Market Stats ──────────────────────────────────────────────
                DrawSidebarSection(g, "Overview", w, ref y);
                DrawMarketStats(g, w, ref y);

                // ── Top Gainers ───────────────────────────────────────────────
                DrawSidebarSection(g, "🚀  Top Gainers", w, ref y);
                DrawSidebarCoinList(g, w, ref y,
                    _coins.Where(c => c.Chg24h > 0).OrderByDescending(c => c.Chg24h).Take(5).ToList(),
                    ref _sidebarGainerHov, 0);

                // ── Top Losers ────────────────────────────────────────────────
                DrawSidebarSection(g, "📉  Top Losers", w, ref y);
                DrawSidebarCoinList(g, w, ref y,
                    _coins.Where(c => c.Chg24h < 0).OrderBy(c => c.Chg24h).Take(5).ToList(),
                    ref _sidebarLoserHov, 100);

                // ── Most Traded ───────────────────────────────────────────────
                DrawSidebarSection(g, "🔥  Highest Volume", w, ref y);
                DrawSidebarVolList(g, w, ref y,
                    _coins.OrderByDescending(c => c.Vol24h).Take(5).ToList(),
                    ref _sidebarVolHov);

                // ── Trending (biggest absolute movers) ────────────────────────
                DrawSidebarSection(g, "⚡  Trending", w, ref y);
                DrawSidebarTrending(g, w, ref y,
                    _coins.OrderByDescending(c => Math.Abs(c.Chg24h)).Take(4).ToList());
            };

            // Click to open trade view from sidebar rows
            sb.MouseClick += (s, e) => OnSidebarClick(e, sb);
            sb.MouseMove += (s, e) => OnSidebarHover(e, sb);
            sb.MouseLeave += (s, e) =>
            {
                _sidebarGainerHov = -1;
                _sidebarLoserHov = -1;
                _sidebarVolHov = -1;
                sb.Invalidate();
            };

            return sb;
        }

        private void DrawSidebarSection(Graphics g, string title, int w, ref int y)
        {
            y += 6;
            using var hbr = new SolidBrush(Color.FromArgb(20, 24, 31));
            g.FillRectangle(hbr, 0, y, w, 22);
            using var lp = new Pen(Border);
            g.DrawLine(lp, 0, y, w, y);
            TextRenderer.DrawText(g, title,
                new Font("Segoe UI", 7.5f, FontStyle.Bold),
                new Rectangle(10, y + 3, w - 12, 16), Gold,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            y += 22;
        }

        private void DrawFearGreed(Graphics g, int w, ref int y)
        {
            int fgi = _fearGreedIndex;
            string lbl = fgi < 20 ? "Extreme Fear"
                       : fgi < 40 ? "Fear"
                       : fgi < 60 ? "Neutral"
                       : fgi < 80 ? "Greed"
                       : "Extreme Greed";
            Color fgClr = fgi < 30 ? Red
                        : fgi < 50 ? Color.FromArgb(255, 160, 40)
                        : fgi < 65 ? Color.FromArgb(220, 220, 60)
                        : Green;

            // Index number (large)
            TextRenderer.DrawText(g, fgi.ToString(),
                new Font("Segoe UI", 26f, FontStyle.Bold),
                new Rectangle(12, y + 4, 60, 38), fgClr, TextFormatFlags.Left);

            TextRenderer.DrawText(g, lbl,
                new Font("Segoe UI", 8.5f, FontStyle.Bold),
                new Rectangle(76, y + 8, w - 82, 16), fgClr, TextFormatFlags.Left);
            TextRenderer.DrawText(g, "Fear & Greed Index",
                new Font("Segoe UI", 7.5f),
                new Rectangle(76, y + 24, w - 82, 14), TDim, TextFormatFlags.Left);

            // Progress bar
            int barX = 10, barW = w - 20, barH = 6, barY = y + 48;
            using (var trackBr = new SolidBrush(Color.FromArgb(35, 40, 52)))
                g.FillRectangle(trackBr, barX, barY, barW, barH);
            int fill = (int)(fgi / 100.0 * barW);
            using (var grad = new System.Drawing.Drawing2D.LinearGradientBrush(
                new Rectangle(barX, barY, barW, barH),
                Red, Green,
                System.Drawing.Drawing2D.LinearGradientMode.Horizontal))
                g.FillRectangle(grad, barX, barY, fill, barH);
            // Needle
            using (var np = new Pen(Color.White, 2))
                g.DrawLine(np, barX + fill, barY - 2, barX + fill, barY + barH + 2);

            // Labels
            var fsm = new Font("Segoe UI", 6.5f);
            TextRenderer.DrawText(g, "Fear", fsm, new Point(barX, barY + 9), TDim);
            TextRenderer.DrawText(g, "Greed", fsm, new Point(barX + barW - 28, barY + 9), TDim);
            y += 68;
        }

        private void DrawMarketStats(Graphics g, int w, ref int y)
        {
            var f = new Font("Segoe UI", 8f);
            var fb = new Font("Segoe UI", 8f, FontStyle.Bold);
            int px = 10, vx = 128;

            void Row(string k, string v, Color vc, ref int yy)
            {
                TextRenderer.DrawText(g, k, f, new Point(px, yy), TDim);
                TextRenderer.DrawText(g, v, fb, new Point(vx, yy), vc);
                yy += 17;
            }

            string mcStr = _totalMarketCap > 0 ? FormatBig(_totalMarketCap) : "—";
            string btcStr = _btcDominance > 0 ? $"{_btcDominance:F1}%" : "—";
            string ethStr = _ethDominance > 0 ? $"{_ethDominance:F1}%" : "—";
            int total = _coins.Count;
            double advPct = total > 0 ? _advancers * 100.0 / total : 0;

            y += 4;
            Row("Total Mkt Cap", mcStr, TMain, ref y);
            Row("BTC Dominance", btcStr, Color.FromArgb(247, 147, 26), ref y);
            Row("ETH Dominance", ethStr, Color.FromArgb(98, 126, 234), ref y);
            Row("Coins Tracked", total > 0 ? $"{total}" : "—", TMain, ref y);
            Row("Advancing", $"{_advancers} ({advPct:F0}%)", Green, ref y);
            Row("Declining", $"{_decliners} ({100 - advPct:F0}%)", Red, ref y);

            // Advance/decline bar
            if (_advancers + _decliners > 0)
            {
                int barX = 10, barW = w - 20, barH = 7;
                int advFill = (int)((double)_advancers / (_advancers + _decliners) * barW);
                using (var gr = new SolidBrush(Color.FromArgb(90, Green)))
                    g.FillRectangle(gr, barX, y, advFill, barH);
                using (var rr = new SolidBrush(Color.FromArgb(90, Red)))
                    g.FillRectangle(rr, barX + advFill, y, barW - advFill, barH);
                y += barH + 6;
            }
            else y += 4;
        }

        private void DrawSidebarCoinList(Graphics g, int w, ref int y,
            List<TradeCoinRow> coins, ref int hovIdx, int baseIdx)
        {
            var f = new Font("Segoe UI", 8f);
            var fb = new Font("Segoe UI", 8f, FontStyle.Bold);
            int rowH = 30;

            for (int i = 0; i < coins.Count; i++)
            {
                var c = coins[i];
                bool hov = (baseIdx + i) == hovIdx;
                Color rowBg = hov
                    ? Color.FromArgb(30, Gold.R, Gold.G, Gold.B)
                    : (i % 2 == 0 ? Color.FromArgb(16, 19, 24) : Color.FromArgb(19, 22, 28));
                using (var rbr = new SolidBrush(rowBg))
                    g.FillRectangle(rbr, 0, y, w, rowH);
                if (hov)
                {
                    using var ab = new SolidBrush(Gold);
                    g.FillRectangle(ab, 0, y, 2, rowH);
                }

                var clr = c.Chg24h >= 0 ? Green : Red;
                // Coin circle
                using (var cb = new SolidBrush(CoinColor(c.Symbol)))
                    g.FillEllipse(cb, 8, y + 6, 16, 16);
                TextRenderer.DrawText(g, c.Symbol.Length > 0 ? c.Symbol[0].ToString() : "?",
                    new Font("Segoe UI", 7f, FontStyle.Bold),
                    new Rectangle(8, y + 6, 16, 16), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                TextRenderer.DrawText(g, c.Symbol, fb, new Rectangle(28, y + 3, 58, 13), TMain, TextFormatFlags.Left);
                string ps = c.Price > 1000 ? $"${c.Price:N0}" : c.Price > 1 ? $"${c.Price:F2}" : $"${c.Price:F4}";
                TextRenderer.DrawText(g, ps, f, new Rectangle(28, y + 16, 58, 12), TDim, TextFormatFlags.Left);

                // Change badge
                string cs = $"{c.Chg24h:+0.00;-0.00}%";
                int cbW = TextRenderer.MeasureText(cs, fb).Width + 8;
                int cbX = w - cbW - 6;
                using (var pillBr = new SolidBrush(Color.FromArgb(35, clr)))
                    g.FillRectangle(pillBr, cbX, y + 8, cbW, 16);
                TextRenderer.DrawText(g, cs, fb,
                    new Rectangle(cbX, y + 8, cbW, 16), clr,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                using var lp = new Pen(Color.FromArgb(15, 255, 255, 255));
                g.DrawLine(lp, 0, y + rowH - 1, w, y + rowH - 1);
                y += rowH;
            }
        }

        private void DrawSidebarVolList(Graphics g, int w, ref int y,
            List<TradeCoinRow> coins, ref int hovIdx)
        {
            var f = new Font("Segoe UI", 8f);
            var fb = new Font("Segoe UI", 8f, FontStyle.Bold);
            int rowH = 30;
            double maxVol = coins.Count > 0 ? coins[0].Vol24h : 1;
            if (maxVol == 0) maxVol = 1;

            for (int i = 0; i < coins.Count; i++)
            {
                var c = coins[i];
                bool hov = (200 + i) == hovIdx;
                Color rowBg = hov
                    ? Color.FromArgb(30, Gold.R, Gold.G, Gold.B)
                    : (i % 2 == 0 ? Color.FromArgb(16, 19, 24) : Color.FromArgb(19, 22, 28));
                using (var rbr = new SolidBrush(rowBg))
                    g.FillRectangle(rbr, 0, y, w, rowH);

                // Volume bar fill background
                int barFill = (int)(c.Vol24h / maxVol * (w - 4));
                using (var vbr = new SolidBrush(Color.FromArgb(18, Gold.R, Gold.G, Gold.B)))
                    g.FillRectangle(vbr, 2, y, barFill, rowH - 1);

                // Coin circle
                using (var cb = new SolidBrush(CoinColor(c.Symbol)))
                    g.FillEllipse(cb, 8, y + 6, 16, 16);
                TextRenderer.DrawText(g, c.Symbol.Length > 0 ? c.Symbol[0].ToString() : "?",
                    new Font("Segoe UI", 7f, FontStyle.Bold),
                    new Rectangle(8, y + 6, 16, 16), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                TextRenderer.DrawText(g, c.Symbol, fb, new Rectangle(28, y + 3, 60, 13), TMain, TextFormatFlags.Left);
                string vs = FormatBig(c.Vol24h);
                TextRenderer.DrawText(g, vs, f, new Rectangle(28, y + 16, 80, 12), TDim, TextFormatFlags.Left);

                string chgStr = $"{c.Chg24h:+0.00;-0.00}%";
                var chgClr = c.Chg24h >= 0 ? Green : Red;
                TextRenderer.DrawText(g, chgStr, f,
                    new Rectangle(w - 58, y + 9, 52, 14), chgClr, TextFormatFlags.Right);

                using var lp = new Pen(Color.FromArgb(15, 255, 255, 255));
                g.DrawLine(lp, 0, y + rowH - 1, w, y + rowH - 1);
                y += rowH;
            }
        }

        private void DrawSidebarTrending(Graphics g, int w, ref int y, List<TradeCoinRow> coins)
        {
            var f = new Font("Segoe UI", 8f);
            var fb = new Font("Segoe UI", 8f, FontStyle.Bold);
            y += 2;
            for (int i = 0; i < coins.Count; i++)
            {
                var c = coins[i];
                var clr = c.Chg24h >= 0 ? Green : Red;
                string arrow = c.Chg24h >= 0 ? "▲" : "▼";

                // Rank badge
                using (var rb = new SolidBrush(Color.FromArgb(28, 32, 42)))
                    g.FillRectangle(rb, 8, y + 2, 18, 18);
                TextRenderer.DrawText(g, (i + 1).ToString(),
                    new Font("Segoe UI", 7.5f, FontStyle.Bold),
                    new Rectangle(8, y + 2, 18, 18), TDim,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                // Coin circle
                using (var cb = new SolidBrush(CoinColor(c.Symbol)))
                    g.FillEllipse(cb, 30, y + 4, 14, 14);
                TextRenderer.DrawText(g, c.Symbol.Length > 0 ? c.Symbol[0].ToString() : "?",
                    new Font("Segoe UI", 6.5f, FontStyle.Bold),
                    new Rectangle(30, y + 4, 14, 14), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                TextRenderer.DrawText(g, c.Symbol, fb, new Rectangle(48, y + 4, 60, 14), TMain, TextFormatFlags.Left);

                string chgStr = $"{arrow} {Math.Abs(c.Chg24h):F2}%";
                TextRenderer.DrawText(g, chgStr, f,
                    new Rectangle(w - 72, y + 4, 66, 14), clr, TextFormatFlags.Right);

                y += 22;
            }
            y += 6;
        }

        // Map sidebar clicks to trade view
        private void OnSidebarClick(MouseEventArgs e, Panel sb)
        {
            if (_coins.Count == 0) return;
            TradeCoinRow? hit = FindSidebarCoin(e.Y);
            if (hit != null)
                ShowTradeView(hit.Symbol, hit.Id, hit.Price, hit.Chg24h);
        }

        private void OnSidebarHover(MouseEventArgs e, Panel sb)
        {
            // Calculate which row is hovered without triggering repaint unless changed
            int gainersStart = 287;
            int losersStart = gainersStart + 5 * 30 + 6 + 22;
            int volStart = losersStart + 5 * 30 + 6 + 22;

            int newGainerHov = -1, newLoserHov = -1, newVolHov = -1;

            if (e.Y >= gainersStart && e.Y < gainersStart + 5 * 30)
                newGainerHov = (e.Y - gainersStart) / 30;
            else if (e.Y >= losersStart && e.Y < losersStart + 5 * 30)
                newLoserHov = 100 + (e.Y - losersStart) / 30;
            else if (e.Y >= volStart && e.Y < volStart + 5 * 30)
                newVolHov = 200 + (e.Y - volStart) / 30;

            // Only invalidate if hover actually changed
            if (newGainerHov != _sidebarGainerHov || newLoserHov != _sidebarLoserHov || newVolHov != _sidebarVolHov)
            {
                _sidebarGainerHov = newGainerHov;
                _sidebarLoserHov = newLoserHov;
                _sidebarVolHov = newVolHov;
                sb.Invalidate();
            }
        }

        private TradeCoinRow? FindSidebarCoin(int mouseY)
        {
            // Approximate hit-test for sidebar rows (sections are 22px, rows 30px)
            // Fear&Greed section: 6+22+68 = y96
            // Overview section:   96+22+4+(17*6)+13 = ~243
            // Gainers header:     243+22 = 265, then 5 rows of 30 = 265..415
            // Losers header:      415+6+22=443, then 5 rows = 443..593
            // Vol header:         593+6+22=621, then 5 rows = 621..771
            // Trending header:    771+6+22=799

            int gainersStart = 287;
            int losersStart = gainersStart + 5 * 30 + 6 + 22;
            int volStart = losersStart + 5 * 30 + 6 + 22;

            var gainers = _coins.Where(c => c.Chg24h > 0).OrderByDescending(c => c.Chg24h).Take(5).ToList();
            var losers = _coins.Where(c => c.Chg24h < 0).OrderBy(c => c.Chg24h).Take(5).ToList();
            var vols = _coins.OrderByDescending(c => c.Vol24h).Take(5).ToList();

            if (mouseY >= gainersStart && mouseY < gainersStart + 5 * 30)
            {
                int idx = (mouseY - gainersStart) / 30;
                return idx < gainers.Count ? gainers[idx] : null;
            }
            if (mouseY >= losersStart && mouseY < losersStart + 5 * 30)
            {
                int idx = (mouseY - losersStart) / 30;
                return idx < losers.Count ? losers[idx] : null;
            }
            if (mouseY >= volStart && mouseY < volStart + 5 * 30)
            {
                int idx = (mouseY - volStart) / 30;
                return idx < vols.Count ? vols[idx] : null;
            }
            return null;
        }

        private void DrawCoinListHeader(Graphics g, int w)
        {
            g.Clear(BG3);
            var f = new Font("Segoe UI", 8f, FontStyle.Bold);
            var fs = new Font("Segoe UI", 7.5f);
            var cols = GetCoinColumns(w);
            foreach (var (lbl, x, width, align) in cols)
                TextRenderer.DrawText(g, lbl, f, new Rectangle(x, 6, width, 18),
                    TDim, align | TextFormatFlags.VerticalCenter);

            // Star col header
            TextRenderer.DrawText(g, "★", f, new Rectangle(2, 6, 12, 18),
                Color.FromArgb(60, 65, 80), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            // Context-aware count badge
            var display = GetDisplayCoins();
            int total = display.Count;
            string tabBadge = _marketTab == "All" ? $"{total} coins" : $"{_marketTab}: {total}";
            string badge = _coinSearch.Length > 0 ? $"{total} results for \"{_coinSearch}\"" : tabBadge;
            TextRenderer.DrawText(g, badge, fs,
                new Rectangle(w - 240, 6, 230, 18), TDim,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

            using var dp = new Pen(Border);
            g.DrawLine(dp, 0, 29, w, 29);
        }

        private (string lbl, int x, int width, TextFormatFlags align)[] GetCoinColumns(int w)
        {
            int btnW = 92;
            return new[]
            {
                ("#",          16,         30,  TextFormatFlags.Left),
                ("Coin",       44,         175, TextFormatFlags.Left),
                ("Price",      220,        110, TextFormatFlags.Right),
                ("24H Change", 335,        90,  TextFormatFlags.HorizontalCenter),
                ("24H Volume", 435,        110, TextFormatFlags.Right),
                ("Market Cap", 555,        120, TextFormatFlags.Right),
                ("Change Bar", 685,        80,  TextFormatFlags.Left),
                ("",           w-btnW-10,  btnW,TextFormatFlags.HorizontalCenter),
            };
        }

        private void DrawCoinTable(Graphics g, int w, int h)
        {
            g.Clear(BG);
            var src = GetDisplayCoins();
            if (src.Count == 0)
            {
                string msg = _marketTab == "Watchlist" && _watchlist.Count == 0
                    ? "No watchlist coins yet — click ★ on any coin row to add"
                    : _coinSearch.Length > 0
                    ? $"No results for \"{_coinSearch}\""
                    : $"Loading {_marketTab} coins...";
                TextRenderer.DrawText(g, msg, new Font("Segoe UI", 10f),
                    new Rectangle(0, 0, w, h), TDim,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            var f = new Font("Segoe UI", 8.5f);
            var fb = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            var fsm = new Font("Segoe UI", 7.5f);
            int rowH = 38;
            int y = 0;
            int start = _coinScrollOffset;
            int end = Math.Min(src.Count, start + h / rowH + 2);
            int btnW = 92;

            for (int i = start; i < end; i++)
            {
                var c = src[i];
                bool alt = i % 2 == 0;
                bool hov = i == _coinListHoverIdx;

                // Row background
                Color rowBg = hov
                    ? Color.FromArgb(35, Gold.R, Gold.G, Gold.B)
                    : (alt ? BG : BG2);
                using (var rbr = new SolidBrush(rowBg))
                    g.FillRectangle(rbr, 0, y, w, rowH);

                // Hover left accent bar
                if (hov)
                {
                    using var acBr = new SolidBrush(Gold);
                    g.FillRectangle(acBr, 0, y, 3, rowH);
                }

                var clr = c.Chg24h >= 0 ? Green : Red;
                string ps = c.Price > 1000 ? $"${c.Price:N2}"
                           : c.Price > 1 ? $"${c.Price:F4}"
                           : c.Price > 0.0001 ? $"${c.Price:F6}"
                           : $"${c.Price:G4}";
                string cs = $"{c.Chg24h:+0.00;-0.00}%";
                string vs = FormatBig(c.Vol24h);
                string mcs = FormatBig(c.MarketCap);

                // Star / watchlist toggle
                bool inWL = _watchlist.Contains(c.Symbol);
                TextRenderer.DrawText(g, "★",
                    new Font("Segoe UI", 9f),
                    new Rectangle(2, y + 11, 12, 16),
                    inWL ? Gold : Color.FromArgb(45, 50, 65),
                    TextFormatFlags.Left);

                // Rank
                TextRenderer.DrawText(g, c.Rank.ToString(), fsm,
                    new Rectangle(16, y + 11, 26, 16), TDim, TextFormatFlags.Left);

                // Coin circle with initial
                using (var cbr = new SolidBrush(CoinColor(c.Symbol)))
                    g.FillEllipse(cbr, 44, y + 9, 20, 20);
                TextRenderer.DrawText(g, c.Symbol.Length > 0 ? c.Symbol[0].ToString() : "?",
                    new Font("Segoe UI", 8f, FontStyle.Bold),
                    new Rectangle(44, y + 9, 20, 20), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                // Symbol + name
                TextRenderer.DrawText(g, c.Symbol, fb, new Rectangle(70, y + 5, 130, 15), TMain, TextFormatFlags.Left);
                TextRenderer.DrawText(g, c.Name, fsm, new Rectangle(70, y + 21, 150, 13), TDim, TextFormatFlags.Left);

                // Price
                TextRenderer.DrawText(g, ps, fb, new Rectangle(220, y + 10, 110, 18), TMain, TextFormatFlags.Right);

                // 24h change with background pill
                int chgX = 335, chgW = 90;
                using (var pillBr = new SolidBrush(Color.FromArgb(30, clr)))
                    g.FillRectangle(pillBr, chgX, y + 9, chgW, 18);
                TextRenderer.DrawText(g, cs, fsm, new Rectangle(chgX, y + 9, chgW, 18),
                    clr, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                TextRenderer.DrawText(g, vs, f, new Rectangle(435, y + 10, 110, 18), TMain, TextFormatFlags.Right);
                TextRenderer.DrawText(g, mcs, f, new Rectangle(555, y + 10, 120, 18), TMain, TextFormatFlags.Right);

                // Mini % change bar
                int barX = 685, barMaxW = 80, barH2 = 8;
                double frac = Math.Min(1.0, Math.Abs(c.Chg24h) / 20.0);
                int barFill = (int)(frac * barMaxW);
                using (var trackBr = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                    g.FillRectangle(trackBr, barX, y + 15, barMaxW, barH2);
                using (var fillBr = new SolidBrush(Color.FromArgb(160, clr)))
                    g.FillRectangle(fillBr, barX, y + 15, barFill, barH2);

                // View Trade button
                int bx = w - btnW - 10;
                int by2 = y + 9;
                bool btnHov = hov;
                using (var bbr = new SolidBrush(btnHov
                    ? Color.FromArgb(70, Gold.R, Gold.G, Gold.B)
                    : Color.FromArgb(25, Gold.R, Gold.G, Gold.B)))
                    g.FillRectangle(bbr, bx, by2, btnW, 20);
                using (var bp = new Pen(Color.FromArgb(btnHov ? 200 : 90, Gold.R, Gold.G, Gold.B)))
                    g.DrawRectangle(bp, bx, by2, btnW, 20);
                TextRenderer.DrawText(g, "▶  Trade", new Font("Segoe UI", 7.5f),
                    new Rectangle(bx, by2, btnW, 20), Gold,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                // Row separator
                using var lp = new Pen(Color.FromArgb(hov ? 60 : 25, 255, 255, 255));
                g.DrawLine(lp, 0, y + rowH - 1, w, y + rowH - 1);
                y += rowH;
            }
        }

        private void OnCoinTableClick(MouseEventArgs e, Panel table)
        {
            int rowH = 38;
            int idx = _coinScrollOffset + e.Y / rowH;
            var src = GetDisplayCoins();
            if (idx < 0 || idx >= src.Count) return;
            var c = src[idx];
            int btnW = 92;
            int bx = table.Width - btnW - 10;
            int localY = e.Y % rowH;

            // Star / watchlist toggle (leftmost column, x < 12)
            if (e.X < 12)
            {
                if (_watchlist.Contains(c.Symbol)) _watchlist.Remove(c.Symbol);
                else _watchlist.Add(c.Symbol);
                table.Invalidate();
                return;
            }

            // Trade button
            if (e.X >= bx && e.X <= bx + btnW && localY >= 9 && localY <= 29)
                ShowTradeView(c.Symbol, c.Id, c.Price, c.Chg24h);
        }

        private Color CoinColor(string sym) => sym switch
        {
            "BTC" => Color.FromArgb(247, 147, 26),
            "ETH" => Color.FromArgb(98, 126, 234),
            "USDT" => Color.FromArgb(38, 161, 123),
            "USDC" => Color.FromArgb(39, 117, 202),
            "BNB" => Color.FromArgb(243, 186, 47),
            "XRP" => Color.FromArgb(0, 170, 228),
            "SOL" => Color.FromArgb(153, 69, 255),
            "DOGE" => Color.FromArgb(194, 163, 78),
            "ADA" => Color.FromArgb(0, 51, 173),
            "AVAX" => Color.FromArgb(232, 65, 66),
            "LINK" => Color.FromArgb(55, 158, 235),
            "SOSO" => Color.FromArgb(240, 185, 11),
            "SUI" => Color.FromArgb(75, 160, 232),
            "APT" => Color.FromArgb(0, 188, 142),
            "INJ" => Color.FromArgb(0, 165, 255),
            "RNDR" => Color.FromArgb(255, 60, 60),
            "ARB" => Color.FromArgb(40, 160, 240),
            "OP" => Color.FromArgb(255, 4, 32),
            "MKR" => Color.FromArgb(26, 171, 155),
            "AAVE" => Color.FromArgb(178, 100, 255),
            "PEPE" => Color.FromArgb(0, 160, 50),
            "TRX" => Color.FromArgb(255, 6, 10),
            _ => Color.FromArgb(60, 80, 110),
        };

        private string FormatBig(double v)
        {
            if (v >= 1e12) return $"${v / 1e12:F2}T";
            if (v >= 1e9) return $"${v / 1e9:F2}B";
            if (v >= 1e6) return $"${v / 1e6:F2}M";
            if (v >= 1e3) return $"${v / 1e3:F2}K";
            return $"${v:F2}";
        }

        private async Task LoadCoinsAsync()
        {
            // Seed with well-known coins immediately so the list isn't empty
            if (_coins.Count == 0) SeedStaticCoins();
            pnlCoinTable?.Invalidate();

            try
            {
                var list = new List<TradeCoinRow>();
                int rank = 1;
                // Paginate: 100 per page, up to 5 pages = 500 coins
                for (int page = 1; page <= 5; page++)
                {
                    try
                    {
                        var json = await Http.GetStringAsync(
                            $"{Base}/currencies/list?page={page}&page_size=100&sort_by=market_cap&sort_dir=desc");
                        using var doc = JsonDocument.Parse(json);
                        var data = doc.RootElement.GetProperty("data");
                        var arr = data.GetProperty("list");
                        int count = 0;
                        foreach (var el in arr.EnumerateArray())
                        {
                            list.Add(new TradeCoinRow
                            {
                                Rank = rank++,
                                Symbol = el.TryGetProperty("symbol", out var sym) ? sym.GetString() ?? "" : "",
                                Name = el.TryGetProperty("name", out var nm) ? nm.GetString() ?? "" : "",
                                Price = el.TryGetProperty("price", out var pr) ? pr.GetDouble() : 0,
                                Chg24h = el.TryGetProperty("change_pct_24h", out var ch) ? ch.GetDouble() : 0,
                                Vol24h = el.TryGetProperty("turnover_24h", out var vl) ? vl.GetDouble() : 0,
                                MarketCap = el.TryGetProperty("market_cap", out var mc) ? mc.GetDouble() : 0,
                                Id = el.TryGetProperty("id", out var id) ? id.GetString() ?? "" : "",
                            });
                            count++;
                        }
                        // Update UI after every page
                        if (list.Count > 0)
                        {
                            var snapshot = list.ToList();
                            pnlCoinTable?.Invoke(() => {
                                _coins = snapshot;
                                pnlCoinTable?.Invalidate();
                                pnlCoinColHdr?.Invalidate();
                                pnlCoinListHdr?.Invalidate();
                            });
                        }
                        // If page returned fewer than 100, we're done
                        if (count < 100) break;
                    }
                    catch { break; }
                }
            }
            catch { /* keep static seed */ }
        }

        private void SeedStaticCoins()
        {
            var seed = new[]
            {
                (1,  "BTC",   "Bitcoin",              60500.0,  -3.25, 73.4e9,  1213e9,  BTC_ID),
                (2,  "ETH",   "Ethereum",              1558.0,  -9.96, 38.4e9,   188e9,  ETH_ID),
                (3,  "USDT",  "Tether",                0.9996,   0.07,119.2e9,   187e9,  ""),
                (4,  "BNB",   "BNB",                    571.2,  -3.89,  2.3e9,    77e9,  ""),
                (5,  "USDC",  "USD Coin",                 1.0,  -0.07, 27.5e9,    75e9,  ""),
                (6,  "XRP",   "XRP",                    1.087,  -4.79,  4.2e9,    67e9,  ""),
                (7,  "SOL",   "Solana",                  62.73, -6.83,  6.8e9,    36e9,  SOL_ID),
                (8,  "DOGE",  "Dogecoin",               0.0807, -6.50,  2.0e9,    12e9,  ""),
                (9,  "ADA",   "Cardano",                0.1547, -4.51,  1.1e9,     5e9,  ""),
                (10, "AVAX",  "Avalanche",               38.2,  12.40,  0.9e9,    15e9,  ""),
                (11, "LINK",  "Chainlink",               14.80,  8.70,  0.8e9,     9e9,  ""),
                (12, "DOT",   "Polkadot",                 7.2,  -5.10,  0.4e9,     9e9,  ""),
                (13, "MATIC", "Polygon",                  0.88, -4.30,  0.6e9,     8e9,  ""),
                (14, "XLM",   "Stellar",                 0.193, -2.08,  1.0e9,     6e9,  ""),
                (15, "ATOM",  "Cosmos",                   8.4,  -6.10,  0.5e9,     3e9,  ""),
                (16, "LTC",   "Litecoin",                80.5,  -3.20,  0.7e9,     6e9,  ""),
                (17, "UNI",   "Uniswap",                  7.1,  -5.50,  0.3e9,     4e9,  ""),
                (18, "ICP",   "Internet Computer",       12.3,  -7.20,  0.2e9,     6e9,  ""),
                (19, "NEAR",  "NEAR Protocol",            5.2,  -9.70,  0.4e9,     5e9,  ""),
                (20, "ETC",   "Ethereum Classic",        28.4,  -4.10,  0.5e9,     4e9,  ""),
                (21, "SOSO",  "SoSoValue",               0.085,  2.40,  0.08e9,    0.18e9, SOSO_ID),
                (22, "SUI",   "Sui",                      1.42, -3.80,  0.8e9,     2.1e9, ""),
                (23, "APT",   "Aptos",                    7.8,  -2.90,  0.35e9,    2.8e9, ""),
                (24, "INJ",   "Injective",               22.5,   4.10,  0.28e9,    2.0e9, ""),
                (25, "RNDR",  "Render",                   7.3,   1.80,  0.18e9,    2.8e9, ""),
                (26, "ARB",   "Arbitrum",                 0.92, -5.20,  0.45e9,    3.7e9, ""),
                (27, "OP",    "Optimism",                 1.75, -4.60,  0.32e9,    2.3e9, ""),
                (28, "MKR",   "Maker",                 2250.0,  -3.10,  0.12e9,    2.2e9, ""),
                (29, "AAVE",  "Aave",                    92.0,   2.40,  0.22e9,    1.4e9, ""),
                (30, "GRT",   "The Graph",               0.18,  -6.30,  0.19e9,    1.7e9, ""),
                (31, "FIL",   "Filecoin",                 4.2,  -8.10,  0.26e9,    2.1e9, ""),
                (32, "TRX",   "TRON",                    0.108, -1.80,  0.72e9,    9.6e9, ""),
                (33, "VET",   "VeChain",                 0.024, -4.40,  0.32e9,    1.9e9, ""),
                (34, "ALGO",  "Algorand",                0.158, -3.70,  0.16e9,    1.3e9, ""),
                (35, "HBAR",  "Hedera",                  0.072, -5.50,  0.28e9,    2.4e9, ""),
                (36, "XMR",   "Monero",                  155.0, -2.60,  0.14e9,    2.8e9, ""),
                (37, "ZEC",   "Zcash",                    28.5, -4.20,  0.09e9,    0.4e9, ""),
                (38, "LDO",   "Lido DAO",                  1.9, -7.80,  0.31e9,    1.7e9, ""),
                (39, "IMX",   "Immutable X",              1.55, -6.40,  0.19e9,    2.3e9, ""),
                (40, "PEPE",  "Pepe",               0.000010,   3.20,  0.42e9,    4.2e9, ""),
                (41, "WIF",   "dogwifhat",                 2.1, -7.50,  0.38e9,    2.1e9, ""),
                (42, "JUP",   "Jupiter",                  0.88, -4.90,  0.29e9,    1.1e9, ""),
                (43, "SEI",   "Sei",                      0.41, -8.20,  0.22e9,    1.2e9, ""),
                (44, "TIA",   "Celestia",                  6.5, -5.60,  0.26e9,    1.4e9, ""),
                (45, "PYTH",  "Pyth Network",             0.38, -6.10,  0.18e9,    0.9e9, ""),
                (46, "BONK",  "Bonk",               0.000025,   2.80,  0.35e9,    1.5e9, ""),
                (47, "JTO",   "Jito",                      3.2, -4.80,  0.14e9,    0.8e9, ""),
                (48, "THETA", "Theta Network",             1.4, -3.40,  0.08e9,    1.4e9, ""),
                (49, "EGLD",  "MultiversX",              35.0,  -2.90,  0.06e9,    0.9e9, ""),
                (50, "CRO",   "Cronos",                  0.088, -3.60,  0.12e9,    2.3e9, ""),
                (51, "FTM",   "Fantom",                   0.52,  -8.20,  0.38e9,   1.4e9, ""),
                (52, "SAND",  "The Sandbox",              0.38, -11.30,  0.18e9,    0.9e9, ""),
                (53, "MANA",  "Decentraland",             0.29,  -3.60,  0.14e9,    0.5e9, ""),
                (54, "AXS",   "Axie Infinity",             5.8,  -9.10,  0.22e9,    0.8e9, ""),
                (55, "CHZ",   "Chiliz",                   0.072, -4.20,  0.20e9,    0.6e9, ""),
                (56, "FLOW",  "Flow",                     0.58,  -5.30,  0.12e9,    0.6e9, ""),
                (57, "XTZ",   "Tezos",                    0.72,  -3.80,  0.14e9,    0.7e9, ""),
                (58, "EOS",   "EOS",                      0.60,  -5.50,  0.28e9,    0.7e9, ""),
                (59, "CAKE",  "PancakeSwap",              1.85,  -7.20,  0.16e9,    0.5e9, ""),
                (60, "KAVA",  "Kava",                     0.44,  -4.90,  0.10e9,    0.4e9, ""),
                (61, "ONE",   "Harmony",                 0.012,  -6.10,  0.08e9,    0.16e9, ""),
                (62, "ZIL",   "Zilliqa",                 0.013,  -5.80,  0.10e9,    0.19e9, ""),
                (63, "BAT",   "Basic Attention Token",    0.18,  -4.20,  0.06e9,    0.27e9, ""),
                (64, "ENJ",   "Enjin Coin",               0.15,  -5.40,  0.06e9,    0.15e9, ""),
                (65, "HOT",   "Holo",              0.0014,   2.10,  0.07e9,    0.24e9, ""),
                (66, "IOTA",  "IOTA",                     0.14,  -3.60,  0.05e9,    0.38e9, ""),
                (67, "RVN",   "Ravencoin",               0.017,  -4.80,  0.04e9,    0.18e9, ""),
                (68, "ANKR",  "Ankr",                    0.025,  -5.10,  0.06e9,    0.22e9, ""),
                (69, "CELO",  "Celo",                     0.52,  -6.20,  0.05e9,    0.26e9, ""),
                (70, "BAND",  "Band Protocol",             1.2,  -4.70,  0.04e9,    0.10e9, ""),
                (71, "SNX",   "Synthetix",                1.85,  -7.10,  0.08e9,    0.56e9, ""),
                (72, "BAL",   "Balancer",                  2.4,  -5.90,  0.03e9,    0.16e9, ""),
                (73, "CRV",   "Curve DAO Token",          0.28,  -8.30,  0.12e9,    0.36e9, ""),
                (74, "COMP",  "Compound",                 38.0,  -4.50,  0.08e9,    0.38e9, ""),
                (75, "YFI",   "yearn.finance",          6200.0,  -3.20,  0.04e9,    0.22e9, ""),
                (76, "SUSHI", "SushiSwap",                0.68,  -9.20,  0.09e9,    0.17e9, ""),
                (77, "1INCH", "1inch",                    0.21,  -6.80,  0.07e9,    0.19e9, ""),
                (78, "DYDX",  "dYdX",                     0.72,  -7.50,  0.10e9,    0.28e9, ""),
                (79, "GMX",   "GMX",                      18.4,  -4.10,  0.06e9,    0.18e9, ""),
                (80, "BLUR",  "Blur",                     0.12,  -9.80,  0.14e9,    0.29e9, ""),
                (81, "CFX",   "Conflux",                  0.08,  -5.20,  0.10e9,    0.32e9, ""),
                (82, "GALA",  "Gala",                    0.018,  -8.40,  0.12e9,    0.26e9, ""),
                (83, "IMX2",  "Immutable",                1.18,  -6.90,  0.19e9,    1.80e9, ""),
                (84, "MASK",  "Mask Network",              2.8,  -5.50,  0.05e9,    0.18e9, ""),
                (85, "SKL",   "SKALE",                   0.034,  -6.10,  0.06e9,    0.18e9, ""),
                (86, "API3",  "API3",                      1.4,  -4.80,  0.04e9,    0.14e9, ""),
                (87, "LRC",   "Loopring",                 0.12,  -6.30,  0.06e9,    0.18e9, ""),
                (88, "AUDIO", "Audius",                   0.11,  -7.20,  0.05e9,    0.16e9, ""),
                (89, "RAY",   "Raydium",                   2.2,  -5.80,  0.12e9,    0.58e9, ""),
                (90, "ORCA",  "Orca",                      2.8,  -4.60,  0.07e9,    0.22e9, ""),
                (91, "RUNE",  "THORChain",                 4.2,  -5.40,  0.18e9,    1.4e9,  ""),
                (92, "KSM",   "Kusama",                   18.0,  -4.80,  0.05e9,    0.29e9, ""),
                (93, "GLMR",  "Moonbeam",                 0.095, -5.30,  0.03e9,    0.12e9, ""),
                (94, "MINA",  "Mina Protocol",             0.38, -6.10,  0.05e9,    0.36e9, ""),
                (95, "RPL",   "Rocket Pool",              10.5,  -4.50,  0.06e9,    0.21e9, ""),
                (96, "STRX",  "Starknet",                  0.32, -8.20,  0.14e9,    0.78e9, ""),
                (97, "AGIX",  "SingularityNET",            0.44, -5.60,  0.09e9,    0.54e9, ""),
                (98, "FET",   "Fetch.ai",                  1.05, -7.10,  0.15e9,    0.86e9, ""),
                (99, "OCEAN", "Ocean Protocol",            0.38, -5.80,  0.06e9,    0.42e9, ""),
               (100, "ROSE",  "Oasis Network",            0.055, -6.30,  0.08e9,    0.33e9, ""),
            };
            _coins = seed.Select(x => new TradeCoinRow
            {
                Rank = x.Item1,
                Symbol = x.Item2,
                Name = x.Item3,
                Price = x.Item4,
                Chg24h = x.Item5,
                Vol24h = x.Item6,
                MarketCap = x.Item7,
                Id = x.Item8
            }).ToList();
        }

        // ── Trade view ────────────────────────────────────────────────────────
        private Panel BuildTradeView()
        {
            var pnl = new TradeBufferedPanel { BackColor = BG, Dock = DockStyle.Fill, Visible = false };

            // Back button bar
            var backBar = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 36, BackColor = BG2 }; backBar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG2);
                using var dp = new Pen(Border);
                g.DrawLine(dp, 0, 35, backBar.Width, 35);
                var f = new Font("Segoe UI", 9f);
                TextRenderer.DrawText(g, "◀  Markets", f, new Rectangle(10, 8, 120, 20), Gold,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, $"{_selectedCoin}/USDC",
                    new Font("Segoe UI", 9f, FontStyle.Bold),
                    new Rectangle(130, 8, 200, 20), TMain,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            };
            backBar.MouseClick += (s, e) => { if (e.X < 130) ShowCoinList(); };
            backBar.Cursor = Cursors.Hand;

            // Body
            var body = new TradeBufferedPanel { Dock = DockStyle.Fill, BackColor = BG };
            pnl.Controls.Add(body);
            pnl.Controls.Add(backBar);

            // Full-width chart (order book moved to bottom tabs)
            var pnlLeft = new TradeBufferedPanel { Dock = DockStyle.Fill, BackColor = BG };
            body.Controls.Add(pnlLeft);

            _candles = new List<OHLCV>();
            pnlChart = new CandleChartPanel(_candles) { Dock = DockStyle.Fill, BackColor = BG };
            // Apply any drawings that were loaded before the chart panel was built
            if (_pendingDrawings != null) { pnlChart.SetDrawings(_pendingDrawings); _pendingDrawings = null; }

            // ── Execution tab content panels (Fill, same slot as pnlChart) ──
            pnlTabTrade = BuildTradeTab();
            pnlTabHistory = BuildHistoryTab();
            pnlTabAnalysis = BuildAnalysisTab();
            pnlTabTrade.Dock = DockStyle.Fill;
            pnlTabHistory.Dock = DockStyle.Fill;
            pnlTabAnalysis.Dock = DockStyle.Fill;

            // ── Embedded left-tab panels ─────────────────────────────────────
            // Heatmap tab — SoSoValue with Heatmap pre-selected
            var sosoMarket = new SoSoValuePanel();
            sosoMarket.Dock = DockStyle.Fill;
            sosoMarket.Visible = false;
            _pnlEmbeddedMarket = sosoMarket;

            // AI Signals tab — SoSoValue with AI Signals pre-selected
            var sosoSignals = new SoSoValuePanel();
            sosoSignals.Dock = DockStyle.Fill;
            sosoSignals.Visible = false;
            _pnlEmbeddedSignals = sosoSignals;

            // News tab — SoSoValue with News pre-selected
            var sosoNews = new SoSoValuePanel();
            sosoNews.Dock = DockStyle.Fill;
            sosoNews.Visible = false;
            _pnlEmbeddedDashboard = sosoNews;

            // Education tab — AIEducatorPanel
            var eduPanel = new AIEducatorPanel();
            eduPanel.Dock = DockStyle.Fill;
            eduPanel.Visible = false;
            _pnlEmbeddedEducation = eduPanel;

            pnlLeft.Controls.Add(pnlTabAnalysis);
            pnlLeft.Controls.Add(pnlTabHistory);
            pnlLeft.Controls.Add(pnlTabTrade);
            pnlLeft.Controls.Add(_pnlEmbeddedEducation);
            pnlLeft.Controls.Add(_pnlEmbeddedDashboard);
            pnlLeft.Controls.Add(_pnlEmbeddedSignals);
            pnlLeft.Controls.Add(_pnlEmbeddedMarket);
            pnlLeft.Controls.Add(pnlChart);

            // After the panels are shown, activate the right SoSoValue tab
            sosoMarket.VisibleChanged += (s, e) => { if (sosoMarket.Visible) sosoMarket.ActivateTab("heatmap"); };
            sosoSignals.VisibleChanged += (s, e) => { if (sosoSignals.Visible) sosoSignals.ActivateTab("signals"); };
            sosoNews.VisibleChanged += (s, e) => { if (sosoNews.Visible) sosoNews.ActivateTab("news"); };

            // default: chart visible, others hidden
            pnlTabTrade.Visible = false;
            pnlTabHistory.Visible = false;
            pnlTabAnalysis.Visible = false;

            BuildTimeBar(pnlLeft);
            BuildChartTabBar(pnlLeft);
            BuildHeader(pnlLeft);

            return pnl;
        }

        // ── Ticker bar ───────────────────────────────────────────────────────
        private void BuildTickerBar()
        {
            pnlTickerBar = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 26, BackColor = Color.FromArgb(10, 12, 16) };
            pnlTickerBar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(Color.FromArgb(10, 12, 16));
                DrawTinyBtn(g, "$", new Rectangle(4, 3, 20, 18), false);
                DrawTinyBtn(g, "%", new Rectangle(26, 3, 20, 18), true);
                int x = 54;
                var f8b = new Font("Segoe UI", 8f, FontStyle.Bold);
                var f8 = new Font("Segoe UI", 8f);
                foreach (var (sym, price, chg) in _tickerData)
                {
                    var parts = sym.Split('/');
                    TextRenderer.DrawText(g, parts[0], f8b, new Point(x, 5), TMain);
                    x += TextRenderer.MeasureText(parts[0], f8b).Width - 2;
                    TextRenderer.DrawText(g, "/" + parts[1], f8, new Point(x, 5), TDim);
                    x += TextRenderer.MeasureText("/" + parts[1], f8).Width + 4;
                    var clr = chg >= 0 ? Green : Red;
                    string cs = $" {chg:+0.00;-0.00}%";
                    TextRenderer.DrawText(g, cs, f8, new Point(x, 5), clr);
                    x += TextRenderer.MeasureText(cs, f8).Width + 14;
                }
            };
            Controls.Add(pnlTickerBar);
        }

        private void DrawTinyBtn(Graphics g, string t, Rectangle r, bool active)
        {
            using var br = new SolidBrush(active ? Border : Color.Transparent);
            g.FillRectangle(br, r);
            using var p = new Pen(Border);
            g.DrawRectangle(p, r);
            TextRenderer.DrawText(g, t, new Font("Segoe UI", 7.5f), r, TDim,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // ── Header ───────────────────────────────────────────────────────────
        private void BuildHeader(Control parent)
        {
            pnlHeader = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 54, BackColor = BG2 };
            pnlHeader.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG2);
                int x = 10;

                // Star
                TextRenderer.DrawText(g, "★", new Font("Segoe UI", 12f), new Point(x, 15), Color.FromArgb(80, 80, 60)); x += 22;

                // Dynamic coin circle with symbol initial
                var coinClr = CoinColor(_selectedCoin);
                using (var br = new SolidBrush(coinClr))
                    g.FillEllipse(br, x, 14, 22, 22);
                string coinGlyph = _selectedCoin switch
                {
                    "BTC" => "₿",
                    "ETH" => "Ξ",
                    "DOGE" => "Ð",
                    "SOL" => "◎",
                    "XRP" => "✕",
                    "ADA" => "₳",
                    "LTC" => "Ł",
                    "BNB" => "B",
                    _ => _selectedCoin.Length > 0 ? _selectedCoin[0].ToString() : "?"
                };
                g.SmoothingMode = SmoothingMode.AntiAlias;
                TextRenderer.DrawText(g, coinGlyph, new Font("Segoe UI", 9f, FontStyle.Bold),
                    new Rectangle(x, 14, 22, 22),
                    coinClr.GetBrightness() > 0.5f ? Color.Black : Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                g.SmoothingMode = SmoothingMode.None;
                x += 28;

                // Clickable pair label (highlighted with subtle underline when hovered)
                string pairLabel = $"{_selectedCoin}/USDC";
                var fPair = new Font("Segoe UI", 10f, FontStyle.Bold);
                int pairW = TextRenderer.MeasureText(pairLabel, fPair).Width + 4;
                TextRenderer.DrawText(g, pairLabel, fPair, new Point(x, 10), TMain);
                // Search icon hint
                TextRenderer.DrawText(g, " ▾", new Font("Segoe UI", 8f), new Point(x + pairW, 13), Gold);
                // Store click region via tag
                pnlHeader.Tag = new Rectangle(x - 4, 6, pairW + 20, 28); // clickable zone for switcher
                x += pairW + 26;

                TextRenderer.DrawText(g, "⌕", new Font("Segoe UI", 9f), new Point(x, 10), TDim); x += 26;

                // Dynamic price (clickable)
                string priceStr = _price > 0 ? (_price < 1 ? $"{_price:F6}" : _price < 10 ? $"{_price:F4}" : $"{_price:N2}") : "---";
                var pClr = _chg24h >= 0 ? Green : Red;
                var fPrice2 = new Font("Segoe UI", 22f, FontStyle.Bold);
                var priceSz = TextRenderer.MeasureText(priceStr, fPrice2, new Size(9999, 60), TextFormatFlags.NoPadding);
                int priceW = priceSz.Width + 8;
                TextRenderer.DrawText(g, priceStr, fPrice2,
                    new Rectangle(x, 4, priceW, 46), pClr,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                x += priceW + 14;

                double chgAbs = _price * _chg24h / 100.0;
                DrawStat(g, "24H Change", $"{chgAbs:+N4;-N4} / {_chg24h:+0.00;-0.00}%", ref x, 8, _chg24h >= 0 ? Green : Red);
                DrawStat(g, "24H High", _high24h > 0 ? (_high24h < 1 ? $"{_high24h:F6}" : $"{_high24h:N2}") : "---", ref x, 8, TMain);
                DrawStat(g, "24H Low", _low24h > 0 ? (_low24h < 1 ? $"{_low24h:F6}" : $"{_low24h:N2}") : "---", ref x, 8, TMain);
                DrawStat(g, "24H Vol(USDC)", _vol24h > 0 ? FormatBig(_vol24h) : "---", ref x, 8, TMain);
                using var bp = new Pen(Border);
                g.DrawLine(bp, 0, 53, pnlHeader.Width, 53);
            };

            pnlHeader.Cursor = Cursors.Hand;
            pnlHeader.MouseClick += (s, e) =>
            {
                // Any click on header opens the coin switcher
                if (_switcherVisible) HideCoinSwitcher();
                else ShowCoinSwitcher(parent as Panel ?? pnlHeader.Parent as Panel);
            };

            parent.Controls.Add(pnlHeader);
        }

        // ── Coin Switcher Overlay ─────────────────────────────────────────────
        private void ShowCoinSwitcher(Panel? container)
        {
            if (_switcherOverlay != null) { HideCoinSwitcher(); return; }
            _switcherVisible = true;
            _switcherSearch = "";
            _switcherScroll = 0;
            _switcherFiltered = _coins.ToList();

            // Overlay container: fixed position inside pnlLeft (chart fill area)
            var overlay = new TradeBufferedPanel
            {
                BackColor = Color.FromArgb(18, 21, 27),
                Width = 420,
                Height = 520,
                Left = 4,
                Top = 4,
            };
            _switcherOverlay = overlay;

            // Border paint
            overlay.Paint += (s, e) =>
            {
                var g = e.Graphics;
                int w = overlay.Width;
                int h = overlay.Height;

                // Title bar
                using (var br = new SolidBrush(Color.FromArgb(22, 26, 33)))
                    g.FillRectangle(br, 0, 0, w, 34);
                TextRenderer.DrawText(g, "Switch Coin", new Font("Segoe UI", 9f, FontStyle.Bold),
                    new Point(12, 8), TMain);
                TextRenderer.DrawText(g, "✕", new Font("Segoe UI", 10f),
                    new Rectangle(w - 28, 6, 22, 22), TDim,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                // Search box bg
                using (var sbr = new SolidBrush(Color.FromArgb(28, 32, 42)))
                    g.FillRectangle(sbr, 8, 38, w - 16, 26);
                using (var sp = new Pen(Color.FromArgb(_switcherSearch.Length > 0 ? 180 : 60, Gold)))
                    g.DrawRectangle(sp, 8, 38, w - 16, 26);

                // Result count
                var src = _switcherFiltered;
                string countStr = src.Count > 0
                    ? (_switcherSearch.Length > 0 ? $"{src.Count} results" : $"Top {src.Count} coins")
                    : "No results";
                TextRenderer.DrawText(g, countStr, new Font("Segoe UI", 7.5f),
                    new Rectangle(8, 68, w - 16, 14), TDim, TextFormatFlags.Right);

                // Column headers
                int hdrY = 84;
                using (var hbr = new SolidBrush(Color.FromArgb(12, 15, 20)))
                    g.FillRectangle(hbr, 0, hdrY, w, 18);
                var fhdr = new Font("Segoe UI", 7.5f, FontStyle.Bold);
                TextRenderer.DrawText(g, "#", fhdr, new Rectangle(8, hdrY, 28, 18), TDim, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, "Coin", fhdr, new Rectangle(38, hdrY, 160, 18), TDim, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, "Price", fhdr, new Rectangle(200, hdrY, 90, 18), TDim, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, "24H%", fhdr, new Rectangle(295, hdrY, 80, 18), TDim, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                using (var dp = new Pen(Border))
                    g.DrawLine(dp, 0, hdrY + 18, w, hdrY + 18);

                // Coin rows
                int rowH = 36, startY = hdrY + 20;
                int maxVisible = (h - startY - 4) / rowH;
                int end = Math.Min(src.Count, _switcherScroll + maxVisible);
                int ry = startY;
                for (int i = _switcherScroll; i < end; i++)
                {
                    var c = src[i];
                    bool sel = c.Symbol == _selectedCoin;
                    bool alt = i % 2 == 0;

                    // Row bg
                    Color rowBg = sel
                        ? Color.FromArgb(45, Gold.R, Gold.G, Gold.B)
                        : (alt ? Color.FromArgb(18, 21, 27) : Color.FromArgb(22, 25, 32));
                    using (var rbr = new SolidBrush(rowBg))
                        g.FillRectangle(rbr, 0, ry, w, rowH);

                    if (sel)
                    {
                        using var ab = new SolidBrush(Gold);
                        g.FillRectangle(ab, 0, ry, 3, rowH);
                    }

                    // Coin circle
                    using (var cb = new SolidBrush(CoinColor(c.Symbol)))
                        g.FillEllipse(cb, 36, ry + 8, 18, 18);
                    TextRenderer.DrawText(g, c.Symbol.Length > 0 ? c.Symbol[0].ToString() : "?",
                        new Font("Segoe UI", 7.5f, FontStyle.Bold),
                        new Rectangle(36, ry + 8, 18, 18), Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                    // Rank
                    TextRenderer.DrawText(g, c.Rank.ToString(),
                        new Font("Segoe UI", 7.5f),
                        new Rectangle(8, ry + 10, 26, 16), TDim, TextFormatFlags.Right);

                    // Symbol + name
                    TextRenderer.DrawText(g, c.Symbol,
                        new Font("Segoe UI", 8.5f, FontStyle.Bold),
                        new Rectangle(60, ry + 4, 140, 15), sel ? Gold : TMain, TextFormatFlags.Left);
                    TextRenderer.DrawText(g, c.Name,
                        new Font("Segoe UI", 7.5f),
                        new Rectangle(60, ry + 20, 140, 13), TDim, TextFormatFlags.Left);

                    // Price
                    var pClr2 = c.Chg24h >= 0 ? Green : Red;
                    string ps2 = c.Price > 1000 ? $"${c.Price:N0}"
                               : c.Price > 1 ? $"${c.Price:F2}"
                               : $"${c.Price:F4}";
                    TextRenderer.DrawText(g, ps2, new Font("Segoe UI", 8f),
                        new Rectangle(200, ry + 10, 90, 16), TMain, TextFormatFlags.Right);

                    // 24h %
                    string chgStr = $"{c.Chg24h:+0.00;-0.00}%";
                    TextRenderer.DrawText(g, chgStr, new Font("Segoe UI", 8f),
                        new Rectangle(295, ry + 10, 80, 16), pClr2, TextFormatFlags.Right);

                    using var lp2 = new Pen(Color.FromArgb(18, 255, 255, 255));
                    g.DrawLine(lp2, 0, ry + rowH - 1, w, ry + rowH - 1);
                    ry += rowH;
                }

                // Outer border
                using (var op = new Pen(Color.FromArgb(55, 60, 78), 1))
                    g.DrawRectangle(op, 0, 0, w - 1, h - 1);

                // Shadow hint at bottom if more rows
                if (end < src.Count)
                {
                    using var fadeBr = new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Rectangle(0, h - 30, w, 30),
                        Color.Transparent,
                        Color.FromArgb(200, 18, 21, 27),
                        System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                    g.FillRectangle(fadeBr, 0, h - 30, w, 30);
                    TextRenderer.DrawText(g, $"▼ {src.Count - end} more · scroll to see",
                        new Font("Segoe UI", 7.5f),
                        new Rectangle(0, h - 18, w, 16), TDim,
                        TextFormatFlags.HorizontalCenter);
                }
            };

            // Search textbox
            var searchTb = new TextBox
            {
                Left = 14,
                Top = 42,
                Width = overlay.Width - 28,
                Height = 18,
                BackColor = Color.FromArgb(28, 32, 42),
                ForeColor = TMain,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9f),
            };
            searchTb.PlaceholderText = "🔍  Search symbol or name...";
            overlay.Controls.Add(searchTb);

            searchTb.TextChanged += (s, e) =>
            {
                _switcherSearch = searchTb.Text.Trim();
                _switcherScroll = 0;
                string q = _switcherSearch.ToLowerInvariant();
                _switcherFiltered = string.IsNullOrEmpty(q)
                    ? _coins.ToList()
                    : _coins.Where(c =>
                        c.Symbol.ToLowerInvariant().Contains(q) ||
                        c.Name.ToLowerInvariant().Contains(q)).ToList();
                overlay.Invalidate();
            };

            overlay.MouseClick += (s, e) =>
            {
                // Close button
                if (e.X >= overlay.Width - 28 && e.Y <= 34) { HideCoinSwitcher(); return; }

                // Row click
                int hdrY = 84, rowH = 36, startY = hdrY + 20;
                if (e.Y < startY) return;
                int idx = _switcherScroll + (e.Y - startY) / rowH;
                if (idx < 0 || idx >= _switcherFiltered.Count) return;
                var c = _switcherFiltered[idx];
                HideCoinSwitcher();
                ShowTradeView(c.Symbol, c.Id, c.Price, c.Chg24h);
            };

            overlay.MouseWheel += (s, e) =>
            {
                int rowH = 36, hdrY = 84, startY = hdrY + 20;
                int maxVisible = (overlay.Height - startY - 4) / rowH;
                int maxScroll = Math.Max(0, _switcherFiltered.Count - maxVisible);
                int delta = e.Delta > 0 ? -3 : 3;
                _switcherScroll = Math.Max(0, Math.Min(maxScroll, _switcherScroll + delta));
                overlay.Invalidate();
            };

            // Add to pnlLeft (the chart container)
            if (container != null)
            {
                container.Controls.Add(overlay);
                overlay.BringToFront();
            }
            searchTb.Focus();
        }

        private void HideCoinSwitcher()
        {
            if (_switcherOverlay == null) return;
            _switcherOverlay.Parent?.Controls.Remove(_switcherOverlay);
            _switcherOverlay.Dispose();
            _switcherOverlay = null;
            _switcherVisible = false;
        }

        private string FormatVol(double v)
        {
            if (v >= 1e9) return $"${v / 1e9:F2}B";
            if (v >= 1e6) return $"${v / 1e6:F2}M";
            if (v >= 1e3) return $"${v / 1e3:F2}K";
            return $"${v:F2}";
        }

        private void DrawStat(Graphics g, string lbl, string val, ref int x, int y, Color vc)
        {
            var fl = new Font("Segoe UI", 7.5f);
            var fv = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            TextRenderer.DrawText(g, lbl, fl, new Point(x, y), TDim);
            TextRenderer.DrawText(g, val, fv, new Point(x, y + 17), vc);
            x += Math.Max(TextRenderer.MeasureText(lbl, fl).Width,
                          TextRenderer.MeasureText(val, fv).Width) + 20;
        }

        // ── Chart tabs ───────────────────────────────────────────────────────
        private void BuildChartTabBar(Control parent)
        {
            // Left tabs (chart/content)  |  separator  |  Right tabs (execution)
            string[] leftTabs = { "Chart", "Heatmap", "AI Signals", "News", "Education" };
            string[] rightTabs = { "Trade", "History", "Analysis" };
            string[] allTabs = { "Chart", "Heatmap", "AI Signals", "News", "Education", "Trade", "History", "Analysis" };

            pnlChartTabs = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 34, BackColor = BG2 };
            pnlChartTabs.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG2);
                using var dp = new Pen(Border);
                g.DrawLine(dp, 0, 33, pnlChartTabs.Width, 33);
                int x = 12;
                var f = new Font("Segoe UI", 9f);
                var fb = new Font("Segoe UI", 9f, FontStyle.Bold);

                // Left tabs
                foreach (var t in leftTabs)
                {
                    bool active = t == _chartTab;
                    var fnt = active ? fb : f;
                    int tw = TextRenderer.MeasureText(t, fnt).Width;
                    TextRenderer.DrawText(g, t, fnt, new Point(x, 8), active ? TMain : TDim);
                    if (active) { using var gp = new Pen(Gold, 2); g.DrawLine(gp, x, 31, x + tw, 31); }
                    x += tw + 22;
                }

                // Separator
                x += 6;
                using (var sp = new Pen(Border)) g.DrawLine(sp, x, 7, x, 26);
                x += 14;

                // Right execution tabs — each with a subtle pill bg when active
                foreach (var t in rightTabs)
                {
                    bool active = t == _chartTab;
                    var fnt = active ? fb : f;
                    int tw = TextRenderer.MeasureText(t, fnt).Width;
                    int pad = 8;

                    Color accent = t == "Trade" ? Green
                                 : t == "History" ? Gold
                                 : Color.FromArgb(138, 99, 210); // purple for Analysis

                    if (active)
                    {
                        using var pillBr = new SolidBrush(Color.FromArgb(28, accent.R, accent.G, accent.B));
                        g.FillRectangle(pillBr, x - pad, 4, tw + pad * 2, 25);
                        using var pillP = new Pen(Color.FromArgb(90, accent.R, accent.G, accent.B));
                        g.DrawRectangle(pillP, x - pad, 4, tw + pad * 2, 25);
                        using var gp = new Pen(accent, 2);
                        g.DrawLine(gp, x, 31, x + tw, 31);
                    }
                    TextRenderer.DrawText(g, t, fnt, new Point(x, 8), active ? accent : TDim);
                    x += tw + pad * 2 + 10;
                }
            };

            pnlChartTabs.MouseClick += (s, e) =>
            {
                int x = 12;
                var f = new Font("Segoe UI", 9f);
                var fb = new Font("Segoe UI", 9f, FontStyle.Bold);

                string hit = null;

                // Left tabs
                foreach (var t in leftTabs)
                {
                    int w = TextRenderer.MeasureText(t, t == _chartTab ? fb : f).Width + 22;
                    if (e.X >= x && e.X <= x + w) { hit = t; break; }
                    x += w;
                }

                // Right tabs (skip separator width: 6+1+14=21)
                if (hit == null)
                {
                    x += 20;
                    foreach (var t in rightTabs)
                    {
                        int tw = TextRenderer.MeasureText(t, t == _chartTab ? fb : f).Width;
                        int bw = tw + 24;
                        if (e.X >= x - 8 && e.X <= x - 8 + bw) { hit = t; break; }
                        x += bw + 10;
                    }
                }

                if (hit == null) return;
                _chartTab = hit;
                pnlChartTabs.Invalidate();
                pnlTimebar.Visible = (hit == "Chart");

                // Toggle content visibility
                pnlChart.Visible = (hit == "Chart");
                _pnlEmbeddedMarket?.Invoke(() => { _pnlEmbeddedMarket.Visible = (hit == "Heatmap"); });
                _pnlEmbeddedSignals?.Invoke(() => { _pnlEmbeddedSignals.Visible = (hit == "AI Signals"); });
                _pnlEmbeddedDashboard?.Invoke(() => { _pnlEmbeddedDashboard.Visible = (hit == "News"); });
                _pnlEmbeddedEducation?.Invoke(() => { _pnlEmbeddedEducation.Visible = (hit == "Education"); });
                pnlTabTrade.Visible = (hit == "Trade");
                pnlTabHistory.Visible = (hit == "History");
                pnlTabAnalysis.Visible = (hit == "Analysis");

                // Live-refresh trade entry prices when switching to Trade tab
                if (hit == "Trade") RefreshTradeEntry();
                if (hit == "History") pnlTabHistory.Invalidate();
                if (hit == "Analysis") { pnlTabAnalysis.Invalidate(); RefreshAnalysisTab(); }
            };
            parent.Controls.Add(pnlChartTabs);
        }

        // ── Time bar ─────────────────────────────────────────────────────────
        private void BuildTimeBar(Control parent)
        {
            string[] tfs = { "1m", "5m", "15m", "30m", "1h", "4h", "1D", "1W", "1M", "3M", "6M", "1Y" };
            pnlTimebar = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 32, BackColor = Color.FromArgb(10, 12, 16) };
            pnlTimebar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(Color.FromArgb(10, 12, 16));
                var f = new Font("Segoe UI", 8.5f);
                var fb = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                int x = 10;
                TextRenderer.DrawText(g, "Time", f, new Point(x, 8), TDim);
                x += TextRenderer.MeasureText("Time", f).Width + 12;
                using (var sp = new Pen(Border)) g.DrawLine(sp, x, 6, x, 25);
                x += 10;
                foreach (var tf in tfs)
                {
                    bool active = tf == _timeframe;
                    var fnt = active ? fb : f;
                    int tw = TextRenderer.MeasureText(tf, fnt).Width;
                    int pad = 8;
                    int bw = tw + pad * 2;
                    if (active)
                    {
                        using var br = new SolidBrush(Color.FromArgb(50, Gold.R, Gold.G, Gold.B));
                        g.FillRectangle(br, x - pad, 4, bw, 24);
                        using var bp = new Pen(Color.FromArgb(120, Gold.R, Gold.G, Gold.B), 1);
                        g.DrawRectangle(bp, x - pad, 4, bw, 24);
                    }
                    TextRenderer.DrawText(g, tf, fnt, new Rectangle(x - pad, 4, bw, 24),
                        active ? Gold : TDim,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    x += bw + 6;
                }
                x += 6;
                using (var sp = new Pen(Border)) g.DrawLine(sp, x, 6, x, 25);
                x += 10;
                int toolsW = TextRenderer.MeasureText("Tools", f).Width + 16;
                using (var tbr = new SolidBrush(Color.FromArgb(25, 28, 35)))
                    g.FillRectangle(tbr, x, 5, toolsW, 22);
                using (var tp = new Pen(Border))
                    g.DrawRectangle(tp, x, 5, toolsW, 22);
                TextRenderer.DrawText(g, "Tools", f, new Rectangle(x, 5, toolsW, 22), TDim,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                x += toolsW + 8;
                int indW = TextRenderer.MeasureText("~ Indicators", f).Width + 16;
                using (var ibr = new SolidBrush(Color.FromArgb(25, 28, 35)))
                    g.FillRectangle(ibr, x, 5, indW, 22);
                using (var ip = new Pen(Border))
                    g.DrawRectangle(ip, x, 5, indW, 22);
                TextRenderer.DrawText(g, "~ Indicators", f, new Rectangle(x, 5, indW, 22), TDim,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                using var dp = new Pen(Border);
                g.DrawLine(dp, 0, 31, pnlTimebar.Width, 31);
            };
            pnlTimebar.MouseClick += (s, e) =>
            {
                var f = new Font("Segoe UI", 8.5f);
                var fb = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                int x = 10 + TextRenderer.MeasureText("Time", f).Width + 22;
                foreach (var tf in tfs)
                {
                    var fnt = tf == _timeframe ? fb : f;
                    int tw = TextRenderer.MeasureText(tf, fnt).Width;
                    int bw = tw + 16;
                    if (e.X >= x - 8 && e.X <= x - 8 + bw)
                    {
                        _timeframe = tf;
                        pnlTimebar.Invalidate();
                        _ = Task.Run(async () =>
                        {
                            await LoadKlinesForCoin(_selectedCoinId, _selectedCoin, _timeframe);
                            this.Invoke(() => {
                                pnlChart?.UpdateCandles(_candles);
                                pnlChart?.SetLivePrice(_price, _chg24h);
                            });
                        });
                        break;
                    }
                    x += bw + 6;
                }
                // Indicators button
                x += 6 + TextRenderer.MeasureText("Tools", f).Width + 16 + 8;
                int indW = TextRenderer.MeasureText("~ Indicators", f).Width + 16;
                if (e.X >= x && e.X <= x + indW) ShowIndicatorPicker();
            };
            parent.Controls.Add(pnlTimebar);
        }

        // ── Indicator picker popup ─────────────────────────────────────────────
        private void ShowIndicatorPicker()
        {
            if (pnlChart == null) return;
            var popup = new Form
            {
                Text = "Indicators",
                Size = new Size(280, 500),
                FormBorderStyle = FormBorderStyle.FixedToolWindow,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(20, 23, 28),
                ForeColor = Color.FromArgb(220, 220, 220),
                TopMost = true
            };

            var inds = new[]
            {
                "EMA (20)", "SMA (50)", "VWAP",
                "Bollinger Bands (20,2)", "RSI (14)", "MACD (12,26,9)",
                "ATR (14)", "Stochastic (14,3)", "Williams %R (14)",
                "ADX (14)", "Parabolic SAR", "Ichimoku Cloud",
            };
            var getToggle = new Func<bool>[]
            {
                () => pnlChart.ShowEMA,   () => pnlChart.ShowSMA,   () => pnlChart.ShowVWAP,
                () => pnlChart.ShowBB,    () => pnlChart.ShowRSI,   () => pnlChart.ShowMACD,
                () => pnlChart.ShowATR,   () => pnlChart.ShowStoch, () => pnlChart.ShowWillR,
                () => pnlChart.ShowADX,   () => pnlChart.ShowPSAR,  () => pnlChart.ShowIchimoku,
            };

            var checks = new CheckBox[inds.Length];
            int cy = 14;
            for (int idx = 0; idx < inds.Length; idx++)
            {
                int i = idx;
                var cb = new CheckBox
                {
                    Text = inds[i],
                    Checked = getToggle[i](),
                    Left = 14,
                    Top = cy,
                    Width = 240,
                    Height = 26,
                    ForeColor = Color.FromArgb(220, 220, 220),
                    FlatStyle = FlatStyle.Flat
                };
                cb.CheckedChanged += (s, e) =>
                {
                    switch (i)
                    {
                        case 0: pnlChart.ShowEMA = cb.Checked; break;
                        case 1: pnlChart.ShowSMA = cb.Checked; break;
                        case 2: pnlChart.ShowVWAP = cb.Checked; break;
                        case 3: pnlChart.ShowBB = cb.Checked; break;
                        case 4: pnlChart.ShowRSI = cb.Checked; break;
                        case 5: pnlChart.ShowMACD = cb.Checked; break;
                        case 6: pnlChart.ShowATR = cb.Checked; break;
                        case 7: pnlChart.ShowStoch = cb.Checked; break;
                        case 8: pnlChart.ShowWillR = cb.Checked; break;
                        case 9: pnlChart.ShowADX = cb.Checked; break;
                        case 10: pnlChart.ShowPSAR = cb.Checked; break;
                        case 11: pnlChart.ShowIchimoku = cb.Checked; break;
                    }
                    pnlChart.Invalidate();
                };
                popup.Controls.Add(cb);
                checks[idx] = cb;
                cy += 34;
            }

            var btnClose = new Button
            {
                Text = "Close",
                Left = 80,
                Top = cy + 8,
                Width = 100,
                Height = 28,
                BackColor = Color.FromArgb(38, 42, 52),
                ForeColor = Color.FromArgb(220, 220, 220),
                FlatStyle = FlatStyle.Flat
            };
            btnClose.Click += (s, e) => popup.Close();
            popup.Controls.Add(btnClose);
            popup.ShowDialog(this);
        }

        // ── Bottom panel (market intel + balances) ────────────────────────────
        private void BuildBottomPanelInto(Control parent)
        {
            string[] btabs = { "Balances", "Open Orders(0)", "Trade History",
                               "Funding History", "Order History", "Position History" };

            // Two sections: market intel (top, 160px) + balance table + tabs
            var pnlBot = new TradeBufferedPanel { Dock = DockStyle.Bottom, Height = 310, BackColor = BG2 };
            var sep = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 1, BackColor = Border };

            pnlBotTabs = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 34, BackColor = BG2 };
            pnlBotTabs.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG2);
                int x = 10;
                var f = new Font("Segoe UI", 8.5f);
                var fb = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                foreach (var t in btabs)
                {
                    bool active = t == _bottomTab;
                    var ft = active ? fb : f;
                    TextRenderer.DrawText(g, t, ft, new Point(x, 9), active ? TMain : TDim);
                    if (active)
                    {
                        using var p = new Pen(Gold, 2);
                        g.DrawLine(p, x, 32, x + TextRenderer.MeasureText(t, ft).Width, 32);
                    }
                    x += TextRenderer.MeasureText(t, f).Width + 16;
                }
                TextRenderer.DrawText(g, "↺", new Font("Segoe UI", 10f), new Point(pnlBotTabs.Width - 24, 6), TDim);
                using var dp = new Pen(Border);
                g.DrawLine(dp, 0, 33, pnlBotTabs.Width, 33);
            };
            pnlBotTabs.MouseClick += (s, e) =>
            {
                int x = 10;
                var f = new Font("Segoe UI", 8.5f);
                foreach (var t in btabs)
                {
                    int tw = TextRenderer.MeasureText(t, f).Width;
                    if (e.X >= x && e.X <= x + tw) { _bottomTab = t; pnlBotTabs.Invalidate(); pnlBalTable?.Invalidate(); break; }
                    x += tw + 16;
                }
            };

            pnlBalTable = new TradeBufferedPanel { Dock = DockStyle.Fill, BackColor = BG2 };
            pnlBalTable.Paint += DrawBalanceTable;

            // Market intelligence panel (top of the bottom drawer)
            pnlMarketIntel = BuildMarketIntelPanel();
            pnlMarketIntel.Dock = DockStyle.Top;
            pnlMarketIntel.Height = 160;

            pnlBot.Controls.Add(pnlBalTable);
            pnlBot.Controls.Add(pnlBotTabs);
            pnlBot.Controls.Add(sep);
            pnlBot.Controls.Add(pnlMarketIntel);
            parent.Controls.Add(pnlBot);
        }

        // ── Market intelligence panel ─────────────────────────────────────────
        private Panel BuildMarketIntelPanel()
        {
            string[] tabs = { "Gainers", "Losers", "Spikes", "24H Trades" };
            var pnl = new TradeBufferedPanel { BackColor = BG3 };
            pnl.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG3);
                int w = pnl.Width, h = pnl.Height;
                // Top border
                using (var bp = new Pen(Border)) g.DrawLine(bp, 0, 0, w, 0);

                // ── Tab row ───────────────────────────────────────────────────
                var f = new Font("Segoe UI", 8.5f);
                var fb = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                int tx = 10;
                foreach (var t in tabs)
                {
                    bool active = t == _marketIntelTab;
                    var ft = active ? fb : f;
                    TextRenderer.DrawText(g, t, ft, new Point(tx, 6), active ? TMain : TDim);
                    if (active)
                    {
                        using var gp = new Pen(Gold, 2);
                        g.DrawLine(gp, tx, 28, tx + TextRenderer.MeasureText(t, ft).Width, 28);
                    }
                    tx += TextRenderer.MeasureText(t, f).Width + 20;
                }
                using (var dp = new Pen(Border)) g.DrawLine(dp, 0, 30, w, 30);

                int y = 36;
                var fv = new Font("Segoe UI", 8f);

                // Column split: divide width into N columns for the selected data
                if (_marketIntelTab == "Gainers" || _marketIntelTab == "Losers")
                {
                    var data = _marketIntelTab == "Gainers" ? _topGainers : _topLosers;
                    // Header row
                    TextRenderer.DrawText(g, "Symbol", fv, new Point(10, y), TDim);
                    TextRenderer.DrawText(g, "Price", fv, new Point(110, y), TDim);
                    TextRenderer.DrawText(g, "24H%", fv, new Point(220, y), TDim);
                    TextRenderer.DrawText(g, "Chart ▸", fv, new Point(290, y), TDim);
                    y += 18;
                    using (var dp = new Pen(Border)) g.DrawLine(dp, 8, y - 2, w / 2 - 10, y - 2);
                    foreach (var (sym, chg, price) in data)
                    {
                        var clr = chg >= 0 ? Green : Red;
                        string ps = price > 1000 ? $"${price:N0}" : price > 1 ? $"${price:F2}" : $"${price:F4}";
                        TextRenderer.DrawText(g, sym, new Font("Segoe UI", 8.5f, FontStyle.Bold), new Point(10, y), TMain);
                        TextRenderer.DrawText(g, ps, fv, new Point(110, y), TMain);
                        TextRenderer.DrawText(g, $"{chg:+0.00;-0.00}%", fv, new Point(220, y), clr);
                        // Mini spark bar
                        int barMax = 80; int barH = 10;
                        double frac = Math.Min(1.0, Math.Abs(chg) / 15.0);
                        int bw2 = (int)(frac * barMax);
                        using (var br = new SolidBrush(Color.FromArgb(60, clr)))
                            g.FillRectangle(br, 290, y + 2, bw2, barH);
                        using (var bp2 = new Pen(Color.FromArgb(120, clr), 1))
                            g.DrawRectangle(bp2, 290, y + 2, bw2, barH);
                        y += 20;
                    }
                }
                else if (_marketIntelTab == "Spikes")
                {
                    TextRenderer.DrawText(g, "Symbol", fv, new Point(10, y), TDim);
                    TextRenderer.DrawText(g, "Vol Spike", fv, new Point(110, y), TDim);
                    TextRenderer.DrawText(g, "Intensity", fv, new Point(220, y), TDim);
                    y += 18;
                    using (var dp = new Pen(Border)) g.DrawLine(dp, 8, y - 2, w / 2 - 10, y - 2);
                    foreach (var (sym, spike) in _spikes)
                    {
                        TextRenderer.DrawText(g, sym, new Font("Segoe UI", 8.5f, FontStyle.Bold), new Point(10, y), TMain);
                        TextRenderer.DrawText(g, $"+{spike:F0}%", fv, new Point(110, y), Gold);
                        // Intensity bar
                        double frac = Math.Min(1.0, spike / 200.0);
                        int bw2 = (int)(frac * 120);
                        using (var br = new SolidBrush(Color.FromArgb(60, Gold)))
                            g.FillRectangle(br, 220, y + 2, bw2, 10);
                        using (var bp2 = new Pen(Color.FromArgb(160, Gold), 1))
                            g.DrawRectangle(bp2, 220, y + 2, bw2, 10);
                        y += 20;
                    }
                }
                else if (_marketIntelTab == "24H Trades")
                {
                    TextRenderer.DrawText(g, "Time", fv, new Point(10, y), TDim);
                    TextRenderer.DrawText(g, "Side", fv, new Point(80, y), TDim);
                    TextRenderer.DrawText(g, "Price", fv, new Point(130, y), TDim);
                    TextRenderer.DrawText(g, "Qty", fv, new Point(230, y), TDim);
                    y += 18;
                    using (var dp = new Pen(Border)) g.DrawLine(dp, 8, y - 2, w / 2 - 10, y - 2);
                    int shown = 0;
                    foreach (var (time, side, price, qty) in _recentTrades)
                    {
                        if (shown >= 5) break;
                        var clr = side == "Buy" ? Green : Red;
                        TextRenderer.DrawText(g, time.ToString("HH:mm:ss"), fv, new Point(10, y), TDim);
                        TextRenderer.DrawText(g, side, fv, new Point(80, y), clr);
                        TextRenderer.DrawText(g, $"{price:N0}", fv, new Point(130, y), TMain);
                        TextRenderer.DrawText(g, $"{qty:F4}", fv, new Point(230, y), TMain);
                        y += 20;
                        shown++;
                    }
                }

                // Right half: mini summary stats
                int rx = w / 2 + 10;
                int ry = 36;
                var fkv = new Font("Segoe UI", 8f);
                var fkvb = new Font("Segoe UI", 8f, FontStyle.Bold);
                TextRenderer.DrawText(g, "Portfolio Overview", fkvb, new Point(rx, ry), TMain); ry += 22;

                double totalUsd = _usdcBalance + (_btcBalance * (_price > 0 ? _price : 0));
                KV(g, "USDC Balance", $"${_usdcBalance:N2}", rx, ref ry, TMain, fkv);
                KV(g, "BTC Balance", $"{_btcBalance:F8}", rx, ref ry, TMain, fkv);
                KV(g, "BTC USD Value", $"${_btcBalance * (_price > 0 ? _price : 0):N2}", rx, ref ry, TMain, fkv);
                KV(g, "Total Value", $"${totalUsd:N2}", rx, ref ry, Gold, fkv);

                ry += 8;
                using (var dp = new Pen(Border)) g.DrawLine(dp, rx, ry, rx + 280, ry);
                ry += 10;
                TextRenderer.DrawText(g, "Market Summary", fkvb, new Point(rx, ry), TMain); ry += 22;
                KV(g, "BTC 24H High", _high24h > 0 ? $"${_high24h:N2}" : "---", rx, ref ry, TMain, fkv);
                KV(g, "BTC 24H Low", _low24h > 0 ? $"${_low24h:N2}" : "---", rx, ref ry, TMain, fkv);
                KV(g, "BTC 24H Vol", _vol24h > 0 ? FormatBig(_vol24h) : "---", rx, ref ry, TMain, fkv);

                // Vertical divider
                using (var dp = new Pen(Border)) g.DrawLine(dp, w / 2, 6, w / 2, h - 6);
            };

            pnl.MouseClick += (s, e) =>
            {
                string[] tabs2 = { "Gainers", "Losers", "Spikes", "24H Trades" };
                var f = new Font("Segoe UI", 8.5f);
                int tx = 10;
                foreach (var t in tabs2)
                {
                    int tw = TextRenderer.MeasureText(t, f).Width + 20;
                    if (e.Y <= 30 && e.X >= tx && e.X <= tx + tw)
                    { _marketIntelTab = t; pnl.Invalidate(); return; }
                    tx += tw;
                }
            };
            return pnl;
        }

        private void KV(Graphics g, string k, string v, int x, ref int y, Color vc, Font f)
        {
            TextRenderer.DrawText(g, k, f, new Point(x, y), TDim);
            TextRenderer.DrawText(g, v, f, new Point(x + 140, y), vc);
            y += 18;
        }

        // ── Balance table ─────────────────────────────────────────────────────
        private void DrawBalanceTable(object s, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BG2);
            int w = pnlBalTable.Width;

            int x0 = 10, x1 = 160, x2 = 330, x3 = 500, x4 = 670;
            var fh = new Font("Segoe UI", 8f);
            var fhB = new Font("Segoe UI", 8f, FontStyle.Bold);

            string[] hdrs = { "Coin", "Total Balance ↕", "USD Value ↕", "Available Balance ↕", "Action" };
            int[] hx = { x0, x1, x2, x3, x4 };
            for (int i = 0; i < hdrs.Length; i++)
                TextRenderer.DrawText(g, hdrs[i], fh, new Point(hx[i], 4), TDim);
            int uvW = TextRenderer.MeasureText("USD Value ↕", fh).Width;
            using (var up = new Pen(TMain, 1)) g.DrawLine(up, x2, 18, x2 + uvW, 18);
            using var dp = new Pen(Border); g.DrawLine(dp, 0, 22, w, 22);

            int cbX = w - 220;
            using (var cbp = new Pen(Border)) g.DrawRectangle(cbp, cbX, 4, 13, 13);
            TextRenderer.DrawText(g, "Hide Small Balances", fh, new Point(cbX + 18, 4), TDim);
            TextRenderer.DrawText(g, "↺", new Font("Segoe UI", 10f), new Point(w - 18, 2), TDim);

            int y = 30;
            // USDC row
            using (var gbr = new SolidBrush(Color.FromArgb(38, 161, 69))) g.FillEllipse(gbr, x0, y + 1, 14, 14);
            TextRenderer.DrawText(g, "$", fh, new Rectangle(x0, y + 1, 14, 14), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, "USDC (Spot)", new Font("Segoe UI", 8.5f), new Point(x0 + 18, y), TMain);
            TextRenderer.DrawText(g, $"{_usdcBalance:N2} USDC", fh, new Point(x1, y), TMain);
            TextRenderer.DrawText(g, $"${_usdcBalance:N2}", fh, new Point(x2, y), TMain);
            TextRenderer.DrawText(g, $"{_usdcBalance:N2}", fh, new Point(x3, y), TMain);
            TextRenderer.DrawText(g, "Transfer", fh, new Point(x4, y), TDim);
            TextRenderer.DrawText(g, "Deposit", fh, new Point(x4 + 65, y), Gold);
            TextRenderer.DrawText(g, "Withdraw", fh, new Point(x4 + 128, y), TDim);
            y += 22;

            // BTC row (only show if held)
            if (_btcBalance > 0)
            {
                double btcUsd = _price > 0 ? _btcBalance * _price : 0;
                using (var gbr = new SolidBrush(Gold)) g.FillEllipse(gbr, x0, y + 1, 14, 14);
                TextRenderer.DrawText(g, "₿", fh, new Rectangle(x0, y + 1, 14, 14), Color.Black,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, "BTC (Spot)", new Font("Segoe UI", 8.5f), new Point(x0 + 18, y), TMain);
                TextRenderer.DrawText(g, $"{_btcBalance:F8} BTC", fh, new Point(x1, y), TMain);
                TextRenderer.DrawText(g, $"${btcUsd:N2}", fh, new Point(x2, y), TMain);
                TextRenderer.DrawText(g, $"{_btcBalance:F8}", fh, new Point(x3, y), TMain);
                TextRenderer.DrawText(g, "Transfer", fh, new Point(x4, y), TDim);
                TextRenderer.DrawText(g, "Deposit", fh, new Point(x4 + 65, y), Gold);
                TextRenderer.DrawText(g, "Withdraw", fh, new Point(x4 + 128, y), TDim);
            }
            else
            {
                TextRenderer.DrawText(g, "No other balances. Fund your account to start trading.",
                    fh, new Point(x0, y + 4), TDim);
            }
        }

        // ── Order book panel ──────────────────────────────────────────────────
        private Panel BuildOrderBookPanel()
        {
            var pnl = new TradeBufferedPanel { BackColor = BG2 };
            pnl.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG2);
                int w = pnl.Width;
                int tx = 10;
                var fTab = new Font("Segoe UI", 9f, FontStyle.Bold);
                var fTabD = new Font("Segoe UI", 9f);
                foreach (var t in new[] { "Order Book", "Market Trades" })
                {
                    bool active = t == _bookTab;
                    var ft = active ? fTab : fTabD;
                    TextRenderer.DrawText(g, t, ft, new Point(tx, 8), active ? TMain : TDim);
                    if (active)
                    {
                        using var gp = new Pen(Gold, 2);
                        g.DrawLine(gp, tx, 30, tx + TextRenderer.MeasureText(t, ft).Width, 30);
                    }
                    tx += TextRenderer.MeasureText(t, fTabD).Width + 18;
                }
                using (var dp = new Pen(Border)) g.DrawLine(dp, 0, 32, w, 32);

                int iconY = 40;
                for (int i = 0; i < 3; i++)
                {
                    var r = new Rectangle(10 + i * 24, iconY, 20, 16);
                    bool sel = i == 0;
                    using var ibr = new SolidBrush(sel ? Color.FromArgb(50, 255, 255, 255) : Color.Transparent);
                    g.FillRectangle(ibr, r);
                    using var ip = new Pen(sel ? TMain : Border);
                    g.DrawRectangle(ip, r);
                    using var rp = new Pen(Color.FromArgb(180, Red.R, Red.G, Red.B), 1);
                    using var gp2 = new Pen(Color.FromArgb(180, Green.R, Green.G, Green.B), 1);
                    if (i == 0) { g.DrawLine(rp, r.X + 3, r.Y + 5, r.Right - 3, r.Y + 5); g.DrawLine(gp2, r.X + 3, r.Y + 10, r.Right - 3, r.Y + 10); }
                    else if (i == 1) { g.DrawLine(rp, r.X + 3, r.Y + 4, r.Right - 3, r.Y + 4); g.DrawLine(rp, r.X + 3, r.Y + 7, r.Right - 3, r.Y + 7); g.DrawLine(gp2, r.X + 3, r.Y + 10, r.Right - 3, r.Y + 10); g.DrawLine(gp2, r.X + 3, r.Y + 13, r.Right - 3, r.Y + 13); }
                    else { g.DrawLine(gp2, r.X + 3, r.Y + 4, r.Right - 3, r.Y + 4); g.DrawLine(gp2, r.X + 3, r.Y + 7, r.Right - 3, r.Y + 7); g.DrawLine(gp2, r.X + 3, r.Y + 10, r.Right - 3, r.Y + 10); g.DrawLine(gp2, r.X + 3, r.Y + 13, r.Right - 3, r.Y + 13); }
                }
                using var fdep = new Font("Segoe UI", 8f);
                TextRenderer.DrawText(g, "1  ▾", fdep, new Rectangle(w - 44, iconY, 40, 16), TDim, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

                int headerY = 62;
                using var fhdr = new Font("Segoe UI", 7.5f);
                TextRenderer.DrawText(g, "Price(USDC)", fhdr, new Rectangle(4, headerY, w / 3 - 4, 14), TDim, TextFormatFlags.Left);
                TextRenderer.DrawText(g, "Amount(BTC)", fhdr, new Rectangle(w / 3, headerY, w / 3, 14), TDim, TextFormatFlags.Right);
                TextRenderer.DrawText(g, "Total(BTC)", fhdr, new Rectangle(w * 2 / 3, headerY, w / 3 - 4, 14), TDim, TextFormatFlags.Right);
                using (var dp = new Pen(Border)) g.DrawLine(dp, 0, headerY + 15, w, headerY + 15);

                if (_asks.Length == 0 || _bids.Length == 0) return;

                int y = headerY + 18, rowH = 17;
                int col1 = 4, col2 = w / 3, col3 = w * 2 / 3, colW = w / 3 - 4;
                double maxT = 0;
                foreach (var (_, __, t) in _asks) if (t > maxT) maxT = t;
                foreach (var (_, __, t) in _bids) if (t > maxT) maxT = t;
                if (maxT == 0) maxT = 1;

                using var fPrice = new Font("Segoe UI", 8f, FontStyle.Bold);
                using var fVal = new Font("Segoe UI", 7.5f);

                foreach (var (price, amt, total) in _asks)
                {
                    double pct = total / maxT;
                    int barW = (int)((w - 4) * pct);
                    using var br = new SolidBrush(Color.FromArgb(30, Red.R, Red.G, Red.B));
                    g.FillRectangle(br, w - barW, y, barW, rowH - 1);
                    TextRenderer.DrawText(g, $"{price:N0}", fPrice, new Rectangle(col1, y, colW, rowH), Red, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(g, $"{amt:F5}", fVal, new Rectangle(col2, y, colW, rowH), TMain, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(g, $"{total:F5}", fVal, new Rectangle(col3, y, colW, rowH), TMain, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                    y += rowH;
                }

                using (var sbr = new SolidBrush(BG3)) g.FillRectangle(sbr, 0, y, w, 20);
                using var fsp = new Font("Segoe UI", 7.5f);
                TextRenderer.DrawText(g, "1", fsp, new Rectangle(col1, y + 2, 20, 16), TDim, TextFormatFlags.Left);
                TextRenderer.DrawText(g, "Spread", fsp, new Rectangle(col2 - 20, y + 2, 60, 16), TDim, TextFormatFlags.HorizontalCenter);
                TextRenderer.DrawText(g, "0.002%", fsp, new Rectangle(col3, y + 2, colW, 16), TDim, TextFormatFlags.Right);
                y += 22;

                foreach (var (price, amt, total) in _bids)
                {
                    double pct = total / maxT;
                    int barW = (int)((w - 4) * pct);
                    using var br = new SolidBrush(Color.FromArgb(30, Green.R, Green.G, Green.B));
                    g.FillRectangle(br, w - barW, y, barW, rowH - 1);
                    TextRenderer.DrawText(g, $"{price:N0}", fPrice, new Rectangle(col1, y, colW, rowH), Green, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(g, $"{amt:F5}", fVal, new Rectangle(col2, y, colW, rowH), TMain, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(g, $"{total:F5}", fVal, new Rectangle(col3, y, colW, rowH), TMain, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                    y += rowH;
                }
            };
            pnl.MouseClick += (s, e) =>
            {
                var f = new Font("Segoe UI", 9f);
                int tx = 10;
                foreach (var t in new[] { "Order Book", "Market Trades" })
                {
                    int tw = TextRenderer.MeasureText(t, f).Width + 18;
                    if (e.Y <= 32 && e.X >= tx && e.X <= tx + tw) { _bookTab = t; pnl.Invalidate(); return; }
                    tx += tw;
                }
            };
            return pnl;
        }

        // ════════════════════════════════════════════════════════════════════
        //  TRADE TAB  — Binance-style order entry + live position monitor
        // ════════════════════════════════════════════════════════════════════
        private string _marginMode = "Cross";   // Cross | Isolated
        private bool _tpSlEnabled = false;
        private bool _reduceOnly = false;
        private double _sliderPct = 0;          // 0..1 slider position

        private Panel BuildTradeTab()
        {
            var pnl = new TradeBufferedPanel { BackColor = BG, Visible = false };


            // ── Left: Order Entry (300px) ────────────────────────────────────
            var pnlEntry = new TradeBufferedPanel { Dock = DockStyle.Left, Width = 300, BackColor = BG };

            _pnlTradeEntry = pnlEntry;

            // ── Right: Open Positions ─────────────────────────────────────────
            var pnlPositions = new TradeBufferedPanel { Dock = DockStyle.Fill, BackColor = BG };

            _pnlPositions = pnlPositions;

            // ════════════════════════════════════════════════════════════════
            //  ORDER TYPE tabs: Market | Limit | Advanced ▾
            // ════════════════════════════════════════════════════════════════
            string[] orderTypes = { "Market", "Limit", "Advanced" };
            var pnlOTBar = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 38, BackColor = Color.FromArgb(10, 12, 16) };

            pnlOTBar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(Color.FromArgb(10, 12, 16));
                int x = 8;
                var f = new Font("Segoe UI", 8.5f);
                var fb = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                foreach (var t in orderTypes)
                {
                    bool act = t == _orderType;
                    string lbl = t == "Advanced" ? "Advanced ▾" : t;
                    int tw = TextRenderer.MeasureText(lbl, act ? fb : f).Width + 14;
                    if (act)
                    {
                        using var br = new SolidBrush(Color.FromArgb(28, 32, 42));
                        g.FillRectangle(br, x, 6, tw, 26);
                        using var bp = new Pen(Color.FromArgb(60, 65, 80));
                        g.DrawRectangle(bp, x, 6, tw, 26);
                    }
                    TextRenderer.DrawText(g, lbl, act ? fb : f,
                        new Rectangle(x, 6, tw, 26), act ? TMain : TDim,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    x += tw + 4;
                }
                // Help icon
                TextRenderer.DrawText(g, "?", new Font("Segoe UI", 8f),
                    new Rectangle(pnlOTBar.Width - 26, 8, 20, 22),
                    Color.FromArgb(60, 65, 80), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                using (var cp = new Pen(Color.FromArgb(60, 65, 80)))
                    g.DrawEllipse(cp, pnlOTBar.Width - 26, 8, 20, 20);
            };
            pnlOTBar.MouseClick += (s, e) =>
            {
                int x = 8;
                var f = new Font("Segoe UI", 8.5f);
                foreach (var t in orderTypes)
                {
                    string lbl = t == "Advanced" ? "Advanced ▾" : t;
                    int tw = TextRenderer.MeasureText(lbl, f).Width + 14;
                    if (e.X >= x && e.X <= x + tw)
                    {
                        if (t == "Advanced")
                        {
                            ShowAdvancedMenu(pnlOTBar);
                            return;
                        }
                        _orderType = t;
                        _tbPriceManuallyEdited = false;
                        pnlOTBar.Invalidate();
                        RebuildOrderEntryBody(pnlEntry, pnlOTBar);
                        break;
                    }
                    x += tw + 4;
                }
            };

            // ════════════════════════════════════════════════════════════════
            //  MARGIN MODE + LEVERAGE row
            // ════════════════════════════════════════════════════════════════
            var pnlMargRow = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 38, BackColor = BG2 };

            pnlMargRow.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG2);
                var f = new Font("Segoe UI", 8.5f);
                // Cross/Isolated dropdown
                int btnW = 110, btnH = 26;
                using (var br = new SolidBrush(Color.FromArgb(26, 30, 40)))
                    g.FillRectangle(br, 8, 6, btnW, btnH);
                using (var bp = new Pen(Color.FromArgb(55, 60, 75)))
                    g.DrawRectangle(bp, 8, 6, btnW, btnH);
                TextRenderer.DrawText(g, $"{_marginMode}  ▾", f,
                    new Rectangle(8, 6, btnW, btnH), TMain,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                // Leverage dropdown
                int lvgX = 8 + btnW + 8;
                using (var br = new SolidBrush(Color.FromArgb(26, 30, 40)))
                    g.FillRectangle(br, lvgX, 6, 80, btnH);
                using (var bp = new Pen(Color.FromArgb(55, 60, 75)))
                    g.DrawRectangle(bp, lvgX, 6, 80, btnH);
                TextRenderer.DrawText(g, $"{_leverage}x  ▾", f,
                    new Rectangle(lvgX, 6, 80, btnH), Gold,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            pnlMargRow.MouseClick += (s, e) =>
            {
                if (e.X >= 8 && e.X <= 118)
                {
                    _marginMode = _marginMode == "Cross" ? "Isolated" : "Cross";
                    pnlMargRow.Invalidate();
                }
                else if (e.X >= 126 && e.X <= 206)
                    ShowLeverageMenu(pnlMargRow);
            };

            // ════════════════════════════════════════════════════════════════
            //  BUY / SELL toggle
            // ════════════════════════════════════════════════════════════════
            var pnlSideBar = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 36, BackColor = BG };

            pnlSideBar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG);
                int half = pnlSideBar.Width / 2 - 2;
                bool isBuy = _orderSide == "Buy";
                // Buy button
                using (var br = new SolidBrush(isBuy ? Color.FromArgb(2, 155, 95) : Color.FromArgb(26, 30, 40)))
                    g.FillRectangle(br, 8, 4, half, 28);
                if (!isBuy)
                    using (var bp = new Pen(Color.FromArgb(45, 50, 65))) g.DrawRectangle(bp, 8, 4, half, 28);
                // Sell button
                using (var br = new SolidBrush(!isBuy ? Color.FromArgb(210, 55, 75) : Color.FromArgb(26, 30, 40)))
                    g.FillRectangle(br, 10 + half, 4, half, 28);
                if (isBuy)
                    using (var bp = new Pen(Color.FromArgb(45, 50, 65))) g.DrawRectangle(bp, 10 + half, 4, half, 28);
                var fb = new Font("Segoe UI", 9f, FontStyle.Bold);
                TextRenderer.DrawText(g, "Buy", fb, new Rectangle(8, 4, half, 28),
                    isBuy ? Color.White : TDim, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, "Sell", fb, new Rectangle(10 + half, 4, half, 28),
                    !isBuy ? Color.White : TDim, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            pnlSideBar.MouseClick += (s, e) =>
            {
                _orderSide = e.X < pnlSideBar.Width / 2 ? "Buy" : "Sell";
                pnlSideBar.Invalidate();
                if (_pnlBtnPanel != null) _pnlBtnPanel.Invalidate();
            };

            // ════════════════════════════════════════════════════════════════
            //  CURRENT POSITION + AVAILABLE row
            // ════════════════════════════════════════════════════════════════
            var pnlInfoRow = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 42, BackColor = BG };

            _pnlAvailBar = pnlInfoRow;
            pnlInfoRow.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG);
                var f = new Font("Segoe UI", 8f);
                var fb = new Font("Segoe UI", 8f, FontStyle.Bold);
                int w = pnlInfoRow.Width;
                TextRenderer.DrawText(g, "Current Position", f, new Point(10, 4), TDim);
                TextRenderer.DrawText(g, $"0.00 {_selectedCoin}", f,
                    new Rectangle(0, 4, w - 10, 16), TDim, TextFormatFlags.Right);
                TextRenderer.DrawText(g, "Available to Trade", f, new Point(10, 22), TDim);
                // Underline "Available to Trade"
                var availSz = TextRenderer.MeasureText("Available to Trade", f);
                using (var up = new Pen(TDim, 1) { DashStyle = DashStyle.Dot })
                    g.DrawLine(up, 10, 22 + availSz.Height - 2, 10 + availSz.Width, 22 + availSz.Height - 2);
                TextRenderer.DrawText(g, $"{_usdcBalance:N2} USDC", fb,
                    new Rectangle(0, 22, w - 10, 16), TMain, TextFormatFlags.Right);
            };

            // ════════════════════════════════════════════════════════════════
            //  SCROLLABLE BODY (price, amount, slider, options, TP/SL, btn, footer)
            // ════════════════════════════════════════════════════════════════
            var body = new TradeBufferedPanel { Dock = DockStyle.Fill, BackColor = BG, AutoScroll = true };

            // Build the scrollable content panel
            _orderBodyPanel = body;
            BuildOrderBody(body);

            // ── Stack everything
            pnlEntry.Controls.Add(body);
            pnlEntry.Controls.Add(pnlInfoRow);
            pnlEntry.Controls.Add(pnlSideBar);
            pnlEntry.Controls.Add(pnlMargRow);
            pnlEntry.Controls.Add(pnlOTBar);

            // ── Right: Live open positions ─────────────────────────────────────
            pnlPositions.Paint += (s, e) => DrawOpenPositions(e.Graphics, pnlPositions);
            pnlPositions.MouseClick += (s, e) => HandlePositionClick(e, pnlPositions);

            // ── Demo Wallet Manager (docked bottom of positions panel) ─────────
            var pnlWallet = BuildDemoWalletPanel();
            pnlWallet.Dock = DockStyle.Bottom;
            pnlPositions.Controls.Add(pnlWallet);

            pnl.Controls.Add(pnlPositions);
            pnl.Controls.Add(pnlEntry);
            return pnl;
        }

        // ── Advanced order type menu ──────────────────────────────────────────
        private void ShowAdvancedMenu(Control anchor)
        {
            var menu = new ContextMenuStrip
            {
                BackColor = Color.FromArgb(22, 26, 33),
                ForeColor = TMain,
                ShowImageMargin = false,
                Font = new Font("Segoe UI", 9f)
            };
            foreach (var opt in new[] { "Stop Market", "Stop Limit", "Take Limit", "Take Market" })
            {
                var item = new ToolStripMenuItem(opt) { BackColor = Color.FromArgb(22, 26, 33), ForeColor = TMain };
                item.Click += (s, e) =>
                {
                    _orderType = opt;
                    _tbPriceManuallyEdited = false;
                    anchor.Invalidate();
                    RebuildOrderEntryBody(_pnlTradeEntry!, anchor);
                };
                menu.Items.Add(item);
            }
            menu.Show(anchor, new Point(0, anchor.Height));
        }

        // ── Leverage menu ─────────────────────────────────────────────────────
        private void ShowLeverageMenu(Control anchor)
        {
            var menu = new ContextMenuStrip
            {
                BackColor = Color.FromArgb(22, 26, 33),
                ForeColor = TMain,
                ShowImageMargin = false,
                Font = new Font("Segoe UI", 9f)
            };
            foreach (var lv in new[] { 1, 2, 3, 5, 10, 15, 20, 25, 50, 75, 100 })
            {
                var lvCopy = lv;
                var item = new ToolStripMenuItem($"{lv}x") { BackColor = Color.FromArgb(22, 26, 33), ForeColor = lv == _leverage ? Gold : TMain };
                item.Click += (s, e) =>
                {
                    _leverage = lvCopy;
                    anchor.Invalidate();
                    if (_pnlSummaryPanel != null) _pnlSummaryPanel.Invalidate();
                };
                menu.Items.Add(item);
            }
            menu.Show(anchor, new Point(0, anchor.Height));
        }

        // ── Panel refs used by BuildOrderBody ─────────────────────────────────
        private Panel? _orderBodyPanel;
        private Panel? _pnlBtnPanel;

        private void RebuildOrderEntryBody(Panel entryPanel, Control tabBar)
        {
            // Find the body Fill panel and rebuild it
            if (_orderBodyPanel != null)
            {
                _orderBodyPanel.Controls.Clear();
                BuildOrderBody(_orderBodyPanel);
            }
            tabBar.Invalidate();
        }

        private void BuildOrderBody(Panel body)
        {
            body.Controls.Clear();

            // ── Price row (hidden for Market orders) ──────────────────────────
            bool showPrice = _orderType == "Limit" || _orderType == "Stop Limit" ||
                             _orderType == "Take Limit" || _orderType == "Stop Market" ||
                             _orderType == "Take Market";

            if (_orderType != "Market")
            {
                var pnlPriceRow = MakeInputRow("Price (USDC)", "", out _tbPrice);
                if (_price > 0 && !_tbPriceManuallyEdited)
                    _tbPrice.Text = _price.ToString("F2");
                _tbPrice.KeyPress += (s, e) => { _tbPriceManuallyEdited = true; };
                _tbPrice.DoubleClick += (s, e) =>
                {
                    _tbPriceManuallyEdited = false;
                    _tbPrice.Text = _price > 0 ? _price.ToString("F2") : "";
                };
                body.Controls.Add(pnlPriceRow);
            }
            else
            {
                _tbPrice = null;
            }

            // ── Amount row ────────────────────────────────────────────────────
            var pnlQtyRow = MakeInputRowWithDropdown("Amount", _selectedCoin, out _tbQty);
            EventHandler recalc = (s, e) =>
            {
                if (_pnlSummaryPanel != null) _pnlSummaryPanel.Invalidate();
            };
            if (_tbPrice != null) _tbPrice.TextChanged += recalc;
            _tbQty.TextChanged += recalc;
            body.Controls.Add(pnlQtyRow);

            // ── Slider row ────────────────────────────────────────────────────
            var pnlSlider = BuildSliderRow();
            body.Controls.Add(pnlSlider);

            // ── Reduce Only checkbox ──────────────────────────────────────────
            var pnlOptions = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 32, BackColor = BG };

            pnlOptions.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG);
                var f = new Font("Segoe UI", 8.5f);
                // Reduce Only checkbox
                int cbSize = 14;
                using (var bp = new Pen(Color.FromArgb(80, 85, 100)))
                    g.DrawRectangle(bp, 10, 9, cbSize, cbSize);
                if (_reduceOnly)
                {
                    using var cp = new Pen(Green, 2);
                    g.DrawLine(cp, 12, 16, 15, 19);
                    g.DrawLine(cp, 15, 19, 22, 11);
                    using var cbr = new SolidBrush(Color.FromArgb(30, Green));
                    g.FillRectangle(cbr, 10, 9, cbSize, cbSize);
                }
                TextRenderer.DrawText(g, "Reduce Only", f, new Point(28, 8), TDim);

                // TIF / GTC or IOC label (right side)
                string tifLabel = _orderType == "Market" ? "TIF  IOC" : "TIF  GTC";
                TextRenderer.DrawText(g, tifLabel, f,
                    new Rectangle(0, 8, pnlOptions.Width - 10, 16), TDim, TextFormatFlags.Right);
            };
            pnlOptions.MouseClick += (s, e) =>
            {
                if (e.X < 120) { _reduceOnly = !_reduceOnly; pnlOptions.Invalidate(); }
            };
            body.Controls.Add(pnlOptions);

            // ── TP/SL checkbox + expandable section ───────────────────────────
            var pnlTpSlHeader = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 32, BackColor = BG };

            Panel? pnlTpSlBody = null;

            pnlTpSlHeader.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG);
                var f = new Font("Segoe UI", 8.5f);
                int cbSize = 14;
                using (var bp = new Pen(Color.FromArgb(80, 85, 100)))
                    g.DrawRectangle(bp, 10, 9, cbSize, cbSize);
                if (_tpSlEnabled)
                {
                    using var cp = new Pen(Green, 2);
                    g.DrawLine(cp, 12, 16, 15, 19);
                    g.DrawLine(cp, 15, 19, 22, 11);
                    using var cbr = new SolidBrush(Color.FromArgb(30, Green));
                    g.FillRectangle(cbr, 10, 9, cbSize, cbSize);
                }
                TextRenderer.DrawText(g, "Take Profit / Stop Loss", f, new Point(28, 8), _tpSlEnabled ? TMain : TDim);
            };

            pnlTpSlHeader.MouseClick += (s, e) =>
            {
                _tpSlEnabled = !_tpSlEnabled;
                pnlTpSlHeader.Invalidate();
                if (pnlTpSlBody != null)
                    pnlTpSlBody.Visible = _tpSlEnabled;
            };
            body.Controls.Add(pnlTpSlHeader);

            // TP/SL expandable body
            pnlTpSlBody = BuildTpSlBody();
            pnlTpSlBody.Visible = _tpSlEnabled;
            body.Controls.Add(pnlTpSlBody);

            // ── Order button ──────────────────────────────────────────────────
            var pnlBtn = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 46, BackColor = BG };

            _pnlBtnPanel = pnlBtn;
            pnlBtn.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG);
                bool isBuy = _orderSide == "Buy";
                double bal = _usdcBalance;
                double pr = _orderType == "Market" ? _price :
                            (double.TryParse(_tbPrice?.Text, out double pp) ? pp : 0);
                double qty = double.TryParse(_tbQty?.Text, out double qq) ? qq : 0;
                double cost = pr * qty;

                // For leveraged trades, check if we have enough margin, not full cost
                double marginRequired = cost / Math.Max(_leverage, 1);
                bool insufficient = cost > 0 && _usdcBalance < (marginRequired * 1.001);

                Color btnClr = insufficient ? Color.FromArgb(50, 55, 70)
                             : isBuy ? Color.FromArgb(2, 155, 95)
                             : Color.FromArgb(210, 55, 75);
                using var br = new SolidBrush(btnClr);
                g.FillRectangle(br, 8, 6, pnlBtn.Width - 16, 34);
                var fb = new Font("Segoe UI", 10f, FontStyle.Bold);
                string lbl = insufficient ? "Insufficient Balance"
                           : isBuy ? $"Buy / Long  {_selectedCoin}"
                           : $"Sell / Short  {_selectedCoin}";
                TextRenderer.DrawText(g, lbl, fb,
                    new Rectangle(8, 6, pnlBtn.Width - 16, 34),
                    insufficient ? TDim : Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            pnlBtn.Cursor = Cursors.Hand;
            pnlBtn.MouseClick += (s, e) =>
            {
                PlaceOrder();
                pnlBtn.Invalidate();
                if (_pnlAvailBar != null) _pnlAvailBar.Invalidate();
                if (_pnlSummaryPanel != null) _pnlSummaryPanel.Invalidate();
            };
            body.Controls.Add(pnlBtn);

            // ── Footer summary ────────────────────────────────────────────────
            var pnlFooter = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 88, BackColor = BG };

            _pnlSummaryPanel = pnlFooter;
            pnlFooter.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG);
                int w = pnlFooter.Width;
                var f = new Font("Segoe UI", 8f);
                var fb = new Font("Segoe UI", 8f, FontStyle.Bold);

                double pr = _orderType == "Market" ? _price :
                            (double.TryParse(_tbPrice?.Text, out double pp) ? pp : _price);
                double qty = double.TryParse(_tbQty?.Text, out double qq) ? qq : 0;
                double orderVal = pr * qty;
                double marginReq = pr > 0 && qty > 0 ? orderVal / Math.Max(_leverage, 1) : 0;
                double liqPr = 0;
                if (pr > 0 && qty > 0 && _leverage > 1)
                    liqPr = _orderSide == "Buy"
                        ? pr * (1 - 1.0 / _leverage + 0.005)
                        : pr * (1 + 1.0 / _leverage - 0.005);
                double feeRate = 0.0004; // 0.04%
                double makerRate = 0.00012; // 0.012%
                double fee = orderVal * feeRate;

                void Row(string k, string v, Color vc, int y)
                {
                    TextRenderer.DrawText(g, k, f, new Point(10, y), TDim);
                    TextRenderer.DrawText(g, v, fb, new Rectangle(0, y, w - 10, 16), vc, TextFormatFlags.Right);
                }

                Row("Order Value", orderVal > 0 ? $"{orderVal:F2} USDC" : "0.00 USDC", TMain, 6);
                Row("Margin Required", marginReq > 0 ? $"{marginReq:F2} USDC" : "0.00 USDC", TMain, 24);
                Row("Liquidation Price", liqPr > 0 ? $"{liqPr:N2} USDC" : "-- USDC", liqPr > 0 ? Red : TDim, 42);
                Row("Fees", $"⚡ {feeRate * 100:F2}% / {makerRate * 100:F3}%", TDim, 60);

                using var sp = new Pen(Color.FromArgb(28, 32, 42));
                g.DrawLine(sp, 0, 0, w, 0);
            };
            body.Controls.Add(pnlFooter);
        }

        // ── Slider row ────────────────────────────────────────────────────────
        private Panel BuildSliderRow()
        {
            var pnl = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 52, BackColor = BG };

            string[] marks = { "0%", "25%", "50%", "75%", "100%" };
            double[] markVals = { 0, 0.25, 0.5, 0.75, 1.0 };
            bool dragging = false;

            void SetSlider(int mouseX, int w)
            {
                int trackLeft = 14, trackRight = w - 14;
                double frac = Math.Clamp((double)(mouseX - trackLeft) / (trackRight - trackLeft), 0, 1);
                // Snap to nearest mark
                double nearest = markVals.OrderBy(v => Math.Abs(v - frac)).First();
                if (Math.Abs(frac - nearest) < 0.06) frac = nearest;
                _sliderPct = frac;
                // Update qty: leverage multiplies the buying power
                double pr = _orderType == "Market" ? _price :
                            (double.TryParse(_tbPrice?.Text, out double pp) ? pp : _price);
                if (pr > 0 && _tbQty != null)
                {
                    double leverage = Math.Max(_leverage, 1);
                    _tbQty.Text = (_usdcBalance * frac * leverage / pr).ToString("F6");
                }
                pnl.Invalidate();
            }

            pnl.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG);
                int w = pnl.Width;
                int trackY = 16, trackLeft = 14, trackRight = w - 14;
                int trackW = trackRight - trackLeft;

                // Track background
                using (var tbr = new SolidBrush(Color.FromArgb(40, 45, 58)))
                    g.FillRectangle(tbr, trackLeft, trackY - 2, trackW, 5);
                // Track fill
                int fillW = (int)(trackW * _sliderPct);
                if (fillW > 0)
                    using (var fbr = new SolidBrush(Color.FromArgb(240, 185, 11)))
                        g.FillRectangle(fbr, trackLeft, trackY - 2, fillW, 5);
                // Thumb
                int thumbX = trackLeft + fillW;
                using (var tbr2 = new SolidBrush(Color.White))
                    g.FillEllipse(tbr2, thumbX - 6, trackY - 5, 11, 11);
                using (var tp = new Pen(Color.FromArgb(240, 185, 11), 2))
                    g.DrawEllipse(tp, thumbX - 6, trackY - 5, 11, 11);

                // Tick marks + labels
                var f = new Font("Segoe UI", 7f);
                for (int i = 0; i < marks.Length; i++)
                {
                    int tx = trackLeft + (int)(markVals[i] * trackW);
                    using (var mp = new Pen(Color.FromArgb(60, 65, 80), 1))
                        g.DrawLine(mp, tx, trackY + 4, tx, trackY + 8);
                    TextRenderer.DrawText(g, marks[i], f,
                        new Point(tx - (i == 0 ? 0 : i == marks.Length - 1 ? 20 : 10), trackY + 10),
                        TDim);
                }
                // Percentage input box on right
                var finput = new Font("Segoe UI", 8f);
                using (var ibr = new SolidBrush(Color.FromArgb(26, 30, 40)))
                    g.FillRectangle(ibr, w - 46, trackY - 8, 36, 20);
                using (var ip = new Pen(Color.FromArgb(55, 60, 75)))
                    g.DrawRectangle(ip, w - 46, trackY - 8, 36, 20);
                TextRenderer.DrawText(g, $"{(int)(_sliderPct * 100)}", finput,
                    new Rectangle(w - 46, trackY - 8, 26, 20), TMain,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, "%", finput, new Point(w - 18, trackY - 7), TDim);
            };

            pnl.MouseDown += (s, e) => { dragging = true; SetSlider(e.X, pnl.Width); };
            pnl.MouseMove += (s, e) => { if (dragging) SetSlider(e.X, pnl.Width); };
            pnl.MouseUp += (s, e) => { dragging = false; };
            pnl.MouseClick += (s, e) =>
            {
                // Click on mark labels
                int w = pnl.Width;
                int trackLeft = 14, trackRight = w - 14, trackW = trackRight - trackLeft;
                int trackY = 16;
                double[] markVals2 = { 0, 0.25, 0.5, 0.75, 1.0 };
                for (int i = 0; i < markVals2.Length; i++)
                {
                    int tx = trackLeft + (int)(markVals2[i] * trackW);
                    if (Math.Abs(e.X - tx) < 14 && e.Y > trackY + 4)
                    {
                        _sliderPct = markVals2[i];
                        double pr = _orderType == "Market" ? _price :
                                    (double.TryParse(_tbPrice?.Text, out double pp) ? pp : _price);
                        if (pr > 0 && _tbQty != null)
                        {
                            double leverage = Math.Max(_leverage, 1);
                            _tbQty.Text = (_usdcBalance * _sliderPct * leverage / pr).ToString("F6");
                        }
                        pnl.Invalidate();
                        break;
                    }
                }
            };
            return pnl;
        }

        // ── TP/SL expandable body ─────────────────────────────────────────────
        private Panel BuildTpSlBody()
        {
            var pnl = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 96, BackColor = BG };


            var pnlTpRow = MakeTpSlRow("TP Price", "Gain", true, out TextBox tbTp, out _);
            var pnlSlRow = MakeTpSlRow("SL Price", "Loss", false, out TextBox tbSl, out _);
            _tbTp = tbTp;
            _tbSl = tbSl;

            pnl.Controls.Add(pnlSlRow);
            pnl.Controls.Add(pnlTpRow);
            return pnl;
        }

        private Panel MakeTpSlRow(string label, string gainLabel, bool isTP, out TextBox tbPrice, out TextBox tbGain)
        {
            var pnl = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 44, BackColor = BG };


            var tbP = new TextBox
            {
                BackColor = Color.FromArgb(20, 24, 32),
                ForeColor = TMain,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9f),
                Left = 8,
                Top = 12,
                Width = 110,
                Height = 20,
                PlaceholderText = label,
                TextAlign = HorizontalAlignment.Left
            };
            var tbG = new TextBox
            {
                BackColor = Color.FromArgb(20, 24, 32),
                ForeColor = TMain,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9f),
                Left = 130,
                Top = 12,
                Width = 60,
                Height = 20,
                PlaceholderText = "Gain",
                TextAlign = HorizontalAlignment.Right
            };
            tbPrice = tbP; tbGain = tbG;

            pnl.Controls.Add(tbP);
            pnl.Controls.Add(tbG);
            pnl.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG);
                int w = pnl.Width;
                using (var br = new SolidBrush(Color.FromArgb(20, 24, 32)))
                {
                    g.FillRectangle(br, 8, 6, 112, 30);
                    g.FillRectangle(br, 126, 6, w - 134, 30);
                }
                using (var bp = new Pen(Color.FromArgb(45, 50, 65)))
                {
                    g.DrawRectangle(bp, 8, 6, 112, 30);
                    g.DrawRectangle(bp, 126, 6, w - 134, 30);
                }
                // "%" dropdown hint on right box
                var f = new Font("Segoe UI", 8f);
                TextRenderer.DrawText(g, "%  ▾", f,
                    new Rectangle(w - 36, 12, 32, 18), TDim,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            };
            return pnl;
        }

        private Panel MakeInputRow(string label, string unit, out TextBox tb)
        {
            var pnl = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 44, BackColor = BG };

            var box = new TextBox
            {
                BackColor = Color.FromArgb(20, 24, 32),
                ForeColor = TMain,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.5f),
                Left = 12,
                Top = 20,
                Width = 160,
                Height = 20,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                TextAlign = HorizontalAlignment.Left
            };
            tb = box;
            pnl.Controls.Add(box);
            pnl.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG);
                int w = pnl.Width;
                var f = new Font("Segoe UI", 8f);
                using (var br = new SolidBrush(Color.FromArgb(20, 24, 32)))
                    g.FillRectangle(br, 8, 6, w - 16, 32);
                using (var bp = new Pen(Color.FromArgb(45, 50, 65)))
                    g.DrawRectangle(bp, 8, 6, w - 16, 32);
                // Label top-left
                TextRenderer.DrawText(g, label, f, new Rectangle(12, 8, w - 80, 13), TDim, TextFormatFlags.Left);
                // Unit / "Mid" top-right
                if (!string.IsNullOrEmpty(unit))
                    TextRenderer.DrawText(g, unit, f, new Rectangle(0, 8, w - 12, 13), Gold, TextFormatFlags.Right);
            };
            pnl.Resize += (s, e) =>
            {
                box.Width = pnl.Width - 24;
                pnl.Invalidate();
            };
            return pnl;
        }

        private Panel MakeInputRowWithDropdown(string label, string unit, out TextBox tb)
        {
            var pnl = new TradeBufferedPanel { Dock = DockStyle.Top, Height = 44, BackColor = BG };

            const int dropW = 76;  // width of the coin dropdown section on right
            const int padding = 8;

            var box = new TextBox
            {
                BackColor = Color.FromArgb(20, 24, 32),
                ForeColor = TMain,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.5f),
                Left = padding,
                Top = 20,
                Width = 140,   // initial; Resize corrects it
                Height = 20,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                TextAlign = HorizontalAlignment.Left
            };
            tb = box;
            pnl.Controls.Add(box);

            pnl.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(BG);
                int w = pnl.Width;
                var f = new Font("Segoe UI", 8f);
                var fb = new Font("Segoe UI", 8.5f, FontStyle.Bold);

                // Outer box background + border
                using (var br = new SolidBrush(Color.FromArgb(20, 24, 32)))
                    g.FillRectangle(br, padding, 6, w - padding * 2, 32);
                using (var bp = new Pen(Color.FromArgb(45, 50, 65)))
                    g.DrawRectangle(bp, padding, 6, w - padding * 2, 32);

                // "Amount" label top-left
                TextRenderer.DrawText(g, label, f, new Rectangle(padding + 4, 8, 70, 13), TDim, TextFormatFlags.Left);

                // Divider line before dropdown
                int divX = w - dropW - padding;
                using (var sp = new Pen(Color.FromArgb(45, 50, 65)))
                    g.DrawLine(sp, divX, 9, divX, 36);

                // "Quantity" small label above unit
                TextRenderer.DrawText(g, "Quantity", f, new Rectangle(divX + 4, 8, dropW - 4, 13), TDim, TextFormatFlags.Left);
                // Coin unit + dropdown arrow
                TextRenderer.DrawText(g, $"{unit}  ▾", fb, new Rectangle(divX + 4, 21, dropW - 4, 15), TMain, TextFormatFlags.Left);
            };

            // Resize: textbox fills from left edge to just before dropdown
            pnl.Resize += (s, e) =>
            {
                int w = pnl.Width;
                box.Left = padding + 4;
                box.Width = w - dropW - padding * 2 - 6;
                pnl.Invalidate();
            };

            return pnl;
        }

        private void RefreshTradeEntry()
        {
            if (_tbPrice != null && _orderType != "Market" && !_tbPriceManuallyEdited)
            {
                _tbPrice.Text = _price > 0 ? _price.ToString("F2") : "";
            }
            _pnlTradeEntry?.Invalidate();
        }

        private void PlaceOrder()
        {
            // Enforce max 2 open positions
            if (_openPositions.Count >= 2)
            {
                MessageBox.Show("Maximum of 2 open positions allowed. Close an existing position first.",
                    "Position Limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double price = _orderType == "Market"
                ? _price
                : double.TryParse(_tbPrice?.Text, out double pp) ? pp : 0;
            double qty = double.TryParse(_tbQty?.Text, out double qq) ? qq : 0;
            if (price <= 0 || qty <= 0) return;

            // Ensure mark price is seeded immediately for this symbol
            if (!_symbolPrices.ContainsKey(_selectedCoin) || _symbolPrices[_selectedCoin] <= 0)
                _symbolPrices[_selectedCoin] = price;

            double notional = price * qty;
            double leverage = Math.Max(_leverage, 1);
            double margin = notional / leverage;
            double fee = notional * 0.001;
            double totalRequired = margin + fee;

            if (_usdcBalance < totalRequired) return; // insufficient margin

            // Store the margin deducted so ClosePosition can return it correctly
            _usdcBalance -= margin + fee;

            double tp = double.TryParse(_tbTp?.Text, out double ttp) ? ttp : 0;
            double sl = double.TryParse(_tbSl?.Text, out double tsl) ? tsl : 0;

            _openPositions.Add(new OpenPosition
            {
                Symbol = _selectedCoin,
                Side = _orderSide,
                EntryPrice = price,
                Qty = qty,
                TpPrice = tp,
                SlPrice = sl,
                Leverage = _leverage,
                OpenTime = DateTime.UtcNow
            });

            // Reset inputs
            if (_tbQty != null) _tbQty.Text = "";
            if (_tbTp != null) _tbTp.Text = "";
            if (_tbSl != null) _tbSl.Text = "";
            _sliderPct = 0;

            SavePersistedData();  // persist open position immediately
            pnlTabTrade?.Invalidate();
            pnlBalTable?.Invalidate();
        }

        private void ClosePosition(int idx)
        {
            if (idx < 0 || idx >= _openPositions.Count) return;
            var pos = _openPositions[idx];
            double symPx = _symbolPrices.TryGetValue(pos.Symbol, out double sp3) ? sp3 : _price;
            double exitPrice = symPx > 0 ? symPx : pos.EntryPrice;
            double leverage = Math.Max(pos.Leverage, 1);
            double notional = pos.EntryPrice * pos.Qty;
            double margin = notional / leverage;

            // Leveraged PnL
            double rawPnl = pos.Side == "Buy"
                ? (exitPrice - pos.EntryPrice) * pos.Qty
                : (pos.EntryPrice - exitPrice) * pos.Qty;
            double pnl = rawPnl * leverage;  // leverage amplifies PnL
            double fee = exitPrice * pos.Qty * 0.001;

            // Return margin + leveraged pnl, minus closing fee
            _usdcBalance += margin + pnl - fee;
            if (_usdcBalance < 0) _usdcBalance = 0; // liquidation floor

            double pnlPct = pos.PnlPct(exitPrice) * leverage;

            _tradeHistory.Insert(0, new ClosedTrade
            {
                Symbol = pos.Symbol,
                Side = pos.Side,
                EntryPrice = pos.EntryPrice,
                ExitPrice = exitPrice,
                Qty = pos.Qty,
                Leverage = pos.Leverage,
                Pnl = pnl,
                PnlPct = pnlPct,
                OpenTime = pos.OpenTime,
                CloseTime = DateTime.UtcNow,
                Fee = fee
            });

            _openPositions.RemoveAt(idx);
            SavePersistedData();  // persist trade to disk immediately
            pnlTabTrade?.Invalidate();
            pnlTabHistory?.Invalidate();
            pnlBalTable?.Invalidate();
        }

        private void DrawOpenPositions(Graphics g, Panel pnl)
        {
            g.Clear(BG);
            int w = pnl.Width;
            var f = new Font("Segoe UI", 8f);
            var fb = new Font("Segoe UI", 8f, FontStyle.Bold);

            // Header bar
            using (var hbr = new SolidBrush(BG3))
                g.FillRectangle(hbr, 0, 0, w, 30);
            TextRenderer.DrawText(g, "Open Positions", new Font("Segoe UI", 9f, FontStyle.Bold), new Point(14, 6), TMain);
            TextRenderer.DrawText(g, $"{_openPositions.Count} / 2  active", f,
                new Rectangle(w - 220, 6, 110, 16), TDim, TextFormatFlags.Right);
            // Live price badge
            string liveBadge = _price > 0
                ? $"Mark: {(_price < 1 ? _price.ToString("F6") : _price.ToString("N2"))}  ·  {DateTime.UtcNow:HH:mm:ss} UTC"
                : "Fetching price...";
            TextRenderer.DrawText(g, liveBadge, f,
                new Rectangle(w - 360, 6, 135, 16), _price > 0 ? Green : TDim, TextFormatFlags.Right);
            using (var dp = new Pen(Border)) g.DrawLine(dp, 0, 29, w, 29);

            if (_openPositions.Count == 0)
            {
                TextRenderer.DrawText(g, "No open positions — place a trade from the entry panel",
                    new Font("Segoe UI", 9f),
                    new Rectangle(0, 60, w, 30), TDim, TextFormatFlags.HorizontalCenter);
                return;
            }

            // Proportional column X positions (relative to w)
            // Symbol(18%) Side(9%) Entry(13%) Mark(13%) Notional(13%) Unr.PnL(14%) PnL%(10%) Close btn(10%)
            int c0 = 10;
            int c1 = (int)(w * 0.20f);
            int c2 = (int)(w * 0.29f);
            int c3 = (int)(w * 0.42f);
            int c4 = (int)(w * 0.55f);
            int c5 = (int)(w * 0.67f);
            int c6 = (int)(w * 0.80f);
            int cBtn = w - 70;

            // Column headers
            int y = 36;
            string[] cols = { "Symbol", "Side", "Entry", "Mark", "Size(USDC)", "Unr. PnL", "PnL %", "Action" };
            int[] cxArr = { c0, c1, c2, c3, c4, c5, c6, cBtn };
            for (int i = 0; i < cols.Length; i++)
                TextRenderer.DrawText(g, cols[i], f, new Point(cxArr[i], y), TDim);
            y += 18;
            using (var sep = new Pen(Border)) g.DrawLine(sep, 0, y, w, y);
            y += 2;

            for (int i = 0; i < _openPositions.Count; i++)
            {
                var pos = _openPositions[i];
                // Use per-symbol price so DOGE/BTC/etc each show correct mark
                double symPrice = _symbolPrices.TryGetValue(pos.Symbol, out double sp) ? sp : _price;
                // Never show zero — fall back to entry price so PnL shows 0 rather than garbage
                double mark = symPrice > 0 ? symPrice : pos.EntryPrice;
                double lev = Math.Max(pos.Leverage, 1);
                double upnl = pos.UnrealizedPnl(mark) * lev;
                double upct = pos.PnlPct(mark) * lev;
                double notionalUsdc = pos.EntryPrice * pos.Qty; // position notional in USDC
                Color pClr = upnl >= 0 ? Green : Red;
                Color sClr = pos.Side == "Buy" ? Green : Red;
                bool alt = i % 2 == 0;

                using (var rbr = new SolidBrush(alt ? BG : BG2))
                    g.FillRectangle(rbr, 0, y, w, 30);

                // Coin circle
                using (var cb = new SolidBrush(CoinColor(pos.Symbol)))
                    g.FillEllipse(cb, c0, y + 7, 16, 16);
                TextRenderer.DrawText(g, pos.Symbol.Length > 0 ? pos.Symbol[0].ToString() : "?",
                    new Font("Segoe UI", 6.5f, FontStyle.Bold),
                    new Rectangle(c0, y + 7, 16, 16), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                // Symbol + leverage tag
                string levTag = pos.Leverage > 1 ? $"\n{pos.Leverage}x" : "";
                TextRenderer.DrawText(g, pos.Symbol, fb,
                    new Rectangle(c0 + 20, y + 4, c1 - c0 - 22, 13), TMain, TextFormatFlags.Left);
                if (pos.Leverage > 1)
                    TextRenderer.DrawText(g, $"{pos.Leverage}x", new Font("Segoe UI", 7f),
                        new Rectangle(c0 + 20, y + 17, c1 - c0 - 22, 11), Gold, TextFormatFlags.Left);

                // Side
                TextRenderer.DrawText(g, pos.Side, fb,
                    new Rectangle(c1, y + 8, c2 - c1 - 4, 14), sClr, TextFormatFlags.Left);

                // Entry
                string ep = pos.EntryPrice > 10 ? $"${pos.EntryPrice:N2}" : $"${pos.EntryPrice:F4}";
                TextRenderer.DrawText(g, ep, f,
                    new Rectangle(c2, y + 8, c3 - c2 - 4, 14), TMain, TextFormatFlags.Left);

                // Mark
                string mp2 = mark > 10 ? $"${mark:N2}" : $"${mark:F4}";
                TextRenderer.DrawText(g, mp2, f,
                    new Rectangle(c3, y + 8, c4 - c3 - 4, 14), TMain, TextFormatFlags.Left);

                // Size in USDC (notional)
                TextRenderer.DrawText(g, $"${notionalUsdc:N2}", f,
                    new Rectangle(c4, y + 8, c5 - c4 - 4, 14), TMain, TextFormatFlags.Left);

                // Unrealized PnL
                TextRenderer.DrawText(g, $"{(upnl >= 0 ? "+" : "")}{upnl:F2}", fb,
                    new Rectangle(c5, y + 8, c6 - c5 - 4, 14), pClr, TextFormatFlags.Left);

                // PnL %
                TextRenderer.DrawText(g, $"{(upct >= 0 ? "+" : "")}{upct:F2}%", f,
                    new Rectangle(c6, y + 8, cBtn - c6 - 4, 14), pClr, TextFormatFlags.Left);

                // Close button
                int bx = cBtn, bw2 = 60;
                using (var bbr = new SolidBrush(Color.FromArgb(55, Red.R, Red.G, Red.B)))
                    g.FillRectangle(bbr, bx, y + 6, bw2, 18);
                using (var bp = new Pen(Color.FromArgb(110, Red.R, Red.G, Red.B)))
                    g.DrawRectangle(bp, bx, y + 6, bw2, 18);
                TextRenderer.DrawText(g, "✕ Close", fb,
                    new Rectangle(bx, y + 6, bw2, 18), Red,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                using (var lp = new Pen(Color.FromArgb(18, 255, 255, 255)))
                    g.DrawLine(lp, 0, y + 29, w, y + 29);
                y += 30;
            }

            // Total unrealized P&L footer
            double totalUpnl = 0;
            foreach (var p in _openPositions)
            {
                double px = _symbolPrices.TryGetValue(p.Symbol, out double pp) ? pp : _price;
                totalUpnl += p.UnrealizedPnl(px) * Math.Max(p.Leverage, 1);
            }
            int footerY = y + 4;
            g.FillRectangle(new SolidBrush(BG3), 0, footerY, w, 30);
            using (var dp = new Pen(Border)) g.DrawLine(dp, 0, footerY, w, footerY);
            TextRenderer.DrawText(g, "Total Unrealized PnL:", fb, new Point(14, footerY + 8), TDim);
            TextRenderer.DrawText(g, $"{(totalUpnl >= 0 ? "+" : "")}{totalUpnl:F2} USDC", fb,
                new Rectangle(0, footerY + 8, w - 14, 16), totalUpnl >= 0 ? Green : Red, TextFormatFlags.Right);

            // ── ZEAL AI Position Analysis ──────────────────────────────────────
            int aiY = footerY + 36;
            using (var aibr = new SolidBrush(Color.FromArgb(22, 130, 80, 255)))
                g.FillRectangle(aibr, 10, aiY, w - 20, _positionAiResult != "" ? 110 : 36);
            using (var aip = new Pen(Color.FromArgb(80, 130, 80, 255)))
                g.DrawRectangle(aip, 10, aiY, w - 20, _positionAiResult != "" ? 110 : 36);

            // "Ask ZEAL" button
            int btnW = 120, btnH = 22;
            int btnX = 20, btnY2 = aiY + 7;
            using (var bbr = new SolidBrush(Color.FromArgb(_positionAiLoading ? 40 : 70, 130, 80, 255)))
                g.FillRectangle(bbr, btnX, btnY2, btnW, btnH);
            using (var bp2 = new Pen(Color.FromArgb(120, 130, 80, 255)))
                g.DrawRectangle(bp2, btnX, btnY2, btnW, btnH);
            string btnLbl = _positionAiLoading ? "⏳ Analyzing..." : "⚡ Ask ZEAL AI";
            TextRenderer.DrawText(g, btnLbl, fb,
                new Rectangle(btnX, btnY2, btnW, btnH), Color.FromArgb(200, 160, 120, 255),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            TextRenderer.DrawText(g, "AI verdict on your open positions — hold, close, or add?",
                f, new Rectangle(btnX + btnW + 10, btnY2, w - btnX - btnW - 30, btnH),
                TDim, TextFormatFlags.VerticalCenter);

            if (_positionAiResult != "")
            {
                TextRenderer.DrawText(g, _positionAiResult, f,
                    new Rectangle(16, aiY + 32, w - 32, 74),
                    Color.FromArgb(220, 200, 230, 210),
                    TextFormatFlags.WordBreak | TextFormatFlags.Top);
            }
        }

        private void HandlePositionClick(MouseEventArgs e, Panel pnlPositions)
        {
            int rowH = 30;
            // Header=30, col header row=18+2=20, so rows start at y=56
            int startY = 56;
            int w = pnlPositions.Width;

            // ── Check ZEAL AI button click ────────────────────────────────────
            // Footer is at y = startY + positions.Count*30 + 4 (height 30), AI section +36 below
            int footerY = startY + _openPositions.Count * 30 + 4;
            int aiY = footerY + 36;
            int btnX = 20, btnY2 = aiY + 7, btnW = 120, btnH = 22;
            if (e.X >= btnX && e.X <= btnX + btnW && e.Y >= btnY2 && e.Y <= btnY2 + btnH)
            {
                if (!_positionAiLoading && _openPositions.Count > 0)
                {
                    _positionAiLoading = true;
                    _positionAiResult = "";
                    pnlPositions.Invalidate();
                    var posDesc = string.Join("; ", _openPositions.Select(p =>
                    {
                        double mark = _symbolPrices.TryGetValue(p.Symbol, out double sp) ? sp : _price;
                        double upnl = p.UnrealizedPnl(mark) * Math.Max(p.Leverage, 1);
                        return $"{p.Symbol} {p.Side} entry=${p.EntryPrice:F4} mark=${mark:F4} lev={p.Leverage}x uPnL={upnl:+.##;-.##;0}";
                    }));
                    string prompt = $"I have these open paper trades: {posDesc}. Current market price for primary pair: ${_price:F4}. Should I hold, close, or add? Give a short verdict for each.";
                    _ = Task.Run(async () =>
                    {
                        var resp = await _zealAi.AskAsync(prompt);
                        _positionAiResult = resp.Text?.Length > 300 ? resp.Text.Substring(0, 300) + "…" : (resp.Text ?? "No response.");
                        _positionAiLoading = false;
                        pnlPositions.Invoke(() => pnlPositions.Invalidate());
                    });
                }
                return;
            }

            if (e.Y < startY) return;
            int idx = (e.Y - startY) / rowH;
            if (idx < 0 || idx >= _openPositions.Count) return;
            int bx = w - 70; // matches cBtn = w - 70
            if (e.X >= bx && e.X <= bx + 60)
                ClosePosition(idx);
        }

        // ════════════════════════════════════════════════════════════════════
        //  HISTORY TAB  — closed trades log
        // ════════════════════════════════════════════════════════════════════
        private Panel BuildHistoryTab()
        {
            var pnl = new TradeBufferedPanel { BackColor = BG, Visible = false };
            pnl.Paint += (s, e) => DrawHistoryTab(e.Graphics, pnl);
            pnl.MouseClick += (s, e) =>
            {
                // ZEAL button detection — mirrors DrawHistoryTab layout
                int aiH = _historyAiResult != "" ? 110 : 38;
                int aiY2 = pnl.Height - 32 - aiH - 8;
                int btnX = 20, btnYh = aiY2 + 8, btnW = 140, btnH = 22;
                if (e.X >= btnX && e.X <= btnX + btnW && e.Y >= btnYh && e.Y <= btnYh + btnH)
                {
                    if (!_historyAiLoading && _tradeHistory.Count > 0)
                    {
                        _historyAiLoading = true;
                        _historyAiResult = "";
                        pnl.Invalidate();
                        int wins = _tradeHistory.Count(t => t.Pnl > 0);
                        double totalPnl = _tradeHistory.Sum(t => t.Pnl);
                        double winRate = (double)wins / _tradeHistory.Count * 100;
                        var recent5 = _tradeHistory.Take(5).Select(t =>
                            $"{t.Symbol} {t.Side} PnL={t.Pnl:+.##;-.##;0}").ToList();
                        string prompt = $"Review my paper trading history: {_tradeHistory.Count} trades, win rate {winRate:F1}%, total PnL {totalPnl:+.##;-.##;0} USDC. Recent trades: {string.Join(", ", recent5)}. Identify my biggest mistake pattern and give 2 actionable tips.";
                        _ = Task.Run(async () =>
                        {
                            var resp = await _zealAi.AskAsync(prompt);
                            _historyAiResult = resp.Text?.Length > 300 ? resp.Text.Substring(0, 300) + "…" : (resp.Text ?? "No response.");
                            _historyAiLoading = false;
                            pnl.Invoke(() => pnl.Invalidate());
                        });
                    }
                }
            };
            return pnl;
        }

        private void DrawHistoryTab(Graphics g, Panel pnl)
        {
            g.Clear(BG);
            int w = pnl.Width, h = pnl.Height;
            var f = new Font("Segoe UI", 8f);
            var fb = new Font("Segoe UI", 8f, FontStyle.Bold);

            // Header bar
            using (var hbr = new SolidBrush(BG3))
                g.FillRectangle(hbr, 0, 0, w, 36);
            TextRenderer.DrawText(g, "Trade History", new Font("Segoe UI", 10f, FontStyle.Bold), new Point(14, 8), TMain);
            TextRenderer.DrawText(g, $"{_tradeHistory.Count} trades", f,
                new Rectangle(w - 120, 10, 110, 16), TDim, TextFormatFlags.Right);
            using (var dp = new Pen(Border)) g.DrawLine(dp, 0, 35, w, 35);

            if (_tradeHistory.Count == 0)
            {
                TextRenderer.DrawText(g, "No closed trades yet. Place and close a position from the Trade tab.",
                    new Font("Segoe UI", 9f),
                    new Rectangle(0, h / 2 - 14, w, 28), TDim, TextFormatFlags.HorizontalCenter);
                return;
            }

            // Column headers
            string[] cols = { "Symbol", "Side", "Entry", "Exit", "Qty", "PnL (USDC)", "PnL %", "Fee", "Opened", "Closed" };
            int[] cxs = { 10, 80, 140, 210, 285, 345, 430, 500, 570, 700 };
            int y = 42;
            for (int i = 0; i < cols.Length; i++)
                TextRenderer.DrawText(g, cols[i], f, new Point(cxs[i], y), TDim);
            y += 18;
            using (var sp = new Pen(Border)) g.DrawLine(sp, 0, y, w, y);
            y += 2;

            double runningPnl = 0;
            for (int i = 0; i < _tradeHistory.Count && y < h - 40; i++)
            {
                var t = _tradeHistory[i];
                bool alt = i % 2 == 0;
                using (var rbr = new SolidBrush(alt ? BG : BG2))
                    g.FillRectangle(rbr, 0, y, w, 26);

                Color sClr = t.Side == "Buy" ? Green : Red;
                Color pClr = t.Pnl >= 0 ? Green : Red;
                runningPnl += t.Pnl;

                // Coin circle
                using (var cb = new SolidBrush(CoinColor(t.Symbol)))
                    g.FillEllipse(cb, cxs[0], y + 5, 14, 14);

                TextRenderer.DrawText(g, t.Symbol, fb, new Rectangle(cxs[0] + 18, y + 5, 55, 14), TMain, TextFormatFlags.Left);
                TextRenderer.DrawText(g, t.Side, fb, new Rectangle(cxs[1], y + 5, 55, 14), sClr, TextFormatFlags.Left);
                TextRenderer.DrawText(g, $"${t.EntryPrice:N2}", f, new Rectangle(cxs[2], y + 5, 65, 14), TMain, TextFormatFlags.Left);
                TextRenderer.DrawText(g, $"${t.ExitPrice:N2}", f, new Rectangle(cxs[3], y + 5, 70, 14), TMain, TextFormatFlags.Left);
                TextRenderer.DrawText(g, $"{t.Qty:F4}", f, new Rectangle(cxs[4], y + 5, 56, 14), TMain, TextFormatFlags.Left);
                TextRenderer.DrawText(g, $"{(t.Pnl >= 0 ? "+" : "")}{t.Pnl:F2}", fb, new Rectangle(cxs[5], y + 5, 80, 14), pClr, TextFormatFlags.Left);
                TextRenderer.DrawText(g, $"{(t.PnlPct >= 0 ? "+" : "")}{t.PnlPct:F2}%", f, new Rectangle(cxs[6], y + 5, 66, 14), pClr, TextFormatFlags.Left);
                TextRenderer.DrawText(g, $"${t.Fee:F4}", f, new Rectangle(cxs[7], y + 5, 65, 14), TDim, TextFormatFlags.Left);
                TextRenderer.DrawText(g, t.OpenTime.ToString("MM/dd HH:mm"), f, new Rectangle(cxs[8], y + 5, 96, 14), TDim, TextFormatFlags.Left);
                TextRenderer.DrawText(g, t.CloseTime.ToString("MM/dd HH:mm"), f, new Rectangle(cxs[9], y + 5, 96, 14), TDim, TextFormatFlags.Left);

                using (var lp = new Pen(Color.FromArgb(16, 255, 255, 255)))
                    g.DrawLine(lp, 0, y + 25, w, y + 25);
                y += 26;
            }

            // Running PnL footer
            using (var fbr = new SolidBrush(BG3))
                g.FillRectangle(fbr, 0, h - 32, w, 32);
            using (var dp = new Pen(Border)) g.DrawLine(dp, 0, h - 32, w, h - 32);
            TextRenderer.DrawText(g, "Cumulative Realized PnL:", fb, new Point(14, h - 22), TDim);
            TextRenderer.DrawText(g, $"{(runningPnl >= 0 ? "+" : "")}{runningPnl:F2} USDC", fb,
                new Rectangle(0, h - 22, w - 14, 18), runningPnl >= 0 ? Green : Red, TextFormatFlags.Right);

            // ── ZEAL AI History Feedback ───────────────────────────────────────
            int aiH = _historyAiResult != "" ? 110 : 38;
            int aiY2 = h - 32 - aiH - 8;
            using (var aibr = new SolidBrush(Color.FromArgb(20, 130, 80, 255)))
                g.FillRectangle(aibr, 10, aiY2, w - 20, aiH);
            using (var aip = new Pen(Color.FromArgb(70, 130, 80, 255)))
                g.DrawRectangle(aip, 10, aiY2, w - 20, aiH);
            // Ask ZEAL button
            int btnW = 140, btnH = 22;
            int btnX = 20, btnYh = aiY2 + 8;
            using (var bbr = new SolidBrush(Color.FromArgb(_historyAiLoading ? 40 : 65, 130, 80, 255)))
                g.FillRectangle(bbr, btnX, btnYh, btnW, btnH);
            using (var bp2 = new Pen(Color.FromArgb(110, 130, 80, 255)))
                g.DrawRectangle(bp2, btnX, btnYh, btnW, btnH);
            string btnLbl2 = _historyAiLoading ? "⏳ Analyzing..." : "⚡ ZEAL: Review History";
            TextRenderer.DrawText(g, btnLbl2, fb,
                new Rectangle(btnX, btnYh, btnW, btnH), Color.FromArgb(200, 160, 120, 255),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, "Get AI feedback on your trading patterns",
                f, new Rectangle(btnX + btnW + 10, btnYh, w - btnX - btnW - 30, btnH),
                TDim, TextFormatFlags.VerticalCenter);
            if (_historyAiResult != "")
                TextRenderer.DrawText(g, _historyAiResult, f,
                    new Rectangle(16, aiY2 + 34, w - 32, 72),
                    Color.FromArgb(220, 200, 230, 210),
                    TextFormatFlags.WordBreak | TextFormatFlags.Top);
        }

        // ════════════════════════════════════════════════════════════════════
        //  ANALYSIS TAB  — equity curve, win rate, drawdown, stats
        // ════════════════════════════════════════════════════════════════════
        private Panel BuildAnalysisTab()
        {
            var pnl = new TradeBufferedPanel { BackColor = BG, Visible = false };
            pnl.Paint += (s, e) => DrawAnalysisTab(e.Graphics, pnl);
            pnl.MouseClick += (s, e) =>
            {
                // ZEAL button detection — matches DrawAnalysisTab bottom AI strip
                int aiStripY = pnl.Height - (_analysisAiResult != "" ? 116 : 42);
                int btnX = 20, btnY = aiStripY + 8, btnW = 160, btnH = 24;
                if (e.X >= btnX && e.X <= btnX + btnW && e.Y >= btnY && e.Y <= btnY + btnH)
                {
                    if (!_analysisAiLoading && _tradeHistory.Count > 0)
                    {
                        _analysisAiLoading = true;
                        _analysisAiResult = "";
                        pnl.Invalidate();
                        int wins = _tradeHistory.Count(t => t.Pnl > 0);
                        double totalPnl = _tradeHistory.Sum(t => t.Pnl);
                        double winRate = (double)wins / _tradeHistory.Count * 100;
                        double avgWin = wins > 0 ? _tradeHistory.Where(t => t.Pnl > 0).Average(t => t.Pnl) : 0;
                        double avgLoss2 = _tradeHistory.Any(t => t.Pnl < 0) ? _tradeHistory.Where(t => t.Pnl < 0).Average(t => t.Pnl) : 0;
                        double equity = _usdcBalance;
                        string prompt = $"Analyze my paper trading performance: {_tradeHistory.Count} trades, win rate {winRate:F1}%, total PnL {totalPnl:+.##;-.##;0} USDC, avg win ${avgWin:F2}, avg loss ${avgLoss2:F2}, current equity ${equity:N2}. Am I improving? What is my biggest weakness and one thing I should change immediately?";
                        _ = Task.Run(async () =>
                        {
                            var resp = await _zealAi.AskAsync(prompt);
                            _analysisAiResult = resp.Text?.Length > 350 ? resp.Text.Substring(0, 350) + "…" : (resp.Text ?? "No response.");
                            _analysisAiLoading = false;
                            pnl.Invoke(() => pnl.Invalidate());
                        });
                    }
                }
            };
            return pnl;
        }

        private void RefreshAnalysisTab() => pnlTabAnalysis?.Invalidate();

        private void DrawAnalysisTab(Graphics g, Panel pnl)
        {
            g.Clear(BG);
            int w = pnl.Width, h = pnl.Height;
            var f = new Font("Segoe UI", 8f);
            var fb = new Font("Segoe UI", 8f, FontStyle.Bold);
            var fh = new Font("Segoe UI", 9f, FontStyle.Bold);
            var fxl = new Font("Segoe UI", 18f, FontStyle.Bold);

            // ── Stats ─────────────────────────────────────────────────────────
            int wins = _tradeHistory.Count(t => t.Pnl > 0);
            int losses = _tradeHistory.Count(t => t.Pnl <= 0);
            double totalPnl = _tradeHistory.Sum(t => t.Pnl);
            double totalFees = _tradeHistory.Sum(t => t.Fee);
            var winItems = _tradeHistory.Where(t => t.Pnl > 0).ToList();
            double avgWin = winItems.Count > 0 ? winItems.Average(t => t.Pnl) : 0;
            var lossItems = _tradeHistory.Where(t => t.Pnl < 0).ToList();
            double avgLoss = lossItems.Count > 0 ? lossItems.Average(t => t.Pnl) : 0;
            double winRate = _tradeHistory.Count > 0 ? (double)wins / _tradeHistory.Count * 100 : 0;
            double expectancy = (winRate / 100 * avgWin) + ((1 - winRate / 100) * avgLoss);
            double profitFactor = losses > 0 && avgLoss != 0
                ? Math.Abs(_tradeHistory.Where(t => t.Pnl > 0).Sum(t => t.Pnl) /
                           _tradeHistory.Where(t => t.Pnl < 0).Sum(t => t.Pnl))
                : 0;
            double currentBalance = _usdcBalance;
            double unrealizedPnl = _openPositions.Sum(p => p.UnrealizedPnl(_price));
            double totalEquity = currentBalance + unrealizedPnl;

            // Header
            using (var hbr = new SolidBrush(BG3))
                g.FillRectangle(hbr, 0, 0, w, 36);
            TextRenderer.DrawText(g, "Performance Analysis", fh, new Point(14, 8), TMain);
            TextRenderer.DrawText(g, $"Paper Trading  ·  Starting Balance: ${_startingBalance:N2}", f,
                new Rectangle(w - 350, 10, 340, 16), TDim, TextFormatFlags.Right);
            using (var dp = new Pen(Border)) g.DrawLine(dp, 0, 35, w, 35);

            // ── KPI cards row ─────────────────────────────────────────────────
            int cardY = 44, cardH = 70, cardW = (w - 20) / 5 - 4, cx = 10;
            void Card(string title, string value, Color vc, string sub = "")
            {
                using (var cbr = new SolidBrush(BG2)) g.FillRectangle(cbr, cx, cardY, cardW, cardH);
                using (var cp = new Pen(Border)) g.DrawRectangle(cp, cx, cardY, cardW, cardH);
                TextRenderer.DrawText(g, title, f, new Rectangle(cx + 8, cardY + 8, cardW - 16, 14), TDim, TextFormatFlags.Left);
                TextRenderer.DrawText(g, value, fb, new Rectangle(cx + 8, cardY + 26, cardW - 16, 26), vc, TextFormatFlags.Left);
                if (sub != "")
                    TextRenderer.DrawText(g, sub, f, new Rectangle(cx + 8, cardY + 52, cardW - 16, 12), TDim, TextFormatFlags.Left);
                cx += cardW + 4;
            }

            Card("Total Equity", $"${totalEquity:N2}", totalEquity >= _startingBalance ? Green : Red, $"PnL: {(totalPnl >= 0 ? "+" : "")}{totalPnl:F2}");
            Card("Win Rate", $"{winRate:F1}%", winRate >= 50 ? Green : Red, $"{wins}W / {losses}L");
            Card("Profit Factor", profitFactor > 0 ? $"{profitFactor:F2}" : "—", profitFactor >= 1 ? Green : Red, "Gross W / Gross L");
            double bestTrade = winItems.Count > 0 ? winItems.Max(t => t.Pnl) : 0;
            double worstTrade = lossItems.Count > 0 ? lossItems.Min(t => t.Pnl) : 0;
            Card("Avg Win", avgWin > 0 ? $"+${avgWin:F2}" : "—", Green, $"Best: ${bestTrade:F2}");
            Card("Avg Loss", avgLoss < 0 ? $"-${Math.Abs(avgLoss):F2}" : "—", Red, $"Worst: ${worstTrade:F2}");

            // ── Equity Curve ──────────────────────────────────────────────────
            int chartX = 10, chartY = cardY + cardH + 14;
            int chartW = w * 2 / 3 - 16, chartH = h - chartY - 130;
            if (chartH < 60) chartH = 60;

            using (var cbr = new SolidBrush(BG2)) g.FillRectangle(cbr, chartX, chartY, chartW, chartH);
            using (var cp = new Pen(Border)) g.DrawRectangle(cp, chartX, chartY, chartW, chartH);
            TextRenderer.DrawText(g, "Equity Curve", fh, new Point(chartX + 8, chartY + 6), TMain);

            if (_tradeHistory.Count >= 2)
            {
                // Build equity series
                var equity = new List<double> { _startingBalance };
                double running = _startingBalance;
                for (int i = _tradeHistory.Count - 1; i >= 0; i--)
                {
                    running += _tradeHistory[i].Pnl;
                    equity.Add(running);
                }
                double eMin = equity.Min(), eMax = equity.Max();
                if (eMax == eMin) eMax = eMin + 1;

                int plotX = chartX + 8, plotY = chartY + 26;
                int plotW = chartW - 16, plotH = chartH - 36;

                // Grid lines
                for (int gi = 0; gi <= 4; gi++)
                {
                    int gy = plotY + plotH - (int)(gi / 4.0 * plotH);
                    using var gp = new Pen(Color.FromArgb(22, 255, 255, 255));
                    g.DrawLine(gp, plotX, gy, plotX + plotW, gy);
                    double gVal = eMin + (eMax - eMin) * gi / 4.0;
                    TextRenderer.DrawText(g, $"${gVal:N0}", f, new Rectangle(chartX, gy - 7, chartX + 4, 14), TDim, TextFormatFlags.Right);
                }

                // Equity line + fill
                var pts = new PointF[equity.Count];
                for (int i = 0; i < equity.Count; i++)
                {
                    float px = plotX + (float)i / (equity.Count - 1) * plotW;
                    float py = plotY + plotH - (float)((equity[i] - eMin) / (eMax - eMin)) * plotH;
                    pts[i] = new PointF(px, py);
                }

                // Fill under curve
                var fill = new PointF[pts.Length + 2];
                fill[0] = new PointF(pts[0].X, plotY + plotH);
                for (int i = 0; i < pts.Length; i++) fill[i + 1] = pts[i];
                fill[fill.Length - 1] = new PointF(pts[pts.Length - 1].X, plotY + plotH);
                bool overStart = running >= _startingBalance;
                using (var fillBr = new SolidBrush(Color.FromArgb(28, overStart ? Green.R : Red.R, overStart ? Green.G : Red.G, overStart ? Green.B : Red.B)))
                    g.FillPolygon(fillBr, fill);

                // Line
                using (var lp = new Pen(overStart ? Green : Red, 2))
                    g.DrawLines(lp, pts);

                // Current equity dot
                using (var dotBr = new SolidBrush(overStart ? Green : Red))
                    g.FillEllipse(dotBr, pts[pts.Length - 1].X - 4, pts[pts.Length - 1].Y - 4, 8, 8);
            }
            else
            {
                TextRenderer.DrawText(g, "Close at least 2 trades to see equity curve",
                    f, new Rectangle(chartX, chartY + chartH / 2 - 8, chartW, 18), TDim, TextFormatFlags.HorizontalCenter);
            }

            // ── Right: Stats table ────────────────────────────────────────────
            int stX = chartX + chartW + 10, stY = cardY + cardH + 14;
            int stW = w - stX - 10;
            using (var cbr = new SolidBrush(BG2)) g.FillRectangle(cbr, stX, stY, stW, chartH + 14);
            using (var cp = new Pen(Border)) g.DrawRectangle(cp, stX, stY, stW, chartH + 14);
            TextRenderer.DrawText(g, "Statistics", fh, new Point(stX + 10, stY + 8), TMain);

            int ky = stY + 30;
            void Stat(string k, string v, Color vc)
            {
                TextRenderer.DrawText(g, k, f, new Point(stX + 10, ky), TDim);
                TextRenderer.DrawText(g, v, fb, new Rectangle(stX + 10, ky, stW - 20, 16), vc, TextFormatFlags.Right);
                using var lp = new Pen(Color.FromArgb(14, 255, 255, 255));
                g.DrawLine(lp, stX + 8, ky + 16, stX + stW - 8, ky + 16);
                ky += 20;
            }

            Stat("Total Trades", _tradeHistory.Count.ToString(), TMain);
            Stat("Total PnL", $"{(totalPnl >= 0 ? "+" : "")}{totalPnl:F2} USDC", totalPnl >= 0 ? Green : Red);
            Stat("Unrealized PnL", $"{(unrealizedPnl >= 0 ? "+" : "")}{unrealizedPnl:F2}", unrealizedPnl >= 0 ? Green : Red);
            Stat("Total Fees Paid", $"${totalFees:F4}", TDim);
            Stat("Win Rate", $"{winRate:F1}%", winRate >= 50 ? Green : Red);
            Stat("Profit Factor", profitFactor > 0 ? $"{profitFactor:F2}x" : "—", profitFactor >= 1 ? Green : TDim);
            Stat("Expectancy", expectancy != 0 ? $"{(expectancy >= 0 ? "+" : "")}{expectancy:F2}" : "—", expectancy >= 0 ? Green : Red);
            Stat("Avg Win", avgWin > 0 ? $"+${avgWin:F2}" : "—", Green);
            Stat("Avg Loss", avgLoss < 0 ? $"-${Math.Abs(avgLoss):F2}" : "—", Red);
            Stat("Best Trade", winItems.Count > 0 ? $"+${bestTrade:F2}" : "—", Green);
            Stat("Worst Trade", lossItems.Count > 0 ? $"${worstTrade:F2}" : "—", Red);
            Stat("USDC Balance", $"${_usdcBalance:N2}", TMain);
            Stat("Open Positions", _openPositions.Count.ToString(), _openPositions.Count > 0 ? Gold : TDim);

            // ── PnL bar chart (bottom) ────────────────────────────────────────
            int barChartY = chartY + chartH + 10;
            int barChartH = h - barChartY - 10;
            if (barChartH >= 50)
            {
                using (var bbr = new SolidBrush(BG2)) g.FillRectangle(bbr, chartX, barChartY, chartW, barChartH);
                using (var bp = new Pen(Border)) g.DrawRectangle(bp, chartX, barChartY, chartW, barChartH);
                TextRenderer.DrawText(g, "Per-Trade PnL", fh, new Point(chartX + 8, barChartY + 5), TMain);

                var recent = _tradeHistory.Take(30).Reverse().ToList();
                if (recent.Count > 0)
                {
                    double maxAbs = Math.Max(recent.Max(t => Math.Abs(t.Pnl)), 1);
                    int bw = (chartW - 20) / Math.Max(recent.Count, 1) - 2;
                    bw = Math.Max(bw, 4);
                    int midY = barChartY + barChartH / 2;
                    int halfH = (barChartH - 24) / 2;
                    using (var zp = new Pen(Color.FromArgb(40, 255, 255, 255)))
                        g.DrawLine(zp, chartX + 8, midY, chartX + chartW - 8, midY);
                    for (int i = 0; i < recent.Count; i++)
                    {
                        var t = recent[i];
                        int bh = (int)(Math.Abs(t.Pnl) / maxAbs * halfH);
                        int bx2 = chartX + 10 + i * (bw + 2);
                        bool pos = t.Pnl >= 0;
                        int by2 = pos ? midY - bh : midY;
                        using var br = new SolidBrush(Color.FromArgb(180, pos ? Green.R : Red.R, pos ? Green.G : Red.G, pos ? Green.B : Red.B));
                        g.FillRectangle(br, bx2, by2, bw, bh);
                    }
                }
                else
                {
                    TextRenderer.DrawText(g, "No trades yet", f,
                        new Rectangle(chartX, barChartY + barChartH / 2 - 8, chartW, 18), TDim, TextFormatFlags.HorizontalCenter);
                }
            }

            // ── ZEAL AI Performance Feedback ─────────────────────────────────
            int aiStripH = _analysisAiResult != "" ? 116 : 42;
            int aiStripY = h - aiStripH;
            using (var aibr = new SolidBrush(Color.FromArgb(22, 130, 80, 255)))
                g.FillRectangle(aibr, 0, aiStripY, w, aiStripH);
            using (var aip = new Pen(Color.FromArgb(60, 130, 80, 255)))
                g.DrawLine(aip, 0, aiStripY, w, aiStripY);
            int btnX2 = 20, btnY2 = aiStripY + 9, btnW2 = 160, btnH2 = 24;
            using (var bbr = new SolidBrush(Color.FromArgb(_analysisAiLoading ? 35 : 65, 130, 80, 255)))
                g.FillRectangle(bbr, btnX2, btnY2, btnW2, btnH2);
            using (var bp2 = new Pen(Color.FromArgb(110, 130, 80, 255)))
                g.DrawRectangle(bp2, btnX2, btnY2, btnW2, btnH2);
            string btnLbl3 = _analysisAiLoading ? "⏳ Analyzing..." : "⚡ ZEAL: Analyze Performance";
            TextRenderer.DrawText(g, btnLbl3, fb,
                new Rectangle(btnX2, btnY2, btnW2, btnH2), Color.FromArgb(200, 160, 120, 255),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, "AI coaching on your overall trading performance",
                f, new Rectangle(btnX2 + btnW2 + 10, btnY2, w - btnX2 - btnW2 - 30, btnH2),
                TDim, TextFormatFlags.VerticalCenter);
            if (_analysisAiResult != "")
                TextRenderer.DrawText(g, _analysisAiResult, f,
                    new Rectangle(16, aiStripY + 38, w - 32, 74),
                    Color.FromArgb(220, 200, 230, 210),
                    TextFormatFlags.WordBreak | TextFormatFlags.Top);
        }

        // \u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550
        // ============================================================
        //  TRADE PERSISTENCE  (AppData\CryptoTrader\tradedata.json)
        // ============================================================
        private static string PersistPath =>
            System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "CryptoTrader", "tradedata.json");

        /// <summary>Called externally (e.g. from the host form's FormClosing) to flush trade data.</summary>
        public void SaveNow() => SavePersistedData();

        private void SavePersistedData()
        {
            try
            {
                var dir = System.IO.Path.GetDirectoryName(PersistPath)!;
                System.IO.Directory.CreateDirectory(dir);
                var obj = new
                {
                    balance = _usdcBalance,
                    starting = _startingBalance,
                    analysisAiResult = _analysisAiResult ?? "",
                    positionAiResult = _positionAiResult ?? "",
                    drawings = (pnlChart != null ? pnlChart.GetDrawings() : new List<(string, Point, Point)>()).Select(d => new
                    {
                        tool = d.Item1,
                        ax = d.Item2.X,
                        ay = d.Item2.Y,
                        bx = d.Item3.X,
                        by = d.Item3.Y
                    }).ToArray(),
                    trades = _tradeHistory.Select(t => new
                    {
                        t.Symbol,
                        t.Side,
                        t.EntryPrice,
                        t.ExitPrice,
                        t.Qty,
                        t.Leverage,
                        t.Pnl,
                        t.PnlPct,
                        OpenTime = t.OpenTime.ToString("o"),
                        CloseTime = t.CloseTime.ToString("o"),
                        t.Fee
                    }).ToArray(),
                    openPositions = _openPositions.Select(p => new
                    {
                        p.Symbol,
                        p.Side,
                        p.EntryPrice,
                        p.Qty,
                        p.TpPrice,
                        p.SlPrice,
                        p.Leverage,
                        OpenTime = p.OpenTime.ToString("o")
                    }).ToArray()
                };
                var json = JsonSerializer.Serialize(obj,
                    new JsonSerializerOptions { WriteIndented = false });
                System.IO.File.WriteAllText(PersistPath, json);
            }
            catch { /* never crash on save */ }
        }

        private void LoadPersistedData()
        {
            try
            {
                if (!System.IO.File.Exists(PersistPath)) return;
                var json = System.IO.File.ReadAllText(PersistPath);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("balance", out var bal))
                    _usdcBalance = bal.GetDouble();
                if (root.TryGetProperty("starting", out var st))
                    _startingBalance = st.GetDouble();

                if (root.TryGetProperty("analysisAiResult", out var aiA))
                    _analysisAiResult = aiA.GetString() ?? "";
                if (root.TryGetProperty("positionAiResult", out var aiP))
                    _positionAiResult = aiP.GetString() ?? "";

                // ── Restore chart drawings ──────────────────────────────────
                if (root.TryGetProperty("drawings", out var drArr))
                {
                    var restoredDrawings = new List<(string tool, Point a, Point b)>();
                    foreach (var d in drArr.EnumerateArray())
                    {
                        string tool = d.TryGetProperty("tool", out var tv) ? tv.GetString() ?? "line" : "line";
                        int ax = d.TryGetProperty("ax", out var axv) ? axv.GetInt32() : 0;
                        int ay = d.TryGetProperty("ay", out var ayv) ? ayv.GetInt32() : 0;
                        int bx = d.TryGetProperty("bx", out var bxv) ? bxv.GetInt32() : 0;
                        int by = d.TryGetProperty("by", out var byv) ? byv.GetInt32() : 0;
                        restoredDrawings.Add((tool, new Point(ax, ay), new Point(bx, by)));
                    }
                    // Apply once chart panel is ready (may not be built yet during constructor load)
                    if (pnlChart != null)
                        pnlChart.SetDrawings(restoredDrawings);
                    else
                        _pendingDrawings = restoredDrawings;
                }

                _tradeHistory.Clear();
                if (root.TryGetProperty("trades", out var arr))
                {
                    foreach (var t in arr.EnumerateArray())
                    {
                        _tradeHistory.Add(new ClosedTrade
                        {
                            Symbol = t.GetProperty("Symbol").GetString() ?? "",
                            Side = t.GetProperty("Side").GetString() ?? "Buy",
                            EntryPrice = t.GetProperty("EntryPrice").GetDouble(),
                            ExitPrice = t.GetProperty("ExitPrice").GetDouble(),
                            Qty = t.GetProperty("Qty").GetDouble(),
                            Leverage = t.GetProperty("Leverage").GetInt32(),
                            Pnl = t.GetProperty("Pnl").GetDouble(),
                            PnlPct = t.GetProperty("PnlPct").GetDouble(),
                            OpenTime = DateTime.Parse(t.GetProperty("OpenTime").GetString()
                                             ?? DateTime.UtcNow.ToString("o")),
                            CloseTime = DateTime.Parse(t.GetProperty("CloseTime").GetString()
                                             ?? DateTime.UtcNow.ToString("o")),
                            Fee = t.GetProperty("Fee").GetDouble()
                        });
                    }
                }

                // ── Restore open positions ──────────────────────────────────
                _openPositions.Clear();
                if (root.TryGetProperty("openPositions", out var ops))
                {
                    foreach (var p in ops.EnumerateArray())
                    {
                        _openPositions.Add(new OpenPosition
                        {
                            Symbol = p.GetProperty("Symbol").GetString() ?? "",
                            Side = p.GetProperty("Side").GetString() ?? "Buy",
                            EntryPrice = p.GetProperty("EntryPrice").GetDouble(),
                            Qty = p.GetProperty("Qty").GetDouble(),
                            TpPrice = p.TryGetProperty("TpPrice", out var tp) ? tp.GetDouble() : 0,
                            SlPrice = p.TryGetProperty("SlPrice", out var sl) ? sl.GetDouble() : 0,
                            Leverage = p.TryGetProperty("Leverage", out var lv) ? lv.GetInt32() : 1,
                            OpenTime = DateTime.Parse(p.GetProperty("OpenTime").GetString()
                                             ?? DateTime.UtcNow.ToString("o"))
                        });
                    }
                }
            }
            catch { /* corrupt file: start fresh */ }
        }

        // ============================================================
        //  TP/SL AUTO-TRIGGER  (called by fast 3s UI timer)
        // ============================================================
        private void CheckTpSlTriggers()
        {
            if (_price <= 0 || _openPositions.Count == 0) return;
            for (int i = _openPositions.Count - 1; i >= 0; i--)
            {
                var pos = _openPositions[i];
                double px = _symbolPrices.TryGetValue(pos.Symbol, out double sp2) ? sp2 : _price;
                bool hitTp = pos.TpPrice > 0 &&
                    (pos.Side == "Buy" ? px >= pos.TpPrice : px <= pos.TpPrice);
                bool hitSl = pos.SlPrice > 0 &&
                    (pos.Side == "Buy" ? px <= pos.SlPrice : px >= pos.SlPrice);
                if (hitTp || hitSl)
                    ClosePosition(i);
            }
        }

        //  DEMO WALLET MANAGER PANEL
        //  Docked to the bottom of the positions panel.
        //  Lets the user reset, increase, or reduce the paper-trading balance.
        // \u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550\u2550
        private Panel BuildDemoWalletPanel()
        {
            const int PH = 110;

            var pnl = new TradeBufferedPanel
            {
                Height = PH,
                BackColor = Color.FromArgb(18, 21, 27),
                Padding = new Padding(0)
            };

            pnl.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.Clear(Color.FromArgb(18, 21, 27));

                using (var sepPen = new Pen(Border))
                    g.DrawLine(sepPen, 0, 0, pnl.Width, 0);

                var fTitle = new Font("Segoe UI", 8f, FontStyle.Bold);
                var fSub = new Font("Segoe UI", 7.5f);

                TextRenderer.DrawText(g, "DEMO WALLET", fTitle, new Point(10, 8), Gold);
                TextRenderer.DrawText(g, $"Balance:  ${_usdcBalance:N2} USDC", fSub, new Point(10, 26), TMain);
                TextRenderer.DrawText(g, $"Started at ${_startingBalance:N2}", fSub, new Point(10, 42), TDim);
            };

            var tbAmount = new TextBox
            {
                Text = "1000",
                Width = 90,
                Height = 22,
                BackColor = Color.FromArgb(26, 30, 40),
                ForeColor = TMain,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 8.5f),
                Left = 10,
                Top = 64
            };
            pnl.Controls.Add(tbAmount);

            double ParseAmount()
            {
                if (double.TryParse(tbAmount.Text.Replace(",", ""), out double v) && v > 0)
                    return Math.Round(v, 2);
                return 0;
            }

            void RefreshWallet()
            {
                pnl.Invalidate();
                _pnlAvailBar?.Invalidate();
                Invalidate();
            }

            Panel MakeBtn(string label, Color bg, int left, Action onClick)
            {
                var btn = new TradeBufferedPanel
                {
                    Width = 58,
                    Height = 24,
                    Left = left,
                    Top = 64,
                    BackColor = bg,
                    Cursor = Cursors.Hand
                };
                btn.Paint += (s, e) =>
                {
                    e.Graphics.Clear(btn.BackColor);
                    using var f = new Font("Segoe UI", 7.5f, FontStyle.Bold);
                    TextRenderer.DrawText(e.Graphics, label,
                        f, new Rectangle(0, 0, btn.Width, btn.Height),
                        Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                };
                Color hover = ControlPaint.Light(bg, 0.15f);
                btn.MouseEnter += (s, e) => { btn.BackColor = hover; btn.Invalidate(); };
                btn.MouseLeave += (s, e) => { btn.BackColor = bg; btn.Invalidate(); };
                btn.MouseClick += (s, e) => onClick();
                return btn;
            }

            pnl.Controls.Add(MakeBtn("+Add", Color.FromArgb(2, 140, 90), 108, () =>
            {
                double amt = ParseAmount();
                if (amt <= 0) { tbAmount.Focus(); return; }
                _usdcBalance = Math.Round(_usdcBalance + amt, 2);
                RefreshWallet();
            }));

            pnl.Controls.Add(MakeBtn("-Sub", Color.FromArgb(190, 50, 65), 172, () =>
            {
                double amt = ParseAmount();
                if (amt <= 0) { tbAmount.Focus(); return; }
                _usdcBalance = Math.Max(0, Math.Round(_usdcBalance - amt, 2));
                RefreshWallet();
            }));

            pnl.Controls.Add(MakeBtn("Reset", Color.FromArgb(50, 80, 140), 236, () =>
            {
                _usdcBalance = _startingBalance;
                _btcBalance = 0.0;
                SavePersistedData();
                RefreshWallet();
            }));

            return pnl;
        }

    }
}