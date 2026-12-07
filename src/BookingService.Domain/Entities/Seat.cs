namespace BookingService.Domain.Entities;

/// <summary>
/// Физическое место на площадке. Существует всегда, независимо от мероприятий.
/// </summary>
public class Seat
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid VenueId { get; private set; }
    public int Number { get; private set; }

    private Seat() { } // для EF Core

    public Seat(Guid venueId, int number)
    {
        VenueId = venueId;
        Number = number;
    }
}
