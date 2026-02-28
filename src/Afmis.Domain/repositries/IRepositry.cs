using Afmis.Domain.Entities;

namespace Afmis.Domain.Repositories;

public interface IRepository<T, TKey> where T : BaseEntity<TKey>
{
    T Insert(T entity);
    T Update(TKey id, T entity);
    bool Delete(T entity);
    T Get(TKey id);
}