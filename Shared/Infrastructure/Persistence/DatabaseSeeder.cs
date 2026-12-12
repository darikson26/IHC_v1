using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u202422620.Shared.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    private static readonly AircraftSeed[] InitialAircraft =
    [
        new(1, "N901AA", "Boeing 787-9 Dreamliner", new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31)),
        new(2, "N902AA", "Airbus A321neo", new DateOnly(2026, 2, 15), new DateOnly(2029, 6, 30)),
        new(3, "N903AA", "Boeing 777-300ER", new DateOnly(2026, 3, 1), new DateOnly(2028, 10, 15)),
        new(4, "N904AA", "Boeing 737 MAX 8", new DateOnly(2026, 5, 10), new DateOnly(2030, 5, 10)),
        new(5, "N905AA", "Airbus A319-100", new DateOnly(2026, 7, 1), new DateOnly(2031, 7, 1))
    ];

    public static void Seed(AmericanAirlinesDbContext context)
    {
        if (context.Aircrafts.Any())
        {
            return;
        }

        context.Aircrafts.AddRange(InitialAircraft.Select(CreateAircraft));
        context.SaveChanges();
    }

    public static async Task SeedAsync(AmericanAirlinesDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Aircrafts.AnyAsync(cancellationToken))
        {
            return;
        }

        context.Aircrafts.AddRange(InitialAircraft.Select(CreateAircraft));
        await context.SaveChangesAsync(cancellationToken);
    }

    private static Aircraft CreateAircraft(AircraftSeed seed) =>
        Aircraft.CreateForSeed(
            seed.Id,
            seed.TailNumber,
            seed.Model,
            new MaintenancePeriod(seed.StartDate, seed.EndDate));

    private sealed record AircraftSeed(
        int Id,
        string TailNumber,
        string Model,
        DateOnly StartDate,
        DateOnly EndDate);
}
