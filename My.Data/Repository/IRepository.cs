//
// Generic Repository Implementation
//
// Copyright (C) 1995-2026, Yegor Mialyk. All Rights Reserved.
//
// Licensed under the MIT License. See the LICENSE file for details.
//

using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using My.Data.EntityModel;

namespace My.Data.Repository;

public interface IRepository<TEntity, in TKey>
    where TEntity : class, IEntityObject<TKey>
    where TKey : struct
{
    [Obsolete("Use GetByIdAsync instead.")]
    TEntity? GetById(TKey id);

    ValueTask<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);

    IQueryable<TEntity> Get();

    EntityEntry<TEntity> Entry(TEntity entity);

    [Obsolete("Use AddAsync instead.")]
    EntityEntry<TEntity> Add(TEntity entity);

    ValueTask<EntityEntry<TEntity>> AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    void Attach(TEntity entity);

    [Obsolete("Use AddRangeAsync instead.")]
    void AddRange(IEnumerable<TEntity> entities);

    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    EntityEntry<TEntity> Delete(TEntity entity);

    void DeleteRange(IEnumerable<TEntity> entities);

    void SetModified<TProperty>(TEntity entity, Expression<Func<TEntity, TProperty>> propertyExpression);
}
