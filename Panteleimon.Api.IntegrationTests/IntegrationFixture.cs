using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Panteleimon.Api;
using Panteleimon.Application.Persistence;
using Testcontainers.MsSql;
//using Xunit;

namespace Panteleimon.IntegrationTests;

public sealed class IntegrationFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _container = 
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04")
        .WithDatabase("test_db")
        .Build();

    private WebApplicationFactory<Program>? _factory;

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        // Program.cs reads the connection string eagerly, so an environment
        // variable is the reliable override. Set before the host is built.
        Environment.SetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection", ConnectionString);

        await using var db = CreateDbContext();
        // Switch to MigrateAsync() once migrations exist, so the real
        // migrations are what the tests run against.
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