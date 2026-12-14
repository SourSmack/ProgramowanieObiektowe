using Hygrotherm.DTO.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hygrotherm.DAL.Database.EntitiesMaker;

public class DroneConfiguration : IEntityTypeConfiguration<Drone>
{
    public void Configure(EntityTypeBuilder<Drone> builder)
    {
        builder.ToTable("Drones");
        builder.Property(d => d.SerialNumber).IsRequired().HasMaxLength(40);
        builder.HasIndex(d => d.SerialNumber).IsUnique();
        builder.Property(d => d.Model).HasMaxLength(80);

        builder.HasMany(d => d.Scans)
            .WithOne(s => s.Drone)
            .HasForeignKey(s => s.DroneId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
