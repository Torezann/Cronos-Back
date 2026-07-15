using Cronos.Application.DTOs;
using Cronos.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cronos.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SubjectsController(ISubjectService subjectService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SubjectDto>>> GetByGoal([FromQuery] Guid goalId, CancellationToken ct) =>
        Ok(await subjectService.GetByGoalIdAsync(goalId, ct));

    [HttpPost]
    public async Task<ActionResult<SubjectDto>> Create([FromBody] CreateSubjectRequest request, CancellationToken ct) =>
        Ok(await subjectService.CreateAsync(request, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SubjectDto>> Update(Guid id, [FromBody] UpdateSubjectRequest request, CancellationToken ct) =>
        Ok(await subjectService.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await subjectService.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/questions/increment")]
    public async Task<ActionResult<SubjectDto>> IncrementQuestions(Guid id, CancellationToken ct) =>
        Ok(await subjectService.IncrementQuestionsAsync(id, 1, ct));

    [HttpPost("{id:guid}/questions/decrement")]
    public async Task<ActionResult<SubjectDto>> DecrementQuestions(Guid id, CancellationToken ct) =>
        Ok(await subjectService.IncrementQuestionsAsync(id, -1, ct));
}
