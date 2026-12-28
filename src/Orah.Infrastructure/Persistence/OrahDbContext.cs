using Microsoft.EntityFrameworkCore;

namespace Orah.Infrastructure.Persistence;

public class OrahDbContext : DbContext
{
    public OrahDbContext(DbContextOptions<OrahDbContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("vector");
    }
}
