using Orah.Core.Health;
namespace Orah.Core.Tests.Health;

public class SystemHealthTests
{
    [Fact]
    public void Overall_is_healthy_when_every_part_is_healthy()
    {
        var systemHealth = new SystemHealth([
            new HealthPart(HealthPartName.Api, HealthState.Healthy),
            new HealthPart(HealthPartName.Database, HealthState.Healthy),
        ]);
        var result = systemHealth.Overall;
        Assert.Equal(HealthState.Healthy, result);
    }
}

