using Microsoft.AspNetCore.Mvc;
using WellMonitoringPractice.Models;
namespace WellMonitoringPractice.Controllers;

[ApiController]
[Route("api/status")]
public class StatusController : ControllerBase //класс наследует базовые возможности контроллера ASP.NET Core
{
    [HttpGet]//.  /api/status
    public string Get()
    {
        return "API мониторинга скважин работает";
    }

    [HttpGet("example")]//  /api/status/example
    public string GetExample()
    {
        var recommendation = new Recommendation();
        recommendation.Reject();
        return recommendation.Status.ToString();
    }
}