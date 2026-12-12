using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Model.Aggregates;

namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Repositories;

public interface IFlightRepository
{
    Task AddAsync(Flight flight, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int flightId, CancellationToken cancellationToken);
}
