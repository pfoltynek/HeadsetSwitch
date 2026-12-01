using Windows.Devices.Bluetooth.Advertisement;
using Windows.Storage.Streams;

namespace HeadsetSwitch;

/// <summary>Battery levels decoded from the Apple "proximity pairing" BLE advertisement (10 % steps).</summary>
internal sealed record AppleBattery(
    int? Left, int? Right, int? Case,
    bool LeftCharging, bool RightCharging, bool CaseCharging,
    short Rssi, DateTime Timestamp)
{
    public static AppleBattery? Parse(byte[] d, short rssi, DateTime timestamp)
    {
        // Apple manufacturer data (company id 0x004C stripped): type 0x07, length 0x19.
        if (d.Length != 27 || d[0] != 0x07 || d[1] != 0x19) return null;

        var flipped = (d[5] & 0x20) == 0;
        int hi = d[6] >> 4, lo = d[6] & 0x0F;
        var charge = d[7] >> 4;

        return new AppleBattery(
            Percent(flipped ? hi : lo),
            Percent(flipped ? lo : hi),
            Percent(d[7] & 0x0F),
            (charge & (flipped ? 0b010 : 0b001)) != 0,
            (charge & (flipped ? 0b001 : 0b010)) != 0,
            (charge & 0b100) != 0,
            rssi,
            timestamp);
    }

    private static int? Percent(int nibble) => nibble <= 10 ? nibble * 10 : null;

    public override string ToString()
    {
        static string Part(string label, int? value, bool charging) =>
            value is null ? "" : $"{label} {value} %{(charging ? " ⚡" : "")}";

        return string.Join(" · ", new[]
        {
            Part(Strings.BatteryLeft, Left, LeftCharging),
            Part(Strings.BatteryRight, Right, RightCharging),
            Part(Strings.BatteryCase, Case, CaseCharging),
        }.Where(s => s.Length > 0));
    }
}

/// <summary>Passively listens for Apple headphone (AirPods, Beats) advertisements and reports the nearest one.</summary>
internal sealed class AppleBatteryWatcher : IDisposable
{
    private const ushort AppleCompanyId = 0x004C;
    private const short MinRssi = -75;
    private static readonly TimeSpan StickyWindow = TimeSpan.FromSeconds(15);

    private readonly BluetoothLEAdvertisementWatcher _watcher = new() { ScanningMode = BluetoothLEScanningMode.Passive };
    private readonly Lock _lock = new();
    private AppleBattery? _last;

    public event Action<AppleBattery>? Updated;

    public AppleBatteryWatcher()
    {
        _watcher.AdvertisementFilter.Advertisement.ManufacturerData.Add(new BluetoothLEManufacturerData { CompanyId = AppleCompanyId });
        _watcher.Received += OnReceived;
    }

    public void Start()
    {
        try
        {
            if (_watcher.Status is not BluetoothLEAdvertisementWatcherStatus.Started)
                _watcher.Start();
        }
        catch (Exception ex) { Log.Write($"BLE start: {ex.Message}"); }
    }

    public void Stop()
    {
        try
        {
            if (_watcher.Status is BluetoothLEAdvertisementWatcherStatus.Started)
                _watcher.Stop();
        }
        catch (Exception ex) { Log.Write($"BLE stop: {ex.Message}"); }
        lock (_lock) _last = null;
    }

    private void OnReceived(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args)
    {
        if (args.RawSignalStrengthInDBm < MinRssi) return;

        foreach (var section in args.Advertisement.GetManufacturerDataByCompanyId(AppleCompanyId))
        {
            var data = new byte[section.Data.Length];
            using (var reader = DataReader.FromBuffer(section.Data)) reader.ReadBytes(data);

            var battery = AppleBattery.Parse(data, args.RawSignalStrengthInDBm, DateTime.Now);
            if (battery is null) continue;

            lock (_lock)
            {
                // Prefer the strongest signal so a colleague's AirPods nearby do not win.
                var keepOld = _last is not null &&
                              battery.Timestamp - _last.Timestamp < StickyWindow &&
                              battery.Rssi < _last.Rssi - 10;
                if (keepOld) continue;
                _last = battery;
            }
            Updated?.Invoke(battery);
        }
    }

    public void Dispose()
    {
        _watcher.Received -= OnReceived;
        Stop();
    }
}
