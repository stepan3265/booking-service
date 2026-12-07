using BookingService.Domain.Enums;
using BookingService.Domain.Exceptions;

namespace BookingService.Domain.Entities;

/// <summary>
/// Бронь гостя на одно или несколько мест мероприятия.
/// </summary>
public class Booking
{
    /// <summary>Сколько бронь живёт без оплаты.</summary>
    public static readonly TimeSpan HoldDuration = TimeSpan.FromMinutes(15);

    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    public Guid EventId { get; private set; }
    public Event Event { get; private set; } = null!;

    public BookingStatus Status { get; private set; } = BookingStatus.Pending;
    public decimal TotalPrice { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }

    public ICollection<EventSeat> Seats { get; private set; } = new List<EventSeat>();
    public ICollection<Ticket> Tickets { get; private set; } = new List<Ticket>();

    private Booking() { } // для EF Core

    /// <summary>
    /// Создаёт бронь и сразу резервирует выбранные места.
    /// </summary>
    public Booking(Guid userId, Event @event, IReadOnlyCollection<EventSeat> seats, DateTime now)
    {
        if (seats.Count == 0)
            throw new DomainException("Нужно выбрать хотя бы одно место.");

        if (seats.Any(s => s.EventId != @event.Id))
            throw new DomainException("Все места должны относиться к этому мероприятию.");

        if (@event.StartsAt <= now)
            throw new DomainException("Мероприятие уже началось.");

        UserId = userId;
        EventId = @event.Id;
        Event = @event;
        CreatedAt = now;
        ExpiresAt = now + HoldDuration;
        TotalPrice = @event.Price * seats.Count;

        foreach (var seat in seats)
        {
            seat.Reserve(Id);
            Seats.Add(seat);
        }
    }

    /// <summary>Оплата прошла: места продаются, выдаются билеты.</summary>
    public void Confirm(DateTime now)
    {
        if (Status != BookingStatus.Pending)
            throw new DomainException("Оплатить можно только ожидающую бронь.");

        if (now >= ExpiresAt)
            throw new DomainException("Время на оплату брони истекло.");

        Status = BookingStatus.Confirmed;

        foreach (var seat in Seats)
        {
            seat.MarkSold();
            Tickets.Add(new Ticket(Id, seat.Id, now));
        }
    }

    /// <summary>Гость сам отменил бронь до оплаты.</summary>
    public void Cancel()
    {
        if (Status != BookingStatus.Pending)
            throw new DomainException("Отменить можно только ожидающую бронь.");

        Status = BookingStatus.Cancelled;
        ReleaseSeats();
    }

    /// <summary>Бронь не оплатили вовремя — места освобождаются.</summary>
    public void Expire(DateTime now)
    {
        if (Status != BookingStatus.Pending || now < ExpiresAt)
            return;

        Status = BookingStatus.Expired;
        ReleaseSeats();
    }

    private void ReleaseSeats()
    {
        foreach (var seat in Seats)
            seat.Release();
    }
}
