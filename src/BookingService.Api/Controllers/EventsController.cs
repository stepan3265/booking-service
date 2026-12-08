using BookingService.Application.Events;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.Api.Controllers;

/// <summary>
/// Мероприятия — концерты, спектакли и т.д. на конкретной площадке в конкретное время.
/// </summary>
[ApiController]
[Route("api/events")]
[Produces("application/json")]
public class EventsController(IEventsService events) : ControllerBase
{
    /// <summary>Создать мероприятие на площадке.</summary>
    /// <remarks>
    /// Создаёт мероприятие и для каждого места площадки заводит место мероприятия
    /// со статусом Available. Цена одна на все места. Дата должна быть в будущем;
    /// часовой пояс указывается в самой дате, в ответе время возвращается в UTC.
    ///
    /// Пример запроса:
    ///
    ///     {
    ///       "title": "Концерт",
    ///       "description": "Джаз",
    ///       "startsAt": "2027-03-01T19:00:00+03:00",
    ///       "price": 1500,
    ///       "venueId": "id площадки"
    ///     }
    /// </remarks>
    /// <response code="201">Мероприятие создано. Возвращает его со счётчиками мест.</response>
    /// <response code="400">Неверные данные или дата в прошлом.</response>
    /// <response code="404">Площадки с таким id нет.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventResponse>> Create(CreateEventRequest request, CancellationToken ct)
    {
        var created = await events.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Список всех мероприятий.</summary>
    /// <remarks>
    /// Возвращает все мероприятия, отсортированные по дате начала. Для каждого —
    /// площадка, цена, общее число мест и сколько из них ещё свободно (availableSeats).
    /// </remarks>
    /// <response code="200">Список мероприятий (может быть пустым).</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EventResponse>>> GetAll(CancellationToken ct) =>
        Ok(await events.GetAllAsync(ct));

    /// <summary>Получить мероприятие по id.</summary>
    /// <remarks>Возвращает данные мероприятия и счётчики: всего мест и свободных мест.</remarks>
    /// <param name="id">Id мероприятия.</param>
    /// <response code="200">Мероприятие найдено.</response>
    /// <response code="404">Мероприятия с таким id нет.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventResponse>> GetById(Guid id, CancellationToken ct) =>
        await events.GetByIdAsync(id, ct);

    /// <summary>Схема мест мероприятия.</summary>
    /// <remarks>
    /// Возвращает все места мероприятия по порядку номеров и статус каждого:
    /// Available — свободно, Reserved — в неоплаченной брони, Sold — продано.
    /// По этому списку фронтенд будет рисовать схему зала.
    /// </remarks>
    /// <param name="id">Id мероприятия.</param>
    /// <response code="200">Список мест со статусами.</response>
    /// <response code="404">Мероприятия с таким id нет.</response>
    [HttpGet("{id:guid}/seats")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<EventSeatResponse>>> GetSeats(Guid id, CancellationToken ct) =>
        Ok(await events.GetSeatsAsync(id, ct));

    /// <summary>Удалить мероприятие.</summary>
    /// <remarks>
    /// Удаляет мероприятие вместе с его местами. Нельзя удалить мероприятие,
    /// на которое уже есть хотя бы одна бронь (в любом статусе) — чтобы не потерять историю.
    /// </remarks>
    /// <param name="id">Id мероприятия.</param>
    /// <response code="204">Мероприятие удалено, тело ответа пустое.</response>
    /// <response code="404">Мероприятия с таким id нет.</response>
    /// <response code="409">На мероприятие уже есть брони.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await events.DeleteAsync(id, ct);
        return NoContent();
    }
}
