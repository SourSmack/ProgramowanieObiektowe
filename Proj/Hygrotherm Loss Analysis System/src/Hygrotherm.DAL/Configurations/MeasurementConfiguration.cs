using Hygrotherm.Model.Structure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hygrotherm.DAL.Configurations;

public class MeasurementConfiguration : IEntityTypeConfiguration<Measurement>
{
    public void Configure(EntityTypeBuilder<Measurement> builder)
    {
        builder.ToTable("Measurements");
        builder.ComplexProperty(m => m.Position);
        builder.HasIndex(m => new { m.ScanSessionId, m.Timestamp });
    }
}
