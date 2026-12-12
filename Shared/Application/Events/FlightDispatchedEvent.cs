using MediatR;

namespace AmericanAirlines.FleetManagement.u202422620.Shared.Application.Events;

public sealed record FlightDispatchedEvent(int AircraftId, int FlightId, DateTime DepartureTime) : INotification;
