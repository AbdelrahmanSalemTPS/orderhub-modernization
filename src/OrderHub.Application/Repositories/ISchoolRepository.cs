namespace OrderHub.Application.Repositories;

public interface ISchoolRepository
{
    Task<string?> GetTierCodeAsync(int schoolId, CancellationToken cancellationToken = default);
}
