using Cronos.Application.DTOs;
using Cronos.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cronos.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class StudySessionsController(IStudySessionService sessionService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudySessionDto>>> GetByRange(
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken ct) =>
        Ok(await sessionService.GetByDateRangeAsync(from, to, ct));

    [HttpGet("day/{date}")]
    public async Task<ActionResult<IReadOnlyList<StudySessionDto>>> GetByDate(DateOnly date, CancellationToken ct) =>
        Ok(await sessionService.GetByDateAsync(date, ct));

    [HttpGet("subject/{subjectId:guid}")]
    public async Task<ActionResult<IReadOnlyList<StudySessionDto>>> GetBySubject(Guid subjectId, CancellationToken ct) =>
        Ok(await sessionService.GetBySubjectIdAsync(subjectId, ct));

    [HttpGet("pending")]
    public async Task<ActionResult<IReadOnlyList<PendingSessionDto>>> GetPending(CancellationToken ct) =>
        Ok(await sessionService.GetPendingAsync(ct));

    [HttpPost("{id:guid}/toggle")]
    public async Task<ActionResult<StudySessionDto>> Toggle(Guid id, CancellationToken ct) =>
        Ok(await sessionService.ToggleAsync(id, ct));

    [HttpPut("{id:guid}/note")]
    public async Task<ActionResult<StudySessionDto>> UpdateNote(Guid id, [FromBody] UpdateSessionNoteRequest request, CancellationToken ct) =>
        Ok(await sessionService.UpdateNoteAsync(id, request, ct));

    [HttpPost("{id:guid}/reschedule")]
    public async Task<ActionResult<StudySessionDto>> Reschedule(Guid id, CancellationToken ct) =>
        Ok(await sessionService.RescheduleToTodayAsync(id, ct));

    [HttpPost("{id:guid}/dismiss")]
    public async Task<ActionResult<StudySessionDto>> Dismiss(Guid id, CancellationToken ct) =>
        Ok(await sessionService.DismissAsync(id, ct));
}
