namespace Orah.Core.Health;

public record SystemHealth
{
    public IReadOnlyList<HealthPart> Parts { get; }

    public SystemHealth(IReadOnlyList<HealthPart> parts)
    {
        if (parts.Count == 0)
        {
            throw new ArgumentException("SystemHealth must have at least one part.", nameof(parts));
        }
        var duplicateParts = parts.GroupBy(p => p.Name).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (duplicateParts.Count > 0)
        {
            throw new ArgumentException($"SystemHealth cannot have duplicate parts: {string.Join(", ", duplicateParts)}", nameof(parts));
        }
        Parts = parts;
    }

    public HealthState Overall => Parts.All(p => p.State == HealthState.Healthy) ? HealthState.Healthy : HealthState.Unhealthy;
}

