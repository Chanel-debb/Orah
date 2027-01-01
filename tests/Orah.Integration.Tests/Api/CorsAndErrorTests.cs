using System.Net;
using System.Text.Json;

namespace Orah.Integration.Tests.Api;

/// <summary>
/// Which browsers may call the API (research.md R18), and what an error looks like
/// (ProblemDetails, docs/04-engineering-standards.md section 10).
/// </summary>
/// <remarks>
/// These tests use an API with no database behind it. Health then answers 503, which is the case
/// that matters most for CORS: the web app must be able to read a 503 to show which part failed.
/// </remarks>
public sealed class CorsAndErrorTests : IAsyncDisposable
{
    private readonly OrahApiFactory _api;
    private readonly HttpClient _client;

    public CorsAndErrorTests()
    {
        _api = new OrahApiFactory(OrahApiFactory.NoDatabase);
        _client = _api.CreateClientWithTimeout();
    }

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _api.DisposeAsync();
    }

    [Fact]
    public async Task A_request_from_the_allowed_origin_gets_CORS_headers()
    {
        using var response = await GetHealthFromAsync(OrahApiFactory.AllowedOrigin);

        Assert.True(
            response.Headers.TryGetValues("Access-Control-Allow-Origin", out var allowed),
            "The response has no Access-Control-Allow-Origin header.");
        // The exact origin, never "*".
        Assert.Equal(OrahApiFactory.AllowedOrigin, Assert.Single(allowed));
    }

    [Theory]
    [InlineData("http://evil.example")]
    [InlineData("http://localhost:8082")] // another port on the same machine
    [InlineData("https://localhost:8081")] // same host and port, different scheme
    [InlineData("null")] // what browsers send from a local file or a sandboxed frame
    public async Task A_request_from_any_other_origin_gets_no_CORS_headers(string origin)
    {
        using var response = await GetHealthFromAsync(origin);

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"), $"{origin} was allowed.");
    }

    [Fact]
    public async Task An_unknown_route_returns_ProblemDetails_without_a_stack_trace()
    {
        using var response = await _client.GetAsync(new Uri("/v1/no-such-route", UriKind.Relative), CancellationToken);
        var body = await response.Content.ReadAsStringAsync(CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        using var problem = JsonDocument.Parse(body);
        Assert.Equal(404, problem.RootElement.GetProperty("status").GetInt32());
        // Only the standard ProblemDetails fields, plus the trace ID that ASP.NET Core adds so a
        // user's report can be matched to the logs.
        string[] allowedFields = ["type", "title", "status", "detail", "instance", "traceId"];
        Assert.All(problem.RootElement.EnumerateObject(), field => Assert.Contains(field.Name, allowedFields));
        // What a stack trace or exception would look like, in case one ends up inside "detail".
        Assert.DoesNotContain("exception", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(" at ", body, StringComparison.Ordinal);
        Assert.DoesNotContain(".cs:line", body, StringComparison.Ordinal);
    }

    private async Task<HttpResponseMessage> GetHealthFromAsync(string origin)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/v1/health", UriKind.Relative));
        // What a browser adds to every request a page makes to another origin.
        request.Headers.Add("Origin", origin);

        return await _client.SendAsync(request, CancellationToken);
    }
}
