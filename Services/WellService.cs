using WellMonitoringPractice.Data;
using WellMonitoringPractice.Dtos;
using WellMonitoringPractice.Models;

namespace WellMonitoringPractice.Services;

public class WellService
{
    private readonly MonitoringDbContext _db; //после создания сервиса этому полю нельзя присвоить другой контекст

    public WellService(MonitoringDbContext db) //сервис получает контекст базы
    {
        _db = db;//поле _db
    }
    public Well Create(CreateWellRequest request)
    {
        var well = new Well();

        well.Name = request.Name;
        well.MaxPressure = request.MaxPressure;
        well.ChangePlannedFlow(request.PlannedFlow);

        _db.Wells.Add(well);
        _db.SaveChanges();

        return well;
    }
}
