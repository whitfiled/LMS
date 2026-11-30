using Application.Workflows;
using Infrastructure.Persistence.DependencyInjection;

namespace AppApi.Configurations.Extensions;

public static class ApiServiceExtension
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration config)
    {

        services.AddControllers();
        services.AddLmsInfrastructure(config);
        services.AddScoped<PublishCourseWorkflow>();
        services.AddScoped<ActivateEnrollmentWorkflow>();
        services.AddOpenApi();


        return services;
    }
}
