using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Orah.Infrastructure.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OrahDbContext>
{
    public OrahDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Orah")
            ?? throw new InvalidOperationException("Set ConnectionStrings__Orah environment variable to run migrations.");

        var options = new DbContextOptionsBuilder<OrahDbContext>()
    .UseNpgsql(connectionString)
    .UseSnakeCaseNamingConvention()
    .Options;

        return new OrahDbContext(options);
    }
}
