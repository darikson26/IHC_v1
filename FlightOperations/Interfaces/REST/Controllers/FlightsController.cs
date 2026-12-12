using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Application.Commands;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Interfaces.REST.Resources;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Interfaces.REST.Transform;
using AmericanAirlines.FleetManagement.u202422620.Shared.Interfaces.REST.Resources;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Interfaces.REST.Controllers;

[ApiController]
[Route("api/v1/flights")]
[Produces("application/json")]
public sealed class FlightsController(ISender sender, FlightAssembler assembler) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Register a flight")]
    [EndpointDescription("Creates a flight and returns its generated ID. DepartureTime uses yyyy-MM-dd HH:mm:ss. FlightStatus is one of SCHEDULED, IN_FLIGHT, COMPLETED, or CANCELLED. Example: {\"aircraftId\":1,\"flightNumber\":\"AA-100\",\"passengerCount\":180,\"flightStatus\":\"SCHEDULED\",\"departureTime\":\"2026-01-15 10:30:00\"}.")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(FlightResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResource), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResource), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResource), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateFlightResource resource,
        CancellationToken cancellationToken)
    {
        var command = assembler.ToCommand(resource);
        var result = await sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, assembler.ToResource(result));
    }
}
