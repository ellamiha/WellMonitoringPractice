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
    public IActionResult List() => Ok(service.List());//вернуть HTTPответ с нужным кодом и, при необходимости, данными

    [HttpGet("{id:int}")]
    public IActionResult Get(int id)
    {
        var well = service.Find(id);

        if (well == null)
        {
            return NotFound();
        }

        return Ok(well);
    }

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

    private static bool Valid(CreateWellRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return false;
        }

        if (request.PlannedFlow <= 0)
        {
            return false;
        }

        if (request.MaxPressure <= 0)
        {
            return false;
        }

        return true;
    }
}
