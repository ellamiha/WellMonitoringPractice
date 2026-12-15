using System.Text.Json.Serialization;

namespace WellMonitoringPractice.Models;

public class Well
{
    public int Id { get; set; }
    public string Name { get;set; } = "";
    public decimal PlannedFlow { get; private set; }
    public decimal MaxPressure {get;set; }

    [JsonIgnore]
    public ICollection<Measurement> Measurements { get; } = new List<Measurement>();

    public decimal CalculatePlanPercent(decimal actualFlow)
    {
        if (PlannedFlow <= 0)
        {
            throw new InvalidOperationException("Плановый расход должен быть больше нуля"); 

        }
        return actualFlow / PlannedFlow * 100;
    }

    public void ChangePlannedFlow(decimal newFlow)
    {
        if (newFlow <= 0)
        {
            throw new ArgumentException("Плановый расход должен быть больше нуля");
        }
        PlannedFlow = newFlow;
    }

}