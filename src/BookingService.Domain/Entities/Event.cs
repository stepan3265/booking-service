using BookingService.Domain.Exceptions;

namespace BookingService.Domain.Entities;

/// <summary>
/// Мероприятие на площадке в конкретное время.
/// </summary>
public class Event
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public DateTime StartsAt { get; private set; }
    public decimal Price { get; private set; }

    public Guid VenueId { get; private set; }
    public Venue Venue { get; private set; } = null!;

    public ICollection<EventSeat> Seats { get; private set; } = new List<EventSeat>();

    private Event() { } // для EF Core

    /// <summary>
    /// Создаёт мероприятие и для каждого места площадки заводит свободное EventSeat.
    /// </summary>
    public Event(string title, string? description, DateTime startsAt, decimal price, Venue venue)
    {
        if (price < 0)
            throw new DomainException("Цена не может быть отрицательной.");

        Title = title;
        Description = description;
        StartsAt = startsAt;
        Price = price;
        VenueId = venue.Id;
        Venue = venue;

        foreach (var seat in venue.Seats)
            Seats.Add(new EventSeat(Id, seat));
    }
}
