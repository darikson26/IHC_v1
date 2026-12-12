using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Model.Enums;
using MediatR;

namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Application.Commands;

public sealed record CreateFlightCommand(
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    FlightStatus FlightStatus,
    DateTime DepartureTime) : IRequest<FlightResult>;

public sealed record FlightResult(
    int Id,
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    string FlightStatus,
    DateTime DepartureTime);
