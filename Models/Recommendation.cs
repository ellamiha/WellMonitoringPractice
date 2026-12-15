using System.Text.Json.Serialization;

namespace WellMonitoringPractice.Models;

public enum RecommendationStatus
{
    Proposed,
    Accepted,
    Rejected
}

public class Recommendation
{
    public int Id { get; set; }
    public int MeasurementId { get; set; }

    [JsonIgnore]
    public Measurement Measurement { get; private set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }//только когда была создана сама рекомендация, а не принято решение
    public string Text { get; set; } = "";
    public string Reason { get; set; } = "";
    public RecommendationStatus Status { get; private set; }
        = RecommendationStatus.Proposed; //начальное знач предлож

    public void Accept()
    {
        if (Status != RecommendationStatus.Proposed)
        {
            throw new InvalidOperationException("Рекомендация уже рассмотрена");
        }
        Status = RecommendationStatus.Accepted;
    }

    public void Reject()
    {
        if (Status != RecommendationStatus.Proposed)
        {
            throw new InvalidOperationException("Рекомендация уже рассмотрена");
        }
        Status = RecommendationStatus.Rejected;
    }
}
