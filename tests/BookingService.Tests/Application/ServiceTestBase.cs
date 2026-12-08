using BookingService.Application.Bookings;
using BookingService.Application.Events;
using BookingService.Application.Users;
using BookingService.Application.Venues;
using BookingService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Tests.Application;

/// <summary>
/// Поднимает сервисы поверх EF Core InMemory: у каждого теста своя пустая база.
/// </summary>
public abstract class ServiceTestBase : IDisposable
{
    protected readonly AppDbContext Db;
    protected readonly TestTimeProvider Time = new(new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero));

    protected readonly UsersService Users;
    protected readonly VenuesService Venues;
    protected readonly EventsService Events;
    protected readonly BookingsService Bookings;

    protected ServiceTestBase()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        Db = new AppDbContext(options);
        Users = new UsersService(Db);
        Venues = new VenuesService(Db);
        Events = new EventsService(Db, Time);
        Bookings = new BookingsService(Db, Time);
    }

    /// <summary>Гость + площадка на <paramref name="seats"/> мест + мероприятие через 10 дней.</summary>
    protected async Task<(Guid UserId, Guid EventId)> SeedAsync(int seats = 5, decimal price = 1000m)
    {
        var user = await Users.CreateAsync(new CreateUserRequest("Гость", $"{Guid.NewGuid():N}@test.local"));
        var venue = await Venues.CreateAsync(new CreateVenueRequest("Зал", "Адрес", seats));
        var @event = await Events.CreateAsync(
            new CreateEventRequest("Концерт", null, Time.GetUtcNow().AddDays(10), price, venue.Id));

        return (user.Id, @event.Id);
    }

    public void Dispose() => Db.Dispose();
}
