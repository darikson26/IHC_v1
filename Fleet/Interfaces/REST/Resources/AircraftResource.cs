namespace AmericanAirlines.FleetManagement.u202422620.Fleet.Interfaces.REST.Resources;

public sealed record AircraftResource(
    int Id,
    string TailNumber,
    string Model,
    MaintenancePeriodResource MaintenancePeriod,
    string OperationalStatus,
    int? ActiveFlightId);

public sealed record MaintenancePeriodResource(string StartDate, string EndDate);
