using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Panteleimon.Domain.Attributes;
using Panteleimon.Domain.Owners;
using System.Reflection;
using System.Reflection.Emit;

namespace Panteleimon.Application.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Owner> Owners => Set<Owner>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    => modelBuilder
        .ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly)
        .ApplyAttributeIndexes<UniqueAttribute>(
            (_, index) => index.IsUnique = true);

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        configurationBuilder.RegisterAllInVogenEfCoreConverters();
    }
}