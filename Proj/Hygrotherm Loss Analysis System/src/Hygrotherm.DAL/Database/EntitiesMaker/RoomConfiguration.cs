using Hygrotherm.DTO.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hygrotherm.DAL.Database.EntitiesMaker;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms");
        builder.Property(r => r.Name).IsRequired().HasMaxLength(120);
        builder.ComplexProperty(r => r.Bounds, bounds =>
        {
            bounds.ComplexProperty(b => b.Min);
            bounds.ComplexProperty(b => b.Max);
        });

        builder.HasMany(r => r.Scans)
            .WithOne(s => s.Room)
            .HasForeignKey(s => s.RoomId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
