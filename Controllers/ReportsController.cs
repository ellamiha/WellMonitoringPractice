using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellMonitoringPractice.Models;
using WellMonitoringPractice.Services;

namespace WellMonitoringPractice.Controllers;

[ApiController, Authorize]
[Route("api/reports")]
public class ReportsController(ReportService service) : ControllerBase
{
    [HttpGet("summary")]
    public IActionResult Summary() => Ok(service.Summary());

    [HttpGet("exceedances")]
    public IActionResult Exceedances() => Ok(service.Exceedances());

    [HttpGet("recommendations")]
    public IActionResult Journal(RecommendationStatus? status) => Ok(service.Journal(status));
}
