using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Repositories;
using AmericanAirlines.FleetManagement.u202422620.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Infrastructure.Persistence;

public sealed class FlightRepository(AmericanAirlinesDbContext dbContext) : IFlightRepository
{
    public Task AddAsync(Flight flight, CancellationToken cancellationToken)
    {
        dbContext.Flights.Add(flight);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(int flightId, CancellationToken cancellationToken) =>
        dbContext.Flights.AnyAsync(flight => flight.Id == flightId, cancellationToken);
}
