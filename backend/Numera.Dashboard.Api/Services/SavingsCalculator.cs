using Numera.Dashboard.Api.Models;

namespace Numera.Dashboard.Api.Services;

public static class SavingsCalculator
{
    public const decimal MonthlySalary = 3000m;
    public const int EntriesPerEightHours = 100_000;
    public const int WorkHoursPerMonth = 8 * 22;
    public const int WorkDaysPerMonth = 22;
    public const int WorkDaysPerYear = WorkDaysPerMonth * 12;

    public static decimal HourlyCost => MonthlySalary / WorkHoursPerMonth;

    public static decimal HumanEquivalentHours(long entriesProcessed)
    {
        if (entriesProcessed <= 0) return 0m;
        return (decimal)entriesProcessed / EntriesPerEightHours * 8m;
    }

    public static decimal TotalSavings(long entriesProcessed)
    {
        return HumanEquivalentHours(entriesProcessed) * HourlyCost;
    }

    public static SavingsDto Build(long entriesProcessed, int periodDays)
    {
        var total = TotalSavings(entriesProcessed);
        var perDay = periodDays > 0 ? total / periodDays : 0m;
        var perMonth = perDay * WorkDaysPerMonth;
        var perYear = perDay * WorkDaysPerYear;

        return new SavingsDto(
            Math.Round(perDay, 2),
            Math.Round(perMonth, 2),
            Math.Round(perYear, 2),
            Math.Round(total, 2));
    }

    public static SavingsGranularity PickGranularity(int periodDays) => periodDays switch
    {
        <= 1 => SavingsGranularity.Day,
        <= 31 => SavingsGranularity.Month,
        _ => SavingsGranularity.Year,
    };
}
