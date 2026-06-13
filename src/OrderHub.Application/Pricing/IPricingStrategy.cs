namespace OrderHub.Application.Pricing;

public interface IPricingStrategy
{
    decimal ApplyDiscount(decimal basePrice);
}
