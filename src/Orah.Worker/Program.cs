using Orah.Worker;

var builder = Host.CreateApplicationBuilder(args);

// One JSON object per log line, like the API (research.md R17).
builder.Logging.AddJsonConsole();

builder.Services.AddHostedService<StartupNotice>();

builder.Build().Run();
