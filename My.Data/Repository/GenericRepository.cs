//
// Generic Repository Implementation
//
// Copyright (C) 1995-2026, Yegor Mialyk. All Rights Reserved.
//
// Licensed under the MIT License. See the LICENSE file for details.
//

using System.Linq.Expressions;
using EntityFrameworkCore.DbContextScope;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using My.Data.EntityModel;

namespace My.Data.Repository;

public class GenericRepository<TEntity, TKey, TDbContext> : IRepository<TEntity, TKey>
    where TEntity : class, IEntityObject<TKey>
    where TDbContext : DbContext
    where TKey : struct
{
    private readonly IAmbientDbContextLocator _ambientDbContextLocator;

    protected GenericRepository(IAmbientDbContextLocator ambientDbContextLocator)
    {
        _ambientDbContextLocator = ambientDbContextLocator;
    }

    protected TDbContext DbContext => _ambientDbContextLocator.Get<TDbContext>();

    protected DbSet<TEntity> DbSet => DbContext.Set<TEntity>();

    public TEntity? GetById(TKey id)
    {
        return DbSet.Find(id);
    }

    public ValueTask<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
    {
        return DbSet.FindAsync([id], cancellationToken);
    }

    public EntityEntry<TEntity> Entry(TEntity entity)
    {
        return DbContext.Entry(entity);
    }

    public IQueryable<TEntity> Get()
    {
        return DbSet;
    }

    public EntityEntry<TEntity> Add(TEntity entity)
    {
        return DbContext.Add(entity);
    }

    public ValueTask<EntityEntry<TEntity>> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        return DbContext.AddAsync(entity, cancellationToken);
    }

    public void Attach(TEntity entity)
    {
        DbContext.Attach(entity);
    }

    public void AddRange(IEnumerable<TEntity> entities)
    {
        DbContext.AddRange(entities);
    }

    public Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        return DbContext.AddRangeAsync(entities, cancellationToken);
    }

    public void Update(TEntity entity)
    {
        if (EqualityComparer<TKey>.Default.Equals(entity.Id, default))
        {
            DbContext.Add(entity);
            return;
        }

        DbContext.Entry(entity).State = EntityState.Modified;
    }

    public EntityEntry<TEntity> Delete(TEntity entity)
    {
        return DbContext.Remove(entity);
    }

    public void DeleteRange(IEnumerable<TEntity> entities)
    {
        DbContext.RemoveRange(entities);
    }

    public void SetModified<TProperty>(TEntity entity, Expression<Func<TEntity, TProperty>> propertyExpression)
    {
        var entry = Entry(entity);

        entry.Property(propertyExpression).IsModified = true;
    }
}
