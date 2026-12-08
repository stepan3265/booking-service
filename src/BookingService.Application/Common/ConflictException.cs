namespace BookingService.Application.Common;

/// <summary>Конфликт с текущим состоянием данных → HTTP 409.</summary>
public class ConflictException(string message) : Exception(message);
