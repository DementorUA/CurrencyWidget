using CurrencyWidget.WinUI.Application.Abstractions;
using System.ComponentModel;
using System.Runtime.InteropServices;
using WinRT.Interop;

namespace CurrencyWidget.WinUI.Platform.Windows;

public static partial class WidgetWindowTools
{
    private const byte TransparentAccentTintAlpha = 46;
    private const byte TransparentLayeredWindowOpacity = 168;

    public static void ApplyTransparentWindow(Window window, IWidgetLogger? logger = null)
    {
        var hwnd = WindowNative.GetWindowHandle(window);

        EnableLayeredWindowStyle(hwnd);
        TryEnableAcrylicBlur(hwnd, TransparentAccentTintAlpha, logger);
        SetLayeredWindowOpacity(hwnd, TransparentLayeredWindowOpacity, logger);
        ApplyBorderlessDwmChrome(hwnd, cornerPreference: DwmwcpRound, extendGlass: false, logger);
        NotifyFrameChanged(hwnd, logger);
    }

    public static void ApplyAcrylicWindow(Window window, IWidgetLogger? logger = null)
    {
        var hwnd = WindowNative.GetWindowHandle(window);

        ResetLayeredWindowStyle(hwnd);
        ApplyBorderlessDwmChrome(hwnd, cornerPreference: DwmwcpRound, extendGlass: false, logger);
        NotifyFrameChanged(hwnd, logger);
    }

    public static void ApplyDarkWindow(Window window, IWidgetLogger? logger = null)
    {
        var hwnd = WindowNative.GetWindowHandle(window);

        ResetLayeredWindowStyle(hwnd);
        ApplyBorderlessDwmChrome(hwnd, cornerPreference: DwmwcpRound, extendGlass: false, logger);
        NotifyFrameChanged(hwnd, logger);
    }

    private static void ApplyBorderlessDwmChrome(IntPtr hwnd, int cornerPreference, bool extendGlass, IWidgetLogger? logger)
    {
        var borderColor = DwmwaColorNone;

        SetDwmAttribute(hwnd, DwmwaWindowCornerPreference, ref cornerPreference, nameof(DwmwaWindowCornerPreference), logger);
        SetDwmAttribute(hwnd, DwmwaBorderColor, ref borderColor, nameof(DwmwaBorderColor), logger);

        var margins = new DwmMargins
        {
            Left = extendGlass ? -1 : 0,
            Right = extendGlass ? -1 : 0,
            Top = extendGlass ? -1 : 0,
            Bottom = extendGlass ? -1 : 0
        };

        var result = DwmExtendFrameIntoClientArea(hwnd, ref margins);
        if (result != 0)
            logger?.Error($"DwmExtendFrameIntoClientArea failed. HRESULT: {result}", new Win32Exception(result));
    }

    private static void ResetLayeredWindowStyle(IntPtr hwnd)
    {
        var exStyle = GetWindowLongPtr(hwnd, GwlExStyle).ToInt64();
        exStyle &= ~WsExLayered;
        SetWindowLongPtr(hwnd, GwlExStyle, new IntPtr(exStyle));
    }

    private static void EnableLayeredWindowStyle(IntPtr hwnd)
    {
        var exStyle = GetWindowLongPtr(hwnd, GwlExStyle).ToInt64();
        exStyle |= WsExLayered;
        SetWindowLongPtr(hwnd, GwlExStyle, new IntPtr(exStyle));
    }

    private static bool TryEnableAcrylicBlur(IntPtr hwnd, byte tintOpacity, IWidgetLogger? logger)
    {
        var accent = new AccentPolicy
        {
            AccentState = AccentEnableAcrylicBlurBehind,
            AccentFlags = 0,
            GradientColor = CreateAbgrColor(alpha: tintOpacity, red: 16, green: 17, blue: 22),
            AnimationId = 0
        };

        var accentSize = Marshal.SizeOf<AccentPolicy>();
        var accentPtr = Marshal.AllocHGlobal(accentSize);

        try
        {
            Marshal.StructureToPtr(accent, accentPtr, fDeleteOld: false);

            var data = new WindowCompositionAttributeData
            {
                Attribute = WcaAccentPolicy,
                Data = accentPtr,
                SizeOfData = accentSize
            };

            if (SetWindowCompositionAttribute(hwnd, ref data))
                return true;

            var errorCode = Marshal.GetLastPInvokeError();
            logger?.Error($"SetWindowCompositionAttribute transparent accent failed. Win32 error code: {errorCode}", new Win32Exception(errorCode));
            return false;
        }
        finally
        {
            Marshal.FreeHGlobal(accentPtr);
        }
    }

    private static bool SetLayeredWindowOpacity(IntPtr hwnd, byte opacity, IWidgetLogger? logger)
    {
        if (SetLayeredWindowAttributes(hwnd, colorKey: 0, opacity, LwaAlpha))
            return true;

        var errorCode = Marshal.GetLastPInvokeError();
        logger?.Error($"SetLayeredWindowAttributes alpha failed. Win32 error code: {errorCode}", new Win32Exception(errorCode));
        return false;
    }

    private static int CreateAbgrColor(byte alpha, byte red, byte green, byte blue)
    {
        var value = ((uint)alpha << 24) | ((uint)blue << 16) | ((uint)green << 8) | red;
        return unchecked((int)value);
    }

    private static void SetDwmAttribute(IntPtr hwnd, int attribute, ref int value, string name, IWidgetLogger? logger)
    {
        var result = DwmSetWindowAttribute(hwnd, attribute, ref value, sizeof(int));
        if (result != 0)
            logger?.Error($"DwmSetWindowAttribute failed for {name}. HRESULT: {result}", new Win32Exception(result));
    }

    private static void NotifyFrameChanged(IntPtr hwnd, IWidgetLogger? logger = null)
    {
        var updated = SetWindowPos(
            hwnd,
            IntPtr.Zero,
            0,
            0,
            0,
            0,
            SwpNoMove | SwpNoSize | SwpNoZOrder | SwpNoActivate | SwpFrameChanged);

        if (!updated)
        {
            var errorCode = Marshal.GetLastPInvokeError();
            logger?.Error($"SetWindowPos frame update failed. Win32 error code: {errorCode}", new Win32Exception(errorCode));
        }
    }
}
