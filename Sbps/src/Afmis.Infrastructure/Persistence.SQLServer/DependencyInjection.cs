using Afmis.Infrastructure.Persistence.SQLServer.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Afmis.Infrastructure.SharedKernel.DependencyInjection;

public static class PersistenceDependencyInjection
{
    public static void AddPersistence(this IServiceCollection services)
    {
        services.AddDbContext<PostgresDbContext>(options =>
            options.UseNpgsql("Host=localhost;Port=5432;Database=shop_db;Username=postgres;Password=post123;"));
    }
}