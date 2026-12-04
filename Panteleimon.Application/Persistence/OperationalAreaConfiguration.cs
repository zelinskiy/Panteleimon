using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Panteleimon.Domain.Areas;

namespace Panteleimon.Application.Persistence;

internal sealed class OperationalAreaConfiguration : IEntityTypeConfiguration<OperationalArea>
{
    public void Configure(EntityTypeBuilder<OperationalArea> builder)
    {
        builder.ToTable("operational_areas");

        // The ring is a hand-drawn vertex list: store it as JSON (MySQL-style, per the earlier sketch).
        // Spatial columns/queries come later with ORG-004 proper.
        builder.OwnsMany(a => a.Boundary, point =>
        {
            point.ToJson();
            point.WithOwner().HasForeignKey("OperationalAreaId");
        });
    }
}
