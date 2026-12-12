namespace AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Model.Aggregates;

public abstract class AuditableAggregateRoot
{
    public int Id { get; protected set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    internal void MarkCreated(DateTime utcNow)
    {
        CreatedAt = utcNow;
        UpdatedAt = utcNow;
    }

    internal void MarkUpdated(DateTime utcNow)
    {
        UpdatedAt = utcNow;
    }
}
