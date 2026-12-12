using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u202422620.Fleet.Infrastructure.Persistence.Configurations;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Infrastructure.Persistence.Configurations;
using AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u202422620.Shared.Infrastructure.Persistence;

public sealed class AmericanAirlinesDbContext(DbContextOptions<AmericanAirlinesDbContext> options) : DbContext(options)
{
    public DbSet<Aircraft> Aircrafts => Set<Aircraft>();

    public DbSet<Flight> Flights => Set<Flight>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AircraftConfiguration());
        modelBuilder.ApplyConfiguration(new FlightConfiguration());
    }

    public override int SaveChanges()
    {
        ApplyAuditValues();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditValues();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditValues()
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableAggregateRoot>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.MarkCreated(utcNow);
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.MarkUpdated(utcNow);
            }
        }
    }
}
