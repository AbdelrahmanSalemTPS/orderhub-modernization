using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderHub.Application;
using OrderHub.Infrastructure;

namespace OrderHub.Compatibility;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderHubCompatibility(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<OrderProcessorRouterOptions>(configuration.GetSection(OrderProcessorRouterOptions.SectionName));
        services.AddScoped<IOrderProcessorRouter, OrderProcessorRouter>();
        services.AddScoped<LegacyOrderProcessorAdapter>();

        return services;
    }

    public static IServiceCollection AddOrderHub(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOrderHubApplication();
        services.AddOrderHubInfrastructure(configuration);
        services.AddOrderHubCompatibility(configuration);

        return services;
    }
}
