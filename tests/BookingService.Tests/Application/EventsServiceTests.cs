using BookingService.Application.Bookings;
using BookingService.Application.Common;
using BookingService.Application.Events;
using BookingService.Application.Users;
using BookingService.Application.Venues;
using BookingService.Domain.Exceptions;

namespace BookingService.Tests.Application;

public class EventsServiceTests : ServiceTestBase
{
    [Fact]
    public async Task Create_generates_seat_for_every_venue_seat()
    {
        var (_, eventId) = await SeedAsync(seats: 7);

        var @event = await Events.GetByIdAsync(eventId);
        var seats = await Events.GetSeatsAsync(eventId);

        Assert.Equal(7, @event.TotalSeats);
        Assert.Equal(7, @event.AvailableSeats);
        Assert.Equal(Enumerable.Range(1, 7), seats.Select(s => s.Number));
    }

    [Fact]
    public async Task Create_fails_for_past_date()
    {
        var venue = await Venues.CreateAsync(new CreateVenueRequest("Зал", "Адрес", 3));

        await Assert.ThrowsAsync<DomainException>(() => Events.CreateAsync(
            new CreateEventRequest("Прошлое", null, Time.GetUtcNow().AddHours(-1), 100m, venue.Id)));
    }

    [Fact]
    public async Task Create_fails_for_unknown_venue()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => Events.CreateAsync(
            new CreateEventRequest("Концерт", null, Time.GetUtcNow().AddDays(1), 100m, Guid.NewGuid())));
    }

    [Fact]
    public async Task AvailableSeats_decreases_after_booking()
    {
        var (userId, eventId) = await SeedAsync(seats: 5);

        await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1, 2]));

        Assert.Equal(3, (await Events.GetByIdAsync(eventId)).AvailableSeats);
    }

    [Fact]
    public async Task Delete_removes_event_without_bookings()
    {
        var (_, eventId) = await SeedAsync();

        await Events.DeleteAsync(eventId);

        await Assert.ThrowsAsync<NotFoundException>(() => Events.GetByIdAsync(eventId));
    }

    [Fact]
    public async Task Delete_fails_when_event_has_bookings()
    {
        var (userId, eventId) = await SeedAsync();
        await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1]));

        await Assert.ThrowsAsync<ConflictException>(() => Events.DeleteAsync(eventId));
    }

    [Fact]
    public async Task Users_email_must_be_unique_case_insensitive()
    {
        await Users.CreateAsync(new CreateUserRequest("Степан", "Stepan@Test.local"));

        await Assert.ThrowsAsync<ConflictException>(() =>
            Users.CreateAsync(new CreateUserRequest("Другой", "stepan@test.local")));
    }
}
