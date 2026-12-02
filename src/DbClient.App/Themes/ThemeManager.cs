using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using DbClient.Core.Services;
using Microsoft.Win32;

namespace DbClient.App.Themes;

public sealed class ThemeResources : ResourceDictionary
{
    public ThemeResources() => ThemeManager.Attach(this);
}

public static class ThemeManager
{
    private static readonly (string Key, string Dark, string Light)[] Palette =
    [
        ("Bg.Canvas",        "#0B0B0B",   "#F5F6F8"),
        ("Bg.App",           "#131313",   "#FFFFFF"),
        ("Bg.Rail",          "#0E0E0E",   "#EEF0F3"),
        ("Bg.Sidebar",       "#171717",   "#FAFBFC"),
        ("Bg.Card",          "#181818",   "#FFFFFF"),
        ("Bg.Surface",       "#131313",   "#FFFFFF"),
        ("Bg.SurfaceRaised", "#1E1E1E",   "#FFFFFF"),
        ("Bg.Input",         "#0AFFFFFF", "#FFFFFF"),
        ("Bg.Track",         "#12FFFFFF", "#EEF0F3"),
        ("Bg.Hover",         "#10FFFFFF", "#0A1A2430"),
        ("Bg.Pressed",       "#24000000", "#121A2430"),
        ("Bg.Selected",      "#1AFFFFFF", "#0F1A2430"),
        ("Bg.Overlay",       "#A6000000", "#4D1A2430"),
        ("Bg.RowAlt",        "#06FFFFFF", "#041A2430"),
        ("Border.Subtle",    "#14FFFFFF", "#131A2430"),
        ("Border.Default",   "#21FFFFFF", "#1F1A2430"),
        ("Border.Strong",    "#5CFFFFFF", "#6E000000"),
        ("Text.Primary",     "#EEEEEE",   "#141414"),
        ("Text.Secondary",   "#A8A8A8",   "#4D4D4D"),
        ("Text.Tertiary",    "#8F8F8F",   "#646464"),
        ("Text.Disabled",    "#5C5C5C",   "#A6A6A6"),
        ("Text.OnDanger",    "#FFFFFF",   "#FFFFFF"),
        ("Success",          "#5BD48A",   "#18794E"),
        ("Warning",          "#FF9F43",   "#A65300"),
        ("Danger",           "#FF6B6B",   "#CD2B31"),
        ("Danger.Fill",      "#D93A3A",   "#CD2B31"),
        ("Success.Subtle",   "#245BD48A", "#1718794E"),
        ("Danger.Subtle",    "#26FF6B6B", "#17CD2B31"),
        ("Icon.Object",      "#7CAEFF",   "#2563EB"),
        ("Icon.View",        "#B79CFF",   "#7240D6"),
        ("Icon.Query",       "#FF9F5A",   "#B4530B"),
        ("Icon.Column",      "#4FD1D9",   "#0B7A85"),
        ("Icon.Index",       "#6EDB98",   "#1F7A45"),
        ("Icon.Routine",     "#F28CC6",   "#AE2F72"),
        ("Icon.Type",        "#F2C94C",   "#876600"),
        ("Engine.PostgreSql",        "#8DA8FF",   "#3451C9"),
        ("Engine.PostgreSql.Subtle", "#298DA8FF", "#1A3451C9"),
        ("Engine.MySql",             "#46D6C0",   "#0B7F70"),
        ("Engine.MySql.Subtle",      "#2946D6C0", "#1A0B7F70"),
        ("Engine.SqlServer",         "#FF8296",   "#C42D4B"),
        ("Engine.SqlServer.Subtle",  "#29FF8296", "#1AC42D4B"),
        ("Engine.Sqlite",            "#6CC4F5",   "#16729F"),
        ("Engine.Sqlite.Subtle",     "#296CC4F5", "#1A16729F"),
        ("Pending",          "#FF9F43",   "#A65300"),
        ("Pending.Subtle",   "#2EFF9F43", "#1FA65300"),
        ("Text.OnPending",   "#1A0E02",   "#FFFFFF"),
    ];

    private static ResourceDictionary? _dict;
    private static AppTheme _mode;
    private static string? _applied;

    public static bool IsDark { get; private set; }

    public static AppTheme Mode
    {
        get => _mode;
        set { _mode = value; Apply(); }
    }

