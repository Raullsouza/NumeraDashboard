namespace Numera.Dashboard.Api.Auth;

public interface IJwtTokenService
{
    IssuedToken Issue(string username);
}

public sealed record IssuedToken(string Token, DateTimeOffset ExpiresAt);
