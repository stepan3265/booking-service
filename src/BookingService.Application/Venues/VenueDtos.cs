using System.ComponentModel.DataAnnotations;

namespace BookingService.Application.Venues;

/// <summary>Данные для создания площадки.</summary>
/// <param name="Name">Название площадки.</param>
/// <param name="Address">Адрес.</param>
/// <param name="SeatCount">Сколько мест в зале (1–10000). Места получат номера от 1 до SeatCount.</param>
public record CreateVenueRequest(
    [Required, MaxLength(200)] string Name,
    [Required, MaxLength(500)] string Address,
    [Range(1, 10_000)] int SeatCount);

/// <summary>Площадка.</summary>
/// <param name="Id">Id площадки — нужен для создания мероприятия.</param>
/// <param name="Name">Название.</param>
/// <param name="Address">Адрес.</param>
/// <param name="SeatCount">Количество мест.</param>
public record VenueResponse(Guid Id, string Name, string Address, int SeatCount);
