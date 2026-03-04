using Afmis.Domain.Repositories;
using Afmis.Domain.Entities; // for ICustomerRepository
using Afmis.Infrastructure.SharedKernel.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Afmis.Infrastructure.SharedKernel.DependencyInjection;

public static class SharedKernelDependencyInjection
{
    public static void AddSharedKernel(this IServiceCollection services)
    {
        // register generic repository for most entities
        services.AddScoped(typeof(IRepository<,>), typeof(PostgresRepository<,>));
        // services.AddScoped(typeof(IRepository<,>), typeof(NoSqlRepository<,>));

        // concrete repositories with additional functionality
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICustomerDetailsRepository, CustomerDetailsRepository>();
    }
}