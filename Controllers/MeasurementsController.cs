using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellMonitoringPractice.Dtos;
using WellMonitoringPractice.Models;
using WellMonitoringPractice.Services;

namespace WellMonitoringPractice.Controllers;

[ApiController, Authorize]
[Route("api/measurements")]
public class MeasurementsController(MeasurementService service) : ControllerBase
{
    [HttpGet]
    public IActionResult List(int? wellId) => Ok(service.List(wellId).Select(m => ToResponse(m)));

    [HttpGet("{id:int}")]
    public IActionResult Get(int id) => service.Find(id) is { } m ? Ok(ToResponse(m)) : NotFound();

    [HttpPost, Authorize(Roles = "Admin")]
    public IActionResult Create(MeasurementRequest request) => Save(null, request);

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public IActionResult Update(int id, MeasurementRequest request) => Save(id, request);

    private IActionResult Save(int? id, MeasurementRequest request)
    {
        try
        {
            var m = service.Save(id, request);
            if (id.HasValue) return Ok(ToResponse(m));
            return CreatedAtAction(nameof(Get), new { id = m.Id }, ToResponse(m));
        }
        catch (KeyNotFoundException e) { return NotFound(e.Message); }
        catch (ArgumentException e) { return BadRequest(e.Message); }
        catch (InvalidOperationException e) { return Conflict(e.Message); }
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        try { return service.Delete(id) ? NoContent() : NotFound(); }
        catch (InvalidOperationException e) { return Conflict(e.Message); }
    }

    private static object ToResponse(Measurement m)
    {
        return new
        {
            m.Id,
            m.WellId,
            m.TimeRecorded,
            m.Pressure,
            m.PressureLimit,
            m.Flow
        };
    }
}
