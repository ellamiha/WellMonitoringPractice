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

    public object Exceedances()
    {
        return db.Measurements.AsNoTracking()
            .Where(m => m.Pressure > m.PressureLimit)
            .Join(db.Wells, m => m.WellId, w => w.Id, (m, w) => new { m, w })
            .OrderBy(row => row.m.Id)
            .Select(row => new
            {
                wellId = row.w.Id,
                row.w.Name,
                measurementId = row.m.Id,
                row.m.TimeRecorded,
                row.m.Pressure,
                limit = row.m.PressureLimit,
                excess = row.m.Pressure - row.m.PressureLimit
            })
            .ToList();
    }

    public object Journal(RecommendationStatus? status)
    {
        return db.Recommendations.AsNoTracking()
            .Where(r => status == null || r.Status == status)
            .Join(db.Measurements, r => r.MeasurementId, m => m.Id, (r, m) => new { r, m })
            .Join(db.Wells, row => row.m.WellId, w => w.Id, (row, w) => new { row.r, row.m, w })
            .OrderBy(row => row.r.Id)
            .Select(row => new
            {
                recommendationId = row.r.Id,
                wellId = row.w.Id,
                row.w.Name,
                row.r.MeasurementId,
                row.m.TimeRecorded,
                row.r.CreatedAt,
                row.r.Text,
                row.r.Reason,
                row.r.Status
            })
            .ToList();
    }
}
