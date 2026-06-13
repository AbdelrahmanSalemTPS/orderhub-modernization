using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OrderHub.Application.Orders;

namespace OrderHub.Compatibility;

public sealed class OrderProcessorRouterOptions
{
    public const string SectionName = "OrderHub";

    public bool UseModernProcessor { get; set; } = true;
}

public sealed class OrderProcessorRouter : IOrderProcessorRouter
{
    private readonly IOrderProcessor _modernProcessor;
    private readonly LegacyOrderProcessorDelegate? _legacyProcessor;
    private readonly OrderProcessorRouterOptions _options;
    private readonly ILogger<OrderProcessorRouter> _logger;

    public OrderProcessorRouter(
        IOrderProcessor modernProcessor,
        IOptions<OrderProcessorRouterOptions> options,
        ILogger<OrderProcessorRouter> logger,
        LegacyOrderProcessorDelegate? legacyProcessor = null)
    {
        _modernProcessor = modernProcessor;
        _options = options.Value;
        _logger = logger;
        _legacyProcessor = legacyProcessor;
    }

    public async Task<OrderProcessingResult> ProcessAsync(
        int schoolId,
        IReadOnlyList<OrderLine> lines,
        string parentEmail,
        CancellationToken cancellationToken = default)
    {
        if (_options.UseModernProcessor || _legacyProcessor is null)
        {
            return await _modernProcessor.ProcessAsync(schoolId, lines, parentEmail, cancellationToken);
        }

        _logger.LogInformation("Routing order for school {SchoolId} to legacy processor", schoolId);
        var legacyResult = _legacyProcessor(schoolId, lines, parentEmail);

        return legacyResult == "OK"
            ? OrderProcessingResult.Ok()
            : ParseLegacyFailure(legacyResult);
    }

    private static OrderProcessingResult ParseLegacyFailure(string legacyResult)
    {
        const string prefix = "FAIL: ";
        var message = legacyResult.StartsWith(prefix, StringComparison.Ordinal)
            ? legacyResult[prefix.Length..]
            : legacyResult;

        var code = message switch
        {
            "school not found" => "school_not_found",
            "payment" => "payment",
            _ when message.StartsWith("out of stock ", StringComparison.Ordinal) => "out_of_stock",
            _ => "legacy_failure"
        };

        return OrderProcessingResult.Fail(code, message);
    }
}

public delegate string LegacyOrderProcessorDelegate(
    int schoolId,
    IReadOnlyList<OrderLine> lines,
    string parentEmail);
