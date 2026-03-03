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
    public PostgresRepository(PostgresDbContext context)
    {
        _dbContext = context;
        _dbSet = context.Set<TEntity>();
    }
    public bool Delete(TEntity entity)
    {
        try 
        {
            _dbSet.Remove(entity);
            _dbContext.SaveChanges();
        }
        catch
        {
            return false;
        }
        return true;
    }

    public TEntity GetById(TKey id)
    {
        try 
        {
            return _dbSet.Find(id);
        }
        catch
        {
            return null;
        }
    }

    public TEntity Insert(TEntity entity)
    {
        try 
        {
            _dbSet.Add(entity);
            _dbContext.SaveChanges();
            return entity;
        }
        catch
        {
            return null;
        }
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