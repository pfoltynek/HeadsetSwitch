using System.Reflection;

namespace HeadsetSwitch;

internal static class AppInfo
{
    /// <summary>Informational version without the build metadata (everything from the first '+').</summary>
    public static string DisplayVersion(string? informationalVersion)
    {
        if (string.IsNullOrEmpty(informationalVersion)) return "";
        var plus = informationalVersion.IndexOf('+');
        return plus < 0 ? informationalVersion : informationalVersion[..plus];
    }

    public static string Version { get; } = DisplayVersion(
        typeof(AppInfo).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);
}
