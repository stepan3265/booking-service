namespace BookingService.Application.Common;

/// <summary>Запрошенный объект не найден → HTTP 404.</summary>
public class NotFoundException(string message) : Exception(message)
{
    public static NotFoundException For(string entity, object id) =>
        new($"{entity} с id '{id}' не найден(о).");
}
