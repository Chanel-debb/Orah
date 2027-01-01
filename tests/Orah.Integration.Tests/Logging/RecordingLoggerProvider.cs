using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Orah.Integration.Tests.Logging;

/// <summary>One log entry, as the code under test wrote it.</summary>
public sealed record LogEntry(string Category, LogLevel Level, EventId EventId, string Message, Exception? Exception);

/// <summary>
/// Keeps every log entry in memory, so a test can check what was logged, and what wasn't.
/// Add it with <c>builder.Logging.AddProvider(...)</c>.
/// </summary>
public sealed class RecordingLoggerProvider : ILoggerProvider
{
    // Concurrent, because hosts log from several threads at once.
    private readonly ConcurrentQueue<LogEntry> _entries = new();

    public IReadOnlyCollection<LogEntry> Entries => _entries;

    public ILogger CreateLogger(string categoryName) => new RecordingLogger(categoryName, _entries);

    /// <summary>
    /// Waits until an entry with this event name is logged, and returns it. Fails the test if
    /// none arrives within <paramref name="limit"/>.
    /// </summary>
    public async Task<LogEntry> WaitForEventAsync(string eventName, TimeSpan limit, CancellationToken cancellationToken)
    {
        var deadline = DateTime.UtcNow + limit;
        while (true)
        {
            var entry = _entries.FirstOrDefault(e => e.EventId.Name == eventName);
            if (entry is not null)
            {
                return entry;
            }

            Assert.True(DateTime.UtcNow < deadline, $"No \"{eventName}\" event was logged within {limit.TotalSeconds} s.");
            await Task.Delay(TimeSpan.FromMilliseconds(50), cancellationToken);
        }
    }

    public void Dispose()
    {
    }

    private sealed class RecordingLogger(string category, ConcurrentQueue<LogEntry> entries) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            entries.Enqueue(new LogEntry(category, logLevel, eventId, formatter(state, exception), exception));
    }
}
