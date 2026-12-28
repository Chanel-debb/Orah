using Npgsql;
using Testcontainers.PostgreSql;

namespace Orah.Integration.Tests.Database;

/// <summary>
/// Starts one real PostgreSQL container for a test class, and removes it afterwards.
/// A test class gets it by implementing <c>IClassFixture&lt;PostgresFixture&gt;</c>.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    /// <summary>
    /// The database image, the same one compose.yaml uses (ComposeImageTests checks that).
    /// The digest after "@" is the exact image: a tag can be moved to a different one, a digest can't.
    /// </summary>
    public const string Image =
        "pgvector/pgvector:0.8.6-pg18-trixie@sha256:78bf48b801e792f99e3ac62b5036fd3876e9be48afda16c1e331af1c75ceb2ff";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder(Image).Build();

    public async ValueTask InitializeAsync() =>
        await _container.StartAsync(TestContext.Current.CancellationToken);

    public async ValueTask DisposeAsync() => await _container.DisposeAsync();

    /// <summary>
    /// Creates a new, empty database and returns its connection string. Each test uses its own,
    /// so tests can't affect each other, and starting a container for each one isn't needed.
    /// </summary>
    public async Task<string> CreateEmptyDatabaseAsync(CancellationToken cancellationToken)
    {
        var name = $"test_{Guid.NewGuid():N}";
        await _container.ExecScriptAsync($"CREATE DATABASE {name};", cancellationToken);

        return new NpgsqlConnectionStringBuilder(_container.GetConnectionString()) { Database = name }.ConnectionString;
    }
}
