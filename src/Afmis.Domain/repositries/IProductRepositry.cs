using Afmis.Domain.Entities;

namespace Afmis.Domain.Repositories;

public interface IProductRepository : IRepository<Product, int>
{
    List<Product> GetDeletedProducts();
    List<Product> GetActiveProducts();
}