using Numera.Dashboard.Api.Models;

namespace Numera.Dashboard.Api.Interfaces;

public interface IDashboardService
{
    IEnumerable<ClientDto> GetClients();
    IEnumerable<CompanyDto> GetCompanies(Guid? clientId);
    IEnumerable<UserDto> GetUsers(Guid? clientId, Guid? companyId);
    DashboardResponseDto GetDashboard(DashboardQuery query);
}
