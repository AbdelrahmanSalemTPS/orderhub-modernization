namespace OrderHub.Application.Orders;

public sealed class OrderProcessingResult
{
    public bool Success { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;

    public static OrderProcessingResult Ok() =>
        new() { Success = true, Code = "ok", Message = string.Empty };

    public static OrderProcessingResult Fail(string code, string message) =>
        new() { Success = false, Code = code, Message = message };
}
