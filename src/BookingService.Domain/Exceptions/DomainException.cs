namespace BookingService.Domain.Exceptions;

/// <summary>
/// Нарушение бизнес-правила (например, попытка забронировать занятое место).
/// </summary>
public class DomainException(string message) : Exception(message);
