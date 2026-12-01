using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using HeadsetSwitch.Interop;

namespace HeadsetSwitch;

internal sealed record AudioEndpointInfo(string EndpointName, string InterfaceName, uint State, string? FilterId, uint? FormFactor)
{
    // EndpointFormFactor: Headphones = 3, Headset = 5 (Speakers = 1, Handset = 6, ...).
    public bool IsHeadphones => FormFactor is 3 or 5;

    public bool IsBluetooth => FilterId is not null &&
        (FilterId.Contains("bthenum", StringComparison.OrdinalIgnoreCase) ||
         FilterId.Contains("bthhfenum", StringComparison.OrdinalIgnoreCase) ||
         // Intel Bluetooth audio offload (HFP/A2DP routed through the Intel SST driver).
         FilterId.Contains("intcbttopo", StringComparison.OrdinalIgnoreCase));
}

/// <param name="Key">Bluetooth address, or the name when the address is unknown.</param>
/// <param name="Battery">Battery level reported to Windows (HFP); only while connected.</param>
internal sealed record BtAudioDevice(string Key, string Name, bool Connected, IReadOnlyList<string> FilterIds, bool IsApple, int? Battery);

/// <summary>
/// Connects and disconnects paired Bluetooth audio devices the same way the
/// "Connect" button in Windows Settings does: by sending the one-shot
/// reconnect/disconnect KS property to the Bluetooth audio kernel-streaming filter.
/// No admin rights are needed.
/// </summary>
internal static partial class BluetoothAudio
{
    private const uint ClsctxAll = 0x17;
    private const uint DeviceStateActive = 0x1;
    private const uint DeviceStateMaskAll = 0xF;
    private const uint StgmRead = 0;
    private const ushort VtLpwstr = 31;
    private const ushort VtUi4 = 19;

    private static readonly Guid KsPropSetIdBtAudio = new("7FA06C40-B8F6-4C7E-8556-E8C33A12E54D");
    private const uint KsPropertyOneShotReconnect = 0;
    private const uint KsPropertyOneShotDisconnect = 1;
    private const uint KsPropertyTypeGet = 0x1;

