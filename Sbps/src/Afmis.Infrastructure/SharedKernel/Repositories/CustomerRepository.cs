using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using Afmis.Infrastructure.Persistence.SQLServer.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Afmis.Infrastructure.SharedKernel.Repositories;

public class CustomerRepository : PostgresRepository<Customer, int>, ICustomerRepository
{
    public CustomerRepository(PostgresDbContext context) : base(context)
    {
    }

    public List<Customer> isDeletedCustomers()
    {
        // use DbContext directly or DbSet via base
        return DbContext.Set<Customer>().Where(c => c.IsDeleted).ToList();
    }

    public List<Customer> GetActiveCustomers()
    {
        return DbContext.Set<Customer>().Where(c => !c.IsDeleted).ToList();
    }
}
