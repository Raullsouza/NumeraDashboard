namespace Numera.Dashboard.Api.Models;

public sealed record DashboardQuery(
    Guid? ClientId,
    Guid? CompanyId,
    Guid? UserId,
    DateOnly From,
    DateOnly To);
