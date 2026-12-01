using System.Xml.Linq;

namespace HeadsetSwitch.Tests;

public class UpdateMessagesTests
{
    private static Dictionary<string, string> Load(string name)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "src", "HeadsetSwitch", name)))
            dir = dir.Parent;
        Assert.True(dir != null);
        return XDocument.Load(Path.Combine(dir!.FullName, "src", "HeadsetSwitch", name)).Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? "");
    }

    [Fact]
    public void ResourceKey_AllResults_DistinctAndNonEmpty()
    {
        var keys = Enum.GetValues<UpdateResult>().Select(UpdateMessages.ResourceKey).ToList();
        Assert.Equal(4, keys.Count);
        Assert.All(keys, k => Assert.False(string.IsNullOrWhiteSpace(k)));
        Assert.Equal(keys.Count, keys.Distinct().Count());
    }

    [Theory]
    [InlineData("Strings.resx")]
    [InlineData("Strings.cs.resx")]
    public void ResourceKey_AllResults_ExistInResx(string file)
    {
        var res = Load(file);
        foreach (var r in Enum.GetValues<UpdateResult>())
        {
            Assert.True(res.TryGetValue(UpdateMessages.ResourceKey(r), out var v), $"{r} missing in {file}");
            Assert.False(string.IsNullOrWhiteSpace(v));
        }
    }

    [Theory]
    [InlineData("Strings.resx")]
    [InlineData("Strings.cs.resx")]
    public void Resx_DownloadedMessage_HasVersionPlaceholder(string file) =>
        Assert.Contains("{0}", Load(file)[UpdateMessages.ResourceKey(UpdateResult.Downloaded)]);

    [Theory]
    [InlineData("Strings.resx")]
    [InlineData("Strings.cs.resx")]
    public void Resx_MenuCheckUpdates_Exists(string file) =>
        Assert.False(string.IsNullOrWhiteSpace(Load(file).GetValueOrDefault("MenuCheckUpdates")));

    [Fact]
    public void ResourceKey_UndefinedValue_Throws() =>
        Assert.ThrowsAny<ArgumentException>(() => UpdateMessages.ResourceKey((UpdateResult)99));
}
