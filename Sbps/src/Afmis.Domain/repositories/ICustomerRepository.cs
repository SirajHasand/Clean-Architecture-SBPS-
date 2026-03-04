
using Afmis.Domain.Repositories;

namespace Afmis.Domain.Entities;
public interface ICustomerRepository : IRepository<Customer, int>
{
    List<Customer> isDeletedCustomers();

    List<Customer> GetActiveCustomers();
   
}