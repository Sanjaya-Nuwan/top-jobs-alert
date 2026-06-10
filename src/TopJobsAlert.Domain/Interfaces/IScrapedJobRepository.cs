using TopJobsAlert.Domain.Entities;

namespace TopJobsAlert.Domain.Interfaces;

public interface IScrapedJobRepository
{
    Task<IReadOnlyList<ScrapedJob>> GetByTriggerIdAsync(Guid triggerId, CancellationToken ct = default);
    Task<bool> ExistsByUrlAsync(string jobUrl, Guid triggerId, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<ScrapedJob> jobs, CancellationToken ct = default);
    Task MarkEmailSentAsync(IEnumerable<Guid> jobIds, CancellationToken ct = default);
}
