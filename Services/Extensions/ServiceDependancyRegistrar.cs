using Microsoft.Extensions.DependencyInjection;
using Services.Interfaces;
using Services.Services;

namespace Repositories.Extensions
{
    public static class ServiceDependancyRegistrar
    {
        public static void RegisterService(this IServiceCollection services)
        {
            services.AddScoped<IAuditService, AuditService>();
        }
    }
}
