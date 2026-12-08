using BookingService.Application.Common;
using BookingService.Domain.Entities;
using BookingService.Domain.Enums;
using BookingService.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Application.Events;

public interface IEventsService
{
    Task<EventResponse> CreateAsync(CreateEventRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<EventResponse>> GetAllAsync(CancellationToken ct = default);
    Task<EventResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<EventSeatResponse>> GetSeatsAsync(Guid id, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public class EventsService(IAppDbContext db, TimeProvider time) : IEventsService
{
    public async Task<EventResponse> CreateAsync(CreateEventRequest request, CancellationToken ct = default)
    {
        var venue = await db.Venues
            .Include(v => v.Seats)
            .FirstOrDefaultAsync(v => v.Id == request.VenueId, ct)
            ?? throw NotFoundException.For("Площадка", request.VenueId);

        var startsAt = request.StartsAt.UtcDateTime;
        if (startsAt <= time.GetUtcNow().UtcDateTime)
            throw new DomainException("Дата мероприятия должна быть в будущем.");

        // Для каждого места площадки создаётся свободное EventSeat
        var @event = new Event(request.Title.Trim(), request.Description?.Trim(), startsAt, request.Price, venue);
        db.Events.Add(@event);
        await db.SaveChangesAsync(ct);

        return await GetByIdAsync(@event.Id, ct);
    }

    public async Task<IReadOnlyList<EventResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return await ProjectToResponse(db.Events.OrderBy(e => e.StartsAt)).ToListAsync(ct);
    }

    public async Task<EventResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await ProjectToResponse(db.Events.Where(e => e.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw NotFoundException.For("Мероприятие", id);
    }

    public async Task<IReadOnlyList<EventSeatResponse>> GetSeatsAsync(Guid id, CancellationToken ct = default)
    {
        if (!await db.Events.AnyAsync(e => e.Id == id, ct))
            throw NotFoundException.For("Мероприятие", id);

        return await db.EventSeats
            .Where(s => s.EventId == id)
            .OrderBy(s => s.Seat.Number)
            .Select(s => new EventSeatResponse(s.Id, s.Seat.Number, s.Status))
            .ToListAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var @event = await db.Events.FirstOrDefaultAsync(e => e.Id == id, ct)
            ?? throw NotFoundException.For("Мероприятие", id);

        if (await db.Bookings.AnyAsync(b => b.EventId == id, ct))
            throw new ConflictException("Нельзя удалить мероприятие, на которое уже есть брони.");

        db.Events.Remove(@event); // места мероприятия удалятся каскадно
        await db.SaveChangesAsync(ct);
    }

    // Проекция прямо в SQL: считаем места в базе, а не тянем их все в память
    private static IQueryable<EventResponse> ProjectToResponse(IQueryable<Event> query) =>
        query.Select(e => new EventResponse(
            e.Id,
            e.Title,
            e.Description,
            e.StartsAt,
            e.Price,
            e.VenueId,
            e.Venue.Name,
            e.Seats.Count,
            e.Seats.Count(s => s.Status == SeatStatus.Available)));
}