    private static readonly PropertyKey PkeyDeviceFriendlyName = new(new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0"), 14);
    private static readonly PropertyKey PkeyDeviceInterfaceFriendlyName = new(new Guid("026E516E-B814-414B-83CD-856D6FEF4822"), 2);
    private static readonly PropertyKey PkeyAudioEndpointFormFactor = new(new Guid("1DA5D803-D492-4EDD-8C23-E0C0FFEE7F0E"), 0);

    public static List<AudioEndpointInfo> GetEndpoints()
    {
        var result = new List<AudioEndpointInfo>();
        var enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorCoClass();
        Marshal.ThrowExceptionForHR(enumerator.EnumAudioEndpoints(EDataFlow.All, DeviceStateMaskAll, out var collection));
        Marshal.ThrowExceptionForHR(collection.GetCount(out var count));

        for (uint i = 0; i < count; i++)
        {
            if (collection.Item(i, out var device) < 0) continue;
            try
            {
                device.GetState(out var state);
                var endpointName = ReadString(device, PkeyDeviceFriendlyName) ?? "";
                var interfaceName = ReadString(device, PkeyDeviceInterfaceFriendlyName) ?? endpointName;
                result.Add(new AudioEndpointInfo(endpointName, interfaceName, state, GetFilterId(device), ReadUInt(device, PkeyAudioEndpointFormFactor)));
            }
            catch (Exception ex) when (ex is COMException or InvalidCastException)
            {
                Log.Write($"Endpoint {i}: {ex.Message}");
            }
        }
        return result;
    }

    /// <summary>
    /// Paired Bluetooth headphones/headsets, one entry per device (its A2DP and Hands-Free
    /// profiles grouped by Bluetooth address). Bluetooth speakers and other audio devices
    /// are left out, unless there is no headphone at all (a device reporting an odd form factor).
    /// </summary>
    public static List<BtAudioDevice> GetDevices()
    {
        var groups = GetEndpoints()
            .Where(e => e.IsBluetooth)
            .Select(e => (Endpoint: e, Node: BluetoothNode.FromFilterId(e.FilterId!), Name: DeviceName(e.InterfaceName)))
            .GroupBy(x => x.Node.Address ?? x.Name, StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                var connected = g.Any(x => x.Endpoint.State == DeviceStateActive);
                var device = new BtAudioDevice(
                    g.Key,
                    g.Select(x => x.Name).OrderBy(n => n.Length).First(),
                    connected,
                    g.Select(x => x.Endpoint.FilterId!).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
                    g.Any(x => x.Node.IsApple),
                    connected ? g.Max(x => x.Node.Battery) : null);
                return (Device: device, IsHeadphones: g.Any(x => x.Endpoint.IsHeadphones));
            })
            .OrderBy(x => x.Device.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        var headphones = groups.Where(x => x.IsHeadphones).ToList();
        return (headphones.Count > 0 ? headphones : groups).Select(x => x.Device).ToList();
    }

    /// <summary>Sends connect/disconnect to every audio profile (A2DP, HFP) of the device.</summary>
    /// <returns>Number of profiles that accepted the request.</returns>
    public static int Send(BtAudioDevice device, bool connect)
    {
        var enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorCoClass();
        var accepted = 0;
        foreach (var filterId in device.FilterIds)
        {
            try
            {
                var hr = enumerator.GetDevice(filterId, out var filter);
                if (hr < 0) { Log.Write($"GetDevice 0x{hr:X8} {filterId}"); continue; }

                var iid = typeof(IKsControl).GUID;
                hr = filter.Activate(ref iid, ClsctxAll, IntPtr.Zero, out var instance);
                if (hr < 0) { Log.Write($"Activate IKsControl 0x{hr:X8} {filterId}"); continue; }

                var property = new KsPropertyHeader
                {
                    Set = KsPropSetIdBtAudio,
                    Id = connect ? KsPropertyOneShotReconnect : KsPropertyOneShotDisconnect,
                    Flags = KsPropertyTypeGet,
                };
                hr = ((IKsControl)instance).KsProperty(ref property, (uint)Marshal.SizeOf<KsPropertyHeader>(), IntPtr.Zero, 0, out _);
                if (hr >= 0) accepted++;
                else Log.Write($"KsProperty({(connect ? "reconnect" : "disconnect")}) 0x{hr:X8} {filterId}");
            }
            catch (Exception ex) when (ex is COMException or InvalidCastException)
            {
                Log.Write($"Send {filterId}: {ex.Message}");
            }
        }
        return accepted;
    }

    // "AirPods Pro Hands-Free" / "AirPods Pro Stereo" -> "AirPods Pro"
    private static string DeviceName(string interfaceName) =>
        ProfileSuffix().Replace(interfaceName.Trim(), "").Trim();

    [GeneratedRegex(@"\s+(Hands-Free.*|Stereo)$", RegexOptions.IgnoreCase)]
    private static partial Regex ProfileSuffix();

    /// <summary>Endpoint -> connector -> connected KS filter -> its device id.</summary>
    private static string? GetFilterId(IMMDevice endpoint)
    {
        var iid = typeof(IDeviceTopology).GUID;
        if (endpoint.Activate(ref iid, ClsctxAll, IntPtr.Zero, out var instance) < 0) return null;
        var topology = (IDeviceTopology)instance;
        if (topology.GetConnector(0, out var connector) < 0) return null;
        if (connector.GetConnectedTo(out var other) < 0) return null;
        if (((IPart)other).GetTopologyObject(out var filterTopology) < 0) return null;
        return filterTopology.GetDeviceId(out var id) < 0 ? null : id;
    }

    private static uint? ReadUInt(IMMDevice device, PropertyKey key)
    {
        if (device.OpenPropertyStore(StgmRead, out var store) < 0) return null;
        if (store.GetValue(ref key, out var value) < 0) return null;
        try
        {
            return value.VarType == VtUi4 ? unchecked((uint)value.Value.ToInt64()) : null;
        }
        finally
        {
            NativeMethods.PropVariantClear(ref value);
        }
    }

    private static string? ReadString(IMMDevice device, PropertyKey key)
    {
        if (device.OpenPropertyStore(StgmRead, out var store) < 0) return null;
        if (store.GetValue(ref key, out var value) < 0) return null;
        try
        {
            return value.VarType == VtLpwstr ? Marshal.PtrToStringUni(value.Value) : null;
        }
        finally
        {
            NativeMethods.PropVariantClear(ref value);
        }
    }
}
