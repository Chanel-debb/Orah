namespace Orah.Core.Health;

public record SystemHealth
{
    public IReadOnlyList<HealthPart> Parts { get; }

    public SystemHealth(IReadOnlyList<HealthPart> parts)
    {
        Parts = parts;
    }

    public HealthState Overall => Parts.All(p => p.State == HealthState.Healthy) ? HealthState.Healthy : HealthState.Unhealthy;
}

