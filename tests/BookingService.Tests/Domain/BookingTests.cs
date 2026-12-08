using BookingService.Domain.Entities;
using BookingService.Domain.Enums;
using BookingService.Domain.Exceptions;

namespace BookingService.Tests.Domain;

public class BookingTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    private static Event CreateEvent(int seatCount = 5, decimal price = 1000m)
    {
        var venue = new Venue("Тестовый зал", "ул. Тестовая, 1", seatCount);
        return new Event("Концерт", null, Now.AddDays(10), price, venue);
    }

    private static Booking Book(Event @event, params int[] seatNumbers)
    {
        var seats = @event.Seats.Where(s => seatNumbers.Contains(s.Seat.Number)).ToList();
        return new Booking(Guid.NewGuid(), @event, seats, Now);
    }

    [Fact]
    public void New_event_creates_available_seat_for_every_venue_seat()
    {
        var @event = CreateEvent(seatCount: 5);

        Assert.Equal(5, @event.Seats.Count);
        Assert.All(@event.Seats, s => Assert.Equal(SeatStatus.Available, s.Status));
    }

    [Fact]
    public void New_booking_reserves_seats_and_calculates_price()
    {
        var @event = CreateEvent(price: 1500m);

        var booking = Book(@event, 1, 2);

        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.Equal(3000m, booking.TotalPrice);
        Assert.Equal(Now + Booking.HoldDuration, booking.ExpiresAt);
        Assert.All(booking.Seats, s =>
        {
            Assert.Equal(SeatStatus.Reserved, s.Status);
            Assert.Equal(booking.Id, s.BookingId);
        });
    }

    [Fact]
    public void Cannot_book_seat_that_is_already_reserved()
    {
        var @event = CreateEvent();
        Book(@event, 1);

        var ex = Assert.Throws<SeatNotAvailableException>(() => Book(@event, 1, 2));
        Assert.Equal(1, ex.SeatNumber);
    }

    [Fact]
    public void Cannot_book_without_seats()
    {
        var @event = CreateEvent();

        Assert.Throws<DomainException>(() => new Booking(Guid.NewGuid(), @event, [], Now));
    }

    [Fact]
    public void Cannot_book_seats_from_another_event()
    {
        var @event = CreateEvent();
        var otherEvent = CreateEvent();

        Assert.Throws<DomainException>(() =>
            new Booking(Guid.NewGuid(), @event, [otherEvent.Seats.First()], Now));
    }

    [Fact]
    public void Confirm_sells_seats_and_issues_ticket_per_seat()
    {
        var booking = Book(CreateEvent(), 1, 2);

        booking.Confirm(Now.AddMinutes(5));

        Assert.Equal(BookingStatus.Confirmed, booking.Status);
        Assert.All(booking.Seats, s => Assert.Equal(SeatStatus.Sold, s.Status));
        Assert.Equal(2, booking.Tickets.Count);
    }

    [Fact]
    public void Cannot_confirm_after_hold_expired()
    {
        var booking = Book(CreateEvent(), 1);

        Assert.Throws<DomainException>(() => booking.Confirm(Now + Booking.HoldDuration));
    }

    [Fact]
    public void Cancel_releases_seats()
    {
        var @event = CreateEvent();
        var booking = Book(@event, 1);

        booking.Cancel();

        Assert.Equal(BookingStatus.Cancelled, booking.Status);
        Assert.All(@event.Seats, s => Assert.Equal(SeatStatus.Available, s.Status));
    }

    [Fact]
    public void Cannot_cancel_confirmed_booking()
    {
        var booking = Book(CreateEvent(), 1);
        booking.Confirm(Now);

        Assert.Throws<DomainException>(() => booking.Cancel());
    }

    [Fact]
    public void Expire_releases_seats_only_after_hold_duration()
    {
        var @event = CreateEvent();
        var booking = Book(@event, 1);

        booking.Expire(Now.AddMinutes(10));
        Assert.Equal(BookingStatus.Pending, booking.Status);

        booking.Expire(Now + Booking.HoldDuration);
        Assert.Equal(BookingStatus.Expired, booking.Status);
        Assert.All(@event.Seats, s => Assert.Equal(SeatStatus.Available, s.Status));
    }

    [Fact]
    public void Released_seat_can_be_booked_again()
    {
        var @event = CreateEvent();
        Book(@event, 1).Cancel();

        var second = Book(@event, 1);

        Assert.Equal(BookingStatus.Pending, second.Status);
    }
}
