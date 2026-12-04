using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Panteleimon.Domain.Docks;
using Panteleimon.Domain.Pharmacies;

namespace Panteleimon.Application.Persistence;

internal sealed class DockConfiguration : IEntityTypeConfiguration<Dock>
{
    public void Configure(EntityTypeBuilder<Dock> builder)
    {
        builder.ToTable("docks");

        // No navigation properties, so the FK has to be declared here. Optional link.
        builder.HasOne<Pharmacy>()
            .WithMany()
            .HasForeignKey(d => d.PharmacyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ComplexProperty(d => d.Position, location =>
        {
            location.Property(l => l.Latitude).HasColumnName("Latitude");
            location.Property(l => l.Longitude).HasColumnName("Longitude");
        });
    }
}
