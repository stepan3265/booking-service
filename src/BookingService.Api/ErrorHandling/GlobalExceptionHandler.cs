using BookingService.Application.Common;
using BookingService.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Api.ErrorHandling;

/// <summary>
/// Превращает исключения в HTTP-ответы формата ProblemDetails,
/// чтобы контроллерам не нужен был try/catch.
/// </summary>
public class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title, detail) = exception switch
        {
            NotFoundException e => (StatusCodes.Status404NotFound, "Не найдено", e.Message),
            ConflictException e => (StatusCodes.Status409Conflict, "Конфликт", e.Message),
            SeatNotAvailableException e => (StatusCodes.Status409Conflict, "Место занято", e.Message),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Конфликт",
                "Данные изменились параллельно (например, место только что забронировали). Обновите и повторите."),
            DomainException e => (StatusCodes.Status400BadRequest, "Нарушено бизнес-правило", e.Message),
            _ => (StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера", null)
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Необработанное исключение");

        context.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = new ProblemDetails { Status = status, Title = title, Detail = detail }
        });
    }
}
