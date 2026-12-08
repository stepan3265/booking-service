using BookingService.Application.Bookings;
using BookingService.Application.Common;
using BookingService.Domain.Entities;
using BookingService.Domain.Enums;
using BookingService.Domain.Exceptions;

namespace BookingService.Tests.Application;

public class BookingsServiceTests : ServiceTestBase
{
    [Fact]
    public async Task Create_reserves_requested_seats()
    {
        var (userId, eventId) = await SeedAsync(price: 700m);

        var booking = await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [2, 4]));

        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.Equal([2, 4], booking.SeatNumbers);
        Assert.Equal(1400m, booking.TotalPrice);

        var seats = await Events.GetSeatsAsync(eventId);
        Assert.Equal(SeatStatus.Reserved, seats.Single(s => s.Number == 2).Status);
        Assert.Equal(SeatStatus.Available, seats.Single(s => s.Number == 3).Status);
    }

    [Fact]
    public async Task Create_fails_when_seat_is_taken()
    {
        var (userId, eventId) = await SeedAsync();
        await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1]));

        var ex = await Assert.ThrowsAsync<SeatNotAvailableException>(() =>
            Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1, 2])));

        Assert.Equal(1, ex.SeatNumber);
    }

    [Fact]
    public async Task Create_fails_for_unknown_seat_number()
    {
        var (userId, eventId) = await SeedAsync(seats: 3);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [3, 4])));
    }

    [Fact]
    public async Task Create_fails_for_duplicate_seat_numbers()
    {
        var (userId, eventId) = await SeedAsync();

        await Assert.ThrowsAsync<DomainException>(() =>
            Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1, 1])));
    }

    [Fact]
    public async Task Create_fails_for_unknown_user_or_event()
    {
        var (userId, eventId) = await SeedAsync();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            Bookings.CreateAsync(new CreateBookingRequest(Guid.NewGuid(), eventId, [1])));
        await Assert.ThrowsAsync<NotFoundException>(() =>
            Bookings.CreateAsync(new CreateBookingRequest(userId, Guid.NewGuid(), [1])));
    }

    [Fact]
    public async Task Pay_confirms_booking_and_issues_tickets()
    {
        var (userId, eventId) = await SeedAsync();
        var created = await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1, 2]));

        var paid = await Bookings.PayAsync(created.Id);

        Assert.Equal(BookingStatus.Confirmed, paid.Status);
        Assert.Equal([1, 2], paid.Tickets.Select(t => t.SeatNumber));
        Assert.All(paid.Tickets, t => Assert.False(string.IsNullOrEmpty(t.Code)));

        var seats = await Events.GetSeatsAsync(eventId);
        Assert.Equal(SeatStatus.Sold, seats.Single(s => s.Number == 1).Status);
    }

    [Fact]
    public async Task Pay_fails_after_hold_expired()
    {
        var (userId, eventId) = await SeedAsync();
        var created = await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1]));

        Time.Advance(Booking.HoldDuration);

        await Assert.ThrowsAsync<DomainException>(() => Bookings.PayAsync(created.Id));
    }

    [Fact]
    public async Task Cancel_releases_seats_for_other_guests()
    {
        var (userId, eventId) = await SeedAsync();
        var created = await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1]));

        var cancelled = await Bookings.CancelAsync(created.Id);
        var again = await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1]));

        Assert.Equal(BookingStatus.Cancelled, cancelled.Status);
        Assert.Equal(BookingStatus.Pending, again.Status);
    }

    [Fact]
    public async Task ExpireOverdue_expires_only_bookings_past_hold_duration()
    {
        var (userId, eventId) = await SeedAsync();
        var old = await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1]));
        Time.Advance(TimeSpan.FromMinutes(10));
        var fresh = await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [2]));
        Time.Advance(TimeSpan.FromMinutes(6)); // старой 16 минут, новой 6

        var expired = await Bookings.ExpireOverdueAsync();

        Assert.Equal(1, expired);
        Assert.Equal(BookingStatus.Expired, (await Bookings.GetByIdAsync(old.Id)).Status);
        Assert.Equal(BookingStatus.Pending, (await Bookings.GetByIdAsync(fresh.Id)).Status);

        var seats = await Events.GetSeatsAsync(eventId);
        Assert.Equal(SeatStatus.Available, seats.Single(s => s.Number == 1).Status);
        Assert.Equal(SeatStatus.Reserved, seats.Single(s => s.Number == 2).Status);
    }

    [Fact]
    public async Task ExpireOverdue_does_not_touch_paid_bookings()
    {
        var (userId, eventId) = await SeedAsync();
        var created = await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1]));
        await Bookings.PayAsync(created.Id);

        Time.Advance(TimeSpan.FromHours(1));
        var expired = await Bookings.ExpireOverdueAsync();

        Assert.Equal(0, expired);
        Assert.Equal(BookingStatus.Confirmed, (await Bookings.GetByIdAsync(created.Id)).Status);
    }

    [Fact]
    public async Task GetByUser_returns_newest_first()
    {
        var (userId, eventId) = await SeedAsync();
        var first = await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [1]));
        Time.Advance(TimeSpan.FromMinutes(1));
        var second = await Bookings.CreateAsync(new CreateBookingRequest(userId, eventId, [2]));

        var list = await Bookings.GetByUserAsync(userId);

        Assert.Equal([second.Id, first.Id], list.Select(b => b.Id));
    }
}
