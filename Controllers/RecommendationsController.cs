using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellMonitoringPractice.Models;
using WellMonitoringPractice.Services;

namespace WellMonitoringPractice.Controllers;

public record RecommendationRequest(int MeasurementId);

[ApiController, Authorize]
[Route("api/recommendations")]
public class RecommendationsController(RecommendationService service) : ControllerBase
{
    [HttpGet]
    public IActionResult List() => Ok(service.List().Select(r => ToResponse(r)));

    [HttpGet("{id:int}")]
    public IActionResult Get(int id) => service.Find(id) is { } r ? Ok(ToResponse(r)) : NotFound();

    [HttpPost, Authorize(Roles = "Admin")]
    public IActionResult Create(RecommendationRequest request)
    {
        try
        {
            var r = service.Create(request.MeasurementId);
            return CreatedAtAction(nameof(Get), new { id = r.Id }, ToResponse(r));
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (InvalidOperationException e) { return Conflict(e.Message); }
    }

    [HttpPost("{id:int}/accept"), Authorize(Roles = "Admin")]
    public IActionResult Accept(int id) => Review(id, true);

    [HttpPost("{id:int}/reject"), Authorize(Roles = "Admin")]
    public IActionResult Reject(int id) => Review(id, false);

    private IActionResult Review(int id, bool accept)
    {
        try { return service.Review(id, accept) is { } r ? Ok(ToResponse(r)) : NotFound(); }
        catch (InvalidOperationException e) { return Conflict(e.Message); }
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public IActionResult Delete(int id) => service.Delete(id) ? NoContent() : NotFound();

    private static object ToResponse(Recommendation r)
    {
        return new
        {
            r.Id,
            r.MeasurementId,
            r.CreatedAt,
            r.Text,
            r.Reason,
            r.Status
        };
    }
}
