namespace AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.ValueObjects;

public sealed record MaintenancePeriod(DateOnly StartDate, DateOnly EndDate)
{
    public bool Contains(DateOnly date) => date >= StartDate && date <= EndDate;
}
