using Numera.Dashboard.Api.Models;

namespace Numera.Dashboard.Api.Mock;

public sealed class MockDataStore : IDataStore
{
    private readonly IReadOnlyList<Client> _clients;
    private readonly IReadOnlyList<Company> _companies;
    private readonly IReadOnlyList<User> _users;
    private readonly IReadOnlyList<Session> _sessions;

    public MockDataStore()
    {
        var rng = new Random(20260518);

        var clients = new List<Client>
        {
            new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Numera Tech"),
            new(Guid.Parse("22222222-2222-2222-2222-222222222222"), "ContaBrasil"),
        };

        var companies = new List<Company>
        {
            new(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), clients[0].Id, "Numera SP"),
            new(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), clients[0].Id, "Numera RJ"),
            new(Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), clients[1].Id, "ContaBrasil Matriz"),
        };

        var userSeed = new[]
        {
            ("Fernanda Lopes",  "fernanda.lopes@numera.com",  companies[0].Id, true),
            ("Lorena Lima",     "lorena.lima@numera.com",     companies[0].Id, true),
            ("Gustavo Pereira", "gustavo.pereira@numera.com", companies[0].Id, true),
            ("Marcia Costa",    "marcia.costa@numera.com",    companies[0].Id, false),
            ("Rafael Souza",    "rafael.souza@numera.com",    companies[1].Id, true),
            ("Carla Mendes",    "carla.mendes@numera.com",    companies[2].Id, true),
            ("Joao Almeida",    "joao.almeida@numera.com",    companies[2].Id, false),
        };

        var users = userSeed
            .Select(s => new User(
                Guid.NewGuid(),
                s.Item3,
                s.Item1,
                s.Item2,
                new DateTime(2026, 1, 1)))
            .ToList();

        var sessions = new List<Session>();
        var today = DateTime.UtcNow.Date;

        foreach (var user in users)
        {
            var profile = userSeed.First(s => s.Item1 == user.Name);
            var isFrequent = profile.Item4;

            for (var dayOffset = 29; dayOffset >= 0; dayOffset--)
            {
                var day = today.AddDays(-dayOffset);

                if (!isFrequent && dayOffset < 10)
                {
                    continue;
                }

                var dailySessions = isFrequent
                    ? rng.Next(1, 3)
                    : (rng.Next(0, 4) == 0 ? 1 : 0);

                for (var s = 0; s < dailySessions; s++)
                {
                    var startHour = rng.Next(8, 18);
                    var startMinute = rng.Next(0, 60);
                    var durationMinutes = isFrequent
                        ? rng.Next(35, 95)
                        : rng.Next(10, 45);

                    var started = day.AddHours(startHour).AddMinutes(startMinute);
                    var ended = started.AddMinutes(durationMinutes);
                    var machineSeconds = (int)(durationMinutes * 60 * (isFrequent ? 0.45 : 0.30));
                    var entries = (int)(machineSeconds * (isFrequent ? 3.5 : 2.5));

                    sessions.Add(new Session(
                        Guid.NewGuid(),
                        user.Id,
                        started,
                        ended,
                        machineSeconds,
                        entries));
                }
            }
        }

        _clients = clients;
        _companies = companies;
        _users = users;
        _sessions = sessions
            .OrderBy(x => x.StartedAt)
            .ToList();
    }

    public IReadOnlyList<Client> Clients => _clients;
    public IReadOnlyList<Company> Companies => _companies;
    public IReadOnlyList<User> Users => _users;
    public IReadOnlyList<Session> Sessions => _sessions;
}

public interface IDataStore
{
    IReadOnlyList<Client> Clients { get; }
    IReadOnlyList<Company> Companies { get; }
    IReadOnlyList<User> Users { get; }
    IReadOnlyList<Session> Sessions { get; }
}
