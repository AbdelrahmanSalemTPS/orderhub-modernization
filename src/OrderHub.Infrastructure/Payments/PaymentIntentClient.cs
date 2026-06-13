using System.Net.Http;
using Microsoft.Extensions.Options;
using OrderHub.Application.Payments;
using OrderHub.Infrastructure.Options;

namespace OrderHub.Infrastructure.Payments;

public sealed class PaymentIntentClient : IPaymentIntentClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly PaymentProviderOptions _paymentProviderOptions;

    public PaymentIntentClient(
        IHttpClientFactory httpClientFactory,
        IOptions<PaymentProviderOptions> paymentProviderOptions)
    {
        _httpClientFactory = httpClientFactory;
        _paymentProviderOptions = paymentProviderOptions.Value;
    }

    public async Task<bool> CreateIntentAsync(
        decimal amount,
        string email,
        CancellationToken cancellationToken = default)
    {
        var httpClient = _httpClientFactory.CreateClient(PaymentIntentClientRegistration.ClientName);
        var body = $"amount={amount}&email={email}";
        using var content = new StringContent(body, System.Text.Encoding.UTF8, "application/x-www-form-urlencoded");

        var response = await httpClient.PostAsync(_paymentProviderOptions.BaseUrl, content, cancellationToken);
        return response.IsSuccessStatusCode;
    }
}
