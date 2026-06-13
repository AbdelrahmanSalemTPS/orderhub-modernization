namespace OrderHub.Application.Orders;

public interface IOrderProcessor
{
    Task<OrderProcessingResult> ProcessAsync(
        int schoolId,
        IReadOnlyList<OrderLine> lines,
        string parentEmail,
        CancellationToken cancellationToken = default);
}
