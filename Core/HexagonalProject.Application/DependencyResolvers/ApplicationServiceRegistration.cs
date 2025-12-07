using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace HexagonalProject.Application.DependencyResolvers
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // MediatR Registration - Automatically registers all handlers in the assembly
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            return services;
        }
    }
}
