using TopJobsAlert.Domain.Entities;

namespace TopJobsAlert.Domain.Interfaces;

public interface ITriggerRepository
{
    Task<UserTrigger?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<UserTrigger>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<UserTrigger>> GetActiveTriggersAsync(CancellationToken ct = default);
    Task<UserTrigger> AddAsync(UserTrigger trigger, CancellationToken ct = default);
    Task UpdateAsync(UserTrigger trigger, CancellationToken ct = default);
    Task DeleteAsync(UserTrigger trigger, CancellationToken ct = default);
}
