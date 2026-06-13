using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using OrderHub.Application.Repositories;
using OrderHub.Infrastructure.Options;

namespace OrderHub.Infrastructure.Repositories;

public sealed class SqlInventoryRepository : IInventoryRepository
{
    private readonly DatabaseOptions _databaseOptions;

    public SqlInventoryRepository(IOptions<DatabaseOptions> databaseOptions)
    {
        _databaseOptions = databaseOptions.Value;
    }

    public async Task<int> GetAvailableQuantityAsync(string sku, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(_databaseOptions.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(
            "SELECT Qty FROM Stock WHERE Sku = @sku",
            connection);
        command.Parameters.AddWithValue("@sku", sku);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? 0 : (int)result;
    }
}
