using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using OrderHub.Application.Notifications;
using OrderHub.Application.Orders;
using OrderHub.Application.Payments;
using OrderHub.Application.Pricing;
using OrderHub.Application.Repositories;

namespace OrderHub.Tests.Orders;

public class OrderProcessorTests
{
    [Fact]
    public async Task ProcessAsync_GoldTierWithEmbroidery_SendsCorrectSubtotalToPaymentAndReturnsSuccess()
    {
        const int schoolId = 42;
        const string parentEmail = "parent@example.com";
        const string sku = "BLAZER-001";
        const decimal basePrice = 100m;
        const int quantity = 2;

        var schoolRepository = new Mock<ISchoolRepository>();
        schoolRepository
            .Setup(r => r.GetTierCodeAsync(schoolId, It.IsAny<CancellationToken>()))
            .ReturnsAsync("GOLD");

        var productRepository = new Mock<IProductRepository>();
        productRepository
            .Setup(r => r.GetBasePriceAsync(sku, It.IsAny<CancellationToken>()))
            .ReturnsAsync(basePrice);

        var inventoryRepository = new Mock<IInventoryRepository>();
        inventoryRepository
            .Setup(r => r.GetAvailableQuantityAsync(sku, It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);

        var paymentClient = new Mock<IPaymentIntentClient>();
        paymentClient
            .Setup(c => c.CreateIntentAsync(It.IsAny<decimal>(), parentEmail, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var notifier = new Mock<IOrderConfirmationNotifier>();
        notifier
            .Setup(n => n.SendAsync(parentEmail, It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var processor = new OrderProcessor(
            schoolRepository.Object,
            productRepository.Object,
            inventoryRepository.Object,
            new PricingStrategyFactory(),
            paymentClient.Object,
            notifier.Object,
            NullLogger<OrderProcessor>.Instance);

        var lines = new List<OrderLine>
        {
            new()
            {
                Sku = sku,
                Quantity = quantity,
                Embroidery = "AB"
            }
        };

        var result = await processor.ProcessAsync(schoolId, lines, parentEmail);

        Assert.True(result.Success);
        paymentClient.Verify(
            c => c.CreateIntentAsync(179.00m, parentEmail, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
