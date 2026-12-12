namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Application.ACL;

public interface IAircraftManagementAcl
{
    Task EnsureCanDispatchAsync(int aircraftId, CancellationToken cancellationToken);
}
