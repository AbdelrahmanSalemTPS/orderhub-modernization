using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using OrderHub.Application.Repositories;
using OrderHub.Infrastructure.Options;

namespace OrderHub.Infrastructure.Repositories;

public sealed class SqlProductRepository : IProductRepository
{
    private readonly DatabaseOptions _databaseOptions;

    public SqlProductRepository(IOptions<DatabaseOptions> databaseOptions)
    {
        _databaseOptions = databaseOptions.Value;
    }

    public async Task<decimal?> GetBasePriceAsync(string sku, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(_databaseOptions.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(
            "SELECT BasePrice FROM Products WHERE Sku = @sku",
            connection);
        command.Parameters.AddWithValue("@sku", sku);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? null : (decimal)result;
    }
}
