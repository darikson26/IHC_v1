using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.Enums;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Exceptions;
using AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Model.Aggregates;

namespace AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.Aggregates;

public sealed class Aircraft : AuditableAggregateRoot
{
    private Aircraft()
    {
        TailNumber = string.Empty;
        Model = string.Empty;
        MaintenancePeriod = new MaintenancePeriod(DateOnly.MinValue, DateOnly.MaxValue);
    }

    private Aircraft(string tailNumber, string model, MaintenancePeriod maintenancePeriod)
    {
        TailNumber = tailNumber;
        Model = model;
        MaintenancePeriod = maintenancePeriod;
    }

    public string TailNumber { get; private set; }

    public string Model { get; private set; }

    public MaintenancePeriod MaintenancePeriod { get; private set; }

    public OperationalStatus OperationalStatus =>
        MaintenancePeriod.Contains(DateOnly.FromDateTime(DateTime.UtcNow))
            ? OperationalStatus.Available
            : OperationalStatus.MaintenanceRequired;

    public int? ActiveFlightId { get; private set; }

    public static Aircraft Create(string tailNumber, string model, MaintenancePeriod maintenancePeriod)
    {
        if (string.IsNullOrWhiteSpace(tailNumber) || string.IsNullOrWhiteSpace(model))
        {
            throw new DomainRuleException("ValidationFailed");
        }

        if (maintenancePeriod.StartDate > maintenancePeriod.EndDate)
        {
            throw new DomainRuleException("ValidationFailed");
        }

        return new Aircraft(tailNumber.Trim(), model.Trim(), maintenancePeriod);
    }

    public static Aircraft CreateForSeed(int id, string tailNumber, string model, MaintenancePeriod maintenancePeriod)
    {
        var aircraft = Create(tailNumber, model, maintenancePeriod);
        aircraft.Id = id;
        return aircraft;
    }

    public bool IsReadyForFlight() => ActiveFlightId is null;

    public bool TryAssignFlight(int flightId)
    {
        if (!IsReadyForFlight())
        {
            return ActiveFlightId == flightId;
        }

        ActiveFlightId = flightId;
        return true;
    }
}
