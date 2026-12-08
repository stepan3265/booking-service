using BookingService.Application.Bookings;
using BookingService.Application.Events;
using BookingService.Application.Users;
using BookingService.Application.Venues;
using Microsoft.Extensions.DependencyInjection;

namespace BookingService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Текущее время берём через TimeProvider, чтобы в тестах можно было его подменить
        services.AddSingleton(TimeProvider.System);

        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IVenuesService, VenuesService>();
        services.AddScoped<IEventsService, EventsService>();
        services.AddScoped<IBookingsService, BookingsService>();

        return services;
    }
}
