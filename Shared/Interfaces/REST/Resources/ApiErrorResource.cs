namespace AmericanAirlines.FleetManagement.u202422620.Shared.Interfaces.REST.Resources;

public sealed record ApiErrorResource(string Message, IReadOnlyDictionary<string, string[]>? Errors = null);
