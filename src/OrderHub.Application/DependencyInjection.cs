using Microsoft.Extensions.DependencyInjection;
using OrderHub.Application.Orders;
using OrderHub.Application.Pricing;

namespace OrderHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderHubApplication(this IServiceCollection services)
    {
        services.AddSingleton<IPricingStrategyFactory, PricingStrategyFactory>();
        services.AddScoped<IOrderProcessor, OrderProcessor>();

        return services;
    }
}
