using OrderHub.Application.Orders;

namespace OrderHub.Compatibility;

public sealed class LegacyOrderProcessorAdapter
{
    private readonly IOrderProcessorRouter _orderProcessorRouter;

    public LegacyOrderProcessorAdapter(IOrderProcessorRouter orderProcessorRouter)
    {
        _orderProcessorRouter = orderProcessorRouter;
    }

    public async Task<string> ProcessOrderAsync(
        int schoolId,
        List<OrderLine> lines,
        string parentEmail,
        CancellationToken cancellationToken = default)
    {
        var result = await _orderProcessorRouter.ProcessAsync(
            schoolId,
            lines,
            parentEmail,
            cancellationToken);

        return ToLegacyString(result);
    }

    public string ProcessOrder(int schoolId, List<OrderLine> lines, string parentEmail) =>
        ProcessOrderAsync(schoolId, lines, parentEmail).GetAwaiter().GetResult();

    private static string ToLegacyString(OrderProcessingResult result) =>
        result.Success ? "OK" : $"FAIL: {result.Message}";
}
