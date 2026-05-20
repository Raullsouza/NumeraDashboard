using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Numera.Dashboard.Api.Models;

namespace Numera.Dashboard.Api.Tests;

public sealed class AuthIntegrationTests : IClassFixture<AuthIntegrationTests.TestApp>
{
    private readonly TestApp _app;

    public AuthIntegrationTests(TestApp app) => _app = app;

    [Fact]
    public async Task GetClients_WithoutToken_Returns401()
    {
        using var client = _app.CreateClient();

        var response = await client.GetAsync("/api/dashboard/clients");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_Returns401()
    {
        using var client = _app.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequestDto("AINumera", "errada"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokenAndExpiration()
    {
        using var client = _app.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequestDto("AINumera", "AINumera123"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body!.Token));
        Assert.True(body.ExpiresAt > DateTimeOffset.UtcNow.AddHours(7));
    }

    [Fact]
    public async Task GetClients_WithValidToken_Returns200()
    {
        using var client = _app.CreateClient();

        var login = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequestDto("AINumera", "AINumera123"));
        var token = (await login.Content.ReadFromJsonAsync<LoginResponseDto>())!.Token;

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.GetAsync("/api/dashboard/clients");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    public sealed class TestApp : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("UseSqlServer", "false");
            builder.ConfigureAppConfiguration((_, cfg) =>
            {
                cfg.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Issuer"] = "numera-test",
                    ["Jwt:Audience"] = "numera-test-client",
                    ["Jwt:Key"] = "test-key-com-pelo-menos-32-caracteres-AAAA",
                    ["Jwt:ExpirationMinutes"] = "480",
                    ["Auth:Users:0:Username"] = "AINumera",
                    ["Auth:Users:0:Password"] = "AINumera123",
                });
            });
        }
    }
}
