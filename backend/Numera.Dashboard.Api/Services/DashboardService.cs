using Numera.Dashboard.Api.Mock;
using Numera.Dashboard.Api.Models;

namespace Numera.Dashboard.Api.Services;

public interface IDashboardService
{
    IEnumerable<ClientDto> GetClients();
    IEnumerable<CompanyDto> GetCompanies(Guid? clientId);
    IEnumerable<UserDto> GetUsers(Guid? clientId, Guid? companyId);
    DashboardResponseDto GetDashboard(DashboardQuery query);
}

public sealed record DashboardQuery(
    Guid? ClientId,
    Guid? CompanyId,
    Guid? UserId,
    DateOnly From,
    DateOnly To);

public sealed class DashboardService(IDataStore store) : IDashboardService
{
    private const int InactivityDays = 7;

    public IEnumerable<ClientDto> GetClients() =>
        store.Clients.Select(c => new ClientDto(c.Id, c.Name));

    public IEnumerable<CompanyDto> GetCompanies(Guid? clientId)
    {
        var query = store.Companies.AsEnumerable();
        if (clientId is { } id)
        {
            query = query.Where(c => c.ClientId == id);
        }
        return query.Select(c => new CompanyDto(c.Id, c.ClientId, c.Name));
    }

    public IEnumerable<UserDto> GetUsers(Guid? clientId, Guid? companyId)
    {
        var query = store.Users.AsEnumerable();
        if (companyId is { } cId)
        {
            query = query.Where(u => u.CompanyId == cId);
        }
        else if (clientId is { } clId)
        {
            var companyIds = store.Companies
                .Where(c => c.ClientId == clId)
                .Select(c => c.Id)
                .ToHashSet();
            query = query.Where(u => companyIds.Contains(u.CompanyId));
        }
        return query.Select(u => new UserDto(u.Id, u.CompanyId, u.Name, u.Email));
    }

    public DashboardResponseDto GetDashboard(DashboardQuery query)
    {
        var users = FilterUsers(query).ToList();
        var userIds = users.Select(u => u.Id).ToHashSet();

        var fromUtc = query.From.ToDateTime(TimeOnly.MinValue);
        var toUtc = query.To.ToDateTime(TimeOnly.MaxValue);

        var sessions = store.Sessions
            .Where(s => userIds.Contains(s.UserId))
            .Where(s => s.StartedAt >= fromUtc && s.StartedAt <= toUtc)
            .ToList();

        var periodDays = Math.Max(1, (query.To.DayNumber - query.From.DayNumber) + 1);
        var now = DateTime.UtcNow;
        var sessionsByUser = sessions.GroupBy(s => s.UserId).ToDictionary(g => g.Key, g => g.ToList());

        var userDetails = users
            .Select(user =>
            {
                var userSessions = sessionsByUser.TryGetValue(user.Id, out var list) ? list : new List<Session>();
                var totalSeconds = userSessions.Sum(s => (int)(s.EndedAt - s.StartedAt).TotalSeconds);
                var machineSeconds = userSessions.Sum(s => s.MachineProcessingSeconds);
                var lastLogin = userSessions.Count == 0 ? (DateTime?)null : userSessions.Max(s => s.StartedAt);
                var isActive = lastLogin is { } ll && (now - ll).TotalDays <= InactivityDays;
                var avgDaily = userSessions.Count == 0
                    ? 0
                    : totalSeconds / Math.Max(1, userSessions.Select(s => DateOnly.FromDateTime(s.StartedAt)).Distinct().Count());

                return new UserDetailDto(
                    user.Id,
                    user.Name,
                    lastLogin,
                    totalSeconds,
                    avgDaily,
                    machineSeconds,
                    userSessions.Count,
                    isActive);
            })
            .OrderByDescending(u => u.TotalActiveSeconds)
            .ToList();

        var totalActive = userDetails.Sum(u => u.TotalActiveSeconds);
        var totalSessions = userDetails.Sum(u => u.Sessions);
        var totalMachine = userDetails.Sum(u => u.MachineProcessingSeconds);
        var activeUsers = userDetails.Count(u => u.IsActive);
        var inactiveUsers = userDetails.Count - activeUsers;
        var avgPerUser = userDetails.Count == 0 ? 0 : totalActive / userDetails.Count;
        var totalEntries = sessions.Sum(s => (long)s.EntriesProcessed);

        var dailyUsage = BuildDailySeries(query.From, query.To, userDetails, sessions);
        var humanHours = SavingsCalculator.HumanEquivalentHours(totalEntries);
        var totalSavings = SavingsCalculator.TotalSavings(totalEntries);
        var savings = SavingsCalculator.Build(totalEntries, periodDays);

        var machineVsHuman = new MachineVsHumanDto(
            EntriesProcessed: (int)Math.Min(int.MaxValue, totalEntries),
            HumanEquivalentHours: Math.Round(humanHours, 1),
            SavingsTotal: Math.Round(totalSavings, 2),
            UsersByTime: userDetails
                .Select(u => new UserBarDto(u.Name, u.TotalActiveSeconds))
                .ToList());

        var kpis = new KpiSummaryDto(
            totalActive,
            avgPerUser,
            totalSessions,
            activeUsers,
            inactiveUsers,
            totalMachine,
            savings);

        return new DashboardResponseDto(
            kpis,
            userDetails,
            dailyUsage,
            machineVsHuman,
            new PeriodGranularityDto(query.From, query.To, SavingsCalculator.PickGranularity(periodDays)));
    }

    private IEnumerable<User> FilterUsers(DashboardQuery query)
    {
        IEnumerable<User> q = store.Users;

        if (query.CompanyId is { } companyId)
        {
            q = q.Where(u => u.CompanyId == companyId);
        }
        else if (query.ClientId is { } clientId)
        {
            var companyIds = store.Companies.Where(c => c.ClientId == clientId).Select(c => c.Id).ToHashSet();
            q = q.Where(u => companyIds.Contains(u.CompanyId));
        }

        if (query.UserId is { } userId)
        {
            q = q.Where(u => u.Id == userId);
        }

        return q;
    }

    private static List<DailyUsagePointDto> BuildDailySeries(
        DateOnly from,
        DateOnly to,
        IReadOnlyList<UserDetailDto> users,
        IReadOnlyList<Session> sessions)
    {
        var byDay = sessions
            .GroupBy(s => DateOnly.FromDateTime(s.StartedAt))
            .ToDictionary(g => g.Key, g => g.ToList());

        var userNameById = users.ToDictionary(u => u.Id, u => u.Name);
        var points = new List<DailyUsagePointDto>();

        for (var d = from; d <= to; d = d.AddDays(1))
        {
            var bucket = new Dictionary<string, int>();
            foreach (var u in users)
            {
                bucket[u.Name] = 0;
            }

            if (byDay.TryGetValue(d, out var daySessions))
            {
                foreach (var s in daySessions)
                {
                    if (!userNameById.TryGetValue(s.UserId, out var name)) continue;
                    bucket[name] += (int)(s.EndedAt - s.StartedAt).TotalSeconds;
                }
            }

            points.Add(new DailyUsagePointDto(d, bucket));
        }

        return points;
    }
}
