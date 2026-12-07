namespace BookingService.Domain.Entities;

/// <summary>
/// Билет на одно место. Выдаётся после оплаты брони.
/// </summary>
public class Ticket
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid BookingId { get; private set; }
    public Guid EventSeatId { get; private set; }

    /// <summary>Код билета, который потом можно превратить в QR.</summary>
    public string Code { get; private set; } = null!;

    public DateTime IssuedAt { get; private set; }

    private Ticket() { } // для EF Core

    public Ticket(Guid bookingId, Guid eventSeatId, DateTime issuedAt)
    {
        BookingId = bookingId;
        EventSeatId = eventSeatId;
        IssuedAt = issuedAt;
        Code = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
    }
}
