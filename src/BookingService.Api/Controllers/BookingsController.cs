using BookingService.Application.Bookings;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController(IBookingsService bookings) : ControllerBase
{
    /// <summary>Забронировать места. Бронь держится 15 минут до оплаты.</summary>
    [HttpPost]
    public async Task<ActionResult<BookingResponse>> Create(CreateBookingRequest request, CancellationToken ct)
    {
        var booking = await bookings.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookingResponse>> GetById(Guid id, CancellationToken ct) =>
        await bookings.GetByIdAsync(id, ct);

    /// <summary>Все брони пользователя, новые сверху.</summary>
    [HttpGet("/api/users/{userId:guid}/bookings")]
    public async Task<ActionResult<IReadOnlyList<BookingResponse>>> GetByUser(Guid userId, CancellationToken ct) =>
        Ok(await bookings.GetByUserAsync(userId, ct));

    /// <summary>Оплатить бронь (заглушка: оплата всегда успешна). Выдаёт билеты.</summary>
    [HttpPost("{id:guid}/pay")]
    public async Task<ActionResult<BookingResponse>> Pay(Guid id, CancellationToken ct) =>
        await bookings.PayAsync(id, ct);

    /// <summary>Отменить неоплаченную бронь. Места освобождаются.</summary>
    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<BookingResponse>> Cancel(Guid id, CancellationToken ct) =>
        await bookings.CancelAsync(id, ct);
}
