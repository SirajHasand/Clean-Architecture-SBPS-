using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Afmis.Infrastructure.Persistence.SQLServer.DbContexts
{
    // design-time factory used by EF Core tools (migrations, etc.)
    public class PostgresDbContextFactory : IDesignTimeDbContextFactory<PostgresDbContext>
    {
        public PostgresDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<PostgresDbContext>();
            // TODO: consider reading from configuration or environment
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=shop_db;Username=postgres;Password=post123;");
            return new PostgresDbContext(optionsBuilder.Options);
        }
    }
}