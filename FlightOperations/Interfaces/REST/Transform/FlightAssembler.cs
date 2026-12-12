using System.Globalization;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Application.Commands;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Model.Enums;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Interfaces.REST.Resources;
using AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Exceptions;

namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Interfaces.REST.Transform;

public sealed class FlightAssembler
{
    private const string DepartureTimeFormat = "yyyy-MM-dd HH:mm:ss";

    public CreateFlightCommand ToCommand(CreateFlightResource resource)
    {
        if (!Enum.TryParse<FlightStatus>(resource.FlightStatus, false, out var flightStatus)
            || !Enum.IsDefined(flightStatus))
        {
            throw new DomainRuleException("InvalidFlightStatus");
        }

        if (!DateTime.TryParseExact(
                resource.DepartureTime,
                DepartureTimeFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out var departureTime))
        {
            throw new DomainRuleException("InvalidDepartureTime");
        }

        return new CreateFlightCommand(
            resource.AircraftId!.Value,
            resource.FlightNumber!,
            resource.PassengerCount!.Value,
            flightStatus,
            DateTime.SpecifyKind(departureTime, DateTimeKind.Utc));
    }

    public FlightResource ToResource(FlightResult result) => new(
        result.Id,
        result.AircraftId,
        result.FlightNumber,
        result.PassengerCount,
        result.FlightStatus,
        result.DepartureTime.ToUniversalTime().ToString(DepartureTimeFormat, CultureInfo.InvariantCulture));
}
