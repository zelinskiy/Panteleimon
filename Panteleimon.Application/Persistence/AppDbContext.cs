using Microsoft.EntityFrameworkCore;
using Panteleimon.Domain.Attributes;
using Panteleimon.Domain.Owners;
using Panteleimon.Domain.Pharmacies;

namespace Panteleimon.Application.Persistence;


public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Pharmacy> Pharmacies => Set<Pharmacy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    => modelBuilder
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