using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace WinterSnowOverlay
{
    internal static class Native
    {
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int WS_POPUP = unchecked((int)0x80000000);

        public const int GWL_EXSTYLE = -20;
        public const int ULW_ALPHA = 0x02;
        public const byte AC_SRC_OVER = 0x00;
        public const byte AC_SRC_ALPHA = 0x01;

        public const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        public const int DWMWA_CLOAKED = 14;

        public const int LWA_ALPHA = 0x02;

        public const int SM_XVIRTUALSCREEN = 76;
        public const int SM_YVIRTUALSCREEN = 77;
        public const int SM_CXVIRTUALSCREEN = 78;
        public const int SM_CYVIRTUALSCREEN = 79;

        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_SHOWWINDOW = 0x0040;

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left, Top, Right, Bottom;
            public int Width { get { return Right - Left; } }
            public int Height { get { return Bottom - Top; } }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X, Y;
            public POINT(int x, int y) { X = x; Y = y; }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE
        {
            public int cx, cy;
            public SIZE(int x, int y) { cx = x; cy = y; }
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFOHEADER
        {
            public uint biSize;
            public int biWidth;
            public int biHeight;
            public ushort biPlanes;
            public ushort biBitCount;
            public uint biCompression;
            public uint biSizeImage;
            public int biXPelsPerMeter;
            public int biYPelsPerMeter;
            public uint biClrUsed;
            public uint biClrImportant;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFO
        {
            public BITMAPINFOHEADER bmiHeader;
            public uint bmiColors;
        }

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("user32.dll")]
        public static extern int GetSystemMetrics(int nIndex);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool GetLayeredWindowAttributes(IntPtr hwnd, out uint crKey, out byte bAlpha, out uint dwFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out RECT pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UpdateLayeredWindow(
            IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize,
            IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateDIBSection(
            IntPtr hdc, ref BITMAPINFO pbmi, uint iUsage,
            out IntPtr ppvBits, IntPtr hSection, uint dwOffset);

        [DllImport("winmm.dll")]
        public static extern uint timeBeginPeriod(uint uMilliseconds);

        [DllImport("winmm.dll")]
        public static extern uint timeEndPeriod(uint uMilliseconds);
    }

    internal struct Flake
    {
        public float X;
        public float Y;
        public float BaseX;
        public float Radius;
        public float SpeedY;
        public float SwayAmp;
        public float SwayFreq;
        public float Phase;
        public float Alpha;
        public int SpriteIndex;
    }

    internal struct Span
    {
        public int Left;
        public int Right;
        public Span(int l, int r) { Left = l; Right = r; }
    }

    internal class WindowSnowPile
    {
        public IntPtr Hwnd;
        public Native.RECT Rect;
        public int LastLeft;
        public int LastTop;
        public int BinSize = 2;
        public float[] Heights;
        public float[] MaxCap;
        public List<Span> ExposedSpans = new List<Span>();
        public bool SeenThisFrame;
        public bool IsTaskbar;
        public float MaxHeightPx = 19.0f;
        private readonly int _seed;

        public WindowSnowPile(IntPtr hwnd, Native.RECT rect, bool isTaskbar)
        {
            Hwnd = hwnd;
            Rect = rect;
            LastLeft = rect.Left;
            LastTop = rect.Top;
            IsTaskbar = isTaskbar;
            MaxHeightPx = isTaskbar ? 15.0f : 20.0f;
            _seed = hwnd.GetHashCode();
            InitArrays(Math.Max(1, rect.Width));
        }

        private void InitArrays(int widthPx)
        {
            int bins = Math.Max(4, (widthPx + BinSize - 1) / BinSize);
            Heights = new float[bins]; // Starts completely empty: 0 snow initially!
            MaxCap = new float[bins];
            BuildMaxCap(bins);
        }

        private void BuildMaxCap(int bins)
        {
            // Organic multi-frequency ridge ceiling so snowdrifts naturally form varied hills like reference video 2
            float p1 = ((_seed & 0xFF) / 255.0f) * 6.283f;
            float p2 = (((_seed >> 8) & 0xFF) / 255.0f) * 6.283f;
            float p3 = (((_seed >> 16) & 0xFF) / 255.0f) * 6.283f;
            int edgeFade = Math.Min(10, bins / 6);

            for (int i = 0; i < bins; i++)
            {
                float x = i * BinSize;
                float wave = 0.62f
                    + 0.20f * (float)Math.Sin(x * 0.017f + p1)
                    + 0.12f * (float)Math.Sin(x * 0.043f + p2)
                    + 0.08f * (float)Math.Sin(x * 0.11f + p3);
                float edge = 1.0f;
                if (edgeFade > 0)
                {
                    if (i < edgeFade) edge = (float)i / edgeFade;
                    else if (i >= bins - edgeFade) edge = (float)(bins - 1 - i) / edgeFade;
                    edge = (float)Math.Sqrt(Math.Max(0f, edge));
                }
                MaxCap[i] = MaxHeightPx * Math.Max(0.25f, wave) * edge;
            }
        }

        public void UpdateRect(Native.RECT newRect)
        {
            int dx = newRect.Left - LastLeft;
            int dy = newRect.Top - LastTop;
            int moveDist = Math.Abs(dx) + Math.Abs(dy);

            // If user shakes or drags a window very rapidly, shed some snow naturally
            if (moveDist > 48)
            {
                float shed = Math.Min(0.45f, (moveDist - 48) * 0.004f);
                for (int i = 0; i < Heights.Length; i++)
                    Heights[i] *= (1.0f - shed);
            }

            int targetBins = Math.Max(4, (newRect.Width + BinSize - 1) / BinSize);
            if (targetBins != Heights.Length)
            {
                float[] nextH = new float[targetBins];
                int copy = Math.Min(Heights.Length, targetBins);
                Array.Copy(Heights, nextH, copy);
                Heights = nextH;
                MaxCap = new float[targetBins];
                BuildMaxCap(targetBins);
            }

            Rect = newRect;
            LastLeft = newRect.Left;
            LastTop = newRect.Top;
        }

        public void Clear()
        {
            Array.Clear(Heights, 0, Heights.Length);
        }

        public bool Deposit(float worldX, float amount)
        {
            int localX = (int)(worldX - Rect.Left);
            if (localX < 3 || localX >= Rect.Width - 3) return false;
            int centerBin = localX / BinSize;
            if (centerBin < 0 || centerBin >= Heights.Length) return false;

            // Only deposit if this X coordinate is exposed (not covered by another window in front)
            bool exposed = false;
            for (int s = 0; s < ExposedSpans.Count; s++)
            {
                if (worldX >= ExposedSpans[s].Left && worldX <= ExposedSpans[s].Right)
                {
                    exposed = true;
                    break;
                }
            }
            if (!exposed) return false;

            // Soft Gaussian mound deposition (radius ~4 bins = 8 px)
            const int spread = 4;
            for (int d = -spread; d <= spread; d++)
            {
                int idx = centerBin + d;
                if (idx < 0 || idx >= Heights.Length) continue;
                float w = (float)Math.Exp(-(d * d) / 4.2f);
                float next = Heights[idx] + amount * w;
                if (next > MaxCap[idx]) next = MaxCap[idx];
                Heights[idx] = next;
            }
            return true;
        }

        public void Relax()
        {
            // Gentle angle-of-repose relaxation to keep realistic snowy peaks without spiky needles
            int n = Heights.Length;
            const float maxSlope = 1.65f;
            for (int i = 1; i < n - 1; i++)
            {
                float h = Heights[i];
                if (h <= 0.1f) continue;
                float dl = h - Heights[i - 1];
                if (dl > maxSlope)
                {
                    float transfer = (dl - maxSlope) * 0.25f;
                    Heights[i] -= transfer;
                    Heights[i - 1] = Math.Min(MaxCap[i - 1], Heights[i - 1] + transfer);
                }
                float dr = h - Heights[i + 1];
                if (dr > maxSlope)
                {
                    float transfer = (dr - maxSlope) * 0.25f;
                    Heights[i] -= transfer;
                    Heights[i + 1] = Math.Min(MaxCap[i + 1], Heights[i + 1] + transfer);
                }
            }
        }

        public float GetHeightAtWorldX(float worldX)
        {
            int bin = (int)((worldX - Rect.Left) / BinSize);
            if (bin < 0 || bin >= Heights.Length) return 0f;
            return Heights[bin];
        }
    }

    internal struct FlakeSprite
    {
        public int Size;
        public int Half;
        public byte[] Alpha; // 0..255 soft circular disc mask
    }

    internal sealed class SnowOverlayForm : Form
    {
        private readonly int _screenX;
        private readonly int _screenY;
        private readonly int _screenW;
        private readonly int _screenH;

        private IntPtr _memDc;
        private IntPtr _dibBitmap;
        private IntPtr _oldBitmap;
        private IntPtr _dibBits;
        private byte[] _pixelBuffer;

        private readonly Random _rng = new Random();
        private Flake[] _flakes;
        private FlakeSprite[] _sprites;

        private readonly Dictionary<IntPtr, WindowSnowPile> _piles = new Dictionary<IntPtr, WindowSnowPile>();
        private readonly List<WindowSnowPile> _orderedPiles = new List<WindowSnowPile>();

        private readonly Timer _frameTimer;
        private readonly Stopwatch _clock = new Stopwatch();
        private double _lastTime;
        private double _lastWindowScan;
        private double _lastRelax;
        private double _lastTopmostEnsure;

        private bool _paused;
        private bool _windowSnowEnabled = true;
        private bool _taskbarSnowEnabled = true;
        private bool _hideOnFullscreen = true;
        private bool _isFullscreenActive;
        private float _densityMultiplier = 1.0f;

        private NotifyIcon _trayIcon;
        private ToolStripMenuItem _miPause;
        private ToolStripMenuItem _miWindowSnow;
        private ToolStripMenuItem _miTaskbarSnow;
        private ToolStripMenuItem _miFullscreen;
        private ToolStripMenuItem _miAutostart;
        private ToolStripMenuItem _miDensityLow;
        private ToolStripMenuItem _miDensityNormal;
        private ToolStripMenuItem _miDensityHigh;

        private const string AutostartKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AutostartAppName = "WinterSnowOverlay";

        public SnowOverlayForm()
        {
            _screenX = Native.GetSystemMetrics(Native.SM_XVIRTUALSCREEN);
            _screenY = Native.GetSystemMetrics(Native.SM_YVIRTUALSCREEN);
            _screenW = Math.Max(1, Native.GetSystemMetrics(Native.SM_CXVIRTUALSCREEN));
            _screenH = Math.Max(1, Native.GetSystemMetrics(Native.SM_CYVIRTUALSCREEN));

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            Bounds = new Rectangle(_screenX, _screenY, _screenW, _screenH);

            BuildSprites();
            InitBuffer();
            InitFlakes();
            SetupTrayIcon();

            Native.timeBeginPeriod(1);
            _clock.Start();
            _lastTime = 0;

            _frameTimer = new Timer();
            _frameTimer.Interval = 16; // ~60 FPS
            _frameTimer.Tick += OnFrameTick;
            _frameTimer.Start();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_LAYERED
                            | Native.WS_EX_TRANSPARENT
                            | Native.WS_EX_TOPMOST
                            | Native.WS_EX_TOOLWINDOW
                            | Native.WS_EX_NOACTIVATE;
                cp.Style = Native.WS_POPUP;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        private void InitBuffer()
        {
            IntPtr screenDc = Native.GetDC(IntPtr.Zero);
            _memDc = Native.CreateCompatibleDC(screenDc);

            Native.BITMAPINFO bmi = new Native.BITMAPINFO();
            bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(Native.BITMAPINFOHEADER));
            bmi.bmiHeader.biWidth = _screenW;
            bmi.bmiHeader.biHeight = -_screenH; // top-down DIB
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 32;
            bmi.bmiHeader.biCompression = 0; // BI_RGB

            _dibBitmap = Native.CreateDIBSection(screenDc, ref bmi, 0, out _dibBits, IntPtr.Zero, 0);
            _oldBitmap = Native.SelectObject(_memDc, _dibBitmap);
            Native.ReleaseDC(IntPtr.Zero, screenDc);

            _pixelBuffer = new byte[_screenW * _screenH * 4];
        }

        private void BuildSprites()
        {
            // Soft anti-aliased circular snowflakes matching reference videos (radius 0.9px to 2.7px)
            float[] radii = { 0.95f, 1.25f, 1.55f, 1.90f, 2.25f, 2.65f };
            _sprites = new FlakeSprite[radii.Length];

            for (int k = 0; k < radii.Length; k++)
            {
                float r = radii[k];
                int half = (int)Math.Ceiling(r + 1.5f);
                int size = half * 2 + 1;
                byte[] mask = new byte[size * size];

                for (int y = 0; y < size; y++)
                {
                    float dy = y - half;
                    for (int x = 0; x < size; x++)
                    {
                        float dx = x - half;
                        float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                        // Crisp bright center with smooth anti-aliased edge
                        float inner = r * 0.52f;
                        float outer = r + 0.85f;
                        float a;
                        if (dist <= inner) a = 1.0f;
                        else if (dist >= outer) a = 0.0f;
                        else
                        {
                            float t = (dist - inner) / (outer - inner);
                            // Smoothstep falloff
                            a = 1.0f - (t * t * (3.0f - 2.0f * t));
                        }
                        mask[y * size + x] = (byte)Math.Round(a * 255.0f);
                    }
                }
                _sprites[k] = new FlakeSprite { Size = size, Half = half, Alpha = mask };
            }
        }

        private void InitFlakes()
        {
            // Match reference density (~540 flakes per megapixel -> ~1100 at 1920x1080)
            double megapixels = (_screenW * (double)_screenH) / 1000000.0;
            int count = Math.Max(180, (int)Math.Round(megapixels * 500.0 * _densityMultiplier));
            if (count > 3500) count = 3500;

            _flakes = new Flake[count];
            for (int i = 0; i < count; i++)
            {
                _flakes[i] = CreateFlake(randomY: true);
            }
        }

        private Flake CreateFlake(bool randomY)
        {
            // Depth bias: slightly more small/medium flakes than huge ones, matching reference distribution
            float u = (float)_rng.NextDouble();
            float depth = (float)Math.Pow(u, 1.15); // 0 = far, 1 = near
            int spriteIdx = Math.Min(_sprites.Length - 1, (int)(depth * _sprites.Length));

            float bx = (float)(_rng.NextDouble() * _screenW);
            float y = randomY ? (float)(_rng.NextDouble() * _screenH) : (float)(-_rng.NextDouble() * 40.0 - 4.0);

            // Fall speed calibrated to reference videos (~62 to 122 px/s at 1080p)
            float speedY = 58.0f + depth * 64.0f + (float)(_rng.NextDouble() * 14.0 - 7.0);
            // Gentle individual sinusoidal sway
            float swayAmp = 10.0f + depth * 22.0f + (float)(_rng.NextDouble() * 10.0);
            float swayFreq = 0.45f + (float)(_rng.NextDouble() * 0.65);
            float phase = (float)(_rng.NextDouble() * Math.PI * 2.0);
            float alpha = 0.42f + depth * 0.54f;

            return new Flake
            {
                BaseX = bx,
                X = bx,
                Y = y,
                Radius = _sprites[spriteIdx].Half,
                SpeedY = speedY,
                SwayAmp = swayAmp,
                SwayFreq = swayFreq,
                Phase = phase,
                Alpha = alpha,
                SpriteIndex = spriteIdx
            };
        }

        private void SetupTrayIcon()
        {
            Icon icon = CreateSnowflakeIcon();
            var menu = new ContextMenuStrip();

            _miPause = new ToolStripMenuItem("Пауза", null, (s, e) => TogglePause());
            var miClear = new ToolStripMenuItem("Стряхнуть снег с окон", null, (s, e) => ClearAllPiles());

            _miWindowSnow = new ToolStripMenuItem("Сугробы на окнах Windows", null, (s, e) =>
            {
                _windowSnowEnabled = !_windowSnowEnabled;
                _miWindowSnow.Checked = _windowSnowEnabled;
                if (!_windowSnowEnabled) ClearAllPiles();
            }) { Checked = _windowSnowEnabled };

            _miTaskbarSnow = new ToolStripMenuItem("Сугроб на панели задач", null, (s, e) =>
            {
                _taskbarSnowEnabled = !_taskbarSnowEnabled;
                _miTaskbarSnow.Checked = _taskbarSnowEnabled;
            }) { Checked = _taskbarSnowEnabled };

            var miDensity = new ToolStripMenuItem("Плотность снега");
            _miDensityLow = new ToolStripMenuItem("Лёгкий снег (60%)", null, (s, e) => SetDensity(0.6f));
            _miDensityNormal = new ToolStripMenuItem("Как в оригинале (100%)", null, (s, e) => SetDensity(1.0f)) { Checked = true };
            _miDensityHigh = new ToolStripMenuItem("Снегопад (160%)", null, (s, e) => SetDensity(1.6f));
            miDensity.DropDownItems.AddRange(new ToolStripItem[] { _miDensityLow, _miDensityNormal, _miDensityHigh });

            _miFullscreen = new ToolStripMenuItem("Скрывать в полноэкранных играх/видео", null, (s, e) =>
            {
                _hideOnFullscreen = !_hideOnFullscreen;
                _miFullscreen.Checked = _hideOnFullscreen;
            }) { Checked = _hideOnFullscreen };

            _miAutostart = new ToolStripMenuItem("Автозапуск с Windows", null, (s, e) => ToggleAutostart())
            {
                Checked = IsAutostartEnabled()
            };

            var miExit = new ToolStripMenuItem("Выход", null, (s, e) => Close());

            menu.Items.Add(_miPause);
            menu.Items.Add(miClear);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_miWindowSnow);
            menu.Items.Add(_miTaskbarSnow);
            menu.Items.Add(miDensity);
            menu.Items.Add(_miFullscreen);
            menu.Items.Add(_miAutostart);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(miExit);

            _trayIcon = new NotifyIcon
            {
                Icon = icon,
                Text = "Winter Snow Overlay — Снег поверх окон",
                ContextMenuStrip = menu,
                Visible = true
            };
            _trayIcon.DoubleClick += (s, e) => TogglePause();
        }

        private static Icon CreateSnowflakeIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (Brush bg = new SolidBrush(Color.FromArgb(220, 34, 46, 58)))
                    g.FillEllipse(bg, 1, 1, 30, 30);
                using (Pen pen = new Pen(Color.FromArgb(245, 235, 245, 255), 2.2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    float cx = 16f, cy = 16f, r = 9.5f;
                    for (int i = 0; i < 6; i++)
                    {
                        double ang = i * Math.PI / 3.0;
                        g.DrawLine(pen, cx, cy, cx + (float)Math.Cos(ang) * r, cy + (float)Math.Sin(ang) * r);
                    }
                }
                return Icon.FromHandle(bmp.GetHicon());
            }
        }

        private void TogglePause()
        {
            _paused = !_paused;
            _miPause.Text = _paused ? "Продолжить" : "Пауза";
            if (_paused)
            {
                Array.Clear(_pixelBuffer, 0, _pixelBuffer.Length);
                PresentBuffer();
            }
        }

        private void ClearAllPiles()
        {
            foreach (var p in _piles.Values) p.Clear();
        }

        private void SetDensity(float mult)
        {
            _densityMultiplier = mult;
            _miDensityLow.Checked = Math.Abs(mult - 0.6f) < 0.05f;
            _miDensityNormal.Checked = Math.Abs(mult - 1.0f) < 0.05f;
            _miDensityHigh.Checked = Math.Abs(mult - 1.6f) < 0.05f;
            InitFlakes();
        }

        private static bool IsAutostartEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AutostartKeyPath, false))
                {
                    if (key == null) return false;
                    object val = key.GetValue(AutostartAppName);
                    return val != null && val.ToString().Length > 0;
                }
            }
            catch { return false; }
        }

        private void ToggleAutostart()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AutostartKeyPath, true))
                {
                    if (key == null) return;
                    if (IsAutostartEnabled())
                    {
                        key.DeleteValue(AutostartAppName, false);
                        _miAutostart.Checked = false;
                    }
                    else
                    {
                        string exePath = Application.ExecutablePath;
                        key.SetValue(AutostartAppName, "\"" + exePath + "\"");
                        _miAutostart.Checked = true;
                    }
                }
            }
            catch { }
        }

        private void ScanWindows()
        {
            foreach (var p in _piles.Values) p.SeenThisFrame = false;
            _orderedPiles.Clear();

            List<Native.RECT> occluders = new List<Native.RECT>();
            IntPtr myHandle = Handle;
            bool fullscreenFound = false;

            Native.EnumWindows((hwnd, lParam) =>
            {
                if (hwnd == myHandle) return true;
                if (!Native.IsWindowVisible(hwnd) || Native.IsIconic(hwnd)) return true;

                int cloaked = 0;
                if (Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out cloaked, sizeof(int)) == 0 && cloaked != 0)
                    return true;

                StringBuilder clsBuf = new StringBuilder(64);
                Native.GetClassName(hwnd, clsBuf, clsBuf.Capacity);
                string cls = clsBuf.ToString();

                bool isTaskbar = cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd";

                // Skip desktop shell hosts and invisible helper windows
                if (cls == "Progman" || cls == "WorkerW" || cls == "Windows.UI.Core.CoreWindow"
                    || cls == "EdgeUiInputTopWndClass" || cls == "DummyDWMListenerWindow"
                    || cls == "ForegroundStaging" || cls == "ApplicationManager_DesktopShellWindow"
                    || cls == "MultitaskingViewFrame")
                    return true;

                int exStyle = Native.GetWindowLong(hwnd, Native.GWL_EXSTYLE);
                if (!isTaskbar)
                {
                    if ((exStyle & Native.WS_EX_TOOLWINDOW) != 0) return true;
                    if ((exStyle & Native.WS_EX_LAYERED) != 0)
                    {
                        uint crKey, dwFlags;
                        byte bAlpha;
                        if (Native.GetLayeredWindowAttributes(hwnd, out crKey, out bAlpha, out dwFlags))
                        {
                            if ((dwFlags & Native.LWA_ALPHA) != 0 && bAlpha < 20) return true;
                        }
                    }
                    if (Native.GetWindowTextLength(hwnd) == 0) return true;
                }

                Native.RECT r;
                if (Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_EXTENDED_FRAME_BOUNDS, out r, Marshal.SizeOf(typeof(Native.RECT))) != 0)
                {
                    if (!Native.GetWindowRect(hwnd, out r)) return true;
                }

                if (r.Width < 120 || r.Height < 28) return true;

                // Convert to virtual-screen local coordinates
                r.Left -= _screenX;
                r.Right -= _screenX;
                r.Top -= _screenY;
                r.Bottom -= _screenY;

                // Check fullscreen window (covering an entire monitor)
                if (!isTaskbar && _hideOnFullscreen)
                {
                    foreach (Screen scr in Screen.AllScreens)
                    {
                        int sl = scr.Bounds.Left - _screenX;
                        int st = scr.Bounds.Top - _screenY;
                        int sr = scr.Bounds.Right - _screenX;
                        int sb = scr.Bounds.Bottom - _screenY;
                        if (r.Left <= sl + 1 && r.Top <= st + 1 && r.Right >= sr - 1 && r.Bottom >= sb - 1)
                        {
                            if (hwnd == Native.GetForegroundWindow())
                                fullscreenFound = true;
                        }
                    }
                }

                // Compute exposed segments along the window's top edge (not covered by windows in front)
                bool collectPile = (isTaskbar && _taskbarSnowEnabled) || (!isTaskbar && _windowSnowEnabled);
                if (collectPile && r.Top >= 6 && r.Top < _screenH - 4 && r.Right > 0 && r.Left < _screenW)
                {
                    int segL = Math.Max(0, r.Left + 4);
                    int segR = Math.Min(_screenW - 1, r.Right - 4);
                    if (segR > segL + 16)
                    {
                        List<Span> spans = ComputeExposedSpans(segL, segR, r.Top, occluders);
                        if (spans.Count > 0)
                        {
                            WindowSnowPile pile;
                            if (!_piles.TryGetValue(hwnd, out pile))
                            {
                                pile = new WindowSnowPile(hwnd, r, isTaskbar);
                                _piles[hwnd] = pile;
                            }
                            else
                            {
                                pile.UpdateRect(r);
                            }
                            pile.ExposedSpans = spans;
                            pile.SeenThisFrame = true;
                            _orderedPiles.Add(pile);
                        }
                    }
                }

                // Add this opaque window as an occluder for windows behind it
                occluders.Add(r);
                return true;
            }, IntPtr.Zero);

            _isFullscreenActive = fullscreenFound;

            // Remove closed or minimized windows
            List<IntPtr> stale = null;
            foreach (var kv in _piles)
            {
                if (!kv.Value.SeenThisFrame)
                {
                    if (stale == null) stale = new List<IntPtr>();
                    stale.Add(kv.Key);
                }
            }
            if (stale != null)
            {
                for (int i = 0; i < stale.Count; i++) _piles.Remove(stale[i]);
            }
        }

        private static List<Span> ComputeExposedSpans(int left, int right, int topY, List<Native.RECT> occluders)
        {
            List<Span> spans = new List<Span>(4);
            spans.Add(new Span(left, right));

            // A window in front blocks the snowdrift on this top edge if it overlaps [topY - 22 .. topY + 2]
            int checkTop = topY - 18;
            int checkBottom = topY + 2;

            for (int i = 0; i < occluders.Count && spans.Count > 0; i++)
            {
                Native.RECT occ = occluders[i];
                if (occ.Bottom <= checkTop || occ.Top >= checkBottom) continue;
                if (occ.Right <= left || occ.Left >= right) continue;

                List<Span> next = new List<Span>(spans.Count + 1);
                for (int s = 0; s < spans.Count; s++)
                {
                    Span cur = spans[s];
                    if (occ.Right <= cur.Left || occ.Left >= cur.Right)
                    {
                        next.Add(cur);
                    }
                    else
                    {
                        if (occ.Left > cur.Left + 2) next.Add(new Span(cur.Left, occ.Left));
                        if (occ.Right < cur.Right - 2) next.Add(new Span(occ.Right, cur.Right));
                    }
                }
                spans = next;
            }
            return spans;
        }

        private void OnFrameTick(object sender, EventArgs e)
        {
            if (_paused) return;

            double now = _clock.Elapsed.TotalSeconds;
            double dt = now - _lastTime;
            _lastTime = now;
            if (dt <= 0 || dt > 0.08) dt = 0.016;

            if (now - _lastWindowScan >= 0.05) // 20 Hz window tracking
            {
                _lastWindowScan = now;
                ScanWindows();
            }

            if (now - _lastTopmostEnsure >= 1.5)
            {
                _lastTopmostEnsure = now;
                Native.SetWindowPos(Handle, Native.HWND_TOPMOST, 0, 0, 0, 0,
                    Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
            }

            if (_isFullscreenActive)
            {
                Array.Clear(_pixelBuffer, 0, _pixelBuffer.Length);
                PresentBuffer();
                return;
            }

            // Relax snowdrifts periodically for smooth natural mounds
            if (now - _lastRelax >= 0.12)
            {
                _lastRelax = now;
                for (int i = 0; i < _orderedPiles.Count; i++)
                    _orderedPiles[i].Relax();
            }

            UpdateFlakes((float)now, (float)dt);
            RenderFrame();
            PresentBuffer();
        }

        private void UpdateFlakes(float now, float dt)
        {
            int pileCount = _orderedPiles.Count;
            bool checkPiles = (_windowSnowEnabled || _taskbarSnowEnabled) && pileCount > 0;

            for (int i = 0; i < _flakes.Length; i++)
            {
                Flake f = _flakes[i];
                float prevY = f.Y;
                f.Y += f.SpeedY * dt;
                f.X = f.BaseX + (float)Math.Sin(now * f.SwayFreq + f.Phase) * f.SwayAmp;

                if (f.X < -8) f.BaseX += _screenW + 16;
                else if (f.X > _screenW + 8) f.BaseX -= _screenW + 16;

                bool landed = false;
                if (checkPiles && prevY >= 0)
                {
                    // Check windows in front-to-back order
                    for (int p = 0; p < pileCount; p++)
                    {
                        WindowSnowPile pile = _orderedPiles[p];
                        if (f.X < pile.Rect.Left + 3 || f.X > pile.Rect.Right - 3) continue;

                        float pileH = pile.GetHeightAtWorldX(f.X);
                        float surfaceY = pile.Rect.Top - pileH * 0.85f;
                        if (prevY <= surfaceY + 2.0f && f.Y >= surfaceY - 1.0f)
                        {
                            // Deposit amount scales with flake size -> gradual visible accumulation over ~15-60s
                            float deposit = 0.55f + (f.SpriteIndex * 0.22f);
                            if (pile.Deposit(f.X, deposit))
                            {
                                landed = true;
                                break;
                            }
                        }
                    }
                }

                if (landed || f.Y > _screenH + 8)
                {
                    _flakes[i] = CreateFlake(randomY: false);
                }
                else
                {
                    _flakes[i] = f;
                }
            }
        }

        private void RenderFrame()
        {
            Array.Clear(_pixelBuffer, 0, _pixelBuffer.Length);

            // 1. Draw snowdrifts along exposed window top edges (back-to-front order)
            for (int p = _orderedPiles.Count - 1; p >= 0; p--)
            {
                DrawSnowPile(_orderedPiles[p]);
            }

            // 2. Draw all falling snowflakes with sub-pixel-clean premultiplied alpha blending
            for (int i = 0; i < _flakes.Length; i++)
            {
                DrawFlake(_flakes[i]);
            }
        }

        private void DrawSnowPile(WindowSnowPile pile)
        {
            int topY = pile.Rect.Top;
            int leftX = pile.Rect.Left;
            int binSize = pile.BinSize;
            float[] heights = pile.Heights;
            int nBins = heights.Length;
            int stride = _screenW * 4;

            for (int s = 0; s < pile.ExposedSpans.Count; s++)
            {
                Span sp = pile.ExposedSpans[s];
                int x0 = Math.Max(0, sp.Left);
                int x1 = Math.Min(_screenW - 1, sp.Right);

                for (int x = x0; x <= x1; x++)
                {
                    float fBin = (x - leftX) / (float)binSize;
                    int b0 = (int)fBin;
                    if (b0 < 0 || b0 >= nBins) continue;
                    int b1 = Math.Min(nBins - 1, b0 + 1);
                    float frac = fBin - b0;
                    float h = heights[b0] * (1.0f - frac) + heights[b1] * frac;
                    if (h < 0.35f) continue;

                    // Soft smooth taper near exposed span boundaries
                    int dEdge = Math.Min(x - x0, x1 - x);
                    if (dEdge < 4) h *= (dEdge + 1) * 0.2f;

                    int yBottom = Math.Min(_screenH - 1, topY + 1);
                    int yTopInt = (int)Math.Floor(topY - h);
                    int yStart = Math.Max(0, yTopInt - 1);

                    float surfaceExact = topY - h;

                    for (int y = yStart; y <= yBottom; y++)
                    {
                        // Anti-aliased top edge coverage
                        float cov = (y + 1.0f) - surfaceExact;
                        if (cov <= 0f) continue;
                        if (cov > 1f) cov = 1f;

                        // Gentle vertical gradient matching reference video 2's soft cool snowy-grey tone:
                        // bright icy-white near crest -> soft cool grey-blue near window top border
                        float depthFrac = Math.Max(0f, Math.Min(1f, (y - surfaceExact) / Math.Max(2.0f, h)));
                        float r = 228.0f - depthFrac * 44.0f;
                        float g = 236.0f - depthFrac * 40.0f;
                        float b = 244.0f - depthFrac * 34.0f;

                        // Subtle specular highlight right on the top crest (first 2px)
                        if (y - surfaceExact < 1.8f)
                        {
                            r = Math.Min(250f, r + 14f);
                            g = Math.Min(252f, g + 12f);
                            b = Math.Min(255f, b + 10f);
                        }

                        // Soft base alpha (~0.84) with crisp edge AA
                        float alpha = cov * (0.86f - depthFrac * 0.06f);
                        // Soft bottom 1px blend into the window border
                        if (y == topY + 1) alpha *= 0.45f;

                        int aByte = (int)(alpha * 255.0f);
                        if (aByte <= 0) continue;

                        int idx = y * stride + x * 4;
                        // Premultiplied BGRA
                        byte pb = (byte)((b * aByte) / 255);
                        byte pg = (byte)((g * aByte) / 255);
                        byte pr = (byte)((r * aByte) / 255);
                        byte pa = (byte)aByte;

                        // Source-over blend onto buffer
                        int invA = 255 - pa;
                        _pixelBuffer[idx] = (byte)(pb + (_pixelBuffer[idx] * invA) / 255);
                        _pixelBuffer[idx + 1] = (byte)(pg + (_pixelBuffer[idx + 1] * invA) / 255);
                        _pixelBuffer[idx + 2] = (byte)(pr + (_pixelBuffer[idx + 2] * invA) / 255);
                        _pixelBuffer[idx + 3] = (byte)(pa + (_pixelBuffer[idx + 3] * invA) / 255);
                    }
                }
            }
        }

        private void DrawFlake(Flake f)
        {
            FlakeSprite sp = _sprites[f.SpriteIndex];
            int cx = (int)Math.Round(f.X);
            int cy = (int)Math.Round(f.Y);
            int x0 = cx - sp.Half;
            int y0 = cy - sp.Half;
            int size = sp.Size;

            if (x0 + size <= 0 || y0 + size <= 0 || x0 >= _screenW || y0 >= _screenH)
                return;

            int alphaScale = (int)(f.Alpha * 255.0f);
            int stride = _screenW * 4;
            byte[] mask = sp.Alpha;

            int syStart = y0 < 0 ? -y0 : 0;
            int syEnd = (y0 + size > _screenH) ? (_screenH - y0) : size;
            int sxStart = x0 < 0 ? -x0 : 0;
            int sxEnd = (x0 + size > _screenW) ? (_screenW - x0) : size;

            for (int sy = syStart; sy < syEnd; sy++)
            {
                int rowOff = (y0 + sy) * stride + (x0 + sxStart) * 4;
                int mOff = sy * size + sxStart;
                for (int sx = sxStart; sx < sxEnd; sx++)
                {
                    int ma = mask[mOff++];
                    if (ma > 0)
                    {
                        int pa = (ma * alphaScale) >> 8;
                        if (pa > 0)
                        {
                            // Pure soft white-cool snowflake (R=248, G=251, B=255) premultiplied
                            int pb = pa;
                            int pg = (pa * 251) >> 8;
                            int pr = (pa * 248) >> 8;

                            int invA = 255 - pa;
                            int nb = pb + ((_pixelBuffer[rowOff] * invA) >> 8);
                            int ng = pg + ((_pixelBuffer[rowOff + 1] * invA) >> 8);
                            int nr = pr + ((_pixelBuffer[rowOff + 2] * invA) >> 8);
                            int na = pa + ((_pixelBuffer[rowOff + 3] * invA) >> 8);

                            _pixelBuffer[rowOff] = nb > 255 ? (byte)255 : (byte)nb;
                            _pixelBuffer[rowOff + 1] = ng > 255 ? (byte)255 : (byte)ng;
                            _pixelBuffer[rowOff + 2] = nr > 255 ? (byte)255 : (byte)nr;
                            _pixelBuffer[rowOff + 3] = na > 255 ? (byte)255 : (byte)na;
                        }
                    }
                    rowOff += 4;
                }
            }
        }

        private void PresentBuffer()
        {
            Marshal.Copy(_pixelBuffer, 0, _dibBits, _pixelBuffer.Length);

            Native.POINT ptDst = new Native.POINT(_screenX, _screenY);
            Native.SIZE sz = new Native.SIZE(_screenW, _screenH);
            Native.POINT ptSrc = new Native.POINT(0, 0);
            Native.BLENDFUNCTION blend = new Native.BLENDFUNCTION
            {
                BlendOp = Native.AC_SRC_OVER,
                BlendFlags = 0,
                SourceConstantAlpha = 255,
                AlphaFormat = Native.AC_SRC_ALPHA
            };

            Native.UpdateLayeredWindow(Handle, IntPtr.Zero, ref ptDst, ref sz, _memDc, ref ptSrc, 0, ref blend, Native.ULW_ALPHA);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _frameTimer.Stop();
            _frameTimer.Dispose();
            Native.timeEndPeriod(1);

            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }

            if (_memDc != IntPtr.Zero)
            {
                Native.SelectObject(_memDc, _oldBitmap);
                Native.DeleteObject(_dibBitmap);
                Native.DeleteDC(_memDc);
                _memDc = IntPtr.Zero;
            }
            base.OnFormClosing(e);
        }

        [STAThread]
        public static void Main()
        {
            bool createdNew;
            using (var mutex = new System.Threading.Mutex(true, "Global\\WinterSnowOverlay_SingleInstance_v1", out createdNew))
            {
                if (!createdNew) return;

                // Enable Per-Monitor DPI v2 awareness so window rects match physical pixels 1:1
                try
                {
                    Native.SetProcessDpiAwarenessContext(new IntPtr(-4)); // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2
                }
                catch
                {
                    try { Native.SetProcessDPIAware(); } catch { }
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new SnowOverlayForm());
            }
        }
    }
}
