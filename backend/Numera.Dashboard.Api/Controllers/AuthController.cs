using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Numera.Dashboard.Api.Auth;
using Numera.Dashboard.Api.Models;

namespace Numera.Dashboard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public sealed class AuthController(
    IOptionsMonitor<AuthOptions> authOptions,
    IJwtTokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    public ActionResult<LoginResponseDto> Login([FromBody] LoginRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Unauthorized(new ProblemDetails
            {
                Title = "Credenciais inválidas",
                Status = StatusCodes.Status401Unauthorized,
            });
        }

        var match = authOptions.CurrentValue.Users.FirstOrDefault(u =>
            string.Equals(u.Username, request.Username, StringComparison.Ordinal)
            && string.Equals(u.Password, request.Password, StringComparison.Ordinal));

        if (match is null)
        {
            return Unauthorized(new ProblemDetails
            {
                Title = "Credenciais inválidas",
                Status = StatusCodes.Status401Unauthorized,
            });
        }

        var issued = tokenService.Issue(match.Username);
        return Ok(new LoginResponseDto(issued.Token, issued.ExpiresAt));
    }
}
