using BookingService.Application.Common;
using BookingService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Application.Users;

public interface IUsersService
{
    Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<UserResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
}

public class UsersService(IAppDbContext db) : IUsersService
{
    public async Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await db.Users.AnyAsync(u => u.Email == email, ct))
            throw new ConflictException($"Пользователь с email '{email}' уже существует.");

        var user = new User(request.Name.Trim(), email);
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        return ToResponse(user);
    }

    public async Task<UserResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw NotFoundException.For("Пользователь", id);

        return ToResponse(user);
    }

    private static UserResponse ToResponse(User user) => new(user.Id, user.Name, user.Email);
}
