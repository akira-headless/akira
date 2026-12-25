using Akira.Core.Enum;
using Akira.Core.Media;
using Xunit;

namespace Akira.Core.Tests.Media;

public class ReleaseNamesTests
{
    [Theory]
    [InlineData("Heat.1995.1080p.BluRay.x264-FGT", null, "Heat.1995.720p.BluRay.x264-FGT", SubtitleMatch.Release)]
    [InlineData("Heat 1995 Bluray-1080p", "FGT", "Heat.1995.BRRip.x264.FGT", SubtitleMatch.Release)]
    [InlineData("Heat.1995.1080p.BluRay.x264-[YTS.AM]", null, "Heat.1995.1080p.BluRay.x264.YTS.MX", SubtitleMatch.Release)]
    [InlineData("Heat.1995.1080p.BluRay.DTS.x264-D-Z0N3", "D-Z0N3", "Heat.1995.1080p.BluRay.DTS.x264-D-Z0N3", SubtitleMatch.Release)]
    [InlineData("Show.S01E02.1080p.AMZN.WEB-DL.DDP5.1.H.264-NTb", null, "Show.S01E02.WEBRip.x264-ION10", SubtitleMatch.Source)]
    [InlineData("28 Weeks Later 2007 Bluray-1080p", null, "28.Weeks.Later.2007.1080p.WEB-DL", SubtitleMatch.None)]
    [InlineData("28 Weeks Later 2007 Bluray-1080p", null, "28.Weeks.Later.2007.1080p.BrRip.x264", SubtitleMatch.Source)]
    [InlineData("Heat.1995.1080p.BluRay.x264-FGT", null, "Heat.1995.1080p.WEB-DL.x264-FGT", SubtitleMatch.None)]
    [InlineData("Aliens.1986.1080p.BluRay.x264-FGT", null, "Aliens.1986.Director's.Cut.1080p.BluRay.x264-FGT", SubtitleMatch.None)]
    [InlineData("Charlotte's Web 2006 Bluray-1080p", null, "Charlottes.Web.2006.BluRay.x264", SubtitleMatch.Source)]
    [InlineData("Charlotte's Web 2006", null, "Charlottes.Web.2006", SubtitleMatch.None)]
    [InlineData("Show - S01E05 - Spider-Man", null, "Show.S01E05.Spider-Man.720p", SubtitleMatch.None)]
    [InlineData("Heat 1995 Bluray-1080p", null, "Heat", SubtitleMatch.None)]
    [InlineData("Heat 1995 Bluray-1080p", null, null, SubtitleMatch.None)]
    public void Compare_NeedsTheSameSourceAndCut_AndTheGroupForARelease(string file, string? group, string? subtitle, SubtitleMatch expected) =>
        Assert.Equal(expected, ReleaseNames.Compare(file, group, subtitle));
}
