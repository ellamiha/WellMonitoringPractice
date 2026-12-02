using Microsoft.EntityFrameworkCore;
using WellMonitoringPractice.Data;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("MonitoringDb")// получит == Data Source=monitoring.db
    ?? throw new InvalidOperationException("Не задана строка подключения MonitoringDb");

builder.Services.AddDbContext<MonitoringDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();//создаём приложение и сохраняем его в переменную app

app.MapControllers();//маршруты из контроллеров

app.Run();
