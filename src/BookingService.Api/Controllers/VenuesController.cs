using BookingService.Application.Venues;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.Api.Controllers;

[ApiController]
[Route("api/venues")]
public class VenuesController(IVenuesService venues) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<VenueResponse>> Create(CreateVenueRequest request, CancellationToken ct)
    {
        var venue = await venues.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = venue.Id }, venue);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VenueResponse>>> GetAll(CancellationToken ct) =>
        Ok(await venues.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VenueResponse>> GetById(Guid id, CancellationToken ct) =>
        await venues.GetByIdAsync(id, ct);
}
