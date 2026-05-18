using Numera.Dashboard.Api.Models;

namespace Numera.Dashboard.Api.Interfaces;

public interface IDataStore
{
    IReadOnlyList<Client> Clients { get; }
    IReadOnlyList<Company> Companies { get; }
    IReadOnlyList<User> Users { get; }
    IReadOnlyList<Session> Sessions { get; }
}
