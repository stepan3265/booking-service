using System.ComponentModel.DataAnnotations;
using BookingService.Domain.Enums;

namespace BookingService.Application.Bookings;

public record CreateBookingRequest(
    Guid UserId,
    Guid EventId,
    [Required, MinLength(1)] int[] SeatNumbers);

public record BookingResponse(
    Guid Id,
    Guid UserId,
    Guid EventId,
    string EventTitle,
    BookingStatus Status,
    decimal TotalPrice,
    DateTime CreatedAt,
    DateTime ExpiresAt,
    IReadOnlyList<int> SeatNumbers,
    IReadOnlyList<TicketResponse> Tickets);

public record TicketResponse(Guid Id, string Code, int SeatNumber, DateTime IssuedAt);
