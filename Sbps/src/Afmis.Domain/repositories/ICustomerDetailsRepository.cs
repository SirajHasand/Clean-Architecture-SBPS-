using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;

namespace Afmis.Domain.Repositories
{
    public interface ICustomerDetailsRepository : IRepository<CustomerDetails, int>
    {
        List<CustomerDetails> GetByCustomerId(int customerId);
        List<CustomerDetails> GetAll();
    }
}