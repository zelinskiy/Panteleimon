using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Panteleimon.Api;
using Panteleimon.Application.Persistence;
using Panteleimon.Application.Persistence.Postgres;
using Testcontainers.PostgreSql;

namespace Panteleimon.IntegrationTests;

public sealed class IntegrationFixture : IAsyncLifetime
{
    private const string TestDbVariable = "PANTELEIMON_TEST_DB";

    private PostgreSqlContainer? _container;

    private WebApplicationFactory<Program>? _factory;
    public string ConnectionString { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        var external = Environment.GetEnvironmentVariable(TestDbVariable);

        if (string.IsNullOrWhiteSpace(external))
        {
            _container = new PostgreSqlBuilder("postgis/postgis:19-3.7").Build();
            await _container.StartAsync();
            ConnectionString = _container.GetConnectionString();
        }
        else
        {
            ConnectionString = external;
        }

        // Program.cs reads the connection string eagerly, so set this before the host is built.
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", ConnectionString);

        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();

        _factory = new WebApplicationFactory<Program>();
    }

    public HttpClient CreateClient() => _factory!.CreateClient();

    public AppDbContext CreateDbContext(params IInterceptor[] interceptors)
    {
        var builder = new DbContextOptionsBuilder<AppDbContext>().AddInterceptors(interceptors);
        builder.UsePanteleimonPostgres(ConnectionString);

        return new AppDbContext(builder.Options);
    }

    /// <summary>Names must be unique per test because the container is shared.</summary>
    public static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid():N}";

    public async Task DisposeAsync()
    {
        _factory?.Dispose();
        if (_container is not null)
            await _container.DisposeAsync();
    }
}

[CollectionDefinition(Name)]
public sealed class IntegrationCollection : ICollectionFixture<IntegrationFixture>
{
    public const string Name = "integration";
}

/// <summary>Runs a callback just before the first SaveChanges, to simulate concurrency or failure.</summary>
public sealed class BeforeSaveInterceptor(Func<Task> action) : SaveChangesInterceptor
{
    private int _fired;

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (Interlocked.Exchange(ref _fired, 1) == 0)
            await action();

        return result;
    }
}