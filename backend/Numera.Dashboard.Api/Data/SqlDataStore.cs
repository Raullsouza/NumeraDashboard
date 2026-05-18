using Microsoft.EntityFrameworkCore;
using Numera.Dashboard.Api.Interfaces;
using Numera.Dashboard.Api.Models;

namespace Numera.Dashboard.Api.Data;

public sealed class SqlDataStore(NumeraDbContext db) : IDataStore
{
    public IReadOnlyList<Client> Clients => db.Clients.AsNoTracking().ToList();
    public IReadOnlyList<Company> Companies => db.Companies.AsNoTracking().ToList();
    public IReadOnlyList<User> Users => db.Users.AsNoTracking().ToList();
    public IReadOnlyList<Session> Sessions => db.Sessions.AsNoTracking().ToList();
}
