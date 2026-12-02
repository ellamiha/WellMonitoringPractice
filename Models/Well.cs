namespace WellMonitoringPractice.Models;

public class Well
{
    public int Id { get; set; }
    public string Name { get;set; } = "";
    public decimal PlannedFlow { get; set; }
    public decimal MaxPressure {get;set; }

}