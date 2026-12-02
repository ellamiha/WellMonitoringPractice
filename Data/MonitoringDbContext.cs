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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {//Measurement.WellId ссылается на Well.Id
        modelBuilder.Entity<Measurement>()
            .HasOne<Well>()//у каждого измерения есть одна скважина
            .WithMany()//у скважины может быть много измерений
            .HasForeignKey(m => m.WellId)//возьми измерение m(measurement) и выбери у него свойство WellId
            .OnDelete(DeleteBehavior.Restrict);//если у скважины есть замеры, удалить её нельзя
        //Recommendation.MeasurementId ссылается на Measurement.Id
        modelBuilder.Entity<Recommendation>()
            .HasOne<Measurement>()
            .WithMany()
            .HasForeignKey(r => r.MeasurementId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}