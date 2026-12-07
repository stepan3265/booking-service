using BookingService.Domain.Enums;
using BookingService.Domain.Exceptions;

namespace BookingService.Domain.Entities;

/// <summary>
/// Место на конкретном мероприятии. Здесь хранится статус: свободно, в брони или продано.
/// </summary>
public class EventSeat
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid EventId { get; private set; }

    public Guid SeatId { get; private set; }
    public Seat Seat { get; private set; } = null!;

    public SeatStatus Status { get; private set; } = SeatStatus.Available;

    /// <summary>Бронь, которая держит или купила это место.</summary>
    public Guid? BookingId { get; private set; }

    /// <summary>
    /// Версия строки для оптимистичной блокировки: если два запроса одновременно
    /// попытаются занять место, второй получит ошибку конкурентного доступа.
    /// </summary>
    public uint Version { get; private set; }

    private EventSeat() { } // для EF Core

    public EventSeat(Guid eventId, Seat seat)
    {
        EventId = eventId;
        SeatId = seat.Id;
        Seat = seat;
    }

    public void Reserve(Guid bookingId)
    {
        if (Status != SeatStatus.Available)
            throw new DomainException($"Место {Seat?.Number} уже занято.");

        Status = SeatStatus.Reserved;
        BookingId = bookingId;
    }

    public void MarkSold()
    {
        if (Status != SeatStatus.Reserved)
            throw new DomainException("Продать можно только забронированное место.");

        Status = SeatStatus.Sold;
    }

    public void Release()
    {
        Status = SeatStatus.Available;
        BookingId = null;
    }
}
