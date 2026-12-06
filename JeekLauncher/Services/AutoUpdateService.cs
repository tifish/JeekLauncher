using System.Reflection;
using JeekTools;
using JeekTools.Update;

namespace JeekLauncher.Services;

public enum UpdateCheckOutcome
{
    Available,
    UpToDate,
    Failed,
}

/// <summary>
/// App-specific auto-update coordinator over <see cref="JeekTools.Update.AppUpdateClient"/>:
/// fixed CNB + GitHub <c>latest</c> channel, single-integer Git commit count version (0 = dev),
/// and self-replacement via the staged EXE's <c>--apply-update</c> mode.
/// </summary>
public static class AutoUpdateService
{
    public const string HomepageUrl = "https://github.com/tifish/JeekLauncher";
    public const string GitHubRepo = "tifish/JeekLauncher";
    public const string CnbRepo = "tifish-dev/JeekLauncher";
    public const string ReleaseTag = "latest";
    public const string ManifestFileName = "latest.json";
    public const string PackageFileName = "JeekLauncher-win-x64.zip";

    private const string AppExeName = "JeekLauncher.exe";

    private static readonly string[] PreservedDirectories = ["config/", "logs/", ".dotnet/"];

    public static string UpdateRoot { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "JeekLauncher",
        "Update");

    public static string PreferredSourceCachePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "JeekLauncher",
        "update-source.json");

    private static readonly AppUpdateClient Client = new(new UpdateOptions
    {
        Sources = UpdateSources.ForGitHubAndCnb(
            githubRepo: GitHubRepo,
            cnbRepo: CnbRepo,
            releaseTag: ReleaseTag,
            manifestFileName: ManifestFileName,
            packageFileName: PackageFileName),
        AppExeName = AppExeName,
        StagingRoot = UpdateRoot,
        PreferredSourceCachePath = PreferredSourceCachePath,
        UserAgent = $"JeekLauncher/{LocalCommitCount}",
    });

    private static UpdateCheckResult? _lastCheck;
    private static string? _stagedExePath;
    private static int _stagedVersion;

    public static int LocalCommitCount { get; } = UpdateVersion.ReadEntryAssemblyMajor();
    public static int RemoteCommitCount { get; private set; }
    public static string FailureReason { get; private set; } = "";
    public static DateTimeOffset? BuildTime { get; } = UpdateVersion.ReadBuildTime(Assembly.GetEntryAssembly());
    public static string? BuildTimeText { get; } = UpdateVersion.FormatBuildTime(BuildTime);
    public static string DisplayVersion { get; } = UpdateVersion.FormatVersionDisplay(LocalCommitCount, BuildTime);

    /// <summary>A dev build has version 0.0.0 (major 0); CI bakes the commit count into Major.</summary>
    public static bool IsDevBuild => UpdateVersion.IsDevVersion(LocalCommitCount);

    public static int GetLocalCommitCount() => LocalCommitCount;

    public static string PackageDir => _stagedExePath is not null ? Path.GetDirectoryName(_stagedExePath)! : UpdateRoot;

    public static bool IsUpdatePayloadFile(string relativePath)
    {
        var normalized = relativePath.Replace('\\', '/').TrimStart('/');
        foreach (var prefix in PreservedDirectories)
        {
            if (normalized.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return false;
        }

        return true;
    }

    public static void CleanUp() => Client.CleanUp(AppPaths.ProgramDir);

    public static async Task<UpdateCheckOutcome> HasUpdateAsync(bool allowDevCheck = false, CancellationToken cancellationToken = default)
    {
        FailureReason = "";
        if (DebugInstanceContext.IsDebugBuild && !allowDevCheck)
            return UpdateCheckOutcome.UpToDate;

        try
        {
            var result = await Client.CheckAsync(allowDevCheck: allowDevCheck, cancellationToken).ConfigureAwait(false);
            _lastCheck = result;
            if (result is null)
            {
                RemoteCommitCount = LocalCommitCount;
                return UpdateCheckOutcome.UpToDate;
            }

            RemoteCommitCount = result.Manifest.Version;
            return UpdateCheckOutcome.Available;
        }
        catch (Exception ex)
        {
            FailureReason = ex.Message;
            return UpdateCheckOutcome.Failed;
        }
    }

    /// <summary>Returns an already-downloaded staged exe path for the current remote version, if any.</summary>
    public static string? TryGetReusableStagedExe() =>
        _stagedVersion == RemoteCommitCount && !string.IsNullOrEmpty(_stagedExePath) && File.Exists(_stagedExePath)
            ? _stagedExePath
            : null;

    /// <summary>Downloads and unpacks the release zip; returns the verified staged exe path.</summary>
    public static async Task<string?> DownloadAndStageAsync(
        IProgress<UpdateDownloadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        FailureReason = "";
        if (_lastCheck is not { } check)
        {
            FailureReason = "No update check result available.";
            return null;
        }

        try
        {
            var (stagedExe, _) = await Client.DownloadAndStageAsync(check, progress, cancellationToken).ConfigureAwait(false);
            _stagedExePath = stagedExe;
            _stagedVersion = check.Manifest.Version;
            return stagedExe;
        }
        catch (Exception ex)
        {
            FailureReason = ex.Message;
            return null;
        }
    }

    /// <summary>Launches the newly extracted exe in <c>--apply-update</c> mode to replace the app and restart.</summary>
    public static bool LaunchInstall(string stagedExePath)
    {
        try
        {
            if (!SelfUpdateApplier.IsDirectoryWritable(AppPaths.ProgramDir))
            {
                FailureReason = $"Program directory is not writable: {AppPaths.ProgramDir}";
                return false;
            }

            Client.LaunchApplyUpdate(stagedExePath, AppPaths.ProgramDir);
            return true;
        }
        catch (Exception ex)
        {
            FailureReason = ex.Message;
            return false;
        }
    }
}
