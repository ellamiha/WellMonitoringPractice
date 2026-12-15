using Microsoft.EntityFrameworkCore;
using WellMonitoringPractice.Auth;
using WellMonitoringPractice.Models;

namespace WellMonitoringPractice.Data;

public class MonitoringDbContext : DbContext
{
    public MonitoringDbContext(DbContextOptions<MonitoringDbContext> options)
        : base(options)// принимает options настройки подключения и передает их в конструктор базового класса DbContext
    {
    }
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Well> Wells => Set<Well>();//обьявление СВОЙСТВА Wells
    //возвращает набор для работы со скважинами в этом контексте
    public DbSet<Measurement> Measurements => Set<Measurement>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().HasIndex(u => u.Login).IsUnique();//логины УНИКАЛЬНЫЕ
        modelBuilder.Entity<Recommendation>().HasIndex(r => r.MeasurementId).IsUnique();//у одного измерения может быть ноль или одна рекомендация
        modelBuilder.Entity<Measurement>()
            .HasOne(m => m.Well)//у каждого измерения есть одна скважина
            .WithMany(w => w.Measurements)//у скважины может быть много измерений
            .HasForeignKey(m => m.WellId)//возьми измерение m(measurement) и выбери у него свойство WellId
            .OnDelete(DeleteBehavior.Restrict);//если у скважины есть замеры, удалить её нельзя
        //Recommendation.MeasurementId ссылается на Measurement.Id
        modelBuilder.Entity<Recommendation>()
            .HasOne(r => r.Measurement)
            .WithOne()
            .HasForeignKey<Recommendation>(r => r.MeasurementId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}