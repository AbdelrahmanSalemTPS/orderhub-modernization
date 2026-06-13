using Microsoft.Extensions.Logging;
using OrderHub.Application.Notifications;
using OrderHub.Application.Payments;
using OrderHub.Application.Pricing;
using OrderHub.Application.Repositories;

namespace OrderHub.Application.Orders;

public sealed class OrderProcessor : IOrderProcessor
{
    private readonly ISchoolRepository _schoolRepository;
    private readonly IProductRepository _productRepository;
    private readonly IInventoryRepository _inventoryRepository;
    private readonly IPricingStrategyFactory _pricingStrategyFactory;
    private readonly IPaymentIntentClient _paymentIntentClient;
    private readonly IOrderConfirmationNotifier _orderConfirmationNotifier;
    private readonly ILogger<OrderProcessor> _logger;

    public OrderProcessor(
        ISchoolRepository schoolRepository,
        IProductRepository productRepository,
        IInventoryRepository inventoryRepository,
        IPricingStrategyFactory pricingStrategyFactory,
        IPaymentIntentClient paymentIntentClient,
        IOrderConfirmationNotifier orderConfirmationNotifier,
        ILogger<OrderProcessor> logger)
    {
        _schoolRepository = schoolRepository;
        _productRepository = productRepository;
        _inventoryRepository = inventoryRepository;
        _pricingStrategyFactory = pricingStrategyFactory;
        _paymentIntentClient = paymentIntentClient;
        _orderConfirmationNotifier = orderConfirmationNotifier;
        _logger = logger;
    }

    public async Task<OrderProcessingResult> ProcessAsync(
        int schoolId,
        IReadOnlyList<OrderLine> lines,
        string parentEmail,
        CancellationToken cancellationToken = default)
    {
        var tierCode = await _schoolRepository.GetTierCodeAsync(schoolId, cancellationToken);
        if (tierCode is null)
        {
            return OrderProcessingResult.Fail("school_not_found", "school not found");
        }

        var pricingStrategy = _pricingStrategyFactory.GetStrategy(tierCode);
        decimal subtotal = 0;

        foreach (var line in lines)
        {
            var basePrice = await _productRepository.GetBasePriceAsync(line.Sku, cancellationToken);
            if (basePrice is null)
            {
                throw new InvalidOperationException($"Product not found for SKU '{line.Sku}'.");
            }

            var unitPrice = pricingStrategy.ApplyDiscount(basePrice.Value);
            unitPrice += GetEmbroiderySurcharge(line.Embroidery);

            var stock = await _inventoryRepository.GetAvailableQuantityAsync(line.Sku, cancellationToken);
            if (stock < line.Quantity)
            {
                return OrderProcessingResult.Fail("out_of_stock", $"out of stock {line.Sku}");
            }

            subtotal += unitPrice * line.Quantity;
        }

        var paymentSucceeded = await _paymentIntentClient.CreateIntentAsync(
            subtotal,
            parentEmail,
            cancellationToken);

        if (!paymentSucceeded)
        {
            return OrderProcessingResult.Fail("payment", "payment");
        }

        try
        {
            await _orderConfirmationNotifier.SendAsync(parentEmail, subtotal, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Order confirmation notification failed for {ParentEmail} with subtotal {Subtotal}",
                parentEmail,
                subtotal);
        }

        return OrderProcessingResult.Ok();
    }

    private static decimal GetEmbroiderySurcharge(string? embroidery)
    {
        if (string.IsNullOrEmpty(embroidery))
        {
            return 0m;
        }

        return embroidery.Length <= 3 ? 4.50m : 8.00m;
    }
}
