using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Numera.Dashboard.Api.Data;
using Numera.Dashboard.Api.Interfaces;
using Numera.Dashboard.Api.Mock;
using Numera.Dashboard.Api.Services;

var builder = WebApplication.CreateBuilder(args);

const string DevCorsPolicy = "_devFrontend";

var corsOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? new[]
    {
        "http://localhost:5173",
        "http://127.0.0.1:5173",
        "http://localhost:5273",
        "http://127.0.0.1:5273",
    };

builder.Services.AddCors(options =>
{
    options.AddPolicy(DevCorsPolicy, policy => policy
        .WithOrigins(corsOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(System.Text.Json.JsonNamingPolicy.CamelCase));
    });

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

builder.Services.AddSingleton(TimeProvider.System);

if (builder.Configuration.GetValue<bool>("UseSqlServer"))
{
    var connectionString = builder.Configuration.GetConnectionString("Numera")
        ?? throw new InvalidOperationException(
            "UseSqlServer=true exige ConnectionStrings:Numera definido em appsettings.");

    builder.Services.AddDbContext<NumeraDbContext>(opt => opt.UseSqlServer(connectionString));
    builder.Services.AddScoped<IDataStore, SqlDataStore>();
}
else
{
    builder.Services.AddSingleton<IDataStore, MockDataStore>();
}

builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(DevCorsPolicy);
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => Results.Redirect("/openapi/v1.json"));

app.Run();

public partial class Program;