using Afmis.Domain.Repositories;
using Afmis.Infrastructrure.SharedKernel.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Afmis.Infrastructrure.SharedKernel.DependencyInjection;

public static class DependencyInjection
{
    public static void AddSharedKernel(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<,>), typeof(PostgresRepository<,>));
        // services.AddScoped(typeof(IRepository<,>), typeof(NoSqlRepository<,>));
    }
}