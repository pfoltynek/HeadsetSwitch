using System.Runtime.InteropServices;

namespace HeadsetSwitch;

/// <summary>Release targets (RID = Velopack channel), one package stream per CPU architecture.</summary>
internal static class ReleaseTarget
{
    public static string GetRid(Architecture architecture) => architecture switch
    {
        Architecture.X64 => "win-x64",
        Architecture.Arm64 => "win-arm64",
        _ => throw new NotSupportedException($"Unsupported architecture {architecture}."),
    };

    public static bool IsValidRid(string? rid) => rid is "win-x64" or "win-arm64";

    public static string GetChannel(string rid) =>
        IsValidRid(rid) ? rid : throw new ArgumentException($"Unknown RID '{rid}'.", nameof(rid));
}
