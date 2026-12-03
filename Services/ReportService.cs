using Microsoft.EntityFrameworkCore;
using WellMonitoringPractice.Data;
using WellMonitoringPractice.Models;

namespace WellMonitoringPractice.Services;

public class ReportService(MonitoringDbContext db)
{
    public object Summary()
    {
        var points = db.Measurements.AsNoTracking().ToList().ToLookup(m => m.WellId);
        return db.Wells.AsNoTracking().OrderBy(w => w.Id).ToList().Select(w =>
        {
            var m = points[w.Id].OrderByDescending(p => p.TimeRecorded).ThenByDescending(p => p.Id).FirstOrDefault();
            return new
            {
                wellId = w.Id, w.Name, w.PlannedFlow, flow = m?.Flow,
                planPercent = m == null ? (decimal?)null : w.CalculatePlanPercent(m.Flow),
                timeRecorded = m?.TimeRecorded
            };
        }).ToList();
    }

    public object Exceedances() =>
        (from m in db.Measurements.AsNoTracking()
         join w in db.Wells on m.WellId equals w.Id
         where m.Pressure > m.PressureLimit
         orderby m.Id
         select new { wellId = w.Id, w.Name, measurementId = m.Id, m.TimeRecorded,
             m.Pressure, limit = m.PressureLimit, excess = m.Pressure - m.PressureLimit }).ToList();

    public object Journal(RecommendationStatus? status)
    {
        var entries = from r in db.Recommendations.AsNoTracking()
                      join m in db.Measurements on r.MeasurementId equals m.Id
                      join w in db.Wells on m.WellId equals w.Id
                      select new { recommendationId = r.Id, wellId = w.Id, w.Name, r.MeasurementId,
                          m.TimeRecorded, r.CreatedAt, r.Text, r.Reason, r.Status };
        return entries.Where(e => status == null || e.Status == status)
                      .OrderBy(e => e.recommendationId).ToList();
    }
}
