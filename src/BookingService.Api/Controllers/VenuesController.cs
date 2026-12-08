using BookingService.Application.Venues;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.Api.Controllers;

/// <summary>
/// Площадки — залы, где проходят мероприятия. У площадки есть пронумерованные места.
/// </summary>
[ApiController]
[Route("api/venues")]
[Produces("application/json")]
public class VenuesController(IVenuesService venues) : ControllerBase
{
    /// <summary>Создать площадку вместе с местами.</summary>
    /// <remarks>
    /// Создаёт площадку и сразу генерирует места с номерами от 1 до seatCount.
    /// Места площадки — это «физические» места зала; для каждого мероприятия
    /// на этой площадке у них будет свой статус.
    ///
    /// Пример запроса:
    ///
    ///     { "name": "Малый зал", "address": "ул. Ленина, 1", "seatCount": 10 }
    /// </remarks>
    /// <response code="201">Площадка создана. Возвращает её id и количество мест.</response>
    /// <response code="400">Пустое название/адрес или seatCount вне диапазона 1–10000.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VenueResponse>> Create(CreateVenueRequest request, CancellationToken ct)
    {
        var venue = await venues.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = venue.Id }, venue);
    }

    /// <summary>Список всех площадок.</summary>
    /// <remarks>Возвращает все площадки, отсортированные по названию, с количеством мест в каждой.</remarks>
    /// <response code="200">Список площадок (может быть пустым).</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<VenueResponse>>> GetAll(CancellationToken ct) =>
        Ok(await venues.GetAllAsync(ct));

    /// <summary>Получить площадку по id.</summary>
    /// <remarks>Возвращает название, адрес и количество мест площадки.</remarks>
    /// <param name="id">Id площадки.</param>
    /// <response code="200">Площадка найдена.</response>
    /// <response code="404">Площадки с таким id нет.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VenueResponse>> GetById(Guid id, CancellationToken ct) =>
        await venues.GetByIdAsync(id, ct);
}
