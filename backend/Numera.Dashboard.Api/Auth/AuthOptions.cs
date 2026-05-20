namespace Numera.Dashboard.Api.Auth;

public sealed class AuthOptions
{
    public List<AuthUser> Users { get; init; } = new();
}

public sealed class AuthUser
{
    public string Username { get; init; } = "";
    public string Password { get; init; } = "";
}
