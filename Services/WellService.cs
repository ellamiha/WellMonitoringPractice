using Microsoft.EntityFrameworkCore;
using WellMonitoringPractice.Data;
using WellMonitoringPractice.Dtos;
using WellMonitoringPractice.Models;

namespace WellMonitoringPractice.Services;

public class WellService(MonitoringDbContext db)
{
    public List<Well> List() => db.Wells.AsNoTracking().OrderBy(w => w.Id).ToList();//AsNoTracking эти объекты нужны для чтения сорт по Id и преобразование в список
    public Well? Find(int id) => db.Wells.Find(id);

    public Well Create(CreateWellRequest request)
    {
        var well = new Well();
        Apply(well, request);
        db.Wells.Add(well);
        db.SaveChanges();
        return well;
    }

    public bool Update(int id, CreateWellRequest request)
    {
        var well = Find(id);
        if (well == null) return false;
        Apply(well, request);
        db.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        using var tx = db.Database.BeginTransaction();
        var well = Find(id);
        if (well == null) return false;
        if (db.Measurements.Any(m => m.WellId == id))
            throw new InvalidOperationException("У скважины есть измерения.");
        db.Wells.Remove(well);
        db.SaveChanges();
        tx.Commit();
        return true;
    }

    private static void Apply(Well well, CreateWellRequest request)//для его работы достаточно переданных параметров
    {
        well.Name = request.Name.Trim();
        well.ChangePlannedFlow(request.PlannedFlow);
        well.MaxPressure = request.MaxPressure;
    }
}
