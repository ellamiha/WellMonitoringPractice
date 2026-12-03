namespace WellMonitoringPractice.Dtos;

public class CreateWellRequest
{
    public string Name { get; set; } = "";
    public decimal PlannedFlow { get; set; }
    public decimal MaxPressure { get; set; }
}