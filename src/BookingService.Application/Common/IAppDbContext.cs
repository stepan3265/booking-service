using BookingService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Application.Common;

/// <summary>
/// Доступ к данным для сервисов. Реализуется AppDbContext в Infrastructure,
/// поэтому Application не знает, что под капотом PostgreSQL.
/// </summary>
public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<Venue> Venues { get; }
    DbSet<Seat> Seats { get; }
    DbSet<Event> Events { get; }
    DbSet<EventSeat> EventSeats { get; }
    DbSet<Booking> Bookings { get; }
    DbSet<Ticket> Tickets { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
