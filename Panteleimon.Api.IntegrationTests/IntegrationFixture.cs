using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Panteleimon.Api;
using Panteleimon.Application.Persistence;
using Testcontainers.MsSql;

namespace Panteleimon.IntegrationTests;

public sealed class IntegrationFixture : IAsyncLifetime
{
    private const string ExternalDbVariable = "PANTELEIMON_TEST_DB";
    private const string ResetVariable = "PANTELEIMON_TEST_DB_RESET";

    private MsSqlContainer? _container;

    private WebApplicationFactory<Program>? _factory;
    public string ConnectionString { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        var external = Environment.GetEnvironmentVariable(ExternalDbVariable);

        if (string.IsNullOrWhiteSpace(external))
        {
            _container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04")
                .WithDatabase("test_db")
                .Build();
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

        if (external is not null && Environment.GetEnvironmentVariable(ResetVariable) == "1")
        {
            var name = db.Database.GetDbConnection().Database;
            if (!name.EndsWith("Test", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Refusing to delete '{name}': name must end with Test.");

            await db.Database.EnsureDeletedAsync();
        }

        await db.Database.EnsureCreatedAsync();

        _factory = new WebApplicationFactory<Program>();
    }

    public HttpClient CreateClient() => _factory!.CreateClient();

    public AppDbContext CreateDbContext(params IInterceptor[] interceptors)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(ConnectionString)
            .AddInterceptors(interceptors)
            .Options;

        return new AppDbContext(options);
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