using System.ComponentModel.DataAnnotations;
using BookingService.Domain.Enums;

namespace BookingService.Application.Events;

/// <summary>Данные для создания мероприятия.</summary>
/// <param name="Title">Название мероприятия.</param>
/// <param name="Description">Описание (необязательно).</param>
/// <param name="StartsAt">Дата и время начала с часовым поясом, например 2027-03-01T19:00:00+03:00. Должна быть в будущем.</param>
/// <param name="Price">Цена одного места.</param>
/// <param name="VenueId">Id площадки, на которой проходит мероприятие.</param>
public record CreateEventRequest(
    [Required, MaxLength(200)] string Title,
    [MaxLength(2000)] string? Description,
    DateTimeOffset StartsAt,
    [Range(0, 1_000_000)] decimal Price,
    Guid VenueId);

/// <summary>Мероприятие.</summary>
/// <param name="Id">Id мероприятия — нужен для бронирования.</param>
/// <param name="Title">Название.</param>
/// <param name="Description">Описание.</param>
/// <param name="StartsAt">Дата и время начала в UTC.</param>
/// <param name="Price">Цена одного места.</param>
/// <param name="VenueId">Id площадки.</param>
/// <param name="VenueName">Название площадки.</param>
/// <param name="TotalSeats">Всего мест.</param>
/// <param name="AvailableSeats">Сколько мест ещё свободно.</param>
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

/// <summary>Место на мероприятии.</summary>
/// <param name="Id">Id места мероприятия.</param>
/// <param name="Number">Номер места — его передают в seatNumbers при бронировании.</param>
/// <param name="Status">Available — свободно, Reserved — в неоплаченной брони, Sold — продано.</param>
public record EventSeatResponse(Guid Id, int Number, SeatStatus Status);
