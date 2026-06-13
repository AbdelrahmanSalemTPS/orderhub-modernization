namespace OrderHub.Application.Pricing;

public sealed class StandardPricingStrategy : IPricingStrategy
{
    public decimal ApplyDiscount(decimal basePrice) => basePrice;
}
