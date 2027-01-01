using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Orah.Infrastructure.Persistence;

/// <summary>
/// Whether the database answers right now (research.md R11). It opens one new connection and
/// closes it again, and it gives up after the limit its registration sets.
/// </summary>
/// <remarks>
/// <para>
/// Why not EF Core's <c>AddDbContextCheck</c>: when the database hangs instead of refusing
/// connections (a network problem, or a paused container in the tests), Npgsql doesn't stop
/// when the health check cancels. A new connection waits for Npgsql's own connect timeout
/// (15 seconds by default), and a query on a pooled connection waits far longer, because
/// cancelling it needs an answer from the database. Measured on 2027-01-01 with Npgsql 10.0.4:
/// 15 s and 60 s.
/// </para>
/// <para>
/// So this check uses a fresh connection that isn't from the pool, with Npgsql's connect
/// timeout set to the check's limit. Npgsql enforces that timeout itself, so the check always
/// finishes in time, and nothing is left running afterwards.
/// </para>
/// </remarks>
public sealed partial class DatabaseHealthCheck(string connectionString, ILogger<DatabaseHealthCheck> logger) : IHealthCheck
{
    /// <summary>The limit when the registration doesn't set one.</summary>
    private static readonly TimeSpan _defaultLimit = TimeSpan.FromSeconds(2);

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var limit = context.Registration.Timeout > TimeSpan.Zero ? context.Registration.Timeout : _defaultLimit;
        var probe = new NpgsqlConnectionStringBuilder(connectionString)
        {
            // A new connection proves the database answers now. A pooled one may have been
            // opened minutes ago.
            Pooling = false,
            // Whole seconds only, so round up. Never 0: for Npgsql that means "wait forever".
            Timeout = Math.Max(1, (int)Math.Ceiling(limit.TotalSeconds)),
        };

        try
        {
            await using var connection = new NpgsqlConnection(probe.ConnectionString);
            await connection.OpenAsync(cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (NpgsqlException)
        {
            // The exception's message can contain the host and port, so it isn't logged, and it
            // isn't passed on in the result, because the health service would log it
            // (research.md R17).
            DatabaseUnreachable(logger);
            return HealthCheckResult.Unhealthy("database unreachable");
        }
    }

    [LoggerMessage(EventId = 1, EventName = "database_unreachable", Level = LogLevel.Warning, Message = "database_unreachable")]
    private static partial void DatabaseUnreachable(ILogger logger);
}
