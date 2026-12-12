using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u202422620.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u202422620.Fleet.Infrastructure.Persistence;

public sealed class AircraftRepository(AmericanAirlinesDbContext dbContext) : IAircraftRepository
{
    public async Task<IReadOnlyList<Aircraft>> ListAsync(CancellationToken cancellationToken) =>
        await dbContext.Aircrafts
            .AsNoTracking()
            .OrderBy(aircraft => aircraft.Id)
            .ToListAsync(cancellationToken);

    public Task<Aircraft?> GetByIdAsync(int aircraftId, CancellationToken cancellationToken) =>
        dbContext.Aircrafts.SingleOrDefaultAsync(aircraft => aircraft.Id == aircraftId, cancellationToken);
}
