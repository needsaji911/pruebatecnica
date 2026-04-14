using ProviderOptimizer.Application.Interfaces;
using ProviderOptimizer.Application.UseCases;
using ProviderOptimizer.Infrastructure;

namespace ProviderOptimizer.API.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<OptimizeProviderUseCase>();
            return services;
        }

        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IProviderRepository, ProviderRepository>();
            return services;
        }
    }
}
