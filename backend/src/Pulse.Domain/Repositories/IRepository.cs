using Pulse.Domain.Common;

namespace Pulse.Domain.Repositories;

/// <summary>
/// Basic persistence for an entity. Changes are only written when the use case
/// commits its unit of work. Extend it when an entity needs its own queries.
/// </summary>
public interface IRepository<TEntity>
    where TEntity : Entity
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken);

    void Add(TEntity entity);

    void Remove(TEntity entity);
}
