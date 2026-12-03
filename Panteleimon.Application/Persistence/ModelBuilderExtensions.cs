using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

public static class ModelBuilderExtensions
{
    public static ModelBuilder ApplyAttributeIndexes<TAttribute>(
        this ModelBuilder modelBuilder,
        Func<IMutableEntityType, IMutableIndex, bool> configureIndex)
        where TAttribute : Attribute
    {
        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.IsOwned())
                continue;

            PropertyInfo[] markedProperties = entityType.ClrType
                .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(p => p.GetCustomAttribute<TAttribute>(inherit: true) is not null)
                .ToArray();

            foreach (PropertyInfo prop in markedProperties)
            {
                IMutableProperty? efProperty = entityType.FindProperty(prop.Name);
                if (efProperty is null)
                    continue;

                var index = entityType.FindIndex(efProperty)
                    ?? entityType.AddIndex(efProperty);

                configureIndex(entityType, index);
            }
        }

        return modelBuilder;
    }

    /// <summary>Ids are assigned by the domain factories, never by EF or the database.</summary>
    public static ModelBuilder ApplyClientAssignedKeys(this ModelBuilder modelBuilder)
    {
        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.IsOwned())
                continue;

            foreach (IMutableProperty property in entityType.FindPrimaryKey()?.Properties ?? [])
                property.ValueGenerated = ValueGenerated.Never;
        }

        return modelBuilder;
    }
}