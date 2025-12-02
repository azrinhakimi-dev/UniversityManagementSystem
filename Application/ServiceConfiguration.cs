using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application
{
    public static class ServiceConfiguration
    {
       public static IServiceCollection AddApplicationServices(this IServiceCollection services)
       {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddAutoMapper(cfg =>
            {
     
            }, assembly);

            services.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssembly(assembly);
            });
            return services;
       }
    }
}
