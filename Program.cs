using Microsoft.EntityFrameworkCore;
using WellMonitoringPractice.Data;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("MonitoringDb")
    ?? throw new InvalidOperationException("Не задана строка подключения MonitoringDb");

builder.Services.AddDbContext<MonitoringDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

app.MapControllers();

app.Run();
