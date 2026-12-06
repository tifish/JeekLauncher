using JeekTools;

namespace JeekLauncher.Services;

/// <summary>Resolved target path and launch arguments of a Windows <c>.lnk</c> shortcut.</summary>
internal readonly record struct ShellLinkInfo(string? Target, string? Arguments);

/// <summary>Resolves the target path and arguments of a Windows <c>.lnk</c> shortcut via source-generated COM.</summary>
internal static class ShellLinkResolver
{
    public static ShellLinkInfo ResolveInfo(string lnkPath)
    {
        var data = ShellLinkHelper.Resolve(lnkPath);
        return new ShellLinkInfo(data.TargetPath, data.Arguments);
    }
}
