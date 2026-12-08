using BookingService.Application.Common;
using BookingService.Domain.Entities;
using BookingService.Domain.Enums;
using BookingService.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Application.Bookings;

public interface IBookingsService
{
    Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken ct = default);
    Task<BookingResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<BookingResponse>> GetByUserAsync(Guid userId, CancellationToken ct = default);
    Task<BookingResponse> PayAsync(Guid id, CancellationToken ct = default);
    Task<BookingResponse> CancelAsync(Guid id, CancellationToken ct = default);

    /// <summary>Переводит в Expired все неоплаченные брони, у которых истекло время. Возвращает их количество.</summary>
    Task<int> ExpireOverdueAsync(CancellationToken ct = default);
}

public class BookingsService(IAppDbContext db, TimeProvider time) : IBookingsService
{
    private DateTime Now => time.GetUtcNow().UtcDateTime;

    public async Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken ct = default)
    {
        var seatNumbers = request.SeatNumbers.Distinct().ToList();
        if (seatNumbers.Count != request.SeatNumbers.Length)
            throw new DomainException("Номера мест не должны повторяться.");

        if (!await db.Users.AnyAsync(u => u.Id == request.UserId, ct))
            throw NotFoundException.For("Пользователь", request.UserId);

        var @event = await db.Events.FirstOrDefaultAsync(e => e.Id == request.EventId, ct)
            ?? throw NotFoundException.For("Мероприятие", request.EventId);

        var seats = await db.EventSeats
            .Include(s => s.Seat)
            .Where(s => s.EventId == @event.Id && seatNumbers.Contains(s.Seat.Number))
            .ToListAsync(ct);

        var missing = seatNumbers.Except(seats.Select(s => s.Seat.Number)).ToList();
        if (missing.Count > 0)
            throw new NotFoundException($"На мероприятии нет мест с номерами: {string.Join(", ", missing)}.");

        // Конструктор брони проверяет, что места свободны, и резервирует их.
        // Если параллельный запрос успел занять то же место между чтением и сохранением,
        // SaveChanges упадёт с DbUpdateConcurrencyException (см. EventSeat.Version) → 409.
        var booking = new Booking(request.UserId, @event, seats, Now);
        db.Bookings.Add(booking);
        await db.SaveChangesAsync(ct);

        return ToResponse(booking);
    }

    public async Task<BookingResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var booking = await LoadAsync(id, ct);
        return ToResponse(booking);
    }

    public async Task<IReadOnlyList<BookingResponse>> GetByUserAsync(Guid userId, CancellationToken ct = default)
    {
        if (!await db.Users.AnyAsync(u => u.Id == userId, ct))
            throw NotFoundException.For("Пользователь", userId);

        var bookings = await WithDetails(db.Bookings.AsNoTracking())
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(ct);

        return bookings.Select(ToResponse).ToList();
    }

    public async Task<BookingResponse> PayAsync(Guid id, CancellationToken ct = default)
    {
        var booking = await LoadAsync(id, ct);

        // Оплата-заглушка: считаем, что деньги списались успешно
        booking.Confirm(Now);
        await db.SaveChangesAsync(ct);

        return ToResponse(booking);
    }

    public async Task<BookingResponse> CancelAsync(Guid id, CancellationToken ct = default)
    {
        var booking = await LoadAsync(id, ct);

        booking.Cancel();
        await db.SaveChangesAsync(ct);

        return ToResponse(booking);
    }

    public async Task<int> ExpireOverdueAsync(CancellationToken ct = default)
    {
        var now = Now;

        var overdue = await db.Bookings
            .Include(b => b.Seats)
            .Where(b => b.Status == BookingStatus.Pending && b.ExpiresAt <= now)
            .ToListAsync(ct);

        foreach (var booking in overdue)
            booking.Expire(now);

        await db.SaveChangesAsync(ct);
        return overdue.Count;
    }

    private async Task<Booking> LoadAsync(Guid id, CancellationToken ct) =>
        await WithDetails(db.Bookings).FirstOrDefaultAsync(b => b.Id == id, ct)
        ?? throw NotFoundException.For("Бронь", id);

    private static IQueryable<Booking> WithDetails(IQueryable<Booking> query) =>
        query
            .Include(b => b.Event)
            .Include(b => b.Seats).ThenInclude(s => s.Seat)
            .Include(b => b.Tickets);

    private static BookingResponse ToResponse(Booking booking)
    {
        var seatNumberById = booking.Seats.ToDictionary(s => s.Id, s => s.Seat.Number);

        return new BookingResponse(
            booking.Id,
            booking.UserId,
            booking.EventId,
            booking.Event.Title,
            booking.Status,
            booking.TotalPrice,
            booking.CreatedAt,
            booking.ExpiresAt,
            booking.Seats.Select(s => s.Seat.Number).Order().ToList(),
            booking.Tickets
                .Select(t => new TicketResponse(t.Id, t.Code, seatNumberById.GetValueOrDefault(t.EventSeatId), t.IssuedAt))
                .OrderBy(t => t.SeatNumber)
                .ToList());
    }
}
