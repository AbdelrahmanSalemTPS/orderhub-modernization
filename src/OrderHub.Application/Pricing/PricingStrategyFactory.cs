namespace OrderHub.Application.Pricing;

public sealed class PricingStrategyFactory : IPricingStrategyFactory
{
    private readonly GoldPricingStrategy _gold = new();
    private readonly SilverPricingStrategy _silver = new();
    private readonly StandardPricingStrategy _standard = new();

    public IPricingStrategy GetStrategy(string? tierCode) =>
        tierCode switch
        {
            "GOLD" => _gold,
            "SILVER" => _silver,
            _ => _standard
        };
}
