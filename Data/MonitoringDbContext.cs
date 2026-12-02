using Microsoft.EntityFrameworkCore;
using WellMonitoringPractice.Models;

namespace WellMonitoringPractice.Data;

public class MonitoringDbContext : DbContext
{
    public MonitoringDbContext(DbContextOptions<MonitoringDbContext> options)
        : base(options)// принимает options настройки подключения и передает их в конструктор базового класса DbContext
    {
    }
    public DbSet<Well> Wells => Set<Well>();
    public DbSet<Measurement> Measurements => Set<Measurement>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();
}