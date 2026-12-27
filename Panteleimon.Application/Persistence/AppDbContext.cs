using Microsoft.EntityFrameworkCore;
using Panteleimon.Domain.Areas;
using Panteleimon.Domain.Attributes;
using Panteleimon.Domain.Docks;
using Panteleimon.Domain.Owners;
using Panteleimon.Domain.Pharmacies;

namespace Panteleimon.Application.Persistence;


public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public const string CaseInsensitiveCollation = "case_insensitive";

    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Pharmacy> Pharmacies => Set<Pharmacy>();
    public DbSet<Dock> Docks => Set<Dock>();
    public DbSet<OperationalArea> OperationalAreas => Set<OperationalArea>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    => modelBuilder
        .HasCollation(
            name: CaseInsensitiveCollation,
            locale: "und-u-ks-level2",
            provider: "icu",
            deterministic: false)
        .ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly)
        .ApplyClientAssignedKeys()
        .ApplyAttributeIndexes<UniqueAttribute>(
            (_, index) => index.IsUnique = true);

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        configurationBuilder.RegisterAllInVogenEfCoreConverters();
    }
}