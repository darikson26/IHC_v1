using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.Aggregates;

namespace AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Repositories;

public interface IAircraftRepository
{
    Task<IReadOnlyList<Aircraft>> ListAsync(CancellationToken cancellationToken);

    Task<Aircraft?> GetByIdAsync(int aircraftId, CancellationToken cancellationToken);
}
