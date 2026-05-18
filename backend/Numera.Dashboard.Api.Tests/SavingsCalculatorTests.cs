using Numera.Dashboard.Api.Models;
using Numera.Dashboard.Api.Services;

namespace Numera.Dashboard.Api.Tests;

public class SavingsCalculatorTests
{
    [Fact]
    public void HumanEquivalentHours_ZeroEntries_ReturnsZero()
    {
        Assert.Equal(0m, SavingsCalculator.HumanEquivalentHours(0));
    }

    [Fact]
    public void HumanEquivalentHours_NegativeEntries_ReturnsZero()
    {
        Assert.Equal(0m, SavingsCalculator.HumanEquivalentHours(-50_000));
    }

    [Fact]
    public void HumanEquivalentHours_OneFullBatch_ReturnsEightHours()
    {
        Assert.Equal(8m, SavingsCalculator.HumanEquivalentHours(SavingsCalculator.EntriesPerEightHours));
    }

    [Fact]
    public void HumanEquivalentHours_HalfBatch_ReturnsFourHours()
    {
        Assert.Equal(4m, SavingsCalculator.HumanEquivalentHours(SavingsCalculator.EntriesPerEightHours / 2));
    }

    [Fact]
    public void HourlyCost_FollowsThreeThousandOverOneSeventySix()
    {
        var expected = SavingsCalculator.MonthlySalary / SavingsCalculator.WorkHoursPerMonth;
        Assert.Equal(expected, SavingsCalculator.HourlyCost);
    }

    [Fact]
    public void TotalSavings_OneFullBatch_EqualsEightHoursTimesHourlyCost()
    {
        var expected = 8m * SavingsCalculator.HourlyCost;
        Assert.Equal(expected, SavingsCalculator.TotalSavings(SavingsCalculator.EntriesPerEightHours));
    }

    [Fact]
    public void Build_RoundsAllValuesToTwoDecimals()
    {
        var savings = SavingsCalculator.Build(SavingsCalculator.EntriesPerEightHours, periodDays: 30);

        Assert.Equal(Math.Round(savings.Total, 2), savings.Total);
        Assert.Equal(Math.Round(savings.Day, 2), savings.Day);
        Assert.Equal(Math.Round(savings.Month, 2), savings.Month);
        Assert.Equal(Math.Round(savings.Year, 2), savings.Year);
    }

    [Fact]
    public void Build_MonthApproximatesDayTimesWorkDaysPerMonth()
    {
        var savings = SavingsCalculator.Build(500_000, periodDays: 10);
        var diff = Math.Abs(savings.Day * SavingsCalculator.WorkDaysPerMonth - savings.Month);
        Assert.True(diff < 0.05m, $"|day*22 - month| = {diff}");
    }

    [Fact]
    public void Build_YearApproximatesTwelveTimesMonth()
    {
        var savings = SavingsCalculator.Build(500_000, periodDays: 10);
        var diff = Math.Abs(savings.Month * 12 - savings.Year);
        Assert.True(diff < 0.5m, $"|month*12 - year| = {diff}");
    }

    [Fact]
    public void Build_ZeroPeriodDays_GivesZeroPerDay()
    {
        var savings = SavingsCalculator.Build(500_000, periodDays: 0);
        Assert.Equal(0m, savings.Day);
        Assert.Equal(0m, savings.Month);
        Assert.Equal(0m, savings.Year);
    }

    [Theory]
    [InlineData(1, SavingsGranularity.Day)]
    [InlineData(7, SavingsGranularity.Month)]
    [InlineData(30, SavingsGranularity.Month)]
    [InlineData(31, SavingsGranularity.Month)]
    [InlineData(60, SavingsGranularity.Year)]
    [InlineData(365, SavingsGranularity.Year)]
    public void PickGranularity_ReturnsExpectedBucket(int periodDays, SavingsGranularity expected)
    {
        Assert.Equal(expected, SavingsCalculator.PickGranularity(periodDays));
    }
}
