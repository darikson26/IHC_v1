using AmericanAirlines.FleetManagement.u202422620.FlightOperations.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AmericanAirlines.FleetManagement.u202422620.FlightOperations.Infrastructure.Persistence.Configurations;

public sealed class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        builder.ToTable("flights");
        builder.HasKey(flight => flight.Id);
        builder.Property(flight => flight.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(flight => flight.AircraftId).HasColumnName("aircraft_id").IsRequired();
        builder.Property(flight => flight.FlightNumber).HasColumnName("flight_number").HasMaxLength(20).IsRequired();
        builder.Property(flight => flight.PassengerCount).HasColumnName("passenger_count").IsRequired();
        builder.Property(flight => flight.FlightStatus)
            .HasColumnName("flight_status")
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(flight => flight.DepartureTime)
            .HasColumnName("departure_time")
            .HasColumnType("datetime(0)")
            .IsRequired();
        builder.Property(flight => flight.CreatedAt).HasColumnName("created_at").HasColumnType("datetime(6)").IsRequired();
        builder.Property(flight => flight.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetime(6)").IsRequired();
        builder.HasOne(flight => flight.Aircraft)
            .WithMany()
            .HasForeignKey(flight => flight.AircraftId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
