using System.Text.RegularExpressions;
using Akira.Core.Enum;

namespace Akira.Core.Media;

/// <summary>
/// Compares the release a subtitle was made for with the release a file came from.
/// </summary>
public static partial class ReleaseNames
{
    // Another cut has other scenes, so its subtitles never fit, whatever else is the same
    private static readonly string[] Cuts = ["extended", "unrated", "uncut", "theatrical", "directors"];

    public static SubtitleMatch Compare(string fileRelease, string? fileGroup, string? subtitleRelease)
    {
        if (string.IsNullOrWhiteSpace(subtitleRelease))
        {
            return SubtitleMatch.None;
        }

        var file = Details(fileRelease);
        var subtitle = Details(subtitleRelease);
        var fileSource = Source(file);
        var subtitleSource = Source(subtitle);
        if (Cuts.Any(cut => Has(file, cut) != Has(subtitle, cut))
            || (fileSource is not null && subtitleSource is not null && fileSource != subtitleSource))
        {
            return SubtitleMatch.None;
        }

        // Without a source, what follows the last dash is more likely part of the title, as in Spider-Man
        var group = Words(!string.IsNullOrWhiteSpace(fileGroup) ? fileGroup : fileSource is null ? "" : GroupOf(fileRelease));
        if (group.Length > 0 && Has(subtitle, group))
        {
            return SubtitleMatch.Release;
        }

        return fileSource is not null && fileSource == subtitleSource ? SubtitleMatch.Source : SubtitleMatch.None;
    }

    // What follows the year or episode number, so a title such as Charlotte's Web is not taken for a source
    private static string Details(string release)
    {
        var words = Words(release);
        var marker = MarkerPattern().Matches(words).LastOrDefault();
        return marker is null ? words : words[(marker.Index + marker.Length)..];
    }

    private static string? Source(string details)
    {
        var source = SourcePattern().Matches(details).LastOrDefault();
        if (source is null)
        {
            return null;
        }

        return source.Groups.Values.Skip(1).First(group => group.Success).Name;
    }

    private static string GroupOf(string release)
    {
        var group = GroupPattern().Match(release.Trim()).Groups[1].Value;
        // Bluray-1080p and WEB-DL end the same way as a name with a group
        return NoGroupPattern().IsMatch(group) ? "" : group;
    }

    private static bool Has(string words, string wanted) => $" {words} ".Contains($" {wanted} ", StringComparison.Ordinal);

    private static string Words(string text) =>
        SeparatorPattern().Replace(text.Replace("'", "").Replace("\u2019", ""), " ").Trim().ToLowerInvariant();

    [GeneratedRegex(@"[^\p{L}\p{N}]+")]
    private static partial Regex SeparatorPattern();

    [GeneratedRegex(@"\b(?:(?:19|20)\d{2}|s\d{1,3} ?e\d{1,4}|\d{1,2}x\d{2,3})\b")]
    private static partial Regex MarkerPattern();

    [GeneratedRegex(@"\b(?:(?<bluray>blu ?ray|bd|bd ?rip|br ?rip|bd ?remux|bd ?mux)|(?<web>web|web ?dl|web ?rip|web ?mux)|(?<tv>[hps]dtv|hdtv ?rip|tv ?rip|dsr)|(?<dvd>dvd|dvd ?rip|dvd ?r|dvd[59]))\b")]
    private static partial Regex SourcePattern();

    [GeneratedRegex(@"-\[?([\p{L}\p{N}]+)(?:\.[\p{L}\p{N}]{2,3})?\]?(?:\[[^\]]*\])?$")]
    private static partial Regex GroupPattern();

    [GeneratedRegex(@"^(?:\d+[pi]?|dl|rip|ray|remux|hd|x?26[45])$", RegexOptions.IgnoreCase)]
    private static partial Regex NoGroupPattern();
}
