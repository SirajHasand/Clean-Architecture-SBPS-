using Afmis.Domain.Repositories;
using Afmis.Infrastructure.SharedKernel.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Afmis.Infrastructure.SharedKernel.DependencyInjection;

public static class SharedKernelDependencyInjection
{
    public static void AddSharedKernel(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<,>), typeof(PostgresRepository<,>));
        // services.AddScoped(typeof(IRepository<,>), typeof(NoSqlRepository<,>));
    }
}