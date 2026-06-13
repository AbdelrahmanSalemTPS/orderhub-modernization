namespace OrderHub.Application.Pricing;

public interface IPricingStrategyFactory
{
    IPricingStrategy GetStrategy(string? tierCode);
}
