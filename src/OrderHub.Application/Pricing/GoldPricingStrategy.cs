namespace OrderHub.Application.Pricing;

public sealed class GoldPricingStrategy : IPricingStrategy
{
    public decimal ApplyDiscount(decimal basePrice) => basePrice * 0.85m;
}
