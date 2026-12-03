using Microsoft.EntityFrameworkCore;
using WellMonitoringPractice.Data;
using WellMonitoringPractice.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<WellService>();//используй экземпляр до конца запроса

var connectionString = builder.Configuration.GetConnectionString("MonitoringDb")// получит == Data Source=monitoring.db
    ?? throw new InvalidOperationException("Не задана строка подключения MonitoringDb");

builder.Services.AddDbContext<MonitoringDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();//создаём приложение и сохраняем его в переменную app

app.MapControllers();//маршруты из контроллеров

app.Run();
