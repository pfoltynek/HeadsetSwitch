using System.Xml.Linq;

namespace HeadsetSwitch.Tests;

public class StringsResourceTests
{
    private static string RepoFile(string name)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "src", "HeadsetSwitch", name)))
            dir = dir.Parent;
        Assert.True(dir != null, $"{name} not found walking up from test assembly");
        return Path.Combine(dir!.FullName, "src", "HeadsetSwitch", name);
    }

    private static Dictionary<string, string> Load(string name) =>
        XDocument.Load(RepoFile(name)).Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? "");

    private static IEnumerable<string> LangFiles() =>
        Directory.GetFiles(Path.GetDirectoryName(RepoFile("Strings.resx"))!, "Strings.*.resx")
            .Select(Path.GetFileName)!;

    public static IEnumerable<object[]> AllLangFiles() =>
        new[] { "cs", "sk", "de", "pl", "fr", "es", "it" }.Select(c => new object[] { $"Strings.{c}.resx" });

    [Theory]
    [MemberData(nameof(AllLangFiles))]
    public void Resx_Language_HasSameKeysAsEnglish(string file)
    {
        var en = Load("Strings.resx").Keys.OrderBy(k => k, StringComparer.Ordinal);
        var other = Load(file).Keys.OrderBy(k => k, StringComparer.Ordinal);
        Assert.NotEmpty(en);
        Assert.Equal(en, other);
    }

    [Theory]
    [InlineData("Strings.resx")]
    [MemberData(nameof(AllLangFiles))]
    public void Resx_Values_AreNotEmpty(string file)
    {
        var empty = Load(file).Where(kv => string.IsNullOrWhiteSpace(kv.Value)).Select(kv => kv.Key).ToList();
        Assert.Empty(empty);
    }

    [Fact]
    public void Resx_LanguageFiles_MatchSupportedLanguages()
    {
        var files = LangFiles().Select(f => f.Split('.')[1]).OrderBy(x => x, StringComparer.Ordinal);
        var supported = Localization.SupportedLanguages.Select(l => l.Code).Where(c => c != "en")
            .OrderBy(x => x, StringComparer.Ordinal);
        Assert.Equal(supported, files);
        Assert.Contains(Localization.SupportedLanguages, l => l.Code == "en");
    }

    [Fact]
    public void Strings_Properties_MatchResxKeys()
    {
        var props = typeof(Strings).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(p => p.PropertyType == typeof(string)).Select(p => p.Name).ToHashSet();
        var keys = Load("Strings.resx").Keys.ToHashSet();
        Assert.Empty(props.Except(keys));
        Assert.Empty(keys.Except(props));
    }

    [Theory]
    [MemberData(nameof(AllLangFiles))]
    public void Resx_Language_HasSamePlaceholdersAsEnglish(string file)
    {
        var en = Load("Strings.resx");
        var cs = Load(file);
        var bad = new List<string>();
        foreach (var (k, v) in en)
        {
            if (!cs.TryGetValue(k, out var c)) continue;
            var a = System.Text.RegularExpressions.Regex.Matches(v, @"\{(\d+)[^}]*\}").Select(m => m.Groups[1].Value).ToHashSet();
            var b = System.Text.RegularExpressions.Regex.Matches(c, @"\{(\d+)[^}]*\}").Select(m => m.Groups[1].Value).ToHashSet();
            if (!a.SetEquals(b)) bad.Add(k);
        }
        Assert.Empty(bad);
    }
}
