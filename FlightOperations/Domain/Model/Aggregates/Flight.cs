using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Model.Enums;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Exceptions;
using AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Model.Aggregates;

namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Model.Aggregates;

public sealed class Flight : AuditableAggregateRoot
{
    private Flight()
    {
        FlightNumber = string.Empty;
    }

    private Flight(
        int aircraftId,
        string flightNumber,
        int passengerCount,
        FlightStatus flightStatus,
        DateTime departureTime)
    {
        AircraftId = aircraftId;
        FlightNumber = flightNumber;
        PassengerCount = passengerCount;
        FlightStatus = flightStatus;
        DepartureTime = departureTime;
    }

    public int AircraftId { get; private set; }

    public string FlightNumber { get; private set; }

    public int PassengerCount { get; private set; }

    public FlightStatus FlightStatus { get; private set; }

    public DateTime DepartureTime { get; private set; }

    public Aircraft? Aircraft { get; private set; }

    public static Flight Create(
        int aircraftId,
        string flightNumber,
        int passengerCount,
        FlightStatus flightStatus,
        DateTime departureTime)
    {
        if (aircraftId <= 0 || string.IsNullOrWhiteSpace(flightNumber) || passengerCount < 0)
        {
            throw new DomainRuleException("ValidationFailed");
        }

        return new Flight(aircraftId, flightNumber.Trim(), passengerCount, flightStatus, departureTime);
    }
}
