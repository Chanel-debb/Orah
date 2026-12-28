using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Orah.Infrastructure.Persistence;

namespace Orah.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrahDatabase(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<OrahDbContext>(options =>
            options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());

        return services;
    }
}
