namespace Numera.Dashboard.Api.Models;

public sealed record ClientDto(Guid Id, string Name);
public sealed record CompanyDto(Guid Id, Guid ClientId, string Name);
public sealed record UserDto(Guid Id, Guid CompanyId, string Name, string Email);

public sealed record KpiSummaryDto(
    int TotalActiveSeconds,
    int AverageActiveSecondsPerUser,
    int TotalSessions,
    int ActiveUsers,
    int InactiveUsers,
    int MachineProcessingSeconds,
    SavingsDto Savings);

public sealed record SavingsDto(
    decimal Day,
    decimal Month,
    decimal Year,
    decimal Total);

public sealed record UserDetailDto(
    Guid Id,
    string Name,
    DateTime? LastLogin,
    int TotalActiveSeconds,
    int AverageDailySeconds,
    int MachineProcessingSeconds,
    int Sessions,
    bool IsActive);

public sealed record DailyUsagePointDto(DateOnly Date, Dictionary<string, int> SecondsByUser);

public sealed record MachineVsHumanDto(
    long EntriesProcessed,
    decimal HumanEquivalentHours,
    decimal SavingsTotal,
    List<UserBarDto> UsersByTime);

public sealed record UserBarDto(string Name, int TotalActiveSeconds);

public sealed record DashboardResponseDto(
    KpiSummaryDto Kpis,
    List<UserDetailDto> Users,
    List<DailyUsagePointDto> DailyUsage,
    MachineVsHumanDto MachineVsHuman,
    PeriodGranularityDto Period);

public enum SavingsGranularity
{
    Day,
    Month,
    Year
}

public sealed record PeriodGranularityDto(
    DateOnly From,
    DateOnly To,
    SavingsGranularity SavingsGranularity);

public sealed record LoginRequestDto(string Username, string Password);
public sealed record LoginResponseDto(string Token, DateTimeOffset ExpiresAt);
