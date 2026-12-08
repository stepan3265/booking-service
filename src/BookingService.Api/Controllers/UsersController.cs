using BookingService.Application.Users;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.Api.Controllers;

/// <summary>
/// Гости — люди, которые бронируют места. Пока без регистрации и пароля:
/// гость создаётся одним запросом, дальше его id передаётся в бронь.
/// </summary>
[ApiController]
[Route("api/users")]
[Produces("application/json")]
public class UsersController(IUsersService users) : ControllerBase
{
    /// <summary>Создать гостя.</summary>
    /// <remarks>
    /// Регистрирует нового гостя по имени и email. Email приводится к нижнему регистру
    /// и должен быть уникальным. Возвращает созданного гостя с его id —
    /// этот id нужен для бронирования.
    ///
    /// Пример запроса:
    ///
    ///     { "name": "Степан", "email": "stepan@test.local" }
    /// </remarks>
    /// <response code="201">Гость создан. В заголовке Location — адрес для его получения.</response>
    /// <response code="400">Не заполнено имя или неверный формат email.</response>
    /// <response code="409">Гость с таким email уже существует.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> Create(CreateUserRequest request, CancellationToken ct)
    {
        var user = await users.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    /// <summary>Получить гостя по id.</summary>
    /// <remarks>Возвращает имя и email гостя.</remarks>
    /// <param name="id">Id гостя.</param>
    /// <response code="200">Гость найден.</response>
    /// <response code="404">Гостя с таким id нет.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> GetById(Guid id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct);
}
