namespace OrderHub.Application.Orders;

public sealed class OrderLine
{
    public required string Sku { get; init; }
    public required int Quantity { get; init; }
    public string? Embroidery { get; init; }
}
