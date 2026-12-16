using Microsoft.EntityFrameworkCore;
using Npgsql;
using Pulse.Domain.Common;
using Pulse.Infrastructure.Persistence;
using Pulse.Infrastructure.Persistence.Repositories;
using Pulse.IntegrationTests.Support;

namespace Pulse.IntegrationTests.Persistence;

[Collection(PostgresCollection.Name)]
public class RepositoryTests(PostgresFixture postgres)
{
    [Fact]
    public async Task Persists_changes_only_when_the_unit_of_work_is_saved()
    {
        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();
        var repository = new Repository<Sample>(context);
        var sample = new Sample { Name = "first" };

        repository.Add(sample);
        Assert.Empty(await ListFromNewContextAsync());

        await context.SaveChangesAsync(CancellationToken.None);
        Assert.Equal("first", Assert.Single(await ListFromNewContextAsync()).Name);
        Assert.NotNull(await repository.GetByIdAsync(sample.Id, CancellationToken.None));

        repository.Remove(sample);
        await context.SaveChangesAsync(CancellationToken.None);
        Assert.Null(await repository.GetByIdAsync(sample.Id, CancellationToken.None));
    }

    private async Task<IReadOnlyList<Sample>> ListFromNewContextAsync()
    {
        await using var context = CreateContext();
        return await new Repository<Sample>(context).ListAsync(CancellationToken.None);
    }

    private SampleDbContext CreateContext()
    {
        var connection = new NpgsqlConnectionStringBuilder(postgres.ConnectionString) { Database = "repository_tests" };
        return new SampleDbContext(
            new DbContextOptionsBuilder<SampleDbContext>().UseNpgsql(connection.ConnectionString).Options);
    }

    private sealed class Sample : Entity
    {
        public required string Name { get; init; }
    }

    private sealed class SampleDbContext(DbContextOptions<SampleDbContext> options) : PulseDbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Sample>();
        }
    }
}
