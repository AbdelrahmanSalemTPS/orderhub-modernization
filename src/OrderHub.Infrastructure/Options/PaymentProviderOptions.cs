namespace OrderHub.Infrastructure.Options;

public sealed class PaymentProviderOptions
{
    public const string SectionName = "OrderHub:PaymentProvider";

    public string BaseUrl { get; set; } = "https://api.paymentprovider.com/intents";
}
