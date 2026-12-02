namespace WellMonitoringPractice.Models;

public class Measurement
{
    public int Id { get; set; }
    public int WellId { get; set; }
    public DateTimeOffset TimeRecorded { get; set; }
    public decimal Pressure { get; set; }
    public decimal Flow { get; set; }

    public bool IsPressureeExceeded(decimal maxPressure)
    {
        return Pressure > maxPressure; //проверка будет такая measurement.IsPressureExceeded(well.MaxPressure)
    }
    
}