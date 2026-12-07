using BookingService.Domain.Exceptions;

namespace BookingService.Domain.Entities;

/// <summary>
/// Площадка, на которой проходят мероприятия.
/// </summary>
public class Venue
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = null!;
    public string Address { get; private set; } = null!;

    public ICollection<Seat> Seats { get; private set; } = new List<Seat>();

    private Venue() { } // для EF Core

    /// <summary>
    /// Создаёт площадку и сразу генерирует места с номерами от 1 до <paramref name="seatCount"/>.
    /// </summary>
    public Venue(string name, string address, int seatCount)
    {
        if (seatCount <= 0)
            throw new DomainException("На площадке должно быть хотя бы одно место.");

        Name = name;
        Address = address;

        for (var number = 1; number <= seatCount; number++)
            Seats.Add(new Seat(Id, number));
    }
}
