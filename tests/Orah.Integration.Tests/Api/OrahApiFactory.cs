using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Orah.Integration.Tests.Api;

/// <summary>
/// Runs the real API in memory, with the same Program.cs as in production. Only the settings
/// that compose.yaml passes in through the environment are set here.
/// </summary>
public sealed class OrahApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    /// <summary>The Expo web dev server: the one origin the tests allow (research.md R18).</summary>
    public const string AllowedOrigin = "http://localhost:8081";

    /// <summary>
    /// A connection string for a database that isn't there. Nothing listens on port 1, so every
    /// connection is refused at once. For tests that need the API but not a working database.
    /// </summary>
    public const string NoDatabase = "Host=127.0.0.1;Port=1;Database=orah;Username=orah";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Production, so the tests see what real users see: no developer exception page, and no
        // user secrets from the machine running the tests.
        builder.UseEnvironment("Production");
        builder.UseSetting("ConnectionStrings:Orah", connectionString);
        builder.UseSetting("Cors:AllowedOrigins:0", AllowedOrigin);
    }

    /// <summary>
    /// A client for the API. It gives up after 10 seconds, so a request that hangs fails the
    /// test with a clear message instead of waiting the default 100 seconds.
    /// </summary>
    public HttpClient CreateClientWithTimeout()
    {
        var client = CreateClient();
        client.Timeout = TimeSpan.FromSeconds(10);
        return client;
    }
}
