using BookingService.Application.Common;
using BookingService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Application.Venues;

public interface IVenuesService
{
    Task<VenueResponse> CreateAsync(CreateVenueRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<VenueResponse>> GetAllAsync(CancellationToken ct = default);
    Task<VenueResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
}

public class VenuesService(IAppDbContext db) : IVenuesService
{
    public async Task<VenueResponse> CreateAsync(CreateVenueRequest request, CancellationToken ct = default)
    {
        // Места с номерами 1..SeatCount создаются внутри конструктора Venue
        var venue = new Venue(request.Name.Trim(), request.Address.Trim(), request.SeatCount);
        db.Venues.Add(venue);
        await db.SaveChangesAsync(ct);

        return new VenueResponse(venue.Id, venue.Name, venue.Address, venue.Seats.Count);
    }

    public async Task<IReadOnlyList<VenueResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.Venues
            .OrderBy(v => v.Name)
            .Select(v => new VenueResponse(v.Id, v.Name, v.Address, v.Seats.Count))
            .ToListAsync(ct);
    }

    public async Task<VenueResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await db.Venues
            .Where(v => v.Id == id)
            .Select(v => new VenueResponse(v.Id, v.Name, v.Address, v.Seats.Count))
            .FirstOrDefaultAsync(ct)
            ?? throw NotFoundException.For("Площадка", id);
    }
}
