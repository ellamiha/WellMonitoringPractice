using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellMonitoringPractice.Dtos;
using WellMonitoringPractice.Services;

namespace WellMonitoringPractice.Controllers;

[ApiController, Authorize]
[Route("api/wells")]
public class WellsController(WellService service) : ControllerBase
{
    [HttpGet]
    public IActionResult List() => Ok(service.List());

    [HttpGet("{id:int}")]
    public IActionResult Get(int id) =>
        service.Find(id) is { } well ? Ok(well) : NotFound();

    [HttpPost, Authorize(Roles = "Admin")]
    public IActionResult Create(CreateWellRequest request)
    {
        if (!Valid(request)) return BadRequest("Укажите название и положительные план и предел.");
        var well = service.Create(request);
        return CreatedAtAction(nameof(Get), new { id = well.Id }, well);
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public IActionResult Update(int id, CreateWellRequest request)
    {
        if (!Valid(request)) return BadRequest("Укажите название и положительные план и предел.");
        return service.Update(id, request) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        try { return service.Delete(id) ? NoContent() : NotFound(); }
        catch (InvalidOperationException e) { return Conflict(e.Message); }
    }

    private static bool Valid(CreateWellRequest r) =>
        !string.IsNullOrWhiteSpace(r.Name) && r.PlannedFlow > 0 && r.MaxPressure > 0;
}
