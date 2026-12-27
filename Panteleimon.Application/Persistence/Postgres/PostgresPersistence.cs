using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Panteleimon.Application.Persistence.Postgres;

public static class PostgresPersistence
{
    public static IServiceCollection AddPostgresPersistence(
        this IServiceCollection services, string connectionString) =>
        services.AddDbContext<AppDbContext>(options => options.UsePanteleimonPostgres(connectionString));

    public static DbContextOptionsBuilder UsePanteleimonPostgres(
        this DbContextOptionsBuilder options, string connectionString) =>
        options.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite());
}
