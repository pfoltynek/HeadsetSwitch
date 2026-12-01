using System.Text.Json;

namespace HeadsetSwitch.Tests;

public class ThirdPartyNoticesTests
{
    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "src", "HeadsetSwitch"))) dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("repo root not found");
    }

    private static string NoticesFile() => File.ReadAllText(Path.Combine(RepoRoot(), "THIRD-PARTY-NOTICES.md"));

    [Fact]
    public void ParsePackages_Headings_ReturnIdAndVersion()
    {
        var md = "# Notices\n\nintro\n\n## Velopack 1.2.161\nMIT\n\n## Foo.Bar 2.0.0-beta.1\ntext\n";
        var set = ThirdPartyNotices.ParsePackages(md).ToList();
        Assert.Equal(2, set.Count);
        Assert.Contains(("Velopack", "1.2.161"), set);
        Assert.Contains(("Foo.Bar", "2.0.0-beta.1"), set);
    }

    [Fact]
    public void ParsePackages_NoHeadingsOrEmpty_ReturnsEmpty()
    {
        Assert.Empty(ThirdPartyNotices.ParsePackages(""));
        Assert.Empty(ThirdPartyNotices.ParsePackages("# Title\nsome text\n### Sub 1.0\n"));
    }

    [Fact]
    public void ParsePackages_HeadingWithoutVersion_IsIgnored() =>
        Assert.Empty(ThirdPartyNotices.ParsePackages("## MIT License\n"));

    [Fact]
    public void ParsePackages_CrLfLineEndings_AreHandled()
    {
        var set = ThirdPartyNotices.ParsePackages("## A 1.0.0\r\ntext\r\n## B 2.0.0\r\n").ToList();
        Assert.Contains(("A", "1.0.0"), set);
        Assert.Contains(("B", "2.0.0"), set);
    }

    [Fact]
    public void NoticesFile_ListsEveryShippedRuntimePackage()
    {
        var path = Path.Combine(RepoRoot(), "src", "HeadsetSwitch", "obj", "project.assets.json");
        Assert.True(File.Exists(path), $"project.assets.json not found at {path}; run 'dotnet restore src/HeadsetSwitch' first.");
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var root = doc.RootElement;
        var targets = root.GetProperty("targets").EnumerateObject().ToList();
        Assert.True(targets.Count > 0, "project.assets.json has no targets.");
        var tfm = targets.FirstOrDefault(t => t.Name.Contains("-windows"), targets[0]).Name;
        var target = root.GetProperty("targets").GetProperty(tfm);

        var privateIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var deps = root.GetProperty("project").GetProperty("frameworks")
            .EnumerateObject().First(f => f.Name == tfm || f.Name.StartsWith(tfm.Split('/')[0])).Value.GetProperty("dependencies");
        foreach (var d in deps.EnumerateObject())
            if (d.Value.TryGetProperty("suppressParent", out var sp) && sp.GetString() == "All") privateIds.Add(d.Name);

        var listed = ThirdPartyNotices.ParsePackages(NoticesFile()).ToList();
        var expected = 0;
        foreach (var p in target.EnumerateObject())
        {
            if (p.Value.GetProperty("type").GetString() != "package") continue;
            var parts = p.Name.Split('/');
            if (privateIds.Contains(parts[0])) continue;
            var ships = p.Value.TryGetProperty("runtime", out _) || p.Value.TryGetProperty("runtimeTargets", out _)
                || p.Value.TryGetProperty("native", out _) || p.Value.TryGetProperty("resource", out _)
                || p.Value.TryGetProperty("compile", out _);
            if (!ships) continue;
            expected++;
            Assert.Contains((parts[0], parts[1]), listed);
        }
        Assert.True(expected > 0, "no runtime packages found in project.assets.json");
    }

    [Fact]
    public void NoticesFile_ListsNoTestOnlyPackages()
    {
        var ids = ThirdPartyNotices.ParsePackages(NoticesFile()).Select(p => p.Item1).ToList();
        Assert.NotEmpty(ids);
        Assert.DoesNotContain(ids, id => id.StartsWith("xunit", StringComparison.OrdinalIgnoreCase)
            || id.StartsWith("FlaUI", StringComparison.OrdinalIgnoreCase)
            || id.StartsWith("coverlet", StringComparison.OrdinalIgnoreCase)
            || id.Equals("Microsoft.NET.Test.Sdk", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData(@"^## \.NET Runtime 11\.0\.0")]
    [InlineData(@"^## Windows Forms 11\.0\.0")]
    [InlineData(@"^##.*Velopack.*Update\.exe")]
    public void NoticesFile_HasRequiredSection(string pattern) =>
        Assert.Matches(new System.Text.RegularExpressions.Regex(pattern, System.Text.RegularExpressions.RegexOptions.Multiline), NoticesFile());

    [Fact]
    public void FullText_ContainsDotNetRuntimeNotices()
    {
        Assert.Contains("License notice for", ThirdPartyNotices.FullText);
        Assert.Contains(ThirdPartyNotices.Text.Trim(), ThirdPartyNotices.FullText);
    }

    [Fact]
    public void VelopackText_IsNotEmptyAndHasLicenses()
    {
        Assert.False(string.IsNullOrWhiteSpace(ThirdPartyNotices.VelopackText));
        Assert.Contains("Apache License", ThirdPartyNotices.VelopackText);
        Assert.Contains("Permission is hereby granted", ThirdPartyNotices.VelopackText);
    }

    [Theory]
    [InlineData("&lt;")]
    [InlineData("&gt;")]
    [InlineData("&amp;")]
    [InlineData("&#")]
    public void VelopackText_HasNoHtmlEntities(string entity) =>
        Assert.DoesNotContain(entity, ThirdPartyNotices.VelopackText);

    [Fact]
    public void FullText_OrdersMarkdownThenVelopackThenDotNet()
    {
        var full = ThirdPartyNotices.FullText;
        var md = full.IndexOf(ThirdPartyNotices.Text.Trim(), StringComparison.Ordinal);
        var velopack = full.IndexOf(ThirdPartyNotices.VelopackText.Trim(), StringComparison.Ordinal);
        var dotnet = full.IndexOf("License notice for", StringComparison.Ordinal);
        Assert.True(md >= 0, "md text missing");
        Assert.True(velopack > md, "Velopack text must follow md text");
        Assert.True(dotnet > velopack, ".NET notices must follow Velopack text");
    }

    [Fact]
    public void NoticesFile_ContainsMitLicenseText() =>
        Assert.Contains("Permission is hereby granted, free of charge", NoticesFile());

    [Fact]
    public void Text_EmbeddedResource_EqualsRepoFile()
    {
        static string N(string s) => s.Replace("\r\n", "\n").Trim();
        Assert.False(string.IsNullOrWhiteSpace(ThirdPartyNotices.Text));
        Assert.Equal(N(NoticesFile()), N(ThirdPartyNotices.Text));
    }
}
