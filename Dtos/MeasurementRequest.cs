using System.ComponentModel.DataAnnotations;

namespace WellMonitoringPractice.Dtos;

public class MeasurementRequest
{
    [Required] public int? WellId { get; set; }
    [Required] public DateTimeOffset? TimeRecorded { get; set; }
    [Required] public decimal? Pressure { get; set; }
    [Required] public decimal? Flow { get; set; }
}
//запрос с пропущенным значением нужно отклонить
//decimal? может хранить число или null