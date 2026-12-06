using System.Security.Cryptography;
using System.Text;

namespace JeekLauncher.Services;

/// <summary>
/// Named-pipe naming convention shared by the app and the <c>JeekLauncherMcp</c> stdio adapter.
/// Compiled into both (the adapter links this file), so the two sides can never drift.
///
/// A single unified MCP surface is served in both Debug and Release builds. Debug builds
/// append an instance id derived from the executable directory so parallel worktree instances
/// never answer for each other.
/// </summary>
public static class McpPipeNames
{
    public const string PipeBase = "JeekLauncher.Mcp";

    /// <summary>
    /// Stable 12-hex identity of an installation, hashed from its executable directory.
    /// The adapter is told which app directory to talk to, so it derives the same value
    /// the app did without any shared state.
    /// </summary>
    public static string InstanceId(string executableDirectory) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            Normalize(executableDirectory))))[..12].ToLowerInvariant();

    public static string Debug(string? instanceId) => Compose(PipeBase, instanceId);

    /// <summary>Resolves a surface name plus an optional instance id to the unified pipe name.</summary>
    public static string Resolve(string? surface, string? instanceId) =>
        string.IsNullOrWhiteSpace(surface)
        || surface.Equals("debug", StringComparison.OrdinalIgnoreCase)
        || surface.Equals("product", StringComparison.OrdinalIgnoreCase)
        || surface.Equals("default", StringComparison.OrdinalIgnoreCase)
            ? Compose(PipeBase, instanceId)
            : throw new ArgumentException($"Unknown MCP surface '{surface}'.", nameof(surface));

    private static string Compose(string baseName, string? instanceId) =>
        string.IsNullOrWhiteSpace(instanceId) || instanceId.Equals("release", StringComparison.OrdinalIgnoreCase)
            ? baseName
            : $"{baseName}.{instanceId.Trim()}";

    private static string Normalize(string path) =>
        Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            .ToUpperInvariant();
}
