namespace BookingService.Domain.Entities;

/// <summary>
/// Гость, который бронирует места.
/// </summary>
public class User
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;

    public ICollection<Booking> Bookings { get; private set; } = new List<Booking>();

    private User() { } // для EF Core

    public User(string name, string email)
    {
        Name = name;
        Email = email;
    }
}
