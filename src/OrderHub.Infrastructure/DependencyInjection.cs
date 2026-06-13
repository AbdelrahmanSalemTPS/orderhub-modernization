using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderHub.Application.Notifications;
using OrderHub.Application.Payments;
using OrderHub.Application.Repositories;
using OrderHub.Infrastructure.Notifications;
using OrderHub.Infrastructure.Options;
using OrderHub.Infrastructure.Payments;
using OrderHub.Infrastructure.Repositories;

namespace OrderHub.Infrastructure;

public static class PaymentIntentClientRegistration
{
    public const string ClientName = "PaymentProvider";
}

public static class DependencyInjection
{
    public static IServiceCollection AddOrderHubInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.Configure<PaymentProviderOptions>(configuration.GetSection(PaymentProviderOptions.SectionName));
        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));

        services.AddHttpClient(PaymentIntentClientRegistration.ClientName);

        services.AddScoped<ISchoolRepository, SqlSchoolRepository>();
        services.AddScoped<IProductRepository, SqlProductRepository>();
        services.AddScoped<IInventoryRepository, SqlInventoryRepository>();
        services.AddScoped<IPaymentIntentClient, PaymentIntentClient>();
        services.AddScoped<IOrderConfirmationNotifier, SmtpOrderConfirmationNotifier>();

        return services;
    }
}
