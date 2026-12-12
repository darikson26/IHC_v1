using System.Globalization;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Application.Queries;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Interfaces.REST.Resources;

namespace AmericanAirlines.FleetManagement.u202422620.Fleet.Interfaces.REST.Transform;

public sealed class AircraftAssembler
{
    public IReadOnlyList<AircraftResource> ToResources(IEnumerable<AircraftResult> results) =>
        results.Select(ToResource).ToArray();

    private static AircraftResource ToResource(AircraftResult result) => new(
        result.Id,
        result.TailNumber,
        result.Model,
        new MaintenancePeriodResource(
            result.MaintenanceStartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            result.MaintenanceEndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
        result.OperationalStatus,
        result.ActiveFlightId);
}
