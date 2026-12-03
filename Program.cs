using System.Security.Cryptography;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WellMonitoringPractice.Auth;
using WellMonitoringPractice.Data;
using WellMonitoringPractice.Services;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("MonitoringDb")
    ?? throw new InvalidOperationException("Не задана строка подключения MonitoringDb.");

builder.Services.AddDbContext<MonitoringDbContext>(options => options.UseSqlite(connection));
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddScoped<WellService>();
builder.Services.AddScoped<MeasurementService>();
builder.Services.AddScoped<RecommendationService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<LoginService>();

// после перезапуска нужен новый токен
var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
builder.Services.AddSingleton(key);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = "well-api",
        ValidateAudience = true, ValidAudience = "well-client",
        ValidateLifetime = true, ValidateIssuerSigningKey = true, IssuerSigningKey = key
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<MonitoringDbContext>().Database.Migrate();
    if (args.Contains("--init-users"))
    {
        scope.ServiceProvider.GetRequiredService<LoginService>().CreateLocalAccounts();
        return;
    }
}
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
