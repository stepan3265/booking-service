using System.ComponentModel.DataAnnotations;
using BookingService.Domain.Enums;

namespace BookingService.Application.Events;

public record CreateEventRequest(
    [Required, MaxLength(200)] string Title,
    [MaxLength(2000)] string? Description,
    DateTimeOffset StartsAt,
    [Range(0, 1_000_000)] decimal Price,
    Guid VenueId);

public record EventResponse(
    Guid Id,
    string Title,
    string? Description,
    DateTime StartsAt,
    decimal Price,
    Guid VenueId,
    string VenueName,
    int TotalSeats,
    int AvailableSeats);

public record EventSeatResponse(Guid Id, int Number, SeatStatus Status);
