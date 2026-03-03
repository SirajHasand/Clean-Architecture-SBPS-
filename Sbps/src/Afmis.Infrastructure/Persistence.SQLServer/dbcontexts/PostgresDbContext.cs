using Afmis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Afmis.Infrastructure.Persistence.SQLServer.DbContexts;

public class PostgresDbContext : DbContext
{
    public PostgresDbContext(DbContextOptions<PostgresDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<CustomerDetails> CustomerDetails { get; set; }
}