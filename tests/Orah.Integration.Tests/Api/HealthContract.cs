using System.Net;
using System.Text.Json;

namespace Orah.Integration.Tests.Api;

/// <summary>One call to GET /v1/health, after its body was checked against the contract.</summary>
/// <param name="StatusCode">The HTTP status code.</param>
/// <param name="Status">The body's overall <c>status</c>.</param>
/// <param name="Parts">Each part's <c>name</c> and <c>status</c>.</param>
/// <param name="RawBody">The body exactly as sent, for checks on the text itself.</param>
/// <param name="Took">How long the call took, from sending to reading the whole body.</param>
public sealed record HealthCall(
    HttpStatusCode StatusCode,
    string Status,
    IReadOnlyDictionary<string, string> Parts,
    string RawBody,
    TimeSpan Took);

/// <summary>
/// Checks a health response against contracts/health-v1.openapi.yaml. The contract allows no
/// extra properties anywhere, and every value is one of a few fixed words, so a body that passes
/// can't carry anything else: no exception text, versions, hostnames or timings.
/// </summary>
public static class HealthContract
{
    // The enum values in the contract. If the contract changes, these change with it.
    private static readonly string[] _statuses = ["healthy", "unhealthy"];
    private static readonly string[] _partNames = ["api", "database"];

    public static async Task<HealthCall> GetHealthAsync(HttpClient client, CancellationToken cancellationToken)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        using var response = await client.GetAsync(new Uri("/v1/health", UriKind.Relative), cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        stopwatch.Stop();

        Assert.True(
            response.StatusCode is HttpStatusCode.OK or HttpStatusCode.ServiceUnavailable,
            $"GET /v1/health answered {(int)response.StatusCode}; the contract allows only 200 and 503.");
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var (status, parts) = Read(body);

        return new HealthCall(response.StatusCode, status, parts, body, stopwatch.Elapsed);
    }

    private static (string Status, IReadOnlyDictionary<string, string> Parts) Read(string body)
    {
        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;

        AssertHasExactly(root, "status", "parts");
        var status = AssertOneOf(root.GetProperty("status"), _statuses);

        var partsElement = root.GetProperty("parts");
        Assert.Equal(JsonValueKind.Array, partsElement.ValueKind);
        Assert.NotEqual(0, partsElement.GetArrayLength());

        var parts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var part in partsElement.EnumerateArray())
        {
            AssertHasExactly(part, "name", "status");
            var name = AssertOneOf(part.GetProperty("name"), _partNames);
            Assert.True(parts.TryAdd(name, AssertOneOf(part.GetProperty("status"), _statuses)), $"The part \"{name}\" appears twice.");
        }

        return (status, parts);
    }

    private static void AssertHasExactly(JsonElement element, params string[] names)
    {
        Assert.Equal(JsonValueKind.Object, element.ValueKind);
        // Sorted, so the order in the JSON doesn't matter, and listed, so a name that appears
        // twice is caught too.
        Assert.Equal(names.Order(StringComparer.Ordinal), element.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
    }

    private static string AssertOneOf(JsonElement element, string[] allowed)
    {
        Assert.Equal(JsonValueKind.String, element.ValueKind);
        var value = element.GetString()!;
        Assert.Contains(value, allowed);
        return value;
    }
}
