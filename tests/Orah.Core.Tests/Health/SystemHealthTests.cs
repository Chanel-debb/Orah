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

    [Fact]
    public void Overall_is_unhealthy_when_any_part_is_unhealthy()
    {
        var systemHealth = new SystemHealth([
            new HealthPart(HealthPartName.Api, HealthState.Healthy),
            new HealthPart(HealthPartName.Database, HealthState.Unhealthy),
        ]);
        var result = systemHealth.Overall;
        Assert.Equal(HealthState.Unhealthy, result);
    }

    [Fact]
    public void Refuses_a_report_with_no_parts()
    {
        Assert.Throws<ArgumentException>(() => new SystemHealth([]));
    }

    [Fact]
    public void Refuses_a_report_with_the_same_part_twice()
    {
        Assert.Throws<ArgumentException>(() => new SystemHealth([
            new HealthPart(HealthPartName.Api, HealthState.Healthy),
            new HealthPart(HealthPartName.Api, HealthState.Unhealthy),
        ]));
    }  
}

