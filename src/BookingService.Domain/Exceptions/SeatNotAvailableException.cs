namespace BookingService.Domain.Exceptions;

/// <summary>
/// Место уже забронировано или продано. Отдельный тип, чтобы API отвечал 409 Conflict, а не 400.
/// </summary>
public class SeatNotAvailableException(int seatNumber)
    : DomainException($"Место {seatNumber} уже занято.")
{
    public int SeatNumber { get; } = seatNumber;
}
