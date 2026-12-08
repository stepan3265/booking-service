using System.ComponentModel.DataAnnotations;

namespace BookingService.Application.Users;

/// <summary>Данные для создания гостя.</summary>
/// <param name="Name">Имя гостя, до 200 символов.</param>
/// <param name="Email">Email гостя, уникальный. Регистр не важен.</param>
public record CreateUserRequest(
    [Required, MaxLength(200)] string Name,
    [Required, EmailAddress, MaxLength(320)] string Email);

/// <summary>Гость.</summary>
/// <param name="Id">Id гостя — передаётся при бронировании.</param>
/// <param name="Name">Имя.</param>
/// <param name="Email">Email в нижнем регистре.</param>
public record UserResponse(Guid Id, string Name, string Email);
