using GymTracker.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;

namespace GymTracker.IntegrationTests.Infrastructure;

public sealed class GymTrackerWebApplicationFactory
    : WebApplicationFactory<Program>,
        IAsyncLifetime
{
    private const string JwtSecret =
        "integration-tests-secret-key-with-at-least-32-characters";

    private readonly PostgreSqlContainer postgresContainer =
        new PostgreSqlBuilder("postgres:17-alpine")
            .WithDatabase("gym_tracker_tests")
            .WithUsername("gym_tracker_tests")
            .WithPassword("gym_tracker_tests")
            .Build();

    public async Task InitializeAsync()
    {
        await postgresContainer.StartAsync();

        using IServiceScope scope =
            Services.CreateScope();

        ApplicationDbContext dbContext =
            scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

        await dbContext.Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
        Dispose();
        await postgresContainer.DisposeAsync();
    }

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration(
            (_, configurationBuilder) =>
            {
                var settings =
                    new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:DefaultConnection"] =
                            postgresContainer.GetConnectionString(),

                        ["Jwt:Secret"] = JwtSecret,
                        ["Jwt:Issuer"] = "GymTracker.Api.Tests",
                        ["Jwt:Audience"] = "GymTracker.Web.Tests",
                        ["Jwt:ExpirationMinutes"] = "60",
                    };

                configurationBuilder.AddInMemoryCollection(
                    settings);
            });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ApplicationDbContext>();
            services.RemoveAll<
                DbContextOptions<ApplicationDbContext>>();

            services.AddDbContext<ApplicationDbContext>(
                options =>
                    options.UseNpgsql(
                        postgresContainer
                            .GetConnectionString()));
        });
    }
}