    public static event EventHandler? ThemeChanged;

    internal static void Attach(ResourceDictionary dict)
    {
        _dict = dict;
        Hint.RegisterClassHandlers();
        ClickAwayUnfocus.Register();
        Apply();
    }

    public static void Apply()
    {
        if (_dict is null) return;

        var dark = _mode == AppTheme.System ? ReadDword(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1) == 0 : _mode == AppTheme.Dark;
        var highContrast = SystemParameters.HighContrast;
        var signature = $"{dark}|{highContrast}";
        if (signature == _applied) return;
        _applied = signature;
        IsDark = dark;

        foreach (var (key, d, l) in Palette)
            _dict["Brush." + key] = highContrast ? HighContrastBrush(key) : Frozen(Parse(dark ? d : l));

        var accent = dark ? Color.FromRgb(0xFA, 0xCC, 0x15) : Color.FromRgb(0xA1, 0x62, 0x07);
        var tint = dark ? accent : Color.FromRgb(0xFD, 0xE0, 0x47);
        var onAccent = Contrast(accent, Colors.White) >= Contrast(accent, Colors.Black) ? Colors.White : Color.FromRgb(0x1A, 0x14, 0x00);
        var hover = Mix(accent, dark ? Colors.White : Colors.Black, dark ? 0.12 : 0.08);
        var pressed = Mix(accent, Colors.Black, dark ? 0.14 : 0.16);
        if (highContrast)
        {
            accent = tint = hover = pressed = SystemColors.HighlightColor;
            onAccent = SystemColors.HighlightTextColor;
        }

        _dict["Brush.Accent"] = Frozen(accent);
        _dict["Brush.Accent.Hover"] = Frozen(hover);
        _dict["Brush.Accent.Pressed"] = Frozen(pressed);
        _dict["Brush.Accent.Subtle"] = Frozen(WithAlpha(tint, dark ? 0x2B : 0x80));
        _dict["Brush.Border.Focus"] = Frozen(accent);
        _dict["Brush.Accent.Line"] = Frozen(dark || highContrast ? accent : Color.FromRgb(0xFA, 0xCC, 0x15));
        _dict["Brush.Focus.Halo"] = Frozen(WithAlpha(accent, dark ? 0x47 : 0x38));
        _dict["Brush.Text.OnAccent"] = Frozen(onAccent);
        _dict["Brush.Accent.Fill"] = highContrast ? Frozen(accent) : Gradient(Color.FromRgb(0xFE, 0xE7, 0x5C), Color.FromRgb(0xFA, 0xC5, 0x15));
        _dict["Brush.Accent.Sheen"] = Frozen(highContrast ? Colors.Transparent : WithAlpha(Colors.White, 0x38));
        _dict["Brush.Text.OnFill"] = highContrast ? SystemColors.HighlightTextBrush : Frozen(Color.FromRgb(0x1A, 0x14, 0x00));
        _dict["Brush.Edge"] = highContrast ? SystemColors.WindowTextBrush : Gradient(dark ? Color.FromArgb(0x2B, 0xFF, 0xFF, 0xFF) : Color.FromArgb(0x10, 0x00, 0x00, 0x00), dark ? Color.FromArgb(0x10, 0xFF, 0xFF, 0xFF) : Color.FromArgb(0x26, 0x00, 0x00, 0x00));
        _dict["Brush.Glow"] = highContrast ? Brushes.Transparent : Glow(WithAlpha(tint, dark ? 0x10 : 0x00));

        _dict["Shadow.Popup"] = Shadow(blur: 18, depth: 5, opacity: dark ? 0.55 : 0.16);
        _dict["Shadow.Card"] = Shadow(blur: 14, depth: 3, opacity: dark ? 0.45 : 0.08);

        if (Application.Current is { } app)
            foreach (Window w in app.Windows) SetDarkTitleBar(w);

        ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    public static readonly DependencyProperty TrackThemeProperty = DependencyProperty.RegisterAttached(
        "TrackTheme", typeof(bool), typeof(ThemeManager), new PropertyMetadata(false, OnTrackThemeChanged));

    public static bool GetTrackTheme(DependencyObject d) => (bool)d.GetValue(TrackThemeProperty);
    public static void SetTrackTheme(DependencyObject d, bool value) => d.SetValue(TrackThemeProperty, value);

    private static void OnTrackThemeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Window w || e.NewValue is not true) return;
        if (new WindowInteropHelper(w).Handle != IntPtr.Zero) Hook(w);
        else w.SourceInitialized += (_, _) => Hook(w);
    }

    private static void Hook(Window w)
    {
        SetDarkTitleBar(w);
        HwndSource.FromHwnd(new WindowInteropHelper(w).Handle)?.AddHook(WndProc);
    }

    private static IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        const int WM_SETTINGCHANGE = 0x001A, WM_SYSCOLORCHANGE = 0x0015, WM_THEMECHANGED = 0x031A;
        if (msg is WM_SETTINGCHANGE or WM_SYSCOLORCHANGE or WM_THEMECHANGED)
            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, Apply);
        return IntPtr.Zero;
    }

    private static void SetDarkTitleBar(Window w)
    {
        var hwnd = new WindowInteropHelper(w).Handle;
        if (hwnd == IntPtr.Zero || !GetTrackTheme(w)) return;
        const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        var on = IsDark ? 1 : 0;
        _ = DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref on, sizeof(int));
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    private static int ReadDword(string path, string name, int fallback)
    {
        using var key = Registry.CurrentUser.OpenSubKey(path);
        return key?.GetValue(name) is int v ? v : fallback;
    }

    private static LinearGradientBrush Gradient(Color top, Color bottom)
    {
        var b = new LinearGradientBrush(top, bottom, 90);
        b.Freeze();
        return b;
    }

    private static RadialGradientBrush Glow(Color color)
    {
        var b = new RadialGradientBrush(color, WithAlpha(color, 0)) { Center = new Point(0, 0), GradientOrigin = new Point(0, 0), RadiusX = 0.45, RadiusY = 0.6 };
        b.Freeze();
        return b;
    }

    private static Color Parse(string hex) =>
        hex.Length == 9
            ? Color.FromArgb(Byte(hex, 1), Byte(hex, 3), Byte(hex, 5), Byte(hex, 7))
            : Color.FromRgb(Byte(hex, 1), Byte(hex, 3), Byte(hex, 5));

    private static byte Byte(string hex, int at) => byte.Parse(hex.AsSpan(at, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);

    private static SolidColorBrush Frozen(Color c)
    {
        var b = new SolidColorBrush(c);
        b.Freeze();
        return b;
    }

    private static Color WithAlpha(Color c, int a) => Color.FromArgb((byte)a, c.R, c.G, c.B);

    private static Color Mix(Color a, Color b, double t) => Color.FromRgb(
        (byte)Math.Round(a.R + (b.R - a.R) * t), (byte)Math.Round(a.G + (b.G - a.G) * t), (byte)Math.Round(a.B + (b.B - a.B) * t));

    private static double Contrast(Color a, Color b)
    {
        double l1 = Luminance(a), l2 = Luminance(b);
        return (Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.05);
    }

    private static double Luminance(Color c)
    {
        static double Ch(byte v) { var s = v / 255.0; return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4); }
        return 0.2126 * Ch(c.R) + 0.7152 * Ch(c.G) + 0.0722 * Ch(c.B);
    }

    private static DropShadowEffect Shadow(double blur, double depth, double opacity)
    {
        var e = new DropShadowEffect { BlurRadius = blur, ShadowDepth = depth, Direction = 270, Opacity = opacity, Color = Colors.Black, RenderingBias = RenderingBias.Performance };
        e.Freeze();
        return e;
    }

    private static Brush HighContrastBrush(string key) => key switch
    {
        "Text.Disabled" => SystemColors.GrayTextBrush,
        "Text.OnDanger" => SystemColors.HighlightTextBrush,
        _ when key.StartsWith("Text.", StringComparison.Ordinal) => SystemColors.WindowTextBrush,
        "Bg.Overlay" => Brushes.Transparent,
        "Bg.Hover" or "Bg.Pressed" or "Bg.Selected" or "Bg.RowAlt" or "Success.Subtle" or "Danger.Subtle" or "Pending.Subtle" => Brushes.Transparent,
        "Pending" => SystemColors.HighlightBrush,
        _ when key.StartsWith("Bg.", StringComparison.Ordinal) => SystemColors.WindowBrush,
        "Danger.Fill" => SystemColors.HighlightBrush,
        _ => SystemColors.WindowTextBrush,
    };
}
