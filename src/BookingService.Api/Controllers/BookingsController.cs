using BookingService.Application.Bookings;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.Api.Controllers;

/// <summary>
/// Брони. Жизненный цикл: Pending (ждёт оплаты 15 минут) →
/// Confirmed (оплачена) / Cancelled (отменена гостем) / Expired (не оплачена вовремя).
/// </summary>
[ApiController]
[Route("api/bookings")]
[Produces("application/json")]
public class BookingsController(IBookingsService bookings) : ControllerBase
{
    /// <summary>Забронировать места на мероприятие.</summary>
    /// <remarks>
    /// Создаёт бронь в статусе Pending и переводит выбранные места в Reserved.
    /// Бронь держится 15 минут (поле expiresAt): если за это время её не оплатить,
    /// фоновая задача переведёт её в Expired и освободит места.
    /// Сумма = цена мероприятия × количество мест.
    ///
    /// Пример запроса:
    ///
    ///     {
    ///       "userId": "id гостя",
    ///       "eventId": "id мероприятия",
    ///       "seatNumbers": [1, 2]
    ///     }
    /// </remarks>
    /// <response code="201">Бронь создана, места зарезервированы.</response>
    /// <response code="400">Пустой список мест, повторяющиеся номера или мероприятие уже началось.</response>
    /// <response code="404">Нет такого гостя, мероприятия или мест с такими номерами.</response>
    /// <response code="409">Хотя бы одно из мест уже занято (в том числе если его заняли параллельно).</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookingResponse>> Create(CreateBookingRequest request, CancellationToken ct)
    {
        var booking = await bookings.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    }

    /// <summary>Получить бронь по id.</summary>
    /// <remarks>
    /// Возвращает статус брони, сумму, срок оплаты, номера мест
    /// и билеты (билеты есть только у оплаченной брони).
    /// </remarks>
    /// <param name="id">Id брони.</param>
    /// <response code="200">Бронь найдена.</response>
    /// <response code="404">Брони с таким id нет.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingResponse>> GetById(Guid id, CancellationToken ct) =>
        await bookings.GetByIdAsync(id, ct);

    /// <summary>Все брони гостя.</summary>
    /// <remarks>
    /// Возвращает брони гостя во всех статусах, новые сверху.
    /// Это страница «Мои брони» в будущем фронтенде.
    /// </remarks>
    /// <param name="userId">Id гостя.</param>
    /// <response code="200">Список броней (может быть пустым).</response>
    /// <response code="404">Гостя с таким id нет.</response>
    [HttpGet("/api/users/{userId:guid}/bookings")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<BookingResponse>>> GetByUser(Guid userId, CancellationToken ct) =>
        Ok(await bookings.GetByUserAsync(userId, ct));

    /// <summary>Оплатить бронь.</summary>
    /// <remarks>
    /// Заглушка оплаты: деньги не списываются, оплата всегда успешна.
    /// Переводит бронь в Confirmed, места — в Sold и выдаёт по билету с кодом на каждое место.
    /// Оплатить можно только бронь в статусе Pending и только до expiresAt.
    /// </remarks>
    /// <param name="id">Id брони.</param>
    /// <response code="200">Бронь оплачена. В ответе — билеты.</response>
    /// <response code="400">Бронь не в статусе Pending или время на оплату истекло.</response>
    /// <response code="404">Брони с таким id нет.</response>
    [HttpPost("{id:guid}/pay")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingResponse>> Pay(Guid id, CancellationToken ct) =>
        await bookings.PayAsync(id, ct);

    /// <summary>Отменить бронь.</summary>
    /// <remarks>
    /// Гость отказывается от брони до оплаты: бронь переходит в Cancelled,
    /// места снова становятся Available. Оплаченную бронь отменить нельзя.
    /// </remarks>
    /// <param name="id">Id брони.</param>
    /// <response code="200">Бронь отменена.</response>
    /// <response code="400">Бронь уже оплачена, отменена или просрочена.</response>
    /// <response code="404">Брони с таким id нет.</response>
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingResponse>> Cancel(Guid id, CancellationToken ct) =>
        await bookings.CancelAsync(id, ct);
}
