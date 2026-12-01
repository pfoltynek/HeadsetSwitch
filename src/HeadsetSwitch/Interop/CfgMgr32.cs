using System.Runtime.InteropServices;

namespace HeadsetSwitch.Interop;

/// <summary>Minimal Configuration Manager (cfgmgr32) API for walking the PnP device tree.</summary>
internal static class CfgMgr32
{
    public const int CrSuccess = 0;
    public const uint LocateDevNodePhantom = 0x1;
    public const uint DevPropTypeByte = 0x3;
    private const int MaxDeviceIdLength = 400;

    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode, EntryPoint = "CM_Locate_DevNodeW")]
    public static extern int LocateDevNode(out uint devInst, string deviceId, uint flags);

    [DllImport("cfgmgr32.dll", EntryPoint = "CM_Get_Parent")]
    public static extern int GetParent(out uint parent, uint devInst, uint flags);

    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode, EntryPoint = "CM_Get_Device_IDW")]
    private static extern int GetDeviceId(uint devInst, [Out] char[] buffer, uint length, uint flags);

    [DllImport("cfgmgr32.dll", EntryPoint = "CM_Get_DevNode_PropertyW")]
    private static extern int GetDevNodeProperty(uint devInst, ref PropertyKey key, out uint type,
        [Out] byte[]? buffer, ref uint size, uint flags);

    public static string? GetDeviceId(uint devInst)
    {
        var buffer = new char[MaxDeviceIdLength];
        if (GetDeviceId(devInst, buffer, (uint)buffer.Length, 0) != CrSuccess) return null;
        var length = Array.IndexOf(buffer, '\0');
        return new string(buffer, 0, length < 0 ? buffer.Length : length);
    }

    public static byte? GetByteProperty(uint devInst, PropertyKey key)
    {
        var buffer = new byte[1];
        uint size = 1;
        if (GetDevNodeProperty(devInst, ref key, out var type, buffer, ref size, 0) != CrSuccess) return null;
        return type == DevPropTypeByte && size == 1 ? buffer[0] : null;
    }
}
