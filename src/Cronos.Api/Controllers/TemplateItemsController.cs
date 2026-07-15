using Cronos.Application.DTOs;
using Cronos.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cronos.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TemplateItemsController(ITemplateItemService templateItemService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TemplateItemDto>>> GetByGoal([FromQuery] Guid goalId, CancellationToken ct) =>
        Ok(await templateItemService.GetByGoalIdAsync(goalId, ct));

    [HttpPost]
    public async Task<ActionResult<TemplateItemDto>> Create([FromBody] CreateTemplateItemRequest request, CancellationToken ct) =>
        Ok(await templateItemService.CreateAsync(request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await templateItemService.DeleteAsync(id, ct);
        return NoContent();
    }

    /// <summary>Generates pending StudySessions for every template slot between the given dates.</summary>
    [HttpPost("replicate")]
    public async Task<ActionResult<object>> Replicate([FromBody] ReplicateScheduleRequest request, CancellationToken ct)
    {
        var generated = await templateItemService.ReplicateScheduleAsync(request, ct);
        return Ok(new { generatedSessions = generated });
    }
}
