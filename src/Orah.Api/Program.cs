using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orah.Api.Health;
using Orah.Infrastructure;
using Orah.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// One JSON object per log line, so logs can be searched by field (research.md R17).
builder.Logging.AddJsonConsole();

// The connection string comes from the environment (compose.yaml) or from user secrets when
// running from an editor, never from appsettings.json. Each build also starts this app briefly
// to write the OpenAPI file (GetDocument.Insider). That run has no connection string and never
// touches the database, so it is the one case where a missing one is fine.
var connectionString = builder.Configuration.GetConnectionString("Orah");
var isWritingOpenApiFile = Assembly.GetEntryAssembly()?.GetName().Name == "GetDocument.Insider";
if (string.IsNullOrWhiteSpace(connectionString) && !isWritingOpenApiFile)
{
    // The message names the setting, never a value.
    throw new InvalidOperationException("The connection string ConnectionStrings:Orah is not set. See docs/setup.md.");
}

// No migrations here: the migrate step runs them before the API starts (ADR 0024).
builder.Services.AddOrahDatabase(connectionString ?? "");

// The tag is what HealthEndpoints asks for. The 2-second limit keeps /v1/health answering
// within 3 seconds when the database hangs (research.md R11).
builder.Services.AddHealthChecks()
    .AddTypeActivatedCheck<DatabaseHealthCheck>(
        name: "database",
        failureStatus: null,
        tags: ["database"],
        timeout: TimeSpan.FromSeconds(2),
        args: connectionString ?? "");

// Enums as lowercase strings, as in the contract: "healthy", "api". CamelCase is lowercase for
// one-word values, and the same style as the property names.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));

builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info.Title = "Orah API";
    document.Info.Version = "v1";
    return Task.CompletedTask;
}));

// Errors are ProblemDetails (docs/04-engineering-standards.md section 10), with no stack trace
// or exception text outside Development.
builder.Services.AddProblemDetails();

// Browsers may call the API only from these origins (research.md R18). No origins configured
// means no browser access at all. Only the origin is allowed, no extra methods or headers:
// the app's GET needs nothing more, and a later feature that does adds it here on purpose.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.WithOrigins(allowedOrigins)));

var app = builder.Build();

app.UseExceptionHandler();
// Also turns responses with no body, such as 404 for an unknown route, into ProblemDetails.
app.UseStatusCodePages();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    // The OpenAPI document at /openapi/v1.json, for contributors. Not served in production.
    app.MapOpenApi();
}

app.MapHealthEndpoints();

app.Run();
