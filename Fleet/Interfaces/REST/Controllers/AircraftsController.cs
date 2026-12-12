using AmericanAirlines.FleetManagement.u202422620.Fleet.Application.Queries;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Interfaces.REST.Resources;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Interfaces.REST.Transform;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AmericanAirlines.FleetManagement.u202422620.Fleet.Interfaces.REST.Controllers;

[ApiController]
[Route("api/v1/aircrafts")]
[Produces("application/json")]
public sealed class AircraftsController(ISender sender, AircraftAssembler assembler) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get all aircraft")]
    [EndpointDescription("Returns the currently stored aircraft collection, including computed operational status and active flight, without audit attributes.")]
    [ProducesResponseType(typeof(IReadOnlyList<AircraftResource>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AircraftResource>>> GetAll(CancellationToken cancellationToken)
    {
        var results = await sender.Send(new ListAircraftsQuery(), cancellationToken);
        return Ok(assembler.ToResources(results));
    }
}
