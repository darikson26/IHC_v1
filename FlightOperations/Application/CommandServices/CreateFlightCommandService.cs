using System.Data;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Application.ACL;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Application.Commands;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Repositories;
using AmericanAirlines.FleetManagement.u202422620.Shared.Application.Events;
using AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Exceptions;
using AmericanAirlines.FleetManagement.u202422620.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Application.CommandServices;

public sealed class CreateFlightCommandService(
    AmericanAirlinesDbContext dbContext,
    IFlightRepository flightRepository,
    IAircraftManagementAcl aircraftManagementAcl,
    IPublisher publisher)
    : IRequestHandler<CreateFlightCommand, FlightResult>
{
    public async Task<FlightResult> Handle(CreateFlightCommand request, CancellationToken cancellationToken)
    {
        if (request.DepartureTime > DateTime.UtcNow)
        {
            throw new DomainRuleException("DepartureTimeInFuture");
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);

        await aircraftManagementAcl.EnsureCanDispatchAsync(request.AircraftId, cancellationToken);

        var flight = Flight.Create(
            request.AircraftId,
            request.FlightNumber,
            request.PassengerCount,
            request.FlightStatus,
            request.DepartureTime);

        await flightRepository.AddAsync(flight, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await publisher.Publish(
            new FlightDispatchedEvent(flight.AircraftId, flight.Id, flight.DepartureTime),
            cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new FlightResult(
            flight.Id,
            flight.AircraftId,
            flight.FlightNumber,
            flight.PassengerCount,
            flight.FlightStatus.ToString(),
            flight.DepartureTime);
    }
}
