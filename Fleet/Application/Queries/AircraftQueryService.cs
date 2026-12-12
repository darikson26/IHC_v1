using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Repositories;
using MediatR;

namespace AmericanAirlines.FleetManagement.u202422620.Fleet.Application.Queries;

public sealed class AircraftQueryService(IAircraftRepository aircraftRepository)
    : IRequestHandler<ListAircraftsQuery, IReadOnlyList<AircraftResult>>
{
    public async Task<IReadOnlyList<AircraftResult>> Handle(
        ListAircraftsQuery request,
        CancellationToken cancellationToken)
    {
        var aircrafts = await aircraftRepository.ListAsync(cancellationToken);

        return aircrafts
            .Select(aircraft => new AircraftResult(
                aircraft.Id,
                aircraft.TailNumber,
                aircraft.Model,
                aircraft.MaintenancePeriod.StartDate,
                aircraft.MaintenancePeriod.EndDate,
                aircraft.OperationalStatus.ToString(),
                aircraft.ActiveFlightId))
            .ToArray();
    }
}
