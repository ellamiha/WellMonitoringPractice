using System.Text.Json.Serialization;

namespace WellMonitoringPractice.Models;

public class Measurement
{
    public int Id { get; set; }
    public int WellId { get; set; }

    [JsonIgnore]
    public Well Well { get; private set; } = null!;

    public DateTimeOffset TimeRecorded { get; set; }
    public decimal Pressure { get; set; }
    public decimal PressureLimit { get; set; }
    public decimal Flow { get; set; }

    public bool IsPressureExceeded(decimal maxPressure)
    {
        return Pressure > maxPressure; //проверка будет такая measurement.IsPressureExceeded(well.MaxPressure)
    }

    public decimal CalculatePressureExcess(decimal maxPressure)
    {
        if (IsPressureExceeded(maxPressure))
        {
            return Pressure - maxPressure;
        }

        return 0m;
    }
}