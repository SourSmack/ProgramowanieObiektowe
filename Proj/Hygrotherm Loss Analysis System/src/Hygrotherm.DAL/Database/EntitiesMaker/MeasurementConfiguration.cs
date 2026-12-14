using Hygrotherm.DTO.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hygrotherm.DAL.Database.EntitiesMaker;

public class MeasurementConfiguration : IEntityTypeConfiguration<Measurement>
{
    public void Configure(EntityTypeBuilder<Measurement> builder)
    {
        builder.ToTable("Measurements");

        // Sample = typ złożony z zagnieżdżonymi Position i Metric; nazwy kolumn jak przed kompozycją
        builder.ComplexProperty(m => m.Sample, sample =>
        {
            sample.Property(s => s.Timestamp).HasColumnName("Timestamp");
            sample.ComplexProperty(s => s.Position, position =>
            {
                position.Property(p => p.X).HasColumnName("Position_X");
                position.Property(p => p.Y).HasColumnName("Position_Y");
                position.Property(p => p.Z).HasColumnName("Position_Z");
            });
            sample.ComplexProperty(s => s.Metric, metric =>
            {
                metric.Property(x => x.TemperatureC).HasColumnName("TemperatureC");
                metric.Property(x => x.RelativeHumidity).HasColumnName("RelativeHumidity");
            });
        });

        builder.HasIndex(m => m.ScanSessionId);
    }
}
