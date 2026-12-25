using Akira.Core.Enum;

namespace Akira.Server.Models.Subtitles;

/// <summary>
/// Represents a subtitle a source can download. HashMatch is true when it was made for this exact file, and
/// Match says how likely it is in sync with it.
/// </summary>
public sealed record DownloadOption(
    string OptionId,
    string Provider,
    string ProviderName,
    string? Release,
    int Downloads,
    bool HearingImpaired,
    bool Forced,
    bool HashMatch,
    SubtitleMatch Match);
