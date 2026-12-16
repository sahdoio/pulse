using Microsoft.EntityFrameworkCore;
using Pulse.Application.Abstractions;

namespace Pulse.Infrastructure.Persistence;

public class PulseDbContext : DbContext, IUnitOfWork
{
    public const string Schema = "pulse";

    public PulseDbContext(DbContextOptions<PulseDbContext> options)
        : base(options)
    {
    }

    protected PulseDbContext(DbContextOptions options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PulseDbContext).Assembly);
    }
}
