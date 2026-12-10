using Microsoft.EntityFrameworkCore;
using WellMonitoringPractice.Data;
using WellMonitoringPractice.Dtos;
using WellMonitoringPractice.Models;

namespace WellMonitoringPractice.Services;

public class MeasurementService(MonitoringDbContext db)
{
    public List<Measurement> List(int? wellId) => db.Measurements.AsNoTracking()
        .Where(m => wellId == null || m.WellId == wellId).OrderBy(m => m.Id).ToList();

    public Measurement? Find(int id) => db.Measurements.Find(id);

    public Measurement Save(int? id, MeasurementRequest request)
    {
        if (request.WellId is not int wellId || request.TimeRecorded is not DateTimeOffset time
            || request.Pressure is not decimal pressure || request.Flow is not decimal flow
            || pressure < 0 || flow < 0)
            throw new ArgumentException("Нужны скважина, время и неотрицательные давление и расход");

        using var tx = db.Database.BeginTransaction();
        var well = db.Wells.Find(wellId) ?? throw new KeyNotFoundException("Скважина не найдена");
        var before = EpisodeStarts(wellId);
        Measurement point;
        if (id.HasValue)
        {
            point = Find(id.Value) ?? throw new KeyNotFoundException("Измерение не найдено");
            if (point.WellId != wellId)
                throw new ArgumentException("Измерение должно относиться к исходной скважине");
        }
        else
        {
            point = new Measurement { WellId = wellId, PressureLimit = well.MaxPressure };
            db.Measurements.Add(point);
        }
        point.TimeRecorded = time.ToUniversalTime();
        point.Pressure = pressure;
        point.Flow = flow;
        db.SaveChanges();
        Reconcile(wellId, before);
        tx.Commit();
        return point;
    }

    public bool Delete(int id)
    {
        using var tx = db.Database.BeginTransaction();
        var point = Find(id);
        if (point == null) return false;
        if (db.Recommendations.Any(r => r.MeasurementId == id))
            throw new InvalidOperationException("Сначала удалите связанную рекомендацию");
        var before = EpisodeStarts(point.WellId);
        db.Measurements.Remove(point);
        db.SaveChanges();
        Reconcile(point.WellId, before);
        tx.Commit();
        return true;
    }

    internal Dictionary<int, Measurement> EpisodeStarts(int wellId)//замеры, открывающие эпизод превышения
    {
        // при равном времени порядок задаёт номер замера
        var points = db.Measurements.AsNoTracking().Where(m => m.WellId == wellId)
            .ToList().OrderBy(m => m.TimeRecorded).ThenBy(m => m.Id);
        var starts = new Dictionary<int, Measurement>();
        bool previousExceeded = false;
        foreach (var point in points)
        {
            bool exceeded = point.IsPressureExceeded(point.PressureLimit);
            if (exceeded && !previousExceeded) starts.Add(point.Id, point);
            previousExceeded = exceeded;
        }
        return starts;
    }

    private void Reconcile(int wellId, Dictionary<int, Measurement> before)
    {
        var after = EpisodeStarts(wellId);
        var measurementIds = db.Measurements
            .Where(m => m.WellId == wellId)
            .Select(m => m.Id);
        var existing = db.Recommendations//уже записанные рекомендации
            .Where(r => measurementIds.Contains(r.MeasurementId))
            .ToList();
        foreach (var rec in existing)
        {
            after.TryGetValue(rec.MeasurementId, out var point);
            if (point != null && rec.Reason == Reason(point)) continue;
            if (rec.Status != RecommendationStatus.Proposed)
                throw new InvalidOperationException("Исправление меняет обоснование рассмотренной рекомендации");
            if (point == null) db.Recommendations.Remove(rec);
            else rec.Reason = Reason(point);
        }
        foreach (var point in after.Values)
            if (!before.ContainsKey(point.Id) && existing.All(r => r.MeasurementId != point.Id))//был ли началом раньше и у всех ли существующих рекомендаций другой номер замера
                db.Recommendations.Add(NewRecommendation(point));
        db.SaveChanges();
    }

    private static string Reason(Measurement m) => FormattableString.Invariant(
        $"Давление {m.Pressure:G29} МПа при пределе {m.PressureLimit:G29} МПа; превышение {m.CalculatePressureExcess(m.PressureLimit):G29} МПа");

    internal static Recommendation NewRecommendation(Measurement m) => new()
    {
        MeasurementId = m.Id,
        CreatedAt = DateTimeOffset.UtcNow,
        Text = "Проверить показания давления и режим скважины.",
        Reason = Reason(m)
    };
}
