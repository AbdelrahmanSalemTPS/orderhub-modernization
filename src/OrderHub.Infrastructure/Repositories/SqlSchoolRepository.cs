using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using OrderHub.Application.Repositories;
using OrderHub.Infrastructure.Options;

namespace OrderHub.Infrastructure.Repositories;

public sealed class SqlSchoolRepository : ISchoolRepository
{
    private readonly DatabaseOptions _databaseOptions;

    public SqlSchoolRepository(IOptions<DatabaseOptions> databaseOptions)
    {
        _databaseOptions = databaseOptions.Value;
    }

    public async Task<string?> GetTierCodeAsync(int schoolId, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(_databaseOptions.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(
            "SELECT TierCode FROM Schools WHERE Id = @schoolId",
            connection);
        command.Parameters.AddWithValue("@schoolId", schoolId);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? null : (string)result;
    }
}
