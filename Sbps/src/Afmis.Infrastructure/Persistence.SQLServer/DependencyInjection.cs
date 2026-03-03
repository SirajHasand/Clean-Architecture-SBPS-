using Afmis.Infrastructure.Persistence.SQLServer.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Afmis.Infrastructure.SharedKernel.DependencyInjection;

public static class PersistenceDependencyInjection
{
    public static void AddPersistence(this IServiceCollection services)
    {
        services.AddDbContext<PostgresDbContext>(options =>
            options.UseNpgsql("host=localhost;port=5432;dbname=shop_db;user=postgres;password=post123;"));
    }
}