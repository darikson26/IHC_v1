using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.Enums;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Exceptions;

namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Application.ACL;

public sealed class AircraftManagementAcl(IAircraftRepository aircraftRepository) : IAircraftManagementAcl
{
    public async Task EnsureCanDispatchAsync(int aircraftId, CancellationToken cancellationToken)
    {
        var aircraft = await aircraftRepository.GetByIdAsync(aircraftId, cancellationToken)
            ?? throw new DomainRuleException("AircraftNotFound", 404);

        if (aircraft.OperationalStatus == OperationalStatus.MaintenanceRequired)
        {
            throw new DomainRuleException("AircraftRequiresMaintenance");
        }

        if (!aircraft.IsReadyForFlight())
        {
            throw new DomainRuleException("AircraftNotReady", 409);
        }
    }
}
