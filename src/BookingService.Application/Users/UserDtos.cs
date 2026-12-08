using System.ComponentModel.DataAnnotations;

namespace BookingService.Application.Users;

public record CreateUserRequest(
    [Required, MaxLength(200)] string Name,
    [Required, EmailAddress, MaxLength(320)] string Email);

public record UserResponse(Guid Id, string Name, string Email);
