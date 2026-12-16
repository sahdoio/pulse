using Microsoft.EntityFrameworkCore;
using Pulse.Domain.Common;
using Pulse.Domain.Repositories;

namespace Pulse.Infrastructure.Persistence.Repositories;

public class Repository<TEntity>(PulseDbContext context) : IRepository<TEntity>
    where TEntity : Entity
{
    protected DbSet<TEntity> Entities { get; } = context.Set<TEntity>();

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Entities.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken) =>
        await Entities.OrderBy(entity => entity.Id).ToListAsync(cancellationToken);

    public void Add(TEntity entity) => Entities.Add(entity);

    public void Remove(TEntity entity) => Entities.Remove(entity);
}
