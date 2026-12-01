namespace HeadsetSwitch;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (!TestMode.Current.Enabled) InstallHooks.Run(); // Velopack hooks: must be first, they may exit the process
        Localization.Apply();

        switch (args)
        {
            case ["--diag"]:
                return Diagnostics.PrintDevices();
            case ["--connect"]:
                return Diagnostics.SetConnection(true);
            case ["--disconnect"]:
                return Diagnostics.SetConnection(false);
            case ["--icons", var directory]:
                Diagnostics.RenderIcons(directory);
                return 0;
        }

        using var mutex = new Mutex(true, TestMode.Current.MutexName, out var isFirstInstance);
        if (!isFirstInstance) return 0;

        ApplicationConfiguration.Initialize();
        Application.Run(new TrayContext());
        return 0;
    }
}

internal static class Diagnostics
{
    /// <summary>Prints all audio endpoints; stdout works when redirected (e.g. piped).</summary>
    public static int PrintDevices()
    {
        foreach (var e in BluetoothAudio.GetEndpoints())
        {
            Console.WriteLine($"[{(e.IsBluetooth ? "BT" : "  ")}{(e.IsHeadphones ? "/HP" : "   ")}] state={e.State} formFactor={e.FormFactor} name='{e.EndpointName}' interface='{e.InterfaceName}'\n      filter={e.FilterId}");
            if (e.IsBluetooth && BluetoothNode.FromFilterId(e.FilterId!) is var node)
                Console.WriteLine($"      address={node.Address} apple={node.IsApple} battery(last reported)={node.Battery?.ToString() ?? "-"}");
        }

        Console.WriteLine();
        foreach (var d in BluetoothAudio.GetDevices())
            Console.WriteLine($"Device '{d.Name}' key={d.Key} connected={d.Connected} profiles={d.FilterIds.Count} apple={d.IsApple} battery={d.Battery?.ToString() ?? "-"}");
        return 0;
    }

    /// <summary>Connects/disconnects the selected device and waits up to 15 s. Exit code 0 = success.</summary>
    public static int SetConnection(bool connect)
    {
        var device = TrayContext.SelectDevice(BluetoothAudio.GetDevices());
        if (device is null)
        {
            Console.WriteLine(Strings.CliNoDevice);
            return 2;
        }
        if (device.Connected == connect)
        {
            Console.WriteLine(string.Format(connect ? Strings.CliAlreadyConnected : Strings.CliAlreadyDisconnected, device.Name));
            return 0;
        }

        var accepted = BluetoothAudio.Send(device, connect);
        Console.WriteLine(string.Format(connect ? Strings.CliReconnectAccepted : Strings.CliDisconnectAccepted, device.Name, accepted, device.FilterIds.Count));
        if (accepted == 0) return 1;

        var deadline = DateTime.Now.AddSeconds(15);
        while (DateTime.Now < deadline)
        {
            Thread.Sleep(500);
            var now = BluetoothAudio.GetDevices().FirstOrDefault(d => d.Key == device.Key);
            if (now?.Connected == connect)
            {
                Console.WriteLine(connect ? Strings.CliDoneConnected : Strings.CliDoneDisconnected);
                return 0;
            }
        }
        Console.WriteLine(Strings.CliTimeout);
        return 1;
    }

    public static void RenderIcons(string directory)
    {
        Directory.CreateDirectory(directory);
        foreach (var light in new[] { false, true })
        foreach (var state in Enum.GetValues<TrayState>())
        {
            using var bmp = TrayIcons.Render(state, light ? AppTheme.Light : AppTheme.Dark, 64);
            bmp.Save(Path.Combine(directory, $"{state}-{(light ? "light" : "dark")}.png"));
        }
        WriteAppIcon(Path.Combine(directory, "app.ico"));
    }

    /// <summary>Multi-size .ico (PNG entries) of the "connected" glyph, used as the exe icon.</summary>
    private static void WriteAppIcon(string path)
    {
        int[] sizes = [16, 24, 32, 48, 64, 256];
        var images = sizes.Select(size =>
        {
            using var bmp = TrayIcons.Render(TrayState.Connected, AppTheme.Dark, size);
            using var ms = new MemoryStream();
            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            return ms.ToArray();
        }).ToList();

        using var w = new BinaryWriter(File.Create(path));
        w.Write((ushort)0); w.Write((ushort)1); w.Write((ushort)sizes.Length);
        var offset = 6 + 16 * sizes.Length;
        for (var i = 0; i < sizes.Length; i++)
        {
            w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
            w.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
            w.Write((byte)0); w.Write((byte)0);
            w.Write((ushort)1); w.Write((ushort)32);
            w.Write(images[i].Length); w.Write(offset);
            offset += images[i].Length;
        }
        foreach (var image in images) w.Write(image);
    }
}
