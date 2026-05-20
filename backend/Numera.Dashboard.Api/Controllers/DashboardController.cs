using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Numera.Dashboard.Api.Interfaces;
using Numera.Dashboard.Api.Models;

namespace Numera.Dashboard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class DashboardController(IDashboardService service) : ControllerBase
{
    [HttpGet("clients")]
    public ActionResult<IEnumerable<ClientDto>> GetClients() => Ok(service.GetClients());

    [HttpGet("companies")]
    public ActionResult<IEnumerable<CompanyDto>> GetCompanies([FromQuery] Guid? clientId)
        => Ok(service.GetCompanies(clientId));

    [HttpGet("users")]
    public ActionResult<IEnumerable<UserDto>> GetUsers(
        [FromQuery] Guid? clientId,
        [FromQuery] Guid? companyId)
        => Ok(service.GetUsers(clientId, companyId));

    [HttpGet]
    public ActionResult<DashboardResponseDto> Get(
        [FromQuery] Guid? clientId,
        [FromQuery] Guid? companyId,
        [FromQuery] Guid? userId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var fromValue = from ?? today.AddDays(-29);
        var toValue = to ?? today;

        if (toValue < fromValue)
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["to"] = ["'para' deve ser maior ou igual ao 'de'."],
            }));
        }

        var query = new DashboardQuery(clientId, companyId, userId, fromValue, toValue);
        return Ok(service.GetDashboard(query));
    }
}
