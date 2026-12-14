using Hygrotherm.DTO.Analysis;
using Hygrotherm.DTO.Statistics;
using Hygrotherm.Tests.Infrastructure;

namespace Hygrotherm.Tests.Logic;

public class AnalysisServiceTests
{
    [Fact]
    public async Task Analyze_All_FillsEverySection()
    {
        var (provider, manager) = await TestData.ConnectedAsync(seedDays: 1);
        await using var _ = provider;

        var report = await manager.AnalyzeAsync(new AnalysisRequest(1, AnalysisRequest.Part.All));

        Assert.NotNull(report);
        Assert.True(report!.SampleCount > 0);
        Assert.Equal(6, report.Statistics!.PerRoom.Count);
        Assert.NotNull(report.Extremes);
        Assert.Equal(4, report.Charts!.Series.Count);
        Assert.Contains(report.MoldRisk!.RiskyRooms, r => r.RoomName == "Piwnica");
        Assert.True(report.Losses!.EstimatedAnnualLossKWh > 0);
        Assert.NotEmpty(report.Recommendations);
    }

    [Fact]
    public async Task Analyze_OnlyRequestedParts()
    {
        var (provider, manager) = await TestData.ConnectedAsync(seedDays: 1);
        await using var _ = provider;

        var report = await manager.AnalyzeAsync(new AnalysisRequest(1, AnalysisRequest.Part.Charts));

        Assert.NotNull(report!.Charts);
        Assert.Null(report.Statistics);
        Assert.Null(report.Extremes);
        Assert.Null(report.MoldRisk);
        Assert.Null(report.Losses);
    }

    [Fact]
    public async Task Rank_Hottest_IsServerRoom()
    {
        var (provider, manager) = await TestData.ConnectedAsync(seedDays: 1);
        await using var _ = provider;

        var rows = await manager.RankRoomsAsync(RankingKind.Hottest, 3);
        Assert.Equal(3, rows.Count);
        Assert.Equal("Serwerownia", rows[0].RoomName);
    }
}
