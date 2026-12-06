using System.Text.Json.Serialization;

namespace JeekLauncher.Services;

[JsonSourceGenerationOptions(
    WriteIndented = true,
    UseStringEnumConverter = true)]
[JsonSerializable(typeof(AppSettings))]
[JsonSerializable(typeof(LocalSettings))]
[JsonSerializable(typeof(UsageStore))]
[JsonSerializable(typeof(QuickWordEntry))]
[JsonSerializable(typeof(QuickWordStore.QuickWordShard))]
[JsonSerializable(typeof(QuickWordStore.LegacyQuickWordsFile))]
[JsonSerializable(typeof(DebugMcpDiscovery))]
internal partial class LauncherJsonContext : JsonSerializerContext;
