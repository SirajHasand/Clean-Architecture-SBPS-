using Afmis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Afmis.Infrastructrure.Persistence.SQLServer.DbContexts;

public class PostgresDbContext : DbContext
{
    public PostgresDbContext(DbContextOptions<PostgresDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<ProductDetail> ProductDetails { get; set; }
}