using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Orah.Integration.Tests.Logging;
using Orah.Worker;

namespace Orah.Integration.Tests.Worker;

/// <summary>
/// The Worker's one job in the skeleton: say that it started, and stop cleanly (ADR 0009).
/// </summary>
/// <remarks>
/// This runs <see cref="StartupNotice"/> in a generic host, the way the Worker's Program.cs
/// does, with a logger that records entries instead of writing JSON to the console. The JSON
/// output itself is checked by hand when compose runs the Worker (quickstart.md Story 1).
/// </remarks>
public class WorkerStartupTests
{
    private static readonly TimeSpan _limit = TimeSpan.FromSeconds(5);

    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task The_worker_starts_logs_worker_started_and_stops_cleanly_when_cancelled()
    {
        var logs = new RecordingLoggerProvider();
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders().AddProvider(logs);
        builder.Services.AddHostedService<StartupNotice>();
        using var host = builder.Build();

        await host.StartAsync(CancellationToken);
        var started = await logs.WaitForEventAsync("worker_started", _limit, CancellationToken);

        // Stopping the host cancels the Worker. It must finish before the 5 seconds run out.
        using var stopWithin = new CancellationTokenSource(_limit);
        var stopwatch = Stopwatch.StartNew();
        await host.StopAsync(stopWithin.Token);
        stopwatch.Stop();

        Assert.NotEqual(0, started.EventId.Id);
        Assert.True(stopwatch.Elapsed < _limit, $"Stopping took {stopwatch.Elapsed.TotalSeconds:0.0} s; the limit is {_limit.TotalSeconds} s.");
        var notice = host.Services.GetServices<IHostedService>().OfType<StartupNotice>().Single();
        Assert.False(notice.ExecuteTask?.IsFaulted ?? false, $"StartupNotice failed: {notice.ExecuteTask?.Exception}");
        // A host logs an error when a background service throws, or doesn't stop in time.
        Assert.DoesNotContain(logs.Entries, entry => entry.Level >= LogLevel.Error);
    }
}
