namespace OrderHub.Application.Repositories;

public interface IProductRepository
{
    Task<decimal?> GetBasePriceAsync(string sku, CancellationToken cancellationToken = default);
}
