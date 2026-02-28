using Afmis.Infrastructrure.Persistence.SQLServer.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Afmis.Infrastructrure.SharedKernel.DependencyInjection;

public static class DependencyInjection
{
    public static void AddPersistence(this IServiceCollection services)
    {
        services.AddDbContext<PostgresDbContext>(options =>
            options.UseNpgsql("host=localhost;port=5432;dbname=shop_db;user=postgres;password=postgres;"));
    }
}