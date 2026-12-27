using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Panteleimon.Domain.Owners;

namespace Panteleimon.Application.Persistence;

internal sealed class OwnerConfiguration : IEntityTypeConfiguration<Owner>
{
    public void Configure(EntityTypeBuilder<Owner> builder) =>
        builder.Property(o => o.Name).UseCollation(AppDbContext.CaseInsensitiveCollation);
}
