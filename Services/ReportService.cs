using Microsoft.EntityFrameworkCore;
using WellMonitoringPractice.Data;
using WellMonitoringPractice.Models;

namespace WellMonitoringPractice.Services;

public class ReportService(MonitoringDbContext db)
{
    public object Summary()
    {
        var wells = db.Wells.AsNoTracking()
            .Include(w => w.Measurements)
            .OrderBy(w => w.Id)
            .ToList();

        return wells.Select(w =>
        {
            var m = w.Measurements
                .OrderByDescending(point => point.TimeRecorded)
                .ThenByDescending(point => point.Id)
                .FirstOrDefault();

            return new
            {
                wellId = w.Id,
                w.Name,
                w.PlannedFlow,
                flow = m?.Flow,
                planPercent = m == null ? (decimal?)null : w.CalculatePlanPercent(m.Flow),
                timeRecorded = m?.TimeRecorded
            };
        }).ToList();
    }

    public object Exceedances()
    {
        var measurements = db.Measurements.AsNoTracking()
            .Include(m => m.Well)
            .Where(m => m.Pressure > m.PressureLimit)
            .OrderBy(m => m.Id)
            .ToList();

        return measurements.Select(m => new
        {
            wellId = m.WellId,
            m.Well.Name,
            measurementId = m.Id,
            m.TimeRecorded,
            m.Pressure,
            limit = m.PressureLimit,
            excess = m.CalculatePressureExcess(m.PressureLimit)
        }).ToList();
    }

    public object Journal(RecommendationStatus? status)
    {
        var recommendations = db.Recommendations.AsNoTracking()
            .Include(r => r.Measurement)
            .ThenInclude(m => m.Well)
            .Where(r => status == null || r.Status == status)
            .OrderBy(r => r.Id)
            .ToList();

        return recommendations.Select(r => new
        {
            recommendationId = r.Id,
            wellId = r.Measurement.WellId,
            r.Measurement.Well.Name,
            r.MeasurementId,
            r.Measurement.TimeRecorded,
            r.CreatedAt,
            r.Text,
            r.Reason,
            r.Status
        }).ToList();
    }
}
