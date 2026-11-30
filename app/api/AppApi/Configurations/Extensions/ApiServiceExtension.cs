using Application.Workflows;
using Infrastructure.Persistence.DependencyInjection;

using Application.DependencyInjection;

namespace AppApi.Configurations.Extensions;

public static class ApiServiceExtension
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration config)
    {

        services.AddControllers();
        services.AddLmsApplication();
        services.AddLmsInfrastructure(config);
        services.AddOpenApi();


        return services;
    }
}
