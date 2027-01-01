using Orah.Core.Health;

namespace Orah.Api.Health;

public record HealthResponse(HealthState Status, IReadOnlyList<HealthPartResponse> Parts);

public record HealthPartResponse(HealthPartName Name, HealthState Status);
