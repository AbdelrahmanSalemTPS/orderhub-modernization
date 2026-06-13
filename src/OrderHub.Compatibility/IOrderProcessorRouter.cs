using OrderHub.Application.Orders;

namespace OrderHub.Compatibility;

public interface IOrderProcessorRouter
{
    Task<OrderProcessingResult> ProcessAsync(
        int schoolId,
        IReadOnlyList<OrderLine> lines,
        string parentEmail,
        CancellationToken cancellationToken = default);
}
