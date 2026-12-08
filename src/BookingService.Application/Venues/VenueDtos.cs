using System.ComponentModel.DataAnnotations;

namespace BookingService.Application.Venues;

public record CreateVenueRequest(
    [Required, MaxLength(200)] string Name,
    [Required, MaxLength(500)] string Address,
    [Range(1, 10_000)] int SeatCount);

public record VenueResponse(Guid Id, string Name, string Address, int SeatCount);
