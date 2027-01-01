namespace Orah.Worker;

/// <summary>
/// The Worker's only job in the skeleton: log that it started (ADR 0009). Later jobs, such as
/// scheduled reminders, become background services like this one.
/// </summary>
public sealed partial class StartupNotice(ILogger<StartupNotice> logger) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        WorkerStarted(logger);

        // Nothing else to do, so it returns at once. The host keeps running until it is
        // stopped, and stopping it then has nothing to wait for. A later job that loops must
        // stop when stoppingToken is cancelled.
        return Task.CompletedTask;
    }

    // The JSON log formatter writes the event ID but not its name, so the message is the
    // name too. Nothing else goes in it (research.md R17).
    [LoggerMessage(EventId = 1, EventName = "worker_started", Level = LogLevel.Information, Message = "worker_started")]
    private static partial void WorkerStarted(ILogger logger);
}
