using Cronos.Application.DTOs;
using Cronos.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cronos.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class GoalsController(IGoalService goalService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GoalDto>>> GetAll(CancellationToken ct) =>
        Ok(await goalService.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GoalDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await goalService.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<GoalDto>> Create([FromBody] CreateGoalRequest request, CancellationToken ct)
    {
        var goal = await goalService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = goal.Id }, goal);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<GoalDto>> Update(Guid id, [FromBody] UpdateGoalRequest request, CancellationToken ct) =>
        Ok(await goalService.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await goalService.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/pin")]
    public async Task<ActionResult<GoalDto>> Pin(Guid id, CancellationToken ct) =>
        Ok(await goalService.PinAsync(id, ct));
}
