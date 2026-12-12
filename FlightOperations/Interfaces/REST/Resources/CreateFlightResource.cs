using System.ComponentModel.DataAnnotations;

namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Interfaces.REST.Resources;

public sealed record CreateFlightResource
{
    [Required]
    [Range(1, int.MaxValue)]
    public int? AircraftId { get; init; }

    [Required]
    [StringLength(20, MinimumLength = 1)]
    public string? FlightNumber { get; init; }

    [Required]
    [Range(0, int.MaxValue)]
    public int? PassengerCount { get; init; }

    [Required]
    [RegularExpression("^(SCHEDULED|IN_FLIGHT|COMPLETED|CANCELLED)$")]
    public string? FlightStatus { get; init; }

    [Required]
    [RegularExpression("^\\d{4}-\\d{2}-\\d{2} \\d{2}:\\d{2}:\\d{2}$")]
    public string? DepartureTime { get; init; }
}
