namespace AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Exceptions;

public sealed class DomainRuleException(string messageKey, int statusCode = 400) : Exception(messageKey)
{
    public string MessageKey { get; } = messageKey;

    public int StatusCode { get; } = statusCode;
}
