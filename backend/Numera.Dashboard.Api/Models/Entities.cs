namespace Numera.Dashboard.Api.Models;

public sealed record Client(Guid Id, string Name);

public sealed record Company(Guid Id, Guid ClientId, string Name);

public sealed record User(
    Guid Id,
    Guid CompanyId,
    string Name,
    string Email,
    DateTime CreatedAt);

public sealed record Session(
    Guid Id,
    Guid UserId,
    DateTime StartedAt,
    DateTime EndedAt,
    int MachineProcessingSeconds,
    int EntriesProcessed);
