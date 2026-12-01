using System.Runtime.InteropServices;

namespace HeadsetSwitch.Interop;

internal static class User32
{
    /// <summary>Failure only means the menu stays unfocused (it may close on the next click elsewhere).</summary>
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetForegroundWindow(IntPtr hwnd);
}
