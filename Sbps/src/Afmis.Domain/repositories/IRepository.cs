using Afmis.Domain.Entities;

namespace Afmis.Domain.Repositories
{
    public interface IRepository<T, TKey> where T  : BaseEntity<TKey>
    {
        
        T Insert(T entity);
        T Update(TKey id, T entity); 
        T GetById(TKey id);
        bool Delete(T entity);

          
    }
}