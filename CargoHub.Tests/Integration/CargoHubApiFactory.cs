using CargoHub.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CargoHub.Tests.Integration;

/// <summary>
/// Starts the CargoHub API in memory and connects it to temporary
///  database. The database is created before the tests run and
/// dropped afterwards, so nothing happens to the real database.
/// </summary>
public class CargoHubApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _connectionString;

    public CargoHubApiFactory()
    {
        // Use the TEST_DB environment variable if it is set -> not yet usable

        var baseConnectionString = Environment.GetEnvironmentVariable("TEST_DB")
            ?? "Host=localhost;Port=5432;Username=postgres;Password=postgres";

        // Every time running the test the database gets a unique name
        _connectionString = new NpgsqlConnectionStringBuilder(baseConnectionString)
        {
            Database = $"CargoHub_test_{Guid.NewGuid():N}" // :N -> no "-"
        }.ConnectionString;
    }

    // Runs BEFORE the tests: creates the database and applies all migrations.
    public async Task InitializeAsync() // from IAsyncLifetime
    {
        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    // Replaces the database from appsettings.json with the test database.
    // AppDbContext with testdatabase   
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(_connectionString));
        });
    }

    // Runs AFTER the tests: stops the API and drops the test database.
    async Task IAsyncLifetime.DisposeAsync() // xUnit version
    {
        await base.DisposeAsync();
        NpgsqlConnection.ClearAllPools();
        await using var db = CreateDbContext();
        await db.Database.EnsureDeletedAsync();
    }

    private AppDbContext CreateDbContext()
    {
        return new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(_connectionString).Options);
    }

}
