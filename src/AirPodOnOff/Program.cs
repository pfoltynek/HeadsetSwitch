namespace AirPodOnOff;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        switch (args)
        {
            case ["--diag"]:
                return Diagnostics.PrintDevices();
            case ["--icons", var directory]:
                Diagnostics.RenderIcons(directory);
                return 0;
        }

        using var mutex = new Mutex(true, @"Local\AirPodOnOff.SingleInstance", out var isFirstInstance);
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
            Console.WriteLine($"[{(e.IsBluetooth ? "BT" : "  ")}] state={e.State} name='{e.EndpointName}' interface='{e.InterfaceName}'\n      filter={e.FilterId}");

        Console.WriteLine();
        foreach (var d in BluetoothAudio.GetDevices())
            Console.WriteLine($"Device '{d.Name}' connected={d.Connected} profiles={d.FilterIds.Count}");
        return 0;
    }

    public static void RenderIcons(string directory)
    {
        Directory.CreateDirectory(directory);
        foreach (var light in new[] { false, true })
        foreach (var state in Enum.GetValues<TrayState>())
        {
            using var bmp = TrayIcons.Render(state, 64, light);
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
            using var bmp = TrayIcons.Render(TrayState.Connected, size, lightTaskbar: false);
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
