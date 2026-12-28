using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Orah.Infrastructure;
using Orah.Infrastructure.Persistence;

namespace Orah.Integration.Tests.Database;

public class MigrationTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task All_migrations_apply_to_an_empty_database()
    {
        await using var services = await ConnectToEmptyDatabaseAsync();
        var database = services.GetRequiredService<OrahDbContext>().Database;

        await database.MigrateAsync(CancellationToken);

        // Without NotEmpty, this would also pass if there were no migrations at all.
        Assert.NotEmpty(database.GetMigrations());
        Assert.Equal(database.GetMigrations(), await database.GetAppliedMigrationsAsync(CancellationToken));
        Assert.Empty(await database.GetPendingMigrationsAsync(CancellationToken));
    }

    [Fact]
    public async Task Migrations_enable_the_vector_extension()
    {
        await using var services = await ConnectToEmptyDatabaseAsync();
        var context = services.GetRequiredService<OrahDbContext>();

        // The image includes pgvector, but each database has to enable it.
        Assert.False(await VectorIsEnabledAsync(context));

        await context.Database.MigrateAsync(CancellationToken);

        Assert.True(await VectorIsEnabledAsync(context));
    }

    [Fact]
    public async Task Applying_migrations_again_changes_nothing()
    {
        await using var services = await ConnectToEmptyDatabaseAsync();
        var database = services.GetRequiredService<OrahDbContext>().Database;
        await database.MigrateAsync(CancellationToken);
        var appliedTheFirstTime = await database.GetAppliedMigrationsAsync(CancellationToken);

        await database.MigrateAsync(CancellationToken);

        Assert.NotEmpty(appliedTheFirstTime);
        Assert.Equal(appliedTheFirstTime, await database.GetAppliedMigrationsAsync(CancellationToken));
    }

    // Uses AddOrahDatabase, so the tests connect with the same settings as the real app.
    private async Task<ServiceProvider> ConnectToEmptyDatabaseAsync()
    {
        var connectionString = await postgres.CreateEmptyDatabaseAsync(CancellationToken);

        return new ServiceCollection().AddOrahDatabase(connectionString).BuildServiceProvider();
    }

    private static Task<bool> VectorIsEnabledAsync(OrahDbContext context) =>
        context.Database
            .SqlQuery<bool>($"""SELECT EXISTS (SELECT 1 FROM pg_extension WHERE extname = 'vector') AS "Value" """)
            .SingleAsync(CancellationToken);
}
