using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Repositories;
using AmericanAirlines.FleetManagement.u202422620.Shared.Application.Events;
using AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Exceptions;
using MediatR;

namespace AmericanAirlines.FleetManagement.u202422620.Fleet.Application.EventHandlers;

public sealed class FlightDispatchedEventHandler(
    IAircraftRepository aircraftRepository,
    IFlightRepository flightRepository)
    : INotificationHandler<FlightDispatchedEvent>
{
    public async Task Handle(FlightDispatchedEvent notification, CancellationToken cancellationToken)
    {
        if (!await flightRepository.ExistsAsync(notification.FlightId, cancellationToken))
        {
            throw new DomainRuleException("FlightNotFound", 404);
        }

        var aircraft = await aircraftRepository.GetByIdAsync(notification.AircraftId, cancellationToken)
            ?? throw new DomainRuleException("AircraftNotFound", 404);

        if (!aircraft.TryAssignFlight(notification.FlightId))
        {
            throw new DomainRuleException("AircraftNotReady", 409);
        }
    }
}
