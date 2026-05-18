using Microsoft.Extensions.Time.Testing;
using Numera.Dashboard.Api.Interfaces;
using Numera.Dashboard.Api.Models;
using Numera.Dashboard.Api.Services;

namespace Numera.Dashboard.Api.Tests;

public class DashboardServiceTests
{
    private static readonly Guid ClientId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid CompanyId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid ActiveUserId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    private static readonly Guid InactiveUserId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");

    [Fact]
    public void GetDashboard_UsesInjectedClock_ForActivityCutoff()
    {
        var now = new DateTime(2026, 5, 18, 12, 0, 0, DateTimeKind.Utc);
        var clock = new FakeTimeProvider(now);
        var store = new InMemoryStore(
            clients: [new Client(ClientId, "Numera")],
            companies: [new Company(CompanyId, ClientId, "Numera SP")],
            users:
            [
                new User(ActiveUserId, CompanyId, "Active", "a@x", now.AddYears(-1)),
                new User(InactiveUserId, CompanyId, "Inactive", "i@x", now.AddYears(-1)),
            ],
            sessions:
            [
                new Session(Guid.NewGuid(), ActiveUserId,   now.AddDays(-2), now.AddDays(-2).AddHours(1), 60, 1000),
                new Session(Guid.NewGuid(), InactiveUserId, now.AddDays(-20), now.AddDays(-20).AddHours(1), 30, 500),
            ]);
        var service = new DashboardService(store, clock);

        var result = service.GetDashboard(new DashboardQuery(
            ClientId: null,
            CompanyId: null,
            UserId: null,
            From: DateOnly.FromDateTime(now.AddDays(-29)),
            To: DateOnly.FromDateTime(now)));

        Assert.Equal(1, result.Kpis.ActiveUsers);
        Assert.Equal(1, result.Kpis.InactiveUsers);
        Assert.True(result.Users.Single(u => u.Id == ActiveUserId).IsActive);
        Assert.False(result.Users.Single(u => u.Id == InactiveUserId).IsActive);
    }

    [Fact]
    public void GetDashboard_SessionsOutsidePeriod_AreIgnored()
    {
        var now = new DateTime(2026, 5, 18, 0, 0, 0, DateTimeKind.Utc);
        var clock = new FakeTimeProvider(now);
        var store = new InMemoryStore(
            clients: [new Client(ClientId, "Numera")],
            companies: [new Company(CompanyId, ClientId, "Numera SP")],
            users: [new User(ActiveUserId, CompanyId, "Active", "a@x", now.AddYears(-1))],
            sessions:
            [
                new Session(Guid.NewGuid(), ActiveUserId, now.AddDays(-1),  now.AddDays(-1).AddHours(1), 60, 1000),
                new Session(Guid.NewGuid(), ActiveUserId, now.AddDays(-90), now.AddDays(-90).AddHours(1), 60, 9999),
            ]);
        var service = new DashboardService(store, clock);

        var result = service.GetDashboard(new DashboardQuery(
            null, null, null,
            DateOnly.FromDateTime(now.AddDays(-7)),
            DateOnly.FromDateTime(now)));

        Assert.Equal(1, result.Kpis.TotalSessions);
        Assert.Equal(1000, result.MachineVsHuman.EntriesProcessed);
    }

    private sealed class InMemoryStore(
        IReadOnlyList<Client> clients,
        IReadOnlyList<Company> companies,
        IReadOnlyList<User> users,
        IReadOnlyList<Session> sessions) : IDataStore
    {
        public IReadOnlyList<Client> Clients { get; } = clients;
        public IReadOnlyList<Company> Companies { get; } = companies;
        public IReadOnlyList<User> Users { get; } = users;
        public IReadOnlyList<Session> Sessions { get; } = sessions;
    }
}
