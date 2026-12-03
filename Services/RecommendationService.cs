using Microsoft.EntityFrameworkCore;
using WellMonitoringPractice.Data;
using WellMonitoringPractice.Models;

namespace WellMonitoringPractice.Services;

public class RecommendationService(MonitoringDbContext db, MeasurementService measurements)
{
    public List<Recommendation> List() => db.Recommendations.AsNoTracking().OrderBy(r => r.Id).ToList();
    public Recommendation? Find(int id) => db.Recommendations.Find(id);

    public Recommendation Create(int measurementId)
    {
        using var tx = db.Database.BeginTransaction();
        var m = measurements.Find(measurementId) ?? throw new KeyNotFoundException();
        if (!measurements.EpisodeStarts(m.WellId).ContainsKey(m.Id))
            throw new InvalidOperationException("Этот замер не начинает превышение.");
        if (db.Recommendations.Any(r => r.MeasurementId == m.Id))
            throw new InvalidOperationException("Рекомендация уже существует.");
        var rec = MeasurementService.NewRecommendation(m);
        db.Recommendations.Add(rec);
        db.SaveChanges();
        tx.Commit();
        return rec;
    }

    public Recommendation? Review(int id, bool accept)
    {
        using var tx = db.Database.BeginTransaction();
        var rec = Find(id);
        if (rec == null) return null;
        if (accept) rec.Accept();
        else rec.Reject();
        db.SaveChanges();
        tx.Commit();
        return rec;
    }

    public bool Delete(int id)
    {
        var rec = Find(id);
        if (rec == null) return false;
        db.Recommendations.Remove(rec);
        db.SaveChanges();
        return true;
    }
}
