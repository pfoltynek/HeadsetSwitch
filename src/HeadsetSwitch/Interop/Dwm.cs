using System.Runtime.InteropServices;

namespace HeadsetSwitch.Interop;

internal static class Dwm
{
    private const int UseImmersiveDarkMode = 20;
    private const int WindowCornerPreference = 33;
    private const int RoundCorners = 2; // DWMWCP_ROUND

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    /// <summary>Rounded corners (Windows 11) and dark window chrome; failures (Windows 10) are ignored.</summary>
    public static void StyleWindow(IntPtr hwnd, bool dark)
    {
        var round = RoundCorners;
        var darkMode = dark ? 1 : 0;
        _ = DwmSetWindowAttribute(hwnd, WindowCornerPreference, ref round, sizeof(int));
        _ = DwmSetWindowAttribute(hwnd, UseImmersiveDarkMode, ref darkMode, sizeof(int));
    }
}
