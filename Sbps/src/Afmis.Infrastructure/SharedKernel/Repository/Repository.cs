using System.Collections.Generic;
using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using Afmis.Infrastructure.Persistence.SQLServer.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Afmis.Infrastructure.SharedKernel.Repositories;

public class PostgresRepository<TEntity, TKey> : IRepository<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
{
    private readonly PostgresDbContext _dbContext;
    private readonly DbSet<TEntity> _dbSet;

    // expose protected properties so derived repositories can query easily
    protected PostgresDbContext DbContext => _dbContext;
    protected DbSet<TEntity> DbSet => _dbSet;

    public PostgresRepository(PostgresDbContext context)
    {
        _dbContext = context;
        _dbSet = context.Set<TEntity>();
    }
    public bool Delete(TEntity entity)
    {
        _dbSet.Remove(entity);
        _dbContext.SaveChanges();
        return true;
    }

    public TEntity GetById(TKey id)
    {
        return _dbSet.Find(id);
    }

    public TEntity Insert(TEntity entity)
    {
        // don't swallow exceptions; let the caller decide how to handle failures
        _dbSet.Add(entity);
        _dbContext.SaveChanges();
        return entity;
    }

    public TEntity Update(TKey id, TEntity entity)
    {
        try 
        {
            var existingEntity = _dbSet.Find(id);
            if (existingEntity == null)
            {
                throw new Exception("Entity not found");
            }
            _dbContext.Entry(existingEntity).CurrentValues.SetValues(entity);
            _dbContext.SaveChanges();
            return existingEntity;
        }
        catch
        {
            throw;
        }
    }
}