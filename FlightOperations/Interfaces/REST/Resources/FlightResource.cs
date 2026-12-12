namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Interfaces.REST.Resources;

public sealed record FlightResource(
    int Id,
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    string FlightStatus,
    string DepartureTime);
