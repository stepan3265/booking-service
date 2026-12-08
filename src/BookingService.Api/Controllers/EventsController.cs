using BookingService.Application.Events;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(IEventsService events) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<EventResponse>> Create(CreateEventRequest request, CancellationToken ct)
    {
        var created = await events.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EventResponse>>> GetAll(CancellationToken ct) =>
        Ok(await events.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EventResponse>> GetById(Guid id, CancellationToken ct) =>
        await events.GetByIdAsync(id, ct);

    /// <summary>Схема мест мероприятия со статусами.</summary>
    [HttpGet("{id:guid}/seats")]
    public async Task<ActionResult<IReadOnlyList<EventSeatResponse>>> GetSeats(Guid id, CancellationToken ct) =>
        Ok(await events.GetSeatsAsync(id, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await events.DeleteAsync(id, ct);
        return NoContent();
    }
}
