using System.Text.RegularExpressions;

namespace HeadsetSwitch;

/// <summary>License notices embedded from THIRD-PARTY-NOTICES.md and THIRD-PARTY-NOTICES-DOTNET.txt in the repo root.</summary>
internal static partial class ThirdPartyNotices
{
    private static readonly Lazy<string> TextValue = new(() => Read("HeadsetSwitch.ThirdPartyNotices.md"));
    private static readonly Lazy<string> VelopackValue = new(() => Read("HeadsetSwitch.ThirdPartyNotices.Velopack.txt"));
    private static readonly Lazy<string> RuntimeValue = new(() => Read("HeadsetSwitch.ThirdPartyNotices.DotNet.txt"));

    public static string Text => TextValue.Value;

    /// <summary>Notices of the third-party code inside the .NET runtime.</summary>
    public static string RuntimeText => RuntimeValue.Value;

    /// <summary>Notices of the Rust crates linked into Velopack's native Update.exe / Setup.</summary>
    public static string VelopackText => VelopackValue.Value;

    public static string FullText =>
        Text.TrimEnd() + Section("Notices for the Velopack native binaries", VelopackText) + Section("Notices for the .NET runtime", RuntimeText);

    // Line endings are kept as embedded; the About window normalizes them for its text box.
    private static string Section(string title, string body) =>
        "\r\n\r\n------------------------------\r\n" + title + "\r\n------------------------------\r\n\r\n" + body;

    /// <summary>Reads "## &lt;id&gt; &lt;version&gt;" headings; headings without a version are ignored.</summary>
    public static IEnumerable<(string Id, string Version)> ParsePackages(string markdown)
    {
        foreach (Match m in HeadingRegex().Matches(markdown))
            yield return (m.Groups[1].Value, m.Groups[2].Value);
    }

    [GeneratedRegex(@"^##[ \t]+(\S+)[ \t]+(\d\S*)[ \t]*\r?$", RegexOptions.Multiline)]
    private static partial Regex HeadingRegex();

    private static string Read(string name)
    {
        try
        {
            using var stream = typeof(ThirdPartyNotices).Assembly.GetManifestResourceStream(name);
            if (stream is null) return "";
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
        catch (Exception ex)
        {
            Log.Write($"Read notices {name}: {ex.Message}");
            return "";
        }
    }
}
