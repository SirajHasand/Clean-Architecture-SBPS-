using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;

namespace Afmis.Infrastructure.SharedKernel.Repositories;

public class NoSqlRepository<TEntity, TKey> : IRepository<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
{
    public bool Delete(TEntity entity)
    {
        return true;
    }

    public TEntity GetById(TKey id)
    {
        throw new NotImplementedException();
    }

    public TEntity Insert(TEntity entity)
    {
        throw new NotImplementedException();
    }

    public TEntity Update(TKey id, TEntity entity)
    {
        throw new NotImplementedException();
    }
}