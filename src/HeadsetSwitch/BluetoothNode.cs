using System.Text.RegularExpressions;
using HeadsetSwitch.Interop;

namespace HeadsetSwitch;

/// <summary>
/// What the PnP tree says about the Bluetooth device behind an audio filter:
/// its address (to group the A2DP and Hands-Free profiles of one device), vendor and battery.
/// </summary>
internal sealed partial record BluetoothNode(string? Address, bool IsApple, int? Battery)
{
    private static readonly BluetoothNode Unknown = new(null, false, null);

    // DEVPKEY_Bluetooth_Battery: the value Windows shows in Settings (reported over HFP).
    private static readonly PropertyKey DevPKeyBluetoothBattery = new(new Guid("104EA319-6EE2-4701-BD47-8DDBF425BBE5"), 2);

    /// <summary>
    /// A2DP filter: BTHENUM\{0000110b-…}_VID&amp;0001004c_PID&amp;2027\8&amp;…&amp;f8d3f071133d_c00000000 (address in its own id).
    /// HFP filter:  BTHHFENUM\BTHHFPAUDIO\9&amp;…, whose parent is the Hands-Free AG service node that
    /// carries the address and the battery level.
    /// </summary>
    public static BluetoothNode FromFilterId(string filterId)
    {
        var instanceId = InstanceIdFromFilterId(filterId);
        if (instanceId is null) return Unknown;

        try
        {
            if (CfgMgr32.LocateDevNode(out var node, instanceId, CfgMgr32.LocateDevNodePhantom) != CfgMgr32.CrSuccess)
                return FromInstanceIds([instanceId], null);

            var ids = new List<string>();
            int? battery = null;
            for (var depth = 0; depth < 2; depth++)
            {
                if (CfgMgr32.GetDeviceId(node) is { } id) ids.Add(id);
                battery ??= CfgMgr32.GetByteProperty(node, DevPKeyBluetoothBattery) is { } b && b <= 100 ? b : null;
                if (CfgMgr32.GetParent(out var parent, node, 0) != CfgMgr32.CrSuccess) break;
                node = parent;
            }
            return FromInstanceIds(ids, battery);
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            Log.Write($"cfgmgr32: {ex.Message}");
            return FromInstanceIds([instanceId], null);
        }
    }

    private static BluetoothNode FromInstanceIds(IReadOnlyList<string> ids, int? battery)
    {
        string? address = null;
        var isApple = false;
        foreach (var id in ids)
        {
            if (address is null && AddressPattern().Match(id) is { Success: true } a)
                address = a.Groups[1].Value.ToUpperInvariant();
            if (VendorPattern().Match(id) is { Success: true } v)
            {
                // Source 0001 = Bluetooth SIG company id (Apple 0x004C), 0002 = USB vendor id (Apple 0x05AC).
                var vendor = v.Groups[2].Value.ToUpperInvariant();
                isApple |= (v.Groups[1].Value, vendor) is ("0001", "004C") or ("0002", "05AC");
            }
        }
        return new BluetoothNode(address, isApple, battery);
    }

    /// <summary>"{2}.\\?\bthenum#{guid}_vid…#8&amp;…_c00000000#{interface guid}\src" -> "bthenum\{guid}_vid…\8&amp;…_c00000000".</summary>
    private static string? InstanceIdFromFilterId(string filterId)
    {
        var start = filterId.IndexOf(@"\\?\", StringComparison.Ordinal);
        if (start < 0) return null;
        var path = filterId[(start + 4)..];
        var end = path.LastIndexOf("#{", StringComparison.Ordinal);
        return end <= 0 ? null : path[..end].Replace('#', '\\');
    }

    [GeneratedRegex(@"&([0-9A-F]{12})_C[0-9A-F]+$", RegexOptions.IgnoreCase)]
    private static partial Regex AddressPattern();

    [GeneratedRegex(@"_VID&([0-9A-F]{4})([0-9A-F]{4})", RegexOptions.IgnoreCase)]
    private static partial Regex VendorPattern();
}
