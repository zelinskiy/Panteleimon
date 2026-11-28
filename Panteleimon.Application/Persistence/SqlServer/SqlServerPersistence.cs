using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Panteleimon.Application.Persistence.SqlServer;

public static class SqlServerPersistence
{
    public static IServiceCollection AddSqlServerPersistence(
        this IServiceCollection services, string connectionString) =>
        services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));
}
