namespace OrderHub.Application.Repositories;

public interface IInventoryRepository
{
    Task<int> GetAvailableQuantityAsync(string sku, CancellationToken cancellationToken = default);
}
