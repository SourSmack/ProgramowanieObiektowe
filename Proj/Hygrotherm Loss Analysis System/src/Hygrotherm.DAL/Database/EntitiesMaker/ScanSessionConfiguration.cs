using Hygrotherm.DTO.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hygrotherm.DAL.Database.EntitiesMaker;

public class ScanSessionConfiguration : IEntityTypeConfiguration<ScanSession>
{
    public void Configure(EntityTypeBuilder<ScanSession> builder)
    {
        builder.ToTable("ScanSessions");
        builder.HasIndex(s => new { s.RoomId, s.StartedAt });

        builder.HasMany(s => s.Measurements)
            .WithOne(m => m.ScanSession)
            .HasForeignKey(m => m.ScanSessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
