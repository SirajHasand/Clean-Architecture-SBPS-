using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using Afmis.Infrastructure.Persistence.SQLServer.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Afmis.Infrastructure.SharedKernel.Repositories;

public class CustomerDetailsRepository : PostgresRepository<CustomerDetails, int>, ICustomerDetailsRepository
{
    public CustomerDetailsRepository(PostgresDbContext context) : base(context)
    {
    }

    public List<CustomerDetails> GetByCustomerId(int customerId)
    {
        return DbContext.Set<CustomerDetails>()
                        .Where(cd => cd.CustomerId == customerId)
                        .ToList();
    }

    public List<CustomerDetails> GetAll()
    {
        return DbContext.Set<CustomerDetails>().ToList();
    }
}