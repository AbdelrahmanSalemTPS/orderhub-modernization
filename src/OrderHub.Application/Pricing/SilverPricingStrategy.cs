namespace OrderHub.Application.Pricing;

public sealed class SilverPricingStrategy : IPricingStrategy
{
    public decimal ApplyDiscount(decimal basePrice) => basePrice * 0.92m;
}
