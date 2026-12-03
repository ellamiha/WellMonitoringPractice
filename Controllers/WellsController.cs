using Microsoft.AspNetCore.Mvc;
using WellMonitoringPractice.Dtos;
using WellMonitoringPractice.Services;

namespace WellMonitoringPractice.Controllers;

[ApiController]
[Route("api/wells")]
public class WellsController : ControllerBase
{
    private readonly WellService _service;

    public WellsController(WellService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Create(CreateWellRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Укажите название скважины.");

        if (request.PlannedFlow <= 0 || request.MaxPressure <= 0)
            return BadRequest("Плановый расход и допустимое давление должны быть больше нуля.");

        var well = _service.Create(request);
        return StatusCode(201, well);
    }
}
