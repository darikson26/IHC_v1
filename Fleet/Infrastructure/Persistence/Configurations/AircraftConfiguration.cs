using AmericanAirlines.FleetManagement.u202422620.Fleet.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AmericanAirlines.FleetManagement.u202422620.Fleet.Infrastructure.Persistence.Configurations;

public sealed class AircraftConfiguration : IEntityTypeConfiguration<Aircraft>
{
    public void Configure(EntityTypeBuilder<Aircraft> builder)
    {
        builder.ToTable("aircrafts");
        builder.HasKey(aircraft => aircraft.Id);
        builder.Property(aircraft => aircraft.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(aircraft => aircraft.TailNumber).HasColumnName("tail_number").HasMaxLength(20).IsRequired();
        builder.Property(aircraft => aircraft.Model).HasColumnName("model").HasMaxLength(120).IsRequired();
        builder.Ignore(aircraft => aircraft.OperationalStatus);
        builder.Property(aircraft => aircraft.ActiveFlightId).HasColumnName("active_flight_id");
        builder.Property(aircraft => aircraft.CreatedAt).HasColumnName("created_at").HasColumnType("datetime(6)").IsRequired();
        builder.Property(aircraft => aircraft.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetime(6)").IsRequired();
        builder.OwnsOne(aircraft => aircraft.MaintenancePeriod, maintenance =>
        {
            maintenance.Property(period => period.StartDate)
                .HasColumnName("maintenance_start_date")
                .HasColumnType("date")
                .IsRequired();
            maintenance.Property(period => period.EndDate)
                .HasColumnName("maintenance_end_date")
                .HasColumnType("date")
                .IsRequired();
        });
        builder.Navigation(aircraft => aircraft.MaintenancePeriod).IsRequired();
    }
}
