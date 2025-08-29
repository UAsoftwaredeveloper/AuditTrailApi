using Microsoft.Extensions.DependencyInjection;
using Repositories.Interface;
using Repositories.Repository;

namespace Repositories.Extensions
{
    public static class RepositoryDependancyRegistrar
    {
        public static void RegisterRepositoryDependancy(this IServiceCollection services)
        {
            services.AddSingleton(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IAuditRepository, AuditRepository>();
        }
    }
}
