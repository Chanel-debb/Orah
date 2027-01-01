using System.Net;
using Npgsql;
using Orah.Integration.Tests.Database;
using static Orah.Integration.Tests.Api.HealthContract;

namespace Orah.Integration.Tests.Api;

/// <summary>
/// GET /v1/health against a real database (contracts/health-v1.openapi.yaml, data-model.md
/// "API: the health response"). Tests in one class run one at a time, and this class has its
/// own database container, so pausing it can't affect any other test.
/// </summary>
public class HealthEndpointTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    // The database check gives up after 2 seconds (research.md R11), so the whole answer must
    // come within 3.
    private static readonly TimeSpan _answerWithin = TimeSpan.FromSeconds(3);

    private static readonly Dictionary<string, string> _allHealthy = new() { ["api"] = "healthy", ["database"] = "healthy" };

    // "api" is healthy whenever the API answers at all (data-model.md).
    private static readonly Dictionary<string, string> _databaseUnhealthy = new() { ["api"] = "healthy", ["database"] = "unhealthy" };

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Returns_200_and_healthy_when_the_database_is_up()
    {
        await using var api = await StartApiAsync();
        using var client = api.CreateClientWithTimeout();

        var health = await GetHealthAsync(client, CancellationToken);

        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        Assert.Equal("healthy", health.Status);
        Assert.Equal(_allHealthy, health.Parts);
    }

    [Fact]
    public async Task Returns_503_within_3_seconds_while_the_database_is_unreachable_and_keeps_answering()
    {
        await using var api = await StartApiAsync();
        using var client = api.CreateClientWithTimeout();
        // The API is already running and connected when the database goes away.
        Assert.Equal(HttpStatusCode.OK, (await GetHealthAsync(client, CancellationToken)).StatusCode);

        await postgres.PauseAsync(CancellationToken);
        try
        {
            // Asking twice shows the API still answers after the first failure.
            for (var call = 1; call <= 2; call++)
            {
                var health = await GetHealthAsync(client, CancellationToken);

                Assert.Equal(HttpStatusCode.ServiceUnavailable, health.StatusCode);
                Assert.Equal("unhealthy", health.Status);
                Assert.Equal(_databaseUnhealthy, health.Parts);
                Assert.True(health.Took < _answerWithin, $"Call {call} took {health.Took.TotalSeconds:0.0} s; the limit is {_answerWithin.TotalSeconds} s.");
            }
        }
        finally
        {
            await postgres.ResumeAsync(CancellationToken);
        }
    }

    [Fact]
    public async Task Returns_200_again_when_the_database_is_back_without_restarting_the_api()
    {
        await using var api = await StartApiAsync();
        using var client = api.CreateClientWithTimeout();
        await postgres.PauseAsync(CancellationToken);
        try
        {
            Assert.Equal(HttpStatusCode.ServiceUnavailable, (await GetHealthAsync(client, CancellationToken)).StatusCode);
        }
        finally
        {
            await postgres.ResumeAsync(CancellationToken);
        }

        // The same API, still running. A few tries, because the database needs a moment after
        // it wakes up.
        var health = await GetHealthUntilAsync(client, HttpStatusCode.OK, TimeSpan.FromSeconds(5));

        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        Assert.Equal(_allHealthy, health.Parts);
    }

    [Fact]
    public async Task The_body_never_contains_anything_outside_the_contract()
    {
        var connectionString = await postgres.CreateEmptyDatabaseAsync(CancellationToken);
        await using var api = new OrahApiFactory(connectionString);
        using var client = api.CreateClientWithTimeout();
        var healthy = await GetHealthAsync(client, CancellationToken);
        HealthCall unhealthy;
        await postgres.PauseAsync(CancellationToken);
        try
        {
            unhealthy = await GetHealthAsync(client, CancellationToken);
        }
        finally
        {
            await postgres.ResumeAsync(CancellationToken);
        }

        // GetHealthAsync already rejects any property or value the contract doesn't list. This
        // also checks the text itself for what a careless error handler would leak, so a
        // failure says plainly what got out.
        var database = new NpgsqlConnectionStringBuilder(connectionString);
        string[] mustNotAppear = [database.Host!, database.Port.ToString(System.Globalization.CultureInfo.InvariantCulture), database.Database!, "exception", "npgsql", "postgres", "timeout", "10.0"];
        foreach (var call in new[] { healthy, unhealthy })
        {
            foreach (var text in mustNotAppear)
            {
                Assert.DoesNotContain(text, call.RawBody, StringComparison.OrdinalIgnoreCase);
            }
        }
    }

    [Fact]
    public async Task The_status_code_follows_the_overall_status()
    {
        await using var api = await StartApiAsync();
        using var client = api.CreateClientWithTimeout();
        var healthy = await GetHealthAsync(client, CancellationToken);
        HealthCall unhealthy;
        await postgres.PauseAsync(CancellationToken);
        try
        {
            unhealthy = await GetHealthAsync(client, CancellationToken);
        }
        finally
        {
            await postgres.ResumeAsync(CancellationToken);
        }

        // data-model.md: Overall is healthy only if every part is, and the status code is 200
        // for healthy and 503 for unhealthy.
        foreach (var call in new[] { healthy, unhealthy })
        {
            var overall = call.Parts.Values.All(status => status == "healthy") ? "healthy" : "unhealthy";
            Assert.Equal(overall, call.Status);
            Assert.Equal(overall == "healthy" ? HttpStatusCode.OK : HttpStatusCode.ServiceUnavailable, call.StatusCode);
        }
        // Without this, the test would also pass if the database never went away.
        Assert.Equal("unhealthy", unhealthy.Status);
    }

    private async Task<OrahApiFactory> StartApiAsync() =>
        new(await postgres.CreateEmptyDatabaseAsync(CancellationToken));

    private static async Task<HealthCall> GetHealthUntilAsync(HttpClient client, HttpStatusCode expected, TimeSpan limit)
    {
        var deadline = DateTime.UtcNow + limit;
        while (true)
        {
            var health = await GetHealthAsync(client, CancellationToken);
            if (health.StatusCode == expected || DateTime.UtcNow >= deadline)
            {
                return health;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(250), CancellationToken);
        }
    }
}
