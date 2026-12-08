using System.ComponentModel.DataAnnotations;
using BookingService.Domain.Enums;

namespace BookingService.Application.Bookings;

/// <summary>Данные для бронирования.</summary>
/// <param name="UserId">Id гостя, который бронирует.</param>
/// <param name="EventId">Id мероприятия.</param>
/// <param name="SeatNumbers">Номера мест, например [1, 2]. Без повторов.</param>
public record CreateBookingRequest(
    Guid UserId,
    Guid EventId,
    [Required, MinLength(1)] int[] SeatNumbers);

/// <summary>Бронь.</summary>
/// <param name="Id">Id брони — нужен для оплаты и отмены.</param>
/// <param name="UserId">Id гостя.</param>
/// <param name="EventId">Id мероприятия.</param>
/// <param name="EventTitle">Название мероприятия.</param>
/// <param name="Status">Pending — ждёт оплаты, Confirmed — оплачена, Cancelled — отменена, Expired — не оплачена вовремя.</param>
/// <param name="TotalPrice">Сумма к оплате.</param>
/// <param name="CreatedAt">Когда создана (UTC).</param>
/// <param name="ExpiresAt">До какого времени нужно оплатить (UTC).</param>
/// <param name="SeatNumbers">Номера мест в брони.</param>
/// <param name="Tickets">Билеты — появляются после оплаты.</param>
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

/// <summary>Билет на одно место.</summary>
/// <param name="Id">Id билета.</param>
/// <param name="Code">Код билета для прохода (позже станет QR-кодом).</param>
/// <param name="SeatNumber">Номер места.</param>
/// <param name="IssuedAt">Когда выдан (UTC).</param>
public record TicketResponse(Guid Id, string Code, int SeatNumber, DateTime IssuedAt);
