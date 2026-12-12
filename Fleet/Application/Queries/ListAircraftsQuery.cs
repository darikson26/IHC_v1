using MediatR;

namespace AmericanAirlines.FleetManagement.u202422620.Fleet.Application.Queries;

public sealed record ListAircraftsQuery : IRequest<IReadOnlyList<AircraftResult>>;

public sealed record AircraftResult(
    int Id,
    string TailNumber,
    string Model,
    DateOnly MaintenanceStartDate,
    DateOnly MaintenanceEndDate,
    string OperationalStatus,
    int? ActiveFlightId);
